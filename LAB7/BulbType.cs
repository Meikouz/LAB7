using System.Drawing;

namespace LAB7
{
    public class BulbType
    {
        public string Name { get; }
        public Color Color { get; }
        public int Size { get; }
        public string Shape { get; }

        public BulbType(string name, Color color, int size, string shape)
        {
            Name = name;
            Color = color;
            Size = size;
            Shape = shape;
        }

        public void Draw(Graphics g, int x, int y, bool isOn)
        {
            Color drawColor = isOn ? Color : Color.Gray;

            using (Brush brush = new SolidBrush(drawColor))
            {
                if (Shape == "Circle")
                {
                    g.FillEllipse(brush, x, y, Size, Size);
                }
                else if (Shape == "Square")
                {
                    g.FillRectangle(brush, x, y, Size, Size);
                }
                else
                {
                    Point[] triangle =
                    {
                        new Point(x + Size / 2, y),
                        new Point(x, y + Size),
                        new Point(x + Size, y + Size)
                    };
                    g.FillPolygon(brush, triangle);
                }
            }

            using (Pen pen = new Pen(Color.Black, 1))
            {
                if (Shape == "Circle")
                {
                    g.DrawEllipse(pen, x, y, Size, Size);
                }
                else if (Shape == "Square")
                {
                    g.DrawRectangle(pen, x, y, Size, Size);
                }
                else
                {
                    Point[] triangle =
                    {
                        new Point(x + Size / 2, y),
                        new Point(x, y + Size),
                        new Point(x + Size, y + Size)
                    };
                    g.DrawPolygon(pen, triangle);
                }
            }
        }
    }
}