using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// NIM: 23SA31A065
namespace P1_23SA31A065
{
    class Tugas
    {
        static void Main(String[] args)
        {
            int amount = 100000, deposit, withdrawl, choice, jenis;
            while (true)
            {
                Console.WriteLine("SELAMAT DATANG DI APLIKASI MANAJEMEN KEUANGAN PRIBADI \n");
                Console.WriteLine("1. Lihat Saldo \n");
                Console.WriteLine("2. Jenis \n");
                Console.WriteLine("3. Keluar \n");
                Console.WriteLine("--------------------------------------- \n");
                Console.Write("Masukan Pilihan Menu Anda!: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n Saldo Kamu Saat ini Rp. {0}", amount);
                        break;
                    case 2:
                        Console.WriteLine("\n 1. Pemasukan ");
                        Console.WriteLine("\n 2. Pengeluaran ");
                        Console.WriteLine("\n --------------------------- ");
                        Console.Write("Apa Jenis Yang Anda Pilih: ");
                        jenis = int.Parse(Console.ReadLine());

                        if (jenis == 1)
                        {
                            Console.Write("\n Masukan Jumlah Pemasukan Rp. ");
                            deposit = int.Parse(Console.ReadLine());
                            amount = amount + deposit;
                            Console.WriteLine("\n Pemasukan Berhasil Ditambahkan!! ");
                            Console.WriteLine(" Total Saldo Anda Menjadi Rp:{0} ", amount);
                            break;
                        }
                        else if (jenis == 2)
                        {
                            Console.Write("Masukan Jumlah Pengeluaran Anda Rp. ");
                            withdrawl = int.Parse(Console.ReadLine());
                            if (withdrawl > amount)
                            {
                                Console.WriteLine("\n Jumlah Saldo Anda Tidak Cukup Untuk Memenuhi Pengeluaran Anda!! ");
                            }
                            else
                            {
                                amount = amount - withdrawl;
                                Console.WriteLine("\n\n Pengeluaran Berhasil Ditambahkan!! ");
                                Console.WriteLine("\n Saldo Anda Menjadi Rp:{0}", amount);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Tidak Ada Pilihan Itu ya!!");
                        }
                        break;
                    case 3:
                        Console.WriteLine("\n TerimaKasih! ");
                        break;

                }
                Console.WriteLine("\n\n Sampai Jumpa ! \n\n\n");
                    
            }

        }
    }
}
