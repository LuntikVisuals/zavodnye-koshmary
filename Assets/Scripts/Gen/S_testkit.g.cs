// generated from testkit by tools/jsc/jsc.js — do not edit
using System;
using WWJS;
namespace WWGen {
public static partial class S_testkit {
public static void Run0() {

#line default
}
public static void Run1() {
#line 2 "testkit"
R.Call(((V)R.Ctor(R.Fn("", 0, (V th22712) => {
V Z_22687 = default;
#line 3 "testkit"
Z_22687 = ((V)R.Fn("Z", 0, (V _ath22713) => {
return R.Get(GL.c_window.Get(), KG.k_ZK);
}));
#line 4 "testkit"
R.Set(GL.c_window.Get(), KG.k___T, ((V)JsObject.New().P(KG.k_errs, ((V)R.Arr())).P(KG.k_lists, R.Ctor(R.Fn("lists", 0, (V th22714) => {
V K_22688 = default;
V H_22689 = default;
#line 6 "testkit"
K_22688 = R.CallM(R.Get(R.Call(Z_22687, V.Undef), KG.k_KILLERS), KG.k_map, ((V)R.Fn("", 1, (V _ath22715, V k_22690) => {
return R.Get(k_22690, KG.k_id);
})));
H_22689 = R.CallM(R.Get(R.Call(Z_22687, V.Undef), KG.k_HUNTERS), KG.k_map, ((V)R.Fn("", 1, (V _ath22716, V h_22691) => {
return R.Get(h_22691, KG.k_id);
})));
#line 6 "testkit"
return ((V)JsObject.New().P(KG.k_K, K_22688).P(KG.k_H, H_22689));
return V.Undef;
}))).P(KG.k_start, R.Ctor(R.Fn("start", 1, (V th22717, V o_22692) => {
V _t22718 = default, _t22719 = default, _t22720 = default;
V ZK_22693 = default;
V S_22694 = default;
V G_22695 = default;
V centre_22696 = default;
#line 8 "testkit"
ZK_22693 = R.Call(Z_22687, V.Undef);
S_22694 = R.Get(ZK_22693, KG.k_S);
#line 8 "testkit"
R.Set(th22717, KG.k_errs, ((V)R.Arr()));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noIntro, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noVoice, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noStreak, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noLoad, ((V)1));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, R.Get(o_22692, KG.k_map));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, R.Get(o_22692, KG.k_killer));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forcePartner, R.Get(o_22692, KG.k_partner));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceTeam, (R.T(_t22718 = R.Get(o_22692, KG.k_team)) ? _t22718 : ((V)"1v4")));
#line 11 "testkit"
if (R.T(R.Get(o_22692, KG.k_surv)))
{
#line 11 "testkit"
R.Set(R.Get(S_22694, KG.k_sel), KG.k_h, R.Get(o_22692, KG.k_surv));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_22694, KG.k_unl), KG.k_h), KG.k_includes, R.Get(o_22692, KG.k_surv))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_22694, KG.k_unl), KG.k_h), KG.k_push, R.Get(o_22692, KG.k_surv));
}
}
#line 11 "testkit"
if (R.T(R.Get(o_22692, KG.k_pk)))
{
#line 11 "testkit"
R.Set(R.Get(S_22694, KG.k_sel), KG.k_k, R.Get(o_22692, KG.k_pk));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_22694, KG.k_unl), KG.k_k), KG.k_includes, R.Get(o_22692, KG.k_pk))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_22694, KG.k_unl), KG.k_k), KG.k_push, R.Get(o_22692, KG.k_pk));
}
}
#line 12 "testkit"
R.Set(R.Get(S_22694, KG.k_set), KG.k_diff, ((R.Get(o_22692, KG.k_diff)).IsUndef ? ((V)1) : R.Get(o_22692, KG.k_diff)));
#line 12 "testkit"
R.Set(R.Get(S_22694, KG.k_rank), KG.k_mode, (R.T(R.Get(o_22692, KG.k_ranked)) ? ((V)"ranked") : ((V)"casual")));
#line 12 "testkit"
R.Set(R.Get(S_22694, KG.k_set), KG.k_team, (R.T(_t22719 = R.Get(o_22692, KG.k_team)) ? _t22719 : ((V)"1v4")));
#line 13 "testkit"
if (R.SNe(R.Get(ZK_22693, KG.k_mode), ((V)"menu")))
{
#line 13 "testkit"
R.CallM(ZK_22693, KG.k_setMode, ((V)"menu"));
}
#line 14 "testkit"
R.CallM(ZK_22693, KG.k_startNight, R.Get(o_22692, KG.k_role), (R.T(_t22720 = R.Get(o_22692, KG.k_opt)) ? _t22720 : ((V)JsObject.New())));
#line 15 "testkit"
G_22695 = R.Get(ZK_22693, KG.k_G);
#line 15 "testkit"
R.Set(R.Get(G_22695, KG.k_you), KG.k_bot, V.True);
#line 15 "testkit"
R.CallM(ZK_22693, KG.k_setMode, ((V)"game"));
#line 16 "testkit"
centre_22696 = R.CallM(R.CallM(R.Get(G_22695, KG.k_gens), KG.k_filter, ((V)R.Fn("", 1, (V _ath22722, V g_22697) => {
V _t22723 = default;
return (R.T(_t22723 = R.Get(GL.c_window.Get(), KG.k_wwInCentre)) ? R.Call(GL.c_wwInCentre.Get(), V.Undef, R.Get(g_22697, KG.k_tx), R.Get(g_22697, KG.k_ty)) : _t22723);
}))), KG.k_map, ((V)R.Fn("", 1, (V _ath22721, V g_22698) => {
return ((V)R.Arr(R.Get(g_22698, KG.k_tx), R.Get(g_22698, KG.k_ty)));
})));
#line 17 "testkit"
return ((V)JsObject.New().P(KG.k_map, R.Get(G_22695, KG.k_map)).P(KG.k_role, R.Get(G_22695, KG.k_role)).P(KG.k_duo, R.Get(G_22695, KG.k_duo)).P(KG.k_ranked, R.Get(G_22695, KG.k_ranked)).P(KG.k_ev, R.Get(G_22695, KG.k_ev)).P(KG.k_diff, R.Get(G_22695, KG.k_diff)).P(KG.k_you, R.Get(R.Get(R.Get(G_22695, KG.k_you), KG.k_ch), KG.k_id)).P(KG.k_killers, R.CallM(R.Get(G_22695, KG.k_killers), KG.k_map, ((V)R.Fn("", 1, (V _ath22724, V k_22699) => {
return R.Get(R.Get(k_22699, KG.k_ch), KG.k_id);
})))).P(KG.k_surv, R.CallM(R.Get(G_22695, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath22725, V s_22700) => {
return R.Get(R.Get(s_22700, KG.k_ch), KG.k_id);
})))).P(KG.k_gens, R.CallM(R.Get(G_22695, KG.k_gens), KG.k_map, ((V)R.Fn("", 1, (V _ath22726, V g_22701) => {
return ((V)R.Arr(R.Get(g_22701, KG.k_tx), R.Get(g_22701, KG.k_ty)));
})))).P(KG.k_centre, centre_22696).P(KG.k_timer, R.Get(G_22695, KG.k_timer)));
return V.Undef;
}))).P(KG.k_step, R.Ctor(R.Fn("step", 2, (V th22727, V n_22702, V renderEvery_22703) => {
V _t22729 = default, _t22730 = default, _t22732 = default, _t22733 = default, _t22734 = default, _t22735 = default, _t22736 = default, _t22737 = default, _t22738 = default;
V ZK_22704 = default;
V G_22705 = default;
V i_22706 = default;
#line 20 "testkit"
ZK_22704 = R.Call(Z_22687, V.Undef);
#line 20 "testkit"
G_22705 = R.Get(ZK_22704, KG.k_G);
i_22706 = ((V)0);
#line 21 "testkit"
{
for (; R.Lt(i_22706, n_22702); R.PostInc(ref i_22706, 1))
{
#line 21 "testkit"
G_22705 = R.Get(ZK_22704, KG.k_G);
#line 21 "testkit"
if ((!R.T(G_22705) || R.T(R.Get(G_22705, KG.k_over))))
{
#line 21 "testkit"
break;
}
#line 22 "testkit"
try
{
#line 22 "testkit"
R.CallM(ZK_22704, KG.k_updateGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex22728)
{
V e_22707 = R.Caught(_ex22728);
#line 22 "testkit"
R.CallM(R.Get(th22727, KG.k_errs), KG.k_push, R.Add(((V)"update: "), (R.T(_t22729 = (R.T(_t22730 = e_22707) ? R.Get(e_22707, KG.k_stack) : _t22730)) ? _t22729 : e_22707)));
#line 22 "testkit"
break;
}
#line 23 "testkit"
if ((R.T(renderEvery_22703) && R.SEq(R.Mod(i_22706, renderEvery_22703), ((V)0))))
{
#line 23 "testkit"
try
{
#line 23 "testkit"
R.CallM(ZK_22704, KG.k_renderGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex22731)
{
V e_22708 = R.Caught(_ex22731);
#line 23 "testkit"
R.CallM(R.Get(th22727, KG.k_errs), KG.k_push, R.Add(((V)"render: "), (R.T(_t22732 = (R.T(_t22733 = e_22708) ? R.Get(e_22708, KG.k_stack) : _t22733)) ? _t22732 : e_22708)));
#line 23 "testkit"
break;
}
}
#line 24 "testkit"
R.Set(R.Get(G_22705, KG.k_you), KG.k_bot, V.True);
}
}
#line 26 "testkit"
G_22705 = R.Get(ZK_22704, KG.k_G);
#line 27 "testkit"
return ((V)JsObject.New().P(KG.k_i, i_22706).P(KG.k_over, V.Bool(!!(R.T(G_22705) && R.T(R.Get(G_22705, KG.k_over))))).P(KG.k_t, (R.T(_t22734 = G_22705) ? R.Pos(R.CallM(R.Get(G_22705, KG.k_t), KG.k_toFixed, ((V)1))) : _t22734)).P(KG.k_timer, (R.T(_t22735 = G_22705) ? R.Pos(R.CallM(R.Get(G_22705, KG.k_timer), KG.k_toFixed, ((V)1))) : _t22735)).P(KG.k_gd, (R.T(_t22736 = G_22705) ? R.Get(G_22705, KG.k_gensDone) : _t22736)).P(KG.k_gn, (R.T(_t22737 = G_22705) ? R.Get(G_22705, KG.k_gensNeed) : _t22737)).P(KG.k_surv, (R.T(_t22738 = G_22705) ? R.CallM(R.Get(G_22705, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath22739, V s_22709) => {
return R.Get(s_22709, KG.k_state);
}))) : _t22738)).P(KG.k_mode, R.Get(ZK_22704, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th22727, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
}))).P(KG.k_finish, R.Ctor(R.Fn("finish", 0, (V th22740) => {
V ZK_22710 = default;
#line 30 "testkit"
ZK_22710 = R.Call(Z_22687, V.Undef);
#line 30 "testkit"
try
{
#line 30 "testkit"
if ((R.T(R.Get(ZK_22710, KG.k_G)) && !R.T(R.Get(R.Get(ZK_22710, KG.k_G), KG.k_over))))
{
#line 30 "testkit"
if (R.T(R.Get(ZK_22710, KG.k_forceEnd))) {
R.CallM(ZK_22710, KG.k_forceEnd);
}
}
}
catch (Exception _ex22741)
{
V e_22711 = R.Caught(_ex22741);
#line 30 "testkit"
R.CallM(R.Get(th22740, KG.k_errs), KG.k_push, R.Add(((V)"forceEnd: "), e_22711));
}
#line 30 "testkit"
return ((V)JsObject.New().P(KG.k_mode, R.Get(ZK_22710, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th22740, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
})))));
return V.Undef;
}))), V.Undef);
#line 34 "testkit"
R.Set(GL.c_window.Get(), KG.k___SCR, R.New(GL.c_Map.Get(), ((V)R.Arr(((V)R.Arr(((V)"openLobby()"), ((V)R.Ctor(R.Fn("", 0, (V th22742) => {
#line 35 "testkit"
R.Call(GL.c_openLobby.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('h')"), ((V)R.Ctor(R.Fn("", 0, (V th22743) => {
#line 36 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"h"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('k')"), ((V)R.Ctor(R.Fn("", 0, (V th22744) => {
#line 37 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"k"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openStats()"), ((V)R.Ctor(R.Fn("", 0, (V th22745) => {
#line 38 "testkit"
R.Call(GL.c_openStats.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openSettings()"), ((V)R.Ctor(R.Fn("", 0, (V th22746) => {
#line 39 "testkit"
R.Call(GL.c_openSettings.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openProfile()"), ((V)R.Ctor(R.Fn("", 0, (V th22747) => {
#line 40 "testkit"
R.Call(GL.c_openProfile.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openShop()"), ((V)R.Ctor(R.Fn("", 0, (V th22748) => {
#line 41 "testkit"
R.Call(GL.c_openShop.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openPass()"), ((V)R.Ctor(R.Fn("", 0, (V th22749) => {
#line 42 "testkit"
R.Call(GL.c_openPass.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openAch()"), ((V)R.Ctor(R.Fn("", 0, (V th22750) => {
#line 43 "testkit"
R.Call(GL.c_openAch.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openHallo()"), ((V)R.Ctor(R.Fn("", 0, (V th22751) => {
#line 44 "testkit"
R.Call(GL.c_openHallo.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openStory()"), ((V)R.Ctor(R.Fn("", 0, (V th22752) => {
#line 45 "testkit"
R.Call(GL.c_openStory.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openTerr()"), ((V)R.Ctor(R.Fn("", 0, (V th22753) => {
#line 46 "testkit"
R.Call(GL.c_openTerr.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"show('about')"), ((V)R.Ctor(R.Fn("", 0, (V th22754) => {
#line 47 "testkit"
R.Call(GL.c_show.Get(), V.Undef, ((V)"about"));
return V.Undef;
}))))), ((V)R.Arr(((V)"lanOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th22755) => {
#line 48 "testkit"
R.Call(GL.c_lanOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"frOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th22756) => {
#line 49 "testkit"
R.Call(GL.c_frOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openChlog()"), ((V)R.Ctor(R.Fn("", 0, (V th22757) => {
#line 50 "testkit"
R.Call(GL.c_openChlog.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"confirmBox('Тест?',()=>{})"), ((V)R.Ctor(R.Fn("", 0, (V th22758) => {
#line 51 "testkit"
R.Call(GL.c_confirmBox.Get(), V.Undef, ((V)"Тест?"), ((V)R.Fn("", 0, (V _ath22759) => {
return V.Undef;
})));
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='chorist';window.__forceMap='pizza';ZK.startNight('s');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22760) => {
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"chorist"));
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"pizza"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"s"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='freddy';window.__forceMap='park';ZK.startNight('k');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22761) => {
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"freddy"));
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"park"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"k"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceMap='anime';ZK.startNight('s');ZK.beginGame();pauseGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22762) => {
#line 54 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"anime"));
#line 54 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"s"));
#line 54 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
#line 54 "testkit"
R.Call(GL.c_pauseGame.Get(), V.Undef);
return V.Undef;
})))))))));
#line default
}
public static void Run() { Run0(); Run1(); }
}
}
