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
    [ResearchAlgorithms(
        title: "Day 1: Dusty Shed",
        TypologyEnum.Combinatorial,
        ResolutionEnum.None,
        DifficultEnum.Easy,
        "Conteggio delle occorrenze dei diversi ID tramite Dictionary. "
        + "Part 1: selezione dei 3 ID più frequenti e calcolo del loro prodotto. "
        + "Part 2: selezione dei 3 ID meno frequenti e calcolo del loro prodotto. "
        + "Utilizzo di LINQ per ordinamento e selezione dei primi tre elementi."
    )]
    public class Day1 : Solver, IDay
    {

        public void Part1(object input, bool test, ref object solution)
        {
            string inputText = (string)input;

            Dictionary<int, int> types = new Dictionary<int, int>();

            foreach (var l in inputText.Split(
                Delimiter.delimiter_line,
                StringSplitOptions.RemoveEmptyEntries))
            {
                int type = int.Parse(l);

                types[type] = types.TryGetValue(type, out int count)
                    ? count + 1
                    : 1;
            }

            var top3 = types
                .OrderByDescending(x => x.Value)
                .Take(3);

            long product = 1;

            foreach (var item in top3)
            {
                product *= item.Key;
            }

            solution = product;
        }


        public void Part2(object input, bool test, ref object solution)
        {
            string inputText = (string)input;

            Dictionary<int, int> types = new Dictionary<int, int>();

            foreach (var l in inputText.Split(
                Delimiter.delimiter_line,
                StringSplitOptions.RemoveEmptyEntries))
            {
                int type = int.Parse(l);

                types[type] = types.TryGetValue(type, out int count)
                    ? count + 1
                    : 1;
            }

            var bottom3 = types
                .OrderBy(x => x.Value)
                .Take(3);

            long product = 1;

            foreach (var item in bottom3)
            {
                product *= item.Key;
            }

            solution = product;
        }



    }
}
