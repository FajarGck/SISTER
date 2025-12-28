using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using PrakSister5_23SA31A065.Services;

namespace PrakSister5_23SA31A065.Controllers
{
    public class ProdukController : ApiController
    {
        private readonly XMLProduk prodServices = new XMLProduk();

        // GET: Produk
        public IEnumerable<Produk> GetProduks()
        {
            return prodServices.TampilProduk();
        }

        // menambah produk baru
        [HttpPost]

        public IHttpActionResult TambahProduk([FromBody] Produk produkBaru)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Data Tidak Valid");

            }
            prodServices.TambahProduk(produkBaru);
            return Ok(produkBaru);
        }
    }
}