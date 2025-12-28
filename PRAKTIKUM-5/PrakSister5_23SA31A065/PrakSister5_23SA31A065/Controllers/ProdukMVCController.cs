using PrakSister5_23SA31A065.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PrakSister5_23SA31A065.Controllers
{
    public class ProdukMVCController : Controller
    {

        private readonly XMLProduk prodService = new XMLProduk();

        // GET: ProdukMVC
        public ActionResult Index()
        {
            var produk = prodService.TampilProduk();
            return View(produk);
        }
    }
}