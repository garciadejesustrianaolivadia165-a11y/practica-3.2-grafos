// Práctica 3.2 — Grafos: Representación, BFS y DFS
// Estudiante: [Nombre Apellido] — Matrícula: [Matrícula] — Sección: [SDE-3 / SDE-6 / SDN-2]
// Proyecto: Aplicación de consola (.NET 6 o superior) — Visual Studio 2022

using System;
using System.Collections.Generic;
using System.Linq;

namespace Practica32Grafos
{
    public class Grafo
    {
        private readonly Dictionary<string, List<string>> adyacencia = new();

        // ===================== PARTE 1: Representación =====================

        public void AgregarVertice(string v)
        {
            if (!adyacencia.ContainsKey(v)) adyacencia[v] = new List<string>();
        }

        public void AgregarArista(string a, string b)   // no dirigido
        {
            AgregarVertice(a); AgregarVertice(b);
            if (!adyacencia[a].Contains(b)) adyacencia[a].Add(b);
            if (!adyacencia[b].Contains(a)) adyacencia[b].Add(a);
        }

        public bool Existe(string v) => adyacencia.ContainsKey(v);

        public void MostrarLista()
        {
            Console.WriteLine("Lista de adyacencia:");
            foreach (var par in adyacencia)
                Console.WriteLine($"  {par.Key,-16} -> {string.Join(", ", par.Value)}");
        }

        public int[,] ConstruirMatriz(out List<string> orden)
        {
            orden = adyacencia.Keys.ToList();
            int n = orden.Count;
            int[,] matriz = new int[n, n];

            // Índice de cada vértice para ubicarlo en la matriz
            var indice = new Dictionary<string, int>();
            for (int i = 0; i < n; i++) indice[orden[i]] = i;

            foreach (var par in adyacencia)
                foreach (var vecino in par.Value)
                    matriz[indice[par.Key], indice[vecino]] = 1;

            return matriz;
        }

        public void MostrarMatriz()
        {
            int[,] m = ConstruirMatriz(out List<string> orden);
            int n = orden.Count;

            // Abreviaturas para que la tabla quepa en la consola
            var abrev = orden.Select(Abreviar).ToList();

            Console.WriteLine("Matriz de adyacencia (1 = conexión directa, 0 = sin conexión):");
            Console.Write($"  {"",-22}");
            foreach (var a in abrev) Console.Write($"{a,5}");
            Console.WriteLine();

            for (int i = 0; i < n; i++)
            {
                Console.Write($"  {orden[i] + " (" + abrev[i] + ")",-22}");
                for (int j = 0; j < n; j++) Console.Write($"{m[i, j],5}");
                Console.WriteLine();
            }
        }

        private static string Abreviar(string nombre)
        {
            // "Zona Colonial" -> "ZC", "Gazcue" -> "Gaz"
            var partes = nombre.Split(' ');
            return partes.Length > 1
                ? string.Concat(partes.Select(p => p[0]))
                : nombre.Substring(0, Math.Min(3, nombre.Length));
        }

        public void MostrarGrados()
        {
            Console.WriteLine("Grado de cada sector:");
            foreach (var par in adyacencia)
                Console.WriteLine($"  {par.Key,-16} grado {par.Value.Count}");
        }

        // ===================== PARTE 2: Recorridos =====================

        public List<string> BFS(string inicio)
        {
            var orden = new List<string>();
            if (!Existe(inicio)) return orden;

            var cola = new Queue<string>();
            var visitados = new HashSet<string>();

            cola.Enqueue(inicio);
            visitados.Add(inicio);              // se marca al encolar

            while (cola.Count > 0)
            {
                string actual = cola.Dequeue();
                orden.Add(actual);

                foreach (var vecino in adyacencia[actual])
                {
                    if (!visitados.Contains(vecino))
                    {
                        visitados.Add(vecino);
                        cola.Enqueue(vecino);
                    }
                }
            }
            return orden;
        }

        public List<string> DFSRecursivo(string inicio)
        {
            var orden = new List<string>();
            if (!Existe(inicio)) return orden;
            DFSAux(inicio, new HashSet<string>(), orden);
            return orden;
        }

        private void DFSAux(string actual, HashSet<string> visitados, List<string> orden)
        {
            visitados.Add(actual);
            orden.Add(actual);

            foreach (var vecino in adyacencia[actual])
                if (!visitados.Contains(vecino))
                    DFSAux(vecino, visitados, orden);   // la pila es el Call Stack
        }

        public List<string> DFSConPila(string inicio)
        {
            var orden = new List<string>();
            if (!Existe(inicio)) return orden;

            var pila = new Stack<string>();
            var visitados = new HashSet<string>();
            pila.Push(inicio);

            while (pila.Count > 0)
            {
                string actual = pila.Pop();
                if (visitados.Contains(actual)) continue;   // pudo apilarse dos veces

                visitados.Add(actual);
                orden.Add(actual);

                // Se apilan los vecinos en orden inverso para que el primero
                // agregado quede en el tope y se visite primero (igual que el recursivo).
                var vecinos = adyacencia[actual];
                for (int i = vecinos.Count - 1; i >= 0; i--)
                    if (!visitados.Contains(vecinos[i]))
                        pila.Push(vecinos[i]);
            }
            return orden;
        }

        // ===================== PARTE 3: Ruta con menos tramos =====================

        public List<string> RutaMasCorta(string origen, string destino)
        {
            var camino = new List<string>();
            if (!Existe(origen) || !Existe(destino)) return camino;   // vacío = no hay ruta

            var cola = new Queue<string>();
            var visitados = new HashSet<string> { origen };
            var padre = new Dictionary<string, string>();

            cola.Enqueue(origen);
            while (cola.Count > 0)
            {
                string actual = cola.Dequeue();
                if (actual == destino) break;

                foreach (var vecino in adyacencia[actual])
                {
                    if (!visitados.Contains(vecino))
                    {
                        visitados.Add(vecino);
                        padre[vecino] = actual;      // de dónde llegué a este vecino
                        cola.Enqueue(vecino);
                    }
                }
            }

            if (origen != destino && !padre.ContainsKey(destino)) return camino;

            // Reconstruir desde el destino hacia el origen siguiendo a los padres
            for (string v = destino; v != origen; v = padre[v])
                camino.Add(v);
            camino.Add(origen);
            camino.Reverse();
            return camino;
        }

        // ===================== BONUS: Detección de ciclos =====================

        // En un grafo no dirigido hay ciclo si, durante el DFS, encontramos
        // un vecino ya visitado que NO es el vértice desde el que llegamos (el padre).
        public bool TieneCiclo(out List<string> ciclo)
        {
            ciclo = new List<string>();
            var visitados = new HashSet<string>();
            var padre = new Dictionary<string, string?>();

            foreach (var v in adyacencia.Keys)       // cubre grafos con varias componentes
            {
                if (visitados.Contains(v)) continue;
                padre[v] = null;
                if (CicloDFS(v, visitados, padre, ciclo)) return true;
            }
            return false;
        }

        private bool CicloDFS(string actual, HashSet<string> visitados,
                              Dictionary<string, string?> padre, List<string> ciclo)
        {
            visitados.Add(actual);
            foreach (var vecino in adyacencia[actual])
            {
                if (!visitados.Contains(vecino))
                {
                    padre[vecino] = actual;
                    if (CicloDFS(vecino, visitados, padre, ciclo)) return true;
                }
                else if (vecino != padre[actual])
                {
                    // Arista de retorno: reconstruimos el ciclo actual -> ... -> vecino
                    for (string? v = actual; v != null && v != vecino; v = padre[v])
                        ciclo.Add(v);
                    ciclo.Add(vecino);
                    ciclo.Reverse();
                    ciclo.Add(ciclo[0]);             // cerrar el ciclo
                    return true;
                }
            }
            return false;
        }
    }

    internal class Program
    {
        static void Titulo(string t)
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', 70));
            Console.WriteLine(t);
            Console.WriteLine(new string('=', 70));
        }

        static void ProbarRuta(Grafo g, string origen, string destino)
        {
            var ruta = g.RutaMasCorta(origen, destino);
            Console.Write($"  {origen} -> {destino}: ");
            if (ruta.Count == 0)
                Console.WriteLine("no hay ruta (sector inexistente o desconectado).");
            else
                Console.WriteLine($"{string.Join(" -> ", ruta)}  ({ruta.Count - 1} tramos)");
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var g = new Grafo();

            // Vértices en el orden de la tabla del escenario
            string[] sectores = { "Zona Colonial", "Gazcue", "Villa Francisca", "Naco",
                                  "Piantini", "Mirador Sur", "Villa Mella", "Los Alcarrizos" };
            foreach (var s in sectores) g.AgregarVertice(s);

            // Aristas en el orden de la tabla (los duplicados se ignoran)
            g.AgregarArista("Zona Colonial", "Gazcue");
            g.AgregarArista("Zona Colonial", "Villa Francisca");
            g.AgregarArista("Gazcue", "Naco");
            g.AgregarArista("Gazcue", "Mirador Sur");
            g.AgregarArista("Villa Francisca", "Villa Mella");
            g.AgregarArista("Naco", "Piantini");
            g.AgregarArista("Naco", "Villa Mella");
            g.AgregarArista("Piantini", "Mirador Sur");
            g.AgregarArista("Mirador Sur", "Los Alcarrizos");

            Titulo("PARTE 1 — Representación del grafo");
            g.MostrarLista();
            Console.WriteLine();
            g.MostrarMatriz();
            Console.WriteLine();
            g.MostrarGrados();

            Titulo("PARTE 2 — Recorridos desde Zona Colonial");
            Console.WriteLine("  BFS (Queue):        " + string.Join(" -> ", g.BFS("Zona Colonial")));
            Console.WriteLine("  DFS recursivo:      " + string.Join(" -> ", g.DFSRecursivo("Zona Colonial")));
            Console.WriteLine("  DFS con Stack:      " + string.Join(" -> ", g.DFSConPila("Zona Colonial")));

            Titulo("PARTE 3 — Ruta con menos tramos (BFS + diccionario padre)");
            ProbarRuta(g, "Zona Colonial", "Los Alcarrizos");
            ProbarRuta(g, "Villa Mella", "Piantini");
            ProbarRuta(g, "Zona Colonial", "Bávaro");

            Titulo("BONUS — Detección de ciclos con DFS");
            if (g.TieneCiclo(out var ciclo))
                Console.WriteLine("  El grafo SÍ tiene ciclos. Ejemplo: " + string.Join(" -> ", ciclo));
            else
                Console.WriteLine("  El grafo NO tiene ciclos.");

            // Prueba de control: un árbol (sin ciclos)
            var arbol = new Grafo();
            arbol.AgregarArista("A", "B");
            arbol.AgregarArista("A", "C");
            arbol.AgregarArista("C", "D");
            Console.WriteLine("  Prueba de control (árbol A-B, A-C, C-D): " +
                              (arbol.TieneCiclo(out _) ? "tiene ciclos" : "no tiene ciclos"));

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }
    }
}
