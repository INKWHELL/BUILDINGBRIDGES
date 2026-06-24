using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using System.Xml.Schema;

namespace BUILDINGBRIDGES
{
    public class TILEITEM
    {
        // x y , name , description, tileString, 
        //pick up?, solid?, interaction number.
        public int x;
        public int y;
        public string name;
        public string description;// 24 characters most
        public string tileString;
        public bool BPkdUp; 
        public bool solid;
        public int interactionNumber;
        

        public TILEITEM(int x,int y,string name, string description, string tileString = "   ", bool BPkdUp = false,bool solid = false,int interactionNumber = 0)
        {
            this.x = x;
            this.y = y;
            this.name = name;
            this.description = description; 
            this.tileString = tileString;
            this.BPkdUp = BPkdUp;
            this.solid = solid;
            this.interactionNumber = interactionNumber;



        }

        // GETTERS
        public int GetX() { return x; }
        public int GetY() { return y; }
        public string GetName() { return name; }
        public string GetDescription() { return description; }
        public string GetTileString() { return tileString; }
        public bool GetBPkdUp() { return BPkdUp; }
        public bool GetSolid() { return solid; }
        public int GetInteractionNumber() { return interactionNumber; }

        // SETTERS
        public void SetX(int value) { x = value; }
        public void SetY(int value) { y = value; }
        public void SetName(string value) { name = value; }
        public void SetDescription(string value) { description = value; }
        public void SetTileString(string value) { tileString = value; }
        public void SetBPkdUp(bool value) { BPkdUp = value; }
        public void SetSolid(bool value) { solid = value; }
        public void SetInteractionNumber(int value) { interactionNumber = value; }















    }







}
