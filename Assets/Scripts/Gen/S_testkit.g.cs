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
R.Call(((V)R.Ctor(R.Fn("", 0, (V th22330) => {
V Z_22305 = default;
#line 3 "testkit"
Z_22305 = ((V)R.Fn("Z", 0, (V _ath22331) => {
return R.Get(GL.c_window.Get(), KG.k_ZK);
}));
#line 4 "testkit"
R.Set(GL.c_window.Get(), KG.k___T, ((V)JsObject.New().P(KG.k_errs, ((V)R.Arr())).P(KG.k_lists, R.Ctor(R.Fn("lists", 0, (V th22332) => {
V K_22306 = default;
V H_22307 = default;
#line 6 "testkit"
K_22306 = R.CallM(R.Get(R.Call(Z_22305, V.Undef), KG.k_KILLERS), KG.k_map, ((V)R.Fn("", 1, (V _ath22333, V k_22308) => {
return R.Get(k_22308, KG.k_id);
})));
H_22307 = R.CallM(R.Get(R.Call(Z_22305, V.Undef), KG.k_HUNTERS), KG.k_map, ((V)R.Fn("", 1, (V _ath22334, V h_22309) => {
return R.Get(h_22309, KG.k_id);
})));
#line 6 "testkit"
return ((V)JsObject.New().P(KG.k_K, K_22306).P(KG.k_H, H_22307));
return V.Undef;
}))).P(KG.k_start, R.Ctor(R.Fn("start", 1, (V th22335, V o_22310) => {
V _t22336 = default, _t22337 = default, _t22338 = default;
V ZK_22311 = default;
V S_22312 = default;
V G_22313 = default;
V centre_22314 = default;
#line 8 "testkit"
ZK_22311 = R.Call(Z_22305, V.Undef);
S_22312 = R.Get(ZK_22311, KG.k_S);
#line 8 "testkit"
R.Set(th22335, KG.k_errs, ((V)R.Arr()));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noIntro, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noVoice, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noStreak, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noLoad, ((V)1));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, R.Get(o_22310, KG.k_map));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, R.Get(o_22310, KG.k_killer));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forcePartner, R.Get(o_22310, KG.k_partner));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceTeam, (R.T(_t22336 = R.Get(o_22310, KG.k_team)) ? _t22336 : ((V)"1v4")));
#line 11 "testkit"
if (R.T(R.Get(o_22310, KG.k_surv)))
{
#line 11 "testkit"
R.Set(R.Get(S_22312, KG.k_sel), KG.k_h, R.Get(o_22310, KG.k_surv));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_22312, KG.k_unl), KG.k_h), KG.k_includes, R.Get(o_22310, KG.k_surv))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_22312, KG.k_unl), KG.k_h), KG.k_push, R.Get(o_22310, KG.k_surv));
}
}
#line 11 "testkit"
if (R.T(R.Get(o_22310, KG.k_pk)))
{
#line 11 "testkit"
R.Set(R.Get(S_22312, KG.k_sel), KG.k_k, R.Get(o_22310, KG.k_pk));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_22312, KG.k_unl), KG.k_k), KG.k_includes, R.Get(o_22310, KG.k_pk))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_22312, KG.k_unl), KG.k_k), KG.k_push, R.Get(o_22310, KG.k_pk));
}
}
#line 12 "testkit"
R.Set(R.Get(S_22312, KG.k_set), KG.k_diff, ((R.Get(o_22310, KG.k_diff)).IsUndef ? ((V)1) : R.Get(o_22310, KG.k_diff)));
#line 12 "testkit"
R.Set(R.Get(S_22312, KG.k_rank), KG.k_mode, (R.T(R.Get(o_22310, KG.k_ranked)) ? ((V)"ranked") : ((V)"casual")));
#line 12 "testkit"
R.Set(R.Get(S_22312, KG.k_set), KG.k_team, (R.T(_t22337 = R.Get(o_22310, KG.k_team)) ? _t22337 : ((V)"1v4")));
#line 13 "testkit"
if (R.SNe(R.Get(ZK_22311, KG.k_mode), ((V)"menu")))
{
#line 13 "testkit"
R.CallM(ZK_22311, KG.k_setMode, ((V)"menu"));
}
#line 14 "testkit"
R.CallM(ZK_22311, KG.k_startNight, R.Get(o_22310, KG.k_role), (R.T(_t22338 = R.Get(o_22310, KG.k_opt)) ? _t22338 : ((V)JsObject.New())));
#line 15 "testkit"
G_22313 = R.Get(ZK_22311, KG.k_G);
#line 15 "testkit"
R.Set(R.Get(G_22313, KG.k_you), KG.k_bot, V.True);
#line 15 "testkit"
R.CallM(ZK_22311, KG.k_setMode, ((V)"game"));
#line 16 "testkit"
centre_22314 = R.CallM(R.CallM(R.Get(G_22313, KG.k_gens), KG.k_filter, ((V)R.Fn("", 1, (V _ath22340, V g_22315) => {
V _t22341 = default;
return (R.T(_t22341 = R.Get(GL.c_window.Get(), KG.k_wwInCentre)) ? R.Call(GL.c_wwInCentre.Get(), V.Undef, R.Get(g_22315, KG.k_tx), R.Get(g_22315, KG.k_ty)) : _t22341);
}))), KG.k_map, ((V)R.Fn("", 1, (V _ath22339, V g_22316) => {
return ((V)R.Arr(R.Get(g_22316, KG.k_tx), R.Get(g_22316, KG.k_ty)));
})));
#line 17 "testkit"
return ((V)JsObject.New().P(KG.k_map, R.Get(G_22313, KG.k_map)).P(KG.k_role, R.Get(G_22313, KG.k_role)).P(KG.k_duo, R.Get(G_22313, KG.k_duo)).P(KG.k_ranked, R.Get(G_22313, KG.k_ranked)).P(KG.k_ev, R.Get(G_22313, KG.k_ev)).P(KG.k_diff, R.Get(G_22313, KG.k_diff)).P(KG.k_you, R.Get(R.Get(R.Get(G_22313, KG.k_you), KG.k_ch), KG.k_id)).P(KG.k_killers, R.CallM(R.Get(G_22313, KG.k_killers), KG.k_map, ((V)R.Fn("", 1, (V _ath22342, V k_22317) => {
return R.Get(R.Get(k_22317, KG.k_ch), KG.k_id);
})))).P(KG.k_surv, R.CallM(R.Get(G_22313, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath22343, V s_22318) => {
return R.Get(R.Get(s_22318, KG.k_ch), KG.k_id);
})))).P(KG.k_gens, R.CallM(R.Get(G_22313, KG.k_gens), KG.k_map, ((V)R.Fn("", 1, (V _ath22344, V g_22319) => {
return ((V)R.Arr(R.Get(g_22319, KG.k_tx), R.Get(g_22319, KG.k_ty)));
})))).P(KG.k_centre, centre_22314).P(KG.k_timer, R.Get(G_22313, KG.k_timer)));
return V.Undef;
}))).P(KG.k_step, R.Ctor(R.Fn("step", 2, (V th22345, V n_22320, V renderEvery_22321) => {
V _t22347 = default, _t22348 = default, _t22350 = default, _t22351 = default, _t22352 = default, _t22353 = default, _t22354 = default, _t22355 = default, _t22356 = default;
V ZK_22322 = default;
V G_22323 = default;
V i_22324 = default;
#line 20 "testkit"
ZK_22322 = R.Call(Z_22305, V.Undef);
#line 20 "testkit"
G_22323 = R.Get(ZK_22322, KG.k_G);
i_22324 = ((V)0);
#line 21 "testkit"
{
for (; R.Lt(i_22324, n_22320); R.PostInc(ref i_22324, 1))
{
#line 21 "testkit"
G_22323 = R.Get(ZK_22322, KG.k_G);
#line 21 "testkit"
if ((!R.T(G_22323) || R.T(R.Get(G_22323, KG.k_over))))
{
#line 21 "testkit"
break;
}
#line 22 "testkit"
try
{
#line 22 "testkit"
R.CallM(ZK_22322, KG.k_updateGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex22346)
{
V e_22325 = R.Caught(_ex22346);
#line 22 "testkit"
R.CallM(R.Get(th22345, KG.k_errs), KG.k_push, R.Add(((V)"update: "), (R.T(_t22347 = (R.T(_t22348 = e_22325) ? R.Get(e_22325, KG.k_stack) : _t22348)) ? _t22347 : e_22325)));
#line 22 "testkit"
break;
}
#line 23 "testkit"
if ((R.T(renderEvery_22321) && R.SEq(R.Mod(i_22324, renderEvery_22321), ((V)0))))
{
#line 23 "testkit"
try
{
#line 23 "testkit"
R.CallM(ZK_22322, KG.k_renderGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex22349)
{
V e_22326 = R.Caught(_ex22349);
#line 23 "testkit"
R.CallM(R.Get(th22345, KG.k_errs), KG.k_push, R.Add(((V)"render: "), (R.T(_t22350 = (R.T(_t22351 = e_22326) ? R.Get(e_22326, KG.k_stack) : _t22351)) ? _t22350 : e_22326)));
#line 23 "testkit"
break;
}
}
#line 24 "testkit"
R.Set(R.Get(G_22323, KG.k_you), KG.k_bot, V.True);
}
}
#line 26 "testkit"
G_22323 = R.Get(ZK_22322, KG.k_G);
#line 27 "testkit"
return ((V)JsObject.New().P(KG.k_i, i_22324).P(KG.k_over, V.Bool(!!(R.T(G_22323) && R.T(R.Get(G_22323, KG.k_over))))).P(KG.k_t, (R.T(_t22352 = G_22323) ? R.Pos(R.CallM(R.Get(G_22323, KG.k_t), KG.k_toFixed, ((V)1))) : _t22352)).P(KG.k_timer, (R.T(_t22353 = G_22323) ? R.Pos(R.CallM(R.Get(G_22323, KG.k_timer), KG.k_toFixed, ((V)1))) : _t22353)).P(KG.k_gd, (R.T(_t22354 = G_22323) ? R.Get(G_22323, KG.k_gensDone) : _t22354)).P(KG.k_gn, (R.T(_t22355 = G_22323) ? R.Get(G_22323, KG.k_gensNeed) : _t22355)).P(KG.k_surv, (R.T(_t22356 = G_22323) ? R.CallM(R.Get(G_22323, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath22357, V s_22327) => {
return R.Get(s_22327, KG.k_state);
}))) : _t22356)).P(KG.k_mode, R.Get(ZK_22322, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th22345, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
}))).P(KG.k_finish, R.Ctor(R.Fn("finish", 0, (V th22358) => {
V ZK_22328 = default;
#line 30 "testkit"
ZK_22328 = R.Call(Z_22305, V.Undef);
#line 30 "testkit"
try
{
#line 30 "testkit"
if ((R.T(R.Get(ZK_22328, KG.k_G)) && !R.T(R.Get(R.Get(ZK_22328, KG.k_G), KG.k_over))))
{
#line 30 "testkit"
if (R.T(R.Get(ZK_22328, KG.k_forceEnd))) {
R.CallM(ZK_22328, KG.k_forceEnd);
}
}
}
catch (Exception _ex22359)
{
V e_22329 = R.Caught(_ex22359);
#line 30 "testkit"
R.CallM(R.Get(th22358, KG.k_errs), KG.k_push, R.Add(((V)"forceEnd: "), e_22329));
}
#line 30 "testkit"
return ((V)JsObject.New().P(KG.k_mode, R.Get(ZK_22328, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th22358, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
})))));
return V.Undef;
}))), V.Undef);
#line 34 "testkit"
R.Set(GL.c_window.Get(), KG.k___SCR, R.New(GL.c_Map.Get(), ((V)R.Arr(((V)R.Arr(((V)"openLobby()"), ((V)R.Ctor(R.Fn("", 0, (V th22360) => {
#line 35 "testkit"
R.Call(GL.c_openLobby.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('h')"), ((V)R.Ctor(R.Fn("", 0, (V th22361) => {
#line 36 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"h"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('k')"), ((V)R.Ctor(R.Fn("", 0, (V th22362) => {
#line 37 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"k"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openStats()"), ((V)R.Ctor(R.Fn("", 0, (V th22363) => {
#line 38 "testkit"
R.Call(GL.c_openStats.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openSettings()"), ((V)R.Ctor(R.Fn("", 0, (V th22364) => {
#line 39 "testkit"
R.Call(GL.c_openSettings.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openProfile()"), ((V)R.Ctor(R.Fn("", 0, (V th22365) => {
#line 40 "testkit"
R.Call(GL.c_openProfile.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openShop()"), ((V)R.Ctor(R.Fn("", 0, (V th22366) => {
#line 41 "testkit"
R.Call(GL.c_openShop.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openPass()"), ((V)R.Ctor(R.Fn("", 0, (V th22367) => {
#line 42 "testkit"
R.Call(GL.c_openPass.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openAch()"), ((V)R.Ctor(R.Fn("", 0, (V th22368) => {
#line 43 "testkit"
R.Call(GL.c_openAch.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openHallo()"), ((V)R.Ctor(R.Fn("", 0, (V th22369) => {
#line 44 "testkit"
R.Call(GL.c_openHallo.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openStory()"), ((V)R.Ctor(R.Fn("", 0, (V th22370) => {
#line 45 "testkit"
R.Call(GL.c_openStory.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openTerr()"), ((V)R.Ctor(R.Fn("", 0, (V th22371) => {
#line 46 "testkit"
R.Call(GL.c_openTerr.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"show('about')"), ((V)R.Ctor(R.Fn("", 0, (V th22372) => {
#line 47 "testkit"
R.Call(GL.c_show.Get(), V.Undef, ((V)"about"));
return V.Undef;
}))))), ((V)R.Arr(((V)"lanOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th22373) => {
#line 48 "testkit"
R.Call(GL.c_lanOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"frOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th22374) => {
#line 49 "testkit"
R.Call(GL.c_frOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openChlog()"), ((V)R.Ctor(R.Fn("", 0, (V th22375) => {
#line 50 "testkit"
R.Call(GL.c_openChlog.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"confirmBox('Тест?',()=>{})"), ((V)R.Ctor(R.Fn("", 0, (V th22376) => {
#line 51 "testkit"
R.Call(GL.c_confirmBox.Get(), V.Undef, ((V)"Тест?"), ((V)R.Fn("", 0, (V _ath22377) => {
return V.Undef;
})));
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='chorist';window.__forceMap='pizza';ZK.startNight('s');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22378) => {
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"chorist"));
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"pizza"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"s"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='freddy';window.__forceMap='park';ZK.startNight('k');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22379) => {
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"freddy"));
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"park"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"k"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceMap='anime';ZK.startNight('s');ZK.beginGame();pauseGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22380) => {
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
