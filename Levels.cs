using System;
using System.Collections.Generic;
using System.Text;

namespace BUILDINGBRIDGES
{
    public class Levels 
    {
        public int x;
        public int y;
        public Row<TILEITEM>[] allRows;

        
        // FIXED: was assigning y to x twice
        public Levels(int x, int y, Row<TILEITEM>[] allRows)
        {
            this.x = x;
            this.y = y;
            this.allRows = allRows;
        }

        // == MAIN LEVELS ==
        public static Levels CreateLevel1()
        {
            TILEITEM x1y1 = new TILEITEM(1, 1, "", "   ");
            TILEITEM x2y1 = new TILEITEM(2, 1, "", "   ");
            TILEITEM x3y1 = new TILEITEM(3, 1, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x4y1 = new TILEITEM(4, 1, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x5y1 = new TILEITEM(5, 1, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x6y1 = new TILEITEM(6, 1, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x7y1 = new TILEITEM(7, 1, "", "   ");
            TILEITEM x8y1 = new TILEITEM(8, 1, "", "   ");
            TILEITEM x9y1 = new TILEITEM(9, 1, "", "   ");
            TILEITEM x10y1 = new TILEITEM(10, 1, "", "   ");
            TILEITEM[] y1Tiles = { x1y1, x2y1, x3y1, x4y1, x5y1, x6y1, x7y1, x8y1, x9y1, x10y1 };
            Row<TILEITEM> row1lvl1 = new Row<TILEITEM>(y1Tiles);

            TILEITEM x1y2 = new TILEITEM(1, 2, "", "   ");
            TILEITEM x2y2 = new TILEITEM(2, 2, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x3y2 = new TILEITEM(3, 2, "", "   ");
            TILEITEM x4y2 = new TILEITEM(4, 2, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x5y2 = new TILEITEM(5, 2, "", "   ");
            TILEITEM x6y2 = new TILEITEM(6, 2, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x7y2 = new TILEITEM(7, 2, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x8y2 = new TILEITEM(8, 2, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x9y2 = new TILEITEM(9, 2, "", "   ");
            TILEITEM x10y2 = new TILEITEM(10, 2, "", "   ");
            TILEITEM[] y2Tiles = { x1y2, x2y2, x3y2, x4y2, x5y2, x6y2, x7y2, x8y2, x9y2, x10y2 };
            Row<TILEITEM> row2lvl1 = new Row<TILEITEM>(y2Tiles);

            TILEITEM x1y3 = new TILEITEM(1, 3, "", "   ");
            TILEITEM x2y3 = new TILEITEM(2, 3, "mountain", "Far too tall", "/\\ ", false, true, 0);
            TILEITEM x3y3 = new TILEITEM(3, 3, "mountain", "Far too tall", "/\\ ", false, true, 0);
            TILEITEM x4y3 = new TILEITEM(4, 3, "", "   ");
            TILEITEM x5y3 = new TILEITEM(5, 3, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x6y3 = new TILEITEM(6, 3, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x7y3 = new TILEITEM(7, 3, "Witches Hut", "SpoOoOoOOOKY", "[H]", false, false, 11);
            TILEITEM x8y3 = new TILEITEM(8, 3, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x9y3 = new TILEITEM(9, 3, "", "   ");
            TILEITEM x10y3 = new TILEITEM(10, 3, "", "   ");
            TILEITEM[] y3Tiles = { x1y3, x2y3, x3y3, x4y3, x5y3, x6y3, x7y3, x8y3, x9y3, x10y3 };
            Row<TILEITEM> row3lvl1 = new Row<TILEITEM>(y3Tiles);

            TILEITEM x1y4 = new TILEITEM(1, 4, "", "   ");
            TILEITEM x2y4 = new TILEITEM(2, 4, "mountain", "Far too tall to get over", "/\\ ", false, true, 0);
            TILEITEM x3y4 = new TILEITEM(3, 4, "", "   ");
            TILEITEM x4y4 = new TILEITEM(4, 4, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x5y4 = new TILEITEM(5, 4, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x6y4 = new TILEITEM(6, 4, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x7y4 = new TILEITEM(7, 4, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x8y4 = new TILEITEM(8, 4, "", "   ");
            TILEITEM x9y4 = new TILEITEM(9, 4, "", "", "¬ .");
            TILEITEM x10y4 = new TILEITEM(10, 4, "", "", " :.");
            TILEITEM[] y4Tiles = { x1y4, x2y4, x3y4, x4y4, x5y4, x6y4, x7y4, x8y4, x9y4, x10y4 };
            Row<TILEITEM> row4lvl1 = new Row<TILEITEM>(y4Tiles);

            TILEITEM x1y5 = new TILEITEM(1, 5, "mountain", "Far too tall to get over", "/\\ ", false, true, 0);
            TILEITEM x2y5 = new TILEITEM(2, 5, "", "   ");
            TILEITEM x3y5 = new TILEITEM(3, 5, "", "   ");
            TILEITEM x4y5 = new TILEITEM(4, 5, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x5y5 = new TILEITEM(5, 5, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x6y5 = new TILEITEM(6, 5, "", "   ");
            TILEITEM x7y5 = new TILEITEM(7, 5, "", "", " :.");
            TILEITEM x8y5 = new TILEITEM(8, 5, "", "", "''.");
            TILEITEM x9y5 = new TILEITEM(9, 5, "", "", "': ");
            TILEITEM x10y5 = new TILEITEM(10, 5, "", "   ");
            TILEITEM[] y5Tiles = { x1y5, x2y5, x3y5, x4y5, x5y5, x6y5, x7y5, x8y5, x9y5, x10y5 };
            Row<TILEITEM> row5lvl1 = new Row<TILEITEM>(y5Tiles);

            TILEITEM x1y6 = new TILEITEM(1, 6, "mountain", "Far too tall to get over", "/\\ ", false, true, 0);
            TILEITEM x2y6 = new TILEITEM(2, 6, "", "   ");
            TILEITEM x3y6 = new TILEITEM(3, 6, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x4y6 = new TILEITEM(4, 6, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x5y6 = new TILEITEM(5, 6, "forest entrance", "looks like home", "[F]", false, false, 12);
            TILEITEM x6y6 = new TILEITEM(6, 6, "", "   ");
            TILEITEM x7y6 = new TILEITEM(7, 6, "", "", "' ;");
            TILEITEM x8y6 = new TILEITEM(8, 6, "", "   ");
            TILEITEM x9y6 = new TILEITEM(9, 6, "", "   ");
            TILEITEM x10y6 = new TILEITEM(10, 6, "", "   ");
            TILEITEM[] y6Tiles = { x1y6, x2y6, x3y6, x4y6, x5y6, x6y6, x7y6, x8y6, x9y6, x10y6 };
            Row<TILEITEM> row6lvl1 = new Row<TILEITEM>(y6Tiles);

            TILEITEM x1y7 = new TILEITEM(1, 7, "mountain", "Far too tall to get over", "/\\ ", false, true, 0);
            TILEITEM x2y7 = new TILEITEM(2, 7, "Hut", "looks cosy", "[H]", false, false, 14);
            TILEITEM x3y7 = new TILEITEM(3, 7, "", "   ");
            TILEITEM x4y7 = new TILEITEM(4, 7, "", "   ");
            TILEITEM x5y7 = new TILEITEM(5, 7, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x6y7 = new TILEITEM(6, 7, "", "   ");
            TILEITEM x7y7 = new TILEITEM(7, 7, "", "", ". -");
            TILEITEM x8y7 = new TILEITEM(8, 7, "", "   ");
            TILEITEM x9y7 = new TILEITEM(9, 7, "", "   ");
            TILEITEM x10y7 = new TILEITEM(10, 7, "", "   ");
            TILEITEM[] y7Tiles = { x1y7, x2y7, x3y7, x4y7, x5y7, x6y7, x7y7, x8y7, x9y7, x10y7 };
            Row<TILEITEM> row7lvl1 = new Row<TILEITEM>(y7Tiles);

            TILEITEM x1y8 = new TILEITEM(1, 8, "mountain", "Far too tall to get over", "/\\ ", false, true, 0);
            TILEITEM x2y8 = new TILEITEM(2, 8, "", "   "); // FIXED: was "" which is only 2 chars
            TILEITEM x3y8 = new TILEITEM(3, 8, "", "   ");
            TILEITEM x4y8 = new TILEITEM(4, 8, "", "   ");
            TILEITEM x5y8 = new TILEITEM(5, 8, "", "   ");
            TILEITEM x6y8 = new TILEITEM(6, 8, "", "", ":. ");
            TILEITEM x7y8 = new TILEITEM(7, 8, "", "", " :.");
            TILEITEM x8y8 = new TILEITEM(8, 8, "OutPost", " --CLOSED TODAY--", "[O]", false, true, 14);
            TILEITEM x9y8 = new TILEITEM(9, 8, "forest", "Forest too dense to enter", "###", false, true, 1);
            TILEITEM x10y8 = new TILEITEM(10, 8, "", "   ");
            TILEITEM[] y8Tiles = { x1y8, x2y8, x3y8, x4y8, x5y8, x6y8, x7y8, x8y8, x9y8, x10y8 };
            Row<TILEITEM> row8lvl1 = new Row<TILEITEM>(y8Tiles);

            TILEITEM x1y9 = new TILEITEM(1, 9, "", "   ");
            TILEITEM x2y9 = new TILEITEM(2, 9, "", "   ");
            TILEITEM x3y9 = new TILEITEM(3, 9, "", "   ");
            TILEITEM x4y9 = new TILEITEM(4, 9, "", "", " ''");
            TILEITEM x5y9 = new TILEITEM(5, 9, "", "", "-. ");  // FIXED: was "'-." which is 3 chars, kept as 3
            TILEITEM x6y9 = new TILEITEM(6, 9, "", "", ":. ");
            TILEITEM x7y9 = new TILEITEM(7, 9, "", "   ");
            TILEITEM x8y9 = new TILEITEM(8, 9, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x9y9 = new TILEITEM(9, 9, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x10y9 = new TILEITEM(10, 9, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM[] y9Tiles = { x1y9, x2y9, x3y9, x4y9, x5y9, x6y9, x7y9, x8y9, x9y9, x10y9 };
            Row<TILEITEM> row9lvl1 = new Row<TILEITEM>(y9Tiles);

            TILEITEM x1y10 = new TILEITEM(1, 10, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x2y10 = new TILEITEM(2, 10, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x3y10 = new TILEITEM(3, 10, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x4y10 = new TILEITEM(4, 10, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x5y10 = new TILEITEM(5, 10, "", "   ");
            TILEITEM x6y10 = new TILEITEM(6, 10, "", ":.;");
            TILEITEM x7y10 = new TILEITEM(7, 10, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x8y10 = new TILEITEM(8, 10, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x9y10 = new TILEITEM(9, 10, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x10y10 = new TILEITEM(10, 10, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM[] y10Tiles = { x1y10, x2y10, x3y10, x4y10, x5y10, x6y10, x7y10, x8y10, x9y10, x10y10 };
            Row<TILEITEM> row10lvl1 = new Row<TILEITEM>(y10Tiles);

            Row<TILEITEM>[] allRows = { row1lvl1, row2lvl1, row3lvl1, row4lvl1, row5lvl1, row6lvl1, row7lvl1, row8lvl1, row9lvl1, row10lvl1 };



            // FIXED: now returns the level instead of saving to a local variable
            return new Levels(10, 10, allRows);
        }
        public static Levels CreateLevel2()
        {

            TILEITEM x1y1 = new TILEITEM(1, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x2y1 = new TILEITEM(2, 1, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x3y1 = new TILEITEM(3, 1, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x4y1 = new TILEITEM(4, 1, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x5y1 = new TILEITEM(5, 1, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x6y1 = new TILEITEM(6, 1, "", "   ");
            TILEITEM x7y1 = new TILEITEM(7, 1, "", "   ");
            TILEITEM x8y1 = new TILEITEM(8, 1, "", "   ");
            TILEITEM x9y1 = new TILEITEM(9, 1, "", "   ");
            TILEITEM x10y1 = new TILEITEM(10, 1, "", "   ");
            TILEITEM[] y1Tiles = { x1y1, x2y1, x3y1, x4y1, x5y1, x6y1, x7y1, x8y1, x9y1, x10y1 };
            Row<TILEITEM> row1lvl1 = new Row<TILEITEM>(y1Tiles);

            TILEITEM x1y2 = new TILEITEM(1, 2, "", "",".  ");
            TILEITEM x2y2 = new TILEITEM(2, 2, "", "   ");
            TILEITEM x3y2 = new TILEITEM(3, 2, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x4y2 = new TILEITEM(4, 2, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x5y2 = new TILEITEM(5, 2, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x6y2 = new TILEITEM(6, 2, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x7y2 = new TILEITEM(7, 2, "", "   ");
            TILEITEM x8y2 = new TILEITEM(8, 2, "", "   ");
            TILEITEM x9y2 = new TILEITEM(9, 2, "", "   ");
            TILEITEM x10y2 = new TILEITEM(10, 2, "", "   ");
            TILEITEM[] y2Tiles = { x1y2, x2y2, x3y2, x4y2, x5y2, x6y2, x7y2, x8y2, x9y2, x10y2 };
            Row<TILEITEM> row2lvl1 = new Row<TILEITEM>(y2Tiles);

            TILEITEM x1y3 = new TILEITEM(1, 3, "", "", " . ");
            TILEITEM x2y3 = new TILEITEM(2, 3, "", "   ");
            TILEITEM x3y3 = new TILEITEM(3, 3, "", "   ");
            TILEITEM x4y3 = new TILEITEM(4, 3, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x5y3 = new TILEITEM(5, 3, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x6y3 = new TILEITEM(6, 3, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x7y3 = new TILEITEM(7, 3, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x8y3 = new TILEITEM(8, 3, "", "   ");
            TILEITEM x9y3 = new TILEITEM(9, 3, "", "   ");
            TILEITEM x10y3 = new TILEITEM(10, 3, "", "   ");
            TILEITEM[] y3Tiles = { x1y3, x2y3, x3y3, x4y3, x5y3, x6y3, x7y3, x8y3, x9y3, x10y3 };
            Row<TILEITEM> row3lvl1 = new Row<TILEITEM>(y3Tiles);

            TILEITEM x1y4 = new TILEITEM(1, 4, "", "   ");
            TILEITEM x2y4 = new TILEITEM(2, 4, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x3y4 = new TILEITEM(3, 4, "", "","  '");
            TILEITEM x4y4 = new TILEITEM(4, 4, "", "   ");
            TILEITEM x5y4 = new TILEITEM(5, 4, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x6y4 = new TILEITEM(6, 4, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x7y4 = new TILEITEM(7, 4, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x8y4 = new TILEITEM(8, 4, "Fishing Hut", "Bob's Fishing hut", "[H]", false, false, 14);
            TILEITEM x9y4 = new TILEITEM(9, 4, "", "   ");
            TILEITEM x10y4 = new TILEITEM(10, 4, "", "   ");
            TILEITEM[] y4Tiles = { x1y4, x2y4, x3y4, x4y4, x5y4, x6y4, x7y4, x8y4, x9y4, x10y4 };
            Row<TILEITEM> row4lvl1 = new Row<TILEITEM>(y4Tiles);

            TILEITEM x1y5 = new TILEITEM(1, 5, "", "   ");
            TILEITEM x2y5 = new TILEITEM(2, 5, "", " ' ");
            TILEITEM x3y5 = new TILEITEM(3, 5, "", "   ");
            TILEITEM x4y5 = new TILEITEM(4, 5, "", "   ");
            TILEITEM x5y5 = new TILEITEM(5, 5, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x6y5 = new TILEITEM(6, 5, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x7y5 = new TILEITEM(7, 5, "", " , ");
            TILEITEM x8y5 = new TILEITEM(8, 5, "", "   ");
            TILEITEM x9y5 = new TILEITEM(9, 5, "", "", "'  ");
            TILEITEM x10y5 = new TILEITEM(10, 5, "", "   ");
            TILEITEM[] y5Tiles = { x1y5, x2y5, x3y5, x4y5, x5y5, x6y5, x7y5, x8y5, x9y5, x10y5 };
            Row<TILEITEM> row5lvl1 = new Row<TILEITEM>(y5Tiles);

            TILEITEM x1y6 = new TILEITEM(1, 6, "", "");
            TILEITEM x2y6 = new TILEITEM(2, 6, "", "");
            TILEITEM x3y6 = new TILEITEM(3, 6, "", "");
            TILEITEM x4y6 = new TILEITEM(4, 6, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x5y6 = new TILEITEM(5, 6, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x6y6 = new TILEITEM(6, 6, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x7y6 = new TILEITEM(7, 6, "", "");
            TILEITEM x8y6 = new TILEITEM(8, 6, "", "");
            TILEITEM x9y6 = new TILEITEM(9, 6, "", "");
            TILEITEM x10y6 = new TILEITEM(10, 6, "", "");
            TILEITEM[] y6Tiles = { x1y6, x2y6, x3y6, x4y6, x5y6, x6y6, x7y6, x8y6, x9y6, x10y6 };
            Row<TILEITEM> row6lvl1 = new Row<TILEITEM>(y6Tiles);

            TILEITEM x1y7 = new TILEITEM(1, 7, "", "","';.");
            TILEITEM x2y7 = new TILEITEM(2, 7, "", "");
            TILEITEM x3y7 = new TILEITEM(3, 7, "", "");
            TILEITEM x4y7 = new TILEITEM(4, 7, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x5y7 = new TILEITEM(5, 7, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x6y7 = new TILEITEM(6, 7, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x7y7 = new TILEITEM(7, 7, "", "");
            TILEITEM x8y7 = new TILEITEM(8, 7, "", "");
            TILEITEM x9y7 = new TILEITEM(9, 7, "", "");
            TILEITEM x10y7 = new TILEITEM(10, 7, "", "");
            TILEITEM[] y7Tiles = { x1y7, x2y7, x3y7, x4y7, x5y7, x6y7, x7y7, x8y7, x9y7, x10y7 };
            Row<TILEITEM> row7lvl1 = new Row<TILEITEM>(y7Tiles);

            TILEITEM x1y8 = new TILEITEM(1, 8, "", "",";:;");
            TILEITEM x2y8 = new TILEITEM(2, 8, "", "",";:;");
            TILEITEM x3y8 = new TILEITEM(3, 8, "", "",";:;");
            TILEITEM x4y8 = new TILEITEM(4, 8, "Hut", "Dave's Fish salting hut", "[H]", false, false, 14);
            TILEITEM x5y8 = new TILEITEM(5, 8, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x6y8 = new TILEITEM(6, 8, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x7y8 = new TILEITEM(7, 8, "", "");
            TILEITEM x8y8 = new TILEITEM(8, 8, "", "");
            TILEITEM x9y8 = new TILEITEM(9, 8, "", "");
            TILEITEM x10y8 = new TILEITEM(10, 8, "", "");
            TILEITEM[] y8Tiles = { x1y8, x2y8, x3y8, x4y8, x5y8, x6y8, x7y8, x8y8, x9y8, x10y8 };
            Row<TILEITEM> row8lvl1 = new Row<TILEITEM>(y8Tiles);

            TILEITEM x1y9 = new TILEITEM(1, 9, "", "");
            TILEITEM x2y9 = new TILEITEM(2, 9, "", "");
            TILEITEM x3y9 = new TILEITEM(3, 9, "" , "","';.");
            TILEITEM x4y9 = new TILEITEM(4, 9, "", "","';.");
            TILEITEM x5y9 = new TILEITEM(5, 9, "Broken Bridge", "Looks broken", "[H]", false, true, 20);
            TILEITEM x6y9 = new TILEITEM(6, 9, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x7y9 = new TILEITEM(7, 9, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x8y9 = new TILEITEM(8, 9, "", "", ":.:");
            TILEITEM x9y9 = new TILEITEM(9, 9, "", "", ":::");
            TILEITEM x10y9 = new TILEITEM(10, 9, "", "", ";':");
            TILEITEM[] y9Tiles = { x1y9, x2y9, x3y9, x4y9, x5y9, x6y9, x7y9, x8y9, x9y9, x10y9 };
            Row<TILEITEM> row9lvl1 = new Row<TILEITEM>(y9Tiles);

            TILEITEM x1y10 = new TILEITEM(1, 10, "", "");
            TILEITEM x2y10 = new TILEITEM(2, 10, "", "");
            TILEITEM x3y10 = new TILEITEM(3, 10, "Church", "Looks Derelict", "[C]", false, false, 19);
            TILEITEM x4y10 = new TILEITEM(4, 10, "mountain", "Far too tall to pass over...", "/\\ ", false, true, 0);
            TILEITEM x5y10 = new TILEITEM(5, 10, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x6y10 = new TILEITEM(6, 10, "river", "Far too deep to pass through...", "~~~", false, true, 2);
            TILEITEM x7y10 = new TILEITEM(7, 10, "", "");
            TILEITEM x8y10 = new TILEITEM(8, 10, "", "");
            TILEITEM x9y10 = new TILEITEM(9, 10, "", "");
            TILEITEM x10y10 = new TILEITEM(10, 10, "", "");
            TILEITEM[] y10Tiles = { x1y10, x2y10, x3y10, x4y10, x5y10, x6y10, x7y10, x8y10, x9y10, x10y10 };
            Row<TILEITEM> row10lvl1 = new Row<TILEITEM>(y10Tiles);

            Row<TILEITEM>[] allRows = { row1lvl1, row2lvl1, row3lvl1, row4lvl1, row5lvl1, row6lvl1, row7lvl1, row8lvl1, row9lvl1, row10lvl1 };

            return new Levels(10, 10, allRows);
        }
        public static Levels CreateLevel3()
        {
            TILEITEM x1y1 = new TILEITEM(1, 1, "", "   ");
            TILEITEM x2y1 = new TILEITEM(2, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x3y1 = new TILEITEM(3, 1, "", "   ");
            TILEITEM x4y1 = new TILEITEM(4, 1, "", "   ");
            TILEITEM x5y1 = new TILEITEM(5, 1, "", "   ");
            TILEITEM x6y1 = new TILEITEM(6, 1, "", "   ");
            TILEITEM x7y1 = new TILEITEM(7, 1, "", "   ");
            TILEITEM x8y1 = new TILEITEM(8, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x9y1 = new TILEITEM(9, 1, "", "   ");
            TILEITEM x10y1 = new TILEITEM(10, 1, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y1Tiles = { x1y1, x2y1, x3y1, x4y1, x5y1, x6y1, x7y1, x8y1, x9y1, x10y1 };
            Row<TILEITEM> row1lvl1 = new Row<TILEITEM>(y1Tiles);

            TILEITEM x1y2 = new TILEITEM(1, 2, "", "   ");
            TILEITEM x2y2 = new TILEITEM(2, 2, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x3y2 = new TILEITEM(3, 2, "", "   ");
            TILEITEM x4y2 = new TILEITEM(4, 2, "", "   ");
            TILEITEM x5y2 = new TILEITEM(5, 2, "fountain", "Beautiful", "[0]", false, true,0);
            TILEITEM x6y2 = new TILEITEM(6, 2, "", "   ");
            TILEITEM x7y2 = new TILEITEM(7, 2, "", "   ");
            TILEITEM x8y2 = new TILEITEM(8, 2, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x9y2 = new TILEITEM(9, 2, "", "   ");
            TILEITEM x10y2 = new TILEITEM(10, 2, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y2Tiles = { x1y2, x2y2, x3y2, x4y2, x5y2, x6y2, x7y2, x8y2, x9y2, x10y2 };
            Row<TILEITEM> row2lvl1 = new Row<TILEITEM>(y2Tiles);

            TILEITEM x1y3 = new TILEITEM(1, 3, "", "   ");
            TILEITEM x2y3 = new TILEITEM(2, 3, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x3y3 = new TILEITEM(3, 3, "", "   ");
            TILEITEM x4y3 = new TILEITEM(4, 3, "", "   ");
            TILEITEM x5y3 = new TILEITEM(5, 3, "", "   ");
            TILEITEM x6y3 = new TILEITEM(6, 3, "", "   ");
            TILEITEM x7y3 = new TILEITEM(7, 3, "", "   ");
            TILEITEM x8y3 = new TILEITEM(8, 3, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x9y3 = new TILEITEM(9, 3, "", "   ");
            TILEITEM x10y3 = new TILEITEM(10, 3, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y3Tiles = { x1y3, x2y3, x3y3, x4y3, x5y3, x6y3, x7y3, x8y3, x9y3, x10y3 };
            Row<TILEITEM> row3lvl1 = new Row<TILEITEM>(y3Tiles);

            TILEITEM x1y4 = new TILEITEM(1, 4, "", "   ");
            TILEITEM x2y4 = new TILEITEM(2, 4, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x3y4 = new TILEITEM(3, 4, "", "   ");
            TILEITEM x4y4 = new TILEITEM(4, 4, "", "   ");
            TILEITEM x5y4 = new TILEITEM(5, 4, "Mansion Entrance", "door", "/ \\", false, false, 17);
            TILEITEM x6y4 = new TILEITEM(6, 4, "", "   ");
            TILEITEM x7y4 = new TILEITEM(7, 4, "", "   ");
            TILEITEM x8y4 = new TILEITEM(8, 4, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x9y4 = new TILEITEM(9, 4, "", "", "   ");
            TILEITEM x10y4 = new TILEITEM(10, 4, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y4Tiles = { x1y4, x2y4, x3y4, x4y4, x5y4, x6y4, x7y4, x8y4, x9y4, x10y4 };
            Row<TILEITEM> row4lvl1 = new Row<TILEITEM>(y4Tiles);

            TILEITEM x1y5 = new TILEITEM(1, 5, "", "   ");
            TILEITEM x2y5 = new TILEITEM(2, 5, "", "   ");
            TILEITEM x3y5 = new TILEITEM(3, 5, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x4y5 = new TILEITEM(4, 5, "mansion", "seems fancy", "===", false, true, 0);
            TILEITEM x5y5 = new TILEITEM(5, 5, "mansion", "seems fancy", "===", false, true, 0);
            TILEITEM x6y5 = new TILEITEM(6, 5, "mansion", "seems fancy", "===", false, true, 0);
            TILEITEM x7y5 = new TILEITEM(7, 5, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x8y5 = new TILEITEM(8, 5, "", "", "   ");
            TILEITEM x9y5 = new TILEITEM(9, 5, "", "", "   ");
            TILEITEM x10y5 = new TILEITEM(10, 5, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y5Tiles = { x1y5, x2y5, x3y5, x4y5, x5y5, x6y5, x7y5, x8y5, x9y5, x10y5 };
            Row<TILEITEM> row5lvl1 = new Row<TILEITEM>(y5Tiles);

            TILEITEM x1y6 = new TILEITEM(1, 6, "", "   ");
            TILEITEM x2y6 = new TILEITEM(2, 6, "", "   ");
            TILEITEM x3y6 = new TILEITEM(3, 6, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x4y6 = new TILEITEM(4, 6, "mansion", "seems fancy", "===", false, true, 0);
            TILEITEM x5y6 = new TILEITEM(5, 6, "mansion", "seems fancy", "===", false, true, 0);
            TILEITEM x6y6 = new TILEITEM(6, 6, "mansion", "seems fancy", "===", false, true, 0);
            TILEITEM x7y6 = new TILEITEM(7, 6, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x8y6 = new TILEITEM(8, 6, "", "   ");
            TILEITEM x9y6 = new TILEITEM(9, 6, "", "   ");
            TILEITEM x10y6 = new TILEITEM(10, 6, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y6Tiles = { x1y6, x2y6, x3y6, x4y6, x5y6, x6y6, x7y6, x8y6, x9y6, x10y6 };
            Row<TILEITEM> row6lvl1 = new Row<TILEITEM>(y6Tiles);

            TILEITEM x1y7 = new TILEITEM(1, 7, "", "   ");
            TILEITEM x2y7 = new TILEITEM(2, 7, "cleaning staff hut", "looks sad", "[H]", false, false, 19);
            TILEITEM x3y7 = new TILEITEM(3, 7, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x4y7 = new TILEITEM(4, 7, "mansion", "seems fancy", "===", false, true, 0);
            TILEITEM x5y7 = new TILEITEM(5, 7, "mansion", "seems fancy", "===", false, true, 0);
            TILEITEM x6y7 = new TILEITEM(6, 7, "mansion", "seems fancy", "===", false, true, 0);
            TILEITEM x7y7 = new TILEITEM(7, 7, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x8y7 = new TILEITEM(8, 7, "", "   ");
            TILEITEM x9y7 = new TILEITEM(9, 7, "", "   ");
            TILEITEM x10y7 = new TILEITEM(10, 7, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y7Tiles = { x1y7, x2y7, x3y7, x4y7, x5y7, x6y7, x7y7, x8y7, x9y7, x10y7 };
            Row<TILEITEM> row7lvl1 = new Row<TILEITEM>(y7Tiles);

            TILEITEM x1y8 = new TILEITEM(1, 8, "", "   ");
            TILEITEM x2y8 = new TILEITEM(2, 8, "", "   "); 
            TILEITEM x3y8 = new TILEITEM(3, 8, "", "   ");
            TILEITEM x4y8 = new TILEITEM(4, 8, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x5y8 = new TILEITEM(5, 8, "mansion entrance", "big door", "/ \\", false, false, 18);
            TILEITEM x6y8 = new TILEITEM(6, 8, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x7y8 = new TILEITEM(7, 8, "", "", "   ");
            TILEITEM x8y8 = new TILEITEM(8, 8, "", "", "   ");
            TILEITEM x9y8 = new TILEITEM(9, 8, "", "", "   ");
            TILEITEM x10y8 = new TILEITEM(10, 8, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y8Tiles = { x1y8, x2y8, x3y8, x4y8, x5y8, x6y8, x7y8, x8y8, x9y8, x10y8 };
            Row<TILEITEM> row8lvl1 = new Row<TILEITEM>(y8Tiles);

            TILEITEM x1y9 = new TILEITEM(1, 9, "", "   ");
            TILEITEM x2y9 = new TILEITEM(2, 9, "", "   ");
            TILEITEM x3y9 = new TILEITEM(3, 9, "", "   ");
            TILEITEM x4y9 = new TILEITEM(4, 9, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x5y9 = new TILEITEM(5, 9, "", "", "-. ");  
            TILEITEM x6y9 = new TILEITEM(6, 9, "forest", "Far too dense too pass through", "###", false, true, 1);
            TILEITEM x7y9 = new TILEITEM(7, 9, "", "   ");
            TILEITEM x8y9 = new TILEITEM(8, 9, "", "   ");
            TILEITEM x9y9 = new TILEITEM(9, 9, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x10y9 = new TILEITEM(10, 9, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y9Tiles = { x1y9, x2y9, x3y9, x4y9, x5y9, x6y9, x7y9, x8y9, x9y9, x10y9 };
            Row<TILEITEM> row9lvl1 = new Row<TILEITEM>(y9Tiles);

            TILEITEM x1y10 = new TILEITEM(1, 10, "", "   ");
            TILEITEM x2y10 = new TILEITEM(2, 10, "", "   ");
            TILEITEM x3y10 = new TILEITEM(3, 10, "", "   ");
            TILEITEM x4y10 = new TILEITEM(4, 10, "", "   ");
            TILEITEM x5y10 = new TILEITEM(5, 10, "", "   ");
            TILEITEM x6y10 = new TILEITEM(6, 10, "", "   ");
            TILEITEM x7y10 = new TILEITEM(7, 10, "", "   ");
            TILEITEM x8y10 = new TILEITEM(8, 10, "", "   ");
            TILEITEM x9y10 = new TILEITEM(9, 10, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x10y10 = new TILEITEM(10, 10, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y10Tiles = { x1y10, x2y10, x3y10, x4y10, x5y10, x6y10, x7y10, x8y10, x9y10, x10y10 };
            Row<TILEITEM> row10lvl1 = new Row<TILEITEM>(y10Tiles);

            Row<TILEITEM>[] allRows = { row1lvl1, row2lvl1, row3lvl1, row4lvl1, row5lvl1, row6lvl1, row7lvl1, row8lvl1, row9lvl1, row10lvl1 };

            return new Levels(10, 10, allRows);
        }
        public static Levels CreateLevel4()
        {
            TILEITEM x1y1 = new TILEITEM(1, 1, "", "");
            TILEITEM x2y1 = new TILEITEM(2, 1, "", "");
            TILEITEM x3y1 = new TILEITEM(3, 1, "", "");
            TILEITEM x4y1 = new TILEITEM(4, 1, "", "");
            TILEITEM x5y1 = new TILEITEM(5, 1, "", "");
            TILEITEM x6y1 = new TILEITEM(6, 1, "", "");
            TILEITEM x7y1 = new TILEITEM(7, 1, "", "");
            TILEITEM x8y1 = new TILEITEM(8, 1, "", "");
            TILEITEM x9y1 = new TILEITEM(9, 1, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x10y1 = new TILEITEM(10, 1, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y1Tiles = { x1y1, x2y1, x3y1, x4y1, x5y1, x6y1, x7y1, x8y1, x9y1, x10y1 };
            Row<TILEITEM> row1lvl1 = new Row<TILEITEM>(y1Tiles);

            TILEITEM x1y2 = new TILEITEM(1, 2, "", "");
            TILEITEM x2y2 = new TILEITEM(2, 2, "", "");
            TILEITEM x3y2 = new TILEITEM(3, 2, "", "");
            TILEITEM x4y2 = new TILEITEM(4, 2, "", "");
            TILEITEM x5y2 = new TILEITEM(5, 2, "Witches Hut", "SpoOoOoOOOKY", "[H]", false, false, 11);
            TILEITEM x6y2 = new TILEITEM(6, 2, "", "");
            TILEITEM x7y2 = new TILEITEM(7, 2, "", "");
            TILEITEM x8y2 = new TILEITEM(8, 2, "", "");
            TILEITEM x9y2 = new TILEITEM(9, 2, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x10y2 = new TILEITEM(10, 2, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y2Tiles = { x1y2, x2y2, x3y2, x4y2, x5y2, x6y2, x7y2, x8y2, x9y2, x10y2 };
            Row<TILEITEM> row2lvl1 = new Row<TILEITEM>(y2Tiles);

            TILEITEM x1y3 = new TILEITEM(1, 3, "", "");
            TILEITEM x2y3 = new TILEITEM(2, 3, "", "");
            TILEITEM x3y3 = new TILEITEM(3, 3, "Witches Hut", "SpoOoOoOOOKY", "[H]", false, false, 11);
            TILEITEM x4y3 = new TILEITEM(4, 3, "", "");
            TILEITEM x5y3 = new TILEITEM(5, 3, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x6y3 = new TILEITEM(6, 3, "", "");
            TILEITEM x7y3 = new TILEITEM(7, 3, "", "");
            TILEITEM x8y3 = new TILEITEM(8, 3, "Witches Hut", "SpoOoOoOOOKY", "[H]", false, false, 11);
            TILEITEM x9y3 = new TILEITEM(9, 3, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x10y3 = new TILEITEM(10, 3, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y3Tiles = { x1y3, x2y3, x3y3, x4y3, x5y3, x6y3, x7y3, x8y3, x9y3, x10y3 };
            Row<TILEITEM> row3lvl1 = new Row<TILEITEM>(y3Tiles);

            TILEITEM x1y4 = new TILEITEM(1, 4, "", "");
            TILEITEM x2y4 = new TILEITEM(2, 4, "", "");
            TILEITEM x3y4 = new TILEITEM(3, 4, "Witches Hut", "SpoOoOoOOOKY", "[H]", false, false, 11);
            TILEITEM x4y4 = new TILEITEM(4, 4, "", "");
            TILEITEM x5y4 = new TILEITEM(5, 4, "Witches Hut", "SpoOoOoOOOKY", "[H]", false, false, 11);
            TILEITEM x6y4 = new TILEITEM(6, 4, "", "");
            TILEITEM x7y4 = new TILEITEM(7, 4, "", "");
            TILEITEM x8y4 = new TILEITEM(8, 4, "", "");
            TILEITEM x9y4 = new TILEITEM(9, 4, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x10y4 = new TILEITEM(10, 4, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y4Tiles = { x1y4, x2y4, x3y4, x4y4, x5y4, x6y4, x7y4, x8y4, x9y4, x10y4 };
            Row<TILEITEM> row4lvl1 = new Row<TILEITEM>(y4Tiles);

            TILEITEM x1y5 = new TILEITEM(1, 5, "", "");
            TILEITEM x2y5 = new TILEITEM(2, 5, "", "");
            TILEITEM x3y5 = new TILEITEM(3, 5, "", "");
            TILEITEM x4y5 = new TILEITEM(4, 5, "", "");
            TILEITEM x5y5 = new TILEITEM(5, 5, "", "");
            TILEITEM x6y5 = new TILEITEM(6, 5, "", "");
            TILEITEM x7y5 = new TILEITEM(7, 5, "", "");
            TILEITEM x8y5 = new TILEITEM(8, 5, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x9y5 = new TILEITEM(9, 5, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x10y5 = new TILEITEM(10, 5, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y5Tiles = { x1y5, x2y5, x3y5, x4y5, x5y5, x6y5, x7y5, x8y5, x9y5, x10y5 };
            Row<TILEITEM> row5lvl1 = new Row<TILEITEM>(y5Tiles);

            TILEITEM x1y6 = new TILEITEM(1, 6, "", "");
            TILEITEM x2y6 = new TILEITEM(2, 6, "", "");
            TILEITEM x3y6 = new TILEITEM(3, 6, "", "");
            TILEITEM x4y6 = new TILEITEM(4, 6, "", "");
            TILEITEM x5y6 = new TILEITEM(5, 6, "", "");
            TILEITEM x6y6 = new TILEITEM(6, 6, "", "");
            TILEITEM x7y6 = new TILEITEM(7, 6, "", "");
            TILEITEM x8y6 = new TILEITEM(8, 6, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x9y6 = new TILEITEM(9, 6, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x10y6 = new TILEITEM(10, 6, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y6Tiles = { x1y6, x2y6, x3y6, x4y6, x5y6, x6y6, x7y6, x8y6, x9y6, x10y6 };
            Row<TILEITEM> row6lvl1 = new Row<TILEITEM>(y6Tiles);

            TILEITEM x1y7 = new TILEITEM(1, 7, "", "");
            TILEITEM x2y7 = new TILEITEM(2, 7, "", "");
            TILEITEM x3y7 = new TILEITEM(3, 7, "", "");
            TILEITEM x4y7 = new TILEITEM(4, 7, "cleaning staff hut", "looks sad", "[H]", false, false, 19);
            TILEITEM x5y7 = new TILEITEM(5, 7, "", "");
            TILEITEM x6y7 = new TILEITEM(6, 7, "", "");
            TILEITEM x7y7 = new TILEITEM(7, 7, "", "");
            TILEITEM x8y7 = new TILEITEM(8, 7, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x9y7 = new TILEITEM(9, 7, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x10y7 = new TILEITEM(10, 7, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y7Tiles = { x1y7, x2y7, x3y7, x4y7, x5y7, x6y7, x7y7, x8y7, x9y7, x10y7 };
            Row<TILEITEM> row7lvl1 = new Row<TILEITEM>(y7Tiles);

            TILEITEM x1y8 = new TILEITEM(1, 8, "", "");
            TILEITEM x2y8 = new TILEITEM(2, 8, "", "");
            TILEITEM x3y8 = new TILEITEM(3, 8, "", "");
            TILEITEM x4y8 = new TILEITEM(4, 8, "", "");
            TILEITEM x5y8 = new TILEITEM(5, 8, "", "");
            TILEITEM x6y8 = new TILEITEM(6, 8, "", "");
            TILEITEM x7y8 = new TILEITEM(7, 8, "mansion entrance", "big door", "/ \\", false, false, 18);
            TILEITEM x8y8 = new TILEITEM(8, 8, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x9y8 = new TILEITEM(9, 8, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM x10y8 = new TILEITEM(10, 8, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y8Tiles = { x1y8, x2y8, x3y8, x4y8, x5y8, x6y8, x7y8, x8y8, x9y8, x10y8 };
            Row<TILEITEM> row8lvl1 = new Row<TILEITEM>(y8Tiles);

            TILEITEM x1y9 = new TILEITEM(1, 9, "", "", ":::");
            TILEITEM x2y9 = new TILEITEM(2, 9, "", "", ":::");
            TILEITEM x3y9 = new TILEITEM(3, 9, "", "", ":::");
            TILEITEM x4y9 = new TILEITEM(4, 9, "", "", ":::");
            TILEITEM x5y9 = new TILEITEM(5, 9, "", "", ":::");
            TILEITEM x6y9 = new TILEITEM(6, 9, "", "", ":::");
            TILEITEM x7y9 = new TILEITEM(7, 9, "", "", ":::");
            TILEITEM x8y9 = new TILEITEM(8, 9, "bridge", "looks sturdy", "===", false, false, 0);
            TILEITEM x9y9 = new TILEITEM(9, 9, "bridge", "looks sturdy", "===", false, false, 0);
            TILEITEM x10y9 = new TILEITEM(10, 9, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);
            TILEITEM[] y9Tiles = { x1y9, x2y9, x3y9, x4y9, x5y9, x6y9, x7y9, x8y9, x9y9, x10y9 };
            Row<TILEITEM> row9lvl1 = new Row<TILEITEM>(y9Tiles);

            TILEITEM x1y10 = new TILEITEM(1, 10, "", "   ");
            TILEITEM x2y10 = new TILEITEM(2, 10, "", "   ");
            TILEITEM x3y10 = new TILEITEM(3, 10, "", "   ");
            TILEITEM x4y10 = new TILEITEM(4, 10, "", "   ");
            TILEITEM x5y10 = new TILEITEM(5, 10, "port", "looks sturdy", "|||", false, true, 0);
            TILEITEM x6y10 = new TILEITEM(6, 10, "port entrance", "big door", "/ \\", false, false, 18);
            TILEITEM x7y10 = new TILEITEM(7, 10, "port", "looks sturdy", "|||", false, true, 0);
            TILEITEM x8y10 = new TILEITEM(8, 10, "bridge", "looks sturdy", "===", false, false, 0);
            TILEITEM x9y10 = new TILEITEM(9, 10, "bridge", "looks sturdy", "===", false, false, 0);
            TILEITEM x10y10 = new TILEITEM(10, 10, "ocean", "Far too deep to pass through...", "~~~", false, true, 3);

            TILEITEM[] y10Tiles = { x1y10, x2y10, x3y10, x4y10, x5y10, x6y10, x7y10, x8y10, x9y10, x10y10 };

            Row<TILEITEM> row10lvl1 = new Row<TILEITEM>(y10Tiles);

            Row<TILEITEM>[] allRows = { row1lvl1, row2lvl1, row3lvl1, row4lvl1, row5lvl1, row6lvl1, row7lvl1, row8lvl1, row9lvl1, row10lvl1 };

            return new Levels(10, 10, allRows);
        }



        // --LEVEL ONE BUILDINGS--
        public static Levels CreateForest1()
        {
            TILEITEM x1y1 = new TILEITEM(1, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x2y1 = new TILEITEM(2, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x3y1 = new TILEITEM(3, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x4y1 = new TILEITEM(4, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x5y1 = new TILEITEM(5, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x6y1 = new TILEITEM(6, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);

            TILEITEM[] y1Tiles = { x1y1, x2y1, x3y1, x4y1, x5y1, x6y1};
            Row<TILEITEM> row1lvl1 = new Row<TILEITEM>(y1Tiles);

            TILEITEM x1y2 = new TILEITEM(1, 2, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x2y2 = new TILEITEM(2, 2, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x3y2 = new TILEITEM(3, 2, "", "   ");
            TILEITEM x4y2 = new TILEITEM(4, 2, "", "   ");
            TILEITEM x5y2 = new TILEITEM(5, 2, "", "   ");
            TILEITEM x6y2 = new TILEITEM(6, 2, "", "   ");

            TILEITEM[] y2Tiles = { x1y2, x2y2, x3y2, x4y2, x5y2, x6y2};
            Row<TILEITEM> row2lvl1 = new Row<TILEITEM>(y2Tiles);

            TILEITEM x1y3 = new TILEITEM(1, 3, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x2y3 = new TILEITEM(2, 3, "", "   ");
            TILEITEM x3y3 = new TILEITEM(3, 3, "", "   ");
            TILEITEM x4y3 = new TILEITEM(4, 3, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x5y3 = new TILEITEM(5, 3, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x6y3 = new TILEITEM(6, 3, "", "   ");

            TILEITEM[] y3Tiles = { x1y3, x2y3, x3y3, x4y3, x5y3, x6y3};
            Row<TILEITEM> row3lvl1 = new Row<TILEITEM>(y3Tiles);

            TILEITEM x1y4 = new TILEITEM(1, 4, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x2y4 = new TILEITEM(2, 4, "", "   ");
            TILEITEM x3y4 = new TILEITEM(3, 4, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x4y4 = new TILEITEM(4, 4, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x5y4 = new TILEITEM(5, 4, "", "   ");
            TILEITEM x6y4 = new TILEITEM(6, 4, "", "   ");

            TILEITEM[] y4Tiles = { x1y4, x2y4, x3y4, x4y4, x5y4, x6y4};
            Row<TILEITEM> row4lvl1 = new Row<TILEITEM>(y4Tiles);

            TILEITEM x1y5 = new TILEITEM(1, 5, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x2y5 = new TILEITEM(2, 5, "", "   ");
            TILEITEM x3y5 = new TILEITEM(3, 5, "", "   ");
            TILEITEM x4y5 = new TILEITEM(4, 5, "", "   ");
            TILEITEM x5y5 = new TILEITEM(5, 5, "", "   ");
            TILEITEM x6y5 = new TILEITEM(6, 5, "", "   ");
          
            TILEITEM[] y5Tiles = { x1y5, x2y5, x3y5, x4y5, x5y5, x6y5};
            Row<TILEITEM> row5lvl1 = new Row<TILEITEM>(y5Tiles);


            TILEITEM x1y6 = new TILEITEM(1, 6, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x2y6 = new TILEITEM(2, 6, "Forest Exit", "leave?", "[E]", false, false, 13);
            TILEITEM x3y6 = new TILEITEM(3, 6, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x4y6 = new TILEITEM(4, 6, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x5y6 = new TILEITEM(5, 6, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x6y6 = new TILEITEM(6, 6, "forest", "Far too dense", "###", false, true, 1);

            TILEITEM[] y6Tiles = { x1y6, x2y6, x3y6, x4y6, x5y6, x6y6 };
            Row<TILEITEM> row6lvl1 = new Row<TILEITEM>(y6Tiles);



            Row<TILEITEM>[] allRows = { row1lvl1, row2lvl1, row3lvl1, row4lvl1, row5lvl1, row6lvl1};

           
            return new Levels(6, 6, allRows);
        }
        public static Levels CreateForest2()
        {
            TILEITEM x1y1 = new TILEITEM(1, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x2y1 = new TILEITEM(2, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x3y1 = new TILEITEM(3, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x4y1 = new TILEITEM(4, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x5y1 = new TILEITEM(5, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);
            TILEITEM x6y1 = new TILEITEM(6, 1, "forest", "Far too dense to pass through...", "###", false, true, 1);

            TILEITEM[] y1Tiles = { x1y1, x2y1, x3y1, x4y1, x5y1, x6y1 };
            Row<TILEITEM> row1lvl1 = new Row<TILEITEM>(y1Tiles);

            TILEITEM x1y2 = new TILEITEM(1, 2, "", "   ");
            TILEITEM x2y2 = new TILEITEM(2, 2, "", "   ");
            TILEITEM x3y2 = new TILEITEM(3, 2, "", "   ");
            TILEITEM x4y2 = new TILEITEM(4, 2, "", "   ");
            TILEITEM x5y2 = new TILEITEM(5, 2, "", "   ");
            TILEITEM x6y2 = new TILEITEM(6, 2, "forest", "Far too dense to pass through...", "###", false, true, 1);

            TILEITEM[] y2Tiles = { x1y2, x2y2, x3y2, x4y2, x5y2, x6y2 };
            Row<TILEITEM> row2lvl1 = new Row<TILEITEM>(y2Tiles);

            TILEITEM x1y3 = new TILEITEM(1, 3, "", "   ");
            TILEITEM x2y3 = new TILEITEM(2, 3, "", "   ");
            TILEITEM x3y3 = new TILEITEM(3, 3, "", "   ");
            TILEITEM x4y3 = new TILEITEM(4, 3, "", "   ");
            TILEITEM x5y3 = new TILEITEM(5, 3, "", "   ");
            TILEITEM x6y3 = new TILEITEM(6, 3, "forest", "Far too dense to pass through...", "###", false, true, 1);

            TILEITEM[] y3Tiles = { x1y3, x2y3, x3y3, x4y3, x5y3, x6y3 };
            Row<TILEITEM> row3lvl1 = new Row<TILEITEM>(y3Tiles);

            TILEITEM x1y4 = new TILEITEM(1, 4, "", "   ");
            TILEITEM x2y4 = new TILEITEM(2, 4, "", "   ");
            TILEITEM x3y4 = new TILEITEM(3, 4, "", "   ");
            TILEITEM x4y4 = new TILEITEM(4, 4, "", "   ");
            TILEITEM x5y4 = new TILEITEM(5, 4, "", "   ");
            TILEITEM x6y4 = new TILEITEM(6, 4, "forest", "Far too dense to pass through...", "###", false, true, 1);

            TILEITEM[] y4Tiles = { x1y4, x2y4, x3y4, x4y4, x5y4, x6y4 };
            Row<TILEITEM> row4lvl1 = new Row<TILEITEM>(y4Tiles);

            TILEITEM x1y5 = new TILEITEM(1, 5, "", "   ");
            TILEITEM x2y5 = new TILEITEM(2, 5, "", "   ");
            TILEITEM x3y5 = new TILEITEM(3, 5, "", "   ");
            TILEITEM x4y5 = new TILEITEM(4, 5, "", "   ");
            TILEITEM x5y5 = new TILEITEM(5, 5, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x6y5 = new TILEITEM(6, 5, "forest", "Far too dense to pass through...", "###", false, true, 1);

            TILEITEM[] y5Tiles = { x1y5, x2y5, x3y5, x4y5, x5y5, x6y5 };
            Row<TILEITEM> row5lvl1 = new Row<TILEITEM>(y5Tiles);


            TILEITEM x1y6 = new TILEITEM(1, 6, "", "   ");
            TILEITEM x2y6 = new TILEITEM(2, 6, "", "   ");
            TILEITEM x3y6 = new TILEITEM(3, 6, "", "   ");
            TILEITEM x4y6 = new TILEITEM(4, 6, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x5y6 = new TILEITEM(5, 6, "forest", "Far too dense", "###", false, true, 1);
            TILEITEM x6y6 = new TILEITEM(6, 6, "forest", "Far too dense", "###", false, true, 1);

            TILEITEM[] y6Tiles = { x1y6, x2y6, x3y6, x4y6, x5y6, x6y6 };
            Row<TILEITEM> row6lvl1 = new Row<TILEITEM>(y6Tiles);



            Row<TILEITEM>[] allRows = { row1lvl1, row2lvl1, row3lvl1, row4lvl1, row5lvl1, row6lvl1 };


            return new Levels(6, 6, allRows);
        }
        public static Levels Createhut1()
        {
            

            TILEITEM x1y1 = new TILEITEM(1, 1, "WALL","", "███", false, true);
            TILEITEM x2y1 = new TILEITEM(2, 1, "Hut Exit", "leave?", "[E]", false, false, 15);
            TILEITEM x3y1 = new TILEITEM(3, 1, "WALL", "", "███", false, true);

            TILEITEM[] y1Tiles = { x1y1, x2y1, x3y1};
            Row<TILEITEM> row1lvl1 = new Row<TILEITEM>(y1Tiles);

            TILEITEM x1y2 = new TILEITEM(1, 2, "", "   ");
            TILEITEM x2y2 = new TILEITEM(2, 2, "", "   ");
            TILEITEM x3y2 = new TILEITEM(3, 2, "", "   ");

            TILEITEM[] y2Tiles = { x1y2, x2y2, x3y2};
            Row<TILEITEM> row2lvl1 = new Row<TILEITEM>(y2Tiles);

            TILEITEM x1y3 = new TILEITEM(1, 3, "desk","Theres a poem on it", "h∏ ",false, false);
            TILEITEM x2y3 = new TILEITEM(2, 3, "", "   ");
            TILEITEM x3y3 = new TILEITEM(3, 3, "", "   ");

            TILEITEM[] y3Tiles = { x1y3, x2y3, x3y3};
            Row<TILEITEM> row3lvl1 = new Row<TILEITEM>(y3Tiles);

            TILEITEM x1y4 = new TILEITEM(1, 4, "", "   ");
            TILEITEM x2y4 = new TILEITEM(2, 4, "", "   ");
            TILEITEM x3y4 = new TILEITEM(3, 4, "chest", "It's Locked", "[~)", false, true, 16);


            TILEITEM[] y4Tiles = { x1y4, x2y4, x3y4};
            Row<TILEITEM> row4lvl1 = new Row<TILEITEM>(y4Tiles);



            Row<TILEITEM>[] allRows = { row1lvl1, row2lvl1, row3lvl1, row4lvl1,};


            return new Levels(3, 4, allRows);

        }







        //insert two integers. then taking the level the player is currently in and finsing it in the global levels array.
        //find said tile
        public static TILEITEM GetTileAtPosition(int x, int y)
        {

            Levels currentLevel = Program.allLevels[Program.player1.currentLevel - 1];

            //incase a tile is entered that has a broken value.
            if (x < 1 || y < 1 || x > currentLevel.GetX() || y > currentLevel.GetY())
            {
                return null; // out of bounds
            }
            //MINUS AS ITS IN AN ARRAY AND SO THE LIST STARTS AT 0
            //access the given rowtile item equevelint to the players Y
            //then return the tile which is an instance of that row equal to the players x - 1
            Row<TILEITEM> row = currentLevel.allRows[y - 1];
            return row.Tiles[x - 1];
        }


        public bool IsSolid(int x, int y)
        {
            //this code feels unecessary--
            if (x < 1 || y < 1 || x > this.GetX() || y > this.GetY())
            {
                return true;
            }
            //--

            //
            Row<TILEITEM> row = allRows[y - 1];
            TILEITEM tile = row.Tiles[x - 1];
            //this is bollean in all tiles
            return tile.solid;
        }






        public int GetX() { return x; }
        public int GetY() { return y; }
        public Row<TILEITEM>[] GetAllRows() { return allRows; }

        // Setters
        public void SetX(int value) { x = value; }
        public void SetY(int value) { y = value; }
        public void SetAllRows(Row<TILEITEM>[] value) { allRows = value; }


    }
}