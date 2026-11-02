<%@ Page Title="Manage Items" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="ManageItems.aspx.cs" Inherits="WebForms_Campus_Lost_Found.Admin.ManageItems" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="page-title">Manage Items</h2>
    <p class="page-intro">Check the owner's proof in person first. Then choose the item, type their name and mark it as claimed. You can also delete old items.</p>

    <%-- I show a success or error message here after each action --%>
    <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>

    <%-- Box 1: the list of all items. It only shows data, it has no buttons. --%>
    <div class="panel">
        <h3>All items</h3>
        <div class="table-wrap">
            <asp:GridView ID="gvItems" OnRowDataBound="gvItems_RowDataBound" runat="server" AutoGenerateColumns="False"
                CssClass="data-table" GridLines="None"
                EmptyDataText="There are no items in the database.">
                <Columns>
                    <asp:BoundField DataField="ItemID" HeaderText="ID" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item" />
                    <asp:BoundField DataField="Category" HeaderText="Category" />
                    <asp:BoundField DataField="LocationFound" HeaderText="Found at" />
                    <asp:BoundField DataField="DateFound" HeaderText="Date found"
                        DataFormatString="{0:dd MMM yyyy}" HtmlEncode="false" />
                    <asp:BoundField DataField="Claimed" HeaderText="Claimed" />
                    <asp:BoundField DataField="ClaimentName" HeaderText="Claimed by" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <%-- Box 2: the admin picks an item here, then claims it or deletes it --%>
    <div class="panel">
        <h3>Update an item</h3>

        <div class="form-group">
            <label for="<%= ddlItems.ClientID %>">Item</label>
            <asp:DropDownList ID="ddlItems" runat="server" CssClass="form-control"></asp:DropDownList>
        </div>

        <div class="form-group">
            <label for="<%= txtClaimant.ClientID %>">Claimant name (needed to mark as claimed)</label>
            <asp:TextBox ID="txtClaimant" runat="server" CssClass="form-control"
                MaxLength="100" placeholder="Name of the owner"></asp:TextBox>
        </div>

        <asp:Button ID="btnClaim" runat="server" Text="Mark claimed" CssClass="btn-primary" OnClick="btnClaim_Click" />
        <%-- The browser asks "are you sure?" first. If the admin clicks Cancel, nothing is sent. --%>
        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn-danger"
            OnClick="btnDelete_Click" OnClientClick="return confirm('Delete this item permanently?');" />
    </div>
</asp:Content>