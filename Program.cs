using System;
using System.Globalization;

List<int> moistureLevel = new List<int>();

Console.WriteLine("MOISTURE LEVEL CHART");

int AddMoistureLevel()
{
    int moistureLevelNumber = Convert.ToInt32(Console.ReadLine());
    return moistureLevelNumber;
}

for (int i = 1; i < 6; i++)
{
    Console.WriteLine("Please, enter the moisture level of the sector you're currently working in.");
    Console.WriteLine("Remember to enter just a number between 0 an 100");
    bool running = true;
    while(running == true)
    {
        try
        {
            int number = AddMoistureLevel();

            if (number <= 100 && number >= 0)
            {
                moistureLevel.Add(number);
                Console.WriteLine("Moisture Level for Day " + i + " added succesfully.");
                running = false;

            }
            else
            {
                Console.WriteLine("The number you added it's not valid.");
                Console.WriteLine("Please, enter a number between 0 and 100, to indicate the moisture level of your sector");
                running = true;
            }

        }
        catch
        {
            Console.WriteLine("The number you added it's not valid.");
            Console.WriteLine("Please, enter a number between 0 and 100, to indicate the moisture level of your sector");
            running = true;
        }
 
    }   

}

