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
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

namespace TSMS_Atp_2_Final_Project.Controllers
{
    [SessionGuard]
    public class StudentExamController : Controller
    {
        private readonly TsmsDbContextFactory _dbFactory;

        public StudentExamController(TsmsDbContextFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // GET: StudentExam
        
        [HttpGet]
        public ActionResult Index()
        {
            User CurrentUser = HttpContext.Session.GetObject<User>("CurrentUser");   
           // Session["Userid"] = "13-25519-2";
            //Session["Level"] = "student";
           //   if ((string)Session["Level"] == "student")
                //{
                    using (TsmsDBContext context = _dbFactory.Create())
                    {
                        List<ExamAssign> assign = context.ExamAssigns.Where(p => p.StudentID ==CurrentUser.UserId.ToString() ).ToList();
                        return View(assign);
                    }
            //   // }
            //    else
            //    {
            //        return RedirectToAction("Index", "Exam");
            //    }
            //}
            //else
            //{
            //    return RedirectToAction("Index", "Exam");
            //}
        }

        [HttpGet]
        public ActionResult ExamDetail(int id)
        {
            if (HttpContext.Session.GetString("Userid") != null && HttpContext.Session.GetString("Level") != null)
            {
                if (HttpContext.Session.GetString("Level") == "student")
                {
                    using (TsmsDBContext context = _dbFactory.Create())
                    {
                        Exam exam = context.Exams.SingleOrDefault(EId => EId.Id == id);
                        ViewBag.QuestionMakerName = context.UserDetails.Where(p => p.UserId == exam.QuestionMaker).Select(y => y.fullname);
                        return View(exam);
                    }
                }
                else
                {
                    return RedirectToAction("Index", "Exam");
                }
            }
            else
            {
                return RedirectToAction("Index", "Exam");
            }
        }
    }
}