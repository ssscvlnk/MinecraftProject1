namespace MinecraftProject1
{
    internal class Events
    {
        private Random rnd = new Random();
        private string[] enemyNames = { "Зомби", "Скелет", "Крипер", "Паук", "Эндермен", "Слизень", "Страж" };
        private string[] traps = { "Падающие блоки", "Лава", "Взрыв Крипера" };
        public void NextEvent(Player player)
        {
            int variants = rnd.Next(3);

            if (variants == 0)
                EncounterEnemy(player);
            else if (variants == 1)
                Trap(player);
            else
                FindChest(player);
        }
        private void EncounterEnemy(Player player)
        {
            Enemy enemy = new Enemy
            {
                Name = enemyNames[rnd.Next(enemyNames.Length)],
                HP = rnd.Next(12, 20),
                Attack = rnd.Next(3, 6)
            };

            Fighting.Fight(player, enemy);
        }
        private void Trap(Player player)
        {
            string trap = traps[rnd.Next(traps.Length)];
            Console.WriteLine($"\nЛовушка! {trap}!");
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Прыжок");
            Console.WriteLine("2. Боковой шаг");
            Console.WriteLine("3. Стоять на месте");
            string choice = Console.ReadLine();
            int dmg = rnd.Next(4, 10);
            bool success = false;
            switch (choice)
            {
                case "1":
                    success = rnd.Next(100) < 70;
                    break;
                case "2":
                    success = rnd.Next(100) < 50;
                    break;
                case "3":
                    success = false;
                    break;
                default:
                    success = false;
                    break;
            }
            if (success)
            {
                Console.WriteLine("\nВы успешно увернулись от ловушки!");
            }
            else
            {
                if (choice == "1" || choice == "2")
                {
                    dmg = rnd.Next(2, 6);
                }
                player.HP -= dmg;
                Console.WriteLine($"\nНе удалось! Ловушка наносит {dmg} урона. Ваш HP: {player.HP}");
            }
        }
        private void FindChest(Player player)
        {
            Console.WriteLine("\nВы нашли сундук...");
            int variant = rnd.Next(4);
            switch (variant)
            {
                case 0:
                    Console.WriteLine("В сундуке зелье лечения!");
                    player.Inventory.Add("Зелье лечения");
                    break;
                case 1:
                    Console.WriteLine("В сундуке зелье силы! +3 урон");
                    player.Attack += 3;
                    break;
                default:
                    Console.WriteLine("Сундук пуст...");
                    break;
            }
        }
    }
}
