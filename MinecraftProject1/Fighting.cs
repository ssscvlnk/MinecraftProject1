using System;
using System.Diagnostics;

namespace MinecraftProject1
{
    internal class Fighting
    {
        private static Random rnd = new Random();
        public static void Fight(Player player, Enemy enemy)
        {
            Console.WriteLine($"\nНа вас напал {enemy.Name}! HP: {enemy.HP}");
            while (enemy.HP > 0 && player.HP > 0)
            {
                Console.WriteLine("\nВаш ход:");
                Console.WriteLine("1. Атаковать");
                Console.WriteLine("2. Использовать зелье лечения (если есть) и атаковать");
                Console.WriteLine("3. Показать информацию об игроке");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        {
                            int dmg = rnd.Next(player.Attack - 1, player.Attack + 2);
                            enemy.HP -= dmg;
                            Console.WriteLine($"Вы ударили {enemy.Name} на {dmg} урона!");
                            if (enemy.HP <= 0)
                            {
                                Console.WriteLine($"{enemy.Name} повержен!");
                                return;
                            }
                            EnemyAttack(enemy, player);
                            break;
                        }
                    case "2":
                        if (player.Inventory.Contains("Зелье лечения"))
                        {
                            Console.WriteLine("Вы выпили зелье лечения и восстановили 10 HP!");
                            player.HP += 10;
                            player.Inventory.Remove("Зелье лечения");
                            int dmg = rnd.Next(player.Attack - 1, player.Attack + 2);
                            enemy.HP -= dmg;
                            Console.WriteLine($"Вы ударили {enemy.Name} на {dmg} урона!");
                            if (enemy.HP <= 0)
                            {
                                Console.WriteLine($"{enemy.Name} повержен!");
                                return;
                            }
                            EnemyAttack(enemy, player);
                        }
                        else Console.WriteLine("У вас нет зелья...");
                        break;
                    case "3":
                        player.ShowStats();
                        break;
                    default:
                        Console.WriteLine("Такого варианта нет");
                        break;
                }
            }
        }
        private static void EnemyAttack(Enemy enemy, Player player)
        {
            int dmg = rnd.Next(enemy.Attack - 1, enemy.Attack + 2);
            player.HP -= dmg;
            Console.WriteLine($"{enemy.Name} ударил вас на {dmg} урона! Ваш HP: {player.HP}");
        }
        public static void FightBoss(Player player, Boss boss)
        {
            Console.WriteLine($"\nНа вас напал босс: {boss.Name}! HP: {boss.HP}");
            while (boss.HP > 0 && player.HP > 0)
            {
                Console.WriteLine("\nВаш ход:");
                Console.WriteLine("1. Атаковать");
                Console.WriteLine("2. Использовать зелье лечения (если есть) и атаковать");
                Console.WriteLine("3. Показать информацию об игроке");
                string choice = Console.ReadLine();
                switch (choice) { 
                    case "1":
                        int dmg = rnd.Next(player.Attack - 1, player.Attack + 3);
                        boss.HP -= dmg;
                        Console.WriteLine($"Вы ударили {boss.Name} на {dmg} урона!");
                        if (boss.HP <= 0)
                        {
                            Console.WriteLine($"{boss.Name} повержен!");
                            break;
                        }
                        boss.AttackPlayer(player);
                        break;
                    case "2":
                        if (player.Inventory.Contains("Зелье лечения"))
                        {
                            Console.WriteLine("Вы выпили зелье лечения и восстановили 10 HP!");
                            player.HP += 10;
                            player.Inventory.Remove("Зелье лечения");
                            int dm = rnd.Next(player.Attack - 1, player.Attack + 3);
                            boss.HP -= dm;
                            Console.WriteLine($"Вы ударили {boss.Name} на {dm} урона!");
                            if (boss.HP <= 0)
                            {
                                Console.WriteLine($"{boss.Name} повержен!");
                                return;
                            }
                            boss.AttackPlayer(player);
                        }
                        else Console.WriteLine("У вас нет зелья...");
                        break;
                    case "3":
                        player.ShowStats();
                        break;
                    default:
                        Console.WriteLine("Такого варианта нет");
                        break;
                }
            }
        }
    }
}