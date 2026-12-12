namespace StudyfiedBackend.Models
{
    // Value object: immutable, and two answers with the same text and status are equal.
    public record Answer(string content, bool status);
}
