// AUTO-TRANSLATED from the v4.0.1 JS by tools/tx/tx.js (spec all.json). Do not hand-edit: fix via the spec "rep" list or the transpiler.
#pragma warning disable CS0162,CS0219,CS0168,CS0649,CS0414
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WW.JS;
using static WW.M;
using static WW.TX;
using static WW.DB;
using static WW.Dr;
namespace WW
{
    public static partial class W
    {
        public static void __init_n_boot_js()
        {
            try{loadMap("pizza",eventActive());}catch(Exception _ex){Debug.LogException(_ex);}
            try{checkSeason();}catch(Exception _ex){Debug.LogException(_ex);}
            try{checkQuests();}catch(Exception _ex){Debug.LogException(_ex);}
            try{checkShopDay();}catch(Exception _ex){Debug.LogException(_ex);}
            try{addEventListener("resize",()=>{resize();joyHome();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{resize();}catch(Exception _ex){Debug.LogException(_ex);}
            try{setMode("menu");}catch(Exception _ex){Debug.LogException(_ex);}
            try{updCoins();}catch(Exception _ex){Debug.LogException(_ex);}
            try{joyHome();}catch(Exception _ex){Debug.LogException(_ex);}
            try{requestAnimationFrame(frame);}catch(Exception _ex){Debug.LogException(_ex);}
            try{document.addEventListener("pointerdown",()=>AU.init(),new JO{{"once",false},{"passive",true}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{window.ZK=new O_ZK{G=()=>{return;},KILLERS=()=>{return;},HUNTERS=()=>{return;},killerPower=killerPower,ventGrates=ventGrates,openColl=openColl,renderColl=renderColl,S=()=>{return;},openStory=openStory,NOTES=NOTES,LORE=LORE,MG=()=>{return;},mode=()=>{return;},startNight=startNight,beginGame=beginGame,endRound=endRound,forceEnd=forceEnd,openMinigame=openMinigame,closeMinigame=closeMinigame,genStepComplete=genStepComplete,MAZES=MAZES,findPath=findPath,save=save,loadSave=loadSave,setMode=setMode,IN=IN,loadMap=loadMap,CUR_MAP=()=>{return;},openProfile=openProfile,openShop=openShop,openPass=openPass,openAch=openAch,openHallo=openHallo,openLobby=openLobby,progressRound=progressRound,rankOf=rankOf,addMastXP=addMastXP,mastOf=mastOf,claimPass=claimPass,passTier=passTier,addPassXP=addPassXP,claimAch=claimAch,checkAch=checkAch,doorBraced=doorBraced,breakThreshold=breakThreshold,RWQ=()=>{return;},nextRw=nextRw,rwOpen=()=>{return;},eventActive=eventActive,dailyOffers=dailyOffers,EV_SHOP=EV_SHOP,FRAMES=FRAMES,BADGES=BADGES,SKINS=SKINS,ACH=ACH,RANKS=RANKS,killerPower2=killerPower2,killerPower3=killerPower3,enterTent=enterTent,tentResult=tentResult,placeTent=placeTent,openPortal=openPortal,rosaSweep=rosaSweep,removeTrap=removeTrap,nearestTrap=nearestTrap,trapList=trapList,placeWeb=placeWeb,mudDive=mudDive,dollPow2=dollPow2,v31Power=v31Power,nearestDoorway=nearestDoorway,DOORWAYS=()=>{return;},mudFactor=mudFactor,survSpeed=survSpeed,killerSpeed=killerSpeed,updateGame=updateGame,stunKiller=stunKiller,hurtSurv=hurtSurv,placeOnStage=placeOnStage,pickUp=pickUp,startAct=startAct,findInteractS=findInteractS,findInteractK=findInteractK,doInteractS=doInteractS,doInteractK=doInteractK,NEWK=NEWK,useAbility=useAbility,elimSurv=elimSurv,downSurv=downSurv,nearestKiller=nearestKiller,kDeaf=kDeaf,kBlind=kBlind,killerSees=killerSees,killerHear=killerHear,makeNoise=makeNoise,renderGame=renderGame,setupButtons=setupButtons,updateButtons=updateButtons,cdSwitch=cdSwitch,cdOrder=cdOrder,ORDER_NAME=ORDER_NAME,dollReveal=dollReveal,usePortals=usePortals,newRound=newRound,HAZ=()=>{return;},hazLine=hazLine,botSurv=botSurv,botKiller=botKiller};}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
