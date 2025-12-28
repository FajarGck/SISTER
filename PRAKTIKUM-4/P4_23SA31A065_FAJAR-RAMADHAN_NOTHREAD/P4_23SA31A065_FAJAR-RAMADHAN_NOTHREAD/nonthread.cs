using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



// NIM 23SA31A065
namespace P4_23SA31A065_FAJAR_RAMADHAN_NOTHREAD
{
    class nonthread
    {
        public void kuliah()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Kuliah ke - {0}", i);
            }
        }
        public void rapat()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Rapat ke - {0}", i);
            }
        }
    }
}
