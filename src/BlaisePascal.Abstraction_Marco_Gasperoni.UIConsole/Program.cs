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
        int temp = 0;
        int tempDamage = 0;
        int totalDamage = 0;

        for (int i = 0; i < 3; i++)
        {
            foreach (IAttacker attacker in battleParty)
            {
                if (attacker.CanAttack) {
                    if (attacker is Warrior warrior)
                    {
                        Console.WriteLine(warrior.DescribeAttack());
                        temp = warrior.Attack();
                        tempDamage += temp;
                        totalDamage += temp;
                    }
                    else if (attacker is Weapon weapon)
                    {
                        if (weapon is Sword sword)
                        {
                            Console.WriteLine(sword.DescribeAttack());
                            temp = sword.Attack();
                            tempDamage += temp;
                            totalDamage += temp;
                        }
                        else if (weapon is MagicStaff magicStaff)
                        {
                            Console.WriteLine(magicStaff.DescribeAttack());
                            temp = magicStaff.Attack();
                            tempDamage += temp;
                            totalDamage += temp;
                        }
                    }
                } else
                    Console.WriteLine("Attacker is exhausted or broken and cannot be used.");
            }
            Console.WriteLine("Damage dealt this turn: " + tempDamage);
            tempDamage = 0;
        }
        Console.WriteLine("Total damage dealt: " + totalDamage);

        int brokenWeapons = 0;
        int warriors = 0;
        int totalStamina = 0;

        foreach (IAttacker attacker in battleParty)
        {
            if (attacker is Weapon weapon)
            {
                if (weapon.Durability == 0)
                    brokenWeapons += 1;
            }
            else if (attacker is Warrior warrior)
            {
                warriors += 1;
                totalStamina += warrior.Stamina;
            }            
        }

        Console.WriteLine($"{brokenWeapons} weapon broke during the fight.");

        if (warriors != 0)
        {
            Console.WriteLine($"The average remaining stamina of the {warriors} warriors is {totalStamina / warriors}");
        } else
            Console.WriteLine("There were no warriors in the battle party.");
    }
}