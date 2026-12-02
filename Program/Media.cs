using System;
using System.IO;

class MediaImp
{
    static void MediaImplementataion()
    {
        string filePath = "data.csv";

        using (StreamReader reader = new StreamReader(filePath))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string[] values = line.Split(',');  // Split based on the comma delimiter
                                                    // Process values here
            }
        }
    }
}

public abstract class Media
{
    public string title {get;}

    public string language {get;}
}

public class Ebook : Media
{
    public string author {get;}
    public int pages {get;}
    public string isbn {get;}
}

//Type,Title,Author,Director,Genre,Year,ISBN,Language,Pages,Duration,Singer,Composer,FileType,Publisher,Platform,Version,FileSize,Resolution,FileFormat,DateTaken,Host,Guest,Episode