using Microsoft.VisualBasic;
using System;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using System.Linq;



record TimesheetEntry(string EmployeeName, DateTime Date, decimal Hours, decimal RatePerHour)
{
    public decimal Total => Hours * RatePerHour;
    public string ToCsv() =>
        $"{Escape(EmployeeName)},{Date:yyyy-MM-dd}, {Hours.ToString(CultureInfo.InvariantCulture)},{RatePerHour.ToString(CultureInfo.InvariantCulture)}";
    public static TimesheetEntry FromCsv(string csvLine)
    {
        var parts = SplitCsv(csvLine);
        if (parts.Length < 4) throw new FormatException("Invalid CSV line");
        var name = parts[0];
        var date = DateTime.ParseExact(parts[1], "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var hours = decimal.Parse(parts[2], CultureInfo.InvariantCulture);
        var rate = decimal.Parse(parts[3], CultureInfo.InvariantCulture);
        return new TimesheetEntry(name, date, hours, rate);

    }

    static string Escape(string s) => s.Contains(',') ? $"\"{s.Replace("\"", "\"\"")}\"" : s;
    static string[] SplitCsv(string line)
    {
        var parts = new List<string>();
        bool inQuotes = false;
        var cur = "";
        for (int i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    cur += '"';
                    i++;
                }
                else inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                parts.Add(cur);
                cur = "";
            }
            else cur += c;
        }
        parts.Add(cur);
        return parts.ToArray();
    }
}

class TimesheetManager
{
    public List<TimesheetEntry> Entries { get; } = new();
    public void Add(TimesheetEntry e) => Entries.Add(e);
    public void SaveCsv(string path)
    {
        using var sw = new StreamWriter(path);
        sw.WriteLine("EmployeeName, Date, Hours, RatePerHour");
        foreach (var e in Entries) sw.WriteLine(e.ToCsv());
    }

    public void LoadCsv(string path)
    {
        Entries.Clear();
        if (!File.Exists(path))
            return;

        var lines = File.ReadAllLines(path).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
        if (lines.Length <= 1)
            return;

        foreach (var line in lines.Skip(1))
        {
            try { Entries.Add(TimesheetEntry.FromCsv(line)); }
            catch
            { }

        }

    }

    public (decimal totalHours, decimal totalPlay) Summary() => (Entries.Sum(e => e.Hours), Entries.Sum(e => e.Total));

    public IEnumerable<(string employee, decimal hour, decimal pay)> SummaryByEmployee() => Entries.GroupBy(e => e.EmployeeName).Select(g => (employee: g.Key, hours: g.Sum(x => x.Hours), pay: g.Sum(x => x.Total)));
}



class Program
{
    static void Main()
    {
        const string dataFile = "timesheets.csv";
        var mgr = new TimesheetManager();
        mgr.LoadCsv(dataFile);
        Console.WriteLine("Employee Timesheet Tracker");

        while (true)
        {
            Console.WriteLine("\nMenu: (1) Add (2) List (3) Summary (4) Save (5) Load (0) Exit");
            Console.Write("Choice: ");
            var choice = Console.ReadLine()?.Trim();
            switch (choice)
            {
                case "1": AddEntry(mgr);
                    break;

                case "2": ListEntries(mgr);
                    break;

                case "3": ShowSummary(mgr);
                    break;

                case "4":
                    try
                    {
                        mgr.SaveCsv(dataFile);
                        Console.WriteLine($"Saved to {Path.GetFullPath(dataFile)}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Save error: " + ex.Message);
                    }
                    break;

                case "5":
                    try
                    {
                        mgr.LoadCsv(dataFile);
                        Console.WriteLine("Loaded...");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Load error: " + ex.Message);
                    }
                    break;

                case "0": return;

                default: Console.WriteLine("Invalid choice!!");
                    break;
            }
        }
    }

   static void AddEntry(TimesheetManager mgr)
    {
        Console.WriteLine("Employee name: ");
        var name = Console.ReadLine()?.Trim() ?? "";
        if(!ValidateName(name))
        {
            Console.WriteLine("Invalid name!");
            return;
        }

        Console.Write("Date (yyyy-MM-dd) [leave blank = today]: ");
        var dateInput = Console.ReadLine()?.Trim();
        DateTime date = DateTime.Today;

        if (!string.IsNullOrEmpty(dateInput))
        {
            if (!DateTime.TryParseExact(dateInput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                Console.WriteLine("Invalid date format...");
                return;
            }
        }

        Console.Write("Hours (e.g. 8 or 7.5): ");
        var hoursInput = Console.ReadLine()?.Trim() ?? "";

        if (!decimal.TryParse(hoursInput, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var hours) || !ValidateHours(hours))
        {
            Console.WriteLine("Invalid hours! Must be between 0 and 24.");
            return;
        }
        Console.Write("Rate per hour (e.g. 350.50): ");
        var rateInput = Console.ReadLine()?.Trim() ?? "";

        if (!decimal.TryParse(rateInput, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var rate) || !ValidateRate(rate))
        {
            Console.WriteLine("Invalid rate! Must be >= 0.");
            return;
        }

        var entry = new TimesheetEntry(name, date, hours, rate);
        mgr.Add(entry);
        Console.WriteLine($"Added: {name} | {date: yyyy-MM-dd} | {hours} hrs @ {rate} => Total {entry.Total}");
   }

    static void ListEntries(TimesheetManager mgr)
    {
        if (!mgr.Entries.Any())
        {
            Console.WriteLine("No entries...");
            return;
        }
        Console.WriteLine("Entries: ");

        for (int i = 0; i < mgr.Entries.Count; i++)
        {
            var e = mgr.Entries[i];
            Console.WriteLine($"{i+1}. {e.EmployeeName} | {e.Date:yyyy-MM-dd} | {e.Hours} hrs | {e.RatePerHour}/hr | Total: {e.Total}");
        }
    }

    static void ShowSummary(TimesheetManager mgr)
    {
        var (totalHours, totalPay) = mgr.Summary();
        Console.WriteLine($"Overall: {totalHours} hours, Total pay: {totalPay}");
        Console.WriteLine("By Employee: ");

        foreach (var s in mgr.SummaryByEmployee())
        {
            Console.WriteLine($"- {s.employee}: {s.hour} hrs, Pay: {s.pay}");
        }
    }

    static bool ValidateName(string name) => ! string.IsNullOrWhiteSpace(name);
    static bool ValidateHours(decimal hours) => hours >= 0m && hours <= 24m;
    static bool ValidateRate(decimal rate) => rate >= 0m;

}