using System;

namespace LoginConsola
{
    class Program
    {
        static void Main(string[] args) 
        {
            Console.WriteLine("SISTEMA LOGIN");
            Console.WriteLine("Ingrese su usuario: ");
            string usuario = Console.ReadLine();
            Console.WriteLine("Ingrese su Contraseña: ");
            int password = int.Parse(Console.ReadLine());

           /* if ((usuario == "jperez") && (password == 123456))
            {
                Console.WriteLine("Bienvenido al sistema");

            }
            else { Console.WriteLine("Error de acceso"); }*/

            if ((usuario == "jperez") || (password == 123456))
            {
                Console.WriteLine("Bienvenido al sistema");

            }
            else { Console.WriteLine("Error de acceso"); }

        }
    
    }

}
