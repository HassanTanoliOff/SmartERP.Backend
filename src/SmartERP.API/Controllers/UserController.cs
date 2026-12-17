using Application.Constants;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SmartERP.API.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
[Route("api/v1/user")]
public class UserController : BaseController
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Create a new User Only Admin/ Super Admin can create new Users.
    /// </summary>
    /// <param name="request">First Name,last name (optional), email, phone, address</param>d
    /// <returns>A successful user creation confirmation message.</returns>
    [HttpPost("create")]
    [ProducesResponseType(typeof(Response<UserBasicResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<Response<UserBasicResponse>>> CreateUser(
        UserCreationRequest request
    )
    {
        var result = await _userService.CreateUser(request);
        var response = Response<UserBasicResponse>.Created(result, Messages.Users.Created);
        return StatusCode(response.StatusCode, response);
    }

    /// <summary>
    /// Fetch All users in chunks of 100 at a time with filters.
    /// </summary>
    /// <param name="request">Filters name|email ,order by name/ email/ role/ id </param>
    /// <returns>Paginated list of users</returns>
    [HttpGet("getAll")]
    public async Task<ActionResult<Response<PaginationResponse<UserBasicResponse>>>> GetAllUsers(
        [FromQuery] PaginationRequest request
    )
    {
        var result = await _userService.GetAllUsers(request);
        var message = result.TotalCount == 0 ? Messages.Users.ListEmpty : Messages.Users.FetchedAll;

        var response = Response<PaginationResponse<UserBasicResponse>>.Success(result, message);
        return StatusCode(response.StatusCode, response);
    }

    /// <summary>
    /// Fetch all users in chunks of 100 with details with using filters.
    /// </summary>
    /// <param name="request">Filters name|email ,order by name/ email/ role/ id</param>
    /// <returns>Paginated list of user with details</returns>
    [HttpGet("getAllWithDetails")]
    public async Task<
        ActionResult<Response<PaginationResponse<UserResponseWithDetails>>>
    > GetAllUsersDetails([FromQuery] PaginationRequest request)
    {
        var result = await _userService.GetAllUsersDetails(request);
        var message = result.TotalCount == 0 ? Messages.Users.ListEmpty : Messages.Users.FetchedAll;

        var response = Response<PaginationResponse<UserResponseWithDetails>>.Success(
            result,
            message
        );

        return StatusCode(response.StatusCode, response);
    }
}
