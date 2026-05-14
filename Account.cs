using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BTL
{

    public class Account
    {
        int id;
        string username = "";
        string password = "";
        string addressThanhToan = "";
        public String sothich;
        public String lop;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Username
        {
            get { return username; }
            set { username = value; }
        }
        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string Address
        {
            get { return addressThanhToan; }
            set { addressThanhToan = value; }
        }
    }
}