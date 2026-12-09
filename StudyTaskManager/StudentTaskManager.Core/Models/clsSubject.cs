namespace StudentTaskManager.Core.Models;

public class clsSubject
{
    public string Name { get; private set;  }


    public clsSubject(string name)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            Name = name;
        }
        else
            throw new ArgumentException("Subject name cannot be empty.", nameof(name)); 
    }



    public void Rename(string newName)
    {
        if (!string.IsNullOrWhiteSpace(newName))
        {
            Name = newName; 
        }
        else
        {
            throw new ArgumentException("new name cannot be empty.", nameof(newName));  
        }
        
    }
    
}