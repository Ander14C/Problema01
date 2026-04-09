using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Ejercicio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lista lista = new Lista();
            Random r = new Random();
            int op;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("       MENÚ       ");
                Console.WriteLine("[------------------]");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("1. Registrar");
                Console.WriteLine("2. Mostrar");
                Console.WriteLine("0. Salir");
                Console.Write("Opcion: ");
                op = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (op)
                {
                    case 1:
                        Registro reg = new Registro();

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("Ingrese su Nombre completo: ");
                        reg.Nombre = Console.ReadLine();

                        Console.Write("Ingrese su Edad: ");
                        reg.Edad = int.Parse(Console.ReadLine());

                        reg.GenerarCodigo(r);
                        reg.GenerarCorreo();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        string[] cursos = { "Matematica", "Lenguaje", "Historia" }; // Arreglo de cursos

                        for (int i = 0; i < 3; i++) // Ciclo para ingresar las notas de cada curso
                        {
                            Console.WriteLine("Curso: " + cursos[i]); // "cursos[i]" sirve para mostrar el nombre del curso actual
                            for (int j = 0; j < 3; j++) // Ciclo para ingresar las 3 notas de cada curso, "j < 3" porque hay 3 notas por curso y "j++" para avanzar a la siguiente nota
                            {
                                Console.Write("Nota " + (j + 1) + ": "); // "j + 1" para mostrar el número de la nota (1, 2, 3) en lugar de (0, 1, 2)
                                reg.Notas[i, j] = int.Parse(Console.ReadLine()); //reg.Notas[i, j] para almacenar la nota ingresada en la posición correspondiente del arreglo de notas (i para el curso y j para la nota dentro del curso)
                            }
                        }
                        lista.Insertar(reg);
                        break;

                    case 2:
                        lista.Mostrar();
                        Console.ReadKey();
                        break;
                }

            } while (op != 0);
        }
    }
}
