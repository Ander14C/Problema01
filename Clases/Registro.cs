using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Registro
    {
        public string Codigo; 
        public string Nombre; 
        public int Edad; 
        public string Correo; 
        public int[,] Notas = new int[3, 3]; // Matriz de notas (3 cursos x 3 notas)

        public void GenerarCodigo(Random r)
        {
            int num = r.Next(1000, 10000);
            Codigo = "N00" + num + "P";
        }

        public void GenerarCorreo()
        {
            string[] partes = Nombre.Split(' '); //Split divide un texto en partes. EJM: "Anderson Cruzado" -> ["Anderson", "Cruzado"]
            string iniciales = "";

            foreach (string p in partes) // string p representa cada parte del nombre (Anderson, Cruzado) y int partes es el arreglo que contiene esas partes
            {
                iniciales += p.Substring(0, 1).ToLower(); //Substring(0, 1) obtiene la primera letra de cada parte del nombre y ToLower() la convierte a minúscula
            }
            Correo = iniciales + "@upn.pe";
        }
    }
}

