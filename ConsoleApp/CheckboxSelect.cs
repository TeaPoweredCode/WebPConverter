namespace ConsoleApp
{
    public static class CheckboxSelect
    {
        private static ConsoleKey? KeyPress;
        private static int PointerIndex = -1;

        private static Dictionary<string,bool> Items = new Dictionary<string,bool>();

        private static void ClearSelectList()
        {
            Console.SetCursorPosition(0, Console.CursorTop - (Items.Count + 2));
            int currentLineCursor = Console.CursorTop;
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, currentLineCursor);
        }

        private static void Print(bool firstShow = false)
        {
            if (!firstShow)
                ClearSelectList();

            Console.WriteLine($"{(PointerIndex == -1 ? ">" : " ")} {(Items.Values.All(v => v) ? "Des" : "S")}elect all");
            for (int i = 0; i < Items.Count; i++)
                Console.WriteLine($"{(PointerIndex == i ? ">" : " ")} [{(Items.ElementAt(i).Value ? "*" : " ")}] {Items.ElementAt(i).Key}");

            Console.WriteLine($"{(PointerIndex == Items.Count ? ">" : " ")} Done");
        }

        public static Dictionary<string, bool>? Select(List<string> items)
        {
            Items = items.ToDictionary(item => item, item => false);
            Dictionary<int,string> selected = new Dictionary<int, string>();
            Print(true);
            while (true)
            {
                KeyPress = Console.KeyAvailable ? Console.ReadKey(true).Key : null;
                if (KeyPress == null) continue;
                
                switch (KeyPress)
                {
                    case ConsoleKey.Escape: return null;
                    case ConsoleKey.UpArrow: case ConsoleKey.W:
                        PointerIndex = Math.Max(PointerIndex - 1, -1);
                        break;
                    case ConsoleKey.DownArrow: case ConsoleKey.S:
                        PointerIndex = Math.Min(PointerIndex + 1, Items.Count);
                        break;
                    case ConsoleKey.PageUp:case ConsoleKey.Home:
                        PointerIndex = -1;
                        break;
                    case ConsoleKey.PageDown: case ConsoleKey.End:
                        PointerIndex = Items.Count;
                        break;
                    case ConsoleKey.Enter:
                        if(PointerIndex == -1)
                        {
                            bool allSelected = Items.Values.All(v => v);
                            foreach (KeyValuePair<string, bool> item in Items)
                                Items[item.Key] = !allSelected;
                        }
                        else if(PointerIndex == Items.Count())
                        {
                            return Items;
                        }
                        else
                        {
                            KeyValuePair<string, bool> item = Items.ElementAt(PointerIndex);
                            Items[item.Key] = !item.Value;
                        }
                        break;
                }
                Print();
            }
        }

    }
}
