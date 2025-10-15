using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using BudsMVC.Models;

namespace BudsMVC.Controllers
{
    public class MyBudsController : Controller
    {
        private EarBudsEntities db = new EarBudsEntities();

        // GET: MyBuds
        public ActionResult Index()
        {
            return View(db.MyBuds.ToList());
        }

        // GET: MyBuds/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MyBud myBud = db.MyBuds.Find(id);
            if (myBud == null)
            {
                return HttpNotFound();
            }
            return View(myBud);
        }

        // GET: MyBuds/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MyBuds/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "BId,BCompany,BType,BChargerT")] MyBud myBud)
        {
            if (ModelState.IsValid)
            {
                db.MyBuds.Add(myBud);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(myBud);
        }

        // GET: MyBuds/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MyBud myBud = db.MyBuds.Find(id);
            if (myBud == null)
            {
                return HttpNotFound();
            }
            return View(myBud);
        }

        // POST: MyBuds/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "BId,BCompany,BType,BChargerT")] MyBud myBud)
        {
            if (ModelState.IsValid)
            {
                db.Entry(myBud).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(myBud);
        }

        // GET: MyBuds/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MyBud myBud = db.MyBuds.Find(id);
            if (myBud == null)
            {
                return HttpNotFound();
            }
            return View(myBud);
        }

        // POST: MyBuds/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            MyBud myBud = db.MyBuds.Find(id);
            db.MyBuds.Remove(myBud);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
