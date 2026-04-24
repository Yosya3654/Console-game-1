using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Runtime.CompilerServices;

public class Properties
{
    public class Monster
    {
        public string name = "Монстр";
        public int health = 100;
        public int damage = 40;
    }
    public class Hero
    {
        public string name = "Герой";
        public int health = 200;
        public int damage = 15;
    }
    public void Attack(Hero hero, Monster monster)
    {
        Console.WriteLine("Здоровье монстра: " + monster.health + "\nЗдоровье героя: " + hero.health);
        if (hero.health > 0 && monster.health > 0) 
        {
            monster.health -= hero.damage;
            hero.health -= monster.damage;
            Attack(hero, monster);
        }
        else
        {
            string winner = "NPC";
            if(hero.health <= 0)
            {
                winner = monster.name;
            }
            if (monster.health <= 0)
            {
                winner = hero.name;
            }
            Console.WriteLine("Победитель: " + winner);
            return;
        }
    }
}
class Game
{
    static void Main(string[] args)
    {
        Properties properties = new Properties();
        Properties.Hero hero = new Properties.Hero();
        Properties.Monster monster = new Properties.Monster();

        properties.Attack(hero, monster);
    }
}