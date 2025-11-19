using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;

namespace Screenie
{
    public partial class frmScSaver : Form
    {
        List<Image> BGImages = new List<Image>();
        List<BritPic> BrtPics = new List<BritPic>();
        Random rand = new Random();

        class BritPic
        {
            public int PicNum;
            public float X;
            public float Y;
            public float Speed;
        }

        public frmScSaver()
        {
            InitializeComponent();
        }

        private void frmScSaver_KeyDown(object sender, KeyEventArgs e)
        {
            Close();
        }

        private void frmScSaver_Load(object sender, EventArgs e)
        {
            string[] images = System.IO.Directory.GetFiles("pics");

            
            foreach (string image in images)
            {
                BGImages.Add(new Bitmap(image));
            }

            
            for (int i = 0; i < 50; ++i)
            {
                BritPic mp = new BritPic();
                mp.PicNum = i % BGImages.Count;
                mp.X = rand.Next(0, Width);
                mp.Y = rand.Next(0, Height);
                mp.Speed = rand.Next(100, 300) / 100.0f;

                BrtPics.Add(mp);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Refresh();
        }

        private void frmScSaver_Paint(object sender, PaintEventArgs e)
        {
            foreach (BritPic bp in BrtPics)
            {
                e.Graphics.DrawImage(BGImages[bp.PicNum], bp.X, bp.Y);
                bp.X -= 2;

                if (bp.X < -250)
                {
                    bp.X = Width + rand.Next(20, 100);
                }
            }
        }


    }
}
    


