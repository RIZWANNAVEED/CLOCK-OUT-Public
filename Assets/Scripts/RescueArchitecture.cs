using UnityEngine;
using static ClockOut.RescueRun;
using static UnityEngine.Mathf;

namespace ClockOut
{
    sealed partial class RescueStage
    {
        readonly SpriteRenderer[] indicators=new SpriteRenderer[2];
        SpriteRenderer stairLeaf,doorEdge,doorShadow;

        void FitOutCorridor()
        {
            Texture2D Tex(string file)=>Resources.Load<Texture2D>(file);
            var service=Tex("Rescue/Service");
            var kit=Tex("LiftParts");
            var steel=Slice(kit,.51f,.01f,.223f,.47f);
            var casing=Slice(service,.963f,.048f,.032f,.723f);
            var rocker=Slice(kit,.023f,.517f,.45f,.45f);
            var insulator=Slice(Tex("GateKit"),.747f,.68f,.132f,.205f);
            var dark=new Color(.31f,.36f,.42f);
            var red=new Color(.83f,.18f,.09f);
            SpriteRenderer MountPart(string name,Sprite image,int order,float x,float y,float width,float height,Color color)
            {
                var part=Part(name,order,image,plain);
                Fit(part,x,y,width,height);part.color=color;return part;
            }

            // Conduit and floor anchors fix both releases to the building.
            MountPart("Shutter conduit",steel,0,(ButtonX(0)+Gate)/2,3.17f,Gate-ButtonX(0),.054f,dark);
            for(int i=0;i<2;i++)
            {
                float x=ButtonX(i);
                MountPart("Release riser",casing,1,x,1.82f,.53f,3.64f,Color.white);
                MountPart("Cable",steel,2,x,2.25f,.049f,1.87f,new Color(.66f,.71f,.74f));
                MountPart("Plinth",steel,2,x,.063f,.58f,.13f,dark);
                MountPart("Emergency release",insulator,3,x,1.08f,.455f,.72f,Color.white);
                handles[i]=MountPart("Press plate",rocker,4,x,ButtonHeight,.344f,.344f,Color.white);
                lamps[i]=Block("Interlock",5,x,1.295f,.225f,.06f,red);
                indicators[i]=Block("Release light",6,x,1.295f,.87f,.63f,red,true);
            }
            MountPart("Security guide",casing,29,Gate+.585f,1.69f,.16f,3.41f,Color.white);

            // A wall-mounted, normally open fire leaf at the entrance to the stair bay.
            // Its hinge stays put as its visible width foreshortens across the travel lane.
            float jamb=FireDoor-.28f;
            MountPart("Stairwell partition",casing,1,jamb,2.11f,.47f,4.24f,Color.white);
            MountPart("Fire door header",Slice(service,.855f,.21f,.11f,.15f),4,
                FireDoor+.48f,3.13f,1.88f,.63f,new Color(.8f,.89f,1));
            MountPart("Closer",steel,5,FireDoor+.34f,2.83f,1.56f,.096f,dark);
            MountPart("Threshold",steel,2,FireDoor+.05f,.008f,.91f,.051f,dark);
            stairLeaf=Part("Stairwell fire door",2,Slice(service,.872f,.367f,.09f,.407f),plain);
            doorEdge=Part("Latch edge",3,steel,plain);
            doorEdge.color=dark;
            doorShadow=Block("Fire door contact",1,0,0,1,.18f,new Color(0,0,0,.9f),true);

            // The doorway looks straight into the existing Chapter 05 artwork.
            const float left=55.17f+Extension-7.45f;
            MountPart("Lintel",steel,-21,left+14.9f*.801f,3.13f,3.48f,.42f,new Color(.23f,.24f,.26f));
            MountPart("Reception beyond",Slice(Tex("Lobby"),.463f,.155f,.255f,.63f),-21,
                left+14.9f*.801f,1.58f,3.27f,2.46f,new Color(.84f,.9f,1));
        }

        void DrawReleases(RescueRun r)
        {
            for(int i=0;i<2;i++)
            {
                bool on=i==0?r.LeftOn:r.RightOn;
                Color colour=on?new Color(.17f,1,.52f):new Color(1,.56f,.06f);
                lamps[i].color=colour;
                colour.a=on?.48f:.24f;
                indicators[i].color=colour;
                handles[i].color=on?new Color(.57f,.8f,.7f):Color.white;
                handles[i].flipY=on;
            }
            float swing=S(r.Seal);
            float edge=Lerp(1.35f,.55f,swing)+.028f*r.Strike;
            float x=FireDoor-.21f;
            float depth=.16f*(1-swing);
            Fit(stairLeaf,x+edge*.5f,1.41f+depth*.5f,edge,2.82f-depth);
            Fit(doorEdge,x+edge,1.41f+depth*.5f,.046f+.047f*swing,2.82f-depth);
            Fit(doorShadow,x+edge*.5f,depth,edge+.32f,.22f);
            stairLeaf.sortingOrder=r.Seal>0?31:2;
            doorEdge.sortingOrder=stairLeaf.sortingOrder+1;
        }
    }
}
