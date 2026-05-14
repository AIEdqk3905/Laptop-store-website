using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace BTL
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            Application["product"] = new List<Product>();{
                List<Product> list_product = new List<Product>();
                Product sp1 = new Product();
                sp1.Id = 1;
                sp1.Name = "Asus ZenBook 14 OLED";
                sp1.Link = "../Image/laptop/sp1.jpg";
                sp1.Price = "23000000";
                sp1.Description = "Laptop mỏng nhẹ, màn hình OLED sắc nét, hiệu suất cao cho công việc.";
                sp1.Trangthai = "0";
                list_product.Add(sp1);

                Product sp2 = new Product();
                sp2.Id = 2;
                sp2.Name = "HP Pavilion 15";
                sp2.Link = "../Image/laptop/sp2.jpg";
                sp2.Price = "19000000";
                sp2.Description = "Laptop học tập, giải trí với thiết kế thanh lịch và pin lâu.";
                list_product.Add(sp2);

                Product sp3 = new Product();
                sp3.Id = 3;
                sp3.Name = "Dell XPS 13 Plus";
                sp3.Link = "../Image/laptop/sp3.jpg";
                sp3.Price = "34000000";
                sp3.Description = "Dòng cao cấp với viền siêu mỏng, hiệu năng mạnh mẽ, thiết kế sang trọng.";
                list_product.Add(sp3);

                Product sp4 = new Product();
                sp4.Id = 4;
                sp4.Name = "Acer Aspire 7";
                sp4.Link = "../Image/laptop/sp4.jpg";
                sp4.Price = "18500000";
                sp4.Description = "Laptop cấu hình khỏe, phù hợp học tập và chơi game nhẹ.";
                list_product.Add(sp4);

                Product sp5 = new Product();
                sp5.Id = 5;
                sp5.Name = "MacBook Air M2";
                sp5.Link = "../Image/laptop/sp5.jpg";
                sp5.Price = "29000000";
                sp5.Description = "Thiết kế mỏng nhẹ, chip M2 hiệu suất cao, pin lâu lên đến 18 giờ.";
                list_product.Add(sp5);

                Product sp6 = new Product();
                sp6.Id = 6;
                sp6.Name = "MSI Gaming GF63";
                sp6.Link = "../Image/laptop/sp6.jpg";
                sp6.Price = "22000000";
                sp6.Description = "Laptop gaming tầm trung, card rời GTX, chơi game mượt mà.";
                list_product.Add(sp6);

                Product sp7 = new Product();
                sp7.Id = 7;
                sp7.Name = "Lenovo IdeaPad 5";
                sp7.Link = "../Image/laptop/sp7.jpg";
                sp7.Price = "16500000";
                sp7.Description = "Laptop mỏng nhẹ, giá hợp lý, phù hợp sinh viên và nhân viên văn phòng.";
                list_product.Add(sp7);

                Product sp8 = new Product();
                sp8.Id = 8;
                sp8.Name = "Gigabyte G5 i5";
                sp8.Link = "../Image/laptop/sp8.jpg";
                sp8.Price = "21000000";
                sp8.Description = "Laptop hiệu năng cao, card rời RTX giúp xử lý đồ họa mượt mà.";
                list_product.Add(sp8);

                Product sp9 = new Product();
                sp9.Id = 9;
                sp9.Name = "Asus TUF Gaming F15";
                sp9.Link = "../Image/laptop/sp1.jpg";
                sp9.Price = "25500000";
                sp9.Description = "Laptop chơi game tầm trung, thiết kế hầm hố, hiệu năng ổn định.";
                list_product.Add(sp9);

                Product sp10 = new Product();
                sp10.Id = 10;
                sp10.Name = "HP Envy x360";
                sp10.Link = "../Image/laptop/sp2.jpg";
                sp10.Price = "24500000";
                sp10.Description = "Laptop 2-in-1 gập xoay, màn hình cảm ứng, thiết kế thanh lịch.";
                list_product.Add(sp10);

                Product sp11 = new Product();
                sp11.Id = 11;
                sp11.Name = "Dell Inspiron 16 Plus";
                sp11.Link = "../Image/laptop/sp3.jpg";
                sp11.Price = "27500000";
                sp11.Description = "Màn hình lớn 16”, cấu hình mạnh, thích hợp đồ họa và học tập.";
                list_product.Add(sp11);

                Product sp12 = new Product();
                sp12.Id = 12;
                sp12.Name = "Acer Swift 3 OLED";
                sp12.Link = "../Image/laptop/sp4.jpg";
                sp12.Price = "18500000";
                sp12.Description = "Thiết kế mỏng nhẹ, pin lâu, màn hình OLED sắc nét.";
                list_product.Add(sp12);

                Product sp13 = new Product();
                sp13.Id = 13;
                sp13.Name = "MacBook Pro M2 14 inch";
                sp13.Link = "../Image/laptop/sp5.jpg";
                sp13.Price = "43000000";
                sp13.Description = "Hiệu năng vượt trội với chip M2 Pro, màn hình Liquid Retina.";
                list_product.Add(sp13);

                Product sp14 = new Product();
                sp14.Id = 14;
                sp14.Name = "MSI Stealth 16 Studio";
                sp14.Link = "../Image/laptop/sp6.jpg";
                sp14.Price = "56000000";
                sp14.Description = "Laptop gaming cao cấp với card RTX và thiết kế mỏng gọn.";
                list_product.Add(sp14);

                Product sp15 = new Product();
                sp15.Id = 15;
                sp15.Name = "Lenovo Legion 5 Pro";
                sp15.Link = "../Image/laptop/sp7.jpg";
                sp15.Price = "35000000";
                sp15.Description = "Máy chuyên gaming, tản nhiệt tốt, hiệu suất ổn định.";
                list_product.Add(sp15);

                Product sp16 = new Product();
                sp16.Id = 16;
                sp16.Name = "Gigabyte Aero 16";
                sp16.Link = "../Image/laptop/sp8.jpg";
                sp16.Price = "52000000";
                sp16.Description = "Dành cho nhà sáng tạo nội dung, màn AMOLED, cấu hình khủng.";
                list_product.Add(sp16);

                Product sp17 = new Product();
                sp17.Id = 17;
                sp17.Name = "Asus VivoBook S15";
                sp17.Link = "../Image/laptop/sp1.jpg";
                sp17.Price = "17500000";
                sp17.Description = "Thiết kế thời trang, hiệu năng khá, phù hợp sinh viên.";
                list_product.Add(sp17);

                Product sp18 = new Product();
                sp18.Id = 18;
                sp18.Name = "HP ProBook 450 G9";
                sp18.Link = "../Image/laptop/sp2.jpg";
                sp18.Price = "20500000";
                sp18.Description = "Laptop doanh nghiệp, độ bền cao, bảo mật tốt.";
                list_product.Add(sp18);

                Product sp19 = new Product();
                sp19.Id = 19;
                sp19.Name = "Dell Latitude 7430";
                sp19.Link = "../Image/laptop/sp3.jpg";
                sp19.Price = "39000000";
                sp19.Description = "Doanh nhân chuyên nghiệp, hiệu năng ổn định, bảo mật cao.";
                list_product.Add(sp19);

                Product sp20 = new Product();
                sp20.Id = 20;
                sp20.Name = "Acer Nitro 5 Tiger";
                sp20.Link = "../Image/laptop/sp4.jpg";
                sp20.Price = "26500000";
                sp20.Description = "Laptop gaming mạnh mẽ với giá hợp lý, tản nhiệt tốt.";
                list_product.Add(sp20);

                Product sp21 = new Product();
                sp21.Id = 21;
                sp21.Name = "MacBook Air M1";
                sp21.Link = "../Image/laptop/sp5.jpg";
                sp21.Price = "21500000";
                sp21.Description = "Thiết kế mỏng nhẹ, yên tĩnh không quạt, pin dùng cả ngày.";
                list_product.Add(sp21);

                Product sp22 = new Product();
                sp22.Id = 22;
                sp22.Name = "MSI Modern 15";
                sp22.Link = "../Image/laptop/sp6.jpg";
                sp22.Price = "16500000";
                sp22.Description = "Laptop phổ thông, thiết kế đẹp, hiệu năng cơ bản.";
                list_product.Add(sp22);

                Product sp23 = new Product();
                sp23.Id = 23;
                sp23.Name = "Lenovo Yoga Slim 7";
                sp23.Link = "../Image/laptop/sp7.jpg";
                sp23.Price = "24500000";
                sp23.Description = "Mỏng nhẹ, sang trọng, pin trâu, thích hợp di chuyển.";
                list_product.Add(sp23);

                Product sp24 = new Product();
                sp24.Id = 24;
                sp24.Name = "Gigabyte U4 UD";
                sp24.Link = "../Image/laptop/sp8.jpg";
                sp24.Price = "19000000";
                sp24.Description = "Laptop doanh nghiệp mỏng nhẹ, build chắc chắn.";
                list_product.Add(sp24);

                Product sp25 = new Product();
                sp25.Id = 25;
                sp25.Name = "Asus ROG Zephyrus G14";
                sp25.Link = "../Image/laptop/sp1.jpg";
                sp25.Price = "44500000";
                sp25.Description = "Máy chơi game siêu mỏng, màn 165Hz, card rời mạnh.";
                list_product.Add(sp25);

                Product sp26 = new Product();
                sp26.Id = 26;
                sp26.Name = "HP Victus 16";
                sp26.Link = "../Image/laptop/sp2.jpg";
                sp26.Price = "21500000";
                sp26.Description = "Laptop gaming giá rẻ, màn hình lớn, card rời GTX.";
                list_product.Add(sp26);

                Product sp27 = new Product();
                sp27.Id = 27;
                sp27.Name = "Dell G15 Ryzen Edition";
                sp27.Link = "../Image/laptop/sp3.jpg";
                sp27.Price = "29500000";
                sp27.Description = "Hiệu năng mạnh mẽ với Ryzen 7 và RTX 3050 Ti.";
                list_product.Add(sp27);

                Product sp28 = new Product();
                sp28.Id = 28;
                sp28.Name = "Acer Chromebook 514";
                sp28.Link = "../Image/laptop/sp4.jpg";
                sp28.Price = "9500000";
                sp28.Description = "Laptop chạy Chrome OS, nhẹ và pin tốt cho văn phòng.";
                list_product.Add(sp28);

                Product sp29 = new Product();
                sp29.Id = 29;
                sp29.Name = "MacBook Pro M3 Max";
                sp29.Link = "../Image/laptop/sp5.jpg";
                sp29.Price = "79000000";
                sp29.Description = "Dành cho dân sáng tạo chuyên nghiệp, hiệu năng cực mạnh.";
                list_product.Add(sp29);

                Product sp30 = new Product();
                sp30.Id = 30;
                sp30.Name = "MSI Prestige 14";
                sp30.Link = "../Image/laptop/sp6.jpg";
                sp30.Price = "31500000";
                sp30.Description = "Laptop dành cho sáng tạo nội dung, màn màu chính xác.";
                list_product.Add(sp30);

                Product sp31 = new Product();
                sp31.Id = 31;
                sp31.Name = "Lenovo ThinkPad X1 Carbon";
                sp31.Link = "../Image/laptop/sp7.jpg";
                sp31.Price = "42000000";
                sp31.Description = "Siêu bền, siêu nhẹ, dành cho doanh nhân cần di động.";
                list_product.Add(sp31);

                Product sp32 = new Product();
                sp32.Id = 32;
                sp32.Name = "Gigabyte Aorus 15";
                sp32.Link = "../Image/laptop/sp8.jpg";
                sp32.Price = "38500000";
                sp32.Description = "Laptop gaming cao cấp, màn 240Hz, hiệu năng cực khủng.";
                list_product.Add(sp32);

                Application["product"] = list_product;
            }

            Application["accessory"] = new List<Product>();
            {
                List<Product> list_accessory = new List<Product>();

                Product pk1 = new Product();
                pk1.Id = 101;
                pk1.Name = "Chuột Dareu EM908";
                pk1.isPhuKien = true;
                pk1.Link = "../Image/accessory/pk1.jpg";
                pk1.Price = "350000";
                pk1.Description = "Chuột chơi game Dareu với cảm biến chính xác và thiết kế đèn RGB đẹp mắt.";
                list_accessory.Add(pk1);

                Product pk2 = new Product();
                pk2.Id = 102;
                pk2.Name = "Bàn phím Akko 3068B";
                pk2.isPhuKien = true;
                pk2.Link = "../Image/accessory/pk2.jpg";
                pk2.Price = "1390000";
                pk2.Description = "Bàn phím cơ không dây layout 68 phím, switch mượt, thiết kế hiện đại.";
                list_accessory.Add(pk2);

                Product pk3 = new Product();
                pk3.Id = 103;
                pk3.Name = "Balo laptop chống sốc";
                pk3.isPhuKien = true;
                pk3.Link = "../Image/accessory/pk3.jpg";
                pk3.Price = "420000";
                pk3.Description = "Balo chuyên dụng cho laptop 15.6 inch, ngăn chống sốc, thời trang và tiện lợi.";
                list_accessory.Add(pk3);

                Product pk4 = new Product();
                pk4.Id = 104;
                pk4.Name = "Ổ cứng SSD SanDisk 500GB";
                pk4.isPhuKien = true;
                pk4.Link = "../Image/accessory/pk4.jpg";
                pk4.Price = "1150000";
                pk4.Description = "Ổ cứng SSD di động tốc độ cao, chuẩn USB 3.2 giúp truyền tải dữ liệu nhanh chóng.";
                list_accessory.Add(pk4);

                Product pk5 = new Product();
                pk5.Id = 105;
                pk5.Name = "Tai nghe Sony WH-CH520";
                pk5.isPhuKien = true;
                pk5.Link = "../Image/accessory/pk5.jpg";
                pk5.Price = "890000";
                pk5.Description = "Tai nghe không dây với âm thanh rõ nét, pin dùng đến 50 giờ, hỗ trợ Bluetooth.";
                list_accessory.Add(pk5);

                Product pk6 = new Product();
                pk6.Id = 106;
                pk6.Name = "Thẻ nhớ SanDisk 128GB";
                pk6.isPhuKien = true;
                pk6.Link = "../Image/accessory/pk6.jpg";
                pk6.Price = "290000";
                pk6.Description = "Thẻ nhớ tốc độ cao, tương thích tốt với laptop và thiết bị di động.";
                list_accessory.Add(pk6);

                Product pk7 = new Product();
                pk7.Id = 107;
                pk7.Name = "Loa Bluetooth Ava+";
                pk7.isPhuKien = true;
                pk7.Link = "../Image/accessory/pk7.jpg";
                pk7.Price = "460000";
                pk7.Description = "Loa mini kết nối Bluetooth 5.0, âm thanh lớn, pin dùng đến 8 tiếng.";
                list_accessory.Add(pk7);

                Product pk8 = new Product();
                pk8.Id = 108;
                pk8.Name = "Sạc dự phòng Green 10000mAh";
                pk8.isPhuKien = true;
                pk8.Link = "../Image/accessory/pk8.jpg";
                pk8.Price = "320000";
                pk8.Description = "Pin sạc dự phòng nhỏ gọn, dung lượng lớn, hỗ trợ sạc nhanh.";
                list_accessory.Add(pk8);

                Application["accessory"] = list_accessory;
            }

            Application["account"] = new List<Account>();{
                List<Account> list_acc = new List<Account>();
                Account acc1 = new Account();
                acc1.Id = 1;
                acc1.Username = "hungnguyen";
                acc1.Password = "123456";
                list_acc.Add(acc1);

                Account admin = new Account();
                admin.Id = 2;
                admin.Username = "admin";
                admin.Password = "1";

                list_acc.Add(admin);
                Application["account"] = list_acc;
            }

            Application["cart"] = new List<Carts>();

            Application["bill"] = new List<Bill>();
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            Session["username"] = null;
            Session["pre_page"] = null;
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}