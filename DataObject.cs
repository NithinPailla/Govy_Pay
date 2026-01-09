using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace GovPay
{
    public class DataObject
    {
       
        public static DataTable GetDataTable(String StoredProcedure, SqlParameter[] paramArray)
        {
            DataTable retDS = new DataTable();

            using (SqlConnection myConnection = new SqlConnection())
            {
                try
                {
                    myConnection.ConnectionString = ConfigurationManager.ConnectionStrings["DataSource.iMIS.Connection"].ConnectionString;
                    myConnection.Open();
                }

                catch (Exception)
                {
                    if (myConnection.State != ConnectionState.Closed) myConnection.Close();
                    myConnection.ConnectionString = ConfigurationManager.ConnectionStrings["DataSource.iMIS.Connection"].ConnectionString + "Pooling=false;Connect Timeout=60;";
                    myConnection.Open();
                }

                using (SqlCommand cmd = myConnection.CreateCommand())
                {
                    //DataTable dstOTSCache = new DataTable();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = StoredProcedure;

                    foreach (SqlParameter param in paramArray)
                    {
                        if (param != null) cmd.Parameters.Add(param);
                    }

                    using (SqlDataAdapter dadOTS = new SqlDataAdapter
                    {
                        SelectCommand = cmd
                    })
                    {
                        dadOTS.Fill(retDS);
                    }
                    myConnection.Close();
                }
            }
            return retDS;
        }
        public static void NonQuery(String _SQLStatement, SqlParameter[] paramArray)
        {
            String connectionString= ConfigurationManager.ConnectionStrings["DataSource.iMIS.Connection"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = _SQLStatement;
                    foreach (SqlParameter param in paramArray)
                    {
                        if (param != null) cmd.Parameters.Add(param);
                    }
                    SqlDataAdapter dadOTS = new SqlDataAdapter();
                    cmd.ExecuteNonQuery();
                    dadOTS.Dispose();
                    cmd.Dispose();
                    con.Close();
                    con.Dispose();
                }
            }
        }
        public static DataTable GetDataTable(String StoredProcedure)
        {
            DataTable retDS = new DataTable();

            using (SqlConnection myConnection = new SqlConnection())
            {
                try
                {
                    myConnection.ConnectionString = ConfigurationManager.ConnectionStrings["DataSource.iMIS.Connection"].ConnectionString;
                    myConnection.Open();
                }

                catch (Exception)
                {
                    if (myConnection.State != ConnectionState.Closed) myConnection.Close();
                    myConnection.ConnectionString = ConfigurationManager.ConnectionStrings["DataSource.iMIS.Connection"].ConnectionString + "Pooling=false;Connect Timeout=60;";
                    myConnection.Open();
                }

                using (SqlCommand cmd = myConnection.CreateCommand())
                {

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = StoredProcedure;


                    using (SqlDataAdapter dadOTS = new SqlDataAdapter
                    {
                        SelectCommand = cmd
                    })
                    {
                        dadOTS.Fill(retDS);
                    }
                    myConnection.Close();
                }
            }
            return retDS;
        }
        public static string NonQuery(String _SQLStatement, String connectionString)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = _SQLStatement;

                    cmd.ExecuteNonQuery();

                    cmd.Dispose();
                    con.Close();
                    con.Dispose();
                }
            }
            return "";
        }
       

        public static DataTable GetSplitComboPricing(string productCode, int surveyParticipantTypeId, string discountType)
        {
            DataTable dtComboPricing;
            SqlParameter[] myParams = new SqlParameter[3];
            myParams[0] = new SqlParameter("@PRODUCTCODE", SqlDbType.VarChar, 50)
            {
                Value = productCode
            };
            myParams[1] = new SqlParameter("@SURVEYPARTICIPANTTYPEID", SqlDbType.Int)
            {
                Value = surveyParticipantTypeId
            };
            myParams[2] = new SqlParameter("@DISCOUNTTYPE", SqlDbType.VarChar, 50)
            {
                Value = discountType
            };
            dtComboPricing = GetDataTable("pa_GetSplitComboPricing", myParams);
            return dtComboPricing;
        }

        public static DataTable GetProductCodesForDiscount(string discountType)
        {
            DataTable dtProductCode;
            SqlParameter[] myParams = new SqlParameter[1];
            myParams[0] = new SqlParameter("@DISCOUNTTYPE", SqlDbType.VarChar, 50)
            {
                Value = discountType
            };
            dtProductCode = GetDataTable("pa_GetProductCodesForDiscount", myParams);
            return dtProductCode;
        }
        public static DataTable GetOrderNumberByBTID(string btId, string productCode)
        {
            DataTable dtOrder;
            SqlParameter[] myParams = new SqlParameter[2];
            myParams[0] = new SqlParameter("@BT_ID", SqlDbType.VarChar, 20)
            {
                Value = btId
            };
            myParams[1] = new SqlParameter("@PRODUCT_CODE", SqlDbType.VarChar, 20)
            {
                Value = productCode
            };
            dtOrder = GetDataTable("pa_GetOrderNumberByBTID", myParams);
            return dtOrder;
        }

        public static DataTable GetPurchaseOptionsTables()
        {
            DataTable dtTables;
            dtTables = GetDataTable("pa_PurchaseOptionsGetTables");
            return dtTables;
        }

        public static DataTable PurchaseOptionsGetSurveyProducts(string id, string instId, int surveyParticipantTypeId, string prodCode, string year)
        {
            DataTable dtSurveyProducts;
            SqlParameter[] myParams = new SqlParameter[5];
            myParams[0] = new SqlParameter("@ID", SqlDbType.VarChar, 20)
            {
                Value = id
            };
            myParams[1] = new SqlParameter("@INSTID", SqlDbType.VarChar, 20)
            {
                Value = instId
            };
            myParams[2] = new SqlParameter("@SurveyParticipantTypeID", SqlDbType.Int)
            {
                Value = surveyParticipantTypeId
            };
            myParams[3] = new SqlParameter("@PRODCODE", SqlDbType.VarChar, 20)
            {
                Value = prodCode
            };
            myParams[4] = new SqlParameter("@YEAR", SqlDbType.VarChar, 20)
            {
                Value = year
            };
            dtSurveyProducts = GetDataTable("pa_PurchaseOptionsGetSurveyProducts", myParams);
            return dtSurveyProducts;
        }
        public static int InsertInvoice(string partyId, CustomCart cart)
        {
            SqlParameter[] myParams = new SqlParameter[4];
            myParams[0] = new SqlParameter("@PartyId", SqlDbType.VarChar, 10)
            {
                Value = partyId
            };
            myParams[1] = new SqlParameter("@Amount", SqlDbType.Money)
            {
                Value = cart.Amount
            };
            myParams[2] = new SqlParameter("@OrgId", SqlDbType.VarChar, 10)
            {
                Value = cart.OrgId
            };
            myParams[3] = new SqlParameter("@PaymentTransactionID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            DataTable dtGovPayOrderId = GetDataTable("pa_GovPay_InsertInvoice", myParams);
            return Convert.ToInt32(myParams[3].Value);
        }

        public static DataTable GetUnPaidPaymentTransactionID(string partyId)
        {
            SqlParameter[] myParams = new SqlParameter[1];
            myParams[0] = new SqlParameter("@PartyId", SqlDbType.VarChar, 10)
            {
                Value = partyId
            };
            DataTable dtUnPaidPaymentTransactionID = GetDataTable("pa_GovPay_GetUnPaidPaymentTransactionID", myParams);
            return dtUnPaidPaymentTransactionID;
        }

        public static void InsertGovPayOrderID(string PaymentTransactionID, string GovPayOrderID)
        {
            
            SqlParameter[] myParams = new SqlParameter[2];
            myParams[0] = new SqlParameter("@PaymentTransactionID", SqlDbType.Int)
            {
                Value = PaymentTransactionID
            };
            myParams[1] = new SqlParameter("@GovPayOrderID", SqlDbType.VarChar, 50)
            {
                Value = GovPayOrderID
            };
            NonQuery("pa_GovPay_InsertGovPayOrderID", myParams);

        }

        public static void UpdateCustomerReference(string BT_ID, string CUSTOMER_REFERENCE)
        {
            
            SqlParameter[] myParams = new SqlParameter[2];
            myParams[0] = new SqlParameter("@BT_ID", SqlDbType.VarChar, 10)
            {
                Value = BT_ID
            };
            myParams[1] = new SqlParameter("@CUSTOMER_REFERENCE", SqlDbType.VarChar, 40)
            {
                Value = CUSTOMER_REFERENCE
            };
            NonQuery("pa_GovPay_UpdateTrans_CUSTOMER_REFERENCE", myParams);

        }
    
       
    }
}