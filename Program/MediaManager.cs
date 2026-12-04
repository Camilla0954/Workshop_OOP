using System;
using System.IO;

public static class MediaManager
{
    public static List<Media> LoadMedia(string filePath)
    {
        List<Media> mediaList = new List<Media>();

        using (StreamReader reader = new StreamReader(filePath))
        {
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }
                string[] values = line.Split(',');  // Split based on the comma delimiter
                                                    // Process values here
                switch (values[0])
                {
                    case "EBook":
                        mediaList.Add(new EBook(
                        values[0],
                        values[1],
                        values[2],
                        int.Parse(values[5]),
                        values[6],
                        values[7],
                        int.Parse(values[8])
                        ));
                        break;
                    case "Movie":
                        mediaList.Add(new Movie(
                        values[0],
                        values[1],
                        values[3],
                        values[4],
                        int.Parse(values[5]),
                        values[7],
                        int.Parse(values[9])
                        ));
                        break;

                }
            }
        }
        return mediaList;
    }
}