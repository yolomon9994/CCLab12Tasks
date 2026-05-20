using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CCLab12Tasks.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Result(int? type)
        {
            string personality = "";

            if (type == null)
            {
                return RedirectToAction("Index");
            }

            switch (type)
            {
                case 1:
                    personality = "You are creative and imaginative.";
                    break;

                case 2:
                    personality = "You are calm and emotionally balanced.";
                    break;

                case 3:
                    personality = "You are playful and social.";
                    break;

                case 4:
                    personality = "You are adventurous and ambitious.";
                    break;

                case 5:
                    personality = "You are intelligent and analytical.";
                    break;

                case 6:
                    personality = "You are confident and fearless.";
                    break;

                default:
                    personality = "Unique personality!";
                    break;
            }

            ViewBag.Personality = personality;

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
    }
}