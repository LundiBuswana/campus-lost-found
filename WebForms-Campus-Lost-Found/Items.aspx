<%@ Page Title="View Found Items" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Items.aspx.cs" Inherits="WebForms_Campus_Lost_Found.Items" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="page-title">Found Items</h2>
    <p class="page-intro">Items that have been handed in. If one is yours, go to the lost-property desk with proof that it belongs to you.</p>

    <div class="panel">
        <div class="table-wrap">
            <%-- I fill this table in the code-behind with my own SELECT, no data source wizard --%>
            <asp:GridView ID="gvItems" OnRowDataBound="gvItems_RowDataBound" runat="server" AutoGenerateColumns="False"
                CssClass="data-table" GridLines="None"
                EmptyDataText="No items have been added yet.">
                <Columns>
                    <asp:BoundField DataField="ItemName" HeaderText="Item" />
                    <asp:BoundField DataField="Description" HeaderText="Description" />
                    <asp:BoundField DataField="Category" HeaderText="Category" />
                    <asp:BoundField DataField="LocationFound" HeaderText="Found at" />
                    <asp:BoundField DataField="DateFound" HeaderText="Date found"
                        DataFormatString="{0:dd MMM yyyy}" HtmlEncode="false" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <span class="badge <%# StatusClass(Eval("Claimed")) %>"><%# StatusText(Eval("Claimed")) %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
