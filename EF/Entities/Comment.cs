public class Comment : BaseEntity
{
    public string CommentText { get; set; }

    public Product Product { get; set; }
    public int ProductId { get; set; }

    public User User { get; set; }
    public int UserId { get; set; }

    public CommentStatus Status { get; set; }
}
