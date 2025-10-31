namespace bibliotheeksysteem;

public interface IReadable // interface for readable items
{
    void Read();
    string Type { get; }
}