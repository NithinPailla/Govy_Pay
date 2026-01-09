<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GovPayDisplay.ascx.cs" Inherits="GovPay.GovPayDisplay" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register TagPrefix="asiweb" Assembly="Asi.Web" Namespace="Asi.Web.UI.WebControls" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:PlaceHolder ID="iframeDiv" runat="server"/>
<br />
<asp:Button ID="BtnProcessIniMIS" runat="server" onclick="BtnProcessIniMIS_Click" Text="Process in iMIS" Visible="False" />
<asiweb:StyledButton runat="server" ID="BtnPay" OnClick="BtnPay_Click" Text="Pay via GovPay"/>
