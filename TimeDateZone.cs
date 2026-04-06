using System;
using System.Collections.Generic;

namespace TimeTrackingSystem
{
    // Abstract Class
    abstract class HoursBase
    {
        public abstract double ComputeHours(DateTime start, DateTime end);
        public abstract string GenerateNote(double hours);
    }

    // Derived Class
    class HoursService : HoursBase
    {
        public override double ComputeHours(DateTime start, DateTime end)
        {
            return (end - start).TotalHours;
        }

        public override string GenerateNote(double hours)
        {
            if (hours == 9)
                return "";

            if (hours < 9)
                return $"Early Out. Hours left: {9 - hours:F1} hours";

            return $"Overtime. Hours extended: {hours - 9:F1} hours";
        }
    }

    // Time Zone Handler (NEW)
    class TimeZoneService
    {
        public static DateTime GetLocalTime(string location)
        {
            TimeZoneInfo tz;

            switch (location.ToLower())
            {
                case "philippines":
                    tz = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");
                    break;

                case "united states":
                    tz = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                    break;

                case "india":
                    tz = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                    break;

                default:
                    throw new Exception("Invalid location.");
            }

            return TimeZoneInfo.ConvertTime(DateTime.Now, tz);
        }
    }

    // Data Model
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public double HoursWorked { get; set; }
        public string Note { get; set; }
    }

    // Main System Logic (NEW)
    class TimeTrackingApp
    {
        private Dictionary<int, Employee> records = new Dictionary<int, Employee>();
        private HoursService hoursService = new HoursService();

        public void Run()
        {
            Console.Write("Enter Employee Number: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter Employee Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Location (Philippines / United States / India): ");
            string location = Console.ReadLine();

            DateTime timeIn = TimeZoneService.GetLocalTime(location);
            Console.WriteLine($"Time In Recorded: {timeIn}");

            Console.WriteLine("Press any key to Time Out...");
            Console.ReadKey();

            DateTime timeOut = TimeZoneService.GetLocalTime(location);

            double hours = hoursService.ComputeHours(timeIn, timeOut);
            string note = hoursService.GenerateNote(hours);

            Employee emp = new Employee
            {
                Id = id,
                Name = name,
                Location = location,
                TimeIn = timeIn,
                TimeOut = timeOut,
                HoursWorked = hours,
                Note = note
            };

            records[id] = emp;

            ShowRecord(emp);
        }

        private void ShowRecord(Employee emp)
        {
            Console.WriteLine("\n=== Employee Record ===");
            Console.WriteLine($"Employee #: {emp.Id}");
            Console.WriteLine($"Name: {emp.Name}");
            Console.WriteLine($"Location: {emp.Location}");

            Console.WriteLine($"Time In: {emp.TimeIn:MM/dd/yyyy hh:mm tt}");
            Console.WriteLine($"Time Out: {emp.TimeOut:MM/dd/yyyy hh:mm tt}");

            Console.WriteLine($"Hours Worked: {emp.HoursWorked:F2}");
            Console.WriteLine($"Note: {emp.Note}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TimeTrackingApp app = new TimeTrackingApp();
            app.Run();
        }
    }
}