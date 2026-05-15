using System;

namespace metoda_test1
{
    class Program
    {
        static void Main()
        {
             CalculareMedie("Matematica" ,6,7);
             CalculareMedie("Engleza" ,8,7);
             CalculareMedie("Istoria" ,4,6);

        }
        static void CalculareMedie(string materia , double nota1 , double nota2)
        {
            double medie = (nota1 + nota2)/2;

            Console.WriteLine("Materia :" + materia ); 
            Console.WriteLine("Media :" + medie );
        }
    }
}