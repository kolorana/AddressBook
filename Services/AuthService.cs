using AddressBook.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Windows;

namespace AddressBook.Services
{
    public class AuthService
    {
        private readonly string _connectionString;

        public AuthService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
                ?? "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=postgres";
        }

        public User? Authenticate(string username, string password)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT id, username, password, role, is_active, created_at 
                        FROM users 
                        WHERE username = @Username 
                        AND password = @Password
                        AND is_active = TRUE";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("Username", username);
                        command.Parameters.AddWithValue("Password", password);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                                    Username = reader.GetString(reader.GetOrdinal("username")),
                                    Password = reader.GetString(reader.GetOrdinal("password")),
                                    Role = reader.GetString(reader.GetOrdinal("role")),
                                    IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                                    CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ?
                                        null : reader.GetDateTime(reader.GetOrdinal("created_at"))
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка аутентификации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return null;
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();

            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"SELECT id, username, password, role, is_active, created_at 
                                    FROM users ORDER BY username";

                    using (var command = new NpgsqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                Username = reader.GetString(reader.GetOrdinal("username")),
                                Password = reader.GetString(reader.GetOrdinal("password")),
                                Role = reader.GetString(reader.GetOrdinal("role")),
                                IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                                CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ?
                                    null : reader.GetDateTime(reader.GetOrdinal("created_at"))
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return users;
        }

        public bool RegisterUser(string username, string password, string role = "user")
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    // Проверяем, существует ли пользователь
                    string checkQuery = @"SELECT COUNT(*) FROM users WHERE username = @Username";
                    using (var checkCommand = new NpgsqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("Username", username);
                        long existingCount = (long)checkCommand.ExecuteScalar();

                        if (existingCount > 0)
                        {
                            MessageBox.Show("Пользователь с таким именем уже существует",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return false;
                        }
                    }

                    // Добавляем нового пользователя
                    string insertQuery = @"
                        INSERT INTO users (username, password, role) 
                        VALUES (@Username, @Password, @Role)";

                    using (var insertCommand = new NpgsqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("Username", username);
                        insertCommand.Parameters.AddWithValue("Password", password);
                        insertCommand.Parameters.AddWithValue("Role", role);

                        return insertCommand.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public bool UpdateUser(User user)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    // Проверяем, нужно ли обновлять пароль
                    string query;
                    if (string.IsNullOrEmpty(user.Password))
                    {
                        query = @"
                            UPDATE users 
                            SET username = @Username, 
                                role = @Role, 
                                is_active = @IsActive
                            WHERE id = @Id";
                    }
                    else
                    {
                        query = @"
                            UPDATE users 
                            SET username = @Username, 
                                password = @Password,
                                role = @Role, 
                                is_active = @IsActive
                            WHERE id = @Id";
                    }

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("Id", user.Id);
                        command.Parameters.AddWithValue("Username", user.Username);
                        command.Parameters.AddWithValue("Role", user.Role);
                        command.Parameters.AddWithValue("IsActive", user.IsActive);

                        if (!string.IsNullOrEmpty(user.Password))
                        {
                            command.Parameters.AddWithValue("Password", user.Password);
                        }

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public bool DeleteUser(int userId)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    string deleteQuery = @"DELETE FROM users WHERE id = @Id";

                    using (var deleteCommand = new NpgsqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("Id", userId);
                        return deleteCommand.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public User? GetUserById(int id)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT id, username, password, role, is_active, created_at 
                        FROM users 
                        WHERE id = @Id";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("Id", id);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                                    Username = reader.GetString(reader.GetOrdinal("username")),
                                    Password = reader.GetString(reader.GetOrdinal("password")),
                                    Role = reader.GetString(reader.GetOrdinal("role")),
                                    IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
                                    CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at")) ?
                                        null : reader.GetDateTime(reader.GetOrdinal("created_at"))
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return null;
        }
    }
}