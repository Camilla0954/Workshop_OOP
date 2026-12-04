using System;
using System.IO;
using System.Collections.Generic;
using MediaCreator;

public static class MediaManager
{
    public static List<Media> LoadMedia(string filePath)
    {
        List<Media> mediaList = new List<Media>();

        List<Dictionary<string, string>> rows = CsvParser.ReadCsv(filePath);


        foreach (Dictionary<string, string> row in rows)
        {
            switch (row["Type"])
            {
                case "EBook":
                    mediaList.Add(new EBook(
                        row["Type"],
                        row["Title"],
                        row["Author"],
                        int.Parse(row["Year"]),
                        row["ISBN"],
                        row["Language"],
                        int.Parse(row["Pages"])
                    ));

                    break;

                case "Movie":
                    mediaList.Add(new Movie(
                        row["Type"],
                        row["Title"],
                        row["Director"],
                        row["Genre"],
                        int.Parse(row["Year"]),
                        row["Language"],
                        int.Parse(row["Duration"])
                    ));

                    break;

                case "Song":

                    mediaList.Add(new Song(
                        row["Type"],
                        row["Title"],
                        int.Parse(row["Year"]),
                        row["Language"],
                        row["Singer"],
                        row["Composer"],
                        row["FileType"]
                    ));

                    break;

                case "VideoGame":

                    mediaList.Add(new VideoGame(
                        row["Type"],
                        row["Title"],
                        row["Genre"],
                        int.Parse(row["Year"]),
                        row["Publisher"],
                        row["Platform"]
                    ));

                    break;

                case "App":

                    mediaList.Add(new App(
                        row["Type"],
                        row["Title"],
                        int.Parse(row["Year"]),
                        row["Publisher"],
                        row["Platform"],
                        row["Version"],
                        double.Parse(row["FileSize"])
                    ));

                    break;

                case "Podcast":

                    mediaList.Add(new Podcast(
                        row["Type"],
                        row["Title"],
                        int.Parse(row["Year"]),
                        row["Language"],
                        row["Host"],
                        row["Guest"],
                        int.Parse(row["Episode"])
                    ));

                    break;

                case "Image":

                    mediaList.Add(new Image(
                        row["Type"],
                        row["Title"],
                        int.Parse(row["Year"]),
                        row["Resolution"],
                        row["FileFormat"],
                        row["DateTaken"]
                    ));

                    break;

                default:

                    Console.WriteLine(
                        $"Unknown media type: {row["Type"]}");
                    break;
            }
        }
        return mediaList;
    }
}