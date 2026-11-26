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
R.Call(((V)R.Ctor(R.Fn("", 0, (V th22452) => {
V Z_22427 = default;
#line 3 "testkit"
Z_22427 = ((V)R.Fn("Z", 0, (V _ath22453) => {
return R.Get(GL.c_window.Get(), KG.k_ZK);
}));
#line 4 "testkit"
R.Set(GL.c_window.Get(), KG.k___T, ((V)JsObject.New().P(KG.k_errs, ((V)R.Arr())).P(KG.k_lists, R.Ctor(R.Fn("lists", 0, (V th22454) => {
V K_22428 = default;
V H_22429 = default;
#line 6 "testkit"
K_22428 = R.CallM(R.Get(R.Call(Z_22427, V.Undef), KG.k_KILLERS), KG.k_map, ((V)R.Fn("", 1, (V _ath22455, V k_22430) => {
return R.Get(k_22430, KG.k_id);
})));
H_22429 = R.CallM(R.Get(R.Call(Z_22427, V.Undef), KG.k_HUNTERS), KG.k_map, ((V)R.Fn("", 1, (V _ath22456, V h_22431) => {
return R.Get(h_22431, KG.k_id);
})));
#line 6 "testkit"
return ((V)JsObject.New().P(KG.k_K, K_22428).P(KG.k_H, H_22429));
return V.Undef;
}))).P(KG.k_start, R.Ctor(R.Fn("start", 1, (V th22457, V o_22432) => {
V _t22458 = default, _t22459 = default, _t22460 = default;
V ZK_22433 = default;
V S_22434 = default;
V G_22435 = default;
V centre_22436 = default;
#line 8 "testkit"
ZK_22433 = R.Call(Z_22427, V.Undef);
S_22434 = R.Get(ZK_22433, KG.k_S);
#line 8 "testkit"
R.Set(th22457, KG.k_errs, ((V)R.Arr()));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noIntro, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noVoice, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noStreak, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noLoad, ((V)1));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, R.Get(o_22432, KG.k_map));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, R.Get(o_22432, KG.k_killer));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forcePartner, R.Get(o_22432, KG.k_partner));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceTeam, (R.T(_t22458 = R.Get(o_22432, KG.k_team)) ? _t22458 : ((V)"1v4")));
#line 11 "testkit"
if (R.T(R.Get(o_22432, KG.k_surv)))
{
#line 11 "testkit"
R.Set(R.Get(S_22434, KG.k_sel), KG.k_h, R.Get(o_22432, KG.k_surv));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_22434, KG.k_unl), KG.k_h), KG.k_includes, R.Get(o_22432, KG.k_surv))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_22434, KG.k_unl), KG.k_h), KG.k_push, R.Get(o_22432, KG.k_surv));
}
}
#line 11 "testkit"
if (R.T(R.Get(o_22432, KG.k_pk)))
{
#line 11 "testkit"
R.Set(R.Get(S_22434, KG.k_sel), KG.k_k, R.Get(o_22432, KG.k_pk));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_22434, KG.k_unl), KG.k_k), KG.k_includes, R.Get(o_22432, KG.k_pk))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_22434, KG.k_unl), KG.k_k), KG.k_push, R.Get(o_22432, KG.k_pk));
}
}
#line 12 "testkit"
R.Set(R.Get(S_22434, KG.k_set), KG.k_diff, ((R.Get(o_22432, KG.k_diff)).IsUndef ? ((V)1) : R.Get(o_22432, KG.k_diff)));
#line 12 "testkit"
R.Set(R.Get(S_22434, KG.k_rank), KG.k_mode, (R.T(R.Get(o_22432, KG.k_ranked)) ? ((V)"ranked") : ((V)"casual")));
#line 12 "testkit"
R.Set(R.Get(S_22434, KG.k_set), KG.k_team, (R.T(_t22459 = R.Get(o_22432, KG.k_team)) ? _t22459 : ((V)"1v4")));
#line 13 "testkit"
if (R.SNe(R.Get(ZK_22433, KG.k_mode), ((V)"menu")))
{
#line 13 "testkit"
R.CallM(ZK_22433, KG.k_setMode, ((V)"menu"));
}
#line 14 "testkit"
R.CallM(ZK_22433, KG.k_startNight, R.Get(o_22432, KG.k_role), (R.T(_t22460 = R.Get(o_22432, KG.k_opt)) ? _t22460 : ((V)JsObject.New())));
#line 15 "testkit"
G_22435 = R.Get(ZK_22433, KG.k_G);
#line 15 "testkit"
R.Set(R.Get(G_22435, KG.k_you), KG.k_bot, V.True);
#line 15 "testkit"
R.CallM(ZK_22433, KG.k_setMode, ((V)"game"));
#line 16 "testkit"
centre_22436 = R.CallM(R.CallM(R.Get(G_22435, KG.k_gens), KG.k_filter, ((V)R.Fn("", 1, (V _ath22462, V g_22437) => {
V _t22463 = default;
return (R.T(_t22463 = R.Get(GL.c_window.Get(), KG.k_wwInCentre)) ? R.Call(GL.c_wwInCentre.Get(), V.Undef, R.Get(g_22437, KG.k_tx), R.Get(g_22437, KG.k_ty)) : _t22463);
}))), KG.k_map, ((V)R.Fn("", 1, (V _ath22461, V g_22438) => {
return ((V)R.Arr(R.Get(g_22438, KG.k_tx), R.Get(g_22438, KG.k_ty)));
})));
#line 17 "testkit"
return ((V)JsObject.New().P(KG.k_map, R.Get(G_22435, KG.k_map)).P(KG.k_role, R.Get(G_22435, KG.k_role)).P(KG.k_duo, R.Get(G_22435, KG.k_duo)).P(KG.k_ranked, R.Get(G_22435, KG.k_ranked)).P(KG.k_ev, R.Get(G_22435, KG.k_ev)).P(KG.k_diff, R.Get(G_22435, KG.k_diff)).P(KG.k_you, R.Get(R.Get(R.Get(G_22435, KG.k_you), KG.k_ch), KG.k_id)).P(KG.k_killers, R.CallM(R.Get(G_22435, KG.k_killers), KG.k_map, ((V)R.Fn("", 1, (V _ath22464, V k_22439) => {
return R.Get(R.Get(k_22439, KG.k_ch), KG.k_id);
})))).P(KG.k_surv, R.CallM(R.Get(G_22435, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath22465, V s_22440) => {
return R.Get(R.Get(s_22440, KG.k_ch), KG.k_id);
})))).P(KG.k_gens, R.CallM(R.Get(G_22435, KG.k_gens), KG.k_map, ((V)R.Fn("", 1, (V _ath22466, V g_22441) => {
return ((V)R.Arr(R.Get(g_22441, KG.k_tx), R.Get(g_22441, KG.k_ty)));
})))).P(KG.k_centre, centre_22436).P(KG.k_timer, R.Get(G_22435, KG.k_timer)));
return V.Undef;
}))).P(KG.k_step, R.Ctor(R.Fn("step", 2, (V th22467, V n_22442, V renderEvery_22443) => {
V _t22469 = default, _t22470 = default, _t22472 = default, _t22473 = default, _t22474 = default, _t22475 = default, _t22476 = default, _t22477 = default, _t22478 = default;
V ZK_22444 = default;
V G_22445 = default;
V i_22446 = default;
#line 20 "testkit"
ZK_22444 = R.Call(Z_22427, V.Undef);
#line 20 "testkit"
G_22445 = R.Get(ZK_22444, KG.k_G);
i_22446 = ((V)0);
#line 21 "testkit"
{
for (; R.Lt(i_22446, n_22442); R.PostInc(ref i_22446, 1))
{
#line 21 "testkit"
G_22445 = R.Get(ZK_22444, KG.k_G);
#line 21 "testkit"
if ((!R.T(G_22445) || R.T(R.Get(G_22445, KG.k_over))))
{
#line 21 "testkit"
break;
}
#line 22 "testkit"
try
{
#line 22 "testkit"
R.CallM(ZK_22444, KG.k_updateGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex22468)
{
V e_22447 = R.Caught(_ex22468);
#line 22 "testkit"
R.CallM(R.Get(th22467, KG.k_errs), KG.k_push, R.Add(((V)"update: "), (R.T(_t22469 = (R.T(_t22470 = e_22447) ? R.Get(e_22447, KG.k_stack) : _t22470)) ? _t22469 : e_22447)));
#line 22 "testkit"
break;
}
#line 23 "testkit"
if ((R.T(renderEvery_22443) && R.SEq(R.Mod(i_22446, renderEvery_22443), ((V)0))))
{
#line 23 "testkit"
try
{
#line 23 "testkit"
R.CallM(ZK_22444, KG.k_renderGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex22471)
{
V e_22448 = R.Caught(_ex22471);
#line 23 "testkit"
R.CallM(R.Get(th22467, KG.k_errs), KG.k_push, R.Add(((V)"render: "), (R.T(_t22472 = (R.T(_t22473 = e_22448) ? R.Get(e_22448, KG.k_stack) : _t22473)) ? _t22472 : e_22448)));
#line 23 "testkit"
break;
}
}
#line 24 "testkit"
R.Set(R.Get(G_22445, KG.k_you), KG.k_bot, V.True);
}
}
#line 26 "testkit"
G_22445 = R.Get(ZK_22444, KG.k_G);
#line 27 "testkit"
return ((V)JsObject.New().P(KG.k_i, i_22446).P(KG.k_over, V.Bool(!!(R.T(G_22445) && R.T(R.Get(G_22445, KG.k_over))))).P(KG.k_t, (R.T(_t22474 = G_22445) ? R.Pos(R.CallM(R.Get(G_22445, KG.k_t), KG.k_toFixed, ((V)1))) : _t22474)).P(KG.k_timer, (R.T(_t22475 = G_22445) ? R.Pos(R.CallM(R.Get(G_22445, KG.k_timer), KG.k_toFixed, ((V)1))) : _t22475)).P(KG.k_gd, (R.T(_t22476 = G_22445) ? R.Get(G_22445, KG.k_gensDone) : _t22476)).P(KG.k_gn, (R.T(_t22477 = G_22445) ? R.Get(G_22445, KG.k_gensNeed) : _t22477)).P(KG.k_surv, (R.T(_t22478 = G_22445) ? R.CallM(R.Get(G_22445, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath22479, V s_22449) => {
return R.Get(s_22449, KG.k_state);
}))) : _t22478)).P(KG.k_mode, R.Get(ZK_22444, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th22467, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
}))).P(KG.k_finish, R.Ctor(R.Fn("finish", 0, (V th22480) => {
V ZK_22450 = default;
#line 30 "testkit"
ZK_22450 = R.Call(Z_22427, V.Undef);
#line 30 "testkit"
try
{
#line 30 "testkit"
if ((R.T(R.Get(ZK_22450, KG.k_G)) && !R.T(R.Get(R.Get(ZK_22450, KG.k_G), KG.k_over))))
{
#line 30 "testkit"
if (R.T(R.Get(ZK_22450, KG.k_forceEnd))) {
R.CallM(ZK_22450, KG.k_forceEnd);
}
}
}
catch (Exception _ex22481)
{
V e_22451 = R.Caught(_ex22481);
#line 30 "testkit"
R.CallM(R.Get(th22480, KG.k_errs), KG.k_push, R.Add(((V)"forceEnd: "), e_22451));
}
#line 30 "testkit"
return ((V)JsObject.New().P(KG.k_mode, R.Get(ZK_22450, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th22480, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
})))));
return V.Undef;
}))), V.Undef);
#line 34 "testkit"
R.Set(GL.c_window.Get(), KG.k___SCR, R.New(GL.c_Map.Get(), ((V)R.Arr(((V)R.Arr(((V)"openLobby()"), ((V)R.Ctor(R.Fn("", 0, (V th22482) => {
#line 35 "testkit"
R.Call(GL.c_openLobby.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('h')"), ((V)R.Ctor(R.Fn("", 0, (V th22483) => {
#line 36 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"h"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('k')"), ((V)R.Ctor(R.Fn("", 0, (V th22484) => {
#line 37 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"k"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openStats()"), ((V)R.Ctor(R.Fn("", 0, (V th22485) => {
#line 38 "testkit"
R.Call(GL.c_openStats.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openSettings()"), ((V)R.Ctor(R.Fn("", 0, (V th22486) => {
#line 39 "testkit"
R.Call(GL.c_openSettings.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openProfile()"), ((V)R.Ctor(R.Fn("", 0, (V th22487) => {
#line 40 "testkit"
R.Call(GL.c_openProfile.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openShop()"), ((V)R.Ctor(R.Fn("", 0, (V th22488) => {
#line 41 "testkit"
R.Call(GL.c_openShop.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openPass()"), ((V)R.Ctor(R.Fn("", 0, (V th22489) => {
#line 42 "testkit"
R.Call(GL.c_openPass.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openAch()"), ((V)R.Ctor(R.Fn("", 0, (V th22490) => {
#line 43 "testkit"
R.Call(GL.c_openAch.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openHallo()"), ((V)R.Ctor(R.Fn("", 0, (V th22491) => {
#line 44 "testkit"
R.Call(GL.c_openHallo.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openStory()"), ((V)R.Ctor(R.Fn("", 0, (V th22492) => {
#line 45 "testkit"
R.Call(GL.c_openStory.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openTerr()"), ((V)R.Ctor(R.Fn("", 0, (V th22493) => {
#line 46 "testkit"
R.Call(GL.c_openTerr.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"show('about')"), ((V)R.Ctor(R.Fn("", 0, (V th22494) => {
#line 47 "testkit"
R.Call(GL.c_show.Get(), V.Undef, ((V)"about"));
return V.Undef;
}))))), ((V)R.Arr(((V)"lanOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th22495) => {
#line 48 "testkit"
R.Call(GL.c_lanOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"frOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th22496) => {
#line 49 "testkit"
R.Call(GL.c_frOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openChlog()"), ((V)R.Ctor(R.Fn("", 0, (V th22497) => {
#line 50 "testkit"
R.Call(GL.c_openChlog.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"confirmBox('Тест?',()=>{})"), ((V)R.Ctor(R.Fn("", 0, (V th22498) => {
#line 51 "testkit"
R.Call(GL.c_confirmBox.Get(), V.Undef, ((V)"Тест?"), ((V)R.Fn("", 0, (V _ath22499) => {
return V.Undef;
})));
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='chorist';window.__forceMap='pizza';ZK.startNight('s');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22500) => {
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"chorist"));
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"pizza"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"s"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='freddy';window.__forceMap='park';ZK.startNight('k');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22501) => {
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"freddy"));
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"park"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"k"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceMap='anime';ZK.startNight('s');ZK.beginGame();pauseGame()"), ((V)R.Ctor(R.Fn("", 0, (V th22502) => {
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
