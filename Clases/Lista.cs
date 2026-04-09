using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Lista
    {
        public Nodo primero = null;

        public void Insertar(Registro r)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = r;

            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                Nodo temp = primero;

                while (temp.siguiente != null)
                {
                    temp = temp.siguiente;
                }

                temp.siguiente = nuevo;
            }
        }

        public void Mostrar()
        {
            Nodo temp = primero;

            while (temp != null)
            {
                Registro r = temp.dato; // Obtiene los datos del nodo actual
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("Codigo: " + r.Codigo);
                Console.WriteLine("Nombre: " + r.Nombre);
                Console.WriteLine("Edad: " + r.Edad);
                Console.WriteLine("Correo: " + r.Correo);

                string[] cursos = { "Matematica", "Lenguaje", "Historia" }; // Lista de los tres cursos

                for (int i = 0; i < 3; i++) // int i para recorrer cursos (filas), i < 3 porque hay 3 cursos y i++ para avanzar al siguiente curso
                {
                    Console.Write(cursos[i] + ": "); // Muestra nombre del curso
                    for (int j = 0; j < 3; j++) // int j para recorrer notas (columnas), j < 3 porque hay 3 notas por curso y j++ para avanzar a la siguiente nota. (lo mismo que arriba xd)
                    {
                        Console.Write(r.Notas[i, j] + " ");
                    }
                    Console.WriteLine(); // Salto de línea después de mostrar las notas de cada curso
                }
                Console.WriteLine("------------------------------------------");
                temp = temp.siguiente;
            }
        }
    }
}

 