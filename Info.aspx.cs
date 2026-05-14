using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BTL
{
    public partial class Info : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(Session["username"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
            string username = Session["username"] as String;
            List<Account> accs = (List<Account>)Application["account"];
            foreach(Account acc in accs) {
                if (acc.Username == username)
                {
                    var sb = new StringBuilder();

                    sb.Append("Username: ");
                    sb.Append(acc.Username);
                    sb.AppendLine();
                    sb.Append("lop: ");
                    sb.Append(acc.lop);
                    sb.AppendLine();
                    sb.Append("sothich: ");
                    sb.Append(acc.sothich);
                    sb.AppendLine();
                    string d = sb.ToString();
                    content.InnerHtml = d;
                    break;
                }
            }
        }
        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }

    }
}