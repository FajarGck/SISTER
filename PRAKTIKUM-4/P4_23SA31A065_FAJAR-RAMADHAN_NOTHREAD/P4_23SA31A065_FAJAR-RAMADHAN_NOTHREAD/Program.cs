using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


// NIM: 23SA31A065
namespace P4_23SA31A065_FAJAR_RAMADHAN_NOTHREAD
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("*******************");
            Console.WriteLine("Mulai Keseharian");
            Console.WriteLine("*******************");
            nonthread tid1 = new nonthread();

            tid1.kuliah();
            tid1.rapat();
            Console.WriteLine("*******************");
            Console.WriteLine("Selesai....");
            Console.WriteLine("*******************");
            Console.ReadLine();
        }
    }
}
