using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace WcfCalculator_A065
{
    public class Service1 : ICalculator
    {
        public double bagi(double a, double b)
        {
            return a / b;
        }

        public int kali(int a, int b)
        {
            return a * b;
        }

        public int kurang(int a, int b)
        {
            return a - b;
        }

        public int tambah(int a, int b)
        {
            return a + b;
        }
    }
}
