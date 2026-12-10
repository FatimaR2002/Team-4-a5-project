using MohawkGame2D;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Freddy_Dialogue_Box
    {

        public Color details = new Color("FAA0A0");
        public Color Box = new Color("C41E3A");
        public void Setup()
        {
        }
        public void Update()
        {
            //Functions 
            RenderFredBox();
        }
        public void RenderFredBox()
        {
            Draw.LineSize = 0;
            Draw.FillColor = Box;
            Draw.Rectangle(new Vector2(100, 750), new Vector2(1720, 300));

            Draw.LineSize = 0;
            Draw.FillColor = details;
            Draw.Rectangle(new Vector2(100, 750), new Vector2(1720, 30));
            Draw.Rectangle(new Vector2(100, 1020), new Vector2(1720, 30));

            Draw.Rectangle(new Vector2(100, 750), new Vector2(30, 300));
            Draw.Rectangle(new Vector2(1790, 750), new Vector2(30, 300));

            Draw.Rectangle(new Vector2(100, 750), new Vector2(70, 50));
            Draw.Rectangle(new Vector2(1750, 750), new Vector2(70, 50));
            Draw.Rectangle(new Vector2(100, 1000), new Vector2(70, 50));
            Draw.Rectangle(new Vector2(1750, 1000), new Vector2(70, 50));

            Draw.LineSize = 0;
            Draw.FillColor = Box;
            //Make a for loop to draw the small squares in the top corners of the dialogue box

            for (int i = 0; i < 2; i++)
            {
                //X Coordinate, make it move right every 1690 pixels 
                int x = i * 1630;
                Draw.Rectangle(new Vector2(130 + x, 770), new Vector2(30, 20));
            }

            Draw.LineSize = 0;
            Draw.FillColor = Box;
            //Make a for loop to draw the small squares in the bottom corners of the dialogue box
            for (int i = 0; i < 2; i++)
            {
                //X Coordinate, make it move right every 1690 pixels 
                int x = i * 1630;
                Draw.Rectangle(new Vector2(130 + x, 1010), new Vector2(30, 20));
            }
        }
    }
}
