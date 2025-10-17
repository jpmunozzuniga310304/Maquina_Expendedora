using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace maquinaExpendedora_Ejercicio
{
    internal class Operaciones
    {
     
        public static Queue<int>[,] cola = new Queue<int>[4, 4];

        Dictionary<string, int> productos = new Dictionary<string, int>()
        {
            {"A0", 00 },
            {"A1", 01 },
            {"A2", 02 },
            {"A3", 03 },
        };

        public Operaciones()
        {
            for (int i = 0; i < 4; i++) // for filas
            {
                for (int j = 0; j < 4; j++)
                {
                    cola[i, j] = new Queue<int>();
                }
            }
        }

        public static string buscarProducto(string codigo) // A0, A1, A2, A3
        {
            string respuesta = string.Empty;
            switch (codigo)
            {
                case "A1":
                    cola[0,0].Enqueue(1);
                    respuesta = $"Producto 1: {cola[0, 0].Count()}";
                    break;
                case "A2":
                    cola[0, 1].Enqueue(1);
                    respuesta = $"Producto 2: {cola[0, 1].Count()}";
                    break;
                default:
                    respuesta = "Producto no encontrado";
                    break;

            }
            return respuesta; 
        }

        public static string comprarProducto(string codigo, string precio) // A0, A1, A2, A3
        {
            string respuesta = string.Empty;
            float vuelto = 0;
            switch (codigo.ToUpper()) // convertir el codigo a mayuscula
            {
                case "A1":
                    if (cola[0, 0].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago>=100)
                        {
                            vuelto = pago - 100;
                        } else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[0, 0].Dequeue();
                        respuesta = $"Producto 2: {cola[0, 1].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A2":
                    if (cola[0,1].Count > 0)
                    {
                        cola[0, 1].Dequeue();
                        respuesta = $"Producto 2: {cola[0, 1].Count()}";
                    } else
                    {
                        respuesta = "No hay producto";
                    }
                    break;

                default:
                    respuesta = "Producto no encontrado";
                    break;
            }
            return $"{respuesta} vuelto: {vuelto}";
        }

        public void enconlar00()
        {
            cola[0,0].Enqueue(1);
            MessageBox.Show($"Producto 1: {cola[0, 0].Count()}");
        }
        public void enconlar01()
        {
            cola[0,1].Enqueue(1);
            MessageBox.Show($"Producto 1: {cola[0, 1].Count()}");
        }


        public static string Reporte()
        {
            string mensaje = string.Empty;
            for (int i = 0; i < 4; i++) // for filas
            {
                for (int j = 0; j < 4; j++) 
                {
                    mensaje += $"Producto [{i},{j}] - Cantidad: {cola[i, j].Count()}\n";
                }
            }

            return mensaje;
        }
    }
}
