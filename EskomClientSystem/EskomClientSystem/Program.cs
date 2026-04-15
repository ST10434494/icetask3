using System;
using System.Collections.Generic;

namespace EskomClientSystem
{
    class Client
    {
        public string MeterNumber { get; set; }
        public double AvailableCredit { get; set; }

        public Client(string meterNumber)
        {
            MeterNumber = meterNumber;
            AvailableCredit = 0;
        }

        public void LoadCredit(double amount)
        {
            if (amount > 0)
            {
                AvailableCredit += amount;
                Console.WriteLine("Credit loaded successfully. Available Credit: R" + AvailableCredit);
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }
    }

    class Eskom
    {
        private List<string> meterNumbers = new List<string>();

        public void AddMeter(string meterNumber)
        {
            if (!meterNumbers.Contains(meterNumber))
            {
                meterNumbers.Add(meterNumber);
            }
        }

        public bool MeterExists(string meterNumber)
        {
            return meterNumbers.Contains(meterNumber);
        }

        public string GenerateCode(string meterNumber, double amount, out double units)
        {
            units = amount / 2.5; // Example: R2.50 per unit
            Random rand = new Random();
            string code = rand.Next(100000, 999999).ToString() + "-" + ((int)units).ToString();
            return code;
        }
    }

    class Meter
    {
        public string MeterNumber { get; set; }
        public double UnitsAvailable { get; set; }
        public bool ApplianceOn { get; set; }

        public Meter(string meterNumber)
        {
            MeterNumber = meterNumber;
            UnitsAvailable = 0;
            ApplianceOn = false;
        }

        public void AllocateUnits(string code)
        {
            string[] parts = code.Split('-');

            if (parts.Length == 2)
            {
                double units = Convert.ToDouble(parts[1]);
                UnitsAvailable += units;
                Console.WriteLine("Units allocated successfully: " + units);
                Console.WriteLine("Total Units Available: " + UnitsAvailable);
            }
            else
            {
                Console.WriteLine("Invalid code.");
            }
        }

        public void SwitchApplianceOn()
        {
            if (UnitsAvailable > 0)
            {
                ApplianceOn = true;
                Console.WriteLine("Appliance switched ON.");
            }
            else
            {
                Console.WriteLine("Cannot switch ON. No units available.");
            }
        }

        public void SwitchApplianceOff()
        {
            ApplianceOn = false;
            Console.WriteLine("Appliance switched OFF.");
        }

        public void UseUnitsPerMinute(int minutes)
        {
            if (ApplianceOn)
            {
                double usagePerMinute = 1; // 1 unit per minute
                double totalUsage = usagePerMinute * minutes;

                if (totalUsage <= UnitsAvailable)
                {
                    UnitsAvailable -= totalUsage;
                    Console.WriteLine("Units used: " + totalUsage);
                    Console.WriteLine("Units remaining: " + UnitsAvailable);
                }
                else
                {
                    Console.WriteLine("Not enough units. Appliance will be switched OFF.");
                    UnitsAvailable = 0;
                    ApplianceOn = false;
                }

                if (UnitsAvailable > 0 && UnitsAvailable < 10)
                {
                    Console.WriteLine("Warning: Units available are less than 10%.");
                }
            }
            else
            {
                Console.WriteLine("Appliance is OFF.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Eskom eskom = new Eskom();

            Console.Write("Enter Client Meter Number: ");
            string meterNumber = Console.ReadLine();

            eskom.AddMeter(meterNumber);

            Client client = new Client(meterNumber);
            Meter meter = new Meter(meterNumber);

            int choice;

            do
            {
                Console.WriteLine("\n--- Eskom Client System Menu ---");
                Console.WriteLine("1. Load Credit");
                Console.WriteLine("2. Purchase Electricity");
                Console.WriteLine("3. Capture Code");
                Console.WriteLine("4. Switch Appliance ON");
                Console.WriteLine("5. Switch Appliance OFF");
                Console.WriteLine("6. Use Units Per Minute");
                Console.WriteLine("7. Show Units Available");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter amount to load: R");
                        double loadAmount = Convert.ToDouble(Console.ReadLine());
                        client.LoadCredit(loadAmount);
                        break;

                    case 2:
                        if (eskom.MeterExists(client.MeterNumber))
                        {
                            Console.Write("Enter amount to buy electricity: R");
                            double amount = Convert.ToDouble(Console.ReadLine());

                            if (amount > 0 && amount <= client.AvailableCredit)
                            {
                                double units;
                                string code = eskom.GenerateCode(client.MeterNumber, amount, out units);
                                client.AvailableCredit -= amount;

                                Console.WriteLine("Purchase successful.");
                                Console.WriteLine("Generated Code: " + code);
                                Console.WriteLine("Units Bought: " + units);
                                Console.WriteLine("Remaining Credit: R" + client.AvailableCredit);
                            }
                            else
                            {
                                Console.WriteLine("Insufficient credit or invalid amount.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Meter number does not exist.");
                        }
                        break;

                    case 3:
                        Console.Write("Enter purchased code: ");
                        string enteredCode = Console.ReadLine();
                        meter.AllocateUnits(enteredCode);
                        break;

                    case 4:
                        meter.SwitchApplianceOn();
                        break;

                    case 5:
                        meter.SwitchApplianceOff();
                        break;

                    case 6:
                        Console.Write("Enter number of minutes to use: ");
                        int minutes = Convert.ToInt32(Console.ReadLine());
                        meter.UseUnitsPerMinute(minutes);
                        break;

                    case 7:
                        Console.WriteLine("Units Available: " + meter.UnitsAvailable);
                        break;

                    case 0:
                        Console.WriteLine("Exiting system...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

            } while (choice != 0);
        }
    }
}