using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using TSMS_Atp_2_Final_Project.Data;
using TSMS_Atp_2_Final_Project.Extensions;
using TSMS_Atp_2_Final_Project.Filters;
using System.Data.Entity;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;
using System.ComponentModel.DataAnnotations;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly TsmsDBContext db;

        public HomeController(TsmsDBContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public ActionResult Index()
        {
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index([Bind("UserId,password")] User user)
        {
            if (string.IsNullOrEmpty(user.UserId) || string.IsNullOrEmpty(user.password))
            {
                ViewBag.Message = null;
                return View("Index", user);
            }
            else
            {
                User CurrentUser = db.Users.SingleOrDefault(d => d.UserId == user.UserId && d.password == user.password);

                if (CurrentUser != null)
                {
                    HttpContext.Session.SetObject("CurrentUser", CurrentUser);
                    HttpContext.Session.SetString("Userid", CurrentUser.UserId);
                    HttpContext.Session.SetString("Password", CurrentUser.password);
                    if (new string[] { "admin", "Admin" }.Contains(CurrentUser.level))
                    {
                        UserDetail userdetail = db.UserDetails.SingleOrDefault(c => c.UserId == CurrentUser.UserId);
                        HttpContext.Session.SetInt32("UserDetailid", userdetail.id);
                        return this.RedirectToAction("Index", "Admin");

                    }
                    else
                    {
                        UserDetail userdetail = db.UserDetails.SingleOrDefault(c => c.UserId == CurrentUser.UserId);
                        HttpContext.Session.SetObject("userdetail", userdetail);
                        HttpContext.Session.SetInt32("UserDetailid", userdetail.id);
                        return this.RedirectToAction("Index", "Student");
                    }
                }
                else
                {
                    ViewBag.Message = "Invalid UserId Or Password!";
                    return View("Index", user);
                }
            }
        }

	}
}