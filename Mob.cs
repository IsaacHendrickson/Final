using System.Reflection.Metadata;

class Mob
{
    private string _name = "The idiot who coded this forgot to give this mob a name";
    private string _description = "The idiot who coded this forgot to give this mob a discription";
    public int health = 10;

    private Room? _currentRoom;
    private Inventory _inventory = new();

    public void SetCurrentRoom(Room room)
    {
        _currentRoom = room;
    }
    public Room GetCurrentRoom()
    {
        return _currentRoom;
    }

    public void SetInventory(Inventory inventory)
    {
        _inventory = inventory;
    }

    public void AddToInventory(Item item)
    {
        _inventory.add(item);
    }
    public Inventory GetInventory()
    {
        return _inventory;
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
}

class Player : Mob
{
    private bool _deepLook = false;

    public void SetDeepLook(bool set)
    {
        _deepLook = set;
    }

    public bool GetDeepLook()
    {
        return _deepLook;
    }
    public List<string> _dialogKeys = ["0"];

    
    public void grab(Item item)
    {
        AddToInventory(item);
        //inventory.add(item);
    }
    public List<string> GetDialogKeys()
    {
        return _dialogKeys;
    }

    public void printInventory()
    {
        foreach(Item item in GetInventory().GetItems()){
            Console.WriteLine(item.GetName());
        }
    }
}

class Npc : Mob
{
    private bool _known = false;

    private string _npcName = "";
    private Dictionary<string, List<string>> _prompts = [];
    private Dictionary<string, List<string>> _responses = [];

    public Npc(string name, string description, string npcName, Dictionary<string, List<string>> prompts, Dictionary<string, List<string>> responses)
    {
        SetName(name);
        SetDescription(description);
        _npcName = npcName;
        _prompts = prompts;
        _responses = responses;
    }

    public bool GetKnown()
    {
        return _known;
    }
    public void SetKnown(bool set)
    {
        _known = set;
    }
    public string GetNpcName()
    {
        return _npcName;
    }
    public void SetName(string name)
    {
        _npcName = name;
    }
    public Dictionary<string, List<string>> GetPrompts()
    {
        return _prompts;
    }
    public Dictionary<string, List<string>> GetResponses()
    {
        return _responses;
    }


}
