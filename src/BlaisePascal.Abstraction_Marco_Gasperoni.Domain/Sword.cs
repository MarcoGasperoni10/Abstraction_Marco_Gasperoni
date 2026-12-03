using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Abstraction_Marco_Gasperoni.Domain
{
    public class Sword : Weapon
    {
        public int BladeLength { get; private set; }

        public Sword(string material, int bladeLength, int durability) : base(material, durability)
        {
            if (bladeLength <= 0)
                throw new ArgumentException("Error: Blade length must be greater than zero.");
            BladeLength = bladeLength;
        }

        public override string DescribeAttack()
        {
            return $"Slash from {Material} sword {BladeLength} cm long, dealing {Attack()} damage!";
        }

        public override int Attack()
        {
            if (!CanAttack)
                return 0;

            if (Durability - 10 < 0)
                Durability = 0;
            else Durability -= 10;

            return (BladeLength / 10) * 5;
        }
    }
}
