using Tacin.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Tacin.Controllers
{
    public class ProfileController : Controller
    {
        // In-memory list
        static List<Students> students = new List<Students>();

        // GET: Profile
        public ActionResult Index()
        {
            return View(students);
        }

        // GET: Profile/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Profile/Create
        [HttpPost]
        public ActionResult Create(Students s)
        {
            s.Id = students.Count + 1;
            students.Add(s);
            return RedirectToAction("Index");
        }

        // GET: Profile/Edit/1
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            var student = students.FirstOrDefault(x => x.Id == id.Value);
            if (student == null)
                return HttpNotFound();

            return View(student);
        }

        // POST: Profile/Edit
        [HttpPost]
        public ActionResult Edit(Students s)
        {
            var existing = students.FirstOrDefault(x => x.Id == s.Id);
            if (existing != null)
            {
                existing.Name = s.Name;
                existing.Age = s.Age;
                existing.Grade = s.Grade;
                existing.Section = s.Section;
            }
            return RedirectToAction("Index");
        }

        // GET: Profile/Delete/1
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            var student = students.FirstOrDefault(x => x.Id == id.Value);
            if (student == null)
                return HttpNotFound();

            students.Remove(student);
            return RedirectToAction("Index");
        }
    }
}
