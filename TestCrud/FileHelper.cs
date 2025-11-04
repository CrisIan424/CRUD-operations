using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace TestCrud
{
    public static class FileHelper
    {
        public static int GetNextID(string filePath)
        {
            if (!File.Exists(filePath))
                return 1;

            var lines = File.ReadAllLines(filePath)
                .Where(line => !string.IsNullOrWhiteSpace(line));

            var ids = lines.Select(line => int.Parse(line.Split(',')[0]));
            return ids.Any() ? ids.Max() + 1 : 1;
        }

        public static void SortFileByID(string filePath)
        {
            if (!File.Exists(filePath)) return;

            var sortedLines = File.ReadAllLines(filePath)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .OrderBy(line => int.Parse(line.Split(',')[0]))
                .ToList();

            File.WriteAllLines(filePath, sortedLines);
        }
    }
}
