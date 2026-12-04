using System;
using System.IO;

/*public static class MediaManager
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
                    row["Title"],
                    row["Language"],
                    row["Author"],
                    row["ISBN"],
                    int.Parse(row["Pages"])
                    ));

                    break;

                case "Movie":
                    mediaList.Add(new Movie(
                    row["Title"],
                    row["Language"],
                    row["Director"],
                    row["Genre"],
                    int.Parse(row["Duration"])
                    ));

                    break;

                case "Song":

                    mediaList.Add(new Song(
                        row["Title"],
                        row["Language"],
                        row["Singer"],
                        row["Composer"],
                        row["FileType"]
                    ));

                    break;

                case "VideoGame":

                    mediaList.Add(new VideoGame(
                        row["Title"],
                        row["Language"],
                        row["Genre"],
                        row["Publisher"],
                        row["Platform"]
                    ));

                    break;

                case "App":

                    mediaList.Add(new App(
                        row["Title"],
                        row["Language"],
                        row["Publisher"],
                        row["Platform"],
                        row["Version"],
                        double.Parse(row["FileSize"])
                    ));

                    break;

                case "Podcast":

                    mediaList.Add(new Podcast(
                        row["Title"],
                        row["Language"],
                        row["Host"],
                        row["Guest"],
                        int.Parse(row["Episode"])
                    ));

                    break;

                case "Image":

                    mediaList.Add(new Image(
                        row["Title"],
                        row["Language"],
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
