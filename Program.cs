
using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
class Program
{


    static void enterRoom(Room? room, Player player)
    {
        if (room != null)
        {
            // if the player moves clear dialog
            if (player.GetCurrentRoom() != room)
            {
                player.GetDialogKeys().Clear();
            }
            player.SetCurrentRoom(room); //moves the player
            Console.WriteLine($"\n\n\nCurrent area: {room.GetDescription()} ({room.GetName()})"); //describes the room

            //prints all the directions the player can go
            Console.Write("\nYou can go");
            if (room.GetPaths()["east"] != null)
            {
                Console.Write($"\nEast ({room.GetPaths()["east"].GetDescription()})");
            }
            if (room.GetPaths()["west"] != null)
            {
                Console.Write($"\nWest ({room.GetPaths()["west"].GetDescription()})");
            }
            if (room.GetPaths()["south"] != null)
            {
                Console.Write($"\nSouth ({room.GetPaths()["south"].GetDescription()})");
            }
            if (room.GetPaths()["north"] != null)
            {
                Console.Write($"\nNorth ({room.GetPaths()["north"].GetDescription()})");
            }
            Console.WriteLine(" ");
            if (room.GetPaths()["north"] == null && 
                room.GetPaths()["south"] == null && 
                room.GetPaths()["east"] == null && 
                room.GetPaths()["west"] == null)
            {
                Console.WriteLine(" nowhere");
            }
            
            
            //checks if there are any visible items in the room
            foreach(Item item in room.GetItems())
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
            foreach(Item item in room.GetItems())
            {
                if (room.GetItems().Count > 0) //checks if there are any items in the room 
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
            foreach(Npc npc in room.GetNpcs())
            {
                if(room.GetNpcs().Count > 0)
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
    static int grabItem(Item grabItem, Player player)
    {

        foreach (Item item in player.GetCurrentRoom().GetItems())
        {
            if (item.GetName() == grabItem.GetName())
            {
                if (item.GetCanPickup())
                {
                    player.GetCurrentRoom().GetItems().Remove(grabItem);
                    player.GetInventory().add(grabItem);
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
    static int dropItem(Item dropItem, Player player)
    {
        foreach (Item item in player.GetInventory().GetItems())
        {
            if (item.GetName() == dropItem.GetName())
            {
                player.GetCurrentRoom().GetItems().Add(dropItem);
                player.GetInventory().GetItems().Remove(dropItem);
                Console.WriteLine("You drop the " + dropItem.GetName());
                return 1;
            }
        }
        Console.WriteLine("You don't see a " + dropItem.GetName());
        return 0;
    }
    static void speak(Player player, Npc npc)
    {
        int index = 0;
        //int newNum = Int32.Parse(newKey);
        //newNum++;
        //string newKeyAdded = newNum.ToString();
        //player.dialogKeys.Add(newKeyAdded);

        string dialogKeysCombined = string.Join("", player.GetDialogKeys());



        Console.WriteLine(string.Join(", ", player.GetDialogKeys()));
        Console.WriteLine(npc.GetName());
        while(npc.GetResponses().Count() > index)
        {
            Console.WriteLine(npc.GetPrompts()[dialogKeysCombined][index]);
            index++;
        }
        Console.WriteLine(">");
        string newKey = Console.ReadLine();
        int newNum = Int32.Parse(newKey);
        newNum++;
        newKey = newNum.ToString();
        player.GetDialogKeys().Add(newKey);
        // foreach(Dictionary<string><List<string>> prompt in List<string> npc.prompts)
        // {
        // Console.WriteLine(npc.prompts["0"][0]);
        // }
    }



    static void Main(){
        string input;
        string lowerWord;
        List<string> inputList = new List <string>();
        bool itemFound = false;

        Item potion = new(
          "Potion",
          "A small potion"  
        );

        Item coin = new(
            "Coin",
            "A gleaming coin"
        );

        Item sword = new(
        "Sword",
        "The Master Sword"
        );

        Chest goldChest = new(
            "Chest",
            "An old chest",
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
            new Dictionary<string, List<string>>
            {{"0", ["What's your name", "Who are you"]},{"1", ["What's yours player?", "And Who are you"]}},
            new Dictionary<string, List<string>>
            {{"1", ["Johnald, John for short"]},{"2", ["Im justa merchant"]}}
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
        //village.AddItem(merchant);
        path.AddItem(goldChest);
        path.AddItem(potion);

        Player player = new()
        {
        };
        player.SetCurrentRoom(village);

        player.AddToInventory(key);

        enterRoom(village, player);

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
            foreach(string word in input.Split(' '))
            {
                lowerWord = word.ToLower();
                inputList.Add(lowerWord);
            }

            //checks for inputs
            if      (inputList.Contains("go"))
            {   
                foreach(string item in inputList){
                    Console.Write(item + "  ");
                }
                if (inputList.Contains("east"))
                {
                    enterRoom(player.GetCurrentRoom().GetPaths()["east"], player);
                }
                else if (inputList.Contains("west"))
                {
                    enterRoom(player.GetCurrentRoom().GetPaths()["west"], player);
                }
                else if (inputList.Contains("south"))
                {
                    enterRoom(player.GetCurrentRoom().GetPaths()["south"], player);
                }
                else if (inputList.Contains("north"))
                {
                    enterRoom(player.GetCurrentRoom().GetPaths()["north"], player);
                }
            }
            else if (inputList.Contains("grab"))
            {
                //loops through all objects of class Item
                foreach(Item item in player.GetCurrentRoom().GetItems())
                {
                    //if the item is in the room
                    if (inputList.Contains(item.GetName().ToLower()))
                    {
                        grabItem(item, player);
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
                foreach(Item item in player.GetInventory().GetItems())
                {
                    if (inputList.Contains(item.GetName().ToLower()))
                    {
                        dropItem(item, player);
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
                if (inputList.Contains(key.GetName().ToLower())){ //if the player inputed "key"
                    if (player.GetInventory().GetItems().Contains(key)) //if the player has a key
                    {
                        //checks for each item the key can unlock
                        foreach(Chest item in key.GetCanUnlock())
                        {
                            if (inputList.Contains(item.GetName().ToLower())  //checks if the player inputed an unlockable item 
                            && player.GetCurrentRoom().GetItems().Contains(item)) //checks if the item is in the room
                            {
                                itemFound = true; //stops the failure message
                                item.unlock(player); //runs the unlock function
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
                enterRoom(player.GetCurrentRoom(), player);
            }
            else if (inputList.Contains("speak"))
            {
                
                speak(player, merchant);
                
            }
            else if (inputList.Contains("inventory"))
            {
                Console.WriteLine("Inventory:");
                foreach (Item item in player.GetInventory().GetItems())
                {
                    Console.Write(item.GetName() + ": " + item.GetDescription() + "\n");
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
                Console.WriteLine("      6: Exit, use to end the game :'(");
                

            
            }
            else if (input == "exit")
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
