namespace Properties_Brown_Jeffrey
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create car object
            Car car1 = new Car();
            //name the make
            car1.Make = "Dodge";
            //name the model
            car1.Model = "Dart";
            //print make and model to the console. 
            Console.WriteLine($"Car 1: Make = {car1.Make}, Model = {car1.Model}");

            //create car 2
            Car car2 = new Car();
            //Make and model again
            car2.Make = "Chevy";
            car2.Model = "Tahoe";
            //print to console again
            Console.WriteLine($"Car 2: Make = {car2.Make}, Model = {car2.Model}");
        }
    }
}
