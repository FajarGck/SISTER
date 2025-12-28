using System;
using System.IO;

//NIM:23SA31A065

namespace P2_23SA31A065
{
    class Program {
        static void Main(String[] args)
        {

            // PRAKTIKUM

            //string folder = @"D:\Colleges\Semester 5\SISTER\PRAKTIKUM 2\";
            //string filename = "testing.txt";
            //string fullpath = folder + filename;
            //string[] singer = {"Yoasobi", "Yorushika", "Taylor Swift", "Ed Sheran"};
            //File.WriteAllLines(fullpath, singer);
            //string readtext = File.ReadAllText(fullpath);
            //Console.WriteLine(readtext);


            // PRAKTIKUM ARRAY

            //using (StreamWriter writer = new StreamWriter(fullpath))
            //{
            //    writer.WriteLine("No more hiding");
            //    writer.WriteLine("I'll be shining");
            //    writer.WriteLine("Like i born to be!!!");
            //    writer.WriteLine("Cause we're hunter voices stronger now I believe!!!");
            //    writer.WriteLine("We're Going UP! UP! its our moment");

            //}


            // TUGAS STREAMWRITER
            //string folder = @"D:\Colleges\Semester 5\SISTER\PRAKTIKUM 2\";
            //string filename = "DataMahasiswa.txt";
            //string fullpath = folder + filename;
            //using (StreamWriter writer = new StreamWriter(fullpath))
            //{
            //    writer.WriteLine("Nama: Fajar Ramadhan");
            //    writer.WriteLine("NIM: 23SA31A065");
            //    writer.WriteLine("KELAS: TI23B");
            //    writer.WriteLine("UTS: 90");
            //    writer.WriteLine("UAS: 99");

            //}
            //String readText = File.ReadAllText(fullpath);
            //Console.WriteLine(readText);

            // TUGAS WriteAllLines
            string folder = @"D:\Colleges\Semester 5\SISTER\PRAKTIKUM 2\";
            string filename = "DataMahasiswa.txt";
            string fullpath = folder + filename;
            string[] singer = { "Nama: Fajar", "NIM: 23SA31A065", "KELAS: TI23B", "UTS: 88", "UAS: 90" };
            File.WriteAllLines(fullpath, singer);
            string readtext = File.ReadAllText(fullpath);
            Console.WriteLine(readtext);

        }
    }




}
