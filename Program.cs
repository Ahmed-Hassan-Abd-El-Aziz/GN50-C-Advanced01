using System.Text;

namespace GN50_C_Advanced01;

// Shape required by the instructor's recording: one repository per assignment, each answer
// inside a #region Question N block with the question text from the sheet above it.
// The supporting generic types are declared at the bottom of this file.
internal class Program
{
    static void Main(string[] args)
    {
        #region Question 1
        // Q1: What is a generic class? Why use generics?
        {
            Console.WriteLine("Generics give one type-safe implementation for every element type:");
            Console.WriteLine("  no casting, no boxing, and the compiler checks the type for you.");
        }
        #endregion
        #region Question 2
        // Q2: Write a generic class Container<T> with Add and Get methods.
        {
            var numbers = new Container<int>();
            numbers.Add(10);
            numbers.Add(20);
            Console.WriteLine($"Container<int>.Get(1) = {numbers.Get(1)}");
        }
        #endregion
        #region Question 3
        // Q3:What are multiple type parameters? Write Pair<TKey, TValue>.
        {
            var pair = new Pair<string, int>("pages", 464);
            Console.WriteLine($"Pair<string,int> = {pair}");
        }
        #endregion
        #region Question 4
        // Q4: What is a generic method? Write Swap<T> method.
        {
            int a = 3, b = 7;
            Swap(ref a, ref b);
            Console.WriteLine($"after Swap: a = {a}, b = {b}");
        }
        #endregion
        #region Question 5
        // Q5: Write a generic method FindMax<T> that finds maximum value
        {
            Console.WriteLine($"FindMax(4, 9, 2) = {FindMax(4, 9, 2)}");
        }
        #endregion
        #region Question 6
        // Q6: What is a generic interface? Write IRepository<T>.
        {
            IRepository<Product> repository = new ProductRepository();
            repository.Add(new Product { Id = 1, Name = "Keyboard" });
            repository.Add(new Product { Id = 2, Name = "Mouse" });
            Console.WriteLine($"FindById(2) = {repository.FindById(2)}");
        }
        #endregion
        #region Question 7
        // Q7: What is the 'struct' constraint? Write an example.
        {
            var structOnly = new StructOnly<int>();
            Console.WriteLine($"struct constraint: {structOnly.Value}");
        }
        #endregion
        #region Question 8
        // Q8: What is the 'class' constraint? Write an example.
        {
            var classOnly = new ClassOnly<Product>();
            Console.WriteLine($"class constraint accepts a reference type: {classOnly.Value is null}");
        }
        #endregion
        #region Question 9
        // Q9: What is the 'new()' constraint? Write an example.
        {
            var newable = new NewableOnly<Product>();
            Console.WriteLine($"new() constraint creates: {newable.Create().Name.Length} chars");
        }
        #endregion
        #region Question 10
        // Q10: What is the interface constraint? Write an example.
        {
            var comparable = new InterfaceOnly<int>();
            Console.WriteLine($"interface constraint: {comparable.Less(2, 5)}");
        }
        #endregion
        #region Question 11
        // Q11: What is the base class constraint? Write an example.
        {
            var baseClass = new BaseClassOnly<Product>();
            Console.WriteLine($"base class constraint: {baseClass.NameOf(new Product { Id = 3, Name = "Cable" })}");
        }
        #endregion
        #region Question 12
        // Q12: How do you apply multiple constraints? Write an example.
        {
            var multi = new MultiConstraint<Product>();
            Console.WriteLine($"multiple constraints: {multi.Describe(new Product { Id = 4, Name = "Monitor" })}");
        }
        #endregion
        #region Question 13
        // Q13: What does the 'default' keyword do in generics?
        {
            int zeroInt = GetDefault<int>();
            string? nullString = GetDefault<string>();
            Console.WriteLine($"default: int -> {zeroInt}, string -> {(nullString is null ? "null" : nullString)}");
        }
        #endregion
        #region Question 14
        // Q14: Write a SafeList<T> that returns default when the index is invalid.
        {
            var safe = new SafeList<string>();
            safe.Add("Clean Code");
            Console.WriteLine($"SafeList index 0 = {safe.GetOrDefault(0)}, index 9 = {safe.GetOrDefault(9) ?? "(default)"}");
        }
        #endregion
        #region Question 15
        // Q15: What is covariance? Explain the 'out' keyword.
        {
            IEnumerable<object> objects = new List<string> { "a", "b" };
            Console.WriteLine($"covariance with out: {string.Join(",", objects)}");
        }
        #endregion
        #region Question 16
        // Q16: What is contravariance? Explain the 'in' keyword.
        {
            Func<object, string> toString = o => o.ToString() ?? string.Empty;
            Console.WriteLine($"contravariance with in: {toString("x")}");
        }
        #endregion
        #region Question 17
        // Q17: What is the difference between covariance and contravariance?
        {
            Console.WriteLine("covariance keeps the assignment direction, contravariance reverses it");
        }
        #endregion
        #region Question 18
        // Q18: How do static members work in generic types?
        {
            _ = new Counter<int>();
            _ = new Counter<int>();
            _ = new Counter<string>();
            Console.WriteLine($"Counter<int>.Created = {Counter<int>.Created}, Counter<string>.Created = {Counter<string>.Created}");
        }
        #endregion
        #region Question 19
        // Q19: How can you inherit from a generic class?
        {
            var typed = new TypedContainer<double>();
            typed.Add(1.5);
            Console.WriteLine(typed.Describe());
        }
        #endregion
        #region Question 20
        // Q20: Complete Exercise - Create a generic Cache<TKey, TValue> with Add, Get, Remove,
        // Contains, and expiration support.
        {
            var cache = new Cache<string, int>();
            cache.Add("answer", 42, TimeSpan.FromMilliseconds(200));
            Console.WriteLine($"hit before expiry: {cache.TryGet("answer", out int cached)} value {cached}");
            Thread.Sleep(250);
            Console.WriteLine($"hit after expiry: {cache.TryGet("answer", out _)}");
        }
        #endregion


    }

    private static void Swap<T>(ref T left, ref T right) => (left, right) = (right, left);

    private static T FindMax<T>(params T[] values) where T : IComparable<T>
    {
        T max = values[0];
        foreach (T value in values)
            if (value.CompareTo(max) > 0)
                max = value;
        return max;
    }

    private static T? GetDefault<T>() => default;
}

// ---- supporting types ----
// Q2: generic class with Add and Get.
public class Container<T>
{
    private readonly List<T> _items = new();
    public void Add(T item) => _items.Add(item);
    public T Get(int index) => _items[index];
    public int Count => _items.Count;
}

// Q3: multiple type parameters.
public class Pair<TKey, TValue>
{
    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }

    public TKey Key { get; }
    public TValue Value { get; }

    public override string ToString() => $"{Key} = {Value}";
}

// Q6: generic interface.
public interface IRepository<T>
{
    void Add(T item);
    T? FindById(int id);
    IReadOnlyList<T> All { get; }
}

public class Product : IComparable<Product>
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public override string ToString() => $"{Id}: {Name}";
    public int CompareTo(Product? other) => other is null ? 1 : Id.CompareTo(other.Id);
}

public class ProductRepository : IRepository<Product>
{
    private readonly List<Product> _products = new();
    public void Add(Product item) => _products.Add(item);
    public Product? FindById(int id) => _products.FirstOrDefault(p => p.Id == id);
    public IReadOnlyList<Product> All => _products;
}

// Q14: SafeList returns default instead of throwing.
public class SafeList<T>
{
    private readonly List<T> _items = new();
    public void Add(T item) => _items.Add(item);
    public T? GetOrDefault(int index) => index >= 0 && index < _items.Count ? _items[index] : default;
}

// Q18: static members on a generic type are per closed type.
public class Counter<T>
{
    public static int Created;
    public Counter() => Created++;
}

// Q19: inheriting from a generic class.
public class TypedContainer<T> : Container<T>
{
    public string Describe() => $"TypedContainer<{typeof(T).Name}> with {Count} item(s)";
}

// Q20: generic cache with expiration.
public class Cache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, (TValue Value, DateTime ExpiresAt)> _store = new();

    public void Add(TKey key, TValue value, TimeSpan ttl) =>
        _store[key] = (value, DateTime.UtcNow.Add(ttl));

    public bool TryGet(TKey key, out TValue? value)
    {
        if (_store.TryGetValue(key, out var entry) && entry.ExpiresAt > DateTime.UtcNow)
        {
            value = entry.Value;
            return true;
        }
        _store.Remove(key);
        value = default;
        return false;
    }

    public bool Contains(TKey key) => TryGet(key, out _);

    public bool Remove(TKey key) => _store.Remove(key);
}

// Q7-Q12: the constraint kinds, each in its own small generic type.
public class StructOnly<T> where T : struct { public T Value = default; }
public class ClassOnly<T> where T : class { public T? Value; }
public class NewableOnly<T> where T : new() { public T Create() => new(); }
public class InterfaceOnly<T> where T : IComparable<T> { public bool Less(T a, T b) => a.CompareTo(b) < 0; }
public class BaseClassOnly<T> where T : Product { public string NameOf(T item) => item.Name; }
public class MultiConstraint<T> where T : Product, IComparable<T>, new()
{
    public string Describe(T item) => $"{item.Name} ({item.CompareTo(item)} to itself)";
}
