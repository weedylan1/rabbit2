namespace BarberShop.Models;

public record CustomerRequest(string Name, string? PreferredBarber)
{
    public string DisplayName => string.IsNullOrWhiteSpace(PreferredBarber)
        ? $"{Name} (first available)"
        : $"{Name} (waiting for {PreferredBarber})";
}
