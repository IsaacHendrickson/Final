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


    public void enterRoom(Player player)
    {
        if (this != null)
        {
            // if the player moves clear dialog
            // if (player.GetCurrentRoom() != room)
            // {
            //     player.GetDialogKeys().Clear();
            // }
            player.SetCurrentRoom(this); //moves the player
            Console.WriteLine($"\n\n\nCurrent area: {GetDescription()} ({GetName()})"); //describes the room

            //prints all the directions the player can go
            Console.Write("\nYou can go:");
            if (GetPaths()["east"] != null)
            {
                Console.Write($"\nEast ({GetPaths()["east"].GetDescription()})");
            }
            if (GetPaths()["west"] != null)
            {
                Console.Write($"\nWest ({GetPaths()["west"].GetDescription()})");
            }
            if (GetPaths()["south"] != null)
            {
                Console.Write($"\nSouth ({GetPaths()["south"].GetDescription()})");
            }
            if (GetPaths()["north"] != null)
            {
                Console.Write($"\nNorth ({GetPaths()["north"].GetDescription()})");
            }
            Console.WriteLine(" ");
            if (GetPaths()["north"] == null && 
                GetPaths()["south"] == null && 
                GetPaths()["east"] == null && 
                GetPaths()["west"] == null)
            {
                Console.WriteLine(" nowhere");
            }
            
            
            //checks if there are any visible items in the room
            foreach(Item item in GetItems())
            {
                if (!item.GetHidden())
                {
                    Console.WriteLine("\nYou see");
                    break;
                }
                else if (player.GetDeepLook())
                {
                    Console.WriteLine("\nAs you peer closer you see");
                    break;
                }
            }

            //prints all visable items in the room
            foreach(Item item in GetItems())
            {
                if (GetItems().Count > 0) //checks if there are any items in the room 
                {
                    if (!item.GetHidden()) //prints only if the item is not hidden or the player is looking
                    {
                        Console.WriteLine(item.GetDescription());                        
                    }else if (player.GetDeepLook()) //if the item is hidden and the player is looking deeply
                    {
                        Console.WriteLine(item.GetDescription());                        
                        item.SetHidden(false);//unhides the item
                    }
                }
            }
            foreach(Npc npc in GetNpcs())
            {
                if(GetNpcs().Count > 0)
                {
                    Console.WriteLine("\nThere is");
                    if (npc.GetKnown())
                    {
                        Console.WriteLine(npc.GetName());
                    }
                    else
                    {
                        Console.WriteLine(npc.GetDescription());
                    }
                }
            }
        }
        else //if room == null
        {
            Console.WriteLine("There is no path that way");
        }
        player.SetDeepLook(false); //resets the var for next iteration
    }
}