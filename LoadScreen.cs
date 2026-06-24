using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Text;
using System.Xml.Serialization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BUILDINGBRIDGES
{
    

    public class LoadScreen
    {

        Levels levels;
        int levelsX;
        int levelsY;
        TILEITEM solidTile;
        string allRows;
        static string bagTitle;
        static string bagSlotOne;
        static string bagSlotTwo;
        static string bagSlotThree;
        static string achvments1;
        static string achvments2;
        static string achvments3;
        static string achvments4;
        public static string localObject;
        static string playerLocation;
        int locationCurrentX;
        int locationCurrentY;

        public static void ShowScreen(Levels currentLevel)
        {
            Console.Clear();
            string allRows = "";
            int levelsX = currentLevel.x;
            int levelsY = currentLevel.y;

            int currentRow = 0;
            int currentCol = 0;

            // OUTER LOOP - always goes to 10 rows
            for (currentRow = 0; currentRow < 10; currentRow++)
            {
                // INNER LOOP - always goes to 10 columns
                for (currentCol = 0; currentCol < 10; currentCol++)
                {
                    // if row is beyond level height, pad with blank
                    if (currentRow >= levelsY || currentRow >= currentLevel.allRows.Length)
                    {
                        allRows = allRows + "   ";
                    }
                    // if column is beyond level width, pad with blank
                    else if (currentCol >= levelsX || currentCol >= currentLevel.allRows[currentRow].Tiles.Length)
                    {
                        allRows = allRows + "   ";
                    }
                    else
                    {
                        TILEITEM currentTile = currentLevel.allRows[currentRow].Tiles[currentCol];
                        allRows = allRows + currentTile.tileString;
                    }
                }
            }

            // always 30 characters per row since we always pad to 10 wide
            int displayRowWidth = 30;

            // LOAD CHARACTER
            int currentY = Program.player1.GetPlayerY();
            int currentX = Program.player1.GetPlayerX();

            int actualRow = (currentY * displayRowWidth) - displayRowWidth;
            int actualColumn = (currentX * 3) - 3;
            int playerPosition = actualRow + actualColumn;

            string removedTile = allRows.Remove(playerPosition, 3);
            string addedPlayer = removedTile.Insert(playerPosition, "[P]");

            // cut into 10 rows of 30 characters each
            string[] rows = new string[10];
            for (int i = 0; i < 10; i++)
            {
                rows[i] = addedPlayer.Substring(displayRowWidth * i, displayRowWidth);
            }

            if (Program.player1.GetHasBag() == false)
            {
                bagTitle = "  empty  ";
                bagSlotOne = "    1    ";
                bagSlotTwo = "    2    ";
                bagSlotThree = "    3    ";
            }

            achvments1 = "  empty  ";
            achvments2 = "  empty ";
            achvments3 = "  empty ";
            achvments4 = "  empty ";

            playerLocation = ("X" + Program.player1.GetPlayerX() + "Y" + Program.player1.GetPlayerY() + "LVL" + Program.player1.GetCurrentLevel());

            Console.WriteLine("████████████████████████████████████████████████");
            Console.WriteLine("███  BUILDING                                ███");
            Console.WriteLine("███       BRIDGES                            ███");
            Console.WriteLine("████████████████████████████████████████████████");
            Console.WriteLine("███" + rows[0] + "███" + bagTitle + "███");
            Console.WriteLine("███" + rows[1] + "███" + bagSlotOne + "███");
            Console.WriteLine("███" + rows[2] + "███" + bagSlotTwo + "███");
            Console.WriteLine("███" + rows[3] + "███" + bagSlotThree + "███");
            Console.WriteLine("███" + rows[4] + "███████████████");
            Console.WriteLine("███" + rows[5] + "███ACHVMNTS ███");
            Console.WriteLine("███" + rows[6] + "███ACHVMNTS ███");
            Console.WriteLine("███" + rows[7] + "███ACHVMNTS ███");
            Console.WriteLine("███" + rows[8] + "███ACHVMNTS ███");
            Console.WriteLine("███" + rows[9] + "███ACHVMNTS ███");
            Console.WriteLine("████████████████████████████████████████████████");
            Console.WriteLine(localObject);
            Console.WriteLine(playerLocation);
        }


        static void Print(string currentString)
            {
                Console.WriteLine(currentString);
            }



            static void Instructions()
            {
                //clear screen
                Print("WASD MOVE e interact");
                //when bag unlocked.
                //d for drop, get description

            }
        
    }
}

///████████████████████████████████████████████████/////////////////////////////////////////////
///███  BUILDING                                ███///
///███       BRIDGES                            ███///         ∏ ∏  ±  ≈ ≡  ████  ███ 
///████████████████████████████████████████████████/////////////////////////////////////////////
///███[.][.][.][.][.][.][.][.][.][.]███   BAG   ███///       - I for inventory.
///███[.][.][.][.][.][.][.][.][.][.]███    1    ███///       - WASD move
///███[.][.][.][.][.][.][.][.][.][.]███    2    ███///       - arrows - interact
///███[.][.][.][.][.][.][.][.][.][.]███    3    ███///       - logo is allways set printed as 1/ top 3 layers
///███[.][.][.][.][.][.][.][.][.][.]███    4    ███///       - block in the blocks.
///███[.][.][.][.][.][.][.][.][.][.]███████████████///       - BAG TILE DESCRIPTION, PRESS ENTER TO USE ITEM
///███[.][.][.][.][.][.][.][.][.][.]███ACHVMNTS ███///  
///███[.][.][.][.][.][.][.][.][.][.]███LOG   10 ███///  /|%][{}##~;:><,./?@'1234567890
///███[.][.][.][.][.][.][.][.][.][.]███FSH   10 ███///:-) >ko   L∏   h∏  ?|  /\/\/\/\/\/\\\//\/\//\
///███[.][.][.][.][.][.][.][.][.][.]███PPL 0/10 ███////// ]lo   }{)   
///███[.][.][.][.][.][.][.][.][.][.]███FND 0/10 ███///    <>( 
///████████████████████████████████████████████████/////////////////////////////////////////////
///███ It's a tree.                 ███X10Y10L6 ███///
///████████████████████████████████████████████████/////////////////////////////////////////////
///

            //Print("███████████████████████████████████████████████████"); x16 y17
            //Print("███  BUILDING                                   ███");
            //Print("███       BRIDGES                               ███");
            //Print("███████████████████████████████████████████████████");
            //Print("███"+row1+"███"+bagTitle+"███")
            //Print("███"+row2+"███"+bagSlotOne+"███")  
            //Print("███" + row3 + "███" + bagSlotTwo + "███")
            //Print("███" + row4 + "███" + bagSlotThree + "███")
            //Print("███" + row5 + "███████████████")
            //Print("███"+row6+"███ACHVMNTS ███")
            //Print("███"+row7+"███ACHVMNTS ███")
            //Print("███"+row8+"███ACHVMNTS ███")
            //Print("███"+row9+"███ACHVMNTS ███")
            //Print("███"+row10+"███ACHVMNTS ███")
            //Print("███████████████████████████████████████████████████");
            //Print("███"+localObject+"███"+location+"███")
            //Print("███████████████████████████████████████████████████");
