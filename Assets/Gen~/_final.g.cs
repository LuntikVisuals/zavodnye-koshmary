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
        // final layer: creditText -> creditText__2
        public static string creditText() => creditText__2();
        // final layer: drawLocker -> drawLocker__2
        public static void drawLocker(Cv c, float px, float py, float shake) { drawLocker__2(c,px,py,shake); }
        // final layer: survSpeed -> survSpeed__6
        public static float survSpeed(Ent s) => survSpeed__6(s);
        // final layer: killerSpeed -> killerSpeed__9
        public static float killerSpeed(Ent k) => killerSpeed__9(k);
        // final layer: viewParams -> viewParams__1
        public static O_viewParams_r viewParams(Killer e) => viewParams__1(e);
        // final layer: hurtSurv -> hurtSurv__6
        public static float hurtSurv(float s, Ent k) => hurtSurv__6(s,k);
        // final layer: downSurv -> downSurv__5
        public static float downSurv(float s, Ent k) => downSurv__5(s,k);
        // final layer: killerLunge -> killerLunge__6
        public static bool killerLunge(Ent k) => killerLunge__6(k);
        // final layer: breakDoor -> breakDoor__2
        public static void breakDoor(float d, float k) { breakDoor__2(d,k); }
        // final layer: genComplete -> genComplete__1
        public static void genComplete(Gen g, float who) { genComplete__1(g,who); }
        // final layer: newRound -> newRound__2
        public static float newRound() => newRound__2();
        // final layer: findInteractS -> findInteractS__1
        public static float findInteractS(float s) => findInteractS__1(s);
        // final layer: doInteractS -> doInteractS__1
        public static void doInteractS(float s, ItemSlot c) { doInteractS__1(s,c); }
        // final layer: renderDark -> renderDark__2
        public static void renderDark(float V, float vis, float cx, float cy, float x0, float y0, float vw, float vh) { renderDark__2(V,vis,cx,cy,x0,y0,vw,vh); }
        // final layer: v31Power -> v31Power__7
        public static string v31Power(float k) => v31Power__7(k);
        // final layer: killerPower2 -> killerPower2__7
        public static bool killerPower2(Killer k) => killerPower2__7(k);
        // final layer: killerPower3 -> killerPower3__6
        public static bool killerPower3(Killer k) => killerPower3__6(k);
        // final layer: resolve -> resolve__1
        public static void resolve(Ent e) { resolve__1(e); }
        // final layer: stunKiller -> stunKiller__6
        public static float stunKiller(float k, float t, Ent by) => stunKiller__6(k,t,by);
        // final layer: dropCarried -> dropCarried__1
        public static void dropCarried(Killer k, float stunned) { dropCarried__1(k,stunned); }
        // final layer: killerVisibleTo -> killerVisibleTo__3
        public static bool killerVisibleTo(float s, Ent k) => killerVisibleTo__3(s,k);
        // final layer: placeOnStage -> placeOnStage__1
        public static void placeOnStage(Killer k) { placeOnStage__1(k); }
        // final layer: rescue -> rescue__1
        public static void rescue(Ent s, float by) { rescue__1(s,by); }
        // final layer: elimSurv -> elimSurv__6
        public static float elimSurv(O_lob s, float why) => elimSurv__6(s,why);
        // final layer: killerSees -> killerSees__2
        public static bool killerSees(Ent k, Ent s) => killerSees__2(k,s);
        // final layer: botKillerV31 -> botKillerV31__6
        public static bool botKillerV31(Ent k, float dt) => botKillerV31__6(k,dt);
        // final layer: v33Update -> v33Update__8
        public static void v33Update(float dt) { v33Update__8(dt); }
        // final layer: addKillerEnt -> addKillerEnt__3
        public static Ent addKillerEnt(string id, float bot, float sk, float sp) => addKillerEnt__3(id,bot,sk,sp);
        // final layer: drawSurvTop -> drawSurvTop__4
        public static void drawSurvTop(Cv c, Ent s, float t) { drawSurvTop__4(c,s,t); }
        // final layer: drawKillTop -> drawKillTop__2
        public static void drawKillTop(Cv c, Ent k, float t) { drawKillTop__2(c,k,t); }
        // final layer: drawHunterFace -> drawHunterFace__4
        public static float drawHunterFace(Cv c, string id, float cx, float cy, float S, string mood, Ch chx) => drawHunterFace__4(c,id,cx,cy,S,mood,chx);
        // final layer: skinPortraitFX -> skinPortraitFX__3
        public static float skinPortraitFX(Cv c, string fx, float w, float h, float t, Ch ch) => skinPortraitFX__3(c,fx,w,h,t,ch);
        // final layer: skinTopFX -> skinTopFX__3
        public static void skinTopFX(Cv c, Killer e, float t) { skinTopFX__3(c,e,t); }
        // final layer: drawFrame -> drawFrame__3
        public static void drawFrame(Cv c, string id, float w, float h, float t) { drawFrame__3(c,id,w,h,t); }
        // final layer: badgeIcon -> badgeIcon__3
        public static void badgeIcon(Cv c, string ic, float r, string col, float t) { badgeIcon__3(c,ic,r,col,t); }
        // final layer: drawFx -> drawFx__3
        public static void drawFx(Cv c, float t) { drawFx__3(c,t); }
        // final layer: drawV32Above -> drawV32Above__8
        public static void drawV32Above(Cv c, float t, float V, float inView) { drawV32Above__8(c,t,V,inView); }
        // final layer: renderGame -> renderGame__1
        public static void renderGame(float dt) { renderGame__1(dt); }
        // final layer: drawNewKillTop -> drawNewKillTop__6
        public static void drawNewKillTop(Cv c, Jump k, float t) { drawNewKillTop__6(c,k,t); }
        // final layer: drawNewAnimFace -> drawNewAnimFace__7
        public static float drawNewAnimFace(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch) => drawNewAnimFace__7(c,id,cx,cy,S,t,jaw,GA,ch);
        // final layer: drawV32HUD -> drawV32HUD__6
        public static void drawV32HUD(float V) { drawV32HUD__6(V); }
        // final layer: screenTick -> screenTick__1
        public static void screenTick(float t, float dt) { screenTick__1(t,dt); }
        // final layer: openLobby -> openLobby__4
        public static void openLobby() { openLobby__4(); }
        // final layer: startNight -> startNight__8
        public static float startNight(float role, float opt) => startNight__8(role,opt);
        // final layer: setupButtons -> setupButtons__6
        public static void setupButtons(float role) { setupButtons__6(role); }
        // final layer: updateButtons -> updateButtons__7
        public static void updateButtons() { updateButtons__7(); }
        // final layer: v31KillerStatus -> v31KillerStatus__7
        public static string v31KillerStatus(Ent Y) => v31KillerStatus__7(Y);
        // final layer: renderShop -> renderShop__7
        public static void renderShop() { renderShop__7(); }
        // final layer: ensureAnimeLore -> ensureAnimeLore__1
        public static void ensureAnimeLore() { ensureAnimeLore__1(); }
        // final layer: killerAttack -> killerAttack__6
        public static float killerAttack(Ent k) => killerAttack__6(k);
        // final layer: pickUp -> pickUp__2
        public static void pickUp(Ent k, Ent s) { pickUp__2(k,s); }
        // final layer: portrait -> portrait__4
        public static void portrait(El cv, string side, string id, Ch opt) { portrait__4(cv,side,id,opt); }
        // final layer: renderColl -> renderColl__9
        public static void renderColl() { renderColl__9(); }
        // final layer: shopPool -> shopPool__1
        public static float shopPool() => shopPool__1();
        // final layer: renderMenuBG -> renderMenuBG__1
        public static void renderMenuBG(float t, float dt) { renderMenuBG__1(t,dt); }
        // final layer: setMode -> setMode__5
        public static float setMode(float m) => setMode__5(m);
        // final layer: kTerrorMul -> kTerrorMul__3
        public static float kTerrorMul(Ent k) => kTerrorMul__3(k);
        // final layer: botSurvV31 -> botSurvV31__1
        public static bool botSurvV31(Ent s, float k, float dk, float threat, float seeK, float dt) => botSurvV31__1(s,k,dk,threat,seeK,dt);
        // final layer: seasonIdx -> seasonIdx__3
        public static float seasonIdx(float now) => seasonIdx__3(now);
        // final layer: eventActive -> eventActive__1
        public static void eventActive(float d) { eventActive__1(d); }
        // final layer: dayKey -> dayKey__1
        public static void dayKey(float d) { dayKey__1(d); }
        // final layer: rewardLabel -> rewardLabel__6
        public static string rewardLabel(O_PEARL_SHOP_e r) => rewardLabel__6(r);
        // final layer: hasReward -> hasReward__4
        public static bool hasReward(O_STREAK_RW_e r) => hasReward__4(r);
        // final layer: grant -> grant__4
        public static string grant(Ent r) => grant__4(r);
        // final layer: drawRewardIcon -> drawRewardIcon__6
        public static void drawRewardIcon(El cv, O_PEARL_SHOP_e r, float t) { drawRewardIcon__6(cv,r,t); }
        // final layer: addMastXP -> addMastXP__1
        public static float addMastXP(string id, float x) => addMastXP__1(id,x);
        // final layer: descHTML -> descHTML__1
        public static float descHTML(Ch ch) => descHTML__1(ch);
        // final layer: renderProfile -> renderProfile__2
        public static void renderProfile() { renderProfile__2(); }
        // final layer: itemName -> itemName__1
        public static float itemName(O_PEARL_SHOP_e r) => itemName__1(r);
        // final layer: forceEnd -> forceEnd__2
        public static void forceEnd() { forceEnd__2(); }
        // final layer: rewardCanvas -> rewardCanvas__2
        public static float rewardCanvas(O_r r, float size) => rewardCanvas__2(r,size);
        // final layer: useItem -> useItem__3
        public static bool useItem(Surv s) => useItem__3(s);
        // final layer: chanStop -> chanStop__2
        public static void chanStop(Surv s, float why) { chanStop__2(s,why); }
        // final layer: v32SurvT -> v32SurvT__2
        public static void v32SurvT(Ent s, float dt) { v32SurvT__2(s,dt); }
        // final layer: botSurv -> botSurv__7
        public static void botSurv(float s, float dt) { botSurv__7(s,dt); }
        // final layer: useAbility -> useAbility__2
        public static float useAbility(Ent s) => useAbility__2(s);
        // final layer: pow2Label -> pow2Label__2
        public static O_pow2Label_r pow2Label(Ent Y) => pow2Label__2(Y);
        // final layer: drawItemIcon -> drawItemIcon__1
        public static void drawItemIcon(Cv c, string type, float x, float y, float s) { drawItemIcon__1(c,type,x,y,s); }
        // final layer: crossTint -> crossTint__3
        public static void crossTint(Cv c, float inView) { crossTint__3(c,inView); }
        // final layer: beginGame -> beginGame__2
        public static void beginGame() { beginGame__2(); }
        // final layer: renderPass -> renderPass__2
        public static void renderPass(float scroll) { renderPass__2(scroll); }
        // final layer: regAnim -> regAnim__1
        public static void regAnim(Cv cv, float fn) { regAnim__1(cv,fn); }
        // final layer: renderMenuV3 -> renderMenuV3__1
        public static void renderMenuV3() { renderMenuV3__1(); }
        // final layer: botKiller -> botKiller__2
        public static void botKiller(Killer k, float dt) { botKiller__2(k,dt); }
        // final layer: draw001Top -> draw001Top__1
        public static void draw001Top(Cv c, Ent k, float t) { draw001Top__1(c,k,t); }
        // final layer: updateGame -> updateGame__2
        public static float updateGame(float dt) => updateGame__2(dt);
        // final layer: endRound -> endRound__6
        public static float endRound() => endRound__6();
        // final layer: genAddProgress -> genAddProgress__1
        public static void genAddProgress(Gen g, float v, float who) { genAddProgress__1(g,v,who); }
        // final layer: genStepComplete -> genStepComplete__1
        public static void genStepComplete(Gen g, float who) { genStepComplete__1(g,who); }
        // final layer: escapeSurv -> escapeSurv__1
        public static float escapeSurv(float s) => escapeSurv__1(s);
        // final layer: killerPower -> killerPower__2
        public static bool killerPower(Killer k) => killerPower__2(k);
        // final layer: v38Update -> v38Update__1
        public static void v38Update(float dt) { v38Update__1(dt); }
        // final layer: introBG -> introBG__1
        public static void introBG(Cv c, float w, float h, float th, float t, float turned) { introBG__1(c,w,h,th,t,turned); }
        // final layer: drawV38HUD -> drawV38HUD__1
        public static void drawV38HUD(float V) { drawV38HUD__1(V); }
        // final layer: seasonEnd -> seasonEnd__2
        public static double seasonEnd(float i) => seasonEnd__2(i);
        // final layer: checkSeason -> checkSeason__2
        public static void checkSeason() { checkSeason__2(); }
        // final layer: drawBanner -> drawBanner__3
        public static void drawBanner(El cv, string id, float t) { drawBanner__3(cv,id,t); }
        // final layer: recUI -> recUI__1
        public static float recUI() => recUI__1();
        // final layer: jmTap -> jmTap__1
        public static void jmTap() { jmTap__1(); }
        // final layer: jmUpdate -> jmUpdate__1
        public static void jmUpdate(float dt, float t) { jmUpdate__1(dt,t); }
        // final layer: sgOpenIdx -> sgOpenIdx__1
        public static float sgOpenIdx() => sgOpenIdx__1();
        // final layer: sgRenderSel -> sgRenderSel__1
        public static void sgRenderSel() { sgRenderSel__1(); }
        // final layer: sgThumb -> sgThumb__1
        public static void sgThumb(El cv, float i, float open) { sgThumb__1(cv,i,open); }
        // final layer: sgScene -> sgScene__1
        public static void sgScene(Cv c, float w, float h, float sc, float t, float thumb, float dt) { sgScene__1(c,w,h,sc,t,thumb,dt); }
        // final layer: recRender -> recRender__1
        public static float recRender() => recRender__1();
        // final layer: mergeRw -> mergeRw__1
        public static Ent mergeRw(float list) => mergeRw__1(list);
        // final layer: wwExtraBanners -> wwExtraBanners__1
        public static Ent wwExtraBanners() => wwExtraBanners__1();
        // final layer: sgFinish -> sgFinish__1
        public static float sgFinish() => sgFinish__1();
        // final layer: moveEnt -> moveEnt__1
        public static bool moveEnt(Ent e, float dx, float dy) => moveEnt__1(e,dx,dy);
        // final layer: findHitTarget -> findHitTarget__1
        public static void findHitTarget(Ent k, float reach) { findHitTarget__1(k,reach); }
        // final layer: findInteractK -> findInteractK__2
        public static O_findInteractK_r findInteractK(Ent k) => findInteractK__2(k);
        // final layer: doInteractK -> doInteractK__1
        public static void doInteractK(Ent k, O_findInteractK_r c) { doInteractK__1(k,c); }
        // final layer: toggleDoor -> toggleDoor__1
        public static void toggleDoor(float d, O_AN_STRUCT_e who) { toggleDoor__1(d,who); }
        // final layer: startAct -> startAct__1
        public static void startAct(O_btn s, string type, Ent o) { startAct__1(s,type,o); }
        // final layer: revive -> revive__1
        public static void revive(Ent s, float by) { revive__1(s,by); }
        // final layer: controlSurvPlayer -> controlSurvPlayer__3
        public static float controlSurvPlayer(Ent s, float dt) => controlSurvPlayer__3(s,dt);
        // final layer: controlKillerPlayer -> controlKillerPlayer__2
        public static float controlKillerPlayer(Ent k, float dt) => controlKillerPlayer__2(k,dt);
        // final layer: drawV31World -> drawV31World__3
        public static void drawV31World(Cv c, float t, float inView, float V) { drawV31World__3(c,t,inView,V); }
        // final layer: rwParts -> rwParts__1
        public static Ent rwParts(O_STREAK_RW_e r) => rwParts__1(r);
        // final layer: rankDiff -> rankDiff__1
        public static void rankDiff(float rp) { rankDiff__1(rp); }
        // final layer: rankRewards -> rankRewards__1
        public static List<O__none_e> rankRewards(float ri) => rankRewards__1(ri);
        // final layer: drawRankIcon -> drawRankIcon__1
        public static void drawRankIcon(Cv c, float ri, float tier, float x, float y, float r) { drawRankIcon__1(c,ri,tier,x,y,r); }
        // final layer: updCoins -> updCoins__1
        public static float updCoins() => updCoins__1();
        // final layer: dailyOffers -> dailyOffers__1
        public static float dailyOffers() => dailyOffers__1();
        // final layer: resize -> resize__1
        public static void resize() { resize__1(); }
        // final layer: toast -> toast__1
        public static void toast(float t, float ms) { toast__1(t,ms); }
        // final layer: closeMinigame -> closeMinigame__1
        public static void closeMinigame(float reason) { closeMinigame__1(reason); }
        // final layer: pauseGame -> pauseGame__1
        public static void pauseGame() { pauseGame__1(); }
        // final layer: buyCoins -> buyCoins__1
        public static void buyCoins(O_48 r, float price, float onBuy) { buyCoins__1(r,price,onBuy); }
        // final layer: mastHTML -> mastHTML__1
        public static string mastHTML(string id) => mastHTML__1(id);
        // final layer: fillSkinRow -> fillSkinRow__1
        public static float fillSkinRow(string id, string side) => fillSkinRow__1(id,side);
        public static void __initAll()
        {
            __init_b_core_js();
            __init_b1_v31_js();
            __init_b15_v32_js();
            __init_b17_v34_js();
            __init_b18_v35_js();
            __init_b19_v36_js();
            __init_b20_v37_js();
            __init_zc_v38a_chars_js();
            __init_zg_v40a_chars_js();
            __init_b2_meta_js();
            __init_b21_v33meta_js();
            __init_b22_v34meta_js();
            __init_c_map_js();
            __init_r_v33map_js();
            __init_v_v34map_js();
            __init_r_v33_js();
            __init_d3_v31art_js();
            __init_q_v32art_js();
            __init_s_v33art_js();
            __init_x_v34art_js();
            __init_i_render_js();
            __init_j_ui_js();
            __init_m_screens_js();
            __init_t_v33ui_js();
            __init_y_v34ui_js();
            __init_z1_v35michael_js();
            __init_z2_v35mask_js();
            __init_z3_v35records_js();
            __init_z5_v36art_js();
            __init_z6_v36ui_js();
            __init_z7_v362_js();
            __init_z8_v37_js();
            __init_z9_v37art_js();
            __init_z9c_shopfix_js();
            __init_za_v372story_js();
            __init_zb_v373_js();
            __init_zc_v38b_game_js();
            __init_zc_v38c_art_js();
            __init_zc_v38e_meta_js();
            __init_zc_v38g_fix_js();
            __init_zd_v39_js();
            __init_zg_v40b_core_js();
            __init_zg_v40c_game_js();
            __init_zg_v40d_map_js();
            __init_zg_v40e_art_js();
            __init_zg_v40f_meta_js();
            __init_zg_v401_load_js();
            __init_zg_v40g_terr_js();
            __init_ze_lan_js();
            __init_zf_friends_js();
            __init_zg_v401_chlogui_js();
            __init_zg_v40z_final_js();
            __init_zg_v401_ms_js();
            __init_zg_v401_pass_js();
            __init_n_boot_js();
        }
    }
}
