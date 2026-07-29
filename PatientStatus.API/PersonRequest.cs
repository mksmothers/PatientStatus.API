namespace PatientStatus.API
{
    public class PatientRequest
    {
        public int Id { get; set; }
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public int StatusId { get; set; }
    }
}
