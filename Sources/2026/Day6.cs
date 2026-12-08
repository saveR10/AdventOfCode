using AOC;
using AOC.DataStructures.Clustering;
using AOC.Model;
using AOC.SearchAlghoritmhs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using static AOC.SearchAlghoritmhs.ResearchAlgorithmsAttribute;

namespace AOC2026
{
    [ResearchAlgorithms(title: "Day 6: Obscured Airfield",
                        TypologyEnum.Graph,             // Grafo non orientato: luci e collegamenti
                        ResolutionEnum.BFS | ResolutionEnum.Drawing, // BFS per calcolare le distanze e ricostruire la griglia
                        DifficultEnum.Hard,
                        "Costruzione di un grafo a partire dalle connessioni, individuazione degli angoli tramite il numero di adiacenze, ricostruzione delle coordinate dei nodi attraverso le distanze BFS e applicazione di rotazioni e riflessioni per determinare l'orientamento corretto della griglia.")]
    public class Day6 : Solver, IDay
    {
        Dictionary<int, (int row, int col)> directions = new Dictionary<int, (int row, int col)>
        {
            { 0, (-1, 0) }, // Nord
            { 1, (0, 1) },  // Est
            { 2, (1, 0) },  // Sud
            { 3, (0, -1) }  // Ovest
        };
        public void Part1(object input, bool test, ref object solution)
        {
            string inputText = (string)input;

            var wires = inputText.Split(Delimiter.delimiter_line, StringSplitOptions.RemoveEmptyEntries);
            var graph = new Dictionary<int, List<int>>();

            foreach (var w in wires)
            {
                var parts = w.Split('-');

                int source = int.Parse(parts[0]);

                if (!graph.ContainsKey(source))
                    graph[source] = new List<int>();

                var destinations = parts[1].Split(',');

                foreach (var d in destinations)
                {
                    int destination = int.Parse(d);

                    graph[source].Add(destination);

                    if (!graph.ContainsKey(destination))
                        graph[destination] = new List<int>();

                    graph[destination].Add(source);
                }
            }
            var distribution = graph
                .GroupBy(x => x.Value.Count)
                .OrderBy(x => x.Key)
                .Select(x => new
                {
                    Connections = x.Key,
                    Count = x.Count()
                });

            var corners = graph
                .Where(x => x.Value.Count == 2)
                .Select(x => x.Key)
                .ToList();
            var corner = graph.First(x => x.Value.Count == 2).Key;

            var allDistances = corners
                .Select(GetDistances)
                .ToList();

            var center = graph.Keys
                .Where(node => allDistances.All(d => d[node] == 40))
                .Single();

            solution = center;

            Dictionary<int, int> GetDistances(int start)
            {
                var distances = new Dictionary<int, int>();
                var queue = new Queue<int>();

                distances[start] = 0;
                queue.Enqueue(start);

                while (queue.Count > 0)
                {
                    int current = queue.Dequeue();

                    foreach (var next in graph[current])
                    {
                        if (!distances.ContainsKey(next))
                        {
                            distances[next] = distances[current] + 1;
                            queue.Enqueue(next);
                        }
                    }
                }

                return distances;
            }
        
        }



        public void Part2(object input, bool test, ref object solution)
        {
            string inputText = (string)input;

            var wires = inputText.Split(
                Delimiter.delimiter_line,
                StringSplitOptions.RemoveEmptyEntries);

            var graph = new Dictionary<int, List<int>>();

            foreach (var w in wires)
            {
                var parts = w.Split('-');
                int source = int.Parse(parts[0]);

                if (!graph.ContainsKey(source))
                    graph[source] = new List<int>();

                foreach (var item in parts[1].Split(','))
                {
                    int destination = int.Parse(item);

                    graph[source].Add(destination);

                    if (!graph.ContainsKey(destination))
                        graph[destination] = new List<int>();

                    graph[destination].Add(source);
                }
            }

            // Trova gli angoli
            var corners = graph
                .Where(x => x.Value.Count == 2)
                .Select(x => x.Key)
                .ToList();

            // BFS delle distanze
            Dictionary<int, int> GetDistances(int start)
            {
                var distances = new Dictionary<int, int>();
                var queue = new Queue<int>();

                distances[start] = 0;
                queue.Enqueue(start);

                while (queue.Count > 0)
                {
                    int current = queue.Dequeue();

                    foreach (var next in graph[current])
                    {
                        if (!distances.ContainsKey(next))
                        {
                            distances[next] = distances[current] + 1;
                            queue.Enqueue(next);
                        }
                    }
                }

                return distances;
            }

            // Trova due angoli adiacenti al primo
            var dist0 = GetDistances(corners[0]);

            var adjacent = corners
                .Where(c => c != corners[0] && dist0[c] == 40)
                .ToList();

            int A = corners[0];
            int B = adjacent[0];
            int C = adjacent[1];

            var dA = GetDistances(A);
            var dB = GetDistances(B);
            var dC = GetDistances(C);

            // Coordinate relative di ogni nodo
            var positions = new Dictionary<int, (int x, int y)>();

            foreach (var node in graph.Keys)
            {
                int x = (dA[node] - dB[node] + 40) / 2;
                int y = (dA[node] - dC[node] + 40) / 2;

                positions[node] = (x, y);
            }

            // Coordinate richieste
            var targets = new Dictionary<int, (int x, int y)>
    {
        { 1, (47, 30) },
        { 2, (29, 59) },
        { 3, (56, 35) }
    };

            var p1 = positions[1];
            var p2 = positions[2];
            var p3 = positions[3];

            // Otto possibili orientamenti
            var transforms = new List<Func<(int x, int y), (int x, int y)>>
    {
        p => ( p.x,  p.y),
        p => ( p.x, -p.y),
        p => (-p.x,  p.y),
        p => (-p.x, -p.y),
        p => ( p.y,  p.x),
        p => ( p.y, -p.x),
        p => (-p.y,  p.x),
        p => (-p.y, -p.x)
    };

            foreach (var transform in transforms)
            {
                var t1 = transform(p1);
                var t2 = transform(p2);
                var t3 = transform(p3);

                int offsetX = 47 - t1.x;
                int offsetY = 30 - t1.y;

                if (t2.x + offsetX == 29 &&
                    t2.y + offsetY == 59 &&
                    t3.x + offsetX == 56 &&
                    t3.y + offsetY == 35)
                {
                    var p = transform(positions[2026]);

                    solution = $"{p.x + offsetX},{p.y + offsetY}";
                    return;
                }
            }

            solution = "Orientamento non trovato";
        }



    }
}
