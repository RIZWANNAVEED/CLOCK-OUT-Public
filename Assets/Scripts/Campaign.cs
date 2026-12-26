namespace ClockOut
{
    // PlayerPrefs IDs are permanent. Display numbers follow narrative order.
    public static class Campaign
    {
        public const int House=23,Upper=24,Finished=25;
        public static readonly int[] Slots={1,2,3,4,19,20,21,22,5,6,7,8,9,10,11,12,13,14,15,16,17,18,House,Upper};
        static readonly string[] Names={"","OVERTIME","BLIND SPOT","POWER FAILURE","THE RESCUE","THE LOBBY","THE DETOUR","THE LAST EXIT","THE ROAD HOME","THE RUN HOME","THE BROKEN PROMISE"};
        static readonly string[] Stops={"","","Networks","","","","Lift landing","Lift ready","","Shutters","Terminal","","Ignition","Exit gate","","Midtown","","Street run","Society gate","","Conference","Dual switch","Pursuit","","Upstairs","Complete"};
        public static int Level(int cp)=>cp switch
        {
            1 or 2=>1,3=>2,4=>3,>=19 and <=22=>4,>=5 and <=7=>5,
            >=8 and <=10=>6,>=11 and <=13=>7,14 or 15=>8,>=16 and <=18=>9,House or Upper or Finished=>10,_=>0
        };
        public static string Title(int id)=>Names[Level(id)];
        public static string Number(int id)=>Level(id).ToString("00");
        public static string Stop(int id)=>Stops[id];
        public static string Label(int id)=>Number(id)+"  "+Title(id);
    }
}
