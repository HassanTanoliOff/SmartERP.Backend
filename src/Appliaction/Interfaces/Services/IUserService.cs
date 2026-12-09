namespace Application.Interfaces;

public interface IUserService
{
    public Task GetAllUsersAsync();
    public Task GetByUserIdAsync();
    public Task GetByUserEmailAsync();
    public Task CreateUserAsync();
    public Task UpdateUserAsync();
    public Task DeleteUserAsync();
}
