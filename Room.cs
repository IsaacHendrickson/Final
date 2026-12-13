class Room
{
    private string _name = "The idiot who coded this forgot give a name to this room";
    private string _description = "The idiot who coded this forgot give a descrpition to this room";
    private Dictionary<string, Room?> _paths = new()
    {
        {"north", null},
        {"south", null},
        {"east", null},
        {"west", null}
    };
    private List<Item> _items = new List<Item>();
    private List<Npc> _npcs = [];

    public Room(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public void AddItem(Item item)
    {
        _items.Add(item);
    }

    public void AddNpc(Npc npc)
    {
        _npcs.Add(npc);
    }
    public List<Item> GetItems()
    {
        return _items;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetDescription()
    {
        return _description;
    }

    public void setPath(Room room, string dir)
    {
        _paths[dir] = room;
    }

    public Dictionary<string, Room?> GetPaths()
    {
        return _paths;
    }
    public List<Npc> GetNpcs()
    {
        return _npcs;
    }
}