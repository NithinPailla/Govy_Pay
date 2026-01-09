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
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Web.UI;
using System.Web.Configuration;
using Telerik.Web.UI;

namespace GovPay
{
    public partial class GovPayDisplay : iPartDisplayBase
    {
        private static readonly bool HIDE_GOVPAY_BUTTON = false; // THIS DISABLES THE PAYMENT BUTTON when set to true

        private CartManager cartManager;
        //private const string comboOrderSessionId = "Asi.Web.iParts.Fundraising.DonationCreatorDisplay.ComboOrder";
        //private const string defaultPurpose = "Cart";
        protected const string ValidationGroupName = "Asi.Web.iParts.PaymentCreator.PaymentCreatorDisplay";
        private string OrgID { get; set; }

        #region Event Handlers

        public event System.EventHandler<SubmitOrderValidateEventArgs> SubmitOrderValidate;

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        protected override void OnPreRender(System.EventArgs e)
        {
            BtnProcessIniMIS.Enabled = false;
            BtnProcessIniMIS.Visible = false;
            BtnPay.Enabled = false;
            base.OnPreRender(e);
            if (DoNotRenderInDesignMode && IsContentDesignMode)
                HideContent = true;
            else
                HideContent = false;

            _ = SetTLSProtocol();

            //this.Page.Header.Controls.Add(new System.Web.UI.HtmlControls.HtmlMeta
            //    {
            //        Name = @"Content-Security-Policy-Report-Only",
            //        Content = @"default-src 'self'  https://*.ark.org https://*.arkansas.gov https://*.argovpay.com https://*.arcourts.gov https://*.arjustice.local; 
            //                    script-src 'unsafe-inline' 'unsafe-eval' 'self' www.google-analytics.com ajax.googleapis.com https://*.ark.org https://*.arkansas.gov https://*.argovpay.com https://*.arcourts.gov https://*.arjustice.local; 
            //                    style-src 'unsafe-inline' 'unsafe-eval' 'self' www.google-analytics.com ajax.googleapis.com https://*.ark.org https://*.arkansas.gov https://*.argovpay.com https://*.arcourts.gov https://*.arjustice.local;
            //                    upgrade-insecure-requests;"
            //    });

            string partyId = GetPartyId();
            string remoteOrderID = BusinessObject.GetUnPaidPaymentTransactionID(partyId); ;

            if (remoteOrderID == "0")
            {
                bool HasItemForGovPay = InsertTransaction();
                if (HasItemForGovPay)
                {
                    CustomCart cc = new CustomCart();
                    cc = GetCart(partyId);
                    if (Convert.ToDouble(cc.Amount) > 0)
                    {
                        BtnPay.Enabled = true;
                    }
                }
                if (HIDE_GOVPAY_BUTTON) { BtnPay.Enabled = false; } // THIS DISABLES THE PAYMENT BUTTON
            }
            else
            {
                string govPayMode = WebConfigurationManager.AppSettings["GovPayMode"];
                this.OrgID = BusinessObject.GetUnPaidPaymentOrgID(GetPartyId());
                string dataStr = ((GovPayCommon)base.ContentItem).OrgArkConnectionData;
                List<Dictionary<string, string>> dict = AtomData.GetDataFromString(dataStr);
                List<OrgArkConnection> data = OrgArkConnection.GetOrgArkData(dict);
                OrgArkConnection conn = data.Where(x => x.OrgName.Equals(this.OrgID)).FirstOrDefault();

                if (govPayMode == "test")
                {

                    using (ExtendedStatus.ExtendedStatusService ess = new ExtendedStatus.ExtendedStatusService())
                    {
                        org.ark.devweb.Session s2 = new org.ark.devweb.Session();
                        ExtendedStatus.StatusQuery sq = new ExtendedStatus.StatusQuery()
                        {
                            affiliateHashId = conn.TestHashId,
                            vendorId = conn.VendorId,
                            serviceId = conn.ServiceId,
                            remoteOrderId = remoteOrderID
                        };

                        ExtendedStatus.ExtendedStatusResponse result = ess.getPaymentStatus(sq);
                        if (result.status == "SUCCESS")
                        {
                            //Set remoteOrderId in custom table
                            BusinessObject.InsertGovPayOrderID(remoteOrderID, result.orderId);

                            SetiMISPayment(result.orderId);

                            BtnPay.Enabled = false;
                        }
                        else
                        {
                            CustomCart cc = new CustomCart();
                            cc = GetCart(partyId);
                            if (Convert.ToDouble(cc.Amount) > 0)
                                BtnPay.Enabled = true;
                        }

                        //string redir = WebConfigurationManager.AppSettings["GovPayRedirect"];
                        //btnPay.ToolTip = $"https://uat.ark.org/govpay/app?vendor_id={conn.VendorId}&service_id={conn.ServiceId}&ws_session_id={s2.sessionId}&affiliateHashId={conn.TestHashId}&returnURL={redir}";
                        //log.Warn($"https://arkgovpay.com/govpay/app?vendor_id={conn.VendorId}&service_id={conn.ServiceId}&ws_session_id={s2.sessionId}&affiliateHashId={conn.ProdHashId}&returnURL={redir}\r\n");
                    }
                }
                else if (govPayMode == "prod")
                {
                    using (ExtendedStatusWWW.ExtendedStatusService ess = new ExtendedStatusWWW.ExtendedStatusService())
                    {
                        ExtendedStatusWWW.StatusQuery sq = new ExtendedStatusWWW.StatusQuery();
                        org.ark.www.Session s2 = new org.ark.www.Session();
                        sq.affiliateHashId = conn.ProdHashId;
                        sq.vendorId = conn.VendorId;
                        sq.serviceId = conn.ServiceId;
                        sq.remoteOrderId = remoteOrderID;
                        // jmd - this is what fails because the PaymentTransactionID is being created locally by a stored procedure.
                        // jmd - The paymentTransactionID needs to be the remoteOrderID created by INA payment service and returned
                        // jmd - this is only getting lucky in Dev because there are enough test records there (testers are fooled)

                        //string redir = WebConfigurationManager.AppSettings["GovPayRedirect"];
                        //btnPay.ToolTip = $"https://arkgovpay.com/govpay/app?vendor_id={conn.VendorId}&service_id={conn.ServiceId}&ws_session_id={s2.sessionId}&affiliateHashId={conn.ProdHashId}&returnURL={redir}";
                        //log.Warn($"https://arkgovpay.com/govpay/app?vendor_id={conn.VendorId}&service_id={conn.ServiceId}&ws_session_id={s2.sessionId}&affiliateHashId={conn.ProdHashId}&returnURL={redir}\r\n");

                        ExtendedStatusWWW.ExtendedStatusResponse result = new ExtendedStatusWWW.ExtendedStatusResponse();
                        // jmd - statment below will never find '3882' local payment transaction in remote service in PROD
                        // jmd - transaction is not mapped between local IMIS DB and remote Payment Service.
                        // jmd - SOLUTION - properly map transactions by retreving the paymentTransactionID
                        // jmd - Must call INA as documentation is highly insufficient.
                        result = ess.getPaymentStatus(sq);
                        // jmd - this will never execute because transactions are not mapped.
                        if (result.status == "SUCCESS")
                        {
                            //Set remoteOrderId in custom table
                            BusinessObject.InsertGovPayOrderID(remoteOrderID, result.orderId);

                            SetiMISPayment(result.orderId);

                            BtnPay.Enabled = false;
                        }
                        else
                        {
                            CustomCart cc = new CustomCart();
                            cc = GetCart(partyId);
                            if (Convert.ToDouble(cc.Amount) > 0)
                                BtnPay.Enabled = true;
                        }
                    }
                    if (HIDE_GOVPAY_BUTTON) { BtnPay.Enabled = false; } // THIS DISABLES THE PAYMENT BUTTON
                }
            }
        }

        protected override void CreateChildControls()
        {

        }

        #endregion

        #region Properties
        #endregion

        #region Methods

        /// <summary>
        /// Create the appropriate object
        /// </summary>
        /// <returns></returns>
        public override Asi.Business.ContentManagement.ContentItem CreateContentItem()
        {
            var item = new GovPayCommon { ContentItemKey = ContentItemKey };
            return item;
        }


        public Boolean InsertTransaction(string partyId = null)
        {
            CustomCart cc = GetCart(partyId);
            if (cc.InvoiceNumber != "")
            {
                //do something
                return true;
            }
            else
            {
                return false;
            }
        }

        public PartyData GetParty(string partyId = null)
        {
            PartyData party;
            MembershipManager membershipManager = new MembershipManager(new EntityManager());
            if (string.IsNullOrEmpty(partyId))
            {
                party = membershipManager.FindPartyByPartyId(membershipManager.CurrentUser.Party.PartyId);
            }
            else
            {
                party = membershipManager.FindPartyByPartyId(partyId);
            }
            return party;
        }

        public string GetPartyId(string partyId = null)
        {
            PartyData party = GetParty(partyId);
            partyId = (party?.Id);
            return partyId;
        }

        public CustomCart GetCart(string partyId = null)
        {
            CustomCart cc = new CustomCart();
            //string userId = AppContext.CurrentIdentity.LoginUserId;
            EntityManager entityManager = new EntityManager();
            //var membershipManager = new MembershipManager(entityManager);
            partyId = GetPartyId(partyId);
            //PartyData party = membershipManager.FindPartyByPartyId(membershipManager.CurrentUser.UserId);

            //CartData cart;
            CartManager cartManager = new CartManager(entityManager, partyId);

            //// See if a cart is existing
            //QueryData query = new QueryData("Cart")
            //{
            //    Criteria = new CriteriaDataCollection
            //        {
            //            CriteriaData.Equal("UserId", partyId),
            //            CriteriaData.Equal("UpdatedBy", partyId) 
            //            // The updated by filter keeps us from retrieving any carts created for this contact 
            //            // by another user in "On Behalf Of" mode
            //        }
            //};

            //FindResultsData queryResults = entityManager.Find(query);   //, true);
            //if (queryResults.Result != null && queryResults.Result.Count > 0)
            //    cart = (CartData)queryResults.Result[0];
            var comboManager = new ComboOrderManager(entityManager, partyId);
            comboManager.UpdatePricing();
            //string order = cartManager.Cart.CartId;
            cc.CartKey = cartManager.Cart.CartId;
            decimal c = 0;
            string invoicenum = "";
            foreach (var item in cartManager.Cart.ComboOrder.Invoices)
            {
                c += item.Balance.Amount;
                //Store one invoice number
                invoicenum = item.InvoiceNumber;
                cc.OrgId = item.FinancialEntity.FinancialEntityId;
                //log.Warn($"GetCart for {partyId} added Invoice #{invoicenum} for ${item.Balance.Amount}");
            }
            //ComboOrderData co = cartManager.Cart.ComboOrder;

            cc.InvoiceNumber = invoicenum;
            cc.Amount = c.ToString();
            cc.UserId = cartManager.UserId;

            return cc;
        }


        protected void BtnProcessIniMIS_Click(object sender, EventArgs e)
        {
            //backup();
            //SubmitCartOrder();
            
        }

        protected void BtnPay_Click(object sender, EventArgs e)
        {

            CustomCart cc = new CustomCart();
            cc = GetCart();
            //Check to see if an item in the ta_GovPay_Transactions table has been processed.

            PartyData party = GetParty();
            string imisid = party.Id;
            AddressData partyAddress = party.GetPreferredAddress("default").Address;   // "default", "bill", "ship", "mail"
            String paymentTransactionId = BusinessObject.InsertInvoice(imisid, cc);

            string govPayMode = WebConfigurationManager.AppSettings["GovPayMode"];
            string govPayRedirect = WebConfigurationManager.AppSettings["GovPayRedirect"] + $"?imisid={imisid}&sessionkey={this.SessionKey}"; // + "/" target=/"_parent\"";
            this.OrderConfirmationUrl = WebConfigurationManager.AppSettings["OrderConfirmationUrl"] + $"?imisid={imisid}&sessionkey={this.SessionKey}"; 
            string GovPayPostPath = null;
            string GovPayClose = WebConfigurationManager.AppSettings["GovPayClose"] + $"?imisid={imisid}&sessionkey={this.SessionKey}";   
            
            //log.Warn($"{Request.Url.Scheme + "://" + Request.Url.Host + Request.ApplicationPath}" + $"/info/GovPayClose.html?imisid={imisid}&sessionkey={this.SessionKey}");

            string dataStr = ((GovPayCommon)base.ContentItem).OrgArkConnectionData;
            List<Dictionary<string, string>> dict = AtomData.GetDataFromString(dataStr);
            List<OrgArkConnection> data = OrgArkConnection.GetOrgArkData(dict);
            OrgArkConnection conn = data.Where(x => x.OrgName.Equals(cc.OrgId)).FirstOrDefault();
            string message = $"imisId = {imisid}, transnum = {paymentTransactionId}, amount = {cc.Amount}\n{party.Name}\n{partyAddress.AddressLines.FirstOrDefault()}\n{partyAddress.CityName}, {partyAddress.CountrySubEntityCode} {partyAddress.PostalCode}\n{party.Phone}\n{party.Email}";
            log.Warn(message);
            //log.Warn($"backUrl = {govPayRedirect}, \nreturnUrl = {GovPayPostPath}, \nexitUrl = {this.OrderConfirmationUrl}");

            if (govPayMode == "test")
            {
                //org.ark.dev.PaymentService ps = new org.ark.dev.PaymentService();
                using (org.ark.devweb.SessionService ss = new org.ark.devweb.SessionService())
                {
                    org.ark.devweb.Session s = new org.ark.devweb.Session
                    {
                        //test
                        ////s.affiliateHashId = "f87cb5fa5d096ce2988d93a9f1cfa40f";
                        //affiliateHashId = "2382938749283749",
                        affiliateHashId = conn.TestHashId,
                        amount = cc.Amount,
                        serviceId = conn.ServiceId,
                        vendorId = conn.VendorId,
                        payBy = "!s",   // Allowed values: 'c' (Credit Card), 'e’ (E-Check), ‘s’ (Subscriber), or '!c', '!e', ‘!s’ to exclude a given payment method.
                        text = $"{govPayMode} - Please double-check that your cart is empty at {govPayRedirect} to confirm that payment was processed!",
                        backUrl = GovPayClose, // govPayRedirect,   // URL to return to if user clicks back button
                        exitUrl = GovPayClose,   // URL to return the user to when payment is complete.
                        returnUrl = GovPayPostPath,  //govPayRedirect, // URL to which payment data will POST when payment is completed; Not dependent on clicking the “Exit” button.
                        transnum = paymentTransactionId,
                        appId = imisid,
                        name = party.Name,
                        address = partyAddress.AddressLines.FirstOrDefault(),
                        city = partyAddress.CityName,
                        state = partyAddress.CountrySubEntityCode,
                        zipcode = partyAddress.PostalCode,
                        phone = party.Phone,
                        email = party.Email
                    };
                    GovPay.org.ark.devweb.Result result = new org.ark.devweb.Result();
                    result = ss.getSessionId(s);
                    using (RadWindowManager windowManager = new RadWindowManager())
                    {
                        RadWindow window1 = new RadWindow
                        {
                            // Set the window properties   
                            NavigateUrl = "https://uat.ark.org/govpay/app?vendor_id=" + conn.VendorId + "&service_id=" + conn.ServiceId + "&ws_session_id=" + result.sessionNumber,
                            ID = "RadWindow1",
                            Width = 850,
                            Height = 600,
                            Modal = true,
                            VisibleStatusbar = false,
                            VisibleTitlebar = false,
                            AutoSize = true,
                            VisibleOnPageLoad = true, // Set this property to True for showing window from code                           
                        };
                        windowManager.Windows.Add(window1);
                        iframeDiv.Controls.Add(window1);
                        //Response.Redirect(window1.NavigateUrl); 
                        // "https://uat.ark.org/govpay/app?vendor_id=" + conn.VendorId+ "&service_id=" + conn.ServiceId +"&ws_session_id=" + result.sessionNumber);
                    }
                }
            }
            else if (govPayMode == "prod")
            {
                //org.ark.PaymentService ps = new org.ark.PaymentService();
                using (org.ark.www.SessionService ss = new org.ark.www.SessionService())
                {
                    org.ark.www.Session s = new org.ark.www.Session
                    {
                        //prod
                        //s.affiliateHashId = "4a8424b36917257ce201587a6ffab9c7";
                        affiliateHashId = conn.ProdHashId,
                        amount = cc.Amount,
                        serviceId = conn.ServiceId,
                        vendorId = conn.VendorId,
                        payBy = "!s",   // Allowed values: 'c' (Credit Card), 'e’ (E-Check), ‘s’ (Subscriber), or '!c', '!e', ‘!s’ if you want to exclude a given payment method.
                        text = $"Please double-check that your cart is empty at {govPayRedirect} to confirm that payment was processed!",
                        backUrl = GovPayClose,   // URL to return to if user clicks back button
                        exitUrl = GovPayClose,   // URL to return the user to when payment is complete.
                        returnUrl = GovPayPostPath,  //govPayRedirect, // URL to which payment data will POST when payment is completed; Not dependent on clicking the “Exit” button.
                        transnum = paymentTransactionId,
                        appId = imisid,
                        name = party.Name,
                        address = partyAddress.AddressLines.FirstOrDefault(),
                        city = partyAddress.CityName,
                        state = partyAddress.CountrySubEntityCode,
                        zipcode = partyAddress.PostalCode,
                        phone = party.Phone,
                        email = party.Email
                    };
                    GovPay.org.ark.www.Result result = new org.ark.www.Result();
                    result = ss.getSessionId(s);
                    using (RadWindowManager windowManager = new RadWindowManager())
                    {
                        RadWindow window1 = new RadWindow
                        {
                            // Set the window properties   
                            NavigateUrl = "https://www.argovpay.com/govpay/app?vendor_id=" + conn.VendorId + "&service_id=" + conn.ServiceId + "&ws_session_id=" + result.sessionNumber,
                            ID = "RadWindow1",
                            Width = 850,
                            Height = 600,
                            Modal = true,
                            VisibleStatusbar = false,
                            VisibleTitlebar = false,
                            AutoSize = true,
                            VisibleOnPageLoad = true // Set this property to True for showing window from code   
                        };

                        windowManager.Windows.Add(window1);
                        iframeDiv.Controls.Add(window1);
                        //Response.Redirect(window1.NavigateUrl);
                        // "https://www.argovpay.com/govpay/app?vendor_id=" + conn.VendorId + "&service_id=" + conn.ServiceId + "&ws_session_id=" + result.sessionNumber);
                    }
                }

            }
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

        public void SetiMISPayment(string GovPayOrderID, string partyId = null)
        {
            EntityManager em = new EntityManager();

            //EntityManager entityManager = new EntityManager();
            //MembershipManager membershipManager = new MembershipManager(entityManager);
            //if (string.IsNullOrEmpty(partyId)) { partyId = membershipManager.CurrentUser.Party.PartyId; }
            PartyData party = GetParty(partyId);    // membershipManager.FindPartyByPartyId(partyId);
            string customerId = party?.Id;

            //// create an instance of the EntityManager
            //var em = AsiMSTest.AsiMSTestBase.GetEntityManager();

            // Create the order
            ComboOrderData comboOrder = new ComboOrderData { Invoices = new InvoiceSummaryDataCollection() };
            OrderData order = comboOrder.Order = new OrderData();

            CustomerPartyData customer = new CustomerPartyData { PartyId=customerId, Party=party };
            order.SoldToCustomerParty = customer; // Set the order customer

            // Pay invoice example
            // Find the invoice
            QueryData q = new QueryData("InvoiceSummary");
            q.AddCriteria(CriteriaData.Equal("BillToPartyId", customerId));
            q.AddCriteria(CriteriaData.GreaterThan("Balance", "0"));
            //LPM12/02/2019 q.AddCriteria(CriteriaData.Equal("InvoiceType", InvoiceTypeData.Standard.ToString()));
            q.AddCriteria(CriteriaData.Contains("InvoiceType", "SubscriptionBilling"));    // InvoiceTypeData.SubscriptionBilling.ToString()));
            FindResultsData r = em.Find(q);
            decimal invoiceAmount = 0;

            CartManager localCartManager = new CartManager(em, customerId);
            ComboOrderManager comboOrderManager = new ComboOrderManager(em, localCartManager.Cart.ComboOrder);
            log.Warn($"Looping through {r.Result.Count} Invoices...");
            int ctr = 0;
            foreach (InvoiceSummaryData invoice in r.Result)
            {

                //NOTE: If these lines are NOT commented out, the payment ends up double-posted comboOrder.Invoices.Add(invoice);
                //NOTE: If these lines are NOT commented out, the payment ends up double-posted cartManager.AddInvoice(invoice);
                InvoiceLineDataCollection invoicestuff = comboOrderManager.GetInvoiceLines(invoice.InvoiceId);
                string message = $"comboOrderManager.GetInvoiceLines Adding Invoice #{invoice.InvoiceId} ({(1+ctr++)} of {r.Result.Count} invoices) for {invoice.Description} {invoice.Balance.Amount} totals from comboOrder";
                log.Warn(message);

                foreach (InvoiceLineData linda in invoicestuff)
                {
                    log.Warn($"Invoice Line Item {linda.Item.ItemId} Name: {linda.Item.Name}, {linda.Balance} ");
                }
                invoiceAmount += invoice.Balance.Amount;

                // Cash example
                RemittanceData cashPayment = new RemittanceData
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
                ValidateResultsData results = this.SubmitCartOrder();
                BusinessObject.UpdateCustomerReference(customerId, GovPayOrderID);
                log.Warn($"ProcessSubmitResults with GovPayOrderID {GovPayOrderID} for customer ID {customerId}, results.IsValid {results.IsValid}");
                this.ProcessSubmitResults(results);
            }
            log.Warn($"Finished Looping through {r.Result.Count} Invoices...");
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

        [ExcludeFromCodeCoverage]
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
        private string RedirectToConfirmation()
        {
            //string navigateUrl;
            this.OrderConfirmationUrl = WebConfigurationManager.AppSettings["OrderConfirmationUrl"].Trim();
            //if (string.IsNullOrEmpty(this.OrderConfirmationUrl))
            //{
            //    return "Your order has been received, but no order confirmation can be displayed at this time.";
            //}
            //if (this.OrderConfirmationUrl.StartsWith("@", StringComparison.CurrentCulture) || this.OrderConfirmationUrl.StartsWith("$", StringComparison.CurrentCulture))
            //{
            //    navigateUrl = Asi.Business.ContentManagement.Content.GetFromDocument(Asi.Business.Common.DocumentController.Document(Asi.Business.Common.DocumentSystem.DocumentKeyByPath(this.OrderConfirmationUrl))).GetNavigateUrl();
            //}
            //else
            //{
            //    navigateUrl = this.OrderConfirmationUrl;
            //}
            //if (string.IsNullOrEmpty(navigateUrl))
            //{
            //    return "Your order has been received, but no order confirmation can be displayed at this time.";
            //}
            //SHEILA ORIG
            //Page.ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href = '" + Request.ApplicationPath + "/Order_Confirmation'; </script>");
            // JMD - INSERTED LINK TO ACTUAL CONFIRMATION PAGE, BYPASS DNS IF IN PLAY
            Page.ClientScript.RegisterStartupScript(GetType(), "Load", $"<script type='text/javascript'>window.parent.location.href = '{this.OrderConfirmationUrl}?sessionkey={this.SessionKey}'; </script>");

            // string appPath = Request.ApplicationPath + "/Order_Confirmation.aspx";
            //string appPath = WebConfigurationManager.AppSettings["OrderConfirmationUrl"];
            //Server.Transfer(appPath, true);
            //base.Response.Redirect(navigateUrl, true);
            //base.Response.Redirect(appPath, true);
            return null;
        }
        private CartData Cart
        {
            get
            {
                return this.CartManager.Cart;
            }
        }
        private CartManager CartManager
        {
            get
            {
                return (this.cartManager ?? (this.cartManager = new CartManager(this.EntityManager, SecurityHelper.GetSelectedImisId(base.Request))));
            }
        }
        private ValidateResultsData SubmitCartOrder()
        {
           
            if (!this.ValidateOtherControls())
            {
                return null;
            }
            ValidateResultsData data = this.CartManager.ValidateCart();
            //log.Warn($"SubmitCartOrder CartManager.ValidateCart(), data.IsValid = {data.IsValid}");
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
                                //log.Warn($"SubmitCartOrder Invoice Amount added ${data4.Balance.Amount}");
                            }
                        }
                        data3.Amount = new MonetaryAmountData(amount, comboOrder.Order.OrderTotal.GetValueOrDefault().Currency);
                    }
                }
                data = this.CartManager.SubmitCart();
                //log.Warn($"SubmitCartOrder CartManager.SubmitCart() for {this.CartManager.Cart.UserId}, data.IsValid = {data.IsValid}");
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
   
        protected String SetTLSProtocol()
        {
            //if (Enum.TryParse("Tls11", out flag))
            //    ServicePointManager.SecurityProtocol |= flag;
            if (System.Enum.TryParse("Tls12", out System.Net.SecurityProtocolType flag))
                System.Net.ServicePointManager.SecurityProtocol |= flag;

            return ($"Enabled Protocols: {System.Net.ServicePointManager.SecurityProtocol}");
        }

        protected override void OnLoad(EventArgs e)
        {
            this.EnsureChildControls();
            base.OnLoad(e);

            BtnPay.Enabled = false;
        }

    }
    #endregion

    #region Static Methods
    #endregion
}
