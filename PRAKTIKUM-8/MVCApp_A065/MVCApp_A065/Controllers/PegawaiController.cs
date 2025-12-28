using MVCApp_A065.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace MVCApp_A065.Controllers
{
    public class PegawaiController : ApiController
    {
        IPegawaiRepository repository = new PegawaiModel();
        // GET api/values
        [HttpGet]
        public IEnumerable<pegawai> Get()
        {
            return repository.GetAll();
        }

        // GET api/values/5
        [HttpGet]
        public pegawai Get(string id)
        {
            pegawai p = repository.GetById(id);
            return p;
        }

        // POST api/values
        [HttpPost]
        public void PostPegawai(pegawai p)
        {
            repository.Add(p);
        }

        // PUT api/values/5
        [HttpPut]
        public void PutPegawai(pegawai p)
        {
            if (repository.update(p) == 0)
            {
                throw new HttpResponseException(HttpStatusCode.NotFound);
            }
        }

        // DELETE api/values/5
        [HttpDelete]
        public void DeletePegawai(string id)
        {
            repository.Delete(id);
        }
    }
}
