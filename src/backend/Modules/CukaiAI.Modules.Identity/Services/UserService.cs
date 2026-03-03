using CukaiAI.Modules.Identity.DTOs;
using CukaiAI.SharedKernel.Enums;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.SharedKernel.Results;

namespace CukaiAI.Modules.Identity.Services;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> GetCurrentUserAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct);

        if (user is null)
            return DomainErrors.User.NotFound();

        return new UserDto(
            Id: user.Id,
            Email: user.Email,
            FullName: user.FullName,
            Language: user.PreferredLanguage.ToString());
    }

    public async Task<Result<UserDto>> UpdateLanguageAsync(Guid userId, Language language, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct);

        if (user is null)
            return DomainErrors.User.NotFound();

        user.PreferredLanguage = language;
        await _userRepository.UpdateAsync(user, ct);

        return new UserDto(
            Id: user.Id,
            Email: user.Email,
            FullName: user.FullName,
            Language: user.PreferredLanguage.ToString());
    }

    public async Task<Result<UserDto>> UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct);

        if (user is null)
            return DomainErrors.User.NotFound();

        if (request.FullName is not null)
            user.FullName = request.FullName.Trim();

        await _userRepository.UpdateAsync(user, ct);

        return new UserDto(
            Id: user.Id,
            Email: user.Email,
            FullName: user.FullName,
            Language: user.PreferredLanguage.ToString());
    }
}
