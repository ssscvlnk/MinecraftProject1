namespace MinecraftProject1
{
    internal class Player
    {
        public string Name { get; set; }
        public int HP { get; set; } = 60;
        public int Attack { get; set; } = 7;
        public List<string> Inventory { get; set; } = new List<string>();
        public int Level { get; set; } = 1;
        public void ShowStats()
        {
            Console.WriteLine($"\nИгрок: {Name}");
            Console.WriteLine($"HP: {HP}");
            Console.WriteLine($"Урон: {Attack}");
            Console.WriteLine("Инвентарь: " + (Inventory.Count == 0 ? "пусто" : string.Join(", ", Inventory)));
        }
    }
}
