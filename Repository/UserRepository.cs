namespace SistemaDeEventos;
using SistemaDeEventos.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

public class UserRepository : IUserRepository
{
    private readonly UsersContext dbContext;
    public UserRepository(UsersContext dbContext)
    {
        dbContext = context;
    }

    public List<User> GetAllUsers()
    {
        return dbContext.Users.ToList();
    }

public User? GetUserById(Guid id)
    {
        User? findUser = dbContext.Users.Find(id);
        return findUser;
    }

    public void UpdateUser(User user)
    {
        dbContext.Users.Update(user);
        dbContext.SaveChanges();
    }

    public void DeleteUser(User user)
    {
        dbContext.Users.Remove(user);
        dbContext.SaveChanges();
    }
}

internal class UsersContext
{
}