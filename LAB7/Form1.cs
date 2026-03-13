using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB7
{
    public partial class Form1 : Form
    {
        private readonly Garland garland = new Garland();
        private readonly BulbFactory bulbFactory = new BulbFactory();
        private readonly Timer timer = new Timer();
        private readonly Random random = new Random();

        private bool isEnabled = true;

        public Form1()
        {
            InitializeComponent();

            timer.Interval = 700;
            timer.Tick += Timer_Tick;
            timer.Start();

            GenerateGarland();
            UpdateInfo();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateGarland();
            UpdateInfo();
            Invalidate();
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            isEnabled = !isEnabled;

            if (!isEnabled)
            {
                foreach (var bulb in garland.Bulbs)
                {
                    bulb.IsOn = false;
                }
            }
            else
            {
                foreach (var bulb in garland.Bulbs)
                {
                    bulb.IsOn = true;
                }
            }

            Invalidate();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (isEnabled)
            {
                garland.ToggleAll();
            }

            Invalidate();
        }

        private void GenerateGarland()
        {
            garland.Clear();

            BulbType redCircle = bulbFactory.GetBulbType("Червона", Color.Red, 22, "Circle");
            BulbType blueSquare = bulbFactory.GetBulbType("Синя", Color.DeepSkyBlue, 22, "Square");
            BulbType yellowTriangle = bulbFactory.GetBulbType("Жовта", Color.Gold, 22, "Triangle");

            BulbType[] availableTypes = { redCircle, blueSquare, yellowTriangle };

            int startX = 50;
            int y = 180;
            int step = 60;

            for (int i = 0; i < 12; i++)
            {
                BulbType selectedType = availableTypes[random.Next(availableTypes.Length)];
                bool isOn = random.Next(2) == 0;

                garland.AddBulb(new GarlandBulb(startX + i * step, y, isOn, selectedType));
            }
        }

        private void UpdateInfo()
        {
            lblInfo.Text = $"Ламп у гірлянді: {garland.Bulbs.Count} | Унікальних типів лампочок: {bulbFactory.GetCreatedTypesCount()}";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            garland.Draw(e.Graphics);
        }
    }
}