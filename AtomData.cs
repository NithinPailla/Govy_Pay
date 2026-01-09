using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GovPay
{
    public class AtomData
    {
        public AtomData() { }
        public static List<Dictionary<string, string>> GetDataFromString(string input)
        {
            List<Dictionary<string, string>> data = new List<Dictionary<string, string>>();
            if (input != null && input.Length > 0)
            {
                string[] rows = input.Split(new char[] { '^' });
                foreach (string row in rows)
                {
                    Dictionary<string, string> d = new Dictionary<string, string>();
                    string[] rowdata = row.Split(new char[] { '|' });
                    foreach (string pair in rowdata)
                    {
                        string[] values = pair.Split(new char[] { '~' });
                        d.Add(values[0], values[1]);
                    }
                    data.Add(d);
                }
            }
            return data;
        }
        public static string MakeAtomRow(Dictionary<string, string> input)
        {
            StringBuilder str1 = new StringBuilder();
            for (int i = 0; i < input.Count; i++)
            {
                if (i > 0)
                    str1.Append("|");
                str1.Append(input.Keys.ElementAt(i) + "~" + input.Values.ElementAt(i));
            }
            return str1.ToString();
        }
        public static string MakeAtomDataSet(List<string> rows)
        {
            StringBuilder str = new StringBuilder();
            for (int i = 0; i < rows.Count(); i++)
            {
                if (i > 0)
                    str.Append("^");
                str.Append(rows[i].ToString());
            }
            return str.ToString();
        }
    }
}