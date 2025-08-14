class Program
{
    public static void Main (string[] args)
    {
        //uma pessoa normal
        CheckTemperature(38.5);

        //um cachorro normal
        CheckTemperature(38.5, 39.2, 38.0);

        //uma pessoa com temperatura baixa, defina tooLow para 35.3
        CheckTemperature(35.7, tooLow: 35.3);
    }

    static void CheckTemperature(double temp, double tooHigh = 37.5, double tooLow = 35.8)
    {
        if (temp < tooHigh && temp > tooLow)
            Console.WriteLine($"{temp} degrees C - feeling good!");
        else
            Console.WriteLine($"Uh-oh {temp} degrees C -- better see a doctor!");
    }
}
