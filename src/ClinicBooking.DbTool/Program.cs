using ClinicBooking.Infrastructure;
using var connection = Database.FromEnvironment(admin: true).Open();
Console.WriteLine($"Đã kết nối {connection.Database}.");
