using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebForms_Campus_Lost_Found
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // TEMPORARY test: I check what my app can see. I delete this after.
            string folder = Server.MapPath("~/App_Data");
            Response.Write("Folder exists: " + System.IO.Directory.Exists(folder) + "<br/>");
            if (System.IO.Directory.Exists(folder))
            {
                foreach (string f in System.IO.Directory.GetFiles(folder))
                {
                    Response.Write(f + " (" + new System.IO.FileInfo(f).Length + " bytes)<br/>");
                }
            }
        }
    }
}