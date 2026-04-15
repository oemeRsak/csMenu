namespace csMenu;

public class Menu
{
    
    private Dictionary<string, (string description, Action action)> _items 
        = new();

    public void Add(string key, string description, Action action)
    {
        _items[key] = (description, action);
    }

    public void Show()
    {
        foreach (var item in _items)
        {
            Console.WriteLine($"{item.Key}: {item.Value.description}");
        }
    }

    public void Run()
    {
        while (true)
        {
            Show();
            var input = Console.ReadLine();

            if (_items.TryGetValue(input, out var item))
                item.action();
            else
                Console.WriteLine("Invalid input");
        }
    }
}