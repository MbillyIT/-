using System;

class Program
{
    static void Main()
    {

        double price = 599.99;
        int discount = 50;
        int finalPrice = (int)(price - discount);
        
            Console.WriteLine("Кінцева ціна:" + finalPrice); 
        
    }
}