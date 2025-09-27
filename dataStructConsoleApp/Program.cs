using dataStructClassLib;

Stack stack = new Stack();
Queue queue = new Queue();

bool programLoop = true;
string[] mainOptions = new string[]{"stack", "queue", "exit"};
int selected = 0;
while (programLoop)
{
    bool hasSelected = false;
    ConsoleKey didSelect;
    while (!hasSelected) {
        Console.Clear();
        Console.WriteLine("╔═════════╗");
        for (int optionIndex = 0; optionIndex < mainOptions.Length; optionIndex++)
        {
            if (optionIndex == selected)
                Console.WriteLine($"║ {optionIndex+1}. \x1b[;33m{mainOptions[optionIndex]}\x1b[0;m");
            else
                Console.WriteLine($"║ {optionIndex+1}. {mainOptions[optionIndex]}");
        }
        Console.WriteLine("╚═════════╝");
        didSelect = Console.ReadKey().Key;
        switch (didSelect)
        {
            case ConsoleKey.UpArrow:
                if (selected == 0)
                    continue;
                selected--;
                break;
            case ConsoleKey.DownArrow:
                if (selected == 2)
                    continue;
                selected++;
                break;
            case ConsoleKey.Enter:
                hasSelected = true;
                break;
        }
    }

    bool _ = true;
    while () {
        switch (selected)
        {
            case 0:
                break;
            case 1:
                break;
            case 2:
                programLoop = false;
                break;
        }
    }
}
