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
R.Call(((V)R.Ctor(R.Fn("", 0, (V th22489) => {
V Z_22464 = default;
#line 3 "testkit"
Z_22464 = ((V)R.Fn("Z", 0, (V _ath22490) => {
return R.Get(GL.c_window.Get(), KG.k_ZK);
}));
#line 4 "testkit"
R.Set(GL.c_window.Get(), KG.k___T, ((V)JsObject.New().P(KG.k_errs, ((V)R.Arr())).P(KG.k_lists, R.Ctor(R.Fn("lists", 0, (V th22491) => {
V K_22465 = default;
V H_22466 = default;
#line 6 "testkit"
K_22465 = R.CallM(R.Get(R.Call(Z_22464, V.Undef), KG.k_KILLERS), KG.k_map, ((V)R.Fn("", 1, (V _ath22492, V k_22467) => {
return R.Get(k_22467, KG.k_id);
})));
H_22466 = R.CallM(R.Get(R.Call(Z_22464, V.Undef), KG.k_HUNTERS), KG.k_map, ((V)R.Fn("", 1, (V _ath22493, V h_22468) => {
return R.Get(h_22468, KG.k_id);
})));
#line 6 "testkit"
return ((V)JsObject.New().P(KG.k_K, K_22465).P(KG.k_H, H_22466));
return V.Undef;
}))).P(KG.k_start, R.Ctor(R.Fn("start", 1, (V th22494, V o_22469) => {
V _t22495 = default, _t22496 = default, _t22497 = default;
V ZK_22470 = default;
V S_22471 = default;
V G_22472 = default;
V centre_22473 = default;
#line 8 "testkit"
ZK_22470 = R.Call(Z_22464, V.Undef);
S_22471 = R.Get(ZK_22470, KG.k_S);
#line 8 "testkit"
R.Set(th22494, KG.k_errs, ((V)R.Arr()));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noIntro, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noVoice, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noStreak, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noLoad, ((V)1));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, R.Get(o_22469, KG.k_map));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, R.Get(o_22469, KG.k_killer));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forcePartner, R.Get(o_22469, KG.k_partner));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceTeam, (R.T(_t22495 = R.Get(o_22469, KG.k_team)) ? _t22495 : ((V)"1v4")));
#line 11 "testkit"
if (R.T(R.Get(o_22469, KG.k_surv)))
{
#line 11 "testkit"
R.Set(R.Get(S_22471, KG.k_sel), KG.k_h, R.Get(o_22469, KG.k_surv));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_22471, KG.k_unl), KG.k_h), KG.k_includes, R.Get(o_22469, KG.k_surv))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_22471, KG.k_unl), KG.k_h), KG.k_push, R.Get(o_22469, KG.k_surv));
}
}
#line 11 "testkit"
if (R.T(R.Get(o_22469, KG.k_pk)))
{
#line 11 "testkit"
R.Set(R.Get(S_22471, KG.k_sel), KG.k_k, R.Get(o_22469, KG.k_pk));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_22471, KG.k_unl), KG.k_k), KG.k_includes, R.Get(o_22469, KG.k_pk))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_22471, KG.k_unl), KG.k_k), KG.k_push, R.Get(o_22469, KG.k_pk));
}
}
#line 12 "testkit"
R.Set(R.Get(S_22471, KG.k_set), KG.k_diff, ((R.Get(o_22469, KG.k_diff)).IsUndef ? ((V)1) : R.Get(o_22469, KG.k_diff)));
#line 12 "testkit"
R.Set(R.Get(S_22471, KG.k_rank), KG.k_mode, (R.T(R.Get(o_22469, KG.k_ranked)) ? ((V)"ranked") : ((V)"casual")));
#line 12 "testkit"
R.Set(R.Get(S_22471, KG.k_set), KG.k_team, (R.T(_t22496 = R.Get(o_22469, KG.k_team)) ? _t22496 : ((V)"1v4")));
#line 13 "testkit"
if (R.SNe(R.Get(ZK_22470, KG.k_mode), ((V)"menu")))
{
#line 13 "testkit"
R.CallM(ZK_22470, KG.k_setMode, ((V)"menu"));
}
#line 14 "testkit"
R.CallM(ZK_22470, KG.k_startNight, R.Get(o_22469, KG.k_role), (R.T(_t22497 = R.Get(o_22469, KG.k_opt)) ? _t22497 : ((V)JsObject.New())));
#line 15 "testkit"
G_22472 = R.Get(ZK_22470, KG.k_G);
#line 15 "testkit"
R.Set(R.Get(G_22472, KG.k_you), KG.k_bot, V.True);
#line 15 "testkit"
R.CallM(ZK_22470, KG.k_setMode, ((V)"game"));
#line 16 "testkit"
centre_22473 = R.CallM(R.CallM(R.Get(G_22472, KG.k_gens), KG.k_filter, ((V)R.Fn("", 1, (V _ath22499, V g_22474) => {
V _t22500 = default;
return (R.T(_t22500 = R.Get(GL.c_window.Get(), KG.k_wwInCentre)) ? R.Call(GL.c_wwInCentre.Get(), V.Undef, R.Get(g_22474, KG.k_tx), R.Get(g_22474, KG.k_ty)) : _t22500);
}))), KG.k_map, ((V)R.Fn("", 1, (V _ath22498, V g_22475) => {
return ((V)R.Arr(R.Get(g_22475, KG.k_tx), R.Get(g_22475, KG.k_ty)));
})));
#line 17 "testkit"
return ((V)JsObject.New().P(KG.k_map, R.Get(G_22472, KG.k_map)).P(KG.k_role, R.Get(G_22472, KG.k_role)).P(KG.k_duo, R.Get(G_22472, KG.k_duo)).P(KG.k_ranked, R.Get(G_22472, KG.k_ranked)).P(KG.k_ev, R.Get(G_22472, KG.k_ev)).P(KG.k_diff, R.Get(G_22472, KG.k_diff)).P(KG.k_you, R.Get(R.Get(R.Get(G_22472, KG.k_you), KG.k_ch), KG.k_id)).P(KG.k_killers, R.CallM(R.Get(G_22472, KG.k_killers), KG.k_map, ((V)R.Fn("", 1, (V _ath22501, V k_22476) => {
return R.Get(R.Get(k_22476, KG.k_ch), KG.k_id);
})))).P(KG.k_surv, R.CallM(R.Get(G_22472, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath22502, V s_22477) => {
return R.Get(R.Get(s_22477, KG.k_ch), KG.k_id);
})))).P(KG.k_gens, R.CallM(R.Get(G_22472, KG.k_gens), KG.k_map, ((V)R.Fn("", 1, (V _ath22503, V g_22478) => {
return ((V)R.Arr(R.Get(g_22478, KG.k_tx), R.Get(g_22478, KG.k_ty)));
})))).P(KG.k_centre, centre_22473).P(KG.k_timer, R.Get(G_22472, KG.k_timer)));
return V.Undef;
}))).P(KG.k_step, R.Ctor(R.Fn("step", 2, (V th22504, V n_22479, V renderEvery_22480) => {
V _t22506 = default, _t22507 = default, _t22509 = default, _t22510 = default, _t22511 = default, _t22512 = default, _t22513 = default, _t22514 = default, _t22515 = default;
V ZK_22481 = default;
V G_22482 = default;
V i_22483 = default;
#line 20 "testkit"
ZK_22481 = R.Call(Z_22464, V.Undef);
#line 20 "testkit"
G_22482 = R.Get(ZK_22481, KG.k_G);
i_22483 = ((V)0);
#line 21 "testkit"
{
for (; R.Lt(i_22483, n_22479); R.PostInc(ref i_22483, 1))
{
#line 21 "testkit"
G_22482 = R.Get(ZK_22481, KG.k_G);
#line 21 "testkit"
if ((!R.T(G_22482) || R.T(R.Get(G_22482, KG.k_over))))
{
#line 21 "testkit"
break;
}
#line 22 "testkit"
try
{
#line 22 "testkit"
R.CallM(ZK_22481, KG.k_updateGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex22505)
{
V e_22484 = R.Caught(_ex22505);
#line 22 "testkit"
R.CallM(R.Get(th22504, KG.k_errs), KG.k_push, R.Add(((V)"update: "), (R.T(_t22506 = (R.T(_t22507 = e_22484) ? R.Get(e_22484, KG.k_stack) : _t22507)) ? _t22506 : e_22484)));
#line 22 "testkit"
break;
}
#line 23 "testkit"
if ((R.T(renderEvery_22480) && R.SEq(R.Mod(i_22483, renderEvery_22480), ((V)0))))
{
#line 23 "testkit"
try
{
#line 23 "testkit"
R.CallM(ZK_22481, KG.k_renderGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex22508)
{
V e_22485 = R.Caught(_ex22508);
#line 23 "testkit"
R.CallM(R.Get(th22504, KG.k_errs), KG.k_push, R.Add(((V)"render: "), (R.T(_t22509 = (R.T(_t22510 = e_22485) ? R.Get(e_22485, KG.k_stack) : _t22510)) ? _t22509 : e_22485)));
#line 23 "testkit"
break;
}
}
#line 24 "testkit"
R.Set(R.Get(G_22482, KG.k_you), KG.k_bot, V.True);
}
}
#line 26 "testkit"
G_22482 = R.Get(ZK_22481, KG.k_G);
#line 27 "testkit"
return ((V)JsObject.New().P(KG.k_i, i_22483).P(KG.k_over, V.Bool(!!(R.T(G_22482) && R.T(R.Get(G_22482, KG.k_over))))).P(KG.k_t, (R.T(_t22511 = G_22482) ? R.Pos(R.CallM(R.Get(G_22482, KG.k_t), KG.k_toFixed, ((V)1))) : _t22511)).P(KG.k_timer, (R.T(_t22512 = G_22482) ? R.Pos(R.CallM(R.Get(G_22482, KG.k_timer), KG.k_toFixed, ((V)1))) : _t22512)).P(KG.k_gd, (R.T(_t22513 = G_22482) ? R.Get(G_22482, KG.k_gensDone) : _t22513)).P(KG.k_gn, (R.T(_t22514 = G_22482) ? R.Get(G_22482, KG.k_gensNeed) : _t22514)).P(KG.k_surv, (R.T(_t22515 = G_22482) ? R.CallM(R.Get(G_22482, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath22516, V s_22486) => {
return R.Get(s_22486, KG.k_state);
}))) : _t22515)).P(KG.k_mode, R.Get(ZK_22481, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th22504, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
}))).P(KG.k_finish, R.Ctor(R.Fn("finish", 0, (V th22517) => {
V ZK_22487 = default;
#line 30 "testkit"
ZK_22487 = R.Call(Z_22464, V.Undef);
#line 30 "testkit"
try
{
#line 30 "testkit"
if ((R.T(R.Get(ZK_22487, KG.k_G)) && !R.T(R.Get(R.Get(ZK_22487, KG.k_G), KG.k_over))))
{
#line 30 "testkit"
if (R.T(R.Get(ZK_22487, KG.k_forceEnd))) {
R.CallM(ZK_22487, KG.k_forceEnd);
}
}
}
catch (Exception _ex22518)
{
V e_22488 = R.Caught(_ex22518);
#line 30 "testkit"
R.CallM(R.Get(th22517, KG.k_errs), KG.k_push, R.Add(((V)"forceEnd: "), e_22488));
}
#line 30 "testkit"
return ((V)JsObject.New().P(KG.k_mode, R.Get(ZK_22487, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th22517, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
})))));
return V.Undef;
}))), V.Undef);
#line 34 "testkit"
R.Set(GL.c_window.Get(), KG.k___SCR, R.New(GL.c_Map.Get(), ((V)R.Arr(((V)R.Arr(((V)"openLobby()"), ((V)R.Ctor(R.Fn("", 0, (V th22519) => {
#line 35 "testkit"
R.Call(GL.c_openLobby.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('h')"), ((V)R.Ctor(R.Fn("", 0, (V th22520) => {
#line 36 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"h"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('k')"), ((V)R.Ctor(R.Fn("", 0, (V th22521) => {
#line 37 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"k"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openStats()"), ((V)R.Ctor(R.Fn("", 0, (V th22522) => {
#line 38 "testkit"
R.Call(GL.c_openStats.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openSettings()"), ((V)R.Ctor(R.Fn("", 0, (V th22523) => {
#line 39 "testkit"
R.Call(GL.c_openSettings.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openProfile()"), ((V)R.Ctor(R.Fn("", 0, (V th22524) => {
#line 40 "testkit"
R.Call(GL.c_openProfile.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openShop()"), ((V)R.Ctor(R.Fn("", 0, (V th22525) => {
#line 41 "testkit"
R.Call(GL.c_openShop.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openPass()"), ((V)R.Ctor(R.Fn("", 0, (V th22526) => {
#line 42 "testkit"
R.Call(GL.c_openPass.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openAch()"), ((V)R.Ctor(R.Fn("", 0, (V th22527) => {
#line 43 "testkit"
R.Call(GL.c_openAch.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openHallo()"), ((V)R.Ctor(R.Fn("", 0, (V th22528) => {
#line 44 "testkit"
R.Call(GL.c_openHallo.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openStory()"), ((V)R.Ctor(R.Fn("", 0, (V th22529) => {
#line 45 "testkit"
R.Call(GL.c_openStory.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openTerr()"), ((V)R.Ctor(R.Fn("", 0, (V th22530) => {
#line 46 "testkit"
R.Call(GL.c_openTerr.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"show('about')"), ((V)R.Ctor(R.Fn("", 0, (V th22531) => {
#line 47 "testkit"
R.Call(GL.c_show.Get(), V.Undef, ((V)"about"));
return V.Undef;
}))))), ((V)R.Arr(((V)"lanOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th22532) => {
#line 48 "testkit"
R.Call(GL.c_lanOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"frOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th22533) => {
#line 49 "testkit"
R.Call(GL.c_frOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openChlog()"), ((V)R.Ctor(R.Fn("", 0, (V th22534) => {
#line 50 "testkit"
R.Call(GL.c_openChlog.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"confirmBox('Тест?',()=>{})"), ((V)R.Ctor(R.Fn("", 0, (V th22535) => {
#line 51 "testkit"
R.Call(GL.c_confirmBox.Get(), V.Undef, ((V)"Тест?"), ((V)R.Fn("", 0, (V _ath22536) => {
return V.Undef;
})));
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='chorist';window.__forceMap='pizza';ZK.startNight('s');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22537) => {
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"chorist"));
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"pizza"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"s"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='freddy';window.__forceMap='park';ZK.startNight('k');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22538) => {
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"freddy"));
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"park"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"k"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceMap='anime';ZK.startNight('s');ZK.beginGame();pauseGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22539) => {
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
