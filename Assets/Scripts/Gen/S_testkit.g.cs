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
R.Call(((V)R.Ctor(R.Fn("", 0, (V th21416) => {
V Z_21391 = default;
#line 3 "testkit"
Z_21391 = ((V)R.Fn("Z", 0, (V _ath21417) => {
return R.Get(GL.c_window.Get(), KG.k_ZK);
}));
#line 4 "testkit"
R.Set(GL.c_window.Get(), KG.k___T, ((V)JsObject.New().P(KG.k_errs, ((V)R.Arr())).P(KG.k_lists, R.Ctor(R.Fn("lists", 0, (V th21418) => {
V K_21392 = default;
V H_21393 = default;
#line 6 "testkit"
K_21392 = R.CallM(R.Get(R.Call(Z_21391, V.Undef), KG.k_KILLERS), KG.k_map, ((V)R.Fn("", 1, (V _ath21419, V k_21394) => {
return R.Get(k_21394, KG.k_id);
})));
H_21393 = R.CallM(R.Get(R.Call(Z_21391, V.Undef), KG.k_HUNTERS), KG.k_map, ((V)R.Fn("", 1, (V _ath21420, V h_21395) => {
return R.Get(h_21395, KG.k_id);
})));
#line 6 "testkit"
return ((V)JsObject.New().P(KG.k_K, K_21392).P(KG.k_H, H_21393));
return V.Undef;
}))).P(KG.k_start, R.Ctor(R.Fn("start", 1, (V th21421, V o_21396) => {
V _t21422 = default, _t21423 = default, _t21424 = default;
V ZK_21397 = default;
V S_21398 = default;
V G_21399 = default;
V centre_21400 = default;
#line 8 "testkit"
ZK_21397 = R.Call(Z_21391, V.Undef);
S_21398 = R.Get(ZK_21397, KG.k_S);
#line 8 "testkit"
R.Set(th21421, KG.k_errs, ((V)R.Arr()));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noIntro, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noVoice, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noStreak, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noLoad, ((V)1));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, R.Get(o_21396, KG.k_map));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, R.Get(o_21396, KG.k_killer));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forcePartner, R.Get(o_21396, KG.k_partner));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceTeam, (R.T(_t21422 = R.Get(o_21396, KG.k_team)) ? _t21422 : ((V)"1v4")));
#line 11 "testkit"
if (R.T(R.Get(o_21396, KG.k_surv)))
{
#line 11 "testkit"
R.Set(R.Get(S_21398, KG.k_sel), KG.k_h, R.Get(o_21396, KG.k_surv));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_21398, KG.k_unl), KG.k_h), KG.k_includes, R.Get(o_21396, KG.k_surv))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_21398, KG.k_unl), KG.k_h), KG.k_push, R.Get(o_21396, KG.k_surv));
}
}
#line 11 "testkit"
if (R.T(R.Get(o_21396, KG.k_pk)))
{
#line 11 "testkit"
R.Set(R.Get(S_21398, KG.k_sel), KG.k_k, R.Get(o_21396, KG.k_pk));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_21398, KG.k_unl), KG.k_k), KG.k_includes, R.Get(o_21396, KG.k_pk))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_21398, KG.k_unl), KG.k_k), KG.k_push, R.Get(o_21396, KG.k_pk));
}
}
#line 12 "testkit"
R.Set(R.Get(S_21398, KG.k_set), KG.k_diff, ((R.Get(o_21396, KG.k_diff)).IsUndef ? ((V)1) : R.Get(o_21396, KG.k_diff)));
#line 12 "testkit"
R.Set(R.Get(S_21398, KG.k_rank), KG.k_mode, (R.T(R.Get(o_21396, KG.k_ranked)) ? ((V)"ranked") : ((V)"casual")));
#line 12 "testkit"
R.Set(R.Get(S_21398, KG.k_set), KG.k_team, (R.T(_t21423 = R.Get(o_21396, KG.k_team)) ? _t21423 : ((V)"1v4")));
#line 13 "testkit"
if (R.SNe(R.Get(ZK_21397, KG.k_mode), ((V)"menu")))
{
#line 13 "testkit"
R.CallM(ZK_21397, KG.k_setMode, ((V)"menu"));
}
#line 14 "testkit"
R.CallM(ZK_21397, KG.k_startNight, R.Get(o_21396, KG.k_role), (R.T(_t21424 = R.Get(o_21396, KG.k_opt)) ? _t21424 : ((V)JsObject.New())));
#line 15 "testkit"
G_21399 = R.Get(ZK_21397, KG.k_G);
#line 15 "testkit"
R.Set(R.Get(G_21399, KG.k_you), KG.k_bot, V.True);
#line 15 "testkit"
R.CallM(ZK_21397, KG.k_setMode, ((V)"game"));
#line 16 "testkit"
centre_21400 = R.CallM(R.CallM(R.Get(G_21399, KG.k_gens), KG.k_filter, ((V)R.Fn("", 1, (V _ath21426, V g_21401) => {
V _t21427 = default;
return (R.T(_t21427 = R.Get(GL.c_window.Get(), KG.k_wwInCentre)) ? R.Call(GL.c_wwInCentre.Get(), V.Undef, R.Get(g_21401, KG.k_tx), R.Get(g_21401, KG.k_ty)) : _t21427);
}))), KG.k_map, ((V)R.Fn("", 1, (V _ath21425, V g_21402) => {
return ((V)R.Arr(R.Get(g_21402, KG.k_tx), R.Get(g_21402, KG.k_ty)));
})));
#line 17 "testkit"
return ((V)JsObject.New().P(KG.k_map, R.Get(G_21399, KG.k_map)).P(KG.k_role, R.Get(G_21399, KG.k_role)).P(KG.k_duo, R.Get(G_21399, KG.k_duo)).P(KG.k_ranked, R.Get(G_21399, KG.k_ranked)).P(KG.k_ev, R.Get(G_21399, KG.k_ev)).P(KG.k_diff, R.Get(G_21399, KG.k_diff)).P(KG.k_you, R.Get(R.Get(R.Get(G_21399, KG.k_you), KG.k_ch), KG.k_id)).P(KG.k_killers, R.CallM(R.Get(G_21399, KG.k_killers), KG.k_map, ((V)R.Fn("", 1, (V _ath21428, V k_21403) => {
return R.Get(R.Get(k_21403, KG.k_ch), KG.k_id);
})))).P(KG.k_surv, R.CallM(R.Get(G_21399, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath21429, V s_21404) => {
return R.Get(R.Get(s_21404, KG.k_ch), KG.k_id);
})))).P(KG.k_gens, R.CallM(R.Get(G_21399, KG.k_gens), KG.k_map, ((V)R.Fn("", 1, (V _ath21430, V g_21405) => {
return ((V)R.Arr(R.Get(g_21405, KG.k_tx), R.Get(g_21405, KG.k_ty)));
})))).P(KG.k_centre, centre_21400).P(KG.k_timer, R.Get(G_21399, KG.k_timer)));
return V.Undef;
}))).P(KG.k_step, R.Ctor(R.Fn("step", 2, (V th21431, V n_21406, V renderEvery_21407) => {
V _t21433 = default, _t21434 = default, _t21436 = default, _t21437 = default, _t21438 = default, _t21439 = default, _t21440 = default, _t21441 = default, _t21442 = default;
V ZK_21408 = default;
V G_21409 = default;
V i_21410 = default;
#line 20 "testkit"
ZK_21408 = R.Call(Z_21391, V.Undef);
#line 20 "testkit"
G_21409 = R.Get(ZK_21408, KG.k_G);
i_21410 = ((V)0);
#line 21 "testkit"
{
for (; R.Lt(i_21410, n_21406); R.PostInc(ref i_21410, 1))
{
#line 21 "testkit"
G_21409 = R.Get(ZK_21408, KG.k_G);
#line 21 "testkit"
if ((!R.T(G_21409) || R.T(R.Get(G_21409, KG.k_over))))
{
#line 21 "testkit"
break;
}
#line 22 "testkit"
try
{
#line 22 "testkit"
R.CallM(ZK_21408, KG.k_updateGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex21432)
{
V e_21411 = R.Caught(_ex21432);
#line 22 "testkit"
R.CallM(R.Get(th21431, KG.k_errs), KG.k_push, R.Add(((V)"update: "), (R.T(_t21433 = (R.T(_t21434 = e_21411) ? R.Get(e_21411, KG.k_stack) : _t21434)) ? _t21433 : e_21411)));
#line 22 "testkit"
break;
}
#line 23 "testkit"
if ((R.T(renderEvery_21407) && R.SEq(R.Mod(i_21410, renderEvery_21407), ((V)0))))
{
#line 23 "testkit"
try
{
#line 23 "testkit"
R.CallM(ZK_21408, KG.k_renderGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex21435)
{
V e_21412 = R.Caught(_ex21435);
#line 23 "testkit"
R.CallM(R.Get(th21431, KG.k_errs), KG.k_push, R.Add(((V)"render: "), (R.T(_t21436 = (R.T(_t21437 = e_21412) ? R.Get(e_21412, KG.k_stack) : _t21437)) ? _t21436 : e_21412)));
#line 23 "testkit"
break;
}
}
#line 24 "testkit"
R.Set(R.Get(G_21409, KG.k_you), KG.k_bot, V.True);
}
}
#line 26 "testkit"
G_21409 = R.Get(ZK_21408, KG.k_G);
#line 27 "testkit"
return ((V)JsObject.New().P(KG.k_i, i_21410).P(KG.k_over, V.Bool(!!(R.T(G_21409) && R.T(R.Get(G_21409, KG.k_over))))).P(KG.k_t, (R.T(_t21438 = G_21409) ? R.Pos(R.CallM(R.Get(G_21409, KG.k_t), KG.k_toFixed, ((V)1))) : _t21438)).P(KG.k_timer, (R.T(_t21439 = G_21409) ? R.Pos(R.CallM(R.Get(G_21409, KG.k_timer), KG.k_toFixed, ((V)1))) : _t21439)).P(KG.k_gd, (R.T(_t21440 = G_21409) ? R.Get(G_21409, KG.k_gensDone) : _t21440)).P(KG.k_gn, (R.T(_t21441 = G_21409) ? R.Get(G_21409, KG.k_gensNeed) : _t21441)).P(KG.k_surv, (R.T(_t21442 = G_21409) ? R.CallM(R.Get(G_21409, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath21443, V s_21413) => {
return R.Get(s_21413, KG.k_state);
}))) : _t21442)).P(KG.k_mode, R.Get(ZK_21408, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th21431, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
}))).P(KG.k_finish, R.Ctor(R.Fn("finish", 0, (V th21444) => {
V ZK_21414 = default;
#line 30 "testkit"
ZK_21414 = R.Call(Z_21391, V.Undef);
#line 30 "testkit"
try
{
#line 30 "testkit"
if ((R.T(R.Get(ZK_21414, KG.k_G)) && !R.T(R.Get(R.Get(ZK_21414, KG.k_G), KG.k_over))))
{
#line 30 "testkit"
if (R.T(R.Get(ZK_21414, KG.k_forceEnd))) {
R.CallM(ZK_21414, KG.k_forceEnd);
}
}
}
catch (Exception _ex21445)
{
V e_21415 = R.Caught(_ex21445);
#line 30 "testkit"
R.CallM(R.Get(th21444, KG.k_errs), KG.k_push, R.Add(((V)"forceEnd: "), e_21415));
}
#line 30 "testkit"
return ((V)JsObject.New().P(KG.k_mode, R.Get(ZK_21414, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th21444, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
})))));
return V.Undef;
}))), V.Undef);
#line 34 "testkit"
R.Set(GL.c_window.Get(), KG.k___SCR, R.New(GL.c_Map.Get(), ((V)R.Arr(((V)R.Arr(((V)"openLobby()"), ((V)R.Ctor(R.Fn("", 0, (V th21446) => {
#line 35 "testkit"
R.Call(GL.c_openLobby.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('h')"), ((V)R.Ctor(R.Fn("", 0, (V th21447) => {
#line 36 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"h"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('k')"), ((V)R.Ctor(R.Fn("", 0, (V th21448) => {
#line 37 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"k"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openStats()"), ((V)R.Ctor(R.Fn("", 0, (V th21449) => {
#line 38 "testkit"
R.Call(GL.c_openStats.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openSettings()"), ((V)R.Ctor(R.Fn("", 0, (V th21450) => {
#line 39 "testkit"
R.Call(GL.c_openSettings.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openProfile()"), ((V)R.Ctor(R.Fn("", 0, (V th21451) => {
#line 40 "testkit"
R.Call(GL.c_openProfile.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openShop()"), ((V)R.Ctor(R.Fn("", 0, (V th21452) => {
#line 41 "testkit"
R.Call(GL.c_openShop.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openPass()"), ((V)R.Ctor(R.Fn("", 0, (V th21453) => {
#line 42 "testkit"
R.Call(GL.c_openPass.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openAch()"), ((V)R.Ctor(R.Fn("", 0, (V th21454) => {
#line 43 "testkit"
R.Call(GL.c_openAch.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openHallo()"), ((V)R.Ctor(R.Fn("", 0, (V th21455) => {
#line 44 "testkit"
R.Call(GL.c_openHallo.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openStory()"), ((V)R.Ctor(R.Fn("", 0, (V th21456) => {
#line 45 "testkit"
R.Call(GL.c_openStory.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openTerr()"), ((V)R.Ctor(R.Fn("", 0, (V th21457) => {
#line 46 "testkit"
R.Call(GL.c_openTerr.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"show('about')"), ((V)R.Ctor(R.Fn("", 0, (V th21458) => {
#line 47 "testkit"
R.Call(GL.c_show.Get(), V.Undef, ((V)"about"));
return V.Undef;
}))))), ((V)R.Arr(((V)"lanOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th21459) => {
#line 48 "testkit"
R.Call(GL.c_lanOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"frOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th21460) => {
#line 49 "testkit"
R.Call(GL.c_frOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openChlog()"), ((V)R.Ctor(R.Fn("", 0, (V th21461) => {
#line 50 "testkit"
R.Call(GL.c_openChlog.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"confirmBox('Тест?',()=>{})"), ((V)R.Ctor(R.Fn("", 0, (V th21462) => {
#line 51 "testkit"
R.Call(GL.c_confirmBox.Get(), V.Undef, ((V)"Тест?"), ((V)R.Fn("", 0, (V _ath21463) => {
return V.Undef;
})));
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='chorist';window.__forceMap='pizza';ZK.startNight('s');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th21464) => {
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"chorist"));
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"pizza"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"s"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='freddy';window.__forceMap='park';ZK.startNight('k');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th21465) => {
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"freddy"));
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"park"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"k"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceMap='anime';ZK.startNight('s');ZK.beginGame();pauseGame()"), ((V)R.Ctor(R.Fn("", 0, (V th21466) => {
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
