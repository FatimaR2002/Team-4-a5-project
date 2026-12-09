using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class Freddy
    {
        public Vector2 position = new Vector2(500,500);
        public Vector2 size = new Vector2(60);
        public Vector2 scale; 
        public Texture2D Fredbear;
        public void Setup()
        {
            Fredbear = Graphics.LoadTexture("Assets/Toy_Freddy_Asset.png"); 
        }
        public void Update()
        {
        }
        public void Render()
        {
            Graphics.Draw(Fredbear, position);
            Graphics.Draw(Fredbear, scale);
        }
    }
}
