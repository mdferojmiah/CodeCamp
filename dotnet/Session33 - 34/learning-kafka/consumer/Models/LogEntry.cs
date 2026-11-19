namespace consumer.Models;

public record LogEntry(
    DateTime TimeStamp,
    string Level,
    string Service,
    string Message,
    int Partition,
    long Offset
);