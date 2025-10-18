using DemoApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace DemoApp.Controllers
{
    public class PersonController : Controller
    {
        private static List<PersonModel> initPeople = new List<PersonModel>
        {
            new PersonModel { Id = 1, FirstName = "Juan", LastName = "Pérez" },
            new PersonModel { Id = 2, FirstName = "María", LastName = "Gómez" },
            new PersonModel { Id = 3, FirstName = "Carlos", LastName = "López" }
        };

        private void EnsurePeople()
        {
            if (Session["people"] == null)
            {
                Session["people"] = initPeople.ToList(); // Clonamos la lista
            }
        }

        // GET: Person
        public ActionResult Index()
        {
            EnsurePeople();
            var people = (List<PersonModel>)Session["people"];
            return View(people);
        }

        // GET: Person/Details/5
        public ActionResult Details(int id)
        {
            EnsurePeople();
            var people = (List<PersonModel>)Session["people"];
            if (people == null) return HttpNotFound();

            var person = people.FirstOrDefault(p => p.Id == id);
            if (person == null) return HttpNotFound();

            return View(person);
        }

        // GET: Person/Create
        public ActionResult Create()
        {
            EnsurePeople();
            return View();
        }

        // POST: Person/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PersonModel model)
        {
            try
            {
                EnsurePeople();
                ((List<PersonModel>)Session["people"]).Add(model);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Person/Edit/5
        public ActionResult Edit(int id)
        {
            EnsurePeople();
            var people = (List<PersonModel>)Session["people"];
            if (people == null) return HttpNotFound();

            var person = people.FirstOrDefault(p => p.Id == id);
            if (person == null) return HttpNotFound();

            return View(person);
        }

        // POST: Person/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, PersonModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                EnsurePeople();
                var people = (List<PersonModel>)Session["people"];
                var person = people.FirstOrDefault(p => p.Id == model.Id);
                if (person == null) return HttpNotFound();

                person.FirstName = model.FirstName;
                person.LastName = model.LastName;

                Session["people"] = people; // Guardamos cambios

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Person/Delete/5
        public ActionResult Delete(int id)
        {
            EnsurePeople();
            var people = (List<PersonModel>)Session["people"];
            if (people == null) return HttpNotFound();

            var person = people.FirstOrDefault(p => p.Id == id);
            if (person == null) return HttpNotFound();

            return View(person);
        }

        // POST: Person/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                EnsurePeople();
                var people = (List<PersonModel>)Session["people"];
                if (people == null) return HttpNotFound();

                var person = people.FirstOrDefault(p => p.Id == id);
                if (person == null) return HttpNotFound();

                people.Remove(person);
                Session["people"] = people;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}