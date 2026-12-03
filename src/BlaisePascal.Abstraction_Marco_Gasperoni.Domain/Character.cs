using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Abstraction_Marco_Gasperoni.Domain
{
    public class Character
    {
        public string Name { get; private set; }
        public int Level { get; private set; }

        public Character(string name, int level)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Error: Name of character mustn't be empty or blank.");
            Name = name;
            Level = level;
        }

        public virtual string Describe()
        {
            return $"Character: {Name} (Level {Level})";
        }
    }
}
