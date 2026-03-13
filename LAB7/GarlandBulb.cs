using LAB7;
using System.Drawing;

namespace LAB7
{
    public class GarlandBulb
    {
        public int X { get; }
        public int Y { get; }
        public bool IsOn { get; set; }
        public BulbType Type { get; }

        public GarlandBulb(int x, int y, bool isOn, BulbType type)
        {
            X = x;
            Y = y;
            IsOn = isOn;
            Type = type;
        }

        public void Draw(Graphics g)
        {
            Type.Draw(g, X, Y, IsOn);
        }
    }
}