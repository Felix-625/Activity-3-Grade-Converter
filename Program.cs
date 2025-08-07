using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grade_Converter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float[] scores = new float[5];
            char[] lettergrade = new char[5];

            for (int i = 0; i < 5; i++) 
            {
                Console.Write($"Enter your score #{i + 1}: ");
                scores[i] = float.Parse( Console.ReadLine() );

                if (scores[i] >= 90 && scores[i] <= 100)
                {
                    lettergrade[i] = 'A';
                }
                else if (scores[i] >= 80) 
                {
                    lettergrade[i] = 'B';
                }
                else if (scores[i] >= 70)
                {
                    lettergrade[i] = 'C';
                }
                else if (scores[i] >= 60)
                {
                    lettergrade[i] = 'D';
                }
                else
                {
                    lettergrade[i] = 'F';
                }
            }
            Console.WriteLine("Grades Result And Feedback\n");

            for(int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Score {i + 1}: {scores[i]} - {lettergrade[i]}: ");

                switch (lettergrade[i])
                {                  
                    case 'A':
                        Console.WriteLine("Excellent\n");
                        break;
                    case 'B':
                        Console.WriteLine("Good Job. Keep it up\n");
                        break;
                    case 'C':
                        Console.WriteLine("You can do better\n");
                        break;
                    case 'D':
                        Console.WriteLine("Do better next time\n");
                        break;
                    case 'F':
                        Console.WriteLine("Sorry. You Failed:(\n");
                        break;

                }
            }
        }
    }
}
