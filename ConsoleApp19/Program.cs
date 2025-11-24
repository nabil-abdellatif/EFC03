using ConsoleApp19.DatabaseContext;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using (var context = new CompanyDbContext())
        {
            var service = new AirlineService(context);

            Console.WriteLine("=== Airline Database CRUD Operations ===\n");

            Console.WriteLine("a) Inserting EgyptAir...");
            var resultA = await service.InsertEgyptAirAsync();
            Console.WriteLine(resultA + "\n");

            
            Console.WriteLine("b) Adding aircraft Model01...");
            var resultB = await service.AddAircraftAsync();
            Console.WriteLine(resultB + "\n");

           
            Console.WriteLine("c) Recording transaction...");
            var resultC = await service.RecordTransactionAsync();
            Console.WriteLine(resultC + "\n");

           
            Console.WriteLine("d) Getting EgyptAir employees...");
            var employees = await service.GetEgyptAirEmployeesAsync();
            Console.WriteLine($"Found {employees.Count} employees\n");

            Console.WriteLine("e) Getting EgyptAir transactions...");
            var transactions = await service.GetEgyptAirTransactionsAsync();
            foreach (var trans in transactions)
            {
                Console.WriteLine($"ID: {trans.TransactionId}, Desc: {trans.Description}, Amount: {trans.Amount}");
            }
            Console.WriteLine();

            
            Console.WriteLine("f) Employee count per airline:");
            var employeeCounts = await service.GetEmployeeCountPerAirlineAsync();
            foreach (var count in employeeCounts)
            {
                Console.WriteLine($"{count.AirlineName}: {count.EmployeeCount} employees");
            }
            Console.WriteLine();

           
            Console.WriteLine("g) Updating aircraft capacity...");
            var resultG = await service.UpdateAircraftCapacityAsync();
            Console.WriteLine(resultG + "\n");

           
            Console.WriteLine("h) Deleting old transactions...");
            var resultH = await service.DeleteOldTransactionsAsync();
            Console.WriteLine(resultH + "\n");

           
            Console.WriteLine("i) Inserting route Cairo to Dubai...");
            var resultI = await service.InsertRouteAsync();
            Console.WriteLine(resultI + "\n");

            Console.WriteLine("j) Assigning aircraft to route...");
            var resultJ = await service.AssignAircraftToRouteAsync();
            Console.WriteLine(resultJ + "\n");

            Console.WriteLine("=== All operations completed ===");
        }
    }
}