using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BTL
{
    public partial class Register : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            List<string> provinces = new List<string> { "Bong da", "Bong chuyen" };
            List<Account> accounts = (List<Account>)Application["account"];
            string username = Request.Form.Get("username");
            string password = Request.Form.Get("password");
            string lop = Request.Form["lop"];
            string sothich = Request.Form["sothich"];
            if (IsPostBack)
            {
                int flag = 0;

                foreach (var account in accounts)
                {
                    if (username == account.Username)
                    {
                        flag = 1; break;
                    }
                }

                if(flag == 1)
                {
                    advertise_tk.InnerHtml = "Tài khoản đã tồn tại";
                }
                else
                {
                    if(sothichBox == null)
                    {
                        advertise_sothich.InnerHtml = "So thich không tồn tại";
                        return;
                    }
                    if(password.Length == 0)
                    {
                        advertise_mk.InnerHtml = "Mật khẩu không được bỏ trống !!";
                        return;
                    }
                    if(lop == "")
                    {
                        advertise_lop.InnerHtml = "Lop không được bỏ trống !!";
                        return;
                    }
                    Account new_account = new Account();
                    new_account.Username = username;
                    new_account.Password = password;
                    new_account.sothich = sothich;
                    new_account.lop = lop;
                    new_account.Id = accounts.Count + 1;
                    accounts.Add(new_account);
                    Application["account"] = accounts;
                    Response.Redirect("Login.aspx");
                }
            }
           

            string html = "\n";
            html += " <label for=\"provinceSelect\"> So thich </label>\n";
            html += "    <select name=\"diachi\" id=\"provinceSelect\">\n";

            foreach (var province in provinces)
            {
                html += $"        <option value=\"{province}\">{province}</option>\n";
            }

            html += "    </select>\n";
            sothichBox.InnerHtml = html;
        }
    }
}