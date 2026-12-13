using System.Reflection.Metadata;

class Mob
{
    private string _name = "The idiot who coded this forgot to give this mob a name";
    private string _description = "The idiot who coded this forgot to give this mob a discription";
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
        _inventory.Add(item);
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
    
    public void grab(Item item)
    {
        AddToInventory(item);
    }

    public void printInventory()
    {
        foreach(Item item in GetInventory().GetItems()){
            Console.WriteLine(item.GetName());
        }
    }

    public int grabItem(Item grabItem)
    {

        foreach (Item item in GetCurrentRoom().GetItems())
        {
            if (item.GetName() == grabItem.GetName())
            {
                if (item.GetCanPickup())
                {
                    GetCurrentRoom().GetItems().Remove(grabItem);
                    GetInventory().Add(grabItem);
                    Console.WriteLine("You grab the " + grabItem.GetName());
                    return 1;
                }
                else
                {
                    Console.WriteLine("You cannot grab that " + grabItem.GetName());
                    return 0;
                }
            }
        }
        Console.WriteLine("You don't see a " + grabItem.GetName());
        return 0;
    }
    public int dropItem(Item dropItem)
    {
        foreach (Item item in GetInventory().GetItems())
        {
            if (item.GetName() == dropItem.GetName())
            {
                GetCurrentRoom().GetItems().Add(dropItem);
                GetInventory().GetItems().Remove(dropItem);
                Console.WriteLine("You drop the " + dropItem.GetName());
                return 1;
            }
        }
        Console.WriteLine("You don't see a " + dropItem.GetName());
        return 0;
    }
}

class Npc : Mob
{
    private bool _known = false;

    private string _npcName = "";

    List<List<string>> _dialog;


        public Npc(string name, string description, string npcName, List<List<string>> dialog)
    {
        SetName(name);
        SetDescription(description);
        _npcName = npcName;
        _dialog = dialog;
    }

   public void speak(Player player)
    {
        int index = 0;




        Console.WriteLine(GetName());
        while(_dialog.Count() > index)
        {
            Console.Write(index+1 + ") ");
            Console.WriteLine(_dialog[index][0]);
            index++;
        }
        
        Console.WriteLine(">");
        index = 0;
        if (int.TryParse(Console.ReadLine(), out int newKey) && newKey > 0 && _dialog.Count() >= newKey)
        {
            Console.WriteLine(_dialog[newKey-1][1]);
        }
        else
        {
            Console.WriteLine("Sorry, that is not a valid option");
        }
        //int newNum = Int32.Parse(newKey);
        //Console.WriteLine(_dialog[newNum-1][1]);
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
    public void SetNpcName(string name)
    {
        _npcName = name;
    }
}
