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
R.Call(((V)R.Ctor(R.Fn("", 0, (V th24112) => {
V Z_24087 = default;
#line 3 "testkit"
Z_24087 = ((V)R.Fn("Z", 0, (V _ath24113) => {
return R.Get(GL.c_window.Get(), KG.k_ZK);
}));
#line 4 "testkit"
R.Set(GL.c_window.Get(), KG.k___T, ((V)JsObject.New().P(KG.k_errs, ((V)R.Arr())).P(KG.k_lists, R.Ctor(R.Fn("lists", 0, (V th24114) => {
V K_24088 = default;
V H_24089 = default;
#line 6 "testkit"
K_24088 = R.CallM(R.Get(R.Call(Z_24087, V.Undef), KG.k_KILLERS), KG.k_map, ((V)R.Fn("", 1, (V _ath24115, V k_24090) => {
return R.Get(k_24090, KG.k_id);
})));
H_24089 = R.CallM(R.Get(R.Call(Z_24087, V.Undef), KG.k_HUNTERS), KG.k_map, ((V)R.Fn("", 1, (V _ath24116, V h_24091) => {
return R.Get(h_24091, KG.k_id);
})));
#line 6 "testkit"
return ((V)JsObject.New().P(KG.k_K, K_24088).P(KG.k_H, H_24089));
return V.Undef;
}))).P(KG.k_start, R.Ctor(R.Fn("start", 1, (V th24117, V o_24092) => {
V _t24118 = default, _t24119 = default, _t24120 = default;
V ZK_24093 = default;
V S_24094 = default;
V G_24095 = default;
V centre_24096 = default;
#line 8 "testkit"
ZK_24093 = R.Call(Z_24087, V.Undef);
S_24094 = R.Get(ZK_24093, KG.k_S);
#line 8 "testkit"
R.Set(th24117, KG.k_errs, ((V)R.Arr()));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noIntro, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noVoice, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noStreak, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noLoad, ((V)1));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, R.Get(o_24092, KG.k_map));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, R.Get(o_24092, KG.k_killer));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forcePartner, R.Get(o_24092, KG.k_partner));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceTeam, (R.T(_t24118 = R.Get(o_24092, KG.k_team)) ? _t24118 : ((V)"1v4")));
#line 11 "testkit"
if (R.T(R.Get(o_24092, KG.k_surv)))
{
#line 11 "testkit"
R.Set(R.Get(S_24094, KG.k_sel), KG.k_h, R.Get(o_24092, KG.k_surv));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_24094, KG.k_unl), KG.k_h), KG.k_includes, R.Get(o_24092, KG.k_surv))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_24094, KG.k_unl), KG.k_h), KG.k_push, R.Get(o_24092, KG.k_surv));
}
}
#line 11 "testkit"
if (R.T(R.Get(o_24092, KG.k_pk)))
{
#line 11 "testkit"
R.Set(R.Get(S_24094, KG.k_sel), KG.k_k, R.Get(o_24092, KG.k_pk));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_24094, KG.k_unl), KG.k_k), KG.k_includes, R.Get(o_24092, KG.k_pk))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_24094, KG.k_unl), KG.k_k), KG.k_push, R.Get(o_24092, KG.k_pk));
}
}
#line 12 "testkit"
R.Set(R.Get(S_24094, KG.k_set), KG.k_diff, ((R.Get(o_24092, KG.k_diff)).IsUndef ? ((V)1) : R.Get(o_24092, KG.k_diff)));
#line 12 "testkit"
R.Set(R.Get(S_24094, KG.k_rank), KG.k_mode, (R.T(R.Get(o_24092, KG.k_ranked)) ? ((V)"ranked") : ((V)"casual")));
#line 12 "testkit"
R.Set(R.Get(S_24094, KG.k_set), KG.k_team, (R.T(_t24119 = R.Get(o_24092, KG.k_team)) ? _t24119 : ((V)"1v4")));
#line 13 "testkit"
if (R.SNe(R.Get(ZK_24093, KG.k_mode), ((V)"menu")))
{
#line 13 "testkit"
R.CallM(ZK_24093, KG.k_setMode, ((V)"menu"));
}
#line 14 "testkit"
R.CallM(ZK_24093, KG.k_startNight, R.Get(o_24092, KG.k_role), (R.T(_t24120 = R.Get(o_24092, KG.k_opt)) ? _t24120 : ((V)JsObject.New())));
#line 15 "testkit"
G_24095 = R.Get(ZK_24093, KG.k_G);
#line 15 "testkit"
R.Set(R.Get(G_24095, KG.k_you), KG.k_bot, V.True);
#line 15 "testkit"
R.CallM(ZK_24093, KG.k_setMode, ((V)"game"));
#line 16 "testkit"
centre_24096 = R.CallM(R.CallM(R.Get(G_24095, KG.k_gens), KG.k_filter, ((V)R.Fn("", 1, (V _ath24122, V g_24097) => {
V _t24123 = default;
return (R.T(_t24123 = R.Get(GL.c_window.Get(), KG.k_wwInCentre)) ? R.Call(GL.c_wwInCentre.Get(), V.Undef, R.Get(g_24097, KG.k_tx), R.Get(g_24097, KG.k_ty)) : _t24123);
}))), KG.k_map, ((V)R.Fn("", 1, (V _ath24121, V g_24098) => {
return ((V)R.Arr(R.Get(g_24098, KG.k_tx), R.Get(g_24098, KG.k_ty)));
})));
#line 17 "testkit"
return ((V)JsObject.New().P(KG.k_map, R.Get(G_24095, KG.k_map)).P(KG.k_role, R.Get(G_24095, KG.k_role)).P(KG.k_duo, R.Get(G_24095, KG.k_duo)).P(KG.k_ranked, R.Get(G_24095, KG.k_ranked)).P(KG.k_ev, R.Get(G_24095, KG.k_ev)).P(KG.k_diff, R.Get(G_24095, KG.k_diff)).P(KG.k_you, R.Get(R.Get(R.Get(G_24095, KG.k_you), KG.k_ch), KG.k_id)).P(KG.k_killers, R.CallM(R.Get(G_24095, KG.k_killers), KG.k_map, ((V)R.Fn("", 1, (V _ath24124, V k_24099) => {
return R.Get(R.Get(k_24099, KG.k_ch), KG.k_id);
})))).P(KG.k_surv, R.CallM(R.Get(G_24095, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath24125, V s_24100) => {
return R.Get(R.Get(s_24100, KG.k_ch), KG.k_id);
})))).P(KG.k_gens, R.CallM(R.Get(G_24095, KG.k_gens), KG.k_map, ((V)R.Fn("", 1, (V _ath24126, V g_24101) => {
return ((V)R.Arr(R.Get(g_24101, KG.k_tx), R.Get(g_24101, KG.k_ty)));
})))).P(KG.k_centre, centre_24096).P(KG.k_timer, R.Get(G_24095, KG.k_timer)));
return V.Undef;
}))).P(KG.k_step, R.Ctor(R.Fn("step", 2, (V th24127, V n_24102, V renderEvery_24103) => {
V _t24129 = default, _t24130 = default, _t24132 = default, _t24133 = default, _t24134 = default, _t24135 = default, _t24136 = default, _t24137 = default, _t24138 = default;
V ZK_24104 = default;
V G_24105 = default;
V i_24106 = default;
#line 20 "testkit"
ZK_24104 = R.Call(Z_24087, V.Undef);
#line 20 "testkit"
G_24105 = R.Get(ZK_24104, KG.k_G);
i_24106 = ((V)0);
#line 21 "testkit"
{
for (; R.Lt(i_24106, n_24102); R.PostInc(ref i_24106, 1))
{
#line 21 "testkit"
G_24105 = R.Get(ZK_24104, KG.k_G);
#line 21 "testkit"
if ((!R.T(G_24105) || R.T(R.Get(G_24105, KG.k_over))))
{
#line 21 "testkit"
break;
}
#line 22 "testkit"
try
{
#line 22 "testkit"
R.CallM(ZK_24104, KG.k_updateGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex24128)
{
V e_24107 = R.Caught(_ex24128);
#line 22 "testkit"
R.CallM(R.Get(th24127, KG.k_errs), KG.k_push, R.Add(((V)"update: "), (R.T(_t24129 = (R.T(_t24130 = e_24107) ? R.Get(e_24107, KG.k_stack) : _t24130)) ? _t24129 : e_24107)));
#line 22 "testkit"
break;
}
#line 23 "testkit"
if ((R.T(renderEvery_24103) && R.SEq(R.Mod(i_24106, renderEvery_24103), ((V)0))))
{
#line 23 "testkit"
try
{
#line 23 "testkit"
R.CallM(ZK_24104, KG.k_renderGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex24131)
{
V e_24108 = R.Caught(_ex24131);
#line 23 "testkit"
R.CallM(R.Get(th24127, KG.k_errs), KG.k_push, R.Add(((V)"render: "), (R.T(_t24132 = (R.T(_t24133 = e_24108) ? R.Get(e_24108, KG.k_stack) : _t24133)) ? _t24132 : e_24108)));
#line 23 "testkit"
break;
}
}
#line 24 "testkit"
R.Set(R.Get(G_24105, KG.k_you), KG.k_bot, V.True);
}
}
#line 26 "testkit"
G_24105 = R.Get(ZK_24104, KG.k_G);
#line 27 "testkit"
return ((V)JsObject.New().P(KG.k_i, i_24106).P(KG.k_over, V.Bool(!!(R.T(G_24105) && R.T(R.Get(G_24105, KG.k_over))))).P(KG.k_t, (R.T(_t24134 = G_24105) ? R.Pos(R.CallM(R.Get(G_24105, KG.k_t), KG.k_toFixed, ((V)1))) : _t24134)).P(KG.k_timer, (R.T(_t24135 = G_24105) ? R.Pos(R.CallM(R.Get(G_24105, KG.k_timer), KG.k_toFixed, ((V)1))) : _t24135)).P(KG.k_gd, (R.T(_t24136 = G_24105) ? R.Get(G_24105, KG.k_gensDone) : _t24136)).P(KG.k_gn, (R.T(_t24137 = G_24105) ? R.Get(G_24105, KG.k_gensNeed) : _t24137)).P(KG.k_surv, (R.T(_t24138 = G_24105) ? R.CallM(R.Get(G_24105, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath24139, V s_24109) => {
return R.Get(s_24109, KG.k_state);
}))) : _t24138)).P(KG.k_mode, R.Get(ZK_24104, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th24127, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
}))).P(KG.k_finish, R.Ctor(R.Fn("finish", 0, (V th24140) => {
V ZK_24110 = default;
#line 30 "testkit"
ZK_24110 = R.Call(Z_24087, V.Undef);
#line 30 "testkit"
try
{
#line 30 "testkit"
if ((R.T(R.Get(ZK_24110, KG.k_G)) && !R.T(R.Get(R.Get(ZK_24110, KG.k_G), KG.k_over))))
{
#line 30 "testkit"
if (R.T(R.Get(ZK_24110, KG.k_forceEnd))) {
R.CallM(ZK_24110, KG.k_forceEnd);
}
}
}
catch (Exception _ex24141)
{
V e_24111 = R.Caught(_ex24141);
#line 30 "testkit"
R.CallM(R.Get(th24140, KG.k_errs), KG.k_push, R.Add(((V)"forceEnd: "), e_24111));
}
#line 30 "testkit"
return ((V)JsObject.New().P(KG.k_mode, R.Get(ZK_24110, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th24140, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
})))));
return V.Undef;
}))), V.Undef);
#line 34 "testkit"
R.Set(GL.c_window.Get(), KG.k___SCR, R.New(GL.c_Map.Get(), ((V)R.Arr(((V)R.Arr(((V)"openLobby()"), ((V)R.Ctor(R.Fn("", 0, (V th24142) => {
#line 35 "testkit"
R.Call(GL.c_openLobby.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('h')"), ((V)R.Ctor(R.Fn("", 0, (V th24143) => {
#line 36 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"h"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('k')"), ((V)R.Ctor(R.Fn("", 0, (V th24144) => {
#line 37 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"k"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openStats()"), ((V)R.Ctor(R.Fn("", 0, (V th24145) => {
#line 38 "testkit"
R.Call(GL.c_openStats.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openSettings()"), ((V)R.Ctor(R.Fn("", 0, (V th24146) => {
#line 39 "testkit"
R.Call(GL.c_openSettings.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openProfile()"), ((V)R.Ctor(R.Fn("", 0, (V th24147) => {
#line 40 "testkit"
R.Call(GL.c_openProfile.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openShop()"), ((V)R.Ctor(R.Fn("", 0, (V th24148) => {
#line 41 "testkit"
R.Call(GL.c_openShop.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openPass()"), ((V)R.Ctor(R.Fn("", 0, (V th24149) => {
#line 42 "testkit"
R.Call(GL.c_openPass.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openAch()"), ((V)R.Ctor(R.Fn("", 0, (V th24150) => {
#line 43 "testkit"
R.Call(GL.c_openAch.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openHallo()"), ((V)R.Ctor(R.Fn("", 0, (V th24151) => {
#line 44 "testkit"
R.Call(GL.c_openHallo.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openStory()"), ((V)R.Ctor(R.Fn("", 0, (V th24152) => {
#line 45 "testkit"
R.Call(GL.c_openStory.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openTerr()"), ((V)R.Ctor(R.Fn("", 0, (V th24153) => {
#line 46 "testkit"
R.Call(GL.c_openTerr.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"show('about')"), ((V)R.Ctor(R.Fn("", 0, (V th24154) => {
#line 47 "testkit"
R.Call(GL.c_show.Get(), V.Undef, ((V)"about"));
return V.Undef;
}))))), ((V)R.Arr(((V)"lanOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th24155) => {
#line 48 "testkit"
R.Call(GL.c_lanOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"frOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th24156) => {
#line 49 "testkit"
R.Call(GL.c_frOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openChlog()"), ((V)R.Ctor(R.Fn("", 0, (V th24157) => {
#line 50 "testkit"
R.Call(GL.c_openChlog.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"confirmBox('Тест?',()=>{})"), ((V)R.Ctor(R.Fn("", 0, (V th24158) => {
#line 51 "testkit"
R.Call(GL.c_confirmBox.Get(), V.Undef, ((V)"Тест?"), ((V)R.Fn("", 0, (V _ath24159) => {
return V.Undef;
})));
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='chorist';window.__forceMap='pizza';ZK.startNight('s');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th24160) => {
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"chorist"));
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"pizza"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"s"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='freddy';window.__forceMap='park';ZK.startNight('k');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th24161) => {
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"freddy"));
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"park"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"k"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceMap='anime';ZK.startNight('s');ZK.beginGame();pauseGame()"), ((V)R.Ctor(R.Fn("", 0, (V th24162) => {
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
