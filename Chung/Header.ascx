<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Header.ascx.cs" Inherits="BTL.Chung.Header" %>
<header class="header">
                <nav class="navbar">
                    <div class="format-header">
                    <div class="nav-left">
                        <img src="../Image/icon/logo.jpg" alt="Logo" class="logo"/>
                        <ul class="navigator">
                            <li class="nav-selector"><a href="Home.aspx">TRANG CHỦ</a></li>
                            <li class="nav-selector"><a href="Laptop.aspx">LAPTOP</a></li>
                            <li class="nav-selector"><a href="Accessory.aspx">PHỤ KIỆN</a></li>
                        </ul>
                    </div>
                    <div class="nav-right">
                        <div class="nav-search nav-btn">
                            <div class="searcher nav-btn">
                                <input type="text" name="" id="Searcher" class="search-input" placeholder="Tìm kiếm..."/>
                                <div id="search-result"></div>
                            </div>
                            <img src="../Image/icon/search.png" alt="Search" class="nav-button"/>
                        </div>
                        <div class="nav-btn account">
                            <a id="login" href="Login.aspx"><img src="../Image/icon/user.png" alt="Sign In" class="nav-button"/></a>
                            <ul class="subnav">
                                <li id ="user" runat="server"></li>
                                <li id ="btn_info"><asp:Button ID="info" class ="btn_info" runat="server" Text="Thông tin TK" onclick="btnclick_info" /></li>
                                <li id ="btn_admin"><asp:Button ID="admin" class ="btn_admin" runat="server" Text="Quản trị" onclick="btnclick_admin" /></li>
                                <li id ="btn_bill"><asp:Button ID="bill" class ="btn_admin" runat="server" Text="Đơn hàng" onclick="btnclick_bill" /></li>
                                <li id ="btn_addpro"><asp:Button ID="add_pro" class ="btn_admin" runat="server" Text="Thêm sản phẩm" onclick="btnclick_addpro" /></li>
                                <li id ="btn_dangxuat"><asp:Button ID="dangxuat" class ="btn_dangxuat" runat="server" Text="Đăng xuất" onclick="btnclick_dangxuat" /></li>

                            </ul>
                        </div>
                        <div class="nav-btn"><a href="Cart.aspx"><img src="../Image/icon/cart.png" alt="Cart" class="nav-button"/></a></div>
                    </div>
                    </div>
                </nav>
            </header>