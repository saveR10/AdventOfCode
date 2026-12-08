using AOC;
using AOC.DataStructures.Clustering;
using AOC.Model;
using AOC.SearchAlghoritmhs;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using static AOC.SearchAlghoritmhs.ResearchAlgorithmsAttribute;

namespace AOC2026
{
    [ResearchAlgorithms(
        title: "Day 2: Fulminating Farmland",
        TypologyEnum.Combinatorial, // riordinamento e raggruppamento di elementi.
        ResolutionEnum.Reduction,  // trasformazione del programma in una disposizione ottimizzata.
        DifficultEnum.Medium, //la prima parte è semplice, mentre la seconda richiede di individuare la strategia greedy per massimizzare gli spostamenti.
        "Simulazione di un percorso su una sequenza circolare infinita di sei colori "
        + "(roygbv). Part 1: calcolo della distanza percorsa dal robot, determinando "
        + "per ogni istruzione il numero di passi necessari per raggiungere il successivo "
        + "waypoint del colore richiesto, utilizzando l'aritmetica modulare. "
        + "Part 2: riordinamento ottimale delle istruzioni per massimizzare la distanza "
        + "percorsa. Si utilizza un approccio greedy che raggruppa i colori e li dispone "
        + "nell'ordine che massimizza gli spostamenti, mantenendo poi la simulazione "
        + "delle distanze utilizzata nella prima parte."
    )]
    public class Day2 : Solver, IDay
    {

        public void Part1(object input, bool test, ref object solution)
        {
            string sequence = "roygbv";
            string inputText = ((string)input).Trim();
            var test1 = "roygbv";
            var test2 = "vbgyor";
            var test3 = "vvvvvv";
            //inputText = test3;
            Dictionary<int, int> types = new Dictionary<int, int>();
            long position = 0;
            int arrayposition = 0;

            foreach (char l in inputText)
            {
                if (char.IsWhiteSpace(l))
                    continue;

                int distance = sequence.IndexOf(l);

                if (distance == -1)
                    throw new Exception($"Carattere non valido: '{l}'");

                int step = (distance - arrayposition + 6) % 6;

                if (step == 0)
                    step = 6;

                position += step;
                arrayposition = distance;
            }


            solution = position;
        }
        public void Part2(object input, bool test, ref object solution)
        {
            string program = ((string)input).Trim();
            var test1 = "rybryb";//-> rrbbyy , 32
            var test2 = "vrvbvg"; //-> rvvvbg, 33
            var test3 = "groovyyoyo"; //-> , 55
            var test4 = "roygbvroygbvroygbv"; //-> , 103
            //program = test1;
            program = MaximizeProgram(program);

            long position = 0;
            int arrayposition = 0;

            foreach (char l in program)
            {
                if (char.IsWhiteSpace(l))
                    continue;

                int distance = sequence.IndexOf(l);

                if (distance == -1)
                    throw new Exception($"Carattere non valido: '{l}'");

                int step = (distance - arrayposition + 6) % 6;

                if (step == 0)
                    step = 6;

                position += step;
                arrayposition = distance;
            }


            solution = position;
        }
        //var test2 = "vrvbvg"; //-> rvvvbg, 33
        string sequence = "roygbv";

        public string MaximizeProgram(string program)
        {
            int index = 0;
            
            var current = sequence[index];
            int colorPosition = sequence.IndexOf(current);
            char nextColor = sequence[colorPosition];
            
            while (index != program.Length - 1)
            {
                var next = program.IndexOf(nextColor, index);
                if (next > -1)
                {
                    if (index != next) program = SwapPosition(program, index, next);
                    index++;
                    current = program[index];
                }
                else
                {
                    colorPosition -= 1;
                    if (colorPosition < 0) colorPosition = colorPosition + sequence.Length;
                    colorPosition = colorPosition % sequence.Length;
                    nextColor = sequence[colorPosition];
                }
            }
            return program;
        }
        // 012345     012345
        //"rybryb" -> rrbyyb
        //string sequence = "roygbv";
        public string SwapPosition(string program, int index, int next)
        {
            var part1 = program.Substring(0, index);
            var part2 = program[next];
            var part3 = program.Substring(index + 1, next - index - 1);
            var part4 = program[index];
            var part5 = program.Substring(next+1,program.Length-(next+1));
            return part1 + part2 + part3 + part4 + part5 + "";
        }
    }
}
