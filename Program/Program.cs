/*Borrower borrower1 = new Borrower("John Doe", 25, 123456789);
Console.WriteLine($"Borrower Name: {borrower1.name}, Age: {borrower1.age}, CPR: {borrower1.CPR}");



//Testing the parser:)
List<Media> mediaList = MediaManager.LoadMedia("..\\Variables\\data.csv");

Console.WriteLine($"{mediaList.Count} media items loaded");

foreach (Media media in mediaList)
{
    Console.WriteLine(media.Type + ": " + media.Title + " " + media.Year);
}*/

List<Users> users = new List<Users>()
{
  new Borrower("Camilla", 27, 270199, "cuteAelin79"),
  new Employee("Ella", 26, 091000, "iLoveMyMom"),
  new Admin("Cisco", 19, 241207, "DiscoCisco67")
};

static Users Login(List<Users> users)
{
    Console.WriteLine("Enter username:");
    Console.ReadLine();
    Console.Write("Enter Password: ");
    string password = Console.ReadLine();

    foreach (Users user in users)
    {
        if (password == null)
        {
            throw new ArgumentException("Please type in your password");
        }
        if (user.Password == password)
        {
            Console.WriteLine($"Welcome {user.Name}!");
            return user;
        }
        else
        {
            Console.WriteLine("Wrong password");
        }
    }

    Console.WriteLine("User not found.");
    return null;
}

while (true)
{
    Users loggedInUser = Login(users);
    if(loggedInUser == null)
        continue;
    ShowMenu(loggedInUser);
}

static void ShowMenu(Users user)
{
    if (user is Admin)
    {
        AdminMenu((Admin)user);
    }
    else if (user is Employee)
    {
        EmployeeMenu((Employee)user);
    }
    else if (user is Borrower)
    {
        BorrowerMenu((Borrower)user);
    }
}

static void AdminMenu(Admin admin)
{
    bool running = true;

    while (running)
    {
        Console.Clear();

        Console.WriteLine("=== Admin Menu ===");
        Console.WriteLine("1. Edit Users");
        Console.WriteLine("2. Edit Media");
        Console.WriteLine("3. View Account");
        Console.WriteLine("4. Logout");
        
        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
            admin.EditUserMenu();
            break;
            case 2:
            admin.EditMediaMenu();
            break;
            case 3:
            admin.ViewAccount();
            break;
            case 4:
            running = false;
            Console.Clear();
            break;
        }
    }
}
static void EmployeeMenu(Employee employee)
{
    bool running = true;

    while (running)
    {
        Console.Clear();

        Console.WriteLine("=== Employee Menu ===");
        Console.WriteLine("1. Edit Media");
        Console.WriteLine("2. View Account");
        Console.WriteLine("3. Logout");
        
        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
            employee.EditMediaMenu();
            break;
            case 2:
            employee.ViewAccount();
            break;
            case 3:
            running = false;
            Console.Clear();
            break;
        }
    }
}

static void BorrowerMenu(Borrower borrower)
{
    bool running = true;

    while (running)
    {
        Console.Clear();

        Console.WriteLine("=== Borrower Menu ===");
        Console.WriteLine("1. Borrow Media");
        Console.WriteLine("2. Return Media");
        Console.WriteLine("3. View Account");
        Console.WriteLine("4. Logout");
        
        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
            borrower.BorrowMediaMenu();
            break;
            case 2:
            borrower.ReturnMediaMenu();
            break;
            case 3:
            borrower.ViewAccount();
            break;
            case 4:
            running = false;
            Console.Clear();
            break;
        }
    }
}

