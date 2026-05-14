using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BTL.Chung
{
    public partial class Header : System.Web.UI.UserControl
    {
        public string Username
        {
            get => user.InnerHtml;
            set => user.InnerHtml = value;
        }

        public void UpdateBySession(Action actionUser = null, Action actionAdmin = null)
        {
            if (Session["username"] != null)
            {
                user.InnerHtml = Session["username"].ToString();
                user.Style["display"] = "block";
                dangxuat.Style["display"] = "block";
                bill.Style["display"] = "block";
                info.Style["display"] = "block";
                if (actionUser != null)
                {
                    actionUser();
                }
                if (Session["username"] != null && Session["username"].ToString() == "admin")
                {
                    admin.Style["display"] = "block";
                    add_pro.Style["display"] = "block";
                    if (actionAdmin != null)
                    {
                        actionAdmin();
                    }
                } else
                {
                    admin.Style["display"] = "none";
                    add_pro.Style["display"] = "none";
                }
            }
            else
            {
                bill.Style["display"] = "none";
                user.Style["display"] = "none";
                dangxuat.Style["display"] = "none";
                admin.Style["display"] = "none";
                add_pro.Style["display"] = "none";
                info.Style["display"] = "none";
            }

        }
        protected void btnclick_dangxuat(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

        protected void btnclick_admin(object sender, EventArgs e)
        {
            Response.Redirect("Admin.aspx");
        }
        protected void btnclick_info(object sender, EventArgs e)
        {
            Response.Redirect("Info.aspx");
        }
        protected void btnclick_bill(object sender, EventArgs e)
        {
            Response.Redirect("Bills.aspx");
        }
        protected void btnclick_addpro(object sender, EventArgs e)
        {
            Response.Redirect("AddProduct.aspx");
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }


    }
}