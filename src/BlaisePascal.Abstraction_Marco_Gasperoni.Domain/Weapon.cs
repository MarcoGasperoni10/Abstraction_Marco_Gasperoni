using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Abstraction_Marco_Gasperoni.Domain
{
    public abstract class Weapon : IAttacker
    {
        public string Material { get; private set; }
        public virtual bool CanAttack
        {
            get
            {
                if (Durability > 0)
                    return true;
                else return false;
            }
        }
        public int Durability { get; protected set; }

        public Weapon(string material, int durability)
        {
            if (string.IsNullOrWhiteSpace(material))
                throw new ArgumentException("Error: Material mustn't be empty or blank.");
            Material = material;
            if (durability < 0)
                Durability = 0;
            else
                Durability = durability;
        }

        public abstract string DescribeAttack();

        public abstract int Attack();
    }
}
