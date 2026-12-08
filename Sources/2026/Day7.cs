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
        [ResearchAlgorithms(title: "Day 7: Lava Flows",
                    TypologyEnum.Combinatorial, //bisogna ricostruire una struttura di relazioni tra numerose location.
                    ResolutionEnum.SystemLinearEquations, //la soluzione si basa sulla costruzione e risoluzione di un sistema lineare con Gauss-Jordan.
                    DifficultEnum.VeryHard, //la difficoltà sta soprattutto nel capire come modellare il problema, gestire le definizioni multiple e individuare le coordinate determinate.
                        "Ricostruzione delle coordinate di una location tramite un sistema di equazioni lineari. "
    + "Le definizioni possono essere multiple e ridondanti: ogni relazione contribuisce "
    + "a generare un vincolo sul sistema. La soluzione viene determinata mediante "
    + "eliminazione di Gauss-Jordan, individuando le coordinate univocamente determinate. "
    + "GiantX è un elemento fuorviante del puzzle: non è necessario cercare letteralmente "
    + "una location con quel nome, ma ricavare le coordinate richieste dai vincoli.")]
    public class Day7 : Solver, IDay
    {
        public class Position
        {
            public int? X { get; set; }
            public int? Y { get; set; }

            public string Reference { get; set; }
            public string SecondReference { get; set; }

            public bool IsResolved { get; set; } = false;

            public string Relation { get; set; }
        }
        public void Part1(object input, bool test, ref object solution)
        {
            string inputText = (string)input;
            var coordinates = new Dictionary<string, Position>();
            foreach (var l in inputText.Split(Delimiter.delimiter_line, StringSplitOptions.RemoveEmptyEntries))
            {
                var line = l.Split(Delimiter.delimiter_space, StringSplitOptions.RemoveEmptyEntries);
                var c = line[0];
                if (!coordinates.ContainsKey(c))
                {
                    //DEFINITIVE POSITION 
                    if (line[1] == "is" && line[2] == "at")
                    {
                        var match = Regex.Match(l, @"is at ([+-]?\d+),([+-]?\d+)");
                        if (match.Success)
                        {
                            int x = int.Parse(match.Groups[1].Value);
                            int y = int.Parse(match.Groups[2].Value);
                            coordinates[c] = new Position
                            {
                                X = x,
                                Y = y,
                                IsResolved = true,
                            };
                        }
                    }
                    //RELATIVE POSITION
                    //B is +17,-161 from A
                    else if (line[3] == "from")
                    {
                        var match = Regex.Match(l, @"is ([+-]?\d+),([+-]?\d+)");
                        if (match.Success)
                        {
                            int x = int.Parse(match.Groups[1].Value);
                            int y = int.Parse(match.Groups[2].Value);
                            coordinates[c] = new Position
                            {
                                X = x,
                                Y = y,
                                Reference = line[4],
                                Relation = "from"
                            };
                        }
                    }
                    //MEDIUM POSITION
                    //SHOVEL is between F and C
                    else if (line[1] == "is" && line[2] == "between")
                    {
                        coordinates[c] = new Position
                        {
                            Reference = line[3],
                            SecondReference = line[5],
                            Relation = "between"
                        };
                    }
                }

            }


            var visiting = new HashSet<string>();

            if (TryResolve("SHOVEL", coordinates, visiting, out var result))
            {
                Console.WriteLine($"SHOVEL: {result.x}, {result.y}");
            }
            else
            {
                Console.WriteLine("Unable to resolve SHOVEL");
            }
            solution = $"SHOVEL: {result.x}, {result.y}";
        }
        private static bool TryResolve(
            string name,
            Dictionary<string, Position> coordinates,
            HashSet<string> visiting,
            out (int x, int y) result)
        {
            result = default;

            // Oggetto inesistente
            if (!coordinates.TryGetValue(name, out var pos))
                return false;

            // Posizione già risolta
            if (pos.IsResolved)
            {
                result = (pos.X.Value, pos.Y.Value);
                return true;
            }

            // Evita dipendenze circolari
            if (!visiting.Add(name))
                throw new InvalidOperationException(
                    $"Circular dependency detected: {name}");

            try
            {
                int x, y;

                // RELATIVE POSITION
                if (pos.Relation == "from")
                {
                    if (!TryResolve(pos.Reference, coordinates, visiting, out var reference))
                        return false;

                    x = reference.x + pos.X.Value;
                    y = reference.y + pos.Y.Value;
                }

                // BETWEEN
                else if (pos.Relation == "between")
                {
                    if (!TryResolve(pos.Reference, coordinates, visiting, out var first))
                        return false;

                    if (!TryResolve(pos.SecondReference, coordinates, visiting, out var second))
                        return false;

                    x = (first.x + second.x) / 2;
                    y = (first.y + second.y) / 2;
                }

                // POSIZIONE NON RICONOSCIUTA
                else
                {
                    return false;
                }

                // Salva il risultato definitivo
                pos.X = x;
                pos.Y = y;
                pos.IsResolved = true;

                result = (x, y);
                return true;
            }
            finally
            {
                visiting.Remove(name);
            }
        }

        public void Part2(object input, bool test, ref object solution)
        {
            string inputText = (string)input;
            if (test)
            {
                inputText = @"A is at 10,20
            B is 5,0 from A
            C is 0,10 from A
            D is between B and C";
            }

            var coordinates = new Dictionary<string, List<Position>>();

            #region Parsing input
            foreach (var l in inputText.Split(Delimiter.delimiter_line, StringSplitOptions.RemoveEmptyEntries))
            {
                var line = l.Split(Delimiter.delimiter_space, StringSplitOptions.RemoveEmptyEntries);
                var c = line[0];

                Position pos = null;

                // DEFINITIVE POSITION
                if (line.Length >= 4 &&
                    line[1] == "is" &&
                    line[2] == "at")
                {
                    var match = Regex.Match(
                        l, @"is at ([+-]?\d+),([+-]?\d+)");

                    if (match.Success)
                    {
                        pos = new Position
                        {
                            X = int.Parse(match.Groups[1].Value),
                            Y = int.Parse(match.Groups[2].Value),
                            Relation = "at"
                        };
                    }
                }
                // RELATIVE POSITION
                else if (line.Length >= 5 && line[3] == "from")
                {
                    var match = Regex.Match(
                        l, @"is ([+-]?\d+),([+-]?\d+) from (\w+)");

                    if (match.Success)
                    {
                        pos = new Position
                        {
                            X = int.Parse(match.Groups[1].Value),
                            Y = int.Parse(match.Groups[2].Value),
                            Reference = match.Groups[3].Value,
                            Relation = "from"
                        };
                    }
                }
                // BETWEEN
                else if (line.Length >= 6 &&
                         line[1] == "is" &&
                         line[2] == "between")
                {
                    pos = new Position
                    {
                        Reference = line[3],
                        SecondReference = line[5],
                        Relation = "between"
                    };
                }

                if (pos == null)
                    continue;

                if (!coordinates.ContainsKey(c))
                    coordinates[c] = new List<Position>();

                // NON sovrascrive più le definizioni precedenti!
                coordinates[c].Add(pos);
            }
            #endregion

            Solve(coordinates, out var resolvedCoordinates);
            Console.WriteLine($"Resolved locations: {resolvedCoordinates.Count}");
            Console.WriteLine($"Unresolved locations: {coordinates.Count - resolvedCoordinates.Count}");

            //ShowMap(resolvedCoordinates, 120, 45);
            var visiting = new HashSet<string>();

            if (TryResolve("X", resolvedCoordinates, visiting, out var result))
            {
                Console.WriteLine($"X: {result.x}, {result.y}");
            }
            else
            {
                Console.WriteLine("Unable to resolve X");
            }
            solution = $"X: {result.x}, {result.y}";
        }

        public static void ShowMap(
    Dictionary<string, Position> coordinates,
    int width = 100,
    int height = 40)
        {
            // 1. Prova a risolvere tutte le location possibili
            foreach (var name in coordinates.Keys.ToList())
            {
                try
                {
                    TryResolve(
                        name,
                        coordinates,
                        new HashSet<string>(),
                        out var result);
                }
                catch (InvalidOperationException)
                {
                    // Dipendenza circolare: salta questa location
                }
            }

            // 2. Recupera tutte le coordinate risolte
            var points = coordinates
                .Where(p => p.Value.IsResolved)
                .ToList();

            if (!points.Any())
            {
                Console.WriteLine("No resolved coordinates!");
                return;
            }

            // 3. Calcola i limiti
            int minX = points.Min(p => p.Value.X.Value);
            int maxX = points.Max(p => p.Value.X.Value);
            int minY = points.Min(p => p.Value.Y.Value);
            int maxY = points.Max(p => p.Value.Y.Value);

            Console.WriteLine($"Resolved: {points.Count}/{coordinates.Count}");
            Console.WriteLine($"X: {minX} -> {maxX}");
            Console.WriteLine($"Y: {minY} -> {maxY}");

            // 4. Inizializza la mappa
            char[,] map = new char[height, width];

            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    map[y, x] = '.';

            // 5. Proietta le coordinate sulla mappa
            foreach (var point in points)
            {
                int x = point.Value.X.Value;
                int y = point.Value.Y.Value;

                int mapX = maxX == minX
                    ? width / 2
                    : (int)Math.Round(
                        (double)(x - minX) / (maxX - minX) * (width - 1));

                int mapY = maxY == minY
                    ? height / 2
                    : (int)Math.Round(
                        (double)(maxY - y) / (maxY - minY) * (height - 1));

                map[mapY, mapX] =
                    map[mapY, mapX] == '.' ? '*' : '#';
            }

            // 6. Stampa la mappa
            Console.WriteLine();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                    Console.Write(map[y, x]);

                Console.WriteLine();
            }

            // 7. Legenda
            Console.WriteLine();
            Console.WriteLine("LEGEND:");

            foreach (var point in points)
            {
                Console.WriteLine(
                    $"{point.Key}: ({point.Value.X}, {point.Value.Y})");
            }
        }



        public static void Solve(
            Dictionary<string, List<Position>> coordinates,
            out Dictionary<string, Position> resolvedCoordinates)
        {
            const double EPS = 1e-9;

            resolvedCoordinates = new Dictionary<string, Position>();

            // 1. Raccogli tutte le location, anche quelle
            // presenti solamente come riferimenti.

            var names = coordinates.Keys
                .Concat(coordinates.Values
                    .SelectMany(list => list)
                    .SelectMany(p =>
                        new[] { p.Reference, p.SecondReference }
                            .Where(s => !string.IsNullOrEmpty(s))))
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            Console.WriteLine($"Number of locations: {names.Count}");

            // 2. Assegna due variabili ad ogni location.
            // Ogni location ha una coordinata X e una Y.

            int n = names.Count * 2;

            var index = names
                .Select((name, i) => new { name, i })
                .ToDictionary(a => a.name, a => a.i * 2);

            var rows = new List<double[]>();

            // 3. Genera tutte le equazioni.
            // ATTENZIONE: vengono considerate anche le definizioni duplicate.

            foreach (var item in coordinates)
            {
                string name = item.Key;

                foreach (Position pos in item.Value)
                {
                    int a = index[name];

                    var rx = new double[n + 1];
                    var ry = new double[n + 1];

                    if (pos.Relation == "at")
                    {
                        // A = (x,y)

                        rx[a] = 1;
                        rx[n] = pos.X.Value;

                        ry[a + 1] = 1;
                        ry[n] = pos.Y.Value;
                    }
                    else if (pos.Relation == "from")
                    {
                        // A = B + offset

                        int b = index[pos.Reference];

                        rx[a] = 1;
                        rx[b] = -1;
                        rx[n] = pos.X.Value;

                        ry[a + 1] = 1;
                        ry[b + 1] = -1;
                        ry[n] = pos.Y.Value;
                    }
                    else if (pos.Relation == "between")
                    {
                        // A = (B+C)/2

                        int b = index[pos.Reference];
                        int c = index[pos.SecondReference];

                        rx[a] = 2;
                        rx[b] = -1;
                        rx[c] = -1;

                        ry[a + 1] = 2;
                        ry[b + 1] = -1;
                        ry[c + 1] = -1;
                    }
                    else
                    {
                        continue;
                    }

                    rows.Add(rx);
                    rows.Add(ry);
                }
            }

            // 4. Costruisci la matrice aumentata.

            int m = rows.Count;

            var matrix = new double[m, n + 1];

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j <= n; j++)
                    matrix[i, j] = rows[i][j];
            }

            // 5. Gauss-Jordan.

            int pivotRow = 0;

            var pivots = new Dictionary<int, int>();

            for (int col = 0; col < n && pivotRow < m; col++)
            {
                int best = pivotRow;

                for (int r = pivotRow + 1; r < m; r++)
                {
                    if (Math.Abs(matrix[r, col]) >
                        Math.Abs(matrix[best, col]))
                    {
                        best = r;
                    }
                }

                if (Math.Abs(matrix[best, col]) < EPS)
                    continue;

                // Scambia righe.

                for (int j = 0; j <= n; j++)
                {
                    double temp = matrix[pivotRow, j];
                    matrix[pivotRow, j] = matrix[best, j];
                    matrix[best, j] = temp;
                }

                // Normalizza pivot.

                double divisor = matrix[pivotRow, col];

                for (int j = 0; j <= n; j++)
                    matrix[pivotRow, j] /= divisor;

                // Elimina la variabile dalle altre righe.

                for (int r = 0; r < m; r++)
                {
                    if (r == pivotRow)
                        continue;

                    double factor = matrix[r, col];

                    for (int j = 0; j <= n; j++)
                        matrix[r, j] -= factor * matrix[pivotRow, j];
                }

                pivots[col] = pivotRow;
                pivotRow++;
            }

            // 6. Statistiche.

            Console.WriteLine($"Variables: {n}");
            Console.WriteLine($"Equations: {m}");
            Console.WriteLine($"Rank: {pivots.Count}");
            Console.WriteLine($"Free variables: {n - pivots.Count}");

            // 7. Verifica eventuali contraddizioni.

            for (int r = 0; r < m; r++)
            {
                bool allZero = true;

                for (int c = 0; c < n; c++)
                {
                    if (Math.Abs(matrix[r, c]) > EPS)
                    {
                        allZero = false;
                        break;
                    }
                }

                if (allZero && Math.Abs(matrix[r, n]) > EPS)
                {
                    throw new InvalidOperationException(
                        "Inconsistent system");
                }
            }

            // 8. Recupera una variabile solo se è univocamente determinata.

            double? GetUniqueValue(int col)
            {
                if (!pivots.TryGetValue(col, out int row))
                    return null;

                for (int c = 0; c < n; c++)
                {
                    if (pivots.ContainsKey(c))
                        continue;

                    if (Math.Abs(matrix[row, c]) > EPS)
                        return null;
                }

                return matrix[row, n];
            }

            // 9. Recupera tutte le coordinate risolte.

            foreach (var item in index)
            {
                string name = item.Key;
                int coordinateIndex = item.Value;

                var x = GetUniqueValue(coordinateIndex);
                var y = GetUniqueValue(coordinateIndex + 1);

                if (x.HasValue && y.HasValue)
                {
                    resolvedCoordinates[name] = new Position
                    {
                        X = (int)Math.Round(x.Value),
                        Y = (int)Math.Round(y.Value),
                        IsResolved = true
                    };
                }
            }

            // 10. Statistiche finali.

            Console.WriteLine(
                $"Resolved locations: {resolvedCoordinates.Count}");

            Console.WriteLine(
                $"Unresolved locations: {names.Count - resolvedCoordinates.Count}");

            Console.WriteLine($"Names: {names.Count}");
            Console.WriteLine($"Definitions: {coordinates.Values.Sum(x => x.Count)}");
            Console.WriteLine($"Resolved: {resolvedCoordinates.Count}");
            Console.WriteLine($"Unresolved: {names.Count - resolvedCoordinates.Count}");
        }



    }
}
