using System.Collections.Concurrent;
using BarberShop.Models;

namespace BarberShop.Services;

public class BarberShopState
{
    private readonly ConcurrentDictionary<string, Barber> _barbers = new();
    private readonly ConcurrentQueue<CustomerRequest> _generalWaiting = new();
    private readonly ConcurrentDictionary<string, ConcurrentQueue<CustomerRequest>> _barberWaiting = new();

    public BarberShopState()
    {
        var defaultBarbers = new[] { "Alice", "Bob", "Charlie" };
        foreach (var name in defaultBarbers)
        {
            _barbers[name] = new Barber(name);
            _barberWaiting[name] = new ConcurrentQueue<CustomerRequest>();
        }
    }
     
    public IReadOnlyCollection<Barber> Barbers => new List<Barber>(_barbers.Values);

    public IEnumerable<CustomerRequest> GeneralWaiting => _generalWaiting.ToArray();

    public IEnumerable<CustomerRequest> GetWaitingForBarber(string barber)
        => _barberWaiting.TryGetValue(barber, out var queue) ? queue.ToArray() : Array.Empty<CustomerRequest>();

    public void Enqueue(CustomerRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.PreferredBarber) && _barbers.ContainsKey(request.PreferredBarber))
        {
            _barberWaiting[request.PreferredBarber].Enqueue(request);
        }
        else
        {
            _generalWaiting.Enqueue(request);
        }
    }

    public CustomerRequest? TryDequeueForBarber(string barberName)
    {
        if (_barberWaiting.TryGetValue(barberName, out var personalQueue) && personalQueue.TryDequeue(out var personal))
        {
            return personal;
        }

        return _generalWaiting.TryDequeue(out var general) ? general : null;
    }

    public void AssignCustomer(string barberName, string customerName)
    {
        if (_barbers.TryGetValue(barberName, out var barber))
        {
            barber.CurrentCustomer = customerName;
        }
    }

    public void CompleteCustomer(string barberName)
    {
        if (_barbers.TryGetValue(barberName, out var barber))
        {
            barber.CurrentCustomer = null;
            barber.ServedCount++;
        }
    }
}
