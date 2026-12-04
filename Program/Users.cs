using System.Configuration.Assemblies;

public abstract class Users
{
    public string? Name { get; set; }
    public int Age { get; set; }
    public int CPR { get; set; }

    public string Password { get; set; }

    //public string GetMediaList<List>()
    //{
    // Implementation for getting media list
    //}
    public void ViewAccount()
    {
        
    }
}

public class Borrower : Users
{
    public Borrower(string name, int age, int CPR, string password)
    {
        this.Name = name;
        this.Age = age;
        this.CPR = CPR;
        this.Password = password;

        Dictionary<string, string> borrowedMedia = new Dictionary<string, string>();
    }

    public void BorrowMediaMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Borrow Media ===");
        Console.WriteLine("1. Ebooks");
        Console.WriteLine("2. Movies");
        Console.WriteLine("3. Songs");
        Console.WriteLine("4. Video Games");
        Console.WriteLine("5. Apps");
        Console.WriteLine("6. Podcasts");
        Console.WriteLine("7. Images");
        Console.WriteLine("8. Back");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                //show all Ebooks
                break;

            case 2:
                //show all movies
                break;

            case 3:
                //show all songs
                break;

            case 4:
                //show all games
                break;

            case 5:
                //show all apps
                break;

            case 6:
                //show all podcasts
                break;

            case 7:
                //show all images
                break;

            case 8:
                return;
        }
    }

    public void ReturnMediaMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Return Media ===");
        Console.WriteLine("List of borrowed items:");
        //show a full list of currently borrowed items
        Console.WriteLine("6. Back");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 6:
                return;
        }
    }

    public void BorrowMedia()
    {
        // Implementation for borrowing media
    }

    public void ReturnMedia()
    {
        // Implementation for returning media
    }

    public void RateMedia()
    {
        // Implementation for rating media
    }

    public void DeleteAccount()
    {
        // Implementation for deleting account
    }

    public void DownloadMedia()
    {
        // Implementation for downloading media
    }

    public void ViewBorrowedMedia()
    {
        // Implementation for viewing borrowed media
    }

    public void ViewHistory()
    {
        // Implementation for viewing history
    }
}

public class Employee : Users
{
    public Employee(string name, int age, int CPR, string password)
    {
        this.Name = name;
        this.Age = age;
        this.CPR = CPR;
        this.Password = password;
    }

    public void EditMediaMenu() { }

    public void AddMedia()
    {
        // Implementation for adding media
    }

    public void DeleteMedia()
    {
        // Implementation for deleting media
    }

    public void GetAccountName()
    {
        // Implementation for viewing account information
    }

    public void GetAccountAge()
    {
        // Implementation for viewing account age
    }

    public void GetAccountID()
    {
        // Implementation for viewing account ID
    }
}

public class Admin : Employee
{
    public Admin(string name, int age, int CPR, string password)
        : base(name, age, CPR, password) { }

    public void EditUserMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Edit Users ===");
        Console.WriteLine("1. Delete User");
        Console.WriteLine("2. Add User");
        Console.WriteLine("3. Edit User");
        Console.WriteLine("4. Back");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                DeleteUser();
                break;

            case 2:
                AddUser();
                break;

            case 3:
                EditUser();
                break;
            case 4:
                return;
        }
    }

    public void AddUser()
    {
        // Implementation for adding user
    }

    public void DeleteUser()
    {
        // Implementation for deleting user
    }

    public void EditUser()
    {
        // Implementation for editing user
    }
}
