using IDGS904ConBase.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace IDGS904ConBase.Controllers
{
    public class MaestrosController : Controller
    {
        // GET: Maestros
        public ActionResult Index()
        {
            using (var dbMaestros = new EscuelaContext())
            { return View(dbMaestros.Maestros.ToList()); }
        }

        // GET: Maestros/Details/5
        public ActionResult Details(int id)
        {
            using (var dbMaestro = new EscuelaContext())
            {
                return View(dbMaestro.Maestros.Where(x => x.Id == id).FirstOrDefault());
            }
        }

        // GET: Maestros/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Maestros/Create
        [HttpPost]
        public ActionResult Create(Maestro maestro)
        {
            try
            {
                using (var dbMaestro = new EscuelaContext())
                {
                    dbMaestro.Maestros.Add(maestro);
                    dbMaestro.SaveChanges();
                }
                return RedirectToAction("Index");


            }
            catch
            {
                return View();
            }
        }

        // GET: Maestros/Edit/5
        public ActionResult Edit(int id)
        {
            using (var dbMaestro = new EscuelaContext())
                return View(dbMaestro.Maestros.Where(x => x.Id == id).FirstOrDefault());
        }

        // POST: Maestros/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, Maestro maes)
        {
            try
            {
                using (var dbMaestro = new EscuelaContext())
                {
                    dbMaestro.Entry(maes).State = EntityState.Modified;
                    dbMaestro.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Maestros/Delete/5
        public ActionResult Delete(int id)
        {
            using (var dbMaestro = new EscuelaContext())
            {
                return View(dbMaestro.Maestros.Where(x => x.Id == id).FirstOrDefault());
            }
        }

        // POST: Maestros/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                using (var dbMaestro = new EscuelaContext())
                {
                    Maestro maes = dbMaestro.Maestros.Where(x => x.Id == id).FirstOrDefault();
                    dbMaestro.Maestros.Remove(maes);
                    dbMaestro.SaveChanges();
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
