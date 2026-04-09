using System; 

List<int> moistureLevel = new List<int>();

Console.WriteLine("MOISTURE LEVEL CHART");
Console.WriteLine("Please, enter the moisture level of the sector you're currently working in.");
Console.WriteLine("Remember to enter just a number between 0 an 100");

void addMoistureLevel()
{
    moistureLevel.Add(Convert.ToInt32(Console.ReadLine()));
}
bool running = true;
while(running == true)
{
   try
{
    addMoistureLevel();

    Console.WriteLine("Moisture Level for Day 1 added succesfully.");
    running = false;

}
catch
{
    Console.WriteLine("The number you added it's not valid.");
    Console.WriteLine("Please, enter a number between 0 and 100, to indicate the moisture level of your sector");
    running = true;
}
 
}
