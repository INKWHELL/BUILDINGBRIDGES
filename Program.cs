using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace BUILDINGBRIDGES
{
    public class Program
    {
                                          //      Levels,x , y
        public static Player player1 = new Player(1,     5,  6, false, false, false, "", 0, 0, "");


        public static Levels level1;
        public static Levels level2;
        public static Levels level3;
        public static Levels level4;

        public static Levels forest1;
        public static Levels forest2;
        public static Levels hut1;

        public static Levels[] allLevels;
        public static Levels currentLevel;

        static void Main(string[] args)
        {

            //make levels
            level1 = Levels.CreateLevel1();
            level2 = Levels.CreateLevel2();
            level3 = Levels.CreateLevel3();
            level4 = Levels.CreateLevel4();
            forest1 = Levels.CreateForest1();
            forest2 = Levels.CreateForest2();
            hut1 = Levels.Createhut1();
            
            //load all levels into array to be accessed by the level counter on the player. the -1 is allready accounted for.
            allLevels = new Levels[] { level1, level2, forest1, forest2, hut1, level3, level4 };

            //start game loop

            MusicManager musicManager = new MusicManager();
            musicManager.StartMusic();

            while (true)
            {
                
                Program.currentLevel = allLevels[player1.currentLevel - 1];
                LoadScreen.ShowScreen(Program.currentLevel);
                HandleInputs.HandleInput();
                Interactions.CheckInteraction();
            }
        }
    }
}