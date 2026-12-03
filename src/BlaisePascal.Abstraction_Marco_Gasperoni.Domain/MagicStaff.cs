using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Abstraction_Marco_Gasperoni.Domain
{
    public class MagicStaff : Weapon
    {
        public string Element { get; private set; }
        public int Mana { get; private set; }
        public override bool CanAttack
        {
            get
            {
                if (Durability > 0 && Mana >= 15)
                    return true;
                else return false;
            }
        }

        public MagicStaff(string material, string element, int durability) : base(material, durability)
        {
            if (string.IsNullOrWhiteSpace(element))
                throw new ArgumentException("Error: Element mustn't be empty or blank.");
            Element = element;
        }

        public override string DescribeAttack()
        {
            return $"{char.ToUpper(Element[0]) + Element.Substring(1)} spell thrown from {Material} staff, dealing {Attack()} damage!";
        }

        public override int Attack()
        {
            if (!CanAttack)
                return 0;

            if (Durability - 5 < 0)
                Durability = 0;
            else Durability -= 5;

            Mana -= 15;

            if (Element == "fire")
                return 40;
            else return 25;
        }
    }
}
