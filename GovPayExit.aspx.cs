using Asi.Security.Utility;
using Asi.Soa.ClientServices;
using Asi.Soa.Commerce.DataContracts;
using Asi.Soa.Core.DataContracts;
using Asi.Soa.Membership.DataContracts;
using Asi.Utilities;
using Asi.Web.UI;
using Asi.Web.UI.WebControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.Configuration;
using Telerik.Web.UI;
using Asi.Data;

namespace GovPay
{
    public partial class GovPayExit : iPartDisplayBase
    {
        protected const string ValidationGroupName = "Asi.Web.iParts.PaymentCreator.PaymentCreatorDisplay";

        public event System.EventHandler<SubmitOrderValidateEventArgs> SubmitOrderValidate;

        private string OrgID { get; set; }
        private CartManager cartManager;
        private CartManager CartManager
        {
            get
            {
                return (this.cartManager ?? (this.cartManager = new CartManager(this.EntityManager, SecurityHelper.GetSelectedImisId(base.Request))));
            }
        }
        private CartData Cart
        {
            get
            {
                return this.CartManager.Cart;
            }
        }

        /// <summary>
        /// Create the appropriate object
        /// </summary>
        /// <returns></returns>
        public override Asi.Business.ContentManagement.ContentItem CreateContentItem()
        {
            var item = new GovPayCommon { ContentItemKey = ContentItemKey };
            return item;
        }

        public string OrderConfirmationUrl
        {
            get
            {
                if (this.ViewState["OrderConfirmationUrl"] == null)
                {
                    return string.Empty;
                }
                return (string)this.ViewState["OrderConfirmationUrl"];
            }
            set
            {
                this.ViewState["OrderConfirmationUrl"] = value;
            }
        }

//        public event System.EventHandler<SubmitOrderValidateEventArgs> SubmitOrderValidate;

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public class Params
        {
            public DateTime endTime = DateTime.Now.AddHours(1);
            public string partyId;
            public OrgArkConnection conn;
            public string remoteOrderID;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                string[] keys = Request.Form.AllKeys;
                System.Web.UI.WebControls.Literal ctlAllPostbackData = new System.Web.UI.WebControls.Literal
                {
                    Text = "<div class='well well-lg' style='border:1px solid black;z-index:99999;position:absolute;'><h3>All postback data:</h3><br />"
                };
                for (int i = 0; i < keys.Length; i++)
                {
                    ctlAllPostbackData.Text += "<b>" + keys[i] + "</b>: " + Request[keys[i]] + "<br />";
                }
                ctlAllPostbackData.Text += "</div>";
                log.Warn(ctlAllPostbackData.Text);
                this.Controls.Add(ctlAllPostbackData);
            }

        }

        protected ExtendedStatusWWW.ExtendedStatusResponse GetProdExtendedStatus(Params parm)
        {
            using (ExtendedStatusWWW.ExtendedStatusService ess = new ExtendedStatusWWW.ExtendedStatusService())
            {
                org.ark.www.Session s2 = new org.ark.www.Session();
                ExtendedStatusWWW.StatusQuery sq = new ExtendedStatusWWW.StatusQuery()
                {
                    affiliateHashId = parm.conn.ProdHashId,
                    vendorId = parm.conn.VendorId,
                    serviceId = parm.conn.ServiceId,
                    remoteOrderId = parm.remoteOrderID
                };
                // jmd - this is what fails because the PaymentTransactionID is being created locally by a stored procedure.
                // jmd - The paymentTransactionID needs to be the remoteOrderID created by INA payment service and returned
                // jmd - this is only getting lucky in Dev because there are enough test records there (testers are fooled)

                //ExtendedStatusWWW.ExtendedStatusResponse result = new ExtendedStatusWWW.ExtendedStatusResponse();
                // jmd - statment below will never find '3882' local payment transaction in remote service in PROD
                // jmd - transaction is not mapped between local IMIS DB and remote Payment Service.
                // jmd - SOLUTION - properly map transactions by retreving the paymentTransactionID
                // jmd - Must call INA as documentation is highly insufficient.
                return( ess.getPaymentStatus(sq) );

                // jmd - this will never execute because transactions are not mapped.

                //return result;
            }
        }

        protected ExtendedStatus.ExtendedStatusResponse GetTestExtendedStatus(Params parm)
        {
            using (ExtendedStatus.ExtendedStatusService ess = new ExtendedStatus.ExtendedStatusService())
            {
                org.ark.devweb.Session s2 = new org.ark.devweb.Session();
                ExtendedStatus.StatusQuery sq = new ExtendedStatus.StatusQuery()
                {
                    affiliateHashId = parm.conn.TestHashId,
                    vendorId = parm.conn.VendorId,
                    serviceId = parm.conn.ServiceId,
                    remoteOrderId = parm.remoteOrderID
                };

                //ExtendedStatus.ExtendedStatusResponse result = new ExtendedStatus.ExtendedStatusResponse();
                return( ess.getPaymentStatus(sq) );
                //return result;
            }
        }

        protected override void OnPreRender(System.EventArgs e)
        {
            base.OnPreRender(e);

            string partyId = "";
            string remoteOrderID = "";

            partyId = GetPartyId();
            remoteOrderID = BusinessObject.GetUnPaidPaymentTransactionID(partyId);

            if (remoteOrderID != "0")
            {
                string govPayMode = WebConfigurationManager.AppSettings["GovPayMode"];
                this.OrgID = BusinessObject.GetUnPaidPaymentOrgID(GetPartyId());
                string dataStr = ((GovPayCommon)base.ContentItem).OrgArkConnectionData;
                List<Dictionary<string, string>> dict = AtomData.GetDataFromString(dataStr);
                List<OrgArkConnection> data = OrgArkConnection.GetOrgArkData(dict);
                OrgArkConnection conn = data.Where(x => x.OrgName.Equals(this.OrgID)).FirstOrDefault();

                if (govPayMode == "test")
                {

                    ExtendedStatus.ExtendedStatusResponse result = new ExtendedStatus.ExtendedStatusResponse();
                    result = GetTestExtendedStatus(new Params() { endTime = DateTime.Now.AddHours(1), conn = conn, partyId = partyId, remoteOrderID = remoteOrderID });
                    //GovPayOrderID = result.orderId;
                    if (result.status == "SUCCESS")
                    {
                        //Set remoteOrderId in custom table
                        BusinessObject.InsertGovPayOrderID(remoteOrderID, result.orderId);
                        log.Warn($"Payment Transaction {remoteOrderID} for {partyId} resulted in {result.status}");
                        SetiMISPayment(result.orderId);
                    }
                }
                else if (govPayMode == "prod")
                {
                    ExtendedStatusWWW.ExtendedStatusResponse result = GetProdExtendedStatus(parm: new Params() { endTime = DateTime.Now.AddHours(1), partyId = partyId, conn = conn, remoteOrderID = remoteOrderID });
                    if (result.status == "SUCCESS")
                    {
                        //Set remoteOrderId in custom table
                        BusinessObject.InsertGovPayOrderID(remoteOrderID, result.orderId);
                        log.Warn($"Payment Transaction {remoteOrderID} for {partyId} resulted in {result.status}");
                        SetiMISPayment(result.orderId);
                    }
                }
            }
        }

        protected string GetPartyId(string partyId = null)
        {
            var entityManager = new EntityManager();
            var membershipManager = new MembershipManager(entityManager);
            PartyData party;
            if (string.IsNullOrEmpty(partyId))
            {
                party = membershipManager.FindPartyByPartyId(membershipManager.CurrentUser.Party.PartyId);
            }
            else
            {
                party = membershipManager.FindPartyByPartyId(partyId);
            }
            partyId = party.Id;
            return partyId;
        }

        protected CustomCart GetCart(string partyId = null)
        {
            CustomCart cc = new CustomCart();
            var entityManager = new EntityManager();
            partyId = GetPartyId(partyId);

            var cartManager = new CartManager(entityManager, partyId);
            var comboManager = new ComboOrderManager(entityManager, partyId);
            comboManager.UpdatePricing();
            cc.CartKey = cartManager.Cart.CartId;
            decimal c = 0;
            string invoicenum = "";
            foreach (var item in cartManager.Cart.ComboOrder.Invoices)
            {
                c += item.Balance.Amount;
                //Store one invoice number
                invoicenum = item.InvoiceNumber;
                cc.OrgId = item.FinancialEntity.FinancialEntityId;
            }

            cc.InvoiceNumber = invoicenum;
            cc.Amount = c.ToString();
            cc.UserId = cartManager.UserId;

            return cc;
        }


        private string RedirectToConfirmation()
        {
            this.OrderConfirmationUrl = WebConfigurationManager.AppSettings["OrderConfirmationUrl"].Trim();
            // JMD - INSERTED LINK TO ACTUAL CONFIRMATION PAGE, BYPASS DNS IF IN PLAY
            Page.ClientScript.RegisterStartupScript(GetType(), "Load", $"<script type='text/javascript'>window.parent.location.href = '{this.OrderConfirmationUrl}?sessionkey={this.SessionKey}'; </script>");

            // string appPath = Request.ApplicationPath + "/Order_Confirmation.aspx";
            //string appPath = WebConfigurationManager.AppSettings["OrderConfirmationUrl"];
            //Server.Transfer(appPath, true);
            //base.Response.Redirect(navigateUrl, true);
            //base.Response.Redirect(appPath, true);
            return null;
        }
        private bool IsWithinCco
        {
            get
            {
                for (Control control = this.Parent; control != null; control = control.Parent)
                {
                    if (control.GetType().FullName == "Asi.Web.iParts.Common.ContentCollectionOrganizer.ContentCollectionOrganizerDisplay")
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        private void DisplayErrors(ValidateResultsData results)
        {
            string str = "";
            foreach (ValidationResultData data in results.ValidationResults.Errors)
            {
                string str2 = data.FormattedMessage.Trim(new char[] { ' ', '\r', '\n' });
                if (!string.IsNullOrEmpty(str2))
                {
                    if (!str2.EndsWith(".", StringComparison.CurrentCulture))
                    {
                        str2 += ".";
                    }
                    str = str + "<p>" + Asi.AppContext.HtmlEncode(str2, true) + "</p>";
                }
            }
            if (!string.IsNullOrEmpty(str))
            {
                base.AddUserMessage(new UserControlMessage(UserControlMessageTypes.Error, str));
            }
        }

        private void ProcessSubmitResults(ValidateResultsData results)
        {
            if (results != null)
            {
                if (results.IsValid)
                {
                    if (!this.IsWithinCco)
                    {
                        string str = this.RedirectToConfirmation();
                        if (!string.IsNullOrEmpty(str))
                        {
                            results.ValidationResults.Errors.Add(new ValidationResultData(str));
                        }
                    }
                }
                else
                {
                    this.DisplayErrors(results);
                }
            }
        }

        private bool ValidateOtherControls()
        {
            if (this.SubmitOrderValidate == null)
            {
                return true;
            }
            SubmitOrderValidateEventArgs e = new SubmitOrderValidateEventArgs();
            this.SubmitOrderValidate(this, e);
            if (!e.IsValid && (e.ErrorMessages.Count > 0))
            {
                string str = string.Empty;
                foreach (string str2 in e.ErrorMessages)
                {
                    if (!string.IsNullOrEmpty(str))
                    {
                        str = str + "\r\n" + str2;
                    }
                    else
                    {
                        str = str2;
                    }
                }
                base.AddUserMessage(new UserControlMessage(UserControlMessageTypes.Error, str));
            }
            return e.IsValid;
        }

        private ValidateResultsData SubmitCartOrder()
        {

            if (!this.ValidateOtherControls())
            {
                return null;
            }
            ValidateResultsData data = this.CartManager.ValidateCart();
            log.Warn($"SubmitCartOrder CartManager.ValidateCart(), data.IsValid = {data.IsValid}");
            if (data.IsValid)
            {
                ComboOrderData comboOrder = this.Cart.ComboOrder;
                if (((comboOrder != null) && (comboOrder.Payments != null)) && (comboOrder.Payments.Count > 0))
                {
                    RemittanceData data3 = comboOrder.Payments[0];
                    if ((data3.PaymentMethod != null) && (data3.PaymentMethod.PaymentMethodId == "BillMe"))
                    {
                        data3.Amount = new MonetaryAmountData(0M, new CurrencyData(0M.ToString()));
                    }
                    else
                    {
                        decimal amount = comboOrder.Order.OrderTotal.GetValueOrDefault().Amount;
                        if (comboOrder.Invoices != null)
                        {
                            foreach (InvoiceSummaryData data4 in comboOrder.Invoices)
                            {
                                amount += data4.Balance.Amount;
                            }
                        }
                        data3.Amount = new MonetaryAmountData(amount, comboOrder.Order.OrderTotal.GetValueOrDefault().Currency);
                    }
                }
                data = this.CartManager.SubmitCart();
                log.Warn($"SubmitCartOrder CartManager.SubmitCart() for {this.CartManager.Cart.UserId}, data.IsValid = {data.IsValid}");
                if (data.IsValid)
                {
                    //List<Type> serializableComboOrderKnowntypes = new List<Type> { typeof(ItemSetItemData) };
                    //log.Warn(DataHelpers.SerializeToJsonString(((CartData)data.Entity).ComboOrder));
                    base.Session["Asi.Web.iParts.Commerce.OrderConfirmationDisplay.ComboOrder"] = DataHelpers.SerializeToJsonString(((CartData)data.Entity).ComboOrder); //, serializableComboOrderKnowntypes
                    base.Session["Asi.Web.iParts.Commerce.OrderConfirmationDisplay.EmailTo"] = "SoldToEmailAddress";
                }
            }
            return data;
        }

        private void SetiMISPayment(string GovPayOrderID, string partyId = null)
        {
            var em = new EntityManager();
            var entityManager = new EntityManager();
            var membershipManager = new MembershipManager(entityManager);
            if (string.IsNullOrEmpty(partyId)) { partyId = membershipManager.CurrentUser.Party.PartyId; }
            PartyData party = membershipManager.FindPartyByPartyId(partyId);
            string customerId = party.PartyId;

            //// create and instance of the EntityManager
            //var em = AsiMSTest.AsiMSTestBase.GetEntityManager();

            // Create the order
            var comboOrder = new ComboOrderData { Invoices = new InvoiceSummaryDataCollection() };
            OrderData order = comboOrder.Order = new OrderData();

            var customer = new CustomerPartyData { PartyId = customerId, Party = party };
            order.SoldToCustomerParty = customer; // Set the order customer

            // Pay invoice example
            // Find the invoice
            var q = new QueryData("InvoiceSummary");
            q.AddCriteria(CriteriaData.Equal("BillToPartyId", customerId));
            q.AddCriteria(CriteriaData.GreaterThan("Balance", "0"));
            //LPM12/02/2019 q.AddCriteria(CriteriaData.Equal("InvoiceType", InvoiceTypeData.Standard.ToString()));
            q.AddCriteria(CriteriaData.Contains("InvoiceType", "SubscriptionBilling"));    // InvoiceTypeData.SubscriptionBilling.ToString()));
            var r = em.Find(q);
            decimal invoiceAmount = 0;

            //CartManager cartManager = new CartManager(em, customerId);
            //ComboOrderManager comboOrderManager = new ComboOrderManager(em, cartManager.Cart.ComboOrder);
            foreach (InvoiceSummaryData invoice in r.Result)
            {
                //comboOrder.Invoices.Add(invoice);
                //cartManager.AddInvoice(invoice);
                //var invoicestuff = comboOrderManager.GetInvoiceLines(invoice.InvoiceId);
                invoiceAmount += invoice.Balance.Amount;
            }

            // Cash example
            var cashPayment = new RemittanceData
            {
                // Set the amount to the order total + invoice total
                Amount = new MonetaryAmountData(comboOrder.Order.OrderTotal.HasValue ? comboOrder.Order.OrderTotal.Value.Amount + invoiceAmount : invoiceAmount, comboOrder.Order.OrderTotal.HasValue ? new CurrencyData((comboOrder.Order.OrderTotal.Value.Amount + invoiceAmount).ToString()) : new CurrencyData(invoiceAmount.ToString())),
                PaymentMethod = new PaymentMethodData { PaymentMethodId = "W_GOVPAY", PaymentType = "Service" },
                CreditCardInformation = new CreditCardInformationData { HoldersName = "GovPay Payment" }
            };

            comboOrder.Payments = new RemittanceDataCollection { cashPayment }; // or ccPayment
            comboOrder.Order.SoldToCustomerParty = customer;

            this.Cart.ComboOrder.Payments.Clear();
            this.Cart.ComboOrder.Payments.Add(cashPayment);
            //log.Warn($"Submitting Cart Order with GovPayID {GovPayOrderID} for iMIS ID {partyId}");
            ValidateResultsData results = this.SubmitCartOrder();
            //log.Warn($"UpdateCustomerReference with GovPayID {GovPayOrderID} for customer ID {customerId}, SubmitCartOrder results.IsValid = {results.IsValid}");
            BusinessObject.UpdateCustomerReference(customerId, GovPayOrderID);
            log.Warn($"ProcessSubmitResults with GovPayID {GovPayOrderID} for customer ID {customerId}, results.IsValid {results.IsValid}");
            this.ProcessSubmitResults(results);
        }

    }

}