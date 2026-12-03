using Microsoft.Extensions.Configuration;
using Moq;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Repositories;
using SchoolPortal.Api.Services;

namespace SchoolPortal.Tests;

public class AuthServiceTests
{
    private static IConfiguration Cfg() => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "Test-Signing-Key-That-Is-At-Least-32-Chars!",
            ["Jwt:Issuer"] = "test",
            ["Jwt:Audience"] = "test",
            ["Jwt:ExpiryMinutes"] = "60"
        })
        .Build();

    private static RegisterRequest Reg() => new()
    {
        FullName = "Anitha",
        DateOfBirth = new DateTime(1988, 5, 10),
        Designation = "Teacher",
        Email = "Anitha@School.com",
        Password = "teach123"
    };

    private static User Stored() => new()
    {
        UserId = 1,
        FullName = "Anitha",
        Designation = "Teacher",
        Email = "anitha@school.com",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("teach123"),
        Status = "Approved"
    };

    [Fact]
    public void Register_StoresBcryptHash_NeverThePlainPassword()
    {
        var repo = new Mock<IUserRepository>();
        User? saved = null;
        repo.Setup(x => x.Add(It.IsAny<User>())).Callback<User>(u => saved = u).Returns(1);
        var s = new AuthService(repo.Object, Cfg());

        s.Register(Reg());

        Assert.NotNull(saved);
        Assert.NotEqual("teach123", saved!.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("teach123", saved.PasswordHash));
        Assert.Equal("anitha@school.com", saved.Email);
    }

    [Fact]
    public void Register_DuplicateEmail_Throws_AndDoesNotInsert()
    {
        var repo = new Mock<IUserRepository>();
        repo.Setup(x => x.GetByEmail("anitha@school.com")).Returns(Stored());
        var s = new AuthService(repo.Object, Cfg());

        Assert.Throws<InvalidOperationException>(() => s.Register(Reg()));
        repo.Verify(x => x.Add(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void Login_WrongPassword_ReturnsNull()
    {
        var repo = new Mock<IUserRepository>();
        repo.Setup(x => x.GetByEmail("anitha@school.com")).Returns(Stored());
        var s = new AuthService(repo.Object, Cfg());

        Assert.Null(s.Login(new LoginRequest { Email = "anitha@school.com", Password = "wrong" }));
    }

    [Fact]
    public void Login_CorrectPassword_ReturnsTokenAndRole()
    {
        var repo = new Mock<IUserRepository>();
        repo.Setup(x => x.GetByEmail("anitha@school.com")).Returns(Stored());
        var s = new AuthService(repo.Object, Cfg());

        var res = s.Login(new LoginRequest { Email = "anitha@school.com", Password = "teach123" });

        Assert.NotNull(res);
        Assert.Equal("Teacher", res!.Designation);
        Assert.Equal(3, res.Token.Split('.').Length);
    }

    [Fact]
    public void Register_Teacher_IsPending()
    {
        var repo = new Mock<IUserRepository>();
        User? saved = null;
        repo.Setup(x => x.Add(It.IsAny<User>())).Callback<User>(u => saved = u).Returns(1);

        new AuthService(repo.Object, Cfg()).Register(Reg());

        Assert.Equal("Pending", saved!.Status);
    }

    [Fact]
    public void Register_Student_IsApprovedImmediately()
    {
        var repo = new Mock<IUserRepository>();
        User? saved = null;
        repo.Setup(x => x.Add(It.IsAny<User>())).Callback<User>(u => saved = u).Returns(1);
        var req = Reg();
        req.Designation = "Student";

        new AuthService(repo.Object, Cfg()).Register(req);

        Assert.Equal("Approved", saved!.Status);
    }

    [Fact]
    public void Login_PendingTeacher_IsBlockedWithApprovalMessage()
    {
        var repo = new Mock<IUserRepository>();
        var u = Stored();
        u.Status = "Pending";
        repo.Setup(x => x.GetByEmail("anitha@school.com")).Returns(u);
        var s = new AuthService(repo.Object, Cfg());

        var ex = Assert.Throws<UnauthorizedAccessException>(() => s.Login(new LoginRequest { Email = "anitha@school.com", Password = "teach123" }));
        Assert.Contains("awaiting admin approval", ex.Message);
    }

    [Fact]
    public void EnsureAdmin_NoAdminYet_CreatesApprovedAdmin()
    {
        var repo = new Mock<IUserRepository>();
        repo.Setup(x => x.AdminExists()).Returns(false);
        User? saved = null;
        repo.Setup(x => x.Add(It.IsAny<User>())).Callback<User>(u => saved = u).Returns(1);

        var created = new AuthService(repo.Object, Cfg()).EnsureAdmin("Admin@School.com", "Str0ng-Admin-Pass");

        Assert.True(created);
        Assert.Equal("Admin", saved!.Designation);
        Assert.Equal("Approved", saved.Status);
        Assert.Equal("admin@school.com", saved.Email);
    }

    [Fact]
    public void EnsureAdmin_AdminAlreadyExists_DoesNothing()
    {
        var repo = new Mock<IUserRepository>();
        repo.Setup(x => x.AdminExists()).Returns(true);

        Assert.False(new AuthService(repo.Object, Cfg()).EnsureAdmin("a@b.com", "whatever-password"));
        repo.Verify(x => x.Add(It.IsAny<User>()), Times.Never);
    }


}

