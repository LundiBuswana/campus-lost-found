<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebForms_Campus_Lost_Found.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Welcome to Campus Lost &amp; Found</h2>
    <%-- This is my short description of the app, which the brief asks for --%>
    <p>Lost something on campus, or found something that is not yours?
       Browse the items that have been handed in, or add an item you found
       so its owner can claim it. Admins can mark items as claimed and
       remove old ones.</p>
</asp:Content>
