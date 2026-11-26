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
R.Call(((V)R.Ctor(R.Fn("", 0, (V th22369) => {
V Z_22344 = default;
#line 3 "testkit"
Z_22344 = ((V)R.Fn("Z", 0, (V _ath22370) => {
return R.Get(GL.c_window.Get(), KG.k_ZK);
}));
#line 4 "testkit"
R.Set(GL.c_window.Get(), KG.k___T, ((V)JsObject.New().P(KG.k_errs, ((V)R.Arr())).P(KG.k_lists, R.Ctor(R.Fn("lists", 0, (V th22371) => {
V K_22345 = default;
V H_22346 = default;
#line 6 "testkit"
K_22345 = R.CallM(R.Get(R.Call(Z_22344, V.Undef), KG.k_KILLERS), KG.k_map, ((V)R.Fn("", 1, (V _ath22372, V k_22347) => {
return R.Get(k_22347, KG.k_id);
})));
H_22346 = R.CallM(R.Get(R.Call(Z_22344, V.Undef), KG.k_HUNTERS), KG.k_map, ((V)R.Fn("", 1, (V _ath22373, V h_22348) => {
return R.Get(h_22348, KG.k_id);
})));
#line 6 "testkit"
return ((V)JsObject.New().P(KG.k_K, K_22345).P(KG.k_H, H_22346));
return V.Undef;
}))).P(KG.k_start, R.Ctor(R.Fn("start", 1, (V th22374, V o_22349) => {
V _t22375 = default, _t22376 = default, _t22377 = default;
V ZK_22350 = default;
V S_22351 = default;
V G_22352 = default;
V centre_22353 = default;
#line 8 "testkit"
ZK_22350 = R.Call(Z_22344, V.Undef);
S_22351 = R.Get(ZK_22350, KG.k_S);
#line 8 "testkit"
R.Set(th22374, KG.k_errs, ((V)R.Arr()));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noIntro, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noVoice, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noStreak, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noLoad, ((V)1));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, R.Get(o_22349, KG.k_map));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, R.Get(o_22349, KG.k_killer));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forcePartner, R.Get(o_22349, KG.k_partner));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceTeam, (R.T(_t22375 = R.Get(o_22349, KG.k_team)) ? _t22375 : ((V)"1v4")));
#line 11 "testkit"
if (R.T(R.Get(o_22349, KG.k_surv)))
{
#line 11 "testkit"
R.Set(R.Get(S_22351, KG.k_sel), KG.k_h, R.Get(o_22349, KG.k_surv));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_22351, KG.k_unl), KG.k_h), KG.k_includes, R.Get(o_22349, KG.k_surv))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_22351, KG.k_unl), KG.k_h), KG.k_push, R.Get(o_22349, KG.k_surv));
}
}
#line 11 "testkit"
if (R.T(R.Get(o_22349, KG.k_pk)))
{
#line 11 "testkit"
R.Set(R.Get(S_22351, KG.k_sel), KG.k_k, R.Get(o_22349, KG.k_pk));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_22351, KG.k_unl), KG.k_k), KG.k_includes, R.Get(o_22349, KG.k_pk))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_22351, KG.k_unl), KG.k_k), KG.k_push, R.Get(o_22349, KG.k_pk));
}
}
#line 12 "testkit"
R.Set(R.Get(S_22351, KG.k_set), KG.k_diff, ((R.Get(o_22349, KG.k_diff)).IsUndef ? ((V)1) : R.Get(o_22349, KG.k_diff)));
#line 12 "testkit"
R.Set(R.Get(S_22351, KG.k_rank), KG.k_mode, (R.T(R.Get(o_22349, KG.k_ranked)) ? ((V)"ranked") : ((V)"casual")));
#line 12 "testkit"
R.Set(R.Get(S_22351, KG.k_set), KG.k_team, (R.T(_t22376 = R.Get(o_22349, KG.k_team)) ? _t22376 : ((V)"1v4")));
#line 13 "testkit"
if (R.SNe(R.Get(ZK_22350, KG.k_mode), ((V)"menu")))
{
#line 13 "testkit"
R.CallM(ZK_22350, KG.k_setMode, ((V)"menu"));
}
#line 14 "testkit"
R.CallM(ZK_22350, KG.k_startNight, R.Get(o_22349, KG.k_role), (R.T(_t22377 = R.Get(o_22349, KG.k_opt)) ? _t22377 : ((V)JsObject.New())));
#line 15 "testkit"
G_22352 = R.Get(ZK_22350, KG.k_G);
#line 15 "testkit"
R.Set(R.Get(G_22352, KG.k_you), KG.k_bot, V.True);
#line 15 "testkit"
R.CallM(ZK_22350, KG.k_setMode, ((V)"game"));
#line 16 "testkit"
centre_22353 = R.CallM(R.CallM(R.Get(G_22352, KG.k_gens), KG.k_filter, ((V)R.Fn("", 1, (V _ath22379, V g_22354) => {
V _t22380 = default;
return (R.T(_t22380 = R.Get(GL.c_window.Get(), KG.k_wwInCentre)) ? R.Call(GL.c_wwInCentre.Get(), V.Undef, R.Get(g_22354, KG.k_tx), R.Get(g_22354, KG.k_ty)) : _t22380);
}))), KG.k_map, ((V)R.Fn("", 1, (V _ath22378, V g_22355) => {
return ((V)R.Arr(R.Get(g_22355, KG.k_tx), R.Get(g_22355, KG.k_ty)));
})));
#line 17 "testkit"
return ((V)JsObject.New().P(KG.k_map, R.Get(G_22352, KG.k_map)).P(KG.k_role, R.Get(G_22352, KG.k_role)).P(KG.k_duo, R.Get(G_22352, KG.k_duo)).P(KG.k_ranked, R.Get(G_22352, KG.k_ranked)).P(KG.k_ev, R.Get(G_22352, KG.k_ev)).P(KG.k_diff, R.Get(G_22352, KG.k_diff)).P(KG.k_you, R.Get(R.Get(R.Get(G_22352, KG.k_you), KG.k_ch), KG.k_id)).P(KG.k_killers, R.CallM(R.Get(G_22352, KG.k_killers), KG.k_map, ((V)R.Fn("", 1, (V _ath22381, V k_22356) => {
return R.Get(R.Get(k_22356, KG.k_ch), KG.k_id);
})))).P(KG.k_surv, R.CallM(R.Get(G_22352, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath22382, V s_22357) => {
return R.Get(R.Get(s_22357, KG.k_ch), KG.k_id);
})))).P(KG.k_gens, R.CallM(R.Get(G_22352, KG.k_gens), KG.k_map, ((V)R.Fn("", 1, (V _ath22383, V g_22358) => {
return ((V)R.Arr(R.Get(g_22358, KG.k_tx), R.Get(g_22358, KG.k_ty)));
})))).P(KG.k_centre, centre_22353).P(KG.k_timer, R.Get(G_22352, KG.k_timer)));
return V.Undef;
}))).P(KG.k_step, R.Ctor(R.Fn("step", 2, (V th22384, V n_22359, V renderEvery_22360) => {
V _t22386 = default, _t22387 = default, _t22389 = default, _t22390 = default, _t22391 = default, _t22392 = default, _t22393 = default, _t22394 = default, _t22395 = default;
V ZK_22361 = default;
V G_22362 = default;
V i_22363 = default;
#line 20 "testkit"
ZK_22361 = R.Call(Z_22344, V.Undef);
#line 20 "testkit"
G_22362 = R.Get(ZK_22361, KG.k_G);
i_22363 = ((V)0);
#line 21 "testkit"
{
for (; R.Lt(i_22363, n_22359); R.PostInc(ref i_22363, 1))
{
#line 21 "testkit"
G_22362 = R.Get(ZK_22361, KG.k_G);
#line 21 "testkit"
if ((!R.T(G_22362) || R.T(R.Get(G_22362, KG.k_over))))
{
#line 21 "testkit"
break;
}
#line 22 "testkit"
try
{
#line 22 "testkit"
R.CallM(ZK_22361, KG.k_updateGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex22385)
{
V e_22364 = R.Caught(_ex22385);
#line 22 "testkit"
R.CallM(R.Get(th22384, KG.k_errs), KG.k_push, R.Add(((V)"update: "), (R.T(_t22386 = (R.T(_t22387 = e_22364) ? R.Get(e_22364, KG.k_stack) : _t22387)) ? _t22386 : e_22364)));
#line 22 "testkit"
break;
}
#line 23 "testkit"
if ((R.T(renderEvery_22360) && R.SEq(R.Mod(i_22363, renderEvery_22360), ((V)0))))
{
#line 23 "testkit"
try
{
#line 23 "testkit"
R.CallM(ZK_22361, KG.k_renderGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex22388)
{
V e_22365 = R.Caught(_ex22388);
#line 23 "testkit"
R.CallM(R.Get(th22384, KG.k_errs), KG.k_push, R.Add(((V)"render: "), (R.T(_t22389 = (R.T(_t22390 = e_22365) ? R.Get(e_22365, KG.k_stack) : _t22390)) ? _t22389 : e_22365)));
#line 23 "testkit"
break;
}
}
#line 24 "testkit"
R.Set(R.Get(G_22362, KG.k_you), KG.k_bot, V.True);
}
}
#line 26 "testkit"
G_22362 = R.Get(ZK_22361, KG.k_G);
#line 27 "testkit"
return ((V)JsObject.New().P(KG.k_i, i_22363).P(KG.k_over, V.Bool(!!(R.T(G_22362) && R.T(R.Get(G_22362, KG.k_over))))).P(KG.k_t, (R.T(_t22391 = G_22362) ? R.Pos(R.CallM(R.Get(G_22362, KG.k_t), KG.k_toFixed, ((V)1))) : _t22391)).P(KG.k_timer, (R.T(_t22392 = G_22362) ? R.Pos(R.CallM(R.Get(G_22362, KG.k_timer), KG.k_toFixed, ((V)1))) : _t22392)).P(KG.k_gd, (R.T(_t22393 = G_22362) ? R.Get(G_22362, KG.k_gensDone) : _t22393)).P(KG.k_gn, (R.T(_t22394 = G_22362) ? R.Get(G_22362, KG.k_gensNeed) : _t22394)).P(KG.k_surv, (R.T(_t22395 = G_22362) ? R.CallM(R.Get(G_22362, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath22396, V s_22366) => {
return R.Get(s_22366, KG.k_state);
}))) : _t22395)).P(KG.k_mode, R.Get(ZK_22361, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th22384, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
}))).P(KG.k_finish, R.Ctor(R.Fn("finish", 0, (V th22397) => {
V ZK_22367 = default;
#line 30 "testkit"
ZK_22367 = R.Call(Z_22344, V.Undef);
#line 30 "testkit"
try
{
#line 30 "testkit"
if ((R.T(R.Get(ZK_22367, KG.k_G)) && !R.T(R.Get(R.Get(ZK_22367, KG.k_G), KG.k_over))))
{
#line 30 "testkit"
if (R.T(R.Get(ZK_22367, KG.k_forceEnd))) {
R.CallM(ZK_22367, KG.k_forceEnd);
}
}
}
catch (Exception _ex22398)
{
V e_22368 = R.Caught(_ex22398);
#line 30 "testkit"
R.CallM(R.Get(th22397, KG.k_errs), KG.k_push, R.Add(((V)"forceEnd: "), e_22368));
}
#line 30 "testkit"
return ((V)JsObject.New().P(KG.k_mode, R.Get(ZK_22367, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th22397, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
})))));
return V.Undef;
}))), V.Undef);
#line 34 "testkit"
R.Set(GL.c_window.Get(), KG.k___SCR, R.New(GL.c_Map.Get(), ((V)R.Arr(((V)R.Arr(((V)"openLobby()"), ((V)R.Ctor(R.Fn("", 0, (V th22399) => {
#line 35 "testkit"
R.Call(GL.c_openLobby.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('h')"), ((V)R.Ctor(R.Fn("", 0, (V th22400) => {
#line 36 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"h"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('k')"), ((V)R.Ctor(R.Fn("", 0, (V th22401) => {
#line 37 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"k"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openStats()"), ((V)R.Ctor(R.Fn("", 0, (V th22402) => {
#line 38 "testkit"
R.Call(GL.c_openStats.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openSettings()"), ((V)R.Ctor(R.Fn("", 0, (V th22403) => {
#line 39 "testkit"
R.Call(GL.c_openSettings.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openProfile()"), ((V)R.Ctor(R.Fn("", 0, (V th22404) => {
#line 40 "testkit"
R.Call(GL.c_openProfile.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openShop()"), ((V)R.Ctor(R.Fn("", 0, (V th22405) => {
#line 41 "testkit"
R.Call(GL.c_openShop.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openPass()"), ((V)R.Ctor(R.Fn("", 0, (V th22406) => {
#line 42 "testkit"
R.Call(GL.c_openPass.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openAch()"), ((V)R.Ctor(R.Fn("", 0, (V th22407) => {
#line 43 "testkit"
R.Call(GL.c_openAch.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openHallo()"), ((V)R.Ctor(R.Fn("", 0, (V th22408) => {
#line 44 "testkit"
R.Call(GL.c_openHallo.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openStory()"), ((V)R.Ctor(R.Fn("", 0, (V th22409) => {
#line 45 "testkit"
R.Call(GL.c_openStory.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openTerr()"), ((V)R.Ctor(R.Fn("", 0, (V th22410) => {
#line 46 "testkit"
R.Call(GL.c_openTerr.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"show('about')"), ((V)R.Ctor(R.Fn("", 0, (V th22411) => {
#line 47 "testkit"
R.Call(GL.c_show.Get(), V.Undef, ((V)"about"));
return V.Undef;
}))))), ((V)R.Arr(((V)"lanOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th22412) => {
#line 48 "testkit"
R.Call(GL.c_lanOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"frOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th22413) => {
#line 49 "testkit"
R.Call(GL.c_frOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openChlog()"), ((V)R.Ctor(R.Fn("", 0, (V th22414) => {
#line 50 "testkit"
R.Call(GL.c_openChlog.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"confirmBox('Тест?',()=>{})"), ((V)R.Ctor(R.Fn("", 0, (V th22415) => {
#line 51 "testkit"
R.Call(GL.c_confirmBox.Get(), V.Undef, ((V)"Тест?"), ((V)R.Fn("", 0, (V _ath22416) => {
return V.Undef;
})));
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='chorist';window.__forceMap='pizza';ZK.startNight('s');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22417) => {
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"chorist"));
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"pizza"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"s"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='freddy';window.__forceMap='park';ZK.startNight('k');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22418) => {
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"freddy"));
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"park"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"k"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceMap='anime';ZK.startNight('s');ZK.beginGame();pauseGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22419) => {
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
