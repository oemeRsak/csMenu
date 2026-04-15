namespace csMenu;

public class Menu
{
    
    private Dictionary<string, (string description, Action action)> _items 
        = new();

    public void Add(string key, string description, Action action)
    {
        _items[key] = (description, action);
    }
}