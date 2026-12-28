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

namespace TSMS_Atp_2_Final_Project.Controllers
{
    [SessionGuard]
    public class StudentController : Controller
    {

        public ActionResult Index()
        {
            return View();
        }
	}
}