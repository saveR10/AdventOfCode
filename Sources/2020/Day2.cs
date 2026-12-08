using AOC;
using AOC.DataStructures.Clustering;
using AOC.Model;
using AOC.SearchAlghoritmhs;
 
 
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Threading;
using System.Xml.Schema;
using static AOC.SearchAlghoritmhs.ResearchAlgorithmsAttribute;
using System.Runtime.InteropServices;

namespace AOC2020
{
    public class Day2 : Solver, IDay
    {

        public void Part1(object input, bool test, ref object solution)
        {
            long prod = 0;
            string inputText = (string)input;

            foreach (var l in inputText.Split(
                Delimiter.delimiter_line,
                StringSplitOptions.RemoveEmptyEntries))
            {
                // Formato: 1-3 a: abcde
                int separator = l.IndexOf(':');

                string policy = l.Substring(0, separator);
                string password = l.Substring(separator + 1).Trim();

                int space = policy.IndexOf(' ');
                int dash = policy.IndexOf('-');

                int min = int.Parse(policy.Substring(0, dash));
                int max = int.Parse(policy.Substring(dash + 1, space - dash - 1));

                char letter = policy[space + 1];

                int count = 0;

                foreach (char c in password)
                {
                    if (c == letter)
                        count++;
                }

                if (count >= min && count <= max)
                    prod++;
            }

            solution = prod;
        }

        public void Part2(object input, bool test, ref object solution)
        {
            long prod = 0;
            string inputText = (string)input;

            foreach (var l in inputText.Split(
                Delimiter.delimiter_line,
                StringSplitOptions.RemoveEmptyEntries))
            {
                // Formato: 1-3 a: abcde
                int separator = l.IndexOf(':');

                string policy = l.Substring(0, separator);
                string password = l.Substring(separator + 1).Trim();

                int space = policy.IndexOf(' ');
                int dash = policy.IndexOf('-');

                int min = int.Parse(policy.Substring(0, dash));
                int max = int.Parse(policy.Substring(dash + 1, space - dash - 1));

                char letter = policy[space + 1];

                int count = 0;

                foreach (char c in password)
                {
                    if (c == letter)
                        count++;
                }

                if ((password[min - 1] == letter) ^ (password[max - 1] == letter))
                    prod++;
            }

            solution = prod;
        }

    }
}

