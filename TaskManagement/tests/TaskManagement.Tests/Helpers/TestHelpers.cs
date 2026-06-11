using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Mapping;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Tests.Helpers;

public static class TestHelpers
{
    public static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        return config.CreateMapper();
    }

    public static ApplicationDbContext CreateInMemoryContext(string dbName = "")
    {
        if (string.IsNullOrEmpty(dbName))
            dbName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        return new ApplicationDbContext(options);
    }
}
