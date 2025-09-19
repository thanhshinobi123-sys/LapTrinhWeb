using JojoShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JojoShop.Controllers
{
    public class CreateController : Controller
    {
        // GET: Create
        JojoShopDBContext db = new JojoShopDBContext();
        [Authorize(Roles="Admin")]
        public ActionResult Create()
        {
            ViewBag.CatId = new SelectList(db.Categories, "Id", "CatName");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public ActionResult Create([Bind(Include = "ProId,ProName,ProImage,ProPrice,CatId,Sold,PartID")] Product product)
        {

            //var q = db.Products.Add(model);
            //db.SaveChanges();
            //return RedirectToAction("Create");
            if (ModelState.IsValid)
            {
                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Create");
            }

            ViewBag.CatId = new SelectList(db.Categories, "Id", "CatName", product.CatId);
            return View(product);
        }

    }
}