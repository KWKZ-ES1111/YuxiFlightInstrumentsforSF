using System;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using SaccFlightAndVehicles;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Asn1;


namespace YuxiFlightInstruments.MultiPageDFUNC
{
    public class MPD_KeyboardControl : UdonSharpBehaviour
    {
        [Header("Some functions may have their own keyboard control options.")]
        public SaccEntity entityControl;

        public UdonSharpBehaviour ToggleEngine;
        public KeyCode ToggleEnginekey = KeyCode.Backspace;
        public UdonSharpBehaviour Catapult;
        public KeyCode Catapultkey = KeyCode.C;
        public UdonSharpBehaviour Canopy;
        public KeyCode Canopykey = KeyCode.Z;

        public UdonSharpBehaviour Gear;
        public KeyCode Gearkey = KeyCode.G;
        public UdonSharpBehaviour Flap;
        public KeyCode Flapkey = KeyCode.F;
        public UdonSharpBehaviour Hook;
        public KeyCode Hookkey = KeyCode.H;
        public UdonBehaviour Smoke;
        public KeyCode Smokekey = KeyCode.Alpha5;

        public UdonSharpBehaviour Cruise;
        public KeyCode Cruisekey = KeyCode.F2;
        public UdonSharpBehaviour AltHold;
        public KeyCode AltHoldkey = KeyCode.F3;

        public UdonSharpBehaviour Gun;
        public KeyCode Gunkey = KeyCode.Alpha1;
        public UdonSharpBehaviour AAM;
        public KeyCode AAMkey = KeyCode.Alpha2;
        public UdonSharpBehaviour AGM;
        public KeyCode AGMkey = KeyCode.Alpha3;
        public UdonSharpBehaviour Bomb;
        public KeyCode Bombkey = KeyCode.Alpha4;

        public UdonSharpBehaviour func1;
        public KeyCode func1key;
        public UdonSharpBehaviour func2;
        public KeyCode func2key;
        public UdonSharpBehaviour func3;
        public KeyCode func3key;
        public UdonSharpBehaviour func4;
        public KeyCode func4key;
        public UdonSharpBehaviour func5;
        public KeyCode func5key;
        public UdonSharpBehaviour func6;
        public KeyCode func6key;
        public UdonSharpBehaviour func7;
        public KeyCode func7key;
        public UdonSharpBehaviour func8;
        public KeyCode func8key;
        public UdonSharpBehaviour func9;
        public KeyCode func9key;
        public UdonSharpBehaviour func10;
        public KeyCode func10key;


        private string KeyboardInput = "KeyboardInput";
        private float VTOLAngleDivider;

        public MPD_PageManger PageMangerL;
        public MPD_PageManger PageMangerR;
        
        public int GunPage = 3;
        public int AAMPage = 3;
        public int AGMPage = 3;
        public int BombPage = 3;
        public int SmokePage = 1;

        public UdonSharpBehaviour GunProxy;
        public UdonSharpBehaviour AAMProxy;
        public UdonSharpBehaviour AGMProxy;
        public UdonSharpBehaviour BombProxy;
        public UdonSharpBehaviour SmokeProxy;
        //todo takecontrol;
        public bool initialized = false;

        public void Initialize()
        {
            initialized = true;
            if (Gun)
            {
                if ((bool)Gun.GetProgramVariable("LeftDial"))
                {
                    GunProxy = entityControl.Dial_Functions_L[(int)Gun.GetProgramVariable("DialPosition")];
                }
                else
                {
                    GunProxy = entityControl.Dial_Functions_R[(int)Gun.GetProgramVariable("DialPosition")];
                }
            }

            if (AAM)
            {
                if ((bool)AAM.GetProgramVariable("LeftDial"))
                {
                    AAMProxy = entityControl.Dial_Functions_L[(int)AAM.GetProgramVariable("DialPosition")];
                }
                else
                {
                    AAMProxy = entityControl.Dial_Functions_R[(int)AAMProxy.GetProgramVariable("DialPosition")];
                }
            }

            if (AGM)
            {
                if ((bool)AGM.GetProgramVariable("LeftDial"))
                {
                    AGMProxy = entityControl.Dial_Functions_L[(int)AGM.GetProgramVariable("DialPosition")];
                }
                else
                {
                    AGMProxy = entityControl.Dial_Functions_R[(int)AGM.GetProgramVariable("DialPosition")];
                }
            }

            if (Bomb)
            {
                if ((bool)Bomb.GetProgramVariable("LeftDial"))
                {
                    BombProxy = entityControl.Dial_Functions_L[(int)Bomb.GetProgramVariable("DialPosition")];
                }
                else
                {
                    BombProxy = entityControl.Dial_Functions_R[(int)Bomb.GetProgramVariable("DialPosition")];
                }
            }

            if (Smoke)
            {
                if ((bool)Smoke.GetProgramVariable("LeftDial"))
                {
                    SmokeProxy = entityControl.Dial_Functions_L[(int)Smoke.GetProgramVariable("DialPosition")];
                }
                else
                {
                    SmokeProxy = entityControl.Dial_Functions_R[(int)Smoke.GetProgramVariable("DialPosition")];
                }
            }
        }
        
        void Update()
        {
            /*
             * 有些需要调用SaccEntity.ToggleStickSelection的插件在此额外处理
             */
            if (!initialized) {
                Initialize();
                return;
            }
            if (Input.GetKeyDown(ToggleEnginekey))
            {
                if (ToggleEngine) ToggleEngine.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(Catapultkey))
            {
                if (Catapult) Catapult.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(Canopykey))
            {
                if (Canopy) Canopy.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(Gearkey))
            {
                if (Gear) Gear.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(Flapkey))
            {
                if (Flap) Flap.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(Hookkey))
            {
                if (Hook) Hook.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(Smokekey))
            {
                if (Smoke)
                {
                    bool isLeft = (bool)SmokeProxy.GetProgramVariable("LeftDial");
                    int lastSelection;
                    if (isLeft) lastSelection = entityControl.LStickSelection;
                    else lastSelection = entityControl.RStickSelection;

                    Smoke.SendCustomEvent(KeyboardInput);//让原来的脚本随便折腾一下，反正也不好使了

                    if (isLeft)
                    {
                        if (PageMangerL)
                            PageMangerL.SetPage(SmokePage);
                        entityControl.LStickSelection = lastSelection;
                        entityControl.ToggleStickSelectionLeft(SmokeProxy);
                    }
                    else
                    {
                        if (PageMangerR)
                            PageMangerR.SetPage(SmokePage);
                        entityControl.RStickSelection = lastSelection;
                        entityControl.ToggleStickSelectionRight(SmokeProxy);
                    }
                }
            }
            if (Input.GetKeyDown(Cruisekey))
            {
                if (Cruise) Cruise.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(AltHoldkey))
            {
                if (AltHold) AltHold.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(Gunkey))
            {
                if (Gun)
                {
                    bool isLeft = (bool)GunProxy.GetProgramVariable("LeftDial");
                    int lastSelection;
                    if (isLeft) lastSelection = entityControl.LStickSelection;
                    else lastSelection = entityControl.RStickSelection;

                    Gun.SendCustomEvent(KeyboardInput);//让原来的脚本随便折腾一下，反正也不好使了

                    if (isLeft)
                    {
                        if (PageMangerL)
                            PageMangerL.SetPage(GunPage);
                        entityControl.LStickSelection = lastSelection;
                        entityControl.ToggleStickSelectionLeft(GunProxy);
                    }
                    else
                    {
                        if (PageMangerR)
                            PageMangerR.SetPage(GunPage);
                        entityControl.RStickSelection = lastSelection;
                        entityControl.ToggleStickSelectionRight(GunProxy);
                    } 
                } 
            }
            if (Input.GetKeyDown(AAMkey))
            {
                if (AAM)
                {
                    bool isLeft = (bool)AAMProxy.GetProgramVariable("LeftDial");
                    int lastSelection;
                    if (isLeft) lastSelection = entityControl.LStickSelection;
                    else lastSelection = entityControl.RStickSelection;

                    AAM.SendCustomEvent(KeyboardInput);//让原来的脚本随便折腾一下，反正也不好使了

                    if (isLeft)
                    {
                        if (PageMangerL)
                            PageMangerL.SetPage(AAMPage);
                        entityControl.LStickSelection = lastSelection;
                        entityControl.ToggleStickSelectionLeft(AAMProxy);
                    }
                    else
                    {
                        if (PageMangerR)
                            PageMangerR.SetPage(AAMPage);
                        entityControl.RStickSelection = lastSelection;
                        entityControl.ToggleStickSelectionRight(AAMProxy);
                    }
                }
            }
            if (Input.GetKeyDown(AGMkey))
            {
                if (AGM)
                {
                    bool isLeft = (bool)AGMProxy.GetProgramVariable("LeftDial");
                    int lastSelection;
                    if (isLeft) lastSelection = entityControl.LStickSelection;
                    else lastSelection = entityControl.RStickSelection;

                    AGM.SendCustomEvent(KeyboardInput);//让原来的脚本随便折腾一下，反正也不好使了

                    if (isLeft)
                    {
                        if (PageMangerL)
                            PageMangerL.SetPage(AGMPage);
                        entityControl.LStickSelection = lastSelection;
                        entityControl.ToggleStickSelectionLeft(AGMProxy);
                    }
                    else
                    {
                        if (PageMangerR)
                            PageMangerR.SetPage(AGMPage);
                        entityControl.RStickSelection = lastSelection;
                        entityControl.ToggleStickSelectionRight(AGMProxy);
                    }
                }
            }
            if (Input.GetKeyDown(Bombkey))
            {
                if (Bomb)
                {
                    bool isLeft = (bool)BombProxy.GetProgramVariable("LeftDial");
                    int lastSelection;
                    if (isLeft) lastSelection = entityControl.LStickSelection;
                    else lastSelection = entityControl.RStickSelection;

                    Bomb.SendCustomEvent(KeyboardInput);//让原来的脚本随便折腾一下，反正也不好使了

                    if (isLeft)
                    {
                        if (PageMangerL)
                            PageMangerL.SetPage(BombPage);
                        entityControl.LStickSelection = lastSelection;
                        entityControl.ToggleStickSelectionLeft(BombProxy);
                    }
                    else
                    {
                        if (PageMangerL)
                            PageMangerR.SetPage(BombPage);
                        entityControl.RStickSelection = lastSelection;
                        entityControl.ToggleStickSelectionRight(BombProxy);
                    }
                }               
            }


            if (Input.GetKeyDown(func1key))
            {
                if (func1) func1.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(func2key))
            {
                if (func2) func2.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(func3key))
            {
                if (func3) func3.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(func4key))
            {
                if (func4) func4.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(func5key))
            {
                if (func5) func5.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(func6key))
            {
                if (func6) func6.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(func7key))
            {
                if (func7) func7.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(func8key))
            {
                if (func8) func8.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(func9key))
            {
                if (func9) func9.SendCustomEvent(KeyboardInput);
            }
            if (Input.GetKeyDown(func10key))
            {
                if (func10) func10.SendCustomEvent(KeyboardInput);
            }
        }

    }
}