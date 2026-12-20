using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PUCITians_WEB.Data;
using PUCITians_WEB.Models;
using PUCITians_WEB.Repositories;

namespace PUCITians_WEB.Tests;

public class RepositoryCrudTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _db;
    private readonly Repository<WikiPost> _repository;
    private readonly string _authorId;

    public RepositoryCrudTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new ApplicationDbContext(options);
        _db.Database.EnsureCreated();

        var author = new ApplicationUser
        {
            Id = "student-1",
            UserName = "student@pucit.edu.pk",
            Email = "student@pucit.edu.pk",
            FullName = "Mudassir Ashraf"
        };
        _db.Users.Add(author);
        _db.SaveChanges();
        _authorId = author.Id;

        _repository = new Repository<WikiPost>(_db);
    }

    [Fact]
    public async Task Add_Then_GetById_Returns_The_Post()
    {
        var post = NewPost("Setup notes");
        await _repository.AddAsync(post);
        await _repository.SaveChangesAsync();

        var loaded = await _repository.GetByIdAsync(post.Id);

        Assert.NotNull(loaded);
        Assert.Equal("Setup notes", loaded.Title);
    }

    [Fact]
    public async Task GetAll_And_Find_Return_Matching_Posts()
    {
        await _repository.AddAsync(NewPost("Alpha"));
        await _repository.AddAsync(NewPost("Beta"));
        await _repository.SaveChangesAsync();

        var all = await _repository.GetAllAsync();
        var found = await _repository.FindAsync(w => w.Title == "Beta");

        Assert.Equal(2, all.Count);
        Assert.Single(found);
        Assert.Equal("Beta", found[0].Title);
    }

    [Fact]
    public async Task Update_Changes_The_Stored_Title()
    {
        var post = NewPost("Old title");
        await _repository.AddAsync(post);
        await _repository.SaveChangesAsync();

        var tracked = await _repository.GetByIdAsync(post.Id);
        Assert.NotNull(tracked);
        tracked.Title = "New title";
        _repository.Update(tracked);
        await _repository.SaveChangesAsync();

        var loaded = await _repository.GetByIdAsync(post.Id);
        Assert.Equal("New title", loaded?.Title);
    }

    [Fact]
    public async Task Remove_Deletes_The_Post()
    {
        var post = NewPost("Remove me");
        await _repository.AddAsync(post);
        await _repository.SaveChangesAsync();

        var tracked = await _repository.GetByIdAsync(post.Id);
        Assert.NotNull(tracked);
        _repository.Remove(tracked);
        await _repository.SaveChangesAsync();

        var loaded = await _repository.GetByIdAsync(post.Id);
        Assert.Null(loaded);
        Assert.Empty(await _repository.GetAllAsync());
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    private WikiPost NewPost(string title) => new()
    {
        Title = title,
        Body = "Body",
        AuthorId = _authorId,
        Status = WikiStatus.Pending,
        CreatedAt = DateTime.UtcNow
    };
}
