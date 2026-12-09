// Include the namespaces (code libraries) you need below.
// The namespace your code is in.
using Assignment_5_Game;
using System.Numerics;

namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        ///Colours
        public Color Background = new Color("6082B6");

        //Vector2 positions
        public Vector2 BGposition = new Vector2(0,0);

        //Classes for Dialogue Boxes
        public Narrator_Dialogue_Box N_DialogueBox = new Narrator_Dialogue_Box();
        public Freddy_Dialogue_Box F_DialogueBox = new Freddy_Dialogue_Box();
        public Chica_Dialogue_Box C_DialogueBox = new Chica_Dialogue_Box();

       
        public Freddy fredbear = new Freddy();

        //Music and Graphics
        public Music BGM;
        public Texture2D Backdrop;
        public void Setup()
        {
            Window.SetSize(1920, 1080);
            Window.SetTitle("Can't Wait to Meet You");

            Backdrop = Graphics.LoadTexture("Assets/BGM.png");
            BGM = Audio.LoadMusic("Assets/BGM_2.wav");

            fredbear.Setup();
        }

        public void Update()
        {
            Window.ClearBackground(Background);

            //Draw the backdrop image 
            Graphics.Scale = 1f;
            Graphics.Draw(Backdrop, BGposition);

            fredbear.Update();


            //Dialogue Boxes for Chica, Narrator and Freddy
            //N_DialogueBox.Update();
            F_DialogueBox.Update();
            //C_DialogueBox.Update();


            //Functions
            BackgroundMusic();
        }
        public void BackgroundMusic()
        {    //Start Playing Music if it is not playing 
            if (Audio.IsPlaying(BGM) == false)
            {
                Audio.Play(BGM);
                Audio.SetVolume(BGM, 0.070f);
            }
        }
        public void FreddyAsset()
        {
        }
    }

}
