using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using TSMS_Atp_2_Final_Project.Data;
using TSMS_Atp_2_Final_Project.Extensions;
using TSMS_Atp_2_Final_Project.Filters;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    [SessionGuard]
    public class BatcheController : Controller
    {
        private readonly TsmsDBContext db;

        public BatcheController(TsmsDBContext db)
        {
            this.db = db;
        }


        public ActionResult Index()
        {
            ViewBag.StudentAssignBatches = db.Studentassignbatches.ToList();
            ViewBag.UserDetails = db.UserDetails.ToList();
            var batches = db.Batches.Include(b => b.Course);
            return View(batches.ToList());
        }

        [HttpPost]
        public JsonResult Getdata([FromBody] GetdataRequest request)
        {
            string batchcode = request == null ? null : request.batchcode;
            var studentid = (from a in db.Studentassignbatches
                             where a.batch_code == batchcode
                             select new { a.UserId });
            return Json(studentid.ToList());
        }

        [HttpPost]
        public JsonResult UserDetailsAsUserId([FromBody] UserDetailsRequest request)
        {
            string userId = request == null ? null : request.UserId;
            var u = db.UserDetails.SingleOrDefault(x => x.UserId == userId);
            if (u == null)
            {
                return Json(null);
            }
            // Dates are written as "/Date(ms)/", the format ASP.NET MVC 5 used and MyCustomFile.js (ToJavaScriptDate) parses.
            return Json(new
            {
                u.id,
                u.UserId,
                u.fullname,
                u.first_name,
                u.last_name,
                u.pic_path,
                u.company_name,
                u.city,
                u.phone_number,
                u.email,
                u.zip_code,
                u.nationality,
                u.sex,
                u.religion,
                u.blood_group,
                dob = ToMicrosoftJsonDate(u.dob),
                user_activation_date = ToMicrosoftJsonDate(u.user_activation_date),
                user_deactivation_date = u.user_deactivation_date.HasValue ? ToMicrosoftJsonDate(u.user_deactivation_date.Value) : null,
                u.user_active
            });
        }

        private static string ToMicrosoftJsonDate(DateTime value)
        {
            long milliseconds = (long)(value.ToUniversalTime() - DateTime.UnixEpoch).TotalMilliseconds;
            return "/Date(" + milliseconds + ")/";
        }

        [HttpGet]
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Batche batche = db.Batches.Find(id);

            if (batche == null)
            {
                return NotFound();
            }

            TempData["Courses"] = db.Courses.Where(x => x.name == batche.name).Select(x => x.vendor_heading).First();
            return View(batche);
        }

        public ActionResult Create()
        {
            ViewBag.Day7 = MyCustomFunctions.Day7();
            ViewBag.vendor_heading = new SelectList(db.Courses, "vendor_heading", "vendor_heading");
            ViewBag.faculty_name = new SelectList(db.Instructors, "faculty_name", "faculty_name");
            ViewBag.name = new SelectList(db.Courses, "name", "name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind("batch_code,name,batch_starting_date,admission_last_date,room_number,faculty_name,amount,details,routine")] Batche batche)
        {
            if (ModelState.IsValid)
            {
                if(batche.admission_last_date >= batche.batch_starting_date)
                {
                    ModelState.AddModelError("admission_last_date", "Admission Last Date Cant Be Same As Batch Starting Date Or Greater Than Batch Starting Date!");
                    ViewBag.Day7 = MyCustomFunctions.Day7();
                    ViewBag.vendor_heading = new SelectList(db.Courses, "vendor_heading", "vendor_heading");
                    ViewBag.faculty_name = new SelectList(db.Instructors, "faculty_name", "faculty_name");
                    ViewBag.name = new SelectList(db.Courses, "name", "vendor_heading", batche.name);
                    return View(batche);
                }
                db.Batches.Add(batche);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Day7 = MyCustomFunctions.Day7();
            ViewBag.vendor_heading = new SelectList(db.Courses, "vendor_heading", "vendor_heading");
            ViewBag.faculty_name = new SelectList(db.Instructors, "faculty_name", "faculty_name");
            ViewBag.name = new SelectList(db.Courses, "name", "vendor_heading", batche.name);

            return View(batche);
        }

        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Batche batche = db.Batches.Find(id);

            if (batche == null)
            {
                return NotFound();
            }

            ViewBag.Day7 = MyCustomFunctions.Day7();
            ViewBag.vendor_headingList = new SelectList(db.Courses, "vendor_heading", "vendor_heading");
            ViewBag.faculty_nameList = new SelectList(db.Instructors, "faculty_name", "faculty_name");
            ViewBag.nameList = new SelectList(db.Courses, "name", "name", batche.name);
            return View(batche);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind("batch_code,name,batch_starting_date,admission_last_date,room_number,faculty_name,amount,details,routine")] Batche batche)
        {
            if (ModelState.IsValid)
            {
                db.Entry(batche).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.faculty_name = new SelectList(db.Instructors, "faculty_name", "faculty_name");
            ViewBag.name = new SelectList(db.Courses, "name", "vendor_heading", batche.name);
            return View(batche);
        }

        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Batche batche = db.Batches.Find(id);

            if (batche == null)
            {
                return NotFound();
            }

            TempData["Courses"] = db.Courses.Where(x => x.name == batche.name).Select(x => x.vendor_heading).First();
            ViewBag.vendor_headingList = new SelectList(db.Courses, "vendor_heading", "vendor_heading");
            return View(batche);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            Batche batche = db.Batches.Find(id);
            db.Batches.Remove(batche);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

    }

    public class GetdataRequest
    {
        public string batchcode { get; set; }
    }

    public class UserDetailsRequest
    {
        public string UserId { get; set; }
    }
}
