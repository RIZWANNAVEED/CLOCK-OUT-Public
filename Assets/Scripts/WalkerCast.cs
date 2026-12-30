using UnityEngine;
using static UnityEngine.Mathf;
using Piece=ClockOut.OfficeRig.Piece;

namespace ClockOut
{
    // Stable cast slots keep retries, turns, reflections and contact shots consistent.
    internal enum WalkerRole { Suit, Executive, Service, Grey }

    internal static class WalkerCast
    {
        public static WalkerRole Office(OfficeEncounter game,int slot)
        {
            if(game.Records)return WalkerRole.Executive;
            if(game.Power)return slot==0?WalkerRole.Service:WalkerRole.Grey;
            int offset=game.Parking!=null?2:game.Floor!=null?1:game.InLiftArea?3:game.Lobby?2:0;
            return (WalkerRole)((slot+offset)%4);
        }

        public static WalkerRole Rescue(int slot)=>slot switch {
            0 or 3=>WalkerRole.Executive, 2 or 4=>WalkerRole.Service, 1=>WalkerRole.Grey,_=>WalkerRole.Suit };

        static Sprite[] executive,service;
        public static Sprite[] Wardrobe(WalkerRole role)
        {
            if(role==WalkerRole.Executive)return Load(ref executive,"Executive");
            if(role==WalkerRole.Service)return Load(ref service,"Service");
            return null;
        }

        // Both plates have three views per row. Register each view on the original
        // neck or belt joint in pixels, preserving aspect and the arm/leg sockets.
        static Sprite[] Load(ref Sprite[] cache,string name)
        {
            if(cache!=null && cache[0])return cache;
            var tex=Resources.Load<Texture2D>("Infected/"+name);
            bool woman=name=="Executive";
            var set=new Sprite[(int)Piece.HeadFront+1];
            void Add(Piece piece,int col,bool head,float x,float y)
            {
                var rect=new Rect(col*512,head?528:0,512,head?496:528);
                var sprite=Sprite.Create(tex,rect,new Vector2(x/512,y/rect.height),head?1150:1130,0,SpriteMeshType.FullRect);
                sprite.name=name+"_"+piece;
                set[(int)piece]=sprite;
            }
            Add(Piece.Profile,0,true,woman?213:207,111);
            Add(Piece.Turn,1,true,232,109);
            Add(Piece.HeadFront,2,true,256,101);
            Add(Piece.Chest,0,false,265,106);
            Add(Piece.Quarter,1,false,252,109);
            Add(Piece.Front,2,false,256,108);
            return cache=set;
        }

        public static float Stride(WalkerRole role)=>role switch {
            WalkerRole.Executive=>.88f,WalkerRole.Service=>1.065f,WalkerRole.Grey=>.955f,_=>1 };

        public static float Posture(WalkerRole role,float phase,float move)=>role switch {
            WalkerRole.Executive=>-8+2*move*Sin(phase*PI*4),
            WalkerRole.Service=>6+4*move*Sin(phase*PI*2),
            WalkerRole.Grey=>-3+3*move*Cos(phase*PI*2),_=>0 };

        public static void Arms(WalkerRole role,bool near,float swing,ref float upper,ref float lower)
        {
            if(role==WalkerRole.Executive)
            {
                upper+=near?14+6*swing:-9;
                lower+=near?29:-8+5*swing;
            }
            else if(role==WalkerRole.Service)
            {
                upper+=near?-19:9;
                lower+=near?-27+6*swing:11;
            }
            else if(role==WalkerRole.Grey && !near)lower+=15;
        }
    }
}
