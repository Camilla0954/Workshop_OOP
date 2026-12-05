using System;

public abstract class Media
{
    public string Type { get; }
    public string Title { get; }
    public int Year { get; }

    protected Media(string type, string title, int year)
    {
        Type = type;
        Title = title;
        Year = year;
    }

    public override string ToString() => $"[{Type}] {Title} ({Year})";
}

public class EBook : Media
{
    public string Author { get; }
    public string ISBN { get; }
    public string Language { get; }
    public int Pages { get; }

    public EBook(
        string type,
        string title,
        string author,
        int year,
        string isbn,
        string language,
        int pages)
        : base(type, title, year)
    {
        Author = author;
        ISBN = isbn;
        Language = language;
        Pages = pages;
    }

    public override string ToString() =>
        $"{base.ToString()} - {Author}, {Pages} pp. (ISBN: {ISBN}, {Language})";
}

public class Movie : Media
{
    public string Director { get; }
    public string Genre { get; }
    public string Language { get; }
    public int Duration { get; }

    public Movie(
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
        Language = language;
        Duration = duration;
    }

    public override string ToString() =>
        $"{base.ToString()} - Dir. {Director}, {Genre}, {Duration} min ({Language})";
}

public class Song : Media
{
    public string Language { get; }
    public int Duration { get; }
    public string Singer { get; }
    public string Composer { get; }
    public string FileType { get; }

    public Song(
        string type,
        string title,
        int year,
        string language,
        int duration,
        string singer,
        string composer,
        string fileType)
        : base(type, title, year)
    {
        Language = language;
        Duration = duration;
        Singer = singer;
        Composer = composer;
        FileType = fileType;
    }

    public override string ToString() =>
        $"{base.ToString()} - {Singer} (Comp. {Composer}), {Duration}s [{FileType}]";
}

public class VideoGame : Media
{
    public string Genre { get; }
    public string Publisher { get; }
    public string Platform { get; }

    public VideoGame(
        string type,
        string title,
        string genre,
        int year,
        string publisher,
        string platform)
        : base(type, title, year)
    {
        Genre = genre;
        Publisher = publisher;
        Platform = platform;
    }

    public override string ToString() =>
        $"{base.ToString()} - {Genre}, {Publisher} on {Platform}";
}

public class App : Media
{
    public string Publisher { get; }
    public string Platform { get; }
    public string Version { get; }
    public double FileSize { get; }

    public App(
        string type,
        string title,
        int year,
        string publisher,
        string platform,
        string version,
        double fileSize)
        : base(type, title, year)
    {
        Publisher = publisher;
        Platform = platform;
        Version = version;
        FileSize = fileSize;
    }

    public override string ToString() =>
        $"{base.ToString()} v{Version} - {Publisher} ({Platform}, {FileSize} MB)";
}

public class Podcast : Media
{
    public string Language { get; }
    public string Host { get; }
    public string Guest { get; }
    public int Episode { get; }
   
    public Podcast(
        string type,
        string title,
        int year,
        string language,
        string host,
        string guest,
        int episode)
        : base(type, title, year)
    {
        Language = language;
        Host = host;
        Guest = guest;
        Episode = episode;
    }

    public override string ToString() =>
        $"{base.ToString()} Ep. {Episode} - Host: {Host}, Guest: {Guest} ({Language})";
}

public class Image : Media
{
    public string Genre { get; }
    public string Resolution { get; }
    public string FileFormat { get; }
    public string DateTaken { get; }

    public Image(
        string type,
        string title,
        string genre,
        int year,
        string resolution,
        string fileFormat,
        string dateTaken)
        : base(type, title, year)
    {
        Genre = genre;
        Resolution = resolution;
        FileFormat = fileFormat;
        DateTaken = dateTaken;
    }

    public override string ToString() =>
        $"{base.ToString()} [{Genre}] {Resolution} {FileFormat} (Taken: {DateTaken})";
}