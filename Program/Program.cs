Console.WriteLine("Hellooooo, World!");
// :(mmmmmmmmmmm
//Testing the parser:)
List<Media> mediaList = MediaManager.LoadMedia("..\\Variables\\data.csv");

Console.WriteLine($"{mediaList.Count} media items loaded");

foreach (Media media in mediaList)
{
    Console.WriteLine(media.Title);
}