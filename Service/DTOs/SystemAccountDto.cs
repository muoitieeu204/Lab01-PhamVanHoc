namespace Lab01.Service.DTOs
{
  public class SystemAccountDto
    {
        public int AccountID { get; set; }
        public string? AccountName { get; set; }
        public string? Email { get; set; }
 public int Role { get; set; }
    }

    public class CreateSystemAccountDto
  {
        public string? AccountName { get; set; }
        public string? Email { get; set; }
     public int Role { get; set; }
  public string? AccountPassword { get; set; }
    }

    public class UpdateSystemAccountDto
    {
        public int AccountID { get; set; }
        public string? AccountName { get; set; }
      public string? Email { get; set; }
        public int Role { get; set; }
        public string? AccountPassword { get; set; }
    }
}
