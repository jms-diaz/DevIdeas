using DevIdeas.DTOs;

namespace DevIdeas.Services.Abstractions;

public interface IUserService
{
    Task<UserDto?> GetByIdAsync(int id);
    Task<PaginatedResult<UserDto>> GetAllAsync(int pageNumber, int pageSize);
    Task<UserDto> CreateAsync(CreateUserDto createUserDto);
    Task<UserDto?> UpdateAsync(int id, UpdateUserDto updateUserDto);
    Task<bool> DeleteAsync(int id);
    Task<LoginResponseDto?> LoginAsync(LoginDto loginDto);
}