using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace GovPay
{
    public class BusinessObject
    {
        public static string[] GetOpenTransPartyIds()
        {
            string sqlProc = "pa_GovPay_GetOpenTransPartyIds"; 
            // SELECT DISTINCT PartyId FROM dbo.ta_GovPay_Transactions where (CreatedDate BETWEEN DATEADD(day, -30, GETDATE()) AND GETDATE()) AND GovPayOrderID IS NULL";
            DataTable result = DataObject.GetDataTable(sqlProc);
            return result.Rows.OfType<DataRow>().Select(k => k[0].ToString()).ToArray();
         }
        public static string InsertInvoice(string partyId, CustomCart cart)
        {
            int result = DataObject.InsertInvoice(partyId, cart);
            String PaymentTransactionID = Convert.ToString(result);
            return PaymentTransactionID;
        }
        public static string GetUnPaidPaymentTransactionID(string partyId)
        {
            DataTable result = DataObject.GetUnPaidPaymentTransactionID(partyId);
            if (result.Rows.Count > 0)
                return result.Rows[0]["PaymentTransactionID"].ToString();
            else
                return "0";
        }
        public static string GetUnPaidPaymentOrgID(string partyId)
        {
            DataTable result = DataObject.GetUnPaidPaymentTransactionID(partyId);
            if (result.Rows.Count > 0)
                return result.Rows[0]["OrgId"].ToString();
            else
                return "0";
        }
        public static void InsertGovPayOrderID(string PaymentTransactionID, string GovPayOrderID)
        {
            DataObject.InsertGovPayOrderID(PaymentTransactionID, GovPayOrderID);
           
        }
        public static void UpdateCustomerReference(string BT_ID, string CUSTOMER_REFERENCE)
        {
            DataObject.UpdateCustomerReference(BT_ID, CUSTOMER_REFERENCE);
        }
    }
}