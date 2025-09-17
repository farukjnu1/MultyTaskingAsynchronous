using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MultyTaskingAsynchronous
{
    class Program
    {
        // Q. Multy Tasking & Asynchronous:
        static void Main(string[] args)
        {
            Console.WriteLine("C# MultiTasking Test");
            Console.WriteLine("Press 'A' for asynchronous. Press 'S' for synchronous");
            string syncAsync = Console.ReadLine();
            if (syncAsync == "A")
            {
                // Creating and initializing threads 
                Thread thr1 = new Thread(GetNumber);
                Thread thr2 = new Thread(GetAlphabet);
                thr1.Start();
                thr2.Start();
            }
            else if (syncAsync == "S")
            {
                // Calling static methods 
                GetNumber();
                GetAlphabet();
            }
            else
            {
                Console.WriteLine("You press wrong key.");
            }

            Console.ReadKey();
        }

        // static method one 
        public static void GetNumber()
        {

            // It prints numbers from 0 to 10 
            for (int i = 0; i <= 10; i++)
            {

                Console.WriteLine("GetNumber is : {0}", i);

                // When the value of I is equal to  
                // 3 then this method sleeps for  
                // 5 seconds and after 5 seconds  
                // it resumes its working 
                if (i == 3)
                {
                    for (int k = 5; k > 0; k--)
                    {
                        Console.WriteLine("GetNumber is : paused for five seconds, back in {0}", k);
                        Thread.Sleep(1000);
                    }          
                }
            }
        }

        // static method two 
        public static void GetAlphabet()
        {

            // It prints alphabet from 'A' to 'J'
            
            char ch = 'A';
            for (int j = 0; j < 10; j++)
            {
                Console.WriteLine("GetAlphabet is : {0}", ch++);
            }
                
        }

    }
}
