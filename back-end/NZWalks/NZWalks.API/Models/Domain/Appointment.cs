namespace NZWalks.API.Models.Domain
{
    public class Appointment
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime? Date { get; set; }
        public int? DepartmentId { get; set; }
        public int? DoctorId { get; set; }
        public string Message { get; set; }
        public int? Status { get; set; }
    }
}
