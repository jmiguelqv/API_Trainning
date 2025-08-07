using Hyland.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UnityAPI;
using WEB.API.Training.Models;

namespace WEB.API.Training.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            ViewBag.Message = "Please enter your credentials.";
            return View(new LoginViewModel());
        }
        [HttpPost]
        public ActionResult Index(LoginViewModel loginViewModel)
        {
            try
            {
                Connection connection = new Connection();
                var app = connection.Connect(loginViewModel.Username, loginViewModel.Password);
                Session["OnBaseApp"] = app;
                if (app == null)
                {
                    ViewBag.Message = "Error al conectar: la aplicación es nula.";
                    return View(loginViewModel);
                }

                Session["OnBaseApp"] = app;
                ViewBag.Message = "Conectado como: " + app.CurrentUser.Name;
                return RedirectToAction("Archivos","Home");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error al conectar: " + ex.Message;
            }
            return View();
        }

        public ActionResult Dashboard()
        {
            if (Session["OnBaseApp"] == null)
            {
                return RedirectToAction("Index");
            }
            var app = (Hyland.Unity.Application)Session["OnBaseApp"];
            ViewBag.User = "Conectado como: " + app.CurrentUser.Name;
            return View();
        }


        public ActionResult Logout()
        {
            if (Session["OnBaseApp"] != null)
            {
                var app = (Hyland.Unity.Application)Session["OnBaseApp"];
                Connection connection = new Connection();
                connection.Disconnect(app);
                Session["OnBaseApp"] = null;
            }
            return RedirectToAction("Index");
        }

    }
}