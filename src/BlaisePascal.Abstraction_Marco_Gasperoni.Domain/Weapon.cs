using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Abstraction_Marco_Gasperoni.Domain
{
    public abstract class Weapon : IAttacker
    {
        public string Material { get; private set; }

        public Weapon(string material)
        {
            if (string.IsNullOrWhiteSpace(material))
                throw new ArgumentException("Error: Material mustn't be empty or blank.");
            Material = material;
        }

        public abstract string Attack();
    }
}
