using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace MohawkGame2D
{
    public class Dialogue
    {
        public int count = 0;

        public int choice = 0;

        public Color details = new Color("FAA0A0");
        public Color Box = new Color("C41E3A");

        public Color Box1 = new Color("800080");
        public Color details1 = new Color("E6E6FA");

        public Color details2 = new Color("F8C8DC");
        public Color Box2 = new Color("FF69B4");

        public Color details3 = new Color("ff2500");
        public Color Box3 = new Color("#e69500");

        public Vector2 Fposition = new Vector2(960, 0);
        public Vector2 size;
        public Vector2 scale;
        public Texture2D Fredbear;

        public Texture2D BG;
        public Vector2 BGposition;

        public void Setup()
        {
            Fredbear = Graphics.LoadTexture("Assets/Toy_Freddy_Asset.png");
            Graphics.LoadTexture("Assets/Title_Screen.png");


            BG = Graphics.LoadTexture("Assets/Title_Screen.png");
            RenderAssetTS();
        }
        public void Update()
        {
            
            DialogueTrunkTXT();
            RenderTXTBOX();
            DialogueBranch1();
            DialogueBranch2();
            DialogueBranch3();
            RenderAssetTS();


            // debug txt - just for DEV... remove in the final game
            Text.Draw("Choice: " + choice.ToString() + ", Count: " + count.ToString(), new Vector2(10, 10));

            Graphics.Scale = 1;
            


        }

        void RenderAssetTS()
        {
           
            { Graphics.LoadTexture("Assets/Title_Screen.png"); }
        }
        void RenderTXTBOX()
        {

           

            if (Input.IsKeyboardKeyPressed(KeyboardKey.Space))
            {
                // choice 0 is the bottom box
                // choice 1 is the top box
                if (choice == 1)
                {
                    count += 1000;
                }
                

                if (choice == 2)
                {
                    count += 200;
                }
                

                if (choice == 4)
                {
                    count -= 204;
                }

                if (choice == 5)
                {
                    count += 100;
                }

                if (choice == 6)
                {
                    count += 100;
                }

                if (choice == 7)
                {
                    count += 100;
                }

                if (choice == 1000)
                {
                    count += 100;
                }



                // DO NOT ADD ANY ADDITIONAL 'count +=1;'
                // ALL FUTURE CHOICE ADDITIONS GO ABOVE 'count +=1;'
                count += 1;








                // if (count == 7)
                // { (Input.IsKeyboardKeyPressed(KeyboardKey.Space) == false) }


            }

            if (count == 1025)
            { choice = 0; }
            if (count == 1024)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Down))
                {
                    choice -= 8;
                    if (choice > 0)
                    { choice = 0; }
                }
            }

            if (count == 2025)
            { choice = 0; }
            if (count == 1024)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Up))
                {
                    choice += 8;
                    if (choice > 8)
                    { choice = 8; }
                }
            }


            if (count == 0)
            { Graphics.Draw(BG, BGposition);}




            // fixed the weird multiplication.
            //(Side Branch 1) Choice 1 (200)
            if (count == 1008)
            { choice = 0; }
            if (count == 7)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Up))
                {
                    choice += 1;
                    if (choice > 1)
                    { choice = 1; }
                }
            }

            //(Main 1) Choice 1 (1000)
          
            //(1100))
            if (count == 1119)
            { choice = 0; }
            if (count == 1018)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Up))
                {

                    choice += 6;
                    if (choice > 6)
                    { choice = 6; }
                }
            }

            // (Main Branch 1) Choice 2 (1 - 100)
            if (count == 1109)
            { choice = 0; }
            if (count == 1018)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Down))
                {
                    choice -= 6;
                    if (choice < 0)
                    { choice = 0; }
                }
            }

            // (Main Branch 1) Choice 2 (1 - 100)
            if (count == 8)
            { choice = 0; }
            if (count == 7)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Down))
                {
                    choice -= 1;
                    if (choice < 0)
                    { choice = 0; }
                }
            }

            // (Main Branch 1) Choice 3 (16)
            if (count == 16)
            { choice = 0; }
            if (count == 15)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Down))
                {
                    choice -= 2;
                    if (choice < 0)
                    { choice = 0; }
                }
            }
            // (Side Branch 2,) choice 4 (Bad End 1) (216)
            if (count == 216)
            { choice = 0; }
            if (count == 15)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Up))
                {
                    choice += 2;
                    if (choice > 2)
                    { choice = 2; }
                }
            }
            // (Side Branch 2,) Choice 5 (Alt Bad End 1) (222) Leads to (18)
            if (count == 19)
            { choice = 0; }
            if (count == 222)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Up))
                {
                    choice += 4;
                    if (choice > 4)
                    { choice = 4; }
                }
            }

            // (Side Branch 2) Choice 6 (223)
            if (count == 223)
            { choice = 0; }
            if (count == 222)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Down))
                {
                    choice -= 4;
                    if (choice < 0)
                    { choice = 0; }
                }
            }

            // (Side Branch 2) Choice 7 Leads to (328) (Side Branch 3 Bad End 2)
            if (count == 328)
            { choice = 0; }
            if (count == 227)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Up))
                {
                    choice += 5;
                    if (choice > 5)
                    { choice = 5; }
                }
            }





            // (Side Branch 2) Choice 6 (223)
            if (count == 228)
            { choice = 0; }
            if (count == 227)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Down))
                {
                    choice -= 5;
                    if (choice < 0)
                    { choice = 0; }
                }
            }

            if (count == 1230)
            { choice = 0; }
            if (count == 1129)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Up))
                {
                    choice += 7;
                    if (choice > 7)
                    { choice = 7; }
                }
            }

            if (count == 1130)
            { choice = 0; }
            if (count == 1129)
            {
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Down))
                {
                    choice -= 7;
                    if (choice < 0)
                    { choice = 0; }
                }


            }


            // Put New Choices ABOVE This TEXT.




        }





        void DialogueTrunkTXT()
        {


           

            //Freaky Foxy route 
            if (count == 2023)
            {
                FoxyBox();
                Text.Draw("Foxy:", new Vector2(830, 800));
                Text.Draw("I beg your pardon?", new Vector2(0, 850));
            }

            if (count == 2024)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Beneath the foxes demeanor there is a blush", new Vector2(0, 850));
            }

            if (count == 2025)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("Hey I'm right here!", new Vector2(0, 850));
            }

            if (count == 2026)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("You ignore Freddy.", new Vector2(0, 850));
            }

            if (count == 2027)
            {
                ChicaBox();
                Text.Draw("Chica:", new Vector2(830, 800));
                Text.Draw("Why don't you and I get a room?", new Vector2(0, 850));
            }

            if (count == 2028)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("You take each others hand, leaving freddy alone at the diner table...", new Vector2(0, 850));
            }

            if (count == 2029)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Later...", new Vector2(0, 850));
            }

            if (count == 2030)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The two of you walk down the street, the sound of an icecream truck in the distance.", new Vector2(0, 850));
            }

            if (count == 2031)
            {
                ChicaBox();
                Text.Draw("Chica:", new Vector2(830, 800));
                Text.Draw("Lets get icecream!", new Vector2(0, 850));
            }

            if (count == 2032)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The sound grows closer...", new Vector2(0, 850));
            }

            if (count == 2033)
            {
                FoxyBox();
                Text.Draw("Foxy:", new Vector2(830, 800));
                Text.Draw("That sounds-", new Vector2(0, 850));
            }

            if (count == 2034)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("A truck plows into foxy before crashing into a nearby lamp.", new Vector2(0, 850));
            }

            if (count == 2035)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("And.", new Vector2(0, 850));
            }

            if (count == 2034)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Outsteps.", new Vector2(0, 850));
            }

            if (count == 2035)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy.", new Vector2(0, 850));
            }

            if (count == 2036)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Fucking.", new Vector2(0, 850));
            }

            if (count == 2037)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Fazbear.", new Vector2(0, 850));
            }

            if (count == 2038)
            {
                ENDING7();
                Draw.SetFillColor(250);
                Text.Draw("Revenge Ending", new Vector2(460, 200));
                Draw.SetFillColor(250);
                Text.Draw("Never get on his bad side.", new Vector2(460, 800));
                if (count == 2039)
                { count -= 2039; }
            }




            //startpoint

            if (count == 1)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Meanwhile at Freddy Fazbears Pizzaria", new Vector2(0, 850));







            }
            if (count == 2)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Once Chica steps into the Pizzaria, she is met with the unmistakable scent of Freddy Fazbears rich and cheesy", new Vector2(0, 850));
                Text.Draw("pepporoni pizza.", new Vector2(0, 900));


            }
            if (count == 3)
            {
                ChicaBox();
                Text.Draw("Chica:", new Vector2(830, 800));
                Text.Draw("Kuya-Freddy", new Vector2(0, 850));

            }
            if (count == 4)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("Chica, I-", new Vector2(0, 850));
            }
            if (count == 5)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("*Freddy steps to the side, gesturing to a nearby table*", new Vector2(0, 850));
            }
            if (count == 6)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("May we?", new Vector2(0, 850));
            }
            if (count == 7)
            {
                DecisionBox1();
                Text.Draw("Fine.", new Vector2(460, 200));
                DecisionBox2();
                Text.Draw("*Leave*", new Vector2(460, 800));
            }
            if (count == 8)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Before you can react the bear preforms several backflips, landing behind you.", new Vector2(0, 850));
            }

            if (count == 9)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("... How Disrespectful.", new Vector2(0, 850));
            }

            if (count == 10)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The Bear Blocks the exit, giving you no choice but to...", new Vector2(0, 850));
            }
            if (count == 11)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Follow...", new Vector2(0, 850));
            }
            if (count == 12)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("You follow the Bear to your seats.", new Vector2(0, 850));
            }
            if (count == 13)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("...", new Vector2(0, 850));
            }
            if (count == 14)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Silence...", new Vector2(0, 850));
            }
            if (count == 15)
            {
                DecisionBox3();
                Text.Draw("Freddy I...", new Vector2(460, 200));
                DecisionBox2();
                Text.Draw("*Remain Silent*", new Vector2(460, 800));
            }
            if (count == 16)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy begans to breathe heavily, and tears begin to form at his cheeks.", new Vector2(0, 850));
            }
            if (count == 17)
            {
                ChicaBox();
                Text.Draw("Chica:", new Vector2(830, 800));
                Text.Draw("Freddy-Kun...", new Vector2(0, 850));
            }
            if (count == 18)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy shoots up from his seat, cheeks stained by tears.", new Vector2(0, 850));
            }
            if (count == 19)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy shoots up from his seat, his usually rosey cheeks now stained with tears.", new Vector2(0, 850));
            }
            if (count == 20)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The Pizzeria is now Silent, all eyes on your table.", new Vector2(0, 850));
            }
            if (count == 21)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("YOU'RE SO MEAN...", new Vector2(0, 850));
            }
            if (count == 22)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("BAKA...", new Vector2(0, 850));
            }
            if (count == 23)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Before you can react, the animatronic darts out the reasurant", new Vector2(0, 850));
            }
            if (count == 23)
            {
                ENDING1();
                Text.Draw("Emotional Abuse Ending:", new Vector2(460, 200));         
                Text.Draw("You bring out the worst in him.", new Vector2(460, 800));
            }
            if (count == 24)
            { count -= 24; }


        }

        //good end branch
        void DialogueBranch1()
        {
            if (count == 1008)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy eyes light up, and he wastes not a moment. Pulling you to the closest table", new Vector2(0, 850));
            }
            if (count == 1009)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("S-So...?", new Vector2(0, 850));
            }
            if (count == 1010)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The animatronic bear begins to fidget with it's oversized metallic fingers.", new Vector2(0, 850));
            }
            if (count == 1011)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Your eyes connect, if not for an instant before his gaze drops to your beak", new Vector2(0, 850));
            }
            if (count == 1012)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("Thank you for agreeing to meet me on such short notice, Chica.", new Vector2(0, 850));
            }
            if (count == 1013)
            {
                ChicaBox();
                Text.Draw("Chica:", new Vector2(830, 800));
                Text.Draw("Anytime Freddy-Chan", new Vector2(0, 850));
            }
            if (count == 1014)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The bear flutters his eyelashes", new Vector2(0, 850));
            }
            if (count == 1015)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("On a more serious note, Chica.", new Vector2(0, 850));
            }
            if (count == 1016)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("What you saw between foxy and I wasn't...", new Vector2(0, 850));
            }
            if (count == 1017)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Foxy bursts through the reasturant doors.", new Vector2(0, 850));
            }
            if (count == 1018)
            {
                DecisionBox6();
                Text.Draw("*Glass him*", new Vector2(460, 200));
                DecisionBox2();
                Text.Draw("*Try to leave", new Vector2(460, 800));
            }

            // Try to leave

            if (count == 1019)
            {
                FoxyBox();
                Text.Draw("Foxy:", new Vector2(830, 800));
                Text.Draw("Freddy Fazbear where have you been!?", new Vector2(0, 850));
            }

            if (count == 1020)
            {
                FoxyBox();
                Text.Draw("Foxy:", new Vector2(830, 800));
                Text.Draw("Our children miss their father!", new Vector2(0, 850));
            }

            if (count == 1021)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The animatronic fox blocks your path", new Vector2(0, 850));
            }

            if (count == 1022)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The two begin to bicker with one another.", new Vector2(0, 850));
            }

            if (count == 1023)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Foxy turns his attention to you.", new Vector2(0, 850));
            }

           
                //Leave with Foxy choice here.
                if (count == 1024)
                {
                DecisionBox8();
                    Text.Draw("Wow you are handsome", new Vector2(460, 200));
                    DecisionBox2();
                    Text.Draw("*Remain Silent*", new Vector2(460, 800));
                }

            

            if (count == 1025)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddyy turns his attention to you.", new Vector2(0, 850));
            }

            if (count == 1026)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Squeezing your hands, he turns to Foxy.", new Vector2(0, 850));
            }

            if (count == 1027)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("There is no longer an 'our' children. We're done.", new Vector2(0, 850));
            }

            if (count == 1028)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Foxy turns to you, his eyes wide with disbelief.", new Vector2(0, 850));
            }
            
            if (count == 1029)
            {
                FoxyBox();
                Text.Draw("Foxy:", new Vector2(830, 800));
                Text.Draw("YOU HOMEWRECKER.", new Vector2(0, 850));
            }

            if (count == 1030)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy lunges over the table, devouring you whole.", new Vector2(0, 850));
            }

            if (count == 1030)
            {
                ENDING6();
                Draw.SetFillColor(250);
                Text.Draw("Vore Ending?:", new Vector2(460, 200));
                Draw.SetFillColor(250);
                Text.Draw("Don't ask.", new Vector2(460, 800));

                if (count == 1031)
                { count -= 1031;  }
            }
            // Glass Him Route

            if (count == 1119)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Before Foxy can react, you crack a wine glass over his head.", new Vector2(0, 850));
            }

            if (count == 1120)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Foxy's head flies from his torse, leaving his exo-skeleton exposed.", new Vector2(0, 850));
            }

            if (count == 1121)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy runs over to the detached helm, cradling it in his arms.", new Vector2(0, 850));
            }

            if (count == 1122)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("YOU FUCKING MONSTER!", new Vector2(0, 850));
            }

            if (count == 1123)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("YOU KILLED THE FATHER OF MY CHILDREN!", new Vector2(0, 850));
            }


            if (count == 1124)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The bear reaches into his tiny tophat revealing a *GENERIC BIG ASS GUN*", new Vector2(0, 850));
            }


            if (count == 1125)
            {
                FoxyBox();
                Text.Draw("Foxy:", new Vector2(830, 800));
                Text.Draw("...avenge...", new Vector2(0, 850));
            }


            if (count == 1126)
            {
                FoxyBox();
                Text.Draw("Foxy:", new Vector2(830, 800));
                Text.Draw("...Me...", new Vector2(0, 850));
            }

            if (count == 1127)
            {
                FoxyBox();
                Text.Draw("Foxy:", new Vector2(830, 800));
                Text.Draw("*Robotic Dying sounds*", new Vector2(0, 850));
            }

            if (count == 1128)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("You tackle Freddy to the ground, fighting for control of the firearm.", new Vector2(0, 850));
            }

            if (count == 1129)
            {
                DecisionBox7();
                Text.Draw("*SHOOT*", new Vector2(460, 200));
                DecisionBox2();
                Text.Draw("*DO NOT SHOOT*", new Vector2(460, 800));

            }

            if (count == 1130)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy Fazbear gains control of the firearm.", new Vector2(0, 850));
            }

            if (count == 1131)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Holding the cold steel against your colder 'robotic' temple.", new Vector2(0, 850));
            }

            if (count == 1132)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("His hands begin to shake.", new Vector2(0, 850));
            }

            if (count == 1133)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("I...I can't do it...", new Vector2(0, 850));
            }

            if (count == 1134)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("He collapses to the floor next to you", new Vector2(0, 850));
            }

            if (count == 1135)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("Do you still love me?", new Vector2(0, 850));
            }

            if (count == 1136)
            {// choice 8 = good ending
                DecisionBox8();
                Text.Draw("I love you Freddy Fazbear", new Vector2(460, 200));
                DecisionBox2();
                Text.Draw("I could never love you Freddy Fazbear.", new Vector2(460, 800));
                

            }

            if (count == 1137)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("I see.", new Vector2(0, 850));
            }

            if (count == 1138)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy Fazbear fucking explodes.", new Vector2(0, 850));
            }


            if (count == 1139)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("You monster...", new Vector2(0, 850));
            }

            if (count == 1140)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("You heartless monster...", new Vector2(0, 850));
            }

            if (count == 1141)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("You killed Freddy Fazbear.", new Vector2(0, 850));
            }

            if (count == 1142)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("All that is left is a pile of dust and a bowtie.", new Vector2(0, 850));
            }

            if (count == 1143)
            {
                ENDING5();
                Draw.SetFillColor(250);
                Text.Draw("Explosive Ending:", new Vector2(460, 200));
                Draw.SetFillColor(250);
                Text.Draw("Self-explanitory.", new Vector2(460, 800));
                if (count == 0)
                { count -= 1143; }
            }

            // Shoot Freddy route

            if (count == 1230)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("In your feud your fingers wrap around the trigger, and with tight squeeze.", new Vector2(0, 850));
            }

            if (count == 1231)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("Son of a bitch... You shot me", new Vector2(0, 850));
            }

            if (count == 1232)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The bear stumbles back, black liquid pooling at his.", new Vector2(0, 850));
            }

            if (count == 1233)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("Even though you shot me...", new Vector2(0, 850));
            }

            if (count == 1234)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("I...", new Vector2(0, 850));
            }

            if (count == 1235)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("Still...", new Vector2(0, 850));
            }

            if (count == 1236)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("love...", new Vector2(0, 850));
            }

            if (count == 1237)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("You...", new Vector2(0, 850));
            }

            if (count == 1238)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy fazbear falls to his knees...", new Vector2(0, 850));
            }

            if (count == 1239)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("And with one final breath.", new Vector2(0, 850));
            }


            if (count == 1240)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("Ar, ar ar ar ar... ", new Vector2(0, 850));
            }

            if (count == 1241)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("With one last 'ar,'... ", new Vector2(0, 850));
            }

            if (count == 1242)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy Fazbear is no more... ", new Vector2(0, 850));
            }

            if (count == 1243)
            {
                ENDING3();
                Draw.SetFillColor(250);
                Text.Draw("Murder Ending:", new Vector2(460, 200));
                Draw.SetFillColor(250);
                Text.Draw("...", new Vector2(460, 800));
            }

            if (count == 1244)
            { count -= 1243; }
        }
        







        void DialogueBranch2()
        {
            if (count == 216)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("SHHHHHHHH", new Vector2(0, 850));
            }
            if (count == 217)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The bear reaches across the table, resting his fat robotic fingers against your beak.", new Vector2(0, 850));
            }
            if (count == 218)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("Hush now my love. All is fine.", new Vector2(0, 850));
            }
            if (count == 219)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy gestures to one of the waitress.", new Vector2(0, 850));
            }
            if (count == 220)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Once he completes his order, the waitress's gaze shifts to you.", new Vector2(0, 850));
            }
            if (count == 221)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("The lady would like a Salad.", new Vector2(0, 850));
            }
            if (count == 222)
            {
                DecisionBox4();
                Text.Draw("No, I want PIZZA!", new Vector2(460, 200));
                DecisionBox2();
                Text.Draw("*Remain Silent*", new Vector2(460, 800));
            }
            if (count == 223)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The bear raised his brows. If there was anything wrong about your order, he decided to keep it to himself.", new Vector2(0, 850));
            }
            if (count == 224)
            {
                ChicaBox();
                Text.Draw("Chica:", new Vector2(830, 800));
                Text.Draw("Why did you want to see me Freddy?", new Vector2(0, 850));
            }
            if (count == 225)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy fidgets with his bowtie.", new Vector2(0, 850));
            }
            if (count == 226)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("I wanted to set things right. Foxy was a mistake!", new Vector2(0, 850));
            }
            if (count == 226)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("I wanted to set things right. Foxy was a mistake!", new Vector2(0, 850));
            }
            if (count == 227)
            {
                DecisionBox5();
                Text.Draw("FUCK YOU FREDDY FAZBEAR", new Vector2(460, 200));
                DecisionBox2();
                Text.Draw("*Remain Silent*", new Vector2(460, 800));
            }
            if (count == 228)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("Chica please take me back, I need you!", new Vector2(0, 850));
            }
            if (count == 229)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("You're so focused on Freddy Fazbear,", new Vector2(0, 850));
            }
            if (count == 230)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("900LBS, hunk of steel approaching from behind.", new Vector2(0, 850));
            }
            if (count == 231)
            {
                FoxyBox();
                Text.Draw("Foxy:", new Vector2(830, 800));
                Text.Draw("So this is where you've been.", new Vector2(0, 850));
            }
            if (count == 232)
            {
                FoxyBox();
                Text.Draw("Foxy:", new Vector2(830, 800));
                Text.Draw("Our children miss their father!", new Vector2(0, 850));
            }
            if (count == 233)
            {
                FoxyBox();
                Text.Draw("Foxy:", new Vector2(830, 800));
                Text.Draw("And here he is, confessing to another animatronic", new Vector2(0, 850));
            }
            if (count == 234)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Foxy grabs you by the throat", new Vector2(0, 850));
            }

            if (count == 235)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("And with one arm, throws you through a wall", new Vector2(0, 850));
            }

            if (count == 236)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("You die instantly upon impact", new Vector2(0, 850));
            }

            if (count == 237)
            {
                ENDING4();
                Draw.SetFillColor(250);
                Text.Draw("Violence Ending:", new Vector2(460, 200));
                Draw.SetFillColor(250);
                Text.Draw("No Paramedics do not arrive in time.", new Vector2(460, 800));
                if (count == 238)
                { count -= 238;  }
            }


        }

        void DialogueBranch3() //Bad End 2 Branch
        {
            if (count == 328)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("You... You did not!", new Vector2(0, 850));
            }

            if (count == 329)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Freddy starts to clench his fists - A wave of icy air begins to swirl around your table", new Vector2(0, 850));
            }

            if (count == 330)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("The air transforms into a violent ice storm that sends you reeling into a nearby table", new Vector2(0, 850));
            }

            if (count == 331)
            {
                ChicaBox();
                Text.Draw("Chica:", new Vector2(830, 800));
                Text.Draw("Calm down Freddy-San!", new Vector2(0, 850));
            }

            if (count == 332)
            {
                FreddyBox();
                Text.Draw("Freddy:", new Vector2(830, 800));
                Text.Draw("NO! NO MORE! YOU'LL PAY!", new Vector2(0, 850));
            }

            if (count == 333)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("A cloud of smoke forms around Freddy, enveloping his figure.", new Vector2(0, 850));
            }

            if (count == 334)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Out from the smoke steps Freddy Fazbear, spikey golden hair having formed from the top of his head.", new Vector2(0, 850));
            }

            if (count == 335)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("Before you can blink Freddy stands infront of you.", new Vector2(0, 850));
            }

            if (count == 336)
            {
                NarratorBox();
                Text.Draw("Narrator:", new Vector2(830, 800));
                Text.Draw("His winds his fist back...", new Vector2(0, 850));
            }
            if (count == 337)
            {
                ENDING2();
                Text.Draw("Abuse Ending:", new Vector2(460, 200));

                Text.Draw("Do not get on his bad side.", new Vector2(460, 800));
            }
            if (count == 338)
            { count -= 338; }
        }





        void NarratorBox()
        {


            Draw.LineSize = 0;
            Draw.FillColor = Box1;
            Draw.Rectangle(new Vector2(0, 750), new Vector2(1920, 300));

            Draw.LineSize = 0;
            Draw.FillColor = details1;
            Draw.Rectangle(new Vector2(0, 750), new Vector2(1920, 30));
            Draw.Rectangle(new Vector2(0, 1020), new Vector2(1920, 30));

            Draw.Rectangle(new Vector2(0, 750), new Vector2(30, 300));
            Draw.Rectangle(new Vector2(1900, 750), new Vector2(30, 300));

            Draw.Rectangle(new Vector2(0, 750), new Vector2(70, 50));
            Draw.Rectangle(new Vector2(1860, 750), new Vector2(70, 50));
            Draw.Rectangle(new Vector2(0, 1000), new Vector2(70, 50));
            Draw.Rectangle(new Vector2(1860, 1000), new Vector2(70, 50));

            Draw.LineSize = 0;
            Draw.FillColor = Box1;
            //Make a for loop to draw the small squares in the top corners of the dialogue box

            for (int i = 0; i < 2; i++)
            {
                //X Coordinate, make it move right every 1690 pixels 
                int x = i * 1630;
                Draw.Rectangle(new Vector2(130 + x, 770), new Vector2(30, 20));
            }

            Draw.LineSize = 0;
            Draw.FillColor = Box1;
            //Make a for loop to draw the small squares in the bottom corners of the dialogue box
            for (int i = 0; i < 2; i++)
            {
                //X Coordinate, make it move right every 1690 pixels 
                int x = i * 1630;
                Draw.Rectangle(new Vector2(130 + x, 1010), new Vector2(30, 20));
            }
        }
        void ChicaBox()
        {
            Graphics.Scale = 5.5f;
            Graphics.Draw(Fredbear, Fposition);



            Draw.LineSize = 0;
            Draw.FillColor = Box2;
            Draw.Rectangle(new Vector2(0, 750), new Vector2(1920, 300));

            Draw.LineSize = 0;
            Draw.FillColor = details2;
            Draw.Rectangle(new Vector2(0, 750), new Vector2(1920, 30));
            Draw.Rectangle(new Vector2(0, 1020), new Vector2(1920, 30));

            Draw.Rectangle(new Vector2(0, 750), new Vector2(30, 300));
            Draw.Rectangle(new Vector2(1900, 750), new Vector2(30, 300));

            Draw.Rectangle(new Vector2(0, 750), new Vector2(70, 50));
            Draw.Rectangle(new Vector2(1860, 750), new Vector2(70, 50));
            Draw.Rectangle(new Vector2(0, 1000), new Vector2(70, 50));
            Draw.Rectangle(new Vector2(1860, 1000), new Vector2(70, 50));

            Draw.LineSize = 0;
            Draw.FillColor = Box2;
            //Make a for loop to draw the small squares in the top corners of the dialogue box

            for (int i = 0; i < 2; i++)
            {
                //X Coordinate, make it move right every 1690 pixels 
                int x = i * 1630;
                Draw.Rectangle(new Vector2(130 + x, 770), new Vector2(30, 20));
            }

            Draw.LineSize = 0;
            Draw.FillColor = Box2;
            //Make a for loop to draw the small squares in the bottom corners of the dialogue box
            for (int i = 0; i < 2; i++)
            {
                //X Coordinate, make it move right every 1690 pixels 
                int x = i * 1630;
                Draw.Rectangle(new Vector2(130 + x, 1010), new Vector2(30, 20));
            }
            }

        void FoxyBox()
        {

           //plush goes here

            {



                Draw.LineSize = 0;
                Draw.FillColor = Box3;
                Draw.Rectangle(new Vector2(0, 750), new Vector2(1920, 300));

                Draw.LineSize = 0;
                Draw.FillColor = details3;
                Draw.Rectangle(new Vector2(0, 750), new Vector2(1920, 30));
                Draw.Rectangle(new Vector2(0, 1020), new Vector2(1920, 30));

                Draw.Rectangle(new Vector2(0, 750), new Vector2(30, 300));
                Draw.Rectangle(new Vector2(1900, 750), new Vector2(30, 300));

                Draw.Rectangle(new Vector2(0, 750), new Vector2(70, 50));
                Draw.Rectangle(new Vector2(1860, 750), new Vector2(70, 50));
                Draw.Rectangle(new Vector2(0, 1000), new Vector2(70, 50));
                Draw.Rectangle(new Vector2(1860, 1000), new Vector2(70, 50));

                Draw.LineSize = 0;
                Draw.FillColor = Box3;
                //Make a for loop to draw the small squares in the top corners of the dialogue box

                for (int i = 0; i < 2; i++)
                {
                    //X Coordinate, make it move right every 1690 pixels 
                    int x = i * 1630;
                    Draw.Rectangle(new Vector2(130 + x, 770), new Vector2(30, 20));
                }

                Draw.LineSize = 0;
                Draw.FillColor = Box3;
                //Make a for loop to draw the small squares in the bottom corners of the dialogue box
                for (int i = 0; i < 2; i++)
                {
                    //X Coordinate, make it move right every 1690 pixels 
                    int x = i * 1630;
                    Draw.Rectangle(new Vector2(130 + x, 1010), new Vector2(30, 20));
                }
            }
        }

        void FreddyBox()
        {


            {
                  Graphics.Scale = 5.5f;
                Graphics.Draw(Fredbear, Fposition);

                Draw.LineSize = 0;
                Draw.FillColor = Box;
                Draw.Rectangle(new Vector2(0, 750), new Vector2(1920, 300));

                Draw.LineSize = 0;
                Draw.FillColor = details;
                Draw.Rectangle(new Vector2(0, 750), new Vector2(1920, 30));
                Draw.Rectangle(new Vector2(0, 1020), new Vector2(1920, 30));

                Draw.Rectangle(new Vector2(0, 750), new Vector2(30, 300));
                Draw.Rectangle(new Vector2(1900, 750), new Vector2(30, 300));

                Draw.Rectangle(new Vector2(0, 750), new Vector2(70, 50));
                Draw.Rectangle(new Vector2(1860, 750), new Vector2(70, 50));
                Draw.Rectangle(new Vector2(0, 1000), new Vector2(70, 50));
                Draw.Rectangle(new Vector2(1860, 1000), new Vector2(70, 50));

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

        void DecisionBox1()
        {
            if (choice == 1)
            {
                // selected color

                Draw.SetLineSize(5);
                Draw.SetFillColor(0, 0, 250);
            }
            else
            {
                // unselected color
                Draw.SetLineSize(0);
                Draw.SetFillColor(100);
                
            }

            Draw.Rectangle(460, 200, 900, 140);

        }

        void DecisionBox3()
        {
            if (choice == 2)
            {
                Draw.SetLineSize(5);
                Draw.SetFillColor(0, 0, 250);
            }
            else
            {
                // unselected color
                Draw.SetLineSize(0);
                Draw.SetFillColor(100);
            }

            Draw.Rectangle(460, 200, 900, 140);

        }

        void DecisionBox2()
        {
            if (choice == 0)
            {
                Draw.SetLineSize(5);
                Draw.SetFillColor(0, 0, 250);
            }
            else
            {
                // unselected color
                Draw.SetLineSize(0);
                Draw.SetFillColor(100);
            }

            Draw.Rectangle(460, 800, 900, 140);
        }
        void DecisionBox4()
        {
            if (choice == 4)
            {
                Draw.SetLineSize(5);
                Draw.SetFillColor(0, 0, 250);
            }
            else
            {
                // unselected color
                Draw.SetLineSize(0);
                Draw.SetFillColor(100);
            }

            Draw.Rectangle(460, 200, 900, 140);

        }
        void DecisionBox5()
        {
            if (choice == 5)
            {
                Draw.SetLineSize(5);
                Draw.SetFillColor(0, 0, 250);
            }
            else
            {
                // unselected color
                Draw.SetLineSize(0);
                Draw.SetFillColor(100);
            }

            Draw.Rectangle(460, 200, 900, 140);

        }

        void DecisionBox6()
        {
            if (choice == 6)
            {
                Draw.SetLineSize(5);
                Draw.SetFillColor(0, 0, 250);
            }
            else
            {
                // unselected color
                Draw.SetLineSize(0);
                Draw.SetFillColor(100);
            }

            Draw.Rectangle(460, 200, 900, 140);

        }

        void DecisionBox7()
        {
            if (choice == 7)
            {
                Draw.SetLineSize(5);
                Draw.SetFillColor(0, 0, 250);
            }
            else
            {
                // unselected color
                Draw.SetLineSize(0);
                Draw.SetFillColor(100);
            }

            Draw.Rectangle(460, 200, 900, 140);

        }

        void DecisionBox8()
        {
            if (choice == 8)
            {
                Draw.SetLineSize(5);
                Draw.SetFillColor(0, 0, 250);
            }
            else
            {
                // unselected color
                Draw.SetLineSize(0);
                Draw.SetFillColor(100);
            }

            Draw.Rectangle(460, 200, 900, 140);

        }

        void ENDING1()
        {
            Draw.SetFillColor(250, 0, 100);
            Draw.Rectangle(0, 0, 1920, 1080);
            //This is a bad end where Freddy leaves in tears.
            //struggling with how to get it working, will come back to this later. Need to finsih all branches.
         
          
        }

        void ENDING2()
        {
            Draw.SetFillColor(250, 0, 100);
            Draw.Rectangle(0, 0, 1920, 1080);
            //This is a bad end where Freddy leaves in tears.
            //struggling with how to get it working, will come back to this later. Need to finsih all branches.
          
            Text.Draw("Abuse Ending:", new Vector2(460, 200));
         
            Text.Draw("Do not get on his bad side.", new Vector2(460, 800));

        }

        void ENDING3()
        {
            Draw.SetFillColor(250, 0, 100);
            Draw.Rectangle(0, 0, 1920, 1080);
            //shoot freddy ending
           
        }

        void ENDING4()
        {
            Draw.SetFillColor(250, 0, 100);
            Draw.Rectangle(0, 0, 1920, 1080);
            //Die from being thrown by Foxy ending
         
        }

        void ENDING5()
        {
            Draw.SetFillColor(250, 0, 100);
            Draw.Rectangle(0, 0, 1920, 1080);
            //You make freddy fazbear explode because you reject his love.
         
        }

        void ENDING6()
        {
            Draw.SetFillColor(250, 0, 100);
            Draw.Rectangle(0, 0, 1920, 1080);
            //Foxy Vore ending. idk, don't judge
           
        }

        void ENDING7()
        {

            //Revenge/Icecream ending

            Draw.SetFillColor(250, 0, 100);
            Draw.Rectangle(0, 0, 1920, 1080);
        }
    }
}
