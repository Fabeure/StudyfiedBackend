namespace StudyfiedBackend.Models
{
    // Value object: immutable, and two questions with the same text are equal.
    public record Question(string content);
}
