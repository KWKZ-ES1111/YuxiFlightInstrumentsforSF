
using SaccFlightAndVehicles;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace YuxiFlightInstruments.MultiPageDFUNC
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class DFUNC_Proxy : UdonSharpBehaviour
    {
        public SaccEntity EntityControl;
        public bool LeftDial = true;
        public int DialPosition = 0;

        public MPD_PageManger pageManger;
        public bool isNextButton = false;
        public bool isPrevButton = false;

        private string triggerAxis;
        private bool triggerBoolLastFrame = false;
        protected bool isSelected = false;

        //初始化时，以上变量会被SaccEntity设置好
        public void SFEXT_L_EntityStart()
        {
            isSelected = false;
            if (ActivateOnSelected) gameObject.SetActive(false);

            if (DialPosition == 2) isNextButton = true;
            if (DialPosition == 6) isPrevButton = true;

            if (!pageManger.initialized)
            {
                pageManger.EntityControl = EntityControl;
                pageManger.LeftDial = LeftDial;
                pageManger.SFEXT_L_EntityStart();
            }
        }

        public void DFUNC_TriggerPressed() {  }
        public void DFUNC_TriggerReleased() {
            if (isNextButton)
            {
                pageManger.NextPage();
            }
            if (isPrevButton)
            {
                pageManger.PrevPage();
            }
        }

        public void KeyboardInput()
        {
            if (isNextButton)
            {
                pageManger.NextPage();
            }
            else if (isPrevButton)
            {
                pageManger.PrevPage();
            }
        }

        protected bool ActivateOnSelected => true;

        public void DFUNC_LeftDial()
        {
            triggerAxis = "Oculus_CrossPlatform_PrimaryIndexTrigger";
        }
        public void DFUNC_RightDial()
        {
            triggerAxis = "Oculus_CrossPlatform_SecondaryIndexTrigger";
        }

        public void SFEXT_O_PilotEnter()
        {
            isSelected = false;
            if (ActivateOnSelected) gameObject.SetActive(false);
            SendDFUNCEventAllPages("SFEXT_O_PilotEnter");

        }
        public void SFEXT_O_PilotExit()
        {
            isSelected = false;
            if (ActivateOnSelected) gameObject.SetActive(false);
            SendDFUNCEventAllPages("SFEXT_O_PilotExit");
        }

        public void DFUNC_Selected()
        {
            isSelected = true;
            if (ActivateOnSelected && Networking.LocalPlayer.IsUserInVR()) gameObject.SetActive(true);
            SendDFUNCEvent("DFUNC_Selected");
        }
        public void DFUNC_Deselected()
        {
            isSelected = false;
            if (ActivateOnSelected) gameObject.SetActive(false);
            SendDFUNCEvent("DFUNC_Deselected");
        }

        protected void DFUNC_Update() { }

        private void Update()
        {
            if (isSelected)
            {
                if (LeftDial)
                { triggerAxis = "Oculus_CrossPlatform_PrimaryIndexTrigger"; }
                else
                { triggerAxis = "Oculus_CrossPlatform_SecondaryIndexTrigger"; }
                var trigger = Input.GetAxisRaw(triggerAxis);
                var triggerBool = trigger > 0.75f;
                if (triggerBool != triggerBoolLastFrame)
                {
                    if (triggerBool) DFUNC_TriggerPressed();
                    else DFUNC_TriggerReleased();
                }
                triggerBoolLastFrame = triggerBool;
            }
            DFUNC_Update();
        }

        public void SendDFUNCEvent(string eventName)
        {
            var TargetDFUNC = pageManger.Pages[pageManger.CurrentPageIdx].Dial_Functions[DialPosition];
            if (TargetDFUNC) TargetDFUNC.SendCustomEvent(eventName);
        }

        public void SendDFUNCEventAllPages(string eventName)
        { 
            foreach(var page in pageManger.Pages)
            {
                var TargetDFUNC = page.Dial_Functions[DialPosition];
                if(TargetDFUNC) TargetDFUNC.SendCustomEvent(eventName);
            }
        }
        #region other event
        public void SFEXT_P_PassengerEnter() => SendDFUNCEventAllPages("SFEXT_P_PassengerEnter");
        public void SFEXT_P_PassengerExit() => SendDFUNCEventAllPages("SFEXT_P_PassengerExit");
        public void SFEXT_G_Explode() => SendDFUNCEventAllPages("SFEXT_G_Explode");
        public void SFEXT_O_TakeOwnership() => SendDFUNCEventAllPages("SFEXT_O_TakeOwnership");
        public void SFEXT_O_LoseOwnership() => SendDFUNCEventAllPages("SFEXT_O_LoseOwnership");
        public void SFEXT_G_TouchDownWater() => SendDFUNCEventAllPages("SFEXT_G_TouchDownWater");
        public void SFEXT_G_TouchDown() => SendDFUNCEventAllPages("SFEXT_G_TouchDown");
        public void SFEXT_L_WakeUp() => SendDFUNCEventAllPages("SFEXT_L_WakeUp");
        public void SFEXT_L_FallAsleep() => SendDFUNCEventAllPages("SFEXT_L_FallAsleep");
        public void SFEXT_L_OnEnable() => SendDFUNCEventAllPages("SFEXT_L_OnEnable");
        public void SFEXT_L_OnDisable() => SendDFUNCEventAllPages("SFEXT_L_OnDisable");
        public void SFEXT_L_OwnershipTransfer() => SendDFUNCEventAllPages("SFEXT_L_OwnershipTransfer");
        public void SFEXT_G_PilotEnter() => SendDFUNCEventAllPages("SFEXT_G_PilotEnter");
        public void SFEXT_G_PilotExit() => SendDFUNCEventAllPages("SFEXT_G_PilotExit");
        public void SFEXT_O_OnPlayerJoined() => SendDFUNCEventAllPages("SFEXT_O_OnPlayerJoined");
        public void SFEXT_O_CruiseDisabled() => SendDFUNCEventAllPages("SFEXT_O_CruiseDisabled");
        public void SFEXT_O_CruiseEnabled() => SendDFUNCEventAllPages("SFEXT_O_CruiseEnabled");

        public void SFEXT_G_EngineOn() => SendDFUNCEventAllPages("SFEXT_G_EngineOn");
        public void SFEXT_G_EngineOff() => SendDFUNCEventAllPages("SFEXT_G_EngineOff");
        //SFEXT_G_RePair
        //SFEXT_G_ReArm
        //SFEXT_G_ReFuel
        //SFEXT_G_ReSupply
        #endregion

    }
}
