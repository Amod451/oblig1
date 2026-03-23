namespace obliatorisk_oppgave_1;

public class bruker
{
    public int Id { get; set; } 
    public string Name { get; set; } 
    public string Email { get; set; }

    public bruker(int id, string name, string email)
    {
        Id = id;
        this.Name = name;
        this.Email = email; 
        
    }  
    
}