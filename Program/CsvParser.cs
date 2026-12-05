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

            string[] headers = SplitCsvLine(headerLine);
            for (int i = 0; i < headers.Length; i++)
            {
                headers[i] = headers[i].Trim();
            }

            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] values = SplitCsvLine(line);
                Dictionary<string, string> row = new Dictionary<string, string>();

                for (int i = 0; i < headers.Length; i++)
                {
                    row[headers[i]] = i < values.Length ? values[i] : string.Empty;
                }

                rows.Add(row);
            }
        }

        return rows;
    }

    private static string[] SplitCsvLine(string line)
    {
        List<string> fields = new List<string>();
        bool inQuotes = false;
        int start = 0;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                fields.Add(Unquote(line.Substring(start, i - start)));
                start = i + 1;
            }
        }

        fields.Add(Unquote(line.Substring(start)));
        return fields.ToArray();
    }

    private static string Unquote(string field)
    {
        string trimmed = field.Trim();
        if (trimmed.Length >= 2 && trimmed.StartsWith("\"") && trimmed.EndsWith("\""))
        {
            return trimmed.Substring(1, trimmed.Length - 2).Replace("\"\"", "\"");
        }
        return trimmed;
    }
}