using System.ComponentModel.DataAnnotations;

public class Patient
{
    public int Id { get; set; }

    [Required]
    public string FullName { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    public string Gender { get; set; }

    public string ContactNumber { get; set; }

    public string Address { get; set; }
}
