namespace TaskApiJwt.DTOs
{
    public class TaskCreateDto
    {
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Status { get; set; } = "Pending";
    }
}