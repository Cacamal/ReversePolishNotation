using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Figurki
{
    public class Ellipse : Figure
    {
        public Ellipse(int x, int y, int w, int h, string name) 
        {
            this.x = x;
            this.y = y;
            this.w = w;
            this.h = h;
            this.name = name;
        }
        public override void Draw()
        {
            Graphics g = Graphics.FromImage(Init.bitmap);
            g.DrawEllipse(Init.pen, this.x, this.y, this.w, this.h);
            Init.pictureBox.Image = Init.bitmap;
        }
        public override bool MoveTo(int x, int y)
        {
            if (!((this.x + x < 0 && this.y + y < 0)
                || (this.y + y < 0)
                || (this.x + this.w + x > Init.pictureBox.Width)
                || (this.y + this.h + y > Init.pictureBox.Height)
                || (this.x + x < 0)
                || (this.y + y > Init.pictureBox.Height)
                || (this.x + x > Init.pictureBox.Width)
                || (this.y + y < 0)))
            {
                this.x += x;
                this.y += y;
                this.DeleteF(this, false);
                this.Draw();
                return true;
            }
            else
            {
                MessageBox.Show("Фигура дальше двигаться не может");
                return false;
            }
        }
    }
}
