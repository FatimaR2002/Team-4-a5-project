// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {

        Start_Screen startscreen = new Start_Screen();
        Dialogue dialogue = new Dialogue();
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Draw.SetFillColor(Color.White);
            Draw.Rectangle(0, 0, 1920, 1080);
            Window.SetSize(1920, 1080);
            startscreen.Setup();
            dialogue.Setup();
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            startscreen.Update();
            dialogue.Update();
        }
    }

}
