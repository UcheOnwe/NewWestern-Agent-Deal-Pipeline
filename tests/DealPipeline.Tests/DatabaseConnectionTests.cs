using DealPipeline.Api.Data;
using Npgsql;

namespace DealPipeline.Tests;

public class DatabaseConnectionTests
{
    private static NpgsqlConnectionStringBuilder Parse(string value) => new(DatabaseConnection.Normalize(value));

    [Theory]
    [InlineData("postgresql://app:p%40ss@db.example.test/deals?sslmode=require&channel_binding=require")]
    [InlineData("  'postgres://app:p%40ss@db.example.test:5432/deals?sslmode=require&channel_binding=require'\n")]
    [InlineData("Host=db.example.test;Database=deals;Username=app;Password=p@ss;SSL Mode=Require;Channel Binding=Require")]
    public void Accepts_uri_and_key_value_forms(string configured)
    {
        var c = Parse(configured);

        Assert.Equal(("db.example.test", 5432, "deals", "app", "p@ss"), (c.Host, c.Port, c.Database, c.Username, c.Password));
        Assert.Equal((SslMode.Require, ChannelBinding.Require), (c.SslMode, c.ChannelBinding));
        Assert.Equal(GssEncryptionMode.Disable, c.GssEncryptionMode);
    }

    [Theory]
    [InlineData("psql 'postgresql://app:Secret123@db.example.test/deals?sslmode=require'")]
    [InlineData("postgresql://app:Secret123@db.example.test/deals?sslmode=sometimes")]
    [InlineData("app:Secret123@db.example.test")]
    public void Rejects_bad_values_without_repeating_them(string configured)
    {
        var error = Assert.Throws<InvalidOperationException>(() => DatabaseConnection.Normalize(configured));

        Assert.DoesNotContain("Secret123", error.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void Names_the_missing_variable(string? configured)
    {
        var error = Assert.Throws<InvalidOperationException>(() => DatabaseConnection.Normalize(configured));

        Assert.Contains("ConnectionStrings__Default", error.Message);
    }
}
