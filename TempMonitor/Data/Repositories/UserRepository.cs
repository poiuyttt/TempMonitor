using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using TempMonitor.Data.Repositories.Interfaces;
using TempMonitor.Models;

namespace TempMonitor.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SqliteConnectionFactory _connectionFactory;

        public UserRepository(SqliteConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<UserInfo?> ValidateAsync(string username, string password)
        {
            using var connection = _connectionFactory.CreateConnection();

            var user = await connection.QuerySingleOrDefaultAsync<UserInfo>(
                @"SELECT Id, Username, PasswordHash, Salt, Role
                FROM UserInfo
                WHERE Username = @Username",
                new { Username = username }
            );

            if (user == null)
                return null;

            if (!PasswordHasher.Verify(password, user.PasswordHash, user.Salt))
                return null;

            return user;
        }

        public async Task<List<UserInfo>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            var result = await connection.QueryAsync<UserInfo>(
                @"SELECT Id, Username, Role
                FROM UserInfo
                ORDER BY Id"
            );
            return result.AsList();
        }

        public async Task AddAsync(UserInfo user)
        {
            var plainPassword = Encoding.UTF8.GetString(user.PasswordHash);
            var (hash, salt) = PasswordHasher.Hash(plainPassword);
            user.PasswordHash = hash;
            user.Salt = salt;

            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(
                @"INSERT INTO UserInfo (Username, PasswordHash, Salt, Role)
                VALUES (@Username, @PasswordHash, @Salt, @Role)",
                user
            );
        }

        private static class PasswordHasher
        {
            private const int SaltSize = 16;
            private const int HashSize = 32;
            private const int Iterations = 10000;

            public static (byte[] Hash, byte[] Salt) Hash(string password)
            {
                var salt = RandomNumberGenerator.GetBytes(SaltSize);
                var hash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    HashSize
                );
                return (hash, salt);
            }

            public static bool Verify(string password, byte[] storedHash, byte[] storedSalt)
            {
                var computedHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    storedSalt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    HashSize
                );

                return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
            }
        }
    }
}
