using System;

class Program
{
    static void Main(string[] args)
    {

        Console.Write("English:   ");
        float english = Convert.ToSingle(Console.ReadLine());
        
        Console.Write("Math:      ");
        float math = Convert.ToSingle(Console.ReadLine());
        
        Console.Write("Science:   ");
        float science = Convert.ToSingle(Console.ReadLine());
          
        Console.Write("Computer:  ");
        float computer = Convert.ToSingle(Console.ReadLine());
        


        Console.WriteLine("Press Enter to get the average of your grades.");
        Console.ReadKey();

        float average = (english + math + science + computer) / 4f;

        Console.WriteLine("Average: " + average);

    }
}