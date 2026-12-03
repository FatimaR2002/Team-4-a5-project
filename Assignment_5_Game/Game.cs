// Include the namespaces (code libraries) you need below.
// The namespace your code is in.
using System.Numerics;

namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        /// <summary>
        public Color  Background = new Color("6082B6");
        public Vector2 position;
        public Dialogue_Box dialogue_box = new Dialogue_Box();

        public Texture2D Backdrop;
        public void Setup()
        {
            Window.SetSize(1920, 1080);
            Window.SetTitle("Can't Wait to Meet You");
            Backdrop = Graphics.LoadTexture("Assets/Backdrop_Placeholder.jpg");
        }

        public void Update()
        {
            Window.ClearBackground(Background);

            //Draw the backdrop image 
            Graphics.Draw(Backdrop,new Vector2(0,0), new Vector2(1920,1080));

            //Draw the dialogue border 
            dialogue_box.Update();
        }
    }

}
