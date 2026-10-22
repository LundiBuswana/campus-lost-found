using System;
using System.Configuration;
using System.Data.OleDb;

namespace WebForms_Campus_Lost_Found.Admin
{
    public partial class ManageItems : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Only a logged-in admin can get to this page. Web.config blocks everyone else.
            // I fill the grid and the drop-down list the first time the page opens.
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        // I put my two SELECT queries in one method inside this page, because I need
        // to run them again after every claim and every delete
        private void LoadData()
        {
            string connString = ConfigurationManager.ConnectionStrings["LostFoundConn"].ConnectionString;

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                conn.Open();

                // SELECT 1: all the items for the grid
                string sql1 = "SELECT ItemID, ItemName, Category, LocationFound, DateFound, Claimed, ClaimentName " +
                              "FROM Items ORDER BY DateFound DESC, ItemID DESC";
                OleDbCommand cmd1 = new OleDbCommand(sql1, conn);
                OleDbDataReader reader1 = cmd1.ExecuteReader();
                gvItems.DataSource = reader1;
                gvItems.DataBind();
                reader1.Close();   // I close this reader before I open the next one

                // SELECT 2: the items for the drop-down list. The text is the name and the place.
                string sql2 = "SELECT ItemID, ItemName & ' - ' & LocationFound AS ItemLabel " +
                              "FROM Items ORDER BY ItemName";
                OleDbCommand cmd2 = new OleDbCommand(sql2, conn);
                OleDbDataReader reader2 = cmd2.ExecuteReader();
                ddlItems.DataSource = reader2;
                ddlItems.DataTextField = "ItemLabel";   // what the admin sees
                ddlItems.DataValueField = "ItemID";     // what my code uses
                ddlItems.DataBind();
                reader2.Close();
            }
        }

        protected void btnClaim_Click(object sender, EventArgs e)
        {
            // If there are no items, there is nothing to claim
            if (ddlItems.SelectedValue == "")
            {
                ShowMessage("There is no item to claim.", false);
                return;
            }

            // The claimant name is required
            string claimant = txtClaimant.Text.Trim();
            if (claimant == "")
            {
                ShowMessage("Please type the claimant's name before marking the item as claimed.", false);
                return;
            }

            string connString = ConfigurationManager.ConnectionStrings["LostFoundConn"].ConnectionString;

            // My UPDATE query. The ? marks are filled in order: claimed, name, then ID.
            string sql = "UPDATE Items SET Claimed = ?, ClaimentName = ? WHERE ItemID = ?";

            using (OleDbConnection conn = new OleDbConnection(connString))
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("?", true);
                cmd.Parameters.AddWithValue("?", claimant);
                cmd.Parameters.AddWithValue("?", Convert.ToInt32(ddlItems.SelectedValue));

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            ShowMessage("Item marked as claimed by " + claimant + ".", true);
            txtClaimant.Text = "";
            LoadData();   // I load the lists again so the page shows the change
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            // If there are no items, there is nothing to delete
            if (ddlItems.SelectedValue == "")
            {
                ShowMessage("There is no item to delete.", false);
                return;
            }

            string connString = ConfigurationManager.ConnectionStrings["LostFoundConn"].ConnectionString;

            // My DELETE query
            string sql = "DELETE FROM Items WHERE ItemID = ?";

            using (OleDbConnection conn = new OleDbConnection(connString))
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("?", Convert.ToInt32(ddlItems.SelectedValue));

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            ShowMessage("Item deleted.", true);
            LoadData();   // I load the lists again so the page shows the change
        }

        // I show a green message for success or a red message for a problem
        private void ShowMessage(string text, bool success)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = success ? "alert-success" : "alert-error";
            lblMessage.Visible = true;
        }
    }
}