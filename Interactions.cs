using System;
using System.Collections.Generic;
using System.Text;
namespace BUILDINGBRIDGES
{
    public class Interactions
    {
        public static bool CheckInteraction()
        {
            int currentPlayerX = Program.player1.playerX;
            int currentPlayerY = Program.player1.playerY;

            TILEITEM currentTile = Levels.GetTileAtPosition(currentPlayerX, currentPlayerY);

            if (currentTile == null)
            {
                return false;
            }

            int interactionNumber = currentTile.GetInteractionNumber();

            if (interactionNumber == 0)
            {
                return false; // no interaction on this tile
            }

            // series of hard coded interactions
            switch (interactionNumber)
            {

                          //====LEVEL ONE =======//

                case 12: // forest entrance in level 1
                    Program.player1.playerX = 2;
                    Program.player1.playerY = 6;
                    Program.player1.currentLevel = 3;
                    return true;

                case 13: // forest exit
                    Program.player1.playerX = 5;
                    Program.player1.playerY = 6;
                    Program.player1.currentLevel = 1;
                    return true;


                case 14: // Hut1 Entrance
                    Program.player1.playerX = 2;
                    Program.player1.playerY = 1;
                    Program.player1.currentLevel = 5;
                    return true;

                case 15: // Hut1 Entrance
                    Program.player1.playerX = 2;
                    Program.player1.playerY = 7;
                    Program.player1.currentLevel = 1;
                    return true;

                    

                // add more interactions here
                default:
                    return false;
            }
        }
    }
}
