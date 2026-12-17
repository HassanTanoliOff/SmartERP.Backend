namespace Application.Interfaces;

public interface IUnitOfWork
{
    Task<bool> CanConnectAsync();
    Task<int> SaveChangesAsync();
}
