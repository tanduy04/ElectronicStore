using ElectronicStore.Application.Abstractions.Authentication;
using BCryptNet = BCrypt.Net.BCrypt;

namespace ElectronicStore.Infrastructure.Authentication;

internal sealed class BCryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCryptNet.HashPassword(password);

    public bool Verify(string password, string passwordHash) => BCryptNet.Verify(password, passwordHash);
}
