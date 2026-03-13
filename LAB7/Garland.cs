using LAB7;
using System.Collections.Generic;
using System.Drawing;

namespace LAB7
{
    public class Garland
    {
        private readonly List<GarlandBulb> bulbs = new List<GarlandBulb>();

        public IReadOnlyList<GarlandBulb> Bulbs => bulbs;

        public void AddBulb(GarlandBulb bulb)
        {
            bulbs.Add(bulb);
        }

        public void Clear()
        {
            bulbs.Clear();
        }

        public void Draw(Graphics g)
        {
            if (bulbs.Count > 1)
            {
                using (Pen wirePen = new Pen(Color.DarkGreen, 3))
                {
                    for (int i = 0; i < bulbs.Count - 1; i++)
                    {
                        int x1 = bulbs[i].X + 10;
                        int y1 = bulbs[i].Y + 10;
                        int x2 = bulbs[i + 1].X + 10;
                        int y2 = bulbs[i + 1].Y + 10;

                        g.DrawLine(wirePen, x1, y1, x2, y2);
                    }
                }
            }

            foreach (var bulb in bulbs)
            {
                bulb.Draw(g);
            }
        }

        public void ToggleAll()
        {
            foreach (var bulb in bulbs)
            {
                bulb.IsOn = !bulb.IsOn;
            }
        }
    }
}