using Railways.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ZXing;
using ZXing.Common;
using System.Drawing;
using System.IO;

namespace Railways.Controllers
{
    public class HomeController : Controller
    {
        toursmEntities db = new toursmEntities();
        public ActionResult Index(string email = "")
        {
            allproject ad = new allproject();
            if (email != "")
            {
                var cus = db.customers.Where(x => x.email == email).SingleOrDefault();
                ad.email = cus.email;
                ad.name = cus.name;
            }
            ad.triplists = db.Trips.Select(s => new triplist
            {
                tripName = s.tripName,
                date = s.date,
                time = s.time,
                Id = s.Id,
                adultchild = s.adultchild,
                childprice = s.childprice,

            }).ToList();


            return View(ad);
        }
        public ActionResult login()
        {

            return View();
        }

        public ActionResult deletebooking(int bookid, string email = "")
        {
            using (toursmEntities dbmodel = new toursmEntities())
            {
                booking m = dbmodel.bookings.Where(x => x.Id == bookid).FirstOrDefault();
                dbmodel.bookings.Remove(m);
                dbmodel.SaveChanges();
                return RedirectToAction("bookingList", new { email = email });
            }

        }

        [HttpPost]
        public ActionResult login(customer h)
        {
            try
            {

                customer userloginin = db.customers.Where(x => x.email == h.email && x.password == h.password).SingleOrDefault();
                if (userloginin != null)
                {

                    Session["ad_id"] = h.email.ToString();
                    return RedirectToAction("Index", new { email = Session["ad_id"] });

                }
                else
                {
                    ViewBag.error = "Invalid username or password";
                    return RedirectToAction("login");


                }
            }
            catch
            {
                Response.Write("<script>alert('خطأ فى كلمة المرور'); </script>");
                return RedirectToAction("login");
            }

        }
        public ActionResult signup()
        {

            return View();
        }
        [HttpPost]
        public ActionResult signup(customer n)
        {
            customer m = new customer();
            m.email = n.email;
            m.name = n.name;
            m.nationality = n.nationality;
            m.password = n.password;
            m.phone = n.phone;
            db.customers.Add(m);
            db.SaveChanges();
            return RedirectToAction("login");
        }
        public ActionResult Service(string email = "")
        {
            allproject ad = new allproject();
            if (email != "")
            {
                var cus = db.customers.Where(x => x.email == email).SingleOrDefault();
                ad.email = cus.email;
                ad.name = cus.name;
            }
            return View(ad);
        }

        public ActionResult tripdetials(int tripid, string mess = "", string email = "")
        {
            bookModel b = new bookModel();
            if (email != "")
            {
                var cus = db.customers.Where(x => x.email == email).SingleOrDefault();
                b.email = cus.email;
                b.name = cus.name;
            }
            var v = db.Trips.Where(x => x.Id == tripid).SingleOrDefault();
            b.Id = v.Id;
            b.tripName = v.tripName;
            b.date = v.date;
            b.adultchild = v.adultchild;
            b.childprice = v.childprice;
            b.People_determination = v.People_determination;
            b.time = v.time;
            b.adultchild = v.adultchild;
            b.mess = mess;
            return View(b);
        }
        [HttpPost]
        public ActionResult addbook(bookModel bookModel)
        {
            booking b = new booking();
            b.name = bookModel.name;
            b.adultNo = bookModel.adultage;
            b.kideNo = bookModel.kideage;
            b.phone = bookModel.phone;
            b.idcard = bookModel.idcard;
            b.tripName = bookModel.tripName;
            b.tripid = bookModel.Id;
            //if (db.customers.Where(x => x.email == bookModel.email).SingleOrDefault() == null)
            //{
            //    return RedirectToAction("tripdetials", new { mess = "الايميل الذى ادخلته غير صحيح", tripid = bookModel.Id, email = bookModel.email });

                //}
            //else
            //{ 
                b.email = bookModel.email;
                db.bookings.Add(b);
                db.SaveChanges();
                return RedirectToAction("tripdetials", new { mess = "تم الحجز بنجاح", tripid = bookModel.Id, email = bookModel.email }); ;

            //}

        }
        public ActionResult bookingList(string email = "")
        {
            allproject ad = new allproject();
            if (email != "")
            {
                var cus = db.customers.Where(x => x.email == email).SingleOrDefault();
                ad.email = cus.email;
                ad.name = cus.name;
            }
            ad.booklists = db.bookings.Where(x => x.email == email).Select(s => new booklist
            {
                name = s.name,
                adultage = s.adultNo,
                kideage = s.kideNo,
                TripName = s.tripName,
                idcard = s.idcard,
                tripid = s.tripid,
                phone = s.phone,
                Id = s.Id

            }).ToList();
            return View(ad);
        }
        public ActionResult GenerateRandomQRCode()
        {
            // Generate random text for the QR code
            string randomText = Guid.NewGuid().ToString();

            // Create a writer instance
            BarcodeWriter writer = new BarcodeWriter();

            // Set the barcode format to QR code
            writer.Format = BarcodeFormat.QR_CODE;

            // Set optional parameters such as width and height
            EncodingOptions encodingOptions = new EncodingOptions()
            {
                Width = 300,
                Height = 300,
                Margin = 0
            };
            writer.Options = encodingOptions;

            // Generate the QR code as a bitmap
            Bitmap qrCodeBitmap = writer.Write(randomText);

            // Convert the bitmap to a byte array to pass to the view
            byte[] byteArray;
            using (MemoryStream stream = new MemoryStream())
            {
                qrCodeBitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                byteArray = stream.ToArray();
            }

            // Return the byte array as a file result to display in the view
            return File(byteArray, "image/png");
        }
        public ActionResult pay()
        {
            return RedirectToAction("GenerateRandomQRCode");

        }
        public ActionResult myaccount(String email)
        {
            allproject ad = new allproject();
            customer u = db.customers.Where(x => x.email == email).SingleOrDefault();
            ad.name = u.name;
            ad.password = u.password;
            ad.nationality = u.nationality;
            ad.phone = u.phone;
            ad.email = email;
            return View(ad);
        }
        [HttpPost]
        public ActionResult updateaccount(String email, allproject users)
        {
            using (toursmEntities dp = new toursmEntities())
            {
                customer n = new customer();
                n.name = users.name;
                n.email = users.email;
                n.password = users.password;
                n.nationality = users.nationality;
                n.phone = users.phone;

                db.Entry(n).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
            return RedirectToAction("myaccount", new { email = users.email });

        }
    }
}