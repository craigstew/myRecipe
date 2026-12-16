using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using NUnit.Framework;
using Microsoft.AspNetCore.Identity;

public class PasswordHasherTests
{
    private readonly PasswordHelper _passwordHelper = new(new PasswordHasher<User>());
    private readonly User _user = new();

    [Test]
    public void VerifyCorrectPassword_MatchesHashedPassword_ReturningTrue()
    {
        string hash = _passwordHelper.HashPassword(_user, "verysecretpassword123");
        bool isValid = _passwordHelper.VerifyPassword(_user, hash, "verysecretpassword123");

        Assert.That(isValid, Is.True);
    }
    [Test]
    public void VerifyIncorrectPassword_DoesntMatchHashedPassword_ReturningFalse()
    {
        string hash = _passwordHelper.HashPassword(_user, "verysecretpassword123");
        bool isValid = _passwordHelper.VerifyPassword(_user, hash, "veryincorrectsecretpassword123");

        Assert.That(isValid, Is.False);
    }
    [Test]
    public void TwoSamePasswords_ShouldntMatchWhenHashed()
    {
        string firstHash = _passwordHelper.HashPassword(_user, "verysecretpassword123");
        string secondHash = _passwordHelper.HashPassword(_user, "verysecretpassword123");

        Assert.That(firstHash, Is.Not.EqualTo(secondHash));
    }
}

