namespace CartService.DAL.Models;

public class Cart(string key)
{
    private readonly List<CartItem> _items = [];

    public string Key { get; } = key;

    public IList<CartItem> GetItems() => _items.AsReadOnly();

    public void AddItem(CartItem item) => _items.Add(item);

    public void UpdateItem(CartItem item)
    {
        int index = _items.FindIndex(i => i.Id == item.Id);
        if (index < 0)
        {
            throw new KeyNotFoundException($"Cart item with id '{item.Id}' was not found in cart '{Key}'.");
        }

        _items[index] = item;
    }

    public bool RemoveItem(int itemId)
    {
        int index = _items.FindIndex(i => i.Id == itemId);
        if (index < 0)
        {
            return false;
        }

        _items.RemoveAt(index);
        return true;
    }
}
