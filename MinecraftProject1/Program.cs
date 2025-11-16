namespace MinecraftProject1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите имя героя: ");
            Player player = new Player { Name = Console.ReadLine() };
            Console.Clear();
            player.ShowStats();
            Console.WriteLine($"Добро пожаловать, {player.Name}! Погружаемся в шахты Minecraft...\n");
            Events eventManager = new Events();
            for (int level = 1; level <= 10; level++)
            {
                Console.WriteLine($"\n=== Уровень {level} ===");

                if (level < 10)
                    eventManager.NextEvent(player);
                else
                {
                    Console.WriteLine("\nВы набрели крепость! Прыгаем в портал и отправляемся в Край... ");
                    Boss boss = new Boss();
                    Fighting.FightBoss(player, boss);
                }

                if (player.HP <= 0) break;
            }

            if (player.HP > 0)
                Console.WriteLine("\nВы победили Эндер-дракона и завершили игру Minecraft! Победа!");
            else
                Console.WriteLine("\nВы погибли...");

            Console.WriteLine("Игра окончена.");
        }
    }
}
