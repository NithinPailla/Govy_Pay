<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GovPayExit.aspx.cs" Inherits="GovPay.GovPayExit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register TagPrefix="asiweb" Assembly="Asi.Web" Namespace="Asi.Web.UI.WebControls" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
        <title>GovPay Session Complete</title>
        <script type="text/javascript">
            function closeGovPayWindow() {
                setTimeout(function () { window.parent.location.reload() }, 5000);
                govPayRadWindow = parent.GetRadWindowManager();
                govPayActiveWin = govPayRadWindow.getActiveWindow();
                govPayActiveWin.Close();
            }
        </script>
    </head>
    <body onload="closeGovPayWindow();">
        <form id="form1" runat="server">
            <div>
            </div>
        </form>
    </body>
</html>
