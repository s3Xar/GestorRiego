using System;
using System.Globalization;
using System.Runtime.CompilerServices;

List<int> moistureLevel = new List<int>();

Console.WriteLine("MOISTURE LEVEL CHART");

int AddMoistureLevel()
{
    int moistureLevelNumber = Convert.ToInt32(Console.ReadLine());
    return moistureLevelNumber;
}

for (int i = 1; i < 8; i++)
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

Console.Clear();

int sumaTotal = 0;
float promedio = 0;
int humedadAlta = moistureLevel[0];
int humedadBaja = moistureLevel[0];

foreach ( int item in moistureLevel)
{
    sumaTotal += item;
    if(item >= humedadAlta)
    {
        humedadAlta = item;
    }
    else if (item < humedadBaja)
    {
        humedadBaja = item;
    }
}
//moistureLevel.ForEach(Console.WriteLine);
Console.WriteLine("REPORTE DE HUMEDAD SEMANAL");
//solo para comprobar la suma por el momento
//Console.WriteLine(sumaTotal);
promedio = sumaTotal/7f;
Console.WriteLine("El promedio de humedad de la semana fue: " + promedio);
Console.WriteLine("El nivel de humedad más alto registrado fue: " + humedadAlta);
Console.WriteLine("El nivel de humedad más bajo registrado fue: " + humedadBaja);

if(promedio < 40)
{
    Console.WriteLine("Alerta: Peligro de sequía. Activar riego urgente.");
} 
else if (promedio >= 40 && promedio <= 70)
{
    Console.WriteLine("Estado: Humedad óptima. No regar.");
}
else
{
    Console.WriteLine("Alerta: Peligro de pudrición por exceso de agua.");
}
