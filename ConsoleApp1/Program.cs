using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        class Object
        {

            public void Output(string text)
            {
                Console.WriteLine(text);
            }
        }

        class Washer : Object
        {
            protected int number = 0;



            public void WashNumber()
            {


                Console.WriteLine("Podaj Numer Prania 1..12: ");
                number = int.Parse(Console.ReadLine());

                if (number > 0 && number < 13)
                {
                    Output("Program został ustawiony");

                }
                else
                {
                    Output("Nie prawidłowy numer  prania");
                }

            }
        }
            class Vacuum : Object
            {
            protected bool enabled = false;
                
                public void On()
                {
                 enabled = true;
                Output("Odkurzacz Włączono");
                Output("Odkurzacz Wyładował Się");

            }
            public void Off()
            {
                if(enabled)
                {
                    enabled = false;
                    Output("Odkurzacz Wyłączono");
                }
               
            }


            }


        static void Main(string[] args)
        {
            Washer washer = new Washer();
            washer.WashNumber();
            Vacuum vacuum = new Vacuum();
            vacuum.On();
            vacuum.Off();
        }
    }
}
