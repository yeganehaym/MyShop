using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class User:BaseEntity
{

    [StringLength(50)]
    public string FirstName { get; set; }

    [StringLength(50)]
    public string LastName { get; set; }

    [StringLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string Username { get; set; }

    [StringLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string? Email { get; set; }

    [MaxLength(11)]
    [Column(TypeName = "varchar(11)")]
    public string Mobile { get; set; }

    public string NationalCode{ get; set; }

    [MaxLength(200)]
    public string PasswordHash { get; set; }
    public DateOnly? BirsthDate { get; set; }


}