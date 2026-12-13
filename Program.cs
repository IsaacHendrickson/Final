using System.Collections.Specialized;
using System.Runtime.Intrinsics.X86;

class Program
{
    static void Main()
    {
        string input;
        string lowerWord;
        List<string> inputList = new List<string>();
        bool itemFound = false;

        Item potion = new(
          "Potion",
          "A small Potion"
        );

        Item coin = new(
            "Coin",
            "A gleaming Coin"
        );

        Item sword = new(
        "Sword",
        "The Master Sword"
        );

        Chest goldChest = new(
            "Chest",
            "An old Chest",
            "You unlock the chest and grab the gleaming coin inside",
            [coin]
        );
        goldChest.SetHidden(true);
        goldChest.SetCanPickup(false);


        Chest chest2 = new(
            "Chest",
            "An old chest",
            "You unlock the chest and grab the gleaming potion inside",
            [potion]
            );

        Key key = new(
            "Key",
            "A shiny key",
            [goldChest, chest2]
        );

        Npc merchant = new(
            "shopkeeper",
            "An old Shopkeeper",
            "John",
            [["What's your name", "Johnald, John for short"], ["Who are you", "Im justa merchant"]]

        );

        Room nullRoom = new Room("", "");

        Room village = new Room("Village", "A small village");
        Room path = new Room("Path", "A small path");
        Room well = new Room("Well", "An abandoned well");
        Room hiddenPath = new Room("Hidden Path", "An abandoned path");

        village.setPath(path, "east");
        path.setPath(village, "west");
        path.setPath(well, "south");
        well.setPath(path, "north");

        well.AddItem(key);
        village.AddItem(chest2);
        village.AddNpc(merchant);
        path.AddItem(goldChest);
        path.AddItem(potion);

        Player player = new()
        {
        };
        player.SetCurrentRoom(village);

        village.enterRoom(player);

        //main game loop
        while (1 == 1)
        {

            input = Console.ReadLine() ?? "";  //get user input (if it is null set equal to "")
            //if input is empty skip to next input
            if (input == "")
            {
                continue;
            }
            Console.WriteLine(" ");

            //finds all words in the input and adds them to commands
            foreach (string word in input.Split(' '))
            {
                lowerWord = word.ToLower();
                inputList.Add(lowerWord);
            }

            //checks for inputs
            if (inputList.Contains("go"))
            {
                foreach (string item in inputList)
                {
                    Console.Write(item + "  ");
                }
                if (inputList.Contains("east"))
                {
                    player.GetCurrentRoom().GetPaths()["east"].enterRoom(player);
                }
                else if (inputList.Contains("west"))
                {
                    player.GetCurrentRoom().GetPaths()["west"].enterRoom(player);
                }
                else if (inputList.Contains("south"))
                {
                    player.GetCurrentRoom().GetPaths()["south"].enterRoom(player);
                }
                else if (inputList.Contains("north"))
                {
                    player.GetCurrentRoom().GetPaths()["north"].enterRoom(player);
                }
            }
            else if (inputList.Contains("grab"))
            {
                //loops through all objects of class Item
                foreach (Item item in player.GetCurrentRoom().GetItems())
                {
                    //if the item is in the room
                    if (inputList.Contains(item.GetName().ToLower()))
                    {
                        player.grabItem(item);
                        itemFound = true; //stops failure message
                        break;
                    }
                }
                //runs if the item is not in the room
                if (!itemFound)
                {
                    Console.WriteLine("You can't grab that");
                }
            }
            else if (inputList.Contains("drop"))
            {
                foreach (Item item in player.GetInventory().GetItems())
                {
                    if (inputList.Contains(item.GetName().ToLower()))
                    {
                        player.dropItem(item);
                        itemFound = true; //stops the failure message
                        break;
                    }
                }
                if (!itemFound)
                {
                    Console.WriteLine("You can't drop that");
                }
            }
            else if (inputList.Contains("use"))
            //key
            {
                if (inputList.Contains(key.GetName().ToLower()))
                { //if the player inputed "key"
                    if (player.GetInventory().GetItems().Contains(key)) //if the player has a key
                    {
                        //checks for each item the key can unlock
                        foreach (Chest item in key.GetCanUnlock())
                        {
                            if (inputList.Contains(item.GetName().ToLower())  //checks if the player inputed an unlockable item 
                            && player.GetCurrentRoom().GetItems().Contains(item)) //checks if the item is in the room
                            {
                                itemFound = true; //stops the failure message
                                item.Unlock(player); //runs the unlock function
                            }
                        }
                        //runs if the item is not found
                        if (!itemFound)
                        {
                            Console.WriteLine("You can't unlock that");
                        }
                    }
                    else
                    {
                        Console.WriteLine("You don't have a key"); //if the player does not have a key
                    }
                }
                else
                {
                    Console.WriteLine("You cannot use that"); //if the player did not input a usable item
                }
            }
            else if (inputList.Contains("look"))
            {
                player.SetDeepLook(true);
                player.GetCurrentRoom().enterRoom(player);
            }
            else if (inputList.Contains("speak"))
            {
                //for each npc in the room if the player inupted that npc's name speak
                foreach (Npc npc in player.GetCurrentRoom().GetNpcs())
                {
                    if (inputList.Contains(npc.GetName().ToLower()) || inputList.Contains(npc.GetNpcName().ToLower()))
                    {
                        npc.speak(player);
                    }
                }

            }
            else if (inputList.Contains("inventory"))
            {
                Console.WriteLine("Inventory:");
                foreach (Item item in player.GetInventory().GetItems())
                {
                    Console.Write(item.GetName() + ": " + item.GetDescription() + ", ");
                    item.Describe();
                }
                Console.WriteLine("");
            }
            else if (inputList.Contains("help"))
            {
                Console.WriteLine("Help Menu:");
                Console.WriteLine("     You may use can words in your commands that you wish");
                Console.WriteLine("         any words that are not valid will be ignored");
                Console.WriteLine("     Commands are not case sensitive");

                Console.WriteLine("\n   Valid Commands:");
                Console.WriteLine("      1: Go, use with north, south, east, or west to move");
                Console.WriteLine("      2: Grab, use with an item name to grab it");
                Console.WriteLine("      3: Drop, use with an item name to drop it");
                Console.WriteLine("      4: Look, use to remind yourself what is in the room");
                Console.WriteLine("          you may notice something that you didn't before");
                Console.WriteLine("      5: Use, use with an item to use the item");
                Console.WriteLine("          if the item is meant to be used on an object (like a key)");
                Console.WriteLine("          then make sure to add that object to the command as well");
                Console.WriteLine("      6: Speak, Use to speak with an Npc make sure to specify");
                Console.WriteLine("          which NPC you would like to talk to");
                Console.WriteLine("      7: Exit, use to end the game :'(");
            }

            else if (input.ToLower() == "exit")
            {
                break;
            }
            else //if no valid input was detected
            {
                Console.WriteLine("Sorry you can't do that");
            }

            //resets vars and lists for the next iteration
            itemFound = false;
            inputList.Clear();
        }
    }
}
