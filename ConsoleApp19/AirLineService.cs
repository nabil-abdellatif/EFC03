using ConsoleApp19.DatabaseContext;
using ConsoleApp19.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class AirlineService
{
    private readonly CompanyDbContext _context;

    public AirlineService(CompanyDbContext context)
    {
        _context = context;
    }

    // Operation a: Insert a new airline named "EgyptAir"
    public async Task<string> InsertEgyptAirAsync()
    {
        try
        {
            var airline = new Airline
            {
                Name = "EgyptAir",
                ContactPerson = "Ahmed Ali",
                Address = "Cairo",
                Phones = new List<Phone>
                {
                    new Phone { PhoneNumber = "0123456789" },
                    new Phone { PhoneNumber = "0113654789" }
                }
            };

            _context.Airlines.Add(airline);
            await _context.SaveChangesAsync();
            return $"EgyptAir inserted successfully with ID: {airline.AirlineId}";
        }
        catch (Exception ex)
        {
            return $"Error inserting EgyptAir: {ex.Message}";
        }
    }

    // Operation b: Add a new aircraft
    public async Task<string> AddAircraftAsync()
    {
        try
        {
            var airline = await _context.Airlines
                .FirstOrDefaultAsync(a => a.Name == "EgyptAir");

            if (airline == null)
                return "EgyptAir not found. Please insert EgyptAir first.";

            var aircraft = new Aircraft
            {
                Model = "Model01",
                Capacity = 180,
                AirlineId = airline.AirlineId
            };

            _context.Aircrafts.Add(aircraft);
            await _context.SaveChangesAsync();
            return $"Aircraft Model01 added successfully with ID: {aircraft.AircraftId}";
        }
        catch (Exception ex)
        {
            return $"Error adding aircraft: {ex.Message}";
        }
    }

    // Operation c: Record a new transaction
    public async Task<string> RecordTransactionAsync()
    {
        try
        {
            var airline = await _context.Airlines
                .FirstOrDefaultAsync(a => a.Name == "EgyptAir");

            if (airline == null)
                return "EgyptAir not found.";

            var transaction = new Transaction
            {
                Amount = 50000,
                Description = "Tickets",
                AirlineId = airline.AirlineId,
                TransactionDate = DateTime.Now
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            return $"Transaction recorded successfully with ID: {transaction.TransactionId}";
        }
        catch (Exception ex)
        {
            return $"Error recording transaction: {ex.Message}";
        }
    }

    // Operation d: Select all employees who work in "EgyptAir"
    public async Task<List<Employee>> GetEgyptAirEmployeesAsync()
    {
        return await _context.Employees
            .Include(e => e.Airline)
            .Where(e => e.Airline.Name == "EgyptAir")
            .ToListAsync();
    }

    // Operation e: Show all transactions for "EgyptAir"
    public async Task<List<TransactionDto>> GetEgyptAirTransactionsAsync()
    {
        return await _context.Transactions
            .Include(t => t.Airline)
            .Where(t => t.Airline.Name == "EgyptAir")
            .Select(t => new TransactionDto
            {
                TransactionId = t.TransactionId,
                Description = t.Description,
                Amount = t.Amount
            })
            .ToListAsync();
    }

    // Operation f: Get total number of employees working in each airline
    public async Task<List<AirlineEmployeeCountDto>> GetEmployeeCountPerAirlineAsync()
    {
        return await _context.Airlines
            .Select(a => new AirlineEmployeeCountDto
            {
                AirlineName = a.Name,
                EmployeeCount = a.Employees.Count
            })
            .ToListAsync();
    }

    // Operation g: Change the capacity of the "Model01" aircraft to 200
    public async Task<string> UpdateAircraftCapacityAsync()
    {
        try
        {
            var aircraft = await _context.Aircrafts
                .FirstOrDefaultAsync(a => a.Model == "Model01");

            if (aircraft == null)
                return "Aircraft Model01 not found.";

            aircraft.Capacity = 200;
            await _context.SaveChangesAsync();
            return "Aircraft capacity updated successfully to 200";
        }
        catch (Exception ex)
        {
            return $"Error updating aircraft capacity: {ex.Message}";
        }
    }

    // Operation h: Delete all transactions older than 2020
    public async Task<string> DeleteOldTransactionsAsync()
    {
        try
        {
            var cutoffDate = new DateTime(2020, 1, 1);
            var oldTransactions = await _context.Transactions
                .Where(t => t.TransactionDate < cutoffDate)
                .ToListAsync();

            _context.Transactions.RemoveRange(oldTransactions);
            var deletedCount = await _context.SaveChangesAsync();
            return $"{deletedCount} transactions older than 2020 deleted successfully";
        }
        catch (Exception ex)
        {
            return $"Error deleting old transactions: {ex.Message}";
        }
    }

    // Operation i: Insert a new route
    public async Task<string> InsertRouteAsync()
    {
        try
        {
            var route = new Route
            {
                FromCity = "Cairo",
                ToCity = "Dubai",
                Classification = "International",
                Distance = 2400
            };

            _context.Routes.Add(route);
            await _context.SaveChangesAsync();
            return $"Route from Cairo to Dubai inserted successfully with ID: {route.RouteId}";
        }
        catch (Exception ex)
        {
            return $"Error inserting route: {ex.Message}";
        }
    }

    // Operation j: Assign aircraft to route
    public async Task<string> AssignAircraftToRouteAsync()
    {
        try
        {
            var aircraft = await _context.Aircrafts
                .FirstOrDefaultAsync(a => a.Model == "Model01");
            var route = await _context.Routes
                .FirstOrDefaultAsync(r => r.FromCity == "Cairo" && r.ToCity == "Dubai");

            if (aircraft == null)
                return "Aircraft Model01 not found.";
            if (route == null)
                return "Route from Cairo to Dubai not found.";

            var flight = new Flight
            {
                AircraftId = aircraft.AircraftId,
                RouteId = route.RouteId,
                Duration = 4, // hours
                Price = 3000, // LE
                DepartureTime = DateTime.Now,
                ArrivalTime = DateTime.Now.AddHours(4)
            };

            _context.Flights.Add(flight);
            await _context.SaveChangesAsync();
            return $"Aircraft assigned to route successfully with Flight ID: {flight.FlightId}";
        }
        catch (Exception ex)
        {
            return $"Error assigning aircraft to route: {ex.Message}";
        }
    }
}

// DTO Classes for specific operations
public class TransactionDto
{
    public int TransactionId { get; set; }
    public string Description { get; set; }
    public decimal Amount { get; set; }
}

public class AirlineEmployeeCountDto
{
    public string AirlineName { get; set; }
    public int EmployeeCount { get; set; }
}