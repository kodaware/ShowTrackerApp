using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ShowTracker.Application.Interfaces;
using ShowTracker.Domain.Entities;
using ShowTracker.Infrastructure.Handlers;

namespace ShowTracker.Infrastructure.Repositories;

public class ShowTrackerAzureRepository : IShowTrackerAzureRepository
{
    private string _tableName = " ST_SHOWS ";
    private readonly IConfiguration _configuration;

    public ShowTrackerAzureRepository(IConfiguration configuration)
    {
        _configuration = configuration;

        // Register custom type handlers for Dapper to handle DateOnly and TimeOnly .NET types
        SqlMapper.AddTypeHandler(new SqlDateOnlyTypeHandler());
        SqlMapper.AddTypeHandler(new SqlTimeOnlyTypeHandler());
    }

    public async Task<List<Show>> GetShowsByDayAsync(DayOfWeek day) 
    {
        using var connection = new SqlConnection(GetConnection());
        var sql = $"SELECT * FROM {_tableName} WHERE IsActive = 1 AND AirDay = @airDay";
        var shows = connection.Query<Show>(sql, new { airDay = (int)day }).ToList();
        return await Task.FromResult(shows);
    }

    public async Task<List<Show>> GetAllShowsAsync() 
    {
        using var connection = new SqlConnection(GetConnection());
        var sql = $"SELECT * FROM {_tableName} ORDER BY IsActive DESC, Name ASC";
        var shows = connection.Query<Show>(sql).ToList();
        return await Task.FromResult(shows) ;
    }

    public async Task<List<Show>> GetAllInactiveShowsAsync()
    {
        using var connection = new SqlConnection(GetConnection());
        var sql = $"SELECT * FROM {_tableName} WHERE IsActive = 0 ORDER BY Name";
        var shows = connection.Query<Show>(sql).ToList();
        return await Task.FromResult(shows);
    }

    public async Task<Show?> GetByIdAsync(Guid id) 
    {
        using var connection = new SqlConnection(GetConnection());
        var sql = $"SELECT * FROM {_tableName} WHERE Id = @id";
        var show = connection.QuerySingleOrDefault<Show>(sql, new { id });
        return await Task.FromResult(show);
    }

    public async Task AddAsync(Show show) 
    {
        using var connection = new SqlConnection(GetConnection());
        var sql = $"INSERT INTO {_tableName} (Id, Name, StreamingService, AirTime, AirDay, SeasonStartDate, PosterImagePath, IsActive) VALUES (@Id, @Name, @StreamingService, @AirTime, @AirDay, @SeasonStartDate, @PosterImagePath, @IsActive)";
        await connection.ExecuteAsync(sql, show);
    }

    public async Task UpdateAsync(Show show) 
    {
        using var connection = new SqlConnection(GetConnection());
        var sql = $"UPDATE {_tableName} SET Name = @Name, StreamingService = @StreamingService, AirTime = @AirTime, AirDay = @AirDay, SeasonStartDate = @SeasonStartDate, PosterImagePath = @PosterImagePath, IsActive = @IsActive WHERE Id = @Id";
        await connection.ExecuteAsync(sql, show);
    }

    public async Task DeleteAsync(Guid id) 
    {
        using var connection = new SqlConnection(GetConnection());
        var sql = $"DELETE FROM {_tableName} WHERE Id = @id";
        await connection.ExecuteAsync(sql, new { id });
    }

    private string GetConnection()
    {
        string? connection = _configuration.GetSection("ConnectionStrings").GetSection("DefaultConnection").Value;
        return connection ?? string.Empty;
    }    
}
