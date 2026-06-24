using System;
using System.Collections.Generic;
using System.Text;

namespace BUILDINGBRIDGES
{
    public class Player
    {
        public int currentLevel;
        public int playerY;
        public int playerX;

        public bool hasBag;
        public bool hasAxe;
        public bool hasRod;
        public string lastItem;
        public int ppl;
        public int found;
        public string name;

        // CONSTRUCTOR
        public Player(int currentLevel, int playerY, int playerX, bool hasBag, bool hasAxe, bool hasRod, string lastItem, int ppl, int found, string name)
        {
            this.currentLevel = currentLevel;
            this.playerY = playerY;
            this.playerX = playerX;
            this.hasBag = hasBag;
            this.hasAxe = hasAxe;
            this.hasRod = hasRod;
            this.lastItem = lastItem;
            this.ppl = ppl;
            this.found = found;
            this.name = name;
        }

        // GETTERS
        public int GetCurrentLevel() { return currentLevel; }
        public int GetPlayerY() { return playerY; }
        public int GetPlayerX() { return playerX; }
        public bool GetHasBag() { return hasBag; }
        public bool GetHasAxe() { return hasAxe; }
        public bool GetHasRod() { return hasRod; }
        public string GetLastItem() { return lastItem; }
        public int GetPpl() { return ppl; }
        public int GetFound() { return found; }
        public string GetName() { return name; }

        // SETTERS
        public void SetCurrentLevel(int newCurrentLevel) { currentLevel = newCurrentLevel; }
        public void SetPlayerY(int newPlayerY) { playerY = newPlayerY; }
        public void SetPlayerX(int newPlayerX) { playerX = newPlayerX; }
        public void SetHasBag(bool newHasBag) { hasBag = newHasBag; }
        public void SetHasAxe(bool newHasAxe) { hasAxe = newHasAxe; }
        public void SetHasRod(bool newHasRod) { hasRod = newHasRod; }
        public void SetLastItem(string newLastItem) { lastItem = newLastItem; }
        public void SetPpl(int newPpl) { ppl = newPpl; }
        public void SetFound(int newFound) { found = newFound; }
        public void SetName(string newName) { name = newName; }
    }
}