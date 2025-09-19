using System;
using System.Data.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JojoShop.Models;
using PagedList;
using System.Runtime.InteropServices;
using System.Web.UI;
using System.Collections;

namespace JojoShop.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index(int? page,int category = 1, string SearchString="")
        {   JojoShopDBContext db = new JojoShopDBContext();
            if (SearchString != "")
            {
                var sanPham = db.Products.Include(s => s.Category).Where(x => x.ProName.ToUpper().Contains(SearchString.ToUpper()));
            }
            var pageNumber = page ?? 1;
            var pageSize = 8;
            var listProduct = db.Product_Category
                                .OrderBy(p => p.ProId)
                                .Where(pro => pro.CatId == category)
                                .ToPagedList(pageNumber, pageSize);
            return View(listProduct);
        }
        public ActionResult Home(int? page, int sold = 80)
        {
            JojoShopDBContext db = new JojoShopDBContext();
            var pageNumber = page?? 1;
            var pageSize = 8;
            var listProduct = db.Products
                                .OrderBy(p => p.ProId)
                                .Where(pro => pro.Sold >= sold)
                                .Include(cat => cat.Category)
                                .ToPagedList(pageNumber, pageSize);
            return View(listProduct);
        }

        public ActionResult Details(int id) 
        {
            JojoShopDBContext db = new JojoShopDBContext();
            Product_Category product = db.Product_Category.Find(id);
            return View(product);
        }
        public ActionResult About() 
        { 
               return View();
        }
    }
}