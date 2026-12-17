using Application.DTOs;

namespace Application.Interfaces;

public interface IUserService
{
    public Task<PaginationResponse<UserResponseWithDetails>> GetAllUsersDetails(
        PaginationRequest request
    );
    public Task<PaginationResponse<UserBasicResponse>> GetAllUsers(PaginationRequest request);
    public Task<UserResWithCompleteDetails> GetByUserId(int id);
    public Task<UserResWithCompleteDetails> GetByUserEmail(string email);
    public Task<UserBasicResponse> CreateUser(UserCreationRequest request);
    public Task<bool> UpdateUser();
    public Task<bool> DeleteUser();
}
