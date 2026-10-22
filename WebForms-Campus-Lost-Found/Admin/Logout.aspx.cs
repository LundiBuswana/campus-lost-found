using System;
using System.Web.Security;

namespace WebForms_Campus_Lost_Found.Admin
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // I remove the login cookie, then send the person to the home page
            FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }
    }
}