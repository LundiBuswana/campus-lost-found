<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebForms_Campus_Lost_Found.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="login-box">
        <h2 class="page-title">Admin Login</h2>
        <p class="page-intro">Only admins can mark items as claimed or delete them.</p>

        <div class="panel">
            <%-- I show this message only when the login fails --%>
            <asp:Label ID="lblMessage" runat="server" CssClass="alert-error" Visible="false"></asp:Label>

            <div class="form-group">
                <label for="<%= txtUsername.ClientID %>">Username</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvUsername" runat="server"
                    ControlToValidate="txtUsername" ErrorMessage="Please enter your username."
                    CssClass="field-error" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <div class="form-group">
                <label for="<%= txtPassword.ClientID %>">Password</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvPassword" runat="server"
                    ControlToValidate="txtPassword" ErrorMessage="Please enter your password."
                    CssClass="field-error" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <asp:Button ID="btnLogin" runat="server" Text="Log in" CssClass="btn-primary"
                OnClick="btnLogin_Click" />
        </div>
    </div>
</asp:Content>
