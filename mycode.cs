// This is the blueprint for our Octopus.
class Octopus
{
    // This is where we store the octopus's name.
    public string Name;

    // This is a special method to create a new Octopus.
    // It's called a constructor.
    public Octopus(string name)
    {
        // We set the octopus's name when it is created.
        Name = name;
    }
}

// This is where our program runs.
class Program
{
    static void Main()
    {
        // We create a new Octopus and give it a name using our constructor.
        Octopus myNewOctopus = new Octopus("Oc");

        // Now we can show the name of our new octopus.
        Console.WriteLine($"My new octopus is named: {myNewOctopus.Name}");
    }
}
