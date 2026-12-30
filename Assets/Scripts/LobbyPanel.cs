using Tuning = ClockOut.Difficulty;
using UnityEngine;
using static UnityEngine.Mathf;
using View=ClockOut.OfficeEncounter.View;

namespace ClockOut
{
    sealed partial class AccessDisplay
    {
        static readonly Rect PressZone=new(105,597,546,108), DrawerHit=new(254,223,248,239);
        void LobbyPanel(OfficeEncounter g)
        {
            if(g.Panel==View.Scanner)
            {
                GUI.DrawTextureWithTexCoords(new Rect(64,161,334,334),liftParts,PartUV(0));
                Item(new Rect(410,183,275,276),1);
                TextAt(new Rect(60,515,636,134),"SCANNER DAMAGED    /    MANUAL OVERRIDE",33,amber);
                return;
            }
            if(g.Panel==View.Reception)
            {
                Fill(new Rect(70,151,616,435),steel,8);
                Fill(new Rect(82,163,592,411),ink,6);
                if(g.DrawerKey)Item(DrawerHit,2);
                Item(new Rect(84,115+323*g.Lift,588,510-261*g.Lift),3);
                TextAt(new Rect(30,643,696,65),g.DrawerKey?"Set the key on the counter   /   Tap or E":"Pull open the drawer",28,paper);
                return;
            }
            GUI.DrawTextureWithTexCoords(new Rect(161,94,434,434),kit4,UV(4));
            var center=new Vector2(378,311);
            Vector2 Radial(float angle)=>new Vector2(Sin(angle*Deg2Rad),-Cos(angle*Deg2Rad));
            for(int i=68-Tuning.AlarmArc;i<=68+Tuning.AlarmArc;i+=2)
            {
                var p=center+Radial(i)*151;
                Fill(new Rect(p.x-14,p.y-14,28,28),new Color(.02f,.49f,.23f),14);
            }
            Vector2 axis=Radial(g.Needle);
            for(int i=0;i<=176;i+=4)
            {
                var p=center+axis*i;
                Fill(new Rect(p.x-6,p.y-6,12,12),ink,6);
            }
            for(int i=0;i<=176;i+=4)
            {
                var p=center+axis*i;
                Fill(new Rect(p.x-3,p.y-3,6,6),new Color(.87f,.08f,.03f),3);
            }
            Fill(new Rect(359,292,38,38),steel,19);
            TextAt(new Rect(45,514,666,71),"WIND ON GREEN     •     "+g.Winds+" / 3",27,paper);
            Fill(PressZone,g.Penalty>0?new Color(.42f,.1f,.05f):steel,13);
            TextAt(PressZone,g.Penalty>0?"MISSED":"PRESS",39,paper);
        }
    }
}
