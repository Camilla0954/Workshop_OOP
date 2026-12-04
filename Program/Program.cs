using MediaCreator;
Borrower borrower1 = new Borrower("John Doe", 25, 123456789);
Console.WriteLine($"Borrower Name: {borrower1.name}, Age: {borrower1.age}, CPR: {borrower1.CPR}");


//Testing the parser:)
List<Media> mediaList = MediaManager.LoadMedia("..\\Variables\\data.csv");

Console.WriteLine($"{mediaList.Count} media items loaded");

foreach (Media media in mediaList)
{
    Console.WriteLine(media.Type + ": " + media.Title + " " + media.Year);
}