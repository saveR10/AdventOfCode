using AOC;
using AOC.DataStructures.Clustering;
using AOC.Model;
using AOC.SearchAlghoritmhs;
using AOC.Utilities.Map;
using AOC2015;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using static AOC.SearchAlghoritmhs.ResearchAlgorithmsAttribute;

namespace AOC2026
{
    [ResearchAlgorithms(
    title: "Day 3: Foggy Forest",
    TypologyEnum.Map, //il problema lavora direttamente su una griglia bidimensionale.
    ResolutionEnum.BruteForce, // enumerazione delle coppie di punti e verifica dei possibili quadrati.
    DifficultEnum.Medium, //la prima parte è piuttosto semplice, la seconda richiede geometria vettoriale e rotazioni di 90°.
    "Analisi di una griglia bidimensionale contenente punti rappresentati da alberi (#). "
    + "Part 1: individuazione e conteggio dei quadrati con lati paralleli agli assi "
    + "della griglia, verificando la presenza dei quattro vertici. "
    + "Part 2: estensione della ricerca ai quadrati ruotati con qualsiasi orientamento. "
    + "Si enumerano le coppie di punti come possibili lati del quadrato, si calcolano "
    + "gli altri due vertici mediante rotazione di 90 gradi del vettore che identifica "
    + "il lato e si verifica che entrambi esistano nella mappa. "
    + "Utilizzo di coordinate cartesiane, geometria vettoriale e HashSet per evitare "
    + "il conteggio duplicato delle stesse figure."
)]
    public class Day3 : Solver, IDay
    {
        bool[,] Map;
        int height;
        int width;

        public void Part1(object input, bool test, ref object solution)
        {
            string test1 = @"#...#
.....
.....
.....
#...#";
            string test2 = @".#..#
.....
.....
.#..#
.....";
            string test3 = @".....
.....
.##..
.##..
.....";

            string test4 = @"#.###
.##.#
##.##
.#.#.
.##.#";

            string test5 = @"#..#
.##.
.##.
#..#";

            string test6 = @"#...#
.....
..#.#
.....
#.#.#";

            string test7 = @"#...#..
.......
..#...#
.......
#...#..
.......
..#...#";

            string test8 = @".##..
.##.#
.....
#.##.
..##.";

            string test9 = @"#.#.#
.....
#.#.#
.....
#.#.#";

            string test10 = @"#####
#####
#####
#####
#####";

            //input = test10;
            string inputText = (string)input;

            var split = inputText.Split(Delimiter.delimiter_line, StringSplitOptions.RemoveEmptyEntries);
            height = split.Count();
            width = split[0].Length;

            Map = new bool[width, height];
            int i = 0;
            foreach (var l in split)
            {
                if (string.IsNullOrEmpty(l))
                    continue;

                int j = 0;
                foreach (var c in l)
                {
                    if (c == '#')
                        Map[i, j] = true;
                    j++;
                }
                i++;
            }


            for (int r = 0; r < height; r++)
            {
                for (int c = 0; c < width; c++)
                {
                    if (Map[r, c])
                    {
                        if (c < width)
                        {
                            SearchRight(r, c);
                        }
                    }
                }
            }

            solution = Squares;
        }
        public void SearchRight(int r, int c)
        {
            for (int j = c + 1; j < Map.GetLength(1); j++)
            {
                if (Map[r, j])
                {
                    if (r < height) SearchDown(r, j, c);
                }
            }
        }
        public void SearchDown(int r, int c, int startC)
        {
            int sideSquareHor = Math.Abs(startC - c);
            for (int i = r + 1; i < Map.GetLength(0); i++)
            {
                if (Map[i, c])
                {
                    if (c > 0 && Math.Abs(r - i) == sideSquareHor) SearchLeft(i, c, startC, r);
                }
            }
        }
        public void SearchLeft(int r, int c, int startC, int startR)
        {
            int sideSquare = Math.Abs(startC - c);
            int sideSquare2 = Math.Abs(startR - r);
            for (int j = c - 1; j >= 0; j--)
            {
                if (Map[r, j])
                {
                    if (startC == j &&
                       sideSquare == sideSquare2) Squares++;
                }
            }
        }
        int Squares = 0;

        public void Part2(object input, bool test, ref object solution)
        {
            string test1 = @"#...#
            .....
.....
.....
#...#";

            string test2 = @".#...
....#
.....
#....
...#.";

            string test3 = @"..#..
.....
#...#
.....
..#..";

            string test4 = @"....#..
.......
#......
.......
......#
.......
..#....";

            //6
            string test5 = @"#..#..#
.......
.......
#..#..#
.......
.......
#..#..#";
            //6
            string test6 = @"..#....
....#..
.#....#
...#...
#....#.
..#....
....#..";

            //5
            string test7 = @"#.###
.##.#
##.##
.#.#.
.##.#";

            //196
            string test8 = @"#######
#######
#######
#######
#######
#######
#######";

            //input = test8;
            string inputText = (string)input;

            var split = inputText.Split(Delimiter.delimiter_line, StringSplitOptions.RemoveEmptyEntries);
            height = split.Count();
            width = split[0].Length;

            Map = new bool[width, height];
            int i = 0;
            foreach (var l in split)
            {
                if (string.IsNullOrEmpty(l))
                    continue;

                int j = 0;
                foreach (var c in l)
                {
                    if (c == '#')
                        Map[i, j] = true;
                    j++;
                }
                i++;
            }

            ShowMap(Map);

            Squares = CountSquares(Map);
            solution = Squares;


        }

        public int CountSquares(bool[,] map)
        {
            int height = map.GetLength(0);
            int width = map.GetLength(1);

            var points = new List<(int r, int c)>();

            // Raccoglie tutti i punti
            for (int r = 0; r < height; r++)
            {
                for (int c = 0; c < width; c++)
                {
                    if (map[r, c])
                        points.Add((r, c));
                }
            }

            var squares = new HashSet<string>();

            // Prova ogni coppia di punti come possibile lato
            for (int i = 0; i < points.Count; i++)
            {
                for (int j = i + 1; j < points.Count; j++)
                {
                    var a = points[i];
                    var b = points[j];

                    int dr = b.r - a.r;
                    int dc = b.c - a.c;

                    // Entrambi i possibili versi della perpendicolare
                    for (int sign = -1; sign <= 1; sign += 2)
                    {
                        int pr = -dc * sign;
                        int pc = dr * sign;

                        int r3 = b.r + pr;
                        int c3 = b.c + pc;

                        int r4 = a.r + pr;
                        int c4 = a.c + pc;

                        if (r3 < 0 || r3 >= height ||
                            c3 < 0 || c3 >= width ||
                            r4 < 0 || r4 >= height ||
                            c4 < 0 || c4 >= width)
                            continue;

                        if (!map[r3, c3] || !map[r4, c4])
                            continue;

                        // Identificativo univoco dei quattro vertici
                        var corners = new[]
      {
    a, b,
    (r: r3, c: c3),
    (r: r4, c: c4)
};

                        Array.Sort(corners, (x, y) =>
                        {
                            int cmp = x.r.CompareTo(y.r);
                            return cmp != 0 ? cmp : x.c.CompareTo(y.c);
                        });

                        string key = string.Join(";",
                            corners.Select(p => $"{p.r},{p.c}"));

                        squares.Add(key);
                    }
                }
            }

            return squares.Count;
        }
        private void CheckSquare(
    bool[,] map,
    int ar, int ac,
    int br, int bc,
    int pr, int pc,
    ref int squares)
        {
            int height = map.GetLength(0);
            int width = map.GetLength(1);

            // Terzo vertice
            int cr = br + pr;
            int cc = bc + pc;

            // Quarto vertice
            int dr = ar + pr;
            int dc = ac + pc;

            // Verifico che i vertici siano dentro la mappa
            if (cr < 0 || cr >= height ||
                cc < 0 || cc >= width ||
                dr < 0 || dr >= height ||
                dc < 0 || dc >= width)
                return;

            // Verifico che esistano entrambi i punti
            if (map[cr, cc] && map[dr, dc])
                squares++;
        }

        public void ShowMap(bool[,] map, char d = ' ')
        {
            Console.WriteLine($"------------------- d={d} -----------------------\n");
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    //Console.ForegroundColor = ConsoleColor.Green;
                    //Console.ForegroundColor = ConsoleColor.Red;
                    if (map[i, j]) Console.Write("*");
                    else Console.Write("O");
                }
                Console.WriteLine("");
            }
        }
        
    }
}
