namespace XunitTraitsDemo.Core;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class UserService
{
    private readonly List<User> _users = new();
    private int _nextId = 1;

    public User CreateUser(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty");
        
        if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            throw new ArgumentException("Invalid email address");

        var user = new User
        {
            Id = _nextId++,
            Name = name,
            Email = email,
            IsActive = true
        };

        _users.Add(user);
        return user;
    }

    public User? GetUserById(int id)
    {
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public IEnumerable<User> GetActiveUsers()
    {
        return _users.Where(u => u.IsActive).ToList();
    }

    public void DeactivateUser(int id)
    {
        var user = GetUserById(id);
        if (user != null)
        {
            user.IsActive = false;
        }
    }

    private bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;
            
        var atIndex = email.IndexOf('@');
        if (atIndex <= 0 || atIndex == email.Length - 1)
            return false;
            
        var dotIndex = email.LastIndexOf('.');
        if (dotIndex <= atIndex || dotIndex == email.Length - 1)
            return false;
            
        // Check for spaces (simple validation)
        if (email.Contains(' '))
            return false;
            
        return true;
    }
}