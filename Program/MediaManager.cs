using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public static class MediaManager
{
    public static List<Media> LoadMedia(string filePath)
    {
        List<Media> mediaList = new List<Media>();

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"CSV file not found: {filePath}");
            return mediaList;
        }

        List<Dictionary<string, string>> rows = CsvParser.ReadCsv(filePath);

        foreach (Dictionary<string, string> row in rows)
        {
            string type = GetValue(row, "Type");
            string title = GetValue(row, "Title");

            try
            {
                int year = ParseInt(row, "Year");

                switch (type)
                {
                    case "EBook":
                        mediaList.Add(new EBook(
                            type,
                            title,
                            GetValue(row, "Author"),
                            year,
                            GetValue(row, "ISBN"),
                            GetValue(row, "Language"),
                            ParseInt(row, "Pages")
                        ));
                        break;

                    case "Movie":
                        mediaList.Add(new Movie(
                            type,
                            title,
                            GetValue(row, "Director"),
                            GetValue(row, "Genre"),
                            year,
                            GetValue(row, "Language"),
                            ParseInt(row, "Duration")
                        ));
                        break;

                    case "Song":
                        mediaList.Add(new Song(
                            type,
                            title,
                            year,
                            GetValue(row, "Language"),
                            ParseInt(row, "Duration"),
                            GetValue(row, "Singer"),
                            GetValue(row, "Composer"),
                            GetValue(row, "FileType")
                        ));
                        break;

                    case "VideoGame":
                        mediaList.Add(new VideoGame(
                            type,
                            title,
                            GetValue(row, "Genre"),
                            year,
                            GetValue(row, "Publisher"),
                            GetValue(row, "Platform")
                        ));
                        break;

                    case "App":
                        mediaList.Add(new App(
                            type,
                            title,
                            year,
                            GetValue(row, "Publisher"),
                            GetValue(row, "Platform"),
                            GetValue(row, "Version"),
                            ParseDouble(row, "FileSize")
                        ));
                        break;

                    case "Podcast":
                        mediaList.Add(new Podcast(
                            type,
                            title,
                            year,
                            GetValue(row, "Language"),
                            GetValue(row, "Host"),
                            GetValue(row, "Guest"),
                            ParseInt(row, "Episode")
                        ));
                        break;

                    case "Image":
                        mediaList.Add(new Image(
                            type,
                            title,
                            GetValue(row, "Genre"),
                            year,
                            GetValue(row, "Resolution"),
                            GetValue(row, "FileFormat"),
                            GetValue(row, "DateTaken")
                        ));
                        break;

                    default:
                        Console.WriteLine($"Unknown media type: '{type}'");
                        break;
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Skipping '{title}' ({type}): {ex.Message}");
            }
        }

        return mediaList;
    }

    private static string GetValue(Dictionary<string, string> row, string key)
    {
        return row.TryGetValue(key, out string? value) && value is not null
            ? value.Trim()
            : string.Empty;
    }

    private static int ParseInt(Dictionary<string, string> row, string key)
    {
        string raw = GetValue(row, key);
        if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
        {
            throw new FormatException($"Expected integer for '{key}', got '{raw}'.");
        }
        return result;
    }

    private static double ParseDouble(Dictionary<string, string> row, string key)
    {
        string raw = GetValue(row, key).Replace(',', '.');
        if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
        {
            throw new FormatException($"Expected number for '{key}', got '{raw}'.");
        }
        return result;
    }
}