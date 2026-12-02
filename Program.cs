class Program
{
    public static bool blockInput;

    static void Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.DarkGreen;

        Menu.HomeMenu();
    }

    //--------------------------COMMANDS

    public static void Wait4Input()
    {
        if (blockInput) return;

        Writer.SeparatorLine(0);
        Console.Write(">");
        string input = Console.ReadLine();

        PerformInput(input);

        Wait4Input();
    }

    public static void PerformInput(string input)
    {
        string command = Command.GetCommand(input);
        string[] prms = Command.GetParams(input);

        switch (Menu.openedMenu)
        {
            case MenuType.Home:
                HomeMenuCommands(command, prms);
                break;
            case MenuType.ReceiptEdit:
                EditRctMenuCommands(command, prms, Menu.openedReceipt);
                break;
            case MenuType.KeyEdit:
                EditKeyMenuCommands(command, prms, Menu.openedKey);
                break;
        }
    }

    static void HomeMenuCommands(string command, string[] prms)
    {
        switch (command)
        {
            case Vocabulary.CLOSE:
                Cls();
                return;

            case Vocabulary.CLEAR:
                Menu.HomeMenu();
                return;

            case Vocabulary.NEW:
                New(prms);
                break;

            case Vocabulary.DELETE:
                Del(prms);
                break;

            case Vocabulary.LIST:
                Lst(prms);
                break;

            case Vocabulary.OPEN:
                Opn(prms);
                break;

            case Vocabulary.SAVE:
                Sav(prms);
                break;

            case Vocabulary.LOAD:
                Lod(prms);
                break;

            case Vocabulary.KEY:
                KeyPerform(prms);
                break;

            case Vocabulary.HELP:
                Hlp();
                break;

            default:
                Writer.NewLine("ERROR: no command. Type HLP for a list of commands.");
                break;
        }
    }

    static void EditRctMenuCommands(string command, string[] prms, Receipt receipt)
    {
        switch (command)
        {
            case Vocabulary.CLOSE:
                Cls();
                break;

            case Vocabulary.CLEAR:
                Menu.ReceiptEditMenu(receipt);
                return;

            case Vocabulary.EXIT:
                Menu.HomeMenu();
                return;

            case Vocabulary.ADD:
                Add(receipt, prms);
                break;

            case Vocabulary.REMOVE:
                Rmv(receipt, prms);
                break;

            case Vocabulary.DISCOUNT:
                Dsc(receipt, prms);
                break;

            case Vocabulary.PAYER:
                Pyr(receipt, prms);
                break;

            case Vocabulary.SETTLED:
                Stl(receipt, prms);
                break;

            case Vocabulary.EDIT:
                Edt(receipt, prms);
                break;

            case Vocabulary.KEY:
                KeyPerform(prms);
                break;

            default:
                Writer.NewLine("ERROR: no command. Type HLP in HomeMenu for a list of commands.");
                break;
        }

        Menu.ReceiptEditMenu(receipt);
    }

    static void EditKeyMenuCommands(string command, string[] prms, Key key)
    {
        switch (command)
        {
            case Vocabulary.CLOSE:
                Cls();
                break;

            case Vocabulary.CLEAR:
                Menu.KeyEditMenu(key);
                return;

            case Vocabulary.EXIT:
                Menu.HomeMenu();
                return;

            case Vocabulary.ADD:
                Key_ADD(key, prms);
                break;

            case Vocabulary.REMOVE:
                Key_RMV(key, prms);
                break;

            case Vocabulary.MOVE:
                Key_MOV(key, prms);
                break;

            default:
                Writer.NewLine("ERROR: no command. Type HLP in HomeMenu for a list of commands.");
                break;
        }

        Menu.KeyEditMenu(key);
    }

    //--------------------------CONSOLE COMMANDS

    static bool CheckParamErrors(string[] prms, int limInf)
    {
        if (prms.Length < limInf)
        {
            Writer.NewLine("ERROR: not enough parameters.");
            return true;
        }
        return false;
    }
    static bool CheckParamErrors(string[] prms, int limInf, int limSup)
    {
        if (CheckParamErrors(prms, limInf))
        {
            return true;
        }

        if (prms.Length > limSup)
        {
            Writer.NewLine("ERROR: too many parameters.");
            return true;
        }
        return false;
    }

    //--------------------------------------------------------------------

    static void Cls()
    {
        Writer.NewLine("Do you want to save? y/n");
        string? answer = Console.ReadLine();

        if (answer != null)
        {
            if (answer == "y") Save.SaveAll("ONCLOSE");
        }

        Console.ResetColor();
        Environment.Exit(0);
    }

    static void New(string[] prms)
    {
        if (CheckParamErrors(prms, 2)) return;

        string[] names = prms.Skip(1).ToArray();
        bool[] temp;

        switch (prms[0])
        {
            case Vocabulary.USER:

                List<User> users = new();

                foreach (string name in names)
                {
                    users.Add(new User(name));
                }

                temp = UserList.Add(users.ToArray());

                break;

            case Vocabulary.RECEIPT:

                List<Receipt> rcts = new();

                foreach (string name in names)
                {
                    rcts.Add(new Receipt(name));
                }

                temp = ReceiptList.Add(rcts.ToArray());

                break;

            case Vocabulary.KEY:

                List<Key> keys = new();

                foreach (string name in names)
                {
                    keys.Add(new Key(name));
                }

                temp = KeyList.Add(keys.ToArray());

                break;

            default:
                Writer.NewLine("ERROR: unexisting parameters.");
                return;
        }

        for (int i = 0; i < temp.Length; i++)
        {
            if (temp[i])
            {
                Writer.NewLine(prms[0] + " " + names[i] + " successfully created.");
            }
            else
            {
                Writer.NewLine(prms[0] + " " + names[i] + " can't be created.");
            }
        }

    }

    static void Del(string[] prms)
    {
        if (CheckParamErrors(prms, 1, 2)) return;

        // se DEL ALL cancella tutti i dati
        if (prms.Length == 1)
        {
            if (prms[0] == Vocabulary.ALL)
            {
                Save.ClearAllData();
                Writer.NewLine("All data successfully removed.");
            }
            else
            {
                Writer.NewLine("ERROR: unexisting parameters.");
            }

            return;
        }

        string name = prms[1];

        switch (prms[0])
        {
            case Vocabulary.USER:
                //se è all
                if (name == Vocabulary.ALL)
                {
                    UserList.ClearList();
                    Writer.NewLine("All users successfully removed.");
                    break;
                }
            
                if (UserList.Remove(name))
                {
                    Writer.NewLine("User " + name + " successfully removed.");
                }
                else
                {
                    Writer.NewLine("User " + name + " doesn't exist.");
                }
                break;

            case Vocabulary.RECEIPT:
                //se è all
                if (name == Vocabulary.ALL)
                {
                    ReceiptList.ClearList();
                    Writer.NewLine("All receipts successfully removed.");
                    break;
                }

                if (ReceiptList.Remove(name))
                {
                    Writer.NewLine("Receipt " + name + " successfully removed.");
                }
                else
                {
                    Writer.NewLine("Receipt " + name + " doesn't exist.");
                }
                break;

            case Vocabulary.KEY:
                //se è all
                if (name == Vocabulary.ALL)
                {
                    KeyList.ClearList();
                    Writer.NewLine("All keys successfully removed.");
                    break;
                }

                if (KeyList.Remove(name))
                {
                    Writer.NewLine("Key " + name + " successfully removed.");
                }
                else
                {
                    Writer.NewLine("Key " + name + " doesn't exist.");
                }
                break;

            default:
                Writer.NewLine("ERROR: unexisting parameters.");
                break;
        }
    }

    static void Lst(string[] prms)
    {
        if (CheckParamErrors(prms, 1, 2)) return;

        string type = prms[0];
        string type2 = Vocabulary.ALL;

        if (prms.Length == 2)
        {
            type2 = prms[1];
        }

        switch (type)
        {
            case Vocabulary.USER:
                Writer.NewLine(UserList.Show());
                break;

            case Vocabulary.RECEIPT:
                Writer.NewLine(ReceiptList.Show());
                break;

            case Vocabulary.KEY:
                Writer.NewLine(KeyList.Show());
                break;
            
            case Vocabulary.SAVE:
                Writer.NewLine(Save.GetSaveList(type2));
                break;

            case Vocabulary.LOAD:
                Writer.NewLine(Save.GetSaveList(type2));
                break;

            default:
                Writer.NewLine("ERROR: unexisting parameters.");
                break;
        }
    }

    static void Opn(string[] prms)
    {
        if (CheckParamErrors(prms, 1, 2)) return;

        string name;
        string type;

        if (prms.Length == 1)
        {
            name = prms[0];
            type = Vocabulary.RECEIPT;
        }
        else
        {
            type = prms[0];
            name = prms[1];
        }


        switch (type)
        {
            case Vocabulary.USER:

                User user = UserList.GetElement(name);

                //check if user exist
                if (user == null)
                {
                    Writer.NewLine("User " + name + " doesn't exist.");
                    return;
                }

                Writer.NewLine(user.Show());
                break;

            case Vocabulary.RECEIPT:

                Receipt receipt = ReceiptList.GetElement(name);

                //check if receipt exist
                if (receipt == null)
                {
                    Writer.NewLine("Receipt " + name + " doesn't exist.");
                    return;
                }

                Menu.ReceiptEditMenu(receipt);
                break;

            case Vocabulary.KEY:

                Key key = KeyList.GetElement(name);

                //check if key exist
                if (key == null)
                {
                    Writer.NewLine("Key " + name + " doesn't exist.");
                    return;
                }

                Menu.KeyEditMenu(key);
                break;

            default:
                Writer.NewLine("ERROR: unexisting parameters.");
                break;
        }
    }

    static void Sav(string[] prms)
    {
        if (CheckParamErrors(prms, 1, 2)) return;

        string type;
        string name;

        if (prms.Length == 1)
        {
            type = Vocabulary.ALL;
            name = prms[0];
        }
        else
        {
            type = prms[0];
            name = prms[1];
        }

        switch (type)
        {
            case Vocabulary.USER:
                break;

            case Vocabulary.RECEIPT:
                Receipt receipt = ReceiptList.GetElement(name);
                if (receipt != null)
                {
                    if (Save.SaveReceipt(receipt))
                    {
                        Writer.NewLine($"Saved successfully in <<{Vocabulary.RECEIPTDIR}/{name}.txt>>!");
                    }
                    else
                    {
                        Writer.NewLine("Save error!");
                    }
                }
                else
                {
                    Writer.NewLine("ERROR: this receipt doesn't exist!");
                }
                break;
            
            case Vocabulary.KEY:
                Key key = KeyList.GetElement(name);
                if (key != null)
                {
                    if (Save.SaveKey(key))
                    {
                        Writer.NewLine($"Saved successfully in <<{Vocabulary.KEYDIR}/{name}.txt>>!");
                    }
                    else
                    {
                        Writer.NewLine("Save error!");
                    }
                }
                else
                {
                    Writer.NewLine("ERROR: this key doesn't exist!");
                }
                break;
            
            case Vocabulary.ALL:
                if (Save.SaveAll(name))
                {
                    Writer.NewLine($"Saved successfully in <<{Vocabulary.SAVEDIR}/{name}.txt>>!");
                }
                else
                {
                    Writer.NewLine("Save error!");
                }
                break;

            default:
                Writer.NewLine("ERROR: unexisting parameters.");
                break;
        }
    }

    static void Lod(string[] prms)
    {
        if (CheckParamErrors(prms, 1, 2)) return;

        string type;
        string name;

        if (prms.Length == 1)
        {
            type = Vocabulary.ALL;
            name = prms[0];
        }
        else
        {
            type = prms[0];
            name = prms[1];
        }

        if (Save.DoLoad(type, name))
        {
            Writer.SeparatorLine(0);
            Writer.NewLine("<<" + name + ".txt>> loaded successfully!");
        }
        else
        {
            Writer.NewLine("Load error!");
        }
    }

    static void KeyPerform(string[] prms)
    {
        if (CheckParamErrors(prms, 1, 2)) return;

        string name = prms[0];

        int rep = 1;
        if (prms.Length == 2) int.TryParse(prms[1], out rep);

        blockInput = true;

        for (int i = 0; i < rep; i++)
        {
            foreach (string line in KeyList.GetElement(name).GetCommands())
            {
                PerformInput(line);
            }
        }

        blockInput = false;
    }

    static void Hlp()
    {
        Writer.NewLine("", false);

        Writer.NewLine("HOME MENU - COMMANDS:");
        Writer.NewLine("|" + Vocabulary.NEW + " [type] [name] - Create a new obj of type");
        Writer.NewLine("|" + Vocabulary.DELETE + " [type] [name] - Delete a created obj of type");
        Writer.NewLine("|" + Vocabulary.OPEN + " [type] [name] - Open the type by name");
        Writer.NewLine("|" + Vocabulary.LIST + " [type] - Show a list of all created obj of type");
        Writer.NewLine("|" + Vocabulary.SAVE + " [name] - Save all in a file");
        Writer.NewLine("|" + Vocabulary.LOAD + " [name] - Load a save file");
        Writer.NewLine("|" + Vocabulary.KEY + " [name] - Perform a key macro");
        Writer.NewLine("|" + Vocabulary.CLEAR + " - Clear the console outputs");
        Writer.NewLine("|" + Vocabulary.CLOSE + " - Close the application");
        Writer.NewLine("|" + Vocabulary.HELP + " - List all commands.");

        Writer.NewLine("", false);

        Writer.NewLine("RECEIPT EDIT MENU - COMMANDS:");
        Writer.NewLine("|" + Vocabulary.ADD + " [amount] [users] - Add an entry of amount to user");
        Writer.NewLine("|" + Vocabulary.REMOVE + " [entry] - Remove the entry");
        Writer.NewLine("|" + Vocabulary.DISCOUNT + " [amount] [entry] - Add a discount to the entry of amount");
        Writer.NewLine("|" + Vocabulary.EDIT + " [entry] [amount] [users] - Add a discount to the entry of amount");
        Writer.NewLine("|" + Vocabulary.PAYER + " [user] - Register the user who payed for the receipt");
        Writer.NewLine("|" + Vocabulary.SETTLED + " [user] - Register who settled the payment");
        Writer.NewLine("|" + Vocabulary.EXIT + " - Return to the HomeMenu");
        Writer.NewLine("|" + Vocabulary.CLOSE + " - Close the application");

        Writer.NewLine("", false);

        Writer.NewLine("KEY EDIT MENU - COMMANDS:");
        Writer.NewLine("|" + Vocabulary.ADD + " [amount] [users] - Add a line to the key macro");
        Writer.NewLine("|" + Vocabulary.REMOVE + " [entry] - Remove the line");
        Writer.NewLine("|" + Vocabulary.MOVE + " [entry1] [entry2] - Move entry1 to entry2 position");
    }


    static void Add(Receipt receipt, string[] prms)
    {
        if (CheckParamErrors(prms, 2)) return;

        prms[0] = prms[0].Replace('.', ',');
        float amount;
        float.TryParse(prms[0], out amount);
        if (amount == 0) return;

        List<string> users = new();

        //se il secondo parametro è "ALL"
        if (prms[1] == Vocabulary.ALL)
        {
            users = UserList.GetAllNames();
        }

        //se il secondo parametro non è "ALL"
        else
        {
            //salta il primo parametro che è il prezzo
            string[] nameParams = prms.Skip(1).ToArray();

            //per ogni parametro user
            foreach (string userName in nameParams)
            {
                //se esiste aggiungilo
                if (!UserList.Contain(userName)) continue;
                users.Add(userName);
            }
        }
        
        if (users.Count <= 0) return;

        Entry entry = new Entry(amount, users);

        receipt.Add(entry);
    }

    static void Rmv(Receipt receipt, string[] prms)
    {
        if (CheckParamErrors(prms, 1, 1)) return;

        int i = int.Parse(prms[0]);

        if (i >= receipt.GetEntries().Count) return;

        receipt.Remove(receipt.GetEntries()[i]);
    }

    static void Dsc(Receipt receipt, string[] prms)
    {
        if (CheckParamErrors(prms, 1, 2)) return;

        //se non ci sono righe, ritorna
        if (receipt.GetEntries().Count <= 0) return;

        //registra il valore
        prms[0] = prms[0].Replace('.', ',');
        float amount;
        float.TryParse(prms[0], out amount);

        //registra a chi si riferisce, se non c'è parametro consideralo all'ultimo
        int i;

        if (prms.Length == 1)
        {
            i = receipt.GetEntries().Count -1;
        }
        else
        {
            if (prms[1] == Vocabulary.ALL)
            {
                i = -1;
            }
            else if (prms[1] == "NDS")
            {
                i = -2;
            }
            else
            {
                int.TryParse(prms[1], out i);

                if (i >= receipt.GetEntries().Count) return;
            }
        }

        //applica lo sconto
        if (i < 0)
        {
            if (i == -1)
            {
                receipt.SetTotalDiscount(amount);
            }
            if (i == -2)
            {
                receipt.SetTotalDiscount(amount);
            }
        }
        else
        {
            receipt.GetEntries()[i].SetDiscount(Math.Abs(amount));
        }
    }

    static void Pyr(Receipt receipt, string[] prms)
    {
        if (CheckParamErrors(prms, 1, 1)) return;
        
        string name = prms[0];

        if (!UserList.Contain(name)) return;

        receipt.SetPayer(name);
    }

    static void Stl(Receipt receipt, string[] prms)
    {
        if (CheckParamErrors(prms, 1)) return;

        string[] names = prms;

        foreach (string name in names)
        {
            if (name == Vocabulary.ALL)
            {
                foreach (string user in receipt.GetAllUsers())
                {
                    receipt.AddSettledUser(user);
                }
                return;
            }

            if (!UserList.Contain(name)) continue;

            if (receipt.HasSettled(name))
            {
                receipt.RemoveSettledUser(name);
            }
            else
            {
                receipt.AddSettledUser(name);
            }
        }
    }

    static void Edt(Receipt receipt, string[] prms)
    {
        if (CheckParamErrors(prms, 2)) return;

        //se non ci sono righe, ritorna
        if (receipt.GetEntries().Count <= 0) return;

        //definisci l'entry
        if (!int.TryParse(prms[0], out int entryNum)) return;

        Entry entry = receipt.GetEntry(entryNum);

        prms[1] = prms[1].Replace('.', ',');

        int prmsToSkip = 1;

        //definisci il valore se lo è
        if (float.TryParse(prms[1], out float value))
        {
            entry.SetAmount(value);
            prmsToSkip = 2;
        }

        //salta il primo parametro che è il valore
        entry.ChangeUsers(prms.Skip(prmsToSkip).ToList());
    }


    static void Key_ADD(Key key, string[] prms)
    {
        string line = String.Join(' ', prms);
        key.AddCommand(line);
    }

    static void Key_RMV(Key key, string[] prms)
    {
        if (CheckParamErrors(prms, 1, 1)) return;

        if (!int.TryParse(prms[0], out int index)) return;

        key.RemoveCommand(index);
    }

    static void Key_MOV(Key key, string[] prms)
    {
        if (CheckParamErrors(prms, 2, 2)) return;

        if (!int.TryParse(prms[0], out int firstIndex)) return;
        if (!int.TryParse(prms[1], out int secondIndex)) return;

        key.MoveCommand(firstIndex, secondIndex);
    }
}