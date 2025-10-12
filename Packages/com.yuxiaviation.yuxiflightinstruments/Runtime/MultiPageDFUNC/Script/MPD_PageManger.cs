/*
 左右手分别由一个PageManger控制
 初始化时，SFEXT_L_EntityStart事件从SaccEntity传递到DFUNC_Proxy再传递到这里
 相关变量（LeftDial SaccEntity等）首先在SaccEntity的Start()时被赋值给DFUNC_Proxy，
 然后当DFUNC_Proxy执行SFEXT_L_EntityStart时若发现自己的PageManger未被初始化，则将
 自己的值传给PageManger，然后给PageManger发送SFEXT_L_EntityStart事件，PageManger
 再给所有Page发送初始化事件。
 只有初始化才这么麻烦
 其他情况无脑转发就好了
 */

using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using SaccFlightAndVehicles;
using UnityEngine.PlayerLoop;


namespace YuxiFlightInstruments.MultiPageDFUNC
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.NoVariableSync)]
    [DefaultExecutionOrder(-9)] //after sacc entity

    public class MPD_PageManger : UdonSharpBehaviour
    {
        public SaccEntity EntityControl;
        [Header("Both Arrays must be the same length")]
        public MPD_Page[] Pages;
        public GameObject[] PageDisplay;
        public bool LeftDial = true;

        public int CurrentPageIdx = -1;
        
        public bool initialized = false;

        public void SFEXT_L_EntityStart()
        {
            initialized = true;
            CurrentPageIdx = 0;
            UpdatePageDisplay();
            foreach (var Page in Pages)
            {
                Page.EntityControl = EntityControl;
                Page.LeftDial = LeftDial;
                Page.SFEXT_L_EntityStart();
            }
        }

        #region page switch
        public void NextPage()
        {
            if (CurrentPageIdx + 1 < Pages.Length)
            {
                Pages[CurrentPageIdx].SendEventToExtensions("DFUNC_Deselected");
                CurrentPageIdx++;
                UpdatePageDisplay();
            }    
        }

        public void PrevPage()
        {
            if(CurrentPageIdx - 1 >= 0)
            {
                Pages[CurrentPageIdx].SendEventToExtensions("DFUNC_Deselected");
                CurrentPageIdx--;
                UpdatePageDisplay();
            }
        }

        public void SetPage(int idx)
        {
            if (idx == CurrentPageIdx) return;
            if (idx >= 0 && idx < Pages.Length)
            {
                Pages[CurrentPageIdx].SendEventToExtensions("DFUNC_Deselected");
                CurrentPageIdx = idx;
                UpdatePageDisplay();
            }
        
        
        }
        public void UpdatePageDisplay()
        { 
            foreach (GameObject Page in PageDisplay)
            {
                Page.SetActive(false);
            }

            PageDisplay[CurrentPageIdx].SetActive(true);
        }
        #endregion
    }
}
