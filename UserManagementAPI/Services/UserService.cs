using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public class UserService : IUserService
{
    private readonly List<User> _users = new();
    private int _nextId = 1;

    /// <summary>Returns a snapshot of all users to avoid concurrent modification during serialization.</summary>
    public IEnumerable<User> GetAll()
    {
        lock (_users)
        {
            return _users.ToList();
        }
    }

    public User? GetById(int id)
    {
        lock (_users)
        {
            return _users.Find(u => u.Id == id);
        }
    }

    public User Add(User user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        lock (_users)
        {
            user.Id = _nextId++;
            user.CreatedAt = DateTime.UtcNow;
            _users.Add(user);
            return user;
        }
    }

    public User? Update(int id, User user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        lock (_users)
        {
            var existing = _users.Find(u => u.Id == id);
            if (existing == null) return null;

            existing.FirstName = user.FirstName;
            existing.LastName = user.LastName;
            existing.Email = user.Email;
            existing.Department = user.Department;
            return existing;
        }
    }

    public bool Delete(int id)
    {
        lock (_users)
        {
            var user = _users.Find(u => u.Id == id);
            if (user == null) return false;
            _users.Remove(user);
            return true;
        }
    }
}
