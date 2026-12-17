using System.Data;
using Application.DTOs;
using Application.Exceptions;
using Application.Helpers;
using Application.Interfaces;
using Core.Entities;
using FluentValidation;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IValidator<UserCreationRequest> _validateUserCreation;
    private readonly IUserRepository _userRepo;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public UserService(
        IValidator<UserCreationRequest> validateUserCreation,
        IUserRepository userRepo,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork
    )
    {
        _validateUserCreation = validateUserCreation;
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginationResponse<UserBasicResponse>> GetAllUsers(PaginationRequest request)
    {
        RequestNormalizer.Normalize(request);
        var query = _userRepo.Query().Where(x => x.IsActive);
        query = QueryBuilder(query, request);
        var totalCount = await _userRepo.CountAsync(query);
        var select = query.Select(x => new UserBasicResponse
        {
            Name = x.Name,
            Id = x.Id,
            Email = x.Email,
            Role = x.Role,
        });

        var users = await _userRepo.ToListAsync(select);

        return new PaginationResponse<UserBasicResponse>
        {
            Items = users,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize),
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
        };
    }

    public async Task<PaginationResponse<UserResponseWithDetails>> GetAllUsersDetails(
        PaginationRequest request
    )
    {
        RequestNormalizer.Normalize(request);
        var query = _userRepo.Query().Where(x => x.IsActive);
        query = QueryBuilder(query, request);
        var totalCount = await _userRepo.CountAsync(query);
        var select = query.Select(x => new UserResponseWithDetails
        {
            Id = x.Id,
            Name = x.Name,
            Email = x.Email,
            Role = x.Role,
            Phone = x.Phone,
            Address = x.Address,
            CreatedAt = x.CreatedAt,
            UpdatedAt = x.UpdatedAt,
        });
        var users = await _userRepo.ToListAsync(select);

        return new PaginationResponse<UserResponseWithDetails>
        {
            Items = users,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize),
            PageSize = request.PageSize,
            PageNumber = request.PageNumber,
        };
    }

    public Task<UserResWithCompleteDetails> GetByUserId(int id)
    {
        throw new NotImplementedException();
    }

    public Task<UserResWithCompleteDetails> GetByUserEmail(string email)
    {
        throw new NotImplementedException();
    }

    public async Task<UserBasicResponse> CreateUser(UserCreationRequest request)
    {
        //Cleanup the data by removing white spaces and normalizing
        //then validate the request
        RequestNormalizer.Normalize(request);
        await ValidationHelper.ValidateAndThrowAsync(_validateUserCreation, request);

        // look up the user if it already exists if true = throw exception
        var user = await _userRepo.GetByEmailAsync(request.Email);
        if (user != null)
        {
            throw new DuplicateEmailException("User with Email already exists");
        }

        // now we actually create the user
        var newUser = CreateUserObject(request);
        if (newUser is null)
        {
            throw new UserCreationException();
        }
        await _userRepo.AddAsync(newUser);
        await _unitOfWork.SaveChangesAsync();

        var response = new UserBasicResponse()
        {
            Id = newUser.Id,
            Name = newUser.Name,
            Email = newUser.Email,
            Role = newUser.Role,
        };
        return response;
    }

    public Task<bool> UpdateUser()
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteUser()
    {
        throw new NotImplementedException();
    }

    private User? CreateUserObject(UserCreationRequest request)
    {
        string userName = BuildFullName(request);
        var userEmail = request.Email.ToLowerInvariant();
        var userPasswordHash = _passwordHasher.HashPassword(request.Password);
        var role = request.Role;
        var userPhoneNumber = request.Phone;
        var userAddress = request.Address;
        if (role.IsAdmin())
        {
            // do something if role is already existing in db
        }

        if (role.IsOfficer() || role.IsManager())
        {
            // do something if the role is Managerial or officer
        }

        if (role.IsEmployee())
        {
            // do something here if needed
        }
        var newUser = new User
        {
            Name = userName,
            Email = userEmail,
            PasswordHash = userPasswordHash,
            Phone = userPhoneNumber,
            Address = userAddress,
            Role = role,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        return newUser;
    }

    private string BuildFullName(UserCreationRequest request)
    {
        string userName = RequestNormalizer.Capitalize(request.FirstName);
        if (!string.IsNullOrWhiteSpace(request.LastName))
        {
            userName += " " + RequestNormalizer.Capitalize(request.LastName);
        }

        return userName;
    }

    private IQueryable<User> QueryBuilder(IQueryable<User> query, PaginationRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLowerInvariant();
            query = query.Where(x =>
                x.Name.ToLower().Contains(search) || x.Email.ToLower().Contains(search)
            );
        }

        query = request.SortBy?.ToLowerInvariant() switch
        {
            "name" => request.SortDescending
                ? query.OrderByDescending(x => x.Name)
                : query.OrderBy(x => x.Name),
            "email" => request.SortDescending
                ? query.OrderByDescending(x => x.Email)
                : query.OrderBy(x => x.Email),
            "role" => request.SortDescending
                ? query.OrderByDescending(x => x.Role)
                : query.OrderBy(x => x.Role),
            _ => request.SortDescending
                ? query.OrderByDescending(x => x.Id)
                : query.OrderBy(x => x.Id),
        };
        query = query.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize);

        return query;
    }
}
