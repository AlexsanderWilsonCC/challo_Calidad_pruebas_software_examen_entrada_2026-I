using EventTicket.Application.Interfaces;
using EventTicket.Application.Models;
using EventTicket.Application.Services;
using EventTicket.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Xunit;

public class AuthServiceTests
{
    [Fact]
    public async Task Register_Should_Create_User()
    {
        var repo = new FakeUserRepo();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>
        {
            ["Jwt:Key"] = "super_secret_dev_key_change_me_123456789",
            ["Jwt:Issuer"] = "EventTicket.API",
            ["Jwt:Audience"] = "EventTicket.Client"
        }).Build();

        var service = new AuthService(repo, config);
        var result = await service.RegisterAsync(new RegisterRequest("Test", "test@mail.com", "1234"));

        Assert.True(result.Success);
    }

    private class FakeUserRepo : IUserRepository
    {
        private readonly List<User> _users = [];
        public Task AddAsync(User user) { _users.Add(user); return Task.CompletedTask; }
        public Task<User?> GetByEmailAsync(string email) => Task.FromResult(_users.FirstOrDefault(x => x.Email == email));
        public Task<User?> GetByIdAsync(Guid id) => Task.FromResult(_users.FirstOrDefault(x => x.Id == id));
    }
}
