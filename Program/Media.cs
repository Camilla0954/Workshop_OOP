using System;

public abstract class Media
{
    public string Title {get;}
    public string Language {get;}

    protected Media(string title, string language)
    {
        Title = title;
        Language = language;
    }
}

public class EBook : Media
{
    public string Author {get;}
    public int Pages {get;}
    public string ISBN {get;}

    public EBook(//1,2,6,7,8
        string title,
        string author,
        string isbn,
        string language,
        int pages)
        : base(title, language)
    {
        Author = author;
        Pages = pages;
        ISBN = isbn;

    }
}

//0-Type,1-Title,2-Author,3-Director,4-Genre,5-Year,6-ISBN,7-Language,8-Pages,9-Duration,10-Singer,11-Composer,12-FileType,13-Publisher,14-Platform,15-Version,16-FileSize,17-Resolution,18-FileFormat,19-DateTaken,20-Host,21-Guest,22-Episode