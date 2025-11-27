namespace BarberShop.Models;

public record Barber(string Name)
{
    public string? CurrentCustomer { get; set; }
    public int ServedCount { get; set; }
    public bool IsBusy => CurrentCustomer is not null;
}
