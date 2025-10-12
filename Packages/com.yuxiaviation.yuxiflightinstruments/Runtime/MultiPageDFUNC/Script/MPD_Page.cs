
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using SaccFlightAndVehicles;

namespace YuxiFlightInstruments.MultiPageDFUNC
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.NoVariableSync)]
    [DefaultExecutionOrder(-8)] //after sacc entity
    public class MPD_Page : UdonSharpBehaviour
    {

        public SaccEntity EntityControl;
        public UdonSharpBehaviour[] Dial_Functions;
        [Tooltip("Function dial scripts that you wish to be on the dial")]
        public bool[] StickNULL;
        public bool LeftDial = true;
        public bool Initialized = false;

        public void SFEXT_L_EntityStart()
        {
            Initialized = true;
            StickNULL = new bool[Dial_Functions.Length];
            int u = 0;
            foreach (UdonSharpBehaviour usb in Dial_Functions)
            {
                if (usb == null) { StickNULL[u] = true; }
                u++;
            }

            foreach (UdonSharpBehaviour EXT in Dial_Functions)
            {
                if (EXT) EXT.SetProgramVariable("EntityControl", EntityControl);
            }

            TellDFUNCsLR();
            SendEventToExtensions("SFEXT_L_EntityStart");
        }

        public void TellDFUNCsLR()
        {
            for (int i = 0; i < Dial_Functions.Length; i++)
            {
                if (Dial_Functions[i])
                {
                    Dial_Functions[i].SetProgramVariable("LeftDial", LeftDial);
                    Dial_Functions[i].SetProgramVariable("DialPosition", i);
                }
            }
        }

        public void SendEventToExtensions(string eventname)
        {
            if (!Initialized) { return; }
            foreach (UdonSharpBehaviour EXT in Dial_Functions)
            {
                if (EXT)
                { EXT.SendCustomEvent(eventname); }
            }
        }
    }
}
