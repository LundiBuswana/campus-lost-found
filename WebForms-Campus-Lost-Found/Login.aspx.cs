using System;
using System.Data;
using System.Web.Security;
using WebForms_Campus_Lost_Found.Helpers;

namespace WebForms_Campus_Lost_Found
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // If a required box is empty, the validators show their messages and I stop here
            if (!Page.IsValid)
            {
                return;
            }

            string username = txtUsername.Text.Trim();

            // I hash what the person typed, with the same method I used when I saved the admin
            string passwordHash = DbHelper.HashPassword(txtPassword.Text);

            // I only SELECT here. Login never changes the database.
            // The two @ marks are filled in order: username first, then hash.
            DataTable result = DbHelper.GetData(
                "SELECT UserID FROM Users WHERE Username = @username AND PasswordHash = @passwordHash",
                new string[] { "@username", "@passwordHash" },
                username, passwordHash);

            if (result.Rows.Count == 1)
            {
                // The details match, so I create the login cookie and send them
                // to the page they wanted (or the admin page from Web.config)
                FormsAuthentication.RedirectFromLoginPage(username, false);
            }
            else
            {
                // I do not say which part was wrong, so nobody can guess usernames
                lblMessage.Text = "Invalid username or password.";
                lblMessage.Visible = true;
            }
        }
    }
}