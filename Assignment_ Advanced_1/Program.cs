using System;
using System.Collections.Generic;
using System.Threading;

// =====================================================
// Q1 - Generic Class
// =====================================================

public class Box<T>
{
    public T? Value { get; set; }
}


// =====================================================
// Q2 - Container<T>
// =====================================================

public class Container<T>
{
    private readonly List<T> items = new();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        return items[index];
    }
}


// =====================================================
// Q3 - Multiple Type Parameters
// =====================================================

public class Pair<TKey, TValue>
{
    public TKey Key { get; }
    public TValue Value { get; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }

    public override string ToString()
    {
        return $"{Key}: {Value}";
    }
}


// =====================================================
// Q4 - Generic Method: Swap<T>
// =====================================================

public static class Utils
{
    public static void Swap<T>(ref T a, ref T b)
    {
        (a, b) = (b, a);
    }
}


// =====================================================
// Q5 - FindMax<T>
// =====================================================

public static class MaxFinder
{
    public static T FindMax<T>(params T[] items)
        where T : IComparable<T>
    {
        if (items.Length == 0)
            throw new ArgumentException("Empty array");

        T max = items[0];

        foreach (T item in items)
        {
            if (item.CompareTo(max) > 0)
                max = item;
        }

        return max;
    }
}


// =====================================================
// Q6 - Generic Interface: IRepository<T>
// =====================================================

public interface IRepository<T>
{
    void Add(T item);

    T? GetById(int id);

    IEnumerable<T> GetAll();

    void Update(int id, T item);

    bool Delete(int id);
}


// =====================================================
// Q7 - Struct Constraint
// =====================================================

public class ValueHolder<T>
    where T : struct
{
    public T? Value { get; set; }
}


// =====================================================
// Q8 - Class Constraint
// =====================================================

public class RefHolder<T>
    where T : class
{
    public T? Value { get; set; }
}


// =====================================================
// Q9 - New() Constraint
// =====================================================

public class Factory<T>
    where T : new()
{
    public T Create()
    {
        return new T();
    }
}


// =====================================================
// Q10 - Interface Constraint
// =====================================================

public class Sorter<T>
    where T : IComparable<T>
{
    public void Sort(List<T> list)
    {
        list.Sort();
    }
}


// =====================================================
// Q11 - Base Class Constraint
// =====================================================

public class Animal
{
    public virtual string Speak()
    {
        return "...";
    }
}

public class Dog : Animal
{
    public override string Speak()
    {
        return "Woof";
    }
}

public class Shelter<T>
    where T : Animal
{
    public void Hear(T animal)
    {
        Console.WriteLine(animal.Speak());
    }
}


// =====================================================
// Q12 - Multiple Constraints
// =====================================================

public class Manager<T>
    where T : Animal, IDisposable, new()
{
    public void Run()
    {
        using T item = new T();

        Console.WriteLine(item.Speak());
    }
}


// =====================================================
// Q13 - Default Keyword
// =====================================================

public static class Defaults
{
    public static T? GetDefault<T>()
    {
        return default;
    }
}


// =====================================================
// Q14 - SafeList<T>
// =====================================================

public class SafeList<T>
{
    private readonly List<T> items = new();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T? Get(int index)
    {
        return index >= 0 && index < items.Count
            ? items[index]
            : default;
    }
}


// =====================================================
// Q15 - Covariance (out)
// =====================================================

public interface IProducer<out T>
{
    T Produce();
}

public class DogProducer : IProducer<Dog>
{
    public Dog Produce()
    {
        return new Dog();
    }
}


// =====================================================
// Q16 - Contravariance (in)
// =====================================================

public interface IConsumer<in T>
{
    void Consume(T item);
}

public class AnimalConsumer : IConsumer<Animal>
{
    public void Consume(Animal a)
    {
        Console.WriteLine(a.Speak());
    }
}


// =====================================================
// Q18 - Static Members in Generic Types
// =====================================================

public class Counter<T>
{
    public static int Count;
}


// =====================================================
// Q19 - Inheritance from Generic Class
// =====================================================

public class Base<T>
{
    public T? Data { get; set; }
}

public class IntChild : Base<int>
{
}

public class OpenChild<T> : Base<T>
{
}

public class ExtraChild<T, U> : Base<T>
{
    public U? Extra { get; set; }
}


// =====================================================
// Q20 - Cache<TKey, TValue>
// =====================================================

public class Cache<TKey, TValue>
    where TKey : notnull
{
    private readonly Dictionary<TKey, (TValue Value, DateTime ExpiresAt)> data = new();

    public void Add(TKey key, TValue value, TimeSpan lifetime)
    {
        data[key] = (value, DateTime.UtcNow.Add(lifetime));
    }

    public bool Contains(TKey key)
    {
        if (!data.TryGetValue(key, out var entry))
            return false;

        if (DateTime.UtcNow < entry.ExpiresAt)
            return true;

        data.Remove(key);

        return false;
    }

    public TValue? Get(TKey key)
    {
        return Contains(key) ? data[key].Value : default;
    }

    public bool Remove(TKey key)
    {
        return data.Remove(key);
    }
}


// =====================================================
// Main Method - Testing
// =====================================================

class Program
{
    static void Main()
    {
        // Q1 - Box

        Box<int> box = new Box<int>();

        box.Value = 5;

        Console.WriteLine($"Box Value: {box.Value}");


        // Q2 - Container

        Container<string> container = new Container<string>();

        container.Add("Ahmed");
        container.Add("Nour");

        Console.WriteLine($"Container: {container.Get(0)}");


        // Q3 - Pair

        Pair<string, int> pair = new Pair<string, int>("Age", 20);

        Console.WriteLine($"Pair: {pair}");


        // Q4 - Swap

        int x = 1;
        int y = 2;

        Utils.Swap(ref x, ref y);

        Console.WriteLine($"After Swap: {x}, {y}");


        // Q5 - FindMax

        Console.WriteLine($"Max: {MaxFinder.FindMax(3, 9, 4)}");


        // Q6 - IRepository

        // Interface declaration example:
        // IRepository<int> repository;


        // Q7 - Struct Constraint

        ValueHolder<int> valueHolder = new ValueHolder<int>();

        valueHolder.Value = 100;

        Console.WriteLine($"Value Holder: {valueHolder.Value}");


        // Q8 - Class Constraint

        RefHolder<string> refHolder = new RefHolder<string>();

        refHolder.Value = "Hello";

        Console.WriteLine($"Reference Holder: {refHolder.Value}");


        // Q9 - New Constraint

        Factory<Dog> factory = new Factory<Dog>();

        Dog dog = factory.Create();

        Console.WriteLine($"Factory: {dog.Speak()}");


        // Q10 - Interface Constraint

        Sorter<int> sorter = new Sorter<int>();

        List<int> numbers = new List<int> { 5, 2, 9, 1 };

        sorter.Sort(numbers);

        Console.WriteLine("Sorted Numbers:");

        foreach (int n in numbers)
        {
            Console.Write(n + " ");
        }

        Console.WriteLine();


        // Q11 - Base Class Constraint

        Shelter<Dog> shelter = new Shelter<Dog>();

        shelter.Hear(new Dog());


        // Q12 - Multiple Constraints

        // Manager<T> requires T to inherit Animal,
        // implement IDisposable, and have a public
        // parameterless constructor.


        // Q13 - Default

        int defaultInt = Defaults.GetDefault<int>();

        string? defaultString = Defaults.GetDefault<string>();

        Console.WriteLine($"Default Int: {defaultInt}");

        Console.WriteLine($"Default String: {defaultString ?? "null"}");


        // Q14 - SafeList

        SafeList<int> safeList = new SafeList<int>();

        safeList.Add(10);
        safeList.Add(20);

        Console.WriteLine($"Valid Index: {safeList.Get(0)}");

        Console.WriteLine($"Invalid Index: {safeList.Get(5)}");


        // Q15 - Covariance

        IProducer<Dog> dogProducer = new DogProducer();

        IProducer<Animal> animalProducer = dogProducer;

        Console.WriteLine($"Covariance: {animalProducer.Produce().Speak()}");


        // Q16 - Contravariance

        IConsumer<Animal> animalConsumer = new AnimalConsumer();

        IConsumer<Dog> dogConsumer = animalConsumer;

        dogConsumer.Consume(new Dog());


        // Q18 - Static Members

        Counter<int>.Count++;

        Counter<int>.Count++;

        Counter<string>.Count++;

        Console.WriteLine($"Counter<int>: {Counter<int>.Count}");

        Console.WriteLine($"Counter<string>: {Counter<string>.Count}");


        // Q19 - Generic Inheritance

        IntChild intChild = new IntChild();

        intChild.Data = 50;

        OpenChild<string> openChild = new OpenChild<string>();

        openChild.Data = "Hello";

        ExtraChild<int, string> extraChild = new ExtraChild<int, string>();

        extraChild.Data = 100;

        extraChild.Extra = "Extra Data";

        Console.WriteLine($"Int Child: {intChild.Data}");

        Console.WriteLine($"Open Child: {openChild.Data}");

        Console.WriteLine($"Extra Child: {extraChild.Data}, {extraChild.Extra}");


        // Q20 - Cache

        Cache<string, int> cache = new Cache<string, int>();

        cache.Add("a", 10, TimeSpan.FromSeconds(1));

        Console.WriteLine($"Cache Value: {cache.Get("a")}");

        Thread.Sleep(1100);

        Console.WriteLine($"Cache Contains: {cache.Contains("a")}");


        Console.WriteLine("\nAssignment Completed!");
    }
}