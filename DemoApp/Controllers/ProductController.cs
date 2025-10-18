using DemoApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DemoApp.Controllers
{
    public class ProductController : Controller
    {
        private static List<ProductModel> initProducts = new List<ProductModel>
        {
            new ProductModel { Id = 1, Precio = 100, Descripcion = "Producto A", Marca = "Marca X" },
            new ProductModel { Id = 2, Precio = 200, Descripcion = "Producto B", Marca = "Marca Y" },
            new ProductModel { Id = 3, Precio = 300, Descripcion = "Producto C", Marca = "Marca Z" }
        };

        // GET: Product
        public ActionResult Index()
        {
            if (Session["products"] == null)
            {
                Session["products"] = initProducts.ToList();
            }

            var products = (List<ProductModel>)Session["products"];
            return View(products);
        }

        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            var products = (List<ProductModel>)Session["products"];
            if (products == null) return HttpNotFound();

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return HttpNotFound();

            return View(product);
        }

        // GET: Product/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        public ActionResult Create(ProductModel model)
        {
            try
            {
                var products = (List<ProductModel>)Session["products"] ?? new List<ProductModel>();
                // Simple id generation
                var nextId = products.Any() ? products.Max(p => p.Id) + 1 : 1;
                model.Id = nextId;
                products.Add(model);
                Session["products"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var products = (List<ProductModel>)Session["products"];
            if (products == null) return HttpNotFound();

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return HttpNotFound();

            return View(product);
        }

        // POST: Product/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, ProductModel model)
        {
            try
            {
                if (!ModelState.IsValid) return View(model);

                var products = (List<ProductModel>)Session["products"];
                var product = products.FirstOrDefault(p => p.Id == model.Id);
                if (product == null) return HttpNotFound();

                product.Precio = model.Precio;
                product.Descripcion = model.Descripcion;
                product.Marca = model.Marca;

                Session["products"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Product/Delete/5
        public ActionResult Delete(int id)
        {
            var products = (List<ProductModel>)Session["products"];
            if (products == null) return HttpNotFound();

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return HttpNotFound();

            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                var products = (List<ProductModel>)Session["products"];
                if (products == null) return HttpNotFound();

                var product = products.FirstOrDefault(p => p.Id == id);
                if (product == null) return HttpNotFound();

                products.Remove(product);
                Session["products"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
