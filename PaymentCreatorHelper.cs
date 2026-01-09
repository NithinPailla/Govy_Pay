using Asi.Soa.ClientServices;
using Asi.Soa.Commerce.DataContracts;
using Asi.Soa.Core.DataContracts;


namespace GovPay
{
    public static class PaymentCreatorHelper
{
    // Fields
    private static EntityManager entityManager;

    public static PaymentMethodData GetPaymentMethodDataById(string paymentMethodId)
    {
        if (string.IsNullOrEmpty(paymentMethodId))
        {
            return null;
        }
        QueryData query = new QueryData("PaymentMethod");
        query.AddCriteria(CriteriaData.Equal("PaymentMethodId", paymentMethodId));
        FindResultsData data2 = EntityManager.Find(query);
        if ((data2 == null) || (data2.Result.Count == 0))
        {
            return null;
        }
        return (PaymentMethodData) data2.Result[0];
    }

    public static bool IsCscRequired(string paymentMethodId)
    {
        PaymentMethodData paymentMethodDataById = GetPaymentMethodDataById(paymentMethodId);
        if (paymentMethodDataById == null)
        {
            return false;
        }
        return paymentMethodDataById.CSCRequired;
    }

    public static bool IsIssueDateRequired(string paymentMethodId)
    {
        PaymentMethodData paymentMethodDataById = GetPaymentMethodDataById(paymentMethodId);
        if (paymentMethodDataById == null)
        {
            return false;
        }
        return paymentMethodDataById.IssueDateRequired;
    }

    public static bool IsIssueNumberRequired(string paymentMethodId)
    {
        PaymentMethodData paymentMethodDataById = GetPaymentMethodDataById(paymentMethodId);
        if (paymentMethodDataById == null)
        {
            return false;
        }
        return paymentMethodDataById.IssueNumberRequired;
    }

    // Properties
    public static EntityManager EntityManager
    {
        get
        {
            return (entityManager ?? (entityManager = new EntityManager()));
        }
    }

    public static bool IsImis15
    {
        get
        {
            return EntityManager.SystemSettings.ImisMajorVersion.Equals("15");
        }
    }
}

 

 

}