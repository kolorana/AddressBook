namespace AddressBook.Models
{
    public class Contact
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public bool IsFavorite { get; set; }
        public System.DateTime CreatedAt { get; set; }
        public System.DateTime? UpdatedAt { get; set; }
        public List<string> Groups { get; set; } = new List<string>();

        // Для отображения в DataGrid - извлекаем имя и фамилию
        public string FullName
        {
            get
            {
                // Если имя содержит пробел, разбиваем на имя и фамилию
                var parts = Name.Split(' ', 2);
                return parts.Length >= 2
                    ? $"{parts[1]} {parts[0]}" // Переставляем фамилию вперед
                    : Name;
            }
        }

        // Свойство для отображения групп как текста
        public string GroupsText
        {
            get
            {
                return Groups != null && Groups.Count > 0
                    ? string.Join(", ", Groups)
                    : "Нет групп";
            }
        }
    }
}