using BUILDINGBRIDGES;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.WebRequestMethods;

public class Row<TILE>
{
    public TILE[] Tiles;
    public string returnString;
    public int currentTile;
    public Row(TILE[] tiles)
    {
        Tiles = tiles;
    }


    public string returnRowStringTile(Row<TILEITEM> currentRow, int currentTile)
    {
        return currentRow.Tiles[currentTile].tileString;
    }


}


