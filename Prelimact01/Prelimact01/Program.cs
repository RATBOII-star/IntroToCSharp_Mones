using System;

namespace Prelimact01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1: Driver Profile & Distance Validation
            string driverName;
            decimal weeklyFuelBudget;
            double totalDistance = 0.0;
            bool validDistance = false;

            Console.WriteLine("=== CODAC LOGISTICS DELIVERY TOOL ===");

            // Driver Name
            Console.Write("Enter Driver's Full Name: ");
            driverName = Console.ReadLine();

            // Weekly Fuel Budget Validation
            Console.Write("Enter Weekly Fuel Budget: ");
            while (!decimal.TryParse(Console.ReadLine(), out weeklyFuelBudget) || weeklyFuelBudget < 0)
            {
                Console.WriteLine("Invalid input. Please enter a valid positive number for the budget.");
                Console.Write("Enter Weekly Fuel Budget: ");
            }

            // Distance Validation (must be between 1.0 and 5000.0)
            while (!validDistance)
            {
                Console.Write("Enter Total Distance Traveled this week (in km): ");
                string distanceInput = Console.ReadLine();

                if (double.TryParse(distanceInput, out totalDistance) &&
                    totalDistance >= 1.0 && totalDistance <= 5000.0)
                {
                    validDistance = true;
                }
                else
                {
                    Console.WriteLine("Error: Distance must be between 1.0 and 5000.0 km. Please try again.");
                }
            }

            // Task 2: Fuel Expense Tracking (5 Days)
            decimal[] fuelExpenses = new decimal[5];
            decimal totalFuelSpent = 0m;

            Console.WriteLine("\nEnter Fuel Expenses for 5 Days:");

            for (int i = 0; i < fuelExpenses.Length; i++)
            {
                decimal dailyExpense;
                Console.Write($"Day {i + 1} Fuel Cost: ");

                while (!decimal.TryParse(Console.ReadLine(), out dailyExpense) || dailyExpense < 0)
                {
                    Console.WriteLine("Invalid input. Please enter a valid positive fuel cost.");
                    Console.Write($"Day {i + 1} Fuel Cost: ");
                }

                fuelExpenses[i] = dailyExpense;
                totalFuelSpent += fuelExpenses[i];
            }

            // Task 3: Performance Analysis
            decimal averageDailyFuelExpense = totalFuelSpent / fuelExpenses.Length;

            // Avoid division by zero
            double fuelEfficiency = 0;
            if (totalFuelSpent > 0)
            {
                fuelEfficiency = totalDistance / (double)totalFuelSpent;
            }

            string efficiencyRating;

            if (fuelEfficiency > 15)
            {
                efficiencyRating = "High Efficiency";
            }
            else if (fuelEfficiency >= 10)
            {
                efficiencyRating = "Standard Efficiency";
            }
            else
            {
                efficiencyRating = "Low Efficiency / Maintenance Required";
            }

            // Budget Status (Boolean)
            bool isUnderBudget = totalFuelSpent <= weeklyFuelBudget;

            // Task 4: The Audit Report
            Console.WriteLine("\n===== WEEKLY FUEL AUDIT REPORT =====");
            Console.WriteLine($"Driver Name: {driverName}");
            Console.WriteLine($"Weekly Fuel Budget: ₱{weeklyFuelBudget:F2}");
            Console.WriteLine($"Total Distance Traveled: {totalDistance:F2} km");

            Console.WriteLine("\n--- 5-Day Fuel Expense Breakdown ---");
            for (int i = 0; i < fuelExpenses.Length; i++)
            {
                Console.WriteLine($"Day {i + 1}: ₱{fuelExpenses[i]:F2}");
            }

            Console.WriteLine("\n--- Financial Summary ---");
            Console.WriteLine($"Total Fuel Spent: ₱{totalFuelSpent:F2}");
            Console.WriteLine($"Average Daily Fuel Expense: ₱{averageDailyFuelExpense:F2}");
            Console.WriteLine($"Fuel Efficiency Rating: {efficiencyRating}");
            Console.WriteLine($"Stayed Under Budget: {isUnderBudget}");

            Console.WriteLine("\nReport Generated for Accounting Department.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}