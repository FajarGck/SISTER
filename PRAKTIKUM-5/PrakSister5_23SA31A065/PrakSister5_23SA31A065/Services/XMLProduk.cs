using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Web.Hosting;
using System.Xml.Serialization;


namespace PrakSister5_23SA31A065.Services
{
	public class XMLProduk
	{
		private readonly string xmlFilePath = HostingEnvironment.MapPath("/App_Data/produk.xml");

        public List<Produk> TampilProduk()
		{
			if (!File.Exists(xmlFilePath)) return new List<Produk>();

			XmlSerializer serializer = new XmlSerializer(typeof(List<Produk>));
			using (FileStream fs = new FileStream(xmlFilePath, FileMode.Open))
			{
				return (List<Produk>)serializer.Deserialize(fs);

			}
		}

		public void TambahProduk(Produk pr)
		{
			var prod = TampilProduk();
			pr.Kode_Produk = prod.Any() ? prod.Max(p => p.Kode_Produk) + 1 : 1;
			prod.Add(pr);

			XmlSerializer serializer = new XmlSerializer(typeof(List<Produk>));
			using (FileStream fs = new FileStream(xmlFilePath, FileMode.Create))
			{
				serializer.Serialize(fs, prod);
			}
		}
	}
}