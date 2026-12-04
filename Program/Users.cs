using System.Configuration.Assemblies;

public abstract class Users
{
    public string? Name {get; set;}
    public int Age {get; set;}
    public int CPR {get; set;}

    public string Password {get; set;}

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
    
    }
    public void ReturnMediaMenu()
    {
    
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
public class Employee: Users
{
    public Employee(string name, int age, int CPR, string password)
    {
        this.Name = name;
        this.Age = age;
        this.CPR = CPR;
        this.Password = password;
    }
    public void EditMediaMenu()
    {
    
    }
    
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

public class Admin: Employee
{
    public Admin(string name, int age, int CPR, string password) : base(name, age, CPR, password)
    {
    }
    public void EditUserMenu()
    {
        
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