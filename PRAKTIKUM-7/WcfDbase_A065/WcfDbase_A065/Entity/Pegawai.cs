using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WcfDbase_A065.Entity
{
	public class Pegawai
	{
		string nip, nama, jenis_kelamin, alamat, nama_jabatan;

        public string Nip { get => nip; set => nip = value; }
        public string Nama { get => nama; set => nama = value; }
        public string Jenis_kelamin { get => jenis_kelamin; set => jenis_kelamin = value; }
        public string Alamat { get => alamat; set => alamat = value; }
        public string Nama_jabatan { get => nama_jabatan; set => nama_jabatan = value; }
    }
}