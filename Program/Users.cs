public abstract class Users
{
    public string name {get; set;}
    public int age {get; set;}
    public int CPR {get; set;}

    //public string GetMediaList<List>()
    //{
        // Implementation for getting media list
    //}
}

public class Borrower : Users
{
    public Borrower(string name, int age, int CPR)
    {
        this.name = name;
        this.age = age;
        this.CPR = CPR;

        Dictionary<string, string> borrowedMedia = new Dictionary<string, string>();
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
    public Employee(string name, int age, int CPR)
    {
        this.name = name;
        this.age = age;
        this.CPR = CPR;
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
    public Admin(string name, int age, int CPR) : base(name, age, CPR)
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