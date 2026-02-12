using SistemaDeEventos.Models;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public List<UserRespondeDTO> GetAllUsers()
    {
        var users = _userRepository.GetAllUsers();
        return users.Select(u => new UserRespondeDTO
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email
        }).ToList();
    }
}