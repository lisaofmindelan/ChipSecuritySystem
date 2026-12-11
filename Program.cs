using System;
using System.Collections.Generic;
using System.Linq;

namespace ChipSecuritySystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            RunTests();
        }

        public static bool SortAllChips(List<ColorChip> unsortedChips)
        {
            Console.WriteLine("Starting sort...");

            var input = string.Join(" ", unsortedChips.Select(sc => $"[{sc.ToString()}]"));
            Console.WriteLine($"Input: {input}");

            var sortedChips = SortChips(unsortedChips, Color.Blue);
            if (!sortedChips.Any() || sortedChips.Last().EndColor != Color.Green)
            {
                Console.WriteLine(Constants.ErrorMessage);
                Console.WriteLine();
                return false;
            }

            var solution = string.Join(" ", sortedChips.Select(sc => $"[{sc.ToString()}]"));
            Console.WriteLine($"Master panel unlocked! Solution: Blue {solution} Green");
            Console.WriteLine();

            return true;
        }

        public static List<ColorChip> SortChips(List<ColorChip> unsortedChips, Color startColor)
        {
            var sortedChips = new List<ColorChip>();
            var currentColor = startColor;

            while (unsortedChips.Any()) 
            {
                var currentMatchingChips = unsortedChips.Where(uc => uc.StartColor == currentColor);
                
                if (!currentMatchingChips.Any())
                {
                    return sortedChips;
                }

                if (currentMatchingChips.Count() == 1)
                {
                    var onlyMatchingChip = currentMatchingChips.First();
                    sortedChips.Add(onlyMatchingChip);
                    currentColor = onlyMatchingChip.EndColor;
                    unsortedChips.Remove(onlyMatchingChip);
                    continue;
                }

                if (currentMatchingChips.Count() > 1)
                {
                    var highestChipCount = 0;
                    var bestSortedChips = new List<ColorChip>();

                    foreach (var matchingChip in currentMatchingChips)
                    {
                        var unsortedChipsOption = unsortedChips.Select(uc => new ColorChip(uc.StartColor, uc.EndColor)).ToList();
                        var matchingChipOption = unsortedChipsOption.First(uco => uco.StartColor == matchingChip.StartColor && uco.EndColor == matchingChip.EndColor);

                        var sortedChipsOption = new List<ColorChip>();
                        sortedChipsOption.Add(matchingChipOption);
                        var currentColorOption = matchingChipOption.EndColor;
                        unsortedChipsOption.Remove(matchingChipOption);

                        sortedChipsOption.AddRange(SortChips(unsortedChipsOption, currentColorOption));
                        if(sortedChipsOption.Count() > highestChipCount)
                        {
                            if (sortedChipsOption.Last().EndColor != Color.Green) continue;
                            highestChipCount = sortedChipsOption.Count();
                            bestSortedChips = sortedChipsOption;
                        }                        
                    }

                    sortedChips.AddRange(bestSortedChips);
                    unsortedChips.Clear();
                    continue;
                }
            }

            return sortedChips;
        }

        public static void RunTests()
        {
            // Readme Example
            var test1 = new List<ColorChip>()
            {
                new ColorChip(Color.Blue, Color.Yellow),
                new ColorChip(Color.Red, Color.Green),
                new ColorChip(Color.Yellow, Color.Red),
                new ColorChip(Color.Orange, Color.Purple)
            };

            // Multiple Blue starts, only 1 success path
            var test2 = new List<ColorChip>()
            {
                new ColorChip(Color.Blue, Color.Yellow),
                new ColorChip(Color.Red, Color.Green),
                new ColorChip(Color.Yellow, Color.Red),
                new ColorChip(Color.Blue, Color.Purple)
            };

            // Multiple Blue starts, multiple success paths
            var test3 = new List<ColorChip>()
            {
                new ColorChip(Color.Blue, Color.Yellow),
                new ColorChip(Color.Red, Color.Green),
                new ColorChip(Color.Yellow, Color.Red),
                new ColorChip(Color.Blue, Color.Purple),
                new ColorChip(Color.Purple, Color.Yellow)
            };

            // No Blue starts
            var test4 = new List<ColorChip>()
            {
                new ColorChip(Color.Green, Color.Yellow),
                new ColorChip(Color.Red, Color.Green),
                new ColorChip(Color.Yellow, Color.Red),
                new ColorChip(Color.Orange, Color.Purple),
                new ColorChip(Color.Red, Color.Blue)
            };

            // No Green ends
            var test5 = new List<ColorChip>()
            {
                new ColorChip(Color.Blue, Color.Yellow),
                new ColorChip(Color.Red, Color.Blue),
                new ColorChip(Color.Yellow, Color.Red),
                new ColorChip(Color.Orange, Color.Purple),
                new ColorChip(Color.Green, Color.Red)
            };

            // Empty
            var test6 = new List<ColorChip>();

            // Multiple green ends, multiple success paths
            var test7 = new List<ColorChip>()
            {
                new ColorChip(Color.Blue, Color.Yellow),
                new ColorChip(Color.Red, Color.Green),
                new ColorChip(Color.Yellow, Color.Red),
                new ColorChip(Color.Red, Color.Purple),
                new ColorChip(Color.Purple, Color.Green)
            };

            SortAllChips(test1);
            SortAllChips(test2);
            SortAllChips(test3);
            SortAllChips(test4);
            SortAllChips(test5);
            SortAllChips(test6);
            SortAllChips(test7);
        }
    }
}
