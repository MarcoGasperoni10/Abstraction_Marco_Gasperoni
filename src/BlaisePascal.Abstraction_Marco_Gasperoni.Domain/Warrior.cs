using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Abstraction_Marco_Gasperoni.Domain
{
    public class Warrior : Character, IAttacker
    {
        public int Stamina { get; private set; }
        public virtual bool CanAttack
        {
            get {
                if (Stamina >= 20)
                    return true;
                else return false;
            }
        }

        public Warrior(string name, int level) : base(name, level)
        {
            Stamina = 100;
        }

        public override string Describe()
        {
            return $"Warrior: {Name} (Level {Level})";
        }

        public string DescribeAttack()
        {
            return $"{Name} charges the enemy with a melee attack, dealing {Attack()} damage!";
        }

        public virtual int Attack()
        {
            if (!CanAttack)
                return 0;

            Stamina -= 20;
            return Level * 8;
        }
    }
}
