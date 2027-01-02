namespace ClockOut
{
    public enum GameDifficulty { Medium=0, Easy=1, Hard=2 }

    // One active campaign. Pause changes commit at safe points or before encounter construction.
    // The middle column deliberately retains authored values, including scene overrides.
    public static class Difficulty
    {
        public static GameDifficulty Mode {get; private set;}
        #if UNITY_EDITOR
        public static void ReviewMode(GameDifficulty mode)=>Use(mode);
#endif
        internal static void Use(GameDifficulty mode) => Mode=mode;
        public static GameDifficulty Decode(string value) => value switch {
            "Easy"=>GameDifficulty.Easy, "Hard"=>GameDifficulty.Hard, _=>GameDifficulty.Medium };
        public static bool Guided => Mode==GameDifficulty.Easy;
        public static bool Minimal => Mode==GameDifficulty.Hard;
        static T Pick<T>(T easy,T medium,T hard) => Guided?easy:Minimal?hard:medium;

        public static float Patrol => Pick(.80f,1f,1.15f);
        public static float Chase => Patrol;
        public static float Sight => Pick(.75f,1f,1.25f);
        public static float Hearing => Pick(.70f,1f,1.30f);
        public static float Reaction => Pick(1.5f,1f,.65f);
        public static float Search => Pick(.65f,1f,1.50f);
        // Giving up on a noise early is helpful except when the player placed the lure.
        public static float PhoneSearch => Pick(1.25f,1f,1.5f);
        public static float Attack => Pick(1.4f,1f,.75f);
        public static float Recovery => Pick(1.5f,1f,.75f);
        public static float TimeBudget => Pick(1.50f,1f,.75f);
        public static float Interaction => Pick(.75f,1f,1.20f);
        public static float Window => Pick(1.40f,1f,.75f);
        // v22 has instant acquisition. Never delay contact or a witnessed hide.
        public static float SightGrace => Guided?.16f*Reaction:0;

        public static AccessCircuit Wiring() => Guided ? new AccessCircuit(5,15,new[]{0,4,5,9,20,24})
            : Minimal ? AccessCircuit.HardBoard(0,0,0) : new AccessCircuit();
        public static int Sequences=>Pick(4,3,2);
        public static float Latch=>Pick(30f,26f,23f);
        public static float Downpour=>Pick(6f,4.8f,3.8f);
        public static float GustWarning=>Pick(1.8f,1.35f,1.05f);
        public static float GripWindow=>Pick(3f,2.2f,1.7f);
        public static float BreachLead=>Pick(6f,4.5f,3.5f);
        public static int Sana => Pick(3,5,7);
        public static float Pack => Pick(.8f,1f,1.06f);
        // Authored sprint is 4.1 m/s. Even Hard leaves room to pull ahead.
        public static float StairPace => Pick(3.85f,3.98f,4.06f);
        public static float StairGap => Pick(3.3f,2.9f,2.55f);
        public static float StairRecovery => Pick(1.15f,.95f,.81f);
        public static float RescueSeconds => Pick(10f,7.3f,6.8f);
        public static int Trolley(int authored) => Pick(10,authored,20);
        public static int AlarmArc => Pick(41,29,22);
        public static int RelayMin => Pick(1,3,6);
        public static int RelayMax => Pick(2,5,7);
        public static int Basement => Pick(3,4,5);
        public static bool ShowBasementCount => Mode!=GameDifficulty.Medium;
        public static int Defence => Pick(7,10,14);
        public static float DoorStep => Pick(.43f/7,.043f,.43f/14);
        // Floor 02. Offsets map to left = drive + trim, right = drive - trim.
        internal static int LandingDrive => Pick(-2,-1,2);
        internal static int LandingTrim => Pick(0,-2,3);
        public static float Speaker => Pick(21f,16f,12f);
        // Keep the scripted corridor chase below the 3.6 m/s sprint.
        public static float Sentinel => Pick(3.02f,3.55f,3.57f);
        public static int IgnitionGates => Pick(2,3,4);
        public static int Ignition => Pick(50,70,86);
        static readonly int[] shortLock={11,13,1,9,3,20,15,17};
        static readonly int[] longLock={12,18,6,14,3,21,16,2};
        public static void ResetLock(int[] original,int[] cells)=>Pick(shortLock,original,longLock).CopyTo(cells,0);

        public static float RoadSpacing => Pick(1.18f,1f,.94f);
        public static float Bumper => Pick(.70f,.88f,.96f);
        public static float Damage => Pick(.65f,1f,1.23f);
        public static float RiderWarning => Pick(.7f,1.2f,1.24f);
        public static float RiderDelay => Pick(1.4f,1f,.88f);

        public static int Wreck => Pick(3,4,6);
        public static float DoorStroke => Pick(.264f/3,.066f,.264f/6);
        public static float EscapeLead => Pick(.6f,0f,-.1f);
        public static int Escape => Pick(3,5,7);
        public static int Climb => Pick(7,10,14);
        public static float Struggle => Pick(6.3f,4.5f,4.1f);
        public static float ClimbTime => Pick(12f,9f,8f);
        public static float Spacing => Pick(1.25f,1f,.85f);
        public static float Approach => Pick(.85f,1f,1.15f);
        public static float Intercept => Mode==GameDifficulty.Medium?.39f:1.39f*Approach-1;
        public static float Warning => Pick(21.6f,16f,12.8f);
        public static float DodgeRadius => Pick(.39f,.50f,.59f);
    }
}
