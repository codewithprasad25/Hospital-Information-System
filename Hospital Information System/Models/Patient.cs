namespace Hospital_Information_System.Models
{
    public class Patient
    {
        // Primary Key
        public int Id { get; set; }

        // Patient Full Name
        public string FullName { get; set; } = string.Empty;

        // Patient Age
        public int Age { get; set; }

        // Male / Female / Other
        public string Gender { get; set; } = string.Empty;

        // Contact Number
        public string PhoneNumber { get; set; } = string.Empty;

        // Home Address
        public string Address { get; set; } = string.Empty;

        // Record Creation Time
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}