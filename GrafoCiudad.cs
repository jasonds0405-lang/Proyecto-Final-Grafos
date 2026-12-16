using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_Final
{
    public class GrafoCiudad
    {
        public int Nodos { get; private set; } = 20;
        public int[,] Matriz { get; private set; } = new int[20, 20];

        public Dictionary<string, int> NombreAIndice { get; private set; } = new Dictionary<string, int>();
        public Dictionary<int, string> IndiceANombre { get; private set; } = new Dictionary<int, string>();

        public GrafoCiudad()
        {
            InicializarNombres();
            InicializarMatrizAdyacencia();
        }

        private void InicializarNombres()
        {
            string[] nombres = {
                "Casa Rodríguez", "Casa Pérez", "Casa Morales", "Casa Herrera",
                "Casa López 1", "Casa López 2", "Casa López 3", "Casa Jiménez",
                "Parque Norte", "Parque Sur", "Parque Central", "Parque Este",
                "Universidad UPI", "Universidad UNA", "Clínica 1", "Clínica 2",
                "Iglesia", "Centro Comercial Este", "Centro Comercial Sur", "Centro Comercial Oeste"
            };

            for (int i = 0; i < nombres.Length; i++)
            {
                NombreAIndice.Add(nombres[i], i);
                IndiceANombre.Add(i, nombres[i]);
            }
        }

        private void InicializarMatrizAdyacencia()
        {
            Conectar("Casa Rodríguez", "Parque Norte", 3);
            Conectar("Casa Rodríguez", "Casa Pérez", 2);
            Conectar("Casa Pérez", "Iglesia", 4);
            Conectar("Casa Morales", "Parque Central", 5);
            Conectar("Casa Herrera", "Universidad UPI", 6);
            Conectar("Casa López 1", "Casa López 2", 2);
            Conectar("Casa López 2", "Casa López 3", 3);
            Conectar("Casa López 3", "Parque Sur", 4);
            Conectar("Casa Jiménez", "Clínica 1", 5);

            Conectar("Parque Norte", "Universidad UPI", 4);
            Conectar("Parque Sur", "Centro Comercial Sur", 3);
            Conectar("Parque Central", "Iglesia", 2);
            Conectar("Parque Este", "Centro Comercial Este", 3);

            Conectar("Universidad UPI", "Universidad UNA", 7);
            Conectar("Universidad UNA", "Clínica 2", 4);

            Conectar("Clínica 1", "Clínica 2", 3);
            Conectar("Clínica 1", "Iglesia", 6);

            Conectar("Centro Comercial Este", "Centro Comercial Sur", 5);
            Conectar("Centro Comercial Sur", "Centro Comercial Oeste", 4);
            Conectar("Centro Comercial Oeste", "Parque Central", 6);
        }

        private void Conectar(string origen, string destino, int peso)
        {
            if (NombreAIndice.ContainsKey(origen) && NombreAIndice.ContainsKey(destino))
            {
                int u = NombreAIndice[origen];
                int v = NombreAIndice[destino];
                Matriz[u, v] = peso;
                Matriz[v, u] = peso;
            }
        }

        public (string texto, List<string> rutaNodos) Dijkstra(string origenStr, string destinoStr)
        {
            int origen = NombreAIndice[origenStr];
            int destino = NombreAIndice[destinoStr];

            int[] dist = new int[Nodos];
            bool[] visitado = new bool[Nodos];
            int[] previo = new int[Nodos];

            for (int i = 0; i < Nodos; i++)
            {
                dist[i] = int.MaxValue;
                visitado[i] = false;
                previo[i] = -1;
            }

            dist[origen] = 0;

            for (int count = 0; count < Nodos - 1; count++)
            {
                int u = MinDistancia(dist, visitado);
                if (u == -1) break;
                visitado[u] = true;

                for (int v = 0; v < Nodos; v++)
                {
                    if (!visitado[v] && Matriz[u, v] > 0 &&
                        dist[u] != int.MaxValue &&
                        dist[u] + Matriz[u, v] < dist[v])
                    {
                        dist[v] = dist[u] + Matriz[u, v];
                        previo[v] = u;
                    }
                }
            }

            StringBuilder sb = new StringBuilder();
            List<string> rutaVisual = new List<string>();

            if (dist[destino] == int.MaxValue)
            {
                sb.AppendLine($"[Dijkstra] No existe ruta de '{origenStr}' a '{destinoStr}'.");
                return (sb.ToString(), rutaVisual);
            }

            sb.AppendLine($"[Dijkstra] Ruta más corta de '{origenStr}' a '{destinoStr}'");
            sb.AppendLine($"Costo total de traslado: {dist[destino]} unidades");

            Stack<int> pila = new Stack<int>();
            int actual = destino;
            while (actual != -1)
            {
                pila.Push(actual);
                actual = previo[actual];
            }

            sb.Append("Recorrido: ");
            while (pila.Count > 0)
            {
                int idx = pila.Pop();
                string nombreNodo = IndiceANombre[idx];
                rutaVisual.Add(nombreNodo);
                sb.Append(nombreNodo + (pila.Count > 0 ? " -> " : ""));
            }
            sb.AppendLine();

            return (sb.ToString(), rutaVisual);
        }

        private int MinDistancia(int[] dist, bool[] visitado)
        {
            int min = int.MaxValue, min_index = -1;
            for (int v = 0; v < Nodos; v++)
            {
                if (!visitado[v] && dist[v] <= min)
                {
                    min = dist[v];
                    min_index = v;
                }
            }
            return min_index;
        }

        public string Floyd()
        {
            int[,] dist = new int[Nodos, Nodos];
            int[,] next = new int[Nodos, Nodos];

            for (int i = 0; i < Nodos; i++)
            {
                for (int j = 0; j < Nodos; j++)
                {
                    dist[i, j] = Matriz[i, j] > 0 ? Matriz[i, j] : (i == j ? 0 : int.MaxValue);
                    next[i, j] = Matriz[i, j] > 0 ? j : -1;
                }
            }

            for (int k = 0; k < Nodos; k++)
            {
                for (int i = 0; i < Nodos; i++)
                {
                    for (int j = 0; j < Nodos; j++)
                    {
                        if (dist[i, k] != int.MaxValue && dist[k, j] != int.MaxValue &&
                            dist[i, k] + dist[k, j] < dist[i, j])
                        {
                            dist[i, j] = dist[i, k] + dist[k, j];
                            next[i, j] = next[i, k];
                        }
                    }
                }
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== [FLOYD] RUTAS MÁS CORTAS ENTRE PARES PRINCIPALES ===");
            for (int i = 0; i < 5; i++)
            {
                for (int j = 5; j < 10; j++)
                {
                    if (dist[i, j] != int.MaxValue && i != j)
                    {
                        sb.AppendLine($"• De {IndiceANombre[i]} a {IndiceANombre[j]} (Costo: {dist[i, j]})");
                    }
                }
            }
            sb.AppendLine("...(Matriz completa procesada correctamente para todos los pares)");
            return sb.ToString();
        }

        public string Warshall()
        {
            bool[,] alcance = new bool[Nodos, Nodos];
            for (int i = 0; i < Nodos; i++)
                for (int j = 0; j < Nodos; j++)
                    alcance[i, j] = Matriz[i, j] > 0;

            for (int k = 0; k < Nodos; k++)
                for (int i = 0; i < Nodos; i++)
                    for (int j = 0; j < Nodos; j++)
                        alcance[i, j] = alcance[i, j] || (alcance[i, k] && alcance[k, j]);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== [WARSHALL] MATRIZ DE ALCANCE (¿Existe camino?) ===");
            sb.AppendLine("Verificando conectividad general de la ciudad simulada:");

            sb.AppendLine($"• ¿Camino de Casa Rodríguez a Universidad UPI? {(alcance[NombreAIndice["Casa Rodríguez"], NombreAIndice["Universidad UPI"]] ? "SÍ" : "NO")}");
            sb.AppendLine($"• ¿Camino de Casa Jiménez a Centro Comercial Este? {(alcance[NombreAIndice["Casa Jiménez"], NombreAIndice["Centro Comercial Este"]] ? "SÍ" : "NO")}");
            sb.AppendLine($"• ¿Camino de Iglesia a Parque Sur? {(alcance[NombreAIndice["Iglesia"], NombreAIndice["Parque Sur"]] ? "SÍ" : "NO")}");

            return sb.ToString();
        }
    }
}