namespace BUILDINGBRIDGES
{
    public class HandleInputs
    {

        public string keyString;
        public static void HandleInput()
        {
            int playerStandingY = Program.player1.playerY;
            int playerStandingX = Program.player1.playerX;

           
            int newY = playerStandingY;
            int newX = playerStandingX;


            ConsoleKey key = Console.ReadKey(true).Key;
            //save key press to keyString to check later for the observation method.
            string keyString = key.ToString();

            switch (key)
            {
                case ConsoleKey.W: newY--; break;
                case ConsoleKey.S: newY++; break;
                case ConsoleKey.A: newX--; break;
                case ConsoleKey.D: newX++; break;
            }

            CheckMovement(newX, newY);

            
        }


        // -- check movements checks whenever a player would leave a level for another
        // 
        private static void CheckMovement(int newX, int newY)
        {
            Levels currentLevel = Program.allLevels[Program.player1.currentLevel - 1];

            // -LEVEL ONE- move down → Level 2
            if (newY > 10 && Program.player1.currentLevel == 1)
            {
                CheckLevelTransition(newX, newY, Program.allLevels[1], newX, 1);
            }

            //level one to level 6 // to the right
            else if (newX > 10 && Program.player1.currentLevel == 1)
                CheckLevelTransition(newX, newY, Program.allLevels[5], 1, newY);

            //level 6 going back to level 1 - to the left
            else if (newX < 1 && Program.player1.currentLevel == 6)
                CheckLevelTransition(newX, newY, Program.allLevels[0], 10, newY);

            // -LEVEL THREE (currentLevel 6)- move down → Level 4
            else if (newY > 10 && Program.player1.currentLevel == 6)
            {
                CheckLevelTransition(newX, newY, Program.allLevels[6], newX, 1);
            }

            // -LEVEL TWO (currentLevel 2)- move right → Level 4
            else if (newX > 10 && Program.player1.currentLevel == 2)
            {
                CheckLevelTransition(newX, newY, Program.allLevels[6], 1, newY);
            }

            // -LEVEL FOUR (currentLevel 7)- move up → Level 3
            else if (newY < 1 && Program.player1.currentLevel == 7)
            {
                CheckLevelTransition(newX, newY, Program.allLevels[5], newX, 10);
            }

            // -LEVEL FOUR (currentLevel 7)- move left → Level 2
            //if the space the x tile the user wants to go to is less than 1 and the player object's current level == 7(level 4 the docks)
            //check level transisition passing in the players next position the next level were planning to take them to, then where they want to go,
            //as this is hard coded we pass in the level we know there going to. the program then checks if the given tile in the corresponding level is solid
            // if it is, dont change players x and y and print blocked.
            //if it isnt, alter x and y and change level to target level entered.
            //which in this case were moving left so we will end up on the right of the next screen so our x is hard set to 10 and our y will stay the same.

            else if (newX < 1 && Program.player1.currentLevel == 7)
            {
                CheckLevelTransition(newX, newY, Program.allLevels[1], 10, newY);
            }





            // -LEVEL TWO- move up → Level 1
            else if (newY < 1 && Program.player1.currentLevel == 2)
            {
                CheckLevelTransition(newX, newY, Program.allLevels[0], newX, 10);
            }

            // -LEVEL THREE- MOVE RIGHT <- MOVE LEFT


            // -LEVEL THREE- MOVE RIGHT -> MOVE RIGHT





            // -FOREST ONE- move right → Forest 2
            else if (newX > 6 && Program.player1.currentLevel == 3)
            {
                CheckLevelTransition(newX, newY, Program.allLevels[3], 1, newY);
            }

            // -FOREST TWO- move left → Forest 1
            else if (newX < 1 && Program.player1.currentLevel == 4)
            {
                CheckLevelTransition(newX, newY, Program.allLevels[2], 6, newY);
            }



            //checks if the given new x and y in the current level are solid.
            //if they are it will return true, exiting the if statement and moveing on.
            //if there is no scene transition or objects.
            //set players x and y to new x and y.


            else if (currentLevel.IsSolid(newX, newY))
            {
                LoadScreen.localObject = "BLOCKED";
            }
            else
            {
                Program.player1.playerY = newY;
                Program.player1.playerX = newX;
            }
        }






        //moves the player into the next level at given point if the next tile is not solid. if not it says blocked.
        private static void CheckLevelTransition(int newX, int newY, Levels targetLevel, int entryX, int entryY)
        {
            if (!targetLevel.IsSolid(entryX, entryY))
            {
                //if the given tile entered is 
                Program.player1.currentLevel = Array.IndexOf(Program.allLevels, targetLevel) + 1;
                Program.player1.playerX = entryX;
                Program.player1.playerY = entryY;
            }
            else
            {
                LoadScreen.localObject = "BLOCKED";
            }
        }

     


    }
    


}