using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVCApp_A065.Models
{
    interface IPegawaiRepository
    {
        IEnumerable<pegawai> GetAll();
        pegawai GetById(string nip);
        int update(pegawai emp);
        pegawai Add(pegawai emp);
        void Delete(string nip);
    }
}
