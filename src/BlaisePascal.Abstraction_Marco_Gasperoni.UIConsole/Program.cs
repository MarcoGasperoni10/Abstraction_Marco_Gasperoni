using BlaisePascal.Abstraction_Marco_Gasperoni.Domain;

class Program
{
    static void Main(string[] args)
    {
        List<IAttacker> battleParty = new List<IAttacker> {
            new Sword("iron", 65, 100),
            new MagicStaff("wooden", "poison", 20),
            new Warrior("Pulga", 50),
            new MagicStaff("quartz", "fire", 5),
            new Sword("steel", 1000, 20),
            new Warrior("Andrea", 3) 
        };

        for (int i = 0; i < 4; i++)
        {
            foreach (IAttacker attacker in battleParty)
            {
                if (attacker.CanAttack) {
                    if (attacker is Warrior warrior)
                    {
                        Console.WriteLine(warrior.Describe());
                        Console.WriteLine(warrior.DescribeAttack());
                    } else if (attacker is Weapon weapon)
                    {
                        if (weapon is Sword sword)
                        {
                            Console.WriteLine($"Weapon is a {sword.Material} sword {sword.BladeLength} cm long.");
                            Console.WriteLine(sword.DescribeAttack());
                        }
                        else if (weapon is MagicStaff magicStaff)
                        {
                            Console.WriteLine($"Weapon is a {magicStaff.Material} staff of the {magicStaff.Element} element.");
                            Console.WriteLine(magicStaff.DescribeAttack());
                        }
                    }
                } else
                    Console.WriteLine("Attacker is exhausted or broken and cannot be used.");
            }
        }

        int brokenWeapons = 0;
        int warriors = 0;
        int totalStamina = 0;

        foreach (IAttacker attacker in battleParty)
        {
            if (attacker is Weapon weapon)
                if (weapon.Durability == 0)
                    brokenWeapons += 1;
            else if(attacker is Warrior warrior)
                {
                    warriors += 1;
                    totalStamina += warrior.Stamina;
                }            
        }

        Console.WriteLine($"{brokenWeapons} weapon broke during the fight.");

        if (warriors != 0)
        {
            Console.WriteLine($"The average remaining stamina of the warriors is {totalStamina / warriors}");
        } else
            Console.WriteLine("There were no warriors in the battle party.");
    }
}