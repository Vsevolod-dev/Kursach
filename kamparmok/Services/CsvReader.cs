using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using kamparmok.Models;

namespace kamparmok.Services
{
    public class CsvReader
    {
        private const char Separator = ';';

        public DataSet Read(string filePath)
        {
            string fullText;
            using (FileStream file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(file))
                fullText = reader.ReadToEnd();

            int separatorCount = new Regex(";").Matches(fullText).Count;
            if (separatorCount == 0)
                throw new Exception("Не удалось найти разделитель в файле");

            string[] allRows = File.ReadAllLines(filePath);
            int columnCount = separatorCount / allRows.Length + 1;

            var validRows = new List<double[]>();
            foreach (string rawRow in allRows)
            {
                string row = rawRow;
                if (IsValidRow(ref row))
                {
                    string[] parts = row.Split(Separator);
                    double[] values = new double[columnCount];
                    for (int j = 0; j < columnCount && j < parts.Length; j++)
                        values[j] = Convert.ToDouble(parts[j].Replace(',', '.'));
                    validRows.Add(values);
                }
            }

            int rowCount = validRows.Count;
            double[,] data = new double[rowCount, columnCount];
            for (int i = 0; i < rowCount; i++)
                for (int j = 0; j < columnCount; j++)
                    data[i, j] = validRows[i][j];

            return new DataSet
            {
                Values = data,
                RowCount = rowCount,
                ColumnCount = columnCount
            };
        }

        private bool IsValidRow(ref string row)
        {
            char[] possibleChars = { '0','1','2','3','4','5','6','7','8','9','-',',',';' };
            row = row.Replace(" ", "");
            for (int i = 0; i < row.Length; ++i)
            {
                bool found = false;
                foreach (char symbol in possibleChars)
                {
                    if (row[i] == symbol)
                    {
                        if (row[i] == Separator)
                            if (((i != row.Length - 1) && (row[i + 1] == Separator)) || i == 0)
                                return false;
                        found = true;
                        break;
                    }
                }
                if (!found) return false;
            }
            return true;
        }
    }
}
