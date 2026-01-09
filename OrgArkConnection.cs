using System.Collections.Generic;

namespace GovPay
{
    public class OrgArkConnection
    {
        public int Seqn { get; set; }
        public string OrgName { get; set; }
        public string TestHashId { get; set; }
        public string ProdHashId { get; set; }
        public string VendorId { get; set; }
        public string ServiceId {get; set; }
        public static List<OrgArkConnection> GetOrgArkData(List<Dictionary<string, string>> atomData)
        {
            List<OrgArkConnection> data = new List<OrgArkConnection>();
            int seqnCounter = 1;
            foreach (Dictionary<string, string> row in atomData)
            {
                OrgArkConnection img = new OrgArkConnection();
                img.Seqn = seqnCounter;
                img.OrgName = row["OrgName"].ToString();
                img.TestHashId = row["TestHashId"].ToString();
                img.ProdHashId = row["ProdHashId"].ToString();
                img.VendorId = row["VendorId"].ToString();
                img.ServiceId = row["ServiceId"].ToString();
                data.Add(img);
                seqnCounter++;
            }
            return data;
        }
        public static string GetAtomData(List<OrgArkConnection> data)
        {
            List<string> rows = new List<string>();
            int seqnCounter = 1;
            foreach (OrgArkConnection img in data)
            {
                Dictionary<string, string> row = new Dictionary<string, string>();
                row.Add("Seqn", seqnCounter.ToString());
                row.Add("OrgName", img.OrgName);
                row.Add("TestHashId", img.TestHashId);
                row.Add("ProdHashId", img.ProdHashId);
                row.Add("VendorId", img.VendorId);
                row.Add("ServiceId", img.ServiceId);
                rows.Add(AtomData.MakeAtomRow(row));
                seqnCounter++;
            }
            return AtomData.MakeAtomDataSet(rows);
        }
    }
}