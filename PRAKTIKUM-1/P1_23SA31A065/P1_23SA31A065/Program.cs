
// comment salah satu projek jika ingin jalankan
//// NIM: 23SA31A065
//using System;

//namespace P1_Dosen
//{
//    class Program
//    {
//        static void Main(String[] args)
//        {
//            int amount = 300000, deposit, withdrawl;
//            int choice, pin = 0;
//            Console.WriteLine("Enter Your 6 Digit PIN: ");
//            pin = int.Parse(Console.ReadLine());
//            while (true)
//            {
//                Console.WriteLine("Welcome To The Ungu Bank ATM Service! \n");
//                Console.WriteLine("1. Current Balance \n");
//                Console.WriteLine("2. Withdrawl \n");
//                Console.WriteLine("3. Deposite\n");
//                Console.WriteLine("4. Cancel \n");
//                Console.WriteLine("--------------------------------------- \n");
//                Console.WriteLine("Enter Your Choices:  \n");
//                choice = int.Parse(Console.ReadLine());

//                switch (choice)
//                {
//                    case 1:
//                        Console.WriteLine("\n Your Current Ballance is Rp. {0}", amount);
//                        break;
//                    case 2:
//                        Console.WriteLine("\n Enter The Withdrawl Amount: ");
//                        withdrawl = int.Parse(Console.ReadLine());
//                        if (withdrawl % 50000 != 0)
//                        {
//                            Console.WriteLine("\n Please Enter The Amount in Above 50000");
//                        }
//                        else if (withdrawl > (amount - 1000))
//                        {
//                            Console.WriteLine("\n Sorry Insufficent Balance");
//                        }
//                        else
//                        {
//                            amount = amount - withdrawl;
//                            Console.WriteLine("\n\n Please Collect Your Cash!! ");
//                            Console.WriteLine("\n Current Balance is Rp:{0}", amount);

//                        }
//                        break;
//                    case 3:
//                        Console.WriteLine("\n Enter The Deposit Amount! ");
//                        deposit = int.Parse(Console.ReadLine());
//                        amount = amount + deposit;
//                        Console.WriteLine("Your Amount Has Been Deposited Succesfully!! ");
//                        Console.WriteLine("Your Total Balance is Rp:{0} ", amount);
//                        break;
//                    case 4:
//                        Console.WriteLine("\n Thank You! ");
//                        break;
//                }
//                Console.WriteLine("\n\n Thanks for Using Ungu Bank ATM Service! \n\n\n");

//            }

//        }
//    }
//}