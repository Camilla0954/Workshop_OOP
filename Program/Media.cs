using System;

public abstract class Media
{
    public string Type {get;}
    public string Title {get;}
    public int Year {get;}

    protected Media(string type, string title, int year)
    {
        Type = type;
        Title = title;
        Year = year;
    }
}

public class EBook : Media
{
    public string Author {get;}
    public int Pages {get;}
    public string ISBN {get;}
    public string Language {get;}

    public EBook(//1,2,6,7,8
        string type,
        string title,
        string author,
        int year,
        string isbn,
        string language,
        int pages)
        : base(type,title, year)
    {
        Author = author;
        Pages = pages;
        ISBN = isbn;
        Language = language;

    }
}
public class Movie : Media
{
    public string Director {get;}
    public string Genre {get;}
    public int Duration {get;}
    public string Language {get;}

    public Movie(//1,3,4,5,7,9
        string type,
        string title,
        string director,
        string genre,
        int year,
        string language,
        int duration)
        : base(type, title, year)
    {
        Director = director;
        Genre = genre;
        Duration = duration;
        Language = language;
    }
}
//0-Type,1-Title,2-Author,3-Director,4-Genre,5-Year,6-ISBN,7-Language,8-Pages,9-Duration,10-Singer,11-Composer,12-FileType,13-Publisher,14-Platform,15-Version,16-FileSize,17-Resolution,18-FileFormat,19-DateTaken,20-Host,21-Guest,22-Episode