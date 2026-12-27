namespace Unova.Contracts.Responses;

public record ExportFile(byte[] Content, string ContentType, string Name);
