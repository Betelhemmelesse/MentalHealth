using System.Data;
using MentalHealth.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace MentalHealth.Infrastructure.Persistence;

public sealed class SqlConnectionFactory(IConfiguration configuration) : ISqlConnectionFactory
{
    private readonly string _connectionString =
        configuration["ConnectionStrings:DefaultConnection"]
        ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

    public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}
