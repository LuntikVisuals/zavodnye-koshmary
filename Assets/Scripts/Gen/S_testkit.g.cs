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
R.Call(((V)R.Ctor(R.Fn("", 0, (V th20884) => {
V Z_20859 = default;
#line 3 "testkit"
Z_20859 = ((V)R.Fn("Z", 0, (V _ath20885) => {
return R.Get(GL.c_window.Get(), KG.k_ZK);
}));
#line 4 "testkit"
R.Set(GL.c_window.Get(), KG.k___T, ((V)JsObject.New().P(KG.k_errs, ((V)R.Arr())).P(KG.k_lists, R.Ctor(R.Fn("lists", 0, (V th20886) => {
V K_20860 = default;
V H_20861 = default;
#line 6 "testkit"
K_20860 = R.CallM(R.Get(R.Call(Z_20859, V.Undef), KG.k_KILLERS), KG.k_map, ((V)R.Fn("", 1, (V _ath20887, V k_20862) => {
return R.Get(k_20862, KG.k_id);
})));
H_20861 = R.CallM(R.Get(R.Call(Z_20859, V.Undef), KG.k_HUNTERS), KG.k_map, ((V)R.Fn("", 1, (V _ath20888, V h_20863) => {
return R.Get(h_20863, KG.k_id);
})));
#line 6 "testkit"
return ((V)JsObject.New().P(KG.k_K, K_20860).P(KG.k_H, H_20861));
return V.Undef;
}))).P(KG.k_start, R.Ctor(R.Fn("start", 1, (V th20889, V o_20864) => {
V _t20890 = default, _t20891 = default, _t20892 = default;
V ZK_20865 = default;
V S_20866 = default;
V G_20867 = default;
V centre_20868 = default;
#line 8 "testkit"
ZK_20865 = R.Call(Z_20859, V.Undef);
S_20866 = R.Get(ZK_20865, KG.k_S);
#line 8 "testkit"
R.Set(th20889, KG.k_errs, ((V)R.Arr()));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noIntro, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noVoice, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noStreak, ((V)1));
#line 9 "testkit"
R.Set(GL.c_window.Get(), KG.k___noLoad, ((V)1));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, R.Get(o_20864, KG.k_map));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, R.Get(o_20864, KG.k_killer));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forcePartner, R.Get(o_20864, KG.k_partner));
#line 10 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceTeam, (R.T(_t20890 = R.Get(o_20864, KG.k_team)) ? _t20890 : ((V)"1v4")));
#line 11 "testkit"
if (R.T(R.Get(o_20864, KG.k_surv)))
{
#line 11 "testkit"
R.Set(R.Get(S_20866, KG.k_sel), KG.k_h, R.Get(o_20864, KG.k_surv));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_20866, KG.k_unl), KG.k_h), KG.k_includes, R.Get(o_20864, KG.k_surv))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_20866, KG.k_unl), KG.k_h), KG.k_push, R.Get(o_20864, KG.k_surv));
}
}
#line 11 "testkit"
if (R.T(R.Get(o_20864, KG.k_pk)))
{
#line 11 "testkit"
R.Set(R.Get(S_20866, KG.k_sel), KG.k_k, R.Get(o_20864, KG.k_pk));
#line 11 "testkit"
if (!R.T(R.CallM(R.Get(R.Get(S_20866, KG.k_unl), KG.k_k), KG.k_includes, R.Get(o_20864, KG.k_pk))))
{
#line 11 "testkit"
R.CallM(R.Get(R.Get(S_20866, KG.k_unl), KG.k_k), KG.k_push, R.Get(o_20864, KG.k_pk));
}
}
#line 12 "testkit"
R.Set(R.Get(S_20866, KG.k_set), KG.k_diff, ((R.Get(o_20864, KG.k_diff)).IsUndef ? ((V)1) : R.Get(o_20864, KG.k_diff)));
#line 12 "testkit"
R.Set(R.Get(S_20866, KG.k_rank), KG.k_mode, (R.T(R.Get(o_20864, KG.k_ranked)) ? ((V)"ranked") : ((V)"casual")));
#line 12 "testkit"
R.Set(R.Get(S_20866, KG.k_set), KG.k_team, (R.T(_t20891 = R.Get(o_20864, KG.k_team)) ? _t20891 : ((V)"1v4")));
#line 13 "testkit"
if (R.SNe(R.Get(ZK_20865, KG.k_mode), ((V)"menu")))
{
#line 13 "testkit"
R.CallM(ZK_20865, KG.k_setMode, ((V)"menu"));
}
#line 14 "testkit"
R.CallM(ZK_20865, KG.k_startNight, R.Get(o_20864, KG.k_role), (R.T(_t20892 = R.Get(o_20864, KG.k_opt)) ? _t20892 : ((V)JsObject.New())));
#line 15 "testkit"
G_20867 = R.Get(ZK_20865, KG.k_G);
#line 15 "testkit"
R.Set(R.Get(G_20867, KG.k_you), KG.k_bot, V.True);
#line 15 "testkit"
R.CallM(ZK_20865, KG.k_setMode, ((V)"game"));
#line 16 "testkit"
centre_20868 = R.CallM(R.CallM(R.Get(G_20867, KG.k_gens), KG.k_filter, ((V)R.Fn("", 1, (V _ath20894, V g_20869) => {
V _t20895 = default;
return (R.T(_t20895 = R.Get(GL.c_window.Get(), KG.k_wwInCentre)) ? R.Call(GL.c_wwInCentre.Get(), V.Undef, R.Get(g_20869, KG.k_tx), R.Get(g_20869, KG.k_ty)) : _t20895);
}))), KG.k_map, ((V)R.Fn("", 1, (V _ath20893, V g_20870) => {
return ((V)R.Arr(R.Get(g_20870, KG.k_tx), R.Get(g_20870, KG.k_ty)));
})));
#line 17 "testkit"
return ((V)JsObject.New().P(KG.k_map, R.Get(G_20867, KG.k_map)).P(KG.k_role, R.Get(G_20867, KG.k_role)).P(KG.k_duo, R.Get(G_20867, KG.k_duo)).P(KG.k_ranked, R.Get(G_20867, KG.k_ranked)).P(KG.k_ev, R.Get(G_20867, KG.k_ev)).P(KG.k_diff, R.Get(G_20867, KG.k_diff)).P(KG.k_you, R.Get(R.Get(R.Get(G_20867, KG.k_you), KG.k_ch), KG.k_id)).P(KG.k_killers, R.CallM(R.Get(G_20867, KG.k_killers), KG.k_map, ((V)R.Fn("", 1, (V _ath20896, V k_20871) => {
return R.Get(R.Get(k_20871, KG.k_ch), KG.k_id);
})))).P(KG.k_surv, R.CallM(R.Get(G_20867, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath20897, V s_20872) => {
return R.Get(R.Get(s_20872, KG.k_ch), KG.k_id);
})))).P(KG.k_gens, R.CallM(R.Get(G_20867, KG.k_gens), KG.k_map, ((V)R.Fn("", 1, (V _ath20898, V g_20873) => {
return ((V)R.Arr(R.Get(g_20873, KG.k_tx), R.Get(g_20873, KG.k_ty)));
})))).P(KG.k_centre, centre_20868).P(KG.k_timer, R.Get(G_20867, KG.k_timer)));
return V.Undef;
}))).P(KG.k_step, R.Ctor(R.Fn("step", 2, (V th20899, V n_20874, V renderEvery_20875) => {
V _t20901 = default, _t20902 = default, _t20904 = default, _t20905 = default, _t20906 = default, _t20907 = default, _t20908 = default, _t20909 = default, _t20910 = default;
V ZK_20876 = default;
V G_20877 = default;
V i_20878 = default;
#line 20 "testkit"
ZK_20876 = R.Call(Z_20859, V.Undef);
#line 20 "testkit"
G_20877 = R.Get(ZK_20876, KG.k_G);
i_20878 = ((V)0);
#line 21 "testkit"
{
for (; R.Lt(i_20878, n_20874); R.PostInc(ref i_20878, 1))
{
#line 21 "testkit"
G_20877 = R.Get(ZK_20876, KG.k_G);
#line 21 "testkit"
if ((!R.T(G_20877) || R.T(R.Get(G_20877, KG.k_over))))
{
#line 21 "testkit"
break;
}
#line 22 "testkit"
try
{
#line 22 "testkit"
R.CallM(ZK_20876, KG.k_updateGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex20900)
{
V e_20879 = R.Caught(_ex20900);
#line 22 "testkit"
R.CallM(R.Get(th20899, KG.k_errs), KG.k_push, R.Add(((V)"update: "), (R.T(_t20901 = (R.T(_t20902 = e_20879) ? R.Get(e_20879, KG.k_stack) : _t20902)) ? _t20901 : e_20879)));
#line 22 "testkit"
break;
}
#line 23 "testkit"
if ((R.T(renderEvery_20875) && R.SEq(R.Mod(i_20878, renderEvery_20875), ((V)0))))
{
#line 23 "testkit"
try
{
#line 23 "testkit"
R.CallM(ZK_20876, KG.k_renderGame, R.Div(((V)1), ((V)30)));
}
catch (Exception _ex20903)
{
V e_20880 = R.Caught(_ex20903);
#line 23 "testkit"
R.CallM(R.Get(th20899, KG.k_errs), KG.k_push, R.Add(((V)"render: "), (R.T(_t20904 = (R.T(_t20905 = e_20880) ? R.Get(e_20880, KG.k_stack) : _t20905)) ? _t20904 : e_20880)));
#line 23 "testkit"
break;
}
}
#line 24 "testkit"
R.Set(R.Get(G_20877, KG.k_you), KG.k_bot, V.True);
}
}
#line 26 "testkit"
G_20877 = R.Get(ZK_20876, KG.k_G);
#line 27 "testkit"
return ((V)JsObject.New().P(KG.k_i, i_20878).P(KG.k_over, V.Bool(!!(R.T(G_20877) && R.T(R.Get(G_20877, KG.k_over))))).P(KG.k_t, (R.T(_t20906 = G_20877) ? R.Pos(R.CallM(R.Get(G_20877, KG.k_t), KG.k_toFixed, ((V)1))) : _t20906)).P(KG.k_timer, (R.T(_t20907 = G_20877) ? R.Pos(R.CallM(R.Get(G_20877, KG.k_timer), KG.k_toFixed, ((V)1))) : _t20907)).P(KG.k_gd, (R.T(_t20908 = G_20877) ? R.Get(G_20877, KG.k_gensDone) : _t20908)).P(KG.k_gn, (R.T(_t20909 = G_20877) ? R.Get(G_20877, KG.k_gensNeed) : _t20909)).P(KG.k_surv, (R.T(_t20910 = G_20877) ? R.CallM(R.Get(G_20877, KG.k_surv), KG.k_map, ((V)R.Fn("", 1, (V _ath20911, V s_20881) => {
return R.Get(s_20881, KG.k_state);
}))) : _t20910)).P(KG.k_mode, R.Get(ZK_20876, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th20899, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
}))).P(KG.k_finish, R.Ctor(R.Fn("finish", 0, (V th20912) => {
V ZK_20882 = default;
#line 30 "testkit"
ZK_20882 = R.Call(Z_20859, V.Undef);
#line 30 "testkit"
try
{
#line 30 "testkit"
if ((R.T(R.Get(ZK_20882, KG.k_G)) && !R.T(R.Get(R.Get(ZK_20882, KG.k_G), KG.k_over))))
{
#line 30 "testkit"
if (R.T(R.Get(ZK_20882, KG.k_forceEnd))) {
R.CallM(ZK_20882, KG.k_forceEnd);
}
}
}
catch (Exception _ex20913)
{
V e_20883 = R.Caught(_ex20913);
#line 30 "testkit"
R.CallM(R.Get(th20912, KG.k_errs), KG.k_push, R.Add(((V)"forceEnd: "), e_20883));
}
#line 30 "testkit"
return ((V)JsObject.New().P(KG.k_mode, R.Get(ZK_20882, KG.k_mode)).P(KG.k_errs, R.CallM(R.Get(th20912, KG.k_errs), KG.k_slice, ((V)0), ((V)3))));
return V.Undef;
})))));
return V.Undef;
}))), V.Undef);
#line 34 "testkit"
R.Set(GL.c_window.Get(), KG.k___SCR, R.New(GL.c_Map.Get(), ((V)R.Arr(((V)R.Arr(((V)"openLobby()"), ((V)R.Ctor(R.Fn("", 0, (V th20914) => {
#line 35 "testkit"
R.Call(GL.c_openLobby.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('h')"), ((V)R.Ctor(R.Fn("", 0, (V th20915) => {
#line 36 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"h"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openColl('k')"), ((V)R.Ctor(R.Fn("", 0, (V th20916) => {
#line 37 "testkit"
R.Call(GL.c_openColl.Get(), V.Undef, ((V)"k"));
return V.Undef;
}))))), ((V)R.Arr(((V)"openStats()"), ((V)R.Ctor(R.Fn("", 0, (V th20917) => {
#line 38 "testkit"
R.Call(GL.c_openStats.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openSettings()"), ((V)R.Ctor(R.Fn("", 0, (V th20918) => {
#line 39 "testkit"
R.Call(GL.c_openSettings.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openProfile()"), ((V)R.Ctor(R.Fn("", 0, (V th20919) => {
#line 40 "testkit"
R.Call(GL.c_openProfile.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openShop()"), ((V)R.Ctor(R.Fn("", 0, (V th20920) => {
#line 41 "testkit"
R.Call(GL.c_openShop.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openPass()"), ((V)R.Ctor(R.Fn("", 0, (V th20921) => {
#line 42 "testkit"
R.Call(GL.c_openPass.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openAch()"), ((V)R.Ctor(R.Fn("", 0, (V th20922) => {
#line 43 "testkit"
R.Call(GL.c_openAch.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openHallo()"), ((V)R.Ctor(R.Fn("", 0, (V th20923) => {
#line 44 "testkit"
R.Call(GL.c_openHallo.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openStory()"), ((V)R.Ctor(R.Fn("", 0, (V th20924) => {
#line 45 "testkit"
R.Call(GL.c_openStory.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openTerr()"), ((V)R.Ctor(R.Fn("", 0, (V th20925) => {
#line 46 "testkit"
R.Call(GL.c_openTerr.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"show('about')"), ((V)R.Ctor(R.Fn("", 0, (V th20926) => {
#line 47 "testkit"
R.Call(GL.c_show.Get(), V.Undef, ((V)"about"));
return V.Undef;
}))))), ((V)R.Arr(((V)"lanOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th20927) => {
#line 48 "testkit"
R.Call(GL.c_lanOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"frOpen()"), ((V)R.Ctor(R.Fn("", 0, (V th20928) => {
#line 49 "testkit"
R.Call(GL.c_frOpen.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"openChlog()"), ((V)R.Ctor(R.Fn("", 0, (V th20929) => {
#line 50 "testkit"
R.Call(GL.c_openChlog.Get(), V.Undef);
return V.Undef;
}))))), ((V)R.Arr(((V)"confirmBox('Тест?',()=>{})"), ((V)R.Ctor(R.Fn("", 0, (V th20930) => {
#line 51 "testkit"
R.Call(GL.c_confirmBox.Get(), V.Undef, ((V)"Тест?"), ((V)R.Fn("", 0, (V _ath20931) => {
return V.Undef;
})));
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='chorist';window.__forceMap='pizza';ZK.startNight('s');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th20932) => {
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"chorist"));
#line 52 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"pizza"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"s"));
#line 52 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceKiller='freddy';window.__forceMap='park';ZK.startNight('k');ZK.beginGame()"), ((V)R.Ctor(R.Fn("", 0, (V th20933) => {
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceKiller, ((V)"freddy"));
#line 53 "testkit"
R.Set(GL.c_window.Get(), KG.k___forceMap, ((V)"park"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_startNight, ((V)"k"));
#line 53 "testkit"
R.CallM(GL.c_ZK.Get(), KG.k_beginGame);
return V.Undef;
}))))), ((V)R.Arr(((V)"window.__forceMap='anime';ZK.startNight('s');ZK.beginGame();pauseGame()"), ((V)R.Ctor(R.Fn("", 0, (V th20934) => {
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
