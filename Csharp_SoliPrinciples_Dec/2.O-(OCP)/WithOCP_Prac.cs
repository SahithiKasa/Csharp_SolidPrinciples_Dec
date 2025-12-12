using System;

public interface IDiscount
{
    double Calculate(double amount);
}

public class RegularDiscount : IDiscount
{
    public double Calculate(double amount)
    {
        return amount * 0.10;
    }
}

public class VipDiscount : IDiscount
{
    public double Calculate(double amount)
    {
        return amount * 0.20;
    }
}

class Program
{
    static void Main()
    {
        //IDiscount discount1 = new RegularDiscount();
        IDiscount discount2 = new VipDiscount(); // choose any discount type
        //double result1 = discount1.Calculate(1000);
        double result2 = discount2.Calculate(1000);
        //Console.WriteLine(result1);
        Console.WriteLine(result2);
    }
}
