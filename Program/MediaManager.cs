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