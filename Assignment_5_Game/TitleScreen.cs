using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class TitleScreen
    {
        public Texture2D BG;
        public Vector2 BGposition;

        public void Setup()
        {
            BG = Graphics.LoadTexture("Assets/Title_Screen.png");
        }
        public void Update()
        {
            Graphics.Scale = 1;
            Graphics.Draw(BG, BGposition);
        }
    }
}
