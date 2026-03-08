using System.Text;
using System.Diagnostics;

namespace assignment_03;
internal class Program
{
    static void Main(string[] args)
    {

        #region Question01
        // A- Explain why this code is inefficient. Reference what happens in memory.
        /*
         In StringBuilder, it creates a location on the stack and assigns it the address of the heap. 
        StringBuilder doesn't create a new object every time,but rather modifies existing objects, 
        unlike for.com, which creates an object with each iteration.
         */

        // b- Rewrite this code using StringBuilder to be more efficient
        /*
        StringBuilder sp = new StringBuilder();

        for (int i = 1; i <= 5000; i++)
        {
            sp.Append("PROD-");
            sp.Append(i);
            sp.Append(",");
        }
        Console.WriteLine(sp.ToString());
        */

        // c- Add timing code (using Stopwatch) to both versions and report the time difference 

        //StringBuilder
        /*
            var watch = new Stopwatch();
            watch.Start();

            StringBuilder sp = new StringBuilder();

            for (int i = 1; i <= 5000; i++)
            {
                sp.Append("PROD-");
                sp.Append(i);
                sp.Append(",");
            }
            Console.WriteLine(sp.ToString());

            watch.Stop();

            var time = watch.ElapsedMilliseconds;
            Console.WriteLine($"the time is = {time}");
        */

        //string 
        /*
        var watch2 = new Stopwatch();
        watch2.Start();
            string productList = "";
            for (int i = 1; i <= 5000; i++)
            {
                productList += "PROD-" + i + ",";
            }
        watch2.Stop();

        var time = watch2.ElapsedMilliseconds;
        Console.WriteLine($"the time is = {time}");
        */
        #endregion

        #region Question02
        /*
                  int a = 0 , b = 30 , c = 50 , d = 25 , e ;

                  Console.Write("enter the age : ");
                  int age = int.Parse(Console.ReadLine());

                  Console.WriteLine("Please choose a day from 1 to 7");
                  Console.WriteLine("6 means Friday. 7 means Saturday");
                  Console.Write("enter the day : ");
                  int day = int.Parse(Console.ReadLine());

                  Console.Write("Do you have a student ID? (true/false): ");
                  bool StudentID = bool.Parse(Console.ReadLine());


                switch (day)
                {

                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                        if (age < 5 )
                          {
                            if(StudentID == true)
                            {
                                e = a*20/100;
                                e = a - e;
                                Console.WriteLine( e + "This price includes the discount");
                            }
                            else
                            {
                                Console.WriteLine("Free");
                            }     
                          }

                        else if (age == 5 || age <= 12)
                        {
                            if (StudentID == true)
                            {
                                e = b * 20 / 100;
                                e = b - e;
                                Console.WriteLine(e + "This price includes the discount");
                            }
                            else
                            {
                                Console.WriteLine("30LE");
                            }
                        }

                        else if (age == 13 || age <= 59)
                        {
                            if (StudentID == true)
                            {
                                e = c * 20 / 100;
                                e = c - e;
                                Console.WriteLine(e + "This price includes the discount");
                            }
                            else
                            {
                                Console.WriteLine("50LE");
                            }
                        }

                        else
                        {
                            if (StudentID == true)
                            {
                                e = d * 20 / 100;
                                e = d - e;
                                Console.WriteLine(e + "This price includes the discount");
                            }
                            else
                            {
                                Console.WriteLine("25LE");
                            }
                        }
                        break;


                    case 6:
                    case 7:
                        if (age < 5)
                        {
                            if (StudentID == true)
                            {
                                e = a * 20 / 100;
                                e = a - e;
                                Console.WriteLine(e + "This price includes the discount");
                            }
                            else
                            {
                                Console.WriteLine("Free");
                            }
                        }

                        else if (age == 5 || age <= 12)
                        {
                            if (StudentID == true)
                            {
                                e = b * 20 / 100;
                                e = b - e;
                                e = e + 10;
                                Console.WriteLine(e + "This price includes the discount");
                            }
                            else
                            {
                                Console.WriteLine("30LE");
                            }
                        }

                        else if (age == 13 || age <= 59)
                        {
                            if (StudentID == true)
                            {
                                e = c * 20 / 100;
                                e = c - e;
                                e = e + 10;
                                Console.WriteLine(e + "This price includes the discount");
                            }
                            else
                            {
                                Console.WriteLine("50LE");
                            }
                        }

                        else
                        {
                            if (StudentID == true)
                            {
                                e = d * 20 / 100;
                                e = d - e;
                                e = e + 10;
                                Console.WriteLine(e + "This price includes the discount");
                            }
                            else
                            {
                                Console.WriteLine("25LE");
                            }
                        }
                        break;

                    default:
                        Console.WriteLine("invalid day");
                        break;

                }
        */
        #endregion

        #region Question03

        /*//Traditional Switch Statement
          string fileExtension = ".pdf";
          string filetype;
          
          switch (fileExtension)
          {
            case ".pdf":
                Console.WriteLine(filetype="PDF Document");
                break;
            case ".docx":
                    Console.WriteLine(filetype="Word Document");
                break;
            case ".doc":
                Console.WriteLine(filetype = "Word Document");
                break;
            case ".xlsx":
                Console.WriteLine(filetype = "excel spreadsheet");
                break;
            case ".xls":
                Console.WriteLine(filetype = "excel spreadsheet");
                break;
            case ".jpg":
                Console.WriteLine(filetype = "image file");
                break;
            case ".png":
                Console.WriteLine(filetype = "image file");
                break;
            case ".gif":
                Console.WriteLine(filetype = "image file");
                break;
            default:
                Console.WriteLine("unknown file type");
                break;
        }

        //Switch Expression
        string fileExtension2 = ".pdf";
        string filetype2 = fileExtension2 switch
        {
            ".pdf" => "PDF Document",
            ".docx" => "Word Document",
            ".doc" => "Word Document",
            ".xlsx" => "excel spreadsheet",
            ".xls" => "excel spreadsheet",
            ".jpg" => "image file",
            ".png" => "image file",
            ".gif" => "image file",
            _ => "unknown file type"
        };*/

        #endregion

        #region Question04

        // condition ? true : false;
        /*
         int temperature = 35;
         string weatherAdvice;

         weatherAdvice = temperature < 0
                    ? "Freezing! Stay indoors."
                : temperature < 15
                    ? "Cold! Wear a coat."
                : temperature < 25
                    ? "Pleasant weather."
                : temperature < 35
                    ? "Warm. Stay hydrated."
                    : "Hot! Stay in the shade and drink plenty of water.";
        */


        /*
         
            A slightly complex structure;

            A nested ternary is excellent when you have a single value that returns based on a condition.

            However, if there are many branches, it's preferable to use if-else for easier reading.

         */


        #endregion

        #region Question05

        /*int attempts = 0;
        string password;

        do
        {
            Console.Write("Enter password: ");
            password = Console.ReadLine();

            bool hasUpper = false;
            bool hasDigit = false;
            bool hasSpace = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c))
                    hasUpper = true;

                if (char.IsDigit(c))
                    hasDigit = true;

                if (char.IsWhiteSpace(c))
                    hasSpace = true;
            }

            bool lengthValid = password.Length >= 8;

            if (lengthValid && hasUpper && hasDigit && !hasSpace)
            {
                Console.WriteLine("Password accepted!");
                break;
            }

            Console.WriteLine("Invalid password for the following reasons:");

            if (!lengthValid)
                Console.WriteLine("- Must be at least 8 characters long");

            if (!hasUpper)
                Console.WriteLine("- Must contain at least one uppercase letter");

            if (!hasDigit)
                Console.WriteLine("- Must contain at least one digit");

            if (hasSpace)
                Console.WriteLine("- Spaces are not allowed");

            attempts++;

        } while (attempts < 5);

        if (attempts == 5)
        {
            Console.WriteLine("Account locked");
        }*/

        #endregion

        #region Question06

        /*
        int[] scores = { 95, 82, 47, 60, 73, 91, 38, 55, 67, 88, 40 };

        // (a) Find and display all failing scores (below 50)
        Console.WriteLine("Failing Scores (below 50):");
        foreach (int score in scores)
        {
            if (score < 50)
            {
                Console.WriteLine(score);
            }
        }

        // (b) Find the first score above 90 and stop searching
        foreach (int score in scores)
        {
            if (score > 90)
            {
                Console.WriteLine("First score above 90: " + score);
                break;
            }
        }

        // (c) Calculate class average excluding scores below 40
        int sum = 0;
        int count = 0;

        foreach (int score in scores)
        {
            if (score >= 40)
            {
                sum += score;
                count++;
            }
        }

        double average = (double)sum / count;
        Console.WriteLine("Class average (excluding scores below 40): " + average);

        // (d) Count students in each grade range
        int A = 0, B = 0, C = 0, D = 0, F = 0;

        foreach (int score in scores)
        {
            if (score >= 90 && score <= 100)
                A++;
            else if (score >= 80)
                B++;
            else if (score >= 70)
                C++;
            else if (score >= 60)
                D++;
            else
                F++;
        }

        Console.WriteLine("Grade Distribution:");
        Console.WriteLine("A (90-100): " + A);
        Console.WriteLine("B (80-89): " + B);
        Console.WriteLine("C (70-79): " + C);
        Console.WriteLine("D (60-69): " + D);
        Console.WriteLine("F (Below 60): " + F);

        */

        #endregion
    }
}

