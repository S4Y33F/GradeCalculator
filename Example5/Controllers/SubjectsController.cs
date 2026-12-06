using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Example5.Controllers
{
    public class SubjectsController : Controller
    {
        // GET: Subjects
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult Grades()
        {
            //Lecture example: Code refactored here from the View to the Controller to handle
            //the logic of converting marks to letter grades.

            var letter = "";
            if (Request.HttpMethod == "POST")
            {
                // Handle POST logic here, e.g., process form data
                var marks = Convert.ToDecimal(Request["txtGrade"]);

                if (marks >= 90)
                {
                    letter = "HD";
                }
                else if (marks >= 70)
                {
                    letter = "D";
                }
                else if (marks >= 60)
                {
                    letter = "C";
                }
                else if (marks >= 50)
                {
                    letter = "P";
                }
                else
                {
                    letter = "F";
                }
            }

            ViewBag.Letter = letter;


            return View();

        }
    }
}