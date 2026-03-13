using LAB7;
using System.Collections.Generic;
using System.Drawing;

namespace LAB7
{
    public class BulbFactory
    {
        private readonly Dictionary<string, BulbType> bulbTypes = new Dictionary<string, BulbType>();

        public BulbType GetBulbType(string name, Color color, int size, string shape)
        {
            string key = $"{name}_{color.Name}_{size}_{shape}";

            if (!bulbTypes.ContainsKey(key))
            {
                bulbTypes[key] = new BulbType(name, color, size, shape);
            }

            return bulbTypes[key];
        }

        public int GetCreatedTypesCount()
        {
            return bulbTypes.Count;
        }
    }
}