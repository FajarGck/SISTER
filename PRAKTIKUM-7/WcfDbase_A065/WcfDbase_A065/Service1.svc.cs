using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using WcfDbase_A065.Entity;

namespace WcfDbase_A065
{
    public class Service1 : IEmployee
    {

        DataSet ds;

        public List<Pegawai> getPegawaiByName(string name)
        {
            string query = "select a.nip, a.nama, a.jenis_kelamin, a.alamat, b.nama_jabatan " +
                   "from pegawai a, jabatan b " +
                   "where a.kode_jabatan = b.kode_jabatan " +
                   "and a.nama like '%" + name + "%'";
            ds = Fungsi.dataGrid(query, "pegawai");
            List<Pegawai> list = new List<Pegawai>();
            foreach (DataRow item in ds.Tables[0].Rows)
            {
                Pegawai p = new Pegawai();
                p.Nip = item["nip"].ToString();
                p.Nip = item["nip"].ToString();
                p.Nama = item["nama"].ToString();
                p.Jenis_kelamin = item["jenis_kelamin"].ToString();
                p.Alamat = item["alamat"].ToString();
                p.Nama_jabatan = item["nama_jabatan"].ToString();
                list.Add(p);
            }
            return list;
        }

        public List<Pegawai> getPegawaiList()
        {
            string query = "SELECT a.nip, a.nama, a.jenis_kelamin, a.alamat, b.nama_jabatan FROM pegawai a, jabatan b WHERE a.kode_jabatan = b.kode_jabatan";
            ds = Fungsi.dataGrid(query, "pegawai");

            List<Pegawai> list = new List<Pegawai>();

            if (ds == null || ds.Tables.Count == 0) return list;
            foreach (DataRow item in ds.Tables[0].Rows) 
            {
                Pegawai p = new Pegawai();
                p.Nip = item["nip"].ToString();
                p.Nama = item["nama"].ToString();
                p.Jenis_kelamin = item["jenis_kelamin"].ToString();
                p.Alamat = item["alamat"].ToString();
                p.Nama_jabatan = item["nama_jabatan"].ToString();
                list.Add(p);
            }
            return list;
        }
    }
}
