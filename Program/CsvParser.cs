using System;
using System.Collections.Generic;
using System.IO;

public static class CsvParser
{
    public static List<Dictionary<string, string>> ReadCsv(string filePath)
    {
        List<Dictionary<string, string>> rows = new List<Dictionary<string, string>>();

        using (StreamReader reader = new StreamReader(filePath))
        {
            string? headerLine = reader.ReadLine();

            if (headerLine == null)
            {
                return rows;
            }
            string[] headers = headerLine.Split(',');

            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }
                string[] values = line.Split(',');

                Dictionary<string, string> row = new Dictionary<string, string>();

                for (int i = 0; i < headers.Length; i++)
                {
                    string value = "";

                    if (i < values.Length)
                    {
                        value = values[i];
                    }
                    row[headers[i]] = value;
                }
                rows.Add(row);
            }
        }
        return rows;
    }
}
