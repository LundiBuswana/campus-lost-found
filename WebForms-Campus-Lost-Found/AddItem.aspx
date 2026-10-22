<%@ Page Title="Add an Item" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="AddItem.aspx.cs" Inherits="WebForms_Campus_Lost_Found.AddItem" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="page-title">Add an Item</h2>
    <p class="page-intro">Did you find something? Fill in the details below and hand the item in at the lost-property desk.</p>

    <%-- I show a success or error message here after the button is clicked --%>
    <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>

    <div class="panel">
        <div class="form-group">
            <label for="<%= txtName.ClientID %>">Item name</label>
            <asp:TextBox ID="txtName" runat="server" placeholder="Enter the item name.." CssClass="form-control" MaxLength="100"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
                ErrorMessage="Please enter the item name." CssClass="field-error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>

        <div class="form-group">
            <label for="<%= txtDescription.ClientID %>">Description</label>
            <asp:TextBox ID="txtDescription" placeholder="Please describe the item in few details i.e: Black Sonny Headphones with a scrach on the Left side" runat="server" CssClass="form-control"
                TextMode="MultiLine" Rows="4"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription"
                ErrorMessage="Please describe the item." CssClass="field-error" Display="Dynamic"></asp:RequiredFieldValidator>
            <%-- This one stops very long text, because my database field has a limit --%>
            <asp:RegularExpressionValidator ID="revDescription" runat="server" ControlToValidate="txtDescription"
                ValidationExpression="^[\s\S]{0,500}$" ErrorMessage="The description must be 500 characters or fewer."
                CssClass="field-error" Display="Dynamic"></asp:RegularExpressionValidator>
        </div>

        <div class="form-group">
            <label for="<%= ddlCategory.ClientID %>">Category</label>
            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control">
                <asp:ListItem Value="" Text="-- Select a category --"></asp:ListItem>
                <asp:ListItem>Electronics</asp:ListItem>
                <asp:ListItem>Clothing</asp:ListItem>
                <asp:ListItem>Stationery</asp:ListItem>
                <asp:ListItem>Books</asp:ListItem>
                <asp:ListItem>Bags</asp:ListItem>
                <asp:ListItem>Other</asp:ListItem>
            </asp:DropDownList>
            <%-- InitialValue="" means the first "-- Select --" option does not count as a choice --%>
            <asp:RequiredFieldValidator ID="rfvCategory" runat="server" ControlToValidate="ddlCategory"
                InitialValue="" ErrorMessage="Please choose a category." CssClass="field-error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>

        <div class="form-group">
            <label for="<%= txtLocation.ClientID %>">Location found</label>
            <asp:TextBox ID="txtLocation" placeholder="Enter the name/location of a place where you have found the item" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="txtLocation"
                ErrorMessage="Please enter where you found it." CssClass="field-error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>

        <div class="form-group">
            <label for="<%= txtDateFound.ClientID %>">Date found</label>
            <asp:TextBox ID="txtDateFound" placeholder="Select the date when you have found the item" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvDateFound" runat="server" ControlToValidate="txtDateFound"
                ErrorMessage="Please choose the date you found it." CssClass="field-error" Display="Dynamic"></asp:RequiredFieldValidator>
        </div>

        <asp:Button ID="btnAdd" runat="server" Text="Add item" CssClass="btn-primary" OnClick="btnAdd_Click" />
    </div>
</asp:Content>