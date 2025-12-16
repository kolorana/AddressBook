using AddressBook.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace AddressBook.Data
{
    public class ContactService
    {
        private readonly string _connectionString;

        public ContactService()
        {
            try
            {
                _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
                    ?? "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=postgres";
            }
            catch
            {
                _connectionString = "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=postgres";
            }
        }

        public List<Contact> GetAllContacts()
        {
            var contacts = new List<Contact>();

            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    // Получаем все контакты
                    string query = @"
                        SELECT id, name, phone, notes, is_favorite, created_at, updated_at 
                        FROM contacts 
                        ORDER BY name";

                    using (var command = new NpgsqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            contacts.Add(MapContact(reader));
                        }
                    }

                    // Загружаем группы для каждого контакта
                    LoadContactGroups(contacts, connection);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения контактов: {ex.Message}");
            }

            return contacts;
        }

        public Contact? GetContactById(int id)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT id, name, phone, notes, is_favorite, created_at, updated_at 
                        FROM contacts 
                        WHERE id = @Id";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("Id", id);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var contact = MapContact(reader);

                                // Загружаем группы для контакта
                                LoadContactGroups(new List<Contact> { contact }, connection);

                                return contact;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения контакта: {ex.Message}");
            }

            return null;
        }

        public void AddContact(Contact contact)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO contacts (name, phone, notes, is_favorite, created_at) 
                        VALUES (@Name, @Phone, @Notes, @IsFavorite, @CreatedAt) 
                        RETURNING id";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        AddContactParameters(command, contact);
                        command.Parameters.AddWithValue("CreatedAt", DateTime.Now);

                        var newId = command.ExecuteScalar();
                        if (newId != null)
                        {
                            contact.Id = Convert.ToInt32(newId);
                        }
                    }

                    // Добавляем контакт в группы
                    UpdateContactGroups(contact, connection);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка добавления контакта: {ex.Message}");
            }
        }

        public void UpdateContact(Contact contact)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"
                        UPDATE contacts 
                        SET name = @Name, 
                            phone = @Phone, 
                            notes = @Notes, 
                            is_favorite = @IsFavorite,
                            updated_at = @UpdatedAt
                        WHERE id = @Id";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("Id", contact.Id);
                        AddContactParameters(command, contact);
                        command.Parameters.AddWithValue("UpdatedAt", DateTime.Now);

                        command.ExecuteNonQuery();
                    }

                    // Обновляем группы контакта
                    UpdateContactGroups(contact, connection);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка обновления контакта: {ex.Message}");
            }
        }

        public void DeleteContact(int id)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    // Связи удалятся автоматически из-за ON DELETE CASCADE
                    string query = @"DELETE FROM contacts WHERE id = @Id";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("Id", id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка удаления контакта: {ex.Message}");
            }
        }

        // Получение всех групп
        public List<Group> GetAllGroups()
        {
            var groups = new List<Group>();

            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT g.id, g.group_name, g.description, g.created_at,
                               COUNT(cgm.contact_id) as contact_count
                        FROM contact_groups g
                        LEFT JOIN contact_group_membership cgm ON g.id = cgm.group_id
                        GROUP BY g.id, g.group_name, g.description, g.created_at
                        ORDER BY g.group_name";

                    using (var command = new NpgsqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            groups.Add(new Group
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                GroupName = reader.GetString(reader.GetOrdinal("group_name")),
                                Description = reader.IsDBNull(reader.GetOrdinal("description"))
                                    ? string.Empty
                                    : reader.GetString(reader.GetOrdinal("description")),
                                CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
                                ContactCount = reader.GetInt32(reader.GetOrdinal("contact_count"))
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения групп: {ex.Message}");
            }

            return groups;
        }

        // Добавление новой группы
        public void AddGroup(Group group)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO contact_groups (group_name, description, created_at) 
                        VALUES (@GroupName, @Description, @CreatedAt)";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("GroupName", group.GroupName);
                        command.Parameters.AddWithValue("Description",
                            string.IsNullOrEmpty(group.Description) ? (object)DBNull.Value : group.Description);
                        command.Parameters.AddWithValue("CreatedAt", DateTime.Now);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка добавления группы: {ex.Message}");
            }
        }

        // Получение групп для контакта
        private void LoadContactGroups(List<Contact> contacts, NpgsqlConnection connection)
        {
            if (contacts.Count == 0) return;

            var contactIds = string.Join(",", contacts.Select(c => c.Id));

            string query = $@"
                SELECT cgm.contact_id, cg.group_name 
                FROM contact_group_membership cgm
                JOIN contact_groups cg ON cgm.group_id = cg.id
                WHERE cgm.contact_id IN ({contactIds})";

            using (var command = new NpgsqlCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                var groupMap = new Dictionary<int, List<string>>();

                while (reader.Read())
                {
                    var contactId = reader.GetInt32(reader.GetOrdinal("contact_id"));
                    var groupName = reader.GetString(reader.GetOrdinal("group_name"));

                    if (!groupMap.ContainsKey(contactId))
                        groupMap[contactId] = new List<string>();

                    groupMap[contactId].Add(groupName);
                }

                // Присваиваем группы контактам
                foreach (var contact in contacts)
                {
                    if (groupMap.ContainsKey(contact.Id))
                    {
                        contact.Groups = groupMap[contact.Id];
                    }
                }
            }
        }

        // Обновление групп контакта
        private void UpdateContactGroups(Contact contact, NpgsqlConnection connection)
        {
            // Удаляем старые связи
            string deleteQuery = @"DELETE FROM contact_group_membership WHERE contact_id = @ContactId";
            using (var deleteCommand = new NpgsqlCommand(deleteQuery, connection))
            {
                deleteCommand.Parameters.AddWithValue("ContactId", contact.Id);
                deleteCommand.ExecuteNonQuery();
            }

            // Добавляем новые связи
            if (contact.Groups != null && contact.Groups.Count > 0)
            {
                // Получаем ID групп по именам
                var groupNames = string.Join(",", contact.Groups.Select(g => $"'{g.Replace("'", "''")}'"));
                var groupQuery = $"SELECT id, group_name FROM contact_groups WHERE group_name IN ({groupNames})";

                var groupIds = new Dictionary<string, int>();
                using (var groupCommand = new NpgsqlCommand(groupQuery, connection))
                using (var reader = groupCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        groupIds[reader.GetString(reader.GetOrdinal("group_name"))] =
                            reader.GetInt32(reader.GetOrdinal("id"));
                    }
                }

                // Добавляем связи
                foreach (var groupName in contact.Groups)
                {
                    if (groupIds.ContainsKey(groupName))
                    {
                        string insertQuery = @"
                            INSERT INTO contact_group_membership (contact_id, group_id, created_at) 
                            VALUES (@ContactId, @GroupId, @CreatedAt)";

                        using (var insertCommand = new NpgsqlCommand(insertQuery, connection))
                        {
                            insertCommand.Parameters.AddWithValue("ContactId", contact.Id);
                            insertCommand.Parameters.AddWithValue("GroupId", groupIds[groupName]);
                            insertCommand.Parameters.AddWithValue("CreatedAt", DateTime.Now);
                            insertCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private Contact MapContact(NpgsqlDataReader reader)
        {
            return new Contact
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                Phone = reader.GetString(reader.GetOrdinal("phone")),
                Notes = reader.IsDBNull(reader.GetOrdinal("notes"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("notes")),
                IsFavorite = reader.GetBoolean(reader.GetOrdinal("is_favorite")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at"))
                    ? (DateTime?)null
                    : reader.GetDateTime(reader.GetOrdinal("updated_at"))
            };
        }

        private void AddContactParameters(NpgsqlCommand command, Contact contact)
        {
            command.Parameters.AddWithValue("Name", contact.Name);
            command.Parameters.AddWithValue("Phone", contact.Phone);
            command.Parameters.AddWithValue("Notes",
                string.IsNullOrEmpty(contact.Notes) ? (object)DBNull.Value : contact.Notes);
            command.Parameters.AddWithValue("IsFavorite", contact.IsFavorite);
        }

        // Метод для тестирования подключения
        public bool TestConnection()
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}