namespace AddressBook.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = string.Empty; // Обратите внимание на GroupName вместо Name
        public string Description { get; set; } = string.Empty;
        public System.DateTime CreatedAt { get; set; }
        public int ContactCount { get; set; }
    }
}