# rabbit1

Simple proof-of-concept RabbitMQ-driven barbershop built with Blazor Server.

## Prerequisites
- .NET 8 SDK
- RabbitMQ running locally with the default `guest/guest` credentials

## Running
1. Restore and run the app:
   ```bash
   dotnet run --project BarberShop/BarberShop.csproj
   ```
2. Open the browser at `https://localhost:5001` (or the URL printed in the console).

## How it works
- Customers are published to RabbitMQ queues (`barbershop.general` for first-available or `barbershop.barber.<name>` for a specific barber).
- A background service consumes the queues, assigns customers to in-memory barber slots, and simulates haircuts.
- The Blazor UI shows barber status, waiting queues, and provides a simple form to submit customers.
- Barbers are configured in code inside `BarberShopState`.
