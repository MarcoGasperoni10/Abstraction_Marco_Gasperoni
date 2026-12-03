using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Abstraction_Marco_Gasperoni.Domain
{
    public class Warrior : Character, IAttacker
    {
        public Warrior(string name, int level) : base(name, level) { }

        public override string Describe()
        {
            return $"Warrior: {Name} (Level {Level})";
        }

        public string Attack()
        {
            return $"{Name} charges the enemy with a melee attack!";
        }
    }
}
