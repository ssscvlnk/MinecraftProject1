namespace MinecraftProject1
{
    internal class Boss : Enemy
    {
        private Random rnd = new Random();
        public Boss()
        {
            Name = "Эндер-дракон";
            HP = 45;
            Attack = 8;
        }
        public void AttackPlayer(Player player)
        {
            if (rnd.Next(100) < 30)
            {
                Console.WriteLine($"{Name} промахнулся! Вы увернулись!");
                return;
            }
            int dmg = rnd.Next(Attack - 2, Attack + 3);
            player.HP -= dmg;
            if (rnd.Next(3) == 0)
            {
                Console.WriteLine($"{Name} телепортируется и атакует!");
                dmg += 3;
                player.HP -= 3;
            }
            Console.WriteLine($"{Name} ударил вас на {dmg} урона! Ваш HP: {player.HP}");
        }
    }
}
