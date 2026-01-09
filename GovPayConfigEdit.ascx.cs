using Asi.Web.UI.WebControls;
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace GovPay
{
    public partial class GovPayConfigEdit : iPartEditBase
    {
        protected SmartControl OrderConfirmationUrl;

        /// <summary>
        /// Name of atom component that this control will bind to.
        /// </summary>
        public override string AtomComponentName
        {
            get
            {                
                return "GovPay";
            }
        }
        protected void RadGrid1_InsertCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            GridEditFormInsertItem item = e.Item as GridEditFormInsertItem;
            RadTextBox txtOrgName = item.FindControl("txtOrgName") as RadTextBox;
            RadTextBox txtVendorId = item.FindControl("txtVendorId") as RadTextBox;
            RadTextBox txtServiceId = item.FindControl("txtServiceId") as RadTextBox;
            RadTextBox txtTestHash = item.FindControl("txtTestHash") as RadTextBox;
            RadTextBox txtProdHash = item.FindControl("txtProdHash") as RadTextBox;
            string dataStr = ((GovPayCommon)base.ContentItem).OrgArkConnectionData;
            List<Dictionary<string, string>> dict = AtomData.GetDataFromString(dataStr);
            List<OrgArkConnection> data = OrgArkConnection.GetOrgArkData(dict);
            OrgArkConnection nConn = new OrgArkConnection
            {
                Seqn = data.Count + 1,
                OrgName = txtOrgName.Text,
                VendorId = txtVendorId.Text,
                ServiceId = txtServiceId.Text,
                TestHashId = txtTestHash.Text,
                ProdHashId = txtProdHash.Text
            };
            data.Add(nConn);
            ((GovPayCommon)base.ContentItem).OrgArkConnectionData = OrgArkConnection.GetAtomData(data);
            Asi.Atom.AtomProperty ap = new Asi.Atom.AtomProperty
            {
                Value = OrgArkConnection.GetAtomData(data),
                Name = "OrgArkConnectionData"
            };
            ((GovPayCommon)base.ContentItem).ConfigureAtomProperty(ap);
            base.IsDirty = true;
        }


        protected void RadGrid1_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
            {
              
            }
        }

        protected void RadGrid1_DeleteCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            HiddenField f = (HiddenField)e.Item.FindControl("Seqn");
            string ID = f.Value.ToString();
            string dataStr = ((GovPayCommon)base.ContentItem).OrgArkConnectionData;
            List<Dictionary<string, string>> dict = AtomData.GetDataFromString(dataStr);
            List<OrgArkConnection> data = OrgArkConnection.GetOrgArkData(dict);
            foreach (OrgArkConnection img in data)
            {
                if (img.Seqn == Convert.ToInt32(ID))
                {
                    data.Remove(img);
                    break;
                }
            }
            ((GovPayCommon)base.ContentItem).OrgArkConnectionData = OrgArkConnection.GetAtomData(data);
            Asi.Atom.AtomProperty ap = new Asi.Atom.AtomProperty
            {
                Value = OrgArkConnection.GetAtomData(data),
                Name = "OrgArkConnectionData"
            };
            ((GovPayCommon)base.ContentItem).ConfigureAtomProperty(ap);
            base.IsDirty = true;
            //RadGrid1.DataSource = data;
            //RadGrid1.DataBind();
        }

        protected void RadGrid1_UpdateCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {
            string dataStr = ((GovPayCommon)base.ContentItem).OrgArkConnectionData;
            List<Dictionary<string, string>> dict = AtomData.GetDataFromString(dataStr);
            List<OrgArkConnection> data = OrgArkConnection.GetOrgArkData(dict);
            GridEditableItem item = e.Item as GridEditableItem;
            RadTextBox txtOrgName = item.FindControl("txtOrgName") as RadTextBox;
            RadTextBox txtVendorId = item.FindControl("txtVendorId") as RadTextBox;
            RadTextBox txtServiceId = item.FindControl("txtServiceId") as RadTextBox;
            RadTextBox txtTestHash = item.FindControl("txtTestHash") as RadTextBox;
            RadTextBox txtProdHash = item.FindControl("txtProdHash") as RadTextBox;
            HiddenField seqnField = item.FindControl("Seqn") as HiddenField;
            for (int i = 0; i < data.Count; i++)
            {
                OrgArkConnection sImg = data[i];
                if (sImg.Seqn == Convert.ToInt32(seqnField.Value))
                {
                    sImg.OrgName = txtOrgName.Text;
                    sImg.VendorId = txtVendorId.Text;
                    sImg.ServiceId = txtServiceId.Text;
                    sImg.TestHashId = txtTestHash.Text;
                    sImg.ProdHashId = txtProdHash.Text;
                }
            }
            ((GovPayCommon)base.ContentItem).OrgArkConnectionData = OrgArkConnection.GetAtomData(data);
            Asi.Atom.AtomProperty ap = new Asi.Atom.AtomProperty
            {
                Value = OrgArkConnection.GetAtomData(data),
                Name = "OrgArkConnectionData"
            };
            ((GovPayCommon)base.ContentItem).ConfigureAtomProperty(ap);
            base.IsDirty = true;
        }

        protected void RadGrid1_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            string dataStr = ((GovPayCommon)base.ContentItem).OrgArkConnectionData;
            List<Dictionary<string, string>> dict = AtomData.GetDataFromString(dataStr);
            List<OrgArkConnection> data = OrgArkConnection.GetOrgArkData(dict);
            RadGrid1.DataSource = data;
        }
        protected void RadGrid1_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.EditCommandName)
            {
                e.Item.OwnerTableView.EditFormSettings.CaptionDataField = "OrgName";
                e.Item.OwnerTableView.EditFormSettings.CaptionFormatString = "Edit Details for {0}";
                
            }
            else if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                //CaptionDataField cannot be set for an InsertForm since its a general form  
                e.Item.OwnerTableView.EditFormSettings.CaptionFormatString = "Add New Organization";
                e.Item.OwnerTableView.Rebind();
            }
        }

    }
}