class Inventory
{
    private List<Item> _items = [];

    public List<Item> GetItems()
    {
        return _items;
    }
    public void add(Item item)
    {
        _items.Add(item);
    }
}