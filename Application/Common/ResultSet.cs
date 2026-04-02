namespace ApplicationLayer.Common;

public record ResultSet<T>(List<T> Items, int Total);