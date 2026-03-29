using System;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Text;

namespace Ass3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 
            // A :The code is inefficient because the string type in C# is immutable, meaning it cannot be modified after it is created.
            //B: 

            //StringBuilder sb = new StringBuilder();

            //for (int i = 1; i <= 5000; i++)
            //{
            //  sb.Append(i);
            //sb.Append(",");
            //}

            // string result = sb.ToString();

            //C
            /* Stopwatch sw1 = Stopwatch.StartNew();

             string result = "";
             for (int i = 1; i <= 5000; i++)
             {
                 result += i + ",";
             }

             sw1.Stop();
             Console.WriteLine("String time: " + sw1.ElapsedMilliseconds + " ms");


             // StringBuilder
             Stopwatch sw2 = Stopwatch.StartNew();

             StringBuilder sb = new StringBuilder();
             for (int i = 1; i <= 5000; i++)
             {
                 sb.Append(i);
                 sb.Append(",");
             }

             string result2 = sb.ToString();

             sw2.Stop();
             Console.WriteLine("StringBuilder time: " + sw2.ElapsedMilliseconds + " ms");*/


            #endregion
            #region Q2
            /*double price = 0;
            Console.WriteLine("Enter Your Age");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Day Of The Week");
            int day = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Have A Student ID?");
            string studentId = Console.ReadLine().ToLower();
            bool hasstudentId = studentId == "yes";

            if (age < 5)
            {
                Console.WriteLine("Base Price: Free (Age under 5)");

            }
            else if (age >= 5 && age <= 12)
            {
                price += 30;
                Console.WriteLine("Base Price: 30 LE (Age 5-12)");
            }
            else if (age >= 13 && age <= 59)
            {
                price += 50;
                Console.WriteLine("Base Price: 50 LE (Age 13-59)");
            }
            else
            {
                price += 25;
                Console.WriteLine("Base Price: 25 LE (Age 60+)");
            }

            if (price >0 &&(day == 6|| day == 7))
            {
                price += 10;
                Console.WriteLine("Weekend surcharge: +10 LE");
               
            }
            if (price >0 && hasstudentId == true)
            {
                price = price * 0.8;
                Console.WriteLine("Student discount: -20%");
            }


            Console.WriteLine("----------------------");
            Console.WriteLine("Final Ticket Price: " + price + " LE");
            */

            #endregion
            #region Q3
            /*string fileExtension = ".pdf";
            string fileType;
            switch (fileExtension)
            {
                case ".pdf":
                    fileType = "PDF Document";
                    break;
                case ".docx":
                case ".doc":
                    fileType = "Word Document";
                    break;
                case ".xlsx":
                case ".xls":
                    fileType = "Excel Spreadsheet";    
                    break;
                case ".jpg":
                case ".png":
                case ".gif":
                    fileType = "Image File";
                    break;
                default:
                    fileType = "Unknown File Type";
                    break;
            }
            Console.WriteLine(fileType);*/
            #endregion
            #region Q4
            /* int temp = 35;

             string weatherAdvice = temp < 0 ? "Freezing! Stay indoors" : temp < 15 ? "Cold. Wear a jacket" : temp < 25 ? "Pleasant Weather" : temp < 35 ? "Warm. Stay hydrated" : "Hot! Avoid sun exposure";
             Console.WriteLine(weatherAdvice);
             The ternary operator is useful for simple decisions, while if-else statements are better for complex logic and multiple conditions because they improve readability and maintainability.*/
            #endregion
            #region Q5
            /*String password;
            int attempts = 0;
            bool succ=false;
            bool hasDigit = false;
            bool hasUpper = false;
            bool hasSpace= false;
            do
            {
                Console.WriteLine("Enter the password");
                password = Console.ReadLine();
                foreach (var item in password)
                {
                    if (Char.IsDigit(item))
                    {
                        hasDigit = true;
                    }
                    else if (char.IsUpper(item))
                    {
                        hasUpper = true;
                    }
                    else if (char.IsWhiteSpace(item))
                    {
                        hasSpace = true;
                    }

                }
                bool lengthValid = password.Length >= 8;
                if (lengthValid && !hasSpace && hasUpper && hasDigit)
                {
                    Console.WriteLine("Password accepted!");
                    succ = true;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid password:");
                    if (!hasDigit)
                    {
                        Console.WriteLine("At least one digit");
                    }
                    if (!hasUpper)
                    {
                        Console.WriteLine("At least one uppercase letter");
                    }
                    if (hasSpace)
                    {
                        Console.WriteLine("No spaces allowed");
                    }
                    if (!lengthValid)
                    {
                        Console.WriteLine("Minimum 8 characters");
                    }
                    attempts++;
                }



            } while (attempts < 5);
            
                if (!succ)
                {
                    Console.WriteLine("Account locked");
                }*/




            #endregion
            #region Q6
            
            int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };
            //A
            /*for (int i = 0; i < scores.Length; i++)
            {
                if (scores[i] < 50)
                {
                    Console.WriteLine(scores[i]);
                }
            }*/
            //b
            /*for (int i = 0; i < scores.Length; i++)
            {
                if (scores[i] > 90)
                {
                    Console.WriteLine(scores[i]);
                    break;
                }
            }*/
            //c
            /*int len = 0;
            int clac = 0;
            int avg = 0;
            for (int i = 0; i < scores.Length; i++)
            {
                if (scores[i] > 40)
                {
                    clac += scores[i];
                    len++;
                }
            }
            avg = clac / len;
            Console.WriteLine(avg);*/
            //d
            /*int a = 0;
            int b = 0;
            int c = 0;
            int d = 0;
            int f = 0;
            
            
            for (int i = 0; i < scores.Length; i++)
            {
                if (scores[i] >= 90 && scores[i] <= 100)
                {
                    a++;
                }
                else if (scores[i] >= 80 && scores[i] <= 89)
                {
                    b++;
                }
                else if (scores[i] >= 70 && scores[i] <= 79)
                { c++; }
                else if (scores[i] >= 60 && scores[i] <= 69)
                {
                    d++;
                }
                else
                {
                    f++;
                }

            }
            Console.WriteLine("a = " + a + "  / b = " + b + " / c = " + c + " / d = " + d + " / f = " + f);*/

            #endregion

        }
    }
}
