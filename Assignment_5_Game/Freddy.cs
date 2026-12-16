using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Freddy
    {
        public Vector2 Fposition = new Vector2(400, 5);
        public Vector2 size;
        public Vector2 scale; 
        public Texture2D Fredbear;
        public void Setup()
        {
            Fredbear = Graphics.LoadTexture("Assets/freddy.png"); 
        }
        public void Update()
        {
            Graphics.Scale = 5.5f;
            Graphics.Scale = 5.5f;
            Graphics.Draw(Fredbear, Fposition);

        }
    }
}
