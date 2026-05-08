using System;
using System.Globalization;

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("=== ENVIRONMENT ===");
        DumpEnv("LANG");
        DumpEnv("LC_ALL");
        DumpEnv("LANGUAGE");
        DumpEnv("DOTNET_SYSTEM_GLOBALIZATION_INVARIANT");

        Console.WriteLine();
        Console.WriteLine("=== CULTURE INFO ===");

        PrintCulture("InstalledUICulture", CultureInfo.InstalledUICulture);

        PrintNullableCulture(
            "DefaultThreadCurrentUICulture",
            CultureInfo.DefaultThreadCurrentUICulture);

        PrintCulture("CurrentUICulture", CultureInfo.CurrentUICulture);

        Console.WriteLine();

        PrintNullableCulture(
            "DefaultThreadCurrentCulture",
            CultureInfo.DefaultThreadCurrentCulture);

        PrintCulture("CurrentCulture", CultureInfo.CurrentCulture);
    }

    private static void DumpEnv(string name)
    {
        string? value = Environment.GetEnvironmentVariable(name);

        Console.WriteLine($"{name}: \"{value}\"");
    }

    private static void PrintCulture(string label, CultureInfo culture)
    {
        Console.WriteLine($"{label}:");
        PrintDetails(culture);
        Console.WriteLine();
    }

    private static void PrintNullableCulture(string label, CultureInfo? culture)
    {
        Console.WriteLine($"{label}:");

        if (culture == null)
        {
            Console.WriteLine("  <null>");
        }
        else
        {
            PrintDetails(culture);
        }

        Console.WriteLine();
    }

    private static void PrintDetails(CultureInfo culture)
    {
        Console.WriteLine($"  Name: \"{culture.Name}\"");
        Console.WriteLine($"  EnglishName: \"{culture.EnglishName}\"");
        Console.WriteLine($"  DisplayName: \"{culture.DisplayName}\"");
        Console.WriteLine($"  NativeName: \"{culture.NativeName}\"");
        Console.WriteLine($"  IsInvariantCulture: {culture.Equals(CultureInfo.InvariantCulture)}");
    }
}