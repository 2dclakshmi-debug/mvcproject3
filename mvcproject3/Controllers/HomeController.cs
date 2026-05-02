using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using mvcproject3.Models;

namespace mvcproject3.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult product()
        {
            productdetails pd = new productdetails()
            {
                id = 0,
                name = "Ramu",
                description="true"

            };
            return View(pd);
        }
        public ActionResult liststd()
        {
            List<student> std = new List<student>()
            {
                new student() { stdid=1,name="Ramu",age=16,Email="ramu@gmail.com",Enrolmentdate=new DateTime(2022, 11,1)},
                new student() { stdid=2,name="Rani",age=17,Email="rani123@gmail.com",Enrolmentdate=new DateTime(2022,11,1)},
                new student() { stdid=3,name="Rahul",age=18,Email="rahul123@gmail.com",Enrolmentdate=new DateTime(2023,1,1)},
                new student() { stdid=4,name="Rajesh",age=19,Email="rajesh2@gmail.com",Enrolmentdate=new DateTime(2022,10,12)},
                new student() { stdid=5,name="Ramesh",age=19,Email="ramesh2@gmail.com",Enrolmentdate=new DateTime(2022,6,12)}
            };
            return View(std);
           
        }
        public ActionResult Studentdetails()
        {
            student std = new student()
            {
                stdid = 1,
                name = "Ramu",
                age = 16,
                Email = "ramu123@gmail.com",
                Enrolmentdate = new DateTime(2023, 12, 1)
            };

            return View(std);
        }
    }
}