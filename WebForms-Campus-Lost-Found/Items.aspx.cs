using System;
using System.Data;
using System.Web.UI.WebControls;
using WebForms_Campus_Lost_Found.Helpers;

namespace WebForms_Campus_Lost_Found
{
    public partial class Items : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // I load the items the first time the page opens
            if (!IsPostBack)
            {
                LoadItems();
            }
        }
        // For each row, I save the column title on every cell. My CSS shows it as the label on phones.
        protected void gvItems_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    e.Row.Cells[i].Attributes["data-label"] = gvItems.Columns[i].HeaderText;
                }
            }
        }

        private void LoadItems()
        {
            // My SELECT query. Newest items come first.
            // I do not select ClaimentName, because visitors should not see who claimed an item.
            DataTable items = DbHelper.GetData(
                "SELECT ItemID, ItemName, [Description], Category, LocationFound, DateFound, Claimed " +
                "FROM Items ORDER BY DateFound DESC, ItemID DESC",
                new string[] { });

            gvItems.DataSource = items;
            gvItems.DataBind();
        }

        // I check if the item is claimed. A missing value counts as not claimed.
        private bool IsClaimed(object claimed)
        {
            return claimed != DBNull.Value && Convert.ToBoolean(claimed);
        }

        // These two give the text and the colour of the Status label
        protected string StatusText(object claimed)
        {
            return IsClaimed(claimed) ? "Claimed" : "Available";
        }

        protected string StatusClass(object claimed)
        {
            return IsClaimed(claimed) ? "badge-claimed" : "badge-available";
        }
    }
}