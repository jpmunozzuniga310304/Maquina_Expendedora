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
            {"A4", 04 },
            {"A5", 05 },
            {"A6", 06 },
            {"A7", 07 },
            {"A8", 08 },
            {"A9", 09 },
            {"A10", 10 },
            {"A11", 11 },
            {"A12", 12 },
            {"A13", 13 },
            {"A14", 14 },
            {"A15", 15 },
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
                    cola[0,1].Enqueue(1);
                    respuesta = $"Producto 2: {cola[0, 1].Count()}";
                    break;
                case "A3":
                    cola[0,2].Enqueue(1);
                    respuesta = $"Producto 3: {cola[0, 2].Count()}";
                    break;
                case "A4":
                    cola[0,3].Enqueue(1);
                    respuesta = $"Producto 4: {cola[0, 3].Count()}";
                    break;
                case "B1":
                    cola[1,0].Enqueue(1);
                    respuesta = $"Producto 5: {cola[1, 0].Count()}";
                    break;
                case "B2":
                    cola[1,1].Enqueue(1);
                    respuesta = $"Producto 6: {cola[1, 1].Count()}";
                    break;
                case "B3":
                    cola[1,2].Enqueue(1);
                    respuesta = $"Producto 7: {cola[1, 2].Count()}";
                    break;
                case "B4":
                    cola[1,3].Enqueue(1);
                    respuesta = $"Producto 8: {cola[1, 3].Count()}";
                    break;
                case "C1":
                    cola[2,0].Enqueue(1);
                    respuesta = $"Producto 9: {cola[2, 0].Count()}";
                    break;
                case "C2":
                    cola[2,1].Enqueue(1);
                    respuesta = $"Producto 10: {cola[2, 1].Count()}";
                    break;
                case "C3":
                    cola[2,2].Enqueue(1);
                    respuesta = $"Producto 11: {cola[2, 2].Count()}";
                    break;
                case "C4":
                    cola[2,3].Enqueue(1);
                    respuesta = $"Producto 12: {cola[2, 3].Count()}";
                    break;
                case "D1":
                    cola[3,0].Enqueue(1);
                    respuesta = $"Producto 13: {cola[3, 0].Count()}";
                    break;
                case "D2":
                    cola[3,1].Enqueue(1);
                    respuesta = $"Producto 14: {cola[3, 1].Count()}";
                    break;
                case "D3":
                    cola[3,2].Enqueue(1);
                    respuesta = $"Producto 15: {cola[3, 2].Count()}";
                    break;
                case "D4":
                    cola[3,3].Enqueue(1);
                    respuesta = $"Producto 16: {cola[3, 3].Count()}";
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
                        respuesta = $"Producto 1: {cola[0, 0].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A2":
                    if (cola[0, 1].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[0, 1].Dequeue();
                        respuesta = $"Producto 2: {cola[0, 1].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A3":
                    if (cola[0, 2].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[0, 2].Dequeue();
                        respuesta = $"Producto 3: {cola[0, 2].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A4":
                    if (cola[0, 3].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[0, 3].Dequeue();
                        respuesta = $"Producto 4: {cola[0, 3].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A5":
                    if (cola[1, 0].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[1, 0].Dequeue();
                        respuesta = $"Producto 5: {cola[1, 0].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A6":
                    if (cola[1, 1].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[1, 1].Dequeue();
                        respuesta = $"Producto 6: {cola[1, 1].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A7":
                    if (cola[1, 2].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[1, 2].Dequeue();
                        respuesta = $"Producto 7: {cola[1, 2].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A8":
                    if (cola[1, 3].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[1, 3].Dequeue();
                        respuesta = $"Producto 8: {cola[1, 3].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A9":
                    if (cola[2, 0].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[2, 0].Dequeue();
                        respuesta = $"Producto 9: {cola[2, 0].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A10":
                    if (cola[2, 1].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[2, 1].Dequeue();
                        respuesta = $"Producto 10: {cola[2, 1].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A11":
                    if (cola[2, 2].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[2, 2].Dequeue();
                        respuesta = $"Producto 11: {cola[2, 2].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A12":
                    if (cola[2, 3].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[2, 3].Dequeue();
                        respuesta = $"Producto 12: {cola[2, 3].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A13":
                    if (cola[3, 0].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[3, 0].Dequeue();
                        respuesta = $"Producto 13: {cola[3, 0].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A14":
                    if (cola[3, 1].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[3, 0].Dequeue();
                        respuesta = $"Producto 14: {cola[3, 1].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A15":
                    if (cola[3, 2].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[3, 0].Dequeue();
                        respuesta = $"Producto 15: {cola[3, 2].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
                    break;
                case "A16":
                    if (cola[3, 3].Count > 0)
                    {
                        float.TryParse(precio, out float pago);

                        if (pago >= 100)
                        {
                            vuelto = pago - 100;
                        }
                        else
                        {
                            return "Dinero insuficiente";
                        }

                        cola[3, 3].Dequeue();
                        respuesta = $"Producto 16: {cola[3, 3].Count()}";
                    }
                    else
                    {
                        respuesta = "No hay Producto";
                    }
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
