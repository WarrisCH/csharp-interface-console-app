using System;

// Interface that requires a Quit method
interface IQuittable
{
    // Method that must be implemented by any class using this interface
    void Quit();
}

// Class that represents a worker and implements the interface
class Worker : IQuittable
{
    // Property to store worker name
    public string WorkerName { get; set; }

    // Property to store worker ID
    public int WorkerId { get; set; }

    // Implementing the Quit method from the interface
    public void Quit()
    {
        // Print a message when the worker quits
        Console.WriteLine("Worker " + WorkerName + " with ID " + WorkerId + " has left the company.");
    }
}

// Main class of the console app
class Program
{
    // Entry point of the program
    static void Main(string[] args)
    {
        // Create a new Worker object
        Worker worker1 = new Worker();

        // Assign values to the worker object
        worker1.WorkerName = "Alex";
        worker1.WorkerId = 202;

        // Use polymorphism by storing the Worker object in an interface variable
        IQuittable quitter = worker1;

        // Call the Quit method using the interface reference
        quitter.Quit();

        // Keep the console open until a key is pressed
        Console.ReadKey();
    }
}