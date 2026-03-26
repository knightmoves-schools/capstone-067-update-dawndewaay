namespace knightmoves;

public class Task
{
    public int Id { get; }

    public Status Status { get; set; }

    public string Description { get; set; }

    public Task(int id, Status status, string description)
    {
        Id = id;
        Status = status;
        Description = description;
    }
}
