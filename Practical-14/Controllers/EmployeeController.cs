using Practical_14.Models;
using Practical_14.Models.Interfaces;
using Practical_14.Models.Services;
using System;
using System.Net;
using System.Web.Mvc;

namespace Practical_14.Controllers
{
    public class EmployeeController : Controller
    {
        public readonly IEmployeeRepository repo = new EmployeeRepository();
        // GET: Employee
        public ActionResult Index()
        {
            return View(repo.GetAll());
        }

        // GET: Employee/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var emp = repo.GetById(id.Value);

            if (emp == null)
                return HttpNotFound();

            return View(emp);
        }

        // GET: Employee/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name,DOB,Age")] Employee emp)
        {
            if (ModelState.IsValid)
            {
                repo.Insert(emp);
                repo.Save();
                return RedirectToAction("Index");
            }
            return View(emp);
        }

        // GET: Employee/Edit/5
        public ActionResult Edit(int id)
        {
            var emp = repo.GetById(id);

            if (emp == null)
                return HttpNotFound();

            return View(emp);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,DOB,Age")] Employee emp)
        {
            if (ModelState.IsValid)
            {
                repo.Update(emp);
                repo.Save();
                return RedirectToAction("Index");
            }

            return View(emp);
        }

        // GET: Employee/Delete/5
        public ActionResult Delete(int id)
        {
            var emp = repo.GetById(id);

            if (emp == null)
                return HttpNotFound();

            return View(emp);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            repo.Delete(id);
            repo.Save();
            return RedirectToAction("Index");
        }

        public ActionResult Search(string s, int page = 1)
        {
            int pageSize = 10;

            var employees = repo.Search(s, page, pageSize);
            int totalCount = repo.GetSearchCount(s);

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.CurrPage = page;

            return PartialView("_EmployeeList", employees);
        }
    }
}
