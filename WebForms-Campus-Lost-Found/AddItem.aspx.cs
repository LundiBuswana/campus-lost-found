using System;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;

namespace WebForms_Campus_Lost_Found
{
    public partial class AddItem : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Anyone can use this page, so there is no login check here.
            // I stop the date picker from choosing a day in the future.
            txtDateFound.Attributes["max"] = DateTime.Today.ToString("yyyy-MM-dd");
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            // If a required box is empty, the validators show their messages and I stop here
            if (!Page.IsValid)
            {
                return;
            }

            // I check that the date is a real date and that it is not in the future
            DateTime dateFound;
            if (!DateTime.TryParseExact(txtDateFound.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out dateFound) || dateFound.Date > DateTime.Today)
            {
                lblMessage.Text = "Please choose a valid date that is not in the future.";
                lblMessage.CssClass = "alert-error";
                lblMessage.Visible = true;
                return;
            }

            string connString = ConfigurationManager.ConnectionStrings["LostFoundConn"].ConnectionString;

            // My INSERT query. A new item always starts as not claimed, and ClaimentName stays empty.
            string sql = "INSERT INTO Items (ItemName, [Description], Category, LocationFound, DateFound, Claimed) " +
                         "VALUES (@itemName, @description, @category, @locationFound, @dateFound, @claimed)";

            using (OleDbConnection conn = new OleDbConnection(connString))
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                // The @ marks are filled in this exact order, so the order here must match the SQL
                cmd.Parameters.AddWithValue("@itemName", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@category", ddlCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@locationFound", txtLocation.Text.Trim());
                cmd.Parameters.AddWithValue("@dateFound", dateFound);
                cmd.Parameters.AddWithValue("@claimed", false);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            // I show a green message and empty the form, so another item can be added
            lblMessage.Text = "Thank you! The item was added. Please hand it in at the lost-property desk.";
            lblMessage.CssClass = "alert-success";
            lblMessage.Visible = true;

            txtName.Text = "";
            txtDescription.Text = "";
            ddlCategory.SelectedIndex = 0;
            txtLocation.Text = "";
            txtDateFound.Text = "";
        }
    }
}