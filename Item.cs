class Item
{
    private string _name = "The idiot who coded this forgot give a name to this item";
    private string _description = "The idiot who coded this forgot give a description to this item";
    private bool _canPickup = true;
    private bool _hidden = false;

    public Item(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public void SetName(string name)
    {
        _name = name;
    }

    public void SetDescription(string description)
    {
        _description = description;
    }

    public string GetName()
    {
        return _name;
    }
    public string GetDescription()
    {
        return _description;
    }
    public void SetCanPickup(bool yOrNo)
    {
        _canPickup = yOrNo;
    }
    public bool GetCanPickup()
    {
        return _canPickup;
    }
    public bool GetHidden()
    {
        return _hidden;
    }
    public void SetHidden(bool set)
    {
        _hidden = set;
    }
    public virtual void Describe()
    {

    }
}

class Key : Item
{
    private List<Item> _canUnlock = new List<Item>();

    public Key(string name, string description, List<Item> canUnlock) : base(name, description)
    {
        SetName(name);
        SetDescription(description);
        _canUnlock = canUnlock;
    }
    // public bool CanUnlock(Item item)
    // {
    //     //return true if item is in _canUnlock
    //     return true;
    // }
    public List<Item> GetCanUnlock()
    {
        return _canUnlock;
    }
    public void SetCanUnlock(List<Item> items)
    {
        _canUnlock = items;
    }
    public override void Describe()
    {
        Console.WriteLine("Can be used to open chests");
    }

}

class Chest : Item
{
    private string _unlockMessage = "The idiot who coded this forgot give this chest an unlocking description";
    private List<Item> _heldItems = [];

    public Chest(string name, string description, string unlockMessage, List<Item> heldItems) : base(name, description)
    {
        _unlockMessage = unlockMessage;
        _heldItems = heldItems;
    }

    //unlocking function
    public void Unlock(Player player)
    {
        Console.WriteLine(_unlockMessage);
        //gives the player all the items in the chest
        foreach (Item item in _heldItems)
        {
            player.GetInventory().GetItems().Add(item);
        }
        player.GetCurrentRoom().GetItems().Remove(this); //removes the chest from the room
    }
    public string GetUnlockMessage()
    {
        return _unlockMessage;
    }
    public List<Item> GetHeldItems()
    {
        return _heldItems;
    }
    public override void Describe()
    {
        Console.WriteLine("Can opened with a key");
    }

}



