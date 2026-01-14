using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Railways.Models;

namespace Railways.Controllers
{
    public class adminController : Controller
    {
        toursmEntities db = new toursmEntities();

        // GET: admin
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult bookList()
        {
            return View(db.bookings.ToList());
        }
      
        public ActionResult addtrip()
        {
            return View();
        }
        public ActionResult tripList()
        {
            return View(db.Trips.ToList());
        }
        //public ActionResult guidList()
        //{
        //    return View(db.guids.ToList());
        //}
        public ActionResult Deletetrip(int tripid)
        {
            using (toursmEntities dbmodel = new toursmEntities())
            {
                Trip m = dbmodel.Trips.Where(x => x.Id == tripid).FirstOrDefault();
                dbmodel.Trips.Remove(m);
                dbmodel.SaveChanges();
                return RedirectToAction("tripList");
            }
        }
        //public ActionResult Deleteguid(int idguid)
        //{
        //    using (toursmEntities dbmodel = new toursmEntities())
        //    {
        //        guid m = dbmodel.guids.Where(x => x.Id == idguid).FirstOrDefault();
        //        dbmodel.guids.Remove(m);
        //        dbmodel.SaveChanges();
        //        return RedirectToAction("guidList");
        //    }
        //}
        public ActionResult Deletebook(int idbook)
        {
            using (toursmEntities dbmodel = new toursmEntities())
            {
                booking m = dbmodel.bookings.Where(x => x.Id == idbook).FirstOrDefault();
                dbmodel.bookings.Remove(m);
                dbmodel.SaveChanges();
                return RedirectToAction("bookList");
            }

        }
        public ActionResult userlist()
        {
            return View(db.customers.ToList());
        }
        [HttpPost]
        public ActionResult addtrip(Trip trip, HttpPostedFileBase imgfile)
        {
            //string img = uploadimgfile(imgfile);
           
            db.Trips.Add(trip);
            db.SaveChanges();
            return RedirectToAction("addtrip");
        }
        
        

    }
}