// generated from platform by tools/jsc/jsc.js — do not edit
using System;
using WWJS;
namespace WWGen {
public static partial class S_platform {
public static void Run0() {

#line default
}
public static void Run1() {
#line 1 "platform"
R.Call(((V)R.Ctor(R.Fn("", 0, (V th3558) => {
V _t4456 = default, _t4457 = default, _t4565 = default, _t4571 = default, _t4577 = default, _t5414 = default, _t5437 = default;
V __H_1 = default;
V window_2 = default;
V __vw_3 = default;
V __vh_4 = default;
V __dpr_5 = default;
V __safe_6 = default;
V __t0_7 = default;
V __timerSeq_8 = default;
V __timers_9 = default;
V __theap_10 = default;
V __hpush_11 = default;
V __tless_12 = default;
V __hpop_13 = default;
V __addTimer_14 = default;
V __runTimers_15 = default;
V __rafSeq_16 = default;
V __rafs_17 = default;
V __runRaf_18 = default;
V __B64_19 = default;
V __B64R_20 = default;
V __b64bytes_21 = default;
V TextEncoder_22 = default;
V TextDecoder_23 = default;
V Blob_24 = default;
V __blobUrls_25 = default;
V __blobSeq_26 = default;
V URLImpl_27 = default;
V URLSearchParams_28 = default;
V Storage_29 = default;
V __storageProxy_30 = default;
V __isTest_31 = default;
V __locHref_32 = default;
V __orient_33 = default;
V __NAMED_34 = default;
V __colCache_35 = default;
V __hue2rgb_36 = default;
V __num_37 = default;
V __parseColor_38 = default;
V __parseColor0_39 = default;
V __colorToString_40 = default;
V __CMD_41 = default;
V __cb_42 = default;
V __cn_43 = default;
V __cs_44 = default;
V __csMap_45 = default;
V __curSel_46 = default;
V __grow_47 = default;
V __str_48 = default;
V __op1_49 = default;
V __flushCanvas_50 = default;
V __canvasIdSeq_51 = default;
V __canvasFree_52 = default;
V __CAPS_53 = default;
V __JOINS_54 = default;
V __COMPS_55 = default;
V __ALIGNS_56 = default;
V __BASES_57 = default;
V __gradSeq_58 = default;
V CanvasGradient_59 = default;
V __patSeq_60 = default;
V CanvasPattern_61 = default;
V TextMetrics_62 = default;
V __measureCache_63 = default;
V __measure_64 = default;
V ImageData_65 = default;
V Path2D_66 = default;
V __finite_67 = default;
V __rrRadii_68 = default;
V CanvasRenderingContext2D_69 = default;
V DOMMatrix_70 = default;
V __fontValid_71 = default;
V __fontNorm_72 = default;
V __canvasInit_73 = default;
V __domDirty_74 = default;
V __domVersion_75 = default;
V __touchDom_76 = default;
V DOMException_77 = default;
V Event_78 = default;
V UIEvent_79 = default;
V MouseEvent_80 = default;
V PointerEvent_81 = default;
V WheelEvent_82 = default;
V KeyboardEvent_83 = default;
V Touch_84 = default;
V TouchList_85 = default;
V TouchEvent_86 = default;
V FocusEvent_87 = default;
V InputEvent_88 = default;
V CustomEvent_89 = default;
V ErrorEvent_90 = default;
V MessageEvent_91 = default;
V CloseEvent_92 = default;
V EventTarget_93 = default;
V __call_94 = default;
V __reportError_95 = default;
V __VOID_96 = default;
V Node_97 = default;
V __walk_98 = default;
V CharacterData_99 = default;
V Text_100 = default;
V Comment_101 = default;
V DocumentFragment_102 = default;
V DOMTokenList_103 = default;
V __camelToKebab_104 = default;
V __kebabToCamel_105 = default;
V CSSStyleDeclaration_106 = default;
V __styleProxyHandler_107 = default;
V __elSeq_108 = default;
V Element_109 = default;
V DOMRect_110 = default;
V HTMLElement_111 = default;
V HTMLCanvasElement_112 = default;
V HTMLInputElement_113 = default;
V HTMLButtonElement_114 = default;
V HTMLOptionElement_115 = default;
V HTMLSelectElement_116 = default;
V HTMLTextAreaElement_117 = default;
V HTMLStyleElement_118 = default;
V HTMLScriptElement_119 = default;
V HTMLImageElement_120 = default;
V SVGElement_121 = default;
V __TAGCLS_122 = default;
V __mkEl_123 = default;
V __ENT_124 = default;
V __decodeEnt_125 = default;
V __parseHTML_126 = default;
V __addText_127 = default;
V __escText_128 = default;
V __escAttr_129 = default;
V __serialize_130 = default;
V __selCache_131 = default;
V __selCompile_132 = default;
V __selParse_133 = default;
V __matchCompound_134 = default;
V __nth_135 = default;
V __selMatchSeq_136 = default;
V __selMatchGroups_137 = default;
V __selMatch_138 = default;
V Document_139 = default;
V __setFocus_140 = default;
V __pointerCapture_141 = default;
V __activeSet_142 = default;
V __hoverSet_143 = default;
V __cssDirty_144 = default;
V __UA_CSS_145 = default;
V __INHERITED_146 = default;
V __INITIAL_147 = default;
V __splitTop_148 = default;
V __stripComments_149 = default;
V __parseDecls_150 = default;
V __BOX4_151 = default;
V __SIDES_152 = default;
V __BSTYLES_153 = default;
V __parseBorder_154 = default;
V __expandShorthand_155 = default;
V __SHORTHANDS_156 = default;
V __expandFont_157 = default;
V __shorthandGet_158 = default;
V __parseSheet_159 = default;
V __specificity_160 = default;
V __sheets_161 = default;
V __uaSheet_162 = default;
V __ruleIdx_163 = default;
V __ruleOrder_164 = default;
V __keyframes_165 = default;
V __collectSheets_166 = default;
V __mediaCache_167 = default;
V __mediaOk_168 = default;
V __evalMedia_169 = default;
V __lenSimple_170 = default;
V __matchRules_171 = default;
V __selMatchSeqPE_172 = default;
V __cascade_173 = default;
V __computeAll_174 = default;
V __computeEl_175 = default;
V __clearBoxes_176 = default;
V __inlineMap_177 = default;
V __resolve_178 = default;
V __subVar_179 = default;
V __fontSizePx_180 = default;
V __exprCache_181 = default;
V __lenEval_182 = default;
V __parseExpr_183 = default;
V __evalExpr_184 = default;
V __safeArea_185 = default;
V __rootFs_186 = default;
V getComputedStyle_187 = default;
V __layoutVer_188 = default;
V __layoutCount_189 = default;
V __absQ_190 = default;
V __measuring_191 = default;
V __icache_192 = default;
V __layoutNow_193 = default;
V __layoutForce_194 = default;
V __px_195 = default;
V __fontOf_196 = default;
V __fmCache_197 = default;
V __fontMetrics_198 = default;
V __lineHeight_199 = default;
V __textW_200 = default;
V __ls_201 = default;
V __isBlockLevel_202 = default;
V __isAbs_203 = default;
V __REPLACED_204 = default;
V __isReplaced_205 = default;
V __inner_206 = default;
V __blockify_207 = default;
V __edges_208 = default;
V __mnum_209 = default;
V __specW_210 = default;
V __specH_211 = default;
V __clampW_212 = default;
V __clampH_213 = default;
V __aspect_214 = default;
V __layoutRoot_215 = default;
V __flushAbs_216 = default;
V __layoutAbs_217 = default;
V __shiftBox_218 = default;
V __layoutBlockLevel_219 = default;
V __applyRel_220 = default;
V __replacedSize_221 = default;
V __sizeWithSpec_222 = default;
V __intrinsic_223 = default;
V __intrinsic0_224 = default;
V __outerIntrinsic_225 = default;
V __inlineIntrinsic_226 = default;
V __layoutFlow_227 = default;
V __queueAbs_228 = default;
V __findHolder_229 = default;
V __inlinePieces_230 = default;
V __peContent_231 = default;
V __layoutInline_232 = default;
V __inlBoxUnion_233 = default;
V __canBreakBefore_234 = default;
V __wrapAllowed_235 = default;
V __vshift_236 = default;
V __vshiftLen_237 = default;
V __atomBaseline_238 = default;
V __lastBaseline_239 = default;
V __flexItems_240 = default;
V __layoutFlex_241 = default;
V __alignSelf_242 = default;
V __flexCrossSizeGuess_243 = default;
V __measureHeight_244 = default;
V __resolveFlex_245 = default;
V __anonItem_246 = default;
V __layoutItem_247 = default;
V __placeItem_248 = default;
V __placeItemAbs_249 = default;
V __gridTracks_250 = default;
V __gridColCount_251 = default;
V __gridFixedMin_252 = default;
V __layoutGrid_253 = default;
V __paintDirty_254 = default;
V __uiCanvas_255 = default;
V __uiCtx_256 = default;
V __hitList_257 = default;
V __gameCanvasEl_258 = default;
V __anyAnim_259 = default;
V __nowMs_260 = default;
V __dprUI_261 = default;
V __touchPaint_262 = default;
V __animState_263 = default;
V __animTime_264 = default;
V __parseTime_265 = default;
V __parseAnim_266 = default;
V __bez_267 = default;
V __EASE_268 = default;
V __easeFn_269 = default;
V __animValues_270 = default;
V __interp_271 = default;
V __parseFns_272 = default;
V __trState_273 = default;
V __transitionVal_274 = default;
V __rr_275 = default;
V __rrPath_276 = default;
V __rrAppend_277 = default;
V __shrinkR_278 = default;
V __expandR_279 = default;
V __shadows_280 = default;
V __gradStops_281 = default;
V __paintGradient_282 = default;
V __renderUI_283 = default;
V __gameRect_284 = default;
V __isStacking_285 = default;
V __zOf_286 = default;
V __hidden_287 = default;
V __paintContext_288 = default;
V __applyChain_289 = default;
V __ownClip_290 = default;
V __gather_291 = default;
V __ownClipFor_292 = default;
V __paintFlow_293 = default;
V __paintLines_294 = default;
V __paintInlineBox_295 = default;
V __paintText_296 = default;
V __paintBorders_297 = default;
V __paintBox_298 = default;
V __firstLine_299 = default;
V __paintMarker_300 = default;
V __paintReplaced_301 = default;
V __applyTransform_302 = default;
V __paintSvg_303 = default;
V __svgChildren_304 = default;
V __svgTransform_305 = default;
V __accent_306 = default;
V __paintInput_307 = default;
V __paintSelect_308 = default;
V __hitPush_309 = default;
V __hitTest_310 = default;
V __invM_311 = default;
V __mMul_312 = default;
V __tfMatrix_313 = default;
V __visualRect_314 = default;
V __ptr_315 = default;
V __touchList_316 = default;
V __scrollFling_317 = default;
V __selPopup_318 = default;
V __lastClickT_319 = default;
V __SLOP_320 = default;
V __mods_321 = default;
V __mkTouch_322 = default;
V __touchEv_323 = default;
V __ptrEv_324 = default;
V __mouseEv_325 = default;
V __ptrTarget_326 = default;
V __setActive_327 = default;
V __clearActive_328 = default;
V __restyleState_329 = default;
V __commonAncestor_330 = default;
V __focusable_331 = default;
V __scrollableAt_332 = default;
V __scrollBy_333 = default;
V __rangeSet_334 = default;
V __pDown_335 = default;
V __pMove_336 = default;
V __pUp_337 = default;
V __pCancel_338 = default;
V __hover_339 = default;
V __wheel_340 = default;
V __stepFling_341 = default;
V __keyTarget_342 = default;
V __key_343 = default;
V __setText_344 = default;
V __openSelect_345 = default;
V __selPopupGeom_346 = default;
V __selPopupTap_347 = default;
V __paintSelPopup_348 = default;
V __input_349 = default;
V __resize_350 = default;
V __setVisible_351 = default;
V __back_352 = default;
V __aq_353 = default;
V __audioSeq_354 = default;
V __aflush_355 = default;
V __acmd_356 = default;
V AudioParam_357 = default;
V __audioFin_358 = default;
V AudioNode_359 = default;
V GainNode_360 = default;
V OscillatorNode_361 = default;
V BiquadFilterNode_362 = default;
V DynamicsCompressorNode_363 = default;
V StereoPannerNode_364 = default;
V DelayNode_365 = default;
V WaveShaperNode_366 = default;
V ConvolverNode_367 = default;
V AnalyserNode_368 = default;
V AudioBuffer_369 = default;
V AudioBufferSourceNode_370 = default;
V MediaElementAudioSourceNode_371 = default;
V __audioEnd_372 = default;
V BaseAudioContext_373 = default;
V __actx_374 = default;
V AudioContext_375 = default;
V __media_376 = default;
V __mediaSeq_377 = default;
V HTMLMediaElement_378 = default;
V HTMLAudioElement_379 = default;
V __mediaLive_380 = default;
V __audioPoll_381 = default;
V __ws_382 = default;
V WebSocket_383 = default;
V __wsPoll_384 = default;
V document_385 = default;
V __booted_386 = default;
V __frameNo_387 = default;
V __boot_388 = default;
V __bootDone_389 = default;
V __frameInfo_390 = default;
V __prof_391 = default;
V __frame_392 = default;
V __evalJSON_393 = default;
#line 22 "platform"
__hpush_11 = R.Ctor(R.Fn("__hpush", 1, (V th3559, V t_405) => {
V _t3560 = default, _t3562 = default, _t3563 = default;
V i_406 = default;
#line 22 "platform"
R.CallM(__theap_10, KG.k_push, t_405);
#line 22 "platform"
i_406 = R.Sub(R.Get(__theap_10, KG.k_length), ((V)1));
#line 22 "platform"
while (R.Gt(i_406, ((V)0)))
{
V p_407 = default;
#line 22 "platform"
p_407 = R.Shr(R.Sub(i_406, ((V)1)), ((V)1));
#line 22 "platform"
if (R.T(R.Call(__tless_12, V.Undef, R.GetI(__theap_10, i_406), R.GetI(__theap_10, p_407))))
{
#line 22 "platform"
_t3560 = ((V)R.Arr(R.GetI(__theap_10, p_407), R.GetI(__theap_10, i_406)));
var _a3561 = R.ToArr(_t3560);
_t3562 = _a3561.At(0);
R.SetI(__theap_10, i_406, _t3562);
_t3563 = _a3561.At(1);
R.SetI(__theap_10, p_407, _t3563);
#line 22 "platform"
i_406 = p_407;
}
else
{
#line 22 "platform"
break;
}
}
return V.Undef;
}));
#line 23 "platform"
__tless_12 = R.Ctor(R.Fn("__tless", 2, (V th3564, V a_408, V b_409) => {
V _t3565 = default, _t3566 = default;
#line 23 "platform"
return (R.T(_t3565 = V.Bool(R.Lt(R.Get(a_408, KG.k_due), R.Get(b_409, KG.k_due)))) ? _t3565 : (R.T(_t3566 = V.Bool(R.SEq(R.Get(a_408, KG.k_due), R.Get(b_409, KG.k_due)))) ? V.Bool(R.Lt(R.Get(a_408, KG.k_seq), R.Get(b_409, KG.k_seq))) : _t3566));
return V.Undef;
}));
#line 24 "platform"
__hpop_13 = R.Ctor(R.Fn("__hpop", 0, (V th3567) => {
V _t3568 = default, _t3570 = default, _t3571 = default;
V h_410 = default;
V top_411 = default;
V last_412 = default;
#line 24 "platform"
h_410 = __theap_10;
#line 24 "platform"
top_411 = R.GetI(h_410, ((V)0));
#line 24 "platform"
last_412 = R.CallM(h_410, KG.k_pop);
#line 24 "platform"
if (R.T(R.Get(h_410, KG.k_length)))
{
V i_413 = default;
#line 24 "platform"
R.SetI(h_410, ((V)0), last_412);
#line 24 "platform"
i_413 = ((V)0);
#line 24 "platform"
{
for (; true; )
{
V l_414 = default;
V r_415 = default;
V m_416 = default;
#line 24 "platform"
l_414 = R.Add(R.Mul(i_413, ((V)2)), ((V)1));
r_415 = R.Add(l_414, ((V)1));
#line 24 "platform"
m_416 = i_413;
#line 24 "platform"
if ((R.Lt(l_414, R.Get(h_410, KG.k_length)) && R.T(R.Call(__tless_12, V.Undef, R.GetI(h_410, l_414), R.GetI(h_410, m_416)))))
{
#line 24 "platform"
m_416 = l_414;
}
#line 24 "platform"
if ((R.Lt(r_415, R.Get(h_410, KG.k_length)) && R.T(R.Call(__tless_12, V.Undef, R.GetI(h_410, r_415), R.GetI(h_410, m_416)))))
{
#line 24 "platform"
m_416 = r_415;
}
#line 24 "platform"
if (R.SEq(m_416, i_413))
{
#line 24 "platform"
break;
}
#line 24 "platform"
_t3568 = ((V)R.Arr(R.GetI(h_410, m_416), R.GetI(h_410, i_413)));
var _a3569 = R.ToArr(_t3568);
_t3570 = _a3569.At(0);
R.SetI(h_410, i_413, _t3570);
_t3571 = _a3569.At(1);
R.SetI(h_410, m_416, _t3571);
#line 24 "platform"
i_413 = m_416;
}
}
}
#line 24 "platform"
return top_411;
return V.Undef;
}));
#line 25 "platform"
__addTimer_14 = R.Ctor(R.Fn("__addTimer", 4, (V th3572, V fn_417, V ms_418, V args_419, V rep_420) => {
V _t3574 = default;
V id_421 = default;
V t_422 = default;
#line 25 "platform"
if (R.SNe(((V)R.TypeOf(fn_417)), ((V)"function")))
{
V src_423 = default;
#line 25 "platform"
src_423 = R.Call(GL.c_String.Get(), V.Undef, fn_417);
#line 25 "platform"
fn_417 = ((V)R.Fn("fn", 0, (V _ath3573) => {
return R.Call(R.Seq(((V)0), GL.c_eval.Get()), V.Undef, src_423);
}));
}
#line 25 "platform"
ms_418 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), (R.T(_t3574 = R.Pos(ms_418)) ? _t3574 : ((V)0)));
#line 25 "platform"
id_421 = R.PostInc(ref __timerSeq_8, 1);
#line 25 "platform"
t_422 = ((V)JsObject.New().P(KG.k_id, id_421).P(KG.k_fn, fn_417).P(KG.k_args, args_419).P(KG.k_rep, (R.T(rep_420) ? R.CallM(GL.c_Math.Get(), KG.k_max, ms_418, ((V)1)) : ((V)0))).P(KG.k_due, R.Add(R.CallM(GL.c_performance.Get(), KG.k_now), ms_418)).P(KG.k_seq, id_421));
#line 25 "platform"
R.CallM(__timers_9, KG.k_set, id_421, t_422);
#line 25 "platform"
R.Call(__hpush_11, V.Undef, t_422);
#line 25 "platform"
return id_421;
return V.Undef;
}));
#line 31 "platform"
__runTimers_15 = R.Ctor(R.Fn("__runTimers", 0, (V th3575) => {
V now_434 = default;
V n_435 = default;
#line 31 "platform"
now_434 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 31 "platform"
n_435 = ((V)0);
#line 31 "platform"
while (((R.T(R.Get(__theap_10, KG.k_length)) && R.Le(R.Get(R.GetI(__theap_10, ((V)0)), KG.k_due), now_434)) && R.Lt(n_435, ((V)5000))))
{
V t_436 = default;
#line 31 "platform"
t_436 = R.Call(__hpop_13, V.Undef);
#line 31 "platform"
if (R.T(R.Get(t_436, KG.k_dead)))
{
#line 31 "platform"
continue;
}
#line 31 "platform"
R.PostInc(ref n_435, 1);
#line 31 "platform"
if (R.T(R.Get(t_436, KG.k_rep)))
{
#line 31 "platform"
R.Set(t_436, KG.k_due, R.CallM(GL.c_Math.Get(), KG.k_max, R.Add(R.Get(t_436, KG.k_due), R.Get(t_436, KG.k_rep)), now_434));
#line 31 "platform"
R.Set(t_436, KG.k_seq, R.PostInc(ref __timerSeq_8, 1));
#line 31 "platform"
R.Call(__hpush_11, V.Undef, t_436);
}
else
{
#line 31 "platform"
R.CallM(__timers_9, KG.k_delete, R.Get(t_436, KG.k_id));
}
#line 31 "platform"
try
{
#line 31 "platform"
R.CallM(R.Get(t_436, KG.k_fn), KG.k_apply, GL.c_globalThis.Get(), R.Get(t_436, KG.k_args));
}
catch (Exception _ex3576)
{
V e_437 = R.Caught(_ex3576);
#line 31 "platform"
R.Call(__reportError_95, V.Undef, e_437);
}
}
return V.Undef;
}));
#line 35 "platform"
__runRaf_18 = R.Ctor(R.Fn("__runRaf", 1, (V th3577, V ts_441) => {
V list_442 = default;
#line 35 "platform"
if (!R.T(R.Get(__rafs_17, KG.k_size)))
{
#line 35 "platform"
return V.Undef;
}
#line 35 "platform"
list_442 = __rafs_17;
#line 35 "platform"
__rafs_17 = R.New(GL.c_Map.Get());
#line 35 "platform"
{
foreach (V _it3578 in R.Iter(R.CallM(list_442, KG.k_values)))
{
V fn_443 = default;
fn_443 = _it3578;
{
#line 35 "platform"
try
{
#line 35 "platform"
R.Call(fn_443, V.Undef, ts_441);
}
catch (Exception _ex3579)
{
V e_444 = R.Caught(_ex3579);
#line 35 "platform"
R.Call(__reportError_95, V.Undef, e_444);
}
}
}
}
return V.Undef;
}));
#line 39 "platform"
__b64bytes_21 = R.Ctor(R.Fn("__b64bytes", 1, (V th3580, V s_451) => {
V n_452 = default;
V out_453 = default;
V o_454 = default;
V buf_455 = default;
V bits_456 = default;
#line 39 "platform"
s_451 = R.CallM(s_451, KG.k_replace, ((V)R.Re("[^A-Za-z0-9+/\\-_]", "g")), ((V)""));
#line 39 "platform"
n_452 = R.Get(s_451, KG.k_length);
#line 39 "platform"
out_453 = R.New(GL.c_Uint8Array.Get(), R.Shr(R.Mul(n_452, ((V)3)), ((V)2)));
#line 39 "platform"
o_454 = ((V)0);
buf_455 = ((V)0);
bits_456 = ((V)0);
#line 39 "platform"
{
V i_457 = default;
i_457 = ((V)0);
for (; R.Lt(i_457, n_452); R.PostInc(ref i_457, 1))
{
#line 39 "platform"
buf_455 = R.BitOr(R.Shl(buf_455, ((V)6)), R.GetI(__B64R_20, R.CallM(s_451, KG.k_charCodeAt, i_457)));
#line 39 "platform"
bits_456 = R.Add(bits_456, ((V)6));
#line 39 "platform"
if (R.Ge(bits_456, ((V)8)))
{
#line 39 "platform"
bits_456 = R.Sub(bits_456, ((V)8));
#line 39 "platform"
R.SetI(out_453, R.PostInc(ref o_454, 1), R.BitAnd(R.Shr(buf_455, bits_456), ((V)255)));
}
}
}
#line 39 "platform"
return (R.SEq(o_454, R.Get(out_453, KG.k_length)) ? out_453 : R.CallM(out_453, KG.k_subarray, ((V)0), o_454));
return V.Undef;
}));
#line 89 "platform"
__hue2rgb_36 = R.Ctor(R.Fn("__hue2rgb", 3, (V th3581, V p_563, V q_564, V t_565) => {
#line 89 "platform"
if (R.Lt(t_565, ((V)0)))
{
#line 89 "platform"
t_565 = R.Add(t_565, ((V)1));
}
#line 89 "platform"
if (R.Gt(t_565, ((V)1)))
{
#line 89 "platform"
t_565 = R.Sub(t_565, ((V)1));
}
#line 89 "platform"
if (R.Lt(t_565, R.Div(((V)1), ((V)6))))
{
#line 89 "platform"
return R.Add(p_563, R.Mul(R.Mul(R.Sub(q_564, p_563), ((V)6)), t_565));
}
#line 89 "platform"
if (R.Lt(t_565, R.Div(((V)1), ((V)2))))
{
#line 89 "platform"
return q_564;
}
#line 89 "platform"
if (R.Lt(t_565, R.Div(((V)2), ((V)3))))
{
#line 89 "platform"
return R.Add(p_563, R.Mul(R.Mul(R.Sub(q_564, p_563), R.Sub(R.Div(((V)2), ((V)3)), t_565)), ((V)6)));
}
#line 89 "platform"
return p_563;
return V.Undef;
}));
#line 90 "platform"
__num_37 = R.Ctor(R.Fn("__num", 2, (V th3582, V s_566, V pctScale_567) => {
#line 90 "platform"
s_566 = R.CallM(s_566, KG.k_trim);
#line 90 "platform"
if (R.T(R.CallM(s_566, KG.k_endsWith, ((V)"%"))))
{
#line 90 "platform"
return R.Div(R.Mul(R.Call(GL.c_parseFloat.Get(), V.Undef, s_566), pctScale_567), ((V)100));
}
#line 90 "platform"
return R.Call(GL.c_parseFloat.Get(), V.Undef, s_566);
return V.Undef;
}));
#line 92 "platform"
__parseColor_38 = R.Ctor(R.Fn("__parseColor", 1, (V th3583, V str_568) => {
V c_569 = default;
#line 93 "platform"
if (R.SNe(((V)R.TypeOf(str_568)), ((V)"string")))
{
#line 93 "platform"
if ((str_568).IsNullish)
{
#line 93 "platform"
return V.Null;
}
#line 93 "platform"
str_568 = R.Call(GL.c_String.Get(), V.Undef, str_568);
}
#line 94 "platform"
c_569 = R.CallM(__colCache_35, KG.k_get, str_568);
#line 94 "platform"
if (!(c_569).IsUndef)
{
#line 94 "platform"
return c_569;
}
#line 95 "platform"
c_569 = R.Call(__parseColor0_39, V.Undef, R.CallM(R.CallM(str_568, KG.k_trim), KG.k_toLowerCase));
#line 96 "platform"
if (R.Gt(R.Get(__colCache_35, KG.k_size), ((V)4000)))
{
#line 96 "platform"
R.CallM(__colCache_35, KG.k_clear);
}
#line 97 "platform"
R.CallM(__colCache_35, KG.k_set, str_568, c_569);
#line 97 "platform"
return c_569;
return V.Undef;
}));
#line 99 "platform"
__parseColor0_39 = R.Ctor(R.Fn("__parseColor0", 1, (V th3584, V s_570) => {
V m_571 = default;
V body_572 = default;
V parts_573 = default;
V a_574 = default;
V hh_575 = default;
V ss_576 = default;
V ll_577 = default;
V H_578 = default;
V S_579 = default;
V L_580 = default;
V r_581 = default;
V g_582 = default;
V b_583 = default;
#line 100 "platform"
if (!R.T(s_570))
{
#line 100 "platform"
return V.Null;
}
#line 101 "platform"
if (R.SEq(R.GetI(s_570, ((V)0)), ((V)"#")))
{
V h_584 = default;
#line 102 "platform"
h_584 = R.CallM(s_570, KG.k_slice, ((V)1));
#line 102 "platform"
if (!R.T(R.CallM(((V)R.Re("^[0-9a-f]+$", "")), KG.k_test, h_584)))
{
#line 102 "platform"
return V.Null;
}
#line 103 "platform"
if ((R.SEq(R.Get(h_584, KG.k_length), ((V)3)) || R.SEq(R.Get(h_584, KG.k_length), ((V)4))))
{
V r_585 = default;
V g_586 = default;
V b_587 = default;
V a_588 = default;
#line 103 "platform"
r_585 = R.Call(GL.c_parseInt.Get(), V.Undef, R.Add(R.GetI(h_584, ((V)0)), R.GetI(h_584, ((V)0))), ((V)16));
g_586 = R.Call(GL.c_parseInt.Get(), V.Undef, R.Add(R.GetI(h_584, ((V)1)), R.GetI(h_584, ((V)1))), ((V)16));
b_587 = R.Call(GL.c_parseInt.Get(), V.Undef, R.Add(R.GetI(h_584, ((V)2)), R.GetI(h_584, ((V)2))), ((V)16));
a_588 = (R.SEq(R.Get(h_584, KG.k_length), ((V)4)) ? R.Div(R.Call(GL.c_parseInt.Get(), V.Undef, R.Add(R.GetI(h_584, ((V)3)), R.GetI(h_584, ((V)3))), ((V)16)), ((V)255)) : ((V)1));
#line 103 "platform"
return ((V)R.Arr(r_585, g_586, b_587, a_588));
}
#line 104 "platform"
if ((R.SEq(R.Get(h_584, KG.k_length), ((V)6)) || R.SEq(R.Get(h_584, KG.k_length), ((V)8))))
{
V r_589 = default;
V g_590 = default;
V b_591 = default;
V a_592 = default;
#line 104 "platform"
r_589 = R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_584, KG.k_slice, ((V)0), ((V)2)), ((V)16));
g_590 = R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_584, KG.k_slice, ((V)2), ((V)4)), ((V)16));
b_591 = R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_584, KG.k_slice, ((V)4), ((V)6)), ((V)16));
a_592 = (R.SEq(R.Get(h_584, KG.k_length), ((V)8)) ? R.Div(R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_584, KG.k_slice, ((V)6), ((V)8)), ((V)16)), ((V)255)) : ((V)1));
#line 104 "platform"
return ((V)R.Arr(r_589, g_590, b_591, a_592));
}
#line 105 "platform"
return V.Null;
}
#line 107 "platform"
if (R.SEq(s_570, ((V)"transparent")))
{
#line 107 "platform"
return ((V)R.Arr(((V)0), ((V)0), ((V)0), ((V)0)));
}
#line 108 "platform"
if (R.T(R.GetI(__NAMED_34, s_570)))
{
V h_593 = default;
#line 108 "platform"
h_593 = R.GetI(__NAMED_34, s_570);
#line 108 "platform"
return ((V)R.Arr(R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_593, KG.k_slice, ((V)0), ((V)2)), ((V)16)), R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_593, KG.k_slice, ((V)2), ((V)4)), ((V)16)), R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_593, KG.k_slice, ((V)4), ((V)6)), ((V)16)), ((V)1)));
}
#line 109 "platform"
m_571 = R.CallM(((V)R.Re("^(rgba?|hsla?)\\((.*)\\)$", "")), KG.k_exec, s_570);
#line 109 "platform"
if (!R.T(m_571))
{
#line 109 "platform"
return V.Null;
}
#line 110 "platform"
body_572 = R.CallM(R.GetI(m_571, ((V)2)), KG.k_trim);
parts_573 = V.Undef;
#line 111 "platform"
if (R.Ge(R.CallM(body_572, KG.k_indexOf, ((V)",")), ((V)0)))
{
#line 111 "platform"
parts_573 = R.CallM(R.CallM(body_572, KG.k_split, ((V)",")), KG.k_map, ((V)R.Fn("", 1, (V _ath3585, V x_594) => {
return R.CallM(x_594, KG.k_trim);
})));
}
else
{
V sl_595 = default;
#line 112 "platform"
sl_595 = R.CallM(body_572, KG.k_split, ((V)"/"));
#line 112 "platform"
parts_573 = R.CallM(R.CallM(R.GetI(sl_595, ((V)0)), KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")));
#line 112 "platform"
if (!(R.GetI(sl_595, ((V)1))).IsUndef)
{
#line 112 "platform"
R.CallM(parts_573, KG.k_push, R.CallM(R.GetI(sl_595, ((V)1)), KG.k_trim));
}
}
#line 113 "platform"
if ((R.Lt(R.Get(parts_573, KG.k_length), ((V)3)) || R.Gt(R.Get(parts_573, KG.k_length), ((V)4))))
{
#line 113 "platform"
return V.Null;
}
#line 114 "platform"
a_574 = ((V)1);
#line 114 "platform"
if (R.SEq(R.Get(parts_573, KG.k_length), ((V)4)))
{
#line 114 "platform"
a_574 = R.Call(__num_37, V.Undef, R.GetI(parts_573, ((V)3)), ((V)1));
#line 114 "platform"
if (R.T(R.Call(GL.c_isNaN.Get(), V.Undef, a_574)))
{
#line 114 "platform"
return V.Null;
}
#line 114 "platform"
a_574 = (R.Lt(a_574, ((V)0)) ? ((V)0) : (R.Gt(a_574, ((V)1)) ? ((V)1) : a_574));
}
#line 115 "platform"
if (R.SEq(R.GetI(R.GetI(m_571, ((V)1)), ((V)0)), ((V)"r")))
{
V v_596 = default;
#line 116 "platform"
v_596 = R.CallM(R.CallM(parts_573, KG.k_slice, ((V)0), ((V)3)), KG.k_map, ((V)R.Fn("", 1, (V _ath3586, V p_597) => {
return R.Call(__num_37, V.Undef, p_597, ((V)255));
})));
#line 116 "platform"
if (R.T(R.CallM(v_596, KG.k_some, GL.c_isNaN.Get())))
{
#line 116 "platform"
return V.Null;
}
#line 117 "platform"
return ((V)R.Arr(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)255), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(v_596, ((V)0))))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)255), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(v_596, ((V)1))))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)255), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(v_596, ((V)2))))), a_574));
}
#line 119 "platform"
hh_575 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(parts_573, ((V)0)));
#line 119 "platform"
if (R.T(R.CallM(R.GetI(parts_573, ((V)0)), KG.k_endsWith, ((V)"turn"))))
{
#line 119 "platform"
hh_575 = R.Mul(hh_575, ((V)360));
}
else
{
#line 119 "platform"
if (R.T(R.CallM(R.GetI(parts_573, ((V)0)), KG.k_endsWith, ((V)"rad"))))
{
#line 119 "platform"
hh_575 = R.Mul(hh_575, R.Div(((V)180), R.Get(GL.c_Math.Get(), KG.k_PI)));
}
}
#line 120 "platform"
ss_576 = R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(parts_573, ((V)1))), ((V)100));
ll_577 = R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(parts_573, ((V)2))), ((V)100));
#line 120 "platform"
if (R.T(R.CallM(((V)R.Arr(hh_575, ss_576, ll_577)), KG.k_some, GL.c_isNaN.Get())))
{
#line 120 "platform"
return V.Null;
}
#line 121 "platform"
H_578 = R.Div(R.Mod(R.Add(R.Mod(hh_575, ((V)360)), ((V)360)), ((V)360)), ((V)360));
S_579 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), ss_576));
L_580 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), ll_577));
#line 122 "platform"
r_581 = V.Undef;
g_582 = V.Undef;
b_583 = V.Undef;
#line 122 "platform"
if (R.SEq(S_579, ((V)0)))
{
#line 122 "platform"
r_581 = (g_582 = (b_583 = L_580));
}
else
{
V q_598 = default;
V p_599 = default;
#line 122 "platform"
q_598 = (R.Lt(L_580, ((V)(0.5D))) ? R.Mul(L_580, R.Add(((V)1), S_579)) : R.Sub(R.Add(L_580, S_579), R.Mul(L_580, S_579)));
p_599 = R.Sub(R.Mul(((V)2), L_580), q_598);
#line 122 "platform"
r_581 = R.Call(__hue2rgb_36, V.Undef, p_599, q_598, R.Add(H_578, R.Div(((V)1), ((V)3))));
#line 122 "platform"
g_582 = R.Call(__hue2rgb_36, V.Undef, p_599, q_598, H_578);
#line 122 "platform"
b_583 = R.Call(__hue2rgb_36, V.Undef, p_599, q_598, R.Sub(H_578, R.Div(((V)1), ((V)3))));
}
#line 123 "platform"
return ((V)R.Arr(R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(r_581, ((V)255))), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(g_582, ((V)255))), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(b_583, ((V)255))), a_574));
return V.Undef;
}));
#line 125 "platform"
__colorToString_40 = R.Ctor(R.Fn("__colorToString", 1, (V th3587, V c_600) => {
#line 125 "platform"
if (!R.T(c_600))
{
#line 125 "platform"
return ((V)"#000000");
}
#line 125 "platform"
if (R.Ge(R.GetI(c_600, ((V)3)), ((V)1)))
{
#line 125 "platform"
return R.Add(((V)"#"), R.CallM(R.CallM(((V)R.Arr(R.GetI(c_600, ((V)0)), R.GetI(c_600, ((V)1)), R.GetI(c_600, ((V)2)))), KG.k_map, ((V)R.Fn("", 1, (V _ath3588, V v_601) => {
return R.CallM(R.CallM(R.CallM(GL.c_Math.Get(), KG.k_round, v_601), KG.k_toString, ((V)16)), KG.k_padStart, ((V)2), ((V)"0"));
}))), KG.k_join, ((V)"")));
}
#line 125 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(((V)"rgba("), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(c_600, ((V)0)))), ((V)", ")), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(c_600, ((V)1)))), ((V)", ")), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(c_600, ((V)2)))), ((V)", ")), R.Pos(R.CallM(R.GetI(c_600, ((V)3)), KG.k_toFixed, ((V)3)))), ((V)")"));
return V.Undef;
}));
#line 133 "platform"
__grow_47 = R.Ctor(R.Fn("__grow", 1, (V th3589, V n_602) => {
#line 133 "platform"
if (R.Gt(R.Add(__cn_43, n_602), R.Get(__cb_42, KG.k_length)))
{
V nb_603 = default;
#line 133 "platform"
nb_603 = R.New(GL.c_Float64Array.Get(), R.CallM(GL.c_Math.Get(), KG.k_max, R.Mul(R.Get(__cb_42, KG.k_length), ((V)2)), R.Add(R.Add(__cn_43, n_602), ((V)1024))));
#line 133 "platform"
R.CallM(nb_603, KG.k_set, R.CallM(__cb_42, KG.k_subarray, ((V)0), __cn_43));
#line 133 "platform"
__cb_42 = nb_603;
}
return V.Undef;
}));
#line 134 "platform"
__str_48 = R.Ctor(R.Fn("__str", 1, (V th3590, V s_604) => {
V i_605 = default;
#line 134 "platform"
s_604 = R.Call(GL.c_String.Get(), V.Undef, s_604);
#line 134 "platform"
i_605 = R.CallM(__csMap_45, KG.k_get, s_604);
#line 134 "platform"
if ((i_605).IsUndef)
{
#line 134 "platform"
i_605 = R.Get(__cs_44, KG.k_length);
#line 134 "platform"
R.CallM(__cs_44, KG.k_push, s_604);
#line 134 "platform"
R.CallM(__csMap_45, KG.k_set, s_604, i_605);
}
#line 134 "platform"
return i_605;
return V.Undef;
}));
#line 135 "platform"
__op1_49 = R.Ctor(R.Fn("__op1", 1, (V th3591, V o_606) => {
#line 135 "platform"
R.Call(__grow_47, V.Undef, ((V)1));
#line 135 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), o_606);
return V.Undef;
}));
#line 136 "platform"
__flushCanvas_50 = R.Ctor(R.Fn("__flushCanvas", 0, (V th3592) => {
V buf_607 = default;
V strs_608 = default;
#line 137 "platform"
if (R.SEq(__cn_43, ((V)0)))
{
#line 137 "platform"
return V.Undef;
}
#line 138 "platform"
buf_607 = R.CallM(R.Get(__cb_42, KG.k_buffer), KG.k_slice, ((V)0), R.Mul(__cn_43, ((V)8)));
#line 138 "platform"
strs_608 = R.CallM(__cs_44, KG.k_join, ((V)"\u0000"));
#line 139 "platform"
__cn_43 = ((V)0);
#line 139 "platform"
__cs_44 = ((V)R.Arr());
#line 139 "platform"
__csMap_45 = R.New(GL.c_Map.Get());
#line 139 "platform"
__curSel_46 = ((V)(-1));
#line 140 "platform"
R.CallM(__H_1, KG.k_exec, buf_607, strs_608);
return V.Undef;
}));
#line 160 "platform"
__measure_64 = R.Ctor(R.Fn("__measure", 2, (V th3593, V font_630, V text_631) => {
V k_632 = default;
V m_633 = default;
V r_634 = default;
#line 160 "platform"
k_632 = R.Add(R.Add(font_630, ((V)"\u0001")), text_631);
#line 160 "platform"
m_633 = R.CallM(__measureCache_63, KG.k_get, k_632);
#line 160 "platform"
if (R.T(m_633))
{
#line 160 "platform"
return m_633;
}
#line 161 "platform"
r_634 = R.CallM(R.CallM(R.CallM(__H_1, KG.k_measure, font_630, text_631), KG.k_split, ((V)",")), KG.k_map, GL.c_Number.Get());
#line 161 "platform"
m_633 = R.New(TextMetrics_62, R.GetI(r_634, ((V)0)), R.GetI(r_634, ((V)1)), R.GetI(r_634, ((V)2)), R.GetI(r_634, ((V)3)), R.GetI(r_634, ((V)4)), R.GetI(r_634, ((V)5)), R.GetI(r_634, ((V)6)));
#line 161 "platform"
if (R.Gt(R.Get(__measureCache_63, KG.k_size), ((V)20000)))
{
#line 161 "platform"
R.CallM(__measureCache_63, KG.k_clear);
}
#line 161 "platform"
R.CallM(__measureCache_63, KG.k_set, k_632, m_633);
#line 161 "platform"
return m_633;
return V.Undef;
}));
#line 176 "platform"
__finite_67 = R.Ctor(R.Fn("__finite", 0, (V th3594, V[] args3594) => {
V arguments3594 = R.Arguments(args3594);
#line 176 "platform"
{
V i_683 = default;
i_683 = ((V)0);
for (; R.Lt(i_683, R.Get(arguments3594, KG.k_length)); R.PostInc(ref i_683, 1))
{
V v_684 = default;
#line 176 "platform"
v_684 = R.GetI(arguments3594, i_683);
#line 176 "platform"
if (((!R.SEq(v_684, v_684) || R.SEq(v_684, ((V)double.PositiveInfinity))) || R.SEq(v_684, R.Neg(((V)double.PositiveInfinity)))))
{
#line 176 "platform"
return V.False;
}
}
}
#line 176 "platform"
return V.True;
return V.Undef;
}));
#line 177 "platform"
__rrRadii_68 = R.Ctor(R.Fn("__rrRadii", 1, (V th3595, V r_685) => {
V _t3600 = default, _t3602 = default, _t3603 = default, _t3604 = default, _t3605 = default;
V arr_686 = default;
V v_687 = default;
V tl_688 = default;
V tr_689 = default;
V br_690 = default;
V bl_691 = default;
#line 177 "platform"
if ((r_685).IsUndef)
{
#line 177 "platform"
r_685 = ((V)0);
}
#line 177 "platform"
arr_686 = (R.T(R.CallM(GL.c_Array.Get(), KG.k_isArray, r_685)) ? r_685 : ((V)R.Arr(r_685)));
#line 177 "platform"
v_687 = R.CallM(arr_686, KG.k_map, ((V)R.Fn("", 1, (V _ath3596, V x_692) => {
V _t3597 = default, _t3598 = default;
return ((R.SEq(((V)R.TypeOf(x_692)), ((V)"object")) && R.T(x_692)) ? ((V)R.Arr((R.T(_t3597 = R.Pos(R.Get(x_692, KG.k_x))) ? _t3597 : ((V)0)), (R.T(_t3598 = R.Pos(R.Get(x_692, KG.k_y))) ? _t3598 : ((V)0)))) : ((V)R.Arr(R.Pos(x_692), R.Pos(x_692))));
})));
#line 178 "platform"
if ((R.Lt(R.Get(v_687, KG.k_length), ((V)1)) || R.Gt(R.Get(v_687, KG.k_length), ((V)4))))
{
#line 178 "platform"
throw new JsThrow(R.New(GL.c_RangeError.Get(), ((V)"roundRect radii")));
}
#line 178 "platform"
{
foreach (V _it3599 in R.Iter(v_687))
{
V q_693 = default;
q_693 = _it3599;
{
#line 178 "platform"
if ((R.Lt(R.GetI(q_693, ((V)0)), ((V)0)) || R.Lt(R.GetI(q_693, ((V)1)), ((V)0))))
{
#line 178 "platform"
throw new JsThrow(R.New(GL.c_RangeError.Get(), ((V)"negative radius")));
}
}
}
}
#line 179 "platform"
tl_688 = V.Undef;
tr_689 = V.Undef;
br_690 = V.Undef;
bl_691 = V.Undef;
#line 179 "platform"
if (R.SEq(R.Get(v_687, KG.k_length), ((V)1)))
{
#line 179 "platform"
tl_688 = (tr_689 = (br_690 = (bl_691 = R.GetI(v_687, ((V)0)))));
}
else
{
#line 179 "platform"
if (R.SEq(R.Get(v_687, KG.k_length), ((V)2)))
{
#line 179 "platform"
tl_688 = (br_690 = R.GetI(v_687, ((V)0)));
#line 179 "platform"
tr_689 = (bl_691 = R.GetI(v_687, ((V)1)));
}
else
{
#line 179 "platform"
if (R.SEq(R.Get(v_687, KG.k_length), ((V)3)))
{
#line 179 "platform"
tl_688 = R.GetI(v_687, ((V)0));
#line 179 "platform"
tr_689 = (bl_691 = R.GetI(v_687, ((V)1)));
#line 179 "platform"
br_690 = R.GetI(v_687, ((V)2));
}
else
{
#line 179 "platform"
_t3600 = v_687;
var _a3601 = R.ToArr(_t3600);
_t3602 = _a3601.At(0);
tl_688 = _t3602;
_t3603 = _a3601.At(1);
tr_689 = _t3603;
_t3604 = _a3601.At(2);
br_690 = _t3604;
_t3605 = _a3601.At(3);
bl_691 = _t3605;
}
}
}
#line 180 "platform"
return ((V)R.Arr(tl_688, tr_689, br_690, bl_691));
return V.Undef;
}));
#line 298 "platform"
__fontValid_71 = R.Ctor(R.Fn("__fontValid", 1, (V th3606, V v_919) => {
#line 298 "platform"
return R.CallM(((V)R.Re("(\\d*\\.?\\d+)(px|pt|em|rem|%)", "")), KG.k_test, v_919);
return V.Undef;
}));
#line 299 "platform"
__fontNorm_72 = R.Ctor(R.Fn("__fontNorm", 1, (V th3607, V v_920) => {
#line 299 "platform"
return R.CallM(R.CallM(v_920, KG.k_trim), KG.k_replace, ((V)R.Re("\\s+", "g")), ((V)" "));
return V.Undef;
}));
#line 301 "platform"
__canvasInit_73 = R.Ctor(R.Fn("__canvasInit", 1, (V th3608, V el_921) => {
#line 301 "platform"
R.Set(el_921, KG.k__cid, R.PostInc(ref __canvasIdSeq_51, 1));
#line 301 "platform"
R.Set(el_921, KG.k__w, ((V)300));
#line 301 "platform"
R.Set(el_921, KG.k__h, ((V)150));
#line 301 "platform"
R.Set(el_921, KG.k__ctx, V.Null);
#line 301 "platform"
R.Set(el_921, KG.k__touched, V.False);
#line 301 "platform"
R.Set(el_921, KG.k__alpha, V.True);
#line 301 "platform"
if (R.T(__canvasFree_52))
{
#line 301 "platform"
R.CallM(__canvasFree_52, KG.k_register, el_921, R.Get(el_921, KG.k__cid));
}
#line 301 "platform"
R.CallM(el_921, KG.k__resize);
return V.Undef;
}));
#line 306 "platform"
__touchDom_76 = R.Ctor(R.Fn("__touchDom", 0, (V th3609) => {
#line 306 "platform"
__domDirty_74 = V.True;
#line 306 "platform"
R.PostInc(ref __domVersion_75, 1);
return V.Undef;
}));
#line 342 "platform"
__call_94 = R.Ctor(R.Fn("__call", 3, (V th3610, V fn_985, V self_986, V ev_987) => {
#line 342 "platform"
try
{
#line 342 "platform"
if (R.SEq(((V)R.TypeOf(fn_985)), ((V)"function")))
{
#line 342 "platform"
return R.CallM(fn_985, KG.k_call, self_986, ev_987);
}
#line 342 "platform"
if ((R.T(fn_985) && R.SEq(((V)R.TypeOf(R.Get(fn_985, KG.k_handleEvent))), ((V)"function"))))
{
#line 342 "platform"
return R.CallM(fn_985, KG.k_handleEvent, ev_987);
}
}
catch (Exception _ex3611)
{
V e_988 = R.Caught(_ex3611);
#line 342 "platform"
R.Call(__reportError_95, V.Undef, e_988);
}
return V.Undef;
}));
#line 343 "platform"
__reportError_95 = R.Ctor(R.Fn("__reportError", 1, (V th3612, V e_989) => {
V _t3613 = default, _t3614 = default, _t3616 = default, _t3617 = default;
#line 343 "platform"
try
{
V ev_990 = default;
#line 343 "platform"
ev_990 = R.New(ErrorEvent_90, ((V)"error"), ((V)JsObject.New().P(KG.k_message, R.Call(GL.c_String.Get(), V.Undef, (R.T(_t3613 = (R.T(_t3614 = e_989) ? R.Get(e_989, KG.k_message) : _t3614)) ? _t3613 : e_989))).P(KG.k_error, e_989)));
#line 343 "platform"
R.Set(ev_990, KG.k_filename, ((V)"game"));
#line 343 "platform"
if (R.T(R.Get(window_2, KG.k__fire2))) {
R.CallM(window_2, KG.k__fire2, ev_990);
}
}
catch (Exception _ex3615)
{
V __991 = R.Caught(_ex3615);
}
#line 343 "platform"
R.CallM(GL.c_console.Get(), KG.k_error, R.Add(((V)"Uncaught "), (R.T(_t3616 = (R.T(_t3617 = e_989) ? R.Get(e_989, KG.k_stack) : _t3617)) ? _t3616 : e_989)));
return V.Undef;
}));
#line 384 "platform"
__walk_98 = R.Ctor(R.Fn("__walk", 2, (V th3618, V root_1065, V fn_1066) => {
V st_1067 = default;
#line 384 "platform"
st_1067 = ((V)R.Arr());
#line 384 "platform"
{
V i_1068 = default;
i_1068 = R.Sub(R.Get(R.Get(root_1065, KG.k_childNodes), KG.k_length), ((V)1));
for (; R.Ge(i_1068, ((V)0)); R.PostInc(ref i_1068, -1))
{
#line 384 "platform"
R.CallM(st_1067, KG.k_push, R.GetI(R.Get(root_1065, KG.k_childNodes), i_1068));
}
}
#line 384 "platform"
while (R.T(R.Get(st_1067, KG.k_length)))
{
V n_1069 = default;
V c_1070 = default;
#line 384 "platform"
n_1069 = R.CallM(st_1067, KG.k_pop);
#line 384 "platform"
if (R.SNe(R.Get(n_1069, KG.k_nodeType), ((V)1)))
{
#line 384 "platform"
continue;
}
#line 384 "platform"
if (R.T(R.Call(fn_1066, V.Undef, n_1069)))
{
#line 384 "platform"
return V.True;
}
#line 384 "platform"
c_1070 = R.Get(n_1069, KG.k_childNodes);
#line 384 "platform"
{
V i_1071 = default;
i_1071 = R.Sub(R.Get(c_1070, KG.k_length), ((V)1));
for (; R.Ge(i_1071, ((V)0)); R.PostInc(ref i_1071, -1))
{
#line 384 "platform"
R.CallM(st_1067, KG.k_push, R.GetI(c_1070, i_1071));
}
}
}
#line 384 "platform"
return V.False;
return V.Undef;
}));
#line 401 "platform"
__camelToKebab_104 = R.Ctor(R.Fn("__camelToKebab", 1, (V th3619, V p_1098) => {
#line 401 "platform"
return R.CallM(p_1098, KG.k_replace, ((V)R.Re("[A-Z]", "g")), ((V)R.Fn("", 1, (V _ath3620, V m_1099) => {
return R.Add(((V)"-"), R.CallM(m_1099, KG.k_toLowerCase));
})));
return V.Undef;
}));
#line 402 "platform"
__kebabToCamel_105 = R.Ctor(R.Fn("__kebabToCamel", 1, (V th3621, V p_1100) => {
#line 402 "platform"
return R.CallM(p_1100, KG.k_replace, ((V)R.Re("-([a-z])", "g")), ((V)R.Fn("", 2, (V _ath3622, V __1101, V c_1102) => {
return R.CallM(c_1102, KG.k_toUpperCase);
})));
return V.Undef;
}));
#line 529 "platform"
__mkEl_123 = R.Ctor(R.Fn("__mkEl", 2, (V th3623, V tag_1304, V svg_1305) => {
V C_1306 = default;
#line 529 "platform"
tag_1304 = (R.T(svg_1305) ? tag_1304 : R.CallM(tag_1304, KG.k_toLowerCase));
#line 529 "platform"
if ((R.T(svg_1305) || R.SEq(tag_1304, ((V)"svg"))))
{
#line 529 "platform"
return R.New(SVGElement_121, (R.T(svg_1305) ? tag_1304 : ((V)"svg")));
}
#line 529 "platform"
C_1306 = R.GetI(__TAGCLS_122, tag_1304);
#line 529 "platform"
if (R.T(C_1306))
{
V e_1307 = default;
#line 529 "platform"
e_1307 = R.New(C_1306);
#line 529 "platform"
return e_1307;
}
#line 529 "platform"
if ((R.SEq(tag_1304, ((V)"audio")) || R.SEq(tag_1304, ((V)"video"))))
{
#line 529 "platform"
return R.New(HTMLAudioElement_379);
}
#line 529 "platform"
return R.New(HTMLElement_111, tag_1304);
return V.Undef;
}));
#line 532 "platform"
__decodeEnt_125 = R.Ctor(R.Fn("__decodeEnt", 1, (V th3624, V s_1308) => {
#line 532 "platform"
if (R.Lt(R.CallM(s_1308, KG.k_indexOf, ((V)"&")), ((V)0)))
{
#line 532 "platform"
return s_1308;
}
#line 532 "platform"
return R.CallM(s_1308, KG.k_replace, ((V)R.Re("&(#x[0-9a-f]+|#\\d+|[a-z][a-z0-9]*);?", "gi")), ((V)R.Fn("", 2, (V _ath3625, V m_1309, V e_1310) => {
V v_1311 = default;
#line 532 "platform"
if (R.SEq(R.GetI(e_1310, ((V)0)), ((V)"#")))
{
V c_1312 = default;
#line 532 "platform"
c_1312 = ((R.SEq(R.GetI(e_1310, ((V)1)), ((V)"x")) || R.SEq(R.GetI(e_1310, ((V)1)), ((V)"X"))) ? R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(e_1310, KG.k_slice, ((V)2)), ((V)16)) : R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(e_1310, KG.k_slice, ((V)1)), ((V)10)));
#line 532 "platform"
return (R.T(R.Call(GL.c_isNaN.Get(), V.Undef, c_1312)) ? m_1309 : R.CallM(GL.c_String.Get(), KG.k_fromCodePoint, c_1312));
}
#line 532 "platform"
v_1311 = (!(R.GetI(__ENT_124, e_1310)).IsUndef ? R.GetI(__ENT_124, e_1310) : R.GetI(__ENT_124, R.CallM(e_1310, KG.k_toLowerCase)));
#line 532 "platform"
return (!(v_1311).IsUndef ? v_1311 : m_1309);
return V.Undef;
})));
return V.Undef;
}));
#line 533 "platform"
__parseHTML_126 = R.Ctor(R.Fn("__parseHTML", 2, (V th3626, V h_1313, V inSvg_1314) => {
V _t3628 = default, _t3629 = default;
V root_1315 = default;
V stack_1316 = default;
V i_1317 = default;
V n_1318 = default;
V svgStack_1319 = default;
V cur_1320 = default;
#line 534 "platform"
root_1315 = R.New(DocumentFragment_102);
#line 534 "platform"
stack_1316 = ((V)R.Arr(root_1315));
#line 534 "platform"
i_1317 = ((V)0);
#line 534 "platform"
n_1318 = R.Get(h_1313, KG.k_length);
#line 534 "platform"
svgStack_1319 = ((V)R.Arr(V.Bool(!!R.T(inSvg_1314))));
#line 535 "platform"
cur_1320 = ((V)R.Fn("cur", 0, (V _ath3627) => {
return R.GetI(stack_1316, R.Sub(R.Get(stack_1316, KG.k_length), ((V)1)));
}));
#line 536 "platform"
while (R.Lt(i_1317, n_1318))
{
V lt_1321 = default;
V m_1322 = default;
V j_1323 = default;
V tagRaw_1324 = default;
V svg_1325 = default;
V el_1326 = default;
V selfClose_1327 = default;
V tl_1328 = default;
#line 537 "platform"
lt_1321 = R.CallM(h_1313, KG.k_indexOf, ((V)"<"), i_1317);
#line 538 "platform"
if (R.Lt(lt_1321, ((V)0)))
{
#line 538 "platform"
R.Call(__addText_127, V.Undef, R.Call(cur_1320, V.Undef), R.CallM(h_1313, KG.k_slice, i_1317));
#line 538 "platform"
break;
}
#line 539 "platform"
if (R.Gt(lt_1321, i_1317))
{
#line 539 "platform"
R.Call(__addText_127, V.Undef, R.Call(cur_1320, V.Undef), R.CallM(h_1313, KG.k_slice, i_1317, lt_1321));
}
#line 540 "platform"
if (R.T(R.CallM(h_1313, KG.k_startsWith, ((V)"<!--"), lt_1321)))
{
V e_1329 = default;
V c_1330 = default;
#line 540 "platform"
e_1329 = R.CallM(h_1313, KG.k_indexOf, ((V)"-->"), R.Add(lt_1321, ((V)4)));
#line 540 "platform"
c_1330 = R.New(Comment_101, R.CallM(h_1313, KG.k_slice, R.Add(lt_1321, ((V)4)), (R.Lt(e_1329, ((V)0)) ? n_1318 : e_1329)));
#line 540 "platform"
R.CallM(R.Call(cur_1320, V.Undef), KG.k_appendChild, c_1330);
#line 540 "platform"
i_1317 = (R.Lt(e_1329, ((V)0)) ? n_1318 : R.Add(e_1329, ((V)3)));
#line 540 "platform"
continue;
}
#line 541 "platform"
if ((R.SEq(R.GetI(h_1313, R.Add(lt_1321, ((V)1))), ((V)"!")) || R.SEq(R.GetI(h_1313, R.Add(lt_1321, ((V)1))), ((V)"?"))))
{
V e_1331 = default;
#line 541 "platform"
e_1331 = R.CallM(h_1313, KG.k_indexOf, ((V)">"), lt_1321);
#line 541 "platform"
i_1317 = (R.Lt(e_1331, ((V)0)) ? n_1318 : R.Add(e_1331, ((V)1)));
#line 541 "platform"
continue;
}
#line 542 "platform"
if (R.SEq(R.GetI(h_1313, R.Add(lt_1321, ((V)1))), ((V)"/")))
{
V e_1332 = default;
V name_1333 = default;
#line 542 "platform"
e_1332 = R.CallM(h_1313, KG.k_indexOf, ((V)">"), lt_1321);
#line 542 "platform"
name_1333 = R.CallM(R.CallM(R.CallM(h_1313, KG.k_slice, R.Add(lt_1321, ((V)2)), (R.Lt(e_1332, ((V)0)) ? n_1318 : e_1332)), KG.k_trim), KG.k_toLowerCase);
#line 542 "platform"
i_1317 = (R.Lt(e_1332, ((V)0)) ? n_1318 : R.Add(e_1332, ((V)1)));
#line 543 "platform"
{
V k_1334 = default;
k_1334 = R.Sub(R.Get(stack_1316, KG.k_length), ((V)1));
for (; R.Gt(k_1334, ((V)0)); R.PostInc(ref k_1334, -1))
{
#line 543 "platform"
if (R.SEq(R.CallM(R.Get(R.GetI(stack_1316, k_1334), KG.k__tag), KG.k_toLowerCase), name_1333))
{
#line 543 "platform"
R.Set(stack_1316, KG.k_length, k_1334);
#line 543 "platform"
R.Set(svgStack_1319, KG.k_length, k_1334);
#line 543 "platform"
break;
}
}
}
#line 543 "platform"
continue;
}
#line 544 "platform"
m_1322 = R.CallM(((V)R.Re("^<([a-zA-Z][a-zA-Z0-9:-]*)", "")), KG.k_exec, R.CallM(h_1313, KG.k_slice, lt_1321, R.Add(lt_1321, ((V)64))));
#line 544 "platform"
if (!R.T(m_1322))
{
#line 544 "platform"
R.Call(__addText_127, V.Undef, R.Call(cur_1320, V.Undef), ((V)"<"));
#line 544 "platform"
i_1317 = R.Add(lt_1321, ((V)1));
#line 544 "platform"
continue;
}
#line 545 "platform"
j_1323 = R.Add(lt_1321, R.Get(R.GetI(m_1322, ((V)0)), KG.k_length));
#line 545 "platform"
tagRaw_1324 = R.GetI(m_1322, ((V)1));
#line 545 "platform"
svg_1325 = (R.T(_t3628 = R.GetI(svgStack_1319, R.Sub(R.Get(svgStack_1319, KG.k_length), ((V)1)))) ? _t3628 : V.Bool(R.SEq(R.CallM(tagRaw_1324, KG.k_toLowerCase), ((V)"svg"))));
#line 546 "platform"
el_1326 = R.Call(__mkEl_123, V.Undef, (R.T(svg_1325) ? (R.SEq(R.CallM(tagRaw_1324, KG.k_toLowerCase), ((V)"svg")) ? ((V)"svg") : tagRaw_1324) : tagRaw_1324), (R.T(_t3629 = svg_1325) ? V.Bool(R.SNe(R.CallM(tagRaw_1324, KG.k_toLowerCase), ((V)"svg"))) : _t3629));
#line 547 "platform"
selfClose_1327 = V.False;
#line 548 "platform"
while (R.Lt(j_1323, n_1318))
{
V am_1335 = default;
V an_1336 = default;
V av_1337 = default;
#line 548 "platform"
while ((R.Lt(j_1323, n_1318) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, R.GetI(h_1313, j_1323)))))
{
#line 548 "platform"
R.PostInc(ref j_1323, 1);
}
#line 548 "platform"
if (R.SEq(R.GetI(h_1313, j_1323), ((V)">")))
{
#line 548 "platform"
R.PostInc(ref j_1323, 1);
#line 548 "platform"
break;
}
#line 548 "platform"
if ((R.SEq(R.GetI(h_1313, j_1323), ((V)"/")) && R.SEq(R.GetI(h_1313, R.Add(j_1323, ((V)1))), ((V)">"))))
{
#line 548 "platform"
selfClose_1327 = V.True;
#line 548 "platform"
j_1323 = R.Add(j_1323, ((V)2));
#line 548 "platform"
break;
}
#line 548 "platform"
if (R.SEq(R.GetI(h_1313, j_1323), ((V)"/")))
{
#line 548 "platform"
R.PostInc(ref j_1323, 1);
#line 548 "platform"
continue;
}
#line 549 "platform"
am_1335 = R.CallM(((V)R.Re("^[^\\s=>\\/]+", "")), KG.k_exec, R.CallM(h_1313, KG.k_slice, j_1323, R.Add(j_1323, ((V)200))));
#line 549 "platform"
if (!R.T(am_1335))
{
#line 549 "platform"
R.PostInc(ref j_1323, 1);
#line 549 "platform"
continue;
}
#line 549 "platform"
an_1336 = R.GetI(am_1335, ((V)0));
#line 549 "platform"
j_1323 = R.Add(j_1323, R.Get(an_1336, KG.k_length));
#line 549 "platform"
while ((R.Lt(j_1323, n_1318) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, R.GetI(h_1313, j_1323)))))
{
#line 549 "platform"
R.PostInc(ref j_1323, 1);
}
#line 549 "platform"
av_1337 = ((V)"");
#line 550 "platform"
if (R.SEq(R.GetI(h_1313, j_1323), ((V)"=")))
{
V q_1338 = default;
#line 550 "platform"
R.PostInc(ref j_1323, 1);
#line 550 "platform"
while ((R.Lt(j_1323, n_1318) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, R.GetI(h_1313, j_1323)))))
{
#line 550 "platform"
R.PostInc(ref j_1323, 1);
}
#line 550 "platform"
q_1338 = R.GetI(h_1313, j_1323);
#line 550 "platform"
if ((R.SEq(q_1338, ((V)"\"")) || R.SEq(q_1338, ((V)"'"))))
{
V e_1339 = default;
#line 550 "platform"
e_1339 = R.CallM(h_1313, KG.k_indexOf, q_1338, R.Add(j_1323, ((V)1)));
#line 550 "platform"
av_1337 = R.CallM(h_1313, KG.k_slice, R.Add(j_1323, ((V)1)), (R.Lt(e_1339, ((V)0)) ? n_1318 : e_1339));
#line 550 "platform"
j_1323 = (R.Lt(e_1339, ((V)0)) ? n_1318 : R.Add(e_1339, ((V)1)));
}
else
{
V um_1340 = default;
#line 550 "platform"
um_1340 = R.CallM(((V)R.Re("^[^\\s>]*", "")), KG.k_exec, R.CallM(h_1313, KG.k_slice, j_1323));
#line 550 "platform"
av_1337 = R.GetI(um_1340, ((V)0));
#line 550 "platform"
j_1323 = R.Add(j_1323, R.Get(av_1337, KG.k_length));
}
}
#line 551 "platform"
R.CallM(R.Get(el_1326, KG.k__attrs), KG.k_set, R.CallM(an_1336, KG.k_toLowerCase), R.Call(__decodeEnt_125, V.Undef, av_1337));
}
#line 552 "platform"
if (R.SEq(R.Get(el_1326, KG.k__tag), ((V)"canvas")))
{
#line 552 "platform"
if (R.T(R.CallM(R.Get(el_1326, KG.k__attrs), KG.k_has, ((V)"width"))))
{
#line 552 "platform"
R.CallM(el_1326, KG.k__attrChanged, ((V)"width"));
}
#line 552 "platform"
if (R.T(R.CallM(R.Get(el_1326, KG.k__attrs), KG.k_has, ((V)"height"))))
{
#line 552 "platform"
R.CallM(el_1326, KG.k__attrChanged, ((V)"height"));
}
}
#line 553 "platform"
R.CallM(R.Call(cur_1320, V.Undef), KG.k_appendChild, el_1326);
#line 553 "platform"
i_1317 = j_1323;
#line 554 "platform"
tl_1328 = R.CallM(R.Get(el_1326, KG.k__tag), KG.k_toLowerCase);
#line 555 "platform"
if (((R.SEq(tl_1328, ((V)"style")) || R.SEq(tl_1328, ((V)"script"))) || R.SEq(tl_1328, ((V)"textarea"))))
{
V e_1341 = default;
V txt_1342 = default;
V e2_1343 = default;
#line 555 "platform"
e_1341 = R.CallM(R.CallM(h_1313, KG.k_toLowerCase), KG.k_indexOf, R.Add(((V)"</"), tl_1328), j_1323);
#line 555 "platform"
txt_1342 = R.CallM(h_1313, KG.k_slice, j_1323, (R.Lt(e_1341, ((V)0)) ? n_1318 : e_1341));
#line 555 "platform"
if (R.T(txt_1342))
{
#line 555 "platform"
R.CallM(el_1326, KG.k_appendChild, R.New(Text_100, (R.SEq(tl_1328, ((V)"textarea")) ? R.Call(__decodeEnt_125, V.Undef, txt_1342) : txt_1342)));
}
#line 555 "platform"
e2_1343 = (R.Lt(e_1341, ((V)0)) ? n_1318 : R.CallM(h_1313, KG.k_indexOf, ((V)">"), e_1341));
#line 555 "platform"
i_1317 = (R.Lt(e2_1343, ((V)0)) ? n_1318 : R.Add(e2_1343, ((V)1)));
#line 555 "platform"
continue;
}
#line 556 "platform"
if ((!R.T(selfClose_1327) && !(R.SEq(R.Get(el_1326, KG.k__ns), ((V)"html")) && R.T(R.CallM(__VOID_96, KG.k_has, tl_1328)))))
{
#line 556 "platform"
R.CallM(stack_1316, KG.k_push, el_1326);
#line 556 "platform"
R.CallM(svgStack_1319, KG.k_push, svg_1325);
}
}
#line 558 "platform"
return R.CallM(R.CallM(R.Get(root_1315, KG.k_childNodes), KG.k_slice), KG.k_map, ((V)R.Fn("", 1, (V _ath3630, V c_1344) => {
#line 558 "platform"
R.Set(c_1344, KG.k_parentNode, V.Null);
#line 558 "platform"
return c_1344;
return V.Undef;
})));
return V.Undef;
}));
#line 560 "platform"
__addText_127 = R.Ctor(R.Fn("__addText", 2, (V th3631, V p_1345, V s_1346) => {
V t_1347 = default;
V l_1348 = default;
#line 560 "platform"
if (!R.T(s_1346))
{
#line 560 "platform"
return V.Undef;
}
#line 560 "platform"
t_1347 = R.New(Text_100, R.Call(__decodeEnt_125, V.Undef, s_1346));
#line 560 "platform"
l_1348 = R.GetI(R.Get(p_1345, KG.k_childNodes), R.Sub(R.Get(R.Get(p_1345, KG.k_childNodes), KG.k_length), ((V)1)));
#line 560 "platform"
if ((R.T(l_1348) && R.SEq(R.Get(l_1348, KG.k_nodeType), ((V)3))))
{
#line 560 "platform"
R.Set(l_1348, KG.k__d, R.Add(R.Get(l_1348, KG.k__d), R.Get(t_1347, KG.k__d)));
#line 560 "platform"
return V.Undef;
}
#line 560 "platform"
R.CallM(p_1345, KG.k_appendChild, t_1347);
return V.Undef;
}));
#line 561 "platform"
__escText_128 = R.Ctor(R.Fn("__escText", 1, (V th3632, V s_1349) => {
#line 561 "platform"
return R.CallM(R.CallM(R.CallM(R.CallM(s_1349, KG.k_replace, ((V)R.Re("&", "g")), ((V)"&amp;")), KG.k_replace, ((V)R.Re("<", "g")), ((V)"&lt;")), KG.k_replace, ((V)R.Re(">", "g")), ((V)"&gt;")), KG.k_replace, ((V)R.Re("\\u00a0", "g")), ((V)"&nbsp;"));
return V.Undef;
}));
#line 562 "platform"
__escAttr_129 = R.Ctor(R.Fn("__escAttr", 1, (V th3633, V s_1350) => {
#line 562 "platform"
return R.CallM(R.CallM(R.CallM(s_1350, KG.k_replace, ((V)R.Re("&", "g")), ((V)"&amp;")), KG.k_replace, ((V)R.Re("\"", "g")), ((V)"&quot;")), KG.k_replace, ((V)R.Re("\\u00a0", "g")), ((V)"&nbsp;"));
return V.Undef;
}));
#line 563 "platform"
__serialize_130 = R.Ctor(R.Fn("__serialize", 1, (V th3634, V n_1351) => {
V _t3637 = default, _t3638 = default;
V t_1352 = default;
V s_1353 = default;
#line 563 "platform"
if (R.SEq(R.Get(n_1351, KG.k_nodeType), ((V)3)))
{
V p_1354 = default;
#line 563 "platform"
p_1354 = R.Get(n_1351, KG.k_parentNode);
#line 563 "platform"
if ((R.T(p_1354) && (R.SEq(R.Get(p_1354, KG.k__tag), ((V)"style")) || R.SEq(R.Get(p_1354, KG.k__tag), ((V)"script")))))
{
#line 563 "platform"
return R.Get(n_1351, KG.k__d);
}
#line 563 "platform"
return R.Call(__escText_128, V.Undef, R.Get(n_1351, KG.k__d));
}
#line 563 "platform"
if (R.SEq(R.Get(n_1351, KG.k_nodeType), ((V)8)))
{
#line 563 "platform"
return R.Add(R.Add(((V)"<!--"), R.Get(n_1351, KG.k__d)), ((V)"-->"));
}
#line 563 "platform"
if (R.SEq(R.Get(n_1351, KG.k_nodeType), ((V)11)))
{
#line 563 "platform"
return R.CallM(R.CallM(R.Get(n_1351, KG.k_childNodes), KG.k_map, __serialize_130), KG.k_join, ((V)""));
}
#line 564 "platform"
t_1352 = R.Get(n_1351, KG.k__tag);
#line 564 "platform"
s_1353 = R.Add(((V)"<"), t_1352);
#line 564 "platform"
{
foreach (V _it3635 in R.Iter(R.Get(n_1351, KG.k__attrs)))
{
V k_1355 = default;
V v_1356 = default;
var _a3636 = R.ToArr(_it3635);
_t3637 = _a3636.At(0);
k_1355 = _t3637;
_t3638 = _a3636.At(1);
v_1356 = _t3638;
{
#line 564 "platform"
s_1353 = R.Add(s_1353, R.Add(R.Add(R.Add(R.Add(((V)" "), (R.SEq(k_1355, ((V)"viewbox")) ? ((V)"viewBox") : k_1355)), ((V)"=\"")), R.Call(__escAttr_129, V.Undef, v_1356)), ((V)"\"")));
}
}
}
#line 564 "platform"
s_1353 = R.Add(s_1353, ((V)">"));
#line 564 "platform"
if ((R.SEq(R.Get(n_1351, KG.k__ns), ((V)"html")) && R.T(R.CallM(__VOID_96, KG.k_has, t_1352))))
{
#line 564 "platform"
return s_1353;
}
#line 564 "platform"
return R.Add(R.Add(R.Add(R.Add(s_1353, R.CallM(R.CallM(R.Get(n_1351, KG.k_childNodes), KG.k_map, __serialize_130), KG.k_join, ((V)""))), ((V)"</")), t_1352), ((V)">"));
return V.Undef;
}));
#line 567 "platform"
__selCompile_132 = R.Ctor(R.Fn("__selCompile", 1, (V th3639, V s_1357) => {
V c_1358 = default;
#line 567 "platform"
s_1357 = R.Call(GL.c_String.Get(), V.Undef, s_1357);
#line 567 "platform"
c_1358 = R.CallM(__selCache_131, KG.k_get, s_1357);
#line 567 "platform"
if (R.T(c_1358))
{
#line 567 "platform"
return c_1358;
}
#line 567 "platform"
c_1358 = R.Call(__selParse_133, V.Undef, s_1357);
#line 567 "platform"
R.CallM(__selCache_131, KG.k_set, s_1357, c_1358);
#line 567 "platform"
return c_1358;
return V.Undef;
}));
#line 568 "platform"
__selParse_133 = R.Ctor(R.Fn("__selParse", 1, (V th3640, V s_1359) => {
V _t3644 = default;
V groups_1360 = default;
V i_1361 = default;
V n_1362 = default;
V ws_1363 = default;
V ident_1364 = default;
V compound_1365 = default;
#line 570 "platform"
ws_1363 = R.Ctor(R.Fn("ws", 0, (V th3641) => {
#line 570 "platform"
while ((R.Lt(i_1361, n_1362) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, R.GetI(s_1359, i_1361)))))
{
#line 570 "platform"
R.PostInc(ref i_1361, 1);
}
return V.Undef;
}));
#line 571 "platform"
ident_1364 = R.Ctor(R.Fn("ident", 0, (V th3642) => {
V m_1366 = default;
#line 571 "platform"
m_1366 = R.CallM(((V)R.Re("^-?[_a-zA-Z\\u00a0-\\uffff][_a-zA-Z0-9\\u00a0-\\uffff-]*", "")), KG.k_exec, R.CallM(s_1359, KG.k_slice, i_1361));
#line 571 "platform"
if (!R.T(m_1366))
{
#line 571 "platform"
throw new JsThrow(R.New(DOMException_77, R.Add(R.Add(((V)"Failed to execute 'querySelector': '"), s_1359), ((V)"' is not a valid selector.")), ((V)"SyntaxError")));
}
#line 571 "platform"
i_1361 = R.Add(i_1361, R.Get(R.GetI(m_1366, ((V)0)), KG.k_length));
#line 571 "platform"
return R.GetI(m_1366, ((V)0));
return V.Undef;
}));
#line 572 "platform"
compound_1365 = R.Ctor(R.Fn("compound", 0, (V th3643) => {
V c_1367 = default;
V any_1368 = default;
#line 572 "platform"
c_1367 = ((V)JsObject.New().P(KG.k_tag, V.Null).P(KG.k_id, V.Null).P(KG.k_cls, ((V)R.Arr())).P(KG.k_attrs, ((V)R.Arr())).P(KG.k_pseudo, ((V)R.Arr())));
#line 572 "platform"
any_1368 = V.False;
#line 573 "platform"
while (R.Lt(i_1361, n_1362))
{
V ch_1369 = default;
#line 573 "platform"
ch_1369 = R.GetI(s_1359, i_1361);
#line 574 "platform"
if (R.SEq(ch_1369, ((V)"*")))
{
#line 574 "platform"
R.PostInc(ref i_1361, 1);
#line 574 "platform"
any_1368 = V.True;
#line 574 "platform"
continue;
}
#line 575 "platform"
if (R.SEq(ch_1369, ((V)"#")))
{
#line 575 "platform"
R.PostInc(ref i_1361, 1);
#line 575 "platform"
R.Set(c_1367, KG.k_id, R.Call(ident_1364, V.Undef));
#line 575 "platform"
any_1368 = V.True;
#line 575 "platform"
continue;
}
#line 576 "platform"
if (R.SEq(ch_1369, ((V)".")))
{
#line 576 "platform"
R.PostInc(ref i_1361, 1);
#line 576 "platform"
R.CallM(R.Get(c_1367, KG.k_cls), KG.k_push, R.Call(ident_1364, V.Undef));
#line 576 "platform"
any_1368 = V.True;
#line 576 "platform"
continue;
}
#line 577 "platform"
if (R.SEq(ch_1369, ((V)"[")))
{
V name_1370 = default;
V op_1371 = default;
V val_1372 = default;
#line 577 "platform"
R.PostInc(ref i_1361, 1);
#line 577 "platform"
R.Call(ws_1363, V.Undef);
#line 577 "platform"
name_1370 = R.CallM(R.Call(ident_1364, V.Undef), KG.k_toLowerCase);
#line 577 "platform"
R.Call(ws_1363, V.Undef);
#line 577 "platform"
op_1371 = V.Null;
val_1372 = V.Null;
#line 577 "platform"
if (R.SNe(R.GetI(s_1359, i_1361), ((V)"]")))
{
V om_1373 = default;
V q_1374 = default;
#line 577 "platform"
om_1373 = R.CallM(((V)R.Re("^([~|^$*]?=)", "")), KG.k_exec, R.CallM(s_1359, KG.k_slice, i_1361));
#line 577 "platform"
op_1371 = R.GetI(om_1373, ((V)1));
#line 577 "platform"
i_1361 = R.Add(i_1361, R.Get(op_1371, KG.k_length));
#line 577 "platform"
R.Call(ws_1363, V.Undef);
#line 577 "platform"
q_1374 = R.GetI(s_1359, i_1361);
#line 577 "platform"
if ((R.SEq(q_1374, ((V)"\"")) || R.SEq(q_1374, ((V)"'"))))
{
V e_1375 = default;
#line 577 "platform"
e_1375 = R.CallM(s_1359, KG.k_indexOf, q_1374, R.Add(i_1361, ((V)1)));
#line 577 "platform"
val_1372 = R.CallM(s_1359, KG.k_slice, R.Add(i_1361, ((V)1)), e_1375);
#line 577 "platform"
i_1361 = R.Add(e_1375, ((V)1));
}
else
{
V vm_1376 = default;
#line 577 "platform"
vm_1376 = R.CallM(((V)R.Re("^[^\\]\\s]+", "")), KG.k_exec, R.CallM(s_1359, KG.k_slice, i_1361));
#line 577 "platform"
val_1372 = R.GetI(vm_1376, ((V)0));
#line 577 "platform"
i_1361 = R.Add(i_1361, R.Get(val_1372, KG.k_length));
}
#line 577 "platform"
R.Call(ws_1363, V.Undef);
#line 577 "platform"
if ((R.SEq(R.GetI(s_1359, i_1361), ((V)"i")) || R.SEq(R.GetI(s_1359, i_1361), ((V)"s"))))
{
#line 577 "platform"
R.PostInc(ref i_1361, 1);
#line 577 "platform"
R.Call(ws_1363, V.Undef);
}
}
#line 577 "platform"
R.PostInc(ref i_1361, 1);
#line 577 "platform"
R.CallM(R.Get(c_1367, KG.k_attrs), KG.k_push, ((V)R.Arr(name_1370, op_1371, val_1372)));
#line 577 "platform"
any_1368 = V.True;
#line 577 "platform"
continue;
}
#line 578 "platform"
if (R.SEq(ch_1369, ((V)":")))
{
V el_1377 = default;
V name_1378 = default;
V arg_1379 = default;
#line 578 "platform"
R.PostInc(ref i_1361, 1);
#line 578 "platform"
el_1377 = V.False;
#line 578 "platform"
if (R.SEq(R.GetI(s_1359, i_1361), ((V)":")))
{
#line 578 "platform"
R.PostInc(ref i_1361, 1);
#line 578 "platform"
el_1377 = V.True;
}
#line 578 "platform"
name_1378 = R.CallM(R.Call(ident_1364, V.Undef), KG.k_toLowerCase);
#line 578 "platform"
arg_1379 = V.Null;
#line 578 "platform"
if (R.SEq(R.GetI(s_1359, i_1361), ((V)"(")))
{
V d_1380 = default;
V j_1381 = default;
#line 578 "platform"
d_1380 = ((V)1);
j_1381 = R.Add(i_1361, ((V)1));
#line 578 "platform"
while ((R.Lt(j_1381, n_1362) && R.T(d_1380)))
{
#line 578 "platform"
if (R.SEq(R.GetI(s_1359, j_1381), ((V)"(")))
{
#line 578 "platform"
R.PostInc(ref d_1380, 1);
}
else
{
#line 578 "platform"
if (R.SEq(R.GetI(s_1359, j_1381), ((V)")")))
{
#line 578 "platform"
R.PostInc(ref d_1380, -1);
}
}
#line 578 "platform"
R.PostInc(ref j_1381, 1);
}
#line 578 "platform"
arg_1379 = R.CallM(s_1359, KG.k_slice, R.Add(i_1361, ((V)1)), R.Sub(j_1381, ((V)1)));
#line 578 "platform"
i_1361 = j_1381;
}
#line 579 "platform"
if (((R.T(el_1377) || R.SEq(name_1378, ((V)"before"))) || R.SEq(name_1378, ((V)"after"))))
{
#line 579 "platform"
R.Set(c_1367, KG.k_pe, name_1378);
}
else
{
#line 579 "platform"
R.CallM(R.Get(c_1367, KG.k_pseudo), KG.k_push, ((V)R.Arr(name_1378, ((R.T(arg_1379) && (((R.SEq(name_1378, ((V)"not")) || R.SEq(name_1378, ((V)"is"))) || R.SEq(name_1378, ((V)"where"))) || R.SEq(name_1378, ((V)"has")))) ? R.Call(__selParse_133, V.Undef, arg_1379) : arg_1379))));
}
#line 579 "platform"
any_1368 = V.True;
#line 579 "platform"
continue;
}
#line 580 "platform"
if ((R.T(R.CallM(((V)R.Re("[a-zA-Z_\\-\\\\]", "")), KG.k_test, ch_1369)) && !R.T(any_1368)))
{
#line 580 "platform"
R.Set(c_1367, KG.k_tag, R.CallM(R.Call(ident_1364, V.Undef), KG.k_toLowerCase));
#line 580 "platform"
any_1368 = V.True;
#line 580 "platform"
continue;
}
#line 581 "platform"
break;
}
#line 582 "platform"
if (!R.T(any_1368))
{
#line 582 "platform"
throw new JsThrow(R.New(DOMException_77, R.Add(R.Add(((V)"'"), s_1359), ((V)"' is not a valid selector.")), ((V)"SyntaxError")));
}
#line 582 "platform"
return c_1367;
return V.Undef;
}));
#line 569 "platform"
groups_1360 = ((V)R.Arr());
#line 569 "platform"
i_1361 = ((V)0);
#line 569 "platform"
n_1362 = R.Get(s_1359, KG.k_length);
#line 570 "platform"
#line 571 "platform"
#line 572 "platform"
#line 583 "platform"
while (R.Lt(i_1361, n_1362))
{
V seq_1382 = default;
V comb_1383 = default;
#line 583 "platform"
R.Call(ws_1363, V.Undef);
#line 583 "platform"
seq_1382 = ((V)R.Arr());
#line 583 "platform"
comb_1383 = V.Null;
#line 584 "platform"
while (R.Lt(i_1361, n_1362))
{
V c_1384 = default;
V save_1385 = default;
#line 584 "platform"
R.Call(ws_1363, V.Undef);
#line 584 "platform"
if (R.SEq(R.GetI(s_1359, i_1361), ((V)",")))
{
#line 584 "platform"
R.PostInc(ref i_1361, 1);
#line 584 "platform"
break;
}
#line 585 "platform"
if (((R.SEq(R.GetI(s_1359, i_1361), ((V)">")) || R.SEq(R.GetI(s_1359, i_1361), ((V)"+"))) || R.SEq(R.GetI(s_1359, i_1361), ((V)"~"))))
{
#line 585 "platform"
comb_1383 = R.GetI(s_1359, i_1361);
#line 585 "platform"
R.PostInc(ref i_1361, 1);
#line 585 "platform"
R.Call(ws_1363, V.Undef);
#line 585 "platform"
continue;
}
#line 586 "platform"
c_1384 = R.Call(compound_1365, V.Undef);
#line 586 "platform"
R.CallM(seq_1382, KG.k_push, ((V)JsObject.New().P(KG.k_c, c_1384).P(KG.k_comb, (R.T(R.Get(seq_1382, KG.k_length)) ? (R.T(_t3644 = comb_1383) ? _t3644 : ((V)" ")) : V.Null))));
#line 586 "platform"
comb_1383 = V.Null;
#line 587 "platform"
save_1385 = i_1361;
#line 587 "platform"
R.Call(ws_1363, V.Undef);
#line 587 "platform"
if ((((((R.Lt(i_1361, n_1362) && R.SNe(R.GetI(s_1359, i_1361), ((V)","))) && R.SNe(R.GetI(s_1359, i_1361), ((V)">"))) && R.SNe(R.GetI(s_1359, i_1361), ((V)"+"))) && R.SNe(R.GetI(s_1359, i_1361), ((V)"~"))) && R.Gt(i_1361, save_1385)))
{
#line 587 "platform"
comb_1383 = ((V)" ");
}
else
{
#line 587 "platform"
if (((R.SEq(i_1361, save_1385) && R.Lt(i_1361, n_1362)) && R.SNe(R.GetI(s_1359, i_1361), ((V)","))))
{
}
}
}
#line 589 "platform"
if (R.T(R.Get(seq_1382, KG.k_length)))
{
#line 589 "platform"
R.CallM(groups_1360, KG.k_push, seq_1382);
}
}
#line 590 "platform"
return groups_1360;
return V.Undef;
}));
#line 591 "platform"
__matchCompound_134 = R.Ctor(R.Fn("__matchCompound", 3, (V th3645, V c_1386, V e_1387, V scope_1388) => {
V _t3646 = default, _t3650 = default, _t3651 = default, _t3652 = default, _t3655 = default, _t3656 = default;
#line 592 "platform"
if ((R.T(R.Get(c_1386, KG.k_tag)) && R.SNe(R.CallM(R.Get(e_1387, KG.k__tag), KG.k_toLowerCase), R.Get(c_1386, KG.k_tag))))
{
#line 592 "platform"
return V.False;
}
#line 593 "platform"
if ((R.T(R.Get(c_1386, KG.k_id)) && R.SNe(R.CallM(e_1387, KG.k_getAttribute, ((V)"id")), R.Get(c_1386, KG.k_id))))
{
#line 593 "platform"
return V.False;
}
#line 594 "platform"
if (R.T(R.Get(R.Get(c_1386, KG.k_cls), KG.k_length)))
{
V cl_1389 = default;
#line 594 "platform"
cl_1389 = R.Add(R.Add(((V)" "), R.CallM((R.T(_t3646 = R.CallM(e_1387, KG.k_getAttribute, ((V)"class"))) ? _t3646 : ((V)"")), KG.k_replace, ((V)R.Re("\\s+", "g")), ((V)" "))), ((V)" "));
#line 594 "platform"
{
foreach (V _it3647 in R.Iter(R.Get(c_1386, KG.k_cls)))
{
V k_1390 = default;
k_1390 = _it3647;
{
#line 594 "platform"
if (R.Lt(R.CallM(cl_1389, KG.k_indexOf, R.Add(R.Add(((V)" "), k_1390), ((V)" "))), ((V)0)))
{
#line 594 "platform"
return V.False;
}
}
}
}
}
#line 595 "platform"
{
foreach (V _it3648 in R.Iter(R.Get(c_1386, KG.k_attrs)))
{
V nm_1391 = default;
V op_1392 = default;
V v_1393 = default;
var _a3649 = R.ToArr(_it3648);
_t3650 = _a3649.At(0);
nm_1391 = _t3650;
_t3651 = _a3649.At(1);
op_1392 = _t3651;
_t3652 = _a3649.At(2);
v_1393 = _t3652;
{
V a_1394 = default;
#line 595 "platform"
a_1394 = R.CallM(e_1387, KG.k_getAttribute, nm_1391);
#line 595 "platform"
if ((a_1394).IsNull)
{
#line 595 "platform"
return V.False;
}
#line 595 "platform"
if (!R.T(op_1392))
{
#line 595 "platform"
continue;
}
#line 596 "platform"
if ((R.SEq(op_1392, ((V)"=")) && R.SNe(a_1394, v_1393)))
{
#line 596 "platform"
return V.False;
}
#line 596 "platform"
if ((R.SEq(op_1392, ((V)"~=")) && R.Lt(R.CallM(R.CallM(a_1394, KG.k_split, ((V)R.Re("\\s+", ""))), KG.k_indexOf, v_1393), ((V)0))))
{
#line 596 "platform"
return V.False;
}
#line 596 "platform"
if ((R.SEq(op_1392, ((V)"^=")) && !(R.T(v_1393) && R.T(R.CallM(a_1394, KG.k_startsWith, v_1393)))))
{
#line 596 "platform"
return V.False;
}
#line 596 "platform"
if ((R.SEq(op_1392, ((V)"$=")) && !(R.T(v_1393) && R.T(R.CallM(a_1394, KG.k_endsWith, v_1393)))))
{
#line 596 "platform"
return V.False;
}
#line 596 "platform"
if ((R.SEq(op_1392, ((V)"*=")) && !(R.T(v_1393) && R.Ge(R.CallM(a_1394, KG.k_indexOf, v_1393), ((V)0)))))
{
#line 596 "platform"
return V.False;
}
#line 596 "platform"
if ((R.SEq(op_1392, ((V)"|=")) && !(R.SEq(a_1394, v_1393) || R.T(R.CallM(a_1394, KG.k_startsWith, R.Add(v_1393, ((V)"-")))))))
{
#line 596 "platform"
return V.False;
}
}
}
}
#line 597 "platform"
{
foreach (V _it3653 in R.Iter(R.Get(c_1386, KG.k_pseudo)))
{
V p_1395 = default;
V arg_1396 = default;
var _a3654 = R.ToArr(_it3653);
_t3655 = _a3654.At(0);
p_1395 = _t3655;
_t3656 = _a3654.At(1);
arg_1396 = _t3656;
{
#line 598 "platform"
{
V _sd3657 = p_1395; int _sw3657 = -1;
if (R.SEq(_sd3657, ((V)"not"))) _sw3657 = 0;
else if (R.SEq(_sd3657, ((V)"is"))) _sw3657 = 1;
else if (R.SEq(_sd3657, ((V)"where"))) _sw3657 = 2;
else if (R.SEq(_sd3657, ((V)"has"))) _sw3657 = 3;
else if (R.SEq(_sd3657, ((V)"first-child"))) _sw3657 = 4;
else if (R.SEq(_sd3657, ((V)"last-child"))) _sw3657 = 5;
else if (R.SEq(_sd3657, ((V)"only-child"))) _sw3657 = 6;
else if (R.SEq(_sd3657, ((V)"first-of-type"))) _sw3657 = 7;
else if (R.SEq(_sd3657, ((V)"last-of-type"))) _sw3657 = 8;
else if (R.SEq(_sd3657, ((V)"nth-child"))) _sw3657 = 9;
else if (R.SEq(_sd3657, ((V)"nth-of-type"))) _sw3657 = 10;
else if (R.SEq(_sd3657, ((V)"nth-last-child"))) _sw3657 = 11;
else if (R.SEq(_sd3657, ((V)"empty"))) _sw3657 = 12;
else if (R.SEq(_sd3657, ((V)"root"))) _sw3657 = 13;
else if (R.SEq(_sd3657, ((V)"scope"))) _sw3657 = 14;
else if (R.SEq(_sd3657, ((V)"checked"))) _sw3657 = 15;
else if (R.SEq(_sd3657, ((V)"disabled"))) _sw3657 = 16;
else if (R.SEq(_sd3657, ((V)"enabled"))) _sw3657 = 17;
else if (R.SEq(_sd3657, ((V)"active"))) _sw3657 = 18;
else if (R.SEq(_sd3657, ((V)"hover"))) _sw3657 = 19;
else if (R.SEq(_sd3657, ((V)"focus"))) _sw3657 = 20;
else if (R.SEq(_sd3657, ((V)"focus-visible"))) _sw3657 = 21;
else if (R.SEq(_sd3657, ((V)"focus-within"))) _sw3657 = 22;
else if (R.SEq(_sd3657, ((V)"placeholder-shown"))) _sw3657 = 23;
if (_sw3657 < 0) _sw3657 = 24;
switch (_sw3657)
{
case 0:
{
#line 599 "platform"
if (R.T(R.Call(__selMatchGroups_137, V.Undef, arg_1396, e_1387, scope_1388)))
{
#line 599 "platform"
return V.False;
}
#line 599 "platform"
break;
}
goto case 1;
case 1:
{
}
goto case 2;
case 2:
{
#line 600 "platform"
if (!R.T(R.Call(__selMatchGroups_137, V.Undef, arg_1396, e_1387, scope_1388)))
{
#line 600 "platform"
return V.False;
}
#line 600 "platform"
break;
}
goto case 3;
case 3:
{
#line 601 "platform"
{
V f_1397 = default;
#line 601 "platform"
f_1397 = V.False;
#line 601 "platform"
R.Call(__walk_98, V.Undef, e_1387, ((V)R.Fn("", 1, (V _ath3658, V x_1398) => {
#line 601 "platform"
if (R.T(R.Call(__selMatchGroups_137, V.Undef, arg_1396, x_1398, e_1387)))
{
#line 601 "platform"
f_1397 = V.True;
#line 601 "platform"
return V.True;
}
return V.Undef;
})));
#line 601 "platform"
if (!R.T(f_1397))
{
#line 601 "platform"
return V.False;
}
#line 601 "platform"
break;
}
}
goto case 4;
case 4:
{
#line 602 "platform"
if (R.T(R.Get(e_1387, KG.k_previousElementSibling)))
{
#line 602 "platform"
return V.False;
}
#line 602 "platform"
break;
}
goto case 5;
case 5:
{
#line 603 "platform"
if (R.T(R.Get(e_1387, KG.k_nextElementSibling)))
{
#line 603 "platform"
return V.False;
}
#line 603 "platform"
break;
}
goto case 6;
case 6:
{
#line 604 "platform"
if ((R.T(R.Get(e_1387, KG.k_previousElementSibling)) || R.T(R.Get(e_1387, KG.k_nextElementSibling))))
{
#line 604 "platform"
return V.False;
}
#line 604 "platform"
break;
}
goto case 7;
case 7:
{
#line 605 "platform"
{
V s_1399 = default;
#line 605 "platform"
s_1399 = R.Get(e_1387, KG.k_previousElementSibling);
#line 605 "platform"
while (R.T(s_1399))
{
#line 605 "platform"
if (R.SEq(R.Get(s_1399, KG.k__tag), R.Get(e_1387, KG.k__tag)))
{
#line 605 "platform"
return V.False;
}
#line 605 "platform"
s_1399 = R.Get(s_1399, KG.k_previousElementSibling);
}
#line 605 "platform"
break;
}
}
goto case 8;
case 8:
{
#line 606 "platform"
{
V s_1400 = default;
#line 606 "platform"
s_1400 = R.Get(e_1387, KG.k_nextElementSibling);
#line 606 "platform"
while (R.T(s_1400))
{
#line 606 "platform"
if (R.SEq(R.Get(s_1400, KG.k__tag), R.Get(e_1387, KG.k__tag)))
{
#line 606 "platform"
return V.False;
}
#line 606 "platform"
s_1400 = R.Get(s_1400, KG.k_nextElementSibling);
}
#line 606 "platform"
break;
}
}
goto case 9;
case 9:
{
}
goto case 10;
case 10:
{
}
goto case 11;
case 11:
{
#line 607 "platform"
{
V p0_1401 = default;
V sibs_1402 = default;
V idx_1403 = default;
#line 607 "platform"
p0_1401 = R.Get(e_1387, KG.k_parentNode);
#line 607 "platform"
if (!R.T(p0_1401))
{
#line 607 "platform"
return V.False;
}
#line 607 "platform"
sibs_1402 = R.Get(p0_1401, KG.k_children);
#line 607 "platform"
if (R.SEq(p_1395, ((V)"nth-of-type")))
{
#line 607 "platform"
sibs_1402 = R.CallM(sibs_1402, KG.k_filter, ((V)R.Fn("", 1, (V _ath3659, V x_1404) => {
return V.Bool(R.SEq(R.Get(x_1404, KG.k__tag), R.Get(e_1387, KG.k__tag)));
})));
}
#line 607 "platform"
idx_1403 = R.Add(R.CallM(sibs_1402, KG.k_indexOf, e_1387), ((V)1));
#line 607 "platform"
if (R.SEq(p_1395, ((V)"nth-last-child")))
{
#line 607 "platform"
idx_1403 = R.Add(R.Sub(R.Get(sibs_1402, KG.k_length), idx_1403), ((V)1));
}
#line 607 "platform"
if (!R.T(R.Call(__nth_135, V.Undef, arg_1396, idx_1403)))
{
#line 607 "platform"
return V.False;
}
#line 607 "platform"
break;
}
}
goto case 12;
case 12:
{
#line 608 "platform"
if (R.T(R.CallM(R.Get(e_1387, KG.k_childNodes), KG.k_some, ((V)R.Fn("", 1, (V _ath3660, V x_1405) => {
V _t3661 = default, _t3662 = default;
return (R.T(_t3661 = V.Bool(R.SEq(R.Get(x_1405, KG.k_nodeType), ((V)1)))) ? _t3661 : (R.T(_t3662 = V.Bool(R.SEq(R.Get(x_1405, KG.k_nodeType), ((V)3)))) ? R.Get(x_1405, KG.k__d) : _t3662));
})))))
{
#line 608 "platform"
return V.False;
}
#line 608 "platform"
break;
}
goto case 13;
case 13:
{
#line 609 "platform"
if (R.SNe(e_1387, R.Get(document_385, KG.k_documentElement)))
{
#line 609 "platform"
return V.False;
}
#line 609 "platform"
break;
}
goto case 14;
case 14:
{
#line 610 "platform"
if (R.T((R.T(scope_1388) ? V.Bool(R.SNe(e_1387, scope_1388)) : V.Bool(R.SNe(e_1387, R.Get(document_385, KG.k_documentElement))))))
{
#line 610 "platform"
return V.False;
}
#line 610 "platform"
break;
}
goto case 15;
case 15:
{
#line 611 "platform"
if (!(R.T(R.Get(e_1387, KG.k_checked)) || R.T(R.Get(e_1387, KG.k_selected))))
{
#line 611 "platform"
return V.False;
}
#line 611 "platform"
break;
}
goto case 16;
case 16:
{
#line 612 "platform"
if (!R.T(R.Get(e_1387, KG.k_disabled)))
{
#line 612 "platform"
return V.False;
}
#line 612 "platform"
break;
}
goto case 17;
case 17:
{
#line 613 "platform"
if (R.T(R.Get(e_1387, KG.k_disabled)))
{
#line 613 "platform"
return V.False;
}
#line 613 "platform"
break;
}
goto case 18;
case 18:
{
#line 614 "platform"
if (!R.T(R.CallM(__activeSet_142, KG.k_has, e_1387)))
{
#line 614 "platform"
return V.False;
}
#line 614 "platform"
break;
}
goto case 19;
case 19:
{
#line 615 "platform"
if (!R.T(R.CallM(__hoverSet_143, KG.k_has, e_1387)))
{
#line 615 "platform"
return V.False;
}
#line 615 "platform"
break;
}
goto case 20;
case 20:
{
}
goto case 21;
case 21:
{
#line 616 "platform"
if (R.SNe(R.Get(document_385, KG.k_activeElement), e_1387))
{
#line 616 "platform"
return V.False;
}
#line 616 "platform"
break;
}
goto case 22;
case 22:
{
#line 617 "platform"
if (!(R.T(R.Get(document_385, KG.k_activeElement)) && R.T(R.CallM(e_1387, KG.k_contains, R.Get(document_385, KG.k_activeElement)))))
{
#line 617 "platform"
return V.False;
}
#line 617 "platform"
break;
}
goto case 23;
case 23:
{
#line 618 "platform"
if (!(R.T(R.Get(e_1387, KG.k_placeholder)) && !R.T(R.Get(e_1387, KG.k_value))))
{
#line 618 "platform"
return V.False;
}
#line 618 "platform"
break;
}
goto case 24;
case 24:
{
#line 619 "platform"
return V.False;
}
break;
}
}
}
}
}
#line 621 "platform"
return V.True;
return V.Undef;
}));
#line 622 "platform"
__nth_135 = R.Ctor(R.Fn("__nth", 2, (V th3663, V arg_1406, V idx_1407) => {
V _t3664 = default, _t3665 = default;
V m_1408 = default;
V a_1409 = default;
V b_1410 = default;
#line 622 "platform"
arg_1406 = R.CallM(R.CallM((R.T(_t3664 = arg_1406) ? _t3664 : ((V)"")), KG.k_trim), KG.k_toLowerCase);
#line 622 "platform"
if (R.SEq(arg_1406, ((V)"odd")))
{
#line 622 "platform"
return V.Bool(R.SEq(R.Mod(idx_1407, ((V)2)), ((V)1)));
}
#line 622 "platform"
if (R.SEq(arg_1406, ((V)"even")))
{
#line 622 "platform"
return V.Bool(R.SEq(R.Mod(idx_1407, ((V)2)), ((V)0)));
}
#line 622 "platform"
m_1408 = R.CallM(((V)R.Re("^([+-]?\\d*)n\\s*([+-]\\s*\\d+)?$", "")), KG.k_exec, arg_1406);
#line 622 "platform"
if (!R.T(m_1408))
{
#line 622 "platform"
return V.Bool(R.SEq(idx_1407, R.Call(GL.c_parseInt.Get(), V.Undef, arg_1406, ((V)10))));
}
#line 622 "platform"
a_1409 = ((R.SEq(R.GetI(m_1408, ((V)1)), ((V)"")) || R.SEq(R.GetI(m_1408, ((V)1)), ((V)"+"))) ? ((V)1) : (R.SEq(R.GetI(m_1408, ((V)1)), ((V)"-")) ? ((V)(-1)) : R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(m_1408, ((V)1)), ((V)10))));
#line 622 "platform"
b_1410 = (R.T(R.GetI(m_1408, ((V)2))) ? R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(R.GetI(m_1408, ((V)2)), KG.k_replace, ((V)R.Re("\\s", "g")), ((V)"")), ((V)10)) : ((V)0));
#line 622 "platform"
if (R.SEq(a_1409, ((V)0)))
{
#line 622 "platform"
return V.Bool(R.SEq(idx_1407, b_1410));
}
#line 622 "platform"
return (R.T(_t3665 = V.Bool(R.Ge(R.Div(R.Sub(idx_1407, b_1410), a_1409), ((V)0)))) ? V.Bool(R.SEq(R.Mod(R.Sub(idx_1407, b_1410), a_1409), ((V)0))) : _t3665);
return V.Undef;
}));
#line 623 "platform"
__selMatchSeq_136 = R.Ctor(R.Fn("__selMatchSeq", 4, (V th3666, V seq_1411, V k_1412, V e_1413, V scope_1414) => {
V comb_1415 = default;
#line 623 "platform"
if (!R.T(R.Call(__matchCompound_134, V.Undef, R.Get(R.GetI(seq_1411, k_1412), KG.k_c), e_1413, scope_1414)))
{
#line 623 "platform"
return V.False;
}
#line 623 "platform"
if (R.SEq(k_1412, ((V)0)))
{
#line 623 "platform"
return V.True;
}
#line 623 "platform"
comb_1415 = R.Get(R.GetI(seq_1411, k_1412), KG.k_comb);
#line 624 "platform"
if (R.SEq(comb_1415, ((V)" ")))
{
V p_1416 = default;
#line 624 "platform"
p_1416 = R.Get(e_1413, KG.k_parentNode);
#line 624 "platform"
while ((R.T(p_1416) && R.SEq(R.Get(p_1416, KG.k_nodeType), ((V)1))))
{
#line 624 "platform"
if (R.T(R.Call(__selMatchSeq_136, V.Undef, seq_1411, R.Sub(k_1412, ((V)1)), p_1416, scope_1414)))
{
#line 624 "platform"
return V.True;
}
#line 624 "platform"
p_1416 = R.Get(p_1416, KG.k_parentNode);
}
#line 624 "platform"
return V.False;
}
#line 625 "platform"
if (R.SEq(comb_1415, ((V)">")))
{
V p_1417 = default;
#line 625 "platform"
p_1417 = R.Get(e_1413, KG.k_parentNode);
#line 625 "platform"
return V.Bool(!!((R.T(p_1417) && R.SEq(R.Get(p_1417, KG.k_nodeType), ((V)1))) && R.T(R.Call(__selMatchSeq_136, V.Undef, seq_1411, R.Sub(k_1412, ((V)1)), p_1417, scope_1414))));
}
#line 626 "platform"
if (R.SEq(comb_1415, ((V)"+")))
{
V p_1418 = default;
#line 626 "platform"
p_1418 = R.Get(e_1413, KG.k_previousElementSibling);
#line 626 "platform"
return V.Bool(!!(R.T(p_1418) && R.T(R.Call(__selMatchSeq_136, V.Undef, seq_1411, R.Sub(k_1412, ((V)1)), p_1418, scope_1414))));
}
#line 627 "platform"
if (R.SEq(comb_1415, ((V)"~")))
{
V p_1419 = default;
#line 627 "platform"
p_1419 = R.Get(e_1413, KG.k_previousElementSibling);
#line 627 "platform"
while (R.T(p_1419))
{
#line 627 "platform"
if (R.T(R.Call(__selMatchSeq_136, V.Undef, seq_1411, R.Sub(k_1412, ((V)1)), p_1419, scope_1414)))
{
#line 627 "platform"
return V.True;
}
#line 627 "platform"
p_1419 = R.Get(p_1419, KG.k_previousElementSibling);
}
#line 627 "platform"
return V.False;
}
#line 628 "platform"
return V.False;
return V.Undef;
}));
#line 629 "platform"
__selMatchGroups_137 = R.Ctor(R.Fn("__selMatchGroups", 3, (V th3667, V groups_1420, V e_1421, V scope_1422) => {
#line 629 "platform"
{
foreach (V _it3668 in R.Iter(groups_1420))
{
V seq_1423 = default;
seq_1423 = _it3668;
{
#line 629 "platform"
if (R.T(R.Get(R.Get(R.GetI(seq_1423, R.Sub(R.Get(seq_1423, KG.k_length), ((V)1))), KG.k_c), KG.k_pe)))
{
#line 629 "platform"
continue;
}
#line 629 "platform"
if (R.T(R.Call(__selMatchSeq_136, V.Undef, seq_1423, R.Sub(R.Get(seq_1423, KG.k_length), ((V)1)), e_1421, scope_1422)))
{
#line 629 "platform"
return V.True;
}
}
}
}
#line 629 "platform"
return V.False;
return V.Undef;
}));
#line 630 "platform"
__selMatch_138 = R.Ctor(R.Fn("__selMatch", 3, (V th3669, V groups_1424, V e_1425, V scope_1426) => {
#line 630 "platform"
return R.Call(__selMatchGroups_137, V.Undef, groups_1424, e_1425, scope_1426);
return V.Undef;
}));
#line 652 "platform"
__setFocus_140 = R.Ctor(R.Fn("__setFocus", 1, (V th3670, V el_1449) => {
V _t3671 = default;
V old_1450 = default;
#line 652 "platform"
old_1450 = R.Get(document_385, KG.k__focus);
#line 652 "platform"
if (R.SEq(old_1450, el_1449))
{
#line 652 "platform"
return V.Undef;
}
#line 652 "platform"
R.Set(document_385, KG.k__focus, el_1449);
#line 652 "platform"
if (R.T(old_1450))
{
#line 652 "platform"
R.CallM(old_1450, KG.k__fire2, R.New(FocusEvent_87, ((V)"blur")));
#line 652 "platform"
R.CallM(old_1450, KG.k_dispatchEvent, R.New(FocusEvent_87, ((V)"focusout"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
}
#line 652 "platform"
if (R.T(el_1449))
{
#line 652 "platform"
R.CallM(el_1449, KG.k__fire2, R.New(FocusEvent_87, ((V)"focus")));
#line 652 "platform"
R.CallM(el_1449, KG.k_dispatchEvent, R.New(FocusEvent_87, ((V)"focusin"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 652 "platform"
if (((R.SEq(R.Get(el_1449, KG.k__tag), ((V)"input")) && !R.T(R.CallM(((V)R.Re("^(range|checkbox|radio|button)$", "")), KG.k_test, R.Get(el_1449, KG.k_type)))) || R.SEq(R.Get(el_1449, KG.k__tag), ((V)"textarea"))))
{
#line 652 "platform"
R.CallM(__H_1, KG.k_showKeyboard, R.Get(el_1449, KG.k_value), R.Get(el_1449, KG.k_maxLength), (R.T(_t3671 = R.Get(el_1449, KG.k_placeholder)) ? _t3671 : ((V)"")));
}
}
else
{
#line 652 "platform"
R.CallM(__H_1, KG.k_hideKeyboard);
}
#line 652 "platform"
R.Call(__touchPaint_262, V.Undef);
return V.Undef;
}));
#line 685 "platform"
__splitTop_148 = R.Ctor(R.Fn("__splitTop", 2, (V th3672, V s_1453, V sep_1454) => {
V out_1455 = default;
V d_1456 = default;
V q_1457 = default;
V st_1458 = default;
#line 685 "platform"
out_1455 = ((V)R.Arr());
#line 685 "platform"
d_1456 = ((V)0);
q_1457 = V.Null;
st_1458 = ((V)0);
#line 685 "platform"
{
V i_1459 = default;
i_1459 = ((V)0);
for (; R.Lt(i_1459, R.Get(s_1453, KG.k_length)); R.PostInc(ref i_1459, 1))
{
V c_1460 = default;
#line 685 "platform"
c_1460 = R.GetI(s_1453, i_1459);
#line 685 "platform"
if (R.T(q_1457))
{
#line 685 "platform"
if (R.SEq(c_1460, q_1457))
{
#line 685 "platform"
q_1457 = V.Null;
}
#line 685 "platform"
continue;
}
#line 685 "platform"
if ((R.SEq(c_1460, ((V)"\"")) || R.SEq(c_1460, ((V)"'"))))
{
#line 685 "platform"
q_1457 = c_1460;
#line 685 "platform"
continue;
}
#line 685 "platform"
if (R.SEq(c_1460, ((V)"(")))
{
#line 685 "platform"
R.PostInc(ref d_1456, 1);
}
else
{
#line 685 "platform"
if (R.SEq(c_1460, ((V)")")))
{
#line 685 "platform"
R.PostInc(ref d_1456, -1);
}
else
{
#line 685 "platform"
if ((R.SEq(d_1456, ((V)0)) && R.T((R.SEq(sep_1454, ((V)" ")) ? R.CallM(((V)R.Re("\\s", "")), KG.k_test, c_1460) : V.Bool(R.SEq(c_1460, sep_1454))))))
{
#line 685 "platform"
R.CallM(out_1455, KG.k_push, R.CallM(s_1453, KG.k_slice, st_1458, i_1459));
#line 685 "platform"
st_1458 = R.Add(i_1459, ((V)1));
}
}
}
}
}
#line 685 "platform"
R.CallM(out_1455, KG.k_push, R.CallM(s_1453, KG.k_slice, st_1458));
#line 685 "platform"
return (R.SEq(sep_1454, ((V)" ")) ? R.CallM(out_1455, KG.k_filter, ((V)R.Fn("", 1, (V _ath3673, V x_1461) => {
return R.Get(x_1461, KG.k_length);
}))) : R.CallM(out_1455, KG.k_map, ((V)R.Fn("", 1, (V _ath3674, V x_1462) => {
return R.CallM(x_1462, KG.k_trim);
}))));
return V.Undef;
}));
#line 686 "platform"
__stripComments_149 = R.Ctor(R.Fn("__stripComments", 1, (V th3675, V t_1463) => {
#line 686 "platform"
return R.CallM(t_1463, KG.k_replace, ((V)R.Re("\\/\\*[\\s\\S]*?\\*\\/", "g")), ((V)""));
return V.Undef;
}));
#line 687 "platform"
__parseDecls_150 = R.Ctor(R.Fn("__parseDecls", 1, (V th3676, V t_1464) => {
V out_1465 = default;
#line 687 "platform"
out_1465 = ((V)R.Arr());
#line 687 "platform"
{
foreach (V _it3677 in R.Iter(R.Call(__splitTop_148, V.Undef, R.Call(__stripComments_149, V.Undef, t_1464), ((V)";"))))
{
V part_1466 = default;
part_1466 = _it3677;
{
V i_1467 = default;
V p_1468 = default;
V v_1469 = default;
V imp_1470 = default;
V m_1471 = default;
#line 687 "platform"
i_1467 = R.CallM(part_1466, KG.k_indexOf, ((V)":"));
#line 687 "platform"
if (R.Lt(i_1467, ((V)0)))
{
#line 687 "platform"
continue;
}
#line 687 "platform"
p_1468 = R.CallM(R.CallM(part_1466, KG.k_slice, ((V)0), i_1467), KG.k_trim);
#line 687 "platform"
v_1469 = R.CallM(R.CallM(part_1466, KG.k_slice, R.Add(i_1467, ((V)1))), KG.k_trim);
#line 687 "platform"
if ((!R.T(p_1468) || !R.T(v_1469)))
{
#line 687 "platform"
continue;
}
#line 687 "platform"
if (!R.T(R.CallM(p_1468, KG.k_startsWith, ((V)"--"))))
{
#line 687 "platform"
p_1468 = R.CallM(p_1468, KG.k_toLowerCase);
}
#line 687 "platform"
imp_1470 = V.False;
#line 687 "platform"
m_1471 = R.CallM(((V)R.Re("!\\s*important\\s*$", "i")), KG.k_exec, v_1469);
#line 687 "platform"
if (R.T(m_1471))
{
#line 687 "platform"
imp_1470 = V.True;
#line 687 "platform"
v_1469 = R.CallM(R.CallM(v_1469, KG.k_slice, ((V)0), R.Get(m_1471, KG.k_index)), KG.k_trim);
}
#line 687 "platform"
R.CallM(out_1465, KG.k_push, ((V)R.Arr(p_1468, v_1469, imp_1470)));
}
}
}
#line 687 "platform"
return out_1465;
return V.Undef;
}));
#line 691 "platform"
__parseBorder_154 = R.Ctor(R.Fn("__parseBorder", 1, (V th3678, V v_1474) => {
V w_1475 = default;
V s_1476 = default;
V c_1477 = default;
#line 691 "platform"
w_1475 = ((V)"medium");
s_1476 = ((V)"none");
c_1477 = ((V)"currentcolor");
#line 691 "platform"
if ((R.SEq(v_1474, ((V)"none")) || R.SEq(v_1474, ((V)"0"))))
{
#line 691 "platform"
return ((V)R.Arr(((V)"0"), ((V)"none"), ((V)"currentcolor")));
}
#line 691 "platform"
{
foreach (V _it3679 in R.Iter(R.Call(__splitTop_148, V.Undef, v_1474, ((V)" "))))
{
V t_1478 = default;
t_1478 = _it3679;
{
V tl_1479 = default;
#line 691 "platform"
tl_1479 = R.CallM(t_1478, KG.k_toLowerCase);
#line 691 "platform"
if (R.T(R.CallM(__BSTYLES_153, KG.k_has, tl_1479)))
{
#line 691 "platform"
s_1476 = tl_1479;
}
else
{
#line 691 "platform"
if (((R.T(R.CallM(((V)R.Re("^[\\d.]", "")), KG.k_test, t_1478)) || R.T(R.CallM(((V)R.Re("^(thin|medium|thick)$", "")), KG.k_test, tl_1479))) || R.T(R.CallM(((V)R.Re("^calc\\(", "")), KG.k_test, tl_1479))))
{
#line 691 "platform"
w_1475 = t_1478;
}
else
{
#line 691 "platform"
c_1477 = t_1478;
}
}
}
}
}
#line 691 "platform"
return ((V)R.Arr(w_1475, s_1476, c_1477));
return V.Undef;
}));
#line 692 "platform"
__expandShorthand_155 = R.Ctor(R.Fn("__expandShorthand", 2, (V th3680, V n_1480, V v_1481) => {
V _t3684 = default, _t3686 = default, _t3687 = default, _t3688 = default, _t3690 = default, _t3692 = default, _t3693 = default, _t3694 = default, _t3702 = default, _t3703 = default, _t3704 = default, _t3705 = default;
#line 693 "platform"
if ((R.Ge(R.CallM(v_1481, KG.k_indexOf, ((V)"var(")), ((V)0)) && R.T(R.CallM(__SHORTHANDS_156, KG.k_has, n_1480))))
{
#line 693 "platform"
return ((V)R.Arr(((V)R.Arr(n_1480, v_1481))));
}
#line 694 "platform"
{
V _sd3681 = n_1480; int _sw3681 = -1;
if (R.SEq(_sd3681, ((V)"margin"))) _sw3681 = 0;
else if (R.SEq(_sd3681, ((V)"padding"))) _sw3681 = 1;
else if (R.SEq(_sd3681, ((V)"inset"))) _sw3681 = 2;
else if (R.SEq(_sd3681, ((V)"border"))) _sw3681 = 3;
else if (R.SEq(_sd3681, ((V)"border-top"))) _sw3681 = 4;
else if (R.SEq(_sd3681, ((V)"border-right"))) _sw3681 = 5;
else if (R.SEq(_sd3681, ((V)"border-bottom"))) _sw3681 = 6;
else if (R.SEq(_sd3681, ((V)"border-left"))) _sw3681 = 7;
else if (R.SEq(_sd3681, ((V)"border-width"))) _sw3681 = 8;
else if (R.SEq(_sd3681, ((V)"border-style"))) _sw3681 = 9;
else if (R.SEq(_sd3681, ((V)"border-color"))) _sw3681 = 10;
else if (R.SEq(_sd3681, ((V)"border-radius"))) _sw3681 = 11;
else if (R.SEq(_sd3681, ((V)"background"))) _sw3681 = 12;
else if (R.SEq(_sd3681, ((V)"font"))) _sw3681 = 13;
else if (R.SEq(_sd3681, ((V)"flex"))) _sw3681 = 14;
else if (R.SEq(_sd3681, ((V)"gap"))) _sw3681 = 15;
else if (R.SEq(_sd3681, ((V)"grid-gap"))) _sw3681 = 16;
else if (R.SEq(_sd3681, ((V)"overflow"))) _sw3681 = 17;
else if (R.SEq(_sd3681, ((V)"place-items"))) _sw3681 = 18;
else if (R.SEq(_sd3681, ((V)"place-content"))) _sw3681 = 19;
else if (R.SEq(_sd3681, ((V)"word-wrap"))) _sw3681 = 20;
else if (R.SEq(_sd3681, ((V)"list-style"))) _sw3681 = 21;
else if (R.SEq(_sd3681, ((V)"outline"))) _sw3681 = 22;
else if (R.SEq(_sd3681, ((V)"text-decoration"))) _sw3681 = 23;
else if (R.SEq(_sd3681, ((V)"flex-flow"))) _sw3681 = 24;
else if (R.SEq(_sd3681, ((V)"-webkit-user-select"))) _sw3681 = 25;
switch (_sw3681)
{
case 0:
{
}
goto case 1;
case 1:
{
#line 695 "platform"
{
V b_1482 = default;
#line 695 "platform"
b_1482 = R.Call(__BOX4_151, V.Undef, v_1481);
#line 695 "platform"
return R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 2, (V _ath3682, V s_1483, V i_1484) => {
return ((V)R.Arr(R.Add(R.Add(n_1480, ((V)"-")), s_1483), R.GetI(b_1482, i_1484)));
})));
}
}
goto case 2;
case 2:
{
#line 696 "platform"
{
V b_1485 = default;
#line 696 "platform"
b_1485 = R.Call(__BOX4_151, V.Undef, v_1481);
#line 696 "platform"
return R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 2, (V _ath3683, V s_1486, V i_1487) => {
return ((V)R.Arr(s_1486, R.GetI(b_1485, i_1487)));
})));
}
}
goto case 3;
case 3:
{
#line 697 "platform"
{
V w_1488 = default;
V s_1489 = default;
V c_1490 = default;
V o_1491 = default;
#line 697 "platform"
_t3684 = R.Call(__parseBorder_154, V.Undef, v_1481);
var _a3685 = R.ToArr(_t3684);
_t3686 = _a3685.At(0);
w_1488 = _t3686;
_t3687 = _a3685.At(1);
s_1489 = _t3687;
_t3688 = _a3685.At(2);
c_1490 = _t3688;
#line 697 "platform"
o_1491 = ((V)R.Arr());
#line 697 "platform"
{
foreach (V _it3689 in R.Iter(__SIDES_152))
{
V sd_1492 = default;
sd_1492 = _it3689;
{
#line 697 "platform"
R.CallM(o_1491, KG.k_push, ((V)R.Arr(R.Add(R.Add(((V)"border-"), sd_1492), ((V)"-width")), w_1488)), ((V)R.Arr(R.Add(R.Add(((V)"border-"), sd_1492), ((V)"-style")), s_1489)), ((V)R.Arr(R.Add(R.Add(((V)"border-"), sd_1492), ((V)"-color")), c_1490)));
}
}
}
#line 697 "platform"
return o_1491;
}
}
goto case 4;
case 4:
{
}
goto case 5;
case 5:
{
}
goto case 6;
case 6:
{
}
goto case 7;
case 7:
{
#line 698 "platform"
{
V w_1493 = default;
V s_1494 = default;
V c_1495 = default;
#line 698 "platform"
_t3690 = R.Call(__parseBorder_154, V.Undef, v_1481);
var _a3691 = R.ToArr(_t3690);
_t3692 = _a3691.At(0);
w_1493 = _t3692;
_t3693 = _a3691.At(1);
s_1494 = _t3693;
_t3694 = _a3691.At(2);
c_1495 = _t3694;
#line 698 "platform"
return ((V)R.Arr(((V)R.Arr(R.Add(n_1480, ((V)"-width")), w_1493)), ((V)R.Arr(R.Add(n_1480, ((V)"-style")), s_1494)), ((V)R.Arr(R.Add(n_1480, ((V)"-color")), c_1495))));
}
}
goto case 8;
case 8:
{
}
goto case 9;
case 9:
{
}
goto case 10;
case 10:
{
#line 699 "platform"
{
V b_1496 = default;
V k_1497 = default;
#line 699 "platform"
b_1496 = R.Call(__BOX4_151, V.Undef, v_1481);
#line 699 "platform"
k_1497 = R.GetI(R.CallM(n_1480, KG.k_split, ((V)"-")), ((V)1));
#line 699 "platform"
return R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 2, (V _ath3695, V s_1498, V i_1499) => {
return ((V)R.Arr(R.Add(R.Add(R.Add(((V)"border-"), s_1498), ((V)"-")), k_1497), R.GetI(b_1496, i_1499)));
})));
}
}
goto case 11;
case 11:
{
#line 700 "platform"
{
V sl_1500 = default;
V h_1501 = default;
V vv_1502 = default;
#line 700 "platform"
sl_1500 = R.CallM(v_1481, KG.k_split, ((V)"/"));
#line 700 "platform"
h_1501 = R.Call(__BOX4_151, V.Undef, R.CallM(R.GetI(sl_1500, ((V)0)), KG.k_trim));
#line 700 "platform"
vv_1502 = (R.T(R.GetI(sl_1500, ((V)1))) ? R.Call(__BOX4_151, V.Undef, R.CallM(R.GetI(sl_1500, ((V)1)), KG.k_trim)) : h_1501);
#line 700 "platform"
return R.CallM(((V)R.Arr(((V)"top-left"), ((V)"top-right"), ((V)"bottom-right"), ((V)"bottom-left"))), KG.k_map, ((V)R.Fn("", 2, (V _ath3696, V c_1503, V i_1504) => {
return ((V)R.Arr(R.Add(R.Add(((V)"border-"), c_1503), ((V)"-radius")), (R.SEq(R.GetI(h_1501, i_1504), R.GetI(vv_1502, i_1504)) ? R.GetI(h_1501, i_1504) : R.Add(R.Add(R.GetI(h_1501, i_1504), ((V)" ")), R.GetI(vv_1502, i_1504)))));
})));
}
}
goto case 12;
case 12:
{
#line 701 "platform"
{
V layers_1505 = default;
V color_1506 = default;
V imgs_1507 = default;
V size_1508 = default;
V pos_1509 = default;
V rep_1510 = default;
#line 701 "platform"
if (R.SEq(v_1481, ((V)"none")))
{
#line 701 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"background-color"), ((V)"transparent"))), ((V)R.Arr(((V)"background-image"), ((V)"none")))));
}
#line 701 "platform"
layers_1505 = R.Call(__splitTop_148, V.Undef, v_1481, ((V)","));
#line 701 "platform"
color_1506 = ((V)"transparent");
#line 701 "platform"
imgs_1507 = ((V)R.Arr());
#line 701 "platform"
size_1508 = ((V)"auto");
pos_1509 = ((V)"0% 0%");
rep_1510 = ((V)"repeat");
#line 702 "platform"
R.CallM(layers_1505, KG.k_forEach, ((V)R.Fn("", 2, (V _ath3697, V L_1511, V li_1512) => {
V _t3699 = default;
V img_1513 = default;
#line 702 "platform"
img_1513 = V.Null;
#line 702 "platform"
{
foreach (V _it3698 in R.Iter(R.Call(__splitTop_148, V.Undef, L_1511, ((V)" "))))
{
V t_1514 = default;
t_1514 = _it3698;
{
#line 702 "platform"
if ((R.T(R.CallM(((V)R.Re("^(linear|radial|conic|repeating-linear|repeating-radial)-gradient\\(", "i")), KG.k_test, t_1514)) || R.T(R.CallM(((V)R.Re("^url\\(", "i")), KG.k_test, t_1514))))
{
#line 702 "platform"
img_1513 = t_1514;
}
else
{
#line 702 "platform"
if (R.SEq(t_1514, ((V)"none")))
{
}
else
{
#line 702 "platform"
if (R.T(R.CallM(((V)R.Re("^(no-repeat|repeat|repeat-x|repeat-y)$", "")), KG.k_test, t_1514)))
{
#line 702 "platform"
rep_1510 = t_1514;
}
else
{
#line 702 "platform"
if ((R.SEq(li_1512, R.Sub(R.Get(layers_1505, KG.k_length), ((V)1))) && R.T(R.Call(__parseColor_38, V.Undef, t_1514))))
{
#line 702 "platform"
color_1506 = t_1514;
}
}
}
}
}
}
}
#line 702 "platform"
R.CallM(imgs_1507, KG.k_push, (R.T(_t3699 = img_1513) ? _t3699 : ((V)"none")));
return V.Undef;
})));
#line 703 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"background-color"), color_1506)), ((V)R.Arr(((V)"background-image"), (R.T(R.CallM(imgs_1507, KG.k_every, ((V)R.Fn("", 1, (V _ath3700, V x_1515) => {
return V.Bool(R.SEq(x_1515, ((V)"none")));
})))) ? ((V)"none") : R.CallM(imgs_1507, KG.k_join, ((V)", "))))), ((V)R.Arr(((V)"background-repeat"), rep_1510)), ((V)R.Arr(((V)"background-size"), size_1508)), ((V)R.Arr(((V)"background-position"), pos_1509))));
}
}
goto case 13;
case 13:
{
#line 704 "platform"
{
#line 704 "platform"
return R.Call(__expandFont_157, V.Undef, v_1481);
}
}
goto case 14;
case 14:
{
#line 705 "platform"
{
V p_1516 = default;
V g_1517 = default;
V s_1518 = default;
V b_1519 = default;
V nums_1520 = default;
#line 705 "platform"
if (R.SEq(v_1481, ((V)"none")))
{
#line 705 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"flex-grow"), ((V)"0"))), ((V)R.Arr(((V)"flex-shrink"), ((V)"0"))), ((V)R.Arr(((V)"flex-basis"), ((V)"auto")))));
}
#line 705 "platform"
if (R.SEq(v_1481, ((V)"auto")))
{
#line 705 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"flex-grow"), ((V)"1"))), ((V)R.Arr(((V)"flex-shrink"), ((V)"1"))), ((V)R.Arr(((V)"flex-basis"), ((V)"auto")))));
}
#line 705 "platform"
if (R.SEq(v_1481, ((V)"initial")))
{
#line 705 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"flex-grow"), ((V)"0"))), ((V)R.Arr(((V)"flex-shrink"), ((V)"1"))), ((V)R.Arr(((V)"flex-basis"), ((V)"auto")))));
}
#line 706 "platform"
p_1516 = R.Call(__splitTop_148, V.Undef, v_1481, ((V)" "));
#line 706 "platform"
g_1517 = ((V)"0");
s_1518 = ((V)"1");
b_1519 = ((V)"0%");
#line 706 "platform"
nums_1520 = ((V)R.Arr());
#line 706 "platform"
{
foreach (V _it3701 in R.Iter(p_1516))
{
V t_1521 = default;
t_1521 = _it3701;
{
#line 706 "platform"
if (R.T(R.CallM(((V)R.Re("^[\\d.]+$", "")), KG.k_test, t_1521)))
{
#line 706 "platform"
R.CallM(nums_1520, KG.k_push, t_1521);
}
else
{
#line 706 "platform"
b_1519 = t_1521;
}
}
}
}
#line 706 "platform"
if (!(R.GetI(nums_1520, ((V)0))).IsUndef)
{
#line 706 "platform"
g_1517 = R.GetI(nums_1520, ((V)0));
}
#line 706 "platform"
if (!(R.GetI(nums_1520, ((V)1))).IsUndef)
{
#line 706 "platform"
s_1518 = R.GetI(nums_1520, ((V)1));
}
#line 706 "platform"
if ((R.SEq(R.Get(p_1516, KG.k_length), ((V)1)) && R.SEq(R.Get(nums_1520, KG.k_length), ((V)0))))
{
#line 706 "platform"
g_1517 = ((V)"1");
#line 706 "platform"
s_1518 = ((V)"1");
#line 706 "platform"
b_1519 = R.GetI(p_1516, ((V)0));
}
#line 706 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"flex-grow"), g_1517)), ((V)R.Arr(((V)"flex-shrink"), s_1518)), ((V)R.Arr(((V)"flex-basis"), b_1519))));
}
}
goto case 15;
case 15:
{
}
goto case 16;
case 16:
{
#line 707 "platform"
{
V p_1522 = default;
#line 707 "platform"
p_1522 = R.Call(__splitTop_148, V.Undef, v_1481, ((V)" "));
#line 707 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"row-gap"), R.GetI(p_1522, ((V)0)))), ((V)R.Arr(((V)"column-gap"), (R.T(_t3702 = R.GetI(p_1522, ((V)1))) ? _t3702 : R.GetI(p_1522, ((V)0)))))));
}
}
goto case 17;
case 17:
{
#line 708 "platform"
{
V p_1523 = default;
#line 708 "platform"
p_1523 = R.Call(__splitTop_148, V.Undef, v_1481, ((V)" "));
#line 708 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"overflow-x"), R.GetI(p_1523, ((V)0)))), ((V)R.Arr(((V)"overflow-y"), (R.T(_t3703 = R.GetI(p_1523, ((V)1))) ? _t3703 : R.GetI(p_1523, ((V)0)))))));
}
}
goto case 18;
case 18:
{
#line 709 "platform"
{
V p_1524 = default;
#line 709 "platform"
p_1524 = R.Call(__splitTop_148, V.Undef, v_1481, ((V)" "));
#line 709 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"align-items"), R.GetI(p_1524, ((V)0)))), ((V)R.Arr(((V)"justify-items"), (R.T(_t3704 = R.GetI(p_1524, ((V)1))) ? _t3704 : R.GetI(p_1524, ((V)0)))))));
}
}
goto case 19;
case 19:
{
#line 710 "platform"
{
V p_1525 = default;
#line 710 "platform"
p_1525 = R.Call(__splitTop_148, V.Undef, v_1481, ((V)" "));
#line 710 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"align-content"), R.GetI(p_1525, ((V)0)))), ((V)R.Arr(((V)"justify-content"), (R.T(_t3705 = R.GetI(p_1525, ((V)1))) ? _t3705 : R.GetI(p_1525, ((V)0)))))));
}
}
goto case 20;
case 20:
{
#line 711 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"overflow-wrap"), v_1481))));
}
goto case 21;
case 21:
{
#line 712 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"list-style-type"), v_1481))));
}
goto case 22;
case 22:
{
#line 713 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"outline"), v_1481))));
}
goto case 23;
case 23:
{
#line 714 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"text-decoration"), v_1481))));
}
goto case 24;
case 24:
{
#line 715 "platform"
{
V p_1526 = default;
V o_1527 = default;
#line 715 "platform"
p_1526 = R.Call(__splitTop_148, V.Undef, v_1481, ((V)" "));
#line 715 "platform"
o_1527 = ((V)R.Arr());
#line 715 "platform"
{
foreach (V _it3706 in R.Iter(p_1526))
{
V t_1528 = default;
t_1528 = _it3706;
{
#line 715 "platform"
if (R.T(R.CallM(((V)R.Re("wrap", "")), KG.k_test, t_1528)))
{
#line 715 "platform"
R.CallM(o_1527, KG.k_push, ((V)R.Arr(((V)"flex-wrap"), t_1528)));
}
else
{
#line 715 "platform"
R.CallM(o_1527, KG.k_push, ((V)R.Arr(((V)"flex-direction"), t_1528)));
}
}
}
}
#line 715 "platform"
return o_1527;
}
}
goto case 25;
case 25:
{
#line 716 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"user-select"), v_1481))));
}
break;
}
}
#line 718 "platform"
return ((V)R.Arr(((V)R.Arr(n_1480, v_1481))));
return V.Undef;
}));
#line 720 "platform"
__expandFont_157 = R.Ctor(R.Fn("__expandFont", 1, (V th3707, V v_1529) => {
V _t3708 = default;
V o_1530 = default;
V parts_1531 = default;
V i_1532 = default;
#line 720 "platform"
o_1530 = ((V)JsObject.New().P(KG.k102_font_u2dstyle, ((V)"normal")).P(KG.k103_font_u2dweight, ((V)"normal")).P(KG.k104_font_u2dvariant, ((V)"normal")).P(KG.k105_line_u2dheight, ((V)"normal")));
#line 720 "platform"
parts_1531 = R.Call(__splitTop_148, V.Undef, v_1529, ((V)" "));
#line 720 "platform"
i_1532 = ((V)0);
#line 721 "platform"
{
for (; R.Lt(i_1532, R.Get(parts_1531, KG.k_length)); R.PostInc(ref i_1532, 1))
{
V t_1533 = default;
#line 721 "platform"
t_1533 = R.CallM(R.GetI(parts_1531, i_1532), KG.k_toLowerCase);
#line 721 "platform"
if ((R.SEq(t_1533, ((V)"italic")) || R.SEq(t_1533, ((V)"oblique"))))
{
#line 721 "platform"
R.Set(o_1530, KG.k102_font_u2dstyle, t_1533);
}
else
{
#line 721 "platform"
if ((((R.SEq(t_1533, ((V)"bold")) || R.SEq(t_1533, ((V)"bolder"))) || R.SEq(t_1533, ((V)"lighter"))) || R.T(R.CallM(((V)R.Re("^[1-9]00$", "")), KG.k_test, t_1533))))
{
#line 721 "platform"
R.Set(o_1530, KG.k103_font_u2dweight, t_1533);
}
else
{
#line 721 "platform"
if (R.SEq(t_1533, ((V)"normal")))
{
}
else
{
#line 721 "platform"
if (R.SEq(t_1533, ((V)"small-caps")))
{
#line 721 "platform"
R.Set(o_1530, KG.k104_font_u2dvariant, t_1533);
}
else
{
#line 721 "platform"
break;
}
}
}
}
}
}
#line 722 "platform"
if (R.Lt(i_1532, R.Get(parts_1531, KG.k_length)))
{
V sz_1534 = default;
V sl_1535 = default;
#line 722 "platform"
sz_1534 = R.GetI(parts_1531, i_1532);
#line 722 "platform"
sl_1535 = R.CallM(sz_1534, KG.k_indexOf, ((V)"/"));
#line 722 "platform"
if (R.Ge(sl_1535, ((V)0)))
{
#line 722 "platform"
R.Set(o_1530, KG.k105_line_u2dheight, R.CallM(sz_1534, KG.k_slice, R.Add(sl_1535, ((V)1))));
#line 722 "platform"
sz_1534 = R.CallM(sz_1534, KG.k_slice, ((V)0), sl_1535);
}
else
{
#line 722 "platform"
if (R.SEq(R.GetI(parts_1531, R.Add(i_1532, ((V)1))), ((V)"/")))
{
#line 722 "platform"
R.Set(o_1530, KG.k105_line_u2dheight, R.GetI(parts_1531, R.Add(i_1532, ((V)2))));
#line 722 "platform"
i_1532 = R.Add(i_1532, ((V)2));
}
else
{
#line 722 "platform"
if ((R.T(R.GetI(parts_1531, R.Add(i_1532, ((V)1)))) && R.SEq(R.GetI(R.GetI(parts_1531, R.Add(i_1532, ((V)1))), ((V)0)), ((V)"/"))))
{
#line 722 "platform"
R.Set(o_1530, KG.k105_line_u2dheight, R.CallM(R.GetI(parts_1531, R.Add(i_1532, ((V)1))), KG.k_slice, ((V)1)));
#line 722 "platform"
R.PostInc(ref i_1532, 1);
}
}
}
#line 722 "platform"
R.Set(o_1530, KG.k106_font_u2dsize, sz_1534);
#line 722 "platform"
R.Set(o_1530, KG.k107_font_u2dfamily, (R.T(_t3708 = R.CallM(R.CallM(parts_1531, KG.k_slice, R.Add(i_1532, ((V)1))), KG.k_join, ((V)" "))) ? _t3708 : ((V)"sans-serif")));
}
#line 723 "platform"
return R.CallM(GL.c_Object.Get(), KG.k_entries, o_1530);
return V.Undef;
}));
#line 724 "platform"
__shorthandGet_158 = R.Ctor(R.Fn("__shorthandGet", 2, (V th3709, V map_1536, V n_1537) => {
V _t3715 = default, _t3716 = default;
V g_1538 = default;
#line 725 "platform"
g_1538 = ((V)R.Fn("g", 1, (V _ath3710, V k_1539) => {
V o_1540 = default;
#line 725 "platform"
o_1540 = R.CallM(map_1536, KG.k_get, k_1539);
#line 725 "platform"
return (R.T(o_1540) ? R.Get(o_1540, KG.k_v) : V.Null);
return V.Undef;
}));
#line 726 "platform"
if ((R.SEq(n_1537, ((V)"margin")) || R.SEq(n_1537, ((V)"padding"))))
{
V a_1541 = default;
#line 726 "platform"
a_1541 = R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 1, (V _ath3711, V s_1542) => {
return R.Call(g_1538, V.Undef, R.Add(R.Add(n_1537, ((V)"-")), s_1542));
})));
#line 726 "platform"
if (R.T(R.CallM(a_1541, KG.k_some, ((V)R.Fn("", 1, (V _ath3712, V x_1543) => {
return V.Bool((x_1543).IsNull);
})))))
{
#line 726 "platform"
return ((V)"");
}
#line 726 "platform"
return (((R.SEq(R.GetI(a_1541, ((V)0)), R.GetI(a_1541, ((V)1))) && R.SEq(R.GetI(a_1541, ((V)1)), R.GetI(a_1541, ((V)2)))) && R.SEq(R.GetI(a_1541, ((V)2)), R.GetI(a_1541, ((V)3)))) ? R.GetI(a_1541, ((V)0)) : R.CallM(a_1541, KG.k_join, ((V)" ")));
}
#line 727 "platform"
if (R.SEq(n_1537, ((V)"inset")))
{
V a_1544 = default;
#line 727 "platform"
a_1544 = R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 1, (V _ath3713, V s_1545) => {
return R.Call(g_1538, V.Undef, s_1545);
})));
#line 727 "platform"
if (R.T(R.CallM(a_1544, KG.k_some, ((V)R.Fn("", 1, (V _ath3714, V x_1546) => {
return V.Bool((x_1546).IsNull);
})))))
{
#line 727 "platform"
return ((V)"");
}
#line 727 "platform"
return (((R.SEq(R.GetI(a_1544, ((V)0)), R.GetI(a_1544, ((V)1))) && R.SEq(R.GetI(a_1544, ((V)1)), R.GetI(a_1544, ((V)2)))) && R.SEq(R.GetI(a_1544, ((V)2)), R.GetI(a_1544, ((V)3)))) ? R.GetI(a_1544, ((V)0)) : R.CallM(a_1544, KG.k_join, ((V)" ")));
}
#line 728 "platform"
if (R.SEq(n_1537, ((V)"background")))
{
V c_1547 = default;
V i_1548 = default;
#line 728 "platform"
c_1547 = R.Call(g_1538, V.Undef, ((V)"background-color"));
i_1548 = R.Call(g_1538, V.Undef, ((V)"background-image"));
#line 728 "platform"
if (((c_1547).IsNull && (i_1548).IsNull))
{
#line 728 "platform"
return ((V)"");
}
#line 728 "platform"
return R.Add(((R.T(i_1548) && R.SNe(i_1548, ((V)"none"))) ? R.Add(i_1548, ((V)" ")) : ((V)"")), (R.T(_t3715 = c_1547) ? _t3715 : ((V)"")));
}
#line 729 "platform"
if (R.SEq(n_1537, ((V)"flex")))
{
V a_1549 = default;
V b_1550 = default;
V c_1551 = default;
#line 729 "platform"
a_1549 = R.Call(g_1538, V.Undef, ((V)"flex-grow"));
b_1550 = R.Call(g_1538, V.Undef, ((V)"flex-shrink"));
c_1551 = R.Call(g_1538, V.Undef, ((V)"flex-basis"));
#line 729 "platform"
if ((a_1549).IsNull)
{
#line 729 "platform"
return ((V)"");
}
#line 729 "platform"
return R.Add(R.Add(R.Add(R.Add(a_1549, ((V)" ")), b_1550), ((V)" ")), c_1551);
}
#line 730 "platform"
if (R.SEq(n_1537, ((V)"gap")))
{
V a_1552 = default;
V b_1553 = default;
#line 730 "platform"
a_1552 = R.Call(g_1538, V.Undef, ((V)"row-gap"));
b_1553 = R.Call(g_1538, V.Undef, ((V)"column-gap"));
#line 730 "platform"
if ((a_1552).IsNull)
{
#line 730 "platform"
return ((V)"");
}
#line 730 "platform"
return (R.SEq(a_1552, b_1553) ? a_1552 : R.Add(R.Add(a_1552, ((V)" ")), b_1553));
}
#line 731 "platform"
if (R.SEq(n_1537, ((V)"overflow")))
{
V a_1554 = default;
V b_1555 = default;
#line 731 "platform"
a_1554 = R.Call(g_1538, V.Undef, ((V)"overflow-x"));
b_1555 = R.Call(g_1538, V.Undef, ((V)"overflow-y"));
#line 731 "platform"
if ((a_1554).IsNull)
{
#line 731 "platform"
return ((V)"");
}
#line 731 "platform"
return (R.SEq(a_1554, b_1555) ? a_1554 : R.Add(R.Add(a_1554, ((V)" ")), b_1555));
}
#line 732 "platform"
if (R.SEq(n_1537, ((V)"border-radius")))
{
V a_1556 = default;
#line 732 "platform"
a_1556 = R.Call(g_1538, V.Undef, ((V)"border-top-left-radius"));
#line 732 "platform"
return (R.T(_t3716 = a_1556) ? _t3716 : ((V)""));
}
#line 733 "platform"
if (R.SEq(n_1537, ((V)"border")))
{
V w_1557 = default;
V s_1558 = default;
V c_1559 = default;
#line 733 "platform"
w_1557 = R.Call(g_1538, V.Undef, ((V)"border-top-width"));
s_1558 = R.Call(g_1538, V.Undef, ((V)"border-top-style"));
c_1559 = R.Call(g_1538, V.Undef, ((V)"border-top-color"));
#line 733 "platform"
if ((w_1557).IsNull)
{
#line 733 "platform"
return ((V)"");
}
#line 733 "platform"
return R.Add(R.Add(R.Add(R.Add(w_1557, ((V)" ")), s_1558), ((V)" ")), c_1559);
}
#line 734 "platform"
return ((V)"");
return V.Undef;
}));
#line 736 "platform"
__parseSheet_159 = R.Ctor(R.Fn("__parseSheet", 2, (V th3717, V text_1560, V origin_1561) => {
V out_1562 = default;
V i_1563 = default;
V n_1564 = default;
V block_1565 = default;
V parseRules_1566 = default;
#line 737 "platform"
block_1565 = R.Ctor(R.Fn("block", 1, (V th3718, V start_1567) => {
V d_1568 = default;
V q_1569 = default;
#line 737 "platform"
d_1568 = ((V)0);
q_1569 = V.Null;
#line 737 "platform"
{
V j_1570 = default;
j_1570 = start_1567;
for (; R.Lt(j_1570, n_1564); R.PostInc(ref j_1570, 1))
{
V c_1571 = default;
#line 737 "platform"
c_1571 = R.GetI(text_1560, j_1570);
#line 737 "platform"
if (R.T(q_1569))
{
#line 737 "platform"
if ((R.SEq(c_1571, q_1569) && R.SNe(R.GetI(text_1560, R.Sub(j_1570, ((V)1))), ((V)"\\"))))
{
#line 737 "platform"
q_1569 = V.Null;
}
#line 737 "platform"
continue;
}
#line 737 "platform"
if ((R.SEq(c_1571, ((V)"\"")) || R.SEq(c_1571, ((V)"'"))))
{
#line 737 "platform"
q_1569 = c_1571;
#line 737 "platform"
continue;
}
#line 737 "platform"
if (R.SEq(c_1571, ((V)"{")))
{
#line 737 "platform"
R.PostInc(ref d_1568, 1);
}
else
{
#line 737 "platform"
if (R.SEq(c_1571, ((V)"}")))
{
#line 737 "platform"
R.PostInc(ref d_1568, -1);
#line 737 "platform"
if (R.SEq(d_1568, ((V)0)))
{
#line 737 "platform"
return j_1570;
}
}
}
}
}
#line 737 "platform"
return n_1564;
return V.Undef;
}));
#line 738 "platform"
parseRules_1566 = R.Ctor(R.Fn("parseRules", 3, (V th3719, V t_1572, V media_1573, V arr_1574) => {
V _t3723 = default, _t3724 = default, _t3729 = default, _t3730 = default, _t3731 = default, _t3734 = default;
V k_1575 = default;
V L_1576 = default;
#line 738 "platform"
k_1575 = ((V)0);
#line 738 "platform"
L_1576 = R.Get(t_1572, KG.k_length);
#line 738 "platform"
while (R.Lt(k_1575, L_1576))
{
V ob_1577 = default;
V pre_1578 = default;
V d_1579 = default;
V j_1580 = default;
V q_1581 = default;
V body_1582 = default;
V sel_1583 = default;
V decls_1584 = default;
#line 738 "platform"
ob_1577 = R.CallM(t_1572, KG.k_indexOf, ((V)"{"), k_1575);
#line 738 "platform"
if (R.Lt(ob_1577, ((V)0)))
{
#line 738 "platform"
break;
}
#line 738 "platform"
pre_1578 = R.CallM(R.CallM(t_1572, KG.k_slice, k_1575, ob_1577), KG.k_trim);
#line 738 "platform"
d_1579 = ((V)0);
j_1580 = ob_1577;
q_1581 = V.Null;
#line 738 "platform"
{
for (; R.Lt(j_1580, L_1576); R.PostInc(ref j_1580, 1))
{
V c_1585 = default;
#line 738 "platform"
c_1585 = R.GetI(t_1572, j_1580);
#line 738 "platform"
if (R.T(q_1581))
{
#line 738 "platform"
if (R.SEq(c_1585, q_1581))
{
#line 738 "platform"
q_1581 = V.Null;
}
#line 738 "platform"
continue;
}
#line 738 "platform"
if ((R.SEq(c_1585, ((V)"\"")) || R.SEq(c_1585, ((V)"'"))))
{
#line 738 "platform"
q_1581 = c_1585;
#line 738 "platform"
continue;
}
#line 738 "platform"
if (R.SEq(c_1585, ((V)"{")))
{
#line 738 "platform"
R.PostInc(ref d_1579, 1);
}
else
{
#line 738 "platform"
if (R.SEq(c_1585, ((V)"}")))
{
#line 738 "platform"
R.PostInc(ref d_1579, -1);
#line 738 "platform"
if (R.SEq(d_1579, ((V)0)))
{
#line 738 "platform"
break;
}
}
}
}
}
#line 739 "platform"
body_1582 = R.CallM(t_1572, KG.k_slice, R.Add(ob_1577, ((V)1)), j_1580);
#line 739 "platform"
k_1575 = R.Add(j_1580, ((V)1));
#line 740 "platform"
if (R.T(R.CallM(pre_1578, KG.k_startsWith, ((V)"@media"))))
{
#line 740 "platform"
R.Call(parseRules_1566, V.Undef, body_1582, R.Add((R.T(media_1573) ? R.Add(media_1573, ((V)" and ")) : ((V)"")), R.CallM(R.CallM(pre_1578, KG.k_slice, ((V)6)), KG.k_trim)), arr_1574);
#line 740 "platform"
continue;
}
#line 741 "platform"
if (R.T(R.CallM(pre_1578, KG.k_startsWith, ((V)"@supports"))))
{
#line 741 "platform"
R.Call(parseRules_1566, V.Undef, body_1582, media_1573, arr_1574);
#line 741 "platform"
continue;
}
#line 742 "platform"
if (R.T(R.CallM(((V)R.Re("^@(-webkit-)?keyframes", "")), KG.k_test, pre_1578)))
{
V name_1586 = default;
V frames_1587 = default;
V kk_1588 = default;
#line 742 "platform"
name_1586 = R.CallM(R.CallM(pre_1578, KG.k_replace, ((V)R.Re("^@(-webkit-)?keyframes", "")), ((V)"")), KG.k_trim);
#line 742 "platform"
frames_1587 = ((V)R.Arr());
#line 742 "platform"
kk_1588 = ((V)0);
#line 742 "platform"
while (R.Lt(kk_1588, R.Get(body_1582, KG.k_length)))
{
V o2_1589 = default;
V c2_1590 = default;
V sel_1591 = default;
V decl_1592 = default;
V offs_1593 = default;
V ds_1594 = default;
#line 742 "platform"
o2_1589 = R.CallM(body_1582, KG.k_indexOf, ((V)"{"), kk_1588);
#line 742 "platform"
if (R.Lt(o2_1589, ((V)0)))
{
#line 742 "platform"
break;
}
#line 742 "platform"
c2_1590 = R.CallM(body_1582, KG.k_indexOf, ((V)"}"), o2_1589);
#line 742 "platform"
sel_1591 = R.CallM(R.CallM(body_1582, KG.k_slice, kk_1588, o2_1589), KG.k_trim);
#line 742 "platform"
decl_1592 = R.CallM(body_1582, KG.k_slice, R.Add(o2_1589, ((V)1)), c2_1590);
#line 742 "platform"
kk_1588 = R.Add(c2_1590, ((V)1));
#line 742 "platform"
offs_1593 = R.CallM(R.CallM(sel_1591, KG.k_split, ((V)",")), KG.k_map, ((V)R.Fn("", 1, (V _ath3720, V s_1595) => {
#line 742 "platform"
s_1595 = R.CallM(s_1595, KG.k_trim);
#line 742 "platform"
return (R.SEq(s_1595, ((V)"from")) ? ((V)0) : (R.SEq(s_1595, ((V)"to")) ? ((V)1) : R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, s_1595), ((V)100))));
return V.Undef;
})));
#line 742 "platform"
ds_1594 = ((V)R.Arr());
#line 742 "platform"
{
foreach (V _it3721 in R.Iter(R.Call(__parseDecls_150, V.Undef, decl_1592)))
{
V p_1596 = default;
V v_1597 = default;
var _a3722 = R.ToArr(_it3721);
_t3723 = _a3722.At(0);
p_1596 = _t3723;
_t3724 = _a3722.At(1);
v_1597 = _t3724;
{
#line 742 "platform"
{
foreach (V _it3725 in R.Iter(R.Call(__expandShorthand_155, V.Undef, p_1596, v_1597)))
{
V e_1598 = default;
e_1598 = _it3725;
{
#line 742 "platform"
R.CallM(ds_1594, KG.k_push, e_1598);
}
}
}
}
}
}
#line 742 "platform"
R.CallM(frames_1587, KG.k_push, ((V)JsObject.New().P(KG.k_offs, offs_1593).P(KG.k_ds, ds_1594)));
}
#line 742 "platform"
R.SetI(R.Get(out_1562, KG.k_kf), name_1586, frames_1587);
#line 742 "platform"
continue;
}
#line 743 "platform"
if (R.T(R.CallM(pre_1578, KG.k_startsWith, ((V)"@"))))
{
#line 743 "platform"
continue;
}
#line 744 "platform"
sel_1583 = V.Undef;
#line 744 "platform"
try
{
#line 744 "platform"
sel_1583 = R.Call(__selCompile_132, V.Undef, pre_1578);
}
catch (Exception _ex3726)
{
V e_1599 = R.Caught(_ex3726);
#line 744 "platform"
continue;
}
#line 745 "platform"
decls_1584 = ((V)R.Arr());
#line 745 "platform"
{
foreach (V _it3727 in R.Iter(R.Call(__parseDecls_150, V.Undef, body_1582)))
{
V p_1600 = default;
V v_1601 = default;
V imp_1602 = default;
var _a3728 = R.ToArr(_it3727);
_t3729 = _a3728.At(0);
p_1600 = _t3729;
_t3730 = _a3728.At(1);
v_1601 = _t3730;
_t3731 = _a3728.At(2);
imp_1602 = _t3731;
{
#line 745 "platform"
{
foreach (V _it3732 in R.Iter(R.Call(__expandShorthand_155, V.Undef, p_1600, v_1601)))
{
V e_1603 = default;
e_1603 = _it3732;
{
#line 745 "platform"
R.CallM(decls_1584, KG.k_push, ((V)R.Arr(R.GetI(e_1603, ((V)0)), R.GetI(e_1603, ((V)1)), imp_1602)));
}
}
}
}
}
}
#line 746 "platform"
{
foreach (V _it3733 in R.Iter(sel_1583))
{
V seq_1604 = default;
seq_1604 = _it3733;
{
#line 746 "platform"
R.CallM(arr_1574, KG.k_push, ((V)JsObject.New().P(KG.k_seq, seq_1604).P(KG.k_spec, R.Call(__specificity_160, V.Undef, seq_1604)).P(KG.k_decls, decls_1584).P(KG.k_media, media_1573).P(KG.k_origin, origin_1561).P(KG.k_order, ((V)0)).P(KG.k_pe, (R.T(_t3734 = R.Get(R.Get(R.GetI(seq_1604, R.Sub(R.Get(seq_1604, KG.k_length), ((V)1))), KG.k_c), KG.k_pe)) ? _t3734 : V.Null))));
}
}
}
}
return V.Undef;
}));
#line 736 "platform"
out_1562 = ((V)JsObject.New().P(KG.k_rules, ((V)R.Arr())).P(KG.k_kf, ((V)JsObject.New())));
#line 736 "platform"
text_1560 = R.Call(__stripComments_149, V.Undef, text_1560);
#line 736 "platform"
i_1563 = ((V)0);
#line 736 "platform"
n_1564 = R.Get(text_1560, KG.k_length);
#line 737 "platform"
#line 738 "platform"
#line 747 "platform"
R.Call(parseRules_1566, V.Undef, text_1560, V.Null, R.Get(out_1562, KG.k_rules));
#line 747 "platform"
return out_1562;
return V.Undef;
}));
#line 748 "platform"
__specificity_160 = R.Ctor(R.Fn("__specificity", 1, (V th3735, V seq_1605) => {
V _t3737 = default, _t3740 = default, _t3741 = default;
V a_1606 = default;
V b_1607 = default;
V c_1608 = default;
#line 748 "platform"
a_1606 = ((V)0);
b_1607 = ((V)0);
c_1608 = ((V)0);
#line 748 "platform"
{
foreach (V _it3736 in R.Iter(seq_1605))
{
V cc_1609 = default;
_t3737 = R.Get(_it3736, KG.k_c);
cc_1609 = _t3737;
{
#line 748 "platform"
if (R.T(R.Get(cc_1609, KG.k_id)))
{
#line 748 "platform"
R.PostInc(ref a_1606, 1);
}
#line 748 "platform"
b_1607 = R.Add(b_1607, R.Add(R.Get(R.Get(cc_1609, KG.k_cls), KG.k_length), R.Get(R.Get(cc_1609, KG.k_attrs), KG.k_length)));
#line 748 "platform"
{
foreach (V _it3738 in R.Iter(R.Get(cc_1609, KG.k_pseudo)))
{
V p_1610 = default;
V arg_1611 = default;
var _a3739 = R.ToArr(_it3738);
_t3740 = _a3739.At(0);
p_1610 = _t3740;
_t3741 = _a3739.At(1);
arg_1611 = _t3741;
{
#line 748 "platform"
if (((R.SEq(p_1610, ((V)"not")) || R.SEq(p_1610, ((V)"is"))) || R.SEq(p_1610, ((V)"has"))))
{
V mx_1612 = default;
#line 748 "platform"
mx_1612 = ((V)0);
#line 748 "platform"
{
foreach (V _it3742 in R.Iter(arg_1611))
{
V s2_1613 = default;
s2_1613 = _it3742;
{
#line 748 "platform"
mx_1612 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_1612, R.Call(__specificity_160, V.Undef, s2_1613));
}
}
}
#line 748 "platform"
a_1606 = R.Add(a_1606, R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(mx_1612, ((V)10000))));
#line 748 "platform"
b_1607 = R.Add(b_1607, R.Mod(R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(mx_1612, ((V)100))), ((V)100)));
#line 748 "platform"
c_1608 = R.Add(c_1608, R.Mod(mx_1612, ((V)100)));
}
else
{
#line 748 "platform"
if (R.SNe(p_1610, ((V)"where")))
{
#line 748 "platform"
R.PostInc(ref b_1607, 1);
}
}
}
}
}
#line 748 "platform"
if (R.T(R.Get(cc_1609, KG.k_tag)))
{
#line 748 "platform"
R.PostInc(ref c_1608, 1);
}
#line 748 "platform"
if (R.T(R.Get(cc_1609, KG.k_pe)))
{
#line 748 "platform"
R.PostInc(ref c_1608, 1);
}
}
}
}
#line 748 "platform"
return R.Add(R.Add(R.Mul(a_1606, ((V)10000)), R.Mul(b_1607, ((V)100))), c_1608);
return V.Undef;
}));
#line 750 "platform"
__collectSheets_166 = R.Ctor(R.Fn("__collectSheets", 0, (V th3743) => {
V _t3749 = default, _t3750 = default, _t3751 = default;
V all_1614 = default;
V ord_1615 = default;
V idx_1616 = default;
#line 750 "platform"
if (!R.T(__uaSheet_162))
{
#line 750 "platform"
__uaSheet_162 = R.Call(__parseSheet_159, V.Undef, __UA_CSS_145, ((V)0));
}
#line 750 "platform"
all_1614 = ((V)R.ArrSpread(R.Sp(R.CallM(R.Get(__uaSheet_162, KG.k_rules), KG.k_map, ((V)R.Fn("", 1, (V _ath3744, V r_1617) => {
return r_1617;
}))))));
#line 750 "platform"
__keyframes_165 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), R.Get(__uaSheet_162, KG.k_kf));
#line 750 "platform"
ord_1615 = ((V)0);
#line 750 "platform"
{
foreach (V _it3745 in R.Iter(all_1614))
{
V r_1618 = default;
r_1618 = _it3745;
{
#line 750 "platform"
R.Set(r_1618, KG.k_order, R.PostInc(ref ord_1615, 1));
}
}
}
#line 751 "platform"
R.Call(__walk_98, V.Undef, document_385, ((V)R.Fn("", 1, (V _ath3746, V e_1619) => {
#line 751 "platform"
if (R.SEq(R.Get(e_1619, KG.k__tag), ((V)"style")))
{
#line 751 "platform"
if ((!R.T(R.Get(e_1619, KG.k__parsed)) || R.SNe(R.Get(e_1619, KG.k__parsedText), R.Get(e_1619, KG.k_textContent))))
{
#line 751 "platform"
R.Set(e_1619, KG.k__parsedText, R.Get(e_1619, KG.k_textContent));
#line 751 "platform"
R.Set(e_1619, KG.k__parsed, R.Call(__parseSheet_159, V.Undef, R.Get(e_1619, KG.k__parsedText), ((V)1)));
}
#line 751 "platform"
{
foreach (V _it3747 in R.Iter(R.Get(R.Get(e_1619, KG.k__parsed), KG.k_rules)))
{
V r_1620 = default;
r_1620 = _it3747;
{
#line 751 "platform"
R.Set(r_1620, KG.k_order, R.PostInc(ref ord_1615, 1));
#line 751 "platform"
R.CallM(all_1614, KG.k_push, r_1620);
}
}
}
#line 751 "platform"
R.CallM(GL.c_Object.Get(), KG.k_assign, __keyframes_165, R.Get(R.Get(e_1619, KG.k__parsed), KG.k_kf));
}
return V.Undef;
})));
#line 753 "platform"
idx_1616 = ((V)JsObject.New().P(KG.k_id, R.New(GL.c_Map.Get())).P(KG.k_cls, R.New(GL.c_Map.Get())).P(KG.k_tag, R.New(GL.c_Map.Get())).P(KG.k_any, ((V)R.Arr())));
#line 754 "platform"
{
foreach (V _it3748 in R.Iter(all_1614))
{
V r_1621 = default;
r_1621 = _it3748;
{
V c_1622 = default;
#line 754 "platform"
c_1622 = R.Get(R.GetI(R.Get(r_1621, KG.k_seq), R.Sub(R.Get(R.Get(r_1621, KG.k_seq), KG.k_length), ((V)1))), KG.k_c);
#line 754 "platform"
if (R.T(R.Get(c_1622, KG.k_id)))
{
V a_1623 = default;
#line 754 "platform"
a_1623 = (R.T(_t3749 = R.CallM(R.Get(idx_1616, KG.k_id), KG.k_get, R.Get(c_1622, KG.k_id))) ? _t3749 : ((V)R.Arr()));
#line 754 "platform"
R.CallM(a_1623, KG.k_push, r_1621);
#line 754 "platform"
R.CallM(R.Get(idx_1616, KG.k_id), KG.k_set, R.Get(c_1622, KG.k_id), a_1623);
}
else
{
#line 754 "platform"
if (R.T(R.Get(R.Get(c_1622, KG.k_cls), KG.k_length)))
{
V a_1624 = default;
#line 754 "platform"
a_1624 = (R.T(_t3750 = R.CallM(R.Get(idx_1616, KG.k_cls), KG.k_get, R.GetI(R.Get(c_1622, KG.k_cls), ((V)0)))) ? _t3750 : ((V)R.Arr()));
#line 754 "platform"
R.CallM(a_1624, KG.k_push, r_1621);
#line 754 "platform"
R.CallM(R.Get(idx_1616, KG.k_cls), KG.k_set, R.GetI(R.Get(c_1622, KG.k_cls), ((V)0)), a_1624);
}
else
{
#line 754 "platform"
if (R.T(R.Get(c_1622, KG.k_tag)))
{
V a_1625 = default;
#line 754 "platform"
a_1625 = (R.T(_t3751 = R.CallM(R.Get(idx_1616, KG.k_tag), KG.k_get, R.Get(c_1622, KG.k_tag))) ? _t3751 : ((V)R.Arr()));
#line 754 "platform"
R.CallM(a_1625, KG.k_push, r_1621);
#line 754 "platform"
R.CallM(R.Get(idx_1616, KG.k_tag), KG.k_set, R.Get(c_1622, KG.k_tag), a_1625);
}
else
{
#line 754 "platform"
R.CallM(R.Get(idx_1616, KG.k_any), KG.k_push, r_1621);
}
}
}
}
}
}
#line 755 "platform"
__ruleIdx_163 = idx_1616;
#line 755 "platform"
__cssDirty_144 = V.False;
#line 755 "platform"
__mediaCache_167 = R.New(GL.c_Map.Get());
return V.Undef;
}));
#line 757 "platform"
__mediaOk_168 = R.Ctor(R.Fn("__mediaOk", 1, (V th3752, V m_1626) => {
V r_1627 = default;
#line 757 "platform"
if (!R.T(m_1626))
{
#line 757 "platform"
return V.True;
}
#line 757 "platform"
r_1627 = R.CallM(__mediaCache_167, KG.k_get, m_1626);
#line 757 "platform"
if (!(r_1627).IsUndef)
{
#line 757 "platform"
return r_1627;
}
#line 757 "platform"
r_1627 = R.Call(__evalMedia_169, V.Undef, m_1626);
#line 757 "platform"
R.CallM(__mediaCache_167, KG.k_set, m_1626, r_1627);
#line 757 "platform"
return r_1627;
return V.Undef;
}));
#line 758 "platform"
__evalMedia_169 = R.Ctor(R.Fn("__evalMedia", 1, (V th3753, V m_1628) => {
#line 758 "platform"
return R.CallM(R.CallM(m_1628, KG.k_split, ((V)",")), KG.k_some, ((V)R.Fn("", 1, (V _ath3754, V q_1629) => {
V _t3757 = default, _t3758 = default, _t3759 = default, _t3760 = default, _t3761 = default, _t3762 = default, _t3763 = default, _t3764 = default, _t3765 = default, _t3767 = default, _t3768 = default, _t3769 = default, _t3770 = default, _t3772 = default, _t3773 = default, _t3774 = default;
V ok_1630 = default;
#line 758 "platform"
q_1629 = R.CallM(R.CallM(q_1629, KG.k_trim), KG.k_replace, ((V)R.Re("^only\\s+", "")), ((V)""));
#line 758 "platform"
ok_1630 = V.True;
#line 758 "platform"
{
foreach (V _it3755 in R.Iter(R.CallM(q_1629, KG.k_split, ((V)R.Re("\\s+and\\s+", "")))))
{
V part_1631 = default;
part_1631 = _it3755;
{
V p_1632 = default;
V mm_1633 = default;
V f_1634 = default;
V v_1635 = default;
V W_1636 = default;
V H_1637 = default;
V px_1638 = default;
#line 758 "platform"
p_1632 = R.CallM(part_1631, KG.k_trim);
#line 758 "platform"
if (((R.SEq(p_1632, ((V)"screen")) || R.SEq(p_1632, ((V)"all"))) || R.SEq(p_1632, ((V)""))))
{
#line 758 "platform"
continue;
}
#line 758 "platform"
if (R.SEq(p_1632, ((V)"print")))
{
#line 758 "platform"
ok_1630 = V.False;
#line 758 "platform"
continue;
}
#line 758 "platform"
mm_1633 = R.CallM(((V)R.Re("^\\(\\s*([a-z-]+)\\s*(?::\\s*([^)]+))?\\)$", "")), KG.k_exec, p_1632);
#line 758 "platform"
if (!R.T(mm_1633))
{
#line 758 "platform"
continue;
}
#line 758 "platform"
f_1634 = R.GetI(mm_1633, ((V)1));
v_1635 = (R.T(R.GetI(mm_1633, ((V)2))) ? R.CallM(R.GetI(mm_1633, ((V)2)), KG.k_trim) : V.Null);
#line 758 "platform"
W_1636 = R.Get(window_2, KG.k_innerWidth);
H_1637 = R.Get(window_2, KG.k_innerHeight);
#line 758 "platform"
px_1638 = ((V)R.Fn("px", 1, (V _ath3756, V x_1639) => {
return R.Call(__lenSimple_170, V.Undef, x_1639);
}));
#line 759 "platform"
if (R.SEq(f_1634, ((V)"max-width")))
{
#line 759 "platform"
ok_1630 = (R.T(_t3757 = ok_1630) ? V.Bool(R.Le(W_1636, R.Call(px_1638, V.Undef, v_1635))) : _t3757);
}
else
{
#line 759 "platform"
if (R.SEq(f_1634, ((V)"min-width")))
{
#line 759 "platform"
ok_1630 = (R.T(_t3758 = ok_1630) ? V.Bool(R.Ge(W_1636, R.Call(px_1638, V.Undef, v_1635))) : _t3758);
}
else
{
#line 759 "platform"
if (R.SEq(f_1634, ((V)"max-height")))
{
#line 759 "platform"
ok_1630 = (R.T(_t3759 = ok_1630) ? V.Bool(R.Le(H_1637, R.Call(px_1638, V.Undef, v_1635))) : _t3759);
}
else
{
#line 759 "platform"
if (R.SEq(f_1634, ((V)"min-height")))
{
#line 759 "platform"
ok_1630 = (R.T(_t3760 = ok_1630) ? V.Bool(R.Ge(H_1637, R.Call(px_1638, V.Undef, v_1635))) : _t3760);
}
else
{
#line 759 "platform"
if (R.SEq(f_1634, ((V)"orientation")))
{
#line 759 "platform"
ok_1630 = (R.T(_t3761 = ok_1630) ? (R.SEq(v_1635, ((V)"landscape")) ? V.Bool(R.Ge(W_1636, H_1637)) : V.Bool(R.Gt(H_1637, W_1636))) : _t3761);
}
else
{
#line 759 "platform"
if (R.SEq(f_1634, ((V)"hover")))
{
#line 759 "platform"
ok_1630 = (R.T(_t3762 = ok_1630) ? V.Bool(R.SEq(v_1635, ((V)"none"))) : _t3762);
}
else
{
#line 759 "platform"
if (R.SEq(f_1634, ((V)"pointer")))
{
#line 759 "platform"
ok_1630 = (R.T(_t3763 = ok_1630) ? V.Bool(R.SEq(v_1635, ((V)"coarse"))) : _t3763);
}
else
{
#line 759 "platform"
if (R.SEq(f_1634, ((V)"prefers-reduced-motion")))
{
#line 759 "platform"
ok_1630 = (R.T(_t3764 = ok_1630) ? V.Bool(R.SEq(v_1635, ((V)"no-preference"))) : _t3764);
}
else
{
#line 759 "platform"
if (R.SEq(f_1634, ((V)"min-aspect-ratio")))
{
V a_1640 = default;
V b_1641 = default;
#line 759 "platform"
_t3765 = R.CallM(R.CallM(v_1635, KG.k_split, ((V)"/")), KG.k_map, GL.c_Number.Get());
var _a3766 = R.ToArr(_t3765);
_t3767 = _a3766.At(0);
a_1640 = _t3767;
_t3768 = _a3766.At(1);
b_1641 = _t3768;
#line 759 "platform"
ok_1630 = (R.T(_t3769 = ok_1630) ? V.Bool(R.Ge(R.Div(W_1636, H_1637), R.Div(a_1640, b_1641))) : _t3769);
}
else
{
#line 759 "platform"
if (R.SEq(f_1634, ((V)"max-aspect-ratio")))
{
V a_1642 = default;
V b_1643 = default;
#line 759 "platform"
_t3770 = R.CallM(R.CallM(v_1635, KG.k_split, ((V)"/")), KG.k_map, GL.c_Number.Get());
var _a3771 = R.ToArr(_t3770);
_t3772 = _a3771.At(0);
a_1642 = _t3772;
_t3773 = _a3771.At(1);
b_1643 = _t3773;
#line 759 "platform"
ok_1630 = (R.T(_t3774 = ok_1630) ? V.Bool(R.Le(R.Div(W_1636, H_1637), R.Div(a_1642, b_1643))) : _t3774);
}
}
}
}
}
}
}
}
}
}
}
}
}
#line 759 "platform"
return ok_1630;
return V.Undef;
})));
return V.Undef;
}));
#line 760 "platform"
__lenSimple_170 = R.Ctor(R.Fn("__lenSimple", 1, (V th3775, V v_1644) => {
V m_1645 = default;
#line 760 "platform"
m_1645 = R.CallM(((V)R.Re("^(-?[\\d.]+)(px|em|rem)?$", "")), KG.k_exec, R.CallM(v_1644, KG.k_trim));
#line 760 "platform"
if (!R.T(m_1645))
{
#line 760 "platform"
return ((V)0);
}
#line 760 "platform"
return R.Mul(R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(m_1645, ((V)1))), ((R.SEq(R.GetI(m_1645, ((V)2)), ((V)"em")) || R.SEq(R.GetI(m_1645, ((V)2)), ((V)"rem"))) ? ((V)16) : ((V)1)));
return V.Undef;
}));
#line 762 "platform"
__matchRules_171 = R.Ctor(R.Fn("__matchRules", 3, (V th3776, V e_1646, V out_1647, V outPE_1648) => {
V _t3779 = default;
V I_1649 = default;
V cand_1650 = default;
V id_1651 = default;
V cls_1652 = default;
V ta_1653 = default;
#line 762 "platform"
I_1649 = __ruleIdx_163;
#line 762 "platform"
cand_1650 = ((V)R.Arr());
#line 762 "platform"
id_1651 = R.CallM(R.Get(e_1646, KG.k__attrs), KG.k_get, ((V)"id"));
#line 762 "platform"
if (R.T(id_1651))
{
V a_1654 = default;
#line 762 "platform"
a_1654 = R.CallM(R.Get(I_1649, KG.k_id), KG.k_get, id_1651);
#line 762 "platform"
if (R.T(a_1654))
{
#line 762 "platform"
R.CallMA(cand_1650, KG.k_push, R.ArgsSpread(R.Sp(a_1654)));
}
}
#line 762 "platform"
cls_1652 = R.CallM(R.Get(e_1646, KG.k__attrs), KG.k_get, ((V)"class"));
#line 762 "platform"
if (R.T(cls_1652))
{
V seen_1655 = default;
#line 762 "platform"
seen_1655 = R.New(GL.c_Set.Get());
#line 762 "platform"
{
foreach (V _it3777 in R.Iter(R.CallM(R.CallM(cls_1652, KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")))))
{
V c_1656 = default;
c_1656 = _it3777;
{
V a_1657 = default;
#line 762 "platform"
if (R.T(R.CallM(seen_1655, KG.k_has, c_1656)))
{
#line 762 "platform"
continue;
}
#line 762 "platform"
R.CallM(seen_1655, KG.k_add, c_1656);
#line 762 "platform"
a_1657 = R.CallM(R.Get(I_1649, KG.k_cls), KG.k_get, c_1656);
#line 762 "platform"
if (R.T(a_1657))
{
#line 762 "platform"
R.CallMA(cand_1650, KG.k_push, R.ArgsSpread(R.Sp(a_1657)));
}
}
}
}
}
#line 762 "platform"
ta_1653 = R.CallM(R.Get(I_1649, KG.k_tag), KG.k_get, R.CallM(R.Get(e_1646, KG.k__tag), KG.k_toLowerCase));
#line 762 "platform"
if (R.T(ta_1653))
{
#line 762 "platform"
R.CallMA(cand_1650, KG.k_push, R.ArgsSpread(R.Sp(ta_1653)));
}
#line 762 "platform"
R.CallMA(cand_1650, KG.k_push, R.ArgsSpread(R.Sp(R.Get(I_1649, KG.k_any))));
#line 763 "platform"
{
foreach (V _it3778 in R.Iter(cand_1650))
{
V r_1658 = default;
r_1658 = _it3778;
{
#line 763 "platform"
if (!R.T(R.Call(__mediaOk_168, V.Undef, R.Get(r_1658, KG.k_media))))
{
#line 763 "platform"
continue;
}
#line 763 "platform"
if (R.T(R.Get(r_1658, KG.k_pe)))
{
#line 763 "platform"
if (R.T(R.Call(__selMatchSeqPE_172, V.Undef, R.Get(r_1658, KG.k_seq), e_1646)))
{
#line 763 "platform"
R.CallM((R.T(_t3779 = R.GetI(outPE_1648, R.Get(r_1658, KG.k_pe))) ? _t3779 : R.SetI(outPE_1648, R.Get(r_1658, KG.k_pe), ((V)R.Arr()))), KG.k_push, r_1658);
}
#line 763 "platform"
continue;
}
#line 763 "platform"
if (R.T(R.Call(__selMatchSeq_136, V.Undef, R.Get(r_1658, KG.k_seq), R.Sub(R.Get(R.Get(r_1658, KG.k_seq), KG.k_length), ((V)1)), e_1646, V.Null)))
{
#line 763 "platform"
R.CallM(out_1647, KG.k_push, r_1658);
}
}
}
}
return V.Undef;
}));
#line 764 "platform"
__selMatchSeqPE_172 = R.Ctor(R.Fn("__selMatchSeqPE", 2, (V th3780, V seq_1659, V e_1660) => {
V last_1661 = default;
V c_1662 = default;
V s2_1663 = default;
#line 764 "platform"
last_1661 = R.GetI(seq_1659, R.Sub(R.Get(seq_1659, KG.k_length), ((V)1)));
#line 764 "platform"
c_1662 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), R.Get(last_1661, KG.k_c), ((V)JsObject.New().P(KG.k_pe, V.Null)));
#line 764 "platform"
s2_1663 = R.CallM(R.CallM(seq_1659, KG.k_slice, ((V)0), ((V)(-1))), KG.k_concat, ((V)R.Arr(((V)JsObject.New().P(KG.k_c, c_1662).P(KG.k_comb, R.Get(last_1661, KG.k_comb))))));
#line 764 "platform"
return R.Call(__selMatchSeq_136, V.Undef, s2_1663, R.Sub(R.Get(s2_1663, KG.k_length), ((V)1)), e_1660, V.Null);
return V.Undef;
}));
#line 765 "platform"
__cascade_173 = R.Ctor(R.Fn("__cascade", 2, (V th3781, V rules_1664, V inline_1665) => {
V _t3788 = default, _t3789 = default, _t3790 = default, _t3793 = default, _t3794 = default, _t3797 = default, _t3798 = default;
V spec_1666 = default;
V imp_1667 = default;
#line 765 "platform"
R.CallM(rules_1664, KG.k_sort, ((V)R.Fn("", 2, (V _ath3782, V a_1668, V b_1669) => {
V _t3783 = default, _t3784 = default;
return (R.T(_t3783 = (R.T(_t3784 = R.Sub(R.Get(a_1668, KG.k_origin), R.Get(b_1669, KG.k_origin))) ? _t3784 : R.Sub(R.Get(a_1668, KG.k_spec), R.Get(b_1669, KG.k_spec)))) ? _t3783 : R.Sub(R.Get(a_1668, KG.k_order), R.Get(b_1669, KG.k_order)));
})));
#line 765 "platform"
spec_1666 = R.New(GL.c_Map.Get());
#line 765 "platform"
imp_1667 = R.New(GL.c_Map.Get());
#line 766 "platform"
{
foreach (V _it3785 in R.Iter(rules_1664))
{
V r_1670 = default;
r_1670 = _it3785;
{
#line 766 "platform"
{
foreach (V _it3786 in R.Iter(R.Get(r_1670, KG.k_decls)))
{
V p_1671 = default;
V v_1672 = default;
V i_1673 = default;
var _a3787 = R.ToArr(_it3786);
_t3788 = _a3787.At(0);
p_1671 = _t3788;
_t3789 = _a3787.At(1);
v_1672 = _t3789;
_t3790 = _a3787.At(2);
i_1673 = _t3790;
{
#line 766 "platform"
if (R.T(i_1673))
{
#line 766 "platform"
if (R.SEq(R.Get(r_1670, KG.k_origin), ((V)0)))
{
#line 766 "platform"
continue;
}
#line 766 "platform"
R.CallM(imp_1667, KG.k_set, p_1671, v_1672);
}
else
{
#line 766 "platform"
R.CallM(spec_1666, KG.k_set, p_1671, v_1672);
}
}
}
}
}
}
}
#line 767 "platform"
if (R.T(inline_1665))
{
#line 767 "platform"
{
foreach (V _it3791 in R.Iter(inline_1665))
{
V p_1674 = default;
V o_1675 = default;
var _a3792 = R.ToArr(_it3791);
_t3793 = _a3792.At(0);
p_1674 = _t3793;
_t3794 = _a3792.At(1);
o_1675 = _t3794;
{
#line 767 "platform"
if (R.T(R.Get(o_1675, KG.k_i)))
{
#line 767 "platform"
R.CallM(imp_1667, KG.k_set, p_1674, R.Get(o_1675, KG.k_v));
}
else
{
#line 767 "platform"
if (!R.T(R.CallM(imp_1667, KG.k_has, p_1674)))
{
#line 767 "platform"
R.CallM(spec_1666, KG.k_set, p_1674, R.Get(o_1675, KG.k_v));
}
}
}
}
}
}
#line 768 "platform"
{
foreach (V _it3795 in R.Iter(imp_1667))
{
V p_1676 = default;
V v_1677 = default;
var _a3796 = R.ToArr(_it3795);
_t3797 = _a3796.At(0);
p_1676 = _t3797;
_t3798 = _a3796.At(1);
v_1677 = _t3798;
{
#line 768 "platform"
R.CallM(spec_1666, KG.k_set, p_1676, v_1677);
}
}
}
#line 768 "platform"
return spec_1666;
return V.Undef;
}));
#line 770 "platform"
__computeAll_174 = R.Ctor(R.Fn("__computeAll", 0, (V th3799) => {
V root_1678 = default;
#line 770 "platform"
if ((R.T(__cssDirty_144) || !R.T(__ruleIdx_163)))
{
#line 770 "platform"
R.Call(__collectSheets_166, V.Undef);
}
#line 770 "platform"
root_1678 = R.Get(document_385, KG.k_documentElement);
#line 770 "platform"
if (!R.T(root_1678))
{
#line 770 "platform"
return V.Undef;
}
#line 770 "platform"
R.Call(__computeEl_175, V.Undef, root_1678, V.Null, V.False);
return V.Undef;
}));
#line 771 "platform"
__computeEl_175 = R.Ctor(R.Fn("__computeEl", 3, (V th3800, V e_1679, V pcs_1680, V parentNone_1681) => {
V _t3804 = default, _t3805 = default, _t3806 = default;
V rules_1682 = default;
V pe_1683 = default;
V inl_1684 = default;
V spec_1685 = default;
V cs_1686 = default;
V none_1687 = default;
#line 771 "platform"
rules_1682 = ((V)R.Arr());
#line 771 "platform"
pe_1683 = ((V)JsObject.New());
#line 771 "platform"
R.Call(__matchRules_171, V.Undef, e_1679, rules_1682, pe_1683);
#line 771 "platform"
inl_1684 = (R.T(R.Get(e_1679, KG.k__st)) ? R.Get(R.Get(e_1679, KG.k__st), KG.k__p) : (R.T(R.CallM(R.Get(e_1679, KG.k__attrs), KG.k_has, ((V)"style"))) ? R.Call(__inlineMap_177, V.Undef, e_1679) : V.Null));
#line 772 "platform"
spec_1685 = R.Call(__cascade_173, V.Undef, rules_1682, inl_1684);
#line 772 "platform"
cs_1686 = R.Call(__resolve_178, V.Undef, spec_1685, pcs_1680, e_1679);
#line 773 "platform"
R.Set(e_1679, KG.k__cs, cs_1686);
#line 773 "platform"
R.Set(e_1679, KG.k__pe, V.Null);
#line 773 "platform"
R.Set(e_1679, KG.k__peAbs, V.Null);
#line 774 "platform"
if ((R.SNe(R.Get(cs_1686, KG.k_display), ((V)"none")) && !R.T(parentNone_1681)))
{
#line 774 "platform"
{
foreach (V _it3801 in R.Iter(((V)R.Arr(((V)"before"), ((V)"after")))))
{
V k_1688 = default;
k_1688 = _it3801;
{
#line 774 "platform"
if (R.T(R.GetI(pe_1683, k_1688)))
{
V ps_1689 = default;
#line 774 "platform"
ps_1689 = R.Call(__resolve_178, V.Undef, R.Call(__cascade_173, V.Undef, R.GetI(pe_1683, k_1688), V.Null), cs_1686, e_1679);
#line 774 "platform"
if ((((R.T(R.Get(ps_1689, KG.k_content)) && R.SNe(R.Get(ps_1689, KG.k_content), ((V)"none"))) && R.SNe(R.Get(ps_1689, KG.k_content), ((V)"normal"))) && R.SNe(R.Get(ps_1689, KG.k_display), ((V)"none"))))
{
#line 774 "platform"
if ((R.SEq(R.Get(ps_1689, KG.k_position), ((V)"absolute")) || R.SEq(R.Get(ps_1689, KG.k_position), ((V)"fixed"))))
{
V old_1690 = default;
V t_1691 = default;
V pe_1692 = default;
#line 774 "platform"
old_1690 = R.GetI(e_1679, R.Add(((V)"_pp"), k_1688));
#line 774 "platform"
t_1691 = R.Call(__peContent_231, V.Undef, ps_1689);
#line 774 "platform"
pe_1692 = old_1690;
#line 774 "platform"
if (!R.T(pe_1692))
{
#line 774 "platform"
pe_1692 = ((V)JsObject.New().P(KG.k_nodeType, ((V)1)).P(KG.k__tag, ((V)"span")).P(KG.k__pseudo, V.True).P(KG.k__attrs, R.New(GL.c_Map.Get())).P(KG.k_children, ((V)R.Arr())).P(KG.k_parentNode, e_1679).P(KG.k_isConnected, V.True).P(KG.k_hasAttribute, R.Fn("hasAttribute", 0, (V _ath3802) => {
return V.False;
})).P(KG.k_getAttribute, R.Fn("getAttribute", 0, (V _ath3803) => {
return V.Null;
})).P(KG.k_childNodes, ((V)R.Arr(((V)JsObject.New().P(KG.k_nodeType, ((V)3)).P(KG.k__d, t_1691).P(KG.k_parentNode, V.Null))))));
#line 774 "platform"
R.Set(R.GetI(R.Get(pe_1692, KG.k_childNodes), ((V)0)), KG.k_parentNode, pe_1692);
#line 774 "platform"
R.SetI(e_1679, R.Add(((V)"_pp"), k_1688), pe_1692);
}
#line 774 "platform"
R.Set(R.GetI(R.Get(pe_1692, KG.k_childNodes), ((V)0)), KG.k__d, t_1691);
#line 774 "platform"
R.Set(pe_1692, KG.k__cs, ps_1689);
#line 774 "platform"
R.Set(pe_1692, KG.k__pe, V.Null);
#line 774 "platform"
R.CallM((R.T(_t3804 = R.Get(e_1679, KG.k__peAbs)) ? _t3804 : R.Set(e_1679, KG.k__peAbs, ((V)R.Arr()))), KG.k_push, pe_1692);
}
else
{
#line 774 "platform"
R.SetI((R.T(_t3805 = R.Get(e_1679, KG.k__pe)) ? _t3805 : R.Set(e_1679, KG.k__pe, ((V)JsObject.New()))), k_1688, ps_1689);
}
}
}
}
}
}
}
#line 775 "platform"
none_1687 = (R.T(_t3806 = parentNone_1681) ? _t3806 : V.Bool(R.SEq(R.Get(cs_1686, KG.k_display), ((V)"none"))));
#line 776 "platform"
{
foreach (V _it3807 in R.Iter(R.Get(e_1679, KG.k_childNodes)))
{
V c_1693 = default;
c_1693 = _it3807;
{
#line 776 "platform"
if (R.SEq(R.Get(c_1693, KG.k_nodeType), ((V)1)))
{
#line 776 "platform"
if (R.T(none_1687))
{
#line 776 "platform"
R.Set(c_1693, KG.k__cs, ((R.T(R.Get(c_1693, KG.k__cs)) && R.T(R.Get(R.Get(c_1693, KG.k__cs), KG.k___none))) ? R.Get(c_1693, KG.k__cs) : ((V)JsObject.New().P(KG.k_display, ((V)"none")).P(KG.k___none, V.True))));
#line 776 "platform"
R.Set(c_1693, KG.k__box, V.Null);
#line 776 "platform"
R.Call(__clearBoxes_176, V.Undef, c_1693);
#line 776 "platform"
continue;
}
#line 776 "platform"
R.Call(__computeEl_175, V.Undef, c_1693, cs_1686, none_1687);
}
}
}
}
return V.Undef;
}));
#line 777 "platform"
__clearBoxes_176 = R.Ctor(R.Fn("__clearBoxes", 1, (V th3808, V e_1694) => {
#line 777 "platform"
{
foreach (V _it3809 in R.Iter(R.Get(e_1694, KG.k_childNodes)))
{
V c_1695 = default;
c_1695 = _it3809;
{
#line 777 "platform"
if (R.SEq(R.Get(c_1695, KG.k_nodeType), ((V)1)))
{
#line 777 "platform"
R.Set(c_1695, KG.k__box, V.Null);
#line 777 "platform"
if (R.T(R.Get(R.Get(c_1695, KG.k_childNodes), KG.k_length)))
{
#line 777 "platform"
R.Call(__clearBoxes_176, V.Undef, c_1695);
}
}
}
}
}
return V.Undef;
}));
#line 778 "platform"
__inlineMap_177 = R.Ctor(R.Fn("__inlineMap", 1, (V th3810, V e_1696) => {
V m_1697 = default;
#line 778 "platform"
m_1697 = R.New(GL.c_Map.Get());
#line 778 "platform"
{
foreach (V _it3811 in R.Iter(R.Call(__parseDecls_150, V.Undef, R.CallM(R.Get(e_1696, KG.k__attrs), KG.k_get, ((V)"style")))))
{
V d_1698 = default;
d_1698 = _it3811;
{
#line 778 "platform"
{
foreach (V _it3812 in R.Iter(R.Call(__expandShorthand_155, V.Undef, R.GetI(d_1698, ((V)0)), R.GetI(d_1698, ((V)1)))))
{
V x_1699 = default;
x_1699 = _it3812;
{
#line 778 "platform"
R.CallM(m_1697, KG.k_set, R.GetI(x_1699, ((V)0)), ((V)JsObject.New().P(KG.k_v, R.GetI(x_1699, ((V)1))).P(KG.k_i, R.GetI(d_1698, ((V)2)))));
}
}
}
}
}
}
#line 778 "platform"
return m_1697;
return V.Undef;
}));
#line 779 "platform"
__resolve_178 = R.Ctor(R.Fn("__resolve", 3, (V th3813, V spec_1700, V pcs_1701, V e_1702) => {
V _t3817 = default, _t3818 = default, _t3822 = default, _t3823 = default, _t3827 = default, _t3828 = default;
V cs_1703 = default;
V sub_1704 = default;
V longs_1705 = default;
V pfs_1706 = default;
#line 779 "platform"
cs_1703 = R.CallM(GL.c_Object.Get(), KG.k_create, V.Null);
#line 781 "platform"
if (R.T(pcs_1701))
{
#line 781 "platform"
{
foreach (V _it3814 in R.ForIn(pcs_1701))
{
V k_1707 = default;
k_1707 = _it3814;
{
#line 781 "platform"
if (R.T(R.CallM(k_1707, KG.k_startsWith, ((V)"--"))))
{
#line 781 "platform"
R.SetI(cs_1703, k_1707, R.GetI(pcs_1701, k_1707));
}
}
}
}
}
#line 782 "platform"
{
foreach (V _it3815 in R.Iter(spec_1700))
{
V p_1708 = default;
V v_1709 = default;
var _a3816 = R.ToArr(_it3815);
_t3817 = _a3816.At(0);
p_1708 = _t3817;
_t3818 = _a3816.At(1);
v_1709 = _t3818;
{
#line 782 "platform"
if (R.T(R.CallM(p_1708, KG.k_startsWith, ((V)"--"))))
{
#line 782 "platform"
R.SetI(cs_1703, p_1708, v_1709);
}
}
}
}
#line 783 "platform"
sub_1704 = ((V)R.Fn("sub", 1, (V _ath3819, V v_1710) => {
return (R.Ge(R.CallM(v_1710, KG.k_indexOf, ((V)"var(")), ((V)0)) ? R.Call(__subVar_179, V.Undef, v_1710, cs_1703) : v_1710);
}));
#line 785 "platform"
longs_1705 = R.New(GL.c_Map.Get());
#line 785 "platform"
{
foreach (V _it3820 in R.Iter(spec_1700))
{
V p_1711 = default;
V v_1712 = default;
var _a3821 = R.ToArr(_it3820);
_t3822 = _a3821.At(0);
p_1711 = _t3822;
_t3823 = _a3821.At(1);
v_1712 = _t3823;
{
#line 785 "platform"
if (R.T(R.CallM(p_1711, KG.k_startsWith, ((V)"--"))))
{
#line 785 "platform"
continue;
}
#line 785 "platform"
if ((R.T(R.CallM(__SHORTHANDS_156, KG.k_has, p_1711)) && R.Ge(R.CallM(v_1712, KG.k_indexOf, ((V)"var(")), ((V)0))))
{
#line 785 "platform"
{
foreach (V _it3824 in R.Iter(R.Call(__expandShorthand_155, V.Undef, p_1711, R.Call(sub_1704, V.Undef, v_1712))))
{
V x_1713 = default;
x_1713 = _it3824;
{
#line 785 "platform"
R.CallM(longs_1705, KG.k_set, R.GetI(x_1713, ((V)0)), R.GetI(x_1713, ((V)1)));
}
}
}
}
else
{
#line 785 "platform"
R.CallM(longs_1705, KG.k_set, p_1711, v_1712);
}
}
}
}
#line 786 "platform"
{
foreach (V _it3825 in R.Iter(longs_1705))
{
V p_1714 = default;
V v0_1715 = default;
var _a3826 = R.ToArr(_it3825);
_t3827 = _a3826.At(0);
p_1714 = _t3827;
_t3828 = _a3826.At(1);
v0_1715 = _t3828;
{
V v_1716 = default;
#line 786 "platform"
v_1716 = R.Call(sub_1704, V.Undef, v0_1715);
#line 786 "platform"
if (R.SEq(v_1716, ((V)"inherit")))
{
#line 786 "platform"
R.SetI(cs_1703, p_1714, (R.T(pcs_1701) ? (!(R.GetI(pcs_1701, p_1714)).IsUndef ? R.GetI(pcs_1701, p_1714) : R.GetI(__INITIAL_147, p_1714)) : R.GetI(__INITIAL_147, p_1714)));
#line 786 "platform"
continue;
}
#line 786 "platform"
if (R.SEq(v_1716, ((V)"initial")))
{
#line 786 "platform"
R.SetI(cs_1703, p_1714, R.GetI(__INITIAL_147, p_1714));
#line 786 "platform"
continue;
}
#line 786 "platform"
if ((R.SEq(v_1716, ((V)"unset")) || R.SEq(v_1716, ((V)"revert"))))
{
#line 786 "platform"
if ((R.T(R.CallM(__INHERITED_146, KG.k_has, p_1714)) && R.T(pcs_1701)))
{
#line 786 "platform"
R.SetI(cs_1703, p_1714, R.GetI(pcs_1701, p_1714));
}
else
{
#line 786 "platform"
R.SetI(cs_1703, p_1714, R.GetI(__INITIAL_147, p_1714));
}
#line 786 "platform"
continue;
}
#line 786 "platform"
R.SetI(cs_1703, p_1714, v_1716);
}
}
}
#line 787 "platform"
{
foreach (V _it3829 in R.Iter(__INHERITED_146))
{
V p_1717 = default;
p_1717 = _it3829;
{
#line 787 "platform"
if ((((R.GetI(cs_1703, p_1717)).IsUndef && R.T(pcs_1701)) && !(R.GetI(pcs_1701, p_1717)).IsUndef))
{
#line 787 "platform"
R.SetI(cs_1703, p_1717, R.GetI(pcs_1701, p_1717));
}
}
}
}
#line 788 "platform"
{
foreach (V _it3830 in R.ForIn(__INITIAL_147))
{
V p_1718 = default;
p_1718 = _it3830;
{
#line 788 "platform"
if ((R.GetI(cs_1703, p_1718)).IsUndef)
{
#line 788 "platform"
R.SetI(cs_1703, p_1718, R.GetI(__INITIAL_147, p_1718));
}
}
}
}
#line 790 "platform"
pfs_1706 = (R.T(pcs_1701) ? R.Get(pcs_1701, KG.k___fs) : ((V)16));
#line 790 "platform"
R.Set(cs_1703, KG.k___fs, R.Call(__fontSizePx_180, V.Undef, R.Get(cs_1703, KG.k106_font_u2dsize), pfs_1706));
#line 792 "platform"
if (R.T(R.CallM(((V)R.Re("currentcolor", "i")), KG.k_test, R.Get(cs_1703, KG.k_color))))
{
#line 792 "platform"
R.Set(cs_1703, KG.k_color, (R.T(pcs_1701) ? R.Get(pcs_1701, KG.k_color) : ((V)"#000")));
}
#line 793 "platform"
R.Set(cs_1703, KG.k_display, R.CallM(R.Get(cs_1703, KG.k_display), KG.k_trim));
#line 793 "platform"
R.Set(cs_1703, KG.k_position, R.CallM(R.Get(cs_1703, KG.k_position), KG.k_trim));
#line 795 "platform"
R.Set(cs_1703, KG.k_overflowX, R.Get(cs_1703, KG.k148_overflow_u2dx));
#line 795 "platform"
R.Set(cs_1703, KG.k_overflowY, R.Get(cs_1703, KG.k150_overflow_u2dy));
#line 796 "platform"
return cs_1703;
return V.Undef;
}));
#line 797 "platform"
__subVar_179 = R.Ctor(R.Fn("__subVar", 3, (V th3831, V v_1719, V cs_1720, V depth_1721) => {
V _t3832 = default;
#line 797 "platform"
depth_1721 = (R.T(_t3832 = depth_1721) ? _t3832 : ((V)0));
#line 797 "platform"
if (R.Gt(depth_1721, ((V)8)))
{
#line 797 "platform"
return v_1719;
}
#line 797 "platform"
return R.CallM(v_1719, KG.k_replace, ((V)R.Re("var\\(\\s*(--[A-Za-z0-9_-]+)\\s*(?:,\\s*((?:[^()]|\\([^()]*\\))*))?\\)", "g")), ((V)R.Fn("", 3, (V _ath3833, V m_1722, V n_1723, V fb_1724) => {
V x_1725 = default;
#line 797 "platform"
x_1725 = R.GetI(cs_1720, n_1723);
#line 797 "platform"
if (!(x_1725).IsUndef)
{
#line 797 "platform"
return R.Call(__subVar_179, V.Undef, x_1725, cs_1720, R.Add(depth_1721, ((V)1)));
}
#line 797 "platform"
return (!(fb_1724).IsUndef ? R.Call(__subVar_179, V.Undef, R.CallM(fb_1724, KG.k_trim), cs_1720, R.Add(depth_1721, ((V)1))) : ((V)""));
return V.Undef;
})));
return V.Undef;
}));
#line 798 "platform"
__fontSizePx_180 = R.Ctor(R.Fn("__fontSizePx", 2, (V th3834, V v_1726, V pfs_1727) => {
V K_1728 = default;
V r_1729 = default;
#line 798 "platform"
v_1726 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, v_1726), KG.k_trim);
#line 798 "platform"
K_1728 = ((V)JsObject.New().P(KG.k151_xx_u2dsmall, ((V)9)).P(KG.k152_x_u2dsmall, ((V)10)).P(KG.k_small, ((V)13)).P(KG.k_medium, ((V)16)).P(KG.k_large, ((V)18)).P(KG.k156_x_u2dlarge, ((V)24)).P(KG.k157_xx_u2dlarge, ((V)32)).P(KG.k158_xxx_u2dlarge, ((V)48)));
#line 798 "platform"
if (R.T(R.GetI(K_1728, v_1726)))
{
#line 798 "platform"
return R.GetI(K_1728, v_1726);
}
#line 798 "platform"
if (R.SEq(v_1726, ((V)"smaller")))
{
#line 798 "platform"
return R.Div(pfs_1727, ((V)(1.2D)));
}
#line 798 "platform"
if (R.SEq(v_1726, ((V)"larger")))
{
#line 798 "platform"
return R.Mul(pfs_1727, ((V)(1.2D)));
}
#line 798 "platform"
r_1729 = R.Call(__lenEval_182, V.Undef, v_1726, ((V)JsObject.New().P(KG.k_pct, pfs_1727).P(KG.k_fs, pfs_1727).P(KG.k_em, pfs_1727)));
#line 798 "platform"
return ((r_1729).IsNullish ? pfs_1727 : r_1729);
return V.Undef;
}));
#line 801 "platform"
__lenEval_182 = R.Ctor(R.Fn("__lenEval", 2, (V th3835, V v_1730, V ctx_1731) => {
V ex_1732 = default;
#line 802 "platform"
if ((v_1730).IsNullish)
{
#line 802 "platform"
return V.Null;
}
#line 802 "platform"
if (R.SEq(((V)R.TypeOf(v_1730)), ((V)"number")))
{
#line 802 "platform"
return v_1730;
}
#line 802 "platform"
v_1730 = R.CallM(v_1730, KG.k_trim);
#line 802 "platform"
if ((((R.SEq(v_1730, ((V)"auto")) || R.SEq(v_1730, ((V)"none"))) || R.SEq(v_1730, ((V)"normal"))) || R.SEq(v_1730, ((V)""))))
{
#line 802 "platform"
return V.Null;
}
#line 803 "platform"
ex_1732 = R.CallM(__exprCache_181, KG.k_get, v_1730);
#line 803 "platform"
if ((ex_1732).IsUndef)
{
#line 803 "platform"
try
{
#line 803 "platform"
ex_1732 = R.Call(__parseExpr_183, V.Undef, v_1730);
}
catch (Exception _ex3836)
{
V e_1733 = R.Caught(_ex3836);
#line 803 "platform"
ex_1732 = V.Null;
}
#line 803 "platform"
R.CallM(__exprCache_181, KG.k_set, v_1730, ex_1732);
}
#line 803 "platform"
if (!R.T(ex_1732))
{
#line 803 "platform"
return V.Null;
}
#line 803 "platform"
return R.Call(__evalExpr_184, V.Undef, ex_1732, ctx_1731);
return V.Undef;
}));
#line 804 "platform"
__parseExpr_183 = R.Ctor(R.Fn("__parseExpr", 1, (V th3837, V s_1734) => {
V i_1735 = default;
V n_1736 = default;
V ws_1737 = default;
V prim_1738 = default;
V prod_1739 = default;
V sum_1740 = default;
V e_1741 = default;
#line 805 "platform"
ws_1737 = R.Ctor(R.Fn("ws", 0, (V th3838) => {
#line 805 "platform"
while ((R.Lt(i_1735, n_1736) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, R.GetI(s_1734, i_1735)))))
{
#line 805 "platform"
R.PostInc(ref i_1735, 1);
}
return V.Undef;
}));
#line 806 "platform"
prim_1738 = R.Ctor(R.Fn("prim", 0, (V th3839) => {
V _t3840 = default;
V fm_1742 = default;
V m_1743 = default;
#line 806 "platform"
R.Call(ws_1737, V.Undef);
#line 806 "platform"
if (R.SEq(R.GetI(s_1734, i_1735), ((V)"(")))
{
V e_1744 = default;
#line 806 "platform"
R.PostInc(ref i_1735, 1);
#line 806 "platform"
e_1744 = R.Call(sum_1740, V.Undef);
#line 806 "platform"
R.Call(ws_1737, V.Undef);
#line 806 "platform"
R.PostInc(ref i_1735, 1);
#line 806 "platform"
return e_1744;
}
#line 807 "platform"
fm_1742 = R.CallM(((V)R.Re("^(calc|min|max|clamp|env|-webkit-calc)\\(", "i")), KG.k_exec, R.CallM(s_1734, KG.k_slice, i_1735));
#line 807 "platform"
if (R.T(fm_1742))
{
V f_1745 = default;
V args_1746 = default;
#line 807 "platform"
i_1735 = R.Add(i_1735, R.Get(R.GetI(fm_1742, ((V)0)), KG.k_length));
#line 807 "platform"
f_1745 = R.CallM(R.CallM(R.GetI(fm_1742, ((V)1)), KG.k_toLowerCase), KG.k_replace, ((V)"-webkit-"), ((V)""));
#line 807 "platform"
if (R.SEq(f_1745, ((V)"env")))
{
V d_1747 = default;
V j_1748 = default;
V inner_1749 = default;
V parts_1750 = default;
V nm_1751 = default;
#line 807 "platform"
d_1747 = ((V)1);
j_1748 = i_1735;
#line 807 "platform"
while ((R.Lt(j_1748, n_1736) && R.T(d_1747)))
{
#line 807 "platform"
if (R.SEq(R.GetI(s_1734, j_1748), ((V)"(")))
{
#line 807 "platform"
R.PostInc(ref d_1747, 1);
}
else
{
#line 807 "platform"
if (R.SEq(R.GetI(s_1734, j_1748), ((V)")")))
{
#line 807 "platform"
R.PostInc(ref d_1747, -1);
}
}
#line 807 "platform"
R.PostInc(ref j_1748, 1);
}
#line 807 "platform"
inner_1749 = R.CallM(s_1734, KG.k_slice, i_1735, R.Sub(j_1748, ((V)1)));
#line 807 "platform"
i_1735 = j_1748;
#line 807 "platform"
parts_1750 = R.Call(__splitTop_148, V.Undef, inner_1749, ((V)","));
#line 807 "platform"
nm_1751 = R.CallM(R.GetI(parts_1750, ((V)0)), KG.k_trim);
#line 807 "platform"
return ((V)JsObject.New().P(KG.k_t, ((V)"env")).P(KG.k_n, nm_1751).P(KG.k_fb, (R.T(R.GetI(parts_1750, ((V)1))) ? R.Call(__parseExpr_183, V.Undef, R.GetI(parts_1750, ((V)1))) : V.Null)));
}
#line 808 "platform"
args_1746 = ((V)R.Arr());
#line 808 "platform"
{
for (; true; )
{
#line 808 "platform"
R.CallM(args_1746, KG.k_push, R.Call(sum_1740, V.Undef));
#line 808 "platform"
R.Call(ws_1737, V.Undef);
#line 808 "platform"
if (R.SEq(R.GetI(s_1734, i_1735), ((V)",")))
{
#line 808 "platform"
R.PostInc(ref i_1735, 1);
#line 808 "platform"
continue;
}
#line 808 "platform"
if (R.SEq(R.GetI(s_1734, i_1735), ((V)")")))
{
#line 808 "platform"
R.PostInc(ref i_1735, 1);
#line 808 "platform"
break;
}
#line 808 "platform"
throw new JsThrow(R.New(GL.c_Error.Get(), ((V)"bad")));
}
}
#line 808 "platform"
return (R.SEq(f_1745, ((V)"calc")) ? R.GetI(args_1746, ((V)0)) : ((V)JsObject.New().P(KG.k_t, f_1745).P(KG.k_a, args_1746)));
}
#line 809 "platform"
m_1743 = R.CallM(((V)R.Re("^([+-]?(?:\\d+\\.?\\d*|\\.\\d+)(?:e[+-]?\\d+)?)(px|%|em|rem|vh|vw|vmin|vmax|pt|cm|mm|in|ch|ex|dvh|svh|lvh|dvw|deg|s|ms|fr)?", "i")), KG.k_exec, R.CallM(s_1734, KG.k_slice, i_1735));
#line 809 "platform"
if (!R.T(m_1743))
{
#line 809 "platform"
throw new JsThrow(R.New(GL.c_Error.Get(), R.Add(((V)"bad len "), s_1734)));
}
#line 809 "platform"
i_1735 = R.Add(i_1735, R.Get(R.GetI(m_1743, ((V)0)), KG.k_length));
#line 809 "platform"
return ((V)JsObject.New().P(KG.k_t, ((V)"n")).P(KG.k_v, R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(m_1743, ((V)1)))).P(KG.k_u, R.CallM((R.T(_t3840 = R.GetI(m_1743, ((V)2))) ? _t3840 : ((V)"")), KG.k_toLowerCase)));
return V.Undef;
}));
#line 810 "platform"
prod_1739 = R.Ctor(R.Fn("prod", 0, (V th3841) => {
V a_1752 = default;
#line 810 "platform"
a_1752 = R.Call(prim_1738, V.Undef);
#line 810 "platform"
{
for (; true; )
{
V c_1753 = default;
#line 810 "platform"
R.Call(ws_1737, V.Undef);
#line 810 "platform"
c_1753 = R.GetI(s_1734, i_1735);
#line 810 "platform"
if ((R.SEq(c_1753, ((V)"*")) || R.SEq(c_1753, ((V)"/"))))
{
V b_1754 = default;
#line 810 "platform"
R.PostInc(ref i_1735, 1);
#line 810 "platform"
b_1754 = R.Call(prim_1738, V.Undef);
#line 810 "platform"
a_1752 = ((V)JsObject.New().P(KG.k_t, c_1753).P(KG.k_a, a_1752).P(KG.k_b, b_1754));
}
else
{
#line 810 "platform"
return a_1752;
}
}
}
return V.Undef;
}));
#line 811 "platform"
sum_1740 = R.Ctor(R.Fn("sum", 0, (V th3842) => {
V _t3843 = default;
V a_1755 = default;
#line 811 "platform"
a_1755 = R.Call(prod_1739, V.Undef);
#line 811 "platform"
{
for (; true; )
{
V c_1756 = default;
#line 811 "platform"
R.Call(ws_1737, V.Undef);
#line 811 "platform"
c_1756 = R.GetI(s_1734, i_1735);
#line 811 "platform"
if (((R.SEq(c_1756, ((V)"+")) || R.SEq(c_1756, ((V)"-"))) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, (R.T(_t3843 = R.GetI(s_1734, R.Add(i_1735, ((V)1)))) ? _t3843 : ((V)" "))))))
{
V b_1757 = default;
#line 811 "platform"
R.PostInc(ref i_1735, 1);
#line 811 "platform"
b_1757 = R.Call(prod_1739, V.Undef);
#line 811 "platform"
a_1755 = ((V)JsObject.New().P(KG.k_t, c_1756).P(KG.k_a, a_1755).P(KG.k_b, b_1757));
}
else
{
#line 811 "platform"
return a_1755;
}
}
}
return V.Undef;
}));
#line 804 "platform"
i_1735 = ((V)0);
#line 804 "platform"
n_1736 = R.Get(s_1734, KG.k_length);
#line 805 "platform"
#line 806 "platform"
#line 810 "platform"
#line 811 "platform"
#line 812 "platform"
e_1741 = R.Call(sum_1740, V.Undef);
#line 812 "platform"
R.Call(ws_1737, V.Undef);
#line 812 "platform"
if (R.Lt(i_1735, n_1736))
{
#line 812 "platform"
throw new JsThrow(R.New(GL.c_Error.Get(), ((V)"trailing")));
}
#line 812 "platform"
return e_1741;
return V.Undef;
}));
#line 813 "platform"
__evalExpr_184 = R.Ctor(R.Fn("__evalExpr", 2, (V th3844, V e_1758, V c_1759) => {
#line 813 "platform"
{
V _sd3845 = R.Get(e_1758, KG.k_t); int _sw3845 = -1;
if (R.SEq(_sd3845, ((V)"n"))) _sw3845 = 0;
else if (R.SEq(_sd3845, ((V)"+"))) _sw3845 = 1;
else if (R.SEq(_sd3845, ((V)"-"))) _sw3845 = 2;
else if (R.SEq(_sd3845, ((V)"*"))) _sw3845 = 3;
else if (R.SEq(_sd3845, ((V)"/"))) _sw3845 = 4;
else if (R.SEq(_sd3845, ((V)"min"))) _sw3845 = 5;
else if (R.SEq(_sd3845, ((V)"max"))) _sw3845 = 6;
else if (R.SEq(_sd3845, ((V)"clamp"))) _sw3845 = 7;
else if (R.SEq(_sd3845, ((V)"env"))) _sw3845 = 8;
switch (_sw3845)
{
case 0:
{
#line 814 "platform"
{
V v_1760 = default;
#line 814 "platform"
v_1760 = R.Get(e_1758, KG.k_v);
#line 814 "platform"
{
V _sd3846 = R.Get(e_1758, KG.k_u); int _sw3846 = -1;
if (R.SEq(_sd3846, ((V)""))) _sw3846 = 0;
else if (R.SEq(_sd3846, ((V)"px"))) _sw3846 = 1;
else if (R.SEq(_sd3846, ((V)"%"))) _sw3846 = 2;
else if (R.SEq(_sd3846, ((V)"em"))) _sw3846 = 3;
else if (R.SEq(_sd3846, ((V)"rem"))) _sw3846 = 4;
else if (R.SEq(_sd3846, ((V)"vh"))) _sw3846 = 5;
else if (R.SEq(_sd3846, ((V)"dvh"))) _sw3846 = 6;
else if (R.SEq(_sd3846, ((V)"svh"))) _sw3846 = 7;
else if (R.SEq(_sd3846, ((V)"lvh"))) _sw3846 = 8;
else if (R.SEq(_sd3846, ((V)"vw"))) _sw3846 = 9;
else if (R.SEq(_sd3846, ((V)"dvw"))) _sw3846 = 10;
else if (R.SEq(_sd3846, ((V)"vmin"))) _sw3846 = 11;
else if (R.SEq(_sd3846, ((V)"vmax"))) _sw3846 = 12;
else if (R.SEq(_sd3846, ((V)"pt"))) _sw3846 = 13;
else if (R.SEq(_sd3846, ((V)"cm"))) _sw3846 = 14;
else if (R.SEq(_sd3846, ((V)"mm"))) _sw3846 = 15;
else if (R.SEq(_sd3846, ((V)"in"))) _sw3846 = 16;
else if (R.SEq(_sd3846, ((V)"ch"))) _sw3846 = 17;
else if (R.SEq(_sd3846, ((V)"ex"))) _sw3846 = 18;
if (_sw3846 < 0) _sw3846 = 19;
switch (_sw3846)
{
case 0:
{
}
goto case 1;
case 1:
{
#line 814 "platform"
return v_1760;
}
goto case 2;
case 2:
{
#line 814 "platform"
return ((R.Get(c_1759, KG.k_pct)).IsNullish ? V.Null : R.Div(R.Mul(v_1760, R.Get(c_1759, KG.k_pct)), ((V)100)));
}
goto case 3;
case 3:
{
#line 814 "platform"
return R.Mul(v_1760, (!(R.Get(c_1759, KG.k_em)).IsNullish ? R.Get(c_1759, KG.k_em) : R.Get(c_1759, KG.k_fs)));
}
goto case 4;
case 4:
{
#line 814 "platform"
return R.Mul(v_1760, R.Call(__rootFs_186, V.Undef));
}
goto case 5;
case 5:
{
}
goto case 6;
case 6:
{
}
goto case 7;
case 7:
{
}
goto case 8;
case 8:
{
#line 814 "platform"
return R.Div(R.Mul(v_1760, R.Get(window_2, KG.k_innerHeight)), ((V)100));
}
goto case 9;
case 9:
{
}
goto case 10;
case 10:
{
#line 814 "platform"
return R.Div(R.Mul(v_1760, R.Get(window_2, KG.k_innerWidth)), ((V)100));
}
goto case 11;
case 11:
{
#line 814 "platform"
return R.Div(R.Mul(v_1760, R.CallM(GL.c_Math.Get(), KG.k_min, GL.c_innerWidth.Get(), GL.c_innerHeight.Get())), ((V)100));
}
goto case 12;
case 12:
{
#line 814 "platform"
return R.Div(R.Mul(v_1760, R.CallM(GL.c_Math.Get(), KG.k_max, GL.c_innerWidth.Get(), GL.c_innerHeight.Get())), ((V)100));
}
goto case 13;
case 13:
{
#line 814 "platform"
return R.Div(R.Mul(v_1760, ((V)4)), ((V)3));
}
goto case 14;
case 14:
{
#line 814 "platform"
return R.Div(R.Mul(v_1760, ((V)96)), ((V)(2.54D)));
}
goto case 15;
case 15:
{
#line 814 "platform"
return R.Div(R.Mul(v_1760, ((V)96)), ((V)(25.4D)));
}
goto case 16;
case 16:
{
#line 814 "platform"
return R.Mul(v_1760, ((V)96));
}
goto case 17;
case 17:
{
#line 814 "platform"
return R.Mul(R.Mul(v_1760, R.Get(c_1759, KG.k_fs)), ((V)(0.5D)));
}
goto case 18;
case 18:
{
#line 814 "platform"
return R.Mul(R.Mul(v_1760, R.Get(c_1759, KG.k_fs)), ((V)(0.5D)));
}
goto case 19;
case 19:
{
#line 814 "platform"
return v_1760;
}
break;
}
}
}
}
goto case 1;
case 1:
{
#line 815 "platform"
{
V a_1761 = default;
V b_1762 = default;
#line 815 "platform"
a_1761 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1758, KG.k_a), c_1759);
b_1762 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1758, KG.k_b), c_1759);
#line 815 "platform"
return (((a_1761).IsNullish || (b_1762).IsNullish) ? V.Null : R.Add(a_1761, b_1762));
}
}
goto case 2;
case 2:
{
#line 816 "platform"
{
V a_1763 = default;
V b_1764 = default;
#line 816 "platform"
a_1763 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1758, KG.k_a), c_1759);
b_1764 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1758, KG.k_b), c_1759);
#line 816 "platform"
return (((a_1763).IsNullish || (b_1764).IsNullish) ? V.Null : R.Sub(a_1763, b_1764));
}
}
goto case 3;
case 3:
{
#line 817 "platform"
{
V a_1765 = default;
V b_1766 = default;
#line 817 "platform"
a_1765 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1758, KG.k_a), c_1759);
b_1766 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1758, KG.k_b), c_1759);
#line 817 "platform"
return (((a_1765).IsNullish || (b_1766).IsNullish) ? V.Null : R.Mul(a_1765, b_1766));
}
}
goto case 4;
case 4:
{
#line 818 "platform"
{
V a_1767 = default;
V b_1768 = default;
#line 818 "platform"
a_1767 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1758, KG.k_a), c_1759);
b_1768 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1758, KG.k_b), c_1759);
#line 818 "platform"
return ((((a_1767).IsNullish || (b_1768).IsNullish) || R.SEq(b_1768, ((V)0))) ? V.Null : R.Div(a_1767, b_1768));
}
}
goto case 5;
case 5:
{
#line 819 "platform"
{
V r_1769 = default;
#line 819 "platform"
r_1769 = ((V)double.PositiveInfinity);
#line 819 "platform"
{
foreach (V _it3847 in R.Iter(R.Get(e_1758, KG.k_a)))
{
V x_1770 = default;
x_1770 = _it3847;
{
V v_1771 = default;
#line 819 "platform"
v_1771 = R.Call(__evalExpr_184, V.Undef, x_1770, c_1759);
#line 819 "platform"
if ((v_1771).IsNullish)
{
#line 819 "platform"
return V.Null;
}
#line 819 "platform"
r_1769 = R.CallM(GL.c_Math.Get(), KG.k_min, r_1769, v_1771);
}
}
}
#line 819 "platform"
return r_1769;
}
}
goto case 6;
case 6:
{
#line 820 "platform"
{
V r_1772 = default;
#line 820 "platform"
r_1772 = R.Neg(((V)double.PositiveInfinity));
#line 820 "platform"
{
foreach (V _it3848 in R.Iter(R.Get(e_1758, KG.k_a)))
{
V x_1773 = default;
x_1773 = _it3848;
{
V v_1774 = default;
#line 820 "platform"
v_1774 = R.Call(__evalExpr_184, V.Undef, x_1773, c_1759);
#line 820 "platform"
if ((v_1774).IsNullish)
{
#line 820 "platform"
return V.Null;
}
#line 820 "platform"
r_1772 = R.CallM(GL.c_Math.Get(), KG.k_max, r_1772, v_1774);
}
}
}
#line 820 "platform"
return r_1772;
}
}
goto case 7;
case 7:
{
#line 821 "platform"
{
V a_1775 = default;
V b_1776 = default;
V d_1777 = default;
#line 821 "platform"
a_1775 = R.Call(__evalExpr_184, V.Undef, R.GetI(R.Get(e_1758, KG.k_a), ((V)0)), c_1759);
b_1776 = R.Call(__evalExpr_184, V.Undef, R.GetI(R.Get(e_1758, KG.k_a), ((V)1)), c_1759);
d_1777 = R.Call(__evalExpr_184, V.Undef, R.GetI(R.Get(e_1758, KG.k_a), ((V)2)), c_1759);
#line 821 "platform"
if ((((a_1775).IsNullish || (b_1776).IsNullish) || (d_1777).IsNullish))
{
#line 821 "platform"
return V.Null;
}
#line 821 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_max, a_1775, R.CallM(GL.c_Math.Get(), KG.k_min, b_1776, d_1777));
}
}
goto case 8;
case 8:
{
#line 822 "platform"
{
V sa_1778 = default;
#line 822 "platform"
sa_1778 = R.GetI(__safeArea_185, R.Get(e_1758, KG.k_n));
#line 822 "platform"
if (!(sa_1778).IsUndef)
{
#line 822 "platform"
return sa_1778;
}
#line 822 "platform"
return (R.T(R.Get(e_1758, KG.k_fb)) ? R.Call(__evalExpr_184, V.Undef, R.Get(e_1758, KG.k_fb), c_1759) : ((V)0));
}
}
break;
}
}
#line 823 "platform"
return V.Null;
return V.Undef;
}));
#line 825 "platform"
__rootFs_186 = R.Ctor(R.Fn("__rootFs", 0, (V th3849) => {
V r_1779 = default;
#line 825 "platform"
r_1779 = R.Get(document_385, KG.k_documentElement);
#line 825 "platform"
return ((R.T(r_1779) && R.T(R.Get(r_1779, KG.k__cs))) ? R.Get(R.Get(r_1779, KG.k__cs), KG.k___fs) : ((V)16));
return V.Undef;
}));
#line 827 "platform"
getComputedStyle_187 = R.Ctor(R.Fn("getComputedStyle", 2, (V th3850, V el_1780, V pe_1781) => {
V _t3851 = default, _t3852 = default, _t3853 = default, _t3854 = default;
V cs_1782 = default;
V b_1783 = default;
V o_1784 = default;
#line 827 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 827 "platform"
cs_1782 = (R.T(_t3851 = (R.T(_t3852 = (R.T(_t3853 = (R.T(_t3854 = pe_1781) ? R.Get(el_1780, KG.k__pe) : _t3854)) ? R.GetI(R.Get(el_1780, KG.k__pe), R.CallM(pe_1781, KG.k_replace, ((V)R.Re(":", "g")), ((V)""))) : _t3853)) ? _t3852 : R.Get(el_1780, KG.k__cs))) ? _t3851 : ((V)JsObject.New()));
#line 827 "platform"
b_1783 = R.Get(el_1780, KG.k__box);
#line 828 "platform"
o_1784 = ((V)JsObject.New().P(KG.k_getPropertyValue, R.Ctor(R.Fn("getPropertyValue", 1, (V th3855, V p_1785) => {
V _t3856 = default, _t3857 = default;
V v_1786 = default;
#line 828 "platform"
if (R.T(R.CallM(p_1785, KG.k_startsWith, ((V)"--"))))
{
#line 828 "platform"
return (R.T(_t3856 = R.GetI(cs_1782, p_1785)) ? _t3856 : ((V)""));
}
#line 828 "platform"
if ((R.SEq(p_1785, ((V)"width")) && R.T(b_1783)))
{
#line 828 "platform"
return R.Add(R.Get(b_1783, KG.k_cwid), ((V)"px"));
}
#line 828 "platform"
if ((R.SEq(p_1785, ((V)"height")) && R.T(b_1783)))
{
#line 828 "platform"
return R.Add(R.Get(b_1783, KG.k_chei), ((V)"px"));
}
#line 828 "platform"
if (R.SEq(p_1785, ((V)"font-size")))
{
#line 828 "platform"
return R.Add((R.T(_t3857 = R.Get(cs_1782, KG.k___fs)) ? _t3857 : ((V)16)), ((V)"px"));
}
#line 828 "platform"
v_1786 = R.GetI(cs_1782, p_1785);
#line 828 "platform"
if ((v_1786).IsUndef)
{
#line 828 "platform"
return ((V)"");
}
#line 828 "platform"
if (R.T(R.CallM(((V)R.Re("color$", "")), KG.k_test, p_1785)))
{
V c_1787 = default;
#line 828 "platform"
c_1787 = R.Call(__parseColor_38, V.Undef, v_1786);
#line 828 "platform"
if (R.T(c_1787))
{
#line 828 "platform"
return (R.Ge(R.GetI(c_1787, ((V)3)), ((V)1)) ? R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(((V)"rgb("), R.GetI(c_1787, ((V)0))), ((V)", ")), R.GetI(c_1787, ((V)1))), ((V)", ")), R.GetI(c_1787, ((V)2))), ((V)")")) : R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(((V)"rgba("), R.GetI(c_1787, ((V)0))), ((V)", ")), R.GetI(c_1787, ((V)1))), ((V)", ")), R.GetI(c_1787, ((V)2))), ((V)", ")), R.GetI(c_1787, ((V)3))), ((V)")")));
}
}
#line 828 "platform"
return v_1786;
return V.Undef;
}))));
#line 829 "platform"
return R.New(GL.c_Proxy.Get(), o_1784, ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 2, (V th3858, V t_1788, V p_1789) => {
#line 829 "platform"
if (R.In(p_1789, t_1788))
{
#line 829 "platform"
return R.GetI(t_1788, p_1789);
}
#line 829 "platform"
if (R.SNe(((V)R.TypeOf(p_1789)), ((V)"string")))
{
#line 829 "platform"
return V.Undef;
}
#line 829 "platform"
return R.CallM(t_1788, KG.k_getPropertyValue, (R.T(R.CallM(p_1789, KG.k_startsWith, ((V)"--"))) ? p_1789 : R.Call(__camelToKebab_104, V.Undef, p_1789)));
return V.Undef;
})))));
return V.Undef;
}));
#line 835 "platform"
__layoutNow_193 = R.Ctor(R.Fn("__layoutNow", 0, (V th3859) => {
V _t3861 = default, _t3862 = default;
#line 835 "platform"
if ((R.SEq(__layoutVer_188, __domVersion_75) && !R.T(__layoutForce_194)))
{
#line 835 "platform"
return V.Undef;
}
#line 835 "platform"
__layoutForce_194 = V.False;
#line 835 "platform"
__layoutVer_188 = __domVersion_75;
#line 835 "platform"
R.PostInc(ref __layoutCount_189, 1);
#line 835 "platform"
try
{
#line 835 "platform"
R.Call(__computeAll_174, V.Undef);
#line 835 "platform"
R.Call(__layoutRoot_215, V.Undef);
}
catch (Exception _ex3860)
{
V e_1790 = R.Caught(_ex3860);
#line 835 "platform"
R.CallM(GL.c_console.Get(), KG.k_error, R.Add(((V)"layout error "), (R.T(_t3861 = (R.T(_t3862 = e_1790) ? R.Get(e_1790, KG.k_stack) : _t3862)) ? _t3861 : e_1790)));
}
#line 835 "platform"
R.Call(__touchPaint_262, V.Undef);
return V.Undef;
}));
#line 838 "platform"
__fontOf_196 = R.Ctor(R.Fn("__fontOf", 1, (V th3863, V cs_1794) => {
V w_1795 = default;
V st_1796 = default;
#line 838 "platform"
w_1795 = R.Get(cs_1794, KG.k103_font_u2dweight);
#line 838 "platform"
if ((R.SEq(w_1795, ((V)"bold")) || R.SEq(w_1795, ((V)"bolder"))))
{
#line 838 "platform"
w_1795 = ((V)"700");
}
else
{
#line 838 "platform"
if ((R.SEq(w_1795, ((V)"normal")) || R.SEq(w_1795, ((V)"lighter"))))
{
#line 838 "platform"
w_1795 = ((V)"400");
}
}
#line 838 "platform"
st_1796 = ((R.SEq(R.Get(cs_1794, KG.k102_font_u2dstyle), ((V)"italic")) || R.SEq(R.Get(cs_1794, KG.k102_font_u2dstyle), ((V)"oblique"))) ? ((V)"italic ") : ((V)""));
#line 838 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Add(st_1796, w_1795), ((V)" ")), R.Pos(R.CallM(R.Get(cs_1794, KG.k___fs), KG.k_toFixed, ((V)3)))), ((V)"px ")), R.Get(cs_1794, KG.k107_font_u2dfamily));
return V.Undef;
}));
#line 840 "platform"
__fontMetrics_198 = R.Ctor(R.Fn("__fontMetrics", 1, (V th3864, V font_1797) => {
V _t3865 = default;
V m_1798 = default;
V t_1799 = default;
#line 840 "platform"
m_1798 = R.CallM(__fmCache_197, KG.k_get, font_1797);
#line 840 "platform"
if (R.T(m_1798))
{
#line 840 "platform"
return m_1798;
}
#line 840 "platform"
t_1799 = R.CallM(R.CallM(R.CallM(__H_1, KG.k_measure, font_1797, ((V)"")), KG.k_split, ((V)",")), KG.k_map, GL.c_Number.Get());
#line 840 "platform"
m_1798 = ((V)JsObject.New().P(KG.k_asc, R.GetI(t_1799, ((V)5))).P(KG.k_desc, R.GetI(t_1799, ((V)6))).P(KG.k_gap, (R.T(_t3865 = R.GetI(t_1799, ((V)7))) ? _t3865 : ((V)0))));
#line 840 "platform"
R.CallM(__fmCache_197, KG.k_set, font_1797, m_1798);
#line 840 "platform"
return m_1798;
return V.Undef;
}));
#line 841 "platform"
__lineHeight_199 = R.Ctor(R.Fn("__lineHeight", 2, (V th3866, V cs_1800, V fm_1801) => {
V v_1802 = default;
#line 841 "platform"
v_1802 = R.Get(cs_1800, KG.k105_line_u2dheight);
#line 841 "platform"
if ((R.SEq(v_1802, ((V)"normal")) || !R.T(v_1802)))
{
#line 841 "platform"
return R.Add(R.Add(R.Get(fm_1801, KG.k_asc), R.Get(fm_1801, KG.k_desc)), R.Get(fm_1801, KG.k_gap));
}
#line 841 "platform"
if (R.T(R.CallM(((V)R.Re("^[\\d.]+$", "")), KG.k_test, v_1802)))
{
#line 841 "platform"
return R.Mul(R.Call(GL.c_parseFloat.Get(), V.Undef, v_1802), R.Get(cs_1800, KG.k___fs));
}
#line 841 "platform"
return R.Call(__px_195, V.Undef, v_1802, ((V)JsObject.New().P(KG.k_pct, R.Get(cs_1800, KG.k___fs)).P(KG.k_fs, R.Get(cs_1800, KG.k___fs))));
return V.Undef;
}));
#line 842 "platform"
__textW_200 = R.Ctor(R.Fn("__textW", 3, (V th3867, V font_1803, V s_1804, V ls_1805) => {
V w_1806 = default;
#line 842 "platform"
if (!R.T(s_1804))
{
#line 842 "platform"
return ((V)0);
}
#line 842 "platform"
w_1806 = R.Get(R.Call(__measure_64, V.Undef, font_1803, s_1804), KG.k_width);
#line 842 "platform"
if (R.T(ls_1805))
{
#line 842 "platform"
w_1806 = R.Add(w_1806, R.Mul(ls_1805, R.Get(((V)R.ArrSpread(R.Sp(s_1804))), KG.k_length)));
}
#line 842 "platform"
return w_1806;
return V.Undef;
}));
#line 843 "platform"
__ls_201 = R.Ctor(R.Fn("__ls", 1, (V th3868, V cs_1807) => {
V v_1808 = default;
#line 843 "platform"
v_1808 = R.Get(cs_1807, KG.k175_letter_u2dspaci);
#line 843 "platform"
if ((!R.T(v_1808) || R.SEq(v_1808, ((V)"normal"))))
{
#line 843 "platform"
return ((V)0);
}
#line 843 "platform"
return R.Call(__px_195, V.Undef, v_1808, ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_1807, KG.k___fs))));
return V.Undef;
}));
#line 844 "platform"
__isBlockLevel_202 = R.Ctor(R.Fn("__isBlockLevel", 1, (V th3869, V cs_1809) => {
V _t3870 = default, _t3871 = default, _t3872 = default, _t3873 = default, _t3874 = default;
V d_1810 = default;
#line 844 "platform"
d_1810 = R.Get(cs_1809, KG.k_display);
#line 844 "platform"
return (R.T(_t3870 = (R.T(_t3871 = (R.T(_t3872 = (R.T(_t3873 = (R.T(_t3874 = V.Bool(R.SEq(d_1810, ((V)"block")))) ? _t3874 : V.Bool(R.SEq(d_1810, ((V)"flex"))))) ? _t3873 : V.Bool(R.SEq(d_1810, ((V)"grid"))))) ? _t3872 : V.Bool(R.SEq(d_1810, ((V)"list-item"))))) ? _t3871 : V.Bool(R.SEq(d_1810, ((V)"table"))))) ? _t3870 : V.Bool(R.SEq(d_1810, ((V)"flow-root"))));
return V.Undef;
}));
#line 845 "platform"
__isAbs_203 = R.Ctor(R.Fn("__isAbs", 1, (V th3875, V cs_1811) => {
V _t3876 = default;
#line 845 "platform"
return (R.T(_t3876 = V.Bool(R.SEq(R.Get(cs_1811, KG.k_position), ((V)"absolute")))) ? _t3876 : V.Bool(R.SEq(R.Get(cs_1811, KG.k_position), ((V)"fixed"))));
return V.Undef;
}));
#line 847 "platform"
__isReplaced_205 = R.Ctor(R.Fn("__isReplaced", 1, (V th3877, V e_1812) => {
#line 847 "platform"
return R.CallM(__REPLACED_204, KG.k_has, R.Get(e_1812, KG.k__tag));
return V.Undef;
}));
#line 848 "platform"
__inner_206 = R.Ctor(R.Fn("__inner", 1, (V th3878, V cs_1813) => {
V d_1814 = default;
#line 848 "platform"
d_1814 = R.Get(cs_1813, KG.k_display);
#line 848 "platform"
if ((R.SEq(d_1814, ((V)"flex")) || R.SEq(d_1814, ((V)"inline-flex"))))
{
#line 848 "platform"
return ((V)"flex");
}
#line 848 "platform"
if ((R.SEq(d_1814, ((V)"grid")) || R.SEq(d_1814, ((V)"inline-grid"))))
{
#line 848 "platform"
return ((V)"grid");
}
#line 848 "platform"
return ((V)"flow");
return V.Undef;
}));
#line 849 "platform"
__blockify_207 = R.Ctor(R.Fn("__blockify", 1, (V th3879, V d_1815) => {
#line 849 "platform"
if (((R.SEq(d_1815, ((V)"inline")) || R.SEq(d_1815, ((V)"inline-block"))) || (R.SEq(d_1815, ((V)"contents")) && false)))
{
#line 849 "platform"
return ((V)"block");
}
#line 849 "platform"
if (R.SEq(d_1815, ((V)"inline-flex")))
{
#line 849 "platform"
return ((V)"flex");
}
#line 849 "platform"
if (R.SEq(d_1815, ((V)"inline-grid")))
{
#line 849 "platform"
return ((V)"grid");
}
#line 849 "platform"
return d_1815;
return V.Undef;
}));
#line 850 "platform"
__edges_208 = R.Ctor(R.Fn("__edges", 3, (V th3880, V e_1816, V cs_1817, V cbW_1818) => {
V c_1819 = default;
V bw_1820 = default;
V m_1821 = default;
#line 850 "platform"
c_1819 = ((V)JsObject.New().P(KG.k_pct, cbW_1818).P(KG.k_fs, R.Get(cs_1817, KG.k___fs)));
#line 850 "platform"
bw_1820 = ((V)R.Fn("bw", 1, (V _ath3881, V s_1822) => {
V st_1823 = default;
V w_1824 = default;
#line 850 "platform"
st_1823 = R.GetI(cs_1817, R.Add(R.Add(((V)"border-"), s_1822), ((V)"-style")));
#line 850 "platform"
if ((R.SEq(st_1823, ((V)"none")) || R.SEq(st_1823, ((V)"hidden"))))
{
#line 850 "platform"
return ((V)0);
}
#line 850 "platform"
w_1824 = R.GetI(cs_1817, R.Add(R.Add(((V)"border-"), s_1822), ((V)"-width")));
#line 850 "platform"
if (R.SEq(w_1824, ((V)"thin")))
{
#line 850 "platform"
return ((V)1);
}
#line 850 "platform"
if (R.SEq(w_1824, ((V)"medium")))
{
#line 850 "platform"
return ((V)3);
}
#line 850 "platform"
if (R.SEq(w_1824, ((V)"thick")))
{
#line 850 "platform"
return ((V)5);
}
#line 850 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(__px_195, V.Undef, w_1824, c_1819));
return V.Undef;
}));
#line 851 "platform"
m_1821 = ((V)R.Fn("m", 1, (V _ath3882, V s_1825) => {
V v_1826 = default;
#line 851 "platform"
v_1826 = R.GetI(cs_1817, R.Add(((V)"margin-"), s_1825));
#line 851 "platform"
return (R.SEq(v_1826, ((V)"auto")) ? ((V)"auto") : R.Call(__px_195, V.Undef, v_1826, c_1819));
return V.Undef;
}));
#line 852 "platform"
return ((V)JsObject.New().P(KG.k_mt, R.Call(m_1821, V.Undef, ((V)"top"))).P(KG.k_mr, R.Call(m_1821, V.Undef, ((V)"right"))).P(KG.k_mb, R.Call(m_1821, V.Undef, ((V)"bottom"))).P(KG.k_ml, R.Call(m_1821, V.Undef, ((V)"left"))).P(KG.k_pt, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(__px_195, V.Undef, R.Get(cs_1817, KG.k181_padding_u2dtop), c_1819))).P(KG.k_pr, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(__px_195, V.Undef, R.Get(cs_1817, KG.k183_padding_u2drigh), c_1819))).P(KG.k_pb, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(__px_195, V.Undef, R.Get(cs_1817, KG.k185_padding_u2dbott), c_1819))).P(KG.k_pl, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(__px_195, V.Undef, R.Get(cs_1817, KG.k187_padding_u2dleft), c_1819))).P(KG.k_bt, R.Call(bw_1820, V.Undef, ((V)"top"))).P(KG.k_br, R.Call(bw_1820, V.Undef, ((V)"right"))).P(KG.k_bb, R.Call(bw_1820, V.Undef, ((V)"bottom"))).P(KG.k_bl, R.Call(bw_1820, V.Undef, ((V)"left"))));
return V.Undef;
}));
#line 853 "platform"
__mnum_209 = R.Ctor(R.Fn("__mnum", 1, (V th3883, V v_1827) => {
#line 853 "platform"
return (R.SEq(v_1827, ((V)"auto")) ? ((V)0) : v_1827);
return V.Undef;
}));
#line 854 "platform"
__specW_210 = R.Ctor(R.Fn("__specW", 4, (V th3884, V e_1828, V cs_1829, V cbW_1830, V E_1831) => {
V v_1832 = default;
V r_1833 = default;
#line 854 "platform"
v_1832 = R.Get(cs_1829, KG.k_width);
#line 854 "platform"
r_1833 = R.Call(__lenEval_182, V.Undef, v_1832, ((V)JsObject.New().P(KG.k_pct, cbW_1830).P(KG.k_fs, R.Get(cs_1829, KG.k___fs))));
#line 854 "platform"
if ((r_1833).IsNullish)
{
#line 854 "platform"
return V.Null;
}
#line 854 "platform"
if ((R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, v_1832)) && (cbW_1830).IsNullish))
{
#line 854 "platform"
return V.Null;
}
#line 854 "platform"
return (R.SEq(R.Get(cs_1829, KG.k192_box_u2dsizing), ((V)"border-box")) ? r_1833 : R.Add(R.Add(R.Add(R.Add(r_1833, R.Get(E_1831, KG.k_pl)), R.Get(E_1831, KG.k_pr)), R.Get(E_1831, KG.k_bl)), R.Get(E_1831, KG.k_br)));
return V.Undef;
}));
#line 855 "platform"
__specH_211 = R.Ctor(R.Fn("__specH", 4, (V th3885, V e_1834, V cs_1835, V cbH_1836, V E_1837) => {
V v_1838 = default;
V r_1839 = default;
#line 855 "platform"
v_1838 = R.Get(cs_1835, KG.k_height);
#line 855 "platform"
if ((R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, v_1838)) && (cbH_1836).IsNullish))
{
#line 855 "platform"
return V.Null;
}
#line 855 "platform"
r_1839 = R.Call(__lenEval_182, V.Undef, v_1838, ((V)JsObject.New().P(KG.k_pct, cbH_1836).P(KG.k_fs, R.Get(cs_1835, KG.k___fs))));
#line 855 "platform"
if ((r_1839).IsNullish)
{
#line 855 "platform"
return V.Null;
}
#line 855 "platform"
return (R.SEq(R.Get(cs_1835, KG.k192_box_u2dsizing), ((V)"border-box")) ? r_1839 : R.Add(R.Add(R.Add(R.Add(r_1839, R.Get(E_1837, KG.k_pt)), R.Get(E_1837, KG.k_pb)), R.Get(E_1837, KG.k_bt)), R.Get(E_1837, KG.k_bb)));
return V.Undef;
}));
#line 856 "platform"
__clampW_212 = R.Ctor(R.Fn("__clampW", 4, (V th3886, V w_1840, V cs_1841, V cbW_1842, V E_1843) => {
V c_1844 = default;
V bb_1845 = default;
V adj_1846 = default;
V mx_1847 = default;
V mn_1848 = default;
#line 856 "platform"
c_1844 = ((V)JsObject.New().P(KG.k_pct, cbW_1842).P(KG.k_fs, R.Get(cs_1841, KG.k___fs)));
#line 856 "platform"
bb_1845 = V.Bool(R.SEq(R.Get(cs_1841, KG.k192_box_u2dsizing), ((V)"border-box")));
#line 856 "platform"
adj_1846 = (R.T(bb_1845) ? ((V)0) : R.Add(R.Add(R.Add(R.Get(E_1843, KG.k_pl), R.Get(E_1843, KG.k_pr)), R.Get(E_1843, KG.k_bl)), R.Get(E_1843, KG.k_br)));
#line 856 "platform"
mx_1847 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1841, KG.k194_max_u2dwidth), c_1844);
#line 856 "platform"
if ((!(mx_1847).IsNullish && !(R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, R.Get(cs_1841, KG.k194_max_u2dwidth))) && (cbW_1842).IsNullish)))
{
#line 856 "platform"
w_1840 = R.CallM(GL.c_Math.Get(), KG.k_min, w_1840, R.Add(mx_1847, adj_1846));
}
#line 856 "platform"
mn_1848 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1841, KG.k195_min_u2dwidth), c_1844);
#line 856 "platform"
if ((!(mn_1848).IsNullish && !(R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, R.Get(cs_1841, KG.k195_min_u2dwidth))) && (cbW_1842).IsNullish)))
{
#line 856 "platform"
w_1840 = R.CallM(GL.c_Math.Get(), KG.k_max, w_1840, R.Add(mn_1848, adj_1846));
}
#line 856 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_max, w_1840, R.Add(R.Add(R.Add(R.Get(E_1843, KG.k_pl), R.Get(E_1843, KG.k_pr)), R.Get(E_1843, KG.k_bl)), R.Get(E_1843, KG.k_br)));
return V.Undef;
}));
#line 857 "platform"
__clampH_213 = R.Ctor(R.Fn("__clampH", 4, (V th3887, V h_1849, V cs_1850, V cbH_1851, V E_1852) => {
V c_1853 = default;
V bb_1854 = default;
V adj_1855 = default;
V mxv_1856 = default;
V mnv_1857 = default;
#line 857 "platform"
c_1853 = ((V)JsObject.New().P(KG.k_pct, cbH_1851).P(KG.k_fs, R.Get(cs_1850, KG.k___fs)));
#line 857 "platform"
bb_1854 = V.Bool(R.SEq(R.Get(cs_1850, KG.k192_box_u2dsizing), ((V)"border-box")));
#line 857 "platform"
adj_1855 = (R.T(bb_1854) ? ((V)0) : R.Add(R.Add(R.Add(R.Get(E_1852, KG.k_pt), R.Get(E_1852, KG.k_pb)), R.Get(E_1852, KG.k_bt)), R.Get(E_1852, KG.k_bb)));
#line 857 "platform"
mxv_1856 = R.Get(cs_1850, KG.k196_max_u2dheight);
#line 857 "platform"
if (!(R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, mxv_1856)) && (cbH_1851).IsNullish))
{
V mx_1858 = default;
#line 857 "platform"
mx_1858 = R.Call(__lenEval_182, V.Undef, mxv_1856, c_1853);
#line 857 "platform"
if (!(mx_1858).IsNullish)
{
#line 857 "platform"
h_1849 = R.CallM(GL.c_Math.Get(), KG.k_min, h_1849, R.Add(mx_1858, adj_1855));
}
}
#line 857 "platform"
mnv_1857 = R.Get(cs_1850, KG.k197_min_u2dheight);
#line 857 "platform"
if (!(R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, mnv_1857)) && (cbH_1851).IsNullish))
{
V mn_1859 = default;
#line 857 "platform"
mn_1859 = R.Call(__lenEval_182, V.Undef, mnv_1857, c_1853);
#line 857 "platform"
if (!(mn_1859).IsNullish)
{
#line 857 "platform"
h_1849 = R.CallM(GL.c_Math.Get(), KG.k_max, h_1849, R.Add(mn_1859, adj_1855));
}
}
#line 857 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_max, h_1849, R.Add(R.Add(R.Add(R.Get(E_1852, KG.k_pt), R.Get(E_1852, KG.k_pb)), R.Get(E_1852, KG.k_bt)), R.Get(E_1852, KG.k_bb)));
return V.Undef;
}));
#line 858 "platform"
__aspect_214 = R.Ctor(R.Fn("__aspect", 1, (V th3888, V cs_1860) => {
V v_1861 = default;
V p_1862 = default;
#line 858 "platform"
v_1861 = R.Get(cs_1860, KG.k198_aspect_u2dratio);
#line 858 "platform"
if ((!R.T(v_1861) || R.SEq(v_1861, ((V)"auto"))))
{
#line 858 "platform"
return V.Null;
}
#line 858 "platform"
p_1862 = R.CallM(R.CallM(R.CallM(R.CallM(v_1861, KG.k_replace, ((V)"auto"), ((V)"")), KG.k_trim), KG.k_split, ((V)"/")), KG.k_map, ((V)R.Fn("", 1, (V _ath3889, V x_1863) => {
return R.Call(GL.c_parseFloat.Get(), V.Undef, x_1863);
})));
#line 858 "platform"
if (!R.T(R.GetI(p_1862, ((V)0))))
{
#line 858 "platform"
return V.Null;
}
#line 858 "platform"
return ((R.Gt(R.Get(p_1862, KG.k_length), ((V)1)) && R.T(R.GetI(p_1862, ((V)1)))) ? R.Div(R.GetI(p_1862, ((V)0)), R.GetI(p_1862, ((V)1))) : R.GetI(p_1862, ((V)0)));
return V.Undef;
}));
#line 860 "platform"
__layoutRoot_215 = R.Ctor(R.Fn("__layoutRoot", 0, (V th3890) => {
V _t3891 = default, _t3892 = default;
V W_1864 = default;
V H_1865 = default;
V root_1866 = default;
V vp_1867 = default;
V st_1868 = default;
#line 860 "platform"
W_1864 = R.Get(window_2, KG.k_innerWidth);
H_1865 = R.Get(window_2, KG.k_innerHeight);
#line 860 "platform"
root_1866 = R.Get(document_385, KG.k_documentElement);
#line 860 "platform"
__icache_192 = R.New(GL.c_Map.Get());
#line 860 "platform"
__absQ_190 = ((V)R.Arr());
#line 861 "platform"
vp_1867 = ((V)JsObject.New().P(KG.k_el, V.Null).P(KG.k_abs, ((V)R.Arr())));
#line 861 "platform"
R.CallM(__absQ_190, KG.k_push, vp_1867);
#line 862 "platform"
if (R.SEq(R.Get(R.Get(root_1866, KG.k__cs), KG.k_display), ((V)"none")))
{
#line 862 "platform"
return V.Undef;
}
#line 863 "platform"
R.CallN(__layoutBlockLevel_219, V.Undef, root_1866, ((V)0), ((V)0), W_1864, H_1865, ((V)JsObject.New().P(KG.k_vp, vp_1867)));
#line 864 "platform"
R.Call(__flushAbs_216, V.Undef, vp_1867, ((V)0), ((V)0), W_1864, H_1865);
#line 864 "platform"
__absQ_190 = V.Null;
#line 865 "platform"
st_1868 = ((V)R.Arr(root_1866));
#line 865 "platform"
while (R.T(R.Get(st_1868, KG.k_length)))
{
V n_1869 = default;
V b_1870 = default;
#line 865 "platform"
n_1869 = R.CallM(st_1868, KG.k_pop);
#line 865 "platform"
b_1870 = R.Get(n_1869, KG.k__box);
#line 865 "platform"
if (((R.T(b_1870) && (R.T(R.Get(b_1870, KG.k__relDx)) || R.T(R.Get(b_1870, KG.k__relDy)))) && !R.T(R.Get(b_1870, KG.k__relDone))))
{
#line 865 "platform"
R.Call(__shiftBox_218, V.Undef, n_1869, (R.T(_t3891 = R.Get(b_1870, KG.k__relDx)) ? _t3891 : ((V)0)), (R.T(_t3892 = R.Get(b_1870, KG.k__relDy)) ? _t3892 : ((V)0)));
}
#line 865 "platform"
{
foreach (V _it3893 in R.Iter(R.Get(n_1869, KG.k_childNodes)))
{
V c_1871 = default;
c_1871 = _it3893;
{
#line 865 "platform"
if ((R.SEq(R.Get(c_1871, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_1871, KG.k__box))))
{
#line 865 "platform"
R.CallM(st_1868, KG.k_push, c_1871);
}
}
}
}
}
return V.Undef;
}));
#line 866 "platform"
__flushAbs_216 = R.Ctor(R.Fn("__flushAbs", 5, (V th3894, V holder_1872, V x_1873, V y_1874, V w_1875, V h_1876) => {
V list_1877 = default;
#line 867 "platform"
list_1877 = R.Get(holder_1872, KG.k_abs);
#line 867 "platform"
R.Set(holder_1872, KG.k_abs, ((V)R.Arr()));
#line 867 "platform"
{
foreach (V _it3895 in R.Iter(list_1877))
{
V it_1878 = default;
it_1878 = _it3895;
{
V e_1879 = default;
V fixed_1880 = default;
#line 867 "platform"
e_1879 = R.Get(it_1878, KG.k_el);
#line 867 "platform"
if (((!R.T(R.Get(e_1879, KG.k_isConnected)) || !R.T(R.Get(e_1879, KG.k__cs))) || R.SEq(R.Get(R.Get(e_1879, KG.k__cs), KG.k_display), ((V)"none"))))
{
#line 867 "platform"
continue;
}
#line 867 "platform"
fixed_1880 = V.Bool(R.SEq(R.Get(R.Get(e_1879, KG.k__cs), KG.k_position), ((V)"fixed")));
#line 867 "platform"
if (R.T(fixed_1880))
{
#line 867 "platform"
R.CallN(__layoutAbs_217, V.Undef, e_1879, ((V)0), ((V)0), GL.c_innerWidth.Get(), GL.c_innerHeight.Get(), it_1878);
}
else
{
#line 867 "platform"
R.CallN(__layoutAbs_217, V.Undef, e_1879, x_1873, y_1874, w_1875, h_1876, it_1878);
}
}
}
}
return V.Undef;
}));
#line 868 "platform"
__layoutAbs_217 = R.Ctor(R.Fn("__layoutAbs", 6, (V th3896, V e_1881, V cx_1882, V cy_1883, V cw_1884, V ch_1885, V it_1886) => {
V _t3897 = default, _t3898 = default;
V cs_1887 = default;
V E_1888 = default;
V c_1889 = default;
V cv_1890 = default;
V L_1891 = default;
V R_1892 = default;
V T_1893 = default;
V B_1894 = default;
V w_1895 = default;
V h_1896 = default;
V mh_1897 = default;
V mv_1898 = default;
V ar_1899 = default;
V x_1900 = default;
V fh_1901 = default;
V b_1902 = default;
V hh_1903 = default;
V y_1904 = default;
#line 868 "platform"
cs_1887 = R.Get(e_1881, KG.k__cs);
#line 868 "platform"
E_1888 = R.Call(__edges_208, V.Undef, e_1881, cs_1887, cw_1884);
#line 868 "platform"
c_1889 = ((V)JsObject.New().P(KG.k_pct, cw_1884).P(KG.k_fs, R.Get(cs_1887, KG.k___fs)));
cv_1890 = ((V)JsObject.New().P(KG.k_pct, ch_1885).P(KG.k_fs, R.Get(cs_1887, KG.k___fs)));
#line 869 "platform"
L_1891 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1887, KG.k_left), c_1889);
R_1892 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1887, KG.k_right), c_1889);
T_1893 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1887, KG.k_top), cv_1890);
B_1894 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1887, KG.k_bottom), cv_1890);
#line 870 "platform"
w_1895 = R.Call(__specW_210, V.Undef, e_1881, cs_1887, cw_1884, E_1888);
h_1896 = R.Call(__specH_211, V.Undef, e_1881, cs_1887, ch_1885, E_1888);
#line 870 "platform"
mh_1897 = R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_ml)), R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_mr)));
mv_1898 = R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_mt)), R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_mb)));
#line 871 "platform"
ar_1899 = R.Call(__aspect_214, V.Undef, cs_1887);
#line 872 "platform"
if (((((w_1895).IsNullish && !(L_1891).IsNullish) && !(R_1892).IsNullish) && !R.T(R.Call(__isReplaced_205, V.Undef, e_1881))))
{
#line 872 "platform"
w_1895 = R.Sub(R.Sub(R.Sub(cw_1884, L_1891), R_1892), mh_1897);
}
#line 873 "platform"
if (((((h_1896).IsNullish && !(T_1893).IsNullish) && !(B_1894).IsNullish) && !R.T(R.Call(__isReplaced_205, V.Undef, e_1881))))
{
#line 873 "platform"
h_1896 = R.Sub(R.Sub(R.Sub(ch_1885, T_1893), B_1894), mv_1898);
}
#line 874 "platform"
if ((((w_1895).IsNullish && !(h_1896).IsNullish) && R.T(ar_1899)))
{
#line 874 "platform"
w_1895 = R.Mul(h_1896, ar_1899);
}
#line 875 "platform"
if ((w_1895).IsNullish)
{
V ii_1905 = default;
V avail_1906 = default;
#line 875 "platform"
ii_1905 = R.Call(__intrinsic_223, V.Undef, e_1881);
#line 875 "platform"
avail_1906 = R.Sub(R.Sub(R.Sub(cw_1884, (R.T(_t3897 = L_1891) ? _t3897 : ((V)0))), (R.T(_t3898 = R_1892) ? _t3898 : ((V)0))), mh_1897);
#line 875 "platform"
w_1895 = (R.T(R.Call(__isReplaced_205, V.Undef, e_1881)) ? R.Get(R.Call(__replacedSize_221, V.Undef, e_1881, cs_1887, E_1888, cw_1884, ch_1885), KG.k_w) : R.CallM(GL.c_Math.Get(), KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(ii_1905, KG.k_min), avail_1906), R.Get(ii_1905, KG.k_max)));
}
#line 876 "platform"
w_1895 = R.Call(__clampW_212, V.Undef, w_1895, cs_1887, cw_1884, E_1888);
#line 877 "platform"
x_1900 = (!(L_1891).IsNullish ? R.Add(R.Add(cx_1882, L_1891), R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_ml))) : (!(R_1892).IsNullish ? R.Sub(R.Sub(R.Sub(R.Add(cx_1882, cw_1884), R_1892), R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_mr))), w_1895) : (!(R.Get(it_1886, KG.k_sx)).IsNullish ? R.Add(R.Get(it_1886, KG.k_sx), R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_ml))) : R.Add(cx_1882, R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_ml))))));
#line 878 "platform"
if ((((!(L_1891).IsNullish && !(R_1892).IsNullish) && R.SEq(R.Get(E_1888, KG.k_ml), ((V)"auto"))) && R.SEq(R.Get(E_1888, KG.k_mr), ((V)"auto"))))
{
#line 878 "platform"
x_1900 = R.Add(R.Add(cx_1882, L_1891), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Div(R.Sub(R.Sub(R.Sub(cw_1884, L_1891), R_1892), w_1895), ((V)2))));
}
#line 879 "platform"
fh_1901 = h_1896;
#line 879 "platform"
b_1902 = R.CallN(__layoutBlockLevel_219, V.Undef, e_1881, R.Sub(x_1900, R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_ml))), ((V)0), R.Add(w_1895, mh_1897), ch_1885, ((V)JsObject.New().P(KG.k_forceW, w_1895).P(KG.k_forceH, (!(fh_1901).IsNullish ? R.Call(__clampH_213, V.Undef, fh_1901, cs_1887, ch_1885, E_1888) : V.Null)).P(KG.k_cbHdef, ch_1885).P(KG.k_abs, V.True).P(KG.k_E, E_1888)));
#line 880 "platform"
hh_1903 = R.Get(b_1902, KG.k_bh);
#line 880 "platform"
y_1904 = (!(T_1893).IsNullish ? R.Add(R.Add(cy_1883, T_1893), R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_mt))) : (!(B_1894).IsNullish ? R.Sub(R.Sub(R.Sub(R.Add(cy_1883, ch_1885), B_1894), R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_mb))), hh_1903) : (!(R.Get(it_1886, KG.k_sy)).IsNullish ? R.Add(R.Get(it_1886, KG.k_sy), R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_mt))) : R.Add(cy_1883, R.Call(__mnum_209, V.Undef, R.Get(E_1888, KG.k_mt))))));
#line 881 "platform"
if ((((!(T_1893).IsNullish && !(B_1894).IsNullish) && R.SEq(R.Get(E_1888, KG.k_mt), ((V)"auto"))) && R.SEq(R.Get(E_1888, KG.k_mb), ((V)"auto"))))
{
#line 881 "platform"
y_1904 = R.Add(R.Add(cy_1883, T_1893), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Div(R.Sub(R.Sub(R.Sub(ch_1885, T_1893), B_1894), hh_1903), ((V)2))));
}
#line 882 "platform"
R.Call(__shiftBox_218, V.Undef, e_1881, R.Sub(x_1900, R.Get(b_1902, KG.k_bx)), R.Sub(y_1904, R.Get(b_1902, KG.k_by)));
return V.Undef;
}));
#line 883 "platform"
__shiftBox_218 = R.Ctor(R.Fn("__shiftBox", 3, (V th3899, V e_1907, V dx_1908, V dy_1909) => {
V st_1910 = default;
#line 883 "platform"
if ((!R.T(dx_1908) && !R.T(dy_1909)))
{
#line 883 "platform"
return V.Undef;
}
#line 883 "platform"
st_1910 = ((V)R.Arr(e_1907));
#line 883 "platform"
while (R.T(R.Get(st_1910, KG.k_length)))
{
V n_1911 = default;
V b_1912 = default;
#line 883 "platform"
n_1911 = R.CallM(st_1910, KG.k_pop);
#line 883 "platform"
b_1912 = R.Get(n_1911, KG.k__box);
#line 883 "platform"
if (R.T(b_1912))
{
#line 883 "platform"
R.Set(b_1912, KG.k_bx, R.Add(R.Get(b_1912, KG.k_bx), dx_1908));
#line 883 "platform"
R.Set(b_1912, KG.k_by, R.Add(R.Get(b_1912, KG.k_by), dy_1909));
#line 883 "platform"
if (R.T(R.Get(b_1912, KG.k_lines)))
{
#line 883 "platform"
{
foreach (V _it3900 in R.Iter(R.Get(b_1912, KG.k_lines)))
{
V ln_1913 = default;
ln_1913 = _it3900;
{
#line 883 "platform"
R.Set(ln_1913, KG.k_y, R.Add(R.Get(ln_1913, KG.k_y), dy_1909));
#line 883 "platform"
{
foreach (V _it3901 in R.Iter(R.Get(ln_1913, KG.k_frags)))
{
V f_1914 = default;
f_1914 = _it3901;
{
#line 883 "platform"
if (!(R.Get(f_1914, KG.k_x)).IsUndef)
{
#line 883 "platform"
R.Set(f_1914, KG.k_x, R.Add(R.Get(f_1914, KG.k_x), dx_1908));
#line 883 "platform"
R.Set(f_1914, KG.k_y, R.Add(R.Get(f_1914, KG.k_y), dy_1909));
}
}
}
}
}
}
}
}
#line 883 "platform"
if (R.T(R.Get(b_1912, KG.k_anonLines)))
{
#line 883 "platform"
{
foreach (V _it3902 in R.Iter(R.Get(b_1912, KG.k_anonLines)))
{
V L_1915 = default;
L_1915 = _it3902;
{
#line 883 "platform"
if (R.T(L_1915))
{
#line 883 "platform"
{
foreach (V _it3903 in R.Iter(L_1915))
{
V ln_1916 = default;
ln_1916 = _it3903;
{
#line 883 "platform"
R.Set(ln_1916, KG.k_y, R.Add(R.Get(ln_1916, KG.k_y), dy_1909));
#line 883 "platform"
{
foreach (V _it3904 in R.Iter(R.Get(ln_1916, KG.k_frags)))
{
V f_1917 = default;
f_1917 = _it3904;
{
#line 883 "platform"
if (!(R.Get(f_1917, KG.k_x)).IsUndef)
{
#line 883 "platform"
R.Set(f_1917, KG.k_x, R.Add(R.Get(f_1917, KG.k_x), dx_1908));
#line 883 "platform"
R.Set(f_1917, KG.k_y, R.Add(R.Get(f_1917, KG.k_y), dy_1909));
}
}
}
}
}
}
}
}
}
}
}
}
#line 883 "platform"
if (!(R.Get(b_1912, KG.k_contentBottom)).IsNullish)
{
#line 883 "platform"
R.Set(b_1912, KG.k_contentBottom, R.Add(R.Get(b_1912, KG.k_contentBottom), dy_1909));
}
#line 883 "platform"
if (!(R.Get(b_1912, KG.k_contentRight)).IsNullish)
{
#line 883 "platform"
R.Set(b_1912, KG.k_contentRight, R.Add(R.Get(b_1912, KG.k_contentRight), dx_1908));
}
}
#line 883 "platform"
{
foreach (V _it3905 in R.Iter(R.Get(n_1911, KG.k_childNodes)))
{
V c_1918 = default;
c_1918 = _it3905;
{
#line 883 "platform"
if (((R.SEq(R.Get(c_1918, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_1918, KG.k__box))) && !(R.T(R.Get(c_1918, KG.k__cs)) && R.SEq(R.Get(R.Get(c_1918, KG.k__cs), KG.k_position), ((V)"fixed")))))
{
#line 883 "platform"
R.CallM(st_1910, KG.k_push, c_1918);
}
}
}
}
}
return V.Undef;
}));
#line 886 "platform"
__layoutBlockLevel_219 = R.Ctor(R.Fn("__layoutBlockLevel", 6, (V th3906, V e_1919, V x_1920, V y_1921, V cbW_1922, V cbH_1923, V o_1924) => {
V _t3907 = default, _t3908 = default;
V cs_1925 = default;
V E_1926 = default;
V w_1927 = default;
V ml_1928 = default;
V mr_1929 = default;
V mt_1930 = default;
V mb_1931 = default;
V bx_1932 = default;
V by_1933 = default;
V cx_1934 = default;
V cy_1935 = default;
V cw_1936 = default;
V hSpec_1937 = default;
V chDef_1938 = default;
V box_1939 = default;
V positioned_1940 = default;
V holder_1941 = default;
V vp_1942 = default;
V contentH_1943 = default;
V inner_1944 = default;
V h_1945 = default;
#line 886 "platform"
o_1924 = (R.T(_t3907 = o_1924) ? _t3907 : ((V)JsObject.New()));
#line 886 "platform"
cs_1925 = R.Get(e_1919, KG.k__cs);
#line 886 "platform"
E_1926 = (R.T(_t3908 = R.Get(o_1924, KG.k_E)) ? _t3908 : R.Call(__edges_208, V.Undef, e_1919, cs_1925, cbW_1922));
#line 887 "platform"
w_1927 = (!(R.Get(o_1924, KG.k_forceW)).IsNullish ? R.Get(o_1924, KG.k_forceW) : V.Null);
#line 888 "platform"
if ((w_1927).IsNullish)
{
#line 888 "platform"
w_1927 = R.Call(__specW_210, V.Undef, e_1919, cs_1925, cbW_1922, E_1926);
#line 888 "platform"
if (((w_1927).IsNullish && R.T(R.Call(__isReplaced_205, V.Undef, e_1919))))
{
#line 888 "platform"
w_1927 = R.Get(R.Call(__replacedSize_221, V.Undef, e_1919, cs_1925, E_1926, cbW_1922, cbH_1923), KG.k_w);
}
#line 889 "platform"
if (((w_1927).IsNullish && R.T(R.Get(o_1924, KG.k_shrink))))
{
V ii_1946 = default;
V avail_1947 = default;
#line 889 "platform"
ii_1946 = R.Call(__intrinsic_223, V.Undef, e_1919);
#line 889 "platform"
avail_1947 = R.Sub(R.Sub((!(R.Get(o_1924, KG.k_availW)).IsNullish ? R.Get(o_1924, KG.k_availW) : cbW_1922), R.Call(__mnum_209, V.Undef, R.Get(E_1926, KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(E_1926, KG.k_mr)));
#line 889 "platform"
w_1927 = R.CallM(GL.c_Math.Get(), KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(ii_1946, KG.k_min), avail_1947), R.Get(ii_1946, KG.k_max));
}
#line 890 "platform"
if ((w_1927).IsNullish)
{
V ar_1948 = default;
V sh_1949 = default;
#line 890 "platform"
ar_1948 = R.Call(__aspect_214, V.Undef, cs_1925);
#line 890 "platform"
sh_1949 = R.Call(__specH_211, V.Undef, e_1919, cs_1925, cbH_1923, E_1926);
#line 890 "platform"
if (((R.T(ar_1948) && !(sh_1949).IsNullish) && !R.T(R.Get(o_1924, KG.k_stretchW))))
{
#line 890 "platform"
w_1927 = R.Mul(sh_1949, ar_1948);
}
else
{
#line 890 "platform"
w_1927 = R.Sub(R.Sub(cbW_1922, R.Call(__mnum_209, V.Undef, R.Get(E_1926, KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(E_1926, KG.k_mr)));
}
}
#line 891 "platform"
w_1927 = R.Call(__clampW_212, V.Undef, w_1927, cs_1925, cbW_1922, E_1926);
}
#line 893 "platform"
ml_1928 = R.Get(E_1926, KG.k_ml);
mr_1929 = R.Get(E_1926, KG.k_mr);
#line 893 "platform"
if ((!R.T(R.Get(o_1924, KG.k_noAutoMargin)) && !R.T(R.Get(o_1924, KG.k_abs))))
{
V free_1950 = default;
#line 893 "platform"
free_1950 = R.Sub(R.Sub(R.Sub(cbW_1922, w_1927), R.Call(__mnum_209, V.Undef, ml_1928)), R.Call(__mnum_209, V.Undef, mr_1929));
#line 893 "platform"
if ((R.SEq(ml_1928, ((V)"auto")) && R.SEq(mr_1929, ((V)"auto"))))
{
#line 893 "platform"
ml_1928 = (mr_1929 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Div(free_1950, ((V)2))));
}
else
{
#line 893 "platform"
if (R.SEq(ml_1928, ((V)"auto")))
{
#line 893 "platform"
ml_1928 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), free_1950);
}
else
{
#line 893 "platform"
if (R.SEq(mr_1929, ((V)"auto")))
{
#line 893 "platform"
mr_1929 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), free_1950);
}
}
}
}
#line 894 "platform"
ml_1928 = R.Call(__mnum_209, V.Undef, ml_1928);
#line 894 "platform"
mr_1929 = R.Call(__mnum_209, V.Undef, mr_1929);
#line 894 "platform"
mt_1930 = R.Call(__mnum_209, V.Undef, R.Get(E_1926, KG.k_mt));
mb_1931 = R.Call(__mnum_209, V.Undef, R.Get(E_1926, KG.k_mb));
#line 895 "platform"
bx_1932 = R.Add(x_1920, ml_1928);
by_1933 = R.Add(y_1921, mt_1930);
#line 895 "platform"
cx_1934 = R.Add(R.Add(bx_1932, R.Get(E_1926, KG.k_bl)), R.Get(E_1926, KG.k_pl));
cy_1935 = R.Add(R.Add(by_1933, R.Get(E_1926, KG.k_bt)), R.Get(E_1926, KG.k_pt));
#line 895 "platform"
cw_1936 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(R.Sub(R.Sub(w_1927, R.Get(E_1926, KG.k_bl)), R.Get(E_1926, KG.k_br)), R.Get(E_1926, KG.k_pl)), R.Get(E_1926, KG.k_pr)));
#line 896 "platform"
hSpec_1937 = (!(R.Get(o_1924, KG.k_forceH)).IsNullish ? R.Get(o_1924, KG.k_forceH) : R.Call(__specH_211, V.Undef, e_1919, cs_1925, cbH_1923, E_1926));
#line 897 "platform"
if ((hSpec_1937).IsNullish)
{
V ar_1951 = default;
#line 897 "platform"
ar_1951 = R.Call(__aspect_214, V.Undef, cs_1925);
#line 897 "platform"
if ((R.T(ar_1951) && !R.T(R.Get(o_1924, KG.k_forceHauto))))
{
#line 897 "platform"
hSpec_1937 = R.Div(w_1927, ar_1951);
}
}
#line 898 "platform"
if (((hSpec_1937).IsNullish && R.T(R.Call(__isReplaced_205, V.Undef, e_1919))))
{
#line 898 "platform"
hSpec_1937 = R.Get(R.CallN(__replacedSize_221, V.Undef, e_1919, cs_1925, E_1926, cbW_1922, cbH_1923, w_1927), KG.k_h);
}
#line 899 "platform"
if ((!(hSpec_1937).IsNullish && (R.Get(o_1924, KG.k_forceH)).IsNullish))
{
#line 899 "platform"
hSpec_1937 = R.Call(__clampH_213, V.Undef, hSpec_1937, cs_1925, cbH_1923, E_1926);
}
#line 900 "platform"
chDef_1938 = (!(hSpec_1937).IsNullish ? R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(R.Sub(R.Sub(hSpec_1937, R.Get(E_1926, KG.k_bt)), R.Get(E_1926, KG.k_bb)), R.Get(E_1926, KG.k_pt)), R.Get(E_1926, KG.k_pb))) : V.Null);
#line 901 "platform"
box_1939 = ((V)JsObject.New().P(KG.k_bx, bx_1932).P(KG.k_by, by_1933).P(KG.k_bw, w_1927).P(KG.k_bh, ((V)0)).P(KG.k_ml, ml_1928).P(KG.k_mr, mr_1929).P(KG.k_mt, mt_1930).P(KG.k_mb, mb_1931).P(KG.k_blw, R.Get(E_1926, KG.k_bl)).P(KG.k_brw, R.Get(E_1926, KG.k_br)).P(KG.k_btw, R.Get(E_1926, KG.k_bt)).P(KG.k_bbw, R.Get(E_1926, KG.k_bb)).P(KG.k_pl, R.Get(E_1926, KG.k_pl)).P(KG.k_pr, R.Get(E_1926, KG.k_pr)).P(KG.k_pt, R.Get(E_1926, KG.k_pt)).P(KG.k_pb, R.Get(E_1926, KG.k_pb)).P(KG.k_cw, ((V)0)).P(KG.k_ch, ((V)0)).P(KG.k_pw, ((V)0)).P(KG.k_ph, ((V)0)).P(KG.k_lines, V.Null).P(KG.k_baseline, V.Null));
#line 902 "platform"
R.Set(e_1919, KG.k__box, box_1939);
#line 903 "platform"
positioned_1940 = V.Bool(R.SNe(R.Get(cs_1925, KG.k_position), ((V)"static")));
#line 903 "platform"
holder_1941 = (R.T(positioned_1940) ? ((V)JsObject.New().P(KG.k_el, e_1919).P(KG.k_abs, ((V)R.Arr()))) : V.Null);
#line 903 "platform"
vp_1942 = R.Get(o_1924, KG.k_vp);
#line 904 "platform"
if (R.T(holder_1941))
{
#line 904 "platform"
R.CallM(__absQ_190, KG.k_push, holder_1941);
}
#line 905 "platform"
contentH_1943 = ((V)0);
#line 905 "platform"
inner_1944 = (R.T(R.Call(__isReplaced_205, V.Undef, e_1919)) ? ((V)"replaced") : R.Call(__inner_206, V.Undef, cs_1925));
#line 906 "platform"
if (R.SEq(inner_1944, ((V)"flex")))
{
#line 906 "platform"
contentH_1943 = R.CallN(__layoutFlex_241, V.Undef, e_1919, cs_1925, cx_1934, cy_1935, cw_1936, chDef_1938, box_1939);
}
else
{
#line 907 "platform"
if (R.SEq(inner_1944, ((V)"grid")))
{
#line 907 "platform"
contentH_1943 = R.CallN(__layoutGrid_253, V.Undef, e_1919, cs_1925, cx_1934, cy_1935, cw_1936, chDef_1938, box_1939);
}
else
{
#line 908 "platform"
if (R.SEq(inner_1944, ((V)"flow")))
{
#line 908 "platform"
contentH_1943 = R.CallN(__layoutFlow_227, V.Undef, e_1919, cs_1925, cx_1934, cy_1935, cw_1936, chDef_1938, box_1939);
}
else
{
#line 909 "platform"
contentH_1943 = ((V)0);
}
}
}
#line 910 "platform"
h_1945 = (!(hSpec_1937).IsNullish ? hSpec_1937 : R.Call(__clampH_213, V.Undef, R.Add(R.Add(R.Add(R.Add(contentH_1943, R.Get(E_1926, KG.k_pt)), R.Get(E_1926, KG.k_pb)), R.Get(E_1926, KG.k_bt)), R.Get(E_1926, KG.k_bb)), cs_1925, cbH_1923, E_1926));
#line 911 "platform"
R.Set(box_1939, KG.k_bh, h_1945);
#line 911 "platform"
R.Set(box_1939, KG.k_pw, R.Sub(R.Sub(w_1927, R.Get(E_1926, KG.k_bl)), R.Get(E_1926, KG.k_br)));
#line 911 "platform"
R.Set(box_1939, KG.k_ph, R.Sub(R.Sub(h_1945, R.Get(E_1926, KG.k_bt)), R.Get(E_1926, KG.k_bb)));
#line 911 "platform"
R.Set(box_1939, KG.k_cwid, cw_1936);
#line 911 "platform"
R.Set(box_1939, KG.k_chei, R.Sub(R.Sub(R.Sub(R.Sub(h_1945, R.Get(E_1926, KG.k_bt)), R.Get(E_1926, KG.k_bb)), R.Get(E_1926, KG.k_pt)), R.Get(E_1926, KG.k_pb)));
#line 913 "platform"
if ((((R.SEq(R.Get(e_1919, KG.k__tag), ((V)"button")) && R.SEq(inner_1944, ((V)"flow"))) && !(hSpec_1937).IsNullish) && R.Gt(R.Get(box_1939, KG.k_chei), contentH_1943)))
{
V d_1952 = default;
#line 913 "platform"
d_1952 = R.Div(R.Sub(R.Get(box_1939, KG.k_chei), contentH_1943), ((V)2));
#line 914 "platform"
if (R.T(R.Get(box_1939, KG.k_lines)))
{
#line 914 "platform"
{
foreach (V _it3909 in R.Iter(R.Get(box_1939, KG.k_lines)))
{
V ln_1953 = default;
ln_1953 = _it3909;
{
#line 914 "platform"
R.Set(ln_1953, KG.k_y, R.Add(R.Get(ln_1953, KG.k_y), d_1952));
#line 914 "platform"
{
foreach (V _it3910 in R.Iter(R.Get(ln_1953, KG.k_frags)))
{
V f_1954 = default;
f_1954 = _it3910;
{
#line 914 "platform"
if (!(R.Get(f_1954, KG.k_x)).IsUndef)
{
#line 914 "platform"
R.Set(f_1954, KG.k_y, R.Add(R.Get(f_1954, KG.k_y), d_1952));
}
}
}
}
}
}
}
}
#line 915 "platform"
if (!(R.Get(box_1939, KG.k_contentBottom)).IsNullish)
{
#line 915 "platform"
R.Set(box_1939, KG.k_contentBottom, R.Add(R.Get(box_1939, KG.k_contentBottom), d_1952));
}
#line 916 "platform"
{
foreach (V _it3911 in R.Iter(R.Get(e_1919, KG.k_childNodes)))
{
V c_1955 = default;
c_1955 = _it3911;
{
#line 916 "platform"
if ((((R.SEq(R.Get(c_1955, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_1955, KG.k__box))) && R.T(R.Get(c_1955, KG.k__cs))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_1955, KG.k__cs)))))
{
#line 916 "platform"
R.Call(__shiftBox_218, V.Undef, c_1955, ((V)0), d_1952);
}
}
}
}
}
#line 918 "platform"
R.Set(box_1939, KG.k_ch, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(box_1939, KG.k_ph), R.Add((!(R.Get(box_1939, KG.k_contentBottom)).IsNullish ? R.Sub(R.Get(box_1939, KG.k_contentBottom), R.Add(by_1933, R.Get(E_1926, KG.k_bt))) : R.Add(R.Add(contentH_1943, R.Get(E_1926, KG.k_pt)), R.Get(E_1926, KG.k_pb))), R.Mul(R.Get(E_1926, KG.k_pb), ((V)0)))));
#line 918 "platform"
R.Set(box_1939, KG.k_cw, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(box_1939, KG.k_pw), (!(R.Get(box_1939, KG.k_contentRight)).IsNullish ? R.Sub(R.Get(box_1939, KG.k_contentRight), R.Add(bx_1932, R.Get(E_1926, KG.k_bl))) : ((V)0))));
#line 919 "platform"
if ((R.T(R.Get(e_1919, KG.k__peAbs)) && R.T(holder_1941)))
{
#line 919 "platform"
{
foreach (V _it3912 in R.Iter(R.Get(e_1919, KG.k__peAbs)))
{
V pe_1956 = default;
pe_1956 = _it3912;
{
#line 919 "platform"
R.CallM(R.Get(holder_1941, KG.k_abs), KG.k_push, ((V)JsObject.New().P(KG.k_el, pe_1956).P(KG.k_sx, cx_1934).P(KG.k_sy, cy_1935)));
}
}
}
}
#line 920 "platform"
if (R.T(holder_1941))
{
#line 920 "platform"
R.CallM(__absQ_190, KG.k_pop);
#line 920 "platform"
R.Call(__flushAbs_216, V.Undef, holder_1941, R.Add(bx_1932, R.Get(E_1926, KG.k_bl)), R.Add(by_1933, R.Get(E_1926, KG.k_bt)), R.Get(box_1939, KG.k_pw), R.Get(box_1939, KG.k_ph));
}
#line 921 "platform"
if (R.T(vp_1942))
{
#line 921 "platform"
R.Call(__flushAbs_216, V.Undef, vp_1942, ((V)0), ((V)0), GL.c_innerWidth.Get(), GL.c_innerHeight.Get());
}
#line 922 "platform"
if (R.SEq(R.Get(cs_1925, KG.k_position), ((V)"relative")))
{
V c_1957 = default;
V L_1958 = default;
V R_1959 = default;
V T_1960 = default;
V B_1961 = default;
V dx_1962 = default;
V dy_1963 = default;
#line 922 "platform"
c_1957 = ((V)JsObject.New().P(KG.k_pct, cbW_1922).P(KG.k_fs, R.Get(cs_1925, KG.k___fs)));
#line 922 "platform"
L_1958 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1925, KG.k_left), c_1957);
R_1959 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1925, KG.k_right), c_1957);
T_1960 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1925, KG.k_top), ((V)JsObject.New().P(KG.k_pct, cbH_1923).P(KG.k_fs, R.Get(cs_1925, KG.k___fs))));
B_1961 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1925, KG.k_bottom), ((V)JsObject.New().P(KG.k_pct, cbH_1923).P(KG.k_fs, R.Get(cs_1925, KG.k___fs))));
#line 922 "platform"
dx_1962 = (!(L_1958).IsNullish ? L_1958 : (!(R_1959).IsNullish ? R.Neg(R_1959) : ((V)0)));
dy_1963 = (!(T_1960).IsNullish ? T_1960 : (!(B_1961).IsNullish ? R.Neg(B_1961) : ((V)0)));
#line 922 "platform"
if ((R.T(dx_1962) || R.T(dy_1963)))
{
#line 922 "platform"
R.Set(box_1939, KG.k__relDx, dx_1962);
#line 922 "platform"
R.Set(box_1939, KG.k__relDy, dy_1963);
}
}
#line 924 "platform"
if (R.Gt(R.Get(e_1919, KG.k_scrollTop_), ((V)0)))
{
V mx_1964 = default;
#line 924 "platform"
mx_1964 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Get(box_1939, KG.k_ch), R.Get(box_1939, KG.k_ph)));
#line 924 "platform"
if (R.Gt(R.Get(e_1919, KG.k_scrollTop_), mx_1964))
{
#line 924 "platform"
R.Set(e_1919, KG.k_scrollTop_, mx_1964);
}
}
#line 925 "platform"
if (R.Gt(R.Get(e_1919, KG.k_scrollLeft_), ((V)0)))
{
V mx_1965 = default;
#line 925 "platform"
mx_1965 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Get(box_1939, KG.k_cw), R.Get(box_1939, KG.k_pw)));
#line 925 "platform"
if (R.Gt(R.Get(e_1919, KG.k_scrollLeft_), mx_1965))
{
#line 925 "platform"
R.Set(e_1919, KG.k_scrollLeft_, mx_1965);
}
}
#line 926 "platform"
return box_1939;
return V.Undef;
}));
#line 927 "platform"
__applyRel_220 = R.Ctor(R.Fn("__applyRel", 0, (V th3913) => {
return V.Undef;
}));
#line 929 "platform"
__replacedSize_221 = R.Ctor(R.Fn("__replacedSize", 6, (V th3914, V e_1966, V cs_1967, V E_1968, V cbW_1969, V cbH_1970, V forcedW_1971) => {
V _t3915 = default;
V t_1972 = default;
V iw_1973 = default;
V ih_1974 = default;
#line 929 "platform"
t_1972 = R.Get(e_1966, KG.k__tag);
#line 929 "platform"
iw_1973 = ((V)300);
ih_1974 = ((V)150);
#line 930 "platform"
if (R.SEq(t_1972, ((V)"canvas")))
{
#line 930 "platform"
iw_1973 = R.Get(e_1966, KG.k_width);
#line 930 "platform"
ih_1974 = R.Get(e_1966, KG.k_height);
}
else
{
#line 930 "platform"
if (R.SEq(t_1972, ((V)"svg")))
{
V vb_1975 = default;
V aw_1976 = default;
V ah_1977 = default;
#line 930 "platform"
vb_1975 = R.CallM(R.CallM((R.T(_t3915 = R.CallM(e_1966, KG.k_getAttribute, ((V)"viewbox"))) ? _t3915 : ((V)"")), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_map, GL.c_Number.Get());
#line 930 "platform"
aw_1976 = R.CallM(e_1966, KG.k_getAttribute, ((V)"width"));
ah_1977 = R.CallM(e_1966, KG.k_getAttribute, ((V)"height"));
#line 930 "platform"
if ((R.T(aw_1976) && R.T(ah_1977)))
{
#line 930 "platform"
iw_1973 = R.Call(GL.c_parseFloat.Get(), V.Undef, aw_1976);
#line 930 "platform"
ih_1974 = R.Call(GL.c_parseFloat.Get(), V.Undef, ah_1977);
}
else
{
#line 930 "platform"
if ((R.SEq(R.Get(vb_1975, KG.k_length), ((V)4)) && R.T(R.GetI(vb_1975, ((V)2)))))
{
#line 930 "platform"
iw_1973 = ((V)300);
#line 930 "platform"
ih_1974 = R.Div(R.Mul(((V)300), R.GetI(vb_1975, ((V)3))), R.GetI(vb_1975, ((V)2)));
}
}
}
else
{
#line 931 "platform"
if (R.SEq(t_1972, ((V)"input")))
{
V ty_1978 = default;
#line 931 "platform"
ty_1978 = R.Get(e_1966, KG.k_type);
#line 931 "platform"
if (R.SEq(ty_1978, ((V)"range")))
{
#line 931 "platform"
iw_1973 = ((V)129);
#line 931 "platform"
ih_1974 = ((V)16);
}
else
{
#line 931 "platform"
if ((R.SEq(ty_1978, ((V)"checkbox")) || R.SEq(ty_1978, ((V)"radio"))))
{
#line 931 "platform"
iw_1973 = ((V)13);
#line 931 "platform"
ih_1974 = ((V)13);
}
else
{
V fm_1979 = default;
#line 931 "platform"
fm_1979 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, cs_1967));
#line 931 "platform"
iw_1973 = R.Add(R.Add(R.Add(R.Add(R.Mul(R.Call(__textW_200, V.Undef, R.Call(__fontOf_196, V.Undef, cs_1967), ((V)"x"), ((V)0)), ((V)20)), R.Get(E_1968, KG.k_pl)), R.Get(E_1968, KG.k_pr)), R.Get(E_1968, KG.k_bl)), R.Get(E_1968, KG.k_br));
#line 931 "platform"
ih_1974 = R.Add(R.Add(R.Add(R.Add(R.CallM(GL.c_Math.Get(), KG.k_round, R.Call(__lineHeight_199, V.Undef, R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), cs_1967, ((V)JsObject.New().P(KG.k105_line_u2dheight, ((V)"normal")))), fm_1979)), R.Get(E_1968, KG.k_pt)), R.Get(E_1968, KG.k_pb)), R.Get(E_1968, KG.k_bt)), R.Get(E_1968, KG.k_bb));
#line 931 "platform"
return R.CallN(__sizeWithSpec_222, V.Undef, cs_1967, E_1968, cbW_1969, cbH_1970, iw_1973, ih_1974, forcedW_1971, V.True);
}
}
}
else
{
#line 932 "platform"
if (R.SEq(t_1972, ((V)"select")))
{
V f_1980 = default;
V mw_1981 = default;
V fm_1982 = default;
#line 932 "platform"
f_1980 = R.Call(__fontOf_196, V.Undef, cs_1967);
#line 932 "platform"
mw_1981 = ((V)0);
#line 932 "platform"
{
foreach (V _it3916 in R.Iter(R.Get(e_1966, KG.k_options)))
{
V op_1983 = default;
op_1983 = _it3916;
{
#line 932 "platform"
mw_1981 = R.CallM(GL.c_Math.Get(), KG.k_max, mw_1981, R.Call(__textW_200, V.Undef, f_1980, R.Get(op_1983, KG.k_textContent), ((V)0)));
}
}
}
#line 932 "platform"
fm_1982 = R.Call(__fontMetrics_198, V.Undef, f_1980);
#line 932 "platform"
iw_1973 = R.Add(R.Add(R.Add(R.Add(R.Add(mw_1981, ((V)24)), R.Get(E_1968, KG.k_pl)), R.Get(E_1968, KG.k_pr)), R.Get(E_1968, KG.k_bl)), R.Get(E_1968, KG.k_br));
#line 932 "platform"
ih_1974 = R.Add(R.Add(R.Add(R.Add(R.Add(R.CallM(GL.c_Math.Get(), KG.k_round, R.Add(R.Get(fm_1982, KG.k_asc), R.Get(fm_1982, KG.k_desc))), ((V)4)), R.Get(E_1968, KG.k_pt)), R.Get(E_1968, KG.k_pb)), R.Get(E_1968, KG.k_bt)), R.Get(E_1968, KG.k_bb));
#line 932 "platform"
return R.CallN(__sizeWithSpec_222, V.Undef, cs_1967, E_1968, cbW_1969, cbH_1970, iw_1973, ih_1974, forcedW_1971, V.True);
}
else
{
#line 933 "platform"
if (R.SEq(t_1972, ((V)"textarea")))
{
#line 933 "platform"
iw_1973 = ((V)180);
#line 933 "platform"
ih_1974 = ((V)36);
}
}
}
}
}
#line 934 "platform"
return R.CallN(__sizeWithSpec_222, V.Undef, cs_1967, E_1968, cbW_1969, cbH_1970, R.Add(R.Add(R.Add(R.Add(iw_1973, R.Get(E_1968, KG.k_pl)), R.Get(E_1968, KG.k_pr)), R.Get(E_1968, KG.k_bl)), R.Get(E_1968, KG.k_br)), R.Add(R.Add(R.Add(R.Add(ih_1974, R.Get(E_1968, KG.k_pt)), R.Get(E_1968, KG.k_pb)), R.Get(E_1968, KG.k_bt)), R.Get(E_1968, KG.k_bb)), forcedW_1971, V.False, iw_1973, ih_1974);
return V.Undef;
}));
#line 935 "platform"
__sizeWithSpec_222 = R.Ctor(R.Fn("__sizeWithSpec", 10, (V th3917, V[] args3917) => {
V _t3918 = default;
V cs_1984 = default;
V E_1985 = default;
V cbW_1986 = default;
V cbH_1987 = default;
V iwB_1988 = default;
V ihB_1989 = default;
V forcedW_1990 = default;
V isBorderBoxIntrinsic_1991 = default;
V iw_1992 = default;
V ih_1993 = default;
V ex_1994 = default;
V ey_1995 = default;
V w_1996 = default;
V h_1997 = default;
V ar_1998 = default;
cs_1984 = R.Arg(args3917, 0);
E_1985 = R.Arg(args3917, 1);
cbW_1986 = R.Arg(args3917, 2);
cbH_1987 = R.Arg(args3917, 3);
iwB_1988 = R.Arg(args3917, 4);
ihB_1989 = R.Arg(args3917, 5);
forcedW_1990 = R.Arg(args3917, 6);
isBorderBoxIntrinsic_1991 = R.Arg(args3917, 7);
iw_1992 = R.Arg(args3917, 8);
ih_1993 = R.Arg(args3917, 9);
#line 935 "platform"
ex_1994 = R.Add(R.Add(R.Add(R.Get(E_1985, KG.k_pl), R.Get(E_1985, KG.k_pr)), R.Get(E_1985, KG.k_bl)), R.Get(E_1985, KG.k_br));
ey_1995 = R.Add(R.Add(R.Add(R.Get(E_1985, KG.k_pt), R.Get(E_1985, KG.k_pb)), R.Get(E_1985, KG.k_bt)), R.Get(E_1985, KG.k_bb));
#line 935 "platform"
w_1996 = (!(forcedW_1990).IsNullish ? forcedW_1990 : R.Call(__specW_210, V.Undef, V.Null, cs_1984, cbW_1986, E_1985));
h_1997 = R.Call(__specH_211, V.Undef, V.Null, cs_1984, cbH_1987, E_1985);
#line 936 "platform"
ar_1998 = (R.T(_t3918 = R.Call(__aspect_214, V.Undef, cs_1984)) ? _t3918 : ((R.T(iw_1992) && R.T(ih_1993)) ? R.Div(iw_1992, ih_1993) : V.Null));
#line 937 "platform"
if (((w_1996).IsNullish && (h_1997).IsNullish))
{
#line 937 "platform"
w_1996 = iwB_1988;
#line 937 "platform"
h_1997 = ihB_1989;
}
else
{
#line 937 "platform"
if ((w_1996).IsNullish)
{
#line 937 "platform"
w_1996 = (R.T(ar_1998) ? R.Add(R.Mul(R.Sub(h_1997, ey_1995), ar_1998), ex_1994) : iwB_1988);
}
else
{
#line 937 "platform"
if ((h_1997).IsNullish)
{
#line 937 "platform"
h_1997 = ((R.T(ar_1998) && !R.T(isBorderBoxIntrinsic_1991)) ? R.Add(R.Div(R.Sub(w_1996, ex_1994), ar_1998), ey_1995) : ihB_1989);
}
}
}
#line 938 "platform"
return ((V)JsObject.New().P(KG.k_w, R.Call(__clampW_212, V.Undef, w_1996, cs_1984, cbW_1986, E_1985)).P(KG.k_h, R.Call(__clampH_213, V.Undef, h_1997, cs_1984, cbH_1987, E_1985)));
return V.Undef;
}));
#line 940 "platform"
__intrinsic_223 = R.Ctor(R.Fn("__intrinsic", 1, (V th3919, V e_1999) => {
V r_2000 = default;
#line 940 "platform"
r_2000 = R.CallM(__icache_192, KG.k_get, e_1999);
#line 940 "platform"
if (R.T(r_2000))
{
#line 940 "platform"
return r_2000;
}
#line 940 "platform"
r_2000 = R.Call(__intrinsic0_224, V.Undef, e_1999);
#line 940 "platform"
R.CallM(__icache_192, KG.k_set, e_1999, r_2000);
#line 940 "platform"
return r_2000;
return V.Undef;
}));
#line 941 "platform"
__intrinsic0_224 = R.Ctor(R.Fn("__intrinsic0", 1, (V th3920, V e_2001) => {
V _t3921 = default, _t3922 = default, _t3923 = default, _t3928 = default;
V cs_2002 = default;
V E_2003 = default;
V ex_2004 = default;
V sw_2005 = default;
V inner_2006 = default;
V mn_2007 = default;
V mx_2008 = default;
V r_2009 = default;
#line 941 "platform"
cs_2002 = R.Get(e_2001, KG.k__cs);
#line 941 "platform"
E_2003 = R.Call(__edges_208, V.Undef, e_2001, cs_2002, ((V)0));
#line 941 "platform"
ex_2004 = R.Add(R.Add(R.Add(R.Get(E_2003, KG.k_pl), R.Get(E_2003, KG.k_pr)), R.Get(E_2003, KG.k_bl)), R.Get(E_2003, KG.k_br));
#line 942 "platform"
sw_2005 = R.Call(__specW_210, V.Undef, e_2001, cs_2002, V.Null, E_2003);
#line 942 "platform"
if (!(sw_2005).IsNullish)
{
V v_2010 = default;
#line 942 "platform"
v_2010 = R.Call(__clampW_212, V.Undef, sw_2005, cs_2002, V.Null, E_2003);
#line 942 "platform"
return ((V)JsObject.New().P(KG.k_min, v_2010).P(KG.k_max, v_2010));
}
#line 943 "platform"
if (R.T(R.Call(__isReplaced_205, V.Undef, e_2001)))
{
V s_2011 = default;
V pct_2012 = default;
#line 943 "platform"
s_2011 = R.Call(__replacedSize_221, V.Undef, e_2001, cs_2002, E_2003, V.Null, V.Null);
#line 943 "platform"
pct_2012 = (R.T(_t3921 = R.CallM(((V)R.Re("%", "")), KG.k_test, (R.T(_t3922 = R.Get(cs_2002, KG.k_width)) ? _t3922 : ((V)"")))) ? _t3921 : R.CallM(((V)R.Re("%", "")), KG.k_test, (R.T(_t3923 = R.Get(cs_2002, KG.k194_max_u2dwidth)) ? _t3923 : ((V)""))));
#line 943 "platform"
return ((V)JsObject.New().P(KG.k_min, (R.T(pct_2012) ? ex_2004 : R.Get(s_2011, KG.k_w))).P(KG.k_max, R.Get(s_2011, KG.k_w)));
}
#line 944 "platform"
inner_2006 = R.Call(__inner_206, V.Undef, cs_2002);
#line 944 "platform"
mn_2007 = ((V)0);
mx_2008 = ((V)0);
#line 945 "platform"
if (R.SEq(inner_2006, ((V)"flex")))
{
V col_2013 = default;
V wrap_2014 = default;
V gap_2015 = default;
V items_2016 = default;
V n_2017 = default;
#line 945 "platform"
col_2013 = R.CallM(((V)R.Re("column", "")), KG.k_test, R.Get(cs_2002, KG.k243_flex_u2ddirecti));
#line 945 "platform"
wrap_2014 = V.Bool(R.SNe(R.Get(cs_2002, KG.k244_flex_u2dwrap), ((V)"nowrap")));
#line 945 "platform"
gap_2015 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2002, KG.k245_column_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2002, KG.k245_column_u2dgap)), ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_2002, KG.k___fs))));
#line 945 "platform"
items_2016 = R.Call(__flexItems_240, V.Undef, e_2001);
#line 945 "platform"
n_2017 = ((V)0);
#line 946 "platform"
{
foreach (V _it3924 in R.Iter(items_2016))
{
V it_2018 = default;
it_2018 = _it3924;
{
V ii_2019 = default;
#line 946 "platform"
ii_2019 = (R.T(R.Get(it_2018, KG.k_anon)) ? R.Call(__inlineIntrinsic_226, V.Undef, R.Get(it_2018, KG.k_nodes), cs_2002, e_2001) : R.Call(__outerIntrinsic_225, V.Undef, R.Get(it_2018, KG.k_el)));
#line 946 "platform"
if (R.T(col_2013))
{
#line 946 "platform"
mn_2007 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2007, R.Get(ii_2019, KG.k_min));
#line 946 "platform"
mx_2008 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2008, R.Get(ii_2019, KG.k_max));
}
else
{
#line 946 "platform"
mx_2008 = R.Add(mx_2008, R.Get(ii_2019, KG.k_max));
#line 946 "platform"
if (R.T(wrap_2014))
{
#line 946 "platform"
mn_2007 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2007, R.Get(ii_2019, KG.k_min));
}
else
{
#line 946 "platform"
mn_2007 = R.Add(mn_2007, R.Get(ii_2019, KG.k_min));
}
#line 946 "platform"
R.PostInc(ref n_2017, 1);
}
}
}
}
#line 947 "platform"
if ((!R.T(col_2013) && R.Gt(n_2017, ((V)1))))
{
#line 947 "platform"
mx_2008 = R.Add(mx_2008, R.Mul(gap_2015, R.Sub(n_2017, ((V)1))));
#line 947 "platform"
if (!R.T(wrap_2014))
{
#line 947 "platform"
mn_2007 = R.Add(mn_2007, R.Mul(gap_2015, R.Sub(n_2017, ((V)1))));
}
}
}
else
{
#line 948 "platform"
if (R.SEq(inner_2006, ((V)"grid")))
{
V items_2020 = default;
V cols_2021 = default;
V gap_2022 = default;
V maxItem_2023 = default;
V minItem_2024 = default;
V fixed_2025 = default;
#line 948 "platform"
items_2020 = R.CallM(R.Get(e_2001, KG.k_children), KG.k_filter, ((V)R.Fn("", 1, (V _ath3925, V c_2026) => {
V _t3926 = default, _t3927 = default;
return (R.T(_t3926 = (R.T(_t3927 = R.Get(c_2026, KG.k__cs)) ? V.Bool(R.SNe(R.Get(R.Get(c_2026, KG.k__cs), KG.k_display), ((V)"none"))) : _t3927)) ? V.Bool(!R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2026, KG.k__cs)))) : _t3926);
})));
#line 948 "platform"
cols_2021 = (R.T(_t3928 = R.Call(__gridColCount_251, V.Undef, cs_2002, V.Null)) ? _t3928 : ((V)1));
#line 948 "platform"
gap_2022 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2002, KG.k245_column_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2002, KG.k245_column_u2dgap)), ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_2002, KG.k___fs))));
#line 948 "platform"
maxItem_2023 = ((V)0);
minItem_2024 = ((V)0);
#line 948 "platform"
{
foreach (V _it3929 in R.Iter(items_2020))
{
V c_2027 = default;
c_2027 = _it3929;
{
V ii_2028 = default;
#line 948 "platform"
ii_2028 = R.Call(__outerIntrinsic_225, V.Undef, c_2027);
#line 948 "platform"
maxItem_2023 = R.CallM(GL.c_Math.Get(), KG.k_max, maxItem_2023, R.Get(ii_2028, KG.k_max));
#line 948 "platform"
minItem_2024 = R.CallM(GL.c_Math.Get(), KG.k_max, minItem_2024, R.Get(ii_2028, KG.k_min));
}
}
}
#line 949 "platform"
fixed_2025 = R.Call(__gridFixedMin_252, V.Undef, cs_2002);
#line 949 "platform"
mx_2008 = R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(fixed_2025, KG.k_total), R.Add(R.Mul(maxItem_2023, cols_2021), R.Mul(gap_2022, R.Sub(cols_2021, ((V)1)))));
#line 949 "platform"
mn_2007 = R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(fixed_2025, KG.k_total), R.Add(R.Mul(minItem_2024, (R.T(R.Get(fixed_2025, KG.k_autoFill)) ? ((V)1) : cols_2021)), (R.T(R.Get(fixed_2025, KG.k_autoFill)) ? ((V)0) : R.Mul(gap_2022, R.Sub(cols_2021, ((V)1))))));
}
else
{
V ch_2029 = default;
V hasBlock_2030 = default;
#line 950 "platform"
ch_2029 = R.Get(e_2001, KG.k_childNodes);
#line 950 "platform"
hasBlock_2030 = V.False;
#line 950 "platform"
{
foreach (V _it3930 in R.Iter(ch_2029))
{
V c_2031 = default;
c_2031 = _it3930;
{
#line 950 "platform"
if (((((R.SEq(R.Get(c_2031, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_2031, KG.k__cs))) && R.SNe(R.Get(R.Get(c_2031, KG.k__cs), KG.k_display), ((V)"none"))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2031, KG.k__cs)))) && R.T(R.Call(__isBlockLevel_202, V.Undef, R.Get(c_2031, KG.k__cs)))))
{
#line 950 "platform"
hasBlock_2030 = V.True;
#line 950 "platform"
break;
}
}
}
}
#line 951 "platform"
if (R.T(hasBlock_2030))
{
V run_2032 = default;
V flush_2033 = default;
#line 951 "platform"
run_2032 = ((V)R.Arr());
#line 951 "platform"
flush_2033 = ((V)R.Fn("flush", 0, (V _ath3931) => {
#line 951 "platform"
if (R.T(R.Get(run_2032, KG.k_length)))
{
V ii_2034 = default;
#line 951 "platform"
ii_2034 = R.Call(__inlineIntrinsic_226, V.Undef, run_2032, cs_2002, e_2001);
#line 951 "platform"
mn_2007 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2007, R.Get(ii_2034, KG.k_min));
#line 951 "platform"
mx_2008 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2008, R.Get(ii_2034, KG.k_max));
#line 951 "platform"
run_2032 = ((V)R.Arr());
}
return V.Undef;
}));
#line 952 "platform"
{
foreach (V _it3932 in R.Iter(ch_2029))
{
V c_2035 = default;
c_2035 = _it3932;
{
#line 952 "platform"
if (((((R.SEq(R.Get(c_2035, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_2035, KG.k__cs))) && R.SNe(R.Get(R.Get(c_2035, KG.k__cs), KG.k_display), ((V)"none"))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2035, KG.k__cs)))) && R.T(R.Call(__isBlockLevel_202, V.Undef, R.Get(c_2035, KG.k__cs)))))
{
V ii_2036 = default;
#line 952 "platform"
R.Call(flush_2033, V.Undef);
#line 952 "platform"
ii_2036 = R.Call(__outerIntrinsic_225, V.Undef, c_2035);
#line 952 "platform"
mn_2007 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2007, R.Get(ii_2036, KG.k_min));
#line 952 "platform"
mx_2008 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2008, R.Get(ii_2036, KG.k_max));
}
else
{
#line 952 "platform"
R.CallM(run_2032, KG.k_push, c_2035);
}
}
}
}
#line 952 "platform"
R.Call(flush_2033, V.Undef);
}
else
{
V ii_2037 = default;
#line 953 "platform"
ii_2037 = R.Call(__inlineIntrinsic_226, V.Undef, ch_2029, cs_2002, e_2001, R.Get(e_2001, KG.k__pe));
#line 953 "platform"
mn_2007 = R.Get(ii_2037, KG.k_min);
#line 953 "platform"
mx_2008 = R.Get(ii_2037, KG.k_max);
}
}
}
#line 954 "platform"
r_2009 = ((V)JsObject.New().P(KG.k_min, R.Call(__clampW_212, V.Undef, R.Add(mn_2007, ex_2004), cs_2002, V.Null, E_2003)).P(KG.k_max, R.Call(__clampW_212, V.Undef, R.Add(R.CallM(GL.c_Math.Get(), KG.k_max, mn_2007, mx_2008), ex_2004), cs_2002, V.Null, E_2003)));
#line 954 "platform"
return r_2009;
return V.Undef;
}));
#line 955 "platform"
__outerIntrinsic_225 = R.Ctor(R.Fn("__outerIntrinsic", 1, (V th3933, V e_2038) => {
V ii_2039 = default;
V cs_2040 = default;
V E_2041 = default;
V m_2042 = default;
#line 955 "platform"
ii_2039 = R.Call(__intrinsic_223, V.Undef, e_2038);
#line 955 "platform"
cs_2040 = R.Get(e_2038, KG.k__cs);
#line 955 "platform"
E_2041 = R.Call(__edges_208, V.Undef, e_2038, cs_2040, ((V)0));
#line 955 "platform"
m_2042 = R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_2041, KG.k_ml)), R.Call(__mnum_209, V.Undef, R.Get(E_2041, KG.k_mr)));
#line 955 "platform"
return ((V)JsObject.New().P(KG.k_min, R.Add(R.Get(ii_2039, KG.k_min), m_2042)).P(KG.k_max, R.Add(R.Get(ii_2039, KG.k_max), m_2042)));
return V.Undef;
}));
#line 956 "platform"
__inlineIntrinsic_226 = R.Ctor(R.Fn("__inlineIntrinsic", 4, (V th3934, V nodes_2043, V cs_2044, V owner_2045, V pe_2046) => {
V pieces_2047 = default;
V mn_2048 = default;
V mx_2049 = default;
V cur_2050 = default;
V word_2051 = default;
#line 957 "platform"
pieces_2047 = R.Call(__inlinePieces_230, V.Undef, nodes_2043, cs_2044, owner_2045, pe_2046, V.True);
#line 957 "platform"
mn_2048 = ((V)0);
mx_2049 = ((V)0);
cur_2050 = ((V)0);
word_2051 = ((V)0);
#line 958 "platform"
{
foreach (V _it3935 in R.Iter(pieces_2047))
{
V p_2052 = default;
p_2052 = _it3935;
{
#line 958 "platform"
if (R.SEq(R.Get(p_2052, KG.k_t), ((V)"br")))
{
#line 958 "platform"
mx_2049 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2049, cur_2050);
#line 958 "platform"
cur_2050 = ((V)0);
#line 958 "platform"
mn_2048 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2048, word_2051);
#line 958 "platform"
word_2051 = ((V)0);
#line 958 "platform"
continue;
}
#line 959 "platform"
cur_2050 = R.Add(cur_2050, R.Get(p_2052, KG.k_w));
#line 959 "platform"
if ((R.SEq(R.Get(p_2052, KG.k_t), ((V)"sp")) && R.T(R.Get(p_2052, KG.k_brk))))
{
#line 959 "platform"
mn_2048 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2048, word_2051);
#line 959 "platform"
word_2051 = ((V)0);
}
else
{
#line 959 "platform"
word_2051 = R.Add(word_2051, R.Get(p_2052, KG.k_w));
}
}
}
}
#line 960 "platform"
mx_2049 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2049, cur_2050);
#line 960 "platform"
mn_2048 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2048, word_2051);
#line 960 "platform"
return ((V)JsObject.New().P(KG.k_min, mn_2048).P(KG.k_max, mx_2049));
return V.Undef;
}));
#line 962 "platform"
__layoutFlow_227 = R.Ctor(R.Fn("__layoutFlow", 7, (V th3936, V[] args3936) => {
V e_2053 = default;
V cs_2054 = default;
V cx_2055 = default;
V cy_2056 = default;
V cw_2057 = default;
V chDef_2058 = default;
V box_2059 = default;
V ch_2060 = default;
V hasBlock_2061 = default;
V y_2062 = default;
V prevMB_2063 = default;
V first_2064 = default;
V run_2065 = default;
V maxR_2066 = default;
V flushRun_2067 = default;
e_2053 = R.Arg(args3936, 0);
cs_2054 = R.Arg(args3936, 1);
cx_2055 = R.Arg(args3936, 2);
cy_2056 = R.Arg(args3936, 3);
cw_2057 = R.Arg(args3936, 4);
chDef_2058 = R.Arg(args3936, 5);
box_2059 = R.Arg(args3936, 6);
#line 962 "platform"
ch_2060 = R.Get(e_2053, KG.k_childNodes);
#line 962 "platform"
hasBlock_2061 = V.False;
#line 963 "platform"
{
foreach (V _it3937 in R.Iter(ch_2060))
{
V c_2068 = default;
c_2068 = _it3937;
{
#line 963 "platform"
if (((((R.SEq(R.Get(c_2068, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_2068, KG.k__cs))) && R.SNe(R.Get(R.Get(c_2068, KG.k__cs), KG.k_display), ((V)"none"))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2068, KG.k__cs)))) && R.T(R.Call(__isBlockLevel_202, V.Undef, R.Get(c_2068, KG.k__cs)))))
{
#line 963 "platform"
hasBlock_2061 = V.True;
#line 963 "platform"
break;
}
}
}
}
#line 964 "platform"
if (!R.T(hasBlock_2061))
{
#line 964 "platform"
return R.CallN(__layoutInline_232, V.Undef, e_2053, cs_2054, ch_2060, cx_2055, cy_2056, cw_2057, box_2059, R.Get(e_2053, KG.k__pe));
}
#line 965 "platform"
y_2062 = cy_2056;
prevMB_2063 = ((V)0);
first_2064 = V.True;
#line 965 "platform"
run_2065 = ((V)R.Arr());
#line 965 "platform"
maxR_2066 = R.Add(cx_2055, cw_2057);
#line 966 "platform"
flushRun_2067 = ((V)R.Fn("flushRun", 0, (V _ath3938) => {
V _t3945 = default;
V anon_2069 = default;
V h_2070 = default;
#line 966 "platform"
if (!R.T(R.Get(run_2065, KG.k_length)))
{
#line 966 "platform"
return V.Undef;
}
#line 966 "platform"
if (R.T(R.CallM(run_2065, KG.k_every, ((V)R.Fn("", 1, (V _ath3939, V n_2071) => {
V _t3940 = default, _t3941 = default, _t3942 = default, _t3943 = default;
return (R.T(_t3940 = (R.T(_t3941 = V.Bool(R.SEq(R.Get(n_2071, KG.k_nodeType), ((V)3)))) ? V.Bool(!R.T(R.CallM(((V)R.Re("[^\\s]", "")), KG.k_test, R.Get(n_2071, KG.k__d)))) : _t3941)) ? _t3940 : (R.T(_t3942 = V.Bool(R.SEq(R.Get(n_2071, KG.k_nodeType), ((V)1)))) ? (R.T(_t3943 = V.Bool(R.SEq(R.Get(R.Get(n_2071, KG.k__cs), KG.k_display), ((V)"none")))) ? _t3943 : R.Call(__isAbs_203, V.Undef, R.Get(n_2071, KG.k__cs))) : _t3942));
})))))
{
#line 966 "platform"
{
foreach (V _it3944 in R.Iter(run_2065))
{
V n_2072 = default;
n_2072 = _it3944;
{
#line 966 "platform"
if (((R.SEq(R.Get(n_2072, KG.k_nodeType), ((V)1)) && R.SNe(R.Get(R.Get(n_2072, KG.k__cs), KG.k_display), ((V)"none"))) && R.T(R.Call(__isAbs_203, V.Undef, R.Get(n_2072, KG.k__cs)))))
{
#line 966 "platform"
R.Call(__queueAbs_228, V.Undef, n_2072, cx_2055, y_2062);
}
}
}
}
#line 966 "platform"
run_2065 = ((V)R.Arr());
#line 966 "platform"
return V.Undef;
}
#line 967 "platform"
anon_2069 = ((V)JsObject.New().P(KG.k_lines, V.Null).P(KG.k_baseline, V.Null));
#line 967 "platform"
h_2070 = R.CallN(__layoutInline_232, V.Undef, e_2053, cs_2054, run_2065, cx_2055, R.Add(y_2062, R.Mul(prevMB_2063, ((V)0))), cw_2057, anon_2069, V.Null);
#line 967 "platform"
R.CallM((R.T(_t3945 = R.Get(box_2059, KG.k_anonLines)) ? _t3945 : R.Set(box_2059, KG.k_anonLines, ((V)R.Arr()))), KG.k_push, R.Get(anon_2069, KG.k_lines));
#line 967 "platform"
y_2062 = R.Add(y_2062, h_2070);
#line 967 "platform"
prevMB_2063 = ((V)0);
#line 967 "platform"
first_2064 = V.False;
#line 967 "platform"
run_2065 = ((V)R.Arr());
#line 967 "platform"
if (R.T(R.Get(anon_2069, KG.k_maxRight)))
{
#line 967 "platform"
maxR_2066 = R.CallM(GL.c_Math.Get(), KG.k_max, maxR_2066, R.Get(anon_2069, KG.k_maxRight));
}
return V.Undef;
}));
#line 968 "platform"
if ((R.T(R.Get(e_2053, KG.k__pe)) && R.T(R.Get(R.Get(e_2053, KG.k__pe), KG.k_before))))
{
#line 968 "platform"
R.CallM(run_2065, KG.k_push, ((V)JsObject.New().P(KG.k_nodeType, ((V)99)).P(KG.k_pe, ((V)"before"))));
}
#line 969 "platform"
{
foreach (V _it3946 in R.Iter(ch_2060))
{
V c_2073 = default;
c_2073 = _it3946;
{
V ccs_2074 = default;
V E_2075 = default;
V mt_2076 = default;
V collapse_2077 = default;
V yy_2078 = default;
V b_2079 = default;
#line 969 "platform"
if (R.SNe(R.Get(c_2073, KG.k_nodeType), ((V)1)))
{
#line 969 "platform"
if (R.SEq(R.Get(c_2073, KG.k_nodeType), ((V)3)))
{
#line 969 "platform"
R.CallM(run_2065, KG.k_push, c_2073);
}
#line 969 "platform"
continue;
}
#line 969 "platform"
ccs_2074 = R.Get(c_2073, KG.k__cs);
#line 969 "platform"
if ((!R.T(ccs_2074) || R.SEq(R.Get(ccs_2074, KG.k_display), ((V)"none"))))
{
#line 969 "platform"
R.Set(c_2073, KG.k__box, V.Null);
#line 969 "platform"
continue;
}
#line 970 "platform"
if (R.T(R.Call(__isAbs_203, V.Undef, ccs_2074)))
{
#line 970 "platform"
if (R.T(R.Get(run_2065, KG.k_length)))
{
#line 970 "platform"
R.CallM(run_2065, KG.k_push, c_2073);
}
else
{
#line 970 "platform"
R.Call(__queueAbs_228, V.Undef, c_2073, cx_2055, R.Add(y_2062, prevMB_2063));
}
#line 970 "platform"
continue;
}
#line 971 "platform"
if (!R.T(R.Call(__isBlockLevel_202, V.Undef, ccs_2074)))
{
#line 971 "platform"
R.CallM(run_2065, KG.k_push, c_2073);
#line 971 "platform"
continue;
}
#line 972 "platform"
R.Call(flushRun_2067, V.Undef);
#line 973 "platform"
E_2075 = R.Call(__edges_208, V.Undef, c_2073, ccs_2074, cw_2057);
#line 973 "platform"
mt_2076 = R.Call(__mnum_209, V.Undef, R.Get(E_2075, KG.k_mt));
#line 973 "platform"
collapse_2077 = (R.T(first_2064) ? ((V)0) : R.Sub(R.Add(R.CallM(GL.c_Math.Get(), KG.k_min, prevMB_2063, mt_2076), R.Sub(R.CallM(GL.c_Math.Get(), KG.k_max, prevMB_2063, mt_2076), prevMB_2063)), mt_2076));
#line 974 "platform"
yy_2078 = R.Sub(y_2062, (R.T(first_2064) ? ((V)0) : R.CallM(GL.c_Math.Get(), KG.k_min, prevMB_2063, mt_2076)));
#line 975 "platform"
b_2079 = R.CallN(__layoutBlockLevel_219, V.Undef, c_2073, cx_2055, yy_2078, cw_2057, chDef_2058, ((V)JsObject.New().P(KG.k_E, E_2075)));
#line 975 "platform"
y_2062 = R.Add(R.Add(R.Get(b_2079, KG.k_by), R.Get(b_2079, KG.k_bh)), R.Get(b_2079, KG.k_mb));
#line 975 "platform"
prevMB_2063 = R.Get(b_2079, KG.k_mb);
#line 975 "platform"
first_2064 = V.False;
#line 975 "platform"
maxR_2066 = R.CallM(GL.c_Math.Get(), KG.k_max, maxR_2066, R.Add(R.Add(R.Get(b_2079, KG.k_bx), R.Get(b_2079, KG.k_bw)), R.Get(b_2079, KG.k_mr)));
}
}
}
#line 976 "platform"
if ((R.T(R.Get(e_2053, KG.k__pe)) && R.T(R.Get(R.Get(e_2053, KG.k__pe), KG.k_after))))
{
#line 976 "platform"
R.CallM(run_2065, KG.k_push, ((V)JsObject.New().P(KG.k_nodeType, ((V)99)).P(KG.k_pe, ((V)"after"))));
}
#line 977 "platform"
R.Call(flushRun_2067, V.Undef);
#line 978 "platform"
R.Set(box_2059, KG.k_contentBottom, y_2062);
#line 978 "platform"
R.Set(box_2059, KG.k_contentRight, maxR_2066);
#line 979 "platform"
return R.Sub(y_2062, cy_2056);
return V.Undef;
}));
#line 980 "platform"
__queueAbs_228 = R.Ctor(R.Fn("__queueAbs", 3, (V th3947, V c_2080, V sx_2081, V sy_2082) => {
V _t3948 = default;
V h_2083 = default;
#line 980 "platform"
h_2083 = (R.T(_t3948 = __absQ_190) ? R.Call(__findHolder_229, V.Undef, c_2080) : _t3948);
#line 980 "platform"
if (R.T(h_2083))
{
#line 980 "platform"
R.CallM(R.Get(h_2083, KG.k_abs), KG.k_push, ((V)JsObject.New().P(KG.k_el, c_2080).P(KG.k_sx, sx_2081).P(KG.k_sy, sy_2082)));
}
return V.Undef;
}));
#line 981 "platform"
__findHolder_229 = R.Ctor(R.Fn("__findHolder", 1, (V th3949, V c_2084) => {
#line 981 "platform"
if (R.SEq(R.Get(R.Get(c_2084, KG.k__cs), KG.k_position), ((V)"fixed")))
{
#line 981 "platform"
return R.GetI(__absQ_190, ((V)0));
}
#line 981 "platform"
{
V i_2085 = default;
i_2085 = R.Sub(R.Get(__absQ_190, KG.k_length), ((V)1));
for (; R.Ge(i_2085, ((V)0)); R.PostInc(ref i_2085, -1))
{
V h_2086 = default;
#line 981 "platform"
h_2086 = R.GetI(__absQ_190, i_2085);
#line 981 "platform"
if ((!R.T(R.Get(h_2086, KG.k_el)) || R.T(R.CallM(R.Get(h_2086, KG.k_el), KG.k_contains, c_2084))))
{
#line 981 "platform"
return h_2086;
}
}
}
#line 981 "platform"
return R.GetI(__absQ_190, ((V)0));
return V.Undef;
}));
#line 984 "platform"
__inlinePieces_230 = R.Ctor(R.Fn("__inlinePieces", 5, (V th3950, V nodes_2087, V cs_2088, V owner_2089, V pe_2090, V measureOnly_2091) => {
V out_2092 = default;
V lastSpace_2093 = default;
V ws_2094 = default;
V pushText_2095 = default;
V walk_2096 = default;
V L_2097 = default;
#line 984 "platform"
out_2092 = ((V)R.Arr());
#line 984 "platform"
lastSpace_2093 = V.True;
#line 985 "platform"
ws_2094 = ((V)R.Fn("ws", 1, (V _ath3951, V c_2098) => {
V _t3952 = default;
return (R.T(_t3952 = R.Get(c_2098, KG.k254_white_u2dspace)) ? _t3952 : ((V)"normal"));
}));
#line 986 "platform"
pushText_2095 = ((V)R.Fn("pushText", 3, (V _ath3953, V text_2099, V tcs_2100, V el_2101) => {
V _t3955 = default, _t3956 = default, _t3957 = default, _t3959 = default;
V W_2102 = default;
V tt_2103 = default;
V font_2104 = default;
V ls_2105 = default;
V pre_2106 = default;
V preLine_2107 = default;
V nowrap_2108 = default;
V parts_2109 = default;
#line 986 "platform"
W_2102 = R.Call(ws_2094, V.Undef, tcs_2100);
#line 986 "platform"
tt_2103 = R.Get(tcs_2100, KG.k255_text_u2dtransfo);
#line 986 "platform"
if (R.SEq(tt_2103, ((V)"uppercase")))
{
#line 986 "platform"
text_2099 = R.CallM(text_2099, KG.k_toUpperCase);
}
else
{
#line 986 "platform"
if (R.SEq(tt_2103, ((V)"lowercase")))
{
#line 986 "platform"
text_2099 = R.CallM(text_2099, KG.k_toLowerCase);
}
else
{
#line 986 "platform"
if (R.SEq(tt_2103, ((V)"capitalize")))
{
#line 986 "platform"
text_2099 = R.CallM(text_2099, KG.k_replace, ((V)R.Re("(^|\\s)(\\S)", "g")), ((V)R.Fn("", 3, (V _ath3954, V m_2110, V a_2111, V b_2112) => {
return R.Add(a_2111, R.CallM(b_2112, KG.k_toUpperCase));
})));
}
}
}
#line 987 "platform"
font_2104 = R.Call(__fontOf_196, V.Undef, tcs_2100);
#line 987 "platform"
ls_2105 = R.Call(__ls_201, V.Undef, tcs_2100);
#line 987 "platform"
pre_2106 = (R.T(_t3955 = (R.T(_t3956 = V.Bool(R.SEq(W_2102, ((V)"pre")))) ? _t3956 : V.Bool(R.SEq(W_2102, ((V)"pre-wrap"))))) ? _t3955 : V.Bool(R.SEq(W_2102, ((V)"break-spaces"))));
#line 987 "platform"
preLine_2107 = V.Bool(R.SEq(W_2102, ((V)"pre-line")));
#line 987 "platform"
nowrap_2108 = (R.T(_t3957 = V.Bool(R.SEq(W_2102, ((V)"nowrap")))) ? _t3957 : V.Bool(R.SEq(W_2102, ((V)"pre"))));
#line 988 "platform"
if (!R.T(pre_2106))
{
#line 988 "platform"
text_2099 = R.CallM(text_2099, KG.k_replace, (R.T(preLine_2107) ? ((V)R.Re("[ \\t]+", "g")) : ((V)R.Re("[\\s]+", "g"))), ((V)" "));
#line 988 "platform"
if (R.T(preLine_2107))
{
#line 988 "platform"
text_2099 = R.CallM(text_2099, KG.k_replace, ((V)R.Re(" ?\\n ?", "g")), ((V)"\n"));
}
}
#line 989 "platform"
parts_2109 = R.CallM(text_2099, KG.k_split, ((V)R.Re("(\\n| )", "")));
#line 989 "platform"
{
foreach (V _it3958 in R.Iter(parts_2109))
{
V p_2113 = default;
p_2113 = _it3958;
{
V wb_2114 = default;
#line 989 "platform"
if (R.SEq(p_2113, ((V)"")))
{
#line 989 "platform"
continue;
}
#line 989 "platform"
if (R.SEq(p_2113, ((V)"\n")))
{
#line 989 "platform"
if ((R.T(pre_2106) || R.T(preLine_2107)))
{
#line 989 "platform"
R.CallM(out_2092, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"br"))));
#line 989 "platform"
lastSpace_2093 = V.True;
}
#line 989 "platform"
continue;
}
#line 990 "platform"
if (R.SEq(p_2113, ((V)" ")))
{
#line 990 "platform"
if ((!R.T(pre_2106) && R.T(lastSpace_2093)))
{
#line 990 "platform"
continue;
}
#line 990 "platform"
R.CallM(out_2092, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"sp")).P(KG.k_w, R.Call(__textW_200, V.Undef, font_2104, ((V)" "), ls_2105)).P(KG.k_brk, V.Bool(!R.T(nowrap_2108))).P(KG.k_cs, tcs_2100).P(KG.k_el, el_2101).P(KG.k_font, font_2104).P(KG.k_ls, ls_2105)));
#line 990 "platform"
lastSpace_2093 = V.True;
#line 990 "platform"
continue;
}
#line 991 "platform"
wb_2114 = (R.T(_t3959 = V.Bool(R.SEq(R.Get(tcs_2100, KG.k259_word_u2dbreak), ((V)"break-all")))) ? _t3959 : V.Bool(R.SEq(R.Get(tcs_2100, KG.k260_overflow_u2dwra), ((V)"anywhere"))));
#line 992 "platform"
R.CallM(out_2092, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"tx")).P(KG.k_text, p_2113).P(KG.k_w, R.Call(__textW_200, V.Undef, font_2104, p_2113, ls_2105)).P(KG.k_cs, tcs_2100).P(KG.k_el, el_2101).P(KG.k_font, font_2104).P(KG.k_ls, ls_2105).P(KG.k_wb, wb_2114)));
#line 992 "platform"
lastSpace_2093 = V.False;
}
}
}
return V.Undef;
}));
#line 993 "platform"
walk_2096 = ((V)R.Fn("walk", 3, (V _ath3960, V list_2115, V pcs_2116, V pel_2117) => {
#line 993 "platform"
{
foreach (V _it3961 in R.Iter(list_2115))
{
V n_2118 = default;
n_2118 = _it3961;
{
V c_2119 = default;
#line 994 "platform"
if (R.SEq(R.Get(n_2118, KG.k_nodeType), ((V)99)))
{
V ps_2120 = default;
V txt_2121 = default;
#line 994 "platform"
ps_2120 = R.GetI(R.Get(owner_2089, KG.k__pe), R.Get(n_2118, KG.k_pe));
#line 994 "platform"
txt_2121 = R.Call(__peContent_231, V.Undef, ps_2120);
#line 994 "platform"
if (((R.SEq(R.Get(ps_2120, KG.k_display), ((V)"inline-block")) || R.SEq(R.Get(ps_2120, KG.k_display), ((V)"block"))) || R.SEq(R.Get(ps_2120, KG.k_position), ((V)"absolute"))))
{
#line 994 "platform"
R.CallM(out_2092, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"atom")).P(KG.k_pe, ps_2120).P(KG.k_owner, owner_2089).P(KG.k_peName, R.Get(n_2118, KG.k_pe)).P(KG.k_text, txt_2121)));
#line 994 "platform"
lastSpace_2093 = V.False;
}
else
{
#line 994 "platform"
R.Call(pushText_2095, V.Undef, txt_2121, ps_2120, owner_2089);
}
#line 994 "platform"
continue;
}
#line 995 "platform"
if (R.SEq(R.Get(n_2118, KG.k_nodeType), ((V)3)))
{
#line 995 "platform"
R.Call(pushText_2095, V.Undef, R.Get(n_2118, KG.k__d), pcs_2116, pel_2117);
#line 995 "platform"
continue;
}
#line 996 "platform"
if (R.SNe(R.Get(n_2118, KG.k_nodeType), ((V)1)))
{
#line 996 "platform"
continue;
}
#line 996 "platform"
c_2119 = R.Get(n_2118, KG.k__cs);
#line 996 "platform"
if ((!R.T(c_2119) || R.SEq(R.Get(c_2119, KG.k_display), ((V)"none"))))
{
#line 996 "platform"
continue;
}
#line 996 "platform"
if (R.T(R.Call(__isAbs_203, V.Undef, c_2119)))
{
#line 996 "platform"
R.CallM(out_2092, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"abs")).P(KG.k_el, n_2118)));
#line 996 "platform"
continue;
}
#line 997 "platform"
if (R.SEq(R.Get(n_2118, KG.k__tag), ((V)"br")))
{
#line 997 "platform"
R.CallM(out_2092, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"br")).P(KG.k_el, n_2118)));
#line 997 "platform"
lastSpace_2093 = V.True;
#line 997 "platform"
continue;
}
#line 998 "platform"
if ((R.SEq(R.Get(c_2119, KG.k_display), ((V)"inline")) && !R.T(R.Call(__isReplaced_205, V.Undef, n_2118))))
{
V E_2122 = default;
#line 998 "platform"
E_2122 = R.Call(__edges_208, V.Undef, n_2118, c_2119, ((V)0));
#line 998 "platform"
R.CallM(out_2092, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"open")).P(KG.k_el, n_2118).P(KG.k_w, R.Add(R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_2122, KG.k_ml)), R.Get(E_2122, KG.k_bl)), R.Get(E_2122, KG.k_pl))).P(KG.k_E, E_2122)));
#line 998 "platform"
if ((R.T(R.Get(n_2118, KG.k__pe)) && R.T(R.Get(R.Get(n_2118, KG.k__pe), KG.k_before))))
{
V ps_2123 = default;
#line 998 "platform"
ps_2123 = R.Get(R.Get(n_2118, KG.k__pe), KG.k_before);
#line 998 "platform"
R.Call(pushText_2095, V.Undef, R.Call(__peContent_231, V.Undef, ps_2123), ps_2123, n_2118);
}
#line 998 "platform"
R.Call(walk_2096, V.Undef, R.Get(n_2118, KG.k_childNodes), c_2119, n_2118);
#line 998 "platform"
if ((R.T(R.Get(n_2118, KG.k__pe)) && R.T(R.Get(R.Get(n_2118, KG.k__pe), KG.k_after))))
{
V ps_2124 = default;
#line 998 "platform"
ps_2124 = R.Get(R.Get(n_2118, KG.k__pe), KG.k_after);
#line 998 "platform"
R.Call(pushText_2095, V.Undef, R.Call(__peContent_231, V.Undef, ps_2124), ps_2124, n_2118);
}
#line 998 "platform"
R.CallM(out_2092, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"close")).P(KG.k_el, n_2118).P(KG.k_w, R.Add(R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_2122, KG.k_mr)), R.Get(E_2122, KG.k_br)), R.Get(E_2122, KG.k_pr))).P(KG.k_E, E_2122)));
#line 998 "platform"
continue;
}
#line 999 "platform"
R.CallM(out_2092, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"atom")).P(KG.k_el, n_2118)));
#line 999 "platform"
lastSpace_2093 = V.False;
}
}
}
return V.Undef;
}));
#line 1000 "platform"
L_2097 = (R.T(pe_2090) ? ((V)R.ArrSpread(R.Sp((R.T(R.Get(pe_2090, KG.k_before)) ? ((V)R.Arr(((V)JsObject.New().P(KG.k_nodeType, ((V)99)).P(KG.k_pe, ((V)"before"))))) : ((V)R.Arr()))), R.Sp(nodes_2087), R.Sp((R.T(R.Get(pe_2090, KG.k_after)) ? ((V)R.Arr(((V)JsObject.New().P(KG.k_nodeType, ((V)99)).P(KG.k_pe, ((V)"after"))))) : ((V)R.Arr()))))) : nodes_2087);
#line 1001 "platform"
R.Call(walk_2096, V.Undef, L_2097, cs_2088, owner_2089);
#line 1002 "platform"
if (R.T(measureOnly_2091))
{
#line 1002 "platform"
{
foreach (V _it3962 in R.Iter(out_2092))
{
V p_2125 = default;
p_2125 = _it3962;
{
#line 1002 "platform"
if (R.SEq(R.Get(p_2125, KG.k_t), ((V)"atom")))
{
#line 1002 "platform"
if (R.T(R.Get(p_2125, KG.k_el)))
{
V ii_2126 = default;
#line 1002 "platform"
ii_2126 = R.Call(__outerIntrinsic_225, V.Undef, R.Get(p_2125, KG.k_el));
#line 1002 "platform"
R.Set(p_2125, KG.k_w, R.Get(ii_2126, KG.k_max));
#line 1002 "platform"
R.Set(p_2125, KG.k_wmin, R.Get(ii_2126, KG.k_min));
}
else
{
V f_2127 = default;
#line 1002 "platform"
f_2127 = R.Call(__fontOf_196, V.Undef, R.Get(p_2125, KG.k_pe));
#line 1002 "platform"
R.Set(p_2125, KG.k_w, R.Call(__textW_200, V.Undef, f_2127, R.Get(p_2125, KG.k_text), R.Call(__ls_201, V.Undef, R.Get(p_2125, KG.k_pe))));
}
}
else
{
#line 1002 "platform"
if (R.SEq(R.Get(p_2125, KG.k_t), ((V)"abs")))
{
#line 1002 "platform"
R.Set(p_2125, KG.k_w, ((V)0));
}
}
}
}
}
}
#line 1003 "platform"
return out_2092;
return V.Undef;
}));
#line 1004 "platform"
__peContent_231 = R.Ctor(R.Fn("__peContent", 1, (V th3963, V ps_2128) => {
V _t3964 = default;
V c_2129 = default;
V m_2130 = default;
#line 1004 "platform"
c_2129 = (R.T(_t3964 = R.Get(ps_2128, KG.k_content)) ? _t3964 : ((V)""));
#line 1004 "platform"
c_2129 = R.CallM(c_2129, KG.k_trim);
#line 1004 "platform"
m_2130 = R.CallM(((V)R.Re("^(['\"])(.*)\\1$", "")), KG.k_exec, c_2129);
#line 1004 "platform"
return (R.T(m_2130) ? R.CallM(R.GetI(m_2130, ((V)2)), KG.k_replace, ((V)R.Re("\\\\([0-9a-f]{1,6})\\s?", "gi")), ((V)R.Fn("", 2, (V _ath3965, V x_2131, V h_2132) => {
return R.CallM(GL.c_String.Get(), KG.k_fromCodePoint, R.Call(GL.c_parseInt.Get(), V.Undef, h_2132, ((V)16)));
}))) : ((V)""));
return V.Undef;
}));
#line 1005 "platform"
__layoutInline_232 = R.Ctor(R.Fn("__layoutInline", 8, (V th3966, V[] args3966) => {
V _t3968 = default, _t3970 = default, _t3981 = default;
V e_2133 = default;
V cs_2134 = default;
V nodes_2135 = default;
V cx_2136 = default;
V cy_2137 = default;
V cw_2138 = default;
V box_2139 = default;
V pe_2140 = default;
V pieces_2141 = default;
V fontB_2142 = default;
V fmB_2143 = default;
V lhB_2144 = default;
V lines_2145 = default;
V cur_2146 = default;
V curW_2147 = default;
V nowrapAll_2148 = default;
V pushLine_2149 = default;
V y_2150 = default;
V outLines_2151 = default;
V ta_2152 = default;
V maxRight_2153 = default;
V carry_2154 = default;
V passTag_2155 = default;
e_2133 = R.Arg(args3966, 0);
cs_2134 = R.Arg(args3966, 1);
nodes_2135 = R.Arg(args3966, 2);
cx_2136 = R.Arg(args3966, 3);
cy_2137 = R.Arg(args3966, 4);
cw_2138 = R.Arg(args3966, 5);
box_2139 = R.Arg(args3966, 6);
pe_2140 = R.Arg(args3966, 7);
#line 1006 "platform"
pieces_2141 = R.Call(__inlinePieces_230, V.Undef, nodes_2135, cs_2134, e_2133, pe_2140, V.False);
#line 1007 "platform"
fontB_2142 = R.Call(__fontOf_196, V.Undef, cs_2134);
#line 1007 "platform"
fmB_2143 = R.Call(__fontMetrics_198, V.Undef, fontB_2142);
#line 1007 "platform"
lhB_2144 = R.Call(__lineHeight_199, V.Undef, cs_2134, fmB_2143);
#line 1009 "platform"
{
foreach (V _it3967 in R.Iter(pieces_2141))
{
V p_2156 = default;
p_2156 = _it3967;
{
#line 1009 "platform"
if (R.SEq(R.Get(p_2156, KG.k_t), ((V)"atom")))
{
#line 1009 "platform"
if (R.T(R.Get(p_2156, KG.k_el)))
{
V b_2157 = default;
#line 1009 "platform"
b_2157 = R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(p_2156, KG.k_el), ((V)0), ((V)0), cw_2138, V.Null, ((V)JsObject.New().P(KG.k_shrink, V.True).P(KG.k_availW, cw_2138).P(KG.k_noAutoMargin, V.True)));
#line 1009 "platform"
R.Set(p_2156, KG.k_w, R.Add(R.Add(R.Get(b_2157, KG.k_bw), R.Get(b_2157, KG.k_ml)), R.Get(b_2157, KG.k_mr)));
#line 1009 "platform"
R.Set(p_2156, KG.k_h, R.Add(R.Add(R.Get(b_2157, KG.k_bh), R.Get(b_2157, KG.k_mt)), R.Get(b_2157, KG.k_mb)));
#line 1009 "platform"
R.Set(p_2156, KG.k_box, b_2157);
#line 1009 "platform"
R.Set(R.Get(p_2156, KG.k_el), KG.k__atomic, V.True);
}
else
{
V f_2158 = default;
#line 1009 "platform"
f_2158 = R.Call(__fontOf_196, V.Undef, R.Get(p_2156, KG.k_pe));
#line 1009 "platform"
R.Set(p_2156, KG.k_w, R.Call(__textW_200, V.Undef, f_2158, R.Get(p_2156, KG.k_text), R.Call(__ls_201, V.Undef, R.Get(p_2156, KG.k_pe))));
#line 1009 "platform"
R.Set(p_2156, KG.k_h, R.Call(__lineHeight_199, V.Undef, R.Get(p_2156, KG.k_pe), R.Call(__fontMetrics_198, V.Undef, f_2158)));
}
}
else
{
#line 1009 "platform"
if (R.SEq(R.Get(p_2156, KG.k_t), ((V)"abs")))
{
#line 1009 "platform"
R.Set(p_2156, KG.k_w, ((V)0));
}
}
}
}
}
#line 1011 "platform"
lines_2145 = ((V)R.Arr());
#line 1011 "platform"
cur_2146 = ((V)R.Arr());
curW_2147 = ((V)0);
#line 1012 "platform"
nowrapAll_2148 = (R.T(_t3968 = V.Bool(R.SEq(R.Get(cs_2134, KG.k254_white_u2dspace), ((V)"nowrap")))) ? _t3968 : V.Bool(R.SEq(R.Get(cs_2134, KG.k254_white_u2dspace), ((V)"pre"))));
#line 1013 "platform"
pushLine_2149 = ((V)R.Fn("pushLine", 0, (V _ath3969) => {
#line 1013 "platform"
while ((R.T(R.Get(cur_2146, KG.k_length)) && R.SEq(R.Get(R.GetI(cur_2146, R.Sub(R.Get(cur_2146, KG.k_length), ((V)1))), KG.k_t), ((V)"sp"))))
{
#line 1013 "platform"
curW_2147 = R.Sub(curW_2147, R.Get(R.GetI(cur_2146, R.Sub(R.Get(cur_2146, KG.k_length), ((V)1))), KG.k_w));
#line 1013 "platform"
R.CallM(cur_2146, KG.k_pop);
}
#line 1013 "platform"
R.CallM(lines_2145, KG.k_push, ((V)JsObject.New().P(KG.k_items, cur_2146).P(KG.k_w, curW_2147)));
#line 1013 "platform"
cur_2146 = ((V)R.Arr());
#line 1013 "platform"
curW_2147 = ((V)0);
return V.Undef;
}));
#line 1014 "platform"
{
V i_2159 = default;
i_2159 = ((V)0);
for (; R.Lt(i_2159, R.Get(pieces_2141, KG.k_length)); R.PostInc(ref i_2159, 1))
{
V p_2160 = default;
V w_2161 = default;
V canBreakBefore_2162 = default;
#line 1014 "platform"
p_2160 = R.GetI(pieces_2141, i_2159);
#line 1015 "platform"
if (R.SEq(R.Get(p_2160, KG.k_t), ((V)"br")))
{
#line 1015 "platform"
R.Call(pushLine_2149, V.Undef);
#line 1015 "platform"
R.Set(R.GetI(lines_2145, R.Sub(R.Get(lines_2145, KG.k_length), ((V)1))), KG.k_br, V.True);
#line 1015 "platform"
continue;
}
#line 1016 "platform"
if ((R.SEq(R.Get(p_2160, KG.k_t), ((V)"sp")) && R.SEq(R.Get(cur_2146, KG.k_length), ((V)0))))
{
#line 1016 "platform"
continue;
}
#line 1017 "platform"
if (((R.SEq(R.Get(p_2160, KG.k_t), ((V)"open")) || R.SEq(R.Get(p_2160, KG.k_t), ((V)"close"))) || R.SEq(R.Get(p_2160, KG.k_t), ((V)"abs"))))
{
#line 1017 "platform"
R.CallM(cur_2146, KG.k_push, p_2160);
#line 1017 "platform"
curW_2147 = R.Add(curW_2147, R.Get(p_2160, KG.k_w));
#line 1017 "platform"
continue;
}
#line 1019 "platform"
w_2161 = R.Get(p_2160, KG.k_w);
#line 1020 "platform"
canBreakBefore_2162 = (R.T(_t3970 = V.Bool(R.Gt(R.Get(cur_2146, KG.k_length), ((V)0)))) ? R.Call(__canBreakBefore_234, V.Undef, cur_2146, p_2160) : _t3970);
#line 1021 "platform"
if (((R.T(canBreakBefore_2162) && R.Gt(R.Add(curW_2147, w_2161), R.Add(cw_2138, ((V)(0.01D))))) && !R.T(nowrapAll_2148)))
{
#line 1021 "platform"
R.Call(pushLine_2149, V.Undef);
#line 1021 "platform"
if (R.SEq(R.Get(p_2160, KG.k_t), ((V)"sp")))
{
#line 1021 "platform"
continue;
}
}
#line 1022 "platform"
if ((((R.SEq(R.Get(p_2160, KG.k_t), ((V)"tx")) && R.Gt(R.Get(p_2160, KG.k_w), cw_2138)) && R.T(R.Get(p_2160, KG.k_wb))) && !R.T(nowrapAll_2148)))
{
V s_2163 = default;
#line 1022 "platform"
s_2163 = R.Get(p_2160, KG.k_text);
#line 1022 "platform"
while (R.T(s_2163))
{
V k_2164 = default;
V part_2165 = default;
V q_2166 = default;
#line 1022 "platform"
k_2164 = ((V)1);
#line 1022 "platform"
while ((R.Le(k_2164, R.Get(s_2163, KG.k_length)) && R.Le(R.Add(curW_2147, R.Call(__textW_200, V.Undef, R.Get(p_2160, KG.k_font), R.CallM(s_2163, KG.k_slice, ((V)0), k_2164), R.Get(p_2160, KG.k_ls))), cw_2138)))
{
#line 1022 "platform"
R.PostInc(ref k_2164, 1);
}
#line 1022 "platform"
k_2164 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(k_2164, ((V)1)));
#line 1022 "platform"
part_2165 = R.CallM(s_2163, KG.k_slice, ((V)0), k_2164);
#line 1022 "platform"
q_2166 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), p_2160, ((V)JsObject.New().P(KG.k_text, part_2165).P(KG.k_w, R.Call(__textW_200, V.Undef, R.Get(p_2160, KG.k_font), part_2165, R.Get(p_2160, KG.k_ls)))));
#line 1022 "platform"
R.CallM(cur_2146, KG.k_push, q_2166);
#line 1022 "platform"
curW_2147 = R.Add(curW_2147, R.Get(q_2166, KG.k_w));
#line 1022 "platform"
s_2163 = R.CallM(s_2163, KG.k_slice, k_2164);
#line 1022 "platform"
if (R.T(s_2163))
{
#line 1022 "platform"
R.Call(pushLine_2149, V.Undef);
}
}
#line 1022 "platform"
continue;
}
#line 1023 "platform"
R.CallM(cur_2146, KG.k_push, p_2160);
#line 1023 "platform"
curW_2147 = R.Add(curW_2147, w_2161);
}
}
#line 1024 "platform"
if ((R.T(R.Get(cur_2146, KG.k_length)) || !R.T(R.Get(lines_2145, KG.k_length))))
{
#line 1024 "platform"
R.Call(pushLine_2149, V.Undef);
}
#line 1026 "platform"
y_2150 = cy_2137;
#line 1026 "platform"
outLines_2151 = ((V)R.Arr());
#line 1026 "platform"
ta_2152 = R.Get(cs_2134, KG.k269_text_u2dalign);
#line 1026 "platform"
maxRight_2153 = cx_2136;
#line 1026 "platform"
carry_2154 = ((V)R.Arr());
#line 1026 "platform"
passTag_2155 = ((V)JsObject.New());
#line 1027 "platform"
{
foreach (V _it3971 in R.Iter(lines_2145))
{
V ln_2167 = default;
ln_2167 = _it3971;
{
V asc_2168 = default;
V desc_2169 = default;
V stack_2170 = default;
V lineH_2171 = default;
V base_2172 = default;
V x_2173 = default;
V free_2174 = default;
V frags_2175 = default;
V open_2176 = default;
#line 1027 "platform"
if (((!R.T(R.Get(R.Get(ln_2167, KG.k_items), KG.k_length)) && !R.T(R.Get(ln_2167, KG.k_br))) && R.Gt(R.Get(lines_2145, KG.k_length), ((V)1))))
{
#line 1027 "platform"
continue;
}
#line 1028 "platform"
asc_2168 = R.Add(R.Get(fmB_2143, KG.k_asc), R.Div(R.Sub(lhB_2144, R.Add(R.Get(fmB_2143, KG.k_asc), R.Get(fmB_2143, KG.k_desc))), ((V)2)));
desc_2169 = R.Sub(lhB_2144, asc_2168);
#line 1029 "platform"
if (((!R.T(R.Get(R.Get(ln_2167, KG.k_items), KG.k_length)) && !R.T(R.Get(ln_2167, KG.k_br))) && !R.T(R.CallM(pieces_2141, KG.k_some, ((V)R.Fn("", 1, (V _ath3972, V p_2177) => {
return V.Bool(R.SNe(R.Get(p_2177, KG.k_t), ((V)"abs")));
}))))))
{
#line 1029 "platform"
continue;
}
#line 1030 "platform"
stack_2170 = ((V)R.Arr());
#line 1031 "platform"
{
foreach (V _it3973 in R.Iter(carry_2154))
{
V cc_2178 = default;
cc_2178 = _it3973;
{
V c_2179 = default;
V fm_2180 = default;
V lh_2181 = default;
V hl_2182 = default;
V sh_2183 = default;
#line 1031 "platform"
c_2179 = R.Get(R.Get(cc_2178, KG.k_el), KG.k__cs);
#line 1031 "platform"
fm_2180 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, c_2179));
#line 1031 "platform"
lh_2181 = R.Call(__lineHeight_199, V.Undef, c_2179, fm_2180);
#line 1031 "platform"
hl_2182 = R.Div(R.Sub(lh_2181, R.Add(R.Get(fm_2180, KG.k_asc), R.Get(fm_2180, KG.k_desc))), ((V)2));
#line 1031 "platform"
sh_2183 = R.Call(__vshift_236, V.Undef, c_2179, R.Get(cc_2178, KG.k_el), fm_2180);
#line 1031 "platform"
asc_2168 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2168, R.Add(R.Add(R.Get(fm_2180, KG.k_asc), hl_2182), sh_2183));
#line 1031 "platform"
desc_2169 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2169, R.Sub(R.Add(R.Get(fm_2180, KG.k_desc), hl_2182), sh_2183));
}
}
}
#line 1032 "platform"
{
foreach (V _it3974 in R.Iter(R.Get(ln_2167, KG.k_items)))
{
V it_2184 = default;
it_2184 = _it3974;
{
#line 1032 "platform"
if ((R.SEq(R.Get(it_2184, KG.k_t), ((V)"tx")) || R.SEq(R.Get(it_2184, KG.k_t), ((V)"sp"))))
{
V fm_2185 = default;
V lh_2186 = default;
V hl_2187 = default;
V sh_2188 = default;
#line 1032 "platform"
fm_2185 = R.Call(__fontMetrics_198, V.Undef, R.Get(it_2184, KG.k_font));
#line 1032 "platform"
lh_2186 = R.Call(__lineHeight_199, V.Undef, R.Get(it_2184, KG.k_cs), fm_2185);
#line 1032 "platform"
hl_2187 = R.Div(R.Sub(lh_2186, R.Add(R.Get(fm_2185, KG.k_asc), R.Get(fm_2185, KG.k_desc))), ((V)2));
#line 1032 "platform"
sh_2188 = R.Call(__vshift_236, V.Undef, R.Get(it_2184, KG.k_cs), R.Get(it_2184, KG.k_el), fm_2185);
#line 1032 "platform"
asc_2168 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2168, R.Add(R.Add(R.Get(fm_2185, KG.k_asc), hl_2187), sh_2188));
#line 1032 "platform"
desc_2169 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2169, R.Sub(R.Add(R.Get(fm_2185, KG.k_desc), hl_2187), sh_2188));
}
else
{
#line 1033 "platform"
if (R.SEq(R.Get(it_2184, KG.k_t), ((V)"atom")))
{
V ab_2189 = default;
V va_2190 = default;
#line 1033 "platform"
ab_2189 = (R.T(R.Get(it_2184, KG.k_el)) ? R.Call(__atomBaseline_238, V.Undef, it_2184) : R.Mul(R.Get(it_2184, KG.k_h), ((V)(0.8D))));
#line 1033 "platform"
va_2190 = R.Get((R.T(R.Get(it_2184, KG.k_el)) ? R.Get(R.Get(it_2184, KG.k_el), KG.k__cs) : R.Get(it_2184, KG.k_pe)), KG.k270_vertical_u2dali);
#line 1033 "platform"
if (R.SEq(va_2190, ((V)"middle")))
{
V xh_2191 = default;
V half_2192 = default;
#line 1033 "platform"
xh_2191 = R.Mul(R.Get(fmB_2143, KG.k_asc), ((V)(0.5D)));
#line 1033 "platform"
half_2192 = R.Div(R.Get(it_2184, KG.k_h), ((V)2));
#line 1033 "platform"
asc_2168 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2168, R.Add(half_2192, R.Mul(xh_2191, ((V)(0.5D)))));
#line 1033 "platform"
desc_2169 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2169, R.Sub(half_2192, R.Mul(xh_2191, ((V)(0.5D)))));
}
else
{
#line 1033 "platform"
if ((R.SEq(va_2190, ((V)"top")) || R.SEq(va_2190, ((V)"text-top"))))
{
#line 1033 "platform"
desc_2169 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2169, R.Sub(R.Get(it_2184, KG.k_h), asc_2168));
}
else
{
#line 1033 "platform"
if ((R.SEq(va_2190, ((V)"bottom")) || R.SEq(va_2190, ((V)"text-bottom"))))
{
#line 1033 "platform"
asc_2168 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2168, R.Sub(R.Get(it_2184, KG.k_h), desc_2169));
}
else
{
V sh_2193 = default;
#line 1033 "platform"
sh_2193 = R.Call(__vshiftLen_237, V.Undef, va_2190, (R.T(R.Get(it_2184, KG.k_el)) ? R.Get(R.Get(it_2184, KG.k_el), KG.k__cs) : R.Get(it_2184, KG.k_pe)));
#line 1033 "platform"
asc_2168 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2168, R.Add(ab_2189, sh_2193));
#line 1033 "platform"
desc_2169 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2169, R.Sub(R.Sub(R.Get(it_2184, KG.k_h), ab_2189), sh_2193));
}
}
}
}
else
{
#line 1034 "platform"
if (R.SEq(R.Get(it_2184, KG.k_t), ((V)"open")))
{
V c_2194 = default;
V fm_2195 = default;
V lh_2196 = default;
V hl_2197 = default;
V sh_2198 = default;
#line 1034 "platform"
c_2194 = R.Get(R.Get(it_2184, KG.k_el), KG.k__cs);
#line 1034 "platform"
fm_2195 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, c_2194));
#line 1034 "platform"
lh_2196 = R.Call(__lineHeight_199, V.Undef, c_2194, fm_2195);
#line 1034 "platform"
hl_2197 = R.Div(R.Sub(lh_2196, R.Add(R.Get(fm_2195, KG.k_asc), R.Get(fm_2195, KG.k_desc))), ((V)2));
#line 1034 "platform"
sh_2198 = R.Call(__vshift_236, V.Undef, c_2194, R.Get(it_2184, KG.k_el), fm_2195);
#line 1034 "platform"
asc_2168 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2168, R.Add(R.Add(R.Get(fm_2195, KG.k_asc), hl_2197), sh_2198));
#line 1034 "platform"
desc_2169 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2169, R.Sub(R.Add(R.Get(fm_2195, KG.k_desc), hl_2197), sh_2198));
}
}
}
}
}
}
#line 1035 "platform"
lineH_2171 = R.Add(asc_2168, desc_2169);
#line 1035 "platform"
base_2172 = R.Add(y_2150, asc_2168);
#line 1036 "platform"
x_2173 = cx_2136;
#line 1036 "platform"
free_2174 = R.Sub(cw_2138, R.Get(ln_2167, KG.k_w));
#line 1036 "platform"
if (R.SEq(ta_2152, ((V)"center")))
{
#line 1036 "platform"
x_2173 = R.Add(x_2173, R.Div(free_2174, ((V)2)));
}
else
{
#line 1036 "platform"
if ((R.SEq(ta_2152, ((V)"right")) || R.SEq(ta_2152, ((V)"end"))))
{
#line 1036 "platform"
x_2173 = R.Add(x_2173, free_2174);
}
}
#line 1037 "platform"
if ((R.Lt(free_2174, ((V)0)) && R.SEq(ta_2152, ((V)"center"))))
{
#line 1037 "platform"
x_2173 = R.Add(cx_2136, R.Div(free_2174, ((V)2)));
}
#line 1038 "platform"
frags_2175 = ((V)R.Arr());
#line 1038 "platform"
open_2176 = ((V)R.Arr());
#line 1039 "platform"
{
foreach (V _it3975 in R.Iter(carry_2154))
{
V cc_2199 = default;
cc_2199 = _it3975;
{
V fm_2200 = default;
V sh_2201 = default;
V fr_2202 = default;
V b_2203 = default;
#line 1039 "platform"
fm_2200 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, R.Get(R.Get(cc_2199, KG.k_el), KG.k__cs)));
#line 1039 "platform"
sh_2201 = R.Call(__vshift_236, V.Undef, R.Get(R.Get(cc_2199, KG.k_el), KG.k__cs), R.Get(cc_2199, KG.k_el), fm_2200);
#line 1039 "platform"
fr_2202 = ((V)JsObject.New().P(KG.k_t, ((V)"ib")).P(KG.k_el, R.Get(cc_2199, KG.k_el)).P(KG.k_x, x_2173).P(KG.k_y, R.Sub(R.Sub(R.Sub(R.Sub(base_2172, sh_2201), R.Get(fm_2200, KG.k_asc)), R.Get(R.Get(cc_2199, KG.k_E), KG.k_pt)), R.Get(R.Get(cc_2199, KG.k_E), KG.k_bt))).P(KG.k_h, R.Add(R.Add(R.Add(R.Add(R.Add(R.Get(fm_2200, KG.k_asc), R.Get(fm_2200, KG.k_desc)), R.Get(R.Get(cc_2199, KG.k_E), KG.k_pt)), R.Get(R.Get(cc_2199, KG.k_E), KG.k_pb)), R.Get(R.Get(cc_2199, KG.k_E), KG.k_bt)), R.Get(R.Get(cc_2199, KG.k_E), KG.k_bb))).P(KG.k_w, ((V)0)).P(KG.k_first, V.False).P(KG.k_last, V.False).P(KG.k_E, R.Get(cc_2199, KG.k_E)));
#line 1039 "platform"
R.CallM(frags_2175, KG.k_push, fr_2202);
#line 1039 "platform"
R.CallM(open_2176, KG.k_push, fr_2202);
#line 1039 "platform"
b_2203 = R.Get(R.Get(cc_2199, KG.k_el), KG.k__box);
#line 1039 "platform"
if ((R.T(b_2203) && R.T(R.Get(b_2203, KG.k_frs))))
{
#line 1039 "platform"
R.CallM(R.Get(b_2203, KG.k_frs), KG.k_push, fr_2202);
}
}
}
}
#line 1040 "platform"
{
foreach (V _it3976 in R.Iter(R.Get(ln_2167, KG.k_items)))
{
V it_2204 = default;
it_2204 = _it3976;
{
#line 1041 "platform"
if (R.SEq(R.Get(it_2204, KG.k_t), ((V)"open")))
{
V fm_2205 = default;
V sh_2206 = default;
V fr_2207 = default;
#line 1041 "platform"
fm_2205 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, R.Get(R.Get(it_2204, KG.k_el), KG.k__cs)));
#line 1041 "platform"
sh_2206 = R.Call(__vshift_236, V.Undef, R.Get(R.Get(it_2204, KG.k_el), KG.k__cs), R.Get(it_2204, KG.k_el), fm_2205);
#line 1041 "platform"
fr_2207 = ((V)JsObject.New().P(KG.k_t, ((V)"ib")).P(KG.k_el, R.Get(it_2204, KG.k_el)).P(KG.k_x, R.Add(x_2173, R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2204, KG.k_E), KG.k_ml)))).P(KG.k_y, R.Sub(R.Sub(R.Sub(R.Sub(base_2172, sh_2206), R.Get(fm_2205, KG.k_asc)), R.Get(R.Get(it_2204, KG.k_E), KG.k_pt)), R.Get(R.Get(it_2204, KG.k_E), KG.k_bt))).P(KG.k_h, R.Add(R.Add(R.Add(R.Add(R.Add(R.Get(fm_2205, KG.k_asc), R.Get(fm_2205, KG.k_desc)), R.Get(R.Get(it_2204, KG.k_E), KG.k_pt)), R.Get(R.Get(it_2204, KG.k_E), KG.k_pb)), R.Get(R.Get(it_2204, KG.k_E), KG.k_bt)), R.Get(R.Get(it_2204, KG.k_E), KG.k_bb))).P(KG.k_w, ((V)0)).P(KG.k_first, V.True).P(KG.k_last, V.False).P(KG.k_E, R.Get(it_2204, KG.k_E)));
#line 1041 "platform"
R.CallM(frags_2175, KG.k_push, fr_2207);
#line 1041 "platform"
R.CallM(open_2176, KG.k_push, fr_2207);
#line 1041 "platform"
x_2173 = R.Add(x_2173, R.Get(it_2204, KG.k_w));
#line 1041 "platform"
R.Set(R.Get(it_2204, KG.k_el), KG.k__box, (((R.T(R.Get(R.Get(it_2204, KG.k_el), KG.k__box)) && R.T(R.Get(R.Get(R.Get(it_2204, KG.k_el), KG.k__box), KG.k_inl))) && R.SEq(R.Get(R.Get(R.Get(it_2204, KG.k_el), KG.k__box), KG.k_lineSet), passTag_2155)) ? R.Get(R.Get(it_2204, KG.k_el), KG.k__box) : ((V)JsObject.New().P(KG.k_inl, V.True).P(KG.k_bx, R.Get(fr_2207, KG.k_x)).P(KG.k_by, R.Get(fr_2207, KG.k_y)).P(KG.k_bw, ((V)0)).P(KG.k_bh, R.Get(fr_2207, KG.k_h)).P(KG.k_lineSet, passTag_2155).P(KG.k_blw, R.Get(R.Get(it_2204, KG.k_E), KG.k_bl)).P(KG.k_btw, R.Get(R.Get(it_2204, KG.k_E), KG.k_bt)).P(KG.k_pw, ((V)0)).P(KG.k_ph, R.Get(fr_2207, KG.k_h)).P(KG.k_cw, ((V)0)).P(KG.k_ch, ((V)0)).P(KG.k_frs, ((V)R.Arr())))));
#line 1041 "platform"
R.CallM(R.Get(R.Get(R.Get(it_2204, KG.k_el), KG.k__box), KG.k_frs), KG.k_push, fr_2207);
#line 1041 "platform"
continue;
}
#line 1042 "platform"
if (R.SEq(R.Get(it_2204, KG.k_t), ((V)"close")))
{
V fr_2208 = default;
#line 1042 "platform"
fr_2208 = R.CallM(open_2176, KG.k_pop);
#line 1042 "platform"
if (R.T(fr_2208))
{
V b_2209 = default;
#line 1042 "platform"
R.Set(fr_2208, KG.k_w, R.Sub(R.Sub(R.Add(x_2173, R.Get(it_2204, KG.k_w)), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2204, KG.k_E), KG.k_mr))), R.Get(fr_2208, KG.k_x)));
#line 1042 "platform"
R.Set(fr_2208, KG.k_last, V.True);
#line 1042 "platform"
b_2209 = R.Get(R.Get(it_2204, KG.k_el), KG.k__box);
#line 1042 "platform"
if ((R.T(b_2209) && R.T(R.Get(b_2209, KG.k_frs))))
{
#line 1042 "platform"
R.Call(__inlBoxUnion_233, V.Undef, b_2209);
}
}
#line 1042 "platform"
x_2173 = R.Add(x_2173, R.Get(it_2204, KG.k_w));
#line 1042 "platform"
continue;
}
#line 1043 "platform"
if (R.SEq(R.Get(it_2204, KG.k_t), ((V)"abs")))
{
#line 1043 "platform"
R.Call(__queueAbs_228, V.Undef, R.Get(it_2204, KG.k_el), x_2173, y_2150);
#line 1043 "platform"
continue;
}
#line 1044 "platform"
if ((R.SEq(R.Get(it_2204, KG.k_t), ((V)"tx")) || R.SEq(R.Get(it_2204, KG.k_t), ((V)"sp"))))
{
V fm_2210 = default;
V sh_2211 = default;
#line 1044 "platform"
fm_2210 = R.Call(__fontMetrics_198, V.Undef, R.Get(it_2204, KG.k_font));
#line 1044 "platform"
sh_2211 = R.Call(__vshift_236, V.Undef, R.Get(it_2204, KG.k_cs), R.Get(it_2204, KG.k_el), fm_2210);
#line 1044 "platform"
if ((R.SEq(R.Get(it_2204, KG.k_t), ((V)"tx")) || R.T(R.Get(frags_2175, KG.k_length))))
{
#line 1044 "platform"
R.CallM(frags_2175, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"tx")).P(KG.k_text, (R.SEq(R.Get(it_2204, KG.k_t), ((V)"sp")) ? ((V)" ") : R.Get(it_2204, KG.k_text))).P(KG.k_x, x_2173).P(KG.k_y, R.Sub(base_2172, sh_2211)).P(KG.k_w, R.Get(it_2204, KG.k_w)).P(KG.k_cs, R.Get(it_2204, KG.k_cs)).P(KG.k_font, R.Get(it_2204, KG.k_font)).P(KG.k_ls, R.Get(it_2204, KG.k_ls)).P(KG.k_el, R.Get(it_2204, KG.k_el))));
}
#line 1044 "platform"
x_2173 = R.Add(x_2173, R.Get(it_2204, KG.k_w));
#line 1044 "platform"
continue;
}
#line 1045 "platform"
if (R.SEq(R.Get(it_2204, KG.k_t), ((V)"atom")))
{
#line 1045 "platform"
if (R.T(R.Get(it_2204, KG.k_el)))
{
V b_2212 = default;
V va_2213 = default;
V ab_2214 = default;
V ty_2215 = default;
#line 1045 "platform"
b_2212 = R.Get(it_2204, KG.k_box);
#line 1045 "platform"
va_2213 = R.Get(R.Get(R.Get(it_2204, KG.k_el), KG.k__cs), KG.k270_vertical_u2dali);
#line 1045 "platform"
ab_2214 = R.Call(__atomBaseline_238, V.Undef, it_2204);
#line 1045 "platform"
ty_2215 = V.Undef;
#line 1045 "platform"
if (R.SEq(va_2213, ((V)"middle")))
{
#line 1045 "platform"
ty_2215 = R.Sub(R.Sub(base_2172, R.Mul(R.Get(fmB_2143, KG.k_asc), ((V)(0.25D)))), R.Div(R.Get(it_2204, KG.k_h), ((V)2)));
}
else
{
#line 1045 "platform"
if ((R.SEq(va_2213, ((V)"top")) || R.SEq(va_2213, ((V)"text-top"))))
{
#line 1045 "platform"
ty_2215 = y_2150;
}
else
{
#line 1045 "platform"
if ((R.SEq(va_2213, ((V)"bottom")) || R.SEq(va_2213, ((V)"text-bottom"))))
{
#line 1045 "platform"
ty_2215 = R.Sub(R.Add(y_2150, lineH_2171), R.Get(it_2204, KG.k_h));
}
else
{
#line 1045 "platform"
ty_2215 = R.Sub(R.Sub(base_2172, ab_2214), R.Call(__vshiftLen_237, V.Undef, va_2213, R.Get(R.Get(it_2204, KG.k_el), KG.k__cs)));
}
}
}
#line 1045 "platform"
R.Call(__shiftBox_218, V.Undef, R.Get(it_2204, KG.k_el), R.Sub(x_2173, R.Sub(R.Get(b_2212, KG.k_bx), R.Get(b_2212, KG.k_ml))), R.Sub(ty_2215, R.Sub(R.Get(b_2212, KG.k_by), R.Get(b_2212, KG.k_mt))));
#line 1045 "platform"
R.CallM(frags_2175, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"atom")).P(KG.k_el, R.Get(it_2204, KG.k_el))));
}
else
{
#line 1045 "platform"
R.CallM(frags_2175, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"tx")).P(KG.k_text, R.Get(it_2204, KG.k_text)).P(KG.k_x, x_2173).P(KG.k_y, base_2172).P(KG.k_w, R.Get(it_2204, KG.k_w)).P(KG.k_cs, R.Get(it_2204, KG.k_pe)).P(KG.k_font, R.Call(__fontOf_196, V.Undef, R.Get(it_2204, KG.k_pe))).P(KG.k_ls, R.Call(__ls_201, V.Undef, R.Get(it_2204, KG.k_pe))).P(KG.k_el, R.Get(it_2204, KG.k_owner))));
}
#line 1045 "platform"
x_2173 = R.Add(x_2173, R.Get(it_2204, KG.k_w));
#line 1045 "platform"
continue;
}
}
}
}
#line 1046 "platform"
{
foreach (V _it3977 in R.Iter(open_2176))
{
V fr_2216 = default;
fr_2216 = _it3977;
{
V b_2217 = default;
#line 1046 "platform"
R.Set(fr_2216, KG.k_w, R.Sub(x_2173, R.Get(fr_2216, KG.k_x)));
#line 1046 "platform"
b_2217 = R.Get(R.Get(fr_2216, KG.k_el), KG.k__box);
#line 1046 "platform"
if ((R.T(b_2217) && R.T(R.Get(b_2217, KG.k_frs))))
{
#line 1046 "platform"
R.Call(__inlBoxUnion_233, V.Undef, b_2217);
}
}
}
}
#line 1047 "platform"
carry_2154 = R.CallM(open_2176, KG.k_map, ((V)R.Fn("", 1, (V _ath3978, V fr_2218) => {
return ((V)JsObject.New().P(KG.k_el, R.Get(fr_2218, KG.k_el)).P(KG.k_E, R.Get(fr_2218, KG.k_E)));
})));
#line 1048 "platform"
maxRight_2153 = R.CallM(GL.c_Math.Get(), KG.k_max, maxRight_2153, x_2173);
#line 1049 "platform"
R.CallM(outLines_2151, KG.k_push, ((V)JsObject.New().P(KG.k_frags, frags_2175).P(KG.k_y, y_2150).P(KG.k_h, lineH_2171).P(KG.k_base, base_2172).P(KG.k_bo, R.Sub(base_2172, y_2150)).P(KG.k_w, R.Get(ln_2167, KG.k_w)).P(KG.k_x0, cx_2136)));
#line 1050 "platform"
if ((R.Get(box_2139, KG.k_baseline)).IsNullish)
{
#line 1050 "platform"
R.Set(box_2139, KG.k_baseline, base_2172);
}
#line 1050 "platform"
R.Set(box_2139, KG.k_lastBaseline, base_2172);
#line 1051 "platform"
y_2150 = R.Add(y_2150, lineH_2171);
}
}
}
#line 1053 "platform"
if (((R.SEq(R.Get(cs_2134, KG.k280_text_u2doverflo), ((V)"ellipsis")) && R.SNe(R.Get(cs_2134, KG.k_overflowX), ((V)"visible"))) && R.T(R.Get(outLines_2151, KG.k_length))))
{
#line 1053 "platform"
{
foreach (V _it3979 in R.Iter(outLines_2151))
{
V L_2219 = default;
L_2219 = _it3979;
{
V right_2220 = default;
V tf_2221 = default;
V last_2222 = default;
V ell_2223 = default;
#line 1053 "platform"
right_2220 = R.Add(cx_2136, cw_2138);
#line 1053 "platform"
tf_2221 = R.CallM(R.Get(L_2219, KG.k_frags), KG.k_filter, ((V)R.Fn("", 1, (V _ath3980, V f_2224) => {
return V.Bool(R.SEq(R.Get(f_2224, KG.k_t), ((V)"tx")));
})));
#line 1053 "platform"
if (!R.T(R.Get(tf_2221, KG.k_length)))
{
#line 1053 "platform"
continue;
}
#line 1053 "platform"
last_2222 = R.GetI(tf_2221, R.Sub(R.Get(tf_2221, KG.k_length), ((V)1)));
#line 1053 "platform"
if (R.Le(R.Add(R.Get(last_2222, KG.k_x), R.Get(last_2222, KG.k_w)), R.Add(right_2220, ((V)(0.5D)))))
{
#line 1053 "platform"
continue;
}
#line 1053 "platform"
ell_2223 = ((V)"…");
#line 1053 "platform"
{
V k_2225 = default;
k_2225 = R.Sub(R.Get(tf_2221, KG.k_length), ((V)1));
for (; R.Ge(k_2225, ((V)0)); R.PostInc(ref k_2225, -1))
{
V f_2226 = default;
V s_2227 = default;
V ew_2228 = default;
#line 1053 "platform"
f_2226 = R.GetI(tf_2221, k_2225);
#line 1053 "platform"
if (R.Ge(R.Get(f_2226, KG.k_x), right_2220))
{
#line 1053 "platform"
R.Set(f_2226, KG.k_text, ((V)""));
#line 1053 "platform"
continue;
}
#line 1053 "platform"
s_2227 = R.Get(f_2226, KG.k_text);
#line 1053 "platform"
ew_2228 = R.Call(__textW_200, V.Undef, R.Get(f_2226, KG.k_font), ell_2223, R.Get(f_2226, KG.k_ls));
#line 1053 "platform"
while ((R.T(R.Get(s_2227, KG.k_length)) && R.Gt(R.Add(R.Add(R.Get(f_2226, KG.k_x), R.Call(__textW_200, V.Undef, R.Get(f_2226, KG.k_font), s_2227, R.Get(f_2226, KG.k_ls))), ew_2228), right_2220)))
{
#line 1053 "platform"
s_2227 = R.CallM(s_2227, KG.k_slice, ((V)0), ((V)(-1)));
}
#line 1053 "platform"
R.Set(f_2226, KG.k_text, R.Add(R.CallM(s_2227, KG.k_replace, ((V)R.Re("\\s+$", "")), ((V)"")), ell_2223));
#line 1053 "platform"
R.Set(f_2226, KG.k_w, R.Call(__textW_200, V.Undef, R.Get(f_2226, KG.k_font), R.Get(f_2226, KG.k_text), R.Get(f_2226, KG.k_ls)));
#line 1053 "platform"
break;
}
}
}
}
}
}
#line 1054 "platform"
R.Set(box_2139, KG.k_lines, (R.T(R.Get(box_2139, KG.k_lines)) ? R.CallM(R.Get(box_2139, KG.k_lines), KG.k_concat, outLines_2151) : outLines_2151));
#line 1054 "platform"
R.Set(box_2139, KG.k_maxRight, maxRight_2153);
#line 1055 "platform"
R.Set(box_2139, KG.k_contentRight, R.CallM(GL.c_Math.Get(), KG.k_max, (R.T(_t3981 = R.Get(box_2139, KG.k_contentRight)) ? _t3981 : ((V)0)), maxRight_2153));
#line 1056 "platform"
return R.Sub(y_2150, cy_2137);
return V.Undef;
}));
#line 1057 "platform"
__inlBoxUnion_233 = R.Ctor(R.Fn("__inlBoxUnion", 1, (V th3982, V b_2229) => {
V x0_2230 = default;
V y0_2231 = default;
V x1_2232 = default;
V y1_2233 = default;
#line 1057 "platform"
x0_2230 = ((V)double.PositiveInfinity);
y0_2231 = ((V)double.PositiveInfinity);
x1_2232 = R.Neg(((V)double.PositiveInfinity));
y1_2233 = R.Neg(((V)double.PositiveInfinity));
#line 1057 "platform"
{
foreach (V _it3983 in R.Iter(R.Get(b_2229, KG.k_frs)))
{
V f_2234 = default;
f_2234 = _it3983;
{
#line 1057 "platform"
x0_2230 = R.CallM(GL.c_Math.Get(), KG.k_min, x0_2230, R.Get(f_2234, KG.k_x));
#line 1057 "platform"
y0_2231 = R.CallM(GL.c_Math.Get(), KG.k_min, y0_2231, R.Get(f_2234, KG.k_y));
#line 1057 "platform"
x1_2232 = R.CallM(GL.c_Math.Get(), KG.k_max, x1_2232, R.Add(R.Get(f_2234, KG.k_x), R.Get(f_2234, KG.k_w)));
#line 1057 "platform"
y1_2233 = R.CallM(GL.c_Math.Get(), KG.k_max, y1_2233, R.Add(R.Get(f_2234, KG.k_y), R.Get(f_2234, KG.k_h)));
}
}
}
#line 1057 "platform"
R.Set(b_2229, KG.k_bx, x0_2230);
#line 1057 "platform"
R.Set(b_2229, KG.k_by, y0_2231);
#line 1057 "platform"
R.Set(b_2229, KG.k_bw, R.Sub(x1_2232, x0_2230));
#line 1057 "platform"
R.Set(b_2229, KG.k_bh, R.Sub(y1_2233, y0_2231));
#line 1057 "platform"
R.Set(b_2229, KG.k_pw, R.Get(b_2229, KG.k_bw));
#line 1057 "platform"
R.Set(b_2229, KG.k_ph, R.Get(b_2229, KG.k_bh));
return V.Undef;
}));
#line 1058 "platform"
__canBreakBefore_234 = R.Ctor(R.Fn("__canBreakBefore", 2, (V th3984, V cur_2235, V p_2236) => {
V _t3985 = default;
V prev_2237 = default;
V k_2238 = default;
V q_2239 = default;
#line 1058 "platform"
if (R.SEq(R.Get(p_2236, KG.k_t), ((V)"sp")))
{
#line 1058 "platform"
return V.False;
}
#line 1058 "platform"
prev_2237 = R.GetI(cur_2235, R.Sub(R.Get(cur_2235, KG.k_length), ((V)1)));
#line 1058 "platform"
k_2238 = R.Sub(R.Get(cur_2235, KG.k_length), ((V)1));
#line 1058 "platform"
while ((R.Ge(k_2238, ((V)0)) && ((R.SEq(R.Get(R.GetI(cur_2235, k_2238), KG.k_t), ((V)"open")) || R.SEq(R.Get(R.GetI(cur_2235, k_2238), KG.k_t), ((V)"close"))) || R.SEq(R.Get(R.GetI(cur_2235, k_2238), KG.k_t), ((V)"abs")))))
{
#line 1058 "platform"
R.PostInc(ref k_2238, -1);
}
#line 1058 "platform"
if (R.Lt(k_2238, ((V)0)))
{
#line 1058 "platform"
return V.False;
}
#line 1058 "platform"
q_2239 = R.GetI(cur_2235, k_2238);
#line 1058 "platform"
if (R.SEq(R.Get(q_2239, KG.k_t), ((V)"sp")))
{
#line 1058 "platform"
return R.Get(q_2239, KG.k_brk);
}
#line 1058 "platform"
if ((R.SEq(R.Get(p_2236, KG.k_t), ((V)"atom")) || R.SEq(R.Get(q_2239, KG.k_t), ((V)"atom"))))
{
#line 1058 "platform"
return (R.T(_t3985 = V.Bool(!(((R.SEq(R.Get(p_2236, KG.k_t), ((V)"atom")) && R.T(R.Get(p_2236, KG.k_el))) && R.T(R.Get(R.Get(p_2236, KG.k_el), KG.k__cs))) && R.SEq(R.Get(R.Get(R.Get(p_2236, KG.k_el), KG.k__cs), KG.k254_white_u2dspace), ((V)"nowrap"))))) ? R.Call(__wrapAllowed_235, V.Undef, q_2239, p_2236) : _t3985);
}
#line 1058 "platform"
return V.False;
return V.Undef;
}));
#line 1059 "platform"
__wrapAllowed_235 = R.Ctor(R.Fn("__wrapAllowed", 2, (V th3986, V q_2240, V p_2241) => {
V _t3987 = default, _t3988 = default, _t3989 = default, _t3990 = default;
V c_2242 = default;
#line 1059 "platform"
c_2242 = (R.T(_t3987 = (R.T(_t3988 = (R.T(_t3989 = R.Get(p_2241, KG.k_el)) ? R.Get(R.Get(p_2241, KG.k_el), KG.k_parentNode) : _t3989)) ? R.Get(R.Get(R.Get(p_2241, KG.k_el), KG.k_parentNode), KG.k__cs) : _t3988)) ? _t3987 : (R.T(_t3990 = R.Get(q_2240, KG.k_el)) ? R.Get(R.Get(q_2240, KG.k_el), KG.k__cs) : _t3990));
#line 1059 "platform"
if ((R.T(c_2242) && (R.SEq(R.Get(c_2242, KG.k254_white_u2dspace), ((V)"nowrap")) || R.SEq(R.Get(c_2242, KG.k254_white_u2dspace), ((V)"pre")))))
{
#line 1059 "platform"
return V.False;
}
#line 1059 "platform"
return V.True;
return V.Undef;
}));
#line 1060 "platform"
__vshift_236 = R.Ctor(R.Fn("__vshift", 3, (V th3991, V cs_2243, V el_2244, V fm_2245) => {
V va_2246 = default;
#line 1060 "platform"
va_2246 = R.Get(cs_2243, KG.k270_vertical_u2dali);
#line 1060 "platform"
if ((!R.T(va_2246) || R.SEq(va_2246, ((V)"baseline"))))
{
#line 1060 "platform"
return ((V)0);
}
#line 1060 "platform"
if (R.SEq(va_2246, ((V)"super")))
{
#line 1060 "platform"
return R.Mul(R.Get(fm_2245, KG.k_asc), ((V)(0.33D)));
}
#line 1060 "platform"
if (R.SEq(va_2246, ((V)"sub")))
{
#line 1060 "platform"
return R.Mul(R.Neg(R.Get(fm_2245, KG.k_desc)), ((V)(0.8D)));
}
#line 1060 "platform"
if (((((R.SEq(va_2246, ((V)"middle")) || R.SEq(va_2246, ((V)"top"))) || R.SEq(va_2246, ((V)"bottom"))) || R.SEq(va_2246, ((V)"text-top"))) || R.SEq(va_2246, ((V)"text-bottom"))))
{
#line 1060 "platform"
return ((V)0);
}
#line 1060 "platform"
return R.Call(__vshiftLen_237, V.Undef, va_2246, cs_2243);
return V.Undef;
}));
#line 1061 "platform"
__vshiftLen_237 = R.Ctor(R.Fn("__vshiftLen", 2, (V th3992, V va_2247, V cs_2248) => {
#line 1061 "platform"
if (((!R.T(va_2247) || R.SEq(va_2247, ((V)"baseline"))) || !R.T(R.CallM(((V)R.Re("^-?[\\d.]", "")), KG.k_test, va_2247))))
{
#line 1061 "platform"
return ((V)0);
}
#line 1061 "platform"
return R.Call(__px_195, V.Undef, va_2247, ((V)JsObject.New().P(KG.k_pct, R.Call(__lineHeight_199, V.Undef, cs_2248, R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, cs_2248)))).P(KG.k_fs, R.Get(cs_2248, KG.k___fs))));
return V.Undef;
}));
#line 1062 "platform"
__atomBaseline_238 = R.Ctor(R.Fn("__atomBaseline", 1, (V th3993, V it_2249) => {
V e_2250 = default;
V b_2251 = default;
V cs_2252 = default;
V lb_2253 = default;
#line 1062 "platform"
e_2250 = R.Get(it_2249, KG.k_el);
b_2251 = R.Get(it_2249, KG.k_box);
#line 1062 "platform"
cs_2252 = R.Get(e_2250, KG.k__cs);
#line 1063 "platform"
if (R.T(R.Call(__isReplaced_205, V.Undef, e_2250)))
{
#line 1063 "platform"
if ((R.SEq(R.Get(e_2250, KG.k__tag), ((V)"input")) || R.SEq(R.Get(e_2250, KG.k__tag), ((V)"select"))))
{
V fm_2254 = default;
#line 1063 "platform"
fm_2254 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, cs_2252));
#line 1063 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Get(b_2251, KG.k_mt), R.Get(b_2251, KG.k_btw)), R.Get(b_2251, KG.k_pt)), R.Div(R.Sub(R.Sub(R.Sub(R.Sub(R.Sub(R.Get(b_2251, KG.k_bh), R.Get(b_2251, KG.k_btw)), R.Get(b_2251, KG.k_bbw)), R.Get(b_2251, KG.k_pt)), R.Get(b_2251, KG.k_pb)), R.Add(R.Get(fm_2254, KG.k_asc), R.Get(fm_2254, KG.k_desc))), ((V)2))), R.Get(fm_2254, KG.k_asc));
}
#line 1063 "platform"
return R.Sub(R.Get(it_2249, KG.k_h), R.Mul(R.Get(b_2251, KG.k_mb), ((V)0)));
}
#line 1064 "platform"
lb_2253 = R.Call(__lastBaseline_239, V.Undef, e_2250);
#line 1064 "platform"
if (((lb_2253).IsNullish || ((R.SNe(R.Get(cs_2252, KG.k_overflowY), ((V)"visible")) && !(R.Get(cs_2252, KG.k_overflowY)).IsUndef) && R.SEq(R.Get(cs_2252, KG.k_display), ((V)"inline-block")))))
{
#line 1064 "platform"
return R.Add(R.Get(b_2251, KG.k_mt), R.Get(b_2251, KG.k_bh));
}
#line 1064 "platform"
return R.Sub(lb_2253, R.Sub(R.Get(b_2251, KG.k_by), R.Get(b_2251, KG.k_mt)));
return V.Undef;
}));
#line 1065 "platform"
__lastBaseline_239 = R.Ctor(R.Fn("__lastBaseline", 1, (V th3994, V e_2255) => {
V b_2256 = default;
V last_2257 = default;
#line 1065 "platform"
b_2256 = R.Get(e_2255, KG.k__box);
#line 1065 "platform"
if (!R.T(b_2256))
{
#line 1065 "platform"
return V.Null;
}
#line 1065 "platform"
if ((R.SEq(R.Call(__inner_206, V.Undef, R.Get(e_2255, KG.k__cs)), ((V)"flex")) || R.SEq(R.Call(__inner_206, V.Undef, R.Get(e_2255, KG.k__cs)), ((V)"grid"))))
{
#line 1065 "platform"
{
foreach (V _it3995 in R.Iter(R.Get(e_2255, KG.k_children)))
{
V c_2258 = default;
c_2258 = _it3995;
{
#line 1065 "platform"
if (((R.T(R.Get(c_2258, KG.k__box)) && R.T(R.Get(c_2258, KG.k__cs))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2258, KG.k__cs)))))
{
V v_2259 = default;
#line 1065 "platform"
v_2259 = R.Call(__lastBaseline_239, V.Undef, c_2258);
#line 1065 "platform"
if (!(v_2259).IsNullish)
{
#line 1065 "platform"
return v_2259;
}
}
}
}
}
#line 1065 "platform"
return V.Null;
}
#line 1066 "platform"
if ((!(R.Get(b_2256, KG.k_lastBaseline)).IsNullish && !R.T(R.Get(b_2256, KG.k_anonLines))))
{
#line 1066 "platform"
return R.Get(b_2256, KG.k_lastBaseline);
}
#line 1066 "platform"
last_2257 = V.Null;
#line 1066 "platform"
if (!(R.Get(b_2256, KG.k_lastBaseline)).IsNullish)
{
#line 1066 "platform"
last_2257 = R.Get(b_2256, KG.k_lastBaseline);
}
#line 1066 "platform"
{
foreach (V _it3996 in R.Iter(R.Get(e_2255, KG.k_children)))
{
V c_2260 = default;
c_2260 = _it3996;
{
#line 1066 "platform"
if (((((R.T(R.Get(c_2260, KG.k__box)) && !R.T(R.Get(c_2260, KG.k__atomic))) && R.T(R.Get(c_2260, KG.k__cs))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2260, KG.k__cs)))) && R.T(R.Call(__isBlockLevel_202, V.Undef, R.Get(c_2260, KG.k__cs)))))
{
V v_2261 = default;
#line 1066 "platform"
v_2261 = R.Call(__lastBaseline_239, V.Undef, c_2260);
#line 1066 "platform"
if (!(v_2261).IsNullish)
{
#line 1066 "platform"
last_2257 = v_2261;
}
}
}
}
}
#line 1066 "platform"
return last_2257;
return V.Undef;
}));
#line 1068 "platform"
__flexItems_240 = R.Ctor(R.Fn("__flexItems", 1, (V th3997, V e_2262) => {
V out_2263 = default;
V anon_2264 = default;
V nodes_2265 = default;
V add_2266 = default;
#line 1068 "platform"
out_2263 = ((V)R.Arr());
#line 1068 "platform"
anon_2264 = V.Null;
#line 1068 "platform"
nodes_2265 = R.Get(e_2262, KG.k_childNodes);
#line 1069 "platform"
add_2266 = ((V)R.Fn("add", 1, (V _ath3998, V n_2267) => {
#line 1069 "platform"
if (!R.T(anon_2264))
{
#line 1069 "platform"
anon_2264 = ((V)JsObject.New().P(KG.k_anon, V.True).P(KG.k_nodes, ((V)R.Arr())));
#line 1069 "platform"
R.CallM(out_2263, KG.k_push, anon_2264);
}
#line 1069 "platform"
R.CallM(R.Get(anon_2264, KG.k_nodes), KG.k_push, n_2267);
return V.Undef;
}));
#line 1070 "platform"
if (((R.T(R.Get(e_2262, KG.k__pe)) && R.T(R.Get(R.Get(e_2262, KG.k__pe), KG.k_before))) && R.T(R.Get(R.Get(R.Get(e_2262, KG.k__pe), KG.k_before), KG.k_content))))
{
#line 1070 "platform"
R.CallM(out_2263, KG.k_push, ((V)JsObject.New().P(KG.k_anon, V.True).P(KG.k_nodes, ((V)R.Arr())).P(KG.k_pe, ((V)"before"))));
}
#line 1071 "platform"
{
foreach (V _it3999 in R.Iter(nodes_2265))
{
V n_2268 = default;
n_2268 = _it3999;
{
V c_2269 = default;
#line 1071 "platform"
if (R.SEq(R.Get(n_2268, KG.k_nodeType), ((V)3)))
{
#line 1071 "platform"
if (R.T(R.CallM(((V)R.Re("[^\\s]", "")), KG.k_test, R.Get(n_2268, KG.k__d))))
{
#line 1071 "platform"
R.Call(add_2266, V.Undef, n_2268);
}
else
{
#line 1071 "platform"
if (R.T(anon_2264))
{
#line 1071 "platform"
R.CallM(R.Get(anon_2264, KG.k_nodes), KG.k_push, n_2268);
}
}
#line 1071 "platform"
continue;
}
#line 1071 "platform"
if (R.SNe(R.Get(n_2268, KG.k_nodeType), ((V)1)))
{
#line 1071 "platform"
continue;
}
#line 1071 "platform"
c_2269 = R.Get(n_2268, KG.k__cs);
#line 1071 "platform"
if ((!R.T(c_2269) || R.SEq(R.Get(c_2269, KG.k_display), ((V)"none"))))
{
#line 1071 "platform"
R.Set(n_2268, KG.k__box, V.Null);
#line 1071 "platform"
continue;
}
#line 1071 "platform"
if (R.T(R.Call(__isAbs_203, V.Undef, c_2269)))
{
#line 1071 "platform"
R.CallM(out_2263, KG.k_push, ((V)JsObject.New().P(KG.k_abs, V.True).P(KG.k_el, n_2268)));
#line 1071 "platform"
continue;
}
#line 1071 "platform"
anon_2264 = V.Null;
#line 1071 "platform"
R.CallM(out_2263, KG.k_push, ((V)JsObject.New().P(KG.k_el, n_2268)));
}
}
}
#line 1072 "platform"
if (((R.T(R.Get(e_2262, KG.k__pe)) && R.T(R.Get(R.Get(e_2262, KG.k__pe), KG.k_after))) && R.T(R.Get(R.Get(R.Get(e_2262, KG.k__pe), KG.k_after), KG.k_content))))
{
#line 1072 "platform"
R.CallM(out_2263, KG.k_push, ((V)JsObject.New().P(KG.k_anon, V.True).P(KG.k_nodes, ((V)R.Arr())).P(KG.k_pe, ((V)"after"))));
}
#line 1073 "platform"
return out_2263;
return V.Undef;
}));
#line 1074 "platform"
__layoutFlex_241 = R.Ctor(R.Fn("__layoutFlex", 7, (V th4000, V[] args4000) => {
V _t4001 = default, _t4003 = default, _t4008 = default, _t4009 = default;
V e_2270 = default;
V cs_2271 = default;
V cx_2272 = default;
V cy_2273 = default;
V cw_2274 = default;
V chDef_2275 = default;
V box_2276 = default;
V dir_2277 = default;
V col_2278 = default;
V rev_2279 = default;
V wrap_2280 = default;
V rg_2281 = default;
V cg_2282 = default;
V mainGap_2283 = default;
V crossGap_2284 = default;
V raw_2285 = default;
V items_2286 = default;
V mainSize_2287 = default;
V crossSize_2288 = default;
V lines_2289 = default;
V avail_2290 = default;
V containerMain_2291 = default;
V containerCross_2292 = default;
V sumCross_2293 = default;
V cOff_2294 = default;
V cExtra_2295 = default;
V ac_2296 = default;
V freeC_2297 = default;
V cpos_2298 = default;
V maxMainEnd_2299 = default;
V maxCrossEnd_2300 = default;
e_2270 = R.Arg(args4000, 0);
cs_2271 = R.Arg(args4000, 1);
cx_2272 = R.Arg(args4000, 2);
cy_2273 = R.Arg(args4000, 3);
cw_2274 = R.Arg(args4000, 4);
chDef_2275 = R.Arg(args4000, 5);
box_2276 = R.Arg(args4000, 6);
#line 1075 "platform"
dir_2277 = (R.T(_t4001 = R.Get(cs_2271, KG.k243_flex_u2ddirecti)) ? _t4001 : ((V)"row"));
#line 1075 "platform"
col_2278 = R.CallM(dir_2277, KG.k_startsWith, ((V)"column"));
#line 1075 "platform"
rev_2279 = R.CallM(dir_2277, KG.k_endsWith, ((V)"reverse"));
#line 1075 "platform"
wrap_2280 = V.Bool(R.SNe(R.Get(cs_2271, KG.k244_flex_u2dwrap), ((V)"nowrap")));
#line 1076 "platform"
rg_2281 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2271, KG.k281_row_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2271, KG.k281_row_u2dgap)), ((V)JsObject.New().P(KG.k_pct, chDef_2275).P(KG.k_fs, R.Get(cs_2271, KG.k___fs))));
cg_2282 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2271, KG.k245_column_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2271, KG.k245_column_u2dgap)), ((V)JsObject.New().P(KG.k_pct, cw_2274).P(KG.k_fs, R.Get(cs_2271, KG.k___fs))));
#line 1077 "platform"
mainGap_2283 = (R.T(col_2278) ? rg_2281 : cg_2282);
crossGap_2284 = (R.T(col_2278) ? cg_2282 : rg_2281);
#line 1078 "platform"
raw_2285 = R.Call(__flexItems_240, V.Undef, e_2270);
#line 1078 "platform"
items_2286 = ((V)R.Arr());
#line 1079 "platform"
{
foreach (V _it4002 in R.Iter(raw_2285))
{
V it_2301 = default;
it_2301 = _it4002;
{
V c_2302 = default;
#line 1079 "platform"
if (R.T(R.Get(it_2301, KG.k_abs)))
{
#line 1079 "platform"
R.Call(__queueAbs_228, V.Undef, R.Get(it_2301, KG.k_el), cx_2272, cy_2273);
#line 1079 "platform"
continue;
}
#line 1079 "platform"
if (R.T(R.Get(it_2301, KG.k_anon)))
{
V fake_2303 = default;
#line 1079 "platform"
fake_2303 = R.Call(__anonItem_246, V.Undef, e_2270, cs_2271, it_2301);
#line 1079 "platform"
R.CallM(items_2286, KG.k_push, fake_2303);
#line 1079 "platform"
continue;
}
#line 1079 "platform"
c_2302 = R.Get(R.Get(it_2301, KG.k_el), KG.k__cs);
#line 1079 "platform"
R.CallM(items_2286, KG.k_push, ((V)JsObject.New().P(KG.k_el, R.Get(it_2301, KG.k_el)).P(KG.k_cs, c_2302).P(KG.k_order, (R.T(_t4003 = R.Pos(R.Get(c_2302, KG.k_order))) ? _t4003 : ((V)0)))));
}
}
}
#line 1080 "platform"
R.CallM(items_2286, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4004, V it_2304, V i_2305) => {
return R.Set(it_2304, KG.k_idx, i_2305);
})));
#line 1080 "platform"
R.CallM(items_2286, KG.k_sort, ((V)R.Fn("", 2, (V _ath4005, V a_2306, V b_2307) => {
V _t4006 = default;
return (R.T(_t4006 = R.Sub(R.Get(a_2306, KG.k_order), R.Get(b_2307, KG.k_order))) ? _t4006 : R.Sub(R.Get(a_2306, KG.k_idx), R.Get(b_2307, KG.k_idx)));
})));
#line 1081 "platform"
mainSize_2287 = (R.T(col_2278) ? chDef_2275 : cw_2274);
#line 1082 "platform"
crossSize_2288 = (R.T(col_2278) ? cw_2274 : chDef_2275);
#line 1083 "platform"
{
foreach (V _it4007 in R.Iter(items_2286))
{
V it_2308 = default;
it_2308 = _it4007;
{
V c_2309 = default;
V E_2310 = default;
V mm_2311 = default;
V cm_2312 = default;
V fb_2313 = default;
V base_2314 = default;
V pbm_2315 = default;
V minProp_2316 = default;
V mn_2317 = default;
V maxProp_2318 = default;
V mx_2319 = default;
#line 1083 "platform"
c_2309 = R.Get(it_2308, KG.k_cs);
#line 1083 "platform"
E_2310 = (R.T(R.Get(it_2308, KG.k_anon)) ? ((V)JsObject.New().P(KG.k_ml, ((V)0)).P(KG.k_mr, ((V)0)).P(KG.k_mt, ((V)0)).P(KG.k_mb, ((V)0)).P(KG.k_pl, ((V)0)).P(KG.k_pr, ((V)0)).P(KG.k_pt, ((V)0)).P(KG.k_pb, ((V)0)).P(KG.k_bl, ((V)0)).P(KG.k_br, ((V)0)).P(KG.k_bt, ((V)0)).P(KG.k_bb, ((V)0))) : R.Call(__edges_208, V.Undef, R.Get(it_2308, KG.k_el), c_2309, cw_2274));
#line 1083 "platform"
R.Set(it_2308, KG.k_E, E_2310);
#line 1084 "platform"
mm_2311 = (R.T(col_2278) ? ((V)R.Arr(R.Get(E_2310, KG.k_mt), R.Get(E_2310, KG.k_mb))) : ((V)R.Arr(R.Get(E_2310, KG.k_ml), R.Get(E_2310, KG.k_mr))));
#line 1084 "platform"
R.Set(it_2308, KG.k_mStart, R.GetI(mm_2311, ((V)0)));
#line 1084 "platform"
R.Set(it_2308, KG.k_mEnd, R.GetI(mm_2311, ((V)1)));
#line 1084 "platform"
cm_2312 = (R.T(col_2278) ? ((V)R.Arr(R.Get(E_2310, KG.k_ml), R.Get(E_2310, KG.k_mr))) : ((V)R.Arr(R.Get(E_2310, KG.k_mt), R.Get(E_2310, KG.k_mb))));
#line 1084 "platform"
R.Set(it_2308, KG.k_cStart, R.GetI(cm_2312, ((V)0)));
#line 1084 "platform"
R.Set(it_2308, KG.k_cEnd, R.GetI(cm_2312, ((V)1)));
#line 1085 "platform"
R.Set(it_2308, KG.k_grow, (R.T(_t4008 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(c_2309, KG.k288_flex_u2dgrow))) ? _t4008 : ((V)0)));
#line 1085 "platform"
R.Set(it_2308, KG.k_shrink, ((R.Get(c_2309, KG.k289_flex_u2dshrink)).IsUndef ? ((V)1) : R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(c_2309, KG.k289_flex_u2dshrink))));
#line 1085 "platform"
if (R.T(R.Call(GL.c_isNaN.Get(), V.Undef, R.Get(it_2308, KG.k_shrink))))
{
#line 1085 "platform"
R.Set(it_2308, KG.k_shrink, ((V)1));
}
#line 1086 "platform"
fb_2313 = R.Get(c_2309, KG.k290_flex_u2dbasis);
#line 1086 "platform"
base_2314 = V.Null;
#line 1087 "platform"
if (((R.T(fb_2313) && R.SNe(fb_2313, ((V)"auto"))) && R.SNe(fb_2313, ((V)"content"))))
{
#line 1087 "platform"
if (R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, fb_2313)))
{
#line 1087 "platform"
if (!(mainSize_2287).IsNullish)
{
#line 1087 "platform"
base_2314 = R.Call(__px_195, V.Undef, fb_2313, ((V)JsObject.New().P(KG.k_pct, mainSize_2287).P(KG.k_fs, R.Get(c_2309, KG.k___fs))));
}
}
else
{
#line 1087 "platform"
base_2314 = R.Call(__lenEval_182, V.Undef, fb_2313, ((V)JsObject.New().P(KG.k_pct, mainSize_2287).P(KG.k_fs, R.Get(c_2309, KG.k___fs))));
}
#line 1087 "platform"
if ((!(base_2314).IsNullish && R.SNe(R.Get(c_2309, KG.k192_box_u2dsizing), ((V)"border-box"))))
{
#line 1087 "platform"
base_2314 = R.Add(base_2314, (R.T(col_2278) ? R.Add(R.Add(R.Add(R.Get(E_2310, KG.k_pt), R.Get(E_2310, KG.k_pb)), R.Get(E_2310, KG.k_bt)), R.Get(E_2310, KG.k_bb)) : R.Add(R.Add(R.Add(R.Get(E_2310, KG.k_pl), R.Get(E_2310, KG.k_pr)), R.Get(E_2310, KG.k_bl)), R.Get(E_2310, KG.k_br))));
}
}
#line 1088 "platform"
if (((base_2314).IsNullish && !R.T(R.Get(it_2308, KG.k_anon))))
{
#line 1088 "platform"
base_2314 = (R.T(col_2278) ? R.Call(__specH_211, V.Undef, R.Get(it_2308, KG.k_el), c_2309, chDef_2275, E_2310) : R.Call(__specW_210, V.Undef, R.Get(it_2308, KG.k_el), c_2309, cw_2274, E_2310));
#line 1088 "platform"
if ((((base_2314).IsNullish && !R.T(col_2278)) && R.T(R.Call(__isReplaced_205, V.Undef, R.Get(it_2308, KG.k_el)))))
{
#line 1088 "platform"
base_2314 = R.Get(R.Call(__replacedSize_221, V.Undef, R.Get(it_2308, KG.k_el), c_2309, E_2310, cw_2274, chDef_2275), KG.k_w);
}
}
#line 1089 "platform"
if ((base_2314).IsNullish)
{
#line 1089 "platform"
if (R.T(col_2278))
{
V w_2320 = default;
#line 1089 "platform"
w_2320 = R.Call(__flexCrossSizeGuess_243, V.Undef, it_2308, crossSize_2288, cs_2271);
#line 1089 "platform"
R.Set(it_2308, KG.k_measW, w_2320);
#line 1089 "platform"
base_2314 = R.Call(__measureHeight_244, V.Undef, it_2308, w_2320, chDef_2275);
}
else
{
V ii_2321 = default;
#line 1089 "platform"
ii_2321 = (R.T(R.Get(it_2308, KG.k_anon)) ? R.Get(it_2308, KG.k_ii) : R.Call(__intrinsic_223, V.Undef, R.Get(it_2308, KG.k_el)));
#line 1089 "platform"
base_2314 = R.Get(ii_2321, KG.k_max);
}
}
#line 1090 "platform"
pbm_2315 = (R.T(R.Get(it_2308, KG.k_anon)) ? ((V)0) : (R.T(col_2278) ? R.Add(R.Add(R.Add(R.Get(E_2310, KG.k_pt), R.Get(E_2310, KG.k_pb)), R.Get(E_2310, KG.k_bt)), R.Get(E_2310, KG.k_bb)) : R.Add(R.Add(R.Add(R.Get(E_2310, KG.k_pl), R.Get(E_2310, KG.k_pr)), R.Get(E_2310, KG.k_bl)), R.Get(E_2310, KG.k_br))));
#line 1090 "platform"
base_2314 = R.CallM(GL.c_Math.Get(), KG.k_max, base_2314, pbm_2315);
#line 1091 "platform"
R.Set(it_2308, KG.k_base, base_2314);
#line 1093 "platform"
minProp_2316 = (R.T(col_2278) ? R.Get(c_2309, KG.k197_min_u2dheight) : R.Get(c_2309, KG.k195_min_u2dwidth));
#line 1093 "platform"
mn_2317 = V.Undef;
#line 1094 "platform"
if (R.T(R.Get(it_2308, KG.k_anon)))
{
#line 1094 "platform"
mn_2317 = (R.T(col_2278) ? ((V)0) : R.Get(R.Get(it_2308, KG.k_ii), KG.k_min));
}
else
{
#line 1095 "platform"
if ((R.SEq(minProp_2316, ((V)"auto")) || (minProp_2316).IsUndef))
{
#line 1095 "platform"
if ((R.SNe((R.T(col_2278) ? R.Get(c_2309, KG.k_overflowY) : R.Get(c_2309, KG.k_overflowX)), ((V)"visible")) && !((R.T(col_2278) ? R.Get(c_2309, KG.k_overflowY) : R.Get(c_2309, KG.k_overflowX))).IsUndef))
{
#line 1095 "platform"
mn_2317 = ((V)0);
}
else
{
#line 1095 "platform"
if (R.T(col_2278))
{
V sh_2322 = default;
#line 1095 "platform"
sh_2322 = R.Call(__specH_211, V.Undef, R.Get(it_2308, KG.k_el), c_2309, chDef_2275, E_2310);
#line 1095 "platform"
mn_2317 = (!(sh_2322).IsNullish ? R.CallM(GL.c_Math.Get(), KG.k_min, sh_2322, base_2314) : R.CallM(GL.c_Math.Get(), KG.k_min, base_2314, R.Call(__measureHeight_244, V.Undef, it_2308, R.Call(__flexCrossSizeGuess_243, V.Undef, it_2308, crossSize_2288, cs_2271), chDef_2275)));
}
else
{
V ii_2323 = default;
V sw_2324 = default;
#line 1095 "platform"
ii_2323 = R.Call(__intrinsic_223, V.Undef, R.Get(it_2308, KG.k_el));
#line 1095 "platform"
sw_2324 = R.Call(__specW_210, V.Undef, R.Get(it_2308, KG.k_el), c_2309, cw_2274, E_2310);
#line 1095 "platform"
mn_2317 = (!(sw_2324).IsNullish ? R.CallM(GL.c_Math.Get(), KG.k_min, sw_2324, R.Get(ii_2323, KG.k_min)) : R.Get(ii_2323, KG.k_min));
#line 1095 "platform"
if (R.T(R.Call(__isReplaced_205, V.Undef, R.Get(it_2308, KG.k_el))))
{
#line 1095 "platform"
mn_2317 = R.CallM(GL.c_Math.Get(), KG.k_min, mn_2317, base_2314);
}
}
}
}
else
{
#line 1096 "platform"
mn_2317 = (R.T(_t4009 = R.Call(__lenEval_182, V.Undef, minProp_2316, ((V)JsObject.New().P(KG.k_pct, (R.T(col_2278) ? chDef_2275 : cw_2274)).P(KG.k_fs, R.Get(c_2309, KG.k___fs))))) ? _t4009 : ((V)0));
#line 1096 "platform"
if (R.SNe(R.Get(c_2309, KG.k192_box_u2dsizing), ((V)"border-box")))
{
#line 1096 "platform"
mn_2317 = R.Add(mn_2317, (R.T(col_2278) ? R.Add(R.Add(R.Add(R.Get(E_2310, KG.k_pt), R.Get(E_2310, KG.k_pb)), R.Get(E_2310, KG.k_bt)), R.Get(E_2310, KG.k_bb)) : R.Add(R.Add(R.Add(R.Get(E_2310, KG.k_pl), R.Get(E_2310, KG.k_pr)), R.Get(E_2310, KG.k_bl)), R.Get(E_2310, KG.k_br))));
}
}
}
#line 1097 "platform"
maxProp_2318 = (R.T(col_2278) ? R.Get(c_2309, KG.k196_max_u2dheight) : R.Get(c_2309, KG.k194_max_u2dwidth));
#line 1097 "platform"
mx_2319 = ((V)double.PositiveInfinity);
#line 1097 "platform"
if ((((!R.T(R.Get(it_2308, KG.k_anon)) && R.T(maxProp_2318)) && R.SNe(maxProp_2318, ((V)"none"))) && !(R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, maxProp_2318)) && ((R.T(col_2278) ? chDef_2275 : cw_2274)).IsNullish)))
{
V v_2325 = default;
#line 1097 "platform"
v_2325 = R.Call(__lenEval_182, V.Undef, maxProp_2318, ((V)JsObject.New().P(KG.k_pct, (R.T(col_2278) ? chDef_2275 : cw_2274)).P(KG.k_fs, R.Get(c_2309, KG.k___fs))));
#line 1097 "platform"
if (!(v_2325).IsNullish)
{
#line 1097 "platform"
mx_2319 = R.Add(v_2325, (R.SNe(R.Get(c_2309, KG.k192_box_u2dsizing), ((V)"border-box")) ? (R.T(col_2278) ? R.Add(R.Add(R.Add(R.Get(E_2310, KG.k_pt), R.Get(E_2310, KG.k_pb)), R.Get(E_2310, KG.k_bt)), R.Get(E_2310, KG.k_bb)) : R.Add(R.Add(R.Add(R.Get(E_2310, KG.k_pl), R.Get(E_2310, KG.k_pr)), R.Get(E_2310, KG.k_bl)), R.Get(E_2310, KG.k_br))) : ((V)0)));
}
}
#line 1098 "platform"
mn_2317 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2317, pbm_2315);
#line 1098 "platform"
R.Set(it_2308, KG.k_min, mn_2317);
#line 1098 "platform"
R.Set(it_2308, KG.k_max, R.CallM(GL.c_Math.Get(), KG.k_max, mn_2317, mx_2319));
#line 1098 "platform"
R.Set(it_2308, KG.k_hyp, R.CallM(GL.c_Math.Get(), KG.k_max, mn_2317, R.CallM(GL.c_Math.Get(), KG.k_min, mx_2319, base_2314)));
}
}
}
#line 1100 "platform"
lines_2289 = ((V)R.Arr());
#line 1100 "platform"
avail_2290 = (!(mainSize_2287).IsNullish ? mainSize_2287 : ((V)double.PositiveInfinity));
#line 1101 "platform"
if ((!R.T(wrap_2280) || !R.T(R.Call(GL.c_isFinite.Get(), V.Undef, avail_2290))))
{
#line 1101 "platform"
R.CallM(lines_2289, KG.k_push, R.CallM(items_2286, KG.k_slice));
}
else
{
V cur_2326 = default;
V used_2327 = default;
#line 1101 "platform"
cur_2326 = ((V)R.Arr());
used_2327 = ((V)0);
#line 1101 "platform"
{
foreach (V _it4010 in R.Iter(items_2286))
{
V it_2328 = default;
it_2328 = _it4010;
{
V ow_2329 = default;
#line 1101 "platform"
ow_2329 = R.Add(R.Add(R.Get(it_2328, KG.k_hyp), R.Call(__mnum_209, V.Undef, R.Get(it_2328, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2328, KG.k_mEnd)));
#line 1101 "platform"
if ((R.T(R.Get(cur_2326, KG.k_length)) && R.Gt(R.Add(R.Add(used_2327, mainGap_2283), ow_2329), R.Add(avail_2290, ((V)(0.01D))))))
{
#line 1101 "platform"
R.CallM(lines_2289, KG.k_push, cur_2326);
#line 1101 "platform"
cur_2326 = ((V)R.Arr());
#line 1101 "platform"
used_2327 = ((V)0);
}
#line 1101 "platform"
used_2327 = R.Add(used_2327, R.Add((R.T(R.Get(cur_2326, KG.k_length)) ? mainGap_2283 : ((V)0)), ow_2329));
#line 1101 "platform"
R.CallM(cur_2326, KG.k_push, it_2328);
}
}
}
#line 1101 "platform"
if (R.T(R.Get(cur_2326, KG.k_length)))
{
#line 1101 "platform"
R.CallM(lines_2289, KG.k_push, cur_2326);
}
}
#line 1103 "platform"
containerMain_2291 = mainSize_2287;
#line 1104 "platform"
if ((containerMain_2291).IsNullish)
{
V mx_2330 = default;
#line 1104 "platform"
mx_2330 = ((V)0);
#line 1104 "platform"
{
foreach (V _it4011 in R.Iter(lines_2289))
{
V L_2331 = default;
L_2331 = _it4011;
{
V s_2332 = default;
#line 1104 "platform"
s_2332 = ((V)0);
#line 1104 "platform"
R.CallM(L_2331, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4012, V it_2333, V i_2334) => {
#line 1104 "platform"
s_2332 = R.Add(s_2332, R.Add(R.Add(R.Add(R.Get(it_2333, KG.k_hyp), R.Call(__mnum_209, V.Undef, R.Get(it_2333, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2333, KG.k_mEnd))), (R.T(i_2334) ? mainGap_2283 : ((V)0))));
return V.Undef;
})));
#line 1104 "platform"
mx_2330 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2330, s_2332);
}
}
}
#line 1104 "platform"
containerMain_2291 = mx_2330;
}
#line 1105 "platform"
{
foreach (V _it4013 in R.Iter(lines_2289))
{
V L_2335 = default;
L_2335 = _it4013;
{
#line 1105 "platform"
R.Call(__resolveFlex_245, V.Undef, L_2335, containerMain_2291, mainGap_2283);
}
}
}
#line 1107 "platform"
{
foreach (V _it4014 in R.Iter(lines_2289))
{
V L_2336 = default;
L_2336 = _it4014;
{
V lc_2337 = default;
#line 1107 "platform"
lc_2337 = ((V)0);
#line 1107 "platform"
{
foreach (V _it4015 in R.Iter(L_2336))
{
V it_2338 = default;
it_2338 = _it4015;
{
V mainB_2339 = default;
V cross_2340 = default;
#line 1107 "platform"
mainB_2339 = R.Get(it_2338, KG.k_size);
#line 1107 "platform"
cross_2340 = V.Undef;
#line 1108 "platform"
if (R.T(col_2278))
{
V sw_2341 = default;
#line 1108 "platform"
sw_2341 = (R.T(R.Get(it_2338, KG.k_anon)) ? V.Null : R.Call(__specW_210, V.Undef, R.Get(it_2338, KG.k_el), R.Get(it_2338, KG.k_cs), cw_2274, R.Get(it_2338, KG.k_E)));
#line 1108 "platform"
if (!(sw_2341).IsNullish)
{
#line 1108 "platform"
cross_2340 = sw_2341;
}
else
{
#line 1108 "platform"
if ((((R.SEq(R.Call(__alignSelf_242, V.Undef, it_2338, cs_2271), ((V)"stretch")) && R.SNe(R.Get(it_2338, KG.k_cStart), ((V)"auto"))) && R.SNe(R.Get(it_2338, KG.k_cEnd), ((V)"auto"))) && !(crossSize_2288).IsNullish))
{
#line 1108 "platform"
cross_2340 = R.Sub(R.Sub(crossSize_2288, R.Call(__mnum_209, V.Undef, R.Get(it_2338, KG.k_cStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2338, KG.k_cEnd)));
}
else
{
V ii_2342 = default;
V av_2343 = default;
#line 1108 "platform"
ii_2342 = (R.T(R.Get(it_2338, KG.k_anon)) ? R.Get(it_2338, KG.k_ii) : R.Call(__intrinsic_223, V.Undef, R.Get(it_2338, KG.k_el)));
#line 1108 "platform"
av_2343 = R.Sub(R.Sub((!(crossSize_2288).IsNullish ? crossSize_2288 : cw_2274), R.Call(__mnum_209, V.Undef, R.Get(it_2338, KG.k_cStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2338, KG.k_cEnd)));
#line 1108 "platform"
cross_2340 = R.CallM(GL.c_Math.Get(), KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(ii_2342, KG.k_min), av_2343), R.Get(ii_2342, KG.k_max));
}
}
#line 1108 "platform"
if (!R.T(R.Get(it_2338, KG.k_anon)))
{
#line 1108 "platform"
cross_2340 = R.Call(__clampW_212, V.Undef, cross_2340, R.Get(it_2338, KG.k_cs), cw_2274, R.Get(it_2338, KG.k_E));
}
#line 1108 "platform"
R.Set(it_2338, KG.k_cross, cross_2340);
#line 1108 "platform"
R.Set(it_2338, KG.k_lay, R.CallN(__layoutItem_247, V.Undef, it_2338, cx_2272, cy_2273, cross_2340, mainB_2339, cw_2274, chDef_2275, V.True));
}
else
{
V sh_2344 = default;
V lay_2345 = default;
#line 1109 "platform"
sh_2344 = (R.T(R.Get(it_2338, KG.k_anon)) ? V.Null : R.Call(__specH_211, V.Undef, R.Get(it_2338, KG.k_el), R.Get(it_2338, KG.k_cs), chDef_2275, R.Get(it_2338, KG.k_E)));
#line 1109 "platform"
lay_2345 = R.CallN(__layoutItem_247, V.Undef, it_2338, cx_2272, cy_2273, mainB_2339, sh_2344, cw_2274, chDef_2275, V.False);
#line 1109 "platform"
R.Set(it_2338, KG.k_lay, lay_2345);
#line 1109 "platform"
R.Set(it_2338, KG.k_cross, R.Get(lay_2345, KG.k_bh));
}
#line 1110 "platform"
lc_2337 = R.CallM(GL.c_Math.Get(), KG.k_max, lc_2337, R.Add(R.Add(R.Get(it_2338, KG.k_cross), R.Call(__mnum_209, V.Undef, R.Get(it_2338, KG.k_cStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2338, KG.k_cEnd))));
}
}
}
#line 1111 "platform"
R.Set(L_2336, KG.k_cross, lc_2337);
}
}
}
#line 1112 "platform"
containerCross_2292 = crossSize_2288;
#line 1113 "platform"
if (((!R.T(wrap_2280) && R.SEq(R.Get(lines_2289, KG.k_length), ((V)1))) && !(containerCross_2292).IsNullish))
{
#line 1113 "platform"
R.Set(R.GetI(lines_2289, ((V)0)), KG.k_cross, containerCross_2292);
}
#line 1114 "platform"
sumCross_2293 = ((V)0);
#line 1114 "platform"
R.CallM(lines_2289, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4016, V L_2346, V i_2347) => {
#line 1114 "platform"
sumCross_2293 = R.Add(sumCross_2293, R.Add(R.Get(L_2346, KG.k_cross), (R.T(i_2347) ? crossGap_2284 : ((V)0))));
return V.Undef;
})));
#line 1115 "platform"
if ((containerCross_2292).IsNullish)
{
#line 1115 "platform"
containerCross_2292 = sumCross_2293;
}
#line 1117 "platform"
cOff_2294 = ((V)0);
cExtra_2295 = ((V)0);
#line 1117 "platform"
ac_2296 = R.Get(cs_2271, KG.k296_align_u2dconten);
#line 1117 "platform"
freeC_2297 = R.Sub(containerCross_2292, sumCross_2293);
#line 1118 "platform"
if ((R.T(wrap_2280) && R.T(R.Get(lines_2289, KG.k_length))))
{
#line 1118 "platform"
if (R.SEq(ac_2296, ((V)"center")))
{
#line 1118 "platform"
cOff_2294 = R.Div(freeC_2297, ((V)2));
}
else
{
#line 1118 "platform"
if ((R.SEq(ac_2296, ((V)"flex-end")) || R.SEq(ac_2296, ((V)"end"))))
{
#line 1118 "platform"
cOff_2294 = freeC_2297;
}
else
{
#line 1118 "platform"
if ((R.SEq(ac_2296, ((V)"space-between")) && R.Gt(R.Get(lines_2289, KG.k_length), ((V)1))))
{
#line 1118 "platform"
cExtra_2295 = R.Div(freeC_2297, R.Sub(R.Get(lines_2289, KG.k_length), ((V)1)));
}
else
{
#line 1118 "platform"
if (R.SEq(ac_2296, ((V)"space-around")))
{
#line 1118 "platform"
cExtra_2295 = R.Div(freeC_2297, R.Get(lines_2289, KG.k_length));
#line 1118 "platform"
cOff_2294 = R.Div(cExtra_2295, ((V)2));
}
else
{
#line 1118 "platform"
if (((R.SEq(ac_2296, ((V)"normal")) || R.SEq(ac_2296, ((V)"stretch"))) && R.Gt(freeC_2297, ((V)0))))
{
V add_2348 = default;
#line 1118 "platform"
add_2348 = R.Div(freeC_2297, R.Get(lines_2289, KG.k_length));
#line 1118 "platform"
{
foreach (V _it4017 in R.Iter(lines_2289))
{
V L_2349 = default;
L_2349 = _it4017;
{
#line 1118 "platform"
R.Set(L_2349, KG.k_cross, R.Add(R.Get(L_2349, KG.k_cross), add_2348));
}
}
}
}
}
}
}
}
}
else
{
#line 1119 "platform"
if ((!R.T(wrap_2280) && R.SEq(R.Get(lines_2289, KG.k_length), ((V)1))))
{
#line 1119 "platform"
R.Set(R.GetI(lines_2289, ((V)0)), KG.k_cross, containerCross_2292);
}
}
#line 1121 "platform"
cpos_2298 = cOff_2294;
#line 1121 "platform"
maxMainEnd_2299 = ((V)0);
maxCrossEnd_2300 = ((V)0);
#line 1122 "platform"
{
foreach (V _it4018 in R.Iter(lines_2289))
{
V L_2350 = default;
L_2350 = _it4018;
{
V used_2351 = default;
V free_2352 = default;
V autoM_2353 = default;
V pos_2354 = default;
V between_2355 = default;
V jc_2356 = default;
V am_2357 = default;
V seq_2358 = default;
#line 1122 "platform"
used_2351 = ((V)0);
#line 1122 "platform"
R.CallM(L_2350, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4019, V it_2359, V i_2360) => {
#line 1122 "platform"
used_2351 = R.Add(used_2351, R.Add(R.Add(R.Add(R.Get(it_2359, KG.k_size), R.Call(__mnum_209, V.Undef, R.Get(it_2359, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2359, KG.k_mEnd))), (R.T(i_2360) ? mainGap_2283 : ((V)0))));
return V.Undef;
})));
#line 1122 "platform"
free_2352 = R.Sub(containerMain_2291, used_2351);
#line 1123 "platform"
autoM_2353 = ((V)0);
#line 1123 "platform"
{
foreach (V _it4020 in R.Iter(L_2350))
{
V it_2361 = default;
it_2361 = _it4020;
{
#line 1123 "platform"
if (R.SEq(R.Get(it_2361, KG.k_mStart), ((V)"auto")))
{
#line 1123 "platform"
R.PostInc(ref autoM_2353, 1);
}
#line 1123 "platform"
if (R.SEq(R.Get(it_2361, KG.k_mEnd), ((V)"auto")))
{
#line 1123 "platform"
R.PostInc(ref autoM_2353, 1);
}
}
}
}
#line 1124 "platform"
pos_2354 = ((V)0);
between_2355 = ((V)0);
#line 1124 "platform"
jc_2356 = R.Get(cs_2271, KG.k297_justify_u2dcont);
#line 1125 "platform"
if ((R.T(autoM_2353) && R.Gt(free_2352, ((V)0))))
{
}
else
{
#line 1125 "platform"
if (R.SEq(jc_2356, ((V)"center")))
{
#line 1125 "platform"
pos_2354 = R.Div(free_2352, ((V)2));
}
else
{
#line 1125 "platform"
if (((R.SEq(jc_2356, ((V)"flex-end")) || R.SEq(jc_2356, ((V)"end"))) || (R.SEq(jc_2356, ((V)"right")) && !R.T(col_2278))))
{
#line 1125 "platform"
pos_2354 = free_2352;
}
else
{
#line 1125 "platform"
if ((R.SEq(jc_2356, ((V)"space-between")) && R.Gt(R.Get(L_2350, KG.k_length), ((V)1))))
{
#line 1125 "platform"
between_2355 = R.Div(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), free_2352), R.Sub(R.Get(L_2350, KG.k_length), ((V)1)));
}
else
{
#line 1125 "platform"
if ((R.SEq(jc_2356, ((V)"space-between")) && R.Lt(free_2352, ((V)0))))
{
}
else
{
#line 1125 "platform"
if (R.SEq(jc_2356, ((V)"space-around")))
{
#line 1125 "platform"
between_2355 = R.Div(free_2352, R.Get(L_2350, KG.k_length));
#line 1125 "platform"
pos_2354 = R.Div(between_2355, ((V)2));
}
else
{
#line 1125 "platform"
if (R.SEq(jc_2356, ((V)"space-evenly")))
{
#line 1125 "platform"
between_2355 = R.Div(free_2352, R.Add(R.Get(L_2350, KG.k_length), ((V)1)));
#line 1125 "platform"
pos_2354 = between_2355;
}
}
}
}
}
}
}
#line 1126 "platform"
if ((R.Lt(free_2352, ((V)0)) && ((R.SEq(jc_2356, ((V)"space-between")) || R.SEq(jc_2356, ((V)"space-around"))) || R.SEq(jc_2356, ((V)"space-evenly")))))
{
#line 1126 "platform"
between_2355 = ((V)0);
pos_2354 = (R.SEq(jc_2356, ((V)"space-between")) ? ((V)0) : ((R.Lt(pos_2354, ((V)0)) && R.SNe(jc_2356, ((V)"center"))) ? ((V)0) : pos_2354));
}
#line 1127 "platform"
am_2357 = ((R.T(autoM_2353) && R.Gt(free_2352, ((V)0))) ? R.Div(free_2352, autoM_2353) : ((V)0));
#line 1128 "platform"
seq_2358 = (R.T(rev_2279) ? R.CallM(R.CallM(L_2350, KG.k_slice), KG.k_reverse) : L_2350);
#line 1129 "platform"
{
foreach (V _it4021 in R.Iter(seq_2358))
{
V it_2362 = default;
it_2362 = _it4021;
{
V ms_2363 = default;
V me_2364 = default;
V mainStart_2365 = default;
V as_2366 = default;
V cs0_2367 = default;
V ce0_2368 = default;
V cross_2369 = default;
V lineCross_2370 = default;
V cpos2_2371 = default;
V freeI_2372 = default;
V ix_2373 = default;
V iy_2374 = default;
#line 1129 "platform"
ms_2363 = (R.SEq(R.Get(it_2362, KG.k_mStart), ((V)"auto")) ? am_2357 : R.Call(__mnum_209, V.Undef, R.Get(it_2362, KG.k_mStart)));
me_2364 = (R.SEq(R.Get(it_2362, KG.k_mEnd), ((V)"auto")) ? am_2357 : R.Call(__mnum_209, V.Undef, R.Get(it_2362, KG.k_mEnd)));
#line 1130 "platform"
mainStart_2365 = R.Add(pos_2354, ms_2363);
#line 1130 "platform"
pos_2354 = R.Add(pos_2354, R.Add(R.Add(R.Add(R.Add(ms_2363, R.Get(it_2362, KG.k_size)), me_2364), mainGap_2283), between_2355));
#line 1131 "platform"
as_2366 = R.Call(__alignSelf_242, V.Undef, it_2362, cs_2271);
#line 1131 "platform"
cs0_2367 = (R.SEq(R.Get(it_2362, KG.k_cStart), ((V)"auto")) ? ((V)0) : R.Call(__mnum_209, V.Undef, R.Get(it_2362, KG.k_cStart)));
ce0_2368 = (R.SEq(R.Get(it_2362, KG.k_cEnd), ((V)"auto")) ? ((V)0) : R.Call(__mnum_209, V.Undef, R.Get(it_2362, KG.k_cEnd)));
#line 1132 "platform"
cross_2369 = R.Get(it_2362, KG.k_cross);
#line 1132 "platform"
lineCross_2370 = R.Get(L_2350, KG.k_cross);
#line 1133 "platform"
if (((R.SEq(as_2366, ((V)"stretch")) && R.SNe(R.Get(it_2362, KG.k_cStart), ((V)"auto"))) && R.SNe(R.Get(it_2362, KG.k_cEnd), ((V)"auto"))))
{
V hasSpec_2375 = default;
#line 1133 "platform"
hasSpec_2375 = (R.T(R.Get(it_2362, KG.k_anon)) ? V.False : V.Bool(!((R.T(col_2278) ? R.Call(__specW_210, V.Undef, R.Get(it_2362, KG.k_el), R.Get(it_2362, KG.k_cs), cw_2274, R.Get(it_2362, KG.k_E)) : R.Call(__specH_211, V.Undef, R.Get(it_2362, KG.k_el), R.Get(it_2362, KG.k_cs), chDef_2275, R.Get(it_2362, KG.k_E)))).IsNullish));
#line 1133 "platform"
if (!R.T(hasSpec_2375))
{
V nc_2376 = default;
#line 1133 "platform"
nc_2376 = R.Sub(R.Sub(lineCross_2370, cs0_2367), ce0_2368);
#line 1133 "platform"
if (!R.T(R.Get(it_2362, KG.k_anon)))
{
#line 1133 "platform"
nc_2376 = (R.T(col_2278) ? R.Call(__clampW_212, V.Undef, nc_2376, R.Get(it_2362, KG.k_cs), cw_2274, R.Get(it_2362, KG.k_E)) : R.Call(__clampH_213, V.Undef, nc_2376, R.Get(it_2362, KG.k_cs), chDef_2275, R.Get(it_2362, KG.k_E)));
}
#line 1133 "platform"
if ((R.Gt(R.CallM(GL.c_Math.Get(), KG.k_abs, R.Sub(nc_2376, cross_2369)), ((V)(0.01D))) || !R.T(col_2278)))
{
#line 1133 "platform"
cross_2369 = nc_2376;
#line 1133 "platform"
R.Set(it_2362, KG.k_lay, R.CallN(__layoutItem_247, V.Undef, it_2362, cx_2272, cy_2273, (R.T(col_2278) ? cross_2369 : R.Get(it_2362, KG.k_size)), (R.T(col_2278) ? R.Get(it_2362, KG.k_size) : cross_2369), cw_2274, chDef_2275, col_2278, V.True));
}
}
}
#line 1134 "platform"
cpos2_2371 = V.Undef;
#line 1134 "platform"
freeI_2372 = R.Sub(R.Sub(R.Sub(lineCross_2370, cross_2369), cs0_2367), ce0_2368);
#line 1135 "platform"
if ((R.SEq(R.Get(it_2362, KG.k_cStart), ((V)"auto")) && R.SEq(R.Get(it_2362, KG.k_cEnd), ((V)"auto"))))
{
#line 1135 "platform"
cpos2_2371 = R.Add(cs0_2367, R.Div(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), freeI_2372), ((V)2)));
}
else
{
#line 1135 "platform"
if (R.SEq(R.Get(it_2362, KG.k_cStart), ((V)"auto")))
{
#line 1135 "platform"
cpos2_2371 = R.Add(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), freeI_2372), cs0_2367);
}
else
{
#line 1135 "platform"
if (R.SEq(R.Get(it_2362, KG.k_cEnd), ((V)"auto")))
{
#line 1135 "platform"
cpos2_2371 = cs0_2367;
}
else
{
#line 1136 "platform"
if (R.SEq(as_2366, ((V)"center")))
{
#line 1136 "platform"
cpos2_2371 = R.Add(cs0_2367, R.Div(freeI_2372, ((V)2)));
}
else
{
#line 1136 "platform"
if (((R.SEq(as_2366, ((V)"flex-end")) || R.SEq(as_2366, ((V)"end"))) || R.SEq(as_2366, ((V)"self-end"))))
{
#line 1136 "platform"
cpos2_2371 = R.Add(cs0_2367, freeI_2372);
}
else
{
#line 1136 "platform"
cpos2_2371 = cs0_2367;
}
}
}
}
}
#line 1137 "platform"
ix_2373 = (R.T(col_2278) ? R.Add(R.Add(cx_2272, cpos_2298), cpos2_2371) : R.Add(cx_2272, mainStart_2365));
iy_2374 = (R.T(col_2278) ? R.Add(cy_2273, mainStart_2365) : R.Add(R.Add(cy_2273, cpos_2298), cpos2_2371));
#line 1138 "platform"
R.Call(__placeItem_248, V.Undef, it_2362, ix_2373, iy_2374);
#line 1139 "platform"
maxMainEnd_2299 = R.CallM(GL.c_Math.Get(), KG.k_max, maxMainEnd_2299, R.Add(R.Add(mainStart_2365, R.Get(it_2362, KG.k_size)), me_2364));
#line 1139 "platform"
maxCrossEnd_2300 = R.CallM(GL.c_Math.Get(), KG.k_max, maxCrossEnd_2300, R.Add(R.Add(R.Add(cpos_2298, cpos2_2371), cross_2369), ce0_2368));
}
}
}
#line 1140 "platform"
if (R.T(rev_2279))
{
#line 1140 "platform"
{
foreach (V _it4022 in R.Iter(L_2350))
{
V it_2377 = default;
it_2377 = _it4022;
{
V b_2378 = default;
#line 1140 "platform"
b_2378 = R.Get(it_2377, KG.k_lay);
#line 1140 "platform"
if (!R.T(b_2378))
{
#line 1140 "platform"
continue;
}
#line 1140 "platform"
if (R.T(col_2278))
{
V ny_2379 = default;
#line 1140 "platform"
ny_2379 = R.Sub(R.Sub(R.Add(cy_2273, containerMain_2291), R.Sub(R.Get(b_2378, KG.k_by), cy_2273)), R.Get(b_2378, KG.k_bh));
#line 1140 "platform"
R.Call(__placeItemAbs_249, V.Undef, it_2377, R.Get(b_2378, KG.k_bx), ny_2379);
}
else
{
V nx_2380 = default;
#line 1140 "platform"
nx_2380 = R.Sub(R.Sub(R.Add(cx_2272, containerMain_2291), R.Sub(R.Get(b_2378, KG.k_bx), cx_2272)), R.Get(b_2378, KG.k_bw));
#line 1140 "platform"
R.Call(__placeItemAbs_249, V.Undef, it_2377, nx_2380, R.Get(b_2378, KG.k_by));
}
}
}
}
}
#line 1141 "platform"
cpos_2298 = R.Add(cpos_2298, R.Add(R.Add(R.Get(L_2350, KG.k_cross), crossGap_2284), cExtra_2295));
}
}
}
#line 1142 "platform"
R.Set(box_2276, KG.k_contentRight, (R.T(col_2278) ? R.Add(cx_2272, R.CallM(GL.c_Math.Get(), KG.k_max, cw_2274, maxCrossEnd_2300)) : R.Add(cx_2272, R.CallM(GL.c_Math.Get(), KG.k_max, cw_2274, maxMainEnd_2299))));
#line 1142 "platform"
R.Set(box_2276, KG.k_contentBottom, (R.T(col_2278) ? R.Add(cy_2273, R.CallM(GL.c_Math.Get(), KG.k_max, maxMainEnd_2299, ((V)0))) : R.Add(cy_2273, R.CallM(GL.c_Math.Get(), KG.k_max, maxCrossEnd_2300, ((V)0)))));
#line 1144 "platform"
return (R.T(col_2278) ? (!(mainSize_2287).IsNullish ? mainSize_2287 : containerMain_2291) : containerCross_2292);
return V.Undef;
}));
#line 1145 "platform"
__alignSelf_242 = R.Ctor(R.Fn("__alignSelf", 2, (V th4023, V it_2381, V cs_2382) => {
V a_2383 = default;
#line 1145 "platform"
a_2383 = (R.T(R.Get(it_2381, KG.k_anon)) ? ((V)"auto") : R.Get(R.Get(it_2381, KG.k_cs), KG.k299_align_u2dself));
#line 1145 "platform"
if ((!R.T(a_2383) || R.SEq(a_2383, ((V)"auto"))))
{
#line 1145 "platform"
a_2383 = R.Get(cs_2382, KG.k300_align_u2ditems);
}
#line 1145 "platform"
if ((!R.T(a_2383) || R.SEq(a_2383, ((V)"normal"))))
{
#line 1145 "platform"
a_2383 = ((V)"stretch");
}
#line 1145 "platform"
if (((R.SEq(a_2383, ((V)"baseline")) || R.SEq(a_2383, ((V)"first baseline"))) || R.SEq(a_2383, ((V)"last baseline"))))
{
#line 1145 "platform"
a_2383 = ((V)"flex-start");
}
#line 1145 "platform"
if ((R.SEq(a_2383, ((V)"start")) || R.SEq(a_2383, ((V)"self-start"))))
{
#line 1145 "platform"
a_2383 = ((V)"flex-start");
}
#line 1145 "platform"
return a_2383;
return V.Undef;
}));
#line 1146 "platform"
__flexCrossSizeGuess_243 = R.Ctor(R.Fn("__flexCrossSizeGuess", 3, (V th4024, V it_2384, V crossSize_2385, V cs_2386) => {
V sw_2387 = default;
V st_2388 = default;
V ii_2389 = default;
V av_2390 = default;
#line 1146 "platform"
if (R.T(R.Get(it_2384, KG.k_anon)))
{
#line 1146 "platform"
return (!(crossSize_2385).IsNullish ? crossSize_2385 : R.CallM(GL.c_Math.Get(), KG.k_min, R.Get(R.Get(it_2384, KG.k_ii), KG.k_max), GL.c_innerWidth.Get()));
}
#line 1146 "platform"
sw_2387 = R.Call(__specW_210, V.Undef, R.Get(it_2384, KG.k_el), R.Get(it_2384, KG.k_cs), crossSize_2385, R.Get(it_2384, KG.k_E));
#line 1146 "platform"
if (!(sw_2387).IsNullish)
{
#line 1146 "platform"
return sw_2387;
}
#line 1146 "platform"
st_2388 = V.Bool(R.SEq(R.Call(__alignSelf_242, V.Undef, it_2384, cs_2386), ((V)"stretch")));
#line 1146 "platform"
if ((R.T(st_2388) && !(crossSize_2385).IsNullish))
{
#line 1146 "platform"
return R.Sub(R.Sub(crossSize_2385, R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2384, KG.k_E), KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2384, KG.k_E), KG.k_mr)));
}
#line 1146 "platform"
ii_2389 = R.Call(__intrinsic_223, V.Undef, R.Get(it_2384, KG.k_el));
#line 1146 "platform"
av_2390 = R.Sub(R.Sub((!(crossSize_2385).IsNullish ? crossSize_2385 : GL.c_innerWidth.Get()), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2384, KG.k_E), KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2384, KG.k_E), KG.k_mr)));
#line 1146 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(ii_2389, KG.k_min), av_2390), R.Get(ii_2389, KG.k_max));
return V.Undef;
}));
#line 1147 "platform"
__measureHeight_244 = R.Ctor(R.Fn("__measureHeight", 3, (V th4025, V it_2391, V w_2392, V chDef_2393) => {
#line 1147 "platform"
R.PostInc(ref __measuring_191, 1);
#line 1147 "platform"
try
{
V b_2394 = default;
#line 1147 "platform"
if (R.T(R.Get(it_2391, KG.k_anon)))
{
V tmp_2395 = default;
V h_2396 = default;
#line 1147 "platform"
tmp_2395 = ((V)JsObject.New().P(KG.k_lines, V.Null));
#line 1147 "platform"
h_2396 = R.CallN(__layoutInline_232, V.Undef, R.Get(it_2391, KG.k_owner), R.Get(R.Get(it_2391, KG.k_owner), KG.k__cs), R.Get(it_2391, KG.k_nodes), ((V)0), ((V)0), w_2392, tmp_2395, R.Get(it_2391, KG.k_pe));
#line 1147 "platform"
return h_2396;
}
#line 1147 "platform"
b_2394 = R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(it_2391, KG.k_el), ((V)0), ((V)0), w_2392, V.Null, ((V)JsObject.New().P(KG.k_forceW, w_2392).P(KG.k_E, R.Get(it_2391, KG.k_E)).P(KG.k_noAutoMargin, V.True)));
#line 1147 "platform"
return R.Get(b_2394, KG.k_bh);
}
finally
{
#line 1147 "platform"
R.PostInc(ref __measuring_191, -1);
}
return V.Undef;
}));
#line 1148 "platform"
__resolveFlex_245 = R.Ctor(R.Fn("__resolveFlex", 3, (V th4026, V L_2397, V containerMain_2398, V gap_2399) => {
V _t4029 = default, _t4030 = default;
V used_2400 = default;
V growing_2401 = default;
#line 1148 "platform"
used_2400 = ((V)0);
#line 1148 "platform"
R.CallM(L_2397, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4027, V it_2402, V i_2403) => {
#line 1148 "platform"
used_2400 = R.Add(used_2400, R.Add(R.Add(R.Add(R.Get(it_2402, KG.k_hyp), R.Call(__mnum_209, V.Undef, R.Get(it_2402, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2402, KG.k_mEnd))), (R.T(i_2403) ? gap_2399 : ((V)0))));
return V.Undef;
})));
#line 1148 "platform"
growing_2401 = V.Bool(R.Lt(used_2400, containerMain_2398));
#line 1149 "platform"
{
foreach (V _it4028 in R.Iter(L_2397))
{
V it_2404 = default;
it_2404 = _it4028;
{
#line 1149 "platform"
R.Set(it_2404, KG.k_size, R.Get(it_2404, KG.k_hyp));
#line 1149 "platform"
R.Set(it_2404, KG.k_frozen, (R.T(growing_2401) ? (R.T(_t4029 = V.Bool(R.SEq(R.Get(it_2404, KG.k_grow), ((V)0)))) ? _t4029 : (R.T(_t4030 = V.Bool(R.Gt(R.Get(it_2404, KG.k_base), R.Get(it_2404, KG.k_hyp)))) ? V.False : _t4030)) : V.Bool(R.SEq(R.Get(it_2404, KG.k_shrink), ((V)0)))));
#line 1149 "platform"
if ((R.T(growing_2401) && R.SEq(R.Get(it_2404, KG.k_grow), ((V)0))))
{
#line 1149 "platform"
R.Set(it_2404, KG.k_frozen, V.True);
}
#line 1149 "platform"
if ((!R.T(growing_2401) && R.SEq(R.Get(it_2404, KG.k_shrink), ((V)0))))
{
#line 1149 "platform"
R.Set(it_2404, KG.k_frozen, V.True);
}
#line 1149 "platform"
if ((R.T(growing_2401) && R.Gt(R.Get(it_2404, KG.k_base), R.Get(it_2404, KG.k_hyp))))
{
#line 1149 "platform"
R.Set(it_2404, KG.k_frozen, V.True);
}
#line 1149 "platform"
if ((!R.T(growing_2401) && R.Lt(R.Get(it_2404, KG.k_base), R.Get(it_2404, KG.k_hyp))))
{
#line 1149 "platform"
R.Set(it_2404, KG.k_frozen, V.True);
}
#line 1149 "platform"
if (R.T(R.Get(it_2404, KG.k_frozen)))
{
#line 1149 "platform"
R.Set(it_2404, KG.k_size, R.Get(it_2404, KG.k_hyp));
}
}
}
}
#line 1150 "platform"
{
V iter_2405 = default;
iter_2405 = ((V)0);
for (; R.Lt(iter_2405, ((V)10)); R.PostInc(ref iter_2405, 1))
{
V unf_2406 = default;
V free_2407 = default;
V sumF_2408 = default;
V totalV_2409 = default;
#line 1150 "platform"
unf_2406 = R.CallM(L_2397, KG.k_filter, ((V)R.Fn("", 1, (V _ath4031, V it_2410) => {
return V.Bool(!R.T(R.Get(it_2410, KG.k_frozen)));
})));
#line 1150 "platform"
if (!R.T(R.Get(unf_2406, KG.k_length)))
{
#line 1150 "platform"
break;
}
#line 1150 "platform"
free_2407 = containerMain_2398;
#line 1150 "platform"
R.CallM(L_2397, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4032, V it_2411, V i_2412) => {
#line 1150 "platform"
free_2407 = R.Sub(free_2407, R.Add(R.Add(R.Add((R.T(R.Get(it_2411, KG.k_frozen)) ? R.Get(it_2411, KG.k_size) : R.Get(it_2411, KG.k_base)), R.Call(__mnum_209, V.Undef, R.Get(it_2411, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2411, KG.k_mEnd))), (R.T(i_2412) ? gap_2399 : ((V)0))));
return V.Undef;
})));
#line 1151 "platform"
sumF_2408 = ((V)0);
#line 1151 "platform"
{
foreach (V _it4033 in R.Iter(unf_2406))
{
V it_2413 = default;
it_2413 = _it4033;
{
#line 1151 "platform"
sumF_2408 = R.Add(sumF_2408, (R.T(growing_2401) ? R.Get(it_2413, KG.k_grow) : R.Mul(R.Get(it_2413, KG.k_shrink), R.Get(it_2413, KG.k_base))));
}
}
}
#line 1151 "platform"
if (R.T(growing_2401))
{
V sg_2414 = default;
#line 1151 "platform"
sg_2414 = ((V)0);
#line 1151 "platform"
{
foreach (V _it4034 in R.Iter(unf_2406))
{
V it_2415 = default;
it_2415 = _it4034;
{
#line 1151 "platform"
sg_2414 = R.Add(sg_2414, R.Get(it_2415, KG.k_grow));
}
}
}
#line 1151 "platform"
if (R.Lt(sg_2414, ((V)1)))
{
#line 1151 "platform"
free_2407 = R.Mul(free_2407, sg_2414);
}
}
#line 1152 "platform"
totalV_2409 = ((V)0);
#line 1152 "platform"
{
foreach (V _it4035 in R.Iter(unf_2406))
{
V it_2416 = default;
it_2416 = _it4035;
{
V t_2417 = default;
V c_2418 = default;
#line 1152 "platform"
t_2417 = V.Undef;
#line 1152 "platform"
if (R.T(growing_2401))
{
#line 1152 "platform"
t_2417 = R.Add(R.Get(it_2416, KG.k_base), (R.T(sumF_2408) ? R.Div(R.Mul(free_2407, R.Get(it_2416, KG.k_grow)), sumF_2408) : ((V)0)));
}
else
{
#line 1152 "platform"
t_2417 = R.Add(R.Get(it_2416, KG.k_base), (R.T(sumF_2408) ? R.Div(R.Mul(R.Mul(free_2407, R.Get(it_2416, KG.k_shrink)), R.Get(it_2416, KG.k_base)), sumF_2408) : ((V)0)));
}
#line 1152 "platform"
c_2418 = R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(it_2416, KG.k_min), R.CallM(GL.c_Math.Get(), KG.k_min, R.Get(it_2416, KG.k_max), t_2417));
#line 1152 "platform"
R.Set(it_2416, KG.k_tsize, c_2418);
#line 1152 "platform"
totalV_2409 = R.Add(totalV_2409, R.Sub(c_2418, t_2417));
}
}
}
#line 1153 "platform"
if (R.Lt(R.CallM(GL.c_Math.Get(), KG.k_abs, totalV_2409), ((V)(0.01D))))
{
#line 1153 "platform"
{
foreach (V _it4036 in R.Iter(unf_2406))
{
V it_2419 = default;
it_2419 = _it4036;
{
#line 1153 "platform"
R.Set(it_2419, KG.k_size, R.Get(it_2419, KG.k_tsize));
#line 1153 "platform"
R.Set(it_2419, KG.k_frozen, V.True);
}
}
}
#line 1153 "platform"
break;
}
#line 1154 "platform"
{
foreach (V _it4037 in R.Iter(unf_2406))
{
V it_2420 = default;
it_2420 = _it4037;
{
#line 1154 "platform"
if (((R.Gt(totalV_2409, ((V)0)) && R.Gt(R.Get(it_2420, KG.k_tsize), R.Sub((R.T(growing_2401) ? R.Add(R.Get(it_2420, KG.k_base), (R.T(sumF_2408) ? R.Div(R.Mul(free_2407, R.Get(it_2420, KG.k_grow)), sumF_2408) : ((V)0))) : R.Add(R.Get(it_2420, KG.k_base), (R.T(sumF_2408) ? R.Div(R.Mul(R.Mul(free_2407, R.Get(it_2420, KG.k_shrink)), R.Get(it_2420, KG.k_base)), sumF_2408) : ((V)0)))), ((V)(0.001D))))) && R.SEq(R.Get(it_2420, KG.k_tsize), R.Get(it_2420, KG.k_min))))
{
#line 1154 "platform"
R.Set(it_2420, KG.k_size, R.Get(it_2420, KG.k_tsize));
#line 1154 "platform"
R.Set(it_2420, KG.k_frozen, V.True);
}
else
{
#line 1154 "platform"
if ((R.Lt(totalV_2409, ((V)0)) && R.SEq(R.Get(it_2420, KG.k_tsize), R.Get(it_2420, KG.k_max))))
{
#line 1154 "platform"
R.Set(it_2420, KG.k_size, R.Get(it_2420, KG.k_tsize));
#line 1154 "platform"
R.Set(it_2420, KG.k_frozen, V.True);
}
}
}
}
}
#line 1155 "platform"
if (R.T(R.CallM(L_2397, KG.k_every, ((V)R.Fn("", 1, (V _ath4038, V it_2421) => {
return R.Get(it_2421, KG.k_frozen);
})))))
{
#line 1155 "platform"
break;
}
#line 1156 "platform"
if (R.SEq(iter_2405, ((V)9)))
{
#line 1156 "platform"
{
foreach (V _it4039 in R.Iter(unf_2406))
{
V it_2422 = default;
it_2422 = _it4039;
{
#line 1156 "platform"
R.Set(it_2422, KG.k_size, R.Get(it_2422, KG.k_tsize));
#line 1156 "platform"
R.Set(it_2422, KG.k_frozen, V.True);
}
}
}
}
}
}
#line 1157 "platform"
{
foreach (V _it4040 in R.Iter(L_2397))
{
V it_2423 = default;
it_2423 = _it4040;
{
#line 1157 "platform"
if (((R.Get(it_2423, KG.k_size)).IsNullish || R.T(R.Call(GL.c_isNaN.Get(), V.Undef, R.Get(it_2423, KG.k_size)))))
{
#line 1157 "platform"
R.Set(it_2423, KG.k_size, R.Get(it_2423, KG.k_hyp));
}
}
}
}
return V.Undef;
}));
#line 1158 "platform"
__anonItem_246 = R.Ctor(R.Fn("__anonItem", 3, (V th4041, V e_2424, V cs_2425, V it_2426) => {
V nodes_2427 = default;
V pe_2428 = default;
V ii_2429 = default;
#line 1158 "platform"
nodes_2427 = (R.T(R.Get(it_2426, KG.k_pe)) ? ((V)R.Arr()) : R.Get(it_2426, KG.k_nodes));
#line 1158 "platform"
pe_2428 = (R.T(R.Get(it_2426, KG.k_pe)) ? ((V)JsObject.New().PD(R.Get(it_2426, KG.k_pe), R.GetI(R.Get(e_2424, KG.k__pe), R.Get(it_2426, KG.k_pe)))) : V.Null);
#line 1158 "platform"
ii_2429 = R.Call(__inlineIntrinsic_226, V.Undef, nodes_2427, cs_2425, e_2424, pe_2428);
#line 1158 "platform"
return ((V)JsObject.New().P(KG.k_anon, V.True).P(KG.k_owner, e_2424).P(KG.k_nodes, nodes_2427).P(KG.k_pe, pe_2428).P(KG.k_cs, cs_2425).P(KG.k_ii, ii_2429).P(KG.k_order, ((V)0)));
return V.Undef;
}));
#line 1159 "platform"
__layoutItem_247 = R.Ctor(R.Fn("__layoutItem", 9, (V th4042, V[] args4042) => {
V it_2430 = default;
V cx_2431 = default;
V cy_2432 = default;
V w_2433 = default;
V h_2434 = default;
V cbW_2435 = default;
V cbH_2436 = default;
V col_2437 = default;
V final_2438 = default;
it_2430 = R.Arg(args4042, 0);
cx_2431 = R.Arg(args4042, 1);
cy_2432 = R.Arg(args4042, 2);
w_2433 = R.Arg(args4042, 3);
h_2434 = R.Arg(args4042, 4);
cbW_2435 = R.Arg(args4042, 5);
cbH_2436 = R.Arg(args4042, 6);
col_2437 = R.Arg(args4042, 7);
final_2438 = R.Arg(args4042, 8);
#line 1159 "platform"
if (R.T(R.Get(it_2430, KG.k_anon)))
{
V tmp_2439 = default;
V hh_2440 = default;
#line 1159 "platform"
tmp_2439 = ((V)JsObject.New().P(KG.k_lines, V.Null).P(KG.k_baseline, V.Null));
#line 1159 "platform"
hh_2440 = R.CallN(__layoutInline_232, V.Undef, R.Get(it_2430, KG.k_owner), R.Get(R.Get(it_2430, KG.k_owner), KG.k__cs), R.Get(it_2430, KG.k_nodes), ((V)0), ((V)0), w_2433, tmp_2439, R.Get(it_2430, KG.k_pe));
#line 1159 "platform"
R.Set(it_2430, KG.k_anonBox, tmp_2439);
#line 1159 "platform"
return ((V)JsObject.New().P(KG.k_bx, ((V)0)).P(KG.k_by, ((V)0)).P(KG.k_bw, w_2433).P(KG.k_bh, (!(h_2434).IsNullish ? h_2434 : hh_2440)).P(KG.k_anon, tmp_2439));
}
#line 1160 "platform"
if (R.T(col_2437))
{
#line 1160 "platform"
return R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(it_2430, KG.k_el), ((V)0), ((V)0), R.Add(R.Add(w_2433, R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2430, KG.k_E), KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2430, KG.k_E), KG.k_mr))), cbH_2436, ((V)JsObject.New().P(KG.k_forceW, w_2433).P(KG.k_forceH, h_2434).P(KG.k_E, R.Get(it_2430, KG.k_E)).P(KG.k_noAutoMargin, V.True).P(KG.k_cbHdef, cbH_2436)));
}
#line 1161 "platform"
return R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(it_2430, KG.k_el), ((V)0), ((V)0), R.Add(R.Add(w_2433, R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2430, KG.k_E), KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2430, KG.k_E), KG.k_mr))), cbH_2436, ((V)JsObject.New().P(KG.k_forceW, w_2433).P(KG.k_forceH, (!(h_2434).IsNullish ? h_2434 : V.Null)).P(KG.k_E, R.Get(it_2430, KG.k_E)).P(KG.k_noAutoMargin, V.True)));
return V.Undef;
}));
#line 1162 "platform"
__placeItem_248 = R.Ctor(R.Fn("__placeItem", 3, (V th4043, V it_2441, V x_2442, V y_2443) => {
V _t4046 = default;
V b_2444 = default;
#line 1162 "platform"
b_2444 = R.Get(it_2441, KG.k_lay);
#line 1162 "platform"
if (R.T(R.Get(it_2441, KG.k_anon)))
{
V tmp_2445 = default;
#line 1162 "platform"
tmp_2445 = R.Get(it_2441, KG.k_anonBox);
#line 1162 "platform"
if ((R.T(tmp_2445) && R.T(R.Get(tmp_2445, KG.k_lines))))
{
V dx_2446 = default;
V dy_2447 = default;
V ob_2448 = default;
#line 1162 "platform"
dx_2446 = x_2442;
dy_2447 = y_2443;
#line 1162 "platform"
{
foreach (V _it4044 in R.Iter(R.Get(tmp_2445, KG.k_lines)))
{
V ln_2449 = default;
ln_2449 = _it4044;
{
#line 1162 "platform"
{
foreach (V _it4045 in R.Iter(R.Get(ln_2449, KG.k_frags)))
{
V f_2450 = default;
f_2450 = _it4045;
{
#line 1162 "platform"
if (R.SEq(R.Get(f_2450, KG.k_t), ((V)"atom")))
{
#line 1162 "platform"
R.Call(__shiftBox_218, V.Undef, R.Get(f_2450, KG.k_el), dx_2446, dy_2447);
}
else
{
#line 1162 "platform"
R.Set(f_2450, KG.k_x, R.Add(R.Get(f_2450, KG.k_x), dx_2446));
#line 1162 "platform"
R.Set(f_2450, KG.k_y, R.Add(R.Get(f_2450, KG.k_y), dy_2447));
}
}
}
}
#line 1162 "platform"
R.Set(ln_2449, KG.k_y, R.Add(R.Get(ln_2449, KG.k_y), dy_2447));
#line 1162 "platform"
R.Set(ln_2449, KG.k_base, R.Add(R.Get(ln_2449, KG.k_base), dy_2447));
}
}
}
#line 1162 "platform"
ob_2448 = R.Get(R.Get(it_2441, KG.k_owner), KG.k__box);
#line 1162 "platform"
R.CallM((R.T(_t4046 = R.Get(ob_2448, KG.k_anonLines)) ? _t4046 : R.Set(ob_2448, KG.k_anonLines, ((V)R.Arr()))), KG.k_push, R.Get(tmp_2445, KG.k_lines));
#line 1162 "platform"
if (((R.Get(ob_2448, KG.k_baseline)).IsNullish && !(R.Get(tmp_2445, KG.k_baseline)).IsNullish))
{
#line 1162 "platform"
R.Set(ob_2448, KG.k_baseline, R.Add(R.Get(tmp_2445, KG.k_baseline), dy_2447));
}
}
#line 1162 "platform"
return V.Undef;
}
#line 1163 "platform"
R.Call(__shiftBox_218, V.Undef, R.Get(it_2441, KG.k_el), R.Sub(x_2442, R.Get(b_2444, KG.k_bx)), R.Sub(y_2443, R.Get(b_2444, KG.k_by)));
return V.Undef;
}));
#line 1164 "platform"
__placeItemAbs_249 = R.Ctor(R.Fn("__placeItemAbs", 3, (V th4047, V it_2451, V x_2452, V y_2453) => {
V b_2454 = default;
#line 1164 "platform"
if (R.T(R.Get(it_2451, KG.k_anon)))
{
#line 1164 "platform"
return V.Undef;
}
#line 1164 "platform"
b_2454 = R.Get(it_2451, KG.k_lay);
#line 1164 "platform"
R.Call(__shiftBox_218, V.Undef, R.Get(it_2451, KG.k_el), R.Sub(x_2452, R.Get(b_2454, KG.k_bx)), R.Sub(y_2453, R.Get(b_2454, KG.k_by)));
return V.Undef;
}));
#line 1166 "platform"
__gridTracks_250 = R.Ctor(R.Fn("__gridTracks", 2, (V th4048, V cs_2455, V cw_2456) => {
V v_2457 = default;
V gap_2458 = default;
V out_2459 = default;
#line 1166 "platform"
v_2457 = R.Get(cs_2455, KG.k304_grid_u2dtemplat);
#line 1166 "platform"
if ((!R.T(v_2457) || R.SEq(v_2457, ((V)"none"))))
{
#line 1166 "platform"
return V.Null;
}
#line 1166 "platform"
gap_2458 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2455, KG.k245_column_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2455, KG.k245_column_u2dgap)), ((V)JsObject.New().P(KG.k_pct, cw_2456).P(KG.k_fs, R.Get(cs_2455, KG.k___fs))));
#line 1166 "platform"
out_2459 = ((V)R.Arr());
#line 1167 "platform"
{
foreach (V _it4049 in R.Iter(R.Call(__splitTop_148, V.Undef, v_2457, ((V)" "))))
{
V t_2460 = default;
t_2460 = _it4049;
{
V m_2461 = default;
#line 1167 "platform"
m_2461 = R.CallM(((V)R.Re("^repeat\\(\\s*([^,]+)\\s*,(.*)\\)$", "")), KG.k_exec, t_2460);
#line 1167 "platform"
if (R.T(m_2461))
{
V cnt_2462 = default;
V tr_2463 = default;
#line 1167 "platform"
cnt_2462 = R.CallM(R.GetI(m_2461, ((V)1)), KG.k_trim);
#line 1167 "platform"
tr_2463 = R.Call(__splitTop_148, V.Undef, R.CallM(R.GetI(m_2461, ((V)2)), KG.k_trim), ((V)" "));
#line 1167 "platform"
if ((R.SEq(cnt_2462, ((V)"auto-fill")) || R.SEq(cnt_2462, ((V)"auto-fit"))))
{
V minW_2464 = default;
V n_2465 = default;
#line 1167 "platform"
minW_2464 = ((V)0);
#line 1167 "platform"
{
foreach (V _it4050 in R.Iter(tr_2463))
{
V x_2466 = default;
x_2466 = _it4050;
{
V mm_2467 = default;
#line 1167 "platform"
mm_2467 = R.CallM(((V)R.Re("^minmax\\(([^,]+),(.+)\\)$", "")), KG.k_exec, x_2466);
#line 1167 "platform"
minW_2464 = R.Add(minW_2464, R.Call(__px_195, V.Undef, (R.T(mm_2467) ? R.GetI(mm_2467, ((V)1)) : x_2466), ((V)JsObject.New().P(KG.k_pct, cw_2456).P(KG.k_fs, R.Get(cs_2455, KG.k___fs)))));
}
}
}
#line 1167 "platform"
n_2465 = ((cw_2456).IsNullish ? ((V)1) : R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(R.Add(cw_2456, gap_2458), R.Add(minW_2464, R.Mul(gap_2458, R.Get(tr_2463, KG.k_length)))))));
#line 1167 "platform"
{
V i_2468 = default;
i_2468 = ((V)0);
for (; R.Lt(i_2468, n_2465); R.PostInc(ref i_2468, 1))
{
#line 1167 "platform"
R.CallMA(out_2459, KG.k_push, R.ArgsSpread(R.Sp(tr_2463)));
}
}
}
else
{
#line 1167 "platform"
{
V i_2469 = default;
i_2469 = ((V)0);
for (; R.Lt(i_2469, R.Call(GL.c_parseInt.Get(), V.Undef, cnt_2462, ((V)10))); R.PostInc(ref i_2469, 1))
{
#line 1167 "platform"
R.CallMA(out_2459, KG.k_push, R.ArgsSpread(R.Sp(tr_2463)));
}
}
}
}
else
{
#line 1167 "platform"
R.CallM(out_2459, KG.k_push, t_2460);
}
}
}
}
#line 1168 "platform"
return ((V)JsObject.New().P(KG.k_tracks, out_2459).P(KG.k_gap, gap_2458));
return V.Undef;
}));
#line 1169 "platform"
__gridColCount_251 = R.Ctor(R.Fn("__gridColCount", 2, (V th4051, V cs_2470, V cw_2471) => {
V t_2472 = default;
#line 1169 "platform"
t_2472 = R.Call(__gridTracks_250, V.Undef, cs_2470, cw_2471);
#line 1169 "platform"
return (R.T(t_2472) ? R.Get(R.Get(t_2472, KG.k_tracks), KG.k_length) : ((V)1));
return V.Undef;
}));
#line 1170 "platform"
__gridFixedMin_252 = R.Ctor(R.Fn("__gridFixedMin", 1, (V th4052, V cs_2473) => {
V _t4053 = default;
V v_2474 = default;
V auto_2475 = default;
V total_2476 = default;
V m_2477 = default;
#line 1170 "platform"
v_2474 = (R.T(_t4053 = R.Get(cs_2473, KG.k304_grid_u2dtemplat)) ? _t4053 : ((V)""));
#line 1170 "platform"
auto_2475 = R.CallM(((V)R.Re("auto-fill|auto-fit", "")), KG.k_test, v_2474);
#line 1170 "platform"
total_2476 = ((V)0);
#line 1170 "platform"
m_2477 = R.CallM(((V)R.Re("minmax\\(([^,]+),", "")), KG.k_exec, v_2474);
#line 1170 "platform"
if ((R.T(auto_2475) && R.T(m_2477)))
{
#line 1170 "platform"
total_2476 = R.Call(__px_195, V.Undef, R.GetI(m_2477, ((V)1)), ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_2473, KG.k___fs))));
}
#line 1170 "platform"
return ((V)JsObject.New().P(KG.k_total, total_2476).P(KG.k_autoFill, auto_2475));
return V.Undef;
}));
#line 1171 "platform"
__layoutGrid_253 = R.Ctor(R.Fn("__layoutGrid", 7, (V th4054, V[] args4054) => {
V _t4055 = default, _t4058 = default, _t4070 = default, _t4072 = default, _t4073 = default;
V e_2478 = default;
V cs_2479 = default;
V cx_2480 = default;
V cy_2481 = default;
V cw_2482 = default;
V chDef_2483 = default;
V box_2484 = default;
V T_2485 = default;
V gap_2486 = default;
V rg_2487 = default;
V items_2488 = default;
V n_2489 = default;
V r_2490 = default;
V col_2491 = default;
V place_2492 = default;
V widths_2493 = default;
V fixed_2494 = default;
V fr_2495 = default;
V autoIdx_2496 = default;
V used_2497 = default;
V frs_2498 = default;
V colX_2499 = default;
V xx_2500 = default;
V rows_2501 = default;
V rowH_2502 = default;
V rowY_2503 = default;
V yy_2504 = default;
V ai_2505 = default;
e_2478 = R.Arg(args4054, 0);
cs_2479 = R.Arg(args4054, 1);
cx_2480 = R.Arg(args4054, 2);
cy_2481 = R.Arg(args4054, 3);
cw_2482 = R.Arg(args4054, 4);
chDef_2483 = R.Arg(args4054, 5);
box_2484 = R.Arg(args4054, 6);
#line 1171 "platform"
T_2485 = (R.T(_t4055 = R.Call(__gridTracks_250, V.Undef, cs_2479, cw_2482)) ? _t4055 : ((V)JsObject.New().P(KG.k_tracks, ((V)R.Arr(((V)"1fr")))).P(KG.k_gap, ((V)0))));
#line 1171 "platform"
gap_2486 = R.Get(T_2485, KG.k_gap);
#line 1171 "platform"
rg_2487 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2479, KG.k281_row_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2479, KG.k281_row_u2dgap)), ((V)JsObject.New().P(KG.k_pct, chDef_2483).P(KG.k_fs, R.Get(cs_2479, KG.k___fs))));
#line 1172 "platform"
items_2488 = ((V)R.Arr());
#line 1172 "platform"
{
foreach (V _it4056 in R.Iter(R.Get(e_2478, KG.k_childNodes)))
{
V c_2506 = default;
c_2506 = _it4056;
{
V ccs_2507 = default;
#line 1172 "platform"
if (R.SNe(R.Get(c_2506, KG.k_nodeType), ((V)1)))
{
#line 1172 "platform"
continue;
}
#line 1172 "platform"
ccs_2507 = R.Get(c_2506, KG.k__cs);
#line 1172 "platform"
if ((!R.T(ccs_2507) || R.SEq(R.Get(ccs_2507, KG.k_display), ((V)"none"))))
{
#line 1172 "platform"
R.Set(c_2506, KG.k__box, V.Null);
#line 1172 "platform"
continue;
}
#line 1172 "platform"
if (R.T(R.Call(__isAbs_203, V.Undef, ccs_2507)))
{
#line 1172 "platform"
R.Call(__queueAbs_228, V.Undef, c_2506, cx_2480, cy_2481);
#line 1172 "platform"
continue;
}
#line 1172 "platform"
R.CallM(items_2488, KG.k_push, c_2506);
}
}
}
#line 1173 "platform"
n_2489 = R.Get(R.Get(T_2485, KG.k_tracks), KG.k_length);
#line 1174 "platform"
r_2490 = ((V)0);
col_2491 = ((V)0);
#line 1174 "platform"
place_2492 = ((V)R.Arr());
#line 1175 "platform"
{
foreach (V _it4057 in R.Iter(items_2488))
{
V c_2508 = default;
c_2508 = _it4057;
{
V gc_2509 = default;
V span_2510 = default;
V start_2511 = default;
V m_2512 = default;
#line 1175 "platform"
gc_2509 = (R.T(_t4058 = R.Get(R.Get(c_2508, KG.k__cs), KG.k306_grid_u2dcolumn)) ? _t4058 : ((V)"auto"));
#line 1175 "platform"
span_2510 = ((V)1);
start_2511 = V.Null;
#line 1175 "platform"
m_2512 = R.CallM(((V)R.Re("span\\s+(\\d+)", "")), KG.k_exec, gc_2509);
#line 1175 "platform"
if (R.T(m_2512))
{
#line 1175 "platform"
span_2510 = R.CallM(GL.c_Math.Get(), KG.k_min, n_2489, R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(m_2512, ((V)1)), ((V)10)));
}
else
{
#line 1175 "platform"
if (R.SNe(gc_2509, ((V)"auto")))
{
V p_2513 = default;
V a_2514 = default;
V b_2515 = default;
#line 1175 "platform"
p_2513 = R.CallM(R.CallM(gc_2509, KG.k_split, ((V)"/")), KG.k_map, ((V)R.Fn("", 1, (V _ath4059, V s_2516) => {
return R.CallM(s_2516, KG.k_trim);
})));
#line 1175 "platform"
a_2514 = R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(p_2513, ((V)0)), ((V)10));
b_2515 = (!(R.GetI(p_2513, ((V)1))).IsUndef ? R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(p_2513, ((V)1)), ((V)10)) : V.NaN);
#line 1175 "platform"
if (!R.T(R.Call(GL.c_isNaN.Get(), V.Undef, a_2514)))
{
#line 1175 "platform"
if (R.Lt(a_2514, ((V)0)))
{
#line 1175 "platform"
a_2514 = R.Add(R.Add(n_2489, ((V)2)), a_2514);
}
#line 1175 "platform"
if (!R.T(R.Call(GL.c_isNaN.Get(), V.Undef, b_2515)))
{
#line 1175 "platform"
if (R.Lt(b_2515, ((V)0)))
{
#line 1175 "platform"
b_2515 = R.Add(R.Add(n_2489, ((V)2)), b_2515);
}
#line 1175 "platform"
span_2510 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(b_2515, a_2514));
}
#line 1175 "platform"
start_2511 = R.Sub(a_2514, ((V)1));
#line 1175 "platform"
if ((R.T(R.GetI(p_2513, ((V)1))) && R.T(R.CallM(((V)R.Re("span\\s+(\\d+)", "")), KG.k_test, R.GetI(p_2513, ((V)1))))))
{
#line 1175 "platform"
span_2510 = R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(R.CallM(((V)R.Re("span\\s+(\\d+)", "")), KG.k_exec, R.GetI(p_2513, ((V)1))), ((V)1)), ((V)10));
}
}
}
}
#line 1176 "platform"
if (!(start_2511).IsNullish)
{
#line 1176 "platform"
if (R.Lt(start_2511, col_2491))
{
#line 1176 "platform"
R.PostInc(ref r_2490, 1);
}
#line 1176 "platform"
col_2491 = start_2511;
}
#line 1176 "platform"
if (R.Gt(R.Add(col_2491, span_2510), n_2489))
{
#line 1176 "platform"
R.PostInc(ref r_2490, 1);
#line 1176 "platform"
col_2491 = (!(start_2511).IsNullish ? start_2511 : ((V)0));
}
#line 1176 "platform"
R.CallM(place_2492, KG.k_push, ((V)JsObject.New().P(KG.k_c, c_2508).P(KG.k_r, r_2490).P(KG.k_col, col_2491).P(KG.k_span, span_2510)));
#line 1176 "platform"
col_2491 = R.Add(col_2491, span_2510);
#line 1176 "platform"
if (R.Ge(col_2491, n_2489))
{
#line 1176 "platform"
col_2491 = ((V)0);
#line 1176 "platform"
R.PostInc(ref r_2490, 1);
}
}
}
}
#line 1177 "platform"
widths_2493 = R.CallM(R.New(GL.c_Array.Get(), n_2489), KG.k_fill, ((V)0));
#line 1177 "platform"
fixed_2494 = ((V)0);
#line 1177 "platform"
fr_2495 = R.CallM(R.New(GL.c_Array.Get(), n_2489), KG.k_fill, ((V)0));
#line 1177 "platform"
autoIdx_2496 = ((V)R.Arr());
#line 1178 "platform"
R.CallM(R.Get(T_2485, KG.k_tracks), KG.k_forEach, ((V)R.Fn("", 2, (V _ath4060, V t_2517, V i_2518) => {
V mm_2519 = default;
V hi_2520 = default;
V lo_2521 = default;
#line 1178 "platform"
mm_2519 = R.CallM(((V)R.Re("^minmax\\(([^,]+),(.+)\\)$", "")), KG.k_exec, t_2517);
#line 1178 "platform"
hi_2520 = (R.T(mm_2519) ? R.CallM(R.GetI(mm_2519, ((V)2)), KG.k_trim) : t_2517);
#line 1178 "platform"
lo_2521 = (R.T(mm_2519) ? R.CallM(R.GetI(mm_2519, ((V)1)), KG.k_trim) : V.Null);
#line 1179 "platform"
if (R.T(R.CallM(((V)R.Re("fr$", "")), KG.k_test, hi_2520)))
{
#line 1179 "platform"
R.SetI(fr_2495, i_2518, R.Call(GL.c_parseFloat.Get(), V.Undef, hi_2520));
#line 1179 "platform"
R.SetI(widths_2493, i_2518, (R.T(lo_2521) ? R.Call(__px_195, V.Undef, lo_2521, ((V)JsObject.New().P(KG.k_pct, cw_2482).P(KG.k_fs, R.Get(cs_2479, KG.k___fs)))) : ((V)0)));
}
else
{
#line 1179 "platform"
if (((R.SEq(hi_2520, ((V)"auto")) || R.SEq(hi_2520, ((V)"min-content"))) || R.SEq(hi_2520, ((V)"max-content"))))
{
#line 1179 "platform"
R.CallM(autoIdx_2496, KG.k_push, i_2518);
}
else
{
#line 1179 "platform"
R.SetI(widths_2493, i_2518, R.Call(__px_195, V.Undef, hi_2520, ((V)JsObject.New().P(KG.k_pct, cw_2482).P(KG.k_fs, R.Get(cs_2479, KG.k___fs)))));
}
}
return V.Undef;
})));
#line 1180 "platform"
{
foreach (V _it4061 in R.Iter(autoIdx_2496))
{
V i_2522 = default;
i_2522 = _it4061;
{
V mx_2523 = default;
#line 1180 "platform"
mx_2523 = ((V)0);
#line 1180 "platform"
{
foreach (V _it4062 in R.Iter(place_2492))
{
V p_2524 = default;
p_2524 = _it4062;
{
#line 1180 "platform"
if ((R.SEq(R.Get(p_2524, KG.k_col), i_2522) && R.SEq(R.Get(p_2524, KG.k_span), ((V)1))))
{
#line 1180 "platform"
mx_2523 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2523, R.Get(R.Call(__outerIntrinsic_225, V.Undef, R.Get(p_2524, KG.k_c)), KG.k_max));
}
}
}
}
#line 1180 "platform"
R.SetI(widths_2493, i_2522, mx_2523);
}
}
}
#line 1181 "platform"
{
V i_2525 = default;
i_2525 = ((V)0);
for (; R.Lt(i_2525, n_2489); R.PostInc(ref i_2525, 1))
{
#line 1181 "platform"
if (R.T(R.GetI(fr_2495, i_2525)))
{
V mn_2526 = default;
#line 1181 "platform"
mn_2526 = ((V)0);
#line 1181 "platform"
{
foreach (V _it4063 in R.Iter(place_2492))
{
V p_2527 = default;
p_2527 = _it4063;
{
#line 1181 "platform"
if ((R.SEq(R.Get(p_2527, KG.k_col), i_2525) && R.SEq(R.Get(p_2527, KG.k_span), ((V)1))))
{
#line 1181 "platform"
mn_2526 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2526, R.Get(R.Call(__outerIntrinsic_225, V.Undef, R.Get(p_2527, KG.k_c)), KG.k_min));
}
}
}
}
#line 1181 "platform"
R.SetI(fr_2495, i_2525, ((V)JsObject.New().P(KG.k_f, R.GetI(fr_2495, i_2525)).P(KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.GetI(widths_2493, i_2525), (R.T(R.CallM(R.GetI(R.Get(T_2485, KG.k_tracks), i_2525), KG.k_startsWith, ((V)"minmax"))) ? R.GetI(widths_2493, i_2525) : mn_2526)))));
}
}
}
#line 1182 "platform"
used_2497 = R.Mul(gap_2486, R.Sub(n_2489, ((V)1)));
#line 1182 "platform"
{
V i_2528 = default;
i_2528 = ((V)0);
for (; R.Lt(i_2528, n_2489); R.PostInc(ref i_2528, 1))
{
#line 1182 "platform"
if (!R.T(R.GetI(fr_2495, i_2528)))
{
#line 1182 "platform"
used_2497 = R.Add(used_2497, R.GetI(widths_2493, i_2528));
}
}
}
#line 1183 "platform"
frs_2498 = ((V)R.Arr());
#line 1183 "platform"
{
V i_2529 = default;
i_2529 = ((V)0);
for (; R.Lt(i_2529, n_2489); R.PostInc(ref i_2529, 1))
{
#line 1183 "platform"
if (R.T(R.GetI(fr_2495, i_2529)))
{
#line 1183 "platform"
R.CallM(frs_2498, KG.k_push, i_2529);
}
}
}
#line 1184 "platform"
if (R.T(R.Get(frs_2498, KG.k_length)))
{
V left_2530 = default;
V active_2531 = default;
#line 1184 "platform"
left_2530 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(cw_2482, used_2497));
#line 1184 "platform"
active_2531 = R.CallM(frs_2498, KG.k_slice);
#line 1184 "platform"
{
V it_2532 = default;
it_2532 = ((V)0);
for (; R.Lt(it_2532, ((V)5)); R.PostInc(ref it_2532, 1))
{
V sf_2533 = default;
V unit_2534 = default;
V viol_2535 = default;
V nact_2536 = default;
#line 1184 "platform"
sf_2533 = R.CallM(active_2531, KG.k_reduce, ((V)R.Fn("", 2, (V _ath4064, V s_2537, V i_2538) => {
return R.Add(s_2537, R.Get(R.GetI(fr_2495, i_2538), KG.k_f));
})), ((V)0));
#line 1184 "platform"
unit_2534 = (R.T(sf_2533) ? R.Div(left_2530, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), sf_2533)) : ((V)0));
#line 1184 "platform"
viol_2535 = V.False;
#line 1184 "platform"
{
foreach (V _it4065 in R.Iter(active_2531))
{
V i_2539 = default;
i_2539 = _it4065;
{
#line 1184 "platform"
if (R.Lt(R.Mul(unit_2534, R.Get(R.GetI(fr_2495, i_2539), KG.k_f)), R.Get(R.GetI(fr_2495, i_2539), KG.k_min)))
{
#line 1184 "platform"
viol_2535 = V.True;
}
}
}
}
#line 1184 "platform"
if ((!R.T(viol_2535) || R.SEq(it_2532, ((V)4))))
{
#line 1184 "platform"
{
foreach (V _it4066 in R.Iter(active_2531))
{
V i_2540 = default;
i_2540 = _it4066;
{
#line 1184 "platform"
R.SetI(widths_2493, i_2540, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(R.GetI(fr_2495, i_2540), KG.k_min), R.Mul(unit_2534, R.Get(R.GetI(fr_2495, i_2540), KG.k_f))));
}
}
}
#line 1184 "platform"
break;
}
#line 1184 "platform"
nact_2536 = ((V)R.Arr());
#line 1184 "platform"
{
foreach (V _it4067 in R.Iter(active_2531))
{
V i_2541 = default;
i_2541 = _it4067;
{
#line 1184 "platform"
if (R.Lt(R.Mul(unit_2534, R.Get(R.GetI(fr_2495, i_2541), KG.k_f)), R.Get(R.GetI(fr_2495, i_2541), KG.k_min)))
{
#line 1184 "platform"
R.SetI(widths_2493, i_2541, R.Get(R.GetI(fr_2495, i_2541), KG.k_min));
#line 1184 "platform"
left_2530 = R.Sub(left_2530, R.Get(R.GetI(fr_2495, i_2541), KG.k_min));
}
else
{
#line 1184 "platform"
R.CallM(nact_2536, KG.k_push, i_2541);
}
}
}
}
#line 1184 "platform"
active_2531 = nact_2536;
#line 1184 "platform"
if (!R.T(R.Get(active_2531, KG.k_length)))
{
#line 1184 "platform"
break;
}
}
}
}
#line 1185 "platform"
colX_2499 = ((V)R.Arr());
#line 1185 "platform"
xx_2500 = ((V)0);
#line 1185 "platform"
{
V i_2542 = default;
i_2542 = ((V)0);
for (; R.Lt(i_2542, n_2489); R.PostInc(ref i_2542, 1))
{
#line 1185 "platform"
R.CallM(colX_2499, KG.k_push, xx_2500);
#line 1185 "platform"
xx_2500 = R.Add(xx_2500, R.Add(R.GetI(widths_2493, i_2542), gap_2486));
}
}
#line 1186 "platform"
rows_2501 = R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Bx(((V)0)), R.Sp(R.CallM(place_2492, KG.k_map, ((V)R.Fn("", 1, (V _ath4068, V p_2543) => {
return R.Add(R.Get(p_2543, KG.k_r), ((V)1));
}))))));
#line 1186 "platform"
rowH_2502 = R.CallM(R.New(GL.c_Array.Get(), rows_2501), KG.k_fill, ((V)0));
#line 1187 "platform"
{
foreach (V _it4069 in R.Iter(place_2492))
{
V p_2544 = default;
p_2544 = _it4069;
{
V w_2545 = default;
V b_2546 = default;
#line 1187 "platform"
w_2545 = ((V)0);
#line 1187 "platform"
{
V k_2547 = default;
k_2547 = ((V)0);
for (; R.Lt(k_2547, R.Get(p_2544, KG.k_span)); R.PostInc(ref k_2547, 1))
{
#line 1187 "platform"
w_2545 = R.Add(w_2545, R.Add(R.GetI(widths_2493, R.Add(R.Get(p_2544, KG.k_col), k_2547)), (R.T(k_2547) ? gap_2486 : ((V)0))));
}
}
#line 1187 "platform"
R.Set(p_2544, KG.k_w, w_2545);
#line 1187 "platform"
b_2546 = R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(p_2544, KG.k_c), ((V)0), ((V)0), w_2545, V.Null, ((V)JsObject.New().P(KG.k_E, R.Call(__edges_208, V.Undef, R.Get(p_2544, KG.k_c), R.Get(R.Get(p_2544, KG.k_c), KG.k__cs), w_2545)).P(KG.k_noAutoMargin, V.False)));
#line 1187 "platform"
R.Set(p_2544, KG.k_h, R.Add(R.Add(R.Get(b_2546, KG.k_bh), R.Get(b_2546, KG.k_mt)), R.Get(b_2546, KG.k_mb)));
#line 1187 "platform"
R.SetI(rowH_2502, R.Get(p_2544, KG.k_r), R.CallM(GL.c_Math.Get(), KG.k_max, R.GetI(rowH_2502, R.Get(p_2544, KG.k_r)), R.Get(p_2544, KG.k_h)));
}
}
}
#line 1189 "platform"
rowY_2503 = ((V)R.Arr());
#line 1189 "platform"
yy_2504 = ((V)0);
#line 1189 "platform"
{
V i_2548 = default;
i_2548 = ((V)0);
for (; R.Lt(i_2548, rows_2501); R.PostInc(ref i_2548, 1))
{
#line 1189 "platform"
R.CallM(rowY_2503, KG.k_push, yy_2504);
#line 1189 "platform"
yy_2504 = R.Add(yy_2504, R.Add(R.GetI(rowH_2502, i_2548), (R.Lt(i_2548, R.Sub(rows_2501, ((V)1))) ? rg_2487 : ((V)0))));
}
}
#line 1190 "platform"
ai_2505 = (R.T(_t4070 = R.Get(cs_2479, KG.k300_align_u2ditems)) ? _t4070 : ((V)"normal"));
#line 1191 "platform"
{
foreach (V _it4071 in R.Iter(place_2492))
{
V p_2549 = default;
p_2549 = _it4071;
{
V c_2550 = default;
V ccs_2551 = default;
V E_2552 = default;
V as_2553 = default;
V hasH_2554 = default;
V b_2555 = default;
V oy_2556 = default;
V fh_2557 = default;
V ox_2558 = default;
V ji_2559 = default;
#line 1191 "platform"
c_2550 = R.Get(p_2549, KG.k_c);
#line 1191 "platform"
ccs_2551 = R.Get(c_2550, KG.k__cs);
#line 1191 "platform"
E_2552 = R.Call(__edges_208, V.Undef, c_2550, ccs_2551, R.Get(p_2549, KG.k_w));
#line 1191 "platform"
as_2553 = R.Get(ccs_2551, KG.k299_align_u2dself);
#line 1191 "platform"
if ((!R.T(as_2553) || R.SEq(as_2553, ((V)"auto"))))
{
#line 1191 "platform"
as_2553 = ai_2505;
}
#line 1191 "platform"
if (R.SEq(as_2553, ((V)"normal")))
{
#line 1191 "platform"
as_2553 = ((V)"stretch");
}
#line 1192 "platform"
hasH_2554 = (R.T(_t4072 = V.Bool(!(R.Call(__specH_211, V.Undef, c_2550, ccs_2551, V.Null, E_2552)).IsNullish)) ? _t4072 : R.Call(__aspect_214, V.Undef, ccs_2551));
#line 1192 "platform"
b_2555 = R.Get(c_2550, KG.k__box);
#line 1193 "platform"
if (((R.SEq(as_2553, ((V)"stretch")) && !R.T(hasH_2554)) && R.Gt(R.CallM(GL.c_Math.Get(), KG.k_abs, R.Sub(R.Add(R.Add(R.Get(b_2555, KG.k_bh), R.Get(b_2555, KG.k_mt)), R.Get(b_2555, KG.k_mb)), R.GetI(rowH_2502, R.Get(p_2549, KG.k_r)))), ((V)(0.01D)))))
{
#line 1193 "platform"
b_2555 = R.CallN(__layoutBlockLevel_219, V.Undef, c_2550, ((V)0), ((V)0), R.Get(p_2549, KG.k_w), V.Null, ((V)JsObject.New().P(KG.k_forceH, R.Sub(R.Sub(R.GetI(rowH_2502, R.Get(p_2549, KG.k_r)), R.Call(__mnum_209, V.Undef, R.Get(E_2552, KG.k_mt))), R.Call(__mnum_209, V.Undef, R.Get(E_2552, KG.k_mb)))).P(KG.k_E, E_2552)));
}
#line 1194 "platform"
oy_2556 = ((V)0);
#line 1194 "platform"
fh_2557 = R.Sub(R.GetI(rowH_2502, R.Get(p_2549, KG.k_r)), R.Add(R.Add(R.Get(b_2555, KG.k_bh), R.Get(b_2555, KG.k_mt)), R.Get(b_2555, KG.k_mb)));
#line 1194 "platform"
if (R.SEq(as_2553, ((V)"center")))
{
#line 1194 "platform"
oy_2556 = R.Div(fh_2557, ((V)2));
}
else
{
#line 1194 "platform"
if ((R.SEq(as_2553, ((V)"end")) || R.SEq(as_2553, ((V)"flex-end"))))
{
#line 1194 "platform"
oy_2556 = fh_2557;
}
}
#line 1195 "platform"
ox_2558 = ((V)0);
#line 1195 "platform"
ji_2559 = ((R.T(R.Get(ccs_2551, KG.k313_justify_u2dself)) && R.SNe(R.Get(ccs_2551, KG.k313_justify_u2dself), ((V)"auto"))) ? R.Get(ccs_2551, KG.k313_justify_u2dself) : (R.T(_t4073 = R.Get(cs_2479, KG.k314_justify_u2ditem)) ? _t4073 : ((V)"normal")));
#line 1196 "platform"
R.Call(__shiftBox_218, V.Undef, c_2550, R.Sub(R.Add(R.Add(cx_2480, R.GetI(colX_2499, R.Get(p_2549, KG.k_col))), ox_2558), R.Sub(R.Get(b_2555, KG.k_bx), R.Get(b_2555, KG.k_ml))), R.Sub(R.Add(R.Add(cy_2481, R.GetI(rowY_2503, R.Get(p_2549, KG.k_r))), oy_2556), R.Sub(R.Get(b_2555, KG.k_by), R.Get(b_2555, KG.k_mt))));
}
}
}
#line 1197 "platform"
R.Set(box_2484, KG.k_contentBottom, R.Add(cy_2481, yy_2504));
#line 1197 "platform"
R.Set(box_2484, KG.k_contentRight, R.Add(cx_2480, R.CallM(GL.c_Math.Get(), KG.k_max, cw_2482, R.Sub(xx_2500, gap_2486))));
#line 1198 "platform"
return yy_2504;
return V.Undef;
}));
#line 1204 "platform"
__touchPaint_262 = R.Ctor(R.Fn("__touchPaint", 0, (V th4074) => {
#line 1204 "platform"
__paintDirty_254 = V.True;
return V.Undef;
}));
#line 1206 "platform"
__animTime_264 = R.Ctor(R.Fn("__animTime", 0, (V th4075) => {
#line 1206 "platform"
return __nowMs_260;
return V.Undef;
}));
#line 1208 "platform"
__parseTime_265 = R.Ctor(R.Fn("__parseTime", 1, (V th4076, V s_2560) => {
V _t4077 = default;
#line 1208 "platform"
if (!R.T(s_2560))
{
#line 1208 "platform"
return ((V)0);
}
#line 1208 "platform"
s_2560 = R.CallM(s_2560, KG.k_trim);
#line 1208 "platform"
if (R.T(R.CallM(s_2560, KG.k_endsWith, ((V)"ms"))))
{
#line 1208 "platform"
return R.Call(GL.c_parseFloat.Get(), V.Undef, s_2560);
}
#line 1208 "platform"
if (R.T(R.CallM(s_2560, KG.k_endsWith, ((V)"s"))))
{
#line 1208 "platform"
return R.Mul(R.Call(GL.c_parseFloat.Get(), V.Undef, s_2560), ((V)1000));
}
#line 1208 "platform"
return (R.T(_t4077 = R.Call(GL.c_parseFloat.Get(), V.Undef, s_2560)) ? _t4077 : ((V)0));
return V.Undef;
}));
#line 1209 "platform"
__parseAnim_266 = R.Ctor(R.Fn("__parseAnim", 1, (V th4078, V v_2561) => {
V out_2562 = default;
#line 1209 "platform"
out_2562 = ((V)R.Arr());
#line 1209 "platform"
{
foreach (V _it4079 in R.Iter(R.Call(__splitTop_148, V.Undef, v_2561, ((V)","))))
{
V part_2563 = default;
part_2563 = _it4079;
{
V t_2564 = default;
V a_2565 = default;
V times_2566 = default;
#line 1209 "platform"
t_2564 = R.Call(__splitTop_148, V.Undef, part_2563, ((V)" "));
#line 1209 "platform"
a_2565 = ((V)JsObject.New().P(KG.k_name, V.Null).P(KG.k_dur, ((V)0)).P(KG.k_delay, ((V)0)).P(KG.k_iter, ((V)1)).P(KG.k_ease, ((V)"ease")).P(KG.k_fill, ((V)"none")).P(KG.k_dir, ((V)"normal")));
#line 1209 "platform"
times_2566 = ((V)0);
#line 1209 "platform"
{
foreach (V _it4080 in R.Iter(t_2564))
{
V x_2567 = default;
x_2567 = _it4080;
{
#line 1209 "platform"
if (R.T(R.CallM(((V)R.Re("^-?[\\d.]+m?s$", "")), KG.k_test, x_2567)))
{
#line 1209 "platform"
if (R.SEq(times_2566, ((V)0)))
{
#line 1209 "platform"
R.Set(a_2565, KG.k_dur, R.Call(__parseTime_265, V.Undef, x_2567));
}
else
{
#line 1209 "platform"
R.Set(a_2565, KG.k_delay, R.Call(__parseTime_265, V.Undef, x_2567));
}
#line 1209 "platform"
R.PostInc(ref times_2566, 1);
}
else
{
#line 1209 "platform"
if (R.SEq(x_2567, ((V)"infinite")))
{
#line 1209 "platform"
R.Set(a_2565, KG.k_iter, ((V)double.PositiveInfinity));
}
else
{
#line 1209 "platform"
if (R.T(R.CallM(((V)R.Re("^[\\d.]+$", "")), KG.k_test, x_2567)))
{
#line 1209 "platform"
R.Set(a_2565, KG.k_iter, R.Call(GL.c_parseFloat.Get(), V.Undef, x_2567));
}
else
{
#line 1209 "platform"
if ((R.T(R.CallM(((V)R.Re("^(ease|linear|ease-in|ease-out|ease-in-out|step-start|step-end)$", "")), KG.k_test, x_2567)) || R.T(R.CallM(((V)R.Re("^(cubic-bezier|steps)\\(", "")), KG.k_test, x_2567))))
{
#line 1209 "platform"
R.Set(a_2565, KG.k_ease, x_2567);
}
else
{
#line 1209 "platform"
if (R.T(R.CallM(((V)R.Re("^(forwards|backwards|both|none)$", "")), KG.k_test, x_2567)))
{
#line 1209 "platform"
R.Set(a_2565, KG.k_fill, x_2567);
}
else
{
#line 1209 "platform"
if (R.T(R.CallM(((V)R.Re("^(normal|reverse|alternate|alternate-reverse)$", "")), KG.k_test, x_2567)))
{
#line 1209 "platform"
R.Set(a_2565, KG.k_dir, x_2567);
}
else
{
#line 1209 "platform"
if ((R.SNe(x_2567, ((V)"running")) && R.SNe(x_2567, ((V)"paused"))))
{
#line 1209 "platform"
R.Set(a_2565, KG.k_name, x_2567);
}
}
}
}
}
}
}
}
}
}
#line 1209 "platform"
if (R.T(R.Get(a_2565, KG.k_name)))
{
#line 1209 "platform"
R.CallM(out_2562, KG.k_push, a_2565);
}
}
}
}
#line 1209 "platform"
return out_2562;
return V.Undef;
}));
#line 1210 "platform"
__bez_267 = R.Ctor(R.Fn("__bez", 4, (V th4081, V x1_2568, V y1_2569, V x2_2570, V y2_2571) => {
#line 1210 "platform"
return ((V)R.Fn("", 1, (V _ath4082, V t_2572) => {
V lo_2573 = default;
V hi_2574 = default;
V u_2575 = default;
#line 1210 "platform"
if (R.Le(t_2572, ((V)0)))
{
#line 1210 "platform"
return ((V)0);
}
#line 1210 "platform"
if (R.Ge(t_2572, ((V)1)))
{
#line 1210 "platform"
return ((V)1);
}
#line 1210 "platform"
lo_2573 = ((V)0);
hi_2574 = ((V)1);
u_2575 = t_2572;
#line 1210 "platform"
{
V i_2576 = default;
i_2576 = ((V)0);
for (; R.Lt(i_2576, ((V)30)); R.PostInc(ref i_2576, 1))
{
V x_2577 = default;
#line 1210 "platform"
u_2575 = R.Div(R.Add(lo_2573, hi_2574), ((V)2));
#line 1210 "platform"
x_2577 = R.Add(R.Add(R.Mul(R.Mul(R.Mul(R.Mul(((V)3), R.Sub(((V)1), u_2575)), R.Sub(((V)1), u_2575)), u_2575), x1_2568), R.Mul(R.Mul(R.Mul(R.Mul(((V)3), R.Sub(((V)1), u_2575)), u_2575), u_2575), x2_2570)), R.Mul(R.Mul(u_2575, u_2575), u_2575));
#line 1210 "platform"
if (R.Lt(x_2577, t_2572))
{
#line 1210 "platform"
lo_2573 = u_2575;
}
else
{
#line 1210 "platform"
hi_2574 = u_2575;
}
}
}
#line 1210 "platform"
return R.Add(R.Add(R.Mul(R.Mul(R.Mul(R.Mul(((V)3), R.Sub(((V)1), u_2575)), R.Sub(((V)1), u_2575)), u_2575), y1_2569), R.Mul(R.Mul(R.Mul(R.Mul(((V)3), R.Sub(((V)1), u_2575)), u_2575), u_2575), y2_2571)), R.Mul(R.Mul(u_2575, u_2575), u_2575));
return V.Undef;
}));
return V.Undef;
}));
#line 1212 "platform"
__easeFn_269 = R.Ctor(R.Fn("__easeFn", 1, (V th4083, V e_2579) => {
V m_2580 = default;
V s_2581 = default;
#line 1212 "platform"
if (R.T(R.GetI(__EASE_268, e_2579)))
{
#line 1212 "platform"
return R.GetI(__EASE_268, e_2579);
}
#line 1212 "platform"
m_2580 = R.CallM(((V)R.Re("^cubic-bezier\\(([^)]+)\\)$", "")), KG.k_exec, e_2579);
#line 1212 "platform"
if (R.T(m_2580))
{
V p_2582 = default;
#line 1212 "platform"
p_2582 = R.CallM(R.CallM(R.GetI(m_2580, ((V)1)), KG.k_split, ((V)",")), KG.k_map, GL.c_Number.Get());
#line 1212 "platform"
return R.SetI(__EASE_268, e_2579, R.Call(__bez_267, V.Undef, R.GetI(p_2582, ((V)0)), R.GetI(p_2582, ((V)1)), R.GetI(p_2582, ((V)2)), R.GetI(p_2582, ((V)3))));
}
#line 1212 "platform"
s_2581 = R.CallM(((V)R.Re("^steps\\((\\d+)", "")), KG.k_exec, e_2579);
#line 1212 "platform"
if (R.T(s_2581))
{
V n_2583 = default;
#line 1212 "platform"
n_2583 = R.Pos(R.GetI(s_2581, ((V)1)));
#line 1212 "platform"
return ((V)R.Fn("", 1, (V _ath4084, V t_2584) => {
return R.Div(R.CallM(GL.c_Math.Get(), KG.k_floor, R.Mul(t_2584, n_2583)), n_2583);
}));
}
#line 1212 "platform"
if (R.SEq(e_2579, ((V)"step-start")))
{
#line 1212 "platform"
return ((V)R.Fn("", 1, (V _ath4085, V t_2585) => {
return (R.Gt(t_2585, ((V)0)) ? ((V)1) : ((V)0));
}));
}
#line 1212 "platform"
if (R.SEq(e_2579, ((V)"step-end")))
{
#line 1212 "platform"
return ((V)R.Fn("", 1, (V _ath4086, V t_2586) => {
return (R.Ge(t_2586, ((V)1)) ? ((V)1) : ((V)0));
}));
}
#line 1212 "platform"
return R.Get(__EASE_268, KG.k_ease);
return V.Undef;
}));
#line 1213 "platform"
__animValues_270 = R.Ctor(R.Fn("__animValues", 2, (V th4087, V e_2587, V cs_2588) => {
V _t4089 = default, _t4094 = default, _t4095 = default, _t4096 = default;
V av_2589 = default;
V st_2590 = default;
V now_2591 = default;
V out_2592 = default;
V active_2593 = default;
#line 1213 "platform"
av_2589 = R.Get(cs_2588, KG.k_animation);
#line 1213 "platform"
if ((!R.T(av_2589) || R.SEq(av_2589, ((V)"none"))))
{
#line 1213 "platform"
if (R.T(R.CallM(__animState_263, KG.k_has, e_2587)))
{
#line 1213 "platform"
R.CallM(__animState_263, KG.k_delete, e_2587);
}
#line 1213 "platform"
return V.Null;
}
#line 1214 "platform"
st_2590 = R.CallM(__animState_263, KG.k_get, e_2587);
#line 1214 "platform"
now_2591 = R.Call(__animTime_264, V.Undef);
#line 1214 "platform"
if ((!R.T(st_2590) || R.SNe(R.Get(st_2590, KG.k_key), av_2589)))
{
#line 1214 "platform"
st_2590 = ((V)JsObject.New().P(KG.k_key, av_2589).P(KG.k_start, now_2591).P(KG.k_list, R.Call(__parseAnim_266, V.Undef, av_2589)));
#line 1214 "platform"
R.CallM(__animState_263, KG.k_set, e_2587, st_2590);
}
#line 1215 "platform"
out_2592 = ((V)JsObject.New());
#line 1215 "platform"
active_2593 = V.False;
#line 1216 "platform"
{
foreach (V _it4088 in R.Iter(R.Get(st_2590, KG.k_list)))
{
V a_2594 = default;
a_2594 = _it4088;
{
V kf_2595 = default;
V t_2596 = default;
V it_2597 = default;
V p_2598 = default;
V props_2599 = default;
#line 1216 "platform"
kf_2595 = R.GetI(__keyframes_165, R.Get(a_2594, KG.k_name));
#line 1216 "platform"
if ((!R.T(kf_2595) || !R.Gt(R.Get(a_2594, KG.k_dur), ((V)0))))
{
#line 1216 "platform"
continue;
}
#line 1216 "platform"
t_2596 = R.Div(R.Sub(R.Sub(now_2591, R.Get(st_2590, KG.k_start)), R.Get(a_2594, KG.k_delay)), R.Get(a_2594, KG.k_dur));
#line 1216 "platform"
if (R.Lt(t_2596, ((V)0)))
{
#line 1216 "platform"
if ((R.SNe(R.Get(a_2594, KG.k_fill), ((V)"backwards")) && R.SNe(R.Get(a_2594, KG.k_fill), ((V)"both"))))
{
#line 1216 "platform"
continue;
}
#line 1216 "platform"
t_2596 = ((V)0);
}
#line 1217 "platform"
it_2597 = R.CallM(GL.c_Math.Get(), KG.k_floor, t_2596);
#line 1217 "platform"
if (R.Ge(t_2596, R.Get(a_2594, KG.k_iter)))
{
#line 1217 "platform"
if ((R.SNe(R.Get(a_2594, KG.k_fill), ((V)"forwards")) && R.SNe(R.Get(a_2594, KG.k_fill), ((V)"both"))))
{
#line 1217 "platform"
continue;
}
#line 1217 "platform"
t_2596 = R.Get(a_2594, KG.k_iter);
#line 1217 "platform"
it_2597 = R.Sub(R.CallM(GL.c_Math.Get(), KG.k_ceil, R.Get(a_2594, KG.k_iter)), ((V)1));
}
else
{
#line 1217 "platform"
active_2593 = V.True;
}
#line 1218 "platform"
p_2598 = R.Sub(t_2596, it_2597);
#line 1218 "platform"
if (R.Ge(t_2596, R.Get(a_2594, KG.k_iter)))
{
#line 1218 "platform"
p_2598 = (R.T(_t4089 = R.Sub(R.Get(a_2594, KG.k_iter), it_2597)) ? _t4089 : ((V)1));
}
#line 1218 "platform"
if (((R.SEq(R.Get(a_2594, KG.k_dir), ((V)"reverse")) || (R.SEq(R.Get(a_2594, KG.k_dir), ((V)"alternate")) && R.T(R.Mod(it_2597, ((V)2))))) || (R.SEq(R.Get(a_2594, KG.k_dir), ((V)"alternate-reverse")) && !R.T(R.Mod(it_2597, ((V)2))))))
{
#line 1218 "platform"
p_2598 = R.Sub(((V)1), p_2598);
}
#line 1219 "platform"
props_2599 = ((V)JsObject.New());
#line 1219 "platform"
{
foreach (V _it4090 in R.Iter(kf_2595))
{
V f_2600 = default;
f_2600 = _it4090;
{
#line 1219 "platform"
{
foreach (V _it4091 in R.Iter(R.Get(f_2600, KG.k_offs)))
{
V off_2601 = default;
off_2601 = _it4091;
{
#line 1219 "platform"
{
foreach (V _it4092 in R.Iter(R.Get(f_2600, KG.k_ds)))
{
V k_2602 = default;
V v_2603 = default;
var _a4093 = R.ToArr(_it4092);
_t4094 = _a4093.At(0);
k_2602 = _t4094;
_t4095 = _a4093.At(1);
v_2603 = _t4095;
{
#line 1219 "platform"
R.CallM((R.T(_t4096 = R.GetI(props_2599, k_2602)) ? _t4096 : R.SetI(props_2599, k_2602, ((V)R.Arr()))), KG.k_push, ((V)JsObject.New().P(KG.k_off, off_2601).P(KG.k_v, v_2603)));
}
}
}
}
}
}
}
}
}
#line 1220 "platform"
{
foreach (V _it4097 in R.ForIn(props_2599))
{
V k_2604 = default;
k_2604 = _it4097;
{
V fr_2605 = default;
V base_2606 = default;
V i_2607 = default;
V A_2608 = default;
V B_2609 = default;
V loc_2610 = default;
V ep_2611 = default;
#line 1220 "platform"
fr_2605 = R.CallM(R.GetI(props_2599, k_2604), KG.k_sort, ((V)R.Fn("", 2, (V _ath4098, V x_2612, V y_2613) => {
return R.Sub(R.Get(x_2612, KG.k_off), R.Get(y_2613, KG.k_off));
})));
#line 1220 "platform"
base_2606 = (R.SEq(k_2604, ((V)"opacity")) ? R.Get(cs_2588, KG.k_opacity) : (R.SEq(k_2604, ((V)"transform")) ? R.Get(cs_2588, KG.k_transform) : (R.SEq(k_2604, ((V)"filter")) ? R.Get(cs_2588, KG.k_filter) : R.GetI(cs_2588, k_2604))));
#line 1220 "platform"
if (R.Gt(R.Get(R.GetI(fr_2605, ((V)0)), KG.k_off), ((V)0)))
{
#line 1220 "platform"
R.CallM(fr_2605, KG.k_unshift, ((V)JsObject.New().P(KG.k_off, ((V)0)).P(KG.k_v, base_2606)));
}
#line 1220 "platform"
if (R.Lt(R.Get(R.GetI(fr_2605, R.Sub(R.Get(fr_2605, KG.k_length), ((V)1))), KG.k_off), ((V)1)))
{
#line 1220 "platform"
R.CallM(fr_2605, KG.k_push, ((V)JsObject.New().P(KG.k_off, ((V)1)).P(KG.k_v, base_2606)));
}
#line 1221 "platform"
i_2607 = ((V)0);
#line 1221 "platform"
while ((R.Lt(i_2607, R.Sub(R.Get(fr_2605, KG.k_length), ((V)2))) && R.Gt(p_2598, R.Get(R.GetI(fr_2605, R.Add(i_2607, ((V)1))), KG.k_off))))
{
#line 1221 "platform"
R.PostInc(ref i_2607, 1);
}
#line 1221 "platform"
A_2608 = R.GetI(fr_2605, i_2607);
B_2609 = R.GetI(fr_2605, R.Add(i_2607, ((V)1)));
#line 1221 "platform"
loc_2610 = (R.Gt(R.Get(B_2609, KG.k_off), R.Get(A_2608, KG.k_off)) ? R.Div(R.Sub(p_2598, R.Get(A_2608, KG.k_off)), R.Sub(R.Get(B_2609, KG.k_off), R.Get(A_2608, KG.k_off))) : ((V)0));
#line 1221 "platform"
ep_2611 = R.Call(R.Call(__easeFn_269, V.Undef, R.Get(a_2594, KG.k_ease)), V.Undef, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), loc_2610)));
#line 1221 "platform"
R.SetI(out_2592, k_2604, R.Call(__interp_271, V.Undef, k_2604, R.Get(A_2608, KG.k_v), R.Get(B_2609, KG.k_v), ep_2611));
}
}
}
}
}
}
#line 1222 "platform"
if (R.T(active_2593))
{
#line 1222 "platform"
__anyAnim_259 = V.True;
}
#line 1222 "platform"
return out_2592;
return V.Undef;
}));
#line 1223 "platform"
__interp_271 = R.Ctor(R.Fn("__interp", 4, (V th4099, V k_2614, V a_2615, V b_2616, V t_2617) => {
V _t4111 = default;
V na_2618 = default;
V nb_2619 = default;
#line 1223 "platform"
if (R.SEq(k_2614, ((V)"opacity")))
{
#line 1223 "platform"
return R.Call(GL.c_String.Get(), V.Undef, R.Add(R.Call(GL.c_parseFloat.Get(), V.Undef, a_2615), R.Mul(R.Sub(R.Call(GL.c_parseFloat.Get(), V.Undef, b_2616), R.Call(GL.c_parseFloat.Get(), V.Undef, a_2615)), t_2617)));
}
#line 1224 "platform"
if ((R.SEq(k_2614, ((V)"transform")) || R.SEq(k_2614, ((V)"filter"))))
{
V fa_2620 = default;
V fb_2621 = default;
#line 1224 "platform"
fa_2620 = R.Call(__parseFns_272, V.Undef, a_2615);
fb_2621 = R.Call(__parseFns_272, V.Undef, b_2616);
#line 1224 "platform"
if ((R.SEq(R.Get(fa_2620, KG.k_length), R.Get(fb_2621, KG.k_length)) && R.T(R.CallM(fa_2620, KG.k_every, ((V)R.Fn("", 2, (V _ath4100, V f_2622, V i_2623) => {
return V.Bool(R.SEq(R.Get(f_2622, KG.k_n), R.Get(R.GetI(fb_2621, i_2623), KG.k_n)));
}))))))
{
#line 1224 "platform"
return R.CallM(R.CallM(fa_2620, KG.k_map, ((V)R.Fn("", 2, (V _ath4101, V f_2624, V i_2625) => {
return R.Add(R.Add(R.Add(R.Get(f_2624, KG.k_n), ((V)"(")), R.CallM(R.CallM(R.Get(f_2624, KG.k_a), KG.k_map, ((V)R.Fn("", 2, (V _ath4102, V x_2626, V j_2627) => {
V _t4103 = default, _t4104 = default, _t4105 = default;
V y_2628 = default;
V nx_2629 = default;
V ny_2630 = default;
V u_2631 = default;
#line 1224 "platform"
y_2628 = R.GetI(R.Get(R.GetI(fb_2621, i_2625), KG.k_a), j_2627);
#line 1224 "platform"
nx_2629 = R.Call(GL.c_parseFloat.Get(), V.Undef, x_2626);
ny_2630 = R.Call(GL.c_parseFloat.Get(), V.Undef, y_2628);
#line 1224 "platform"
u_2631 = R.GetI((R.T(_t4103 = (R.T(_t4104 = R.CallM(((V)R.Re("[a-z%]+$", "")), KG.k_exec, x_2626)) ? _t4104 : R.CallM(((V)R.Re("[a-z%]+$", "")), KG.k_exec, (R.T(_t4105 = y_2628) ? _t4105 : ((V)""))))) ? _t4103 : ((V)R.Arr(((V)"")))), ((V)0));
#line 1224 "platform"
return R.Add(R.Add(nx_2629, R.Mul(R.Sub(ny_2630, nx_2629), t_2617)), u_2631);
return V.Undef;
}))), KG.k_join, ((V)","))), ((V)")"));
}))), KG.k_join, ((V)" "));
}
#line 1225 "platform"
if ((R.SEq(R.Get(fa_2620, KG.k_length), ((V)0)) || R.SEq(R.Get(fb_2621, KG.k_length), ((V)0))))
{
V src_2632 = default;
V id_2633 = default;
V z_2634 = default;
V A_2635 = default;
V B_2636 = default;
#line 1225 "platform"
src_2632 = (R.T(R.Get(fa_2620, KG.k_length)) ? fa_2620 : fb_2621);
#line 1225 "platform"
id_2633 = ((V)JsObject.New().P(KG.k_translate, ((V)"0")).P(KG.k_translatex, ((V)"0")).P(KG.k_translatey, ((V)"0")).P(KG.k_scale, ((V)"1")).P(KG.k_scalex, ((V)"1")).P(KG.k_scaley, ((V)"1")).P(KG.k_rotate, ((V)"0deg")).P(KG.k_blur, ((V)"0px")).P(KG.k_brightness, ((V)"1")).P(KG.k_grayscale, ((V)"0")).P(KG.k_opacity, ((V)"1")).P(KG.k_saturate, ((V)"1")).P(KG.k_contrast, ((V)"1")));
#line 1225 "platform"
z_2634 = R.CallM(src_2632, KG.k_map, ((V)R.Fn("", 1, (V _ath4106, V f_2637) => {
return ((V)JsObject.New().P(KG.k_n, R.Get(f_2637, KG.k_n)).P(KG.k_a, R.CallM(R.Get(f_2637, KG.k_a), KG.k_map, ((V)R.Fn("", 0, (V _ath4107) => {
V _t4108 = default;
return (R.T(_t4108 = R.GetI(id_2633, R.CallM(R.Get(f_2637, KG.k_n), KG.k_toLowerCase))) ? _t4108 : ((V)"0"));
})))));
})));
#line 1225 "platform"
A_2635 = (R.T(R.Get(fa_2620, KG.k_length)) ? fa_2620 : z_2634);
B_2636 = (R.T(R.Get(fb_2621, KG.k_length)) ? fb_2621 : z_2634);
#line 1225 "platform"
return R.Call(__interp_271, V.Undef, k_2614, R.CallM(R.CallM(A_2635, KG.k_map, ((V)R.Fn("", 1, (V _ath4109, V f_2638) => {
return R.Add(R.Add(R.Add(R.Get(f_2638, KG.k_n), ((V)"(")), R.CallM(R.Get(f_2638, KG.k_a), KG.k_join, ((V)","))), ((V)")"));
}))), KG.k_join, ((V)" ")), R.CallM(R.CallM(B_2636, KG.k_map, ((V)R.Fn("", 1, (V _ath4110, V f_2639) => {
return R.Add(R.Add(R.Add(R.Get(f_2639, KG.k_n), ((V)"(")), R.CallM(R.Get(f_2639, KG.k_a), KG.k_join, ((V)","))), ((V)")"));
}))), KG.k_join, ((V)" ")), t_2617);
}
#line 1226 "platform"
return (R.Lt(t_2617, ((V)(0.5D))) ? a_2615 : b_2616);
}
#line 1227 "platform"
na_2618 = R.Call(GL.c_parseFloat.Get(), V.Undef, a_2615);
nb_2619 = R.Call(GL.c_parseFloat.Get(), V.Undef, b_2616);
#line 1227 "platform"
if ((!R.T(R.Call(GL.c_isNaN.Get(), V.Undef, na_2618)) && !R.T(R.Call(GL.c_isNaN.Get(), V.Undef, nb_2619))))
{
V u_2640 = default;
#line 1227 "platform"
u_2640 = R.GetI((R.T(_t4111 = R.CallM(((V)R.Re("[a-z%]+$", "")), KG.k_exec, b_2616)) ? _t4111 : ((V)R.Arr(((V)"")))), ((V)0));
#line 1227 "platform"
return R.Add(R.Add(na_2618, R.Mul(R.Sub(nb_2619, na_2618), t_2617)), u_2640);
}
#line 1227 "platform"
return (R.Lt(t_2617, ((V)(0.5D))) ? a_2615 : b_2616);
return V.Undef;
}));
#line 1228 "platform"
__parseFns_272 = R.Ctor(R.Fn("__parseFns", 1, (V th4112, V s_2641) => {
V out_2642 = default;
V re_2643 = default;
V m_2644 = default;
#line 1228 "platform"
out_2642 = ((V)R.Arr());
#line 1228 "platform"
if ((!R.T(s_2641) || R.SEq(s_2641, ((V)"none"))))
{
#line 1228 "platform"
return out_2642;
}
#line 1228 "platform"
re_2643 = ((V)R.Re("([a-zA-Z-]+)\\(([^)]*)\\)", "g"));
#line 1228 "platform"
m_2644 = V.Undef;
#line 1228 "platform"
while (R.T((m_2644 = R.CallM(re_2643, KG.k_exec, s_2641))))
{
#line 1228 "platform"
R.CallM(out_2642, KG.k_push, ((V)JsObject.New().P(KG.k_n, R.GetI(m_2644, ((V)1))).P(KG.k_a, R.CallM(R.CallM(R.GetI(m_2644, ((V)2)), KG.k_split, ((V)R.Re("\\s*,\\s*|\\s+", ""))), KG.k_filter, GL.c_Boolean.Get()))));
}
#line 1228 "platform"
return out_2642;
return V.Undef;
}));
#line 1231 "platform"
__transitionVal_274 = R.Ctor(R.Fn("__transitionVal", 4, (V th4113, V e_2645, V cs_2646, V prop_2647, V cur_2648) => {
V _t4115 = default, _t4119 = default;
V tv_2649 = default;
V dur_2650 = default;
V delay_2651 = default;
V ease_2652 = default;
V match_2653 = default;
V m_2654 = default;
V s_2655 = default;
V now_2656 = default;
V S_2657 = default;
V t_2658 = default;
V v_2659 = default;
#line 1231 "platform"
tv_2649 = R.Get(cs_2646, KG.k_transition);
#line 1231 "platform"
if (((!R.T(tv_2649) || R.SEq(tv_2649, ((V)"none"))) || R.SEq(tv_2649, ((V)"all 0s ease 0s"))))
{
#line 1231 "platform"
return cur_2648;
}
#line 1231 "platform"
dur_2650 = ((V)0);
delay_2651 = ((V)0);
ease_2652 = ((V)"ease");
#line 1231 "platform"
match_2653 = V.False;
#line 1231 "platform"
{
foreach (V _it4114 in R.Iter(R.Call(__splitTop_148, V.Undef, tv_2649, ((V)","))))
{
V part_2660 = default;
part_2660 = _it4114;
{
V t_2661 = default;
V p_2662 = default;
#line 1231 "platform"
t_2661 = R.Call(__splitTop_148, V.Undef, part_2660, ((V)" "));
#line 1231 "platform"
p_2662 = (R.T(_t4115 = R.CallM(t_2661, KG.k_find, ((V)R.Fn("", 1, (V _ath4116, V x_2663) => {
V _t4117 = default;
return (R.T(_t4117 = R.CallM(((V)R.Re("^[a-z-]+$", "")), KG.k_test, x_2663)) ? V.Bool(!R.T(R.CallM(((V)R.Re("^(ease|linear|ease-in|ease-out|ease-in-out)$", "")), KG.k_test, x_2663))) : _t4117);
})))) ? _t4115 : ((V)"all"));
#line 1231 "platform"
if ((R.SEq(p_2662, prop_2647) || R.SEq(p_2662, ((V)"all"))))
{
V ts_2664 = default;
#line 1231 "platform"
match_2653 = V.True;
#line 1231 "platform"
ts_2664 = R.CallM(t_2661, KG.k_filter, ((V)R.Fn("", 1, (V _ath4118, V x_2665) => {
return R.CallM(((V)R.Re("^-?[\\d.]+m?s$", "")), KG.k_test, x_2665);
})));
#line 1231 "platform"
dur_2650 = R.Call(__parseTime_265, V.Undef, R.GetI(ts_2664, ((V)0)));
#line 1231 "platform"
delay_2651 = R.Call(__parseTime_265, V.Undef, R.GetI(ts_2664, ((V)1)));
#line 1231 "platform"
ease_2652 = (R.T(_t4119 = R.CallM(t_2661, KG.k_find, ((V)R.Fn("", 1, (V _ath4120, V x_2666) => {
return R.CallM(((V)R.Re("^(ease|linear|ease-in|ease-out|ease-in-out)$|^cubic-bezier", "")), KG.k_test, x_2666);
})))) ? _t4119 : ((V)"ease"));
}
}
}
}
#line 1232 "platform"
if ((!R.T(match_2653) || !R.Gt(dur_2650, ((V)0))))
{
#line 1232 "platform"
return cur_2648;
}
#line 1232 "platform"
m_2654 = R.CallM(__trState_273, KG.k_get, e_2645);
#line 1232 "platform"
if (!R.T(m_2654))
{
#line 1232 "platform"
m_2654 = ((V)JsObject.New());
#line 1232 "platform"
R.CallM(__trState_273, KG.k_set, e_2645, m_2654);
}
#line 1232 "platform"
s_2655 = R.GetI(m_2654, prop_2647);
#line 1232 "platform"
now_2656 = R.Call(__animTime_264, V.Undef);
#line 1233 "platform"
if (!R.T(s_2655))
{
#line 1233 "platform"
R.SetI(m_2654, prop_2647, ((V)JsObject.New().P(KG.k_from, cur_2648).P(KG.k_to, cur_2648).P(KG.k_start, R.Sub(now_2656, ((V)1000000))).P(KG.k_dur, dur_2650).P(KG.k_delay, delay_2651).P(KG.k_ease, ease_2652).P(KG.k_last, cur_2648)));
#line 1233 "platform"
return cur_2648;
}
#line 1234 "platform"
if (R.SNe(R.Get(s_2655, KG.k_to), cur_2648))
{
V shown_2667 = default;
#line 1234 "platform"
shown_2667 = R.Get(s_2655, KG.k_last);
#line 1234 "platform"
R.SetI(m_2654, prop_2647, ((V)JsObject.New().P(KG.k_from, shown_2667).P(KG.k_to, cur_2648).P(KG.k_start, now_2656).P(KG.k_dur, dur_2650).P(KG.k_delay, delay_2651).P(KG.k_ease, ease_2652).P(KG.k_last, shown_2667)));
}
#line 1235 "platform"
S_2657 = R.GetI(m_2654, prop_2647);
#line 1235 "platform"
t_2658 = R.Div(R.Sub(R.Sub(now_2656, R.Get(S_2657, KG.k_start)), R.Get(S_2657, KG.k_delay)), R.Get(S_2657, KG.k_dur));
#line 1235 "platform"
if (R.Ge(t_2658, ((V)1)))
{
#line 1235 "platform"
R.Set(S_2657, KG.k_last, R.Get(S_2657, KG.k_to));
#line 1235 "platform"
return R.Get(S_2657, KG.k_to);
}
#line 1235 "platform"
if (R.Lt(t_2658, ((V)0)))
{
#line 1235 "platform"
__anyAnim_259 = V.True;
#line 1235 "platform"
R.Set(S_2657, KG.k_last, R.Get(S_2657, KG.k_from));
#line 1235 "platform"
return R.Get(S_2657, KG.k_from);
}
#line 1235 "platform"
__anyAnim_259 = V.True;
#line 1235 "platform"
v_2659 = R.Call(__interp_271, V.Undef, prop_2647, R.Get(S_2657, KG.k_from), R.Get(S_2657, KG.k_to), R.Call(R.Call(__easeFn_269, V.Undef, R.Get(S_2657, KG.k_ease)), V.Undef, t_2658));
#line 1235 "platform"
R.Set(S_2657, KG.k_last, v_2659);
#line 1235 "platform"
return v_2659;
return V.Undef;
}));
#line 1237 "platform"
__rr_275 = R.Ctor(R.Fn("__rr", 1, (V th4121, V b_2668) => {
V _t4123 = default, _t4124 = default, _t4126 = default;
V cs_2669 = default;
V w_2670 = default;
V h_2671 = default;
V r_2672 = default;
V f_2673 = default;
V chk_2674 = default;
#line 1237 "platform"
cs_2669 = R.Get(b_2668, KG.k_cs);
#line 1237 "platform"
w_2670 = R.Get(b_2668, KG.k_bw);
h_2671 = R.Get(b_2668, KG.k_bh);
#line 1237 "platform"
r_2672 = ((V)R.Arr());
#line 1237 "platform"
{
foreach (V _it4122 in R.Iter(((V)R.Arr(((V)"top-left"), ((V)"top-right"), ((V)"bottom-right"), ((V)"bottom-left")))))
{
V c_2675 = default;
c_2675 = _it4122;
{
V v_2676 = default;
V p_2677 = default;
V rx_2678 = default;
V ry_2679 = default;
#line 1237 "platform"
v_2676 = (R.T(_t4123 = R.GetI(cs_2669, R.Add(R.Add(((V)"border-"), c_2675), ((V)"-radius")))) ? _t4123 : ((V)"0"));
#line 1237 "platform"
p_2677 = R.Call(__splitTop_148, V.Undef, v_2676, ((V)" "));
#line 1237 "platform"
rx_2678 = R.Call(__px_195, V.Undef, R.GetI(p_2677, ((V)0)), ((V)JsObject.New().P(KG.k_pct, w_2670).P(KG.k_fs, R.Get(cs_2669, KG.k___fs))));
ry_2679 = R.Call(__px_195, V.Undef, (R.T(_t4124 = R.GetI(p_2677, ((V)1))) ? _t4124 : R.GetI(p_2677, ((V)0))), ((V)JsObject.New().P(KG.k_pct, h_2671).P(KG.k_fs, R.Get(cs_2669, KG.k___fs))));
#line 1237 "platform"
R.CallM(r_2672, KG.k_push, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), rx_2678), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), ry_2679));
}
}
}
#line 1238 "platform"
f_2673 = ((V)1);
#line 1238 "platform"
chk_2674 = ((V)R.Fn("chk", 3, (V _ath4125, V a_2680, V bb_2681, V len_2682) => {
#line 1238 "platform"
if ((R.Gt(R.Add(a_2680, bb_2681), len_2682) && R.Gt(R.Add(a_2680, bb_2681), ((V)0))))
{
#line 1238 "platform"
f_2673 = R.CallM(GL.c_Math.Get(), KG.k_min, f_2673, R.Div(len_2682, R.Add(a_2680, bb_2681)));
}
return V.Undef;
}));
#line 1238 "platform"
R.Call(chk_2674, V.Undef, R.GetI(r_2672, ((V)0)), R.GetI(r_2672, ((V)2)), w_2670);
#line 1238 "platform"
R.Call(chk_2674, V.Undef, R.GetI(r_2672, ((V)4)), R.GetI(r_2672, ((V)6)), w_2670);
#line 1238 "platform"
R.Call(chk_2674, V.Undef, R.GetI(r_2672, ((V)1)), R.GetI(r_2672, ((V)7)), h_2671);
#line 1238 "platform"
R.Call(chk_2674, V.Undef, R.GetI(r_2672, ((V)3)), R.GetI(r_2672, ((V)5)), h_2671);
#line 1238 "platform"
if (R.Lt(f_2673, ((V)1)))
{
#line 1238 "platform"
{
V i_2683 = default;
i_2683 = ((V)0);
for (; R.Lt(i_2683, ((V)8)); R.PostInc(ref i_2683, 1))
{
#line 1238 "platform"
R.SetI(r_2672, _t4126 = i_2683, R.Mul(R.GetI(r_2672, _t4126), f_2673));
}
}
}
#line 1238 "platform"
return r_2672;
return V.Undef;
}));
#line 1239 "platform"
__rrPath_276 = R.Ctor(R.Fn("__rrPath", 6, (V th4127, V c_2684, V x_2685, V y_2686, V w_2687, V h_2688, V r_2689) => {
V _t4129 = default, _t4132 = default, _t4133 = default, _t4134 = default, _t4135 = default, _t4136 = default, _t4137 = default, _t4138 = default, _t4139 = default;
V k_2690 = default;
V tlx_2691 = default;
V tly_2692 = default;
V trx_2693 = default;
V tryy_2694 = default;
V brx_2695 = default;
V bry_2696 = default;
V blx_2697 = default;
V bly_2698 = default;
#line 1239 "platform"
R.CallM(c_2684, KG.k_beginPath);
#line 1239 "platform"
if ((!R.T(r_2689) || R.T(R.CallM(r_2689, KG.k_every, ((V)R.Fn("", 1, (V _ath4128, V v_2699) => {
return V.Bool(R.Le(v_2699, ((V)0)));
}))))))
{
#line 1239 "platform"
R.CallM(c_2684, KG.k_rect, x_2685, y_2686, w_2687, h_2688);
#line 1239 "platform"
return V.Undef;
}
#line 1239 "platform"
w_2687 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), w_2687);
#line 1239 "platform"
h_2688 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), h_2688);
#line 1240 "platform"
k_2690 = ((V)(0.5522847498D));
#line 1240 "platform"
_t4129 = R.CallM(r_2689, KG.k_map, ((V)R.Fn("", 1, (V _ath4130, V v_2700) => {
return R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), v_2700);
})));
var _a4131 = R.ToArr(_t4129);
_t4132 = _a4131.At(0);
tlx_2691 = _t4132;
_t4133 = _a4131.At(1);
tly_2692 = _t4133;
_t4134 = _a4131.At(2);
trx_2693 = _t4134;
_t4135 = _a4131.At(3);
tryy_2694 = _t4135;
_t4136 = _a4131.At(4);
brx_2695 = _t4136;
_t4137 = _a4131.At(5);
bry_2696 = _t4137;
_t4138 = _a4131.At(6);
blx_2697 = _t4138;
_t4139 = _a4131.At(7);
bly_2698 = _t4139;
#line 1241 "platform"
R.CallM(c_2684, KG.k_moveTo, R.Add(x_2685, tlx_2691), y_2686);
#line 1241 "platform"
R.CallM(c_2684, KG.k_lineTo, R.Sub(R.Add(x_2685, w_2687), trx_2693), y_2686);
#line 1241 "platform"
if ((R.Gt(trx_2693, ((V)0)) || R.Gt(tryy_2694, ((V)0))))
{
#line 1241 "platform"
R.CallMN(c_2684, KG.k_bezierCurveTo, R.Add(R.Sub(R.Add(x_2685, w_2687), trx_2693), R.Mul(trx_2693, k_2690)), y_2686, R.Add(x_2685, w_2687), R.Sub(R.Add(y_2686, tryy_2694), R.Mul(tryy_2694, k_2690)), R.Add(x_2685, w_2687), R.Add(y_2686, tryy_2694));
}
#line 1241 "platform"
R.CallM(c_2684, KG.k_lineTo, R.Add(x_2685, w_2687), R.Sub(R.Add(y_2686, h_2688), bry_2696));
#line 1241 "platform"
if ((R.Gt(brx_2695, ((V)0)) || R.Gt(bry_2696, ((V)0))))
{
#line 1241 "platform"
R.CallMN(c_2684, KG.k_bezierCurveTo, R.Add(x_2685, w_2687), R.Add(R.Sub(R.Add(y_2686, h_2688), bry_2696), R.Mul(bry_2696, k_2690)), R.Add(R.Sub(R.Add(x_2685, w_2687), brx_2695), R.Mul(brx_2695, k_2690)), R.Add(y_2686, h_2688), R.Sub(R.Add(x_2685, w_2687), brx_2695), R.Add(y_2686, h_2688));
}
#line 1241 "platform"
R.CallM(c_2684, KG.k_lineTo, R.Add(x_2685, blx_2697), R.Add(y_2686, h_2688));
#line 1241 "platform"
if ((R.Gt(blx_2697, ((V)0)) || R.Gt(bly_2698, ((V)0))))
{
#line 1241 "platform"
R.CallMN(c_2684, KG.k_bezierCurveTo, R.Sub(R.Add(x_2685, blx_2697), R.Mul(blx_2697, k_2690)), R.Add(y_2686, h_2688), x_2685, R.Add(R.Sub(R.Add(y_2686, h_2688), bly_2698), R.Mul(bly_2698, k_2690)), x_2685, R.Sub(R.Add(y_2686, h_2688), bly_2698));
}
#line 1241 "platform"
R.CallM(c_2684, KG.k_lineTo, x_2685, R.Add(y_2686, tly_2692));
#line 1241 "platform"
if ((R.Gt(tlx_2691, ((V)0)) || R.Gt(tly_2692, ((V)0))))
{
#line 1241 "platform"
R.CallMN(c_2684, KG.k_bezierCurveTo, x_2685, R.Sub(R.Add(y_2686, tly_2692), R.Mul(tly_2692, k_2690)), R.Sub(R.Add(x_2685, tlx_2691), R.Mul(tlx_2691, k_2690)), y_2686, R.Add(x_2685, tlx_2691), y_2686);
}
#line 1241 "platform"
R.CallM(c_2684, KG.k_closePath);
return V.Undef;
}));
#line 1242 "platform"
__rrAppend_277 = R.Ctor(R.Fn("__rrAppend", 6, (V th4140, V c_2701, V x_2702, V y_2703, V w_2704, V h_2705, V r_2706) => {
V _t4141 = default, _t4144 = default, _t4145 = default, _t4146 = default, _t4147 = default, _t4148 = default, _t4149 = default, _t4150 = default, _t4151 = default;
V k_2707 = default;
V tlx_2708 = default;
V tly_2709 = default;
V trx_2710 = default;
V tryy_2711 = default;
V brx_2712 = default;
V bry_2713 = default;
V blx_2714 = default;
V bly_2715 = default;
#line 1242 "platform"
k_2707 = ((V)(0.5522847498D));
#line 1242 "platform"
_t4141 = R.CallM(r_2706, KG.k_map, ((V)R.Fn("", 1, (V _ath4142, V v_2716) => {
return R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), v_2716);
})));
var _a4143 = R.ToArr(_t4141);
_t4144 = _a4143.At(0);
tlx_2708 = _t4144;
_t4145 = _a4143.At(1);
tly_2709 = _t4145;
_t4146 = _a4143.At(2);
trx_2710 = _t4146;
_t4147 = _a4143.At(3);
tryy_2711 = _t4147;
_t4148 = _a4143.At(4);
brx_2712 = _t4148;
_t4149 = _a4143.At(5);
bry_2713 = _t4149;
_t4150 = _a4143.At(6);
blx_2714 = _t4150;
_t4151 = _a4143.At(7);
bly_2715 = _t4151;
#line 1242 "platform"
R.CallM(c_2701, KG.k_moveTo, R.Add(x_2702, tlx_2708), y_2703);
#line 1242 "platform"
R.CallM(c_2701, KG.k_lineTo, R.Sub(R.Add(x_2702, w_2704), trx_2710), y_2703);
#line 1242 "platform"
R.CallMN(c_2701, KG.k_bezierCurveTo, R.Add(R.Sub(R.Add(x_2702, w_2704), trx_2710), R.Mul(trx_2710, k_2707)), y_2703, R.Add(x_2702, w_2704), R.Sub(R.Add(y_2703, tryy_2711), R.Mul(tryy_2711, k_2707)), R.Add(x_2702, w_2704), R.Add(y_2703, tryy_2711));
#line 1242 "platform"
R.CallM(c_2701, KG.k_lineTo, R.Add(x_2702, w_2704), R.Sub(R.Add(y_2703, h_2705), bry_2713));
#line 1242 "platform"
R.CallMN(c_2701, KG.k_bezierCurveTo, R.Add(x_2702, w_2704), R.Add(R.Sub(R.Add(y_2703, h_2705), bry_2713), R.Mul(bry_2713, k_2707)), R.Add(R.Sub(R.Add(x_2702, w_2704), brx_2712), R.Mul(brx_2712, k_2707)), R.Add(y_2703, h_2705), R.Sub(R.Add(x_2702, w_2704), brx_2712), R.Add(y_2703, h_2705));
#line 1242 "platform"
R.CallM(c_2701, KG.k_lineTo, R.Add(x_2702, blx_2714), R.Add(y_2703, h_2705));
#line 1242 "platform"
R.CallMN(c_2701, KG.k_bezierCurveTo, R.Sub(R.Add(x_2702, blx_2714), R.Mul(blx_2714, k_2707)), R.Add(y_2703, h_2705), x_2702, R.Add(R.Sub(R.Add(y_2703, h_2705), bly_2715), R.Mul(bly_2715, k_2707)), x_2702, R.Sub(R.Add(y_2703, h_2705), bly_2715));
#line 1242 "platform"
R.CallM(c_2701, KG.k_lineTo, x_2702, R.Add(y_2703, tly_2709));
#line 1242 "platform"
R.CallMN(c_2701, KG.k_bezierCurveTo, x_2702, R.Sub(R.Add(y_2703, tly_2709), R.Mul(tly_2709, k_2707)), R.Sub(R.Add(x_2702, tlx_2708), R.Mul(tlx_2708, k_2707)), y_2703, R.Add(x_2702, tlx_2708), y_2703);
#line 1242 "platform"
R.CallM(c_2701, KG.k_closePath);
return V.Undef;
}));
#line 1243 "platform"
__shrinkR_278 = R.Ctor(R.Fn("__shrinkR", 5, (V th4152, V r_2717, V t_2718, V ri_2719, V b_2720, V l_2721) => {
#line 1243 "platform"
return ((V)R.Arr(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2717, ((V)0)), l_2721)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2717, ((V)1)), t_2718)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2717, ((V)2)), ri_2719)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2717, ((V)3)), t_2718)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2717, ((V)4)), ri_2719)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2717, ((V)5)), b_2720)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2717, ((V)6)), l_2721)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2717, ((V)7)), b_2720))));
return V.Undef;
}));
#line 1244 "platform"
__expandR_279 = R.Ctor(R.Fn("__expandR", 2, (V th4153, V r_2722, V s_2723) => {
#line 1244 "platform"
return R.CallM(r_2722, KG.k_map, ((V)R.Fn("", 1, (V _ath4154, V v_2724) => {
return (R.Gt(v_2724, ((V)0)) ? R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Add(v_2724, s_2723)) : ((V)0));
})));
return V.Undef;
}));
#line 1245 "platform"
__shadows_280 = R.Ctor(R.Fn("__shadows", 1, (V th4155, V v_2725) => {
#line 1245 "platform"
if ((!R.T(v_2725) || R.SEq(v_2725, ((V)"none"))))
{
#line 1245 "platform"
return ((V)R.Arr());
}
#line 1245 "platform"
return R.CallM(R.Call(__splitTop_148, V.Undef, v_2725, ((V)",")), KG.k_map, ((V)R.Fn("", 1, (V _ath4156, V s_2726) => {
V _t4158 = default, _t4159 = default, _t4160 = default, _t4161 = default, _t4162 = default;
V t_2727 = default;
V inset_2728 = default;
V col_2729 = default;
V nums_2730 = default;
#line 1245 "platform"
t_2727 = R.Call(__splitTop_148, V.Undef, s_2726, ((V)" "));
#line 1245 "platform"
inset_2728 = V.False;
col_2729 = V.Null;
#line 1245 "platform"
nums_2730 = ((V)R.Arr());
#line 1245 "platform"
{
foreach (V _it4157 in R.Iter(t_2727))
{
V x_2731 = default;
x_2731 = _it4157;
{
#line 1245 "platform"
if (R.SEq(x_2731, ((V)"inset")))
{
#line 1245 "platform"
inset_2728 = V.True;
}
else
{
#line 1245 "platform"
if ((R.T(R.CallM(((V)R.Re("^-?[\\d.]+(px|em)?$", "")), KG.k_test, x_2731)) || R.SEq(x_2731, ((V)"0"))))
{
#line 1245 "platform"
R.CallM(nums_2730, KG.k_push, x_2731);
}
else
{
#line 1245 "platform"
col_2729 = x_2731;
}
}
}
}
}
#line 1245 "platform"
return ((V)JsObject.New().P(KG.k_inset, inset_2728).P(KG.k_ox, (R.T(_t4158 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(nums_2730, ((V)0)))) ? _t4158 : ((V)0))).P(KG.k_oy, (R.T(_t4159 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(nums_2730, ((V)1)))) ? _t4159 : ((V)0))).P(KG.k_blur, (R.T(_t4160 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(nums_2730, ((V)2)))) ? _t4160 : ((V)0))).P(KG.k_spread, (R.T(_t4161 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(nums_2730, ((V)3)))) ? _t4161 : ((V)0))).P(KG.k_col, (R.T(_t4162 = col_2729) ? _t4162 : ((V)"rgba(0,0,0,1)"))));
return V.Undef;
})));
return V.Undef;
}));
#line 1246 "platform"
__gradStops_281 = R.Ctor(R.Fn("__gradStops", 4, (V th4163, V c_2732, V g_2733, V parts_2734, V len_2735) => {
V stops_2736 = default;
V last_2737 = default;
#line 1246 "platform"
stops_2736 = ((V)R.Arr());
#line 1246 "platform"
{
foreach (V _it4164 in R.Iter(parts_2734))
{
V p_2738 = default;
p_2738 = _it4164;
{
V t_2739 = default;
V col_2740 = default;
V pos_2741 = default;
#line 1246 "platform"
t_2739 = R.Call(__splitTop_148, V.Undef, p_2738, ((V)" "));
#line 1246 "platform"
if (!R.T(R.Get(t_2739, KG.k_length)))
{
#line 1246 "platform"
continue;
}
#line 1246 "platform"
col_2740 = R.GetI(t_2739, ((V)0));
#line 1246 "platform"
pos_2741 = R.CallM(R.CallM(t_2739, KG.k_slice, ((V)1)), KG.k_map, ((V)R.Fn("", 1, (V _ath4165, V x_2742) => {
return (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, x_2742)) ? R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, x_2742), ((V)100)) : R.Div(R.Call(__px_195, V.Undef, x_2742, ((V)JsObject.New().P(KG.k_pct, len_2735).P(KG.k_fs, ((V)16)))), len_2735));
})));
#line 1246 "platform"
if (!R.T(R.Call(__parseColor_38, V.Undef, col_2740)))
{
#line 1246 "platform"
continue;
}
#line 1246 "platform"
if (R.SEq(R.Get(pos_2741, KG.k_length), ((V)0)))
{
#line 1246 "platform"
R.CallM(stops_2736, KG.k_push, ((V)JsObject.New().P(KG.k_col, col_2740).P(KG.k_pos, V.Null)));
}
else
{
#line 1246 "platform"
{
foreach (V _it4166 in R.Iter(pos_2741))
{
V q_2743 = default;
q_2743 = _it4166;
{
#line 1246 "platform"
R.CallM(stops_2736, KG.k_push, ((V)JsObject.New().P(KG.k_col, col_2740).P(KG.k_pos, q_2743)));
}
}
}
}
}
}
}
#line 1247 "platform"
if (!R.T(R.Get(stops_2736, KG.k_length)))
{
#line 1247 "platform"
return V.Undef;
}
#line 1247 "platform"
if ((R.Get(R.GetI(stops_2736, ((V)0)), KG.k_pos)).IsNullish)
{
#line 1247 "platform"
R.Set(R.GetI(stops_2736, ((V)0)), KG.k_pos, ((V)0));
}
#line 1247 "platform"
if ((R.Get(R.GetI(stops_2736, R.Sub(R.Get(stops_2736, KG.k_length), ((V)1))), KG.k_pos)).IsNullish)
{
#line 1247 "platform"
R.Set(R.GetI(stops_2736, R.Sub(R.Get(stops_2736, KG.k_length), ((V)1))), KG.k_pos, ((V)1));
}
#line 1247 "platform"
last_2737 = ((V)0);
#line 1247 "platform"
{
V i_2744 = default;
i_2744 = ((V)0);
for (; R.Lt(i_2744, R.Get(stops_2736, KG.k_length)); R.PostInc(ref i_2744, 1))
{
#line 1247 "platform"
if (!(R.Get(R.GetI(stops_2736, i_2744), KG.k_pos)).IsNullish)
{
#line 1247 "platform"
R.Set(R.GetI(stops_2736, i_2744), KG.k_pos, R.CallM(GL.c_Math.Get(), KG.k_max, last_2737, R.Get(R.GetI(stops_2736, i_2744), KG.k_pos)));
#line 1247 "platform"
last_2737 = R.Get(R.GetI(stops_2736, i_2744), KG.k_pos);
}
else
{
V j_2745 = default;
V a_2746 = default;
V b_2747 = default;
#line 1247 "platform"
j_2745 = i_2744;
#line 1247 "platform"
while ((R.Get(R.GetI(stops_2736, j_2745), KG.k_pos)).IsNullish)
{
#line 1247 "platform"
R.PostInc(ref j_2745, 1);
}
#line 1247 "platform"
a_2746 = R.Get(R.GetI(stops_2736, R.Sub(i_2744, ((V)1))), KG.k_pos);
b_2747 = R.Get(R.GetI(stops_2736, j_2745), KG.k_pos);
#line 1247 "platform"
{
V k_2748 = default;
k_2748 = i_2744;
for (; R.Lt(k_2748, j_2745); R.PostInc(ref k_2748, 1))
{
#line 1247 "platform"
R.Set(R.GetI(stops_2736, k_2748), KG.k_pos, R.Add(a_2746, R.Div(R.Mul(R.Sub(b_2747, a_2746), R.Add(R.Sub(k_2748, i_2744), ((V)1))), R.Add(R.Sub(j_2745, i_2744), ((V)1)))));
}
}
#line 1247 "platform"
i_2744 = R.Sub(j_2745, ((V)1));
}
}
}
#line 1248 "platform"
{
foreach (V _it4167 in R.Iter(stops_2736))
{
V s_2749 = default;
s_2749 = _it4167;
{
#line 1248 "platform"
R.CallM(g_2733, KG.k_addColorStop, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), R.Get(s_2749, KG.k_pos))), R.Get(s_2749, KG.k_col));
}
}
}
return V.Undef;
}));
#line 1249 "platform"
__paintGradient_282 = R.Ctor(R.Fn("__paintGradient", 6, (V th4168, V c_2750, V img_2751, V x_2752, V y_2753, V w_2754, V h_2755) => {
V _t4171 = default;
V m_2756 = default;
V kind_2757 = default;
V parts_2758 = default;
V g_2759 = default;
#line 1249 "platform"
m_2756 = R.CallM(((V)R.Re("^(repeating-)?(linear|radial|conic)-gradient\\((.*)\\)$", "s")), KG.k_exec, R.CallM(img_2751, KG.k_trim));
#line 1249 "platform"
if (!R.T(m_2756))
{
#line 1249 "platform"
return V.Undef;
}
#line 1249 "platform"
kind_2757 = R.GetI(m_2756, ((V)2));
#line 1249 "platform"
parts_2758 = R.Call(__splitTop_148, V.Undef, R.GetI(m_2756, ((V)3)), ((V)","));
#line 1249 "platform"
g_2759 = V.Undef;
#line 1250 "platform"
if (R.SEq(kind_2757, ((V)"linear")))
{
V ang_2760 = default;
V f_2761 = default;
V sx_2762 = default;
V sy_2763 = default;
V L_2764 = default;
V cx_2765 = default;
V cy_2766 = default;
#line 1250 "platform"
ang_2760 = R.Get(GL.c_Math.Get(), KG.k_PI);
#line 1250 "platform"
f_2761 = R.CallM(R.GetI(parts_2758, ((V)0)), KG.k_trim);
#line 1250 "platform"
if (R.T(R.CallM(((V)R.Re("^-?[\\d.]+(deg|rad|turn|grad)$", "")), KG.k_test, f_2761)))
{
V n_2767 = default;
#line 1250 "platform"
n_2767 = R.Call(GL.c_parseFloat.Get(), V.Undef, f_2761);
#line 1250 "platform"
ang_2760 = (R.T(R.CallM(f_2761, KG.k_endsWith, ((V)"rad"))) ? n_2767 : (R.T(R.CallM(f_2761, KG.k_endsWith, ((V)"turn"))) ? R.Mul(R.Mul(n_2767, ((V)2)), R.Get(GL.c_Math.Get(), KG.k_PI)) : (R.T(R.CallM(f_2761, KG.k_endsWith, ((V)"grad"))) ? R.Div(R.Mul(n_2767, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)200)) : R.Div(R.Mul(n_2767, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180)))));
#line 1250 "platform"
R.CallM(parts_2758, KG.k_shift);
}
else
{
#line 1250 "platform"
if (R.T(R.CallM(f_2761, KG.k_startsWith, ((V)"to "))))
{
V d_2768 = default;
V has_2769 = default;
#line 1250 "platform"
d_2768 = R.CallM(R.CallM(R.CallM(f_2761, KG.k_slice, ((V)3)), KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")));
#line 1250 "platform"
has_2769 = ((V)R.Fn("has", 1, (V _ath4169, V s_2770) => {
return V.Bool(R.Ge(R.CallM(d_2768, KG.k_indexOf, s_2770), ((V)0)));
}));
#line 1250 "platform"
if (R.SEq(R.Get(d_2768, KG.k_length), ((V)1)))
{
#line 1250 "platform"
ang_2760 = R.GetI(((V)JsObject.New().P(KG.k_top, ((V)0)).P(KG.k_right, R.Div(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2))).P(KG.k_bottom, R.Get(GL.c_Math.Get(), KG.k_PI)).P(KG.k_left, R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)(1.5D))))), R.GetI(d_2768, ((V)0)));
}
else
{
V ax_2771 = default;
V ay_2772 = default;
#line 1250 "platform"
ax_2771 = (R.T(R.Call(has_2769, V.Undef, ((V)"right"))) ? ((V)1) : ((V)(-1)));
ay_2772 = (R.T(R.Call(has_2769, V.Undef, ((V)"bottom"))) ? ((V)1) : ((V)(-1)));
#line 1250 "platform"
ang_2760 = R.CallM(GL.c_Math.Get(), KG.k_atan2, R.Mul(ax_2771, h_2755), R.Mul(R.Neg(ay_2772), w_2754));
#line 1250 "platform"
ang_2760 = R.CallM(GL.c_Math.Get(), KG.k_atan2, R.Mul(ax_2771, h_2755), R.Mul(R.Neg(ay_2772), w_2754));
#line 1250 "platform"
ang_2760 = R.CallM(GL.c_Math.Get(), KG.k_atan2, R.Div(ax_2771, w_2754), R.Div(R.Neg(ay_2772), h_2755));
}
#line 1250 "platform"
R.CallM(parts_2758, KG.k_shift);
}
}
#line 1251 "platform"
sx_2762 = R.CallM(GL.c_Math.Get(), KG.k_sin, ang_2760);
sy_2763 = R.Neg(R.CallM(GL.c_Math.Get(), KG.k_cos, ang_2760));
#line 1251 "platform"
L_2764 = R.Add(R.CallM(GL.c_Math.Get(), KG.k_abs, R.Mul(w_2754, R.CallM(GL.c_Math.Get(), KG.k_sin, ang_2760))), R.CallM(GL.c_Math.Get(), KG.k_abs, R.Mul(h_2755, R.CallM(GL.c_Math.Get(), KG.k_cos, ang_2760))));
#line 1251 "platform"
cx_2765 = R.Add(x_2752, R.Div(w_2754, ((V)2)));
cy_2766 = R.Add(y_2753, R.Div(h_2755, ((V)2)));
#line 1251 "platform"
g_2759 = R.CallM(c_2750, KG.k_createLinearGradient, R.Sub(cx_2765, R.Div(R.Mul(sx_2762, L_2764), ((V)2))), R.Sub(cy_2766, R.Div(R.Mul(sy_2763, L_2764), ((V)2))), R.Add(cx_2765, R.Div(R.Mul(sx_2762, L_2764), ((V)2))), R.Add(cy_2766, R.Div(R.Mul(sy_2763, L_2764), ((V)2))));
#line 1251 "platform"
R.Call(__gradStops_281, V.Undef, c_2750, g_2759, parts_2758, L_2764);
#line 1251 "platform"
R.Set(c_2750, KG.k_fillStyle, g_2759);
#line 1251 "platform"
R.CallM(c_2750, KG.k_fillRect, x_2752, y_2753, w_2754, h_2755);
#line 1251 "platform"
return V.Undef;
}
#line 1252 "platform"
if (R.SEq(kind_2757, ((V)"radial")))
{
V shape_2773 = default;
V size_2774 = default;
V px_2775 = default;
V py_2776 = default;
V rx0_2777 = default;
V ry0_2778 = default;
V f_2779 = default;
V cx_2780 = default;
V cy_2781 = default;
V dl_2782 = default;
V dr_2783 = default;
V dt_2784 = default;
V db_2785 = default;
V rx_2786 = default;
V ry_2787 = default;
#line 1252 "platform"
shape_2773 = ((V)"ellipse");
size_2774 = ((V)"farthest-corner");
px_2775 = ((V)(0.5D));
py_2776 = ((V)(0.5D));
#line 1252 "platform"
rx0_2777 = V.Null;
ry0_2778 = V.Null;
#line 1252 "platform"
f_2779 = R.CallM(R.GetI(parts_2758, ((V)0)), KG.k_trim);
#line 1252 "platform"
if (!R.T(R.Call(__parseColor_38, V.Undef, R.GetI(R.Call(__splitTop_148, V.Undef, f_2779, ((V)" ")), ((V)0)))))
{
V at_2788 = default;
V pre_2789 = default;
#line 1252 "platform"
R.CallM(parts_2758, KG.k_shift);
#line 1252 "platform"
at_2788 = R.CallM(f_2779, KG.k_split, ((V)R.Re("\\bat\\b", "")));
#line 1252 "platform"
pre_2789 = R.CallM(R.GetI(at_2788, ((V)0)), KG.k_trim);
#line 1252 "platform"
if (R.T(pre_2789))
{
#line 1252 "platform"
{
foreach (V _it4170 in R.Iter(R.CallM(pre_2789, KG.k_split, ((V)R.Re("\\s+", "")))))
{
V t_2790 = default;
t_2790 = _it4170;
{
#line 1252 "platform"
if ((R.SEq(t_2790, ((V)"circle")) || R.SEq(t_2790, ((V)"ellipse"))))
{
#line 1252 "platform"
shape_2773 = t_2790;
}
else
{
#line 1252 "platform"
if (R.T(R.CallM(((V)R.Re("^(closest|farthest)-(side|corner)$", "")), KG.k_test, t_2790)))
{
#line 1252 "platform"
size_2774 = t_2790;
}
else
{
#line 1252 "platform"
if (R.T(R.CallM(((V)R.Re("^[\\d.]", "")), KG.k_test, t_2790)))
{
#line 1252 "platform"
if ((rx0_2777).IsNullish)
{
#line 1252 "platform"
rx0_2777 = t_2790;
}
else
{
#line 1252 "platform"
ry0_2778 = t_2790;
}
}
}
}
}
}
}
}
#line 1253 "platform"
if (R.T(R.GetI(at_2788, ((V)1))))
{
V p_2791 = default;
V kw_2792 = default;
V v0_2793 = default;
V v1_2794 = default;
V pv_2795 = default;
#line 1253 "platform"
p_2791 = R.CallM(R.CallM(R.GetI(at_2788, ((V)1)), KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")));
#line 1253 "platform"
kw_2792 = ((V)JsObject.New().P(KG.k_left, ((V)0)).P(KG.k_center, ((V)(0.5D))).P(KG.k_right, ((V)1)).P(KG.k_top, ((V)0)).P(KG.k_bottom, ((V)1)));
#line 1253 "platform"
v0_2793 = R.GetI(p_2791, ((V)0));
v1_2794 = (R.T(_t4171 = R.GetI(p_2791, ((V)1))) ? _t4171 : ((V)"center"));
#line 1253 "platform"
pv_2795 = ((V)R.Fn("pv", 2, (V _ath4172, V v_2796, V dim_2797) => {
return (!(R.GetI(kw_2792, v_2796)).IsUndef ? R.GetI(kw_2792, v_2796) : (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, v_2796)) ? R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, v_2796), ((V)100)) : R.Div(R.Call(__px_195, V.Undef, v_2796, ((V)JsObject.New().P(KG.k_pct, dim_2797).P(KG.k_fs, ((V)16)))), dim_2797)));
}));
#line 1253 "platform"
if ((R.SEq(v0_2793, ((V)"top")) || R.SEq(v0_2793, ((V)"bottom"))))
{
#line 1253 "platform"
py_2776 = R.Call(pv_2795, V.Undef, v0_2793, h_2755);
#line 1253 "platform"
px_2775 = R.Call(pv_2795, V.Undef, v1_2794, w_2754);
}
else
{
#line 1253 "platform"
px_2775 = R.Call(pv_2795, V.Undef, v0_2793, w_2754);
#line 1253 "platform"
py_2776 = R.Call(pv_2795, V.Undef, v1_2794, h_2755);
}
}
}
#line 1254 "platform"
cx_2780 = R.Add(x_2752, R.Mul(px_2775, w_2754));
cy_2781 = R.Add(y_2753, R.Mul(py_2776, h_2755));
#line 1254 "platform"
dl_2782 = R.Sub(cx_2780, x_2752);
dr_2783 = R.Sub(R.Add(x_2752, w_2754), cx_2780);
dt_2784 = R.Sub(cy_2781, y_2753);
db_2785 = R.Sub(R.Add(y_2753, h_2755), cy_2781);
#line 1254 "platform"
rx_2786 = V.Undef;
ry_2787 = V.Undef;
#line 1255 "platform"
if (!(rx0_2777).IsNullish)
{
#line 1255 "platform"
rx_2786 = (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, rx0_2777)) ? R.Mul(R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, rx0_2777), ((V)100)), w_2754) : R.Call(GL.c_parseFloat.Get(), V.Undef, rx0_2777));
#line 1255 "platform"
ry_2787 = (!(ry0_2778).IsNullish ? (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, ry0_2778)) ? R.Mul(R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, ry0_2778), ((V)100)), h_2755) : R.Call(GL.c_parseFloat.Get(), V.Undef, ry0_2778)) : rx_2786);
}
else
{
#line 1256 "platform"
if (R.SEq(shape_2773, ((V)"circle")))
{
V cs_2798 = default;
V ss_2799 = default;
#line 1256 "platform"
cs_2798 = ((V)R.Arr(R.CallM(GL.c_Math.Get(), KG.k_hypot, dl_2782, dt_2784), R.CallM(GL.c_Math.Get(), KG.k_hypot, dr_2783, dt_2784), R.CallM(GL.c_Math.Get(), KG.k_hypot, dl_2782, db_2785), R.CallM(GL.c_Math.Get(), KG.k_hypot, dr_2783, db_2785)));
#line 1256 "platform"
ss_2799 = ((V)R.Arr(dl_2782, dr_2783, dt_2784, db_2785));
#line 1256 "platform"
rx_2786 = (ry_2787 = (R.SEq(size_2774, ((V)"closest-side")) ? R.CallMA(GL.c_Math.Get(), KG.k_min, R.ArgsSpread(R.Sp(ss_2799))) : (R.SEq(size_2774, ((V)"farthest-side")) ? R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Sp(ss_2799))) : (R.SEq(size_2774, ((V)"closest-corner")) ? R.CallMA(GL.c_Math.Get(), KG.k_min, R.ArgsSpread(R.Sp(cs_2798))) : R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Sp(cs_2798)))))));
}
else
{
V sx_2800 = default;
V sy_2801 = default;
#line 1257 "platform"
sx_2800 = (R.SEq(R.CallM(size_2774, KG.k_indexOf, ((V)"closest")), ((V)0)) ? R.CallM(GL.c_Math.Get(), KG.k_min, dl_2782, dr_2783) : R.CallM(GL.c_Math.Get(), KG.k_max, dl_2782, dr_2783));
sy_2801 = (R.SEq(R.CallM(size_2774, KG.k_indexOf, ((V)"closest")), ((V)0)) ? R.CallM(GL.c_Math.Get(), KG.k_min, dt_2784, db_2785) : R.CallM(GL.c_Math.Get(), KG.k_max, dt_2784, db_2785));
#line 1257 "platform"
if (R.T(R.CallM(size_2774, KG.k_endsWith, ((V)"side"))))
{
#line 1257 "platform"
rx_2786 = sx_2800;
#line 1257 "platform"
ry_2787 = sy_2801;
}
else
{
#line 1257 "platform"
rx_2786 = R.Mul(sx_2800, R.Get(GL.c_Math.Get(), KG.k_SQRT2));
#line 1257 "platform"
ry_2787 = R.Mul(sy_2801, R.Get(GL.c_Math.Get(), KG.k_SQRT2));
}
}
}
#line 1258 "platform"
rx_2786 = R.CallM(GL.c_Math.Get(), KG.k_max, rx_2786, ((V)(0.01D)));
#line 1258 "platform"
ry_2787 = R.CallM(GL.c_Math.Get(), KG.k_max, ry_2787, ((V)(0.01D)));
#line 1258 "platform"
R.CallM(c_2750, KG.k_save);
#line 1258 "platform"
R.CallM(c_2750, KG.k_translate, cx_2780, cy_2781);
#line 1258 "platform"
R.CallM(c_2750, KG.k_scale, ((V)1), R.Div(ry_2787, rx_2786));
#line 1258 "platform"
g_2759 = R.CallMN(c_2750, KG.k_createRadialGradient, ((V)0), ((V)0), ((V)0), ((V)0), ((V)0), rx_2786);
#line 1258 "platform"
R.Call(__gradStops_281, V.Undef, c_2750, g_2759, parts_2758, rx_2786);
#line 1258 "platform"
R.Set(c_2750, KG.k_fillStyle, g_2759);
#line 1258 "platform"
R.CallM(c_2750, KG.k_fillRect, R.Sub(R.Neg(dl_2782), ((V)1)), R.Div(R.Mul(R.Sub(R.Neg(dt_2784), ((V)1)), rx_2786), ry_2787), R.Add(w_2754, ((V)2)), R.Div(R.Mul(R.Add(h_2755, ((V)2)), rx_2786), ry_2787));
#line 1258 "platform"
R.CallM(c_2750, KG.k_restore);
#line 1258 "platform"
return V.Undef;
}
#line 1259 "platform"
if (R.SEq(kind_2757, ((V)"conic")))
{
V from_2802 = default;
V px_2803 = default;
V py_2804 = default;
V f_2805 = default;
V pp_2806 = default;
#line 1259 "platform"
from_2802 = ((V)0);
px_2803 = ((V)(0.5D));
py_2804 = ((V)(0.5D));
#line 1259 "platform"
f_2805 = R.CallM(R.GetI(parts_2758, ((V)0)), KG.k_trim);
#line 1259 "platform"
if (R.T(R.CallM(((V)R.Re("^(from|at)\\b", "")), KG.k_test, f_2805)))
{
V fm_2807 = default;
V am_2808 = default;
#line 1259 "platform"
R.CallM(parts_2758, KG.k_shift);
#line 1259 "platform"
fm_2807 = R.CallM(((V)R.Re("from\\s+(-?[\\d.]+)(deg|turn|rad)?", "")), KG.k_exec, f_2805);
#line 1259 "platform"
if (R.T(fm_2807))
{
V n_2809 = default;
#line 1259 "platform"
n_2809 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(fm_2807, ((V)1)));
#line 1259 "platform"
from_2802 = (R.SEq(R.GetI(fm_2807, ((V)2)), ((V)"turn")) ? R.Mul(R.Mul(n_2809, ((V)2)), R.Get(GL.c_Math.Get(), KG.k_PI)) : (R.SEq(R.GetI(fm_2807, ((V)2)), ((V)"rad")) ? n_2809 : R.Div(R.Mul(n_2809, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180))));
}
#line 1259 "platform"
am_2808 = R.CallM(((V)R.Re("at\\s+([\\d.]+)%\\s+([\\d.]+)%", "")), KG.k_exec, f_2805);
#line 1259 "platform"
if (R.T(am_2808))
{
#line 1259 "platform"
px_2803 = R.Div(R.Pos(R.GetI(am_2808, ((V)1))), ((V)100));
#line 1259 "platform"
py_2804 = R.Div(R.Pos(R.GetI(am_2808, ((V)2))), ((V)100));
}
}
#line 1260 "platform"
pp_2806 = R.CallM(parts_2758, KG.k_map, ((V)R.Fn("", 1, (V _ath4173, V p_2810) => {
return R.CallM(R.CallM(p_2810, KG.k_replace, ((V)R.Re("(-?[\\d.]+)turn", "g")), ((V)R.Fn("", 2, (V _ath4175, V m_2811, V n_2812) => {
return R.Add(R.Mul(n_2812, ((V)100)), ((V)"%"));
}))), KG.k_replace, ((V)R.Re("(-?[\\d.]+)deg", "g")), ((V)R.Fn("", 2, (V _ath4174, V m_2813, V n_2814) => {
return R.Add(R.Div(n_2814, ((V)(3.6D))), ((V)"%"));
})));
})));
#line 1260 "platform"
g_2759 = R.CallM(c_2750, KG.k_createConicGradient, R.Sub(from_2802, R.Div(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2))), R.Add(x_2752, R.Mul(px_2803, w_2754)), R.Add(y_2753, R.Mul(py_2804, h_2755)));
#line 1260 "platform"
R.Call(__gradStops_281, V.Undef, c_2750, g_2759, pp_2806, ((V)1));
#line 1260 "platform"
R.Set(c_2750, KG.k_fillStyle, g_2759);
#line 1260 "platform"
R.CallM(c_2750, KG.k_fillRect, x_2752, y_2753, w_2754, h_2755);
}
return V.Undef;
}));
#line 1262 "platform"
__renderUI_283 = R.Ctor(R.Fn("__renderUI", 1, (V th4176, V force_2815) => {
V W_2816 = default;
V H_2817 = default;
V dpr_2818 = default;
V pw_2819 = default;
V ph_2820 = default;
V c_2821 = default;
V root_2822 = default;
#line 1262 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 1262 "platform"
if (((!R.T(__paintDirty_254) && !R.T(__anyAnim_259)) && !R.T(force_2815)))
{
#line 1262 "platform"
return V.False;
}
#line 1262 "platform"
__paintDirty_254 = V.False;
#line 1262 "platform"
__anyAnim_259 = V.False;
#line 1263 "platform"
W_2816 = R.Get(window_2, KG.k_innerWidth);
H_2817 = R.Get(window_2, KG.k_innerHeight);
dpr_2818 = __dprUI_261;
#line 1263 "platform"
if (!R.T(__uiCanvas_255))
{
#line 1263 "platform"
__uiCanvas_255 = R.CallM(document_385, KG.k_createElement, ((V)"canvas"));
#line 1263 "platform"
__uiCtx_256 = R.CallM(__uiCanvas_255, KG.k_getContext, ((V)"2d"));
}
#line 1264 "platform"
pw_2819 = R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(W_2816, dpr_2818));
ph_2820 = R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(H_2817, dpr_2818));
#line 1264 "platform"
if ((R.SNe(R.Get(__uiCanvas_255, KG.k_width), pw_2819) || R.SNe(R.Get(__uiCanvas_255, KG.k_height), ph_2820)))
{
#line 1264 "platform"
R.Set(__uiCanvas_255, KG.k_width, pw_2819);
#line 1264 "platform"
R.Set(__uiCanvas_255, KG.k_height, ph_2820);
}
#line 1265 "platform"
c_2821 = __uiCtx_256;
#line 1265 "platform"
R.CallMN(c_2821, KG.k_setTransform, ((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0));
#line 1265 "platform"
R.Set(c_2821, KG.k_globalCompositeOperation, ((V)"copy"));
#line 1265 "platform"
R.Set(c_2821, KG.k_fillStyle, ((V)"rgba(0,0,0,0)"));
#line 1265 "platform"
R.CallM(c_2821, KG.k_fillRect, ((V)0), ((V)0), pw_2819, ph_2820);
#line 1265 "platform"
R.Set(c_2821, KG.k_globalCompositeOperation, ((V)"source-over"));
#line 1265 "platform"
R.CallMN(c_2821, KG.k_setTransform, dpr_2818, ((V)0), ((V)0), dpr_2818, ((V)0), ((V)0));
#line 1266 "platform"
__hitList_257 = ((V)R.Arr());
#line 1266 "platform"
__gameRect_284 = V.Null;
#line 1266 "platform"
root_2822 = R.Get(document_385, KG.k_documentElement);
#line 1266 "platform"
if ((R.T(root_2822) && R.T(R.Get(root_2822, KG.k__box))))
{
#line 1266 "platform"
R.Call(__paintContext_288, V.Undef, c_2821, root_2822, ((V)R.Arr()));
}
#line 1267 "platform"
return V.True;
return V.Undef;
}));
#line 1269 "platform"
__isStacking_285 = R.Ctor(R.Fn("__isStacking", 2, (V th4177, V e_2823, V cs_2824) => {
V pos_2825 = default;
V z_2826 = default;
#line 1269 "platform"
if (R.SEq(e_2823, R.Get(document_385, KG.k_documentElement)))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
pos_2825 = V.Bool(R.SNe(R.Get(cs_2824, KG.k_position), ((V)"static")));
#line 1269 "platform"
z_2826 = R.Get(cs_2824, KG.k376_z_u2dindex);
#line 1269 "platform"
if ((R.T(pos_2825) && R.SNe(z_2826, ((V)"auto"))))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
if (R.Lt(R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(cs_2824, KG.k_opacity)), ((V)1)))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
if ((R.SNe(R.Get(cs_2824, KG.k_transform), ((V)"none")) || R.SNe(R.Get(cs_2824, KG.k_filter), ((V)"none"))))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
if ((R.T(R.Get(cs_2824, KG.k_animation)) && R.SNe(R.Get(cs_2824, KG.k_animation), ((V)"none"))))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
if (((R.T(R.Get(cs_2824, KG.k_transition)) && R.SNe(R.Get(cs_2824, KG.k_transition), ((V)"none"))) && R.T(R.CallM(((V)R.Re("opacity|transform|all", "")), KG.k_test, R.Get(cs_2824, KG.k_transition)))))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
if ((R.T(pos_2825) && R.SEq(R.Get(cs_2824, KG.k_position), ((V)"fixed"))))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
return V.False;
return V.Undef;
}));
#line 1270 "platform"
__zOf_286 = R.Ctor(R.Fn("__zOf", 1, (V th4178, V cs_2827) => {
V _t4179 = default;
V z_2828 = default;
#line 1270 "platform"
z_2828 = R.Get(cs_2827, KG.k376_z_u2dindex);
#line 1270 "platform"
return (R.SEq(z_2828, ((V)"auto")) ? ((V)0) : (R.T(_t4179 = R.Call(GL.c_parseInt.Get(), V.Undef, z_2828, ((V)10))) ? _t4179 : ((V)0)));
return V.Undef;
}));
#line 1271 "platform"
__hidden_287 = R.Ctor(R.Fn("__hidden", 1, (V th4180, V cs_2829) => {
V _t4181 = default;
#line 1271 "platform"
return (R.T(_t4181 = V.Bool(R.SEq(R.Get(cs_2829, KG.k_visibility), ((V)"hidden")))) ? _t4181 : V.Bool(R.SEq(R.Get(cs_2829, KG.k_visibility), ((V)"collapse"))));
return V.Undef;
}));
#line 1273 "platform"
__paintContext_288 = R.Ctor(R.Fn("__paintContext", 3, (V th4182, V c_2830, V e_2831, V chain_2832) => {
V _t4183 = default, _t4184 = default, _t4185 = default, _t4186 = default, _t4187 = default, _t4188 = default, _t4189 = default;
V cs_2833 = default;
V b_2834 = default;
V opacity_2835 = default;
V tf_2836 = default;
V flt_2837 = default;
V av_2838 = default;
V rdx_2839 = default;
V rdy_2840 = default;
V layer_2841 = default;
V neg_2842 = default;
V zero_2843 = default;
V pos_2844 = default;
V own_2845 = default;
V innerChain_2846 = default;
#line 1273 "platform"
cs_2833 = R.Get(e_2831, KG.k__cs);
b_2834 = R.Get(e_2831, KG.k__box);
#line 1273 "platform"
if ((!R.T(b_2834) || R.SEq(R.Get(cs_2833, KG.k_display), ((V)"none"))))
{
#line 1273 "platform"
return V.Undef;
}
#line 1274 "platform"
R.CallM(c_2830, KG.k_save);
#line 1276 "platform"
if (R.SNe(R.Get(cs_2833, KG.k_position), ((V)"fixed")))
{
#line 1276 "platform"
R.Call(__applyChain_289, V.Undef, c_2830, chain_2832);
}
#line 1277 "platform"
opacity_2835 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(cs_2833, KG.k_opacity));
tf_2836 = R.Get(cs_2833, KG.k_transform);
flt_2837 = R.Get(cs_2833, KG.k_filter);
#line 1277 "platform"
av_2838 = R.Call(__animValues_270, V.Undef, e_2831, cs_2833);
#line 1277 "platform"
if (R.T(av_2838))
{
#line 1277 "platform"
if (!(R.Get(av_2838, KG.k_opacity)).IsNullish)
{
#line 1277 "platform"
opacity_2835 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(av_2838, KG.k_opacity));
}
#line 1277 "platform"
if (!(R.Get(av_2838, KG.k_transform)).IsNullish)
{
#line 1277 "platform"
tf_2836 = R.Get(av_2838, KG.k_transform);
}
#line 1277 "platform"
if (!(R.Get(av_2838, KG.k_filter)).IsNullish)
{
#line 1277 "platform"
flt_2837 = R.Get(av_2838, KG.k_filter);
}
}
#line 1278 "platform"
opacity_2835 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(__transitionVal_274, V.Undef, e_2831, cs_2833, ((V)"opacity"), R.Call(GL.c_String.Get(), V.Undef, opacity_2835)));
#line 1278 "platform"
tf_2836 = R.Call(__transitionVal_274, V.Undef, e_2831, cs_2833, ((V)"transform"), tf_2836);
#line 1279 "platform"
if (!R.Gt(opacity_2835, ((V)(0.001D))))
{
#line 1279 "platform"
R.CallM(c_2830, KG.k_restore);
#line 1279 "platform"
return V.Undef;
}
#line 1280 "platform"
rdx_2839 = (R.T(_t4183 = R.Get(b_2834, KG.k__relDx)) ? _t4183 : ((V)0));
rdy_2840 = (R.T(_t4184 = R.Get(b_2834, KG.k__relDy)) ? _t4184 : ((V)0));
#line 1281 "platform"
if ((R.T(tf_2836) && R.SNe(tf_2836, ((V)"none"))))
{
V o_2847 = default;
V ox_2848 = default;
V oy_2849 = default;
#line 1281 "platform"
o_2847 = R.Call(__splitTop_148, V.Undef, (R.T(_t4185 = R.Get(cs_2833, KG.k378_transform_u2dor)) ? _t4185 : ((V)"50% 50%")), ((V)" "));
#line 1281 "platform"
ox_2848 = R.Add(R.Get(b_2834, KG.k_bx), R.Call(__px_195, V.Undef, (R.T(_t4186 = R.GetI(o_2847, ((V)0))) ? _t4186 : ((V)"50%")), ((V)JsObject.New().P(KG.k_pct, R.Get(b_2834, KG.k_bw)).P(KG.k_fs, R.Get(cs_2833, KG.k___fs)))));
oy_2849 = R.Add(R.Get(b_2834, KG.k_by), R.Call(__px_195, V.Undef, (R.T(_t4187 = R.GetI(o_2847, ((V)1))) ? _t4187 : ((V)"50%")), ((V)JsObject.New().P(KG.k_pct, R.Get(b_2834, KG.k_bh)).P(KG.k_fs, R.Get(cs_2833, KG.k___fs)))));
#line 1281 "platform"
R.CallM(c_2830, KG.k_translate, ox_2848, oy_2849);
#line 1281 "platform"
R.Call(__applyTransform_302, V.Undef, c_2830, tf_2836, b_2834);
#line 1281 "platform"
R.CallM(c_2830, KG.k_translate, R.Neg(ox_2848), R.Neg(oy_2849));
}
#line 1282 "platform"
layer_2841 = (R.T(_t4188 = V.Bool(R.Lt(opacity_2835, ((V)1)))) ? _t4188 : (R.T(_t4189 = flt_2837) ? V.Bool(R.SNe(flt_2837, ((V)"none"))) : _t4189));
#line 1282 "platform"
if (R.T(layer_2841))
{
#line 1282 "platform"
R.CallM(c_2830, KG.k__layer, opacity_2835, ((R.T(flt_2837) && R.SNe(flt_2837, ((V)"none"))) ? flt_2837 : ((V)"none")));
}
#line 1284 "platform"
neg_2842 = ((V)R.Arr());
zero_2843 = ((V)R.Arr());
pos_2844 = ((V)R.Arr());
#line 1284 "platform"
R.CallN(__gather_291, V.Undef, e_2831, neg_2842, zero_2843, pos_2844, ((V)R.Arr()), e_2831);
#line 1285 "platform"
R.Call(__paintBox_298, V.Undef, c_2830, e_2831);
#line 1286 "platform"
own_2845 = R.Call(__ownClip_290, V.Undef, c_2830, e_2831);
#line 1287 "platform"
innerChain_2846 = (R.T(own_2845) ? ((V)R.Arr(own_2845)) : ((V)R.Arr()));
#line 1288 "platform"
R.CallM(neg_2842, KG.k_sort, ((V)R.Fn("", 2, (V _ath4190, V a_2850, V b2_2851) => {
return R.Sub(R.Get(a_2850, KG.k_z), R.Get(b2_2851, KG.k_z));
})));
#line 1288 "platform"
{
foreach (V _it4191 in R.Iter(neg_2842))
{
V it_2852 = default;
it_2852 = _it4191;
{
#line 1288 "platform"
R.Call(__paintContext_288, V.Undef, c_2830, R.Get(it_2852, KG.k_el), R.CallM(innerChain_2846, KG.k_concat, R.Get(it_2852, KG.k_chain)));
}
}
}
#line 1289 "platform"
R.Call(__paintFlow_293, V.Undef, c_2830, e_2831, innerChain_2846);
#line 1290 "platform"
{
foreach (V _it4192 in R.Iter(zero_2843))
{
V it_2853 = default;
it_2853 = _it4192;
{
#line 1290 "platform"
R.Call(__paintContext_288, V.Undef, c_2830, R.Get(it_2853, KG.k_el), R.CallM(innerChain_2846, KG.k_concat, R.Get(it_2853, KG.k_chain)));
}
}
}
#line 1291 "platform"
R.CallM(pos_2844, KG.k_sort, ((V)R.Fn("", 2, (V _ath4193, V a_2854, V b2_2855) => {
return R.Sub(R.Get(a_2854, KG.k_z), R.Get(b2_2855, KG.k_z));
})));
#line 1291 "platform"
{
foreach (V _it4194 in R.Iter(pos_2844))
{
V it_2856 = default;
it_2856 = _it4194;
{
#line 1291 "platform"
R.Call(__paintContext_288, V.Undef, c_2830, R.Get(it_2856, KG.k_el), R.CallM(innerChain_2846, KG.k_concat, R.Get(it_2856, KG.k_chain)));
}
}
}
#line 1292 "platform"
if (R.T(layer_2841))
{
#line 1292 "platform"
R.CallM(c_2830, KG.k_restore);
}
#line 1293 "platform"
R.CallM(c_2830, KG.k_restore);
return V.Undef;
}));
#line 1294 "platform"
__applyChain_289 = R.Ctor(R.Fn("__applyChain", 2, (V th4195, V c_2857, V chain_2858) => {
#line 1294 "platform"
{
foreach (V _it4196 in R.Iter(chain_2858))
{
V k_2859 = default;
k_2859 = _it4196;
{
#line 1294 "platform"
if (R.T(R.Get(k_2859, KG.k_clip)))
{
V r_2860 = default;
V m_2861 = default;
V d_2862 = default;
#line 1294 "platform"
r_2860 = R.Get(k_2859, KG.k_clip);
#line 1294 "platform"
R.CallM(c_2857, KG.k_beginPath);
#line 1294 "platform"
if (R.T(R.GetI(r_2860, ((V)4))))
{
#line 1294 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2857, R.GetI(r_2860, ((V)0)), R.GetI(r_2860, ((V)1)), R.GetI(r_2860, ((V)2)), R.GetI(r_2860, ((V)3)), R.GetI(r_2860, ((V)4)));
}
else
{
#line 1294 "platform"
R.CallM(c_2857, KG.k_rect, R.GetI(r_2860, ((V)0)), R.GetI(r_2860, ((V)1)), R.GetI(r_2860, ((V)2)), R.GetI(r_2860, ((V)3)));
}
#line 1294 "platform"
R.CallM(c_2857, KG.k_clip);
#line 1294 "platform"
m_2861 = R.Get(R.Get(c_2857, KG.k__s), KG.k_m);
d_2862 = __dprUI_261;
#line 1294 "platform"
R.CallM(R.Get(R.Get(c_2857, KG.k__s), KG.k_clips), KG.k_push, ((V)JsObject.New().P(KG.k_x, R.GetI(r_2860, ((V)0))).P(KG.k_y, R.GetI(r_2860, ((V)1))).P(KG.k_w, R.GetI(r_2860, ((V)2))).P(KG.k_h, R.GetI(r_2860, ((V)3))).P(KG.k_m, ((V)R.Arr(R.Div(R.GetI(m_2861, ((V)0)), d_2862), R.Div(R.GetI(m_2861, ((V)1)), d_2862), R.Div(R.GetI(m_2861, ((V)2)), d_2862), R.Div(R.GetI(m_2861, ((V)3)), d_2862), R.Div(R.GetI(m_2861, ((V)4)), d_2862), R.Div(R.GetI(m_2861, ((V)5)), d_2862))))));
}
#line 1294 "platform"
if ((R.T(R.Get(k_2859, KG.k_sx)) || R.T(R.Get(k_2859, KG.k_sy))))
{
#line 1294 "platform"
R.CallM(c_2857, KG.k_translate, R.Neg(R.Get(k_2859, KG.k_sx)), R.Neg(R.Get(k_2859, KG.k_sy)));
}
}
}
}
return V.Undef;
}));
#line 1295 "platform"
__ownClip_290 = R.Ctor(R.Fn("__ownClip", 2, (V th4197, V c_2863, V e_2864) => {
V _t4199 = default, _t4200 = default;
V cs_2865 = default;
V b_2866 = default;
V r_2867 = default;
V ir_2868 = default;
V has_2869 = default;
#line 1295 "platform"
cs_2865 = R.Get(e_2864, KG.k__cs);
b_2866 = R.Get(e_2864, KG.k__box);
#line 1295 "platform"
if ((R.SEq(R.Get(cs_2865, KG.k_overflowX), ((V)"visible")) && R.SEq(R.Get(cs_2865, KG.k_overflowY), ((V)"visible"))))
{
#line 1295 "platform"
return V.Null;
}
#line 1295 "platform"
if ((R.SEq(e_2864, R.Get(document_385, KG.k_documentElement)) || R.SEq(e_2864, R.Get(document_385, KG.k_body))))
{
#line 1295 "platform"
return ((V)JsObject.New().P(KG.k_clip, ((V)R.Arr(((V)0), ((V)0), GL.c_innerWidth.Get(), GL.c_innerHeight.Get(), V.Null))).P(KG.k_sx, R.Get(e_2864, KG.k_scrollLeft_)).P(KG.k_sy, R.Get(e_2864, KG.k_scrollTop_)));
}
#line 1296 "platform"
r_2867 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_2865).P(KG.k_bw, R.Get(b_2866, KG.k_bw)).P(KG.k_bh, R.Get(b_2866, KG.k_bh))));
#line 1296 "platform"
ir_2868 = R.Call(__shrinkR_278, V.Undef, r_2867, R.Get(b_2866, KG.k_btw), R.Get(b_2866, KG.k_brw), R.Get(b_2866, KG.k_bbw), R.Get(b_2866, KG.k_blw));
#line 1296 "platform"
has_2869 = R.CallM(ir_2868, KG.k_some, ((V)R.Fn("", 1, (V _ath4198, V v_2870) => {
return V.Bool(R.Gt(v_2870, ((V)0)));
})));
#line 1296 "platform"
return ((V)JsObject.New().P(KG.k_clip, ((V)R.Arr(R.Add(R.Get(b_2866, KG.k_bx), R.Get(b_2866, KG.k_blw)), R.Add(R.Get(b_2866, KG.k_by), R.Get(b_2866, KG.k_btw)), R.Get(b_2866, KG.k_pw), R.Get(b_2866, KG.k_ph), (R.T(has_2869) ? ir_2868 : V.Null)))).P(KG.k_sx, (R.T(_t4199 = R.Get(e_2864, KG.k_scrollLeft_)) ? _t4199 : ((V)0))).P(KG.k_sy, (R.T(_t4200 = R.Get(e_2864, KG.k_scrollTop_)) ? _t4200 : ((V)0))));
return V.Undef;
}));
#line 1297 "platform"
__gather_291 = R.Ctor(R.Fn("__gather", 6, (V th4201, V e_2871, V neg_2872, V zero_2873, V pos_2874, V chain_2875, V root_2876) => {
#line 1297 "platform"
if (R.T(R.Get(e_2871, KG.k__peAbs)))
{
#line 1297 "platform"
{
foreach (V _it4202 in R.Iter(R.Get(e_2871, KG.k__peAbs)))
{
V pe_2877 = default;
pe_2877 = _it4202;
{
#line 1297 "platform"
if (R.T(R.Get(pe_2877, KG.k__box)))
{
#line 1297 "platform"
R.CallM(zero_2873, KG.k_push, ((V)JsObject.New().P(KG.k_el, pe_2877).P(KG.k_z, R.Call(__zOf_286, V.Undef, R.Get(pe_2877, KG.k__cs))).P(KG.k_chain, R.CallM(chain_2875, KG.k_slice))));
}
}
}
}
}
#line 1297 "platform"
{
foreach (V _it4203 in R.Iter(R.Get(e_2871, KG.k_childNodes)))
{
V ch_2878 = default;
ch_2878 = _it4203;
{
V cs_2879 = default;
V own_2880 = default;
#line 1297 "platform"
if (R.SNe(R.Get(ch_2878, KG.k_nodeType), ((V)1)))
{
#line 1297 "platform"
continue;
}
#line 1297 "platform"
cs_2879 = R.Get(ch_2878, KG.k__cs);
#line 1297 "platform"
if (((!R.T(cs_2879) || R.SEq(R.Get(cs_2879, KG.k_display), ((V)"none"))) || !R.T(R.Get(ch_2878, KG.k__box))))
{
#line 1297 "platform"
continue;
}
#line 1298 "platform"
if ((R.SNe(ch_2878, root_2876) && R.T(R.Call(__isStacking_285, V.Undef, ch_2878, cs_2879))))
{
V z_2881 = default;
V it_2882 = default;
#line 1298 "platform"
z_2881 = R.Call(__zOf_286, V.Undef, cs_2879);
#line 1298 "platform"
it_2882 = ((V)JsObject.New().P(KG.k_el, ch_2878).P(KG.k_z, z_2881).P(KG.k_chain, R.CallM(chain_2875, KG.k_slice)));
#line 1298 "platform"
if (R.Lt(z_2881, ((V)0)))
{
#line 1298 "platform"
R.CallM(neg_2872, KG.k_push, it_2882);
}
else
{
#line 1298 "platform"
if (R.Gt(z_2881, ((V)0)))
{
#line 1298 "platform"
R.CallM(pos_2874, KG.k_push, it_2882);
}
else
{
#line 1298 "platform"
R.CallM(zero_2873, KG.k_push, it_2882);
}
}
#line 1298 "platform"
continue;
}
#line 1299 "platform"
if (R.SNe(R.Get(cs_2879, KG.k_position), ((V)"static")))
{
#line 1299 "platform"
R.CallM(zero_2873, KG.k_push, ((V)JsObject.New().P(KG.k_el, ch_2878).P(KG.k_z, ((V)0)).P(KG.k_chain, R.CallM(chain_2875, KG.k_slice)).P(KG.k_pseudo, V.True)));
#line 1299 "platform"
continue;
}
#line 1300 "platform"
own_2880 = R.Call(__ownClipFor_292, V.Undef, ch_2878);
#line 1300 "platform"
R.CallN(__gather_291, V.Undef, ch_2878, neg_2872, zero_2873, pos_2874, (R.T(own_2880) ? R.CallM(chain_2875, KG.k_concat, ((V)R.Arr(own_2880))) : chain_2875), root_2876);
}
}
}
return V.Undef;
}));
#line 1301 "platform"
__ownClipFor_292 = R.Ctor(R.Fn("__ownClipFor", 1, (V th4204, V e_2883) => {
V _t4206 = default, _t4207 = default;
V cs_2884 = default;
V b_2885 = default;
V r_2886 = default;
V ir_2887 = default;
#line 1301 "platform"
cs_2884 = R.Get(e_2883, KG.k__cs);
#line 1301 "platform"
if ((R.SEq(R.Get(cs_2884, KG.k_overflowX), ((V)"visible")) && R.SEq(R.Get(cs_2884, KG.k_overflowY), ((V)"visible"))))
{
#line 1301 "platform"
return V.Null;
}
#line 1301 "platform"
b_2885 = R.Get(e_2883, KG.k__box);
#line 1301 "platform"
r_2886 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_2884).P(KG.k_bw, R.Get(b_2885, KG.k_bw)).P(KG.k_bh, R.Get(b_2885, KG.k_bh))));
#line 1301 "platform"
ir_2887 = R.Call(__shrinkR_278, V.Undef, r_2886, R.Get(b_2885, KG.k_btw), R.Get(b_2885, KG.k_brw), R.Get(b_2885, KG.k_bbw), R.Get(b_2885, KG.k_blw));
#line 1301 "platform"
return ((V)JsObject.New().P(KG.k_clip, ((V)R.Arr(R.Add(R.Get(b_2885, KG.k_bx), R.Get(b_2885, KG.k_blw)), R.Add(R.Get(b_2885, KG.k_by), R.Get(b_2885, KG.k_btw)), R.Get(b_2885, KG.k_pw), R.Get(b_2885, KG.k_ph), (R.T(R.CallM(ir_2887, KG.k_some, ((V)R.Fn("", 1, (V _ath4205, V v_2888) => {
return V.Bool(R.Gt(v_2888, ((V)0)));
})))) ? ir_2887 : V.Null)))).P(KG.k_sx, (R.T(_t4206 = R.Get(e_2883, KG.k_scrollLeft_)) ? _t4206 : ((V)0))).P(KG.k_sy, (R.T(_t4207 = R.Get(e_2883, KG.k_scrollTop_)) ? _t4207 : ((V)0))));
return V.Undef;
}));
#line 1302 "platform"
__paintFlow_293 = R.Ctor(R.Fn("__paintFlow", 3, (V th4208, V c_2889, V e_2890, V chain_2891) => {
V b_2892 = default;
#line 1302 "platform"
b_2892 = R.Get(e_2890, KG.k__box);
#line 1303 "platform"
R.Call(__paintLines_294, V.Undef, c_2889, e_2890, b_2892);
#line 1304 "platform"
{
foreach (V _it4209 in R.Iter(R.Get(e_2890, KG.k_childNodes)))
{
V ch_2893 = default;
ch_2893 = _it4209;
{
V cs_2894 = default;
V own_2895 = default;
#line 1304 "platform"
if (R.SNe(R.Get(ch_2893, KG.k_nodeType), ((V)1)))
{
#line 1304 "platform"
continue;
}
#line 1304 "platform"
cs_2894 = R.Get(ch_2893, KG.k__cs);
#line 1304 "platform"
if (((!R.T(cs_2894) || R.SEq(R.Get(cs_2894, KG.k_display), ((V)"none"))) || !R.T(R.Get(ch_2893, KG.k__box))))
{
#line 1304 "platform"
continue;
}
#line 1304 "platform"
if ((R.T(R.Call(__isStacking_285, V.Undef, ch_2893, cs_2894)) || R.SNe(R.Get(cs_2894, KG.k_position), ((V)"static"))))
{
#line 1304 "platform"
continue;
}
#line 1304 "platform"
if (R.T(R.Get(ch_2893, KG.k__atomic)))
{
#line 1304 "platform"
continue;
}
#line 1305 "platform"
R.Call(__paintBox_298, V.Undef, c_2889, ch_2893);
#line 1305 "platform"
own_2895 = R.Call(__ownClipFor_292, V.Undef, ch_2893);
#line 1305 "platform"
if (R.T(own_2895))
{
#line 1305 "platform"
R.CallM(c_2889, KG.k_save);
#line 1305 "platform"
R.Call(__applyChain_289, V.Undef, c_2889, ((V)R.Arr(own_2895)));
#line 1305 "platform"
R.Call(__paintFlow_293, V.Undef, c_2889, ch_2893, ((V)R.Arr()));
#line 1305 "platform"
R.CallM(c_2889, KG.k_restore);
}
else
{
#line 1305 "platform"
R.Call(__paintFlow_293, V.Undef, c_2889, ch_2893, chain_2891);
}
}
}
}
return V.Undef;
}));
#line 1306 "platform"
__paintLines_294 = R.Ctor(R.Fn("__paintLines", 3, (V th4210, V c_2896, V e_2897, V b_2898) => {
V all_2899 = default;
#line 1306 "platform"
all_2899 = ((V)R.Arr());
#line 1306 "platform"
if (R.T(R.Get(b_2898, KG.k_lines)))
{
#line 1306 "platform"
R.CallM(all_2899, KG.k_push, R.Get(b_2898, KG.k_lines));
}
#line 1306 "platform"
if (R.T(R.Get(b_2898, KG.k_anonLines)))
{
#line 1306 "platform"
R.CallMA(all_2899, KG.k_push, R.ArgsSpread(R.Sp(R.Get(b_2898, KG.k_anonLines))));
}
#line 1306 "platform"
if (!R.T(R.Get(all_2899, KG.k_length)))
{
#line 1306 "platform"
return V.Undef;
}
#line 1307 "platform"
{
foreach (V _it4211 in R.Iter(all_2899))
{
V lines_2900 = default;
lines_2900 = _it4211;
{
#line 1307 "platform"
{
foreach (V _it4212 in R.Iter(lines_2900))
{
V ln_2901 = default;
ln_2901 = _it4212;
{
#line 1307 "platform"
{
foreach (V _it4213 in R.Iter(R.Get(ln_2901, KG.k_frags)))
{
V f_2902 = default;
f_2902 = _it4213;
{
#line 1307 "platform"
if (R.SEq(R.Get(f_2902, KG.k_t), ((V)"ib")))
{
#line 1307 "platform"
R.Call(__paintInlineBox_295, V.Undef, c_2896, f_2902);
}
}
}
}
#line 1308 "platform"
{
foreach (V _it4214 in R.Iter(R.Get(ln_2901, KG.k_frags)))
{
V f_2903 = default;
f_2903 = _it4214;
{
#line 1308 "platform"
if (R.SEq(R.Get(f_2903, KG.k_t), ((V)"tx")))
{
#line 1308 "platform"
if ((R.T(R.Get(f_2903, KG.k_text)) && R.SNe(R.Get(f_2903, KG.k_text), ((V)" "))))
{
#line 1308 "platform"
R.Call(__paintText_296, V.Undef, c_2896, f_2903);
}
#line 1308 "platform"
R.CallN(__hitPush_309, V.Undef, c_2896, R.Get(f_2903, KG.k_el), R.Get(f_2903, KG.k_x), R.Get(ln_2901, KG.k_y), R.Get(f_2903, KG.k_w), R.Get(ln_2901, KG.k_h));
}
else
{
#line 1308 "platform"
if (R.SEq(R.Get(f_2903, KG.k_t), ((V)"atom")))
{
V a_2904 = default;
V cs_2905 = default;
V own_2906 = default;
#line 1308 "platform"
a_2904 = R.Get(f_2903, KG.k_el);
#line 1308 "platform"
cs_2905 = R.Get(a_2904, KG.k__cs);
#line 1308 "platform"
if ((R.T(R.Call(__isStacking_285, V.Undef, a_2904, cs_2905)) || R.SNe(R.Get(cs_2905, KG.k_position), ((V)"static"))))
{
#line 1308 "platform"
continue;
}
#line 1308 "platform"
R.Call(__paintBox_298, V.Undef, c_2896, a_2904);
#line 1308 "platform"
own_2906 = R.Call(__ownClipFor_292, V.Undef, a_2904);
#line 1308 "platform"
if (R.T(own_2906))
{
#line 1308 "platform"
R.CallM(c_2896, KG.k_save);
#line 1308 "platform"
R.Call(__applyChain_289, V.Undef, c_2896, ((V)R.Arr(own_2906)));
#line 1308 "platform"
R.Call(__paintFlow_293, V.Undef, c_2896, a_2904, ((V)R.Arr()));
#line 1308 "platform"
R.CallM(c_2896, KG.k_restore);
}
else
{
#line 1308 "platform"
R.Call(__paintFlow_293, V.Undef, c_2896, a_2904, ((V)R.Arr()));
}
}
}
}
}
}
}
}
}
}
}
}
return V.Undef;
}));
#line 1309 "platform"
__paintInlineBox_295 = R.Ctor(R.Fn("__paintInlineBox", 2, (V th4215, V c_2907, V f_2908) => {
V cs_2909 = default;
V E_2910 = default;
V x_2911 = default;
V y_2912 = default;
V w_2913 = default;
V h_2914 = default;
V r_2915 = default;
V bg_2916 = default;
#line 1309 "platform"
cs_2909 = R.Get(R.Get(f_2908, KG.k_el), KG.k__cs);
#line 1309 "platform"
if (R.T(R.Call(__hidden_287, V.Undef, cs_2909)))
{
#line 1309 "platform"
return V.Undef;
}
#line 1309 "platform"
E_2910 = R.Get(f_2908, KG.k_E);
#line 1309 "platform"
x_2911 = R.Get(f_2908, KG.k_x);
y_2912 = R.Get(f_2908, KG.k_y);
w_2913 = R.Get(f_2908, KG.k_w);
h_2914 = R.Get(f_2908, KG.k_h);
#line 1309 "platform"
r_2915 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_2909).P(KG.k_bw, w_2913).P(KG.k_bh, h_2914)));
#line 1310 "platform"
bg_2916 = R.Call(__parseColor_38, V.Undef, R.Get(cs_2909, KG.k387_background_u2dc));
#line 1310 "platform"
if ((R.T(bg_2916) && R.Gt(R.GetI(bg_2916, ((V)3)), ((V)0))))
{
#line 1310 "platform"
R.Set(c_2907, KG.k_fillStyle, R.Get(cs_2909, KG.k387_background_u2dc));
#line 1310 "platform"
R.CallN(__rrPath_276, V.Undef, c_2907, x_2911, y_2912, w_2913, h_2914, r_2915);
#line 1310 "platform"
R.CallM(c_2907, KG.k_fill);
}
#line 1311 "platform"
if ((R.T(R.Get(cs_2909, KG.k388_background_u2di)) && R.SNe(R.Get(cs_2909, KG.k388_background_u2di), ((V)"none"))))
{
#line 1311 "platform"
R.CallM(c_2907, KG.k_save);
#line 1311 "platform"
R.CallN(__rrPath_276, V.Undef, c_2907, x_2911, y_2912, w_2913, h_2914, r_2915);
#line 1311 "platform"
R.CallM(c_2907, KG.k_clip);
#line 1311 "platform"
{
foreach (V _it4216 in R.Iter(R.CallM(R.Call(__splitTop_148, V.Undef, R.Get(cs_2909, KG.k388_background_u2di), ((V)",")), KG.k_reverse)))
{
V img_2917 = default;
img_2917 = _it4216;
{
#line 1311 "platform"
if (R.SNe(img_2917, ((V)"none")))
{
#line 1311 "platform"
R.CallN(__paintGradient_282, V.Undef, c_2907, img_2917, x_2911, y_2912, w_2913, h_2914);
}
}
}
}
#line 1311 "platform"
R.CallM(c_2907, KG.k_restore);
}
#line 1312 "platform"
if ((((R.T(R.Get(E_2910, KG.k_bt)) || R.T(R.Get(E_2910, KG.k_bb))) || R.T(R.Get(E_2910, KG.k_bl))) || R.T(R.Get(E_2910, KG.k_br))))
{
#line 1312 "platform"
R.CallN(__paintBorders_297, V.Undef, c_2907, cs_2909, x_2911, y_2912, w_2913, h_2914, r_2915, (R.T(R.Get(f_2908, KG.k_first)) ? R.Get(E_2910, KG.k_bl) : ((V)0)), R.Get(E_2910, KG.k_bt), (R.T(R.Get(f_2908, KG.k_last)) ? R.Get(E_2910, KG.k_br) : ((V)0)), R.Get(E_2910, KG.k_bb));
}
#line 1313 "platform"
R.CallN(__hitPush_309, V.Undef, c_2907, R.Get(f_2908, KG.k_el), x_2911, y_2912, w_2913, h_2914);
return V.Undef;
}));
#line 1314 "platform"
__paintText_296 = R.Ctor(R.Fn("__paintText", 2, (V th4217, V c_2918, V f_2919) => {
V _t4218 = default;
V cs_2920 = default;
V sh_2921 = default;
V dpr_2922 = default;
V td_2923 = default;
#line 1314 "platform"
cs_2920 = R.Get(f_2919, KG.k_cs);
#line 1314 "platform"
if (R.T(R.Call(__hidden_287, V.Undef, cs_2920)))
{
#line 1314 "platform"
return V.Undef;
}
#line 1314 "platform"
R.Set(c_2918, KG.k_font, R.Get(f_2919, KG.k_font));
#line 1314 "platform"
R.Set(c_2918, KG.k_textBaseline, ((V)"alphabetic"));
#line 1314 "platform"
R.Set(c_2918, KG.k_textAlign, ((V)"left"));
#line 1314 "platform"
R.CallM(c_2918, KG.k__letterSpacing, (R.T(_t4218 = R.Get(f_2919, KG.k_ls)) ? _t4218 : ((V)0)));
#line 1315 "platform"
sh_2921 = R.Call(__shadows_280, V.Undef, R.Get(cs_2920, KG.k392_text_u2dshadow));
#line 1315 "platform"
dpr_2922 = __dprUI_261;
#line 1316 "platform"
if (R.T(R.Get(sh_2921, KG.k_length)))
{
#line 1316 "platform"
{
V i_2924 = default;
i_2924 = R.Sub(R.Get(sh_2921, KG.k_length), ((V)1));
for (; R.Ge(i_2924, ((V)0)); R.PostInc(ref i_2924, -1))
{
V s_2925 = default;
#line 1316 "platform"
s_2925 = R.GetI(sh_2921, i_2924);
#line 1316 "platform"
R.CallM(c_2918, KG.k_save);
#line 1316 "platform"
R.Set(c_2918, KG.k_shadowColor, R.Get(s_2925, KG.k_col));
#line 1316 "platform"
R.Set(c_2918, KG.k_shadowBlur, R.Mul(R.Get(s_2925, KG.k_blur), dpr_2922));
#line 1316 "platform"
R.Set(c_2918, KG.k_shadowOffsetX, R.Mul(R.Add(R.Get(s_2925, KG.k_ox), ((V)10000)), dpr_2922));
#line 1316 "platform"
R.Set(c_2918, KG.k_shadowOffsetY, R.Mul(R.Get(s_2925, KG.k_oy), dpr_2922));
#line 1316 "platform"
R.Set(c_2918, KG.k_fillStyle, ((V)"#000"));
#line 1316 "platform"
R.CallM(c_2918, KG.k_fillText, R.Get(f_2919, KG.k_text), R.Sub(R.Get(f_2919, KG.k_x), ((V)10000)), R.Get(f_2919, KG.k_y));
#line 1316 "platform"
R.CallM(c_2918, KG.k_restore);
}
}
}
#line 1317 "platform"
R.Set(c_2918, KG.k_fillStyle, R.Get(cs_2920, KG.k_color));
#line 1317 "platform"
R.CallM(c_2918, KG.k_fillText, R.Get(f_2919, KG.k_text), R.Get(f_2919, KG.k_x), R.Get(f_2919, KG.k_y));
#line 1317 "platform"
td_2923 = R.Get(cs_2920, KG.k398_text_u2ddecorat);
#line 1317 "platform"
if ((R.T(td_2923) && R.Ge(R.CallM(td_2923, KG.k_indexOf, ((V)"underline")), ((V)0))))
{
#line 1317 "platform"
R.CallM(c_2918, KG.k_fillRect, R.Get(f_2919, KG.k_x), R.Add(R.Get(f_2919, KG.k_y), ((V)(1.5D))), R.Get(f_2919, KG.k_w), ((V)1));
}
#line 1317 "platform"
if ((R.T(td_2923) && R.Ge(R.CallM(td_2923, KG.k_indexOf, ((V)"line-through")), ((V)0))))
{
#line 1317 "platform"
R.CallM(c_2918, KG.k_fillRect, R.Get(f_2919, KG.k_x), R.Sub(R.Get(f_2919, KG.k_y), R.Mul(R.Get(cs_2920, KG.k___fs), ((V)(0.3D)))), R.Get(f_2919, KG.k_w), ((V)1));
}
#line 1317 "platform"
R.CallM(c_2918, KG.k__letterSpacing, ((V)0));
return V.Undef;
}));
#line 1318 "platform"
__paintBorders_297 = R.Ctor(R.Fn("__paintBorders", 11, (V th4219, V[] args4219) => {
V _t4221 = default, _t4222 = default, _t4223 = default, _t4224 = default;
V c_2926 = default;
V cs_2927 = default;
V x_2928 = default;
V y_2929 = default;
V w_2930 = default;
V h_2931 = default;
V r_2932 = default;
V bl_2933 = default;
V bt_2934 = default;
V br_2935 = default;
V bb_2936 = default;
V cols_2937 = default;
V sty_2938 = default;
V ir_2939 = default;
V same_2940 = default;
V dashed_2941 = default;
V ring_2942 = default;
V inset3d_2943 = default;
V cx_2944 = default;
V cy_2945 = default;
V side_2946 = default;
c_2926 = R.Arg(args4219, 0);
cs_2927 = R.Arg(args4219, 1);
x_2928 = R.Arg(args4219, 2);
y_2929 = R.Arg(args4219, 3);
w_2930 = R.Arg(args4219, 4);
h_2931 = R.Arg(args4219, 5);
r_2932 = R.Arg(args4219, 6);
bl_2933 = R.Arg(args4219, 7);
bt_2934 = R.Arg(args4219, 8);
br_2935 = R.Arg(args4219, 9);
bb_2936 = R.Arg(args4219, 10);
#line 1318 "platform"
cols_2937 = ((V)JsObject.New().P(KG.k_t, R.Get(cs_2927, KG.k399_border_u2dtop_u2dc)).P(KG.k_r, R.Get(cs_2927, KG.k400_border_u2dright)).P(KG.k_b, R.Get(cs_2927, KG.k401_border_u2dbotto)).P(KG.k_l, R.Get(cs_2927, KG.k403_border_u2dleft_u2d)));
#line 1318 "platform"
{
foreach (V _it4220 in R.ForIn(cols_2937))
{
V k_2947 = default;
k_2947 = _it4220;
{
#line 1318 "platform"
if (R.T(R.CallM(((V)R.Re("currentcolor", "i")), KG.k_test, R.GetI(cols_2937, k_2947))))
{
#line 1318 "platform"
R.SetI(cols_2937, k_2947, R.Get(cs_2927, KG.k_color));
}
}
}
}
#line 1319 "platform"
sty_2938 = ((V)JsObject.New().P(KG.k_t, R.Get(cs_2927, KG.k404_border_u2dtop_u2ds)).P(KG.k_r, R.Get(cs_2927, KG.k405_border_u2dright)).P(KG.k_b, R.Get(cs_2927, KG.k406_border_u2dbotto)).P(KG.k_l, R.Get(cs_2927, KG.k407_border_u2dleft_u2d)));
#line 1320 "platform"
ir_2939 = R.Call(__shrinkR_278, V.Undef, r_2932, bt_2934, br_2935, bb_2936, bl_2933);
#line 1320 "platform"
same_2940 = (R.T(_t4221 = (R.T(_t4222 = (R.T(_t4223 = V.Bool(R.SEq(R.Get(cols_2937, KG.k_t), R.Get(cols_2937, KG.k_r)))) ? V.Bool(R.SEq(R.Get(cols_2937, KG.k_r), R.Get(cols_2937, KG.k_b))) : _t4223)) ? V.Bool(R.SEq(R.Get(cols_2937, KG.k_b), R.Get(cols_2937, KG.k_l))) : _t4222)) ? V.Bool(R.SEq(R.Add(R.Add(R.Add(V.Bool(R.Gt(bt_2934, ((V)0))), V.Bool(R.Gt(br_2935, ((V)0)))), V.Bool(R.Gt(bb_2936, ((V)0)))), V.Bool(R.Gt(bl_2933, ((V)0)))), ((V)4))) : _t4221);
#line 1321 "platform"
dashed_2941 = (R.T(_t4224 = V.Bool(R.SEq(R.Get(sty_2938, KG.k_t), ((V)"dashed")))) ? _t4224 : V.Bool(R.SEq(R.Get(sty_2938, KG.k_t), ((V)"dotted"))));
#line 1322 "platform"
if (((((R.T(dashed_2941) && R.T(same_2940)) && R.SEq(bt_2934, br_2935)) && R.SEq(bt_2934, bb_2936)) && R.SEq(bt_2934, bl_2933)))
{
#line 1322 "platform"
R.CallM(c_2926, KG.k_save);
#line 1322 "platform"
R.Set(c_2926, KG.k_strokeStyle, R.Get(cols_2937, KG.k_t));
#line 1322 "platform"
R.Set(c_2926, KG.k_lineWidth, bt_2934);
#line 1322 "platform"
R.CallM(c_2926, KG.k_setLineDash, (R.SEq(R.Get(sty_2938, KG.k_t), ((V)"dotted")) ? ((V)R.Arr(bt_2934, bt_2934)) : ((V)R.Arr(R.Mul(bt_2934, ((V)3)), R.Mul(bt_2934, ((V)3))))));
#line 1322 "platform"
R.CallN(__rrPath_276, V.Undef, c_2926, R.Add(x_2928, R.Div(bt_2934, ((V)2))), R.Add(y_2929, R.Div(bt_2934, ((V)2))), R.Sub(w_2930, bt_2934), R.Sub(h_2931, bt_2934), R.Call(__shrinkR_278, V.Undef, r_2932, R.Div(bt_2934, ((V)2)), R.Div(bt_2934, ((V)2)), R.Div(bt_2934, ((V)2)), R.Div(bt_2934, ((V)2))));
#line 1322 "platform"
R.CallM(c_2926, KG.k_stroke);
#line 1322 "platform"
R.CallM(c_2926, KG.k_restore);
#line 1322 "platform"
return V.Undef;
}
#line 1323 "platform"
ring_2942 = ((V)R.Fn("ring", 0, (V _ath4225) => {
#line 1323 "platform"
R.CallM(c_2926, KG.k_beginPath);
#line 1323 "platform"
if (R.T(R.CallM(r_2932, KG.k_some, ((V)R.Fn("", 1, (V _ath4226, V v_2948) => {
return V.Bool(R.Gt(v_2948, ((V)0)));
})))))
{
#line 1323 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2926, x_2928, y_2929, w_2930, h_2931, r_2932);
#line 1323 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2926, R.Add(x_2928, bl_2933), R.Add(y_2929, bt_2934), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(w_2930, bl_2933), br_2935)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(h_2931, bt_2934), bb_2936)), ir_2939);
}
else
{
#line 1323 "platform"
R.CallM(c_2926, KG.k_rect, x_2928, y_2929, w_2930, h_2931);
#line 1323 "platform"
R.CallM(c_2926, KG.k_rect, R.Add(x_2928, bl_2933), R.Add(y_2929, bt_2934), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(w_2930, bl_2933), br_2935)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(h_2931, bt_2934), bb_2936)));
}
return V.Undef;
}));
#line 1324 "platform"
inset3d_2943 = ((V)R.Fn("inset3d", 1, (V _ath4227, V s_2949) => {
V _t4228 = default, _t4229 = default, _t4230 = default;
return (R.T(_t4228 = (R.T(_t4229 = (R.T(_t4230 = V.Bool(R.SEq(s_2949, ((V)"inset")))) ? _t4230 : V.Bool(R.SEq(s_2949, ((V)"outset"))))) ? _t4229 : V.Bool(R.SEq(s_2949, ((V)"groove"))))) ? _t4228 : V.Bool(R.SEq(s_2949, ((V)"ridge"))));
}));
#line 1325 "platform"
if ((R.T(same_2940) && !R.T(R.Call(inset3d_2943, V.Undef, R.Get(sty_2938, KG.k_t)))))
{
#line 1325 "platform"
R.Set(c_2926, KG.k_fillStyle, R.Get(cols_2937, KG.k_t));
#line 1325 "platform"
R.Call(ring_2942, V.Undef);
#line 1325 "platform"
R.CallM(c_2926, KG.k_fill, ((V)"evenodd"));
#line 1325 "platform"
return V.Undef;
}
#line 1326 "platform"
cx_2944 = R.Add(x_2928, R.Div(w_2930, ((V)2)));
cy_2945 = R.Add(y_2929, R.Div(h_2931, ((V)2)));
#line 1327 "platform"
side_2946 = ((V)R.Fn("side", 5, (V _ath4231, V k_2950, V wd_2951, V poly_2952, V col_2953, V st_2954) => {
V _t4232 = default, _t4233 = default, _t4234 = default;
V cc_2955 = default;
#line 1327 "platform"
if (((R.Le(wd_2951, ((V)0)) || R.SEq(st_2954, ((V)"none"))) || R.SEq(st_2954, ((V)"hidden"))))
{
#line 1327 "platform"
return V.Undef;
}
#line 1327 "platform"
cc_2955 = col_2953;
#line 1327 "platform"
if (R.T(R.Call(inset3d_2943, V.Undef, st_2954)))
{
V p_2956 = default;
V dark_2957 = default;
V f_2958 = default;
#line 1327 "platform"
p_2956 = (R.T(_t4232 = R.Call(__parseColor_38, V.Undef, col_2953)) ? _t4232 : ((V)R.Arr(((V)0), ((V)0), ((V)0), ((V)1))));
#line 1327 "platform"
dark_2957 = V.Bool(R.SEq((R.T(_t4233 = V.Bool(R.SEq(k_2950, ((V)"t")))) ? _t4233 : V.Bool(R.SEq(k_2950, ((V)"l")))), (R.T(_t4234 = V.Bool(R.SEq(st_2954, ((V)"inset")))) ? _t4234 : V.Bool(R.SEq(st_2954, ((V)"groove"))))));
#line 1327 "platform"
f_2958 = (R.T(dark_2957) ? ((V)(0.6D)) : ((V)1));
#line 1327 "platform"
cc_2955 = R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(((V)"rgba("), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(R.GetI(p_2956, ((V)0)), f_2958))), ((V)",")), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(R.GetI(p_2956, ((V)1)), f_2958))), ((V)",")), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(R.GetI(p_2956, ((V)2)), f_2958))), ((V)",")), R.GetI(p_2956, ((V)3))), ((V)")"));
}
#line 1327 "platform"
R.CallM(c_2926, KG.k_save);
#line 1327 "platform"
R.Call(ring_2942, V.Undef);
#line 1327 "platform"
R.CallM(c_2926, KG.k_clip, ((V)"evenodd"));
#line 1327 "platform"
R.CallM(c_2926, KG.k_beginPath);
#line 1327 "platform"
R.CallM(c_2926, KG.k_moveTo, R.GetI(poly_2952, ((V)0)), R.GetI(poly_2952, ((V)1)));
#line 1327 "platform"
{
V i_2959 = default;
i_2959 = ((V)2);
for (; R.Lt(i_2959, R.Get(poly_2952, KG.k_length)); i_2959 = R.Add(i_2959, ((V)2)))
{
#line 1327 "platform"
R.CallM(c_2926, KG.k_lineTo, R.GetI(poly_2952, i_2959), R.GetI(poly_2952, R.Add(i_2959, ((V)1))));
}
}
#line 1327 "platform"
R.CallM(c_2926, KG.k_closePath);
#line 1327 "platform"
R.CallM(c_2926, KG.k_clip);
#line 1327 "platform"
R.Set(c_2926, KG.k_fillStyle, cc_2955);
#line 1327 "platform"
R.CallM(c_2926, KG.k_fillRect, x_2928, y_2929, w_2930, h_2931);
#line 1327 "platform"
R.CallM(c_2926, KG.k_restore);
return V.Undef;
}));
#line 1328 "platform"
R.Call(side_2946, V.Undef, ((V)"t"), bt_2934, ((V)R.Arr(x_2928, y_2929, R.Add(x_2928, w_2930), y_2929, R.Sub(R.Add(x_2928, w_2930), br_2935), R.Add(y_2929, bt_2934), R.Add(x_2928, bl_2933), R.Add(y_2929, bt_2934))), R.Get(cols_2937, KG.k_t), R.Get(sty_2938, KG.k_t));
#line 1329 "platform"
R.Call(side_2946, V.Undef, ((V)"r"), br_2935, ((V)R.Arr(R.Add(x_2928, w_2930), y_2929, R.Add(x_2928, w_2930), R.Add(y_2929, h_2931), R.Sub(R.Add(x_2928, w_2930), br_2935), R.Sub(R.Add(y_2929, h_2931), bb_2936), R.Sub(R.Add(x_2928, w_2930), br_2935), R.Add(y_2929, bt_2934))), R.Get(cols_2937, KG.k_r), R.Get(sty_2938, KG.k_r));
#line 1330 "platform"
R.Call(side_2946, V.Undef, ((V)"b"), bb_2936, ((V)R.Arr(x_2928, R.Add(y_2929, h_2931), R.Add(x_2928, w_2930), R.Add(y_2929, h_2931), R.Sub(R.Add(x_2928, w_2930), br_2935), R.Sub(R.Add(y_2929, h_2931), bb_2936), R.Add(x_2928, bl_2933), R.Sub(R.Add(y_2929, h_2931), bb_2936))), R.Get(cols_2937, KG.k_b), R.Get(sty_2938, KG.k_b));
#line 1331 "platform"
R.Call(side_2946, V.Undef, ((V)"l"), bl_2933, ((V)R.Arr(x_2928, y_2929, x_2928, R.Add(y_2929, h_2931), R.Add(x_2928, bl_2933), R.Sub(R.Add(y_2929, h_2931), bb_2936), R.Add(x_2928, bl_2933), R.Add(y_2929, bt_2934))), R.Get(cols_2937, KG.k_l), R.Get(sty_2938, KG.k_l));
return V.Undef;
}));
#line 1332 "platform"
__paintBox_298 = R.Ctor(R.Fn("__paintBox", 2, (V th4235, V c_2960, V e_2961) => {
V cs_2962 = default;
V b_2963 = default;
V x_2964 = default;
V y_2965 = default;
V w_2966 = default;
V h_2967 = default;
V r_2968 = default;
V dpr_2969 = default;
V shs_2970 = default;
V bgc_2971 = default;
V pc_2972 = default;
V bimg_2973 = default;
#line 1332 "platform"
cs_2962 = R.Get(e_2961, KG.k__cs);
b_2963 = R.Get(e_2961, KG.k__box);
#line 1332 "platform"
if ((!R.T(b_2963) || R.T(R.Get(b_2963, KG.k_inl))))
{
#line 1332 "platform"
return V.Undef;
}
#line 1332 "platform"
x_2964 = R.Get(b_2963, KG.k_bx);
y_2965 = R.Get(b_2963, KG.k_by);
w_2966 = R.Get(b_2963, KG.k_bw);
h_2967 = R.Get(b_2963, KG.k_bh);
#line 1332 "platform"
if (R.SEq(e_2961, __gameCanvasEl_258))
{
#line 1332 "platform"
__gameRect_284 = ((V)R.Arr(x_2964, y_2965, w_2966, h_2967));
#line 1332 "platform"
R.CallM(c_2960, KG.k_clearRect, x_2964, y_2965, w_2966, h_2967);
#line 1332 "platform"
R.CallN(__hitPush_309, V.Undef, c_2960, e_2961, x_2964, y_2965, w_2966, h_2967);
#line 1332 "platform"
return V.Undef;
}
#line 1333 "platform"
if (R.T(R.Call(__hidden_287, V.Undef, cs_2962)))
{
#line 1333 "platform"
if (R.SNe(R.Get(e_2961, KG.k__tag), ((V)"svg")))
{
#line 1333 "platform"
R.Call(__paintReplaced_301, V.Undef, c_2960, e_2961, V.True);
}
#line 1333 "platform"
return V.Undef;
}
#line 1334 "platform"
r_2968 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_2962).P(KG.k_bw, w_2966).P(KG.k_bh, h_2967)));
#line 1334 "platform"
dpr_2969 = __dprUI_261;
#line 1336 "platform"
shs_2970 = R.Call(__shadows_280, V.Undef, R.Get(cs_2962, KG.k413_box_u2dshadow));
#line 1337 "platform"
{
V i_2974 = default;
i_2974 = R.Sub(R.Get(shs_2970, KG.k_length), ((V)1));
for (; R.Ge(i_2974, ((V)0)); R.PostInc(ref i_2974, -1))
{
V s_2975 = default;
V sp_2976 = default;
#line 1337 "platform"
s_2975 = R.GetI(shs_2970, i_2974);
#line 1337 "platform"
if (R.T(R.Get(s_2975, KG.k_inset)))
{
#line 1337 "platform"
continue;
}
#line 1337 "platform"
R.CallM(c_2960, KG.k_save);
#line 1337 "platform"
R.CallM(c_2960, KG.k_beginPath);
#line 1337 "platform"
R.CallM(c_2960, KG.k_rect, ((V)(-100000)), ((V)(-100000)), R.Add(((V)200000), GL.c_innerWidth.Get()), R.Add(((V)200000), GL.c_innerHeight.Get()));
#line 1337 "platform"
if (R.T(R.CallM(r_2968, KG.k_some, ((V)R.Fn("", 1, (V _ath4236, V v_2977) => {
return V.Bool(R.Gt(v_2977, ((V)0)));
})))))
{
#line 1337 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2960, x_2964, y_2965, w_2966, h_2967, r_2968);
}
else
{
#line 1337 "platform"
R.CallM(c_2960, KG.k_rect, x_2964, y_2965, w_2966, h_2967);
}
#line 1337 "platform"
R.CallM(c_2960, KG.k_clip, ((V)"evenodd"));
#line 1338 "platform"
R.Set(c_2960, KG.k_shadowColor, R.Get(s_2975, KG.k_col));
#line 1338 "platform"
R.Set(c_2960, KG.k_shadowBlur, R.Mul(R.Get(s_2975, KG.k_blur), dpr_2969));
#line 1338 "platform"
R.Set(c_2960, KG.k_shadowOffsetX, R.Mul(R.Add(R.Get(s_2975, KG.k_ox), ((V)20000)), dpr_2969));
#line 1338 "platform"
R.Set(c_2960, KG.k_shadowOffsetY, R.Mul(R.Get(s_2975, KG.k_oy), dpr_2969));
#line 1338 "platform"
R.Set(c_2960, KG.k_fillStyle, ((V)"#000"));
#line 1338 "platform"
sp_2976 = R.Get(s_2975, KG.k_spread);
#line 1338 "platform"
R.CallN(__rrPath_276, V.Undef, c_2960, R.Sub(R.Sub(x_2964, sp_2976), ((V)20000)), R.Sub(y_2965, sp_2976), R.Add(w_2966, R.Mul(sp_2976, ((V)2))), R.Add(h_2967, R.Mul(sp_2976, ((V)2))), R.Call(__expandR_279, V.Undef, r_2968, sp_2976));
#line 1338 "platform"
R.CallM(c_2960, KG.k_fill);
#line 1338 "platform"
R.CallM(c_2960, KG.k_restore);
}
}
#line 1340 "platform"
bgc_2971 = R.Get(cs_2962, KG.k387_background_u2dc);
#line 1340 "platform"
pc_2972 = R.Call(__parseColor_38, V.Undef, bgc_2971);
#line 1341 "platform"
bimg_2973 = R.Get(cs_2962, KG.k388_background_u2di);
#line 1342 "platform"
if (((R.T(pc_2972) && R.Gt(R.GetI(pc_2972, ((V)3)), ((V)0))) || (R.T(bimg_2973) && R.SNe(bimg_2973, ((V)"none")))))
{
#line 1342 "platform"
R.CallM(c_2960, KG.k_save);
#line 1342 "platform"
R.CallN(__rrPath_276, V.Undef, c_2960, x_2964, y_2965, w_2966, h_2967, r_2968);
#line 1342 "platform"
R.CallM(c_2960, KG.k_clip);
#line 1342 "platform"
if ((R.T(pc_2972) && R.Gt(R.GetI(pc_2972, ((V)3)), ((V)0))))
{
#line 1342 "platform"
R.Set(c_2960, KG.k_fillStyle, bgc_2971);
#line 1342 "platform"
R.CallM(c_2960, KG.k_fillRect, x_2964, y_2965, w_2966, h_2967);
}
#line 1342 "platform"
if ((R.T(bimg_2973) && R.SNe(bimg_2973, ((V)"none"))))
{
#line 1342 "platform"
{
foreach (V _it4237 in R.Iter(R.CallM(R.Call(__splitTop_148, V.Undef, bimg_2973, ((V)",")), KG.k_reverse)))
{
V img_2978 = default;
img_2978 = _it4237;
{
#line 1342 "platform"
if ((R.SNe(img_2978, ((V)"none")) && R.Ge(R.CallM(img_2978, KG.k_indexOf, ((V)"gradient")), ((V)0))))
{
#line 1342 "platform"
R.CallN(__paintGradient_282, V.Undef, c_2960, img_2978, x_2964, y_2965, w_2966, h_2967);
}
}
}
}
}
#line 1342 "platform"
R.CallM(c_2960, KG.k_restore);
}
#line 1344 "platform"
{
V i_2979 = default;
i_2979 = R.Sub(R.Get(shs_2970, KG.k_length), ((V)1));
for (; R.Ge(i_2979, ((V)0)); R.PostInc(ref i_2979, -1))
{
V s_2980 = default;
V px_2981 = default;
V py_2982 = default;
V pw_2983 = default;
V ph_2984 = default;
V ir_2985 = default;
#line 1344 "platform"
s_2980 = R.GetI(shs_2970, i_2979);
#line 1344 "platform"
if (!R.T(R.Get(s_2980, KG.k_inset)))
{
#line 1344 "platform"
continue;
}
#line 1344 "platform"
px_2981 = R.Add(x_2964, R.Get(b_2963, KG.k_blw));
py_2982 = R.Add(y_2965, R.Get(b_2963, KG.k_btw));
pw_2983 = R.Get(b_2963, KG.k_pw);
ph_2984 = R.Get(b_2963, KG.k_ph);
#line 1344 "platform"
ir_2985 = R.Call(__shrinkR_278, V.Undef, r_2968, R.Get(b_2963, KG.k_btw), R.Get(b_2963, KG.k_brw), R.Get(b_2963, KG.k_bbw), R.Get(b_2963, KG.k_blw));
#line 1344 "platform"
R.CallM(c_2960, KG.k_save);
#line 1344 "platform"
R.CallN(__rrPath_276, V.Undef, c_2960, px_2981, py_2982, pw_2983, ph_2984, ir_2985);
#line 1344 "platform"
R.CallM(c_2960, KG.k_clip);
#line 1344 "platform"
R.Set(c_2960, KG.k_shadowColor, R.Get(s_2980, KG.k_col));
#line 1344 "platform"
R.Set(c_2960, KG.k_shadowBlur, R.Mul(R.Get(s_2980, KG.k_blur), dpr_2969));
#line 1344 "platform"
R.Set(c_2960, KG.k_shadowOffsetX, R.Mul(R.Add(R.Get(s_2980, KG.k_ox), ((V)20000)), dpr_2969));
#line 1344 "platform"
R.Set(c_2960, KG.k_shadowOffsetY, R.Mul(R.Get(s_2980, KG.k_oy), dpr_2969));
#line 1344 "platform"
R.Set(c_2960, KG.k_fillStyle, ((V)"#000"));
#line 1344 "platform"
R.CallM(c_2960, KG.k_beginPath);
#line 1344 "platform"
R.CallM(c_2960, KG.k_rect, R.Sub(R.Sub(px_2981, ((V)1000)), ((V)20000)), R.Sub(py_2982, ((V)1000)), R.Add(pw_2983, ((V)2000)), R.Add(ph_2984, ((V)2000)));
#line 1344 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2960, R.Sub(R.Add(px_2981, R.Get(s_2980, KG.k_spread)), ((V)20000)), R.Add(py_2982, R.Get(s_2980, KG.k_spread)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(pw_2983, R.Mul(R.Get(s_2980, KG.k_spread), ((V)2)))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(ph_2984, R.Mul(R.Get(s_2980, KG.k_spread), ((V)2)))), R.Call(__shrinkR_278, V.Undef, ir_2985, R.Get(s_2980, KG.k_spread), R.Get(s_2980, KG.k_spread), R.Get(s_2980, KG.k_spread), R.Get(s_2980, KG.k_spread)));
#line 1344 "platform"
R.CallM(c_2960, KG.k_fill, ((V)"evenodd"));
#line 1344 "platform"
R.CallM(c_2960, KG.k_restore);
}
}
#line 1345 "platform"
if ((((R.T(R.Get(b_2963, KG.k_btw)) || R.T(R.Get(b_2963, KG.k_brw))) || R.T(R.Get(b_2963, KG.k_bbw))) || R.T(R.Get(b_2963, KG.k_blw))))
{
#line 1345 "platform"
R.CallN(__paintBorders_297, V.Undef, c_2960, cs_2962, x_2964, y_2965, w_2966, h_2967, r_2968, R.Get(b_2963, KG.k_blw), R.Get(b_2963, KG.k_btw), R.Get(b_2963, KG.k_brw), R.Get(b_2963, KG.k_bbw));
}
#line 1346 "platform"
if (((R.T(R.Get(cs_2962, KG.k_outline)) && R.SNe(R.Get(cs_2962, KG.k_outline), ((V)"none"))) && !R.T(R.CallM(((V)R.Re("^0", "")), KG.k_test, R.Get(cs_2962, KG.k_outline)))))
{
V p_2986 = default;
V ow_2987 = default;
#line 1346 "platform"
p_2986 = R.Call(__parseBorder_154, V.Undef, R.Get(cs_2962, KG.k_outline));
#line 1346 "platform"
ow_2987 = R.Call(__px_195, V.Undef, R.GetI(p_2986, ((V)0)), ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_2962, KG.k___fs))));
#line 1346 "platform"
if ((R.Gt(ow_2987, ((V)0)) && R.SNe(R.GetI(p_2986, ((V)1)), ((V)"none"))))
{
#line 1346 "platform"
R.CallM(c_2960, KG.k_save);
#line 1346 "platform"
R.Set(c_2960, KG.k_strokeStyle, (R.SEq(R.GetI(p_2986, ((V)2)), ((V)"currentcolor")) ? R.Get(cs_2962, KG.k_color) : R.GetI(p_2986, ((V)2))));
#line 1346 "platform"
R.Set(c_2960, KG.k_lineWidth, ow_2987);
#line 1346 "platform"
R.CallN(__rrPath_276, V.Undef, c_2960, R.Sub(x_2964, R.Div(ow_2987, ((V)2))), R.Sub(y_2965, R.Div(ow_2987, ((V)2))), R.Add(w_2966, ow_2987), R.Add(h_2967, ow_2987), R.Call(__expandR_279, V.Undef, r_2968, R.Div(ow_2987, ((V)2))));
#line 1346 "platform"
R.CallM(c_2960, KG.k_stroke);
#line 1346 "platform"
R.CallM(c_2960, KG.k_restore);
}
}
#line 1347 "platform"
R.Call(__paintReplaced_301, V.Undef, c_2960, e_2961, V.False);
#line 1348 "platform"
if (R.SEq(R.Get(cs_2962, KG.k_display), ((V)"list-item")))
{
#line 1348 "platform"
R.Call(__paintMarker_300, V.Undef, c_2960, e_2961, cs_2962, b_2963);
}
#line 1349 "platform"
R.CallN(__hitPush_309, V.Undef, c_2960, e_2961, x_2964, y_2965, w_2966, h_2967);
return V.Undef;
}));
#line 1350 "platform"
__firstLine_299 = R.Ctor(R.Fn("__firstLine", 1, (V th4238, V b_2988) => {
#line 1350 "platform"
if ((R.T(R.Get(b_2988, KG.k_lines)) && R.T(R.Get(R.Get(b_2988, KG.k_lines), KG.k_length))))
{
#line 1350 "platform"
return R.GetI(R.Get(b_2988, KG.k_lines), ((V)0));
}
#line 1350 "platform"
if (R.T(R.Get(b_2988, KG.k_anonLines)))
{
#line 1350 "platform"
{
foreach (V _it4239 in R.Iter(R.Get(b_2988, KG.k_anonLines)))
{
V L_2989 = default;
L_2989 = _it4239;
{
#line 1350 "platform"
if ((R.T(L_2989) && R.T(R.Get(L_2989, KG.k_length))))
{
#line 1350 "platform"
return R.GetI(L_2989, ((V)0));
}
}
}
}
}
#line 1350 "platform"
return V.Null;
return V.Undef;
}));
#line 1351 "platform"
__paintMarker_300 = R.Ctor(R.Fn("__paintMarker", 4, (V th4240, V c_2990, V e_2991, V cs_2992, V b_2993) => {
V _t4241 = default;
V t_2994 = default;
V m_2995 = default;
V f_2996 = default;
V fm_2997 = default;
V ln_2998 = default;
V base_2999 = default;
V cx_3000 = default;
#line 1351 "platform"
t_2994 = (R.T(_t4241 = R.Get(cs_2992, KG.k415_list_u2dstyle_u2dt)) ? _t4241 : ((V)"disc"));
#line 1351 "platform"
if ((R.SEq(t_2994, ((V)"none")) || R.SEq(R.Get(cs_2992, KG.k416_list_u2dstyle_u2dp), ((V)"inside"))))
{
#line 1351 "platform"
return V.Undef;
}
#line 1351 "platform"
m_2995 = V.Undef;
#line 1352 "platform"
if (R.SEq(t_2994, ((V)"disc")))
{
#line 1352 "platform"
m_2995 = ((V)"• ");
}
else
{
#line 1352 "platform"
if (R.SEq(t_2994, ((V)"circle")))
{
#line 1352 "platform"
m_2995 = ((V)"◦ ");
}
else
{
#line 1352 "platform"
if (R.SEq(t_2994, ((V)"square")))
{
#line 1352 "platform"
m_2995 = ((V)"▪ ");
}
else
{
#line 1352 "platform"
if (R.SEq(t_2994, ((V)"decimal")))
{
V n_3001 = default;
V p_3002 = default;
#line 1352 "platform"
n_3001 = ((V)1);
#line 1352 "platform"
p_3002 = R.Get(e_2991, KG.k_previousElementSibling);
#line 1352 "platform"
while (R.T(p_3002))
{
#line 1352 "platform"
if (R.SEq(R.Get(p_3002, KG.k__tag), ((V)"li")))
{
#line 1352 "platform"
R.PostInc(ref n_3001, 1);
}
#line 1352 "platform"
p_3002 = R.Get(p_3002, KG.k_previousElementSibling);
}
#line 1352 "platform"
m_2995 = R.Add(n_3001, ((V)". "));
}
else
{
#line 1352 "platform"
m_2995 = ((V)"• ");
}
}
}
}
#line 1353 "platform"
f_2996 = R.Call(__fontOf_196, V.Undef, cs_2992);
#line 1353 "platform"
fm_2997 = R.Call(__fontMetrics_198, V.Undef, f_2996);
#line 1353 "platform"
ln_2998 = R.Call(__firstLine_299, V.Undef, b_2993);
#line 1353 "platform"
base_2999 = ((R.T(ln_2998) && !(R.Get(ln_2998, KG.k_bo)).IsUndef) ? R.Add(R.Get(ln_2998, KG.k_y), R.Get(ln_2998, KG.k_bo)) : V.Null);
#line 1354 "platform"
if ((base_2999).IsNullish)
{
V k_3003 = default;
#line 1354 "platform"
k_3003 = R.Get(e_2991, KG.k_firstElementChild);
#line 1354 "platform"
while (((R.T(k_3003) && R.T(R.Get(k_3003, KG.k__box))) && (base_2999).IsNullish))
{
V l2_3004 = default;
#line 1354 "platform"
l2_3004 = R.Call(__firstLine_299, V.Undef, R.Get(k_3003, KG.k__box));
#line 1354 "platform"
if ((R.T(l2_3004) && !(R.Get(l2_3004, KG.k_bo)).IsUndef))
{
#line 1354 "platform"
base_2999 = R.Add(R.Get(l2_3004, KG.k_y), R.Get(l2_3004, KG.k_bo));
}
#line 1354 "platform"
k_3003 = R.Get(k_3003, KG.k_firstElementChild);
}
}
#line 1355 "platform"
if ((base_2999).IsNullish)
{
#line 1355 "platform"
base_2999 = R.Add(R.Add(R.Add(R.Get(b_2993, KG.k_by), R.Get(b_2993, KG.k_btw)), R.Get(b_2993, KG.k_pt)), R.Get(fm_2997, KG.k_asc));
}
#line 1356 "platform"
cx_3000 = R.Add(R.Add(R.Get(b_2993, KG.k_bx), R.Get(b_2993, KG.k_blw)), R.Get(b_2993, KG.k_pl));
#line 1356 "platform"
R.CallM(c_2990, KG.k_save);
#line 1356 "platform"
R.Set(c_2990, KG.k_font, f_2996);
#line 1356 "platform"
R.Set(c_2990, KG.k_fillStyle, R.Get(cs_2992, KG.k_color));
#line 1356 "platform"
R.Set(c_2990, KG.k_textAlign, ((V)"right"));
#line 1356 "platform"
R.Set(c_2990, KG.k_textBaseline, ((V)"alphabetic"));
#line 1356 "platform"
R.CallM(c_2990, KG.k_fillText, m_2995, cx_3000, base_2999);
#line 1356 "platform"
R.CallM(c_2990, KG.k_restore);
return V.Undef;
}));
#line 1357 "platform"
__paintReplaced_301 = R.Ctor(R.Fn("__paintReplaced", 3, (V th4242, V c_3005, V e_3006, V hidden_3007) => {
V _t4244 = default;
V b_3008 = default;
V cs_3009 = default;
V t_3010 = default;
V cx_3011 = default;
V cy_3012 = default;
V cw_3013 = default;
V ch_3014 = default;
#line 1357 "platform"
if (R.T(hidden_3007))
{
#line 1357 "platform"
return V.Undef;
}
#line 1357 "platform"
b_3008 = R.Get(e_3006, KG.k__box);
cs_3009 = R.Get(e_3006, KG.k__cs);
#line 1357 "platform"
t_3010 = R.Get(e_3006, KG.k__tag);
#line 1357 "platform"
cx_3011 = R.Add(R.Add(R.Get(b_3008, KG.k_bx), R.Get(b_3008, KG.k_blw)), R.Get(b_3008, KG.k_pl));
cy_3012 = R.Add(R.Add(R.Get(b_3008, KG.k_by), R.Get(b_3008, KG.k_btw)), R.Get(b_3008, KG.k_pt));
cw_3013 = R.Sub(R.Sub(R.Sub(R.Sub(R.Get(b_3008, KG.k_bw), R.Get(b_3008, KG.k_blw)), R.Get(b_3008, KG.k_brw)), R.Get(b_3008, KG.k_pl)), R.Get(b_3008, KG.k_pr));
ch_3014 = R.Sub(R.Sub(R.Sub(R.Sub(R.Get(b_3008, KG.k_bh), R.Get(b_3008, KG.k_btw)), R.Get(b_3008, KG.k_bbw)), R.Get(b_3008, KG.k_pt)), R.Get(b_3008, KG.k_pb));
#line 1358 "platform"
if (R.SEq(t_3010, ((V)"canvas")))
{
V dx_3015 = default;
V dy_3016 = default;
V dw_3017 = default;
V dh_3018 = default;
V sx_3019 = default;
V sy_3020 = default;
V sw_3021 = default;
V sh_3022 = default;
V of_3023 = default;
V r_3024 = default;
V ir_3025 = default;
V rounded_3026 = default;
V pix_3027 = default;
#line 1358 "platform"
if ((((!R.T(R.Get(e_3006, KG.k_width)) || !R.T(R.Get(e_3006, KG.k_height))) || R.Le(cw_3013, ((V)0))) || R.Le(ch_3014, ((V)0))))
{
#line 1358 "platform"
return V.Undef;
}
#line 1358 "platform"
dx_3015 = cx_3011;
dy_3016 = cy_3012;
dw_3017 = cw_3013;
dh_3018 = ch_3014;
sx_3019 = ((V)0);
sy_3020 = ((V)0);
sw_3021 = R.Get(e_3006, KG.k_width);
sh_3022 = R.Get(e_3006, KG.k_height);
#line 1358 "platform"
of_3023 = R.Get(cs_3009, KG.k418_object_u2dfit);
#line 1358 "platform"
if ((R.SEq(of_3023, ((V)"cover")) || R.SEq(of_3023, ((V)"contain"))))
{
V ar_3028 = default;
V br_3029 = default;
#line 1358 "platform"
ar_3028 = R.Div(sw_3021, sh_3022);
br_3029 = R.Div(cw_3013, ch_3014);
#line 1358 "platform"
if (R.SEq(V.Bool(R.SEq(of_3023, ((V)"cover"))), V.Bool(R.Gt(ar_3028, br_3029))))
{
#line 1358 "platform"
if (R.SEq(of_3023, ((V)"cover")))
{
V nw_3030 = default;
#line 1358 "platform"
nw_3030 = R.Mul(sh_3022, br_3029);
#line 1358 "platform"
sx_3019 = R.Div(R.Sub(sw_3021, nw_3030), ((V)2));
#line 1358 "platform"
sw_3021 = nw_3030;
}
else
{
V nh_3031 = default;
#line 1358 "platform"
nh_3031 = R.Div(cw_3013, ar_3028);
#line 1358 "platform"
dy_3016 = R.Add(cy_3012, R.Div(R.Sub(ch_3014, nh_3031), ((V)2)));
#line 1358 "platform"
dh_3018 = nh_3031;
}
}
else
{
#line 1358 "platform"
if (R.SEq(of_3023, ((V)"cover")))
{
V nh_3032 = default;
#line 1358 "platform"
nh_3032 = R.Div(sw_3021, br_3029);
#line 1358 "platform"
sy_3020 = R.Div(R.Sub(sh_3022, nh_3032), ((V)2));
#line 1358 "platform"
sh_3022 = nh_3032;
}
else
{
V nw_3033 = default;
#line 1358 "platform"
nw_3033 = R.Mul(ch_3014, ar_3028);
#line 1358 "platform"
dx_3015 = R.Add(cx_3011, R.Div(R.Sub(cw_3013, nw_3033), ((V)2)));
#line 1358 "platform"
dw_3017 = nw_3033;
}
}
}
#line 1359 "platform"
r_3024 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_3009).P(KG.k_bw, R.Get(b_3008, KG.k_bw)).P(KG.k_bh, R.Get(b_3008, KG.k_bh))));
#line 1359 "platform"
ir_3025 = R.Call(__shrinkR_278, V.Undef, r_3024, R.Add(R.Get(b_3008, KG.k_btw), R.Get(b_3008, KG.k_pt)), R.Add(R.Get(b_3008, KG.k_brw), R.Get(b_3008, KG.k_pr)), R.Add(R.Get(b_3008, KG.k_bbw), R.Get(b_3008, KG.k_pb)), R.Add(R.Get(b_3008, KG.k_blw), R.Get(b_3008, KG.k_pl)));
#line 1359 "platform"
rounded_3026 = R.CallM(ir_3025, KG.k_some, ((V)R.Fn("", 1, (V _ath4243, V v_3034) => {
return V.Bool(R.Gt(v_3034, ((V)0)));
})));
#line 1359 "platform"
if (R.T(rounded_3026))
{
#line 1359 "platform"
R.CallM(c_3005, KG.k_save);
#line 1359 "platform"
R.CallN(__rrPath_276, V.Undef, c_3005, cx_3011, cy_3012, cw_3013, ch_3014, ir_3025);
#line 1359 "platform"
R.CallM(c_3005, KG.k_clip);
}
#line 1359 "platform"
pix_3027 = (R.T(_t4244 = V.Bool(R.SEq(R.Get(cs_3009, KG.k419_image_u2drender), ((V)"pixelated")))) ? _t4244 : V.Bool(R.SEq(R.Get(cs_3009, KG.k419_image_u2drender), ((V)"crisp-edges"))));
#line 1359 "platform"
if (R.T(pix_3027))
{
#line 1359 "platform"
R.Set(c_3005, KG.k_imageSmoothingEnabled, V.False);
}
#line 1359 "platform"
R.CallMN(c_3005, KG.k_drawImage, e_3006, sx_3019, sy_3020, sw_3021, sh_3022, dx_3015, dy_3016, dw_3017, dh_3018);
#line 1359 "platform"
if (R.T(pix_3027))
{
#line 1359 "platform"
R.Set(c_3005, KG.k_imageSmoothingEnabled, V.True);
}
#line 1359 "platform"
if (R.T(rounded_3026))
{
#line 1359 "platform"
R.CallM(c_3005, KG.k_restore);
}
#line 1359 "platform"
return V.Undef;
}
#line 1360 "platform"
if (R.SEq(t_3010, ((V)"svg")))
{
#line 1360 "platform"
R.CallN(__paintSvg_303, V.Undef, c_3005, e_3006, cx_3011, cy_3012, cw_3013, ch_3014);
#line 1360 "platform"
return V.Undef;
}
#line 1361 "platform"
if (R.SEq(t_3010, ((V)"input")))
{
#line 1361 "platform"
R.CallN(__paintInput_307, V.Undef, c_3005, e_3006, cx_3011, cy_3012, cw_3013, ch_3014);
#line 1361 "platform"
return V.Undef;
}
#line 1362 "platform"
if (R.SEq(t_3010, ((V)"select")))
{
#line 1362 "platform"
R.CallN(__paintSelect_308, V.Undef, c_3005, e_3006, cx_3011, cy_3012, cw_3013, ch_3014);
#line 1362 "platform"
return V.Undef;
}
#line 1363 "platform"
if (R.SEq(t_3010, ((V)"textarea")))
{
#line 1363 "platform"
R.CallM(c_3005, KG.k_save);
#line 1363 "platform"
R.CallM(c_3005, KG.k_beginPath);
#line 1363 "platform"
R.CallM(c_3005, KG.k_rect, cx_3011, cy_3012, cw_3013, ch_3014);
#line 1363 "platform"
R.CallM(c_3005, KG.k_clip);
#line 1363 "platform"
R.Set(c_3005, KG.k_font, R.Call(__fontOf_196, V.Undef, cs_3009));
#line 1363 "platform"
R.Set(c_3005, KG.k_fillStyle, R.Get(cs_3009, KG.k_color));
#line 1363 "platform"
R.Set(c_3005, KG.k_textBaseline, ((V)"top"));
#line 1363 "platform"
R.CallM(c_3005, KG.k_fillText, R.Get(e_3006, KG.k_value), cx_3011, cy_3012);
#line 1363 "platform"
R.CallM(c_3005, KG.k_restore);
}
return V.Undef;
}));
#line 1364 "platform"
__applyTransform_302 = R.Ctor(R.Fn("__applyTransform", 3, (V th4245, V c_3035, V tf_3036, V b_3037) => {
V _t4250 = default;
#line 1364 "platform"
{
foreach (V _it4246 in R.Iter(R.Call(__parseFns_272, V.Undef, tf_3036)))
{
V f_3038 = default;
f_3038 = _it4246;
{
V n_3039 = default;
V a_3040 = default;
V L_3041 = default;
V ang_3042 = default;
#line 1364 "platform"
n_3039 = R.CallM(R.Get(f_3038, KG.k_n), KG.k_toLowerCase);
a_3040 = R.Get(f_3038, KG.k_a);
#line 1364 "platform"
L_3041 = ((V)R.Fn("L", 2, (V _ath4247, V v_3043, V d_3044) => {
V _t4248 = default;
return (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, v_3043)) ? R.Mul(R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, v_3043), ((V)100)), d_3044) : (R.T(_t4248 = R.Call(GL.c_parseFloat.Get(), V.Undef, v_3043)) ? _t4248 : ((V)0)));
}));
#line 1364 "platform"
ang_3042 = ((V)R.Fn("ang", 1, (V _ath4249, V v_3045) => {
V x_3046 = default;
#line 1364 "platform"
x_3046 = R.Call(GL.c_parseFloat.Get(), V.Undef, v_3045);
#line 1364 "platform"
return (R.T(R.CallM(((V)R.Re("rad$", "")), KG.k_test, v_3045)) ? x_3046 : (R.T(R.CallM(((V)R.Re("turn$", "")), KG.k_test, v_3045)) ? R.Mul(R.Mul(x_3046, ((V)2)), R.Get(GL.c_Math.Get(), KG.k_PI)) : (R.T(R.CallM(((V)R.Re("grad$", "")), KG.k_test, v_3045)) ? R.Div(R.Mul(x_3046, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)200)) : R.Div(R.Mul(x_3046, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180)))));
return V.Undef;
}));
#line 1365 "platform"
if (R.SEq(n_3039, ((V)"translate")))
{
#line 1365 "platform"
R.CallM(c_3035, KG.k_translate, R.Call(L_3041, V.Undef, R.GetI(a_3040, ((V)0)), R.Get(b_3037, KG.k_bw)), R.Call(L_3041, V.Undef, (R.T(_t4250 = R.GetI(a_3040, ((V)1))) ? _t4250 : ((V)"0")), R.Get(b_3037, KG.k_bh)));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3039, ((V)"translatex")))
{
#line 1365 "platform"
R.CallM(c_3035, KG.k_translate, R.Call(L_3041, V.Undef, R.GetI(a_3040, ((V)0)), R.Get(b_3037, KG.k_bw)), ((V)0));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3039, ((V)"translatey")))
{
#line 1365 "platform"
R.CallM(c_3035, KG.k_translate, ((V)0), R.Call(L_3041, V.Undef, R.GetI(a_3040, ((V)0)), R.Get(b_3037, KG.k_bh)));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3039, ((V)"scale")))
{
V sx_3047 = default;
#line 1365 "platform"
sx_3047 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(a_3040, ((V)0)));
#line 1365 "platform"
R.CallM(c_3035, KG.k_scale, sx_3047, (!(R.GetI(a_3040, ((V)1))).IsUndef ? R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(a_3040, ((V)1))) : sx_3047));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3039, ((V)"scalex")))
{
#line 1365 "platform"
R.CallM(c_3035, KG.k_scale, R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(a_3040, ((V)0))), ((V)1));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3039, ((V)"scaley")))
{
#line 1365 "platform"
R.CallM(c_3035, KG.k_scale, ((V)1), R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(a_3040, ((V)0))));
}
else
{
#line 1365 "platform"
if ((R.SEq(n_3039, ((V)"rotate")) || R.SEq(n_3039, ((V)"rotatez"))))
{
#line 1365 "platform"
R.CallM(c_3035, KG.k_rotate, R.Call(ang_3042, V.Undef, R.GetI(a_3040, ((V)0))));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3039, ((V)"skewx")))
{
#line 1365 "platform"
R.CallMN(c_3035, KG.k_transform, ((V)1), ((V)0), R.CallM(GL.c_Math.Get(), KG.k_tan, R.Call(ang_3042, V.Undef, R.GetI(a_3040, ((V)0)))), ((V)1), ((V)0), ((V)0));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3039, ((V)"skewy")))
{
#line 1365 "platform"
R.CallMN(c_3035, KG.k_transform, ((V)1), R.CallM(GL.c_Math.Get(), KG.k_tan, R.Call(ang_3042, V.Undef, R.GetI(a_3040, ((V)0)))), ((V)0), ((V)1), ((V)0), ((V)0));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3039, ((V)"matrix")))
{
V m_3048 = default;
#line 1365 "platform"
m_3048 = R.CallM(a_3040, KG.k_map, GL.c_Number.Get());
#line 1365 "platform"
R.CallMN(c_3035, KG.k_transform, R.GetI(m_3048, ((V)0)), R.GetI(m_3048, ((V)1)), R.GetI(m_3048, ((V)2)), R.GetI(m_3048, ((V)3)), R.GetI(m_3048, ((V)4)), R.GetI(m_3048, ((V)5)));
}
}
}
}
}
}
}
}
}
}
}
}
}
return V.Undef;
}));
#line 1367 "platform"
__paintSvg_303 = R.Ctor(R.Fn("__paintSvg", 6, (V th4251, V c_3049, V e_3050, V x_3051, V y_3052, V w_3053, V h_3054) => {
V _t4252 = default, _t4253 = default, _t4254 = default, _t4255 = default, _t4256 = default, _t4257 = default;
V vb_3055 = default;
V st_3056 = default;
#line 1367 "platform"
if ((R.Le(w_3053, ((V)0)) || R.Le(h_3054, ((V)0))))
{
#line 1367 "platform"
return V.Undef;
}
#line 1367 "platform"
vb_3055 = R.CallM(R.CallM((R.T(_t4252 = R.CallM(e_3050, KG.k_getAttribute, ((V)"viewbox"))) ? _t4252 : ((V)"")), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_map, GL.c_Number.Get());
#line 1367 "platform"
R.CallM(c_3049, KG.k_save);
#line 1367 "platform"
R.CallM(c_3049, KG.k_beginPath);
#line 1367 "platform"
R.CallM(c_3049, KG.k_rect, x_3051, y_3052, w_3053, h_3054);
#line 1367 "platform"
R.CallM(c_3049, KG.k_clip);
#line 1367 "platform"
R.CallM(c_3049, KG.k_translate, x_3051, y_3052);
#line 1367 "platform"
if (((R.SEq(R.Get(vb_3055, KG.k_length), ((V)4)) && R.Gt(R.GetI(vb_3055, ((V)2)), ((V)0))) && R.Gt(R.GetI(vb_3055, ((V)3)), ((V)0))))
{
V s_3057 = default;
#line 1367 "platform"
s_3057 = R.CallM(GL.c_Math.Get(), KG.k_min, R.Div(w_3053, R.GetI(vb_3055, ((V)2))), R.Div(h_3054, R.GetI(vb_3055, ((V)3))));
#line 1367 "platform"
R.CallM(c_3049, KG.k_translate, R.Div(R.Sub(w_3053, R.Mul(R.GetI(vb_3055, ((V)2)), s_3057)), ((V)2)), R.Div(R.Sub(h_3054, R.Mul(R.GetI(vb_3055, ((V)3)), s_3057)), ((V)2)));
#line 1367 "platform"
R.CallM(c_3049, KG.k_scale, s_3057, s_3057);
#line 1367 "platform"
R.CallM(c_3049, KG.k_translate, R.Neg(R.GetI(vb_3055, ((V)0))), R.Neg(R.GetI(vb_3055, ((V)1))));
}
#line 1368 "platform"
st_3056 = ((V)JsObject.New().P(KG.k_fill, (R.T(_t4253 = R.CallM(e_3050, KG.k_getAttribute, ((V)"fill"))) ? _t4253 : (((R.T(R.Get(e_3050, KG.k__cs)) && R.T(R.Get(R.Get(e_3050, KG.k__cs), KG.k_fill))) && R.SNe(R.Get(R.Get(e_3050, KG.k__cs), KG.k_fill), ((V)"black"))) ? R.Get(R.Get(e_3050, KG.k__cs), KG.k_fill) : ((V)"black")))).P(KG.k_stroke, (R.T(_t4254 = R.CallM(e_3050, KG.k_getAttribute, ((V)"stroke"))) ? _t4254 : ((V)"none"))).P(KG.k_sw, R.Call(GL.c_parseFloat.Get(), V.Undef, (R.T(_t4255 = R.CallM(e_3050, KG.k_getAttribute, ((V)"stroke-width"))) ? _t4255 : ((V)"1")))).P(KG.k_cap, (R.T(_t4256 = R.CallM(e_3050, KG.k_getAttribute, ((V)"stroke-linecap"))) ? _t4256 : ((V)"butt"))).P(KG.k_join, (R.T(_t4257 = R.CallM(e_3050, KG.k_getAttribute, ((V)"stroke-linejoin"))) ? _t4257 : ((V)"miter"))).P(KG.k_op, ((V)1)).P(KG.k_fop, ((V)1)).P(KG.k_sop, ((V)1)).P(KG.k_dash, V.Null).P(KG.k_color, (R.T(R.Get(e_3050, KG.k__cs)) ? R.Get(R.Get(e_3050, KG.k__cs), KG.k_color) : ((V)"#000"))));
#line 1369 "platform"
R.Call(__svgChildren_304, V.Undef, c_3049, e_3050, st_3056);
#line 1369 "platform"
R.CallM(c_3049, KG.k_restore);
return V.Undef;
}));
#line 1370 "platform"
__svgChildren_304 = R.Ctor(R.Fn("__svgChildren", 3, (V th4258, V c_3058, V e_3059, V pst_3060) => {
V _t4264 = default, _t4265 = default, _t4266 = default;
#line 1370 "platform"
{
foreach (V _it4259 in R.Iter(R.Get(e_3059, KG.k_childNodes)))
{
V n_3061 = default;
n_3061 = _it4259;
{
V g_3062 = default;
V st_3063 = default;
V tag_3064 = default;
V tr_3065 = default;
V p_3066 = default;
V N_3067 = default;
#line 1370 "platform"
if (R.SNe(R.Get(n_3061, KG.k_nodeType), ((V)1)))
{
#line 1370 "platform"
continue;
}
#line 1370 "platform"
g_3062 = ((V)R.Fn("g", 1, (V _ath4260, V k_3068) => {
return R.CallM(n_3061, KG.k_getAttribute, k_3068);
}));
#line 1370 "platform"
st_3063 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), pst_3060);
#line 1370 "platform"
if (!(R.Call(g_3062, V.Undef, ((V)"fill"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3063, KG.k_fill, R.Call(g_3062, V.Undef, ((V)"fill")));
}
#line 1370 "platform"
if (!(R.Call(g_3062, V.Undef, ((V)"stroke"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3063, KG.k_stroke, R.Call(g_3062, V.Undef, ((V)"stroke")));
}
#line 1370 "platform"
if (!(R.Call(g_3062, V.Undef, ((V)"stroke-width"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3063, KG.k_sw, R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(g_3062, V.Undef, ((V)"stroke-width"))));
}
#line 1370 "platform"
if (!(R.Call(g_3062, V.Undef, ((V)"stroke-linecap"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3063, KG.k_cap, R.Call(g_3062, V.Undef, ((V)"stroke-linecap")));
}
#line 1370 "platform"
if (!(R.Call(g_3062, V.Undef, ((V)"stroke-linejoin"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3063, KG.k_join, R.Call(g_3062, V.Undef, ((V)"stroke-linejoin")));
}
#line 1370 "platform"
if (!(R.Call(g_3062, V.Undef, ((V)"opacity"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3063, KG.k_op, R.Mul(R.Get(pst_3060, KG.k_op), R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(g_3062, V.Undef, ((V)"opacity")))));
}
#line 1370 "platform"
if (!(R.Call(g_3062, V.Undef, ((V)"fill-opacity"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3063, KG.k_fop, R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(g_3062, V.Undef, ((V)"fill-opacity"))));
}
#line 1370 "platform"
if (!(R.Call(g_3062, V.Undef, ((V)"stroke-opacity"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3063, KG.k_sop, R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(g_3062, V.Undef, ((V)"stroke-opacity"))));
}
#line 1370 "platform"
if (!(R.Call(g_3062, V.Undef, ((V)"stroke-dasharray"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3063, KG.k_dash, R.CallM(R.CallM(R.Call(g_3062, V.Undef, ((V)"stroke-dasharray")), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_map, GL.c_Number.Get()));
}
#line 1371 "platform"
if (R.T(R.Call(g_3062, V.Undef, ((V)"style"))))
{
#line 1371 "platform"
{
foreach (V _it4261 in R.Iter(R.Call(__parseDecls_150, V.Undef, R.Call(g_3062, V.Undef, ((V)"style")))))
{
V d_3069 = default;
d_3069 = _it4261;
{
#line 1371 "platform"
if (R.SEq(R.GetI(d_3069, ((V)0)), ((V)"fill")))
{
#line 1371 "platform"
R.Set(st_3063, KG.k_fill, R.GetI(d_3069, ((V)1)));
}
else
{
#line 1371 "platform"
if (R.SEq(R.GetI(d_3069, ((V)0)), ((V)"stroke")))
{
#line 1371 "platform"
R.Set(st_3063, KG.k_stroke, R.GetI(d_3069, ((V)1)));
}
else
{
#line 1371 "platform"
if (R.SEq(R.GetI(d_3069, ((V)0)), ((V)"opacity")))
{
#line 1371 "platform"
R.Set(st_3063, KG.k_op, R.Mul(R.Get(st_3063, KG.k_op), R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(d_3069, ((V)1)))));
}
}
}
}
}
}
}
#line 1372 "platform"
tag_3064 = R.CallM(R.Get(n_3061, KG.k__tag), KG.k_toLowerCase);
#line 1372 "platform"
R.CallM(c_3058, KG.k_save);
#line 1372 "platform"
tr_3065 = R.Call(g_3062, V.Undef, ((V)"transform"));
#line 1372 "platform"
if (R.T(tr_3065))
{
#line 1372 "platform"
R.Call(__svgTransform_305, V.Undef, c_3058, tr_3065);
}
#line 1373 "platform"
p_3066 = V.Null;
#line 1373 "platform"
N_3067 = ((V)R.Fn("N", 1, (V _ath4262, V k_3070) => {
V _t4263 = default;
return R.Call(GL.c_parseFloat.Get(), V.Undef, (R.T(_t4263 = R.Call(g_3062, V.Undef, k_3070)) ? _t4263 : ((V)"0")));
}));
#line 1374 "platform"
if (R.SEq(tag_3064, ((V)"g")))
{
#line 1374 "platform"
R.Call(__svgChildren_304, V.Undef, c_3058, n_3061, st_3063);
#line 1374 "platform"
R.CallM(c_3058, KG.k_restore);
#line 1374 "platform"
continue;
}
#line 1375 "platform"
if (R.SEq(tag_3064, ((V)"path")))
{
#line 1375 "platform"
p_3066 = R.New(Path2D_66, (R.T(_t4264 = R.Call(g_3062, V.Undef, ((V)"d"))) ? _t4264 : ((V)"")));
}
else
{
#line 1375 "platform"
if (R.SEq(tag_3064, ((V)"circle")))
{
#line 1375 "platform"
p_3066 = R.New(Path2D_66);
#line 1375 "platform"
R.CallM(p_3066, KG.k_arc, R.Call(N_3067, V.Undef, ((V)"cx")), R.Call(N_3067, V.Undef, ((V)"cy")), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(N_3067, V.Undef, ((V)"r"))), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
}
else
{
#line 1375 "platform"
if (R.SEq(tag_3064, ((V)"ellipse")))
{
#line 1375 "platform"
p_3066 = R.New(Path2D_66);
#line 1375 "platform"
R.CallMN(p_3066, KG.k_ellipse, R.Call(N_3067, V.Undef, ((V)"cx")), R.Call(N_3067, V.Undef, ((V)"cy")), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(N_3067, V.Undef, ((V)"rx"))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(N_3067, V.Undef, ((V)"ry"))), ((V)0), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
}
else
{
#line 1375 "platform"
if (R.SEq(tag_3064, ((V)"rect")))
{
V rx_3071 = default;
#line 1375 "platform"
p_3066 = R.New(Path2D_66);
#line 1375 "platform"
rx_3071 = (R.T(_t4265 = R.Call(N_3067, V.Undef, ((V)"rx"))) ? _t4265 : R.Call(N_3067, V.Undef, ((V)"ry")));
#line 1375 "platform"
if (R.Gt(rx_3071, ((V)0)))
{
#line 1375 "platform"
R.CallM(p_3066, KG.k_roundRect, R.Call(N_3067, V.Undef, ((V)"x")), R.Call(N_3067, V.Undef, ((V)"y")), R.Call(N_3067, V.Undef, ((V)"width")), R.Call(N_3067, V.Undef, ((V)"height")), rx_3071);
}
else
{
#line 1375 "platform"
R.CallM(p_3066, KG.k_rect, R.Call(N_3067, V.Undef, ((V)"x")), R.Call(N_3067, V.Undef, ((V)"y")), R.Call(N_3067, V.Undef, ((V)"width")), R.Call(N_3067, V.Undef, ((V)"height")));
}
}
else
{
#line 1375 "platform"
if (R.SEq(tag_3064, ((V)"line")))
{
#line 1375 "platform"
p_3066 = R.New(Path2D_66);
#line 1375 "platform"
R.CallM(p_3066, KG.k_moveTo, R.Call(N_3067, V.Undef, ((V)"x1")), R.Call(N_3067, V.Undef, ((V)"y1")));
#line 1375 "platform"
R.CallM(p_3066, KG.k_lineTo, R.Call(N_3067, V.Undef, ((V)"x2")), R.Call(N_3067, V.Undef, ((V)"y2")));
#line 1375 "platform"
R.Set(st_3063, KG.k_fill, ((V)"none"));
}
else
{
#line 1375 "platform"
if ((R.SEq(tag_3064, ((V)"polyline")) || R.SEq(tag_3064, ((V)"polygon"))))
{
V pts_3072 = default;
#line 1375 "platform"
p_3066 = R.New(Path2D_66);
#line 1375 "platform"
pts_3072 = R.CallM(R.CallM(R.CallM((R.T(_t4266 = R.Call(g_3062, V.Undef, ((V)"points"))) ? _t4266 : ((V)"")), KG.k_trim), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_map, GL.c_Number.Get());
#line 1375 "platform"
{
V i_3073 = default;
i_3073 = ((V)0);
for (; R.Lt(R.Add(i_3073, ((V)1)), R.Get(pts_3072, KG.k_length)); i_3073 = R.Add(i_3073, ((V)2)))
{
#line 1375 "platform"
if (R.T(i_3073))
{
#line 1375 "platform"
R.CallM(p_3066, KG.k_lineTo, R.GetI(pts_3072, i_3073), R.GetI(pts_3072, R.Add(i_3073, ((V)1))));
}
else
{
#line 1375 "platform"
R.CallM(p_3066, KG.k_moveTo, R.GetI(pts_3072, i_3073), R.GetI(pts_3072, R.Add(i_3073, ((V)1))));
}
}
}
#line 1375 "platform"
if (R.SEq(tag_3064, ((V)"polygon")))
{
#line 1375 "platform"
R.CallM(p_3066, KG.k_closePath);
}
}
}
}
}
}
}
#line 1376 "platform"
if (R.T(p_3066))
{
V col_3074 = default;
#line 1376 "platform"
col_3074 = ((V)R.Fn("col", 1, (V _ath4267, V v_3075) => {
return ((R.SEq(v_3075, ((V)"currentColor")) || R.SEq(v_3075, ((V)"currentcolor"))) ? R.Get(st_3063, KG.k_color) : v_3075);
}));
#line 1376 "platform"
if ((R.T(R.Get(st_3063, KG.k_fill)) && R.SNe(R.Get(st_3063, KG.k_fill), ((V)"none"))))
{
#line 1376 "platform"
R.Set(c_3058, KG.k_globalAlpha, R.Mul(R.Get(st_3063, KG.k_op), R.Get(st_3063, KG.k_fop)));
#line 1376 "platform"
R.Set(c_3058, KG.k_fillStyle, R.Call(col_3074, V.Undef, R.Get(st_3063, KG.k_fill)));
#line 1376 "platform"
R.CallM(c_3058, KG.k_fill, p_3066, (R.SEq(R.Call(g_3062, V.Undef, ((V)"fill-rule")), ((V)"evenodd")) ? ((V)"evenodd") : ((V)"nonzero")));
}
#line 1376 "platform"
if ((R.T(R.Get(st_3063, KG.k_stroke)) && R.SNe(R.Get(st_3063, KG.k_stroke), ((V)"none"))))
{
#line 1376 "platform"
R.Set(c_3058, KG.k_globalAlpha, R.Mul(R.Get(st_3063, KG.k_op), R.Get(st_3063, KG.k_sop)));
#line 1376 "platform"
R.Set(c_3058, KG.k_strokeStyle, R.Call(col_3074, V.Undef, R.Get(st_3063, KG.k_stroke)));
#line 1376 "platform"
R.Set(c_3058, KG.k_lineWidth, R.Get(st_3063, KG.k_sw));
#line 1376 "platform"
R.Set(c_3058, KG.k_lineCap, R.Get(st_3063, KG.k_cap));
#line 1376 "platform"
R.Set(c_3058, KG.k_lineJoin, R.Get(st_3063, KG.k_join));
#line 1376 "platform"
if (R.T(R.Get(st_3063, KG.k_dash)))
{
#line 1376 "platform"
R.CallM(c_3058, KG.k_setLineDash, R.Get(st_3063, KG.k_dash));
}
#line 1376 "platform"
R.CallM(c_3058, KG.k_stroke, p_3066);
}
}
#line 1377 "platform"
R.CallM(c_3058, KG.k_restore);
}
}
}
return V.Undef;
}));
#line 1378 "platform"
__svgTransform_305 = R.Ctor(R.Fn("__svgTransform", 2, (V th4268, V c_3076, V tr_3077) => {
V _t4269 = default;
V re_3078 = default;
V m_3079 = default;
#line 1378 "platform"
re_3078 = ((V)R.Re("(\\w+)\\(([^)]*)\\)", "g"));
#line 1378 "platform"
m_3079 = V.Undef;
#line 1378 "platform"
while (R.T((m_3079 = R.CallM(re_3078, KG.k_exec, tr_3077))))
{
V a_3080 = default;
V n_3081 = default;
#line 1378 "platform"
a_3080 = R.CallM(R.CallM(R.CallM(R.GetI(m_3079, ((V)2)), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_filter, GL.c_Boolean.Get()), KG.k_map, GL.c_Number.Get());
#line 1378 "platform"
n_3081 = R.GetI(m_3079, ((V)1));
#line 1378 "platform"
if (R.SEq(n_3081, ((V)"translate")))
{
#line 1378 "platform"
R.CallM(c_3076, KG.k_translate, R.GetI(a_3080, ((V)0)), (R.T(_t4269 = R.GetI(a_3080, ((V)1))) ? _t4269 : ((V)0)));
}
else
{
#line 1378 "platform"
if (R.SEq(n_3081, ((V)"scale")))
{
#line 1378 "platform"
R.CallM(c_3076, KG.k_scale, R.GetI(a_3080, ((V)0)), (!(R.GetI(a_3080, ((V)1))).IsUndef ? R.GetI(a_3080, ((V)1)) : R.GetI(a_3080, ((V)0))));
}
else
{
#line 1378 "platform"
if (R.SEq(n_3081, ((V)"rotate")))
{
#line 1378 "platform"
if (R.Ge(R.Get(a_3080, KG.k_length), ((V)3)))
{
#line 1378 "platform"
R.CallM(c_3076, KG.k_translate, R.GetI(a_3080, ((V)1)), R.GetI(a_3080, ((V)2)));
#line 1378 "platform"
R.CallM(c_3076, KG.k_rotate, R.Div(R.Mul(R.GetI(a_3080, ((V)0)), R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180)));
#line 1378 "platform"
R.CallM(c_3076, KG.k_translate, R.Neg(R.GetI(a_3080, ((V)1))), R.Neg(R.GetI(a_3080, ((V)2))));
}
else
{
#line 1378 "platform"
R.CallM(c_3076, KG.k_rotate, R.Div(R.Mul(R.GetI(a_3080, ((V)0)), R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180)));
}
}
else
{
#line 1378 "platform"
if (R.SEq(n_3081, ((V)"matrix")))
{
#line 1378 "platform"
R.CallMN(c_3076, KG.k_transform, R.GetI(a_3080, ((V)0)), R.GetI(a_3080, ((V)1)), R.GetI(a_3080, ((V)2)), R.GetI(a_3080, ((V)3)), R.GetI(a_3080, ((V)4)), R.GetI(a_3080, ((V)5)));
}
}
}
}
}
return V.Undef;
}));
#line 1380 "platform"
__accent_306 = R.Ctor(R.Fn("__accent", 1, (V th4270, V cs_3082) => {
V a_3083 = default;
#line 1380 "platform"
a_3083 = R.Get(cs_3082, KG.k435_accent_u2dcolor);
#line 1380 "platform"
return ((R.T(a_3083) && R.SNe(a_3083, ((V)"auto"))) ? a_3083 : ((V)"#1a73e8"));
return V.Undef;
}));
#line 1381 "platform"
__paintInput_307 = R.Ctor(R.Fn("__paintInput", 6, (V th4271, V c_3084, V e_3085, V x_3086, V y_3087, V w_3088, V h_3089) => {
V cs_3090 = default;
V t_3091 = default;
V font_3092 = default;
V fm_3093 = default;
V base_3094 = default;
V txt_3095 = default;
V col_3096 = default;
V ta_3097 = default;
V tx_3098 = default;
V tw_3099 = default;
V focused_3100 = default;
#line 1381 "platform"
cs_3090 = R.Get(e_3085, KG.k__cs);
#line 1381 "platform"
t_3091 = R.Get(e_3085, KG.k_type);
#line 1382 "platform"
if (R.SEq(t_3091, ((V)"range")))
{
V mn_3101 = default;
V mx_3102 = default;
V v_3103 = default;
V f_3104 = default;
V ty_3105 = default;
V tr_3106 = default;
V ac_3107 = default;
V tx_3108 = default;
#line 1382 "platform"
mn_3101 = (R.SEq(R.Get(e_3085, KG.k_min), ((V)"")) ? ((V)0) : R.Pos(R.Get(e_3085, KG.k_min)));
mx_3102 = (R.SEq(R.Get(e_3085, KG.k_max), ((V)"")) ? ((V)100) : R.Pos(R.Get(e_3085, KG.k_max)));
#line 1382 "platform"
v_3103 = R.Pos(R.Get(e_3085, KG.k_value));
#line 1382 "platform"
f_3104 = (R.Gt(mx_3102, mn_3101) ? R.Div(R.Sub(v_3103, mn_3101), R.Sub(mx_3102, mn_3101)) : ((V)0));
#line 1382 "platform"
ty_3105 = R.Add(y_3087, R.Div(h_3089, ((V)2)));
#line 1382 "platform"
tr_3106 = ((V)8);
#line 1382 "platform"
ac_3107 = R.Call(__accent_306, V.Undef, cs_3090);
#line 1383 "platform"
R.Set(c_3084, KG.k_fillStyle, ((V)"#d7d7d7"));
#line 1383 "platform"
R.CallM(c_3084, KG.k_beginPath);
#line 1383 "platform"
R.CallM(c_3084, KG.k_roundRect, x_3086, R.Sub(ty_3105, ((V)2)), w_3088, ((V)4), ((V)2));
#line 1383 "platform"
R.CallM(c_3084, KG.k_fill);
#line 1383 "platform"
R.Set(c_3084, KG.k_fillStyle, ac_3107);
#line 1383 "platform"
R.CallM(c_3084, KG.k_beginPath);
#line 1383 "platform"
R.CallM(c_3084, KG.k_roundRect, x_3086, R.Sub(ty_3105, ((V)2)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Mul(f_3104, w_3088)), ((V)4), ((V)2));
#line 1383 "platform"
R.CallM(c_3084, KG.k_fill);
#line 1383 "platform"
tx_3108 = R.Add(R.Add(x_3086, tr_3106), R.Mul(f_3104, R.Sub(w_3088, R.Mul(tr_3106, ((V)2)))));
#line 1383 "platform"
R.CallM(c_3084, KG.k_beginPath);
#line 1383 "platform"
R.CallM(c_3084, KG.k_arc, tx_3108, ty_3105, tr_3106, ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
#line 1383 "platform"
R.CallM(c_3084, KG.k_fill);
#line 1383 "platform"
return V.Undef;
}
#line 1384 "platform"
if ((R.SEq(t_3091, ((V)"checkbox")) || R.SEq(t_3091, ((V)"radio"))))
{
V ac_3109 = default;
#line 1384 "platform"
ac_3109 = R.Call(__accent_306, V.Undef, cs_3090);
#line 1384 "platform"
R.CallM(c_3084, KG.k_save);
#line 1384 "platform"
if (R.T(R.Get(e_3085, KG.k_checked)))
{
#line 1384 "platform"
R.Set(c_3084, KG.k_fillStyle, ac_3109);
#line 1384 "platform"
R.CallM(c_3084, KG.k_beginPath);
#line 1384 "platform"
if (R.SEq(t_3091, ((V)"radio")))
{
#line 1384 "platform"
R.CallM(c_3084, KG.k_arc, R.Add(x_3086, R.Div(w_3088, ((V)2))), R.Add(y_3087, R.Div(h_3089, ((V)2))), R.Div(w_3088, ((V)2)), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
}
else
{
#line 1384 "platform"
R.CallM(c_3084, KG.k_roundRect, x_3086, y_3087, w_3088, h_3089, ((V)2));
}
#line 1384 "platform"
R.CallM(c_3084, KG.k_fill);
#line 1384 "platform"
R.Set(c_3084, KG.k_strokeStyle, ((V)"#fff"));
#line 1384 "platform"
R.Set(c_3084, KG.k_lineWidth, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)(1.5D)), R.Mul(w_3088, ((V)(0.14D)))));
#line 1384 "platform"
R.CallM(c_3084, KG.k_beginPath);
#line 1384 "platform"
if (R.SEq(t_3091, ((V)"radio")))
{
#line 1384 "platform"
R.Set(c_3084, KG.k_fillStyle, ((V)"#fff"));
#line 1384 "platform"
R.CallM(c_3084, KG.k_arc, R.Add(x_3086, R.Div(w_3088, ((V)2))), R.Add(y_3087, R.Div(h_3089, ((V)2))), R.Mul(w_3088, ((V)(0.2D))), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
#line 1384 "platform"
R.CallM(c_3084, KG.k_fill);
}
else
{
#line 1384 "platform"
R.CallM(c_3084, KG.k_moveTo, R.Add(x_3086, R.Mul(w_3088, ((V)(0.22D)))), R.Add(y_3087, R.Mul(h_3089, ((V)(0.52D)))));
#line 1384 "platform"
R.CallM(c_3084, KG.k_lineTo, R.Add(x_3086, R.Mul(w_3088, ((V)(0.42D)))), R.Add(y_3087, R.Mul(h_3089, ((V)(0.72D)))));
#line 1384 "platform"
R.CallM(c_3084, KG.k_lineTo, R.Add(x_3086, R.Mul(w_3088, ((V)(0.78D)))), R.Add(y_3087, R.Mul(h_3089, ((V)(0.3D)))));
#line 1384 "platform"
R.CallM(c_3084, KG.k_stroke);
}
}
else
{
#line 1384 "platform"
R.Set(c_3084, KG.k_strokeStyle, ((V)"#767676"));
#line 1384 "platform"
R.Set(c_3084, KG.k_lineWidth, ((V)1));
#line 1384 "platform"
R.CallM(c_3084, KG.k_beginPath);
#line 1384 "platform"
if (R.SEq(t_3091, ((V)"radio")))
{
#line 1384 "platform"
R.CallM(c_3084, KG.k_arc, R.Add(x_3086, R.Div(w_3088, ((V)2))), R.Add(y_3087, R.Div(h_3089, ((V)2))), R.Sub(R.Div(w_3088, ((V)2)), ((V)(0.5D))), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
}
else
{
#line 1384 "platform"
R.CallM(c_3084, KG.k_roundRect, R.Add(x_3086, ((V)(0.5D))), R.Add(y_3087, ((V)(0.5D))), R.Sub(w_3088, ((V)1)), R.Sub(h_3089, ((V)1)), ((V)2));
}
#line 1384 "platform"
R.CallM(c_3084, KG.k_stroke);
}
#line 1384 "platform"
R.CallM(c_3084, KG.k_restore);
#line 1384 "platform"
return V.Undef;
}
#line 1385 "platform"
font_3092 = R.Call(__fontOf_196, V.Undef, cs_3090);
#line 1385 "platform"
fm_3093 = R.Call(__fontMetrics_198, V.Undef, font_3092);
#line 1385 "platform"
R.CallM(c_3084, KG.k_save);
#line 1385 "platform"
R.CallM(c_3084, KG.k_beginPath);
#line 1385 "platform"
R.CallM(c_3084, KG.k_rect, x_3086, y_3087, w_3088, h_3089);
#line 1385 "platform"
R.CallM(c_3084, KG.k_clip);
#line 1385 "platform"
R.Set(c_3084, KG.k_font, font_3092);
#line 1385 "platform"
R.Set(c_3084, KG.k_textBaseline, ((V)"alphabetic"));
#line 1385 "platform"
base_3094 = R.Add(R.Add(y_3087, R.Div(R.Sub(h_3089, R.Add(R.Get(fm_3093, KG.k_asc), R.Get(fm_3093, KG.k_desc))), ((V)2))), R.Get(fm_3093, KG.k_asc));
#line 1385 "platform"
txt_3095 = R.Get(e_3085, KG.k_value);
#line 1385 "platform"
col_3096 = R.Get(cs_3090, KG.k_color);
#line 1385 "platform"
if (!R.T(txt_3095))
{
#line 1385 "platform"
txt_3095 = R.Get(e_3085, KG.k_placeholder);
#line 1385 "platform"
col_3096 = ((V)"#757575");
}
#line 1386 "platform"
ta_3097 = R.Get(cs_3090, KG.k269_text_u2dalign);
#line 1386 "platform"
tx_3098 = x_3086;
#line 1386 "platform"
tw_3099 = R.Call(__textW_200, V.Undef, font_3092, txt_3095, R.Call(__ls_201, V.Undef, cs_3090));
#line 1386 "platform"
if (R.SEq(ta_3097, ((V)"center")))
{
#line 1386 "platform"
tx_3098 = R.Add(x_3086, R.Div(R.Sub(w_3088, tw_3099), ((V)2)));
}
else
{
#line 1386 "platform"
if ((R.SEq(ta_3097, ((V)"right")) || R.SEq(ta_3097, ((V)"end"))))
{
#line 1386 "platform"
tx_3098 = R.Sub(R.Add(x_3086, w_3088), tw_3099);
}
}
#line 1387 "platform"
focused_3100 = V.Bool(R.SEq(R.Get(document_385, KG.k_activeElement), e_3085));
#line 1387 "platform"
if ((R.T(focused_3100) && R.T(R.Get(e_3085, KG.k_value))))
{
V vw_3110 = default;
#line 1387 "platform"
vw_3110 = R.Call(__textW_200, V.Undef, font_3092, R.Get(e_3085, KG.k_value), R.Call(__ls_201, V.Undef, cs_3090));
#line 1387 "platform"
if (R.Gt(vw_3110, R.Sub(w_3088, ((V)2))))
{
#line 1387 "platform"
tx_3098 = R.Sub(R.Sub(R.Add(x_3086, w_3088), ((V)2)), vw_3110);
}
}
#line 1388 "platform"
R.Set(c_3084, KG.k_fillStyle, col_3096);
#line 1388 "platform"
R.CallM(c_3084, KG.k__letterSpacing, R.Call(__ls_201, V.Undef, cs_3090));
#line 1388 "platform"
R.CallM(c_3084, KG.k_fillText, txt_3095, tx_3098, base_3094);
#line 1388 "platform"
R.CallM(c_3084, KG.k__letterSpacing, ((V)0));
#line 1389 "platform"
if ((R.T(focused_3100) && R.SEq(R.Mod(R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(__nowMs_260, ((V)530))), ((V)2)), ((V)0))))
{
V cx2_3111 = default;
#line 1389 "platform"
cx2_3111 = (R.T(R.Get(e_3085, KG.k_value)) ? R.Add(R.Add(tx_3098, R.Call(__textW_200, V.Undef, font_3092, R.Get(e_3085, KG.k_value), R.Call(__ls_201, V.Undef, cs_3090))), ((V)1)) : R.Add(tx_3098, (R.SEq(ta_3097, ((V)"center")) ? R.Add(R.Sub(R.Div(tw_3099, ((V)2)), R.Div(R.Call(__textW_200, V.Undef, font_3092, txt_3095, ((V)0)), ((V)2))), (R.T(R.Get(e_3085, KG.k_value)) ? ((V)0) : ((V)0))) : ((V)0))));
#line 1389 "platform"
R.Set(c_3084, KG.k_fillStyle, ((R.T(R.Get(cs_3090, KG.k436_caret_u2dcolor)) && R.SNe(R.Get(cs_3090, KG.k436_caret_u2dcolor), ((V)"auto"))) ? R.Get(cs_3090, KG.k436_caret_u2dcolor) : R.Get(cs_3090, KG.k_color)));
#line 1389 "platform"
R.CallM(c_3084, KG.k_fillRect, (R.T(R.Get(e_3085, KG.k_value)) ? cx2_3111 : (R.SEq(ta_3097, ((V)"center")) ? R.Add(x_3086, R.Div(w_3088, ((V)2))) : x_3086)), R.Sub(base_3094, R.Get(fm_3093, KG.k_asc)), ((V)(1.2D)), R.Add(R.Get(fm_3093, KG.k_asc), R.Get(fm_3093, KG.k_desc)));
}
#line 1389 "platform"
if (R.T(focused_3100))
{
#line 1389 "platform"
__anyAnim_259 = V.True;
}
#line 1389 "platform"
R.CallM(c_3084, KG.k_restore);
return V.Undef;
}));
#line 1390 "platform"
__paintSelect_308 = R.Ctor(R.Fn("__paintSelect", 6, (V th4272, V c_3112, V e_3113, V x_3114, V y_3115, V w_3116, V h_3117) => {
V cs_3118 = default;
V font_3119 = default;
V fm_3120 = default;
V o_3121 = default;
V txt_3122 = default;
V ax_3123 = default;
V ay_3124 = default;
#line 1390 "platform"
cs_3118 = R.Get(e_3113, KG.k__cs);
#line 1390 "platform"
font_3119 = R.Call(__fontOf_196, V.Undef, cs_3118);
#line 1390 "platform"
fm_3120 = R.Call(__fontMetrics_198, V.Undef, font_3119);
#line 1390 "platform"
o_3121 = R.GetI(R.Get(e_3113, KG.k_options), R.Get(e_3113, KG.k_selectedIndex));
#line 1390 "platform"
txt_3122 = (R.T(o_3121) ? R.Get(o_3121, KG.k_textContent) : ((V)""));
#line 1390 "platform"
R.CallM(c_3112, KG.k_save);
#line 1390 "platform"
R.CallM(c_3112, KG.k_beginPath);
#line 1390 "platform"
R.CallM(c_3112, KG.k_rect, x_3114, y_3115, w_3116, h_3117);
#line 1390 "platform"
R.CallM(c_3112, KG.k_clip);
#line 1390 "platform"
R.Set(c_3112, KG.k_font, font_3119);
#line 1390 "platform"
R.Set(c_3112, KG.k_fillStyle, R.Get(cs_3118, KG.k_color));
#line 1390 "platform"
R.Set(c_3112, KG.k_textBaseline, ((V)"alphabetic"));
#line 1390 "platform"
R.CallM(c_3112, KG.k_fillText, txt_3122, x_3114, R.Add(R.Add(y_3115, R.Div(R.Sub(h_3117, R.Add(R.Get(fm_3120, KG.k_asc), R.Get(fm_3120, KG.k_desc))), ((V)2))), R.Get(fm_3120, KG.k_asc)));
#line 1390 "platform"
R.CallM(c_3112, KG.k_restore);
#line 1391 "platform"
R.CallM(c_3112, KG.k_save);
#line 1391 "platform"
R.Set(c_3112, KG.k_fillStyle, R.Get(cs_3118, KG.k_color));
#line 1391 "platform"
ax_3123 = R.Sub(R.Add(x_3114, w_3116), ((V)10));
ay_3124 = R.Add(y_3115, R.Div(h_3117, ((V)2)));
#line 1391 "platform"
R.CallM(c_3112, KG.k_beginPath);
#line 1391 "platform"
R.CallM(c_3112, KG.k_moveTo, R.Sub(ax_3123, ((V)4)), R.Sub(ay_3124, ((V)2)));
#line 1391 "platform"
R.CallM(c_3112, KG.k_lineTo, R.Add(ax_3123, ((V)4)), R.Sub(ay_3124, ((V)2)));
#line 1391 "platform"
R.CallM(c_3112, KG.k_lineTo, ax_3123, R.Add(ay_3124, ((V)3)));
#line 1391 "platform"
R.CallM(c_3112, KG.k_closePath);
#line 1391 "platform"
R.CallM(c_3112, KG.k_fill);
#line 1391 "platform"
R.CallM(c_3112, KG.k_restore);
return V.Undef;
}));
#line 1393 "platform"
__hitPush_309 = R.Ctor(R.Fn("__hitPush", 6, (V th4273, V c_3125, V el_3126, V x_3127, V y_3128, V w_3129, V h_3130) => {
V m_3131 = default;
V dpr_3132 = default;
V mm_3133 = default;
#line 1393 "platform"
if ((R.T(el_3126) && R.T(R.Get(el_3126, KG.k__pseudo))))
{
#line 1393 "platform"
el_3126 = R.Get(el_3126, KG.k_parentNode);
}
#line 1393 "platform"
if (((!R.T(el_3126) || R.Le(w_3129, ((V)0))) || R.Le(h_3130, ((V)0))))
{
#line 1393 "platform"
return V.Undef;
}
#line 1393 "platform"
m_3131 = R.CallM(R.Get(R.Get(c_3125, KG.k__s), KG.k_m), KG.k_slice);
#line 1393 "platform"
dpr_3132 = __dprUI_261;
#line 1393 "platform"
mm_3133 = ((V)R.Arr(R.Div(R.GetI(m_3131, ((V)0)), dpr_3132), R.Div(R.GetI(m_3131, ((V)1)), dpr_3132), R.Div(R.GetI(m_3131, ((V)2)), dpr_3132), R.Div(R.GetI(m_3131, ((V)3)), dpr_3132), R.Div(R.GetI(m_3131, ((V)4)), dpr_3132), R.Div(R.GetI(m_3131, ((V)5)), dpr_3132)));
#line 1393 "platform"
R.CallM(__hitList_257, KG.k_push, ((V)JsObject.New().P(KG.k_el, el_3126).P(KG.k_x, x_3127).P(KG.k_y, y_3128).P(KG.k_w, w_3129).P(KG.k_h, h_3130).P(KG.k_m, mm_3133).P(KG.k_clips, R.Get(R.Get(c_3125, KG.k__s), KG.k_clips))));
return V.Undef;
}));
#line 1394 "platform"
__hitTest_310 = R.Ctor(R.Fn("__hitTest", 2, (V th4274, V px_3134, V py_3135) => {
#line 1394 "platform"
if ((R.T(__paintDirty_254) || R.SNe(__layoutVer_188, __domVersion_75)))
{
#line 1394 "platform"
R.Call(__renderUI_283, V.Undef, V.True);
}
#line 1394 "platform"
{
V i_3136 = default;
i_3136 = R.Sub(R.Get(__hitList_257, KG.k_length), ((V)1));
for (; R.Ge(i_3136, ((V)0)); R.PostInc(ref i_3136, -1))
{
V r_3137 = default;
V el_3138 = default;
V cs_3139 = default;
V inv_3140 = default;
V lx_3141 = default;
V ly_3142 = default;
V ok_3143 = default;
#line 1394 "platform"
r_3137 = R.GetI(__hitList_257, i_3136);
#line 1394 "platform"
el_3138 = R.Get(r_3137, KG.k_el);
#line 1394 "platform"
if (!R.T(R.Get(el_3138, KG.k_isConnected)))
{
#line 1394 "platform"
continue;
}
#line 1394 "platform"
cs_3139 = R.Get(el_3138, KG.k__cs);
#line 1394 "platform"
if (((!R.T(cs_3139) || R.SEq(R.Get(cs_3139, KG.k438_pointer_u2deven), ((V)"none"))) || R.SEq(R.Get(cs_3139, KG.k_visibility), ((V)"hidden"))))
{
#line 1394 "platform"
continue;
}
#line 1395 "platform"
inv_3140 = R.Call(__invM_311, V.Undef, R.Get(r_3137, KG.k_m));
#line 1395 "platform"
if (!R.T(inv_3140))
{
#line 1395 "platform"
continue;
}
#line 1395 "platform"
lx_3141 = R.Add(R.Add(R.Mul(R.GetI(inv_3140, ((V)0)), px_3134), R.Mul(R.GetI(inv_3140, ((V)2)), py_3135)), R.GetI(inv_3140, ((V)4)));
ly_3142 = R.Add(R.Add(R.Mul(R.GetI(inv_3140, ((V)1)), px_3134), R.Mul(R.GetI(inv_3140, ((V)3)), py_3135)), R.GetI(inv_3140, ((V)5)));
#line 1395 "platform"
if ((((R.Lt(lx_3141, R.Get(r_3137, KG.k_x)) || R.Lt(ly_3142, R.Get(r_3137, KG.k_y))) || R.Gt(lx_3141, R.Add(R.Get(r_3137, KG.k_x), R.Get(r_3137, KG.k_w)))) || R.Gt(ly_3142, R.Add(R.Get(r_3137, KG.k_y), R.Get(r_3137, KG.k_h)))))
{
#line 1395 "platform"
continue;
}
#line 1396 "platform"
ok_3143 = V.True;
#line 1396 "platform"
{
foreach (V _it4275 in R.Iter(R.Get(r_3137, KG.k_clips)))
{
V cl_3144 = default;
cl_3144 = _it4275;
{
V ci_3145 = default;
V qx_3146 = default;
V qy_3147 = default;
#line 1396 "platform"
ci_3145 = R.Call(__invM_311, V.Undef, R.Get(cl_3144, KG.k_m));
#line 1396 "platform"
qx_3146 = R.Add(R.Add(R.Mul(R.GetI(ci_3145, ((V)0)), px_3134), R.Mul(R.GetI(ci_3145, ((V)2)), py_3135)), R.GetI(ci_3145, ((V)4)));
qy_3147 = R.Add(R.Add(R.Mul(R.GetI(ci_3145, ((V)1)), px_3134), R.Mul(R.GetI(ci_3145, ((V)3)), py_3135)), R.GetI(ci_3145, ((V)5)));
#line 1396 "platform"
if ((((R.Lt(qx_3146, R.Get(cl_3144, KG.k_x)) || R.Lt(qy_3147, R.Get(cl_3144, KG.k_y))) || R.Gt(qx_3146, R.Add(R.Get(cl_3144, KG.k_x), R.Get(cl_3144, KG.k_w)))) || R.Gt(qy_3147, R.Add(R.Get(cl_3144, KG.k_y), R.Get(cl_3144, KG.k_h)))))
{
#line 1396 "platform"
ok_3143 = V.False;
#line 1396 "platform"
break;
}
}
}
}
#line 1396 "platform"
if (!R.T(ok_3143))
{
#line 1396 "platform"
continue;
}
#line 1398 "platform"
return el_3138;
}
}
#line 1399 "platform"
return R.Get(document_385, KG.k_body);
return V.Undef;
}));
#line 1400 "platform"
__invM_311 = R.Ctor(R.Fn("__invM", 1, (V th4276, V m_3148) => {
V det_3149 = default;
#line 1400 "platform"
det_3149 = R.Sub(R.Mul(R.GetI(m_3148, ((V)0)), R.GetI(m_3148, ((V)3))), R.Mul(R.GetI(m_3148, ((V)1)), R.GetI(m_3148, ((V)2))));
#line 1400 "platform"
if (!R.T(det_3149))
{
#line 1400 "platform"
return V.Null;
}
#line 1400 "platform"
return ((V)R.Arr(R.Div(R.GetI(m_3148, ((V)3)), det_3149), R.Div(R.Neg(R.GetI(m_3148, ((V)1))), det_3149), R.Div(R.Neg(R.GetI(m_3148, ((V)2))), det_3149), R.Div(R.GetI(m_3148, ((V)0)), det_3149), R.Div(R.Sub(R.Mul(R.GetI(m_3148, ((V)2)), R.GetI(m_3148, ((V)5))), R.Mul(R.GetI(m_3148, ((V)3)), R.GetI(m_3148, ((V)4)))), det_3149), R.Div(R.Sub(R.Mul(R.GetI(m_3148, ((V)1)), R.GetI(m_3148, ((V)4))), R.Mul(R.GetI(m_3148, ((V)0)), R.GetI(m_3148, ((V)5)))), det_3149)));
return V.Undef;
}));
#line 1402 "platform"
__mMul_312 = R.Ctor(R.Fn("__mMul", 2, (V th4277, V A_3150, V B_3151) => {
#line 1402 "platform"
return ((V)R.Arr(R.Add(R.Mul(R.GetI(A_3150, ((V)0)), R.GetI(B_3151, ((V)0))), R.Mul(R.GetI(A_3150, ((V)2)), R.GetI(B_3151, ((V)1)))), R.Add(R.Mul(R.GetI(A_3150, ((V)1)), R.GetI(B_3151, ((V)0))), R.Mul(R.GetI(A_3150, ((V)3)), R.GetI(B_3151, ((V)1)))), R.Add(R.Mul(R.GetI(A_3150, ((V)0)), R.GetI(B_3151, ((V)2))), R.Mul(R.GetI(A_3150, ((V)2)), R.GetI(B_3151, ((V)3)))), R.Add(R.Mul(R.GetI(A_3150, ((V)1)), R.GetI(B_3151, ((V)2))), R.Mul(R.GetI(A_3150, ((V)3)), R.GetI(B_3151, ((V)3)))), R.Add(R.Add(R.Mul(R.GetI(A_3150, ((V)0)), R.GetI(B_3151, ((V)4))), R.Mul(R.GetI(A_3150, ((V)2)), R.GetI(B_3151, ((V)5)))), R.GetI(A_3150, ((V)4))), R.Add(R.Add(R.Mul(R.GetI(A_3150, ((V)1)), R.GetI(B_3151, ((V)4))), R.Mul(R.GetI(A_3150, ((V)3)), R.GetI(B_3151, ((V)5)))), R.GetI(A_3150, ((V)5)))));
return V.Undef;
}));
#line 1403 "platform"
__tfMatrix_313 = R.Ctor(R.Fn("__tfMatrix", 1, (V th4278, V e_3152) => {
V _t4283 = default, _t4284 = default, _t4285 = default;
V cs_3153 = default;
V b_3154 = default;
V tf_3155 = default;
V av_3156 = default;
V rec_3157 = default;
V o_3158 = default;
V ox_3159 = default;
V oy_3160 = default;
#line 1403 "platform"
cs_3153 = R.Get(e_3152, KG.k__cs);
b_3154 = R.Get(e_3152, KG.k__box);
#line 1403 "platform"
tf_3155 = R.Get(cs_3153, KG.k_transform);
#line 1403 "platform"
av_3156 = (R.T(R.CallM(__animState_263, KG.k_has, e_3152)) ? R.Call(__animValues_270, V.Undef, e_3152, cs_3153) : V.Null);
#line 1403 "platform"
if ((R.T(av_3156) && !(R.Get(av_3156, KG.k_transform)).IsNullish))
{
#line 1403 "platform"
tf_3155 = R.Get(av_3156, KG.k_transform);
}
#line 1403 "platform"
if ((!R.T(tf_3155) || R.SEq(tf_3155, ((V)"none"))))
{
#line 1403 "platform"
return V.Null;
}
#line 1404 "platform"
rec_3157 = ((V)JsObject.New().P(KG.k_m, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0)))).P(KG.k_translate, R.Ctor(R.Fn("translate", 2, (V th4279, V x_3161, V y_3162) => {
#line 1404 "platform"
R.Set(th4279, KG.k_m, R.Call(__mMul_312, V.Undef, R.Get(th4279, KG.k_m), ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), x_3161, y_3162))));
return V.Undef;
}))).P(KG.k_scale, R.Ctor(R.Fn("scale", 2, (V th4280, V x_3163, V y_3164) => {
#line 1404 "platform"
R.Set(th4280, KG.k_m, R.Call(__mMul_312, V.Undef, R.Get(th4280, KG.k_m), ((V)R.Arr(x_3163, ((V)0), ((V)0), y_3164, ((V)0), ((V)0)))));
return V.Undef;
}))).P(KG.k_rotate, R.Ctor(R.Fn("rotate", 1, (V th4281, V a_3165) => {
V c_3166 = default;
V s_3167 = default;
#line 1404 "platform"
c_3166 = R.CallM(GL.c_Math.Get(), KG.k_cos, a_3165);
s_3167 = R.CallM(GL.c_Math.Get(), KG.k_sin, a_3165);
#line 1404 "platform"
R.Set(th4281, KG.k_m, R.Call(__mMul_312, V.Undef, R.Get(th4281, KG.k_m), ((V)R.Arr(c_3166, s_3167, R.Neg(s_3167), c_3166, ((V)0), ((V)0)))));
return V.Undef;
}))).P(KG.k_transform, R.Ctor(R.Fn("transform", 6, (V th4282, V a_3168, V b2_3169, V c_3170, V d_3171, V e2_3172, V f_3173) => {
#line 1404 "platform"
R.Set(th4282, KG.k_m, R.Call(__mMul_312, V.Undef, R.Get(th4282, KG.k_m), ((V)R.Arr(a_3168, b2_3169, c_3170, d_3171, e2_3172, f_3173))));
return V.Undef;
}))));
#line 1405 "platform"
o_3158 = R.Call(__splitTop_148, V.Undef, (R.T(_t4283 = R.Get(cs_3153, KG.k378_transform_u2dor)) ? _t4283 : ((V)"50% 50%")), ((V)" "));
#line 1405 "platform"
ox_3159 = R.Add(R.Get(b_3154, KG.k_bx), R.Call(__px_195, V.Undef, (R.T(_t4284 = R.GetI(o_3158, ((V)0))) ? _t4284 : ((V)"50%")), ((V)JsObject.New().P(KG.k_pct, R.Get(b_3154, KG.k_bw)).P(KG.k_fs, R.Get(cs_3153, KG.k___fs)))));
oy_3160 = R.Add(R.Get(b_3154, KG.k_by), R.Call(__px_195, V.Undef, (R.T(_t4285 = R.GetI(o_3158, ((V)1))) ? _t4285 : ((V)"50%")), ((V)JsObject.New().P(KG.k_pct, R.Get(b_3154, KG.k_bh)).P(KG.k_fs, R.Get(cs_3153, KG.k___fs)))));
#line 1405 "platform"
R.CallM(rec_3157, KG.k_translate, ox_3159, oy_3160);
#line 1405 "platform"
R.Call(__applyTransform_302, V.Undef, rec_3157, tf_3155, b_3154);
#line 1405 "platform"
R.CallM(rec_3157, KG.k_translate, R.Neg(ox_3159), R.Neg(oy_3160));
#line 1405 "platform"
return R.Get(rec_3157, KG.k_m);
return V.Undef;
}));
#line 1406 "platform"
__visualRect_314 = R.Ctor(R.Fn("__visualRect", 1, (V th4286, V el_3174) => {
V _t4289 = default, _t4290 = default;
V b_3175 = default;
V pts_3176 = default;
V ap_3177 = default;
V n_3178 = default;
V fixed_3179 = default;
V xs_3180 = default;
V ys_3181 = default;
V x_3182 = default;
V y_3183 = default;
#line 1406 "platform"
b_3175 = R.Get(el_3174, KG.k__box);
#line 1406 "platform"
pts_3176 = ((V)R.Arr(((V)R.Arr(R.Get(b_3175, KG.k_bx), R.Get(b_3175, KG.k_by))), ((V)R.Arr(R.Add(R.Get(b_3175, KG.k_bx), R.Get(b_3175, KG.k_bw)), R.Get(b_3175, KG.k_by))), ((V)R.Arr(R.Get(b_3175, KG.k_bx), R.Add(R.Get(b_3175, KG.k_by), R.Get(b_3175, KG.k_bh)))), ((V)R.Arr(R.Add(R.Get(b_3175, KG.k_bx), R.Get(b_3175, KG.k_bw)), R.Add(R.Get(b_3175, KG.k_by), R.Get(b_3175, KG.k_bh))))));
#line 1407 "platform"
ap_3177 = ((V)R.Fn("ap", 1, (V _ath4287, V m_3184) => {
#line 1407 "platform"
pts_3176 = R.CallM(pts_3176, KG.k_map, ((V)R.Fn("", 1, (V _ath4288, V p_3185) => {
return ((V)R.Arr(R.Add(R.Add(R.Mul(R.GetI(m_3184, ((V)0)), R.GetI(p_3185, ((V)0))), R.Mul(R.GetI(m_3184, ((V)2)), R.GetI(p_3185, ((V)1)))), R.GetI(m_3184, ((V)4))), R.Add(R.Add(R.Mul(R.GetI(m_3184, ((V)1)), R.GetI(p_3185, ((V)0))), R.Mul(R.GetI(m_3184, ((V)3)), R.GetI(p_3185, ((V)1)))), R.GetI(m_3184, ((V)5)))));
})));
return V.Undef;
}));
#line 1408 "platform"
n_3178 = el_3174;
fixed_3179 = V.False;
#line 1408 "platform"
while (((R.T(n_3178) && R.SEq(R.Get(n_3178, KG.k_nodeType), ((V)1))) && R.T(R.Get(n_3178, KG.k__box))))
{
V m_3186 = default;
#line 1408 "platform"
if (((R.SNe(n_3178, el_3174) && !R.T(fixed_3179)) && (R.T(R.Get(n_3178, KG.k_scrollLeft_)) || R.T(R.Get(n_3178, KG.k_scrollTop_)))))
{
#line 1408 "platform"
R.Call(ap_3177, V.Undef, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), R.Neg((R.T(_t4289 = R.Get(n_3178, KG.k_scrollLeft_)) ? _t4289 : ((V)0))), R.Neg((R.T(_t4290 = R.Get(n_3178, KG.k_scrollTop_)) ? _t4290 : ((V)0))))));
}
#line 1408 "platform"
m_3186 = R.Call(__tfMatrix_313, V.Undef, n_3178);
#line 1408 "platform"
if (R.T(m_3186))
{
#line 1408 "platform"
R.Call(ap_3177, V.Undef, m_3186);
}
#line 1408 "platform"
if (R.SEq(R.Get(R.Get(n_3178, KG.k__cs), KG.k_position), ((V)"fixed")))
{
#line 1408 "platform"
fixed_3179 = V.True;
}
#line 1408 "platform"
n_3178 = R.Get(n_3178, KG.k_parentNode);
}
#line 1409 "platform"
xs_3180 = R.CallM(pts_3176, KG.k_map, ((V)R.Fn("", 1, (V _ath4291, V p_3187) => {
return R.GetI(p_3187, ((V)0));
})));
ys_3181 = R.CallM(pts_3176, KG.k_map, ((V)R.Fn("", 1, (V _ath4292, V p_3188) => {
return R.GetI(p_3188, ((V)1));
})));
#line 1409 "platform"
x_3182 = R.CallMA(GL.c_Math.Get(), KG.k_min, R.ArgsSpread(R.Sp(xs_3180)));
y_3183 = R.CallMA(GL.c_Math.Get(), KG.k_min, R.ArgsSpread(R.Sp(ys_3181)));
#line 1409 "platform"
return ((V)R.Arr(x_3182, y_3183, R.Sub(R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Sp(xs_3180))), x_3182), R.Sub(R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Sp(ys_3181))), y_3183)));
return V.Undef;
}));
#line 1418 "platform"
__mods_321 = R.Ctor(R.Fn("__mods", 1, (V th4293, V o_3189) => {
#line 1418 "platform"
return ((V)JsObject.New().P(KG.k_shiftKey, V.Bool(!!R.T(R.Get(o_3189, KG.k_sh)))).P(KG.k_ctrlKey, V.Bool(!!R.T(R.Get(o_3189, KG.k_ct)))).P(KG.k_altKey, V.Bool(!!R.T(R.Get(o_3189, KG.k_al)))).P(KG.k_metaKey, V.False));
return V.Undef;
}));
#line 1419 "platform"
__mkTouch_322 = R.Ctor(R.Fn("__mkTouch", 1, (V th4294, V p_3190) => {
#line 1419 "platform"
return R.New(Touch_84, ((V)JsObject.New().P(KG.k_identifier, R.Get(p_3190, KG.k_id)).P(KG.k_target, R.Get(p_3190, KG.k_target)).P(KG.k_clientX, R.Get(p_3190, KG.k_x)).P(KG.k_clientY, R.Get(p_3190, KG.k_y)).P(KG.k_pageX, R.Get(p_3190, KG.k_x)).P(KG.k_pageY, R.Get(p_3190, KG.k_y)).P(KG.k_screenX, R.Get(p_3190, KG.k_x)).P(KG.k_screenY, R.Get(p_3190, KG.k_y)).P(KG.k_radiusX, ((V)10)).P(KG.k_radiusY, ((V)10)).P(KG.k_force, ((V)1))));
return V.Undef;
}));
#line 1420 "platform"
__touchEv_323 = R.Ctor(R.Fn("__touchEv", 3, (V th4295, V type_3191, V p_3192, V changed_3193) => {
V all_3194 = default;
V tgt_3195 = default;
V ch_3196 = default;
#line 1420 "platform"
all_3194 = R.CallM(__touchList_316, KG.k_map, __mkTouch_322);
#line 1420 "platform"
tgt_3195 = R.CallM(all_3194, KG.k_filter, ((V)R.Fn("", 1, (V _ath4296, V t_3197) => {
return V.Bool(R.SEq(R.Get(t_3197, KG.k_target), R.Get(p_3192, KG.k_target)));
})));
#line 1420 "platform"
ch_3196 = R.CallM(changed_3193, KG.k_map, __mkTouch_322);
#line 1420 "platform"
return R.New(TouchEvent_86, type_3191, ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_touches, R.New(TouchList_85, all_3194)).P(KG.k_targetTouches, R.New(TouchList_85, tgt_3195)).P(KG.k_changedTouches, R.New(TouchList_85, ch_3196))));
return V.Undef;
}));
#line 1421 "platform"
__ptrEv_324 = R.Ctor(R.Fn("__ptrEv", 3, (V th4297, V type_3198, V p_3199, V extra_3200) => {
V _t4298 = default, _t4299 = default, _t4300 = default, _t4301 = default;
V o_3201 = default;
#line 1421 "platform"
o_3201 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New().P(KG.k_bubbles, (R.T(_t4298 = V.Bool(R.SNe(type_3198, ((V)"pointerenter")))) ? V.Bool(R.SNe(type_3198, ((V)"pointerleave"))) : _t4298)).P(KG.k_cancelable, (R.T(_t4299 = (R.T(_t4300 = V.Bool(R.SNe(type_3198, ((V)"pointercancel")))) ? V.Bool(R.SNe(type_3198, ((V)"pointerenter"))) : _t4300)) ? V.Bool(R.SNe(type_3198, ((V)"pointerleave"))) : _t4299)).P(KG.k_clientX, R.Get(p_3199, KG.k_x)).P(KG.k_clientY, R.Get(p_3199, KG.k_y)).P(KG.k_screenX, R.Get(p_3199, KG.k_x)).P(KG.k_screenY, R.Get(p_3199, KG.k_y)).P(KG.k_pageX, R.Get(p_3199, KG.k_x)).P(KG.k_pageY, R.Get(p_3199, KG.k_y)).P(KG.k_pointerId, R.Get(p_3199, KG.k_pid)).P(KG.k_pointerType, (R.T(R.Get(p_3199, KG.k_mouse)) ? ((V)"mouse") : ((V)"touch"))).P(KG.k_isPrimary, R.Get(p_3199, KG.k_primary)).P(KG.k_button, R.Get(p_3199, KG.k_btn)).P(KG.k_buttons, R.Get(p_3199, KG.k_buttons)).P(KG.k_width, (R.T(R.Get(p_3199, KG.k_mouse)) ? ((V)1) : ((V)20))).P(KG.k_height, (R.T(R.Get(p_3199, KG.k_mouse)) ? ((V)1) : ((V)20))).P(KG.k_pressure, (R.T(R.Get(p_3199, KG.k_buttons)) ? ((V)(0.5D)) : ((V)0)))), (R.T(_t4301 = extra_3200) ? _t4301 : ((V)JsObject.New())));
#line 1421 "platform"
return R.New(PointerEvent_81, type_3198, o_3201);
return V.Undef;
}));
#line 1422 "platform"
__mouseEv_325 = R.Ctor(R.Fn("__mouseEv", 3, (V th4302, V type_3202, V p_3203, V detail_3204) => {
V _t4303 = default, _t4304 = default;
#line 1422 "platform"
return R.New(MouseEvent_80, type_3202, ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_clientX, R.Get(p_3203, KG.k_x)).P(KG.k_clientY, R.Get(p_3203, KG.k_y)).P(KG.k_screenX, R.Get(p_3203, KG.k_x)).P(KG.k_screenY, R.Get(p_3203, KG.k_y)).P(KG.k_pageX, R.Get(p_3203, KG.k_x)).P(KG.k_pageY, R.Get(p_3203, KG.k_y)).P(KG.k_button, (R.T(_t4303 = R.Get(p_3203, KG.k_btn)) ? _t4303 : ((V)0))).P(KG.k_buttons, R.Get(p_3203, KG.k_buttons)).P(KG.k_detail, (R.T(_t4304 = detail_3204) ? _t4304 : ((V)1)))));
return V.Undef;
}));
#line 1423 "platform"
__ptrTarget_326 = R.Ctor(R.Fn("__ptrTarget", 1, (V th4305, V p_3205) => {
V cap_3206 = default;
#line 1423 "platform"
cap_3206 = R.CallM(__pointerCapture_141, KG.k_get, R.Get(p_3205, KG.k_pid));
#line 1423 "platform"
if ((R.T(cap_3206) && R.T(R.Get(cap_3206, KG.k_isConnected))))
{
#line 1423 "platform"
return cap_3206;
}
#line 1423 "platform"
return V.Null;
return V.Undef;
}));
#line 1424 "platform"
__setActive_327 = R.Ctor(R.Fn("__setActive", 1, (V th4306, V el_3207) => {
V s_3208 = default;
V n_3209 = default;
#line 1424 "platform"
s_3208 = R.New(GL.c_Set.Get());
#line 1424 "platform"
n_3209 = el_3207;
#line 1424 "platform"
while ((R.T(n_3209) && R.SEq(R.Get(n_3209, KG.k_nodeType), ((V)1))))
{
#line 1424 "platform"
R.CallM(s_3208, KG.k_add, n_3209);
#line 1424 "platform"
n_3209 = R.Get(n_3209, KG.k_parentNode);
}
#line 1424 "platform"
R.CallM(__activeSet_142, KG.k_clear);
#line 1424 "platform"
{
foreach (V _it4307 in R.Iter(s_3208))
{
V x_3210 = default;
x_3210 = _it4307;
{
#line 1424 "platform"
R.CallM(__activeSet_142, KG.k_add, x_3210);
}
}
}
#line 1424 "platform"
R.Call(__restyleState_329, V.Undef);
return V.Undef;
}));
#line 1425 "platform"
__clearActive_328 = R.Ctor(R.Fn("__clearActive", 0, (V th4308) => {
#line 1425 "platform"
if (R.T(R.Get(__activeSet_142, KG.k_size)))
{
#line 1425 "platform"
R.CallM(__activeSet_142, KG.k_clear);
#line 1425 "platform"
R.Call(__restyleState_329, V.Undef);
}
return V.Undef;
}));
#line 1426 "platform"
__restyleState_329 = R.Ctor(R.Fn("__restyleState", 0, (V th4309) => {
#line 1426 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
#line 1427 "platform"
__commonAncestor_330 = R.Ctor(R.Fn("__commonAncestor", 2, (V th4310, V a_3211, V b_3212) => {
V s_3213 = default;
V n_3214 = default;
#line 1427 "platform"
s_3213 = R.New(GL.c_Set.Get());
#line 1427 "platform"
n_3214 = a_3211;
#line 1427 "platform"
while (R.T(n_3214))
{
#line 1427 "platform"
R.CallM(s_3213, KG.k_add, n_3214);
#line 1427 "platform"
n_3214 = R.Get(n_3214, KG.k_parentNode);
}
#line 1427 "platform"
n_3214 = b_3212;
#line 1427 "platform"
while ((R.T(n_3214) && !R.T(R.CallM(s_3213, KG.k_has, n_3214))))
{
#line 1427 "platform"
n_3214 = R.Get(n_3214, KG.k_parentNode);
}
#line 1427 "platform"
return n_3214;
return V.Undef;
}));
#line 1428 "platform"
__focusable_331 = R.Ctor(R.Fn("__focusable", 1, (V th4311, V el_3215) => {
V n_3216 = default;
#line 1428 "platform"
n_3216 = el_3215;
#line 1428 "platform"
while ((R.T(n_3216) && R.SEq(R.Get(n_3216, KG.k_nodeType), ((V)1))))
{
V t_3217 = default;
#line 1428 "platform"
t_3217 = R.Get(n_3216, KG.k__tag);
#line 1428 "platform"
if (((((R.SEq(t_3217, ((V)"input")) || R.SEq(t_3217, ((V)"select"))) || R.SEq(t_3217, ((V)"textarea"))) || R.SEq(t_3217, ((V)"button"))) && !R.T(R.Get(n_3216, KG.k_disabled))))
{
#line 1428 "platform"
return n_3216;
}
#line 1428 "platform"
if ((R.T(R.Get(n_3216, KG.k_hasAttribute)) && R.T(R.CallM(n_3216, KG.k_hasAttribute, ((V)"tabindex")))))
{
#line 1428 "platform"
return n_3216;
}
#line 1428 "platform"
n_3216 = R.Get(n_3216, KG.k_parentNode);
}
#line 1428 "platform"
return V.Null;
return V.Undef;
}));
#line 1429 "platform"
__scrollableAt_332 = R.Ctor(R.Fn("__scrollableAt", 3, (V th4312, V el_3218, V dx_3219, V dy_3220) => {
V _t4313 = default, _t4314 = default;
V n_3221 = default;
#line 1429 "platform"
n_3221 = el_3218;
#line 1429 "platform"
while ((R.T(n_3221) && R.SEq(R.Get(n_3221, KG.k_nodeType), ((V)1))))
{
V cs_3222 = default;
V b_3223 = default;
#line 1429 "platform"
cs_3222 = R.Get(n_3221, KG.k__cs);
b_3223 = R.Get(n_3221, KG.k__box);
#line 1429 "platform"
if (((R.T(cs_3222) && R.T(b_3223)) && !R.T(R.Get(b_3223, KG.k_inl))))
{
V oy_3224 = default;
V ox_3225 = default;
#line 1429 "platform"
oy_3224 = (R.T(_t4313 = R.CallM(((V)R.Re("(auto|scroll)", "")), KG.k_test, R.Get(cs_3222, KG.k_overflowY))) ? V.Bool(R.Gt(R.Get(b_3223, KG.k_ch), R.Add(R.Get(b_3223, KG.k_ph), ((V)1)))) : _t4313);
ox_3225 = (R.T(_t4314 = R.CallM(((V)R.Re("(auto|scroll)", "")), KG.k_test, R.Get(cs_3222, KG.k_overflowX))) ? V.Bool(R.Gt(R.Get(b_3223, KG.k_cw), R.Add(R.Get(b_3223, KG.k_pw), ((V)1)))) : _t4314);
#line 1429 "platform"
if (((R.T(oy_3224) && R.Ge(R.CallM(GL.c_Math.Get(), KG.k_abs, dy_3220), R.CallM(GL.c_Math.Get(), KG.k_abs, dx_3219))) || (R.T(ox_3225) && R.Gt(R.CallM(GL.c_Math.Get(), KG.k_abs, dx_3219), R.CallM(GL.c_Math.Get(), KG.k_abs, dy_3220)))))
{
#line 1429 "platform"
return n_3221;
}
#line 1429 "platform"
if ((R.T(oy_3224) || R.T(ox_3225)))
{
}
}
#line 1429 "platform"
n_3221 = R.Get(n_3221, KG.k_parentNode);
}
#line 1430 "platform"
n_3221 = el_3218;
#line 1430 "platform"
while ((R.T(n_3221) && R.SEq(R.Get(n_3221, KG.k_nodeType), ((V)1))))
{
V cs_3226 = default;
V b_3227 = default;
#line 1430 "platform"
cs_3226 = R.Get(n_3221, KG.k__cs);
b_3227 = R.Get(n_3221, KG.k__box);
#line 1430 "platform"
if ((((R.T(cs_3226) && R.T(b_3227)) && !R.T(R.Get(b_3227, KG.k_inl))) && ((R.T(R.CallM(((V)R.Re("(auto|scroll)", "")), KG.k_test, R.Get(cs_3226, KG.k_overflowY))) && R.Gt(R.Get(b_3227, KG.k_ch), R.Add(R.Get(b_3227, KG.k_ph), ((V)1)))) || (R.T(R.CallM(((V)R.Re("(auto|scroll)", "")), KG.k_test, R.Get(cs_3226, KG.k_overflowX))) && R.Gt(R.Get(b_3227, KG.k_cw), R.Add(R.Get(b_3227, KG.k_pw), ((V)1)))))))
{
#line 1430 "platform"
return n_3221;
}
#line 1430 "platform"
n_3221 = R.Get(n_3221, KG.k_parentNode);
}
#line 1430 "platform"
return V.Null;
return V.Undef;
}));
#line 1431 "platform"
__scrollBy_333 = R.Ctor(R.Fn("__scrollBy", 3, (V th4315, V el_3228, V dx_3229, V dy_3230) => {
V _t4316 = default, _t4317 = default;
V b_3231 = default;
V ox_3232 = default;
V oy_3233 = default;
V nx_3234 = default;
V ny_3235 = default;
#line 1431 "platform"
b_3231 = R.Get(el_3228, KG.k__box);
#line 1431 "platform"
if (!R.T(b_3231))
{
#line 1431 "platform"
return V.False;
}
#line 1431 "platform"
ox_3232 = (R.T(_t4316 = R.Get(el_3228, KG.k_scrollLeft_)) ? _t4316 : ((V)0));
oy_3233 = (R.T(_t4317 = R.Get(el_3228, KG.k_scrollTop_)) ? _t4317 : ((V)0));
#line 1431 "platform"
nx_3234 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, R.Sub(R.Get(b_3231, KG.k_cw), R.Get(b_3231, KG.k_pw)), R.Add(ox_3232, dx_3229)));
ny_3235 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, R.Sub(R.Get(b_3231, KG.k_ch), R.Get(b_3231, KG.k_ph)), R.Add(oy_3233, dy_3230)));
#line 1431 "platform"
if ((R.SEq(nx_3234, ox_3232) && R.SEq(ny_3235, oy_3233)))
{
#line 1431 "platform"
return V.False;
}
#line 1431 "platform"
R.Set(el_3228, KG.k_scrollLeft_, nx_3234);
#line 1431 "platform"
R.Set(el_3228, KG.k_scrollTop_, ny_3235);
#line 1431 "platform"
R.Call(__touchPaint_262, V.Undef);
#line 1431 "platform"
R.CallM(el_3228, KG.k_dispatchEvent, R.New(Event_78, ((V)"scroll")));
#line 1431 "platform"
return V.True;
return V.Undef;
}));
#line 1432 "platform"
__rangeSet_334 = R.Ctor(R.Fn("__rangeSet", 2, (V th4318, V el_3236, V x_3237) => {
V _t4319 = default, _t4320 = default;
V b_3238 = default;
V mn_3239 = default;
V mx_3240 = default;
V st_3241 = default;
V r_3242 = default;
V cx_3243 = default;
V cw_3244 = default;
V sx_3245 = default;
V n_3246 = default;
V f_3247 = default;
V v_3248 = default;
V s_3249 = default;
#line 1432 "platform"
b_3238 = R.Get(el_3236, KG.k__box);
#line 1432 "platform"
if (!R.T(b_3238))
{
#line 1432 "platform"
return V.Undef;
}
#line 1432 "platform"
mn_3239 = (R.SEq(R.Get(el_3236, KG.k_min), ((V)"")) ? ((V)0) : R.Pos(R.Get(el_3236, KG.k_min)));
mx_3240 = (R.SEq(R.Get(el_3236, KG.k_max), ((V)"")) ? ((V)100) : R.Pos(R.Get(el_3236, KG.k_max)));
#line 1432 "platform"
st_3241 = ((R.SEq(R.Get(el_3236, KG.k_step), ((V)"")) || R.SEq(R.Get(el_3236, KG.k_step), ((V)"any"))) ? ((V)1) : (R.T(_t4319 = R.Pos(R.Get(el_3236, KG.k_step))) ? _t4319 : ((V)1)));
#line 1432 "platform"
r_3242 = ((V)8);
#line 1432 "platform"
cx_3243 = R.Add(R.Add(R.Add(R.Get(b_3238, KG.k_bx), R.Get(b_3238, KG.k_blw)), R.Get(b_3238, KG.k_pl)), r_3242);
cw_3244 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(R.Sub(R.Sub(R.Sub(R.Sub(R.Get(b_3238, KG.k_bw), R.Get(b_3238, KG.k_blw)), R.Get(b_3238, KG.k_brw)), R.Get(b_3238, KG.k_pl)), R.Get(b_3238, KG.k_pr)), R.Mul(r_3242, ((V)2))));
#line 1432 "platform"
sx_3245 = ((V)0);
#line 1432 "platform"
n_3246 = R.Get(el_3236, KG.k_parentNode);
#line 1432 "platform"
while ((R.T(n_3246) && R.SEq(R.Get(n_3246, KG.k_nodeType), ((V)1))))
{
#line 1432 "platform"
sx_3245 = R.Add(sx_3245, (R.T(_t4320 = R.Get(n_3246, KG.k_scrollLeft_)) ? _t4320 : ((V)0)));
#line 1432 "platform"
n_3246 = R.Get(n_3246, KG.k_parentNode);
}
#line 1432 "platform"
f_3247 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), R.Div(R.Sub(R.Add(x_3237, sx_3245), cx_3243), cw_3244)));
#line 1432 "platform"
v_3248 = R.Add(mn_3239, R.Mul(f_3247, R.Sub(mx_3240, mn_3239)));
#line 1432 "platform"
v_3248 = R.Add(R.Mul(R.CallM(GL.c_Math.Get(), KG.k_round, R.Div(R.Sub(v_3248, mn_3239), st_3241)), st_3241), mn_3239);
#line 1432 "platform"
v_3248 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_3239, R.CallM(GL.c_Math.Get(), KG.k_min, mx_3240, v_3248));
#line 1432 "platform"
s_3249 = R.Call(GL.c_String.Get(), V.Undef, R.Pos(R.CallM(v_3248, KG.k_toFixed, ((V)6))));
#line 1432 "platform"
if (R.SNe(R.Get(el_3236, KG.k_value), s_3249))
{
#line 1432 "platform"
R.Set(el_3236, KG.k_value, s_3249);
#line 1432 "platform"
R.CallM(el_3236, KG.k_dispatchEvent, R.New(Event_78, ((V)"input"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1432 "platform"
R.Call(__touchPaint_262, V.Undef);
}
return V.Undef;
}));
#line 1433 "platform"
__pDown_335 = R.Ctor(R.Fn("__pDown", 5, (V th4321, V id_3250, V x_3251, V y_3252, V mouse_3253, V btn_3254) => {
V _t4322 = default, _t4323 = default;
V target_3255 = default;
V primary_3256 = default;
V p_3257 = default;
V pd_3258 = default;
V f_3259 = default;
#line 1433 "platform"
if (R.T(__selPopup_318))
{
#line 1433 "platform"
R.Call(__selPopupTap_347, V.Undef, x_3251, y_3252);
#line 1433 "platform"
return V.Undef;
}
#line 1434 "platform"
if (R.T(__scrollFling_317))
{
#line 1434 "platform"
__scrollFling_317 = V.Null;
}
#line 1435 "platform"
target_3255 = R.Call(__hitTest_310, V.Undef, x_3251, y_3252);
#line 1435 "platform"
primary_3256 = (R.T(_t4322 = mouse_3253) ? _t4322 : V.Bool(R.SEq(R.Get(__touchList_316, KG.k_length), ((V)0))));
#line 1435 "platform"
p_3257 = ((V)JsObject.New().P(KG.k_id, id_3250).P(KG.k_pid, (R.T(mouse_3253) ? ((V)1) : R.Add(id_3250, ((V)2)))).P(KG.k_x, x_3251).P(KG.k_y, y_3252).P(KG.k_x0, x_3251).P(KG.k_y0, y_3252).P(KG.k_mouse, mouse_3253).P(KG.k_btn, (R.T(_t4323 = btn_3254) ? _t4323 : ((V)0))).P(KG.k_buttons, (R.T(mouse_3253) ? (R.SEq(btn_3254, ((V)2)) ? ((V)2) : (R.SEq(btn_3254, ((V)1)) ? ((V)4) : ((V)1))) : ((V)1))).P(KG.k_primary, primary_3256).P(KG.k_target, target_3255).P(KG.k_t0, R.CallM(GL.c_performance.Get(), KG.k_now)).P(KG.k_moved, V.False).P(KG.k_scrolling, V.Null).P(KG.k_cancelled, V.False).P(KG.k_touchPrevented, V.False).P(KG.k_range, V.Null).P(KG.k_lastX, x_3251).P(KG.k_lastY, y_3252).P(KG.k_vel, ((V)R.Arr(((V)0), ((V)0)))).P(KG.k_lastT, R.CallM(GL.c_performance.Get(), KG.k_now)));
#line 1435 "platform"
R.CallM(__ptr_315, KG.k_set, id_3250, p_3257);
#line 1436 "platform"
if (!R.T(mouse_3253))
{
#line 1436 "platform"
R.CallM(__touchList_316, KG.k_push, p_3257);
}
#line 1437 "platform"
pd_3258 = R.Call(__ptrEv_324, V.Undef, ((V)"pointerdown"), p_3257);
#line 1437 "platform"
R.CallM(target_3255, KG.k_dispatchEvent, pd_3258);
#line 1438 "platform"
if (!R.T(mouse_3253))
{
V te_3260 = default;
#line 1438 "platform"
if ((!R.T(R.CallM(__pointerCapture_141, KG.k_has, R.Get(p_3257, KG.k_pid))) && R.T(R.Get(target_3255, KG.k_isConnected))))
{
#line 1438 "platform"
R.CallM(__pointerCapture_141, KG.k_set, R.Get(p_3257, KG.k_pid), target_3255);
}
#line 1438 "platform"
te_3260 = R.Call(__touchEv_323, V.Undef, ((V)"touchstart"), p_3257, ((V)R.Arr(p_3257)));
#line 1438 "platform"
R.CallM(target_3255, KG.k_dispatchEvent, te_3260);
#line 1438 "platform"
if (R.T(R.Get(te_3260, KG.k_defaultPrevented)))
{
#line 1438 "platform"
R.Set(p_3257, KG.k_touchPrevented, V.True);
}
}
else
{
#line 1439 "platform"
if (!R.T(R.Get(pd_3258, KG.k_defaultPrevented)))
{
#line 1439 "platform"
R.CallM(target_3255, KG.k_dispatchEvent, R.Call(__mouseEv_325, V.Undef, ((V)"mousedown"), p_3257));
}
}
#line 1440 "platform"
R.Call(__setActive_327, V.Undef, target_3255);
#line 1441 "platform"
f_3259 = R.Call(__focusable_331, V.Undef, target_3255);
#line 1441 "platform"
if (R.SNe(f_3259, R.Get(document_385, KG.k__focus)))
{
#line 1441 "platform"
if (R.T(f_3259))
{
#line 1441 "platform"
R.Call(__setFocus_140, V.Undef, f_3259);
}
else
{
#line 1441 "platform"
if (R.T(R.Get(document_385, KG.k__focus)))
{
#line 1441 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
}
}
#line 1442 "platform"
if (((R.SEq(R.Get(target_3255, KG.k__tag), ((V)"input")) && R.SEq(R.Get(target_3255, KG.k_type), ((V)"range"))) && !R.T(R.Get(target_3255, KG.k_disabled))))
{
#line 1442 "platform"
R.Set(p_3257, KG.k_range, target_3255);
#line 1442 "platform"
if (R.T(mouse_3253))
{
#line 1442 "platform"
R.Call(__rangeSet_334, V.Undef, target_3255, x_3251);
}
}
return V.Undef;
}));
#line 1443 "platform"
__pMove_336 = R.Ctor(R.Fn("__pMove", 5, (V th4324, V id_3261, V x_3262, V y_3263, V mouse_3264, V buttons_3265) => {
V _t4325 = default;
V p_3266 = default;
V now_3267 = default;
V dt_3268 = default;
V dxs_3269 = default;
V dys_3270 = default;
V tgt_3271 = default;
#line 1443 "platform"
p_3266 = R.CallM(__ptr_315, KG.k_get, id_3261);
#line 1443 "platform"
if (!R.T(p_3266))
{
V t_3272 = default;
V hp_3273 = default;
#line 1443 "platform"
if (!R.T(mouse_3264))
{
#line 1443 "platform"
return V.Undef;
}
#line 1443 "platform"
t_3272 = R.Call(__hitTest_310, V.Undef, x_3262, y_3263);
#line 1443 "platform"
R.Call(__hover_339, V.Undef, t_3272);
#line 1443 "platform"
hp_3273 = ((V)JsObject.New().P(KG.k_pid, ((V)1)).P(KG.k_x, x_3262).P(KG.k_y, y_3263).P(KG.k_mouse, V.True).P(KG.k_btn, ((V)(-1))).P(KG.k_buttons, ((V)0)).P(KG.k_primary, V.True));
#line 1443 "platform"
R.CallM(t_3272, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointermove"), hp_3273));
#line 1443 "platform"
R.CallM(t_3272, KG.k_dispatchEvent, R.Call(__mouseEv_325, V.Undef, ((V)"mousemove"), hp_3273));
#line 1443 "platform"
return V.Undef;
}
#line 1444 "platform"
now_3267 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1444 "platform"
dt_3268 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(now_3267, R.Get(p_3266, KG.k_lastT)));
#line 1444 "platform"
R.Set(p_3266, KG.k_vel, ((V)R.Arr(R.Add(R.Mul(R.Mul(R.Div(R.Sub(x_3262, R.Get(p_3266, KG.k_lastX)), dt_3268), ((V)(16.67D))), ((V)(0.6D))), R.Mul(R.GetI(R.Get(p_3266, KG.k_vel), ((V)0)), ((V)(0.4D)))), R.Add(R.Mul(R.Mul(R.Div(R.Sub(y_3263, R.Get(p_3266, KG.k_lastY)), dt_3268), ((V)(16.67D))), ((V)(0.6D))), R.Mul(R.GetI(R.Get(p_3266, KG.k_vel), ((V)1)), ((V)(0.4D)))))));
#line 1445 "platform"
dxs_3269 = R.Sub(x_3262, R.Get(p_3266, KG.k_lastX));
dys_3270 = R.Sub(y_3263, R.Get(p_3266, KG.k_lastY));
#line 1445 "platform"
R.Set(p_3266, KG.k_lastX, x_3262);
#line 1445 "platform"
R.Set(p_3266, KG.k_lastY, y_3263);
#line 1445 "platform"
R.Set(p_3266, KG.k_lastT, now_3267);
#line 1445 "platform"
R.Set(p_3266, KG.k_x, x_3262);
#line 1445 "platform"
R.Set(p_3266, KG.k_y, y_3263);
#line 1446 "platform"
if ((!R.T(R.Get(p_3266, KG.k_moved)) && R.Gt(R.CallM(GL.c_Math.Get(), KG.k_hypot, R.Sub(x_3262, R.Get(p_3266, KG.k_x0)), R.Sub(y_3263, R.Get(p_3266, KG.k_y0))), __SLOP_320)))
{
#line 1446 "platform"
R.Set(p_3266, KG.k_moved, V.True);
}
#line 1447 "platform"
if (R.T(R.Get(p_3266, KG.k_scrolling)))
{
#line 1447 "platform"
R.Call(__scrollBy_333, V.Undef, R.Get(p_3266, KG.k_scrolling), R.Neg(dxs_3269), R.Neg(dys_3270));
#line 1447 "platform"
return V.Undef;
}
#line 1448 "platform"
if (R.T(R.Get(p_3266, KG.k_cancelled)))
{
#line 1448 "platform"
return V.Undef;
}
#line 1449 "platform"
tgt_3271 = (R.T(_t4325 = R.Call(__ptrTarget_326, V.Undef, p_3266)) ? _t4325 : (R.T(mouse_3264) ? R.Call(__hitTest_310, V.Undef, x_3262, y_3263) : R.Get(p_3266, KG.k_target)));
#line 1450 "platform"
R.CallM(tgt_3271, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointermove"), p_3266));
#line 1451 "platform"
if (!R.T(mouse_3264))
{
V te_3274 = default;
#line 1451 "platform"
te_3274 = R.Call(__touchEv_323, V.Undef, ((V)"touchmove"), p_3266, ((V)R.Arr(p_3266)));
#line 1451 "platform"
R.CallM(R.Get(p_3266, KG.k_target), KG.k_dispatchEvent, te_3274);
#line 1451 "platform"
if (R.T(R.Get(te_3274, KG.k_defaultPrevented)))
{
#line 1451 "platform"
R.Set(p_3266, KG.k_touchPrevented, V.True);
}
#line 1452 "platform"
if (R.T(R.Get(p_3266, KG.k_range)))
{
#line 1452 "platform"
R.Call(__rangeSet_334, V.Undef, R.Get(p_3266, KG.k_range), x_3262);
#line 1452 "platform"
return V.Undef;
}
#line 1453 "platform"
if ((R.T(R.Get(p_3266, KG.k_moved)) && !R.T(R.Get(p_3266, KG.k_touchPrevented))))
{
V sc_3275 = default;
#line 1453 "platform"
sc_3275 = R.Call(__scrollableAt_332, V.Undef, R.Get(p_3266, KG.k_target), R.Sub(x_3262, R.Get(p_3266, KG.k_x0)), R.Sub(y_3263, R.Get(p_3266, KG.k_y0)));
#line 1453 "platform"
if (R.T(sc_3275))
{
#line 1453 "platform"
R.Set(p_3266, KG.k_scrolling, sc_3275);
#line 1453 "platform"
R.Set(p_3266, KG.k_cancelled, V.True);
#line 1453 "platform"
R.Call(__clearActive_328, V.Undef);
#line 1453 "platform"
R.CallM(tgt_3271, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointercancel"), p_3266));
#line 1453 "platform"
R.CallM(__pointerCapture_141, KG.k_delete, R.Get(p_3266, KG.k_pid));
#line 1453 "platform"
R.Call(__scrollBy_333, V.Undef, sc_3275, R.Neg(R.Sub(x_3262, R.Get(p_3266, KG.k_x0))), R.Neg(R.Sub(y_3263, R.Get(p_3266, KG.k_y0))));
}
}
}
else
{
#line 1454 "platform"
R.CallM(tgt_3271, KG.k_dispatchEvent, R.Call(__mouseEv_325, V.Undef, ((V)"mousemove"), p_3266));
#line 1454 "platform"
if (R.T(R.Get(p_3266, KG.k_range)))
{
#line 1454 "platform"
R.Call(__rangeSet_334, V.Undef, R.Get(p_3266, KG.k_range), x_3262);
}
}
#line 1455 "platform"
if ((R.T(R.Get(p_3266, KG.k_moved)) && !R.T(mouse_3264)))
{
#line 1455 "platform"
R.Call(__clearActive_328, V.Undef);
}
return V.Undef;
}));
#line 1456 "platform"
__pUp_337 = R.Ctor(R.Fn("__pUp", 5, (V th4326, V id_3276, V x_3277, V y_3278, V mouse_3279, V btn_3280) => {
V _t4328 = default;
V p_3281 = default;
V cap_3282 = default;
V tgt_3283 = default;
V ct_3284 = default;
V now_3285 = default;
V det_3286 = default;
#line 1456 "platform"
p_3281 = R.CallM(__ptr_315, KG.k_get, id_3276);
#line 1456 "platform"
if (!R.T(p_3281))
{
#line 1456 "platform"
return V.Undef;
}
#line 1456 "platform"
R.CallM(__ptr_315, KG.k_delete, id_3276);
#line 1456 "platform"
if (!R.T(mouse_3279))
{
#line 1456 "platform"
__touchList_316 = R.CallM(__touchList_316, KG.k_filter, ((V)R.Fn("", 1, (V _ath4327, V q_3287) => {
return V.Bool(R.SNe(q_3287, p_3281));
})));
}
#line 1456 "platform"
R.Set(p_3281, KG.k_x, x_3277);
#line 1456 "platform"
R.Set(p_3281, KG.k_y, y_3278);
#line 1456 "platform"
R.Set(p_3281, KG.k_buttons, ((V)0));
#line 1457 "platform"
if (R.T(R.Get(p_3281, KG.k_scrolling)))
{
V v_3288 = default;
#line 1457 "platform"
v_3288 = R.Get(p_3281, KG.k_vel);
#line 1457 "platform"
if (R.Gt(R.CallM(GL.c_Math.Get(), KG.k_hypot, R.GetI(v_3288, ((V)0)), R.GetI(v_3288, ((V)1))), ((V)1)))
{
#line 1457 "platform"
__scrollFling_317 = ((V)JsObject.New().P(KG.k_el, R.Get(p_3281, KG.k_scrolling)).P(KG.k_vx, R.Neg(R.GetI(v_3288, ((V)0)))).P(KG.k_vy, R.Neg(R.GetI(v_3288, ((V)1)))));
}
#line 1457 "platform"
return V.Undef;
}
#line 1458 "platform"
R.Call(__clearActive_328, V.Undef);
#line 1459 "platform"
if (R.T(R.Get(p_3281, KG.k_cancelled)))
{
#line 1459 "platform"
return V.Undef;
}
#line 1460 "platform"
cap_3282 = R.Call(__ptrTarget_326, V.Undef, p_3281);
#line 1460 "platform"
tgt_3283 = (R.T(_t4328 = cap_3282) ? _t4328 : (R.T(mouse_3279) ? R.Call(__hitTest_310, V.Undef, x_3277, y_3278) : R.Get(p_3281, KG.k_target)));
#line 1461 "platform"
R.CallM(tgt_3283, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointerup"), p_3281));
#line 1461 "platform"
R.CallM(__pointerCapture_141, KG.k_delete, R.Get(p_3281, KG.k_pid));
#line 1462 "platform"
if (!R.T(mouse_3279))
{
V te_3289 = default;
#line 1462 "platform"
te_3289 = R.Call(__touchEv_323, V.Undef, ((V)"touchend"), p_3281, ((V)R.Arr(p_3281)));
#line 1462 "platform"
R.CallM(R.Get(p_3281, KG.k_target), KG.k_dispatchEvent, te_3289);
#line 1462 "platform"
if (R.T(R.Get(te_3289, KG.k_defaultPrevented)))
{
#line 1462 "platform"
R.Set(p_3281, KG.k_touchPrevented, V.True);
}
}
else
{
#line 1462 "platform"
R.CallM(tgt_3283, KG.k_dispatchEvent, R.Call(__mouseEv_325, V.Undef, ((V)"mouseup"), p_3281));
}
#line 1463 "platform"
if (R.T(R.Get(p_3281, KG.k_range)))
{
#line 1463 "platform"
if (!R.T(mouse_3279))
{
#line 1463 "platform"
R.Call(__rangeSet_334, V.Undef, R.Get(p_3281, KG.k_range), x_3277);
}
#line 1463 "platform"
R.CallM(R.Get(p_3281, KG.k_range), KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1463 "platform"
return V.Undef;
}
#line 1465 "platform"
if (R.T(R.Get(p_3281, KG.k_touchPrevented)))
{
#line 1465 "platform"
return V.Undef;
}
#line 1465 "platform"
if ((!R.T(mouse_3279) && R.T(R.Get(p_3281, KG.k_moved))))
{
#line 1465 "platform"
return V.Undef;
}
#line 1466 "platform"
ct_3284 = V.Undef;
#line 1466 "platform"
if (R.T(mouse_3279))
{
V up_3290 = default;
#line 1466 "platform"
up_3290 = R.Call(__hitTest_310, V.Undef, x_3277, y_3278);
#line 1466 "platform"
ct_3284 = R.Call(__commonAncestor_330, V.Undef, R.Get(p_3281, KG.k_target), up_3290);
}
else
{
#line 1466 "platform"
ct_3284 = R.Call(__hitTest_310, V.Undef, x_3277, y_3278);
}
#line 1467 "platform"
if ((!R.T(ct_3284) || !R.T(R.Get(ct_3284, KG.k_isConnected))))
{
#line 1467 "platform"
return V.Undef;
}
#line 1467 "platform"
if ((R.T(mouse_3279) && R.SNe(R.Get(p_3281, KG.k_btn), ((V)0))))
{
#line 1467 "platform"
return V.Undef;
}
#line 1468 "platform"
now_3285 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1468 "platform"
det_3286 = (R.Lt(R.Sub(now_3285, __lastClickT_319), ((V)300)) ? ((V)2) : ((V)1));
#line 1468 "platform"
__lastClickT_319 = now_3285;
#line 1469 "platform"
{
V n_3291 = default;
#line 1469 "platform"
n_3291 = ct_3284;
#line 1469 "platform"
while ((R.T(n_3291) && R.SEq(R.Get(n_3291, KG.k_nodeType), ((V)1))))
{
#line 1469 "platform"
if ((((R.SEq(R.Get(n_3291, KG.k__tag), ((V)"button")) || R.SEq(R.Get(n_3291, KG.k__tag), ((V)"input"))) || R.SEq(R.Get(n_3291, KG.k__tag), ((V)"select"))) && R.T(R.Get(n_3291, KG.k_disabled))))
{
#line 1469 "platform"
return V.Undef;
}
#line 1469 "platform"
n_3291 = R.Get(n_3291, KG.k_parentNode);
}
}
#line 1470 "platform"
R.CallM(ct_3284, KG.k_dispatchEvent, R.New(MouseEvent_80, ((V)"click"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_clientX, x_3277).P(KG.k_clientY, y_3278).P(KG.k_pageX, x_3277).P(KG.k_pageY, y_3278).P(KG.k_screenX, x_3277).P(KG.k_screenY, y_3278).P(KG.k_detail, det_3286).P(KG.k_button, ((V)0)).P(KG.k_pointerType, (R.T(mouse_3279) ? ((V)"mouse") : ((V)"touch"))))));
#line 1471 "platform"
if ((R.SEq(R.Get(ct_3284, KG.k__tag), ((V)"select")) || (R.T(R.Get(ct_3284, KG.k_closest)) && R.T(R.CallM(ct_3284, KG.k_closest, ((V)"select"))))))
{
#line 1471 "platform"
R.Call(__openSelect_345, V.Undef, (R.SEq(R.Get(ct_3284, KG.k__tag), ((V)"select")) ? ct_3284 : R.CallM(ct_3284, KG.k_closest, ((V)"select"))));
}
else
{
#line 1472 "platform"
if (R.T(R.Get(ct_3284, KG.k__activate)))
{
}
}
return V.Undef;
}));
#line 1473 "platform"
__pCancel_338 = R.Ctor(R.Fn("__pCancel", 1, (V th4329, V id_3292) => {
V _t4331 = default;
V p_3293 = default;
V t_3294 = default;
#line 1473 "platform"
p_3293 = R.CallM(__ptr_315, KG.k_get, id_3292);
#line 1473 "platform"
if (!R.T(p_3293))
{
#line 1473 "platform"
return V.Undef;
}
#line 1473 "platform"
R.CallM(__ptr_315, KG.k_delete, id_3292);
#line 1473 "platform"
__touchList_316 = R.CallM(__touchList_316, KG.k_filter, ((V)R.Fn("", 1, (V _ath4330, V q_3295) => {
return V.Bool(R.SNe(q_3295, p_3293));
})));
#line 1473 "platform"
R.Call(__clearActive_328, V.Undef);
#line 1473 "platform"
if ((R.T(R.Get(p_3293, KG.k_cancelled)) || R.T(R.Get(p_3293, KG.k_scrolling))))
{
#line 1473 "platform"
return V.Undef;
}
#line 1473 "platform"
t_3294 = (R.T(_t4331 = R.Call(__ptrTarget_326, V.Undef, p_3293)) ? _t4331 : R.Get(p_3293, KG.k_target));
#line 1473 "platform"
R.CallM(t_3294, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointercancel"), p_3293));
#line 1473 "platform"
R.CallM(__pointerCapture_141, KG.k_delete, R.Get(p_3293, KG.k_pid));
#line 1473 "platform"
if (!R.T(R.Get(p_3293, KG.k_mouse)))
{
#line 1473 "platform"
R.CallM(R.Get(p_3293, KG.k_target), KG.k_dispatchEvent, R.Call(__touchEv_323, V.Undef, ((V)"touchcancel"), p_3293, ((V)R.Arr(p_3293))));
}
return V.Undef;
}));
#line 1474 "platform"
__hover_339 = R.Ctor(R.Fn("__hover", 1, (V th4332, V t_3296) => {
V s_3297 = default;
V n_3298 = default;
V ch_3299 = default;
#line 1474 "platform"
s_3297 = R.New(GL.c_Set.Get());
#line 1474 "platform"
n_3298 = t_3296;
#line 1474 "platform"
while ((R.T(n_3298) && R.SEq(R.Get(n_3298, KG.k_nodeType), ((V)1))))
{
#line 1474 "platform"
R.CallM(s_3297, KG.k_add, n_3298);
#line 1474 "platform"
n_3298 = R.Get(n_3298, KG.k_parentNode);
}
#line 1474 "platform"
ch_3299 = V.False;
#line 1474 "platform"
{
foreach (V _it4333 in R.Iter(__hoverSet_143))
{
V x_3300 = default;
x_3300 = _it4333;
{
#line 1474 "platform"
if (!R.T(R.CallM(s_3297, KG.k_has, x_3300)))
{
#line 1474 "platform"
ch_3299 = V.True;
#line 1474 "platform"
break;
}
}
}
}
#line 1474 "platform"
if (!R.T(ch_3299))
{
#line 1474 "platform"
{
foreach (V _it4334 in R.Iter(s_3297))
{
V x_3301 = default;
x_3301 = _it4334;
{
#line 1474 "platform"
if (!R.T(R.CallM(__hoverSet_143, KG.k_has, x_3301)))
{
#line 1474 "platform"
ch_3299 = V.True;
#line 1474 "platform"
break;
}
}
}
}
}
#line 1474 "platform"
if (R.T(ch_3299))
{
#line 1474 "platform"
R.CallM(__hoverSet_143, KG.k_clear);
#line 1474 "platform"
{
foreach (V _it4335 in R.Iter(s_3297))
{
V x_3302 = default;
x_3302 = _it4335;
{
#line 1474 "platform"
R.CallM(__hoverSet_143, KG.k_add, x_3302);
}
}
}
#line 1474 "platform"
R.Call(__restyleState_329, V.Undef);
}
return V.Undef;
}));
#line 1475 "platform"
__wheel_340 = R.Ctor(R.Fn("__wheel", 4, (V th4336, V x_3303, V y_3304, V dx_3305, V dy_3306) => {
V t_3307 = default;
V ev_3308 = default;
V sc_3309 = default;
#line 1475 "platform"
t_3307 = R.Call(__hitTest_310, V.Undef, x_3303, y_3304);
#line 1475 "platform"
ev_3308 = R.New(WheelEvent_82, ((V)"wheel"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_clientX, x_3303).P(KG.k_clientY, y_3304).P(KG.k_deltaX, dx_3305).P(KG.k_deltaY, dy_3306).P(KG.k_deltaMode, ((V)0))));
#line 1475 "platform"
R.CallM(t_3307, KG.k_dispatchEvent, ev_3308);
#line 1475 "platform"
if (R.T(R.Get(ev_3308, KG.k_defaultPrevented)))
{
#line 1475 "platform"
return V.Undef;
}
#line 1475 "platform"
sc_3309 = R.Call(__scrollableAt_332, V.Undef, t_3307, dx_3305, dy_3306);
#line 1475 "platform"
if (R.T(sc_3309))
{
#line 1475 "platform"
R.Call(__scrollBy_333, V.Undef, sc_3309, dx_3305, dy_3306);
}
return V.Undef;
}));
#line 1476 "platform"
__stepFling_341 = R.Ctor(R.Fn("__stepFling", 0, (V th4337) => {
V f_3310 = default;
#line 1476 "platform"
f_3310 = __scrollFling_317;
#line 1476 "platform"
if (!R.T(f_3310))
{
#line 1476 "platform"
return V.Undef;
}
#line 1476 "platform"
if (!R.T(R.Call(__scrollBy_333, V.Undef, R.Get(f_3310, KG.k_el), R.Get(f_3310, KG.k_vx), R.Get(f_3310, KG.k_vy))))
{
#line 1476 "platform"
__scrollFling_317 = V.Null;
#line 1476 "platform"
return V.Undef;
}
#line 1476 "platform"
R.Set(f_3310, KG.k_vx, R.Mul(R.Get(f_3310, KG.k_vx), ((V)(0.95D))));
#line 1476 "platform"
R.Set(f_3310, KG.k_vy, R.Mul(R.Get(f_3310, KG.k_vy), ((V)(0.95D))));
#line 1476 "platform"
if (R.Lt(R.CallM(GL.c_Math.Get(), KG.k_hypot, R.Get(f_3310, KG.k_vx), R.Get(f_3310, KG.k_vy)), ((V)(0.3D))))
{
#line 1476 "platform"
__scrollFling_317 = V.Null;
}
return V.Undef;
}));
#line 1478 "platform"
__keyTarget_342 = R.Ctor(R.Fn("__keyTarget", 0, (V th4338) => {
V _t4339 = default, _t4340 = default;
#line 1478 "platform"
return (R.T(_t4339 = (R.T(_t4340 = R.Get(document_385, KG.k__focus)) ? _t4340 : R.Get(document_385, KG.k_body))) ? _t4339 : document_385);
return V.Undef;
}));
#line 1479 "platform"
__key_343 = R.Ctor(R.Fn("__key", 5, (V th4341, V type_3311, V key_3312, V code_3313, V rep_3314, V mods_3315) => {
V t_3316 = default;
V ev_3317 = default;
#line 1479 "platform"
t_3316 = R.Call(__keyTarget_342, V.Undef);
#line 1479 "platform"
ev_3317 = R.New(KeyboardEvent_83, type_3311, R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_key, key_3312).P(KG.k_code, code_3313).P(KG.k_repeat, V.Bool(!!R.T(rep_3314)))), R.Call(__mods_321, V.Undef, mods_3315)));
#line 1479 "platform"
R.CallM(t_3316, KG.k_dispatchEvent, ev_3317);
#line 1480 "platform"
if ((R.SEq(type_3311, ((V)"keydown")) && !R.T(R.Get(ev_3317, KG.k_defaultPrevented))))
{
V f_3318 = default;
#line 1480 "platform"
f_3318 = R.Get(document_385, KG.k__focus);
#line 1480 "platform"
if (((R.T(f_3318) && (R.SEq(R.Get(f_3318, KG.k__tag), ((V)"input")) || R.SEq(R.Get(f_3318, KG.k__tag), ((V)"textarea")))) && !R.T(R.CallM(((V)R.Re("^(range|checkbox|radio|button)$", "")), KG.k_test, R.Get(f_3318, KG.k_type)))))
{
#line 1480 "platform"
if (R.SEq(key_3312, ((V)"Backspace")))
{
#line 1480 "platform"
R.Call(__setText_344, V.Undef, f_3318, R.CallM(R.Get(f_3318, KG.k_value), KG.k_slice, ((V)0), ((V)(-1))));
}
else
{
#line 1480 "platform"
if (R.SEq(key_3312, ((V)"Enter")))
{
#line 1480 "platform"
R.CallM(f_3318, KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1480 "platform"
if (R.SEq(R.Get(f_3318, KG.k__tag), ((V)"input")))
{
#line 1480 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
}
else
{
#line 1480 "platform"
if ((R.SEq(R.Get(key_3312, KG.k_length), ((V)1)) || R.SEq(R.Get(((V)R.ArrSpread(R.Sp(key_3312))), KG.k_length), ((V)1))))
{
#line 1480 "platform"
R.Call(__setText_344, V.Undef, f_3318, R.Add(R.Get(f_3318, KG.k_value), key_3312));
}
}
}
}
else
{
#line 1481 "platform"
if ((R.SEq(key_3312, ((V)"Enter")) || R.SEq(key_3312, ((V)" "))))
{
#line 1481 "platform"
if ((R.T(f_3318) && R.SEq(R.Get(f_3318, KG.k__tag), ((V)"button"))))
{
#line 1481 "platform"
R.CallM(f_3318, KG.k_click);
}
}
}
}
return V.Undef;
}));
#line 1482 "platform"
__setText_344 = R.Ctor(R.Fn("__setText", 2, (V th4342, V f_3319, V v_3320) => {
#line 1482 "platform"
if ((R.Gt(R.Get(f_3319, KG.k_maxLength), ((V)0)) && R.Gt(R.Get(((V)R.ArrSpread(R.Sp(v_3320))), KG.k_length), R.Get(f_3319, KG.k_maxLength))))
{
#line 1482 "platform"
v_3320 = R.CallM(R.CallM(((V)R.ArrSpread(R.Sp(v_3320))), KG.k_slice, ((V)0), R.Get(f_3319, KG.k_maxLength)), KG.k_join, ((V)""));
}
#line 1482 "platform"
if (R.SEq(R.Get(f_3319, KG.k_value), v_3320))
{
#line 1482 "platform"
return V.Undef;
}
#line 1482 "platform"
R.Set(f_3319, KG.k_value, v_3320);
#line 1482 "platform"
R.CallM(f_3319, KG.k_dispatchEvent, R.New(InputEvent_88, ((V)"input"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_inputType, ((V)"insertText")))));
#line 1482 "platform"
R.Call(__touchPaint_262, V.Undef);
return V.Undef;
}));
#line 1484 "platform"
__openSelect_345 = R.Ctor(R.Fn("__openSelect", 1, (V th4343, V sel_3321) => {
#line 1484 "platform"
if (R.T(R.Get(sel_3321, KG.k_disabled)))
{
#line 1484 "platform"
return V.Undef;
}
#line 1484 "platform"
__selPopup_318 = ((V)JsObject.New().P(KG.k_sel, sel_3321).P(KG.k_scroll, ((V)0)));
#line 1484 "platform"
R.Call(__touchPaint_262, V.Undef);
return V.Undef;
}));
#line 1485 "platform"
__selPopupGeom_346 = R.Ctor(R.Fn("__selPopupGeom", 0, (V th4344) => {
V s_3322 = default;
V n_3323 = default;
V rowH_3324 = default;
V w_3325 = default;
V h_3326 = default;
#line 1485 "platform"
s_3322 = R.Get(__selPopup_318, KG.k_sel);
#line 1485 "platform"
n_3323 = R.Get(R.Get(s_3322, KG.k_options), KG.k_length);
#line 1485 "platform"
rowH_3324 = ((V)44);
#line 1485 "platform"
w_3325 = R.CallM(GL.c_Math.Get(), KG.k_min, R.Mul(GL.c_innerWidth.Get(), ((V)(0.8D))), ((V)420));
#line 1485 "platform"
h_3326 = R.CallM(GL.c_Math.Get(), KG.k_min, R.Mul(GL.c_innerHeight.Get(), ((V)(0.8D))), R.Add(R.Mul(n_3323, rowH_3324), ((V)16)));
#line 1485 "platform"
return ((V)JsObject.New().P(KG.k_x, R.Div(R.Sub(GL.c_innerWidth.Get(), w_3325), ((V)2))).P(KG.k_y, R.Div(R.Sub(GL.c_innerHeight.Get(), h_3326), ((V)2))).P(KG.k_w, w_3325).P(KG.k_h, h_3326).P(KG.k_rowH, rowH_3324).P(KG.k_n, n_3323));
return V.Undef;
}));
#line 1486 "platform"
__selPopupTap_347 = R.Ctor(R.Fn("__selPopupTap", 2, (V th4345, V x_3327, V y_3328) => {
V g_3329 = default;
V s_3330 = default;
#line 1486 "platform"
g_3329 = R.Call(__selPopupGeom_346, V.Undef);
#line 1486 "platform"
s_3330 = R.Get(__selPopup_318, KG.k_sel);
#line 1486 "platform"
if ((((R.Ge(x_3327, R.Get(g_3329, KG.k_x)) && R.Le(x_3327, R.Add(R.Get(g_3329, KG.k_x), R.Get(g_3329, KG.k_w)))) && R.Ge(y_3328, R.Add(R.Get(g_3329, KG.k_y), ((V)8)))) && R.Le(y_3328, R.Sub(R.Add(R.Get(g_3329, KG.k_y), R.Get(g_3329, KG.k_h)), ((V)8)))))
{
V i_3331 = default;
#line 1486 "platform"
i_3331 = R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(R.Add(R.Sub(R.Sub(y_3328, R.Get(g_3329, KG.k_y)), ((V)8)), R.Get(__selPopup_318, KG.k_scroll)), R.Get(g_3329, KG.k_rowH)));
#line 1486 "platform"
if (((R.Ge(i_3331, ((V)0)) && R.Lt(i_3331, R.Get(g_3329, KG.k_n))) && !R.T(R.Get(R.GetI(R.Get(s_3330, KG.k_options), i_3331), KG.k_disabled))))
{
#line 1486 "platform"
if (R.SNe(R.Get(s_3330, KG.k_selectedIndex), i_3331))
{
#line 1486 "platform"
R.Set(s_3330, KG.k_selectedIndex, i_3331);
#line 1486 "platform"
R.CallM(s_3330, KG.k_dispatchEvent, R.New(Event_78, ((V)"input"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1486 "platform"
R.CallM(s_3330, KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
}
}
}
#line 1486 "platform"
__selPopup_318 = V.Null;
#line 1486 "platform"
R.Call(__touchPaint_262, V.Undef);
return V.Undef;
}));
#line 1487 "platform"
__paintSelPopup_348 = R.Ctor(R.Fn("__paintSelPopup", 1, (V th4346, V c_3332) => {
V g_3333 = default;
V s_3334 = default;
#line 1487 "platform"
if (!R.T(__selPopup_318))
{
#line 1487 "platform"
return V.Undef;
}
#line 1487 "platform"
g_3333 = R.Call(__selPopupGeom_346, V.Undef);
#line 1487 "platform"
s_3334 = R.Get(__selPopup_318, KG.k_sel);
#line 1487 "platform"
R.CallM(c_3332, KG.k_save);
#line 1487 "platform"
R.Set(c_3332, KG.k_fillStyle, ((V)"rgba(0,0,0,0.6)"));
#line 1487 "platform"
R.CallM(c_3332, KG.k_fillRect, ((V)0), ((V)0), GL.c_innerWidth.Get(), GL.c_innerHeight.Get());
#line 1487 "platform"
R.Set(c_3332, KG.k_fillStyle, ((V)"#2b2b2b"));
#line 1487 "platform"
R.Set(c_3332, KG.k_shadowColor, ((V)"rgba(0,0,0,0.6)"));
#line 1487 "platform"
R.Set(c_3332, KG.k_shadowBlur, R.Mul(((V)24), __dprUI_261));
#line 1487 "platform"
R.CallM(c_3332, KG.k_beginPath);
#line 1487 "platform"
R.CallM(c_3332, KG.k_roundRect, R.Get(g_3333, KG.k_x), R.Get(g_3333, KG.k_y), R.Get(g_3333, KG.k_w), R.Get(g_3333, KG.k_h), ((V)8));
#line 1487 "platform"
R.CallM(c_3332, KG.k_fill);
#line 1487 "platform"
R.Set(c_3332, KG.k_shadowColor, ((V)"transparent"));
#line 1487 "platform"
R.Set(c_3332, KG.k_shadowBlur, ((V)0));
#line 1487 "platform"
R.CallM(c_3332, KG.k_beginPath);
#line 1487 "platform"
R.CallM(c_3332, KG.k_rect, R.Get(g_3333, KG.k_x), R.Add(R.Get(g_3333, KG.k_y), ((V)8)), R.Get(g_3333, KG.k_w), R.Sub(R.Get(g_3333, KG.k_h), ((V)16)));
#line 1487 "platform"
R.CallM(c_3332, KG.k_clip);
#line 1487 "platform"
R.Set(c_3332, KG.k_font, ((V)"16px sans-serif"));
#line 1487 "platform"
R.Set(c_3332, KG.k_textBaseline, ((V)"middle"));
#line 1488 "platform"
{
V i_3335 = default;
i_3335 = ((V)0);
for (; R.Lt(i_3335, R.Get(g_3333, KG.k_n)); R.PostInc(ref i_3335, 1))
{
V y_3336 = default;
V o_3337 = default;
#line 1488 "platform"
y_3336 = R.Sub(R.Add(R.Add(R.Get(g_3333, KG.k_y), ((V)8)), R.Mul(i_3335, R.Get(g_3333, KG.k_rowH))), R.Get(__selPopup_318, KG.k_scroll));
#line 1488 "platform"
o_3337 = R.GetI(R.Get(s_3334, KG.k_options), i_3335);
#line 1488 "platform"
if (R.SEq(i_3335, R.Get(s_3334, KG.k_selectedIndex)))
{
#line 1488 "platform"
R.Set(c_3332, KG.k_fillStyle, ((V)"rgba(255,255,255,0.08)"));
#line 1488 "platform"
R.CallM(c_3332, KG.k_fillRect, R.Get(g_3333, KG.k_x), y_3336, R.Get(g_3333, KG.k_w), R.Get(g_3333, KG.k_rowH));
}
#line 1488 "platform"
R.Set(c_3332, KG.k_fillStyle, (R.T(R.Get(o_3337, KG.k_disabled)) ? ((V)"#777") : ((V)"#eee")));
#line 1488 "platform"
R.CallM(c_3332, KG.k_fillText, R.Get(o_3337, KG.k_textContent), R.Add(R.Get(g_3333, KG.k_x), ((V)20)), R.Add(y_3336, R.Div(R.Get(g_3333, KG.k_rowH), ((V)2))));
#line 1488 "platform"
R.Set(c_3332, KG.k_strokeStyle, (R.SEq(i_3335, R.Get(s_3334, KG.k_selectedIndex)) ? ((V)"#80cbc4") : ((V)"#888")));
#line 1488 "platform"
R.Set(c_3332, KG.k_lineWidth, ((V)2));
#line 1488 "platform"
R.CallM(c_3332, KG.k_beginPath);
#line 1488 "platform"
R.CallM(c_3332, KG.k_arc, R.Sub(R.Add(R.Get(g_3333, KG.k_x), R.Get(g_3333, KG.k_w)), ((V)24)), R.Add(y_3336, R.Div(R.Get(g_3333, KG.k_rowH), ((V)2))), ((V)8), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
#line 1488 "platform"
R.CallM(c_3332, KG.k_stroke);
#line 1488 "platform"
if (R.SEq(i_3335, R.Get(s_3334, KG.k_selectedIndex)))
{
#line 1488 "platform"
R.Set(c_3332, KG.k_fillStyle, ((V)"#80cbc4"));
#line 1488 "platform"
R.CallM(c_3332, KG.k_beginPath);
#line 1488 "platform"
R.CallM(c_3332, KG.k_arc, R.Sub(R.Add(R.Get(g_3333, KG.k_x), R.Get(g_3333, KG.k_w)), ((V)24)), R.Add(y_3336, R.Div(R.Get(g_3333, KG.k_rowH), ((V)2))), ((V)4), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
#line 1488 "platform"
R.CallM(c_3332, KG.k_fill);
}
}
}
#line 1488 "platform"
R.CallM(c_3332, KG.k_restore);
return V.Undef;
}));
#line 1490 "platform"
__input_349 = R.Ctor(R.Fn("__input", 1, (V th4347, V json_3338) => {
V _t4351 = default, _t4352 = default, _t4353 = default, _t4354 = default, _t4355 = default, _t4356 = default;
V evs_3339 = default;
#line 1490 "platform"
evs_3339 = V.Undef;
#line 1490 "platform"
try
{
#line 1490 "platform"
evs_3339 = R.CallM(GL.c_JSON.Get(), KG.k_parse, json_3338);
}
catch (Exception _ex4348)
{
V e_3340 = R.Caught(_ex4348);
#line 1490 "platform"
return V.Undef;
}
#line 1490 "platform"
{
foreach (V _it4349 in R.Iter(evs_3339))
{
V e_3341 = default;
e_3341 = _it4349;
{
#line 1490 "platform"
try
{
#line 1490 "platform"
{
V _sd4350 = R.GetI(e_3341, ((V)0)); int _sw4350 = -1;
if (R.SEq(_sd4350, ((V)"pd"))) _sw4350 = 0;
else if (R.SEq(_sd4350, ((V)"pm"))) _sw4350 = 1;
else if (R.SEq(_sd4350, ((V)"pu"))) _sw4350 = 2;
else if (R.SEq(_sd4350, ((V)"pc"))) _sw4350 = 3;
else if (R.SEq(_sd4350, ((V)"wh"))) _sw4350 = 4;
else if (R.SEq(_sd4350, ((V)"kd"))) _sw4350 = 5;
else if (R.SEq(_sd4350, ((V)"ku"))) _sw4350 = 6;
else if (R.SEq(_sd4350, ((V)"tx"))) _sw4350 = 7;
else if (R.SEq(_sd4350, ((V)"te"))) _sw4350 = 8;
else if (R.SEq(_sd4350, ((V)"tc"))) _sw4350 = 9;
else if (R.SEq(_sd4350, ((V)"rs"))) _sw4350 = 10;
else if (R.SEq(_sd4350, ((V)"vis"))) _sw4350 = 11;
switch (_sw4350)
{
case 0:
{
#line 1491 "platform"
R.Call(__pDown_335, V.Undef, R.GetI(e_3341, ((V)1)), R.GetI(e_3341, ((V)2)), R.GetI(e_3341, ((V)3)), V.Bool(!!R.T(R.GetI(e_3341, ((V)4)))), R.GetI(e_3341, ((V)5)));
#line 1491 "platform"
break;
}
goto case 1;
case 1:
{
#line 1492 "platform"
R.Call(__pMove_336, V.Undef, R.GetI(e_3341, ((V)1)), R.GetI(e_3341, ((V)2)), R.GetI(e_3341, ((V)3)), V.Bool(!!R.T(R.GetI(e_3341, ((V)4)))), R.GetI(e_3341, ((V)5)));
#line 1492 "platform"
break;
}
goto case 2;
case 2:
{
#line 1493 "platform"
R.Call(__pUp_337, V.Undef, R.GetI(e_3341, ((V)1)), R.GetI(e_3341, ((V)2)), R.GetI(e_3341, ((V)3)), V.Bool(!!R.T(R.GetI(e_3341, ((V)4)))), R.GetI(e_3341, ((V)5)));
#line 1493 "platform"
break;
}
goto case 3;
case 3:
{
#line 1494 "platform"
R.Call(__pCancel_338, V.Undef, R.GetI(e_3341, ((V)1)));
#line 1494 "platform"
break;
}
goto case 4;
case 4:
{
#line 1495 "platform"
R.Call(__wheel_340, V.Undef, R.GetI(e_3341, ((V)1)), R.GetI(e_3341, ((V)2)), R.GetI(e_3341, ((V)3)), R.GetI(e_3341, ((V)4)));
#line 1495 "platform"
break;
}
goto case 5;
case 5:
{
#line 1496 "platform"
R.Call(__key_343, V.Undef, ((V)"keydown"), R.GetI(e_3341, ((V)1)), R.GetI(e_3341, ((V)2)), R.GetI(e_3341, ((V)3)), (R.T(_t4351 = R.GetI(e_3341, ((V)4))) ? _t4351 : ((V)JsObject.New())));
#line 1496 "platform"
break;
}
goto case 6;
case 6:
{
#line 1497 "platform"
R.Call(__key_343, V.Undef, ((V)"keyup"), R.GetI(e_3341, ((V)1)), R.GetI(e_3341, ((V)2)), ((V)0), (R.T(_t4352 = R.GetI(e_3341, ((V)4))) ? _t4352 : ((V)JsObject.New())));
#line 1497 "platform"
break;
}
goto case 7;
case 7:
{
#line 1498 "platform"
{
V f_3342 = default;
#line 1498 "platform"
f_3342 = R.Get(document_385, KG.k__focus);
#line 1498 "platform"
if ((R.T(f_3342) && (R.SEq(R.Get(f_3342, KG.k__tag), ((V)"input")) || R.SEq(R.Get(f_3342, KG.k__tag), ((V)"textarea")))))
{
#line 1498 "platform"
R.Call(__setText_344, V.Undef, f_3342, R.Call(GL.c_String.Get(), V.Undef, R.GetI(e_3341, ((V)1))));
}
#line 1498 "platform"
break;
}
}
goto case 8;
case 8:
{
#line 1499 "platform"
{
V f_3343 = default;
#line 1499 "platform"
f_3343 = R.Get(document_385, KG.k__focus);
#line 1499 "platform"
if (R.T(f_3343))
{
#line 1499 "platform"
R.CallM(f_3343, KG.k_dispatchEvent, R.New(KeyboardEvent_83, ((V)"keydown"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_key, ((V)"Enter")).P(KG.k_code, ((V)"Enter")))));
#line 1499 "platform"
R.CallM(f_3343, KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1499 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
#line 1499 "platform"
break;
}
}
goto case 9;
case 9:
{
#line 1500 "platform"
{
#line 1500 "platform"
if (R.T(R.Get(document_385, KG.k__focus)))
{
#line 1500 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
#line 1500 "platform"
break;
}
}
goto case 10;
case 10:
{
#line 1501 "platform"
R.CallN(__resize_350, V.Undef, R.GetI(e_3341, ((V)1)), R.GetI(e_3341, ((V)2)), R.GetI(e_3341, ((V)3)), (R.T(_t4353 = R.GetI(e_3341, ((V)4))) ? _t4353 : ((V)0)), (R.T(_t4354 = R.GetI(e_3341, ((V)5))) ? _t4354 : ((V)0)), (R.T(_t4355 = R.GetI(e_3341, ((V)6))) ? _t4355 : ((V)0)), (R.T(_t4356 = R.GetI(e_3341, ((V)7))) ? _t4356 : ((V)0)));
#line 1501 "platform"
break;
}
goto case 11;
case 11:
{
#line 1502 "platform"
R.Call(__setVisible_351, V.Undef, V.Bool(!!R.T(R.GetI(e_3341, ((V)1)))));
#line 1502 "platform"
break;
}
break;
}
}
}
catch (Exception _ex4357)
{
V err_3344 = R.Caught(_ex4357);
#line 1503 "platform"
R.Call(__reportError_95, V.Undef, err_3344);
}
}
}
}
return V.Undef;
}));
#line 1504 "platform"
__resize_350 = R.Ctor(R.Fn("__resize", 7, (V th4358, V[] args4358) => {
V _t4359 = default, _t4360 = default;
V w_3345 = default;
V h_3346 = default;
V dpr_3347 = default;
V st_3348 = default;
V sr_3349 = default;
V sb_3350 = default;
V sl_3351 = default;
V ch_3352 = default;
w_3345 = R.Arg(args4358, 0);
h_3346 = R.Arg(args4358, 1);
dpr_3347 = R.Arg(args4358, 2);
st_3348 = R.Arg(args4358, 3);
sr_3349 = R.Arg(args4358, 4);
sb_3350 = R.Arg(args4358, 5);
sl_3351 = R.Arg(args4358, 6);
#line 1504 "platform"
ch_3352 = (R.T(_t4359 = (R.T(_t4360 = V.Bool(R.SNe(w_3345, __vw_3))) ? _t4360 : V.Bool(R.SNe(h_3346, __vh_4)))) ? _t4359 : V.Bool(R.SNe(dpr_3347, __dpr_5)));
#line 1504 "platform"
__vw_3 = w_3345;
#line 1504 "platform"
__vh_4 = h_3346;
#line 1504 "platform"
__dpr_5 = dpr_3347;
#line 1504 "platform"
__dprUI_261 = R.CallM(GL.c_Math.Get(), KG.k_min, ((V)3), dpr_3347);
#line 1504 "platform"
__safe_6 = ((V)JsObject.New().P(KG.k_t, st_3348).P(KG.k_r, sr_3349).P(KG.k_b, sb_3350).P(KG.k_l, sl_3351));
#line 1504 "platform"
if (R.SNe(((V)R.TypeOf(__safeArea_185)), ((V)"undefined")))
{
#line 1504 "platform"
R.Set(__safeArea_185, KG.k500_safe_u2darea_u2din, st_3348);
#line 1504 "platform"
R.Set(__safeArea_185, KG.k501_safe_u2darea_u2din, sr_3349);
#line 1504 "platform"
R.Set(__safeArea_185, KG.k502_safe_u2darea_u2din, sb_3350);
#line 1504 "platform"
R.Set(__safeArea_185, KG.k503_safe_u2darea_u2din, sl_3351);
}
#line 1504 "platform"
if ((R.SNe(((V)R.TypeOf(__mediaCache_167)), ((V)"undefined")) && R.T(R.Get(__mediaCache_167, KG.k_clear))))
{
#line 1504 "platform"
R.CallM(__mediaCache_167, KG.k_clear);
}
#line 1504 "platform"
__cssDirty_144 = V.True;
#line 1504 "platform"
R.Call(__touchDom_76, V.Undef);
#line 1504 "platform"
if (R.T(ch_3352))
{
#line 1504 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"resize")));
#line 1504 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"orientationchange")));
}
return V.Undef;
}));
#line 1505 "platform"
__setVisible_351 = R.Ctor(R.Fn("__setVisible", 1, (V th4361, V v_3353) => {
V nv_3354 = default;
#line 1505 "platform"
nv_3354 = (R.T(v_3353) ? ((V)"visible") : ((V)"hidden"));
#line 1505 "platform"
if (R.SEq(R.Get(document_385, KG.k_visibilityState), nv_3354))
{
#line 1505 "platform"
return V.Undef;
}
#line 1505 "platform"
R.Set(document_385, KG.k_visibilityState, nv_3354);
#line 1505 "platform"
R.CallM(document_385, KG.k_dispatchEvent, R.New(Event_78, ((V)"visibilitychange")));
#line 1505 "platform"
if (!R.T(v_3353))
{
#line 1505 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"pagehide")));
}
else
{
#line 1505 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"pageshow")));
}
return V.Undef;
}));
#line 1506 "platform"
__back_352 = R.Ctor(R.Fn("__back", 0, (V th4362) => {
#line 1506 "platform"
try
{
#line 1506 "platform"
return V.Bool(!!(R.T(R.Get(window_2, KG.k___gameBack)) && R.T(R.CallM(window_2, KG.k___gameBack))));
}
catch (Exception _ex4363)
{
V e_3355 = R.Caught(_ex4363);
#line 1506 "platform"
R.Call(__reportError_95, V.Undef, e_3355);
#line 1506 "platform"
return V.False;
}
return V.Undef;
}));
#line 1512 "platform"
__aflush_355 = R.Ctor(R.Fn("__aflush", 0, (V th4364) => {
V s_3356 = default;
#line 1512 "platform"
if (!R.T(R.Get(__aq_353, KG.k_length)))
{
#line 1512 "platform"
return V.Undef;
}
#line 1512 "platform"
s_3356 = R.CallM(GL.c_JSON.Get(), KG.k_stringify, __aq_353);
#line 1512 "platform"
__aq_353 = ((V)R.Arr());
#line 1512 "platform"
R.CallM(__H_1, KG.k_audio, s_3356);
return V.Undef;
}));
#line 1513 "platform"
__acmd_356 = R.Ctor(R.Fn("__acmd", 0, (V th4365, V[] args4365) => {
V a_3357 = default;
a_3357 = R.Rest(args4365, 0);
#line 1513 "platform"
R.CallM(__aq_353, KG.k_push, a_3357);
#line 1513 "platform"
if (R.Gt(R.Get(__aq_353, KG.k_length), ((V)400)))
{
#line 1513 "platform"
R.Call(__aflush_355, V.Undef);
}
return V.Undef;
}));
#line 1598 "platform"
__audioPoll_381 = R.Ctor(R.Fn("__audioPoll", 0, (V th4366) => {
V _t4372 = default, _t4373 = default;
V s_3484 = default;
V o_3485 = default;
#line 1598 "platform"
R.Call(__aflush_355, V.Undef);
#line 1598 "platform"
s_3484 = V.Undef;
#line 1598 "platform"
try
{
#line 1598 "platform"
s_3484 = R.CallM(__H_1, KG.k_audioPoll);
}
catch (Exception _ex4367)
{
V e_3486 = R.Caught(_ex4367);
#line 1598 "platform"
return V.Undef;
}
#line 1598 "platform"
if ((!R.T(s_3484) || R.SEq(s_3484, ((V)"{}"))))
{
#line 1598 "platform"
return V.Undef;
}
#line 1598 "platform"
o_3485 = V.Undef;
#line 1598 "platform"
try
{
#line 1598 "platform"
o_3485 = R.CallM(GL.c_JSON.Get(), KG.k_parse, s_3484);
}
catch (Exception _ex4368)
{
V e_3487 = R.Caught(_ex4368);
#line 1598 "platform"
return V.Undef;
}
#line 1599 "platform"
{
foreach (V _it4369 in R.ForIn(o_3485))
{
V k_3488 = default;
k_3488 = _it4369;
{
V r_3489 = default;
V el_3490 = default;
V v_3491 = default;
V ev_3492 = default;
#line 1599 "platform"
if (R.SEq(k_3488, ((V)"ended")))
{
#line 1599 "platform"
{
foreach (V _it4370 in R.Iter(R.Get(o_3485, KG.k_ended)))
{
V id_3493 = default;
id_3493 = _it4370;
{
V n_3494 = default;
#line 1599 "platform"
n_3494 = R.CallM(__audioEnd_372, KG.k_get, id_3493);
#line 1599 "platform"
if (R.T(n_3494))
{
#line 1599 "platform"
R.CallM(__audioEnd_372, KG.k_delete, id_3493);
#line 1599 "platform"
try
{
#line 1599 "platform"
R.CallM(n_3494, KG.k_dispatchEvent, R.New(Event_78, ((V)"ended")));
#line 1599 "platform"
if (R.SEq(((V)R.TypeOf(R.Get(n_3494, KG.k_onended))), ((V)"function")))
{
#line 1599 "platform"
R.CallM(n_3494, KG.k_onended, R.New(Event_78, ((V)"ended")));
}
}
catch (Exception _ex4371)
{
V e_3495 = R.Caught(_ex4371);
#line 1599 "platform"
R.Call(__reportError_95, V.Undef, e_3495);
}
}
}
}
}
#line 1599 "platform"
continue;
}
#line 1600 "platform"
r_3489 = R.CallM(__media_376, KG.k_get, R.Pos(k_3488));
#line 1600 "platform"
el_3490 = (R.T(_t4372 = r_3489) ? R.CallM(r_3489, KG.k_deref) : _t4372);
#line 1600 "platform"
if (!R.T(el_3490))
{
#line 1600 "platform"
continue;
}
#line 1600 "platform"
v_3491 = R.GetI(o_3485, k_3488);
#line 1600 "platform"
R.Set(el_3490, KG.k__ct, R.GetI(v_3491, ((V)0)));
#line 1600 "platform"
if (R.Gt(R.GetI(v_3491, ((V)1)), ((V)0)))
{
#line 1600 "platform"
R.Set(el_3490, KG.k__dur, R.GetI(v_3491, ((V)1)));
}
#line 1600 "platform"
ev_3492 = (R.T(_t4373 = R.GetI(v_3491, ((V)3))) ? _t4373 : ((V)""));
#line 1601 "platform"
{
foreach (V _it4374 in R.Iter(ev_3492))
{
V c_3496 = default;
c_3496 = _it4374;
{
#line 1601 "platform"
if (R.SEq(c_3496, ((V)"m")))
{
#line 1601 "platform"
R.Set(el_3490, KG.k_readyState, ((V)4));
#line 1601 "platform"
R.CallM(el_3490, KG.k_dispatchEvent, R.New(Event_78, ((V)"loadedmetadata")));
#line 1601 "platform"
R.CallM(el_3490, KG.k_dispatchEvent, R.New(Event_78, ((V)"loadeddata")));
#line 1601 "platform"
R.CallM(el_3490, KG.k_dispatchEvent, R.New(Event_78, ((V)"canplay")));
#line 1601 "platform"
R.CallM(el_3490, KG.k_dispatchEvent, R.New(Event_78, ((V)"canplaythrough")));
}
else
{
#line 1602 "platform"
if (R.SEq(c_3496, ((V)"p")))
{
#line 1602 "platform"
if (R.T(R.Get(el_3490, KG.k__playP)))
{
#line 1602 "platform"
R.CallM(R.Get(el_3490, KG.k__playP), KG.k_res);
#line 1602 "platform"
R.Set(el_3490, KG.k__playP, V.Null);
}
#line 1602 "platform"
R.CallM(el_3490, KG.k_dispatchEvent, R.New(Event_78, ((V)"play")));
#line 1602 "platform"
R.CallM(el_3490, KG.k_dispatchEvent, R.New(Event_78, ((V)"playing")));
}
else
{
#line 1603 "platform"
if (R.SEq(c_3496, ((V)"e")))
{
#line 1603 "platform"
R.Set(el_3490, KG.k__ended, V.True);
#line 1603 "platform"
R.Set(el_3490, KG.k__paused, V.True);
#line 1603 "platform"
R.CallM(el_3490, KG.k_dispatchEvent, R.New(Event_78, ((V)"pause")));
#line 1603 "platform"
R.CallM(el_3490, KG.k_dispatchEvent, R.New(Event_78, ((V)"ended")));
}
else
{
#line 1604 "platform"
if (R.SEq(c_3496, ((V)"x")))
{
#line 1604 "platform"
if (R.T(R.Get(el_3490, KG.k__playP)))
{
#line 1604 "platform"
R.CallM(R.Get(el_3490, KG.k__playP), KG.k_rej, R.New(DOMException_77, ((V)"failed to load"), ((V)"NotSupportedError")));
#line 1604 "platform"
R.Set(el_3490, KG.k__playP, V.Null);
}
#line 1604 "platform"
R.Set(el_3490, KG.k__paused, V.True);
#line 1604 "platform"
R.CallM(el_3490, KG.k__fireErr);
}
}
}
}
}
}
}
#line 1605 "platform"
R.CallM(el_3490, KG.k_dispatchEvent, R.New(Event_78, ((V)"timeupdate")));
}
}
}
return V.Undef;
}));
#line 1620 "platform"
__wsPoll_384 = R.Ctor(R.Fn("__wsPoll", 0, (V th4375) => {
V _t4379 = default, _t4380 = default;
V a_3515 = default;
#line 1620 "platform"
if (!R.T(R.Get(__ws_382, KG.k_size)))
{
#line 1620 "platform"
return V.Undef;
}
#line 1620 "platform"
a_3515 = V.Undef;
#line 1620 "platform"
try
{
#line 1620 "platform"
a_3515 = R.CallM(GL.c_JSON.Get(), KG.k_parse, R.CallM(__H_1, KG.k_wsPoll));
}
catch (Exception _ex4376)
{
V e_3516 = R.Caught(_ex4376);
#line 1620 "platform"
return V.Undef;
}
#line 1620 "platform"
{
foreach (V _it4377 in R.Iter(a_3515))
{
V id_3517 = default;
V e_3518 = default;
var _a4378 = R.ToArr(_it4377);
_t4379 = _a4378.At(0);
id_3517 = _t4379;
_t4380 = _a4378.At(1);
e_3518 = _t4380;
{
V w_3519 = default;
#line 1620 "platform"
w_3519 = R.CallM(__ws_382, KG.k_get, id_3517);
#line 1620 "platform"
if (R.T(w_3519))
{
#line 1620 "platform"
R.CallM(w_3519, KG.k__ev, e_3518);
}
}
}
}
return V.Undef;
}));
#line 1634 "platform"
__boot_388 = R.Ctor(R.Fn("__boot", 3, (V th4381, V html_3527, V href_3528, V isTest_3529) => {
V t0_3530 = default;
V frag_3531 = default;
V htmlEl_3532 = default;
V head_3533 = default;
V body_3534 = default;
#line 1634 "platform"
if (R.T(href_3528))
{
#line 1634 "platform"
__locHref_32 = href_3528;
}
#line 1634 "platform"
__isTest_31 = V.Bool(!!R.T(isTest_3529));
#line 1635 "platform"
t0_3530 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1636 "platform"
frag_3531 = R.Call(__parseHTML_126, V.Undef, R.Call(GL.c_String.Get(), V.Undef, html_3527));
#line 1637 "platform"
{
foreach (V _it4382 in R.Iter(frag_3531))
{
V n_3535 = default;
n_3535 = _it4382;
{
#line 1637 "platform"
R.CallM(document_385, KG.k_appendChild, n_3535);
}
}
}
#line 1638 "platform"
htmlEl_3532 = R.Get(document_385, KG.k_documentElement);
#line 1638 "platform"
if (!R.T(htmlEl_3532))
{
#line 1638 "platform"
htmlEl_3532 = R.CallM(document_385, KG.k_createElement, ((V)"html"));
#line 1638 "platform"
R.CallM(document_385, KG.k_appendChild, htmlEl_3532);
}
#line 1639 "platform"
head_3533 = R.CallM(R.Get(htmlEl_3532, KG.k_childNodes), KG.k_find, ((V)R.Fn("", 1, (V _ath4383, V n_3536) => {
return V.Bool(R.SEq(R.Get(n_3536, KG.k__tag), ((V)"head")));
})));
body_3534 = R.CallM(R.Get(htmlEl_3532, KG.k_childNodes), KG.k_find, ((V)R.Fn("", 1, (V _ath4384, V n_3537) => {
return V.Bool(R.SEq(R.Get(n_3537, KG.k__tag), ((V)"body")));
})));
#line 1640 "platform"
if (!R.T(head_3533))
{
#line 1640 "platform"
head_3533 = R.CallM(document_385, KG.k_createElement, ((V)"head"));
#line 1640 "platform"
R.CallM(htmlEl_3532, KG.k_insertBefore, head_3533, R.Get(htmlEl_3532, KG.k_firstChild));
}
#line 1640 "platform"
if (!R.T(body_3534))
{
#line 1640 "platform"
body_3534 = R.CallM(document_385, KG.k_createElement, ((V)"body"));
#line 1640 "platform"
R.CallM(htmlEl_3532, KG.k_appendChild, body_3534);
}
#line 1641 "platform"
R.Set(document_385, KG.k__head, head_3533);
#line 1641 "platform"
R.Set(document_385, KG.k__body, body_3534);
#line 1643 "platform"
R.Call(__walk_98, V.Undef, document_385, ((V)R.Fn("", 1, (V _ath4385, V e_3538) => {
#line 1643 "platform"
if (R.SEq(R.Get(e_3538, KG.k__tag), ((V)"script")))
{
#line 1643 "platform"
R.Set(e_3538, KG.k__ran, V.True);
}
return V.Undef;
})));
#line 1644 "platform"
__gameCanvasEl_258 = R.CallM(document_385, KG.k_getElementById, ((V)"cv"));
#line 1645 "platform"
R.Set(document_385, KG.k_readyState, ((V)"interactive"));
#line 1646 "platform"
R.CallM(__H_1, KG.k_log, ((V)0), R.Add(R.Add(((V)"WW_BOOT dom parsed in "), R.CallM(R.Sub(R.CallM(GL.c_performance.Get(), KG.k_now), t0_3530), KG.k_toFixed, ((V)1))), ((V)"ms")));
return V.Undef;
}));
#line 1649 "platform"
__bootDone_389 = R.Ctor(R.Fn("__bootDone", 0, (V th4386) => {
#line 1650 "platform"
R.CallM(document_385, KG.k_dispatchEvent, R.New(Event_78, ((V)"DOMContentLoaded"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1651 "platform"
R.Set(document_385, KG.k_readyState, ((V)"complete"));
#line 1652 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath4387) => {
#line 1652 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"load")));
#line 1652 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"pageshow")));
return V.Undef;
})), ((V)0));
#line 1653 "platform"
__booted_386 = V.True;
return V.Undef;
}));
#line 1657 "platform"
__frame_392 = R.Ctor(R.Fn("__frame", 0, (V th4388) => {
V P_3539 = default;
V t_3540 = default;
V t2_3541 = default;
V uiChanged_3542 = default;
V g_3543 = default;
V gc_3544 = default;
#line 1657 "platform"
R.PostInc(ref __frameNo_387, 1);
#line 1657 "platform"
__nowMs_260 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1657 "platform"
P_3539 = __prof_391;
#line 1657 "platform"
t_3540 = R.CallM(GL.c_performance.Get(), KG.k_now);
t2_3541 = V.Undef;
#line 1658 "platform"
try
{
#line 1658 "platform"
R.Call(__runTimers_15, V.Undef);
}
catch (Exception _ex4389)
{
V e_3545 = R.Caught(_ex4389);
#line 1658 "platform"
R.Call(__reportError_95, V.Undef, e_3545);
}
#line 1659 "platform"
R.Call(__stepFling_341, V.Undef);
#line 1660 "platform"
t2_3541 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1660 "platform"
R.Set(P_3539, KG.k_timers, R.Sub(t2_3541, t_3540));
#line 1660 "platform"
t_3540 = t2_3541;
#line 1661 "platform"
try
{
#line 1661 "platform"
R.Call(__runRaf_18, V.Undef, R.CallM(GL.c_performance.Get(), KG.k_now));
}
catch (Exception _ex4390)
{
V e_3546 = R.Caught(_ex4390);
#line 1661 "platform"
R.Call(__reportError_95, V.Undef, e_3546);
}
#line 1662 "platform"
t2_3541 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1662 "platform"
R.Set(P_3539, KG.k_raf, R.Sub(t2_3541, t_3540));
#line 1662 "platform"
t_3540 = t2_3541;
#line 1663 "platform"
try
{
#line 1663 "platform"
R.Call(__audioPoll_381, V.Undef);
}
catch (Exception _ex4391)
{
V e_3547 = R.Caught(_ex4391);
#line 1663 "platform"
R.Call(__reportError_95, V.Undef, e_3547);
}
#line 1664 "platform"
try
{
#line 1664 "platform"
R.Call(__wsPoll_384, V.Undef);
}
catch (Exception _ex4392)
{
V e_3548 = R.Caught(_ex4392);
#line 1664 "platform"
R.Call(__reportError_95, V.Undef, e_3548);
}
#line 1665 "platform"
uiChanged_3542 = V.False;
#line 1666 "platform"
try
{
#line 1666 "platform"
uiChanged_3542 = R.Call(__renderUI_283, V.Undef, V.False);
#line 1666 "platform"
if (R.T(__selPopup_318))
{
#line 1666 "platform"
R.Call(__paintSelPopup_348, V.Undef, __uiCtx_256);
#line 1666 "platform"
uiChanged_3542 = V.True;
}
}
catch (Exception _ex4393)
{
V e_3549 = R.Caught(_ex4393);
#line 1666 "platform"
R.Call(__reportError_95, V.Undef, e_3549);
}
#line 1667 "platform"
t2_3541 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1667 "platform"
R.Set(P_3539, KG.k_ui, R.Sub(t2_3541, t_3540));
#line 1667 "platform"
t_3540 = t2_3541;
#line 1668 "platform"
R.Call(__flushCanvas_50, V.Undef);
#line 1668 "platform"
R.Call(__aflush_355, V.Undef);
#line 1669 "platform"
R.Set(P_3539, KG.k_flush, R.Sub(R.CallM(GL.c_performance.Get(), KG.k_now), t_3540));
#line 1669 "platform"
R.PostIncM(P_3539, KG.k_n, 1);
#line 1670 "platform"
g_3543 = __gameRect_284;
gc_3544 = __gameCanvasEl_258;
#line 1672 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add((R.T(gc_3544) ? R.Get(gc_3544, KG.k__cid) : ((V)0)), ((V)",")), (R.T(g_3543) ? R.GetI(g_3543, ((V)0)) : ((V)0))), ((V)",")), (R.T(g_3543) ? R.GetI(g_3543, ((V)1)) : ((V)0))), ((V)",")), (R.T(g_3543) ? R.GetI(g_3543, ((V)2)) : ((V)0))), ((V)",")), (R.T(g_3543) ? R.GetI(g_3543, ((V)3)) : ((V)0))), ((V)",")), (R.T(__uiCanvas_255) ? R.Get(__uiCanvas_255, KG.k__cid) : ((V)0))), ((V)",")), (R.T(uiChanged_3542) ? ((V)1) : ((V)0))), ((V)",")), ((((R.T(gc_3544) && R.T(R.Get(gc_3544, KG.k__cs))) && R.SNe(R.Get(R.Get(gc_3544, KG.k__cs), KG.k_display), ((V)"none"))) && R.T(g_3543)) ? ((V)1) : ((V)0)));
return V.Undef;
}));
#line 1674 "platform"
__evalJSON_393 = R.Ctor(R.Fn("__evalJSON", 1, (V th4394, V src_3550) => {
V _t4397 = default, _t4398 = default;
#line 1674 "platform"
try
{
V r_3551 = default;
#line 1674 "platform"
r_3551 = R.Call(R.Seq(((V)0), GL.c_eval.Get()), V.Undef, src_3550);
#line 1674 "platform"
if ((R.T(r_3551) && R.SEq(((V)R.TypeOf(R.Get(r_3551, KG.k_then))), ((V)"function"))))
{
#line 1674 "platform"
return R.CallM(GL.c_JSON.Get(), KG.k_stringify, ((V)JsObject.New().P(KG.k_pending, V.True)));
}
#line 1674 "platform"
return R.CallM(GL.c_JSON.Get(), KG.k_stringify, ((V)JsObject.New().P(KG.k_ok, V.True).P(KG.k_v, ((r_3551).IsUndef ? V.Null : r_3551))), ((V)R.Fn("", 2, (V _ath4395, V k_3552, V v_3553) => {
return (R.SEq(((V)R.TypeOf(v_3553)), ((V)"function")) ? V.Undef : (R.InstOf(v_3553, Element_109) ? R.Add(R.Add(R.Add(((V)"<"), R.Get(v_3553, KG.k__tag)), (R.T(R.Get(v_3553, KG.k_id)) ? R.Add(((V)"#"), R.Get(v_3553, KG.k_id)) : ((V)""))), ((V)">")) : v_3553));
})));
}
catch (Exception _ex4396)
{
V e_3554 = R.Caught(_ex4396);
#line 1674 "platform"
return R.CallM(GL.c_JSON.Get(), KG.k_stringify, ((V)JsObject.New().P(KG.k_ok, V.False).P(KG.k_err, R.Call(GL.c_String.Get(), V.Undef, (R.T(_t4397 = (R.T(_t4398 = e_3554) ? R.Get(e_3554, KG.k_stack) : _t4398)) ? _t4397 : e_3554)))));
}
return V.Undef;
}));
#line 4 "platform"
#line 5 "platform"
__H_1 = R.Get(GL.c_globalThis.Get(), KG.k___WWHost);
#line 6 "platform"
window_2 = GL.c_globalThis.Get();
#line 6 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_window, GL.c_globalThis.Get());
#line 6 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_self, GL.c_globalThis.Get());
#line 6 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_top, GL.c_globalThis.Get());
#line 6 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_parent, GL.c_globalThis.Get());
#line 6 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_globalThis, GL.c_globalThis.Get());
#line 7 "platform"
__vw_3 = ((V)1280);
__vh_4 = ((V)720);
__dpr_5 = ((V)1);
__safe_6 = ((V)JsObject.New().P(KG.k_t, ((V)0)).P(KG.k_r, ((V)0)).P(KG.k_b, ((V)0)).P(KG.k_l, ((V)0)));
#line 8 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"innerWidth"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4399) => {
#line 8 "platform"
return __vw_3;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 9 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"innerHeight"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4400) => {
#line 9 "platform"
return __vh_4;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 10 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"outerWidth"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4401) => {
#line 10 "platform"
return __vw_3;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 11 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"outerHeight"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4402) => {
#line 11 "platform"
return __vh_4;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 12 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"devicePixelRatio"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4403) => {
#line 12 "platform"
return __dpr_5;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 13 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_scrollX, ((V)0));
#line 13 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_scrollY, ((V)0));
#line 13 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_pageXOffset, ((V)0));
#line 13 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_pageYOffset, ((V)0));
#line 13 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_scrollTo, ((V)R.Ctor(R.Fn("", 0, (V th4404) => {
return V.Undef;
}))));
#line 13 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_scrollBy, ((V)R.Ctor(R.Fn("", 0, (V th4405) => {
return V.Undef;
}))));
#line 15 "platform"
R.Call(((V)R.Ctor(R.Fn("", 0, (V th4406) => {
V fmt_394 = default;
#line 15 "platform"
fmt_394 = ((V)R.Fn("fmt", 1, (V _ath4407, V a_395) => {
return R.CallM(R.CallM(a_395, KG.k_map, ((V)R.Fn("", 1, (V _ath4408, V x_396) => {
V _t4409 = default;
#line 15 "platform"
if (R.SEq(((V)R.TypeOf(x_396)), ((V)"string")))
{
#line 15 "platform"
return x_396;
}
#line 15 "platform"
if (R.InstOf(x_396, GL.c_Error.Get()))
{
#line 15 "platform"
return (R.T(_t4409 = R.Get(x_396, KG.k_stack)) ? _t4409 : R.Call(GL.c_String.Get(), V.Undef, x_396));
}
#line 15 "platform"
try
{
#line 15 "platform"
return R.CallM(GL.c_JSON.Get(), KG.k_stringify, x_396);
}
catch (Exception _ex4410)
{
V e_397 = R.Caught(_ex4410);
#line 15 "platform"
return R.Call(GL.c_String.Get(), V.Undef, x_396);
}
return V.Undef;
}))), KG.k_join, ((V)" "));
}));
#line 16 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_console, ((V)JsObject.New().P(KG.k_log, R.Fn("log", 0, (V _ath4411, V[] args4411) => {
V a_398 = default;
a_398 = R.Rest(args4411, 0);
return R.CallM(__H_1, KG.k_log, ((V)0), R.Call(fmt_394, V.Undef, a_398));
})).P(KG.k_info, R.Fn("info", 0, (V _ath4412, V[] args4412) => {
V a_399 = default;
a_399 = R.Rest(args4412, 0);
return R.CallM(__H_1, KG.k_log, ((V)0), R.Call(fmt_394, V.Undef, a_399));
})).P(KG.k_debug, R.Fn("debug", 0, (V _ath4413) => {
return V.Undef;
})).P(KG.k_warn, R.Fn("warn", 0, (V _ath4414, V[] args4414) => {
V a_400 = default;
a_400 = R.Rest(args4414, 0);
return R.CallM(__H_1, KG.k_log, ((V)1), R.Call(fmt_394, V.Undef, a_400));
})).P(KG.k_error, R.Fn("error", 0, (V _ath4415, V[] args4415) => {
V a_401 = default;
a_401 = R.Rest(args4415, 0);
return R.CallM(__H_1, KG.k_log, ((V)2), R.Call(fmt_394, V.Undef, a_401));
})).P(KG.k_trace, R.Fn("trace", 0, (V _ath4416) => {
return V.Undef;
})).P(KG.k_assert, R.Fn("assert", 1, (V _ath4417, V[] args4417) => {
V c_402 = default;
V a_403 = default;
c_402 = R.Arg(args4417, 0);
a_403 = R.Rest(args4417, 1);
#line 16 "platform"
if (!R.T(c_402))
{
#line 16 "platform"
R.CallM(__H_1, KG.k_log, ((V)2), R.Add(((V)"Assertion failed "), R.Call(fmt_394, V.Undef, a_403)));
}
return V.Undef;
})).P(KG.k_time, R.Fn("time", 0, (V _ath4418) => {
return V.Undef;
})).P(KG.k_timeEnd, R.Fn("timeEnd", 0, (V _ath4419) => {
return V.Undef;
})).P(KG.k_group, R.Fn("group", 0, (V _ath4420) => {
return V.Undef;
})).P(KG.k_groupEnd, R.Fn("groupEnd", 0, (V _ath4421) => {
return V.Undef;
})).P(KG.k_table, R.Fn("table", 0, (V _ath4422, V[] args4422) => {
V a_404 = default;
a_404 = R.Rest(args4422, 0);
return R.CallM(__H_1, KG.k_log, ((V)0), R.Call(fmt_394, V.Undef, a_404));
}))));
return V.Undef;
}))), V.Undef);
#line 18 "platform"
__t0_7 = R.CallM(__H_1, KG.k_now);
#line 19 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_performance, ((V)JsObject.New().P(KG.k_now, R.Fn("now", 0, (V _ath4423) => {
return R.Sub(R.CallM(__H_1, KG.k_now), __t0_7);
})).P(KG.k_timeOrigin, R.CallM(GL.c_Date.Get(), KG.k_now)).P(KG.k_mark, R.Ctor(R.Fn("mark", 0, (V th4424) => {
return V.Undef;
}))).P(KG.k_measure, R.Ctor(R.Fn("measure", 0, (V th4425) => {
return V.Undef;
}))).P(KG.k_getEntriesByName, R.Ctor(R.Fn("getEntriesByName", 0, (V th4426) => {
#line 19 "platform"
return ((V)R.Arr());
return V.Undef;
}))).P(KG.k_memory, ((V)JsObject.New().P(KG.k_usedJSHeapSize, ((V)0))))));
#line 21 "platform"
__timerSeq_8 = ((V)1);
#line 21 "platform"
__timers_9 = R.New(GL.c_Map.Get());
#line 21 "platform"
__theap_10 = ((V)R.Arr());
#line 22 "platform"
#line 23 "platform"
#line 24 "platform"
#line 25 "platform"
#line 26 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_setTimeout, ((V)R.Fn("", 2, (V _ath4427, V[] args4427) => {
V fn_424 = default;
V ms_425 = default;
V a_426 = default;
fn_424 = R.Arg(args4427, 0);
ms_425 = R.Arg(args4427, 1);
a_426 = R.Rest(args4427, 2);
return R.Call(__addTimer_14, V.Undef, fn_424, ms_425, a_426, V.False);
})));
#line 27 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_setInterval, ((V)R.Fn("", 2, (V _ath4428, V[] args4428) => {
V fn_427 = default;
V ms_428 = default;
V a_429 = default;
fn_427 = R.Arg(args4428, 0);
ms_428 = R.Arg(args4428, 1);
a_429 = R.Rest(args4428, 2);
return R.Call(__addTimer_14, V.Undef, fn_427, ms_428, a_429, V.True);
})));
#line 28 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_clearTimeout, R.Set(GL.c_globalThis.Get(), KG.k_clearInterval, ((V)R.Fn("", 1, (V _ath4429, V id_430) => {
V t_431 = default;
#line 28 "platform"
t_431 = R.CallM(__timers_9, KG.k_get, id_430);
#line 28 "platform"
if (R.T(t_431))
{
#line 28 "platform"
R.Set(t_431, KG.k_dead, V.True);
#line 28 "platform"
R.CallM(__timers_9, KG.k_delete, id_430);
}
return V.Undef;
}))));
#line 29 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_queueMicrotask, ((V)R.Fn("", 1, (V _ath4430, V fn_432) => {
return R.CallM(R.CallM(GL.c_Promise.Get(), KG.k_resolve), KG.k_then, fn_432);
})));
#line 30 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_requestIdleCallback, ((V)R.Fn("", 1, (V _ath4431, V fn_433) => {
return R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath4432) => {
return R.Call(fn_433, V.Undef, ((V)JsObject.New().P(KG.k_didTimeout, V.False).P(KG.k_timeRemaining, R.Fn("timeRemaining", 0, (V _ath4433) => {
return ((V)10);
}))));
})), ((V)1));
})));
#line 30 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_cancelIdleCallback, GL.c_clearTimeout.Get());
#line 31 "platform"
#line 32 "platform"
__rafSeq_16 = ((V)1);
#line 32 "platform"
__rafs_17 = R.New(GL.c_Map.Get());
#line 33 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_requestAnimationFrame, ((V)R.Fn("", 1, (V _ath4434, V fn_438) => {
V id_439 = default;
#line 33 "platform"
id_439 = R.PostInc(ref __rafSeq_16, 1);
#line 33 "platform"
R.CallM(__rafs_17, KG.k_set, id_439, fn_438);
#line 33 "platform"
return id_439;
return V.Undef;
})));
#line 34 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_cancelAnimationFrame, ((V)R.Fn("", 1, (V _ath4435, V id_440) => {
#line 34 "platform"
R.CallM(__rafs_17, KG.k_delete, id_440);
return V.Undef;
})));
#line 35 "platform"
#line 37 "platform"
__B64_19 = ((V)"ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/");
#line 37 "platform"
__B64R_20 = R.CallM(R.New(GL.c_Int16Array.Get(), ((V)256)), KG.k_fill, ((V)(-1)));
#line 37 "platform"
{
V i_445 = default;
i_445 = ((V)0);
for (; R.Lt(i_445, ((V)64)); R.PostInc(ref i_445, 1))
{
#line 37 "platform"
R.SetI(__B64R_20, R.CallM(__B64_19, KG.k_charCodeAt, i_445), i_445);
}
}
#line 37 "platform"
R.SetI(__B64R_20, ((V)45), ((V)62));
#line 37 "platform"
R.SetI(__B64R_20, ((V)95), ((V)63));
#line 38 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_atob, ((V)R.Ctor(R.Fn("", 1, (V th4436, V s_446) => {
V bytes_447 = default;
V out_448 = default;
V CH_449 = default;
#line 38 "platform"
s_446 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, s_446), KG.k_replace, ((V)R.Re("[\\t\\n\\f\\r ]+", "g")), ((V)""));
#line 38 "platform"
if (R.SEq(R.Mod(R.Get(s_446, KG.k_length), ((V)4)), ((V)0)))
{
#line 38 "platform"
s_446 = R.CallM(s_446, KG.k_replace, ((V)R.Re("==?$", "")), ((V)""));
}
#line 38 "platform"
if ((R.SEq(R.Mod(R.Get(s_446, KG.k_length), ((V)4)), ((V)1)) || R.T(R.CallM(((V)R.Re("[^A-Za-z0-9+/]", "")), KG.k_test, s_446))))
{
#line 38 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"Invalid character"), ((V)"InvalidCharacterError")));
}
#line 38 "platform"
bytes_447 = R.Call(__b64bytes_21, V.Undef, s_446);
#line 38 "platform"
out_448 = ((V)"");
#line 38 "platform"
CH_449 = ((V)8192);
#line 38 "platform"
{
V i_450 = default;
i_450 = ((V)0);
for (; R.Lt(i_450, R.Get(bytes_447, KG.k_length)); i_450 = R.Add(i_450, CH_449))
{
#line 38 "platform"
out_448 = R.Add(out_448, R.CallM(R.Get(GL.c_String.Get(), KG.k_fromCharCode), KG.k_apply, V.Null, R.CallM(bytes_447, KG.k_subarray, i_450, R.Add(i_450, CH_449))));
}
}
#line 38 "platform"
return out_448;
return V.Undef;
}))));
#line 39 "platform"
#line 40 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_btoa, ((V)R.Ctor(R.Fn("", 1, (V th4437, V s_458) => {
V out_459 = default;
V i_460 = default;
V r_461 = default;
#line 40 "platform"
s_458 = R.Call(GL.c_String.Get(), V.Undef, s_458);
#line 40 "platform"
out_459 = ((V)"");
#line 40 "platform"
i_460 = ((V)0);
#line 40 "platform"
{
for (; R.Lt(R.Add(i_460, ((V)2)), R.Get(s_458, KG.k_length)); i_460 = R.Add(i_460, ((V)3)))
{
V n_462 = default;
#line 40 "platform"
n_462 = R.BitOr(R.BitOr(R.Shl(R.CallM(s_458, KG.k_charCodeAt, i_460), ((V)16)), R.Shl(R.CallM(s_458, KG.k_charCodeAt, R.Add(i_460, ((V)1))), ((V)8))), R.CallM(s_458, KG.k_charCodeAt, R.Add(i_460, ((V)2))));
#line 40 "platform"
if (R.T(R.UShr(n_462, ((V)24))))
{
#line 40 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"Invalid character"), ((V)"InvalidCharacterError")));
}
#line 40 "platform"
out_459 = R.Add(out_459, R.Add(R.Add(R.Add(R.GetI(__B64_19, R.BitAnd(R.Shr(n_462, ((V)18)), ((V)63))), R.GetI(__B64_19, R.BitAnd(R.Shr(n_462, ((V)12)), ((V)63)))), R.GetI(__B64_19, R.BitAnd(R.Shr(n_462, ((V)6)), ((V)63)))), R.GetI(__B64_19, R.BitAnd(n_462, ((V)63)))));
}
}
#line 40 "platform"
r_461 = R.Sub(R.Get(s_458, KG.k_length), i_460);
#line 40 "platform"
if (R.SEq(r_461, ((V)1)))
{
V n_463 = default;
#line 40 "platform"
n_463 = R.Shl(R.CallM(s_458, KG.k_charCodeAt, i_460), ((V)16));
#line 40 "platform"
out_459 = R.Add(out_459, R.Add(R.Add(R.GetI(__B64_19, R.BitAnd(R.Shr(n_463, ((V)18)), ((V)63))), R.GetI(__B64_19, R.BitAnd(R.Shr(n_463, ((V)12)), ((V)63)))), ((V)"==")));
}
else
{
#line 40 "platform"
if (R.SEq(r_461, ((V)2)))
{
V n_464 = default;
#line 40 "platform"
n_464 = R.BitOr(R.Shl(R.CallM(s_458, KG.k_charCodeAt, i_460), ((V)16)), R.Shl(R.CallM(s_458, KG.k_charCodeAt, R.Add(i_460, ((V)1))), ((V)8)));
#line 40 "platform"
out_459 = R.Add(out_459, R.Add(R.Add(R.Add(R.GetI(__B64_19, R.BitAnd(R.Shr(n_464, ((V)18)), ((V)63))), R.GetI(__B64_19, R.BitAnd(R.Shr(n_464, ((V)12)), ((V)63)))), R.GetI(__B64_19, R.BitAnd(R.Shr(n_464, ((V)6)), ((V)63)))), ((V)"=")));
}
}
#line 40 "platform"
return out_459;
return V.Undef;
}))));
#line 41 "platform"
{
V _par4438 = V.Undef;
JsFunction _cls4438 = R.Class(R.Fn("TextEncoder", 0, (V th4438, V[] a4438) => V.Undef), _par4438);
R.Method(_cls4438, false, KG.k_encode, R.Fn("encode", 1, (V th4439, V s_465) => {
V out_466 = default;
#line 41 "platform"
s_465 = R.Call(GL.c_String.Get(), V.Undef, s_465);
#line 41 "platform"
out_466 = ((V)R.Arr());
#line 41 "platform"
{
foreach (V _it4440 in R.Iter(s_465))
{
V ch_467 = default;
ch_467 = _it4440;
{
V c_468 = default;
#line 41 "platform"
c_468 = R.CallM(ch_467, KG.k_codePointAt, ((V)0));
#line 41 "platform"
if (R.Lt(c_468, ((V)128)))
{
#line 41 "platform"
R.CallM(out_466, KG.k_push, c_468);
}
else
{
#line 41 "platform"
if (R.Lt(c_468, ((V)2048)))
{
#line 41 "platform"
R.CallM(out_466, KG.k_push, R.BitOr(((V)192), R.Shr(c_468, ((V)6))), R.BitOr(((V)128), R.BitAnd(c_468, ((V)63))));
}
else
{
#line 41 "platform"
if (R.Lt(c_468, ((V)65536)))
{
#line 41 "platform"
R.CallM(out_466, KG.k_push, R.BitOr(((V)224), R.Shr(c_468, ((V)12))), R.BitOr(((V)128), R.BitAnd(R.Shr(c_468, ((V)6)), ((V)63))), R.BitOr(((V)128), R.BitAnd(c_468, ((V)63))));
}
else
{
#line 41 "platform"
R.CallM(out_466, KG.k_push, R.BitOr(((V)240), R.Shr(c_468, ((V)18))), R.BitOr(((V)128), R.BitAnd(R.Shr(c_468, ((V)12)), ((V)63))), R.BitOr(((V)128), R.BitAnd(R.Shr(c_468, ((V)6)), ((V)63))), R.BitOr(((V)128), R.BitAnd(c_468, ((V)63))));
}
}
}
}
}
}
#line 41 "platform"
return R.New(GL.c_Uint8Array.Get(), out_466);
return V.Undef;
}));
TextEncoder_22 = _cls4438;
}
#line 42 "platform"
{
V _par4441 = V.Undef;
JsFunction _cls4441 = R.Class(R.Fn("TextDecoder", 0, (V th4441, V[] a4441) => V.Undef), _par4441);
R.Method(_cls4441, false, KG.k_decode, R.Fn("decode", 1, (V th4442, V b_469) => {
V _t4443 = default;
V u_470 = default;
V s_471 = default;
V i_472 = default;
#line 42 "platform"
if (!R.T(b_469))
{
#line 42 "platform"
return ((V)"");
}
#line 42 "platform"
u_470 = (R.InstOf(b_469, GL.c_Uint8Array.Get()) ? b_469 : R.New(GL.c_Uint8Array.Get(), (R.T(_t4443 = R.Get(b_469, KG.k_buffer)) ? _t4443 : b_469)));
#line 42 "platform"
s_471 = ((V)"");
i_472 = ((V)0);
#line 42 "platform"
while (R.Lt(i_472, R.Get(u_470, KG.k_length)))
{
V c_473 = default;
#line 42 "platform"
c_473 = R.GetI(u_470, R.PostInc(ref i_472, 1));
#line 42 "platform"
if (R.Ge(c_473, ((V)240)))
{
#line 42 "platform"
c_473 = R.BitOr(R.BitOr(R.BitOr(R.Shl(R.BitAnd(c_473, ((V)7)), ((V)18)), R.Shl(R.BitAnd(R.GetI(u_470, R.PostInc(ref i_472, 1)), ((V)63)), ((V)12))), R.Shl(R.BitAnd(R.GetI(u_470, R.PostInc(ref i_472, 1)), ((V)63)), ((V)6))), R.BitAnd(R.GetI(u_470, R.PostInc(ref i_472, 1)), ((V)63)));
}
else
{
#line 42 "platform"
if (R.Ge(c_473, ((V)224)))
{
#line 42 "platform"
c_473 = R.BitOr(R.BitOr(R.Shl(R.BitAnd(c_473, ((V)15)), ((V)12)), R.Shl(R.BitAnd(R.GetI(u_470, R.PostInc(ref i_472, 1)), ((V)63)), ((V)6))), R.BitAnd(R.GetI(u_470, R.PostInc(ref i_472, 1)), ((V)63)));
}
else
{
#line 42 "platform"
if (R.Ge(c_473, ((V)192)))
{
#line 42 "platform"
c_473 = R.BitOr(R.Shl(R.BitAnd(c_473, ((V)31)), ((V)6)), R.BitAnd(R.GetI(u_470, R.PostInc(ref i_472, 1)), ((V)63)));
}
}
}
#line 42 "platform"
s_471 = R.Add(s_471, R.CallM(GL.c_String.Get(), KG.k_fromCodePoint, c_473));
}
#line 42 "platform"
return s_471;
return V.Undef;
}));
TextDecoder_23 = _cls4441;
}
#line 43 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_TextEncoder, TextEncoder_22);
#line 43 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_TextDecoder, TextDecoder_23);
#line 44 "platform"
if (R.SNe(((V)R.TypeOf(GL.c_structuredClone.TypeofGet())), ((V)"function")))
{
#line 44 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_structuredClone, ((V)R.Fn("", 1, (V _ath4444, V v_474) => {
return ((v_474).IsUndef ? V.Undef : R.CallM(GL.c_JSON.Get(), KG.k_parse, R.CallM(GL.c_JSON.Get(), KG.k_stringify, v_474)));
})));
}
#line 46 "platform"
{
V _par4445 = V.Undef;
JsFunction _cls4445 = R.Class(R.Fn("Blob", 2, (V th4446, V[] args4446) => {
V _t4447 = default, _t4448 = default, _t4450 = default;
V parts_475 = default;
V opt_476 = default;
V bufs_477 = default;
V n_478 = default;
V all_479 = default;
V o_480 = default;
parts_475 = R.Arg(args4446, 0);
opt_476 = R.Arg(args4446, 1);
#line 46 "platform"
R.Set(th4446, KG.k_type, (R.T(_t4447 = (R.T(_t4448 = opt_476) ? R.Get(opt_476, KG.k_type) : _t4448)) ? _t4447 : ((V)"")));
#line 46 "platform"
bufs_477 = ((V)R.Arr());
#line 46 "platform"
n_478 = ((V)0);
#line 46 "platform"
{
foreach (V _it4449 in R.Iter((R.T(_t4450 = parts_475) ? _t4450 : ((V)R.Arr()))))
{
V p_481 = default;
p_481 = _it4449;
{
V u_482 = default;
#line 46 "platform"
u_482 = V.Undef;
#line 46 "platform"
if (R.SEq(((V)R.TypeOf(p_481)), ((V)"string")))
{
#line 46 "platform"
u_482 = R.CallM(R.New(TextEncoder_22), KG.k_encode, p_481);
}
else
{
#line 46 "platform"
if (R.InstOf(p_481, Blob_24))
{
#line 46 "platform"
u_482 = R.Get(p_481, KG.k__u);
}
else
{
#line 46 "platform"
if (R.InstOf(p_481, GL.c_ArrayBuffer.Get()))
{
#line 46 "platform"
u_482 = R.New(GL.c_Uint8Array.Get(), p_481);
}
else
{
#line 46 "platform"
if (R.T(R.CallM(GL.c_ArrayBuffer.Get(), KG.k_isView, p_481)))
{
#line 46 "platform"
u_482 = R.New(GL.c_Uint8Array.Get(), R.Get(p_481, KG.k_buffer), R.Get(p_481, KG.k_byteOffset), R.Get(p_481, KG.k_byteLength));
}
else
{
#line 46 "platform"
u_482 = R.CallM(R.New(TextEncoder_22), KG.k_encode, R.Call(GL.c_String.Get(), V.Undef, p_481));
}
}
}
}
#line 46 "platform"
R.CallM(bufs_477, KG.k_push, u_482);
#line 46 "platform"
n_478 = R.Add(n_478, R.Get(u_482, KG.k_length));
}
}
}
#line 46 "platform"
all_479 = R.New(GL.c_Uint8Array.Get(), n_478);
#line 46 "platform"
o_480 = ((V)0);
#line 46 "platform"
{
foreach (V _it4451 in R.Iter(bufs_477))
{
V u_483 = default;
u_483 = _it4451;
{
#line 46 "platform"
R.CallM(all_479, KG.k_set, u_483, o_480);
#line 46 "platform"
o_480 = R.Add(o_480, R.Get(u_483, KG.k_length));
}
}
}
#line 46 "platform"
R.Set(th4446, KG.k__u, all_479);
#line 46 "platform"
R.Set(th4446, KG.k_size, n_478);
return V.Undef;
}), _par4445);
R.Method(_cls4445, false, KG.k_arrayBuffer, R.Fn("arrayBuffer", 0, (V th4452) => {
#line 47 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, R.Get(R.CallM(R.Get(th4452, KG.k__u), KG.k_slice), KG.k_buffer));
return V.Undef;
}));
R.Method(_cls4445, false, KG.k_text, R.Fn("text", 0, (V th4453) => {
#line 47 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, R.CallM(R.New(TextDecoder_23), KG.k_decode, R.Get(th4453, KG.k__u)));
return V.Undef;
}));
R.Method(_cls4445, false, KG.k_slice, R.Fn("slice", 3, (V th4454, V a_484, V b_485, V t_486) => {
V _t4455 = default;
V x_487 = default;
#line 47 "platform"
x_487 = R.New(Blob_24, ((V)R.Arr()), ((V)JsObject.New().P(KG.k_type, (R.T(_t4455 = t_486) ? _t4455 : R.Get(th4454, KG.k_type)))));
#line 47 "platform"
R.Set(x_487, KG.k__u, R.CallM(R.Get(th4454, KG.k__u), KG.k_slice, a_484, b_485));
#line 47 "platform"
R.Set(x_487, KG.k_size, R.Get(R.Get(x_487, KG.k__u), KG.k_length));
#line 47 "platform"
return x_487;
return V.Undef;
}));
Blob_24 = _cls4445;
}
#line 48 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_Blob, Blob_24);
#line 48 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_File, ((Func<V>)(() => { V _par4458 = Blob_24; JsFunction _cls4458 = R.Class(R.Fn("File", 3, (V th4459, V[] args4459) => {
V p_489 = default;
V name_490 = default;
V o_491 = default;
p_489 = R.Arg(args4459, 0);
name_490 = R.Arg(args4459, 1);
o_491 = R.Arg(args4459, 2);
#line 48 "platform"
R.SuperCall(_par4458, th4459, p_489, o_491);
#line 48 "platform"
R.Set(th4459, KG.k_name, name_490);
return V.Undef;
}), _par4458); _t4456 = _cls4458; _t4457 = _cls4458; return _t4457; }))());
#line 49 "platform"
__blobUrls_25 = R.New(GL.c_Map.Get());
#line 49 "platform"
__blobSeq_26 = ((V)1);
#line 50 "platform"
{
V _par4460 = V.Undef;
JsFunction _cls4460 = R.Class(R.Fn("URLImpl", 2, (V th4461, V[] args4461) => {
V _t4462 = default, _t4463 = default, _t4464 = default, _t4465 = default, _t4466 = default, _t4467 = default;
V u_492 = default;
V base_493 = default;
V m_494 = default;
u_492 = R.Arg(args4461, 0);
base_493 = R.Arg(args4461, 1);
#line 50 "platform"
u_492 = R.Call(GL.c_String.Get(), V.Undef, u_492);
#line 50 "platform"
if ((R.T(base_493) && !R.T(R.CallM(((V)R.Re("^[a-z]+:", "i")), KG.k_test, u_492))))
{
V b_495 = default;
#line 50 "platform"
b_495 = R.Call(GL.c_String.Get(), V.Undef, base_493);
#line 50 "platform"
u_492 = R.Add(R.CallM(b_495, KG.k_replace, ((V)R.Re("[^/]*$", "")), ((V)"")), u_492);
}
#line 50 "platform"
R.Set(th4461, KG.k_href, u_492);
#line 50 "platform"
m_494 = R.CallM(((V)R.Re("^([a-z][a-z0-9+.-]*:)(\\/\\/([^/?#]*))?([^?#]*)(\\?[^#]*)?(#.*)?$", "i")), KG.k_exec, u_492);
#line 50 "platform"
if (!R.T(m_494))
{
#line 50 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"Invalid URL")));
}
#line 50 "platform"
R.Set(th4461, KG.k_protocol, R.GetI(m_494, ((V)1)));
#line 50 "platform"
R.Set(th4461, KG.k_host, (R.T(_t4462 = R.GetI(m_494, ((V)3))) ? _t4462 : ((V)"")));
#line 50 "platform"
R.Set(th4461, KG.k_hostname, R.CallM(R.Get(th4461, KG.k_host), KG.k_replace, ((V)R.Re(":\\d+$", "")), ((V)"")));
#line 50 "platform"
R.Set(th4461, KG.k_port, (R.T(_t4463 = R.GetI((R.T(_t4464 = R.CallM(((V)R.Re(":(\\d+)$", "")), KG.k_exec, R.Get(th4461, KG.k_host))) ? _t4464 : ((V)R.Arr())), ((V)1))) ? _t4463 : ((V)"")));
#line 50 "platform"
R.Set(th4461, KG.k_pathname, (R.T(_t4465 = R.GetI(m_494, ((V)4))) ? _t4465 : ((V)"/")));
#line 50 "platform"
R.Set(th4461, KG.k_search, (R.T(_t4466 = R.GetI(m_494, ((V)5))) ? _t4466 : ((V)"")));
#line 50 "platform"
R.Set(th4461, KG.k_hash, (R.T(_t4467 = R.GetI(m_494, ((V)6))) ? _t4467 : ((V)"")));
#line 50 "platform"
R.Set(th4461, KG.k_origin, (R.SEq(R.Get(th4461, KG.k_protocol), ((V)"file:")) ? ((V)"null") : R.Add(R.Add(R.Get(th4461, KG.k_protocol), ((V)"//")), R.Get(th4461, KG.k_host))));
#line 50 "platform"
R.Set(th4461, KG.k_searchParams, R.New(URLSearchParams_28, R.Get(th4461, KG.k_search)));
return V.Undef;
}), _par4460);
R.Method(_cls4460, false, KG.k_toString, R.Fn("toString", 0, (V th4468) => {
#line 50 "platform"
return R.Get(th4468, KG.k_href);
return V.Undef;
}));
R.Method(_cls4460, true, KG.k_createObjectURL, R.Fn("createObjectURL", 1, (V th4469, V b_496) => {
V id_497 = default;
#line 51 "platform"
id_497 = R.Add(((V)"blob:ww/"), R.PostInc(ref __blobSeq_26, 1));
#line 51 "platform"
R.CallM(__blobUrls_25, KG.k_set, id_497, b_496);
#line 51 "platform"
return id_497;
return V.Undef;
}));
R.Method(_cls4460, true, KG.k_revokeObjectURL, R.Fn("revokeObjectURL", 1, (V th4470, V id_498) => {
#line 51 "platform"
R.CallM(__blobUrls_25, KG.k_delete, id_498);
return V.Undef;
}));
URLImpl_27 = _cls4460;
}
#line 52 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_URL, URLImpl_27);
#line 52 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_webkitURL, URLImpl_27);
#line 53 "platform"
{
V _par4471 = V.Undef;
JsFunction _cls4471 = R.Class(R.Fn("URLSearchParams", 1, (V th4472, V[] args4472) => {
V _t4473 = default;
V s_499 = default;
s_499 = R.Arg(args4472, 0);
#line 53 "platform"
R.Set(th4472, KG.k__p, ((V)R.Arr()));
#line 53 "platform"
s_499 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, (R.T(_t4473 = s_499) ? _t4473 : ((V)""))), KG.k_replace, ((V)R.Re("^\\?", "")), ((V)""));
#line 53 "platform"
if (R.T(s_499))
{
#line 53 "platform"
{
foreach (V _it4474 in R.Iter(R.CallM(s_499, KG.k_split, ((V)"&"))))
{
V kv_500 = default;
kv_500 = _it4474;
{
V i_501 = default;
V k_502 = default;
V v_503 = default;
#line 53 "platform"
i_501 = R.CallM(kv_500, KG.k_indexOf, ((V)"="));
#line 53 "platform"
k_502 = (R.Lt(i_501, ((V)0)) ? kv_500 : R.CallM(kv_500, KG.k_slice, ((V)0), i_501));
v_503 = (R.Lt(i_501, ((V)0)) ? ((V)"") : R.CallM(kv_500, KG.k_slice, R.Add(i_501, ((V)1))));
#line 53 "platform"
R.CallM(R.Get(th4472, KG.k__p), KG.k_push, ((V)R.Arr(R.Call(GL.c_decodeURIComponent.Get(), V.Undef, R.CallM(k_502, KG.k_replace, ((V)R.Re("\\+", "g")), ((V)" "))), R.Call(GL.c_decodeURIComponent.Get(), V.Undef, R.CallM(v_503, KG.k_replace, ((V)R.Re("\\+", "g")), ((V)" "))))));
}
}
}
}
return V.Undef;
}), _par4471);
R.Method(_cls4471, false, KG.k_get, R.Fn("get", 1, (V th4475, V k_504) => {
V e_505 = default;
#line 53 "platform"
e_505 = R.CallM(R.Get(th4475, KG.k__p), KG.k_find, ((V)R.Fn("", 1, (V _ath4476, V x_506) => {
return V.Bool(R.SEq(R.GetI(x_506, ((V)0)), k_504));
})));
#line 53 "platform"
return (R.T(e_505) ? R.GetI(e_505, ((V)1)) : V.Null);
return V.Undef;
}));
R.Method(_cls4471, false, KG.k_has, R.Fn("has", 1, (V th4477, V k_507) => {
#line 53 "platform"
return R.CallM(R.Get(th4477, KG.k__p), KG.k_some, ((V)R.Fn("", 1, (V _ath4478, V x_508) => {
return V.Bool(R.SEq(R.GetI(x_508, ((V)0)), k_507));
})));
return V.Undef;
}));
R.Method(_cls4471, false, KG.k_set, R.Fn("set", 2, (V th4479, V k_509, V v_510) => {
#line 53 "platform"
R.CallM(th4479, KG.k_delete, k_509);
#line 53 "platform"
R.CallM(R.Get(th4479, KG.k__p), KG.k_push, ((V)R.Arr(k_509, R.Call(GL.c_String.Get(), V.Undef, v_510))));
return V.Undef;
}));
R.Method(_cls4471, false, KG.k_append, R.Fn("append", 2, (V th4480, V k_511, V v_512) => {
#line 53 "platform"
R.CallM(R.Get(th4480, KG.k__p), KG.k_push, ((V)R.Arr(k_511, R.Call(GL.c_String.Get(), V.Undef, v_512))));
return V.Undef;
}));
R.Method(_cls4471, false, KG.k_delete, R.Fn("delete", 1, (V th4481, V k_513) => {
#line 53 "platform"
R.Set(th4481, KG.k__p, R.CallM(R.Get(th4481, KG.k__p), KG.k_filter, ((V)R.Fn("", 1, (V _ath4482, V x_514) => {
return V.Bool(R.SNe(R.GetI(x_514, ((V)0)), k_513));
}))));
return V.Undef;
}));
R.Method(_cls4471, false, KG.k_toString, R.Fn("toString", 0, (V th4483) => {
#line 53 "platform"
return R.CallM(R.CallM(R.Get(th4483, KG.k__p), KG.k_map, ((V)R.Fn("", 1, (V _ath4484, V[] args4484) => {
V _t4486 = default, _t4487 = default;
V k_515 = default;
V v_516 = default;
var _a4485 = R.ToArr(R.Arg(args4484, 0));
_t4486 = _a4485.At(0);
k_515 = _t4486;
_t4487 = _a4485.At(1);
v_516 = _t4487;
return R.Add(R.Add(R.Call(GL.c_encodeURIComponent.Get(), V.Undef, k_515), ((V)"=")), R.Call(GL.c_encodeURIComponent.Get(), V.Undef, v_516));
}))), KG.k_join, ((V)"&"));
return V.Undef;
}));
R.Method(_cls4471, false, KG.k_forEach, R.Fn("forEach", 1, (V th4488, V f_517) => {
V _t4491 = default, _t4492 = default;
#line 53 "platform"
{
foreach (V _it4489 in R.Iter(R.Get(th4488, KG.k__p)))
{
V k_518 = default;
V v_519 = default;
var _a4490 = R.ToArr(_it4489);
_t4491 = _a4490.At(0);
k_518 = _t4491;
_t4492 = _a4490.At(1);
v_519 = _t4492;
{
#line 53 "platform"
R.Call(f_517, V.Undef, v_519, k_518, th4488);
}
}
}
return V.Undef;
}));
URLSearchParams_28 = _cls4471;
}
#line 54 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_URLSearchParams, URLSearchParams_28);
#line 56 "platform"
{
V _par4493 = V.Undef;
JsFunction _cls4493 = R.Class(R.Fn("Storage", 1, (V th4494, V[] args4494) => {
V _t4495 = default;
V persist_520 = default;
persist_520 = R.Arg(args4494, 0);
#line 56 "platform"
R.Set(th4494, KG.k__m, R.New(GL.c_Map.Get()));
#line 56 "platform"
R.Set(th4494, KG.k__persist, persist_520);
#line 56 "platform"
if (R.T(persist_520))
{
#line 56 "platform"
try
{
V all_521 = default;
#line 56 "platform"
all_521 = R.CallM(GL.c_JSON.Get(), KG.k_parse, (R.T(_t4495 = R.CallM(__H_1, KG.k_storeLoad)) ? _t4495 : ((V)"{}")));
#line 56 "platform"
{
foreach (V _it4496 in R.ForIn(all_521))
{
V k_522 = default;
k_522 = _it4496;
{
#line 56 "platform"
R.CallM(R.Get(th4494, KG.k__m), KG.k_set, k_522, R.Call(GL.c_String.Get(), V.Undef, R.GetI(all_521, k_522)));
}
}
}
}
catch (Exception _ex4497)
{
V e_523 = R.Caught(_ex4497);
#line 56 "platform"
R.CallM(__H_1, KG.k_log, ((V)2), R.Add(((V)"storage load failed "), e_523));
}
}
return V.Undef;
}), _par4493);
R.Getter(_cls4493, false, KG.k_length, R.Fn("get length", 0, (V th4498) => {
#line 57 "platform"
return R.Get(R.Get(th4498, KG.k__m), KG.k_size);
return V.Undef;
}));
R.Method(_cls4493, false, KG.k_key, R.Fn("key", 1, (V th4499, V i_524) => {
V _t4500 = default;
#line 57 "platform"
return ((_t4500 = R.GetI(((V)R.ArrSpread(R.Sp(R.CallM(R.Get(th4499, KG.k__m), KG.k_keys)))), i_524)).IsNullish ? V.Null : _t4500);
return V.Undef;
}));
R.Method(_cls4493, false, KG.k_getItem, R.Fn("getItem", 1, (V th4501, V k_525) => {
#line 57 "platform"
k_525 = R.Call(GL.c_String.Get(), V.Undef, k_525);
#line 57 "platform"
return (R.T(R.CallM(R.Get(th4501, KG.k__m), KG.k_has, k_525)) ? R.CallM(R.Get(th4501, KG.k__m), KG.k_get, k_525) : V.Null);
return V.Undef;
}));
R.Method(_cls4493, false, KG.k_setItem, R.Fn("setItem", 2, (V th4502, V k_526, V v_527) => {
#line 58 "platform"
k_526 = R.Call(GL.c_String.Get(), V.Undef, k_526);
#line 58 "platform"
v_527 = R.Call(GL.c_String.Get(), V.Undef, v_527);
#line 58 "platform"
R.CallM(R.Get(th4502, KG.k__m), KG.k_set, k_526, v_527);
#line 58 "platform"
if (R.T(R.Get(th4502, KG.k__persist)))
{
#line 58 "platform"
R.CallM(__H_1, KG.k_storeSet, k_526, v_527);
}
return V.Undef;
}));
R.Method(_cls4493, false, KG.k_removeItem, R.Fn("removeItem", 1, (V th4503, V k_528) => {
#line 58 "platform"
k_528 = R.Call(GL.c_String.Get(), V.Undef, k_528);
#line 58 "platform"
R.CallM(R.Get(th4503, KG.k__m), KG.k_delete, k_528);
#line 58 "platform"
if (R.T(R.Get(th4503, KG.k__persist)))
{
#line 58 "platform"
R.CallM(__H_1, KG.k_storeRemove, k_528);
}
return V.Undef;
}));
R.Method(_cls4493, false, KG.k_clear, R.Fn("clear", 0, (V th4504) => {
#line 58 "platform"
{
foreach (V _it4505 in R.Iter(((V)R.ArrSpread(R.Sp(R.CallM(R.Get(th4504, KG.k__m), KG.k_keys))))))
{
V k_529 = default;
k_529 = _it4505;
{
#line 58 "platform"
R.CallM(th4504, KG.k_removeItem, k_529);
}
}
}
return V.Undef;
}));
Storage_29 = _cls4493;
}
#line 59 "platform"
__storageProxy_30 = ((V)R.Fn("__storageProxy", 1, (V _ath4506, V s_530) => {
return R.New(GL.c_Proxy.Get(), s_530, ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 2, (V th4507, V t_531, V k_532) => {
V _t4508 = default;
#line 59 "platform"
if (R.In(k_532, t_531))
{
#line 59 "platform"
return (R.SEq(((V)R.TypeOf(R.GetI(t_531, k_532))), ((V)"function")) ? R.CallM(R.GetI(t_531, k_532), KG.k_bind, t_531) : R.GetI(t_531, k_532));
}
#line 59 "platform"
if (R.SEq(((V)R.TypeOf(k_532)), ((V)"string")))
{
#line 59 "platform"
return ((_t4508 = R.CallM(t_531, KG.k_getItem, k_532)).IsNullish ? V.Undef : _t4508);
}
#line 59 "platform"
return V.Undef;
return V.Undef;
}))).P(KG.k_set, R.Ctor(R.Fn("set", 3, (V th4509, V t_533, V k_534, V v_535) => {
#line 59 "platform"
if ((R.In(k_534, t_533) || R.T(R.CallM(k_534, KG.k_startsWith, ((V)"_")))))
{
#line 59 "platform"
R.SetI(t_533, k_534, v_535);
}
else
{
#line 59 "platform"
R.CallM(t_533, KG.k_setItem, k_534, v_535);
}
#line 59 "platform"
return V.True;
return V.Undef;
}))).P(KG.k_deleteProperty, R.Ctor(R.Fn("deleteProperty", 2, (V th4510, V t_536, V k_537) => {
#line 59 "platform"
R.CallM(t_536, KG.k_removeItem, k_537);
#line 59 "platform"
return V.True;
return V.Undef;
})))));
}));
#line 60 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_localStorage, R.Call(__storageProxy_30, V.Undef, R.New(Storage_29, V.True)));
#line 60 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_sessionStorage, R.Call(__storageProxy_30, V.Undef, R.New(Storage_29, V.False)));
#line 62 "platform"
__isTest_31 = V.False;
#line 63 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_navigator, ((V)JsObject.New().P(KG.k_userAgent, ((V)"Mozilla/5.0 (Linux; Android 13; WindupWonderland) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Mobile Safari/537.36 WWUnity")).P(KG.k_platform, ((V)"Linux armv8l")).P(KG.k_language, ((V)"ru-RU")).P(KG.k_languages, ((V)R.Arr(((V)"ru-RU"), ((V)"ru")))).P(KG.k_onLine, V.True).P(KG.k_cookieEnabled, V.False).P(KG.k_hardwareConcurrency, ((V)4)).P(KG.k_deviceMemory, ((V)4)).PG(KG.k_webdriver, R.Ctor(R.Fn("get", 0, (V th4511) => {
#line 64 "platform"
return __isTest_31;
return V.Undef;
}))).PG(KG.k_maxTouchPoints, R.Ctor(R.Fn("get", 0, (V th4512) => {
#line 64 "platform"
return (R.T(R.CallM(__H_1, KG.k_touchSupported)) ? ((V)5) : ((V)0));
return V.Undef;
}))).P(KG.k_vibrate, R.Ctor(R.Fn("vibrate", 1, (V th4513, V p_538) => {
V _t4515 = default;
#line 64 "platform"
try
{
#line 64 "platform"
R.CallM(__H_1, KG.k_vibrate, (R.T(R.CallM(GL.c_Array.Get(), KG.k_isArray, p_538)) ? R.CallM(p_538, KG.k_reduce, ((V)R.Fn("", 3, (V _ath4514, V a_539, V b_540, V i_541) => {
return (R.T(R.Mod(i_541, ((V)2))) ? a_539 : R.Add(a_539, b_540));
})), ((V)0)) : (R.T(_t4515 = R.Pos(p_538)) ? _t4515 : ((V)0))));
}
catch (Exception _ex4516)
{
V e_542 = R.Caught(_ex4516);
}
#line 64 "platform"
return V.True;
return V.Undef;
}))).P(KG.k_clipboard, ((V)JsObject.New().P(KG.k_writeText, R.Fn("writeText", 1, (V _ath4517, V t_543) => {
#line 65 "platform"
R.CallM(__H_1, KG.k_clipboardSet, R.Call(GL.c_String.Get(), V.Undef, t_543));
#line 65 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
})).P(KG.k_readText, R.Fn("readText", 0, (V _ath4518) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, R.CallM(__H_1, KG.k_clipboardGet));
})))).P(KG.k_getGamepads, R.Fn("getGamepads", 0, (V _ath4519) => {
return ((V)R.Arr());
})).P(KG.k_sendBeacon, R.Fn("sendBeacon", 0, (V _ath4520) => {
return V.False;
})).P(KG.k_wakeLock, ((V)JsObject.New().P(KG.k_request, R.Fn("request", 0, (V _ath4521) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, ((V)JsObject.New().P(KG.k_release, R.Fn("release", 0, (V _ath4522) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
}))));
}))))));
#line 67 "platform"
__locHref_32 = ((V)"file:///android_asset/index.html");
#line 68 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_location, ((V)JsObject.New().PG(KG.k_href, R.Ctor(R.Fn("get", 0, (V th4523) => {
#line 68 "platform"
return __locHref_32;
return V.Undef;
}))).PS(KG.k_href, R.Ctor(R.Fn("set", 1, (V th4524, V v_544) => {
#line 68 "platform"
R.CallM(__H_1, KG.k_log, ((V)1), R.Add(((V)"navigation ignored: "), v_544));
return V.Undef;
}))).P(KG.k_protocol, ((V)"file:")).P(KG.k_host, ((V)"")).P(KG.k_hostname, ((V)"")).P(KG.k_port, ((V)"")).P(KG.k_pathname, ((V)"/android_asset/index.html")).PG(KG.k_search, R.Ctor(R.Fn("get", 0, (V th4525) => {
V i_545 = default;
#line 68 "platform"
i_545 = R.CallM(__locHref_32, KG.k_indexOf, ((V)"?"));
#line 68 "platform"
return (R.Lt(i_545, ((V)0)) ? ((V)"") : R.CallM(R.CallM(__locHref_32, KG.k_slice, i_545), KG.k_replace, ((V)R.Re("#.*", "")), ((V)"")));
return V.Undef;
}))).P(KG.k_hash, ((V)"")).P(KG.k_origin, ((V)"null")).P(KG.k_reload, R.Ctor(R.Fn("reload", 0, (V th4526) => {
#line 68 "platform"
R.CallM(__H_1, KG.k_reload);
return V.Undef;
}))).P(KG.k_assign, R.Ctor(R.Fn("assign", 0, (V th4527) => {
return V.Undef;
}))).P(KG.k_replace, R.Ctor(R.Fn("replace", 0, (V th4528) => {
return V.Undef;
}))).P(KG.k_toString, R.Ctor(R.Fn("toString", 0, (V th4529) => {
#line 68 "platform"
return __locHref_32;
return V.Undef;
})))));
#line 69 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_history, ((V)JsObject.New().P(KG.k_length, ((V)1)).P(KG.k_state, V.Null).P(KG.k_pushState, R.Ctor(R.Fn("pushState", 0, (V th4530) => {
return V.Undef;
}))).P(KG.k_replaceState, R.Ctor(R.Fn("replaceState", 0, (V th4531) => {
return V.Undef;
}))).P(KG.k_back, R.Ctor(R.Fn("back", 0, (V th4532) => {
return V.Undef;
}))).P(KG.k_forward, R.Ctor(R.Fn("forward", 0, (V th4533) => {
return V.Undef;
}))).P(KG.k_go, R.Ctor(R.Fn("go", 0, (V th4534) => {
return V.Undef;
})))));
#line 70 "platform"
__orient_33 = ((V)JsObject.New().P(KG.k_type, ((V)"landscape-primary")).P(KG.k_angle, ((V)90)).P(KG.k_lock, R.Fn("lock", 0, (V _ath4535) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
})).P(KG.k_unlock, R.Ctor(R.Fn("unlock", 0, (V th4536) => {
return V.Undef;
}))).P(KG.k_addEventListener, R.Ctor(R.Fn("addEventListener", 0, (V th4537) => {
return V.Undef;
}))).P(KG.k_removeEventListener, R.Ctor(R.Fn("removeEventListener", 0, (V th4538) => {
return V.Undef;
}))));
#line 71 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_screen, ((V)JsObject.New().PG(KG.k_width, R.Ctor(R.Fn("get", 0, (V th4539) => {
#line 71 "platform"
return __vw_3;
return V.Undef;
}))).PG(KG.k_height, R.Ctor(R.Fn("get", 0, (V th4540) => {
#line 71 "platform"
return __vh_4;
return V.Undef;
}))).PG(KG.k_availWidth, R.Ctor(R.Fn("get", 0, (V th4541) => {
#line 71 "platform"
return __vw_3;
return V.Undef;
}))).PG(KG.k_availHeight, R.Ctor(R.Fn("get", 0, (V th4542) => {
#line 71 "platform"
return __vh_4;
return V.Undef;
}))).P(KG.k_colorDepth, ((V)24)).P(KG.k_pixelDepth, ((V)24)).P(KG.k_orientation, __orient_33)));
#line 73 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_crypto, ((V)JsObject.New().P(KG.k_getRandomValues, R.Ctor(R.Fn("getRandomValues", 1, (V th4543, V a_546) => {
V b_547 = default;
V s_548 = default;
#line 73 "platform"
b_547 = R.New(GL.c_Uint8Array.Get(), R.Get(a_546, KG.k_buffer), R.Get(a_546, KG.k_byteOffset), R.Get(a_546, KG.k_byteLength));
#line 73 "platform"
s_548 = R.CallM(__H_1, KG.k_randomBytes, R.Get(b_547, KG.k_length));
#line 73 "platform"
{
V i_549 = default;
i_549 = ((V)0);
for (; R.Lt(i_549, R.Get(b_547, KG.k_length)); R.PostInc(ref i_549, 1))
{
#line 73 "platform"
R.SetI(b_547, i_549, R.BitAnd(R.CallM(s_548, KG.k_charCodeAt, i_549), ((V)255)));
}
}
#line 73 "platform"
return a_546;
return V.Undef;
}))).P(KG.k_randomUUID, R.Ctor(R.Fn("randomUUID", 0, (V th4544) => {
V a_550 = default;
V h_551 = default;
#line 73 "platform"
a_550 = R.CallM(GL.c_crypto.Get(), KG.k_getRandomValues, R.New(GL.c_Uint8Array.Get(), ((V)16)));
#line 73 "platform"
R.SetI(a_550, ((V)6), R.BitOr(R.BitAnd(R.GetI(a_550, ((V)6)), ((V)15)), ((V)64)));
#line 73 "platform"
R.SetI(a_550, ((V)8), R.BitOr(R.BitAnd(R.GetI(a_550, ((V)8)), ((V)63)), ((V)128)));
#line 73 "platform"
h_551 = R.CallM(R.CallM(((V)R.ArrSpread(R.Sp(a_550))), KG.k_map, ((V)R.Fn("", 1, (V _ath4545, V x_552) => {
return R.CallM(R.CallM(x_552, KG.k_toString, ((V)16)), KG.k_padStart, ((V)2), ((V)"0"));
}))), KG.k_join, ((V)""));
#line 73 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.CallM(h_551, KG.k_slice, ((V)0), ((V)8)), ((V)"-")), R.CallM(h_551, KG.k_slice, ((V)8), ((V)12))), ((V)"-")), R.CallM(h_551, KG.k_slice, ((V)12), ((V)16))), ((V)"-")), R.CallM(h_551, KG.k_slice, ((V)16), ((V)20))), ((V)"-")), R.CallM(h_551, KG.k_slice, ((V)20)));
return V.Undef;
})))));
#line 75 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_matchMedia, ((V)R.Fn("", 1, (V _ath4546, V q_553) => {
V mq_554 = default;
#line 75 "platform"
mq_554 = ((V)JsObject.New().P(KG.k_media, q_553).PG(KG.k_matches, R.Ctor(R.Fn("get", 0, (V th4547) => {
#line 75 "platform"
return (R.T(__evalMedia_169) ? R.Call(__evalMedia_169, V.Undef, q_553) : V.False);
return V.Undef;
}))).P(KG.k_onchange, V.Null).P(KG.k_addListener, R.Ctor(R.Fn("addListener", 0, (V th4548) => {
return V.Undef;
}))).P(KG.k_removeListener, R.Ctor(R.Fn("removeListener", 0, (V th4549) => {
return V.Undef;
}))).P(KG.k_addEventListener, R.Ctor(R.Fn("addEventListener", 0, (V th4550) => {
return V.Undef;
}))).P(KG.k_removeEventListener, R.Ctor(R.Fn("removeEventListener", 0, (V th4551) => {
return V.Undef;
}))));
#line 75 "platform"
return mq_554;
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_alert, ((V)R.Fn("", 1, (V _ath4552, V m_555) => {
return R.CallM(__H_1, KG.k_log, ((V)1), R.Add(((V)"alert: "), m_555));
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_confirm, ((V)R.Fn("", 1, (V _ath4553, V m_556) => {
#line 77 "platform"
R.CallM(__H_1, KG.k_log, ((V)1), R.Add(((V)"confirm: "), m_556));
#line 77 "platform"
return V.True;
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_prompt, ((V)R.Fn("", 0, (V _ath4554) => {
return V.Null;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_open, ((V)R.Fn("", 0, (V _ath4555) => {
return V.Null;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_close, ((V)R.Fn("", 0, (V _ath4556) => {
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_focus, ((V)R.Fn("", 0, (V _ath4557) => {
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_blur, ((V)R.Fn("", 0, (V _ath4558) => {
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_print, ((V)R.Fn("", 0, (V _ath4559) => {
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_stop, ((V)R.Fn("", 0, (V _ath4560) => {
return V.Undef;
})));
#line 78 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_getSelection, ((V)R.Fn("", 0, (V _ath4561) => {
return ((V)JsObject.New().P(KG.k_removeAllRanges, R.Ctor(R.Fn("removeAllRanges", 0, (V th4562) => {
return V.Undef;
}))).P(KG.k_addRange, R.Ctor(R.Fn("addRange", 0, (V th4563) => {
return V.Undef;
}))).P(KG.k_toString, R.Fn("toString", 0, (V _ath4564) => {
return ((V)"");
})).P(KG.k_rangeCount, ((V)0)));
})));
#line 79 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_ResizeObserver, ((Func<V>)(() => { V _par4566 = V.Undef; JsFunction _cls4566 = R.Class(R.Fn("", 1, (V th4567, V[] args4567) => {
V cb_557 = default;
cb_557 = R.Arg(args4567, 0);
#line 79 "platform"
R.Set(th4567, KG.k_cb, cb_557);
return V.Undef;
}), _par4566); R.Method(_cls4566, false, KG.k_observe, R.Fn("observe", 0, (V th4568) => {
return V.Undef;
})); R.Method(_cls4566, false, KG.k_unobserve, R.Fn("unobserve", 0, (V th4569) => {
return V.Undef;
})); R.Method(_cls4566, false, KG.k_disconnect, R.Fn("disconnect", 0, (V th4570) => {
return V.Undef;
})); _t4565 = _cls4566; return _t4565; }))());
#line 80 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_MutationObserver, ((Func<V>)(() => { V _par4572 = V.Undef; JsFunction _cls4572 = R.Class(R.Fn("", 1, (V th4573, V[] args4573) => {
V cb_558 = default;
cb_558 = R.Arg(args4573, 0);
#line 80 "platform"
R.Set(th4573, KG.k_cb, cb_558);
return V.Undef;
}), _par4572); R.Method(_cls4572, false, KG.k_observe, R.Fn("observe", 0, (V th4574) => {
return V.Undef;
})); R.Method(_cls4572, false, KG.k_disconnect, R.Fn("disconnect", 0, (V th4575) => {
return V.Undef;
})); R.Method(_cls4572, false, KG.k_takeRecords, R.Fn("takeRecords", 0, (V th4576) => {
#line 80 "platform"
return ((V)R.Arr());
return V.Undef;
})); _t4571 = _cls4572; return _t4571; }))());
#line 81 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_IntersectionObserver, ((Func<V>)(() => { V _par4578 = V.Undef; JsFunction _cls4578 = R.Class(R.Fn("", 1, (V th4579, V[] args4579) => {
V cb_559 = default;
cb_559 = R.Arg(args4579, 0);
#line 81 "platform"
R.Set(th4579, KG.k_cb, cb_559);
return V.Undef;
}), _par4578); R.Method(_cls4578, false, KG.k_observe, R.Fn("observe", 0, (V th4580) => {
return V.Undef;
})); R.Method(_cls4578, false, KG.k_unobserve, R.Fn("unobserve", 0, (V th4581) => {
return V.Undef;
})); R.Method(_cls4578, false, KG.k_disconnect, R.Fn("disconnect", 0, (V th4582) => {
return V.Undef;
})); _t4577 = _cls4578; return _t4577; }))());
#line 82 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_fetch, ((V)R.Fn("", 1, (V _ath4583, V u_560) => {
#line 82 "platform"
try
{
V s_561 = default;
#line 82 "platform"
s_561 = R.CallM(__H_1, KG.k_readFile, R.Call(GL.c_String.Get(), V.Undef, u_560));
#line 82 "platform"
if ((s_561).IsNullish)
{
#line 82 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_reject, R.New(GL.c_TypeError.Get(), ((V)"Failed to fetch")));
}
#line 82 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, ((V)JsObject.New().P(KG.k_ok, V.True).P(KG.k_status, ((V)200)).P(KG.k_text, R.Fn("text", 0, (V _ath4584) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, s_561);
})).P(KG.k_json, R.Fn("json", 0, (V _ath4585) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, R.CallM(GL.c_JSON.Get(), KG.k_parse, s_561));
}))));
}
catch (Exception _ex4586)
{
V e_562 = R.Caught(_ex4586);
#line 82 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_reject, e_562);
}
return V.Undef;
})));
#line 86 "platform"
#line 87 "platform"
__NAMED_34 = ((V)JsObject.New().P(KG.k_aliceblue, ((V)"f0f8ff")).P(KG.k_antiquewhite, ((V)"faebd7")).P(KG.k_aqua, ((V)"00ffff")).P(KG.k_aquamarine, ((V)"7fffd4")).P(KG.k_azure, ((V)"f0ffff")).P(KG.k_beige, ((V)"f5f5dc")).P(KG.k_bisque, ((V)"ffe4c4")).P(KG.k_black, ((V)"000000")).P(KG.k_blanchedalmond, ((V)"ffebcd")).P(KG.k_blue, ((V)"0000ff")).P(KG.k_blueviolet, ((V)"8a2be2")).P(KG.k_brown, ((V)"a52a2a")).P(KG.k_burlywood, ((V)"deb887")).P(KG.k_cadetblue, ((V)"5f9ea0")).P(KG.k_chartreuse, ((V)"7fff00")).P(KG.k_chocolate, ((V)"d2691e")).P(KG.k_coral, ((V)"ff7f50")).P(KG.k_cornflowerblue, ((V)"6495ed")).P(KG.k_cornsilk, ((V)"fff8dc")).P(KG.k_crimson, ((V)"dc143c")).P(KG.k_cyan, ((V)"00ffff")).P(KG.k_darkblue, ((V)"00008b")).P(KG.k_darkcyan, ((V)"008b8b")).P(KG.k_darkgoldenrod, ((V)"b8860b")).P(KG.k_darkgray, ((V)"a9a9a9")).P(KG.k_darkgreen, ((V)"006400")).P(KG.k_darkgrey, ((V)"a9a9a9")).P(KG.k_darkkhaki, ((V)"bdb76b")).P(KG.k_darkmagenta, ((V)"8b008b")).P(KG.k_darkolivegreen, ((V)"556b2f")).P(KG.k_darkorange, ((V)"ff8c00")).P(KG.k_darkorchid, ((V)"9932cc")).P(KG.k_darkred, ((V)"8b0000")).P(KG.k_darksalmon, ((V)"e9967a")).P(KG.k_darkseagreen, ((V)"8fbc8f")).P(KG.k_darkslateblue, ((V)"483d8b")).P(KG.k_darkslategray, ((V)"2f4f4f")).P(KG.k_darkslategrey, ((V)"2f4f4f")).P(KG.k_darkturquoise, ((V)"00ced1")).P(KG.k_darkviolet, ((V)"9400d3")).P(KG.k_deeppink, ((V)"ff1493")).P(KG.k_deepskyblue, ((V)"00bfff")).P(KG.k_dimgray, ((V)"696969")).P(KG.k_dimgrey, ((V)"696969")).P(KG.k_dodgerblue, ((V)"1e90ff")).P(KG.k_firebrick, ((V)"b22222")).P(KG.k_floralwhite, ((V)"fffaf0")).P(KG.k_forestgreen, ((V)"228b22")).P(KG.k_fuchsia, ((V)"ff00ff")).P(KG.k_gainsboro, ((V)"dcdcdc")).P(KG.k_ghostwhite, ((V)"f8f8ff")).P(KG.k_gold, ((V)"ffd700")).P(KG.k_goldenrod, ((V)"daa520")).P(KG.k_gray, ((V)"808080")).P(KG.k_green, ((V)"008000")).P(KG.k_greenyellow, ((V)"adff2f")).P(KG.k_grey, ((V)"808080")).P(KG.k_honeydew, ((V)"f0fff0")).P(KG.k_hotpink, ((V)"ff69b4")).P(KG.k_indianred, ((V)"cd5c5c")).P(KG.k_indigo, ((V)"4b0082")).P(KG.k_ivory, ((V)"fffff0")).P(KG.k_khaki, ((V)"f0e68c")).P(KG.k_lavender, ((V)"e6e6fa")).P(KG.k_lavenderblush, ((V)"fff0f5")).P(KG.k_lawngreen, ((V)"7cfc00")).P(KG.k_lemonchiffon, ((V)"fffacd")).P(KG.k_lightblue, ((V)"add8e6")).P(KG.k_lightcoral, ((V)"f08080")).P(KG.k_lightcyan, ((V)"e0ffff")).P(KG.k_lightgoldenrodyellow, ((V)"fafad2")).P(KG.k_lightgray, ((V)"d3d3d3")).P(KG.k_lightgreen, ((V)"90ee90")).P(KG.k_lightgrey, ((V)"d3d3d3")).P(KG.k_lightpink, ((V)"ffb6c1")).P(KG.k_lightsalmon, ((V)"ffa07a")).P(KG.k_lightseagreen, ((V)"20b2aa")).P(KG.k_lightskyblue, ((V)"87cefa")).P(KG.k_lightslategray, ((V)"778899")).P(KG.k_lightslategrey, ((V)"778899")).P(KG.k_lightsteelblue, ((V)"b0c4de")).P(KG.k_lightyellow, ((V)"ffffe0")).P(KG.k_lime, ((V)"00ff00")).P(KG.k_limegreen, ((V)"32cd32")).P(KG.k_linen, ((V)"faf0e6")).P(KG.k_magenta, ((V)"ff00ff")).P(KG.k_maroon, ((V)"800000")).P(KG.k_mediumaquamarine, ((V)"66cdaa")).P(KG.k_mediumblue, ((V)"0000cd")).P(KG.k_mediumorchid, ((V)"ba55d3")).P(KG.k_mediumpurple, ((V)"9370db")).P(KG.k_mediumseagreen, ((V)"3cb371")).P(KG.k_mediumslateblue, ((V)"7b68ee")).P(KG.k_mediumspringgreen, ((V)"00fa9a")).P(KG.k_mediumturquoise, ((V)"48d1cc")).P(KG.k_mediumvioletred, ((V)"c71585")).P(KG.k_midnightblue, ((V)"191970")).P(KG.k_mintcream, ((V)"f5fffa")).P(KG.k_mistyrose, ((V)"ffe4e1")).P(KG.k_moccasin, ((V)"ffe4b5")).P(KG.k_navajowhite, ((V)"ffdead")).P(KG.k_navy, ((V)"000080")).P(KG.k_oldlace, ((V)"fdf5e6")).P(KG.k_olive, ((V)"808000")).P(KG.k_olivedrab, ((V)"6b8e23")).P(KG.k_orange, ((V)"ffa500")).P(KG.k_orangered, ((V)"ff4500")).P(KG.k_orchid, ((V)"da70d6")).P(KG.k_palegoldenrod, ((V)"eee8aa")).P(KG.k_palegreen, ((V)"98fb98")).P(KG.k_paleturquoise, ((V)"afeeee")).P(KG.k_palevioletred, ((V)"db7093")).P(KG.k_papayawhip, ((V)"ffefd5")).P(KG.k_peachpuff, ((V)"ffdab9")).P(KG.k_peru, ((V)"cd853f")).P(KG.k_pink, ((V)"ffc0cb")).P(KG.k_plum, ((V)"dda0dd")).P(KG.k_powderblue, ((V)"b0e0e6")).P(KG.k_purple, ((V)"800080")).P(KG.k_rebeccapurple, ((V)"663399")).P(KG.k_red, ((V)"ff0000")).P(KG.k_rosybrown, ((V)"bc8f8f")).P(KG.k_royalblue, ((V)"4169e1")).P(KG.k_saddlebrown, ((V)"8b4513")).P(KG.k_salmon, ((V)"fa8072")).P(KG.k_sandybrown, ((V)"f4a460")).P(KG.k_seagreen, ((V)"2e8b57")).P(KG.k_seashell, ((V)"fff5ee")).P(KG.k_sienna, ((V)"a0522d")).P(KG.k_silver, ((V)"c0c0c0")).P(KG.k_skyblue, ((V)"87ceeb")).P(KG.k_slateblue, ((V)"6a5acd")).P(KG.k_slategray, ((V)"708090")).P(KG.k_slategrey, ((V)"708090")).P(KG.k_snow, ((V)"fffafa")).P(KG.k_springgreen, ((V)"00ff7f")).P(KG.k_steelblue, ((V)"4682b4")).P(KG.k_tan, ((V)"d2b48c")).P(KG.k_teal, ((V)"008080")).P(KG.k_thistle, ((V)"d8bfd8")).P(KG.k_tomato, ((V)"ff6347")).P(KG.k_turquoise, ((V)"40e0d0")).P(KG.k_violet, ((V)"ee82ee")).P(KG.k_wheat, ((V)"f5deb3")).P(KG.k_white, ((V)"ffffff")).P(KG.k_whitesmoke, ((V)"f5f5f5")).P(KG.k_yellow, ((V)"ffff00")).P(KG.k_yellowgreen, ((V)"9acd32")));
#line 88 "platform"
__colCache_35 = R.New(GL.c_Map.Get());
#line 89 "platform"
#line 90 "platform"
#line 92 "platform"
#line 99 "platform"
#line 125 "platform"
#line 129 "platform"
#line 130 "platform"
__CMD_41 = ((V)JsObject.New().P(KG.k_SEL, ((V)1)).P(KG.k_RESIZE, ((V)2)).P(KG.k_FREE, ((V)3)).P(KG.k_SAVE, ((V)10)).P(KG.k_RESTORE, ((V)11)).P(KG.k_MATRIX, ((V)12)).P(KG.k_FILLC, ((V)13)).P(KG.k_FILLG, ((V)14)).P(KG.k_FILLP, ((V)15)).P(KG.k_STROKEC, ((V)16)).P(KG.k_STROKEG, ((V)17)).P(KG.k_STROKEP, ((V)18)).P(KG.k_LW, ((V)19)).P(KG.k_CAP, ((V)20)).P(KG.k_JOIN, ((V)21)).P(KG.k_MITER, ((V)22)).P(KG.k_ALPHA, ((V)23)).P(KG.k_COMP, ((V)24)).P(KG.k_SHADOW, ((V)25)).P(KG.k_FONT, ((V)26)).P(KG.k_ALIGN, ((V)27)).P(KG.k_BASE, ((V)28)).P(KG.k_DASH, ((V)29)).P(KG.k_FILTER, ((V)30)).P(KG.k_SMOOTH, ((V)31)).P(KG.k_BEGIN, ((V)40)).P(KG.k_MOVE, ((V)41)).P(KG.k_LINE, ((V)42)).P(KG.k_QUAD, ((V)43)).P(KG.k_BEZ, ((V)44)).P(KG.k_ARC, ((V)45)).P(KG.k_ARCTO, ((V)46)).P(KG.k_ELL, ((V)47)).P(KG.k_RECT, ((V)48)).P(KG.k_CLOSE, ((V)49)).P(KG.k_RRECT, ((V)50)).P(KG.k_FILL, ((V)51)).P(KG.k_STROKE, ((V)52)).P(KG.k_CLIP, ((V)53)).P(KG.k_FILLRECT, ((V)54)).P(KG.k_STROKERECT, ((V)55)).P(KG.k_CLEARRECT, ((V)56)).P(KG.k_FILLTEXT, ((V)57)).P(KG.k_STROKETEXT, ((V)58)).P(KG.k_DRAWIMG, ((V)59)).P(KG.k_GRAD, ((V)60)).P(KG.k_PAT, ((V)61)).P(KG.k_PSAVE, ((V)62)).P(KG.k_PRESTORE, ((V)63)).P(KG.k_SVGPATH, ((V)64)).P(KG.k_DIRECT, ((V)65)).P(KG.k_LAYER, ((V)66)).P(KG.k_LSPACE, ((V)67)));
#line 132 "platform"
__cb_42 = R.New(GL.c_Float64Array.Get(), R.Shl(((V)1), ((V)16)));
__cn_43 = ((V)0);
__cs_44 = ((V)R.Arr());
__csMap_45 = R.New(GL.c_Map.Get());
__curSel_46 = ((V)(-1));
#line 133 "platform"
#line 134 "platform"
#line 135 "platform"
#line 136 "platform"
#line 142 "platform"
__canvasIdSeq_51 = ((V)1);
#line 143 "platform"
__canvasFree_52 = (R.SNe(((V)R.TypeOf(GL.c_FinalizationRegistry.TypeofGet())), ((V)"undefined")) ? R.New(GL.c_FinalizationRegistry.Get(), ((V)R.Fn("", 1, (V _ath4587, V id_609) => {
#line 143 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 143 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_FREE));
#line 143 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), id_609);
#line 143 "platform"
if (R.SEq(__curSel_46, id_609))
{
#line 143 "platform"
__curSel_46 = ((V)(-1));
}
return V.Undef;
}))) : V.Null);
#line 144 "platform"
__CAPS_53 = ((V)JsObject.New().P(KG.k_butt, ((V)0)).P(KG.k_round, ((V)1)).P(KG.k_square, ((V)2)));
__JOINS_54 = ((V)JsObject.New().P(KG.k_miter, ((V)0)).P(KG.k_round, ((V)1)).P(KG.k_bevel, ((V)2)));
#line 145 "platform"
__COMPS_55 = ((V)R.Arr(((V)"source-over"), ((V)"source-in"), ((V)"source-out"), ((V)"source-atop"), ((V)"destination-over"), ((V)"destination-in"), ((V)"destination-out"), ((V)"destination-atop"), ((V)"lighter"), ((V)"copy"), ((V)"xor"), ((V)"multiply"), ((V)"screen"), ((V)"overlay"), ((V)"darken"), ((V)"lighten"), ((V)"color-dodge"), ((V)"color-burn"), ((V)"hard-light"), ((V)"soft-light"), ((V)"difference"), ((V)"exclusion"), ((V)"hue"), ((V)"saturation"), ((V)"color"), ((V)"luminosity")));
#line 146 "platform"
__ALIGNS_56 = ((V)JsObject.New().P(KG.k_start, ((V)0)).P(KG.k_end, ((V)1)).P(KG.k_left, ((V)2)).P(KG.k_right, ((V)3)).P(KG.k_center, ((V)4)));
__BASES_57 = ((V)JsObject.New().P(KG.k_alphabetic, ((V)0)).P(KG.k_top, ((V)1)).P(KG.k_hanging, ((V)2)).P(KG.k_middle, ((V)3)).P(KG.k_ideographic, ((V)4)).P(KG.k_bottom, ((V)5)));
#line 147 "platform"
__gradSeq_58 = ((V)1);
#line 148 "platform"
{
V _par4588 = V.Undef;
JsFunction _cls4588 = R.Class(R.Fn("CanvasGradient", 2, (V th4589, V[] args4589) => {
V type_610 = default;
V args_611 = default;
type_610 = R.Arg(args4589, 0);
args_611 = R.Arg(args4589, 1);
#line 149 "platform"
R.Set(th4589, KG.k__id, R.PostInc(ref __gradSeq_58, 1));
#line 149 "platform"
R.Set(th4589, KG.k__type, type_610);
#line 149 "platform"
R.Set(th4589, KG.k__args, args_611);
#line 149 "platform"
R.Set(th4589, KG.k__stops, ((V)R.Arr()));
#line 149 "platform"
R.Set(th4589, KG.k__dirty, V.True);
return V.Undef;
}), _par4588);
R.Method(_cls4588, false, KG.k_addColorStop, R.Fn("addColorStop", 2, (V th4590, V off_612, V col_613) => {
V c_614 = default;
#line 150 "platform"
off_612 = R.Pos(off_612);
#line 150 "platform"
if (!(R.Ge(off_612, ((V)0)) && R.Le(off_612, ((V)1))))
{
#line 150 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"offset out of range"), ((V)"IndexSizeError")));
}
#line 150 "platform"
c_614 = R.Call(__parseColor_38, V.Undef, col_613);
#line 150 "platform"
if (!R.T(c_614))
{
#line 150 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"bad color"), ((V)"SyntaxError")));
}
#line 150 "platform"
R.CallM(R.Get(th4590, KG.k__stops), KG.k_push, ((V)R.Arr(off_612, c_614)));
#line 150 "platform"
R.Set(th4590, KG.k__dirty, V.True);
return V.Undef;
}));
R.Method(_cls4588, false, KG.k__emit, R.Fn("_emit", 0, (V th4591) => {
V _t4593 = default;
V st_615 = default;
V a_616 = default;
#line 151 "platform"
if (!R.T(R.Get(th4591, KG.k__dirty)))
{
#line 151 "platform"
return V.Undef;
}
#line 151 "platform"
R.Set(th4591, KG.k__dirty, V.False);
#line 151 "platform"
st_615 = R.CallM(R.CallM(R.Get(th4591, KG.k__stops), KG.k_slice), KG.k_sort, ((V)R.Fn("", 2, (V _ath4592, V a_617, V b_618) => {
return R.Sub(R.GetI(a_617, ((V)0)), R.GetI(b_618, ((V)0)));
})));
#line 152 "platform"
a_616 = R.Get(th4591, KG.k__args);
#line 152 "platform"
R.Call(__grow_47, V.Undef, R.Add(((V)10), R.Mul(R.Get(st_615, KG.k_length), ((V)5))));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_GRAD));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th4591, KG.k__id));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th4591, KG.k__type));
#line 152 "platform"
{
V i_619 = default;
i_619 = ((V)0);
for (; R.Lt(i_619, ((V)6)); R.PostInc(ref i_619, 1))
{
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(_t4593 = R.GetI(a_616, i_619)) ? _t4593 : ((V)0)));
}
}
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(st_615, KG.k_length));
#line 152 "platform"
{
foreach (V _it4594 in R.Iter(st_615))
{
V s_620 = default;
s_620 = _it4594;
{
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(s_620, ((V)0)));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(R.GetI(s_620, ((V)1)), ((V)0)));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(R.GetI(s_620, ((V)1)), ((V)1)));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(R.GetI(s_620, ((V)1)), ((V)2)));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(R.GetI(s_620, ((V)1)), ((V)3)));
}
}
}
return V.Undef;
}));
CanvasGradient_59 = _cls4588;
}
#line 154 "platform"
__patSeq_60 = ((V)1);
#line 155 "platform"
{
V _par4595 = V.Undef;
JsFunction _cls4595 = R.Class(R.Fn("CanvasPattern", 2, (V th4596, V[] args4596) => {
V _t4597 = default, _t4598 = default;
V src_621 = default;
V rep_622 = default;
src_621 = R.Arg(args4596, 0);
rep_622 = R.Arg(args4596, 1);
#line 155 "platform"
R.Set(th4596, KG.k__id, R.PostInc(ref __patSeq_60, 1));
#line 155 "platform"
R.Set(th4596, KG.k__src, src_621);
#line 155 "platform"
R.Set(th4596, KG.k__rep, (R.T(_t4597 = R.GetI(((V)JsObject.New().P(KG.k_repeat, ((V)0)).P(KG.k919_repeat_u2dx, ((V)1)).P(KG.k920_repeat_u2dy, ((V)2)).P(KG.k921_no_u2drepeat, ((V)3))), (R.T(_t4598 = rep_622) ? _t4598 : ((V)"repeat")))) ? _t4597 : ((V)0)));
#line 155 "platform"
R.Set(th4596, KG.k__sent, V.False);
return V.Undef;
}), _par4595);
R.Method(_cls4595, false, KG.k__emit, R.Fn("_emit", 0, (V th4599) => {
#line 156 "platform"
if (R.T(R.Get(th4599, KG.k__sent)))
{
#line 156 "platform"
return V.Undef;
}
#line 156 "platform"
R.Set(th4599, KG.k__sent, V.True);
#line 156 "platform"
R.Call(__grow_47, V.Undef, ((V)4));
#line 156 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_PAT));
#line 156 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th4599, KG.k__id));
#line 156 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(R.Get(th4599, KG.k__src), KG.k__cid));
#line 156 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th4599, KG.k__rep));
return V.Undef;
}));
R.Method(_cls4595, false, KG.k_setTransform, R.Fn("setTransform", 0, (V th4600) => {
return V.Undef;
}));
CanvasPattern_61 = _cls4595;
}
#line 158 "platform"
{
V _par4601 = V.Undef;
JsFunction _cls4601 = R.Class(R.Fn("TextMetrics", 7, (V th4602, V[] args4602) => {
V w_623 = default;
V a_624 = default;
V d_625 = default;
V l_626 = default;
V r_627 = default;
V fa_628 = default;
V fd_629 = default;
w_623 = R.Arg(args4602, 0);
a_624 = R.Arg(args4602, 1);
d_625 = R.Arg(args4602, 2);
l_626 = R.Arg(args4602, 3);
r_627 = R.Arg(args4602, 4);
fa_628 = R.Arg(args4602, 5);
fd_629 = R.Arg(args4602, 6);
#line 158 "platform"
R.Set(th4602, KG.k_width, w_623);
#line 158 "platform"
R.Set(th4602, KG.k_actualBoundingBoxAscent, a_624);
#line 158 "platform"
R.Set(th4602, KG.k_actualBoundingBoxDescent, d_625);
#line 158 "platform"
R.Set(th4602, KG.k_actualBoundingBoxLeft, l_626);
#line 158 "platform"
R.Set(th4602, KG.k_actualBoundingBoxRight, r_627);
#line 158 "platform"
R.Set(th4602, KG.k_fontBoundingBoxAscent, fa_628);
#line 158 "platform"
R.Set(th4602, KG.k_fontBoundingBoxDescent, fd_629);
return V.Undef;
}), _par4601);
TextMetrics_62 = _cls4601;
}
#line 159 "platform"
__measureCache_63 = R.New(GL.c_Map.Get());
#line 160 "platform"
#line 162 "platform"
{
V _par4603 = V.Undef;
JsFunction _cls4603 = R.Class(R.Fn("ImageData", 3, (V th4604, V[] args4604) => {
V a_635 = default;
V b_636 = default;
V c_637 = default;
a_635 = R.Arg(args4604, 0);
b_636 = R.Arg(args4604, 1);
c_637 = R.Arg(args4604, 2);
#line 162 "platform"
if (R.InstOf(a_635, GL.c_Uint8ClampedArray.Get()))
{
#line 162 "platform"
R.Set(th4604, KG.k_data, a_635);
#line 162 "platform"
R.Set(th4604, KG.k_width, b_636);
#line 162 "platform"
R.Set(th4604, KG.k_height, (!(c_637).IsUndef ? c_637 : R.Div(R.Div(R.Get(a_635, KG.k_length), ((V)4)), b_636)));
}
else
{
#line 162 "platform"
R.Set(th4604, KG.k_width, R.BitOr(a_635, ((V)0)));
#line 162 "platform"
R.Set(th4604, KG.k_height, R.BitOr(b_636, ((V)0)));
#line 162 "platform"
R.Set(th4604, KG.k_data, R.New(GL.c_Uint8ClampedArray.Get(), R.Mul(R.Mul(R.Get(th4604, KG.k_width), R.Get(th4604, KG.k_height)), ((V)4))));
}
#line 162 "platform"
R.Set(th4604, KG.k_colorSpace, ((V)"srgb"));
return V.Undef;
}), _par4603);
ImageData_65 = _cls4603;
}
#line 164 "platform"
{
V _par4605 = V.Undef;
JsFunction _cls4605 = R.Class(R.Fn("Path2D", 1, (V th4606, V[] args4606) => {
V p_638 = default;
p_638 = R.Arg(args4606, 0);
#line 165 "platform"
R.Set(th4606, KG.k__ops, ((V)R.Arr()));
#line 165 "platform"
if (R.InstOf(p_638, Path2D_66))
{
#line 165 "platform"
R.Set(th4606, KG.k__ops, R.CallM(R.Get(p_638, KG.k__ops), KG.k_slice));
}
else
{
#line 165 "platform"
if (R.SEq(((V)R.TypeOf(p_638)), ((V)"string")))
{
#line 165 "platform"
R.CallM(R.Get(th4606, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_SVGPATH), p_638)));
}
}
return V.Undef;
}), _par4605);
R.Method(_cls4605, false, KG.k_addPath, R.Fn("addPath", 2, (V th4607, V p_639, V m_640) => {
#line 166 "platform"
if ((R.T(p_639) && R.T(R.Get(p_639, KG.k__ops))))
{
#line 166 "platform"
if (R.T(m_640))
{
#line 166 "platform"
R.CallM(R.Get(th4607, KG.k__ops), KG.k_push, ((V)R.Arr(((V)"M"), m_640)));
}
#line 166 "platform"
R.CallMA(R.Get(th4607, KG.k__ops), KG.k_push, R.ArgsSpread(R.Sp(R.Get(p_639, KG.k__ops))));
#line 166 "platform"
if (R.T(m_640))
{
#line 166 "platform"
R.CallM(R.Get(th4607, KG.k__ops), KG.k_push, ((V)R.Arr(((V)"M"), V.Null)));
}
}
return V.Undef;
}));
R.Method(_cls4605, false, KG.k_moveTo, R.Fn("moveTo", 2, (V th4608, V x_641, V y_642) => {
#line 167 "platform"
R.CallM(R.Get(th4608, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_MOVE), R.Pos(x_641), R.Pos(y_642))));
return V.Undef;
}));
R.Method(_cls4605, false, KG.k_lineTo, R.Fn("lineTo", 2, (V th4609, V x_643, V y_644) => {
#line 167 "platform"
R.CallM(R.Get(th4609, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_LINE), R.Pos(x_643), R.Pos(y_644))));
return V.Undef;
}));
R.Method(_cls4605, false, KG.k_quadraticCurveTo, R.Fn("quadraticCurveTo", 4, (V th4610, V a_645, V b_646, V c_647, V d_648) => {
#line 168 "platform"
R.CallM(R.Get(th4610, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_QUAD), R.Pos(a_645), R.Pos(b_646), R.Pos(c_647), R.Pos(d_648))));
return V.Undef;
}));
R.Method(_cls4605, false, KG.k_bezierCurveTo, R.Fn("bezierCurveTo", 6, (V th4611, V a_649, V b_650, V c_651, V d_652, V e_653, V f_654) => {
#line 168 "platform"
R.CallM(R.Get(th4611, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_BEZ), R.Pos(a_649), R.Pos(b_650), R.Pos(c_651), R.Pos(d_652), R.Pos(e_653), R.Pos(f_654))));
return V.Undef;
}));
R.Method(_cls4605, false, KG.k_arc, R.Fn("arc", 6, (V th4612, V x_655, V y_656, V r_657, V s_658, V e_659, V ccw_660) => {
#line 169 "platform"
if (R.Lt(r_657, ((V)0)))
{
#line 169 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"negative radius"), ((V)"IndexSizeError")));
}
#line 169 "platform"
R.CallM(R.Get(th4612, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_ARC), R.Pos(x_655), R.Pos(y_656), R.Pos(r_657), R.Pos(s_658), R.Pos(e_659), (R.T(ccw_660) ? ((V)1) : ((V)0)))));
return V.Undef;
}));
R.Method(_cls4605, false, KG.k_arcTo, R.Fn("arcTo", 5, (V th4613, V a_661, V b_662, V c_663, V d_664, V r_665) => {
#line 170 "platform"
if (R.Lt(r_665, ((V)0)))
{
#line 170 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"negative radius"), ((V)"IndexSizeError")));
}
#line 170 "platform"
R.CallM(R.Get(th4613, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_ARCTO), R.Pos(a_661), R.Pos(b_662), R.Pos(c_663), R.Pos(d_664), R.Pos(r_665))));
return V.Undef;
}));
R.Method(_cls4605, false, KG.k_ellipse, R.Fn("ellipse", 8, (V th4614, V[] args4614) => {
V x_666 = default;
V y_667 = default;
V rx_668 = default;
V ry_669 = default;
V rot_670 = default;
V s_671 = default;
V e_672 = default;
V ccw_673 = default;
x_666 = R.Arg(args4614, 0);
y_667 = R.Arg(args4614, 1);
rx_668 = R.Arg(args4614, 2);
ry_669 = R.Arg(args4614, 3);
rot_670 = R.Arg(args4614, 4);
s_671 = R.Arg(args4614, 5);
e_672 = R.Arg(args4614, 6);
ccw_673 = R.Arg(args4614, 7);
#line 171 "platform"
if ((R.Lt(rx_668, ((V)0)) || R.Lt(ry_669, ((V)0))))
{
#line 171 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"negative radius"), ((V)"IndexSizeError")));
}
#line 171 "platform"
R.CallM(R.Get(th4614, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_ELL), R.Pos(x_666), R.Pos(y_667), R.Pos(rx_668), R.Pos(ry_669), R.Pos(rot_670), R.Pos(s_671), R.Pos(e_672), (R.T(ccw_673) ? ((V)1) : ((V)0)))));
return V.Undef;
}));
R.Method(_cls4605, false, KG.k_rect, R.Fn("rect", 4, (V th4615, V x_674, V y_675, V w_676, V h_677) => {
#line 172 "platform"
R.CallM(R.Get(th4615, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_RECT), R.Pos(x_674), R.Pos(y_675), R.Pos(w_676), R.Pos(h_677))));
return V.Undef;
}));
R.Method(_cls4605, false, KG.k_roundRect, R.Fn("roundRect", 5, (V th4616, V x_678, V y_679, V w_680, V h_681, V r_682) => {
#line 173 "platform"
R.CallM(R.Get(th4616, KG.k__ops), KG.k_push, ((V)R.Arr(((V)"RR"), x_678, y_679, w_680, h_681, r_682)));
return V.Undef;
}));
R.Method(_cls4605, false, KG.k_closePath, R.Fn("closePath", 0, (V th4617) => {
#line 174 "platform"
R.CallM(R.Get(th4617, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_CLOSE))));
return V.Undef;
}));
Path2D_66 = _cls4605;
}
#line 176 "platform"
#line 177 "platform"
#line 181 "platform"
{
V _par4618 = V.Undef;
JsFunction _cls4618 = R.Class(R.Fn("CanvasRenderingContext2D", 1, (V th4619, V[] args4619) => {
V canvas_694 = default;
canvas_694 = R.Arg(args4619, 0);
#line 182 "platform"
R.Set(th4619, KG.k_canvas, canvas_694);
#line 182 "platform"
R.CallM(th4619, KG.k__reset);
return V.Undef;
}), _par4618);
R.Method(_cls4618, false, KG.k__reset, R.Fn("_reset", 0, (V th4620) => {
#line 183 "platform"
R.Set(th4620, KG.k__s, ((V)JsObject.New().P(KG.k_m, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0)))).P(KG.k_fs, ((V)"#000000")).P(KG.k_ss, ((V)"#000000")).P(KG.k_lw, ((V)1)).P(KG.k_cap, ((V)"butt")).P(KG.k_join, ((V)"miter")).P(KG.k_ml, ((V)10)).P(KG.k_ga, ((V)1)).P(KG.k_gco, ((V)"source-over")).P(KG.k_sb, ((V)0)).P(KG.k_sc, ((V)"rgba(0, 0, 0, 0)")).P(KG.k_sox, ((V)0)).P(KG.k_soy, ((V)0)).P(KG.k_font, ((V)"10px sans-serif")).P(KG.k_ta, ((V)"start")).P(KG.k_tb, ((V)"alphabetic")).P(KG.k_dash, ((V)R.Arr())).P(KG.k_ldo, ((V)0)).P(KG.k_filter, ((V)"none")).P(KG.k_ise, V.True).P(KG.k_isq, ((V)"low")).P(KG.k_dir, ((V)"ltr")).P(KG.k_clips, ((V)R.Arr())).P(KG.k_ls, ((V)0))));
#line 183 "platform"
R.Set(th4620, KG.k__stack, ((V)R.Arr()));
#line 183 "platform"
R.Set(th4620, KG.k__sentM, V.Null);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__sel, R.Fn("_sel", 0, (V th4621) => {
V id_695 = default;
#line 184 "platform"
id_695 = R.Get(R.Get(th4621, KG.k_canvas), KG.k__cid);
#line 184 "platform"
if (R.SNe(__curSel_46, id_695))
{
#line 184 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 184 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_SEL));
#line 184 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), id_695);
#line 184 "platform"
__curSel_46 = id_695;
#line 184 "platform"
R.Set(th4621, KG.k__sentM, V.Null);
}
#line 184 "platform"
R.Set(R.Get(th4621, KG.k_canvas), KG.k__touched, V.True);
#line 184 "platform"
if (R.T(R.Get(R.Get(th4621, KG.k_canvas), KG.k__onDraw)))
{
#line 184 "platform"
R.CallM(R.Get(th4621, KG.k_canvas), KG.k__onDraw);
}
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__mat, R.Fn("_mat", 0, (V th4622) => {
V m_696 = default;
V sm_697 = default;
#line 185 "platform"
m_696 = R.Get(R.Get(th4622, KG.k__s), KG.k_m);
sm_697 = R.Get(th4622, KG.k__sentM);
#line 185 "platform"
if (((((((R.T(sm_697) && R.SEq(R.GetI(sm_697, ((V)0)), R.GetI(m_696, ((V)0)))) && R.SEq(R.GetI(sm_697, ((V)1)), R.GetI(m_696, ((V)1)))) && R.SEq(R.GetI(sm_697, ((V)2)), R.GetI(m_696, ((V)2)))) && R.SEq(R.GetI(sm_697, ((V)3)), R.GetI(m_696, ((V)3)))) && R.SEq(R.GetI(sm_697, ((V)4)), R.GetI(m_696, ((V)4)))) && R.SEq(R.GetI(sm_697, ((V)5)), R.GetI(m_696, ((V)5)))))
{
#line 185 "platform"
return V.Undef;
}
#line 185 "platform"
R.Call(__grow_47, V.Undef, ((V)7));
#line 185 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_MATRIX));
#line 185 "platform"
{
V i_698 = default;
i_698 = ((V)0);
for (; R.Lt(i_698, ((V)6)); R.PostInc(ref i_698, 1))
{
#line 185 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(m_696, i_698));
}
}
#line 185 "platform"
R.Set(th4622, KG.k__sentM, R.CallM(m_696, KG.k_slice));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__o, R.Fn("_o", 2, (V th4623, V op_699, V n_700) => {
#line 186 "platform"
R.CallM(th4623, KG.k__sel);
#line 186 "platform"
R.Call(__grow_47, V.Undef, R.Add(n_700, ((V)1)));
#line 186 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), op_699);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_save, R.Fn("save", 0, (V th4624) => {
#line 188 "platform"
R.CallM(R.Get(th4624, KG.k__stack), KG.k_push, R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), R.Get(th4624, KG.k__s), ((V)JsObject.New().P(KG.k_m, R.CallM(R.Get(R.Get(th4624, KG.k__s), KG.k_m), KG.k_slice)).P(KG.k_dash, R.CallM(R.Get(R.Get(th4624, KG.k__s), KG.k_dash), KG.k_slice)).P(KG.k_clips, R.CallM(R.Get(R.Get(th4624, KG.k__s), KG.k_clips), KG.k_slice)))));
#line 188 "platform"
R.CallM(th4624, KG.k__o, R.Get(__CMD_41, KG.k_SAVE), ((V)0));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_restore, R.Fn("restore", 0, (V th4625) => {
#line 189 "platform"
if (!R.T(R.Get(R.Get(th4625, KG.k__stack), KG.k_length)))
{
#line 189 "platform"
return V.Undef;
}
#line 189 "platform"
R.Set(th4625, KG.k__s, R.CallM(R.Get(th4625, KG.k__stack), KG.k_pop));
#line 189 "platform"
R.CallM(th4625, KG.k__o, R.Get(__CMD_41, KG.k_RESTORE), ((V)0));
#line 189 "platform"
R.Set(th4625, KG.k__sentM, V.Null);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__layer, R.Fn("_layer", 2, (V th4626, V alpha_701, V filter_702) => {
V _t4627 = default;
#line 190 "platform"
R.CallM(R.Get(th4626, KG.k__stack), KG.k_push, R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), R.Get(th4626, KG.k__s), ((V)JsObject.New().P(KG.k_m, R.CallM(R.Get(R.Get(th4626, KG.k__s), KG.k_m), KG.k_slice)).P(KG.k_dash, R.CallM(R.Get(R.Get(th4626, KG.k__s), KG.k_dash), KG.k_slice)).P(KG.k_clips, R.CallM(R.Get(R.Get(th4626, KG.k__s), KG.k_clips), KG.k_slice)))));
#line 190 "platform"
R.CallM(th4626, KG.k__o, R.Get(__CMD_41, KG.k_LAYER), ((V)2));
#line 190 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), alpha_701);
#line 190 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, (R.T(_t4627 = filter_702) ? _t4627 : ((V)"none"))));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__letterSpacing, R.Fn("_letterSpacing", 1, (V th4628, V px_703) => {
#line 191 "platform"
if (R.SEq(R.Get(R.Get(th4628, KG.k__s), KG.k_ls), px_703))
{
#line 191 "platform"
return V.Undef;
}
#line 191 "platform"
R.Set(R.Get(th4628, KG.k__s), KG.k_ls, px_703);
#line 191 "platform"
R.CallM(th4628, KG.k__o, R.Get(__CMD_41, KG.k_LSPACE), ((V)1));
#line 191 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), px_703);
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_letterSpacing, R.Fn("get letterSpacing", 0, (V th4629) => {
#line 192 "platform"
return R.Add(R.Get(R.Get(th4629, KG.k__s), KG.k_ls), ((V)"px"));
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_letterSpacing, R.Fn("set letterSpacing", 1, (V th4630, V v_704) => {
V n_705 = default;
#line 192 "platform"
n_705 = R.Call(GL.c_parseFloat.Get(), V.Undef, v_704);
#line 192 "platform"
if (R.T(R.Call(GL.c_isFinite.Get(), V.Undef, n_705)))
{
#line 192 "platform"
R.CallM(th4630, KG.k__letterSpacing, n_705);
}
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_reset, R.Fn("reset", 0, (V th4631) => {
#line 193 "platform"
R.CallM(th4631, KG.k__reset);
#line 193 "platform"
R.CallM(R.Get(th4631, KG.k_canvas), KG.k__resize);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__setM, R.Fn("_setM", 6, (V th4632, V a_706, V b_707, V c_708, V d_709, V e_710, V f_711) => {
#line 195 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, a_706, b_707, c_708, d_709, e_710, f_711)))
{
#line 195 "platform"
return V.Undef;
}
#line 195 "platform"
R.Set(R.Get(th4632, KG.k__s), KG.k_m, ((V)R.Arr(a_706, b_707, c_708, d_709, e_710, f_711)));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_transform, R.Fn("transform", 6, (V th4633, V a_712, V b_713, V c_714, V d_715, V e_716, V f_717) => {
V m_718 = default;
#line 196 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, a_712, b_713, c_714, d_715, e_716, f_717)))
{
#line 196 "platform"
return V.Undef;
}
#line 196 "platform"
m_718 = R.Get(R.Get(th4633, KG.k__s), KG.k_m);
#line 196 "platform"
R.Set(R.Get(th4633, KG.k__s), KG.k_m, ((V)R.Arr(R.Add(R.Mul(R.GetI(m_718, ((V)0)), a_712), R.Mul(R.GetI(m_718, ((V)2)), b_713)), R.Add(R.Mul(R.GetI(m_718, ((V)1)), a_712), R.Mul(R.GetI(m_718, ((V)3)), b_713)), R.Add(R.Mul(R.GetI(m_718, ((V)0)), c_714), R.Mul(R.GetI(m_718, ((V)2)), d_715)), R.Add(R.Mul(R.GetI(m_718, ((V)1)), c_714), R.Mul(R.GetI(m_718, ((V)3)), d_715)), R.Add(R.Add(R.Mul(R.GetI(m_718, ((V)0)), e_716), R.Mul(R.GetI(m_718, ((V)2)), f_717)), R.GetI(m_718, ((V)4))), R.Add(R.Add(R.Mul(R.GetI(m_718, ((V)1)), e_716), R.Mul(R.GetI(m_718, ((V)3)), f_717)), R.GetI(m_718, ((V)5))))));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_translate, R.Fn("translate", 2, (V th4634, V x_719, V y_720) => {
V m_721 = default;
#line 197 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_719, y_720)))
{
#line 197 "platform"
return V.Undef;
}
#line 197 "platform"
m_721 = R.Get(R.Get(th4634, KG.k__s), KG.k_m);
#line 197 "platform"
R.Set(R.Get(th4634, KG.k__s), KG.k_m, ((V)R.Arr(R.GetI(m_721, ((V)0)), R.GetI(m_721, ((V)1)), R.GetI(m_721, ((V)2)), R.GetI(m_721, ((V)3)), R.Add(R.Add(R.Mul(R.GetI(m_721, ((V)0)), x_719), R.Mul(R.GetI(m_721, ((V)2)), y_720)), R.GetI(m_721, ((V)4))), R.Add(R.Add(R.Mul(R.GetI(m_721, ((V)1)), x_719), R.Mul(R.GetI(m_721, ((V)3)), y_720)), R.GetI(m_721, ((V)5))))));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_scale, R.Fn("scale", 2, (V th4635, V x_722, V y_723) => {
V m_724 = default;
#line 198 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_722, y_723)))
{
#line 198 "platform"
return V.Undef;
}
#line 198 "platform"
m_724 = R.Get(R.Get(th4635, KG.k__s), KG.k_m);
#line 198 "platform"
R.Set(R.Get(th4635, KG.k__s), KG.k_m, ((V)R.Arr(R.Mul(R.GetI(m_724, ((V)0)), x_722), R.Mul(R.GetI(m_724, ((V)1)), x_722), R.Mul(R.GetI(m_724, ((V)2)), y_723), R.Mul(R.GetI(m_724, ((V)3)), y_723), R.GetI(m_724, ((V)4)), R.GetI(m_724, ((V)5)))));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_rotate, R.Fn("rotate", 1, (V th4636, V a_725) => {
V c_726 = default;
V s_727 = default;
#line 199 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, a_725)))
{
#line 199 "platform"
return V.Undef;
}
#line 199 "platform"
c_726 = R.CallM(GL.c_Math.Get(), KG.k_cos, a_725);
s_727 = R.CallM(GL.c_Math.Get(), KG.k_sin, a_725);
#line 199 "platform"
R.CallMN(th4636, KG.k_transform, c_726, s_727, R.Neg(s_727), c_726, ((V)0), ((V)0));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_setTransform, R.Fn("setTransform", 6, (V th4637, V a_728, V b_729, V c_730, V d_731, V e_732, V f_733) => {
V _t4638 = default, _t4639 = default, _t4640 = default, _t4641 = default, _t4642 = default, _t4643 = default, _t4644 = default, _t4645 = default;
#line 200 "platform"
if ((R.SEq(((V)R.TypeOf(a_728)), ((V)"object")) && R.T(a_728)))
{
V m_734 = default;
#line 200 "platform"
m_734 = a_728;
#line 200 "platform"
R.CallMN(th4637, KG.k__setM, (!(R.Get(m_734, KG.k_a)).IsUndef ? R.Get(m_734, KG.k_a) : (!(R.Get(m_734, KG.k_m11)).IsUndef ? R.Get(m_734, KG.k_m11) : ((V)1))), (R.T(_t4638 = (R.T(_t4639 = R.Get(m_734, KG.k_b)) ? _t4639 : R.Get(m_734, KG.k_m12))) ? _t4638 : ((V)0)), (R.T(_t4640 = (R.T(_t4641 = R.Get(m_734, KG.k_c)) ? _t4641 : R.Get(m_734, KG.k_m21))) ? _t4640 : ((V)0)), (!(R.Get(m_734, KG.k_d)).IsUndef ? R.Get(m_734, KG.k_d) : (!(R.Get(m_734, KG.k_m22)).IsUndef ? R.Get(m_734, KG.k_m22) : ((V)1))), (R.T(_t4642 = (R.T(_t4643 = R.Get(m_734, KG.k_e)) ? _t4643 : R.Get(m_734, KG.k_m41))) ? _t4642 : ((V)0)), (R.T(_t4644 = (R.T(_t4645 = R.Get(m_734, KG.k_f)) ? _t4645 : R.Get(m_734, KG.k_m42))) ? _t4644 : ((V)0)));
}
else
{
#line 200 "platform"
if ((a_728).IsUndef)
{
#line 200 "platform"
R.Set(R.Get(th4637, KG.k__s), KG.k_m, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0))));
}
else
{
#line 200 "platform"
R.CallMN(th4637, KG.k__setM, R.Pos(a_728), R.Pos(b_729), R.Pos(c_730), R.Pos(d_731), R.Pos(e_732), R.Pos(f_733));
}
}
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_resetTransform, R.Fn("resetTransform", 0, (V th4646) => {
#line 201 "platform"
R.Set(R.Get(th4646, KG.k__s), KG.k_m, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0))));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_getTransform, R.Fn("getTransform", 0, (V th4647) => {
V m_735 = default;
#line 202 "platform"
m_735 = R.Get(R.Get(th4647, KG.k__s), KG.k_m);
#line 202 "platform"
return R.New(DOMMatrix_70, ((V)R.Arr(R.GetI(m_735, ((V)0)), R.GetI(m_735, ((V)1)), R.GetI(m_735, ((V)2)), R.GetI(m_735, ((V)3)), R.GetI(m_735, ((V)4)), R.GetI(m_735, ((V)5)))));
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_fillStyle, R.Fn("get fillStyle", 0, (V th4648) => {
#line 204 "platform"
return R.Get(R.Get(th4648, KG.k__s), KG.k_fs);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_fillStyle, R.Fn("set fillStyle", 1, (V th4649, V v_736) => {
#line 205 "platform"
R.CallM(th4649, KG.k__style, v_736, V.True);
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_strokeStyle, R.Fn("get strokeStyle", 0, (V th4650) => {
#line 206 "platform"
return R.Get(R.Get(th4650, KG.k__s), KG.k_ss);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_strokeStyle, R.Fn("set strokeStyle", 1, (V th4651, V v_737) => {
#line 207 "platform"
R.CallM(th4651, KG.k__style, v_737, V.False);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__style, R.Fn("_style", 2, (V th4652, V v_738, V fill_739) => {
#line 209 "platform"
if (R.InstOf(v_738, CanvasGradient_59))
{
#line 209 "platform"
R.CallM(th4652, KG.k__sel);
#line 209 "platform"
R.CallM(v_738, KG.k__emit);
#line 209 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 209 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(fill_739) ? R.Get(__CMD_41, KG.k_FILLG) : R.Get(__CMD_41, KG.k_STROKEG)));
#line 209 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(v_738, KG.k__id));
}
else
{
#line 210 "platform"
if (R.InstOf(v_738, CanvasPattern_61))
{
#line 210 "platform"
R.CallM(th4652, KG.k__sel);
#line 210 "platform"
R.CallM(v_738, KG.k__emit);
#line 210 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 210 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(fill_739) ? R.Get(__CMD_41, KG.k_FILLP) : R.Get(__CMD_41, KG.k_STROKEP)));
#line 210 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(v_738, KG.k__id));
}
else
{
V c_740 = default;
#line 211 "platform"
c_740 = R.Call(__parseColor_38, V.Undef, v_738);
#line 211 "platform"
if (!R.T(c_740))
{
#line 211 "platform"
return V.Undef;
}
#line 211 "platform"
R.CallM(th4652, KG.k__o, (R.T(fill_739) ? R.Get(__CMD_41, KG.k_FILLC) : R.Get(__CMD_41, KG.k_STROKEC)), ((V)4));
#line 211 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_740, ((V)0)));
#line 211 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_740, ((V)1)));
#line 211 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_740, ((V)2)));
#line 211 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_740, ((V)3)));
#line 211 "platform"
v_738 = R.Call(__colorToString_40, V.Undef, c_740);
}
}
#line 212 "platform"
if (R.T(fill_739))
{
#line 212 "platform"
R.Set(R.Get(th4652, KG.k__s), KG.k_fs, v_738);
}
else
{
#line 212 "platform"
R.Set(R.Get(th4652, KG.k__s), KG.k_ss, v_738);
}
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_lineWidth, R.Fn("get lineWidth", 0, (V th4653) => {
#line 213 "platform"
return R.Get(R.Get(th4653, KG.k__s), KG.k_lw);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_lineWidth, R.Fn("set lineWidth", 1, (V th4654, V v_741) => {
#line 213 "platform"
v_741 = R.Pos(v_741);
#line 213 "platform"
if ((!R.Gt(v_741, ((V)0)) || R.SEq(v_741, ((V)double.PositiveInfinity))))
{
#line 213 "platform"
return V.Undef;
}
#line 213 "platform"
R.Set(R.Get(th4654, KG.k__s), KG.k_lw, v_741);
#line 213 "platform"
R.CallM(th4654, KG.k__o, R.Get(__CMD_41, KG.k_LW), ((V)1));
#line 213 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), v_741);
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_lineCap, R.Fn("get lineCap", 0, (V th4655) => {
#line 214 "platform"
return R.Get(R.Get(th4655, KG.k__s), KG.k_cap);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_lineCap, R.Fn("set lineCap", 1, (V th4656, V v_742) => {
#line 214 "platform"
if (!R.In(v_742, __CAPS_53))
{
#line 214 "platform"
return V.Undef;
}
#line 214 "platform"
R.Set(R.Get(th4656, KG.k__s), KG.k_cap, v_742);
#line 214 "platform"
R.CallM(th4656, KG.k__o, R.Get(__CMD_41, KG.k_CAP), ((V)1));
#line 214 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(__CAPS_53, v_742));
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_lineJoin, R.Fn("get lineJoin", 0, (V th4657) => {
#line 215 "platform"
return R.Get(R.Get(th4657, KG.k__s), KG.k_join);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_lineJoin, R.Fn("set lineJoin", 1, (V th4658, V v_743) => {
#line 215 "platform"
if (!R.In(v_743, __JOINS_54))
{
#line 215 "platform"
return V.Undef;
}
#line 215 "platform"
R.Set(R.Get(th4658, KG.k__s), KG.k_join, v_743);
#line 215 "platform"
R.CallM(th4658, KG.k__o, R.Get(__CMD_41, KG.k_JOIN), ((V)1));
#line 215 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(__JOINS_54, v_743));
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_miterLimit, R.Fn("get miterLimit", 0, (V th4659) => {
#line 216 "platform"
return R.Get(R.Get(th4659, KG.k__s), KG.k_ml);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_miterLimit, R.Fn("set miterLimit", 1, (V th4660, V v_744) => {
#line 216 "platform"
v_744 = R.Pos(v_744);
#line 216 "platform"
if ((!R.Gt(v_744, ((V)0)) || R.SEq(v_744, ((V)double.PositiveInfinity))))
{
#line 216 "platform"
return V.Undef;
}
#line 216 "platform"
R.Set(R.Get(th4660, KG.k__s), KG.k_ml, v_744);
#line 216 "platform"
R.CallM(th4660, KG.k__o, R.Get(__CMD_41, KG.k_MITER), ((V)1));
#line 216 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), v_744);
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_globalAlpha, R.Fn("get globalAlpha", 0, (V th4661) => {
#line 217 "platform"
return R.Get(R.Get(th4661, KG.k__s), KG.k_ga);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_globalAlpha, R.Fn("set globalAlpha", 1, (V th4662, V v_745) => {
#line 217 "platform"
v_745 = R.Pos(v_745);
#line 217 "platform"
if (!(R.Ge(v_745, ((V)0)) && R.Le(v_745, ((V)1))))
{
#line 217 "platform"
return V.Undef;
}
#line 217 "platform"
R.Set(R.Get(th4662, KG.k__s), KG.k_ga, v_745);
#line 217 "platform"
R.CallM(th4662, KG.k__o, R.Get(__CMD_41, KG.k_ALPHA), ((V)1));
#line 217 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), v_745);
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_globalCompositeOperation, R.Fn("get globalCompositeOperation", 0, (V th4663) => {
#line 218 "platform"
return R.Get(R.Get(th4663, KG.k__s), KG.k_gco);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_globalCompositeOperation, R.Fn("set globalCompositeOperation", 1, (V th4664, V v_746) => {
V i_747 = default;
#line 218 "platform"
i_747 = R.CallM(__COMPS_55, KG.k_indexOf, v_746);
#line 218 "platform"
if (R.Lt(i_747, ((V)0)))
{
#line 218 "platform"
return V.Undef;
}
#line 218 "platform"
R.Set(R.Get(th4664, KG.k__s), KG.k_gco, v_746);
#line 218 "platform"
R.CallM(th4664, KG.k__o, R.Get(__CMD_41, KG.k_COMP), ((V)1));
#line 218 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), i_747);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__shadow, R.Fn("_shadow", 0, (V th4665) => {
V _t4666 = default;
V s_748 = default;
V c_749 = default;
#line 219 "platform"
s_748 = R.Get(th4665, KG.k__s);
#line 219 "platform"
c_749 = (R.T(_t4666 = R.Call(__parseColor_38, V.Undef, R.Get(s_748, KG.k_sc))) ? _t4666 : ((V)R.Arr(((V)0), ((V)0), ((V)0), ((V)0))));
#line 219 "platform"
R.CallM(th4665, KG.k__o, R.Get(__CMD_41, KG.k_SHADOW), ((V)7));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(s_748, KG.k_sb));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_749, ((V)0)));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_749, ((V)1)));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_749, ((V)2)));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_749, ((V)3)));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(s_748, KG.k_sox));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(s_748, KG.k_soy));
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_shadowBlur, R.Fn("get shadowBlur", 0, (V th4667) => {
#line 220 "platform"
return R.Get(R.Get(th4667, KG.k__s), KG.k_sb);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_shadowBlur, R.Fn("set shadowBlur", 1, (V th4668, V v_750) => {
#line 220 "platform"
v_750 = R.Pos(v_750);
#line 220 "platform"
if ((!R.Ge(v_750, ((V)0)) || R.SEq(v_750, ((V)double.PositiveInfinity))))
{
#line 220 "platform"
return V.Undef;
}
#line 220 "platform"
R.Set(R.Get(th4668, KG.k__s), KG.k_sb, v_750);
#line 220 "platform"
R.CallM(th4668, KG.k__shadow);
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_shadowColor, R.Fn("get shadowColor", 0, (V th4669) => {
#line 221 "platform"
return R.Get(R.Get(th4669, KG.k__s), KG.k_sc);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_shadowColor, R.Fn("set shadowColor", 1, (V th4670, V v_751) => {
V c_752 = default;
#line 221 "platform"
c_752 = R.Call(__parseColor_38, V.Undef, v_751);
#line 221 "platform"
if (!R.T(c_752))
{
#line 221 "platform"
return V.Undef;
}
#line 221 "platform"
R.Set(R.Get(th4670, KG.k__s), KG.k_sc, R.Call(__colorToString_40, V.Undef, c_752));
#line 221 "platform"
R.CallM(th4670, KG.k__shadow);
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_shadowOffsetX, R.Fn("get shadowOffsetX", 0, (V th4671) => {
#line 222 "platform"
return R.Get(R.Get(th4671, KG.k__s), KG.k_sox);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_shadowOffsetX, R.Fn("set shadowOffsetX", 1, (V th4672, V v_753) => {
#line 222 "platform"
v_753 = R.Pos(v_753);
#line 222 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, v_753)))
{
#line 222 "platform"
return V.Undef;
}
#line 222 "platform"
R.Set(R.Get(th4672, KG.k__s), KG.k_sox, v_753);
#line 222 "platform"
R.CallM(th4672, KG.k__shadow);
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_shadowOffsetY, R.Fn("get shadowOffsetY", 0, (V th4673) => {
#line 223 "platform"
return R.Get(R.Get(th4673, KG.k__s), KG.k_soy);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_shadowOffsetY, R.Fn("set shadowOffsetY", 1, (V th4674, V v_754) => {
#line 223 "platform"
v_754 = R.Pos(v_754);
#line 223 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, v_754)))
{
#line 223 "platform"
return V.Undef;
}
#line 223 "platform"
R.Set(R.Get(th4674, KG.k__s), KG.k_soy, v_754);
#line 223 "platform"
R.CallM(th4674, KG.k__shadow);
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_font, R.Fn("get font", 0, (V th4675) => {
#line 224 "platform"
return R.Get(R.Get(th4675, KG.k__s), KG.k_font);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_font, R.Fn("set font", 1, (V th4676, V v_755) => {
#line 224 "platform"
v_755 = R.Call(GL.c_String.Get(), V.Undef, v_755);
#line 224 "platform"
if (!R.T(R.Call(__fontValid_71, V.Undef, v_755)))
{
#line 224 "platform"
return V.Undef;
}
#line 224 "platform"
R.Set(R.Get(th4676, KG.k__s), KG.k_font, R.Call(__fontNorm_72, V.Undef, v_755));
#line 224 "platform"
R.CallM(th4676, KG.k__o, R.Get(__CMD_41, KG.k_FONT), ((V)1));
#line 224 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, R.Get(R.Get(th4676, KG.k__s), KG.k_font)));
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_textAlign, R.Fn("get textAlign", 0, (V th4677) => {
#line 225 "platform"
return R.Get(R.Get(th4677, KG.k__s), KG.k_ta);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_textAlign, R.Fn("set textAlign", 1, (V th4678, V v_756) => {
#line 225 "platform"
if (!R.In(v_756, __ALIGNS_56))
{
#line 225 "platform"
return V.Undef;
}
#line 225 "platform"
R.Set(R.Get(th4678, KG.k__s), KG.k_ta, v_756);
#line 225 "platform"
R.CallM(th4678, KG.k__o, R.Get(__CMD_41, KG.k_ALIGN), ((V)1));
#line 225 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(__ALIGNS_56, v_756));
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_textBaseline, R.Fn("get textBaseline", 0, (V th4679) => {
#line 226 "platform"
return R.Get(R.Get(th4679, KG.k__s), KG.k_tb);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_textBaseline, R.Fn("set textBaseline", 1, (V th4680, V v_757) => {
#line 226 "platform"
if (!R.In(v_757, __BASES_57))
{
#line 226 "platform"
return V.Undef;
}
#line 226 "platform"
R.Set(R.Get(th4680, KG.k__s), KG.k_tb, v_757);
#line 226 "platform"
R.CallM(th4680, KG.k__o, R.Get(__CMD_41, KG.k_BASE), ((V)1));
#line 226 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(__BASES_57, v_757));
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_direction, R.Fn("get direction", 0, (V th4681) => {
#line 227 "platform"
return R.Get(R.Get(th4681, KG.k__s), KG.k_dir);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_direction, R.Fn("set direction", 1, (V th4682, V v_758) => {
#line 227 "platform"
R.Set(R.Get(th4682, KG.k__s), KG.k_dir, v_758);
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_filter, R.Fn("get filter", 0, (V th4683) => {
#line 228 "platform"
return R.Get(R.Get(th4683, KG.k__s), KG.k_filter);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_filter, R.Fn("set filter", 1, (V th4684, V v_759) => {
#line 228 "platform"
v_759 = R.Call(GL.c_String.Get(), V.Undef, v_759);
#line 228 "platform"
R.Set(R.Get(th4684, KG.k__s), KG.k_filter, v_759);
#line 228 "platform"
R.CallM(th4684, KG.k__o, R.Get(__CMD_41, KG.k_FILTER), ((V)1));
#line 228 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, v_759));
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_imageSmoothingEnabled, R.Fn("get imageSmoothingEnabled", 0, (V th4685) => {
#line 229 "platform"
return R.Get(R.Get(th4685, KG.k__s), KG.k_ise);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_imageSmoothingEnabled, R.Fn("set imageSmoothingEnabled", 1, (V th4686, V v_760) => {
#line 229 "platform"
R.Set(R.Get(th4686, KG.k__s), KG.k_ise, V.Bool(!!R.T(v_760)));
#line 229 "platform"
R.CallM(th4686, KG.k__o, R.Get(__CMD_41, KG.k_SMOOTH), ((V)1));
#line 229 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(v_760) ? ((V)1) : ((V)0)));
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_imageSmoothingQuality, R.Fn("get imageSmoothingQuality", 0, (V th4687) => {
#line 230 "platform"
return R.Get(R.Get(th4687, KG.k__s), KG.k_isq);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_imageSmoothingQuality, R.Fn("set imageSmoothingQuality", 1, (V th4688, V v_761) => {
#line 230 "platform"
R.Set(R.Get(th4688, KG.k__s), KG.k_isq, v_761);
return V.Undef;
}));
R.Getter(_cls4618, false, KG.k_lineDashOffset, R.Fn("get lineDashOffset", 0, (V th4689) => {
#line 231 "platform"
return R.Get(R.Get(th4689, KG.k__s), KG.k_ldo);
return V.Undef;
}));
R.Setter(_cls4618, false, KG.k_lineDashOffset, R.Fn("set lineDashOffset", 1, (V th4690, V v_762) => {
#line 231 "platform"
v_762 = R.Pos(v_762);
#line 231 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, v_762)))
{
#line 231 "platform"
return V.Undef;
}
#line 231 "platform"
R.Set(R.Get(th4690, KG.k__s), KG.k_ldo, v_762);
#line 231 "platform"
R.CallM(th4690, KG.k__dash);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_setLineDash, R.Fn("setLineDash", 1, (V th4691, V a_763) => {
V d_764 = default;
#line 232 "platform"
if (!R.T(R.CallM(GL.c_Array.Get(), KG.k_isArray, a_763)))
{
#line 232 "platform"
return V.Undef;
}
#line 232 "platform"
{
foreach (V _it4692 in R.Iter(a_763))
{
V x_765 = default;
x_765 = _it4692;
{
#line 232 "platform"
if ((!R.Ge(x_765, ((V)0)) || R.SEq(x_765, ((V)double.PositiveInfinity))))
{
#line 232 "platform"
return V.Undef;
}
}
}
}
#line 232 "platform"
d_764 = R.CallM(a_763, KG.k_map, GL.c_Number.Get());
#line 232 "platform"
if (R.T(R.Mod(R.Get(d_764, KG.k_length), ((V)2))))
{
#line 232 "platform"
d_764 = R.CallM(d_764, KG.k_concat, d_764);
}
#line 232 "platform"
R.Set(R.Get(th4691, KG.k__s), KG.k_dash, d_764);
#line 232 "platform"
R.CallM(th4691, KG.k__dash);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_getLineDash, R.Fn("getLineDash", 0, (V th4693) => {
#line 233 "platform"
return R.CallM(R.Get(R.Get(th4693, KG.k__s), KG.k_dash), KG.k_slice);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__dash, R.Fn("_dash", 0, (V th4694) => {
V d_766 = default;
#line 234 "platform"
d_766 = R.Get(R.Get(th4694, KG.k__s), KG.k_dash);
#line 234 "platform"
R.CallM(th4694, KG.k__o, R.Get(__CMD_41, KG.k_DASH), R.Add(R.Get(d_766, KG.k_length), ((V)2)));
#line 234 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(d_766, KG.k_length));
#line 234 "platform"
{
foreach (V _it4695 in R.Iter(d_766))
{
V x_767 = default;
x_767 = _it4695;
{
#line 234 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_767);
}
}
}
#line 234 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(R.Get(th4694, KG.k__s), KG.k_ldo));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_createLinearGradient, R.Fn("createLinearGradient", 4, (V th4696, V x0_768, V y0_769, V x1_770, V y1_771) => {
#line 235 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x0_768, y0_769, x1_770, y1_771)))
{
#line 235 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"non-finite")));
}
#line 235 "platform"
return R.New(CanvasGradient_59, ((V)0), ((V)R.Arr(x0_768, y0_769, ((V)0), x1_770, y1_771, ((V)0))));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_createRadialGradient, R.Fn("createRadialGradient", 6, (V th4697, V x0_772, V y0_773, V r0_774, V x1_775, V y1_776, V r1_777) => {
#line 236 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, x0_772, y0_773, r0_774, x1_775, y1_776, r1_777)))
{
#line 236 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"non-finite")));
}
#line 236 "platform"
if ((R.Lt(r0_774, ((V)0)) || R.Lt(r1_777, ((V)0))))
{
#line 236 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"negative radius"), ((V)"IndexSizeError")));
}
#line 236 "platform"
return R.New(CanvasGradient_59, ((V)1), ((V)R.Arr(x0_772, y0_773, r0_774, x1_775, y1_776, r1_777)));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_createConicGradient, R.Fn("createConicGradient", 3, (V th4698, V a_778, V x_779, V y_780) => {
#line 237 "platform"
return R.New(CanvasGradient_59, ((V)2), ((V)R.Arr(x_779, y_780, a_778, ((V)0), ((V)0), ((V)0))));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_createPattern, R.Fn("createPattern", 2, (V th4699, V src_781, V rep_782) => {
#line 238 "platform"
if ((!R.T(src_781) || !R.T(R.Get(src_781, KG.k__cid))))
{
#line 238 "platform"
return V.Null;
}
#line 238 "platform"
return R.New(CanvasPattern_61, src_781, rep_782);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_beginPath, R.Fn("beginPath", 0, (V th4700) => {
#line 240 "platform"
R.CallM(th4700, KG.k__o, R.Get(__CMD_41, KG.k_BEGIN), ((V)0));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_closePath, R.Fn("closePath", 0, (V th4701) => {
#line 241 "platform"
R.CallM(th4701, KG.k__o, R.Get(__CMD_41, KG.k_CLOSE), ((V)0));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_moveTo, R.Fn("moveTo", 2, (V th4702, V x_783, V y_784) => {
#line 242 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_783, y_784)))
{
#line 242 "platform"
return V.Undef;
}
#line 242 "platform"
R.CallM(th4702, KG.k__p2, R.Get(__CMD_41, KG.k_MOVE), x_783, y_784);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_lineTo, R.Fn("lineTo", 2, (V th4703, V x_785, V y_786) => {
#line 243 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_785, y_786)))
{
#line 243 "platform"
return V.Undef;
}
#line 243 "platform"
R.CallM(th4703, KG.k__p2, R.Get(__CMD_41, KG.k_LINE), x_785, y_786);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__p2, R.Fn("_p2", 3, (V th4704, V op_787, V x_788, V y_789) => {
#line 244 "platform"
R.CallM(th4704, KG.k__sel);
#line 244 "platform"
R.CallM(th4704, KG.k__mat);
#line 244 "platform"
R.Call(__grow_47, V.Undef, ((V)3));
#line 244 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), op_787);
#line 244 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_788);
#line 244 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_789);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_quadraticCurveTo, R.Fn("quadraticCurveTo", 4, (V th4705, V a_790, V b_791, V c_792, V d_793) => {
#line 245 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, a_790, b_791, c_792, d_793)))
{
#line 245 "platform"
return V.Undef;
}
#line 245 "platform"
R.CallM(th4705, KG.k__sel);
#line 245 "platform"
R.CallM(th4705, KG.k__mat);
#line 245 "platform"
R.Call(__grow_47, V.Undef, ((V)5));
#line 245 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_QUAD));
#line 245 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), a_790);
#line 245 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), b_791);
#line 245 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), c_792);
#line 245 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), d_793);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_bezierCurveTo, R.Fn("bezierCurveTo", 6, (V th4706, V a_794, V b_795, V c_796, V d_797, V e_798, V f_799) => {
#line 246 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, a_794, b_795, c_796, d_797, e_798, f_799)))
{
#line 246 "platform"
return V.Undef;
}
#line 246 "platform"
R.CallM(th4706, KG.k__sel);
#line 246 "platform"
R.CallM(th4706, KG.k__mat);
#line 246 "platform"
R.Call(__grow_47, V.Undef, ((V)7));
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_BEZ));
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), a_794);
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), b_795);
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), c_796);
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), d_797);
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), e_798);
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), f_799);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_arc, R.Fn("arc", 6, (V th4707, V x_800, V y_801, V r_802, V s_803, V e_804, V ccw_805) => {
#line 247 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_800, y_801, r_802, s_803, e_804)))
{
#line 247 "platform"
return V.Undef;
}
#line 247 "platform"
if (R.Lt(r_802, ((V)0)))
{
#line 247 "platform"
throw new JsThrow(R.New(DOMException_77, R.Add(R.Add(((V)"The radius provided ("), r_802), ((V)") is negative.")), ((V)"IndexSizeError")));
}
#line 247 "platform"
R.CallM(th4707, KG.k__sel);
#line 247 "platform"
R.CallM(th4707, KG.k__mat);
#line 247 "platform"
R.Call(__grow_47, V.Undef, ((V)7));
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_ARC));
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_800);
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_801);
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), r_802);
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), s_803);
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), e_804);
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(ccw_805) ? ((V)1) : ((V)0)));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_arcTo, R.Fn("arcTo", 5, (V th4708, V a_806, V b_807, V c_808, V d_809, V r_810) => {
#line 248 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, a_806, b_807, c_808, d_809, r_810)))
{
#line 248 "platform"
return V.Undef;
}
#line 248 "platform"
if (R.Lt(r_810, ((V)0)))
{
#line 248 "platform"
throw new JsThrow(R.New(DOMException_77, R.Add(R.Add(((V)"The radius provided ("), r_810), ((V)") is negative.")), ((V)"IndexSizeError")));
}
#line 248 "platform"
R.CallM(th4708, KG.k__sel);
#line 248 "platform"
R.CallM(th4708, KG.k__mat);
#line 248 "platform"
R.Call(__grow_47, V.Undef, ((V)6));
#line 248 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_ARCTO));
#line 248 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), a_806);
#line 248 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), b_807);
#line 248 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), c_808);
#line 248 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), d_809);
#line 248 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), r_810);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_ellipse, R.Fn("ellipse", 8, (V th4709, V[] args4709) => {
V x_811 = default;
V y_812 = default;
V rx_813 = default;
V ry_814 = default;
V rot_815 = default;
V s_816 = default;
V e_817 = default;
V ccw_818 = default;
x_811 = R.Arg(args4709, 0);
y_812 = R.Arg(args4709, 1);
rx_813 = R.Arg(args4709, 2);
ry_814 = R.Arg(args4709, 3);
rot_815 = R.Arg(args4709, 4);
s_816 = R.Arg(args4709, 5);
e_817 = R.Arg(args4709, 6);
ccw_818 = R.Arg(args4709, 7);
#line 249 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, x_811, y_812, rx_813, ry_814, rot_815, s_816, e_817)))
{
#line 249 "platform"
return V.Undef;
}
#line 249 "platform"
if ((R.Lt(rx_813, ((V)0)) || R.Lt(ry_814, ((V)0))))
{
#line 249 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"The radius provided is negative."), ((V)"IndexSizeError")));
}
#line 249 "platform"
R.CallM(th4709, KG.k__sel);
#line 249 "platform"
R.CallM(th4709, KG.k__mat);
#line 249 "platform"
R.Call(__grow_47, V.Undef, ((V)9));
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_ELL));
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_811);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_812);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), rx_813);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), ry_814);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), rot_815);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), s_816);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), e_817);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(ccw_818) ? ((V)1) : ((V)0)));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_rect, R.Fn("rect", 4, (V th4710, V x_819, V y_820, V w_821, V h_822) => {
#line 250 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_819, y_820, w_821, h_822)))
{
#line 250 "platform"
return V.Undef;
}
#line 250 "platform"
R.CallM(th4710, KG.k__sel);
#line 250 "platform"
R.CallM(th4710, KG.k__mat);
#line 250 "platform"
R.Call(__grow_47, V.Undef, ((V)5));
#line 250 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_RECT));
#line 250 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_819);
#line 250 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_820);
#line 250 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), w_821);
#line 250 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), h_822);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_roundRect, R.Fn("roundRect", 5, (V th4711, V x_823, V y_824, V w_825, V h_826, V r_827) => {
V R_828 = default;
#line 251 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_823, y_824, w_825, h_826)))
{
#line 251 "platform"
return V.Undef;
}
#line 251 "platform"
R_828 = R.Call(__rrRadii_68, V.Undef, r_827);
#line 251 "platform"
R.CallM(th4711, KG.k__sel);
#line 251 "platform"
R.CallM(th4711, KG.k__mat);
#line 251 "platform"
R.Call(__grow_47, V.Undef, ((V)14));
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_RRECT));
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_823);
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_824);
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), w_825);
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), h_826);
#line 251 "platform"
{
foreach (V _it4712 in R.Iter(R_828))
{
V q_829 = default;
q_829 = _it4712;
{
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(q_829, ((V)0)));
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(q_829, ((V)1)));
}
}
}
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__replay, R.Fn("_replay", 1, (V th4713, V p_830) => {
V saveM_831 = default;
#line 252 "platform"
R.CallM(th4713, KG.k__mat);
#line 252 "platform"
saveM_831 = R.CallM(R.Get(R.Get(th4713, KG.k__s), KG.k_m), KG.k_slice);
#line 252 "platform"
{
foreach (V _it4714 in R.Iter(R.Get(p_830, KG.k__ops)))
{
V o_832 = default;
o_832 = _it4714;
{
V op_833 = default;
#line 252 "platform"
op_833 = R.GetI(o_832, ((V)0));
#line 253 "platform"
if (R.SEq(op_833, ((V)"M")))
{
#line 253 "platform"
if (R.T(R.GetI(o_832, ((V)1))))
{
V m_834 = default;
#line 253 "platform"
m_834 = R.GetI(o_832, ((V)1));
#line 253 "platform"
R.CallMN(th4713, KG.k_transform, R.Get(m_834, KG.k_a), R.Get(m_834, KG.k_b), R.Get(m_834, KG.k_c), R.Get(m_834, KG.k_d), R.Get(m_834, KG.k_e), R.Get(m_834, KG.k_f));
}
else
{
#line 253 "platform"
R.Set(R.Get(th4713, KG.k__s), KG.k_m, R.CallM(saveM_831, KG.k_slice));
}
#line 253 "platform"
R.CallM(th4713, KG.k__mat);
#line 253 "platform"
continue;
}
#line 254 "platform"
if (R.SEq(op_833, ((V)"RR")))
{
#line 254 "platform"
R.CallM(th4713, KG.k_roundRect, R.GetI(o_832, ((V)1)), R.GetI(o_832, ((V)2)), R.GetI(o_832, ((V)3)), R.GetI(o_832, ((V)4)), R.GetI(o_832, ((V)5)));
#line 254 "platform"
continue;
}
#line 255 "platform"
if (R.SEq(op_833, R.Get(__CMD_41, KG.k_SVGPATH)))
{
#line 255 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 255 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), op_833);
#line 255 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, R.GetI(o_832, ((V)1))));
#line 255 "platform"
continue;
}
#line 256 "platform"
if ((((((((R.SEq(op_833, R.Get(__CMD_41, KG.k_ARC)) || R.SEq(op_833, R.Get(__CMD_41, KG.k_ELL))) || R.SEq(op_833, R.Get(__CMD_41, KG.k_ARCTO))) || R.SEq(op_833, R.Get(__CMD_41, KG.k_QUAD))) || R.SEq(op_833, R.Get(__CMD_41, KG.k_BEZ))) || R.SEq(op_833, R.Get(__CMD_41, KG.k_MOVE))) || R.SEq(op_833, R.Get(__CMD_41, KG.k_LINE))) || R.SEq(op_833, R.Get(__CMD_41, KG.k_RECT))))
{
V ok_835 = default;
#line 256 "platform"
ok_835 = V.True;
#line 256 "platform"
{
V i_836 = default;
i_836 = ((V)1);
for (; R.Lt(i_836, R.Get(o_832, KG.k_length)); R.PostInc(ref i_836, 1))
{
V v_837 = default;
#line 256 "platform"
v_837 = R.GetI(o_832, i_836);
#line 256 "platform"
if (((!R.SEq(v_837, v_837) || R.SEq(v_837, ((V)double.PositiveInfinity))) || R.SEq(v_837, R.Neg(((V)double.PositiveInfinity)))))
{
#line 256 "platform"
ok_835 = V.False;
#line 256 "platform"
break;
}
}
}
#line 256 "platform"
if (!R.T(ok_835))
{
#line 256 "platform"
continue;
}
}
#line 257 "platform"
R.Call(__grow_47, V.Undef, R.Get(o_832, KG.k_length));
#line 257 "platform"
{
V i_838 = default;
i_838 = ((V)0);
for (; R.Lt(i_838, R.Get(o_832, KG.k_length)); R.PostInc(ref i_838, 1))
{
#line 257 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(o_832, i_838));
}
}
}
}
}
#line 258 "platform"
R.Set(R.Get(th4713, KG.k__s), KG.k_m, saveM_831);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__withPath, R.Fn("_withPath", 2, (V th4715, V p_839, V fn_840) => {
#line 259 "platform"
R.CallM(th4715, KG.k__o, R.Get(__CMD_41, KG.k_PSAVE), ((V)0));
#line 259 "platform"
R.CallM(th4715, KG.k__o, R.Get(__CMD_41, KG.k_BEGIN), ((V)0));
#line 259 "platform"
R.CallM(th4715, KG.k__replay, p_839);
#line 259 "platform"
R.Call(fn_840, V.Undef);
#line 259 "platform"
R.CallM(th4715, KG.k__o, R.Get(__CMD_41, KG.k_PRESTORE), ((V)0));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__rule, R.Fn("_rule", 1, (V th4716, V r_841) => {
#line 260 "platform"
return (R.SEq(r_841, ((V)"evenodd")) ? ((V)1) : ((V)0));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_fill, R.Fn("fill", 2, (V th4717, V a_842, V b_843) => {
#line 261 "platform"
if (R.InstOf(a_842, Path2D_66))
{
#line 261 "platform"
R.CallM(th4717, KG.k__withPath, a_842, ((V)R.Fn("", 0, (V _ath4718) => {
return R.CallM(th4717, KG.k__fill, R.CallM(th4717, KG.k__rule, b_843));
})));
}
else
{
#line 261 "platform"
R.CallM(th4717, KG.k__fill, R.CallM(th4717, KG.k__rule, a_842));
}
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__fill, R.Fn("_fill", 1, (V th4719, V rule_844) => {
#line 262 "platform"
R.CallM(th4719, KG.k__sel);
#line 262 "platform"
R.CallM(th4719, KG.k__mat);
#line 262 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 262 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_FILL));
#line 262 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), rule_844);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_stroke, R.Fn("stroke", 1, (V th4720, V p_845) => {
#line 263 "platform"
if (R.InstOf(p_845, Path2D_66))
{
#line 263 "platform"
R.CallM(th4720, KG.k__withPath, p_845, ((V)R.Fn("", 0, (V _ath4721) => {
return R.CallM(th4720, KG.k__stroke);
})));
}
else
{
#line 263 "platform"
R.CallM(th4720, KG.k__stroke);
}
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__stroke, R.Fn("_stroke", 0, (V th4722) => {
#line 264 "platform"
R.CallM(th4722, KG.k__sel);
#line 264 "platform"
R.CallM(th4722, KG.k__mat);
#line 264 "platform"
R.Call(__grow_47, V.Undef, ((V)1));
#line 264 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_STROKE));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_clip, R.Fn("clip", 2, (V th4723, V a_846, V b_847) => {
#line 265 "platform"
if (R.InstOf(a_846, Path2D_66))
{
#line 265 "platform"
R.CallM(th4723, KG.k__o, R.Get(__CMD_41, KG.k_PSAVE), ((V)0));
#line 265 "platform"
R.CallM(th4723, KG.k__o, R.Get(__CMD_41, KG.k_BEGIN), ((V)0));
#line 265 "platform"
R.CallM(th4723, KG.k__replay, a_846);
#line 265 "platform"
R.CallM(th4723, KG.k__clip, R.CallM(th4723, KG.k__rule, b_847));
#line 265 "platform"
R.CallM(th4723, KG.k__o, R.Get(__CMD_41, KG.k_PRESTORE), ((V)0));
}
else
{
#line 265 "platform"
R.CallM(th4723, KG.k__clip, R.CallM(th4723, KG.k__rule, a_846));
}
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__clip, R.Fn("_clip", 1, (V th4724, V rule_848) => {
#line 266 "platform"
R.CallM(th4724, KG.k__sel);
#line 266 "platform"
R.CallM(th4724, KG.k__mat);
#line 266 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 266 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_CLIP));
#line 266 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), rule_848);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_isPointInPath, R.Fn("isPointInPath", 0, (V th4725) => {
#line 267 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_isPointInStroke, R.Fn("isPointInStroke", 0, (V th4726) => {
#line 267 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_fillRect, R.Fn("fillRect", 4, (V th4727, V x_849, V y_850, V w_851, V h_852) => {
#line 268 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_849, y_850, w_851, h_852)))
{
#line 268 "platform"
return V.Undef;
}
#line 268 "platform"
R.CallM(th4727, KG.k__r, R.Get(__CMD_41, KG.k_FILLRECT), x_849, y_850, w_851, h_852);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_strokeRect, R.Fn("strokeRect", 4, (V th4728, V x_853, V y_854, V w_855, V h_856) => {
#line 269 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_853, y_854, w_855, h_856)))
{
#line 269 "platform"
return V.Undef;
}
#line 269 "platform"
R.CallM(th4728, KG.k__r, R.Get(__CMD_41, KG.k_STROKERECT), x_853, y_854, w_855, h_856);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_clearRect, R.Fn("clearRect", 4, (V th4729, V x_857, V y_858, V w_859, V h_860) => {
#line 270 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_857, y_858, w_859, h_860)))
{
#line 270 "platform"
return V.Undef;
}
#line 270 "platform"
R.CallM(th4729, KG.k__r, R.Get(__CMD_41, KG.k_CLEARRECT), x_857, y_858, w_859, h_860);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__r, R.Fn("_r", 5, (V th4730, V op_861, V x_862, V y_863, V w_864, V h_865) => {
#line 271 "platform"
R.CallM(th4730, KG.k__sel);
#line 271 "platform"
R.CallM(th4730, KG.k__mat);
#line 271 "platform"
R.Call(__grow_47, V.Undef, ((V)5));
#line 271 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), op_861);
#line 271 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_862);
#line 271 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_863);
#line 271 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), w_864);
#line 271 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), h_865);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_fillText, R.Fn("fillText", 4, (V th4731, V t_866, V x_867, V y_868, V mw_869) => {
#line 273 "platform"
R.CallM(th4731, KG.k__text, R.Get(__CMD_41, KG.k_FILLTEXT), t_866, x_867, y_868, mw_869);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_strokeText, R.Fn("strokeText", 4, (V th4732, V t_870, V x_871, V y_872, V mw_873) => {
#line 274 "platform"
R.CallM(th4732, KG.k__text, R.Get(__CMD_41, KG.k_STROKETEXT), t_870, x_871, y_872, mw_873);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k__text, R.Fn("_text", 5, (V th4733, V op_874, V t_875, V x_876, V y_877, V mw_878) => {
#line 275 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_876, y_877)))
{
#line 275 "platform"
return V.Undef;
}
#line 275 "platform"
if ((!(mw_878).IsUndef && (!R.T(R.Call(__finite_67, V.Undef, mw_878)) || R.Le(mw_878, ((V)0)))))
{
#line 275 "platform"
return V.Undef;
}
#line 275 "platform"
t_875 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, t_875), KG.k_replace, ((V)R.Re("[\\t\\n\\f\\r]", "g")), ((V)" "));
#line 275 "platform"
R.CallM(th4733, KG.k__sel);
#line 275 "platform"
R.CallM(th4733, KG.k__mat);
#line 275 "platform"
R.Call(__grow_47, V.Undef, ((V)5));
#line 275 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), op_874);
#line 275 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, t_875));
#line 275 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_876);
#line 275 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_877);
#line 275 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), ((mw_878).IsUndef ? ((V)(-1)) : mw_878));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_measureText, R.Fn("measureText", 1, (V th4734, V t_879) => {
#line 276 "platform"
return R.Call(__measure_64, V.Undef, R.Get(R.Get(th4734, KG.k__s), KG.k_font), R.CallM(R.Call(GL.c_String.Get(), V.Undef, t_879), KG.k_replace, ((V)R.Re("[\\t\\n\\f\\r]", "g")), ((V)" ")));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_drawImage, R.Fn("drawImage", 9, (V th4735, V[] args4735) => {
V _t4736 = default;
V img_880 = default;
V a_881 = default;
V b_882 = default;
V c_883 = default;
V d_884 = default;
V e_885 = default;
V f_886 = default;
V g_887 = default;
V h_888 = default;
V src_889 = default;
V iw_890 = default;
V ih_891 = default;
V sx_892 = default;
V sy_893 = default;
V sw_894 = default;
V sh_895 = default;
V dx_896 = default;
V dy_897 = default;
V dw_898 = default;
V dh_899 = default;
img_880 = R.Arg(args4735, 0);
a_881 = R.Arg(args4735, 1);
b_882 = R.Arg(args4735, 2);
c_883 = R.Arg(args4735, 3);
d_884 = R.Arg(args4735, 4);
e_885 = R.Arg(args4735, 5);
f_886 = R.Arg(args4735, 6);
g_887 = R.Arg(args4735, 7);
h_888 = R.Arg(args4735, 8);
#line 279 "platform"
if (!R.T(img_880))
{
#line 279 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"Failed to execute 'drawImage': parameter 1 is not of type 'CanvasImageSource'.")));
}
#line 280 "platform"
src_889 = (R.T(R.Get(img_880, KG.k__cid)) ? img_880 : (R.T(_t4736 = R.Get(img_880, KG.k__canvas)) ? _t4736 : V.Null));
#line 280 "platform"
if (!R.T(src_889))
{
#line 280 "platform"
return V.Undef;
}
#line 281 "platform"
iw_890 = R.Get(src_889, KG.k_width);
ih_891 = R.Get(src_889, KG.k_height);
#line 281 "platform"
if ((!R.T(iw_890) || !R.T(ih_891)))
{
#line 281 "platform"
return V.Undef;
}
#line 282 "platform"
sx_892 = ((V)0);
sy_893 = ((V)0);
sw_894 = iw_890;
sh_895 = ih_891;
dx_896 = V.Undef;
dy_897 = V.Undef;
dw_898 = V.Undef;
dh_899 = V.Undef;
#line 283 "platform"
if ((c_883).IsUndef)
{
#line 283 "platform"
dx_896 = a_881;
#line 283 "platform"
dy_897 = b_882;
#line 283 "platform"
dw_898 = iw_890;
#line 283 "platform"
dh_899 = ih_891;
}
else
{
#line 283 "platform"
if ((e_885).IsUndef)
{
#line 283 "platform"
dx_896 = a_881;
#line 283 "platform"
dy_897 = b_882;
#line 283 "platform"
dw_898 = c_883;
#line 283 "platform"
dh_899 = d_884;
}
else
{
#line 283 "platform"
sx_892 = a_881;
#line 283 "platform"
sy_893 = b_882;
#line 283 "platform"
sw_894 = c_883;
#line 283 "platform"
sh_895 = d_884;
#line 283 "platform"
dx_896 = e_885;
#line 283 "platform"
dy_897 = f_886;
#line 283 "platform"
dw_898 = g_887;
#line 283 "platform"
dh_899 = h_888;
}
}
#line 284 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, sx_892, sy_893, sw_894, sh_895, dx_896, dy_897, dw_898, dh_899)))
{
#line 284 "platform"
return V.Undef;
}
#line 284 "platform"
if ((((R.SEq(sw_894, ((V)0)) || R.SEq(sh_895, ((V)0))) || R.SEq(dw_898, ((V)0))) || R.SEq(dh_899, ((V)0))))
{
#line 284 "platform"
return V.Undef;
}
#line 285 "platform"
if (R.SEq(src_889, R.Get(th4735, KG.k_canvas)))
{
}
#line 286 "platform"
if (R.T(R.Get(src_889, KG.k__flushPending))) {
R.CallM(src_889, KG.k__flushPending);
}
#line 287 "platform"
R.CallM(th4735, KG.k__sel);
#line 287 "platform"
R.CallM(th4735, KG.k__mat);
#line 287 "platform"
R.Call(__grow_47, V.Undef, ((V)10));
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_DRAWIMG));
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(src_889, KG.k__cid));
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), sx_892);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), sy_893);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), sw_894);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), sh_895);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), dx_896);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), dy_897);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), dw_898);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), dh_899);
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_createImageData, R.Fn("createImageData", 2, (V th4737, V w_900, V h_901) => {
#line 288 "platform"
if (R.InstOf(w_900, ImageData_65))
{
#line 288 "platform"
return R.New(ImageData_65, R.Get(w_900, KG.k_width), R.Get(w_900, KG.k_height));
}
#line 288 "platform"
return R.New(ImageData_65, R.CallM(GL.c_Math.Get(), KG.k_abs, R.BitOr(w_900, ((V)0))), R.CallM(GL.c_Math.Get(), KG.k_abs, R.BitOr(h_901, ((V)0))));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_getImageData, R.Fn("getImageData", 4, (V th4738, V x_902, V y_903, V w_904, V h_905) => {
V ab_906 = default;
#line 289 "platform"
R.CallM(th4738, KG.k__sel);
#line 289 "platform"
R.Call(__flushCanvas_50, V.Undef);
#line 289 "platform"
ab_906 = R.CallM(__H_1, KG.k_getImageData, R.Get(R.Get(th4738, KG.k_canvas), KG.k__cid), R.BitOr(x_902, ((V)0)), R.BitOr(y_903, ((V)0)), R.BitOr(w_904, ((V)0)), R.BitOr(h_905, ((V)0)));
#line 289 "platform"
return R.New(ImageData_65, R.New(GL.c_Uint8ClampedArray.Get(), ab_906), R.BitOr(w_904, ((V)0)), R.BitOr(h_905, ((V)0)));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_putImageData, R.Fn("putImageData", 3, (V th4739, V id_907, V x_908, V y_909) => {
#line 290 "platform"
R.CallM(th4739, KG.k__sel);
#line 290 "platform"
R.Call(__flushCanvas_50, V.Undef);
#line 290 "platform"
R.CallMN(__H_1, KG.k_putImageData, R.Get(R.Get(th4739, KG.k_canvas), KG.k__cid), R.BitOr(x_908, ((V)0)), R.BitOr(y_909, ((V)0)), R.Get(id_907, KG.k_width), R.Get(id_907, KG.k_height), (R.SEq(R.Get(R.Get(R.Get(id_907, KG.k_data), KG.k_buffer), KG.k_byteLength), R.Get(R.Get(id_907, KG.k_data), KG.k_length)) ? R.Get(R.Get(id_907, KG.k_data), KG.k_buffer) : R.Get(R.CallM(R.Get(id_907, KG.k_data), KG.k_slice), KG.k_buffer)));
return V.Undef;
}));
R.Method(_cls4618, false, KG.k_getContextAttributes, R.Fn("getContextAttributes", 0, (V th4740) => {
#line 291 "platform"
return ((V)JsObject.New().P(KG.k_alpha, V.Bool(R.SNe(R.Get(R.Get(th4740, KG.k_canvas), KG.k__alpha), V.False))).P(KG.k_desynchronized, V.False).P(KG.k_colorSpace, ((V)"srgb")).P(KG.k_willReadFrequently, V.False));
return V.Undef;
}));
CanvasRenderingContext2D_69 = _cls4618;
}
#line 293 "platform"
{
V _par4741 = V.Undef;
JsFunction _cls4741 = R.Class(R.Fn("DOMMatrix", 1, (V th4742, V[] args4742) => {
V _t4743 = default;
V a_910 = default;
a_910 = R.Arg(args4742, 0);
#line 293 "platform"
a_910 = (R.T(_t4743 = a_910) ? _t4743 : ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0))));
#line 293 "platform"
R.Set(th4742, KG.k_a, R.GetI(a_910, ((V)0)));
#line 293 "platform"
R.Set(th4742, KG.k_b, R.GetI(a_910, ((V)1)));
#line 293 "platform"
R.Set(th4742, KG.k_c, R.GetI(a_910, ((V)2)));
#line 293 "platform"
R.Set(th4742, KG.k_d, R.GetI(a_910, ((V)3)));
#line 293 "platform"
R.Set(th4742, KG.k_e, R.GetI(a_910, ((V)4)));
#line 293 "platform"
R.Set(th4742, KG.k_f, R.GetI(a_910, ((V)5)));
#line 293 "platform"
R.Set(th4742, KG.k_m11, R.Get(th4742, KG.k_a));
#line 293 "platform"
R.Set(th4742, KG.k_m12, R.Get(th4742, KG.k_b));
#line 293 "platform"
R.Set(th4742, KG.k_m21, R.Get(th4742, KG.k_c));
#line 293 "platform"
R.Set(th4742, KG.k_m22, R.Get(th4742, KG.k_d));
#line 293 "platform"
R.Set(th4742, KG.k_m41, R.Get(th4742, KG.k_e));
#line 293 "platform"
R.Set(th4742, KG.k_m42, R.Get(th4742, KG.k_f));
#line 293 "platform"
R.Set(th4742, KG.k_is2D, V.True);
return V.Undef;
}), _par4741);
R.Getter(_cls4741, false, KG.k_isIdentity, R.Fn("get isIdentity", 0, (V th4744) => {
V _t4745 = default, _t4746 = default, _t4747 = default, _t4748 = default, _t4749 = default;
#line 294 "platform"
return (R.T(_t4745 = (R.T(_t4746 = (R.T(_t4747 = (R.T(_t4748 = (R.T(_t4749 = V.Bool(R.SEq(R.Get(th4744, KG.k_a), ((V)1)))) ? V.Bool(R.SEq(R.Get(th4744, KG.k_b), ((V)0))) : _t4749)) ? V.Bool(R.SEq(R.Get(th4744, KG.k_c), ((V)0))) : _t4748)) ? V.Bool(R.SEq(R.Get(th4744, KG.k_d), ((V)1))) : _t4747)) ? V.Bool(R.SEq(R.Get(th4744, KG.k_e), ((V)0))) : _t4746)) ? V.Bool(R.SEq(R.Get(th4744, KG.k_f), ((V)0))) : _t4745);
return V.Undef;
}));
R.Method(_cls4741, false, KG.k_inverse, R.Fn("inverse", 0, (V th4750) => {
V _t4751 = default, _t4752 = default, _t4753 = default, _t4754 = default, _t4755 = default, _t4756 = default, _t4757 = default;
V a_911 = default;
V b_912 = default;
V c_913 = default;
V d_914 = default;
V e_915 = default;
V f_916 = default;
V det_917 = default;
#line 295 "platform"
_t4751 = th4750;
_t4752 = R.Get(_t4751, KG.k_a);
a_911 = _t4752;
_t4753 = R.Get(_t4751, KG.k_b);
b_912 = _t4753;
_t4754 = R.Get(_t4751, KG.k_c);
c_913 = _t4754;
_t4755 = R.Get(_t4751, KG.k_d);
d_914 = _t4755;
_t4756 = R.Get(_t4751, KG.k_e);
e_915 = _t4756;
_t4757 = R.Get(_t4751, KG.k_f);
f_916 = _t4757;
#line 295 "platform"
det_917 = R.Sub(R.Mul(a_911, d_914), R.Mul(b_912, c_913));
#line 295 "platform"
if (!R.T(det_917))
{
#line 295 "platform"
return R.New(DOMMatrix_70, ((V)R.Arr(V.NaN, V.NaN, V.NaN, V.NaN, V.NaN, V.NaN)));
}
#line 295 "platform"
return R.New(DOMMatrix_70, ((V)R.Arr(R.Div(d_914, det_917), R.Div(R.Neg(b_912), det_917), R.Div(R.Neg(c_913), det_917), R.Div(a_911, det_917), R.Div(R.Sub(R.Mul(c_913, f_916), R.Mul(d_914, e_915)), det_917), R.Div(R.Sub(R.Mul(b_912, e_915), R.Mul(a_911, f_916)), det_917))));
return V.Undef;
}));
R.Method(_cls4741, false, KG.k_transformPoint, R.Fn("transformPoint", 1, (V th4758, V p_918) => {
#line 296 "platform"
return ((V)JsObject.New().P(KG.k_x, R.Add(R.Add(R.Mul(R.Get(th4758, KG.k_a), R.Get(p_918, KG.k_x)), R.Mul(R.Get(th4758, KG.k_c), R.Get(p_918, KG.k_y))), R.Get(th4758, KG.k_e))).P(KG.k_y, R.Add(R.Add(R.Mul(R.Get(th4758, KG.k_b), R.Get(p_918, KG.k_x)), R.Mul(R.Get(th4758, KG.k_d), R.Get(p_918, KG.k_y))), R.Get(th4758, KG.k_f))).P(KG.k_z, ((V)0)).P(KG.k_w, ((V)1)));
return V.Undef;
}));
DOMMatrix_70 = _cls4741;
}
#line 298 "platform"
#line 299 "platform"
#line 301 "platform"
#line 305 "platform"
#line 306 "platform"
__domDirty_74 = V.True;
__domVersion_75 = ((V)0);
#line 306 "platform"
#line 307 "platform"
{
V _par4759 = GL.c_Error.Get();
JsFunction _cls4759 = R.Class(R.Fn("DOMException", 2, (V th4760, V[] args4760) => {
V _t4761 = default;
V m_922 = default;
V n_923 = default;
m_922 = R.Arg(args4760, 0);
n_923 = R.Arg(args4760, 1);
#line 307 "platform"
R.SuperCall(_par4759, th4760, m_922);
#line 307 "platform"
R.Set(th4760, KG.k_name, (R.T(_t4761 = n_923) ? _t4761 : ((V)"Error")));
return V.Undef;
}), _par4759);
DOMException_77 = _cls4759;
}
#line 309 "platform"
{
V _par4762 = V.Undef;
JsFunction _cls4762 = R.Class(R.Fn("Event", 2, (V th4763, V[] args4763) => {
V _t4764 = default;
V type_924 = default;
V o_925 = default;
type_924 = R.Arg(args4763, 0);
o_925 = R.Arg(args4763, 1);
#line 309 "platform"
o_925 = (R.T(_t4764 = o_925) ? _t4764 : ((V)JsObject.New()));
#line 309 "platform"
R.Set(th4763, KG.k_type, type_924);
#line 309 "platform"
R.Set(th4763, KG.k_bubbles, V.Bool(!!R.T(R.Get(o_925, KG.k_bubbles))));
#line 309 "platform"
R.Set(th4763, KG.k_cancelable, V.Bool(!!R.T(R.Get(o_925, KG.k_cancelable))));
#line 309 "platform"
R.Set(th4763, KG.k_composed, V.Bool(!!R.T(R.Get(o_925, KG.k_composed))));
#line 309 "platform"
R.Set(th4763, KG.k_defaultPrevented, V.False);
#line 309 "platform"
R.Set(th4763, KG.k_target, V.Null);
#line 309 "platform"
R.Set(th4763, KG.k_currentTarget, V.Null);
#line 309 "platform"
R.Set(th4763, KG.k_eventPhase, ((V)0));
#line 309 "platform"
R.Set(th4763, KG.k_timeStamp, R.CallM(GL.c_performance.Get(), KG.k_now));
#line 309 "platform"
R.Set(th4763, KG.k_isTrusted, V.False);
#line 309 "platform"
R.Set(th4763, KG.k__stop, V.False);
#line 309 "platform"
R.Set(th4763, KG.k__stopImm, V.False);
return V.Undef;
}), _par4762);
R.Method(_cls4762, false, KG.k_preventDefault, R.Fn("preventDefault", 0, (V th4765) => {
#line 310 "platform"
if ((R.T(R.Get(th4765, KG.k_cancelable)) && !R.T(R.Get(th4765, KG.k__passive))))
{
#line 310 "platform"
R.Set(th4765, KG.k_defaultPrevented, V.True);
}
return V.Undef;
}));
R.Method(_cls4762, false, KG.k_stopPropagation, R.Fn("stopPropagation", 0, (V th4766) => {
#line 310 "platform"
R.Set(th4766, KG.k__stop, V.True);
return V.Undef;
}));
R.Method(_cls4762, false, KG.k_stopImmediatePropagation, R.Fn("stopImmediatePropagation", 0, (V th4767) => {
#line 310 "platform"
R.Set(th4767, KG.k__stop, V.True);
#line 310 "platform"
R.Set(th4767, KG.k__stopImm, V.True);
return V.Undef;
}));
R.Method(_cls4762, false, KG.k_composedPath, R.Fn("composedPath", 0, (V th4768) => {
V _t4769 = default;
V p_926 = default;
V n_927 = default;
#line 311 "platform"
p_926 = ((V)R.Arr());
#line 311 "platform"
n_927 = R.Get(th4768, KG.k_target);
#line 311 "platform"
while (R.T(n_927))
{
#line 311 "platform"
R.CallM(p_926, KG.k_push, n_927);
#line 311 "platform"
n_927 = (R.T(_t4769 = R.Get(n_927, KG.k_parentNode)) ? _t4769 : (R.SEq(n_927, document_385) ? window_2 : V.Null));
}
#line 311 "platform"
return p_926;
return V.Undef;
}));
R.Getter(_cls4762, false, KG.k_returnValue, R.Fn("get returnValue", 0, (V th4770) => {
#line 312 "platform"
return V.Bool(!R.T(R.Get(th4770, KG.k_defaultPrevented)));
return V.Undef;
}));
R.Getter(_cls4762, false, KG.k_cancelBubble, R.Fn("get cancelBubble", 0, (V th4771) => {
#line 312 "platform"
return R.Get(th4771, KG.k__stop);
return V.Undef;
}));
R.Setter(_cls4762, false, KG.k_cancelBubble, R.Fn("set cancelBubble", 1, (V th4772, V v_928) => {
#line 312 "platform"
if (R.T(v_928))
{
#line 312 "platform"
R.Set(th4772, KG.k__stop, V.True);
}
return V.Undef;
}));
Event_78 = _cls4762;
}
#line 313 "platform"
{
V _par4773 = Event_78;
JsFunction _cls4773 = R.Class(R.Fn("UIEvent", 2, (V th4774, V[] args4774) => {
V _t4775 = default, _t4776 = default;
V t_929 = default;
V o_930 = default;
t_929 = R.Arg(args4774, 0);
o_930 = R.Arg(args4774, 1);
#line 313 "platform"
R.SuperCall(_par4773, th4774, t_929, o_930);
#line 313 "platform"
o_930 = (R.T(_t4775 = o_930) ? _t4775 : ((V)JsObject.New()));
#line 313 "platform"
R.Set(th4774, KG.k_detail, (R.T(_t4776 = R.Get(o_930, KG.k_detail)) ? _t4776 : ((V)0)));
#line 313 "platform"
R.Set(th4774, KG.k_view, window_2);
return V.Undef;
}), _par4773);
UIEvent_79 = _cls4773;
}
#line 314 "platform"
{
V _par4777 = UIEvent_79;
JsFunction _cls4777 = R.Class(R.Fn("MouseEvent", 2, (V th4778, V[] args4778) => {
V _t4779 = default, _t4780 = default, _t4781 = default, _t4782 = default, _t4783 = default, _t4784 = default, _t4785 = default, _t4786 = default, _t4787 = default, _t4788 = default;
V t_931 = default;
V o_932 = default;
t_931 = R.Arg(args4778, 0);
o_932 = R.Arg(args4778, 1);
#line 314 "platform"
R.SuperCall(_par4777, th4778, t_931, o_932);
#line 314 "platform"
o_932 = (R.T(_t4779 = o_932) ? _t4779 : ((V)JsObject.New()));
#line 314 "platform"
R.Set(th4778, KG.k_clientX, (R.T(_t4780 = R.Get(o_932, KG.k_clientX)) ? _t4780 : ((V)0)));
#line 314 "platform"
R.Set(th4778, KG.k_clientY, (R.T(_t4781 = R.Get(o_932, KG.k_clientY)) ? _t4781 : ((V)0)));
#line 314 "platform"
R.Set(th4778, KG.k_pageX, R.Get(th4778, KG.k_clientX));
#line 314 "platform"
R.Set(th4778, KG.k_pageY, R.Get(th4778, KG.k_clientY));
#line 314 "platform"
R.Set(th4778, KG.k_screenX, R.Get(th4778, KG.k_clientX));
#line 314 "platform"
R.Set(th4778, KG.k_screenY, R.Get(th4778, KG.k_clientY));
#line 314 "platform"
R.Set(th4778, KG.k_offsetX, (R.T(_t4782 = R.Get(o_932, KG.k_offsetX)) ? _t4782 : ((V)0)));
#line 314 "platform"
R.Set(th4778, KG.k_offsetY, (R.T(_t4783 = R.Get(o_932, KG.k_offsetY)) ? _t4783 : ((V)0)));
#line 314 "platform"
R.Set(th4778, KG.k_button, (R.T(_t4784 = R.Get(o_932, KG.k_button)) ? _t4784 : ((V)0)));
#line 314 "platform"
R.Set(th4778, KG.k_buttons, (R.T(_t4785 = R.Get(o_932, KG.k_buttons)) ? _t4785 : ((V)0)));
#line 314 "platform"
R.Set(th4778, KG.k_ctrlKey, V.Bool(!!R.T(R.Get(o_932, KG.k_ctrlKey))));
#line 314 "platform"
R.Set(th4778, KG.k_shiftKey, V.Bool(!!R.T(R.Get(o_932, KG.k_shiftKey))));
#line 314 "platform"
R.Set(th4778, KG.k_altKey, V.Bool(!!R.T(R.Get(o_932, KG.k_altKey))));
#line 314 "platform"
R.Set(th4778, KG.k_metaKey, V.Bool(!!R.T(R.Get(o_932, KG.k_metaKey))));
#line 314 "platform"
R.Set(th4778, KG.k_relatedTarget, (R.T(_t4786 = R.Get(o_932, KG.k_relatedTarget)) ? _t4786 : V.Null));
#line 314 "platform"
R.Set(th4778, KG.k_movementX, (R.T(_t4787 = R.Get(o_932, KG.k_movementX)) ? _t4787 : ((V)0)));
#line 314 "platform"
R.Set(th4778, KG.k_movementY, (R.T(_t4788 = R.Get(o_932, KG.k_movementY)) ? _t4788 : ((V)0)));
return V.Undef;
}), _par4777);
R.Getter(_cls4777, false, KG.k_x, R.Fn("get x", 0, (V th4789) => {
#line 315 "platform"
return R.Get(th4789, KG.k_clientX);
return V.Undef;
}));
R.Getter(_cls4777, false, KG.k_y, R.Fn("get y", 0, (V th4790) => {
#line 315 "platform"
return R.Get(th4790, KG.k_clientY);
return V.Undef;
}));
MouseEvent_80 = _cls4777;
}
#line 316 "platform"
{
V _par4791 = MouseEvent_80;
JsFunction _cls4791 = R.Class(R.Fn("PointerEvent", 2, (V th4792, V[] args4792) => {
V _t4793 = default, _t4794 = default, _t4795 = default, _t4796 = default, _t4797 = default, _t4798 = default;
V t_933 = default;
V o_934 = default;
t_933 = R.Arg(args4792, 0);
o_934 = R.Arg(args4792, 1);
#line 316 "platform"
R.SuperCall(_par4791, th4792, t_933, o_934);
#line 316 "platform"
o_934 = (R.T(_t4793 = o_934) ? _t4793 : ((V)JsObject.New()));
#line 316 "platform"
R.Set(th4792, KG.k_pointerId, (R.T(_t4794 = R.Get(o_934, KG.k_pointerId)) ? _t4794 : ((V)0)));
#line 316 "platform"
R.Set(th4792, KG.k_pointerType, (R.T(_t4795 = R.Get(o_934, KG.k_pointerType)) ? _t4795 : ((V)"mouse")));
#line 316 "platform"
R.Set(th4792, KG.k_isPrimary, (!(R.Get(o_934, KG.k_isPrimary)).IsUndef ? R.Get(o_934, KG.k_isPrimary) : V.True));
#line 316 "platform"
R.Set(th4792, KG.k_width, (R.T(_t4796 = R.Get(o_934, KG.k_width)) ? _t4796 : ((V)1)));
#line 316 "platform"
R.Set(th4792, KG.k_height, (R.T(_t4797 = R.Get(o_934, KG.k_height)) ? _t4797 : ((V)1)));
#line 316 "platform"
R.Set(th4792, KG.k_pressure, (R.T(_t4798 = R.Get(o_934, KG.k_pressure)) ? _t4798 : ((V)0)));
return V.Undef;
}), _par4791);
PointerEvent_81 = _cls4791;
}
#line 317 "platform"
{
V _par4799 = MouseEvent_80;
JsFunction _cls4799 = R.Class(R.Fn("WheelEvent", 2, (V th4800, V[] args4800) => {
V _t4801 = default, _t4802 = default, _t4803 = default;
V t_935 = default;
V o_936 = default;
t_935 = R.Arg(args4800, 0);
o_936 = R.Arg(args4800, 1);
#line 317 "platform"
R.SuperCall(_par4799, th4800, t_935, o_936);
#line 317 "platform"
o_936 = (R.T(_t4801 = o_936) ? _t4801 : ((V)JsObject.New()));
#line 317 "platform"
R.Set(th4800, KG.k_deltaX, (R.T(_t4802 = R.Get(o_936, KG.k_deltaX)) ? _t4802 : ((V)0)));
#line 317 "platform"
R.Set(th4800, KG.k_deltaY, (R.T(_t4803 = R.Get(o_936, KG.k_deltaY)) ? _t4803 : ((V)0)));
#line 317 "platform"
R.Set(th4800, KG.k_deltaMode, ((V)0));
return V.Undef;
}), _par4799);
WheelEvent_82 = _cls4799;
}
#line 318 "platform"
{
V _par4804 = UIEvent_79;
JsFunction _cls4804 = R.Class(R.Fn("KeyboardEvent", 2, (V th4805, V[] args4805) => {
V _t4806 = default, _t4807 = default, _t4808 = default, _t4809 = default;
V t_937 = default;
V o_938 = default;
t_937 = R.Arg(args4805, 0);
o_938 = R.Arg(args4805, 1);
#line 318 "platform"
R.SuperCall(_par4804, th4805, t_937, o_938);
#line 318 "platform"
o_938 = (R.T(_t4806 = o_938) ? _t4806 : ((V)JsObject.New()));
#line 318 "platform"
R.Set(th4805, KG.k_key, (R.T(_t4807 = R.Get(o_938, KG.k_key)) ? _t4807 : ((V)"")));
#line 318 "platform"
R.Set(th4805, KG.k_code, (R.T(_t4808 = R.Get(o_938, KG.k_code)) ? _t4808 : ((V)"")));
#line 318 "platform"
R.Set(th4805, KG.k_repeat, V.Bool(!!R.T(R.Get(o_938, KG.k_repeat))));
#line 318 "platform"
R.Set(th4805, KG.k_ctrlKey, V.Bool(!!R.T(R.Get(o_938, KG.k_ctrlKey))));
#line 318 "platform"
R.Set(th4805, KG.k_shiftKey, V.Bool(!!R.T(R.Get(o_938, KG.k_shiftKey))));
#line 318 "platform"
R.Set(th4805, KG.k_altKey, V.Bool(!!R.T(R.Get(o_938, KG.k_altKey))));
#line 318 "platform"
R.Set(th4805, KG.k_metaKey, V.Bool(!!R.T(R.Get(o_938, KG.k_metaKey))));
#line 318 "platform"
R.Set(th4805, KG.k_keyCode, (R.T(_t4809 = R.Get(o_938, KG.k_keyCode)) ? _t4809 : ((V)0)));
#line 318 "platform"
R.Set(th4805, KG.k_which, R.Get(th4805, KG.k_keyCode));
#line 318 "platform"
R.Set(th4805, KG.k_location, ((V)0));
#line 318 "platform"
R.Set(th4805, KG.k_isComposing, V.False);
return V.Undef;
}), _par4804);
KeyboardEvent_83 = _cls4804;
}
#line 319 "platform"
{
V _par4810 = V.Undef;
JsFunction _cls4810 = R.Class(R.Fn("Touch", 1, (V th4811, V[] args4811) => {
V o_939 = default;
o_939 = R.Arg(args4811, 0);
#line 319 "platform"
R.Set(th4811, KG.k_identifier, R.Get(o_939, KG.k_identifier));
#line 319 "platform"
R.Set(th4811, KG.k_target, R.Get(o_939, KG.k_target));
#line 319 "platform"
R.Set(th4811, KG.k_clientX, R.Get(o_939, KG.k_clientX));
#line 319 "platform"
R.Set(th4811, KG.k_clientY, R.Get(o_939, KG.k_clientY));
#line 319 "platform"
R.Set(th4811, KG.k_pageX, R.Get(o_939, KG.k_clientX));
#line 319 "platform"
R.Set(th4811, KG.k_pageY, R.Get(o_939, KG.k_clientY));
#line 319 "platform"
R.Set(th4811, KG.k_screenX, R.Get(o_939, KG.k_clientX));
#line 319 "platform"
R.Set(th4811, KG.k_screenY, R.Get(o_939, KG.k_clientY));
#line 319 "platform"
R.Set(th4811, KG.k_radiusX, ((V)1));
#line 319 "platform"
R.Set(th4811, KG.k_radiusY, ((V)1));
#line 319 "platform"
R.Set(th4811, KG.k_force, ((V)1));
return V.Undef;
}), _par4810);
Touch_84 = _cls4810;
}
#line 320 "platform"
{
V _par4812 = GL.c_Array.Get();
JsFunction _cls4812 = R.Class(R.Fn("TouchList", 0, (V th4812, V[] a4812) => { R.SuperCall(_par4812, th4812, a4812); return V.Undef; }), _par4812);
R.Method(_cls4812, false, KG.k_item, R.Fn("item", 1, (V th4813, V i_940) => {
V _t4814 = default;
#line 320 "platform"
return (R.T(_t4814 = R.GetI(th4813, i_940)) ? _t4814 : V.Null);
return V.Undef;
}));
TouchList_85 = _cls4812;
}
#line 321 "platform"
{
V _par4815 = UIEvent_79;
JsFunction _cls4815 = R.Class(R.Fn("TouchEvent", 2, (V th4816, V[] args4816) => {
V _t4817 = default, _t4818 = default, _t4819 = default, _t4820 = default;
V t_941 = default;
V o_942 = default;
t_941 = R.Arg(args4816, 0);
o_942 = R.Arg(args4816, 1);
#line 321 "platform"
R.SuperCall(_par4815, th4816, t_941, o_942);
#line 321 "platform"
o_942 = (R.T(_t4817 = o_942) ? _t4817 : ((V)JsObject.New()));
#line 321 "platform"
R.Set(th4816, KG.k_touches, (R.T(_t4818 = R.Get(o_942, KG.k_touches)) ? _t4818 : R.New(TouchList_85)));
#line 321 "platform"
R.Set(th4816, KG.k_targetTouches, (R.T(_t4819 = R.Get(o_942, KG.k_targetTouches)) ? _t4819 : R.New(TouchList_85)));
#line 321 "platform"
R.Set(th4816, KG.k_changedTouches, (R.T(_t4820 = R.Get(o_942, KG.k_changedTouches)) ? _t4820 : R.New(TouchList_85)));
#line 321 "platform"
R.Set(th4816, KG.k_ctrlKey, R.Set(th4816, KG.k_shiftKey, R.Set(th4816, KG.k_altKey, R.Set(th4816, KG.k_metaKey, V.False))));
return V.Undef;
}), _par4815);
TouchEvent_86 = _cls4815;
}
#line 322 "platform"
{
V _par4821 = UIEvent_79;
JsFunction _cls4821 = R.Class(R.Fn("FocusEvent", 2, (V th4822, V[] args4822) => {
V _t4823 = default, _t4824 = default;
V t_943 = default;
V o_944 = default;
t_943 = R.Arg(args4822, 0);
o_944 = R.Arg(args4822, 1);
#line 322 "platform"
R.SuperCall(_par4821, th4822, t_943, o_944);
#line 322 "platform"
R.Set(th4822, KG.k_relatedTarget, (R.T(_t4823 = (R.T(_t4824 = o_944) ? R.Get(o_944, KG.k_relatedTarget) : _t4824)) ? _t4823 : V.Null));
return V.Undef;
}), _par4821);
FocusEvent_87 = _cls4821;
}
#line 323 "platform"
{
V _par4825 = UIEvent_79;
JsFunction _cls4825 = R.Class(R.Fn("InputEvent", 2, (V th4826, V[] args4826) => {
V _t4827 = default, _t4828 = default, _t4829 = default;
V t_945 = default;
V o_946 = default;
t_945 = R.Arg(args4826, 0);
o_946 = R.Arg(args4826, 1);
#line 323 "platform"
R.SuperCall(_par4825, th4826, t_945, o_946);
#line 323 "platform"
o_946 = (R.T(_t4827 = o_946) ? _t4827 : ((V)JsObject.New()));
#line 323 "platform"
R.Set(th4826, KG.k_data, (R.T(_t4828 = R.Get(o_946, KG.k_data)) ? _t4828 : V.Null));
#line 323 "platform"
R.Set(th4826, KG.k_inputType, (R.T(_t4829 = R.Get(o_946, KG.k_inputType)) ? _t4829 : ((V)"")));
return V.Undef;
}), _par4825);
InputEvent_88 = _cls4825;
}
#line 324 "platform"
{
V _par4830 = Event_78;
JsFunction _cls4830 = R.Class(R.Fn("CustomEvent", 2, (V th4831, V[] args4831) => {
V t_947 = default;
V o_948 = default;
t_947 = R.Arg(args4831, 0);
o_948 = R.Arg(args4831, 1);
#line 324 "platform"
R.SuperCall(_par4830, th4831, t_947, o_948);
#line 324 "platform"
R.Set(th4831, KG.k_detail, ((R.T(o_948) && !(R.Get(o_948, KG.k_detail)).IsUndef) ? R.Get(o_948, KG.k_detail) : V.Null));
return V.Undef;
}), _par4830);
CustomEvent_89 = _cls4830;
}
#line 325 "platform"
{
V _par4832 = Event_78;
JsFunction _cls4832 = R.Class(R.Fn("ErrorEvent", 2, (V th4833, V[] args4833) => {
V _t4834 = default, _t4835 = default, _t4836 = default;
V t_949 = default;
V o_950 = default;
t_949 = R.Arg(args4833, 0);
o_950 = R.Arg(args4833, 1);
#line 325 "platform"
R.SuperCall(_par4832, th4833, t_949, o_950);
#line 325 "platform"
o_950 = (R.T(_t4834 = o_950) ? _t4834 : ((V)JsObject.New()));
#line 325 "platform"
R.Set(th4833, KG.k_message, (R.T(_t4835 = R.Get(o_950, KG.k_message)) ? _t4835 : ((V)"")));
#line 325 "platform"
R.Set(th4833, KG.k_error, (R.T(_t4836 = R.Get(o_950, KG.k_error)) ? _t4836 : V.Null));
return V.Undef;
}), _par4832);
ErrorEvent_90 = _cls4832;
}
#line 326 "platform"
{
V _par4837 = Event_78;
JsFunction _cls4837 = R.Class(R.Fn("MessageEvent", 2, (V th4838, V[] args4838) => {
V _t4839 = default;
V t_951 = default;
V o_952 = default;
t_951 = R.Arg(args4838, 0);
o_952 = R.Arg(args4838, 1);
#line 326 "platform"
R.SuperCall(_par4837, th4838, t_951, o_952);
#line 326 "platform"
o_952 = (R.T(_t4839 = o_952) ? _t4839 : ((V)JsObject.New()));
#line 326 "platform"
R.Set(th4838, KG.k_data, R.Get(o_952, KG.k_data));
return V.Undef;
}), _par4837);
MessageEvent_91 = _cls4837;
}
#line 327 "platform"
{
V _par4840 = Event_78;
JsFunction _cls4840 = R.Class(R.Fn("CloseEvent", 2, (V th4841, V[] args4841) => {
V _t4842 = default, _t4843 = default, _t4844 = default;
V t_953 = default;
V o_954 = default;
t_953 = R.Arg(args4841, 0);
o_954 = R.Arg(args4841, 1);
#line 327 "platform"
R.SuperCall(_par4840, th4841, t_953, o_954);
#line 327 "platform"
o_954 = (R.T(_t4842 = o_954) ? _t4842 : ((V)JsObject.New()));
#line 327 "platform"
R.Set(th4841, KG.k_code, (R.T(_t4843 = R.Get(o_954, KG.k_code)) ? _t4843 : ((V)1000)));
#line 327 "platform"
R.Set(th4841, KG.k_reason, (R.T(_t4844 = R.Get(o_954, KG.k_reason)) ? _t4844 : ((V)"")));
#line 327 "platform"
R.Set(th4841, KG.k_wasClean, V.Bool(!!R.T(R.Get(o_954, KG.k_wasClean))));
return V.Undef;
}), _par4840);
CloseEvent_92 = _cls4840;
}
#line 328 "platform"
{
V _par4845 = V.Undef;
JsFunction _cls4845 = R.Class(R.Fn("EventTarget", 0, (V th4845, V[] a4845) => V.Undef), _par4845);
R.Method(_cls4845, false, KG.k_addEventListener, R.Fn("addEventListener", 3, (V th4846, V t_955, V fn_956, V o_957) => {
V _t4847 = default, _t4848 = default;
V cap_958 = default;
V L_959 = default;
V a_960 = default;
#line 329 "platform"
if (!R.T(fn_956))
{
#line 329 "platform"
return V.Undef;
}
#line 329 "platform"
cap_958 = (R.SEq(((V)R.TypeOf(o_957)), ((V)"boolean")) ? o_957 : V.Bool(!!(R.T(o_957) && R.T(R.Get(o_957, KG.k_capture)))));
#line 329 "platform"
L_959 = (R.T(_t4847 = R.Get(th4846, KG.k__ls)) ? _t4847 : R.Set(th4846, KG.k__ls, ((V)JsObject.New())));
#line 329 "platform"
a_960 = (R.T(_t4848 = R.GetI(L_959, t_955)) ? _t4848 : R.SetI(L_959, t_955, ((V)R.Arr())));
#line 329 "platform"
{
foreach (V _it4849 in R.Iter(a_960))
{
V e_961 = default;
e_961 = _it4849;
{
#line 329 "platform"
if ((R.SEq(R.Get(e_961, KG.k_fn), fn_956) && R.SEq(R.Get(e_961, KG.k_cap), cap_958)))
{
#line 329 "platform"
return V.Undef;
}
}
}
}
#line 329 "platform"
R.CallM(a_960, KG.k_push, ((V)JsObject.New().P(KG.k_fn, fn_956).P(KG.k_cap, cap_958).P(KG.k_once, V.Bool(!!(R.T(o_957) && R.T(R.Get(o_957, KG.k_once))))).P(KG.k_passive, V.Bool(!!(R.T(o_957) && R.T(R.Get(o_957, KG.k_passive)))))));
return V.Undef;
}));
R.Method(_cls4845, false, KG.k_removeEventListener, R.Fn("removeEventListener", 3, (V th4850, V t_962, V fn_963, V o_964) => {
V _t4851 = default;
V cap_965 = default;
V a_966 = default;
V i_967 = default;
#line 330 "platform"
cap_965 = (R.SEq(((V)R.TypeOf(o_964)), ((V)"boolean")) ? o_964 : V.Bool(!!(R.T(o_964) && R.T(R.Get(o_964, KG.k_capture)))));
#line 330 "platform"
a_966 = (R.T(_t4851 = R.Get(th4850, KG.k__ls)) ? R.GetI(R.Get(th4850, KG.k__ls), t_962) : _t4851);
#line 330 "platform"
if (!R.T(a_966))
{
#line 330 "platform"
return V.Undef;
}
#line 330 "platform"
i_967 = R.CallM(a_966, KG.k_findIndex, ((V)R.Fn("", 1, (V _ath4852, V e_968) => {
V _t4853 = default;
return (R.T(_t4853 = V.Bool(R.SEq(R.Get(e_968, KG.k_fn), fn_963))) ? V.Bool(R.SEq(R.Get(e_968, KG.k_cap), cap_965)) : _t4853);
})));
#line 330 "platform"
if (R.Ge(i_967, ((V)0)))
{
#line 330 "platform"
R.CallM(a_966, KG.k_splice, i_967, ((V)1));
}
return V.Undef;
}));
R.Method(_cls4845, false, KG.k__fire, R.Fn("_fire", 2, (V th4854, V ev_969, V phaseCap_970) => {
V _t4855 = default;
V a_971 = default;
#line 331 "platform"
a_971 = (R.T(_t4855 = R.Get(th4854, KG.k__ls)) ? R.GetI(R.Get(th4854, KG.k__ls), R.Get(ev_969, KG.k_type)) : _t4855);
#line 331 "platform"
R.Set(ev_969, KG.k_currentTarget, th4854);
#line 332 "platform"
if ((R.T(a_971) && R.T(R.Get(a_971, KG.k_length))))
{
#line 332 "platform"
{
foreach (V _it4856 in R.Iter(R.CallM(a_971, KG.k_slice)))
{
V e_972 = default;
e_972 = _it4856;
{
#line 332 "platform"
if (R.T(R.Get(ev_969, KG.k__stopImm)))
{
#line 332 "platform"
break;
}
#line 332 "platform"
if ((R.SEq(R.Get(ev_969, KG.k_eventPhase), ((V)1)) && !R.T(R.Get(e_972, KG.k_cap))))
{
#line 332 "platform"
continue;
}
#line 332 "platform"
if ((R.SEq(R.Get(ev_969, KG.k_eventPhase), ((V)3)) && R.T(R.Get(e_972, KG.k_cap))))
{
#line 332 "platform"
continue;
}
#line 332 "platform"
if (R.T(R.Get(e_972, KG.k_once)))
{
#line 332 "platform"
R.CallM(th4854, KG.k_removeEventListener, R.Get(ev_969, KG.k_type), R.Get(e_972, KG.k_fn), R.Get(e_972, KG.k_cap));
}
#line 332 "platform"
R.Set(ev_969, KG.k__passive, R.Get(e_972, KG.k_passive));
#line 332 "platform"
R.Call(__call_94, V.Undef, R.Get(e_972, KG.k_fn), th4854, ev_969);
#line 332 "platform"
R.Set(ev_969, KG.k__passive, V.False);
}
}
}
}
#line 333 "platform"
if ((R.SNe(R.Get(ev_969, KG.k_eventPhase), ((V)1)) && !R.T(R.Get(ev_969, KG.k__stopImm))))
{
V h_973 = default;
#line 333 "platform"
h_973 = R.GetI(th4854, R.Add(((V)"on"), R.Get(ev_969, KG.k_type)));
#line 333 "platform"
if ((R.SEq(((V)R.TypeOf(h_973)), ((V)"function")) && !R.T(R.Get(th4854, KG.k__onSkip))))
{
V r_974 = default;
#line 333 "platform"
r_974 = R.Call(__call_94, V.Undef, h_973, th4854, ev_969);
#line 333 "platform"
if (R.SEq(r_974, V.False))
{
#line 333 "platform"
R.CallM(ev_969, KG.k_preventDefault);
}
}
}
return V.Undef;
}));
R.Method(_cls4845, false, KG.k_dispatchEvent, R.Fn("dispatchEvent", 1, (V th4857, V ev_975) => {
V _t4858 = default, _t4859 = default;
V path_976 = default;
V n_977 = default;
#line 334 "platform"
R.Set(ev_975, KG.k_target, th4857);
#line 334 "platform"
path_976 = ((V)R.Arr());
#line 334 "platform"
n_977 = (R.T(_t4858 = R.Get(th4857, KG.k_parentNode)) ? _t4858 : (R.SEq(th4857, document_385) ? window_2 : V.Null));
#line 334 "platform"
while (R.T(n_977))
{
#line 334 "platform"
R.CallM(path_976, KG.k_push, n_977);
#line 334 "platform"
n_977 = (R.T(_t4859 = R.Get(n_977, KG.k_parentNode)) ? _t4859 : (R.SEq(n_977, document_385) ? window_2 : V.Null));
}
#line 335 "platform"
R.Set(ev_975, KG.k_eventPhase, ((V)1));
#line 335 "platform"
{
V i_978 = default;
i_978 = R.Sub(R.Get(path_976, KG.k_length), ((V)1));
for (; (R.Ge(i_978, ((V)0)) && !R.T(R.Get(ev_975, KG.k__stop))); R.PostInc(ref i_978, -1))
{
#line 335 "platform"
R.CallM(R.GetI(path_976, i_978), KG.k__fire, ev_975);
}
}
#line 336 "platform"
if (!R.T(R.Get(ev_975, KG.k__stop)))
{
#line 336 "platform"
R.Set(ev_975, KG.k_eventPhase, ((V)2));
#line 336 "platform"
R.CallM(th4857, KG.k__fire2, ev_975);
}
#line 337 "platform"
if (R.T(R.Get(ev_975, KG.k_bubbles)))
{
#line 337 "platform"
R.Set(ev_975, KG.k_eventPhase, ((V)3));
#line 337 "platform"
{
V i_979 = default;
i_979 = ((V)0);
for (; (R.Lt(i_979, R.Get(path_976, KG.k_length)) && !R.T(R.Get(ev_975, KG.k__stop))); R.PostInc(ref i_979, 1))
{
#line 337 "platform"
R.CallM(R.GetI(path_976, i_979), KG.k__fire, ev_975);
}
}
}
#line 338 "platform"
R.Set(ev_975, KG.k_eventPhase, ((V)0));
#line 338 "platform"
R.Set(ev_975, KG.k_currentTarget, V.Null);
#line 338 "platform"
return V.Bool(!R.T(R.Get(ev_975, KG.k_defaultPrevented)));
return V.Undef;
}));
R.Method(_cls4845, false, KG.k__fire2, R.Fn("_fire2", 1, (V th4860, V ev_980) => {
V _t4861 = default;
V a_981 = default;
#line 339 "platform"
a_981 = (R.T(_t4861 = R.Get(th4860, KG.k__ls)) ? R.GetI(R.Get(th4860, KG.k__ls), R.Get(ev_980, KG.k_type)) : _t4861);
#line 339 "platform"
R.Set(ev_980, KG.k_currentTarget, th4860);
#line 339 "platform"
if (R.T(a_981))
{
#line 339 "platform"
{
foreach (V _it4862 in R.Iter(R.CallM(a_981, KG.k_slice)))
{
V e_982 = default;
e_982 = _it4862;
{
#line 339 "platform"
if (R.T(R.Get(ev_980, KG.k__stopImm)))
{
#line 339 "platform"
break;
}
#line 339 "platform"
if (R.T(R.Get(e_982, KG.k_once)))
{
#line 339 "platform"
R.CallM(th4860, KG.k_removeEventListener, R.Get(ev_980, KG.k_type), R.Get(e_982, KG.k_fn), R.Get(e_982, KG.k_cap));
}
#line 339 "platform"
R.Set(ev_980, KG.k__passive, R.Get(e_982, KG.k_passive));
#line 339 "platform"
R.Call(__call_94, V.Undef, R.Get(e_982, KG.k_fn), th4860, ev_980);
#line 339 "platform"
R.Set(ev_980, KG.k__passive, V.False);
}
}
}
}
#line 340 "platform"
if (!R.T(R.Get(ev_980, KG.k__stopImm)))
{
V h_983 = default;
#line 340 "platform"
h_983 = R.GetI(th4860, R.Add(((V)"on"), R.Get(ev_980, KG.k_type)));
#line 340 "platform"
if (R.SEq(((V)R.TypeOf(h_983)), ((V)"function")))
{
V r_984 = default;
#line 340 "platform"
r_984 = R.Call(__call_94, V.Undef, h_983, th4860, ev_980);
#line 340 "platform"
if (R.SEq(r_984, V.False))
{
#line 340 "platform"
R.CallM(ev_980, KG.k_preventDefault);
}
}
}
return V.Undef;
}));
EventTarget_93 = _cls4845;
}
#line 342 "platform"
#line 343 "platform"
#line 345 "platform"
__VOID_96 = R.New(GL.c_Set.Get(), ((V)R.Arr(((V)"area"), ((V)"base"), ((V)"br"), ((V)"col"), ((V)"embed"), ((V)"hr"), ((V)"img"), ((V)"input"), ((V)"link"), ((V)"meta"), ((V)"param"), ((V)"source"), ((V)"track"), ((V)"wbr"))));
#line 346 "platform"
{
V _par4863 = EventTarget_93;
JsFunction _cls4863 = R.Class(R.Fn("Node", 0, (V th4864, V[] args4864) => {
V _t4865 = default;
#line 347 "platform"
R.SuperCall(_par4863, th4864);
#line 347 "platform"
R.Set(th4864, KG.k_parentNode, V.Null);
#line 347 "platform"
R.Set(th4864, KG.k_childNodes, ((V)R.Arr()));
#line 347 "platform"
R.Set(th4864, KG.k_ownerDocument, (R.T(_t4865 = R.Get(GL.c_globalThis.Get(), KG.k_document)) ? _t4865 : V.Null));
return V.Undef;
}), _par4863);
R.Getter(_cls4863, false, KG.k_parentElement, R.Fn("get parentElement", 0, (V th4866) => {
V p_992 = default;
#line 348 "platform"
p_992 = R.Get(th4866, KG.k_parentNode);
#line 348 "platform"
return ((R.T(p_992) && R.SEq(R.Get(p_992, KG.k_nodeType), ((V)1))) ? p_992 : V.Null);
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_firstChild, R.Fn("get firstChild", 0, (V th4867) => {
V _t4868 = default;
#line 349 "platform"
return (R.T(_t4868 = R.GetI(R.Get(th4867, KG.k_childNodes), ((V)0))) ? _t4868 : V.Null);
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_lastChild, R.Fn("get lastChild", 0, (V th4869) => {
V _t4870 = default;
#line 349 "platform"
return (R.T(_t4870 = R.GetI(R.Get(th4869, KG.k_childNodes), R.Sub(R.Get(R.Get(th4869, KG.k_childNodes), KG.k_length), ((V)1)))) ? _t4870 : V.Null);
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_nextSibling, R.Fn("get nextSibling", 0, (V th4871) => {
V _t4872 = default;
V p_993 = default;
V i_994 = default;
#line 350 "platform"
p_993 = R.Get(th4871, KG.k_parentNode);
#line 350 "platform"
if (!R.T(p_993))
{
#line 350 "platform"
return V.Null;
}
#line 350 "platform"
i_994 = R.CallM(R.Get(p_993, KG.k_childNodes), KG.k_indexOf, th4871);
#line 350 "platform"
return (R.T(_t4872 = R.GetI(R.Get(p_993, KG.k_childNodes), R.Add(i_994, ((V)1)))) ? _t4872 : V.Null);
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_previousSibling, R.Fn("get previousSibling", 0, (V th4873) => {
V p_995 = default;
V i_996 = default;
#line 351 "platform"
p_995 = R.Get(th4873, KG.k_parentNode);
#line 351 "platform"
if (!R.T(p_995))
{
#line 351 "platform"
return V.Null;
}
#line 351 "platform"
i_996 = R.CallM(R.Get(p_995, KG.k_childNodes), KG.k_indexOf, th4873);
#line 351 "platform"
return (R.Gt(i_996, ((V)0)) ? R.GetI(R.Get(p_995, KG.k_childNodes), R.Sub(i_996, ((V)1))) : V.Null);
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_isConnected, R.Fn("get isConnected", 0, (V th4874) => {
V n_997 = default;
#line 352 "platform"
n_997 = th4874;
#line 352 "platform"
while (R.T(n_997))
{
#line 352 "platform"
if (R.SEq(n_997, document_385))
{
#line 352 "platform"
return V.True;
}
#line 352 "platform"
n_997 = R.Get(n_997, KG.k_parentNode);
}
#line 352 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_hasChildNodes, R.Fn("hasChildNodes", 0, (V th4875) => {
#line 353 "platform"
return V.Bool(R.Gt(R.Get(R.Get(th4875, KG.k_childNodes), KG.k_length), ((V)0)));
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_contains, R.Fn("contains", 1, (V th4876, V o_998) => {
#line 354 "platform"
while (R.T(o_998))
{
#line 354 "platform"
if (R.SEq(o_998, th4876))
{
#line 354 "platform"
return V.True;
}
#line 354 "platform"
o_998 = R.Get(o_998, KG.k_parentNode);
}
#line 354 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_getRootNode, R.Fn("getRootNode", 0, (V th4877) => {
V n_999 = default;
#line 355 "platform"
n_999 = th4877;
#line 355 "platform"
while (R.T(R.Get(n_999, KG.k_parentNode)))
{
#line 355 "platform"
n_999 = R.Get(n_999, KG.k_parentNode);
}
#line 355 "platform"
return n_999;
return V.Undef;
}));
R.Method(_cls4863, false, KG.k__adopt, R.Fn("_adopt", 1, (V th4878, V n_1000) => {
#line 356 "platform"
if (R.SEq(R.Get(n_1000, KG.k_nodeType), ((V)11)))
{
V k_1001 = default;
#line 356 "platform"
k_1001 = R.CallM(R.Get(n_1000, KG.k_childNodes), KG.k_slice);
#line 356 "platform"
{
foreach (V _it4879 in R.Iter(k_1001))
{
V c_1002 = default;
c_1002 = _it4879;
{
#line 356 "platform"
R.Set(c_1002, KG.k_parentNode, V.Null);
}
}
}
#line 356 "platform"
R.Set(R.Get(n_1000, KG.k_childNodes), KG.k_length, ((V)0));
#line 356 "platform"
return k_1001;
}
#line 356 "platform"
if (R.T(R.CallM(n_1000, KG.k_contains, th4878)))
{
#line 356 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"HierarchyRequestError"), ((V)"HierarchyRequestError")));
}
#line 356 "platform"
if (R.T(R.Get(n_1000, KG.k_parentNode)))
{
#line 356 "platform"
R.CallM(R.Get(n_1000, KG.k_parentNode), KG.k_removeChild, n_1000);
}
#line 356 "platform"
return ((V)R.Arr(n_1000));
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_appendChild, R.Fn("appendChild", 1, (V th4880, V n_1003) => {
V ks_1004 = default;
#line 357 "platform"
ks_1004 = R.CallM(th4880, KG.k__adopt, n_1003);
#line 357 "platform"
{
foreach (V _it4881 in R.Iter(ks_1004))
{
V k_1005 = default;
k_1005 = _it4881;
{
#line 357 "platform"
R.Set(k_1005, KG.k_parentNode, th4880);
#line 357 "platform"
R.CallM(R.Get(th4880, KG.k_childNodes), KG.k_push, k_1005);
#line 357 "platform"
if (R.T(R.Get(k_1005, KG.k__inserted))) {
R.CallM(k_1005, KG.k__inserted);
}
}
}
}
#line 357 "platform"
R.Call(__touchDom_76, V.Undef);
#line 357 "platform"
return n_1003;
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_insertBefore, R.Fn("insertBefore", 2, (V th4882, V n_1006, V ref_1007) => {
V ks_1008 = default;
V i_1009 = default;
#line 358 "platform"
if (!R.T(ref_1007))
{
#line 358 "platform"
return R.CallM(th4882, KG.k_appendChild, n_1006);
}
#line 358 "platform"
if (R.SNe(R.Get(ref_1007, KG.k_parentNode), th4882))
{
#line 358 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"NotFoundError"), ((V)"NotFoundError")));
}
#line 358 "platform"
ks_1008 = R.CallM(th4882, KG.k__adopt, n_1006);
#line 358 "platform"
i_1009 = R.CallM(R.Get(th4882, KG.k_childNodes), KG.k_indexOf, ref_1007);
#line 358 "platform"
{
foreach (V _it4883 in R.Iter(ks_1008))
{
V k_1010 = default;
k_1010 = _it4883;
{
#line 358 "platform"
R.Set(k_1010, KG.k_parentNode, th4882);
#line 358 "platform"
R.CallM(R.Get(th4882, KG.k_childNodes), KG.k_splice, R.PostInc(ref i_1009, 1), ((V)0), k_1010);
#line 358 "platform"
if (R.T(R.Get(k_1010, KG.k__inserted))) {
R.CallM(k_1010, KG.k__inserted);
}
}
}
}
#line 358 "platform"
R.Call(__touchDom_76, V.Undef);
#line 358 "platform"
return n_1006;
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_removeChild, R.Fn("removeChild", 1, (V th4884, V n_1011) => {
V i_1012 = default;
#line 359 "platform"
i_1012 = R.CallM(R.Get(th4884, KG.k_childNodes), KG.k_indexOf, n_1011);
#line 359 "platform"
if (R.Lt(i_1012, ((V)0)))
{
#line 359 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"Failed to execute 'removeChild' on 'Node': The node to be removed is not a child of this node."), ((V)"NotFoundError")));
}
#line 359 "platform"
R.CallM(R.Get(th4884, KG.k_childNodes), KG.k_splice, i_1012, ((V)1));
#line 359 "platform"
R.Set(n_1011, KG.k_parentNode, V.Null);
#line 359 "platform"
if (R.T(R.Get(n_1011, KG.k__removed))) {
R.CallM(n_1011, KG.k__removed);
}
#line 359 "platform"
R.Call(__touchDom_76, V.Undef);
#line 359 "platform"
return n_1011;
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_replaceChild, R.Fn("replaceChild", 2, (V th4885, V n_1013, V old_1014) => {
#line 360 "platform"
R.CallM(th4885, KG.k_insertBefore, n_1013, old_1014);
#line 360 "platform"
R.CallM(th4885, KG.k_removeChild, old_1014);
#line 360 "platform"
return old_1014;
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_cloneNode, R.Fn("cloneNode", 1, (V th4886, V deep_1015) => {
V c_1016 = default;
#line 361 "platform"
c_1016 = R.CallM(th4886, KG.k__clone);
#line 361 "platform"
if (R.T(deep_1015))
{
#line 361 "platform"
{
foreach (V _it4887 in R.Iter(R.Get(th4886, KG.k_childNodes)))
{
V k_1017 = default;
k_1017 = _it4887;
{
#line 361 "platform"
R.CallM(c_1016, KG.k_appendChild, R.CallM(k_1017, KG.k_cloneNode, V.True));
}
}
}
}
#line 361 "platform"
return c_1016;
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_textContent, R.Fn("get textContent", 0, (V th4888) => {
V s_1018 = default;
#line 362 "platform"
s_1018 = ((V)"");
#line 362 "platform"
{
foreach (V _it4889 in R.Iter(R.Get(th4888, KG.k_childNodes)))
{
V c_1019 = default;
c_1019 = _it4889;
{
#line 362 "platform"
if (R.SEq(R.Get(c_1019, KG.k_nodeType), ((V)3)))
{
#line 362 "platform"
s_1018 = R.Add(s_1018, R.Get(c_1019, KG.k_data));
}
else
{
#line 362 "platform"
if ((R.SEq(R.Get(c_1019, KG.k_nodeType), ((V)1)) || R.SEq(R.Get(c_1019, KG.k_nodeType), ((V)11))))
{
#line 362 "platform"
s_1018 = R.Add(s_1018, R.Get(c_1019, KG.k_textContent));
}
}
}
}
}
#line 362 "platform"
return s_1018;
return V.Undef;
}));
R.Setter(_cls4863, false, KG.k_textContent, R.Fn("set textContent", 1, (V th4890, V v_1020) => {
#line 363 "platform"
{
foreach (V _it4891 in R.Iter(R.Get(th4890, KG.k_childNodes)))
{
V c_1021 = default;
c_1021 = _it4891;
{
#line 363 "platform"
R.Set(c_1021, KG.k_parentNode, V.Null);
#line 363 "platform"
if (R.T(R.Get(c_1021, KG.k__removed))) {
R.CallM(c_1021, KG.k__removed);
}
}
}
}
#line 363 "platform"
R.Set(th4890, KG.k_childNodes, ((V)R.Arr()));
#line 363 "platform"
v_1020 = ((v_1020).IsNullish ? ((V)"") : R.Call(GL.c_String.Get(), V.Undef, v_1020));
#line 363 "platform"
if (R.SNe(v_1020, ((V)"")))
{
V t_1022 = default;
#line 363 "platform"
t_1022 = R.New(Text_100, v_1020);
#line 363 "platform"
R.Set(t_1022, KG.k_parentNode, th4890);
#line 363 "platform"
R.CallM(R.Get(th4890, KG.k_childNodes), KG.k_push, t_1022);
}
#line 363 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_nodeValue, R.Fn("get nodeValue", 0, (V th4892) => {
#line 364 "platform"
return V.Null;
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_remove, R.Fn("remove", 0, (V th4893) => {
#line 365 "platform"
if (R.T(R.Get(th4893, KG.k_parentNode)))
{
#line 365 "platform"
R.CallM(R.Get(th4893, KG.k_parentNode), KG.k_removeChild, th4893);
}
return V.Undef;
}));
R.Method(_cls4863, false, KG.k__nodes, R.Fn("_nodes", 1, (V th4894, V args_1023) => {
#line 366 "platform"
return R.CallM(args_1023, KG.k_map, ((V)R.Fn("", 1, (V _ath4895, V a_1024) => {
return (R.SEq(((V)R.TypeOf(a_1024)), ((V)"string")) ? R.New(Text_100, a_1024) : a_1024);
})));
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_before, R.Fn("before", 0, (V th4896, V[] args4896) => {
V a_1025 = default;
V p_1026 = default;
a_1025 = R.Rest(args4896, 0);
#line 367 "platform"
p_1026 = R.Get(th4896, KG.k_parentNode);
#line 367 "platform"
if (!R.T(p_1026))
{
#line 367 "platform"
return V.Undef;
}
#line 367 "platform"
{
foreach (V _it4897 in R.Iter(R.CallM(th4896, KG.k__nodes, a_1025)))
{
V n_1027 = default;
n_1027 = _it4897;
{
#line 367 "platform"
R.CallM(p_1026, KG.k_insertBefore, n_1027, th4896);
}
}
}
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_after, R.Fn("after", 0, (V th4898, V[] args4898) => {
V a_1028 = default;
V p_1029 = default;
V ref_1030 = default;
a_1028 = R.Rest(args4898, 0);
#line 368 "platform"
p_1029 = R.Get(th4898, KG.k_parentNode);
#line 368 "platform"
if (!R.T(p_1029))
{
#line 368 "platform"
return V.Undef;
}
#line 368 "platform"
ref_1030 = R.Get(th4898, KG.k_nextSibling);
#line 368 "platform"
{
foreach (V _it4899 in R.Iter(R.CallM(th4898, KG.k__nodes, a_1028)))
{
V n_1031 = default;
n_1031 = _it4899;
{
#line 368 "platform"
R.CallM(p_1029, KG.k_insertBefore, n_1031, ref_1030);
}
}
}
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_replaceWith, R.Fn("replaceWith", 0, (V th4900, V[] args4900) => {
V a_1032 = default;
V p_1033 = default;
V ref_1034 = default;
a_1032 = R.Rest(args4900, 0);
#line 369 "platform"
p_1033 = R.Get(th4900, KG.k_parentNode);
#line 369 "platform"
if (!R.T(p_1033))
{
#line 369 "platform"
return V.Undef;
}
#line 369 "platform"
ref_1034 = R.Get(th4900, KG.k_nextSibling);
#line 369 "platform"
R.CallM(p_1033, KG.k_removeChild, th4900);
#line 369 "platform"
{
foreach (V _it4901 in R.Iter(R.CallM(th4900, KG.k__nodes, a_1032)))
{
V n_1035 = default;
n_1035 = _it4901;
{
#line 369 "platform"
R.CallM(p_1033, KG.k_insertBefore, n_1035, ref_1034);
}
}
}
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_append, R.Fn("append", 0, (V th4902, V[] args4902) => {
V a_1036 = default;
a_1036 = R.Rest(args4902, 0);
#line 370 "platform"
{
foreach (V _it4903 in R.Iter(R.CallM(th4902, KG.k__nodes, a_1036)))
{
V n_1037 = default;
n_1037 = _it4903;
{
#line 370 "platform"
R.CallM(th4902, KG.k_appendChild, n_1037);
}
}
}
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_prepend, R.Fn("prepend", 0, (V th4904, V[] args4904) => {
V a_1038 = default;
V f_1039 = default;
a_1038 = R.Rest(args4904, 0);
#line 371 "platform"
f_1039 = R.Get(th4904, KG.k_firstChild);
#line 371 "platform"
{
foreach (V _it4905 in R.Iter(R.CallM(th4904, KG.k__nodes, a_1038)))
{
V n_1040 = default;
n_1040 = _it4905;
{
#line 371 "platform"
R.CallM(th4904, KG.k_insertBefore, n_1040, f_1039);
}
}
}
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_replaceChildren, R.Fn("replaceChildren", 0, (V th4906, V[] args4906) => {
V a_1041 = default;
a_1041 = R.Rest(args4906, 0);
#line 372 "platform"
{
foreach (V _it4907 in R.Iter(R.CallM(R.Get(th4906, KG.k_childNodes), KG.k_slice)))
{
V c_1042 = default;
c_1042 = _it4907;
{
#line 372 "platform"
R.CallM(th4906, KG.k_removeChild, c_1042);
}
}
}
#line 372 "platform"
R.CallMA(th4906, KG.k_append, R.ArgsSpread(R.Sp(a_1041)));
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_children, R.Fn("get children", 0, (V th4908) => {
#line 373 "platform"
return R.CallM(R.Get(th4908, KG.k_childNodes), KG.k_filter, ((V)R.Fn("", 1, (V _ath4909, V c_1043) => {
return V.Bool(R.SEq(R.Get(c_1043, KG.k_nodeType), ((V)1)));
})));
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_childElementCount, R.Fn("get childElementCount", 0, (V th4910) => {
#line 374 "platform"
return R.Get(R.Get(th4910, KG.k_children), KG.k_length);
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_firstElementChild, R.Fn("get firstElementChild", 0, (V th4911) => {
V _t4912 = default;
#line 375 "platform"
return (R.T(_t4912 = R.CallM(R.Get(th4911, KG.k_childNodes), KG.k_find, ((V)R.Fn("", 1, (V _ath4913, V c_1044) => {
return V.Bool(R.SEq(R.Get(c_1044, KG.k_nodeType), ((V)1)));
})))) ? _t4912 : V.Null);
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_lastElementChild, R.Fn("get lastElementChild", 0, (V th4914) => {
#line 376 "platform"
{
V i_1045 = default;
i_1045 = R.Sub(R.Get(R.Get(th4914, KG.k_childNodes), KG.k_length), ((V)1));
for (; R.Ge(i_1045, ((V)0)); R.PostInc(ref i_1045, -1))
{
#line 376 "platform"
if (R.SEq(R.Get(R.GetI(R.Get(th4914, KG.k_childNodes), i_1045), KG.k_nodeType), ((V)1)))
{
#line 376 "platform"
return R.GetI(R.Get(th4914, KG.k_childNodes), i_1045);
}
}
}
#line 376 "platform"
return V.Null;
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_nextElementSibling, R.Fn("get nextElementSibling", 0, (V th4915) => {
V n_1046 = default;
#line 377 "platform"
n_1046 = R.Get(th4915, KG.k_nextSibling);
#line 377 "platform"
while ((R.T(n_1046) && R.SNe(R.Get(n_1046, KG.k_nodeType), ((V)1))))
{
#line 377 "platform"
n_1046 = R.Get(n_1046, KG.k_nextSibling);
}
#line 377 "platform"
return n_1046;
return V.Undef;
}));
R.Getter(_cls4863, false, KG.k_previousElementSibling, R.Fn("get previousElementSibling", 0, (V th4916) => {
V n_1047 = default;
#line 378 "platform"
n_1047 = R.Get(th4916, KG.k_previousSibling);
#line 378 "platform"
while ((R.T(n_1047) && R.SNe(R.Get(n_1047, KG.k_nodeType), ((V)1))))
{
#line 378 "platform"
n_1047 = R.Get(n_1047, KG.k_previousSibling);
}
#line 378 "platform"
return n_1047;
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_querySelector, R.Fn("querySelector", 1, (V th4917, V s_1048) => {
V sel_1049 = default;
V r_1050 = default;
#line 379 "platform"
sel_1049 = R.Call(__selCompile_132, V.Undef, s_1048);
#line 379 "platform"
r_1050 = V.Null;
#line 379 "platform"
R.Call(__walk_98, V.Undef, th4917, ((V)R.Fn("", 1, (V _ath4918, V e_1051) => {
#line 379 "platform"
if (R.T(R.Call(__selMatch_138, V.Undef, sel_1049, e_1051, th4917)))
{
#line 379 "platform"
r_1050 = e_1051;
#line 379 "platform"
return V.True;
}
return V.Undef;
})));
#line 379 "platform"
return r_1050;
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_querySelectorAll, R.Fn("querySelectorAll", 1, (V th4919, V s_1052) => {
V sel_1053 = default;
V r_1054 = default;
#line 380 "platform"
sel_1053 = R.Call(__selCompile_132, V.Undef, s_1052);
#line 380 "platform"
r_1054 = ((V)R.Arr());
#line 380 "platform"
R.Call(__walk_98, V.Undef, th4919, ((V)R.Fn("", 1, (V _ath4920, V e_1055) => {
#line 380 "platform"
if (R.T(R.Call(__selMatch_138, V.Undef, sel_1053, e_1055, th4919)))
{
#line 380 "platform"
R.CallM(r_1054, KG.k_push, e_1055);
}
return V.Undef;
})));
#line 380 "platform"
R.Set(r_1054, KG.k_item, ((V)R.Fn("", 1, (V _ath4921, V i_1056) => {
V _t4922 = default;
return (R.T(_t4922 = R.GetI(r_1054, i_1056)) ? _t4922 : V.Null);
})));
#line 380 "platform"
return r_1054;
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_getElementsByClassName, R.Fn("getElementsByClassName", 1, (V th4923, V c_1057) => {
V cs_1058 = default;
V r_1059 = default;
#line 381 "platform"
cs_1058 = R.CallM(R.CallM(c_1057, KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")));
#line 381 "platform"
r_1059 = ((V)R.Arr());
#line 381 "platform"
R.Call(__walk_98, V.Undef, th4923, ((V)R.Fn("", 1, (V _ath4924, V e_1060) => {
#line 381 "platform"
if (R.T(R.CallM(cs_1058, KG.k_every, ((V)R.Fn("", 1, (V _ath4925, V x_1061) => {
return R.CallM(R.Get(e_1060, KG.k_classList), KG.k_contains, x_1061);
})))))
{
#line 381 "platform"
R.CallM(r_1059, KG.k_push, e_1060);
}
return V.Undef;
})));
#line 381 "platform"
return r_1059;
return V.Undef;
}));
R.Method(_cls4863, false, KG.k_getElementsByTagName, R.Fn("getElementsByTagName", 1, (V th4926, V t_1062) => {
V r_1063 = default;
#line 382 "platform"
t_1062 = R.CallM(t_1062, KG.k_toLowerCase);
#line 382 "platform"
r_1063 = ((V)R.Arr());
#line 382 "platform"
R.Call(__walk_98, V.Undef, th4926, ((V)R.Fn("", 1, (V _ath4927, V e_1064) => {
#line 382 "platform"
if ((R.SEq(t_1062, ((V)"*")) || R.SEq(R.Get(e_1064, KG.k_localName), t_1062)))
{
#line 382 "platform"
R.CallM(r_1063, KG.k_push, e_1064);
}
return V.Undef;
})));
#line 382 "platform"
return r_1063;
return V.Undef;
}));
Node_97 = _cls4863;
}
#line 384 "platform"
#line 385 "platform"
{
V _par4928 = Node_97;
JsFunction _cls4928 = R.Class(R.Fn("CharacterData", 1, (V th4929, V[] args4929) => {
V d_1072 = default;
d_1072 = R.Arg(args4929, 0);
#line 385 "platform"
R.SuperCall(_par4928, th4929);
#line 385 "platform"
R.Set(th4929, KG.k__d, R.Call(GL.c_String.Get(), V.Undef, d_1072));
return V.Undef;
}), _par4928);
R.Getter(_cls4928, false, KG.k_data, R.Fn("get data", 0, (V th4930) => {
#line 385 "platform"
return R.Get(th4930, KG.k__d);
return V.Undef;
}));
R.Setter(_cls4928, false, KG.k_data, R.Fn("set data", 1, (V th4931, V v_1073) => {
#line 385 "platform"
R.Set(th4931, KG.k__d, R.Call(GL.c_String.Get(), V.Undef, v_1073));
#line 385 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls4928, false, KG.k_nodeValue, R.Fn("get nodeValue", 0, (V th4932) => {
#line 385 "platform"
return R.Get(th4932, KG.k__d);
return V.Undef;
}));
R.Setter(_cls4928, false, KG.k_nodeValue, R.Fn("set nodeValue", 1, (V th4933, V v_1074) => {
#line 385 "platform"
R.Set(th4933, KG.k_data, v_1074);
return V.Undef;
}));
R.Getter(_cls4928, false, KG.k_textContent, R.Fn("get textContent", 0, (V th4934) => {
#line 385 "platform"
return R.Get(th4934, KG.k__d);
return V.Undef;
}));
R.Setter(_cls4928, false, KG.k_textContent, R.Fn("set textContent", 1, (V th4935, V v_1075) => {
#line 385 "platform"
R.Set(th4935, KG.k_data, ((v_1075).IsNullish ? ((V)"") : v_1075));
return V.Undef;
}));
R.Getter(_cls4928, false, KG.k_length, R.Fn("get length", 0, (V th4936) => {
#line 385 "platform"
return R.Get(R.Get(th4936, KG.k__d), KG.k_length);
return V.Undef;
}));
CharacterData_99 = _cls4928;
}
#line 386 "platform"
{
V _par4937 = CharacterData_99;
JsFunction _cls4937 = R.Class(R.Fn("Text", 0, (V th4937, V[] a4937) => { R.SuperCall(_par4937, th4937, a4937); return V.Undef; }), _par4937);
R.Getter(_cls4937, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th4938) => {
#line 386 "platform"
return ((V)3);
return V.Undef;
}));
R.Getter(_cls4937, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th4939) => {
#line 386 "platform"
return ((V)"#text");
return V.Undef;
}));
R.Method(_cls4937, false, KG.k__clone, R.Fn("_clone", 0, (V th4940) => {
#line 386 "platform"
return R.New(Text_100, R.Get(th4940, KG.k__d));
return V.Undef;
}));
R.Getter(_cls4937, false, KG.k_wholeText, R.Fn("get wholeText", 0, (V th4941) => {
#line 386 "platform"
return R.Get(th4941, KG.k__d);
return V.Undef;
}));
Text_100 = _cls4937;
}
#line 387 "platform"
{
V _par4942 = CharacterData_99;
JsFunction _cls4942 = R.Class(R.Fn("Comment", 0, (V th4942, V[] a4942) => { R.SuperCall(_par4942, th4942, a4942); return V.Undef; }), _par4942);
R.Getter(_cls4942, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th4943) => {
#line 387 "platform"
return ((V)8);
return V.Undef;
}));
R.Getter(_cls4942, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th4944) => {
#line 387 "platform"
return ((V)"#comment");
return V.Undef;
}));
R.Method(_cls4942, false, KG.k__clone, R.Fn("_clone", 0, (V th4945) => {
#line 387 "platform"
return R.New(Comment_101, R.Get(th4945, KG.k__d));
return V.Undef;
}));
Comment_101 = _cls4942;
}
#line 388 "platform"
{
V _par4946 = Node_97;
JsFunction _cls4946 = R.Class(R.Fn("DocumentFragment", 0, (V th4946, V[] a4946) => { R.SuperCall(_par4946, th4946, a4946); return V.Undef; }), _par4946);
R.Getter(_cls4946, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th4947) => {
#line 388 "platform"
return ((V)11);
return V.Undef;
}));
R.Getter(_cls4946, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th4948) => {
#line 388 "platform"
return ((V)"#document-fragment");
return V.Undef;
}));
R.Method(_cls4946, false, KG.k__clone, R.Fn("_clone", 0, (V th4949) => {
#line 388 "platform"
return R.New(DocumentFragment_102);
return V.Undef;
}));
R.Getter(_cls4946, false, KG.k_innerHTML, R.Fn("get innerHTML", 0, (V th4950) => {
#line 389 "platform"
return R.CallM(R.CallM(R.Get(th4950, KG.k_childNodes), KG.k_map, __serialize_130), KG.k_join, ((V)""));
return V.Undef;
}));
DocumentFragment_102 = _cls4946;
}
#line 391 "platform"
{
V _par4951 = V.Undef;
JsFunction _cls4951 = R.Class(R.Fn("DOMTokenList", 1, (V th4952, V[] args4952) => {
V el_1076 = default;
el_1076 = R.Arg(args4952, 0);
#line 391 "platform"
R.Set(th4952, KG.k__el, el_1076);
return V.Undef;
}), _par4951);
R.Method(_cls4951, false, KG.k__get, R.Fn("_get", 0, (V th4953) => {
V c_1077 = default;
#line 392 "platform"
c_1077 = R.CallM(R.Get(th4953, KG.k__el), KG.k_getAttribute, ((V)"class"));
#line 392 "platform"
return (R.T(c_1077) ? R.CallM(R.CallM(R.CallM(c_1077, KG.k_trim), KG.k_split, ((V)R.Re("\\s+", ""))), KG.k_filter, GL.c_Boolean.Get()) : ((V)R.Arr()));
return V.Undef;
}));
R.Method(_cls4951, false, KG.k__set, R.Fn("_set", 1, (V th4954, V a_1078) => {
#line 393 "platform"
R.CallM(R.Get(th4954, KG.k__el), KG.k_setAttribute, ((V)"class"), R.CallM(a_1078, KG.k_join, ((V)" ")));
return V.Undef;
}));
R.Getter(_cls4951, false, KG.k_length, R.Fn("get length", 0, (V th4955) => {
#line 394 "platform"
return R.Get(R.CallM(th4955, KG.k__get), KG.k_length);
return V.Undef;
}));
R.Method(_cls4951, false, KG.k_item, R.Fn("item", 1, (V th4956, V i_1079) => {
V _t4957 = default;
#line 394 "platform"
return (R.T(_t4957 = R.GetI(R.CallM(th4956, KG.k__get), i_1079)) ? _t4957 : V.Null);
return V.Undef;
}));
R.Getter(_cls4951, false, KG.k_value, R.Fn("get value", 0, (V th4958) => {
V _t4959 = default;
#line 394 "platform"
return (R.T(_t4959 = R.CallM(R.Get(th4958, KG.k__el), KG.k_getAttribute, ((V)"class"))) ? _t4959 : ((V)""));
return V.Undef;
}));
R.Method(_cls4951, false, KG.k_contains, R.Fn("contains", 1, (V th4960, V c_1080) => {
#line 395 "platform"
return V.Bool(R.Ge(R.CallM(R.CallM(th4960, KG.k__get), KG.k_indexOf, c_1080), ((V)0)));
return V.Undef;
}));
R.Method(_cls4951, false, KG.k_add, R.Fn("add", 0, (V th4961, V[] args4961) => {
V cs_1081 = default;
V a_1082 = default;
V ch_1083 = default;
cs_1081 = R.Rest(args4961, 0);
#line 396 "platform"
a_1082 = R.CallM(th4961, KG.k__get);
#line 396 "platform"
ch_1083 = V.False;
#line 396 "platform"
{
foreach (V _it4962 in R.Iter(cs_1081))
{
V c_1084 = default;
c_1084 = _it4962;
{
#line 396 "platform"
if (R.Lt(R.CallM(a_1082, KG.k_indexOf, c_1084), ((V)0)))
{
#line 396 "platform"
R.CallM(a_1082, KG.k_push, c_1084);
#line 396 "platform"
ch_1083 = V.True;
}
}
}
}
#line 396 "platform"
if ((R.T(ch_1083) || !R.T(R.CallM(R.Get(th4961, KG.k__el), KG.k_hasAttribute, ((V)"class")))))
{
#line 396 "platform"
R.CallM(th4961, KG.k__set, a_1082);
}
return V.Undef;
}));
R.Method(_cls4951, false, KG.k_remove, R.Fn("remove", 0, (V th4963, V[] args4963) => {
V cs_1085 = default;
V a_1086 = default;
V b_1087 = default;
cs_1085 = R.Rest(args4963, 0);
#line 397 "platform"
a_1086 = R.CallM(th4963, KG.k__get);
#line 397 "platform"
b_1087 = R.CallM(a_1086, KG.k_filter, ((V)R.Fn("", 1, (V _ath4964, V x_1088) => {
return V.Bool(R.Lt(R.CallM(cs_1085, KG.k_indexOf, x_1088), ((V)0)));
})));
#line 397 "platform"
if (R.SNe(R.Get(b_1087, KG.k_length), R.Get(a_1086, KG.k_length)))
{
#line 397 "platform"
R.CallM(th4963, KG.k__set, b_1087);
}
return V.Undef;
}));
R.Method(_cls4951, false, KG.k_toggle, R.Fn("toggle", 2, (V th4965, V c_1089, V force_1090) => {
V has_1091 = default;
V want_1092 = default;
#line 398 "platform"
has_1091 = R.CallM(th4965, KG.k_contains, c_1089);
#line 398 "platform"
want_1092 = ((force_1090).IsUndef ? V.Bool(!R.T(has_1091)) : V.Bool(!!R.T(force_1090)));
#line 398 "platform"
if ((R.T(want_1092) && !R.T(has_1091)))
{
#line 398 "platform"
R.CallM(th4965, KG.k_add, c_1089);
}
else
{
#line 398 "platform"
if ((!R.T(want_1092) && R.T(has_1091)))
{
#line 398 "platform"
R.CallM(th4965, KG.k_remove, c_1089);
}
}
#line 398 "platform"
return want_1092;
return V.Undef;
}));
R.Method(_cls4951, false, KG.k_replace, R.Fn("replace", 2, (V th4966, V a_1093, V b_1094) => {
V l_1095 = default;
V i_1096 = default;
#line 399 "platform"
l_1095 = R.CallM(th4966, KG.k__get);
#line 399 "platform"
i_1096 = R.CallM(l_1095, KG.k_indexOf, a_1093);
#line 399 "platform"
if (R.Lt(i_1096, ((V)0)))
{
#line 399 "platform"
return V.False;
}
#line 399 "platform"
R.SetI(l_1095, i_1096, b_1094);
#line 399 "platform"
R.CallM(th4966, KG.k__set, l_1095);
#line 399 "platform"
return V.True;
return V.Undef;
}));
R.Method(_cls4951, false, KG.k_forEach, R.Fn("forEach", 1, (V th4967, V f_1097) => {
#line 400 "platform"
R.CallM(R.CallM(th4967, KG.k__get), KG.k_forEach, f_1097);
return V.Undef;
}));
R.Method(_cls4951, false, R.ToKey(R.Get(GL.c_Symbol.Get(), KG.k_iterator)), R.Fn("", 0, (V th4968) => {
#line 400 "platform"
return R.CallMI(R.CallM(th4968, KG.k__get), R.Get(GL.c_Symbol.Get(), KG.k_iterator));
return V.Undef;
}));
R.Method(_cls4951, false, KG.k_toString, R.Fn("toString", 0, (V th4969) => {
#line 400 "platform"
return R.Get(th4969, KG.k_value);
return V.Undef;
}));
DOMTokenList_103 = _cls4951;
}
#line 401 "platform"
#line 402 "platform"
#line 403 "platform"
{
V _par4970 = V.Undef;
JsFunction _cls4970 = R.Class(R.Fn("CSSStyleDeclaration", 1, (V th4971, V[] args4971) => {
V el_1103 = default;
el_1103 = R.Arg(args4971, 0);
#line 404 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, th4971, ((V)"_el"), ((V)JsObject.New().P(KG.k_value, el_1103)));
#line 404 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, th4971, ((V)"_p"), ((V)JsObject.New().P(KG.k_value, R.New(GL.c_Map.Get())).P(KG.k_writable, V.True)));
return V.Undef;
}), _par4970);
R.Method(_cls4970, false, KG.k_setProperty, R.Fn("setProperty", 3, (V th4972, V n_1104, V v_1105, V pr_1106) => {
V _t4973 = default, _t4976 = default, _t4977 = default;
V imp_1107 = default;
V ex_1108 = default;
#line 405 "platform"
n_1104 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1104), KG.k_trim);
#line 405 "platform"
if (!R.T(R.CallM(n_1104, KG.k_startsWith, ((V)"--"))))
{
#line 405 "platform"
n_1104 = R.CallM(n_1104, KG.k_toLowerCase);
}
#line 405 "platform"
if ((((v_1105).IsNull || (v_1105).IsUndef) || R.SEq(v_1105, ((V)""))))
{
#line 405 "platform"
R.CallM(th4972, KG.k_removeProperty, n_1104);
#line 405 "platform"
return V.Undef;
}
#line 405 "platform"
v_1105 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, v_1105), KG.k_trim);
#line 405 "platform"
imp_1107 = (R.T(_t4973 = V.Bool(R.SEq(pr_1106, ((V)"important")))) ? _t4973 : R.CallM(((V)R.Re("!\\s*important$", "")), KG.k_test, v_1105));
#line 405 "platform"
v_1105 = R.CallM(R.CallM(v_1105, KG.k_replace, ((V)R.Re("!\\s*important$", "")), ((V)"")), KG.k_trim);
#line 406 "platform"
ex_1108 = R.Call(__expandShorthand_155, V.Undef, n_1104, v_1105);
#line 406 "platform"
{
foreach (V _it4974 in R.Iter(ex_1108))
{
V k_1109 = default;
V vv_1110 = default;
var _a4975 = R.ToArr(_it4974);
_t4976 = _a4975.At(0);
k_1109 = _t4976;
_t4977 = _a4975.At(1);
vv_1110 = _t4977;
{
V o_1111 = default;
#line 406 "platform"
o_1111 = R.CallM(R.Get(th4972, KG.k__p), KG.k_get, k_1109);
#line 406 "platform"
if (((!R.T(o_1111) || R.SNe(R.Get(o_1111, KG.k_v), vv_1110)) || R.SNe(R.Get(o_1111, KG.k_i), imp_1107)))
{
#line 406 "platform"
R.CallM(R.Get(th4972, KG.k__p), KG.k_set, k_1109, ((V)JsObject.New().P(KG.k_v, vv_1110).P(KG.k_i, imp_1107)));
#line 406 "platform"
R.CallM(th4972, KG.k__ch);
}
}
}
}
return V.Undef;
}));
R.Method(_cls4970, false, KG.k_getPropertyValue, R.Fn("getPropertyValue", 1, (V th4978, V n_1112) => {
V _t4979 = default;
V o_1113 = default;
V sh_1114 = default;
#line 407 "platform"
n_1112 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1112), KG.k_trim);
#line 407 "platform"
if (!R.T(R.CallM(n_1112, KG.k_startsWith, ((V)"--"))))
{
#line 407 "platform"
n_1112 = R.CallM(n_1112, KG.k_toLowerCase);
}
#line 407 "platform"
o_1113 = R.CallM(R.Get(th4978, KG.k__p), KG.k_get, n_1112);
#line 407 "platform"
if (R.T(o_1113))
{
#line 407 "platform"
return R.Get(o_1113, KG.k_v);
}
#line 407 "platform"
sh_1114 = R.Call(__shorthandGet_158, V.Undef, R.Get(th4978, KG.k__p), n_1112);
#line 407 "platform"
return (R.T(_t4979 = sh_1114) ? _t4979 : ((V)""));
return V.Undef;
}));
R.Method(_cls4970, false, KG.k_getPropertyPriority, R.Fn("getPropertyPriority", 1, (V th4980, V n_1115) => {
V o_1116 = default;
#line 408 "platform"
o_1116 = R.CallM(R.Get(th4980, KG.k__p), KG.k_get, n_1115);
#line 408 "platform"
return ((R.T(o_1116) && R.T(R.Get(o_1116, KG.k_i))) ? ((V)"important") : ((V)""));
return V.Undef;
}));
R.Method(_cls4970, false, KG.k_removeProperty, R.Fn("removeProperty", 1, (V th4981, V n_1117) => {
V old_1118 = default;
V ks_1119 = default;
V ch_1120 = default;
#line 409 "platform"
n_1117 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1117), KG.k_trim);
#line 409 "platform"
old_1118 = R.CallM(th4981, KG.k_getPropertyValue, n_1117);
#line 409 "platform"
ks_1119 = R.CallM(R.Call(__expandShorthand_155, V.Undef, n_1117, ((V)"initial")), KG.k_map, ((V)R.Fn("", 1, (V _ath4982, V x_1121) => {
return R.GetI(x_1121, ((V)0));
})));
#line 409 "platform"
ch_1120 = V.False;
#line 409 "platform"
{
foreach (V _it4983 in R.Iter(ks_1119))
{
V k_1122 = default;
k_1122 = _it4983;
{
#line 409 "platform"
if (R.T(R.CallM(R.Get(th4981, KG.k__p), KG.k_delete, k_1122)))
{
#line 409 "platform"
ch_1120 = V.True;
}
}
}
}
#line 409 "platform"
if (R.T(R.CallM(R.Get(th4981, KG.k__p), KG.k_delete, n_1117)))
{
#line 409 "platform"
ch_1120 = V.True;
}
#line 409 "platform"
if (R.T(ch_1120))
{
#line 409 "platform"
R.CallM(th4981, KG.k__ch);
}
#line 409 "platform"
return old_1118;
return V.Undef;
}));
R.Getter(_cls4970, false, KG.k_cssText, R.Fn("get cssText", 0, (V th4984) => {
V _t4987 = default, _t4988 = default;
V a_1123 = default;
#line 410 "platform"
a_1123 = ((V)R.Arr());
#line 410 "platform"
{
foreach (V _it4985 in R.Iter(R.Get(th4984, KG.k__p)))
{
V k_1124 = default;
V o_1125 = default;
var _a4986 = R.ToArr(_it4985);
_t4987 = _a4986.At(0);
k_1124 = _t4987;
_t4988 = _a4986.At(1);
o_1125 = _t4988;
{
#line 410 "platform"
R.CallM(a_1123, KG.k_push, R.Add(R.Add(R.Add(R.Add(k_1124, ((V)": ")), R.Get(o_1125, KG.k_v)), (R.T(R.Get(o_1125, KG.k_i)) ? ((V)" !important") : ((V)""))), ((V)";")));
}
}
}
#line 410 "platform"
return R.CallM(a_1123, KG.k_join, ((V)" "));
return V.Undef;
}));
R.Setter(_cls4970, false, KG.k_cssText, R.Fn("set cssText", 1, (V th4989, V t_1126) => {
#line 411 "platform"
R.Set(th4989, KG.k__p, R.New(GL.c_Map.Get()));
#line 411 "platform"
{
foreach (V _it4990 in R.Iter(R.Call(__parseDecls_150, V.Undef, R.Call(GL.c_String.Get(), V.Undef, t_1126))))
{
V d_1127 = default;
d_1127 = _it4990;
{
#line 411 "platform"
R.CallM(th4989, KG.k_setProperty, R.GetI(d_1127, ((V)0)), R.GetI(d_1127, ((V)1)), (R.T(R.GetI(d_1127, ((V)2))) ? ((V)"important") : ((V)"")));
}
}
}
#line 411 "platform"
R.CallM(th4989, KG.k__ch);
return V.Undef;
}));
R.Getter(_cls4970, false, KG.k_length, R.Fn("get length", 0, (V th4991) => {
#line 412 "platform"
return R.Get(R.Get(th4991, KG.k__p), KG.k_size);
return V.Undef;
}));
R.Method(_cls4970, false, KG.k_item, R.Fn("item", 1, (V th4992, V i_1128) => {
V _t4993 = default;
#line 412 "platform"
return (R.T(_t4993 = R.GetI(((V)R.ArrSpread(R.Sp(R.CallM(R.Get(th4992, KG.k__p), KG.k_keys)))), i_1128)) ? _t4993 : ((V)""));
return V.Undef;
}));
R.Method(_cls4970, false, KG.k__ch, R.Fn("_ch", 0, (V th4994) => {
#line 413 "platform"
if (R.T(R.Get(th4994, KG.k__el)))
{
#line 413 "platform"
R.Set(R.Get(th4994, KG.k__el), KG.k__styleAttrSync, V.True);
#line 413 "platform"
R.CallM(R.Get(R.Get(th4994, KG.k__el), KG.k__attrs), KG.k_set, ((V)"style"), R.Get(th4994, KG.k_cssText));
#line 413 "platform"
R.Set(R.Get(th4994, KG.k__el), KG.k__styleAttrSync, V.False);
}
#line 413 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
CSSStyleDeclaration_106 = _cls4970;
}
#line 415 "platform"
__styleProxyHandler_107 = ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 2, (V th4995, V t_1129, V p_1130) => {
#line 415 "platform"
if ((R.SNe(((V)R.TypeOf(p_1130)), ((V)"string")) || R.In(p_1130, t_1129)))
{
#line 415 "platform"
return R.CallM(GL.c_Reflect.Get(), KG.k_get, t_1129, p_1130);
}
#line 415 "platform"
if (R.SEq(p_1130, ((V)"cssFloat")))
{
#line 415 "platform"
p_1130 = ((V)"float");
}
#line 415 "platform"
return R.CallM(t_1129, KG.k_getPropertyValue, (R.T(R.CallM(p_1130, KG.k_startsWith, ((V)"--"))) ? p_1130 : R.Call(__camelToKebab_104, V.Undef, p_1130)));
return V.Undef;
}))).P(KG.k_set, R.Ctor(R.Fn("set", 3, (V th4996, V t_1131, V p_1132, V v_1133) => {
#line 416 "platform"
if (((R.SNe(((V)R.TypeOf(p_1132)), ((V)"string")) || R.In(p_1132, t_1131)) || R.SEq(p_1132, ((V)"_p"))))
{
#line 416 "platform"
if (R.SEq(p_1132, ((V)"cssText")))
{
#line 416 "platform"
R.Set(t_1131, KG.k_cssText, v_1133);
#line 416 "platform"
return V.True;
}
#line 416 "platform"
return R.CallM(GL.c_Reflect.Get(), KG.k_set, t_1131, p_1132, v_1133);
}
#line 416 "platform"
R.CallM(t_1131, KG.k_setProperty, (R.T(R.CallM(p_1132, KG.k_startsWith, ((V)"--"))) ? p_1132 : R.Call(__camelToKebab_104, V.Undef, p_1132)), v_1133);
#line 416 "platform"
return V.True;
return V.Undef;
}))));
#line 418 "platform"
__elSeq_108 = ((V)0);
#line 419 "platform"
{
V _par4997 = Node_97;
JsFunction _cls4997 = R.Class(R.Fn("Element", 2, (V th4998, V[] args4998) => {
V _t4999 = default;
V tag_1134 = default;
V ns_1135 = default;
tag_1134 = R.Arg(args4998, 0);
ns_1135 = R.Arg(args4998, 1);
#line 420 "platform"
R.SuperCall(_par4997, th4998);
#line 420 "platform"
R.Set(th4998, KG.k__tag, tag_1134);
#line 420 "platform"
R.Set(th4998, KG.k__ns, (R.T(_t4999 = ns_1135) ? _t4999 : ((V)"html")));
#line 420 "platform"
R.Set(th4998, KG.k__attrs, R.New(GL.c_Map.Get()));
#line 420 "platform"
R.Set(th4998, KG.k__uid, R.PreInc(ref __elSeq_108, 1));
#line 420 "platform"
R.Set(th4998, KG.k__cl, V.Null);
#line 420 "platform"
R.Set(th4998, KG.k__st, V.Null);
#line 420 "platform"
R.Set(th4998, KG.k__ds, V.Null);
#line 420 "platform"
R.Set(th4998, KG.k_scrollTop_, ((V)0));
#line 420 "platform"
R.Set(th4998, KG.k_scrollLeft_, ((V)0));
return V.Undef;
}), _par4997);
R.Getter(_cls4997, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th5000) => {
#line 421 "platform"
return ((V)1);
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_localName, R.Fn("get localName", 0, (V th5001) => {
#line 422 "platform"
return R.Get(th5001, KG.k__tag);
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_tagName, R.Fn("get tagName", 0, (V th5002) => {
#line 423 "platform"
return (R.SEq(R.Get(th5002, KG.k__ns), ((V)"html")) ? R.CallM(R.Get(th5002, KG.k__tag), KG.k_toUpperCase) : R.Get(th5002, KG.k__tag));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th5003) => {
#line 423 "platform"
return R.Get(th5003, KG.k_tagName);
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_namespaceURI, R.Fn("get namespaceURI", 0, (V th5004) => {
#line 424 "platform"
return (R.SEq(R.Get(th5004, KG.k__ns), ((V)"svg")) ? ((V)"http://www.w3.org/2000/svg") : ((V)"http://www.w3.org/1999/xhtml"));
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_getAttribute, R.Fn("getAttribute", 1, (V th5005, V n_1136) => {
V v_1137 = default;
#line 425 "platform"
n_1136 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1136), KG.k_toLowerCase);
#line 425 "platform"
v_1137 = R.CallM(R.Get(th5005, KG.k__attrs), KG.k_get, n_1136);
#line 425 "platform"
return ((v_1137).IsUndef ? V.Null : v_1137);
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_setAttribute, R.Fn("setAttribute", 2, (V th5006, V n_1138, V v_1139) => {
#line 426 "platform"
n_1138 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1138), KG.k_toLowerCase);
#line 426 "platform"
v_1139 = R.Call(GL.c_String.Get(), V.Undef, v_1139);
#line 426 "platform"
if ((R.SEq(R.CallM(R.Get(th5006, KG.k__attrs), KG.k_get, n_1138), v_1139) && R.SNe(n_1138, ((V)"style"))))
{
#line 426 "platform"
return V.Undef;
}
#line 426 "platform"
R.CallM(R.Get(th5006, KG.k__attrs), KG.k_set, n_1138, v_1139);
#line 426 "platform"
if ((R.SEq(n_1138, ((V)"style")) && !R.T(R.Get(th5006, KG.k__styleAttrSync))))
{
#line 426 "platform"
if (R.T(R.Get(th5006, KG.k__st)))
{
#line 426 "platform"
R.Set(R.Get(th5006, KG.k__st), KG.k__p, R.New(GL.c_Map.Get()));
#line 426 "platform"
{
foreach (V _it5007 in R.Iter(R.Call(__parseDecls_150, V.Undef, v_1139)))
{
V d_1140 = default;
d_1140 = _it5007;
{
#line 426 "platform"
R.CallM(R.Get(th5006, KG.k__st), KG.k_setProperty, R.GetI(d_1140, ((V)0)), R.GetI(d_1140, ((V)1)), (R.T(R.GetI(d_1140, ((V)2))) ? ((V)"important") : ((V)"")));
}
}
}
}
}
#line 426 "platform"
if (R.T(R.Get(th5006, KG.k__attrChanged))) {
R.CallM(th5006, KG.k__attrChanged, n_1138);
}
#line 426 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_removeAttribute, R.Fn("removeAttribute", 1, (V th5008, V n_1141) => {
#line 427 "platform"
n_1141 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1141), KG.k_toLowerCase);
#line 427 "platform"
if (!R.T(R.CallM(R.Get(th5008, KG.k__attrs), KG.k_has, n_1141)))
{
#line 427 "platform"
return V.Undef;
}
#line 427 "platform"
R.CallM(R.Get(th5008, KG.k__attrs), KG.k_delete, n_1141);
#line 427 "platform"
if ((R.SEq(n_1141, ((V)"style")) && R.T(R.Get(th5008, KG.k__st))))
{
#line 427 "platform"
R.Set(R.Get(th5008, KG.k__st), KG.k__p, R.New(GL.c_Map.Get()));
}
#line 427 "platform"
if (R.T(R.Get(th5008, KG.k__attrChanged))) {
R.CallM(th5008, KG.k__attrChanged, n_1141);
}
#line 427 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_hasAttribute, R.Fn("hasAttribute", 1, (V th5009, V n_1142) => {
#line 428 "platform"
return R.CallM(R.Get(th5009, KG.k__attrs), KG.k_has, R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1142), KG.k_toLowerCase));
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_toggleAttribute, R.Fn("toggleAttribute", 2, (V th5010, V n_1143, V f_1144) => {
V h_1145 = default;
V w_1146 = default;
#line 429 "platform"
h_1145 = R.CallM(th5010, KG.k_hasAttribute, n_1143);
#line 429 "platform"
w_1146 = ((f_1144).IsUndef ? V.Bool(!R.T(h_1145)) : V.Bool(!!R.T(f_1144)));
#line 429 "platform"
if ((R.T(w_1146) && !R.T(h_1145)))
{
#line 429 "platform"
R.CallM(th5010, KG.k_setAttribute, n_1143, ((V)""));
}
else
{
#line 429 "platform"
if ((!R.T(w_1146) && R.T(h_1145)))
{
#line 429 "platform"
R.CallM(th5010, KG.k_removeAttribute, n_1143);
}
}
#line 429 "platform"
return w_1146;
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_getAttributeNames, R.Fn("getAttributeNames", 0, (V th5011) => {
#line 430 "platform"
return ((V)R.ArrSpread(R.Sp(R.CallM(R.Get(th5011, KG.k__attrs), KG.k_keys))));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_attributes, R.Fn("get attributes", 0, (V th5012) => {
V a_1147 = default;
#line 431 "platform"
a_1147 = R.CallM(((V)R.ArrSpread(R.Sp(R.Get(th5012, KG.k__attrs)))), KG.k_map, ((V)R.Fn("", 1, (V _ath5013, V[] args5013) => {
V _t5015 = default, _t5016 = default;
V name_1148 = default;
V value_1149 = default;
var _a5014 = R.ToArr(R.Arg(args5013, 0));
_t5015 = _a5014.At(0);
name_1148 = _t5015;
_t5016 = _a5014.At(1);
value_1149 = _t5016;
return ((V)JsObject.New().P(KG.k_name, name_1148).P(KG.k_value, value_1149));
})));
#line 431 "platform"
return a_1147;
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_id, R.Fn("get id", 0, (V th5017) => {
V _t5018 = default;
#line 432 "platform"
return (R.T(_t5018 = R.CallM(th5017, KG.k_getAttribute, ((V)"id"))) ? _t5018 : ((V)""));
return V.Undef;
}));
R.Setter(_cls4997, false, KG.k_id, R.Fn("set id", 1, (V th5019, V v_1150) => {
#line 432 "platform"
R.CallM(th5019, KG.k_setAttribute, ((V)"id"), v_1150);
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_className, R.Fn("get className", 0, (V th5020) => {
V _t5021 = default;
#line 433 "platform"
return (R.T(_t5021 = R.CallM(th5020, KG.k_getAttribute, ((V)"class"))) ? _t5021 : ((V)""));
return V.Undef;
}));
R.Setter(_cls4997, false, KG.k_className, R.Fn("set className", 1, (V th5022, V v_1151) => {
#line 433 "platform"
R.CallM(th5022, KG.k_setAttribute, ((V)"class"), v_1151);
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_classList, R.Fn("get classList", 0, (V th5023) => {
V _t5024 = default;
#line 434 "platform"
return (R.T(_t5024 = R.Get(th5023, KG.k__cl)) ? _t5024 : R.Set(th5023, KG.k__cl, R.New(DOMTokenList_103, th5023)));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_style, R.Fn("get style", 0, (V th5025) => {
#line 435 "platform"
if (!R.T(R.Get(th5025, KG.k__st)))
{
V s_1152 = default;
V a_1153 = default;
#line 435 "platform"
s_1152 = R.New(CSSStyleDeclaration_106, th5025);
#line 435 "platform"
a_1153 = R.CallM(th5025, KG.k_getAttribute, ((V)"style"));
#line 435 "platform"
if (R.T(a_1153))
{
#line 435 "platform"
{
foreach (V _it5026 in R.Iter(R.Call(__parseDecls_150, V.Undef, a_1153)))
{
V d_1154 = default;
d_1154 = _it5026;
{
#line 435 "platform"
R.CallM(R.Get(s_1152, KG.k__p), KG.k_set, R.GetI(d_1154, ((V)0)), ((V)JsObject.New().P(KG.k_v, R.GetI(d_1154, ((V)1))).P(KG.k_i, R.GetI(d_1154, ((V)2)))));
}
}
}
}
#line 435 "platform"
R.Set(th5025, KG.k__st, R.New(GL.c_Proxy.Get(), s_1152, __styleProxyHandler_107));
}
#line 435 "platform"
return R.Get(th5025, KG.k__st);
return V.Undef;
}));
R.Setter(_cls4997, false, KG.k_style, R.Fn("set style", 1, (V th5027, V v_1155) => {
#line 436 "platform"
R.Set(R.Get(th5027, KG.k_style), KG.k_cssText, v_1155);
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_dataset, R.Fn("get dataset", 0, (V th5028) => {
#line 437 "platform"
if (!R.T(R.Get(th5028, KG.k__ds)))
{
V el_1156 = default;
#line 437 "platform"
el_1156 = th5028;
#line 437 "platform"
R.Set(th5028, KG.k__ds, R.New(GL.c_Proxy.Get(), ((V)JsObject.New()), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 2, (V th5029, V t_1157, V p_1158) => {
V v_1159 = default;
#line 437 "platform"
if (R.SNe(((V)R.TypeOf(p_1158)), ((V)"string")))
{
#line 437 "platform"
return V.Undef;
}
#line 437 "platform"
v_1159 = R.CallM(el_1156, KG.k_getAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1158)));
#line 437 "platform"
return ((v_1159).IsNull ? V.Undef : v_1159);
return V.Undef;
}))).P(KG.k_set, R.Ctor(R.Fn("set", 3, (V th5030, V t_1160, V p_1161, V v_1162) => {
#line 437 "platform"
R.CallM(el_1156, KG.k_setAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1161)), v_1162);
#line 437 "platform"
return V.True;
return V.Undef;
}))).P(KG.k_deleteProperty, R.Ctor(R.Fn("deleteProperty", 2, (V th5031, V t_1163, V p_1164) => {
#line 437 "platform"
R.CallM(el_1156, KG.k_removeAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1164)));
#line 437 "platform"
return V.True;
return V.Undef;
}))).P(KG.k_has, R.Ctor(R.Fn("has", 2, (V th5032, V t_1165, V p_1166) => {
#line 437 "platform"
return R.CallM(el_1156, KG.k_hasAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1166)));
return V.Undef;
}))).P(KG.k_ownKeys, R.Ctor(R.Fn("ownKeys", 0, (V th5033) => {
#line 437 "platform"
return R.CallM(R.CallM(R.CallM(el_1156, KG.k_getAttributeNames), KG.k_filter, ((V)R.Fn("", 1, (V _ath5035, V n_1167) => {
return R.CallM(n_1167, KG.k_startsWith, ((V)"data-"));
}))), KG.k_map, ((V)R.Fn("", 1, (V _ath5034, V n_1168) => {
return R.Call(__kebabToCamel_105, V.Undef, R.CallM(n_1168, KG.k_slice, ((V)5)));
})));
return V.Undef;
}))).P(KG.k_getOwnPropertyDescriptor, R.Ctor(R.Fn("getOwnPropertyDescriptor", 2, (V th5036, V t_1169, V p_1170) => {
V v_1171 = default;
#line 437 "platform"
v_1171 = R.CallM(el_1156, KG.k_getAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1170)));
#line 437 "platform"
return ((v_1171).IsNull ? V.Undef : ((V)JsObject.New().P(KG.k_value, v_1171).P(KG.k_enumerable, V.True).P(KG.k_configurable, V.True).P(KG.k_writable, V.True)));
return V.Undef;
}))))));
}
#line 437 "platform"
return R.Get(th5028, KG.k__ds);
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_hidden, R.Fn("get hidden", 0, (V th5037) => {
#line 438 "platform"
return R.CallM(th5037, KG.k_hasAttribute, ((V)"hidden"));
return V.Undef;
}));
R.Setter(_cls4997, false, KG.k_hidden, R.Fn("set hidden", 1, (V th5038, V v_1172) => {
#line 438 "platform"
R.CallM(th5038, KG.k_toggleAttribute, ((V)"hidden"), V.Bool(!!R.T(v_1172)));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_title, R.Fn("get title", 0, (V th5039) => {
V _t5040 = default;
#line 439 "platform"
return (R.T(_t5040 = R.CallM(th5039, KG.k_getAttribute, ((V)"title"))) ? _t5040 : ((V)""));
return V.Undef;
}));
R.Setter(_cls4997, false, KG.k_title, R.Fn("set title", 1, (V th5041, V v_1173) => {
#line 439 "platform"
R.CallM(th5041, KG.k_setAttribute, ((V)"title"), v_1173);
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_tabIndex, R.Fn("get tabIndex", 0, (V th5042) => {
V v_1174 = default;
#line 440 "platform"
v_1174 = R.CallM(th5042, KG.k_getAttribute, ((V)"tabindex"));
#line 440 "platform"
return ((v_1174).IsNull ? (R.T(R.CallM(((V)R.Re("^(button|input|select|textarea|a)$", "")), KG.k_test, R.Get(th5042, KG.k__tag))) ? ((V)0) : ((V)(-1))) : R.Pos(v_1174));
return V.Undef;
}));
R.Setter(_cls4997, false, KG.k_tabIndex, R.Fn("set tabIndex", 1, (V th5043, V v_1175) => {
#line 440 "platform"
R.CallM(th5043, KG.k_setAttribute, ((V)"tabindex"), v_1175);
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_innerHTML, R.Fn("get innerHTML", 0, (V th5044) => {
#line 441 "platform"
return R.CallM(R.CallM(R.Get(th5044, KG.k_childNodes), KG.k_map, __serialize_130), KG.k_join, ((V)""));
return V.Undef;
}));
R.Setter(_cls4997, false, KG.k_innerHTML, R.Fn("set innerHTML", 1, (V th5045, V h_1176) => {
V _t5047 = default;
V frag_1177 = default;
#line 442 "platform"
{
foreach (V _it5046 in R.Iter(R.Get(th5045, KG.k_childNodes)))
{
V c_1178 = default;
c_1178 = _it5046;
{
#line 442 "platform"
R.Set(c_1178, KG.k_parentNode, V.Null);
#line 442 "platform"
if (R.T(R.Get(c_1178, KG.k__removed))) {
R.CallM(c_1178, KG.k__removed);
}
}
}
}
#line 442 "platform"
R.Set(th5045, KG.k_childNodes, ((V)R.Arr()));
#line 442 "platform"
frag_1177 = R.Call(__parseHTML_126, V.Undef, R.Call(GL.c_String.Get(), V.Undef, ((h_1176).IsNullish ? ((V)"") : h_1176)), (R.T(_t5047 = V.Bool(R.SEq(R.Get(th5045, KG.k__ns), ((V)"svg")))) ? _t5047 : V.Bool(R.SEq(R.Get(th5045, KG.k__tag), ((V)"svg")))));
#line 442 "platform"
{
foreach (V _it5048 in R.Iter(frag_1177))
{
V k_1179 = default;
k_1179 = _it5048;
{
#line 442 "platform"
R.Set(k_1179, KG.k_parentNode, th5045);
#line 442 "platform"
R.CallM(R.Get(th5045, KG.k_childNodes), KG.k_push, k_1179);
#line 442 "platform"
if (R.T(R.Get(k_1179, KG.k__inserted))) {
R.CallM(k_1179, KG.k__inserted);
}
}
}
}
#line 442 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_outerHTML, R.Fn("get outerHTML", 0, (V th5049) => {
#line 443 "platform"
return R.Call(__serialize_130, V.Undef, th5049);
return V.Undef;
}));
R.Setter(_cls4997, false, KG.k_outerHTML, R.Fn("set outerHTML", 1, (V th5050, V h_1180) => {
V p_1181 = default;
V frag_1182 = default;
V ref_1183 = default;
#line 444 "platform"
p_1181 = R.Get(th5050, KG.k_parentNode);
#line 444 "platform"
if (!R.T(p_1181))
{
#line 444 "platform"
return V.Undef;
}
#line 444 "platform"
frag_1182 = R.Call(__parseHTML_126, V.Undef, R.Call(GL.c_String.Get(), V.Undef, h_1180), V.Bool(R.SEq(R.Get(th5050, KG.k__ns), ((V)"svg"))));
#line 444 "platform"
ref_1183 = R.Get(th5050, KG.k_nextSibling);
#line 444 "platform"
R.CallM(p_1181, KG.k_removeChild, th5050);
#line 444 "platform"
{
foreach (V _it5051 in R.Iter(frag_1182))
{
V k_1184 = default;
k_1184 = _it5051;
{
#line 444 "platform"
R.CallM(p_1181, KG.k_insertBefore, k_1184, ref_1183);
}
}
}
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_insertAdjacentHTML, R.Fn("insertAdjacentHTML", 2, (V th5052, V pos_1185, V h_1186) => {
V nodes_1187 = default;
#line 445 "platform"
nodes_1187 = R.Call(__parseHTML_126, V.Undef, R.Call(GL.c_String.Get(), V.Undef, h_1186), V.Bool(R.SEq(R.Get(th5052, KG.k__ns), ((V)"svg"))));
#line 445 "platform"
R.CallM(th5052, KG.k__insAdj, pos_1185, nodes_1187);
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_insertAdjacentElement, R.Fn("insertAdjacentElement", 2, (V th5053, V pos_1188, V el_1189) => {
#line 446 "platform"
R.CallM(th5053, KG.k__insAdj, pos_1188, ((V)R.Arr(el_1189)));
#line 446 "platform"
return el_1189;
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_insertAdjacentText, R.Fn("insertAdjacentText", 2, (V th5054, V pos_1190, V t_1191) => {
#line 447 "platform"
R.CallM(th5054, KG.k__insAdj, pos_1190, ((V)R.Arr(R.New(Text_100, t_1191))));
return V.Undef;
}));
R.Method(_cls4997, false, KG.k__insAdj, R.Fn("_insAdj", 2, (V th5055, V pos_1192, V nodes_1193) => {
#line 448 "platform"
pos_1192 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, pos_1192), KG.k_toLowerCase);
#line 448 "platform"
if (R.SEq(pos_1192, ((V)"beforebegin")))
{
#line 448 "platform"
{
foreach (V _it5056 in R.Iter(nodes_1193))
{
V n_1194 = default;
n_1194 = _it5056;
{
#line 448 "platform"
if (R.T(R.Get(th5055, KG.k_parentNode))) {
R.CallM(R.Get(th5055, KG.k_parentNode), KG.k_insertBefore, n_1194, th5055);
}
}
}
}
}
else
{
#line 448 "platform"
if (R.SEq(pos_1192, ((V)"afterend")))
{
V ref_1195 = default;
#line 448 "platform"
ref_1195 = R.Get(th5055, KG.k_nextSibling);
#line 448 "platform"
{
foreach (V _it5057 in R.Iter(nodes_1193))
{
V n_1196 = default;
n_1196 = _it5057;
{
#line 448 "platform"
if (R.T(R.Get(th5055, KG.k_parentNode))) {
R.CallM(R.Get(th5055, KG.k_parentNode), KG.k_insertBefore, n_1196, ref_1195);
}
}
}
}
}
else
{
#line 448 "platform"
if (R.SEq(pos_1192, ((V)"afterbegin")))
{
V f_1197 = default;
#line 448 "platform"
f_1197 = R.Get(th5055, KG.k_firstChild);
#line 448 "platform"
{
foreach (V _it5058 in R.Iter(nodes_1193))
{
V n_1198 = default;
n_1198 = _it5058;
{
#line 448 "platform"
R.CallM(th5055, KG.k_insertBefore, n_1198, f_1197);
}
}
}
}
else
{
#line 448 "platform"
{
foreach (V _it5059 in R.Iter(nodes_1193))
{
V n_1199 = default;
n_1199 = _it5059;
{
#line 448 "platform"
R.CallM(th5055, KG.k_appendChild, n_1199);
}
}
}
}
}
}
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_innerText, R.Fn("get innerText", 0, (V th5060) => {
#line 449 "platform"
return R.Get(th5060, KG.k_textContent);
return V.Undef;
}));
R.Setter(_cls4997, false, KG.k_innerText, R.Fn("set innerText", 1, (V th5061, V v_1200) => {
V parts_1201 = default;
#line 449 "platform"
v_1200 = ((v_1200).IsNullish ? ((V)"") : R.Call(GL.c_String.Get(), V.Undef, v_1200));
#line 449 "platform"
R.Set(th5061, KG.k_textContent, ((V)""));
#line 449 "platform"
parts_1201 = R.CallM(v_1200, KG.k_split, ((V)"\n"));
#line 449 "platform"
R.CallM(parts_1201, KG.k_forEach, ((V)R.Fn("", 2, (V _ath5062, V p_1202, V i_1203) => {
#line 449 "platform"
if (R.T(i_1203))
{
#line 449 "platform"
R.CallM(th5061, KG.k_appendChild, R.CallM(document_385, KG.k_createElement, ((V)"br")));
}
#line 449 "platform"
if (R.T(p_1202))
{
#line 449 "platform"
R.CallM(th5061, KG.k_appendChild, R.New(Text_100, p_1202));
}
return V.Undef;
})));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_outerText, R.Fn("get outerText", 0, (V th5063) => {
#line 450 "platform"
return R.Get(th5063, KG.k_innerText);
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_matches, R.Fn("matches", 1, (V th5064, V s_1204) => {
#line 451 "platform"
return R.Call(__selMatch_138, V.Undef, R.Call(__selCompile_132, V.Undef, s_1204), th5064, V.Null);
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_closest, R.Fn("closest", 1, (V th5065, V s_1205) => {
V sel_1206 = default;
V n_1207 = default;
#line 452 "platform"
sel_1206 = R.Call(__selCompile_132, V.Undef, s_1205);
#line 452 "platform"
n_1207 = th5065;
#line 452 "platform"
while ((R.T(n_1207) && R.SEq(R.Get(n_1207, KG.k_nodeType), ((V)1))))
{
#line 452 "platform"
if (R.T(R.Call(__selMatch_138, V.Undef, sel_1206, n_1207, V.Null)))
{
#line 452 "platform"
return n_1207;
}
#line 452 "platform"
n_1207 = R.Get(n_1207, KG.k_parentNode);
}
#line 452 "platform"
return V.Null;
return V.Undef;
}));
R.Method(_cls4997, false, KG.k__clone, R.Fn("_clone", 0, (V th5066) => {
V _t5069 = default, _t5070 = default;
V c_1208 = default;
#line 453 "platform"
c_1208 = R.CallM(document_385, KG.k_createElementNS, (R.SEq(R.Get(th5066, KG.k__ns), ((V)"svg")) ? ((V)"http://www.w3.org/2000/svg") : V.Null), R.Get(th5066, KG.k__tag));
#line 453 "platform"
{
foreach (V _it5067 in R.Iter(R.Get(th5066, KG.k__attrs)))
{
V k_1209 = default;
V v_1210 = default;
var _a5068 = R.ToArr(_it5067);
_t5069 = _a5068.At(0);
k_1209 = _t5069;
_t5070 = _a5068.At(1);
v_1210 = _t5070;
{
#line 453 "platform"
R.CallM(R.Get(c_1208, KG.k__attrs), KG.k_set, k_1209, v_1210);
}
}
}
#line 453 "platform"
if (R.T(R.Get(th5066, KG.k__st)))
{
#line 453 "platform"
R.CallM(c_1208, KG.k_setAttribute, ((V)"style"), R.Get(R.Get(th5066, KG.k__st), KG.k_cssText));
}
#line 453 "platform"
if (R.In(((V)"_value"), th5066))
{
#line 453 "platform"
R.Set(c_1208, KG.k__value, R.Get(th5066, KG.k__value));
}
#line 453 "platform"
if (R.SEq(R.Get(th5066, KG.k__tag), ((V)"canvas")))
{
#line 453 "platform"
R.Set(c_1208, KG.k_width, R.Get(th5066, KG.k_width));
#line 453 "platform"
R.Set(c_1208, KG.k_height, R.Get(th5066, KG.k_height));
}
#line 453 "platform"
return c_1208;
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_getBoundingClientRect, R.Fn("getBoundingClientRect", 0, (V th5071) => {
V b_1211 = default;
V r_1212 = default;
#line 454 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 454 "platform"
b_1211 = R.Get(th5071, KG.k__box);
#line 454 "platform"
if ((!R.T(b_1211) || !R.T(R.Get(th5071, KG.k_isConnected))))
{
#line 454 "platform"
return R.New(DOMRect_110, ((V)0), ((V)0), ((V)0), ((V)0));
}
#line 454 "platform"
r_1212 = R.Call(__visualRect_314, V.Undef, th5071);
#line 454 "platform"
return R.New(DOMRect_110, R.GetI(r_1212, ((V)0)), R.GetI(r_1212, ((V)1)), R.GetI(r_1212, ((V)2)), R.GetI(r_1212, ((V)3)));
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_getClientRects, R.Fn("getClientRects", 0, (V th5072) => {
V r_1213 = default;
#line 455 "platform"
r_1213 = R.CallM(th5072, KG.k_getBoundingClientRect);
#line 455 "platform"
return ((R.T(R.Get(r_1213, KG.k_width)) || R.T(R.Get(r_1213, KG.k_height))) ? ((V)R.Arr(r_1213)) : ((V)R.Arr()));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_offsetWidth, R.Fn("get offsetWidth", 0, (V th5073) => {
#line 456 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 456 "platform"
return (R.T(R.Get(th5073, KG.k__box)) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.Get(R.Get(th5073, KG.k__box), KG.k_bw)) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_offsetHeight, R.Fn("get offsetHeight", 0, (V th5074) => {
#line 456 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 456 "platform"
return (R.T(R.Get(th5074, KG.k__box)) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.Get(R.Get(th5074, KG.k__box), KG.k_bh)) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_offsetLeft, R.Fn("get offsetLeft", 0, (V th5075) => {
V b_1214 = default;
V p_1215 = default;
#line 457 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 457 "platform"
b_1214 = R.Get(th5075, KG.k__box);
#line 457 "platform"
if (!R.T(b_1214))
{
#line 457 "platform"
return ((V)0);
}
#line 457 "platform"
p_1215 = R.Get(th5075, KG.k_offsetParent);
#line 457 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_round, R.Sub(R.Get(b_1214, KG.k_bx), ((R.T(p_1215) && R.T(R.Get(p_1215, KG.k__box))) ? R.Add(R.Get(R.Get(p_1215, KG.k__box), KG.k_bx), R.Get(R.Get(p_1215, KG.k__box), KG.k_blw)) : ((V)0))));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_offsetTop, R.Fn("get offsetTop", 0, (V th5076) => {
V b_1216 = default;
V p_1217 = default;
#line 458 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 458 "platform"
b_1216 = R.Get(th5076, KG.k__box);
#line 458 "platform"
if (!R.T(b_1216))
{
#line 458 "platform"
return ((V)0);
}
#line 458 "platform"
p_1217 = R.Get(th5076, KG.k_offsetParent);
#line 458 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_round, R.Sub(R.Get(b_1216, KG.k_by), ((R.T(p_1217) && R.T(R.Get(p_1217, KG.k__box))) ? R.Add(R.Get(R.Get(p_1217, KG.k__box), KG.k_by), R.Get(R.Get(p_1217, KG.k__box), KG.k_btw)) : ((V)0))));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_offsetParent, R.Fn("get offsetParent", 0, (V th5077) => {
V n_1218 = default;
#line 459 "platform"
n_1218 = R.Get(th5077, KG.k_parentNode);
#line 459 "platform"
while ((R.T(n_1218) && R.SEq(R.Get(n_1218, KG.k_nodeType), ((V)1))))
{
V cs_1219 = default;
#line 459 "platform"
cs_1219 = R.Get(n_1218, KG.k__cs);
#line 459 "platform"
if ((R.SEq(n_1218, R.Get(document_385, KG.k_body)) || (R.T(cs_1219) && R.SNe(R.Get(cs_1219, KG.k_position), ((V)"static")))))
{
#line 459 "platform"
return n_1218;
}
#line 459 "platform"
n_1218 = R.Get(n_1218, KG.k_parentNode);
}
#line 459 "platform"
return R.Get(document_385, KG.k_body);
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_clientWidth, R.Fn("get clientWidth", 0, (V th5078) => {
V b_1220 = default;
#line 460 "platform"
if (R.SEq(th5078, R.Get(document_385, KG.k_documentElement)))
{
#line 460 "platform"
return R.Get(window_2, KG.k_innerWidth);
}
#line 460 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 460 "platform"
b_1220 = R.Get(th5078, KG.k__box);
#line 460 "platform"
return (R.T(b_1220) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.Get(b_1220, KG.k_pw)) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_clientHeight, R.Fn("get clientHeight", 0, (V th5079) => {
V b_1221 = default;
#line 461 "platform"
if (R.SEq(th5079, R.Get(document_385, KG.k_documentElement)))
{
#line 461 "platform"
return R.Get(window_2, KG.k_innerHeight);
}
#line 461 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 461 "platform"
b_1221 = R.Get(th5079, KG.k__box);
#line 461 "platform"
return (R.T(b_1221) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.Get(b_1221, KG.k_ph)) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_clientLeft, R.Fn("get clientLeft", 0, (V th5080) => {
#line 462 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 462 "platform"
return (R.T(R.Get(th5080, KG.k__box)) ? R.Get(R.Get(th5080, KG.k__box), KG.k_blw) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_clientTop, R.Fn("get clientTop", 0, (V th5081) => {
#line 462 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 462 "platform"
return (R.T(R.Get(th5081, KG.k__box)) ? R.Get(R.Get(th5081, KG.k__box), KG.k_btw) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_scrollWidth, R.Fn("get scrollWidth", 0, (V th5082) => {
V _t5083 = default;
V b_1222 = default;
#line 463 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 463 "platform"
b_1222 = R.Get(th5082, KG.k__box);
#line 463 "platform"
return (R.T(b_1222) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(b_1222, KG.k_pw), (R.T(_t5083 = R.Get(b_1222, KG.k_cw)) ? _t5083 : ((V)0)))) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_scrollHeight, R.Fn("get scrollHeight", 0, (V th5084) => {
V _t5085 = default;
V b_1223 = default;
#line 464 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 464 "platform"
b_1223 = R.Get(th5084, KG.k__box);
#line 464 "platform"
return (R.T(b_1223) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(b_1223, KG.k_ph), (R.T(_t5085 = R.Get(b_1223, KG.k_ch)) ? _t5085 : ((V)0)))) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_scrollTop, R.Fn("get scrollTop", 0, (V th5086) => {
#line 465 "platform"
return R.Get(th5086, KG.k_scrollTop_);
return V.Undef;
}));
R.Setter(_cls4997, false, KG.k_scrollTop, R.Fn("set scrollTop", 1, (V th5087, V v_1224) => {
V _t5088 = default, _t5089 = default;
V b_1225 = default;
V max_1226 = default;
#line 465 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 465 "platform"
b_1225 = R.Get(th5087, KG.k__box);
#line 465 "platform"
max_1226 = (R.T(b_1225) ? R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub((R.T(_t5088 = R.Get(b_1225, KG.k_ch)) ? _t5088 : ((V)0)), R.Get(b_1225, KG.k_ph))) : ((V)0));
#line 465 "platform"
v_1224 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, max_1226, (R.T(_t5089 = R.Pos(v_1224)) ? _t5089 : ((V)0))));
#line 465 "platform"
if (R.SNe(v_1224, R.Get(th5087, KG.k_scrollTop_)))
{
#line 465 "platform"
R.Set(th5087, KG.k_scrollTop_, v_1224);
#line 465 "platform"
R.Call(__touchPaint_262, V.Undef);
#line 465 "platform"
R.CallM(th5087, KG.k__fire2, R.New(Event_78, ((V)"scroll")));
}
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_scrollLeft, R.Fn("get scrollLeft", 0, (V th5090) => {
#line 466 "platform"
return R.Get(th5090, KG.k_scrollLeft_);
return V.Undef;
}));
R.Setter(_cls4997, false, KG.k_scrollLeft, R.Fn("set scrollLeft", 1, (V th5091, V v_1227) => {
V _t5092 = default, _t5093 = default;
V b_1228 = default;
V max_1229 = default;
#line 466 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 466 "platform"
b_1228 = R.Get(th5091, KG.k__box);
#line 466 "platform"
max_1229 = (R.T(b_1228) ? R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub((R.T(_t5092 = R.Get(b_1228, KG.k_cw)) ? _t5092 : ((V)0)), R.Get(b_1228, KG.k_pw))) : ((V)0));
#line 466 "platform"
v_1227 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, max_1229, (R.T(_t5093 = R.Pos(v_1227)) ? _t5093 : ((V)0))));
#line 466 "platform"
if (R.SNe(v_1227, R.Get(th5091, KG.k_scrollLeft_)))
{
#line 466 "platform"
R.Set(th5091, KG.k_scrollLeft_, v_1227);
#line 466 "platform"
R.Call(__touchPaint_262, V.Undef);
#line 466 "platform"
R.CallM(th5091, KG.k__fire2, R.New(Event_78, ((V)"scroll")));
}
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_scrollTo, R.Fn("scrollTo", 2, (V th5094, V x_1230, V y_1231) => {
#line 467 "platform"
if ((R.SEq(((V)R.TypeOf(x_1230)), ((V)"object")) && R.T(x_1230)))
{
#line 467 "platform"
if (!(R.Get(x_1230, KG.k_left)).IsUndef)
{
#line 467 "platform"
R.Set(th5094, KG.k_scrollLeft, R.Get(x_1230, KG.k_left));
}
#line 467 "platform"
if (!(R.Get(x_1230, KG.k_top)).IsUndef)
{
#line 467 "platform"
R.Set(th5094, KG.k_scrollTop, R.Get(x_1230, KG.k_top));
}
}
else
{
#line 467 "platform"
R.Set(th5094, KG.k_scrollLeft, x_1230);
#line 467 "platform"
R.Set(th5094, KG.k_scrollTop, y_1231);
}
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_scrollBy, R.Fn("scrollBy", 2, (V th5095, V x_1232, V y_1233) => {
V _t5096 = default, _t5097 = default, _t5098 = default, _t5099 = default;
#line 468 "platform"
if ((R.SEq(((V)R.TypeOf(x_1232)), ((V)"object")) && R.T(x_1232)))
{
#line 468 "platform"
R.CallM(th5095, KG.k_scrollTo, ((V)JsObject.New().P(KG.k_left, R.Add(R.Get(th5095, KG.k_scrollLeft), (R.T(_t5096 = R.Get(x_1232, KG.k_left)) ? _t5096 : ((V)0)))).P(KG.k_top, R.Add(R.Get(th5095, KG.k_scrollTop), (R.T(_t5097 = R.Get(x_1232, KG.k_top)) ? _t5097 : ((V)0))))));
}
else
{
#line 468 "platform"
R.CallM(th5095, KG.k_scrollTo, R.Add(R.Get(th5095, KG.k_scrollLeft), (R.T(_t5098 = x_1232) ? _t5098 : ((V)0))), R.Add(R.Get(th5095, KG.k_scrollTop), (R.T(_t5099 = y_1233) ? _t5099 : ((V)0))));
}
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_scrollIntoView, R.Fn("scrollIntoView", 0, (V th5100) => {
V p_1234 = default;
V b_1235 = default;
#line 469 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 469 "platform"
p_1234 = R.Get(th5100, KG.k_parentNode);
#line 469 "platform"
b_1235 = R.Get(th5100, KG.k__box);
#line 469 "platform"
if (!R.T(b_1235))
{
#line 469 "platform"
return V.Undef;
}
#line 469 "platform"
while ((R.T(p_1234) && R.SEq(R.Get(p_1234, KG.k_nodeType), ((V)1))))
{
V pb_1236 = default;
V cs_1237 = default;
#line 469 "platform"
pb_1236 = R.Get(p_1234, KG.k__box);
cs_1237 = R.Get(p_1234, KG.k__cs);
#line 469 "platform"
if (((R.T(pb_1236) && R.T(cs_1237)) && (R.SEq(R.Get(cs_1237, KG.k_overflowY), ((V)"auto")) || R.SEq(R.Get(cs_1237, KG.k_overflowY), ((V)"scroll")))))
{
V top_1238 = default;
#line 469 "platform"
top_1238 = R.Add(R.Sub(R.Sub(R.Get(b_1235, KG.k_by), R.Get(pb_1236, KG.k_by)), R.Get(pb_1236, KG.k_btw)), R.Get(p_1234, KG.k_scrollTop_));
#line 469 "platform"
if (R.Lt(top_1238, R.Get(p_1234, KG.k_scrollTop_)))
{
#line 469 "platform"
R.Set(p_1234, KG.k_scrollTop, top_1238);
}
else
{
#line 469 "platform"
if (R.Gt(R.Add(top_1238, R.Get(b_1235, KG.k_bh)), R.Add(R.Get(p_1234, KG.k_scrollTop_), R.Get(pb_1236, KG.k_ph))))
{
#line 469 "platform"
R.Set(p_1234, KG.k_scrollTop, R.Sub(R.Add(top_1238, R.Get(b_1235, KG.k_bh)), R.Get(pb_1236, KG.k_ph)));
}
}
}
#line 469 "platform"
p_1234 = R.Get(p_1234, KG.k_parentNode);
}
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_focus, R.Fn("focus", 0, (V th5101) => {
#line 470 "platform"
R.Call(__setFocus_140, V.Undef, th5101);
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_blur, R.Fn("blur", 0, (V th5102) => {
#line 470 "platform"
if (R.SEq(R.Get(document_385, KG.k_activeElement), th5102))
{
#line 470 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_click, R.Fn("click", 0, (V th5103) => {
V ev_1239 = default;
#line 471 "platform"
if (R.T(R.Get(th5103, KG.k_disabled)))
{
#line 471 "platform"
return V.Undef;
}
#line 471 "platform"
ev_1239 = R.New(MouseEvent_80, ((V)"click"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True)));
#line 471 "platform"
R.Set(ev_1239, KG.k_pointerType, ((V)""));
#line 471 "platform"
R.CallM(th5103, KG.k_dispatchEvent, ev_1239);
#line 471 "platform"
if (!R.T(R.Get(ev_1239, KG.k_defaultPrevented)))
{
#line 471 "platform"
if (R.T(R.Get(th5103, KG.k__activate))) {
R.CallM(th5103, KG.k__activate);
}
}
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_setPointerCapture, R.Fn("setPointerCapture", 1, (V th5104, V id_1240) => {
#line 472 "platform"
R.CallM(__pointerCapture_141, KG.k_set, id_1240, th5104);
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_releasePointerCapture, R.Fn("releasePointerCapture", 1, (V th5105, V id_1241) => {
#line 472 "platform"
if (R.SEq(R.CallM(__pointerCapture_141, KG.k_get, id_1241), th5105))
{
#line 472 "platform"
R.CallM(__pointerCapture_141, KG.k_delete, id_1241);
#line 472 "platform"
R.CallM(th5105, KG.k__fire2, R.New(PointerEvent_81, ((V)"lostpointercapture"), ((V)JsObject.New().P(KG.k_pointerId, id_1241))));
}
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_hasPointerCapture, R.Fn("hasPointerCapture", 1, (V th5106, V id_1242) => {
#line 472 "platform"
return V.Bool(R.SEq(R.CallM(__pointerCapture_141, KG.k_get, id_1242), th5106));
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_animate, R.Fn("animate", 0, (V th5107) => {
#line 473 "platform"
return ((V)JsObject.New().P(KG.k_finished, R.CallM(GL.c_Promise.Get(), KG.k_resolve)).P(KG.k_cancel, R.Ctor(R.Fn("cancel", 0, (V th5108) => {
return V.Undef;
}))).P(KG.k_play, R.Ctor(R.Fn("play", 0, (V th5109) => {
return V.Undef;
}))).P(KG.k_pause, R.Ctor(R.Fn("pause", 0, (V th5110) => {
return V.Undef;
}))).P(KG.k_onfinish, V.Null));
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_getAnimations, R.Fn("getAnimations", 0, (V th5111) => {
#line 474 "platform"
return ((V)R.Arr());
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_requestFullscreen, R.Fn("requestFullscreen", 0, (V th5112) => {
#line 475 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_webkitRequestFullscreen, R.Fn("webkitRequestFullscreen", 0, (V th5113) => {
#line 475 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Getter(_cls4997, false, KG.k_isContentEditable, R.Fn("get isContentEditable", 0, (V th5114) => {
#line 476 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4997, false, KG.k_attachShadow, R.Fn("attachShadow", 0, (V th5115) => {
#line 477 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"NotSupportedError"), ((V)"NotSupportedError")));
return V.Undef;
}));
Element_109 = _cls4997;
}
#line 479 "platform"
{
V _par5116 = V.Undef;
JsFunction _cls5116 = R.Class(R.Fn("DOMRect", 4, (V th5117, V[] args5117) => {
V x_1243 = default;
V y_1244 = default;
V w_1245 = default;
V h_1246 = default;
x_1243 = R.Arg(args5117, 0);
y_1244 = R.Arg(args5117, 1);
w_1245 = R.Arg(args5117, 2);
h_1246 = R.Arg(args5117, 3);
#line 479 "platform"
R.Set(th5117, KG.k_x, x_1243);
#line 479 "platform"
R.Set(th5117, KG.k_y, y_1244);
#line 479 "platform"
R.Set(th5117, KG.k_width, w_1245);
#line 479 "platform"
R.Set(th5117, KG.k_height, h_1246);
#line 479 "platform"
R.Set(th5117, KG.k_left, (R.Lt(w_1245, ((V)0)) ? R.Add(x_1243, w_1245) : x_1243));
#line 479 "platform"
R.Set(th5117, KG.k_top, (R.Lt(h_1246, ((V)0)) ? R.Add(y_1244, h_1246) : y_1244));
#line 479 "platform"
R.Set(th5117, KG.k_right, (R.Lt(w_1245, ((V)0)) ? x_1243 : R.Add(x_1243, w_1245)));
#line 479 "platform"
R.Set(th5117, KG.k_bottom, (R.Lt(h_1246, ((V)0)) ? y_1244 : R.Add(y_1244, h_1246)));
return V.Undef;
}), _par5116);
R.Method(_cls5116, false, KG.k_toJSON, R.Fn("toJSON", 0, (V th5118) => {
#line 479 "platform"
return ((V)JsObject.New().P(KG.k_x, R.Get(th5118, KG.k_x)).P(KG.k_y, R.Get(th5118, KG.k_y)).P(KG.k_width, R.Get(th5118, KG.k_width)).P(KG.k_height, R.Get(th5118, KG.k_height)).P(KG.k_top, R.Get(th5118, KG.k_top)).P(KG.k_left, R.Get(th5118, KG.k_left)).P(KG.k_right, R.Get(th5118, KG.k_right)).P(KG.k_bottom, R.Get(th5118, KG.k_bottom)));
return V.Undef;
}));
DOMRect_110 = _cls5116;
}
#line 480 "platform"
{
V _par5119 = Element_109;
JsFunction _cls5119 = R.Class(R.Fn("HTMLElement", 0, (V th5119, V[] a5119) => { R.SuperCall(_par5119, th5119, a5119); return V.Undef; }), _par5119);
HTMLElement_111 = _cls5119;
}
#line 481 "platform"
{
V _par5120 = HTMLElement_111;
JsFunction _cls5120 = R.Class(R.Fn("HTMLCanvasElement", 0, (V th5121, V[] args5121) => {
#line 482 "platform"
R.SuperCall(_par5120, th5121, ((V)"canvas"));
#line 482 "platform"
R.Call(__canvasInit_73, V.Undef, th5121);
return V.Undef;
}), _par5120);
R.Getter(_cls5120, false, KG.k_width, R.Fn("get width", 0, (V th5122) => {
#line 483 "platform"
return R.Get(th5122, KG.k__w);
return V.Undef;
}));
R.Setter(_cls5120, false, KG.k_width, R.Fn("set width", 1, (V th5123, V v_1247) => {
#line 483 "platform"
v_1247 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.BitOr(R.Pos(v_1247), ((V)0)));
#line 483 "platform"
R.Set(th5123, KG.k__w, v_1247);
#line 483 "platform"
R.CallM(R.Get(th5123, KG.k__attrs), KG.k_set, ((V)"width"), R.Call(GL.c_String.Get(), V.Undef, v_1247));
#line 483 "platform"
R.CallM(th5123, KG.k__resize);
#line 483 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls5120, false, KG.k_height, R.Fn("get height", 0, (V th5124) => {
#line 484 "platform"
return R.Get(th5124, KG.k__h);
return V.Undef;
}));
R.Setter(_cls5120, false, KG.k_height, R.Fn("set height", 1, (V th5125, V v_1248) => {
#line 484 "platform"
v_1248 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.BitOr(R.Pos(v_1248), ((V)0)));
#line 484 "platform"
R.Set(th5125, KG.k__h, v_1248);
#line 484 "platform"
R.CallM(R.Get(th5125, KG.k__attrs), KG.k_set, ((V)"height"), R.Call(GL.c_String.Get(), V.Undef, v_1248));
#line 484 "platform"
R.CallM(th5125, KG.k__resize);
#line 484 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Method(_cls5120, false, KG.k__attrChanged, R.Fn("_attrChanged", 1, (V th5126, V n_1249) => {
#line 485 "platform"
if ((R.SEq(n_1249, ((V)"width")) || R.SEq(n_1249, ((V)"height"))))
{
V v_1250 = default;
V d_1251 = default;
V x_1252 = default;
#line 485 "platform"
v_1250 = R.CallM(th5126, KG.k_getAttribute, n_1249);
#line 485 "platform"
d_1251 = (R.SEq(n_1249, ((V)"width")) ? ((V)300) : ((V)150));
#line 485 "platform"
x_1252 = ((v_1250).IsNull ? d_1251 : (R.T(R.CallM(((V)R.Re("^\\d+$", "")), KG.k_test, R.CallM(v_1250, KG.k_trim))) ? R.Pos(R.CallM(v_1250, KG.k_trim)) : d_1251));
#line 485 "platform"
if (R.SEq(n_1249, ((V)"width")))
{
#line 485 "platform"
R.Set(th5126, KG.k__w, x_1252);
}
else
{
#line 485 "platform"
R.Set(th5126, KG.k__h, x_1252);
}
#line 485 "platform"
R.CallM(th5126, KG.k__resize);
}
return V.Undef;
}));
R.Method(_cls5120, false, KG.k__resize, R.Fn("_resize", 0, (V th5127) => {
#line 486 "platform"
R.Call(__grow_47, V.Undef, ((V)4));
#line 486 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_RESIZE));
#line 486 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th5127, KG.k__cid));
#line 486 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th5127, KG.k__w));
#line 486 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th5127, KG.k__h));
#line 486 "platform"
__curSel_46 = R.Get(th5127, KG.k__cid);
#line 486 "platform"
if (R.T(R.Get(th5127, KG.k__ctx)))
{
#line 486 "platform"
R.CallM(R.Get(th5127, KG.k__ctx), KG.k__reset);
}
#line 486 "platform"
R.Set(th5127, KG.k__touched, V.True);
return V.Undef;
}));
R.Method(_cls5120, false, KG.k_getContext, R.Fn("getContext", 2, (V th5128, V t_1253, V o_1254) => {
#line 487 "platform"
if (R.SNe(t_1253, ((V)"2d")))
{
#line 487 "platform"
return V.Null;
}
#line 487 "platform"
if (!R.T(R.Get(th5128, KG.k__ctx)))
{
#line 487 "platform"
R.Set(th5128, KG.k__ctx, R.New(CanvasRenderingContext2D_69, th5128));
#line 487 "platform"
if ((R.T(o_1254) && R.SEq(R.Get(o_1254, KG.k_alpha), V.False)))
{
#line 487 "platform"
R.Set(th5128, KG.k__alpha, V.False);
#line 487 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 487 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_DIRECT));
#line 487 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th5128, KG.k__cid));
}
}
#line 487 "platform"
return R.Get(th5128, KG.k__ctx);
return V.Undef;
}));
R.Method(_cls5120, false, KG.k_toDataURL, R.Fn("toDataURL", 0, (V th5129) => {
#line 488 "platform"
R.Call(__flushCanvas_50, V.Undef);
#line 488 "platform"
return R.CallM(__H_1, KG.k_toDataURL, R.Get(th5129, KG.k__cid));
return V.Undef;
}));
R.Method(_cls5120, false, KG.k_toBlob, R.Fn("toBlob", 1, (V th5130, V cb_1255) => {
V u_1256 = default;
#line 489 "platform"
u_1256 = R.CallM(th5130, KG.k_toDataURL);
#line 489 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5131) => {
return R.Call(cb_1255, V.Undef, R.New(Blob_24, ((V)R.Arr(u_1256)), ((V)JsObject.New().P(KG.k_type, ((V)"image/png")))));
})), ((V)0));
return V.Undef;
}));
R.Method(_cls5120, false, KG.k_transferControlToOffscreen, R.Fn("transferControlToOffscreen", 0, (V th5132) => {
#line 490 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"NotSupportedError"), ((V)"NotSupportedError")));
return V.Undef;
}));
HTMLCanvasElement_112 = _cls5120;
}
#line 492 "platform"
{
V _par5133 = HTMLElement_111;
JsFunction _cls5133 = R.Class(R.Fn("HTMLInputElement", 0, (V th5134, V[] args5134) => {
#line 493 "platform"
R.SuperCall(_par5133, th5134, ((V)"input"));
#line 493 "platform"
R.Set(th5134, KG.k__value, V.Null);
#line 493 "platform"
R.Set(th5134, KG.k__checked, V.Null);
return V.Undef;
}), _par5133);
R.Getter(_cls5133, false, KG.k_type, R.Fn("get type", 0, (V th5135) => {
V _t5136 = default;
#line 494 "platform"
return R.CallM((R.T(_t5136 = R.CallM(th5135, KG.k_getAttribute, ((V)"type"))) ? _t5136 : ((V)"text")), KG.k_toLowerCase);
return V.Undef;
}));
R.Setter(_cls5133, false, KG.k_type, R.Fn("set type", 1, (V th5137, V v_1257) => {
#line 494 "platform"
R.CallM(th5137, KG.k_setAttribute, ((V)"type"), v_1257);
return V.Undef;
}));
R.Getter(_cls5133, false, KG.k_value, R.Fn("get value", 0, (V th5138) => {
V a_1258 = default;
#line 495 "platform"
if (!(R.Get(th5138, KG.k__value)).IsNull)
{
#line 495 "platform"
return R.Get(th5138, KG.k__value);
}
#line 495 "platform"
a_1258 = R.CallM(th5138, KG.k_getAttribute, ((V)"value"));
#line 495 "platform"
if (R.SEq(R.Get(th5138, KG.k_type), ((V)"range")))
{
#line 495 "platform"
return R.Call(GL.c_String.Get(), V.Undef, R.CallM(th5138, KG.k__clampRange, ((a_1258).IsNull ? V.NaN : R.Pos(a_1258))));
}
#line 495 "platform"
if ((R.SEq(R.Get(th5138, KG.k_type), ((V)"checkbox")) || R.SEq(R.Get(th5138, KG.k_type), ((V)"radio"))))
{
#line 495 "platform"
return ((a_1258).IsNull ? ((V)"on") : a_1258);
}
#line 495 "platform"
return ((a_1258).IsNull ? ((V)"") : a_1258);
return V.Undef;
}));
R.Setter(_cls5133, false, KG.k_value, R.Fn("set value", 1, (V th5139, V v_1259) => {
#line 496 "platform"
v_1259 = ((v_1259).IsNullish ? ((V)"") : R.Call(GL.c_String.Get(), V.Undef, v_1259));
#line 496 "platform"
if (R.SEq(R.Get(th5139, KG.k_type), ((V)"range")))
{
#line 496 "platform"
v_1259 = R.Call(GL.c_String.Get(), V.Undef, R.CallM(th5139, KG.k__clampRange, R.Pos(v_1259)));
}
#line 496 "platform"
if ((R.SEq(R.Get(th5139, KG.k_type), ((V)"text")) || !R.T(R.CallM(th5139, KG.k_hasAttribute, ((V)"type")))))
{
#line 496 "platform"
v_1259 = R.CallM(v_1259, KG.k_replace, ((V)R.Re("[\\r\\n]", "g")), ((V)""));
}
#line 496 "platform"
R.Set(th5139, KG.k__value, v_1259);
#line 496 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Method(_cls5133, false, KG.k__clampRange, R.Fn("_clampRange", 1, (V th5140, V n_1260) => {
V _t5141 = default;
V mn_1261 = default;
V mx_1262 = default;
V stp_1263 = default;
#line 497 "platform"
mn_1261 = (R.SEq(R.Get(th5140, KG.k_min), ((V)"")) ? ((V)0) : R.Pos(R.Get(th5140, KG.k_min)));
mx_1262 = (R.SEq(R.Get(th5140, KG.k_max), ((V)"")) ? ((V)100) : R.Pos(R.Get(th5140, KG.k_max)));
stp_1263 = ((R.SEq(R.Get(th5140, KG.k_step), ((V)"")) || R.SEq(R.Get(th5140, KG.k_step), ((V)"any"))) ? ((V)1) : (R.T(_t5141 = R.Pos(R.Get(th5140, KG.k_step))) ? _t5141 : ((V)1)));
#line 497 "platform"
if (R.T(R.Call(GL.c_isNaN.Get(), V.Undef, n_1260)))
{
#line 497 "platform"
n_1260 = (R.Lt(mx_1262, mn_1261) ? mn_1261 : R.Add(mn_1261, R.Div(R.Sub(mx_1262, mn_1261), ((V)2))));
}
#line 497 "platform"
n_1260 = R.Add(R.Mul(R.CallM(GL.c_Math.Get(), KG.k_round, R.Div(R.Sub(n_1260, mn_1261), stp_1263)), stp_1263), mn_1261);
#line 497 "platform"
if (R.Gt(n_1260, mx_1262))
{
#line 497 "platform"
n_1260 = mx_1262;
}
#line 497 "platform"
if (R.Lt(n_1260, mn_1261))
{
#line 497 "platform"
n_1260 = mn_1261;
}
#line 497 "platform"
return R.Pos(R.CallM(n_1260, KG.k_toFixed, ((V)10)));
return V.Undef;
}));
R.Getter(_cls5133, false, KG.k_valueAsNumber, R.Fn("get valueAsNumber", 0, (V th5142) => {
#line 498 "platform"
return R.Pos(R.Get(th5142, KG.k_value));
return V.Undef;
}));
R.Setter(_cls5133, false, KG.k_valueAsNumber, R.Fn("set valueAsNumber", 1, (V th5143, V v_1264) => {
#line 498 "platform"
R.Set(th5143, KG.k_value, R.Call(GL.c_String.Get(), V.Undef, v_1264));
return V.Undef;
}));
R.Getter(_cls5133, false, KG.k_defaultValue, R.Fn("get defaultValue", 0, (V th5144) => {
V _t5145 = default;
#line 499 "platform"
return (R.T(_t5145 = R.CallM(th5144, KG.k_getAttribute, ((V)"value"))) ? _t5145 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5133, false, KG.k_defaultValue, R.Fn("set defaultValue", 1, (V th5146, V v_1265) => {
#line 499 "platform"
R.CallM(th5146, KG.k_setAttribute, ((V)"value"), v_1265);
return V.Undef;
}));
R.Getter(_cls5133, false, KG.k_checked, R.Fn("get checked", 0, (V th5147) => {
#line 500 "platform"
return (!(R.Get(th5147, KG.k__checked)).IsNull ? R.Get(th5147, KG.k__checked) : R.CallM(th5147, KG.k_hasAttribute, ((V)"checked")));
return V.Undef;
}));
R.Setter(_cls5133, false, KG.k_checked, R.Fn("set checked", 1, (V th5148, V v_1266) => {
#line 500 "platform"
R.Set(th5148, KG.k__checked, V.Bool(!!R.T(v_1266)));
#line 500 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls5133, false, KG.k_disabled, R.Fn("get disabled", 0, (V th5149) => {
#line 501 "platform"
return R.CallM(th5149, KG.k_hasAttribute, ((V)"disabled"));
return V.Undef;
}));
R.Setter(_cls5133, false, KG.k_disabled, R.Fn("set disabled", 1, (V th5150, V v_1267) => {
#line 501 "platform"
R.CallM(th5150, KG.k_toggleAttribute, ((V)"disabled"), V.Bool(!!R.T(v_1267)));
return V.Undef;
}));
R.Getter(_cls5133, false, KG.k_min, R.Fn("get min", 0, (V th5151) => {
V _t5152 = default;
#line 502 "platform"
return (R.T(_t5152 = R.CallM(th5151, KG.k_getAttribute, ((V)"min"))) ? _t5152 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5133, false, KG.k_min, R.Fn("set min", 1, (V th5153, V v_1268) => {
#line 502 "platform"
R.CallM(th5153, KG.k_setAttribute, ((V)"min"), v_1268);
return V.Undef;
}));
R.Getter(_cls5133, false, KG.k_max, R.Fn("get max", 0, (V th5154) => {
V _t5155 = default;
#line 502 "platform"
return (R.T(_t5155 = R.CallM(th5154, KG.k_getAttribute, ((V)"max"))) ? _t5155 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5133, false, KG.k_max, R.Fn("set max", 1, (V th5156, V v_1269) => {
#line 502 "platform"
R.CallM(th5156, KG.k_setAttribute, ((V)"max"), v_1269);
return V.Undef;
}));
R.Getter(_cls5133, false, KG.k_step, R.Fn("get step", 0, (V th5157) => {
V _t5158 = default;
#line 502 "platform"
return (R.T(_t5158 = R.CallM(th5157, KG.k_getAttribute, ((V)"step"))) ? _t5158 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5133, false, KG.k_step, R.Fn("set step", 1, (V th5159, V v_1270) => {
#line 502 "platform"
R.CallM(th5159, KG.k_setAttribute, ((V)"step"), v_1270);
return V.Undef;
}));
R.Getter(_cls5133, false, KG.k_placeholder, R.Fn("get placeholder", 0, (V th5160) => {
V _t5161 = default;
#line 503 "platform"
return (R.T(_t5161 = R.CallM(th5160, KG.k_getAttribute, ((V)"placeholder"))) ? _t5161 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5133, false, KG.k_placeholder, R.Fn("set placeholder", 1, (V th5162, V v_1271) => {
#line 503 "platform"
R.CallM(th5162, KG.k_setAttribute, ((V)"placeholder"), v_1271);
return V.Undef;
}));
R.Getter(_cls5133, false, KG.k_maxLength, R.Fn("get maxLength", 0, (V th5163) => {
V v_1272 = default;
#line 504 "platform"
v_1272 = R.CallM(th5163, KG.k_getAttribute, ((V)"maxlength"));
#line 504 "platform"
return ((v_1272).IsNull ? ((V)(-1)) : R.Pos(v_1272));
return V.Undef;
}));
R.Setter(_cls5133, false, KG.k_maxLength, R.Fn("set maxLength", 1, (V th5164, V v_1273) => {
#line 504 "platform"
R.CallM(th5164, KG.k_setAttribute, ((V)"maxlength"), v_1273);
return V.Undef;
}));
R.Getter(_cls5133, false, KG.k_name, R.Fn("get name", 0, (V th5165) => {
V _t5166 = default;
#line 505 "platform"
return (R.T(_t5166 = R.CallM(th5165, KG.k_getAttribute, ((V)"name"))) ? _t5166 : ((V)""));
return V.Undef;
}));
R.Method(_cls5133, false, KG.k_select, R.Fn("select", 0, (V th5167) => {
#line 506 "platform"
R.CallM(th5167, KG.k_focus);
return V.Undef;
}));
R.Method(_cls5133, false, KG.k_setSelectionRange, R.Fn("setSelectionRange", 0, (V th5168) => {
return V.Undef;
}));
R.Method(_cls5133, false, KG.k__activate, R.Fn("_activate", 0, (V th5169) => {
#line 507 "platform"
if (R.SEq(R.Get(th5169, KG.k_type), ((V)"checkbox")))
{
#line 507 "platform"
R.Set(th5169, KG.k_checked, V.Bool(!R.T(R.Get(th5169, KG.k_checked))));
#line 507 "platform"
R.CallM(th5169, KG.k_dispatchEvent, R.New(Event_78, ((V)"input"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 507 "platform"
R.CallM(th5169, KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
}
return V.Undef;
}));
HTMLInputElement_113 = _cls5133;
}
#line 509 "platform"
{
V _par5170 = HTMLElement_111;
JsFunction _cls5170 = R.Class(R.Fn("HTMLButtonElement", 0, (V th5171, V[] args5171) => {
#line 509 "platform"
R.SuperCall(_par5170, th5171, ((V)"button"));
return V.Undef;
}), _par5170);
R.Getter(_cls5170, false, KG.k_disabled, R.Fn("get disabled", 0, (V th5172) => {
#line 509 "platform"
return R.CallM(th5172, KG.k_hasAttribute, ((V)"disabled"));
return V.Undef;
}));
R.Setter(_cls5170, false, KG.k_disabled, R.Fn("set disabled", 1, (V th5173, V v_1274) => {
#line 509 "platform"
R.CallM(th5173, KG.k_toggleAttribute, ((V)"disabled"), V.Bool(!!R.T(v_1274)));
return V.Undef;
}));
R.Getter(_cls5170, false, KG.k_type, R.Fn("get type", 0, (V th5174) => {
V _t5175 = default;
#line 509 "platform"
return (R.T(_t5175 = R.CallM(th5174, KG.k_getAttribute, ((V)"type"))) ? _t5175 : ((V)"submit"));
return V.Undef;
}));
R.Setter(_cls5170, false, KG.k_type, R.Fn("set type", 1, (V th5176, V v_1275) => {
#line 509 "platform"
R.CallM(th5176, KG.k_setAttribute, ((V)"type"), v_1275);
return V.Undef;
}));
R.Getter(_cls5170, false, KG.k_value, R.Fn("get value", 0, (V th5177) => {
V _t5178 = default;
#line 509 "platform"
return (R.T(_t5178 = R.CallM(th5177, KG.k_getAttribute, ((V)"value"))) ? _t5178 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5170, false, KG.k_value, R.Fn("set value", 1, (V th5179, V v_1276) => {
#line 509 "platform"
R.CallM(th5179, KG.k_setAttribute, ((V)"value"), v_1276);
return V.Undef;
}));
HTMLButtonElement_114 = _cls5170;
}
#line 510 "platform"
{
V _par5180 = HTMLElement_111;
JsFunction _cls5180 = R.Class(R.Fn("HTMLOptionElement", 0, (V th5181, V[] args5181) => {
#line 510 "platform"
R.SuperCall(_par5180, th5181, ((V)"option"));
#line 510 "platform"
R.Set(th5181, KG.k__selected, V.Null);
return V.Undef;
}), _par5180);
R.Getter(_cls5180, false, KG.k_value, R.Fn("get value", 0, (V th5182) => {
V v_1277 = default;
#line 511 "platform"
v_1277 = R.CallM(th5182, KG.k_getAttribute, ((V)"value"));
#line 511 "platform"
return ((v_1277).IsNull ? R.CallM(R.Get(th5182, KG.k_textContent), KG.k_trim) : v_1277);
return V.Undef;
}));
R.Setter(_cls5180, false, KG.k_value, R.Fn("set value", 1, (V th5183, V v_1278) => {
#line 511 "platform"
R.CallM(th5183, KG.k_setAttribute, ((V)"value"), v_1278);
return V.Undef;
}));
R.Getter(_cls5180, false, KG.k_text, R.Fn("get text", 0, (V th5184) => {
#line 512 "platform"
return R.Get(th5184, KG.k_textContent);
return V.Undef;
}));
R.Setter(_cls5180, false, KG.k_text, R.Fn("set text", 1, (V th5185, V v_1279) => {
#line 512 "platform"
R.Set(th5185, KG.k_textContent, v_1279);
return V.Undef;
}));
R.Getter(_cls5180, false, KG.k_selected, R.Fn("get selected", 0, (V th5186) => {
#line 513 "platform"
if (!(R.Get(th5186, KG.k__selected)).IsNull)
{
#line 513 "platform"
return R.Get(th5186, KG.k__selected);
}
#line 513 "platform"
return R.CallM(th5186, KG.k_hasAttribute, ((V)"selected"));
return V.Undef;
}));
R.Setter(_cls5180, false, KG.k_selected, R.Fn("set selected", 1, (V th5187, V v_1280) => {
V s_1281 = default;
#line 513 "platform"
s_1281 = R.CallM(th5187, KG.k_closest, ((V)"select"));
#line 513 "platform"
if ((R.T(s_1281) && R.T(v_1280)))
{
#line 513 "platform"
{
foreach (V _it5188 in R.Iter(R.Get(s_1281, KG.k_options)))
{
V o_1282 = default;
o_1282 = _it5188;
{
#line 513 "platform"
R.Set(o_1282, KG.k__selected, V.False);
}
}
}
}
#line 513 "platform"
R.Set(th5187, KG.k__selected, V.Bool(!!R.T(v_1280)));
#line 513 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls5180, false, KG.k_disabled, R.Fn("get disabled", 0, (V th5189) => {
#line 514 "platform"
return R.CallM(th5189, KG.k_hasAttribute, ((V)"disabled"));
return V.Undef;
}));
R.Getter(_cls5180, false, KG.k_index, R.Fn("get index", 0, (V th5190) => {
V s_1283 = default;
#line 514 "platform"
s_1283 = R.CallM(th5190, KG.k_closest, ((V)"select"));
#line 514 "platform"
return (R.T(s_1283) ? R.CallM(R.Get(s_1283, KG.k_options), KG.k_indexOf, th5190) : ((V)0));
return V.Undef;
}));
HTMLOptionElement_115 = _cls5180;
}
#line 515 "platform"
{
V _par5191 = HTMLElement_111;
JsFunction _cls5191 = R.Class(R.Fn("HTMLSelectElement", 0, (V th5192, V[] args5192) => {
#line 515 "platform"
R.SuperCall(_par5191, th5192, ((V)"select"));
return V.Undef;
}), _par5191);
R.Getter(_cls5191, false, KG.k_options, R.Fn("get options", 0, (V th5193) => {
V r_1284 = default;
#line 516 "platform"
r_1284 = R.CallM(th5193, KG.k_querySelectorAll, ((V)"option"));
#line 516 "platform"
R.Set(r_1284, KG.k_add, ((V)R.Fn("", 1, (V _ath5194, V o_1285) => {
return R.CallM(th5193, KG.k_appendChild, o_1285);
})));
#line 516 "platform"
return r_1284;
return V.Undef;
}));
R.Getter(_cls5191, false, KG.k_selectedIndex, R.Fn("get selectedIndex", 0, (V th5195) => {
V o_1286 = default;
V idx_1287 = default;
#line 517 "platform"
o_1286 = R.Get(th5195, KG.k_options);
#line 517 "platform"
idx_1287 = ((V)(-1));
#line 517 "platform"
{
V i_1288 = default;
i_1288 = ((V)0);
for (; R.Lt(i_1288, R.Get(o_1286, KG.k_length)); R.PostInc(ref i_1288, 1))
{
#line 517 "platform"
if (R.SEq(R.Get(R.GetI(o_1286, i_1288), KG.k__selected), V.True))
{
#line 517 "platform"
return i_1288;
}
}
}
#line 517 "platform"
{
V i_1289 = default;
i_1289 = ((V)0);
for (; R.Lt(i_1289, R.Get(o_1286, KG.k_length)); R.PostInc(ref i_1289, 1))
{
#line 517 "platform"
if (((R.Get(R.GetI(o_1286, i_1289), KG.k__selected)).IsNull && R.T(R.CallM(R.GetI(o_1286, i_1289), KG.k_hasAttribute, ((V)"selected")))))
{
#line 517 "platform"
idx_1287 = i_1289;
}
}
}
#line 517 "platform"
return (R.Ge(idx_1287, ((V)0)) ? idx_1287 : (R.T(R.Get(o_1286, KG.k_length)) ? ((V)0) : ((V)(-1))));
return V.Undef;
}));
R.Setter(_cls5191, false, KG.k_selectedIndex, R.Fn("set selectedIndex", 1, (V th5196, V i_1290) => {
V o_1291 = default;
#line 518 "platform"
o_1291 = R.Get(th5196, KG.k_options);
#line 518 "platform"
{
V k_1292 = default;
k_1292 = ((V)0);
for (; R.Lt(k_1292, R.Get(o_1291, KG.k_length)); R.PostInc(ref k_1292, 1))
{
#line 518 "platform"
R.Set(R.GetI(o_1291, k_1292), KG.k__selected, V.Bool(R.SEq(k_1292, i_1290)));
}
}
#line 518 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls5191, false, KG.k_value, R.Fn("get value", 0, (V th5197) => {
V i_1293 = default;
#line 519 "platform"
i_1293 = R.Get(th5197, KG.k_selectedIndex);
#line 519 "platform"
return (R.Ge(i_1293, ((V)0)) ? R.Get(R.GetI(R.Get(th5197, KG.k_options), i_1293), KG.k_value) : ((V)""));
return V.Undef;
}));
R.Setter(_cls5191, false, KG.k_value, R.Fn("set value", 1, (V th5198, V v_1294) => {
V o_1295 = default;
V f_1296 = default;
#line 519 "platform"
o_1295 = R.Get(th5198, KG.k_options);
#line 519 "platform"
f_1296 = ((V)(-1));
#line 519 "platform"
{
V k_1297 = default;
k_1297 = ((V)0);
for (; R.Lt(k_1297, R.Get(o_1295, KG.k_length)); R.PostInc(ref k_1297, 1))
{
#line 519 "platform"
if (R.SEq(R.Get(R.GetI(o_1295, k_1297), KG.k_value), R.Call(GL.c_String.Get(), V.Undef, v_1294)))
{
#line 519 "platform"
f_1296 = k_1297;
#line 519 "platform"
break;
}
}
}
#line 519 "platform"
R.Set(th5198, KG.k_selectedIndex, f_1296);
return V.Undef;
}));
R.Getter(_cls5191, false, KG.k_selectedOptions, R.Fn("get selectedOptions", 0, (V th5199) => {
V i_1298 = default;
#line 520 "platform"
i_1298 = R.Get(th5199, KG.k_selectedIndex);
#line 520 "platform"
return (R.Ge(i_1298, ((V)0)) ? ((V)R.Arr(R.GetI(R.Get(th5199, KG.k_options), i_1298))) : ((V)R.Arr()));
return V.Undef;
}));
R.Getter(_cls5191, false, KG.k_disabled, R.Fn("get disabled", 0, (V th5200) => {
#line 521 "platform"
return R.CallM(th5200, KG.k_hasAttribute, ((V)"disabled"));
return V.Undef;
}));
R.Setter(_cls5191, false, KG.k_disabled, R.Fn("set disabled", 1, (V th5201, V v_1299) => {
#line 521 "platform"
R.CallM(th5201, KG.k_toggleAttribute, ((V)"disabled"), V.Bool(!!R.T(v_1299)));
return V.Undef;
}));
R.Getter(_cls5191, false, KG.k_length, R.Fn("get length", 0, (V th5202) => {
#line 522 "platform"
return R.Get(R.Get(th5202, KG.k_options), KG.k_length);
return V.Undef;
}));
R.Method(_cls5191, false, KG.k_add, R.Fn("add", 1, (V th5203, V o_1300) => {
#line 522 "platform"
R.CallM(th5203, KG.k_appendChild, o_1300);
return V.Undef;
}));
HTMLSelectElement_116 = _cls5191;
}
#line 523 "platform"
{
V _par5204 = HTMLElement_111;
JsFunction _cls5204 = R.Class(R.Fn("HTMLTextAreaElement", 0, (V th5205, V[] args5205) => {
#line 523 "platform"
R.SuperCall(_par5204, th5205, ((V)"textarea"));
#line 523 "platform"
R.Set(th5205, KG.k__value, V.Null);
return V.Undef;
}), _par5204);
R.Getter(_cls5204, false, KG.k_value, R.Fn("get value", 0, (V th5206) => {
#line 523 "platform"
return (!(R.Get(th5206, KG.k__value)).IsNull ? R.Get(th5206, KG.k__value) : R.Get(th5206, KG.k_textContent));
return V.Undef;
}));
R.Setter(_cls5204, false, KG.k_value, R.Fn("set value", 1, (V th5207, V v_1301) => {
#line 523 "platform"
R.Set(th5207, KG.k__value, R.Call(GL.c_String.Get(), V.Undef, v_1301));
#line 523 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
HTMLTextAreaElement_117 = _cls5204;
}
#line 524 "platform"
{
V _par5208 = HTMLElement_111;
JsFunction _cls5208 = R.Class(R.Fn("HTMLStyleElement", 0, (V th5209, V[] args5209) => {
#line 524 "platform"
R.SuperCall(_par5208, th5209, ((V)"style"));
return V.Undef;
}), _par5208);
R.Method(_cls5208, false, KG.k__inserted, R.Fn("_inserted", 0, (V th5210) => {
#line 524 "platform"
__cssDirty_144 = V.True;
return V.Undef;
}));
R.Method(_cls5208, false, KG.k__removed, R.Fn("_removed", 0, (V th5211) => {
#line 524 "platform"
__cssDirty_144 = V.True;
return V.Undef;
}));
R.Getter(_cls5208, false, KG.k_sheet, R.Fn("get sheet", 0, (V th5212) => {
#line 524 "platform"
return ((V)JsObject.New().P(KG.k_cssRules, ((V)R.Arr())).P(KG.k_insertRule, R.Ctor(R.Fn("insertRule", 0, (V th5213) => {
return V.Undef;
}))));
return V.Undef;
}));
HTMLStyleElement_118 = _cls5208;
}
#line 525 "platform"
{
V _par5214 = HTMLElement_111;
JsFunction _cls5214 = R.Class(R.Fn("HTMLScriptElement", 0, (V th5215, V[] args5215) => {
#line 525 "platform"
R.SuperCall(_par5214, th5215, ((V)"script"));
return V.Undef;
}), _par5214);
HTMLScriptElement_119 = _cls5214;
}
#line 526 "platform"
{
V _par5216 = HTMLElement_111;
JsFunction _cls5216 = R.Class(R.Fn("HTMLImageElement", 0, (V th5217, V[] args5217) => {
#line 526 "platform"
R.SuperCall(_par5216, th5217, ((V)"img"));
#line 526 "platform"
R.Set(th5217, KG.k_complete, V.True);
#line 526 "platform"
R.Set(th5217, KG.k_naturalWidth, ((V)0));
#line 526 "platform"
R.Set(th5217, KG.k_naturalHeight, ((V)0));
return V.Undef;
}), _par5216);
R.Getter(_cls5216, false, KG.k_src, R.Fn("get src", 0, (V th5218) => {
V _t5219 = default;
#line 526 "platform"
return (R.T(_t5219 = R.CallM(th5218, KG.k_getAttribute, ((V)"src"))) ? _t5219 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5216, false, KG.k_src, R.Fn("set src", 1, (V th5220, V v_1302) => {
#line 526 "platform"
R.CallM(th5220, KG.k_setAttribute, ((V)"src"), v_1302);
#line 526 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5221) => {
#line 526 "platform"
if (R.T(R.Get(th5220, KG.k_onerror))) {
R.CallM(th5220, KG.k_onerror, R.New(Event_78, ((V)"error")));
}
return V.Undef;
})), ((V)0));
return V.Undef;
}));
R.Getter(_cls5216, false, KG.k_width, R.Fn("get width", 0, (V th5222) => {
#line 526 "platform"
return ((V)0);
return V.Undef;
}));
R.Getter(_cls5216, false, KG.k_height, R.Fn("get height", 0, (V th5223) => {
#line 526 "platform"
return ((V)0);
return V.Undef;
}));
HTMLImageElement_120 = _cls5216;
}
#line 527 "platform"
{
V _par5224 = Element_109;
JsFunction _cls5224 = R.Class(R.Fn("SVGElement", 1, (V th5225, V[] args5225) => {
V t_1303 = default;
t_1303 = R.Arg(args5225, 0);
#line 527 "platform"
R.SuperCall(_par5224, th5225, t_1303, ((V)"svg"));
return V.Undef;
}), _par5224);
SVGElement_121 = _cls5224;
}
#line 528 "platform"
__TAGCLS_122 = ((V)JsObject.New().P(KG.k_canvas, HTMLCanvasElement_112).P(KG.k_input, HTMLInputElement_113).P(KG.k_button, HTMLButtonElement_114).P(KG.k_option, HTMLOptionElement_115).P(KG.k_select, HTMLSelectElement_116).P(KG.k_textarea, HTMLTextAreaElement_117).P(KG.k_style, HTMLStyleElement_118).P(KG.k_script, HTMLScriptElement_119).P(KG.k_img, HTMLImageElement_120));
#line 529 "platform"
#line 531 "platform"
__ENT_124 = ((V)JsObject.New().P(KG.k_amp, ((V)"&")).P(KG.k_lt, ((V)"<")).P(KG.k_gt, ((V)">")).P(KG.k_quot, ((V)"\"")).P(KG.k_apos, ((V)"'")).P(KG.k_nbsp, ((V)" ")).P(KG.k_times, ((V)"×")).P(KG.k_middot, ((V)"·")).P(KG.k_hellip, ((V)"…")).P(KG.k_mdash, ((V)"—")).P(KG.k_ndash, ((V)"–")).P(KG.k_laquo, ((V)"«")).P(KG.k_raquo, ((V)"»")).P(KG.k_copy, ((V)"©")).P(KG.k_reg, ((V)"®")).P(KG.k_deg, ((V)"°")).P(KG.k_bull, ((V)"•")).P(KG.k_larr, ((V)"←")).P(KG.k_rarr, ((V)"→")).P(KG.k_uarr, ((V)"↑")).P(KG.k_darr, ((V)"↓")).P(KG.k_hearts, ((V)"♥")).P(KG.k_star, ((V)"☆")).P(KG.k_check, ((V)"✓")).P(KG.k_divide, ((V)"÷")).P(KG.k_plusmn, ((V)"±")).P(KG.k_frac12, ((V)"½")).P(KG.k_euro, ((V)"€")).P(KG.k_trade, ((V)"™")).P(KG.k_lsquo, ((V)"‘")).P(KG.k_rsquo, ((V)"’")).P(KG.k_ldquo, ((V)"“")).P(KG.k_rdquo, ((V)"”")).P(KG.k_sect, ((V)"§")).P(KG.k_para, ((V)"¶")).P(KG.k_infin, ((V)"∞")).P(KG.k_minus, ((V)"−")).P(KG.k_le, ((V)"≤")).P(KG.k_ge, ((V)"≥")).P(KG.k_ne, ((V)"≠")));
#line 532 "platform"
#line 533 "platform"
#line 560 "platform"
#line 561 "platform"
#line 562 "platform"
#line 563 "platform"
#line 566 "platform"
__selCache_131 = R.New(GL.c_Map.Get());
#line 567 "platform"
#line 568 "platform"
#line 591 "platform"
#line 622 "platform"
#line 623 "platform"
#line 629 "platform"
#line 630 "platform"
#line 632 "platform"
{
V _par5226 = Node_97;
JsFunction _cls5226 = R.Class(R.Fn("Document", 0, (V th5227, V[] args5227) => {
#line 633 "platform"
R.SuperCall(_par5226, th5227);
#line 633 "platform"
R.Set(th5227, KG.k_ownerDocument, V.Null);
#line 633 "platform"
R.Set(th5227, KG.k__focus, V.Null);
#line 633 "platform"
R.Set(th5227, KG.k_readyState, ((V)"loading"));
#line 633 "platform"
R.Set(th5227, KG.k_visibilityState, ((V)"visible"));
#line 633 "platform"
R.Set(th5227, KG.k_cookie, ((V)""));
#line 633 "platform"
R.Set(th5227, KG.k_title, ((V)"Windup Wonderland"));
#line 633 "platform"
R.Set(th5227, KG.k_fonts, ((V)JsObject.New().P(KG.k_ready, R.CallM(GL.c_Promise.Get(), KG.k_resolve)).P(KG.k_load, R.Fn("load", 0, (V _ath5228) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, ((V)R.Arr()));
})).P(KG.k_check, R.Fn("check", 0, (V _ath5229) => {
return V.True;
})).P(KG.k_add, R.Ctor(R.Fn("add", 0, (V th5230) => {
return V.Undef;
}))).P(KG.k_addEventListener, R.Ctor(R.Fn("addEventListener", 0, (V th5231) => {
return V.Undef;
})))));
return V.Undef;
}), _par5226);
R.Getter(_cls5226, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th5232) => {
#line 634 "platform"
return ((V)9);
return V.Undef;
}));
R.Getter(_cls5226, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th5233) => {
#line 634 "platform"
return ((V)"#document");
return V.Undef;
}));
R.Getter(_cls5226, false, KG.k_documentElement, R.Fn("get documentElement", 0, (V th5234) => {
V _t5235 = default;
#line 635 "platform"
return (R.T(_t5235 = R.CallM(R.Get(th5234, KG.k_childNodes), KG.k_find, ((V)R.Fn("", 1, (V _ath5236, V c_1427) => {
return V.Bool(R.SEq(R.Get(c_1427, KG.k_nodeType), ((V)1)));
})))) ? _t5235 : V.Null);
return V.Undef;
}));
R.Getter(_cls5226, false, KG.k_head, R.Fn("get head", 0, (V th5237) => {
#line 636 "platform"
return R.Get(th5237, KG.k__head);
return V.Undef;
}));
R.Getter(_cls5226, false, KG.k_body, R.Fn("get body", 0, (V th5238) => {
#line 636 "platform"
return R.Get(th5238, KG.k__body);
return V.Undef;
}));
R.Getter(_cls5226, false, KG.k_hidden, R.Fn("get hidden", 0, (V th5239) => {
#line 637 "platform"
return V.Bool(R.SEq(R.Get(th5239, KG.k_visibilityState), ((V)"hidden")));
return V.Undef;
}));
R.Getter(_cls5226, false, KG.k_activeElement, R.Fn("get activeElement", 0, (V th5240) => {
V _t5241 = default;
#line 638 "platform"
return (R.T(_t5241 = R.Get(th5240, KG.k__focus)) ? _t5241 : R.Get(th5240, KG.k__body));
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_createElement, R.Fn("createElement", 1, (V th5242, V t_1428) => {
V e_1429 = default;
#line 639 "platform"
e_1429 = R.Call(__mkEl_123, V.Undef, R.Call(GL.c_String.Get(), V.Undef, t_1428), V.False);
#line 639 "platform"
R.Set(e_1429, KG.k_ownerDocument, th5242);
#line 639 "platform"
return e_1429;
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_createElementNS, R.Fn("createElementNS", 2, (V th5243, V ns_1430, V t_1431) => {
V e_1432 = default;
#line 640 "platform"
e_1432 = ((R.T(ns_1430) && R.Ge(R.CallM(ns_1430, KG.k_indexOf, ((V)"svg")), ((V)0))) ? R.New(SVGElement_121, t_1431) : R.Call(__mkEl_123, V.Undef, t_1431, V.False));
#line 640 "platform"
R.Set(e_1432, KG.k_ownerDocument, th5243);
#line 640 "platform"
return e_1432;
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_createTextNode, R.Fn("createTextNode", 1, (V th5244, V t_1433) => {
#line 641 "platform"
return R.New(Text_100, t_1433);
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_createComment, R.Fn("createComment", 1, (V th5245, V t_1434) => {
#line 641 "platform"
return R.New(Comment_101, t_1434);
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_createDocumentFragment, R.Fn("createDocumentFragment", 0, (V th5246) => {
#line 641 "platform"
return R.New(DocumentFragment_102);
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_createEvent, R.Fn("createEvent", 0, (V th5247) => {
#line 642 "platform"
return R.New(Event_78, ((V)""));
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_getElementById, R.Fn("getElementById", 1, (V th5248, V id_1435) => {
V _t5249 = default, _t5252 = default, _t5253 = default;
V m_1436 = default;
V c_1437 = default;
V r_1438 = default;
#line 643 "platform"
id_1435 = R.Call(GL.c_String.Get(), V.Undef, id_1435);
#line 643 "platform"
m_1436 = (R.T(_t5249 = R.Get(th5248, KG.k__idc)) ? _t5249 : R.Set(th5248, KG.k__idc, R.New(GL.c_Map.Get())));
#line 643 "platform"
c_1437 = R.CallM(m_1436, KG.k_get, id_1435);
#line 643 "platform"
if (!(c_1437).IsUndef)
{
#line 643 "platform"
if ((c_1437).IsNull)
{
#line 643 "platform"
if (R.SEq(R.Get(th5248, KG.k__idv), __domVersion_75))
{
#line 643 "platform"
return V.Null;
}
}
else
{
#line 643 "platform"
if ((R.T(R.Get(c_1437, KG.k_isConnected)) && R.SEq(R.CallM(R.Get(c_1437, KG.k__attrs), KG.k_get, ((V)"id")), id_1435)))
{
#line 643 "platform"
return c_1437;
}
}
}
#line 643 "platform"
if (R.SNe(R.Get(th5248, KG.k__idv), __domVersion_75))
{
#line 643 "platform"
{
foreach (V _it5250 in R.Iter(m_1436))
{
V k_1439 = default;
V v_1440 = default;
var _a5251 = R.ToArr(_it5250);
_t5252 = _a5251.At(0);
k_1439 = _t5252;
_t5253 = _a5251.At(1);
v_1440 = _t5253;
{
#line 643 "platform"
if ((v_1440).IsNull)
{
#line 643 "platform"
R.CallM(m_1436, KG.k_delete, k_1439);
}
}
}
}
#line 643 "platform"
R.Set(th5248, KG.k__idv, __domVersion_75);
}
#line 643 "platform"
r_1438 = V.Null;
#line 643 "platform"
R.Call(__walk_98, V.Undef, th5248, ((V)R.Fn("", 1, (V _ath5254, V e_1441) => {
#line 643 "platform"
if (R.SEq(R.CallM(R.Get(e_1441, KG.k__attrs), KG.k_get, ((V)"id")), id_1435))
{
#line 643 "platform"
r_1438 = e_1441;
#line 643 "platform"
return V.True;
}
return V.Undef;
})));
#line 643 "platform"
R.CallM(m_1436, KG.k_set, id_1435, r_1438);
#line 643 "platform"
return r_1438;
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_elementFromPoint, R.Fn("elementFromPoint", 2, (V th5255, V x_1442, V y_1443) => {
#line 644 "platform"
return R.Call(__hitTest_310, V.Undef, x_1442, y_1443);
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_elementsFromPoint, R.Fn("elementsFromPoint", 2, (V th5256, V x_1444, V y_1445) => {
V e_1446 = default;
V r_1447 = default;
V n_1448 = default;
#line 645 "platform"
e_1446 = R.Call(__hitTest_310, V.Undef, x_1444, y_1445);
#line 645 "platform"
r_1447 = ((V)R.Arr());
#line 645 "platform"
n_1448 = e_1446;
#line 645 "platform"
while ((R.T(n_1448) && R.SEq(R.Get(n_1448, KG.k_nodeType), ((V)1))))
{
#line 645 "platform"
R.CallM(r_1447, KG.k_push, n_1448);
#line 645 "platform"
n_1448 = R.Get(n_1448, KG.k_parentNode);
}
#line 645 "platform"
return r_1447;
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_hasFocus, R.Fn("hasFocus", 0, (V th5257) => {
#line 646 "platform"
return V.True;
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_exitFullscreen, R.Fn("exitFullscreen", 0, (V th5258) => {
#line 647 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_webkitExitFullscreen, R.Fn("webkitExitFullscreen", 0, (V th5259) => {
#line 647 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Getter(_cls5226, false, KG.k_fullscreenElement, R.Fn("get fullscreenElement", 0, (V th5260) => {
#line 648 "platform"
return V.Null;
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_execCommand, R.Fn("execCommand", 0, (V th5261) => {
#line 649 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls5226, false, KG.k_getSelection, R.Fn("getSelection", 0, (V th5262) => {
#line 650 "platform"
return ((V)JsObject.New().P(KG.k_removeAllRanges, R.Ctor(R.Fn("removeAllRanges", 0, (V th5263) => {
return V.Undef;
}))).P(KG.k_addRange, R.Ctor(R.Fn("addRange", 0, (V th5264) => {
return V.Undef;
}))).P(KG.k_toString, R.Ctor(R.Fn("toString", 0, (V th5265) => {
#line 650 "platform"
return ((V)"");
return V.Undef;
}))));
return V.Undef;
}));
Document_139 = _cls5226;
}
#line 652 "platform"
#line 653 "platform"
__pointerCapture_141 = R.New(GL.c_Map.Get());
__activeSet_142 = R.New(GL.c_Set.Get());
__hoverSet_143 = R.New(GL.c_Set.Get());
#line 657 "platform"
#line 658 "platform"
__cssDirty_144 = V.True;
#line 659 "platform"
__UA_CSS_145 = ((V)string.Concat("html,body,div,p,h1,h2,h3,h4,h5,h6,section,header,footer,nav,article,aside,main,ul,ol,form,fieldset,details,summary,figure,blockquote,pre,hr,table,dl,dt,dd,address,center,legend,menu,dialog{display:block}\nli{display:list-item}head,style,script,title,meta,link,template,noscript,base{display:none}\n[hidden]{display:none}\nb,strong{font-weight:bold}i,em,cite,var,dfn{font-style:italic}\nsmall{font-size:smaller}big{font-size:larger}\nh1{font-size:2em;font-weight:bold;margin:.67em 0}h2{font-size:1.5em;font-weight:bold;margin:.83em 0}h3{font-size:1.17em;font-weight:bold;margin:1em 0}h4{font-size:1em;font-weight:bold;margin:1.33em 0}h5{font-size:.83em;font-weight:bold}h6{font-size:.67em;font-weight:bold}\np{margin:1em 0}ul,ol{padding-left:40px;margin:1em 0}ol{list-style-type:decimal}ul ul,ol ul{list-style-type:circle}ul ul ul,ul ol ul,ol ul ul{list-style-type:square}ul ul,ul ol,ol ul,ol ol{margin-top:0;margin-bottom:0}\npre,code,kbd,samp,tt{font-family:monospace}pre{white-space:pre}\nbutton{display:inline-block;font-size:13.333px;font-family:system-ui,sans-serif;color:#000;background-color:#efefef;border:2px outset #767676;padding:1px 6px;text-align:center;align-items:flex-start;cursor:default;line-height:normal;font-weight:normal;letter-spacing:normal;text-transform:none;text-indent:0;text-shadow:none}\ninput{display:inline-block;font-size:13.333px;font-family:system-ui,sans-serif;color:#000;background-color:#fff;border:2px inset #767676;padding:1px 2px;line-height:normal;letter-spacing:normal;text-transform:none;text-shadow:none;text-align:start}\ninput[type=range]{background-color:transparent;border:0;padding:0;margin:2px;width:129px;height:16px;accent-color:auto}\ninput[type=checkbox],input[type=radio]{background-color:transparent;border:0;padding:0;margin:3px 3px 3px 4px;width:13px;height:13px}\nselect{display:inline-block;font-size:13.333px;font-family:system-ui,sans-serif;color:#000;background-color:#fff;border:1px solid #767676;border-radius:3px;padding:0 0 0 4px;line-height:normal;letter-spacing:normal;text-transform:none;text-shadow:none}\ntextarea{display:inline-block;font-size:13.333px;font-family:monospace;color:#000;background-color:#fff;border:1px solid #767676;padding:2px;white-space:pre-wrap}\noption{display:block}\ncanvas,svg,img,video{display:inline}\nsvg{overflow:hidden}\nhr{border:1px inset #888;margin:.5em auto}\na{color:#0000ee;text-decoration:underline}\nsup{vertical-align:super;font-size:smaller}sub{vertical-align:sub;font-size:smaller}\n", ""));
#line 680 "platform"
__INHERITED_146 = R.New(GL.c_Set.Get(), ((V)R.Arr(((V)"color"), ((V)"font-family"), ((V)"font-size"), ((V)"font-style"), ((V)"font-weight"), ((V)"font-variant"), ((V)"line-height"), ((V)"letter-spacing"), ((V)"word-spacing"), ((V)"text-align"), ((V)"text-transform"), ((V)"text-indent"), ((V)"white-space"), ((V)"visibility"), ((V)"cursor"), ((V)"text-shadow"), ((V)"pointer-events"), ((V)"word-break"), ((V)"overflow-wrap"), ((V)"word-wrap"), ((V)"direction"), ((V)"list-style-type"), ((V)"list-style"), ((V)"accent-color"), ((V)"user-select"), ((V)"-webkit-user-select"), ((V)"touch-action-inh"), ((V)"text-decoration-color"), ((V)"caret-color"), ((V)"image-rendering"), ((V)"font-feature-settings"), ((V)"tab-size"), ((V)"quotes"), ((V)"hyphens"), ((V)"text-rendering"), ((V)"-webkit-text-fill-color"), ((V)"-webkit-font-smoothing"), ((V)"font-kerning"), ((V)"font-stretch"), ((V)"empty-cells"), ((V)"border-collapse"), ((V)"border-spacing"), ((V)"caption-side"), ((V)"orphans"), ((V)"widows"), ((V)"paint-order"), ((V)"fill"), ((V)"stroke"), ((V)"stroke-width"), ((V)"stroke-linecap"), ((V)"stroke-linejoin"), ((V)"fill-opacity"), ((V)"stroke-opacity"), ((V)"fill-rule"))));
#line 681 "platform"
__INITIAL_147 = ((V)JsObject.New().P(KG.k_display, ((V)"inline")).P(KG.k_position, ((V)"static")).P(KG.k_color, ((V)"#000")).P(KG.k106_font_u2dsize, ((V)"16px")).P(KG.k107_font_u2dfamily, ((V)"sans-serif")).P(KG.k103_font_u2dweight, ((V)"normal")).P(KG.k102_font_u2dstyle, ((V)"normal")).P(KG.k105_line_u2dheight, ((V)"normal")).P(KG.k175_letter_u2dspaci, ((V)"normal")).P(KG.k269_text_u2dalign, ((V)"start")).P(KG.k255_text_u2dtransfo, ((V)"none")).P(KG.k254_white_u2dspace, ((V)"normal")).P(KG.k_visibility, ((V)"visible")).P(KG.k_opacity, ((V)"1")).P(KG.k376_z_u2dindex, ((V)"auto")).P(KG.k148_overflow_u2dx, ((V)"visible")).P(KG.k150_overflow_u2dy, ((V)"visible")).P(KG.k243_flex_u2ddirecti, ((V)"row")).P(KG.k244_flex_u2dwrap, ((V)"nowrap")).P(KG.k288_flex_u2dgrow, ((V)"0")).P(KG.k289_flex_u2dshrink, ((V)"1")).P(KG.k290_flex_u2dbasis, ((V)"auto")).P(KG.k300_align_u2ditems, ((V)"normal")).P(KG.k299_align_u2dself, ((V)"auto")).P(KG.k296_align_u2dconten, ((V)"normal")).P(KG.k297_justify_u2dcont, ((V)"normal")).P(KG.k314_justify_u2ditem, ((V)"normal")).P(KG.k281_row_u2dgap, ((V)"normal")).P(KG.k245_column_u2dgap, ((V)"normal")).P(KG.k_width, ((V)"auto")).P(KG.k_height, ((V)"auto")).P(KG.k195_min_u2dwidth, ((V)"auto")).P(KG.k197_min_u2dheight, ((V)"auto")).P(KG.k194_max_u2dwidth, ((V)"none")).P(KG.k196_max_u2dheight, ((V)"none")).P(KG.k_top, ((V)"auto")).P(KG.k_left, ((V)"auto")).P(KG.k_right, ((V)"auto")).P(KG.k_bottom, ((V)"auto")).P(KG.k192_box_u2dsizing, ((V)"content-box")).P(KG.k387_background_u2dc, ((V)"transparent")).P(KG.k388_background_u2di, ((V)"none")).P(KG.k438_pointer_u2deven, ((V)"auto")).P(KG.k_transform, ((V)"none")).P(KG.k_filter, ((V)"none")).P(KG.k392_text_u2dshadow, ((V)"none")).P(KG.k413_box_u2dshadow, ((V)"none")).P(KG.k270_vertical_u2dali, ((V)"baseline")).P(KG.k_order, ((V)"0")).P(KG.k280_text_u2doverflo, ((V)"clip")).P(KG.k_cursor, ((V)"auto")).P(KG.k_animation, ((V)"none")).P(KG.k_transition, ((V)"none")).P(KG.k304_grid_u2dtemplat, ((V)"none")).P(KG.k1225_grid_u2dtemplat, ((V)"none")).P(KG.k306_grid_u2dcolumn, ((V)"auto")).P(KG.k1226_grid_u2drow, ((V)"auto")).P(KG.k1227_grid_u2dauto_u2dfl, ((V)"row")).P(KG.k198_aspect_u2dratio, ((V)"auto")).P(KG.k418_object_u2dfit, ((V)"fill")).P(KG.k259_word_u2dbreak, ((V)"normal")).P(KG.k260_overflow_u2dwra, ((V)"normal")).P(KG.k398_text_u2ddecorat, ((V)"none")).P(KG.k_outline, ((V)"none")).P(KG.k1228_touch_u2daction, ((V)"auto")).P(KG.k1229_user_u2dselect, ((V)"auto")).P(KG.k_direction, ((V)"ltr")).P(KG.k104_font_u2dvariant, ((V)"normal")).P(KG.k1230_text_u2dindent, ((V)"0")).P(KG.k1231_background_u2ds, ((V)"auto")).P(KG.k1232_background_u2dp, ((V)"0% 0%")).P(KG.k1233_background_u2dr, ((V)"repeat")).P(KG.k1234_background_u2dc, ((V)"border-box")).P(KG.k378_transform_u2dor, ((V)"50% 50%")).P(KG.k1235_mix_u2dblend_u2dmo, ((V)"normal")).P(KG.k419_image_u2drender, ((V)"auto")).P(KG.k415_list_u2dstyle_u2dt, ((V)"disc")).P(KG.k435_accent_u2dcolor, ((V)"auto")).P(KG.k_content, ((V)"normal")).P(KG.k_float, ((V)"none")).P(KG.k_clear, ((V)"none")).P(KG.k_fill, ((V)"black")).P(KG.k_stroke, ((V)"none")).P(KG.k1237_stroke_u2dwidth, ((V)"1")).P(KG.k1238_stroke_u2dlinec, ((V)"butt")).P(KG.k1239_stroke_u2dlinej, ((V)"miter")).P(KG.k1240_fill_u2dopacity, ((V)"1")).P(KG.k1241_stroke_u2dopaci, ((V)"1")).P(KG.k1242_fill_u2drule, ((V)"nonzero")).P(KG.k1243_backdrop_u2dfil, ((V)"none")).P(KG.k1244_clip_u2dpath, ((V)"none")).P(KG.k1245_text_u2ddecorat, ((V)"currentcolor")).P(KG.k1246_grid_u2dauto_u2dro, ((V)"auto")).P(KG.k1247_grid_u2dauto_u2dco, ((V)"auto")).P(KG.k313_justify_u2dself, ((V)"auto")));
#line 682 "platform"
{
foreach (V _it5266 in R.Iter(((V)R.Arr(((V)"top"), ((V)"right"), ((V)"bottom"), ((V)"left")))))
{
V s_1451 = default;
s_1451 = _it5266;
{
#line 682 "platform"
R.SetI(__INITIAL_147, R.Add(((V)"margin-"), s_1451), ((V)"0"));
#line 682 "platform"
R.SetI(__INITIAL_147, R.Add(((V)"padding-"), s_1451), ((V)"0"));
#line 682 "platform"
R.SetI(__INITIAL_147, R.Add(R.Add(((V)"border-"), s_1451), ((V)"-width")), ((V)"medium"));
#line 682 "platform"
R.SetI(__INITIAL_147, R.Add(R.Add(((V)"border-"), s_1451), ((V)"-style")), ((V)"none"));
#line 682 "platform"
R.SetI(__INITIAL_147, R.Add(R.Add(((V)"border-"), s_1451), ((V)"-color")), ((V)"currentcolor"));
}
}
}
#line 683 "platform"
{
foreach (V _it5267 in R.Iter(((V)R.Arr(((V)"top-left"), ((V)"top-right"), ((V)"bottom-right"), ((V)"bottom-left")))))
{
V c_1452 = default;
c_1452 = _it5267;
{
#line 683 "platform"
R.SetI(__INITIAL_147, R.Add(R.Add(((V)"border-"), c_1452), ((V)"-radius")), ((V)"0"));
}
}
}
#line 685 "platform"
#line 686 "platform"
#line 687 "platform"
#line 688 "platform"
__BOX4_151 = ((V)R.Fn("__BOX4", 1, (V _ath5268, V v_1472) => {
V p_1473 = default;
#line 688 "platform"
p_1473 = R.Call(__splitTop_148, V.Undef, v_1472, ((V)" "));
#line 688 "platform"
if (R.SEq(R.Get(p_1473, KG.k_length), ((V)1)))
{
#line 688 "platform"
return ((V)R.Arr(R.GetI(p_1473, ((V)0)), R.GetI(p_1473, ((V)0)), R.GetI(p_1473, ((V)0)), R.GetI(p_1473, ((V)0))));
}
#line 688 "platform"
if (R.SEq(R.Get(p_1473, KG.k_length), ((V)2)))
{
#line 688 "platform"
return ((V)R.Arr(R.GetI(p_1473, ((V)0)), R.GetI(p_1473, ((V)1)), R.GetI(p_1473, ((V)0)), R.GetI(p_1473, ((V)1))));
}
#line 688 "platform"
if (R.SEq(R.Get(p_1473, KG.k_length), ((V)3)))
{
#line 688 "platform"
return ((V)R.Arr(R.GetI(p_1473, ((V)0)), R.GetI(p_1473, ((V)1)), R.GetI(p_1473, ((V)2)), R.GetI(p_1473, ((V)1))));
}
#line 688 "platform"
return ((V)R.Arr(R.GetI(p_1473, ((V)0)), R.GetI(p_1473, ((V)1)), R.GetI(p_1473, ((V)2)), R.GetI(p_1473, ((V)3))));
return V.Undef;
}));
#line 689 "platform"
__SIDES_152 = ((V)R.Arr(((V)"top"), ((V)"right"), ((V)"bottom"), ((V)"left")));
#line 690 "platform"
__BSTYLES_153 = R.New(GL.c_Set.Get(), ((V)R.Arr(((V)"none"), ((V)"hidden"), ((V)"dotted"), ((V)"dashed"), ((V)"solid"), ((V)"double"), ((V)"groove"), ((V)"ridge"), ((V)"inset"), ((V)"outset"))));
#line 691 "platform"
#line 692 "platform"
#line 719 "platform"
__SHORTHANDS_156 = R.New(GL.c_Set.Get(), ((V)R.Arr(((V)"margin"), ((V)"padding"), ((V)"inset"), ((V)"border"), ((V)"border-top"), ((V)"border-right"), ((V)"border-bottom"), ((V)"border-left"), ((V)"border-width"), ((V)"border-style"), ((V)"border-color"), ((V)"border-radius"), ((V)"background"), ((V)"font"), ((V)"flex"), ((V)"gap"), ((V)"grid-gap"), ((V)"overflow"), ((V)"place-items"), ((V)"place-content"), ((V)"flex-flow"))));
#line 720 "platform"
#line 724 "platform"
#line 736 "platform"
#line 748 "platform"
#line 749 "platform"
__sheets_161 = V.Null;
__uaSheet_162 = V.Null;
__ruleIdx_163 = V.Null;
__ruleOrder_164 = ((V)0);
__keyframes_165 = ((V)JsObject.New());
#line 750 "platform"
#line 756 "platform"
__mediaCache_167 = R.New(GL.c_Map.Get());
#line 757 "platform"
#line 758 "platform"
#line 760 "platform"
#line 762 "platform"
#line 764 "platform"
#line 765 "platform"
#line 770 "platform"
#line 771 "platform"
#line 777 "platform"
#line 778 "platform"
#line 779 "platform"
#line 797 "platform"
#line 798 "platform"
#line 800 "platform"
__exprCache_181 = R.New(GL.c_Map.Get());
#line 801 "platform"
#line 804 "platform"
#line 813 "platform"
#line 824 "platform"
__safeArea_185 = ((V)JsObject.New().P(KG.k500_safe_u2darea_u2din, ((V)0)).P(KG.k501_safe_u2darea_u2din, ((V)0)).P(KG.k502_safe_u2darea_u2din, ((V)0)).P(KG.k503_safe_u2darea_u2din, ((V)0)));
#line 825 "platform"
#line 827 "platform"
#line 833 "platform"
#line 834 "platform"
__layoutVer_188 = ((V)(-1));
__layoutCount_189 = ((V)0);
__absQ_190 = V.Null;
__measuring_191 = ((V)0);
__icache_192 = V.Null;
#line 835 "platform"
#line 836 "platform"
__layoutForce_194 = V.False;
#line 837 "platform"
__px_195 = ((V)R.Fn("__px", 2, (V _ath5269, V v_1791, V c_1792) => {
V r_1793 = default;
#line 837 "platform"
r_1793 = R.Call(__lenEval_182, V.Undef, v_1791, c_1792);
#line 837 "platform"
return ((r_1793).IsNullish ? ((V)0) : r_1793);
return V.Undef;
}));
#line 838 "platform"
#line 839 "platform"
__fmCache_197 = R.New(GL.c_Map.Get());
#line 840 "platform"
#line 841 "platform"
#line 842 "platform"
#line 843 "platform"
#line 844 "platform"
#line 845 "platform"
#line 846 "platform"
__REPLACED_204 = R.New(GL.c_Set.Get(), ((V)R.Arr(((V)"canvas"), ((V)"svg"), ((V)"img"), ((V)"video"), ((V)"input"), ((V)"select"), ((V)"textarea"), ((V)"iframe"))));
#line 847 "platform"
#line 848 "platform"
#line 849 "platform"
#line 850 "platform"
#line 853 "platform"
#line 854 "platform"
#line 855 "platform"
#line 856 "platform"
#line 857 "platform"
#line 858 "platform"
#line 860 "platform"
#line 866 "platform"
#line 868 "platform"
#line 883 "platform"
#line 886 "platform"
#line 927 "platform"
#line 929 "platform"
#line 935 "platform"
#line 940 "platform"
#line 941 "platform"
#line 955 "platform"
#line 956 "platform"
#line 962 "platform"
#line 980 "platform"
#line 981 "platform"
#line 984 "platform"
#line 1004 "platform"
#line 1005 "platform"
#line 1057 "platform"
#line 1058 "platform"
#line 1059 "platform"
#line 1060 "platform"
#line 1061 "platform"
#line 1062 "platform"
#line 1065 "platform"
#line 1068 "platform"
#line 1074 "platform"
#line 1145 "platform"
#line 1146 "platform"
#line 1147 "platform"
#line 1148 "platform"
#line 1158 "platform"
#line 1159 "platform"
#line 1162 "platform"
#line 1164 "platform"
#line 1166 "platform"
#line 1169 "platform"
#line 1170 "platform"
#line 1171 "platform"
#line 1202 "platform"
#line 1203 "platform"
__paintDirty_254 = V.True;
__uiCanvas_255 = V.Null;
__uiCtx_256 = V.Null;
__hitList_257 = ((V)R.Arr());
__gameCanvasEl_258 = V.Null;
__anyAnim_259 = V.False;
__nowMs_260 = ((V)0);
__dprUI_261 = ((V)1);
#line 1204 "platform"
#line 1205 "platform"
__animState_263 = R.New(GL.c_WeakMap.Get());
#line 1206 "platform"
#line 1208 "platform"
#line 1209 "platform"
#line 1210 "platform"
#line 1211 "platform"
__EASE_268 = ((V)JsObject.New().P(KG.k_ease, R.Call(__bez_267, V.Undef, ((V)(0.25D)), ((V)(0.1D)), ((V)(0.25D)), ((V)1))).P(KG.k_linear, R.Fn("linear", 1, (V _ath5270, V t_2578) => {
return t_2578;
})).P(KG.k1249_ease_u2din, R.Call(__bez_267, V.Undef, ((V)(0.42D)), ((V)0), ((V)1), ((V)1))).P(KG.k1250_ease_u2dout, R.Call(__bez_267, V.Undef, ((V)0), ((V)0), ((V)(0.58D)), ((V)1))).P(KG.k1251_ease_u2din_u2dout, R.Call(__bez_267, V.Undef, ((V)(0.42D)), ((V)0), ((V)(0.58D)), ((V)1))));
#line 1212 "platform"
#line 1213 "platform"
#line 1223 "platform"
#line 1228 "platform"
#line 1230 "platform"
__trState_273 = R.New(GL.c_WeakMap.Get());
#line 1231 "platform"
#line 1237 "platform"
#line 1239 "platform"
#line 1242 "platform"
#line 1243 "platform"
#line 1244 "platform"
#line 1245 "platform"
#line 1246 "platform"
#line 1249 "platform"
#line 1262 "platform"
#line 1268 "platform"
__gameRect_284 = V.Null;
#line 1269 "platform"
#line 1270 "platform"
#line 1271 "platform"
#line 1273 "platform"
#line 1294 "platform"
#line 1295 "platform"
#line 1297 "platform"
#line 1301 "platform"
#line 1302 "platform"
#line 1306 "platform"
#line 1309 "platform"
#line 1314 "platform"
#line 1318 "platform"
#line 1332 "platform"
#line 1350 "platform"
#line 1351 "platform"
#line 1357 "platform"
#line 1364 "platform"
#line 1367 "platform"
#line 1370 "platform"
#line 1378 "platform"
#line 1380 "platform"
#line 1381 "platform"
#line 1390 "platform"
#line 1393 "platform"
#line 1394 "platform"
#line 1400 "platform"
#line 1402 "platform"
#line 1403 "platform"
#line 1406 "platform"
#line 1413 "platform"
#line 1414 "platform"
__ptr_315 = R.New(GL.c_Map.Get());
#line 1415 "platform"
__touchList_316 = ((V)R.Arr());
#line 1416 "platform"
__scrollFling_317 = V.Null;
__selPopup_318 = V.Null;
__lastClickT_319 = ((V)0);
#line 1417 "platform"
__SLOP_320 = ((V)10);
#line 1418 "platform"
#line 1419 "platform"
#line 1420 "platform"
#line 1421 "platform"
#line 1422 "platform"
#line 1423 "platform"
#line 1424 "platform"
#line 1425 "platform"
#line 1426 "platform"
#line 1427 "platform"
#line 1428 "platform"
#line 1429 "platform"
#line 1431 "platform"
#line 1432 "platform"
#line 1433 "platform"
#line 1443 "platform"
#line 1456 "platform"
#line 1473 "platform"
#line 1474 "platform"
#line 1475 "platform"
#line 1476 "platform"
#line 1478 "platform"
#line 1479 "platform"
#line 1482 "platform"
#line 1484 "platform"
#line 1485 "platform"
#line 1486 "platform"
#line 1487 "platform"
#line 1490 "platform"
#line 1504 "platform"
#line 1505 "platform"
#line 1506 "platform"
#line 1510 "platform"
#line 1511 "platform"
__aq_353 = ((V)R.Arr());
#line 1511 "platform"
__audioSeq_354 = ((V)1);
#line 1512 "platform"
#line 1513 "platform"
#line 1514 "platform"
{
V _par5271 = V.Undef;
JsFunction _cls5271 = R.Class(R.Fn("AudioParam", 5, (V th5272, V[] args5272) => {
V _t5273 = default, _t5274 = default;
V node_3358 = default;
V name_3359 = default;
V def_3360 = default;
V min_3361 = default;
V max_3362 = default;
node_3358 = R.Arg(args5272, 0);
name_3359 = R.Arg(args5272, 1);
def_3360 = R.Arg(args5272, 2);
min_3361 = R.Arg(args5272, 3);
max_3362 = R.Arg(args5272, 4);
#line 1514 "platform"
R.Set(th5272, KG.k__n, node_3358);
#line 1514 "platform"
R.Set(th5272, KG.k__name, name_3359);
#line 1514 "platform"
R.Set(th5272, KG.k__v, def_3360);
#line 1514 "platform"
R.Set(th5272, KG.k_defaultValue, def_3360);
#line 1514 "platform"
R.Set(th5272, KG.k_minValue, ((_t5273 = min_3361).IsNullish ? ((V)(-3.4e38D)) : _t5273));
#line 1514 "platform"
R.Set(th5272, KG.k_maxValue, ((_t5274 = max_3362).IsNullish ? ((V)(3.4e38D)) : _t5274));
#line 1514 "platform"
R.Set(th5272, KG.k__ev, ((V)R.Arr()));
return V.Undef;
}), _par5271);
R.Getter(_cls5271, false, KG.k_value, R.Fn("get value", 0, (V th5275) => {
#line 1515 "platform"
return R.CallM(th5275, KG.k__eval, R.Get(R.Get(R.Get(th5275, KG.k__n), KG.k_context), KG.k_currentTime));
return V.Undef;
}));
R.Setter(_cls5271, false, KG.k_value, R.Fn("set value", 1, (V th5276, V v_3363) => {
V t_3364 = default;
#line 1516 "platform"
v_3363 = R.Pos(v_3363);
#line 1516 "platform"
if (!R.T(R.Call(GL.c_isFinite.Get(), V.Undef, v_3363)))
{
#line 1516 "platform"
return V.Undef;
}
#line 1516 "platform"
R.Set(th5276, KG.k__v, v_3363);
#line 1516 "platform"
t_3364 = R.Get(R.Get(R.Get(th5276, KG.k__n), KG.k_context), KG.k_currentTime);
#line 1516 "platform"
R.CallM(th5276, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)0)).P(KG.k_v, v_3363).P(KG.k_t, t_3364)));
#line 1516 "platform"
R.Call(__acmd_356, V.Undef, ((V)"pv"), R.Get(R.Get(th5276, KG.k__n), KG.k__id), R.Get(th5276, KG.k__name), v_3363);
return V.Undef;
}));
R.Method(_cls5271, false, KG.k__ins, R.Fn("_ins", 1, (V th5277, V e_3365) => {
V ev_3366 = default;
V i_3367 = default;
#line 1517 "platform"
ev_3366 = R.Get(th5277, KG.k__ev);
#line 1517 "platform"
i_3367 = R.Get(ev_3366, KG.k_length);
#line 1517 "platform"
while ((R.Gt(i_3367, ((V)0)) && R.Gt(R.Get(R.GetI(ev_3366, R.Sub(i_3367, ((V)1))), KG.k_t), R.Get(e_3365, KG.k_t))))
{
#line 1517 "platform"
R.PostInc(ref i_3367, -1);
}
#line 1517 "platform"
R.CallM(ev_3366, KG.k_splice, i_3367, ((V)0), e_3365);
#line 1517 "platform"
if (R.Gt(R.Get(ev_3366, KG.k_length), ((V)64)))
{
V now_3368 = default;
V k_3369 = default;
#line 1517 "platform"
now_3368 = R.Get(R.Get(R.Get(th5277, KG.k__n), KG.k_context), KG.k_currentTime);
#line 1517 "platform"
k_3369 = ((V)0);
#line 1517 "platform"
while ((R.Lt(k_3369, R.Sub(R.Get(ev_3366, KG.k_length), ((V)2))) && R.Le(R.Get(R.GetI(ev_3366, R.Add(k_3369, ((V)1))), KG.k_t), now_3368)))
{
#line 1517 "platform"
R.PostInc(ref k_3369, 1);
}
#line 1517 "platform"
if (R.Gt(k_3369, ((V)0)))
{
V base_3370 = default;
#line 1517 "platform"
base_3370 = R.CallM(th5277, KG.k__eval, R.Get(R.GetI(ev_3366, k_3369), KG.k_t));
#line 1517 "platform"
R.CallM(ev_3366, KG.k_splice, ((V)0), k_3369);
#line 1517 "platform"
R.SetI(ev_3366, ((V)0), ((V)JsObject.New().P(KG.k_k, ((V)0)).P(KG.k_v, base_3370).P(KG.k_t, R.Get(R.GetI(ev_3366, ((V)0)), KG.k_t))));
}
}
return V.Undef;
}));
R.Method(_cls5271, false, KG.k__eval, R.Fn("_eval", 1, (V th5278, V t_3371) => {
V ev_3372 = default;
V v_3373 = default;
V pt_3374 = default;
V pv_3375 = default;
#line 1518 "platform"
ev_3372 = R.Get(th5278, KG.k__ev);
#line 1518 "platform"
if (!R.T(R.Get(ev_3372, KG.k_length)))
{
#line 1518 "platform"
return R.Get(th5278, KG.k__v);
}
#line 1518 "platform"
v_3373 = R.Get(th5278, KG.k__v);
pt_3374 = ((V)0);
pv_3375 = R.Get(th5278, KG.k__v);
#line 1518 "platform"
{
V i_3376 = default;
i_3376 = ((V)0);
for (; R.Lt(i_3376, R.Get(ev_3372, KG.k_length)); R.PostInc(ref i_3376, 1))
{
V e_3377 = default;
#line 1518 "platform"
e_3377 = R.GetI(ev_3372, i_3376);
#line 1518 "platform"
if ((R.SEq(R.Get(e_3377, KG.k_k), ((V)1)) || R.SEq(R.Get(e_3377, KG.k_k), ((V)2))))
{
#line 1518 "platform"
if (R.Lt(t_3371, R.Get(e_3377, KG.k_t)))
{
V f_3378 = default;
#line 1518 "platform"
if (R.Lt(t_3371, pt_3374))
{
#line 1518 "platform"
return pv_3375;
}
#line 1518 "platform"
f_3378 = R.Div(R.Sub(t_3371, pt_3374), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)(1.0e-9D)), R.Sub(R.Get(e_3377, KG.k_t), pt_3374)));
#line 1518 "platform"
if (R.SEq(R.Get(e_3377, KG.k_k), ((V)1)))
{
#line 1518 "platform"
return R.Add(pv_3375, R.Mul(R.Sub(R.Get(e_3377, KG.k_v), pv_3375), f_3378));
}
#line 1518 "platform"
if ((R.Le(pv_3375, ((V)0)) || R.Le(R.Get(e_3377, KG.k_v), ((V)0))))
{
#line 1518 "platform"
return pv_3375;
}
#line 1518 "platform"
return R.Mul(pv_3375, R.CallM(GL.c_Math.Get(), KG.k_pow, R.Div(R.Get(e_3377, KG.k_v), pv_3375), f_3378));
}
#line 1518 "platform"
pv_3375 = R.Get(e_3377, KG.k_v);
#line 1518 "platform"
pt_3374 = R.Get(e_3377, KG.k_t);
#line 1518 "platform"
continue;
}
#line 1519 "platform"
if (R.Gt(R.Get(e_3377, KG.k_t), t_3371))
{
#line 1519 "platform"
return pv_3375;
}
#line 1519 "platform"
if (R.SEq(R.Get(e_3377, KG.k_k), ((V)0)))
{
#line 1519 "platform"
pv_3375 = R.Get(e_3377, KG.k_v);
#line 1519 "platform"
pt_3374 = R.Get(e_3377, KG.k_t);
}
else
{
#line 1519 "platform"
if (R.SEq(R.Get(e_3377, KG.k_k), ((V)3)))
{
V nx_3379 = default;
V end_3380 = default;
V vv_3381 = default;
#line 1519 "platform"
nx_3379 = R.GetI(ev_3372, R.Add(i_3376, ((V)1)));
#line 1519 "platform"
end_3380 = ((R.T(nx_3379) && R.Le(R.Get(nx_3379, KG.k_t), t_3371)) ? R.Get(nx_3379, KG.k_t) : t_3371);
#line 1519 "platform"
vv_3381 = R.Add(R.Get(e_3377, KG.k_v), R.Mul(R.Sub(pv_3375, R.Get(e_3377, KG.k_v)), R.CallM(GL.c_Math.Get(), KG.k_exp, R.Div(R.Neg(R.Sub(end_3380, R.Get(e_3377, KG.k_t))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)(0.000001D)), R.Get(e_3377, KG.k_tc))))));
#line 1519 "platform"
if ((R.T(nx_3379) && R.Le(R.Get(nx_3379, KG.k_t), t_3371)))
{
#line 1519 "platform"
pv_3375 = vv_3381;
#line 1519 "platform"
pt_3374 = R.Get(nx_3379, KG.k_t);
#line 1519 "platform"
continue;
}
#line 1519 "platform"
return vv_3381;
}
}
}
}
#line 1519 "platform"
return pv_3375;
return V.Undef;
}));
R.Method(_cls5271, false, KG.k_setValueAtTime, R.Fn("setValueAtTime", 2, (V th5279, V v_3382, V t_3383) => {
#line 1520 "platform"
v_3382 = R.Pos(v_3382);
#line 1520 "platform"
t_3383 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Pos(t_3383));
#line 1520 "platform"
if ((!R.T(R.Call(GL.c_isFinite.Get(), V.Undef, v_3382)) || !R.T(R.Call(GL.c_isFinite.Get(), V.Undef, t_3383))))
{
#line 1520 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"non-finite")));
}
#line 1520 "platform"
R.CallM(th5279, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)0)).P(KG.k_v, v_3382).P(KG.k_t, t_3383)));
#line 1520 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5279, KG.k__n), KG.k__id), R.Get(th5279, KG.k__name), ((V)0), v_3382, t_3383, ((V)0));
#line 1520 "platform"
return th5279;
return V.Undef;
}));
R.Method(_cls5271, false, KG.k_linearRampToValueAtTime, R.Fn("linearRampToValueAtTime", 2, (V th5280, V v_3384, V t_3385) => {
#line 1521 "platform"
v_3384 = R.Pos(v_3384);
#line 1521 "platform"
t_3385 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Pos(t_3385));
#line 1521 "platform"
R.CallM(th5280, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)1)).P(KG.k_v, v_3384).P(KG.k_t, t_3385)));
#line 1521 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5280, KG.k__n), KG.k__id), R.Get(th5280, KG.k__name), ((V)1), v_3384, t_3385, ((V)0));
#line 1521 "platform"
return th5280;
return V.Undef;
}));
R.Method(_cls5271, false, KG.k_exponentialRampToValueAtTime, R.Fn("exponentialRampToValueAtTime", 2, (V th5281, V v_3386, V t_3387) => {
#line 1522 "platform"
v_3386 = R.Pos(v_3386);
#line 1522 "platform"
t_3387 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Pos(t_3387));
#line 1522 "platform"
if (R.SEq(v_3386, ((V)0)))
{
#line 1522 "platform"
throw new JsThrow(R.New(GL.c_RangeError.Get(), ((V)"exponential ramp to 0")));
}
#line 1522 "platform"
R.CallM(th5281, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)2)).P(KG.k_v, v_3386).P(KG.k_t, t_3387)));
#line 1522 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5281, KG.k__n), KG.k__id), R.Get(th5281, KG.k__name), ((V)2), v_3386, t_3387, ((V)0));
#line 1522 "platform"
return th5281;
return V.Undef;
}));
R.Method(_cls5271, false, KG.k_setTargetAtTime, R.Fn("setTargetAtTime", 3, (V th5282, V v_3388, V t_3389, V tc_3390) => {
#line 1523 "platform"
v_3388 = R.Pos(v_3388);
#line 1523 "platform"
t_3389 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Pos(t_3389));
#line 1523 "platform"
tc_3390 = R.Pos(tc_3390);
#line 1523 "platform"
R.CallM(th5282, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)3)).P(KG.k_v, v_3388).P(KG.k_t, t_3389).P(KG.k_tc, tc_3390)));
#line 1523 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5282, KG.k__n), KG.k__id), R.Get(th5282, KG.k__name), ((V)3), v_3388, t_3389, tc_3390);
#line 1523 "platform"
return th5282;
return V.Undef;
}));
R.Method(_cls5271, false, KG.k_setValueCurveAtTime, R.Fn("setValueCurveAtTime", 3, (V th5283, V curve_3391, V t_3392, V d_3393) => {
V n_3394 = default;
#line 1524 "platform"
n_3394 = R.Get(curve_3391, KG.k_length);
#line 1524 "platform"
{
V i_3395 = default;
i_3395 = ((V)0);
for (; R.Lt(i_3395, n_3394); R.PostInc(ref i_3395, 1))
{
#line 1524 "platform"
R.CallM(th5283, KG.k_linearRampToValueAtTime, R.GetI(curve_3391, i_3395), R.Add(t_3392, R.Div(R.Mul(d_3393, i_3395), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(n_3394, ((V)1))))));
}
}
#line 1524 "platform"
return th5283;
return V.Undef;
}));
R.Method(_cls5271, false, KG.k_cancelScheduledValues, R.Fn("cancelScheduledValues", 1, (V th5284, V t_3396) => {
V base_3397 = default;
#line 1525 "platform"
t_3396 = R.Pos(t_3396);
#line 1525 "platform"
base_3397 = R.CallM(th5284, KG.k__eval, t_3396);
#line 1525 "platform"
R.Set(th5284, KG.k__ev, R.CallM(R.Get(th5284, KG.k__ev), KG.k_filter, ((V)R.Fn("", 1, (V _ath5285, V e_3398) => {
return V.Bool(R.Lt(R.Get(e_3398, KG.k_t), t_3396));
}))));
#line 1525 "platform"
if (!R.T(R.Get(R.Get(th5284, KG.k__ev), KG.k_length)))
{
#line 1525 "platform"
R.Set(th5284, KG.k__v, base_3397);
}
#line 1525 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5284, KG.k__n), KG.k__id), R.Get(th5284, KG.k__name), ((V)4), ((V)0), t_3396, ((V)0));
#line 1525 "platform"
return th5284;
return V.Undef;
}));
R.Method(_cls5271, false, KG.k_cancelAndHoldAtTime, R.Fn("cancelAndHoldAtTime", 1, (V th5286, V t_3399) => {
V v_3400 = default;
#line 1526 "platform"
v_3400 = R.CallM(th5286, KG.k__eval, t_3399);
#line 1526 "platform"
R.CallM(th5286, KG.k_cancelScheduledValues, t_3399);
#line 1526 "platform"
R.CallM(th5286, KG.k_setValueAtTime, v_3400, t_3399);
#line 1526 "platform"
return th5286;
return V.Undef;
}));
R.Method(_cls5271, false, KG.k_connect, R.Fn("connect", 0, (V th5287) => {
return V.Undef;
}));
AudioParam_357 = _cls5271;
}
#line 1529 "platform"
__audioFin_358 = (R.SEq(((V)R.TypeOf(GL.c_FinalizationRegistry.TypeofGet())), ((V)"function")) ? R.New(GL.c_FinalizationRegistry.Get(), ((V)R.Fn("", 1, (V _ath5288, V id_3401) => {
return R.Call(__acmd_356, V.Undef, ((V)"gc"), id_3401);
}))) : V.Null);
#line 1530 "platform"
{
V _par5289 = EventTarget_93;
JsFunction _cls5289 = R.Class(R.Fn("AudioNode", 3, (V th5290, V[] args5290) => {
V _t5291 = default;
V ctx_3402 = default;
V kind_3403 = default;
V args_3404 = default;
ctx_3402 = R.Arg(args5290, 0);
kind_3403 = R.Arg(args5290, 1);
args_3404 = R.Arg(args5290, 2);
#line 1530 "platform"
R.SuperCall(_par5289, th5290);
#line 1530 "platform"
R.Set(th5290, KG.k_context, ctx_3402);
#line 1530 "platform"
R.Set(th5290, KG.k__id, R.PostInc(ref __audioSeq_354, 1));
#line 1530 "platform"
R.Set(th5290, KG.k__kind, kind_3403);
#line 1530 "platform"
R.Set(th5290, KG.k_numberOfInputs, ((V)1));
#line 1530 "platform"
R.Set(th5290, KG.k_numberOfOutputs, ((V)1));
#line 1530 "platform"
R.Set(th5290, KG.k_channelCount, ((V)2));
#line 1530 "platform"
R.Call(__acmd_356, V.Undef, ((V)"new"), R.Get(th5290, KG.k__id), kind_3403, (R.T(_t5291 = args_3404) ? _t5291 : V.Null));
#line 1530 "platform"
if (R.T(__audioFin_358))
{
#line 1530 "platform"
R.CallM(__audioFin_358, KG.k_register, th5290, R.Get(th5290, KG.k__id));
}
return V.Undef;
}), _par5289);
R.Method(_cls5289, false, KG.k_connect, R.Fn("connect", 3, (V th5292, V dst_3405, V out_3406, V inp_3407) => {
#line 1531 "platform"
if (R.InstOf(dst_3405, AudioParam_357))
{
#line 1531 "platform"
R.Call(__acmd_356, V.Undef, ((V)"con"), R.Get(th5292, KG.k__id), R.Get(R.Get(dst_3405, KG.k__n), KG.k__id), R.Get(dst_3405, KG.k__name));
#line 1531 "platform"
return V.Undef;
}
#line 1531 "platform"
if ((!R.T(dst_3405) || (R.Get(dst_3405, KG.k__id)).IsUndef))
{
#line 1531 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"connect target")));
}
#line 1531 "platform"
R.Call(__acmd_356, V.Undef, ((V)"con"), R.Get(th5292, KG.k__id), R.Get(dst_3405, KG.k__id), V.Null);
#line 1531 "platform"
return dst_3405;
return V.Undef;
}));
R.Method(_cls5289, false, KG.k_disconnect, R.Fn("disconnect", 1, (V th5293, V dst_3408) => {
#line 1532 "platform"
if (((dst_3408).IsUndef || R.SEq(((V)R.TypeOf(dst_3408)), ((V)"number"))))
{
#line 1532 "platform"
R.Call(__acmd_356, V.Undef, ((V)"dis"), R.Get(th5293, KG.k__id), V.Null, V.Null);
}
else
{
#line 1532 "platform"
if (R.InstOf(dst_3408, AudioParam_357))
{
#line 1532 "platform"
R.Call(__acmd_356, V.Undef, ((V)"dis"), R.Get(th5293, KG.k__id), R.Get(R.Get(dst_3408, KG.k__n), KG.k__id), R.Get(dst_3408, KG.k__name));
}
else
{
#line 1532 "platform"
R.Call(__acmd_356, V.Undef, ((V)"dis"), R.Get(th5293, KG.k__id), R.Get(dst_3408, KG.k__id), V.Null);
}
}
return V.Undef;
}));
AudioNode_359 = _cls5289;
}
#line 1533 "platform"
{
V _par5294 = AudioNode_359;
JsFunction _cls5294 = R.Class(R.Fn("GainNode", 1, (V th5295, V[] args5295) => {
V ctx_3409 = default;
ctx_3409 = R.Arg(args5295, 0);
#line 1533 "platform"
R.SuperCall(_par5294, th5295, ctx_3409, ((V)"gain"));
#line 1533 "platform"
R.Set(th5295, KG.k_gain, R.New(AudioParam_357, th5295, ((V)"gain"), ((V)1)));
return V.Undef;
}), _par5294);
GainNode_360 = _cls5294;
}
#line 1534 "platform"
{
V _par5296 = AudioNode_359;
JsFunction _cls5296 = R.Class(R.Fn("OscillatorNode", 1, (V th5297, V[] args5297) => {
V ctx_3410 = default;
ctx_3410 = R.Arg(args5297, 0);
#line 1534 "platform"
R.SuperCall(_par5296, th5297, ctx_3410, ((V)"osc"));
#line 1534 "platform"
R.Set(th5297, KG.k_frequency, R.New(AudioParam_357, th5297, ((V)"frequency"), ((V)440)));
#line 1534 "platform"
R.Set(th5297, KG.k_detune, R.New(AudioParam_357, th5297, ((V)"detune"), ((V)0)));
#line 1534 "platform"
R.Set(th5297, KG.k__type, ((V)"sine"));
#line 1534 "platform"
R.Set(th5297, KG.k_onended, V.Null);
return V.Undef;
}), _par5296);
R.Getter(_cls5296, false, KG.k_type, R.Fn("get type", 0, (V th5298) => {
#line 1535 "platform"
return R.Get(th5298, KG.k__type);
return V.Undef;
}));
R.Setter(_cls5296, false, KG.k_type, R.Fn("set type", 1, (V th5299, V v_3411) => {
#line 1535 "platform"
if (!R.T(R.CallM(((V)R.Re("^(sine|square|sawtooth|triangle)$", "")), KG.k_test, v_3411)))
{
#line 1535 "platform"
return V.Undef;
}
#line 1535 "platform"
R.Set(th5299, KG.k__type, v_3411);
#line 1535 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5299, KG.k__id), ((V)"type"), v_3411);
return V.Undef;
}));
R.Method(_cls5296, false, KG.k_setPeriodicWave, R.Fn("setPeriodicWave", 0, (V th5300) => {
return V.Undef;
}));
R.Method(_cls5296, false, KG.k_start, R.Fn("start", 1, (V th5301, V t_3412) => {
V _t5302 = default;
#line 1537 "platform"
if (R.T(R.Get(th5301, KG.k__st)))
{
#line 1537 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"already started"), ((V)"InvalidStateError")));
}
#line 1537 "platform"
R.Set(th5301, KG.k__st, V.True);
#line 1537 "platform"
R.Call(__acmd_356, V.Undef, ((V)"start"), R.Get(th5301, KG.k__id), (R.T(_t5302 = R.Pos(t_3412)) ? _t5302 : ((V)0)), ((V)0), ((V)(-1)));
#line 1537 "platform"
R.CallM(__audioEnd_372, KG.k_set, R.Get(th5301, KG.k__id), th5301);
return V.Undef;
}));
R.Method(_cls5296, false, KG.k_stop, R.Fn("stop", 1, (V th5303, V t_3413) => {
V _t5304 = default;
#line 1538 "platform"
if (!R.T(R.Get(th5303, KG.k__st)))
{
#line 1538 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"not started"), ((V)"InvalidStateError")));
}
#line 1538 "platform"
R.Call(__acmd_356, V.Undef, ((V)"stop"), R.Get(th5303, KG.k__id), (R.T(_t5304 = R.Pos(t_3413)) ? _t5304 : ((V)0)));
return V.Undef;
}));
OscillatorNode_361 = _cls5296;
}
#line 1539 "platform"
{
V _par5305 = AudioNode_359;
JsFunction _cls5305 = R.Class(R.Fn("BiquadFilterNode", 1, (V th5306, V[] args5306) => {
V ctx_3414 = default;
ctx_3414 = R.Arg(args5306, 0);
#line 1539 "platform"
R.SuperCall(_par5305, th5306, ctx_3414, ((V)"biquad"));
#line 1539 "platform"
R.Set(th5306, KG.k_frequency, R.New(AudioParam_357, th5306, ((V)"frequency"), ((V)350)));
#line 1539 "platform"
R.Set(th5306, KG.k_Q, R.New(AudioParam_357, th5306, ((V)"Q"), ((V)1)));
#line 1539 "platform"
R.Set(th5306, KG.k_gain, R.New(AudioParam_357, th5306, ((V)"gain"), ((V)0)));
#line 1539 "platform"
R.Set(th5306, KG.k_detune, R.New(AudioParam_357, th5306, ((V)"detune"), ((V)0)));
#line 1539 "platform"
R.Set(th5306, KG.k__type, ((V)"lowpass"));
return V.Undef;
}), _par5305);
R.Getter(_cls5305, false, KG.k_type, R.Fn("get type", 0, (V th5307) => {
#line 1540 "platform"
return R.Get(th5307, KG.k__type);
return V.Undef;
}));
R.Setter(_cls5305, false, KG.k_type, R.Fn("set type", 1, (V th5308, V v_3415) => {
#line 1540 "platform"
R.Set(th5308, KG.k__type, v_3415);
#line 1540 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5308, KG.k__id), ((V)"type"), v_3415);
return V.Undef;
}));
R.Method(_cls5305, false, KG.k_getFrequencyResponse, R.Fn("getFrequencyResponse", 0, (V th5309) => {
return V.Undef;
}));
BiquadFilterNode_362 = _cls5305;
}
#line 1541 "platform"
{
V _par5310 = AudioNode_359;
JsFunction _cls5310 = R.Class(R.Fn("DynamicsCompressorNode", 1, (V th5311, V[] args5311) => {
V ctx_3416 = default;
ctx_3416 = R.Arg(args5311, 0);
#line 1541 "platform"
R.SuperCall(_par5310, th5311, ctx_3416, ((V)"comp"));
#line 1541 "platform"
R.Set(th5311, KG.k_threshold, R.New(AudioParam_357, th5311, ((V)"threshold"), ((V)(-24))));
#line 1541 "platform"
R.Set(th5311, KG.k_knee, R.New(AudioParam_357, th5311, ((V)"knee"), ((V)30)));
#line 1541 "platform"
R.Set(th5311, KG.k_ratio, R.New(AudioParam_357, th5311, ((V)"ratio"), ((V)12)));
#line 1541 "platform"
R.Set(th5311, KG.k_attack, R.New(AudioParam_357, th5311, ((V)"attack"), ((V)(0.003D))));
#line 1541 "platform"
R.Set(th5311, KG.k_release, R.New(AudioParam_357, th5311, ((V)"release"), ((V)(0.25D))));
#line 1541 "platform"
R.Set(th5311, KG.k_reduction, ((V)0));
return V.Undef;
}), _par5310);
DynamicsCompressorNode_363 = _cls5310;
}
#line 1542 "platform"
{
V _par5312 = AudioNode_359;
JsFunction _cls5312 = R.Class(R.Fn("StereoPannerNode", 1, (V th5313, V[] args5313) => {
V ctx_3417 = default;
ctx_3417 = R.Arg(args5313, 0);
#line 1542 "platform"
R.SuperCall(_par5312, th5313, ctx_3417, ((V)"pan"));
#line 1542 "platform"
R.Set(th5313, KG.k_pan, R.New(AudioParam_357, th5313, ((V)"pan"), ((V)0)));
return V.Undef;
}), _par5312);
StereoPannerNode_364 = _cls5312;
}
#line 1543 "platform"
{
V _par5314 = AudioNode_359;
JsFunction _cls5314 = R.Class(R.Fn("DelayNode", 2, (V th5315, V[] args5315) => {
V _t5316 = default;
V ctx_3418 = default;
V max_3419 = default;
ctx_3418 = R.Arg(args5315, 0);
max_3419 = R.Arg(args5315, 1);
#line 1543 "platform"
R.SuperCall(_par5314, th5315, ctx_3418, ((V)"delay"), ((V)R.Arr((R.T(_t5316 = max_3419) ? _t5316 : ((V)1)))));
#line 1543 "platform"
R.Set(th5315, KG.k_delayTime, R.New(AudioParam_357, th5315, ((V)"delayTime"), ((V)0)));
return V.Undef;
}), _par5314);
DelayNode_365 = _cls5314;
}
#line 1544 "platform"
{
V _par5317 = AudioNode_359;
JsFunction _cls5317 = R.Class(R.Fn("WaveShaperNode", 1, (V th5318, V[] args5318) => {
V ctx_3420 = default;
ctx_3420 = R.Arg(args5318, 0);
#line 1544 "platform"
R.SuperCall(_par5317, th5318, ctx_3420, ((V)"shaper"));
#line 1544 "platform"
R.Set(th5318, KG.k__curve, V.Null);
#line 1544 "platform"
R.Set(th5318, KG.k_oversample, ((V)"none"));
return V.Undef;
}), _par5317);
R.Getter(_cls5317, false, KG.k_curve, R.Fn("get curve", 0, (V th5319) => {
#line 1544 "platform"
return R.Get(th5319, KG.k__curve);
return V.Undef;
}));
R.Setter(_cls5317, false, KG.k_curve, R.Fn("set curve", 1, (V th5320, V c_3421) => {
#line 1544 "platform"
R.Set(th5320, KG.k__curve, c_3421);
#line 1544 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5320, KG.k__id), ((V)"curve"), (R.T(c_3421) ? R.CallM(GL.c_Array.Get(), KG.k_from, c_3421) : V.Null));
return V.Undef;
}));
WaveShaperNode_366 = _cls5317;
}
#line 1545 "platform"
{
V _par5321 = AudioNode_359;
JsFunction _cls5321 = R.Class(R.Fn("ConvolverNode", 1, (V th5322, V[] args5322) => {
V ctx_3422 = default;
ctx_3422 = R.Arg(args5322, 0);
#line 1545 "platform"
R.SuperCall(_par5321, th5322, ctx_3422, ((V)"gain"));
#line 1545 "platform"
R.Set(th5322, KG.k_buffer, V.Null);
#line 1545 "platform"
R.Set(th5322, KG.k_normalize, V.True);
return V.Undef;
}), _par5321);
ConvolverNode_367 = _cls5321;
}
#line 1546 "platform"
{
V _par5323 = AudioNode_359;
JsFunction _cls5323 = R.Class(R.Fn("AnalyserNode", 1, (V th5324, V[] args5324) => {
V ctx_3423 = default;
ctx_3423 = R.Arg(args5324, 0);
#line 1546 "platform"
R.SuperCall(_par5323, th5324, ctx_3423, ((V)"gain"));
#line 1546 "platform"
R.Set(th5324, KG.k_fftSize, ((V)2048));
#line 1546 "platform"
R.Set(th5324, KG.k_frequencyBinCount, ((V)1024));
return V.Undef;
}), _par5323);
R.Method(_cls5323, false, KG.k_getByteFrequencyData, R.Fn("getByteFrequencyData", 1, (V th5325, V a_3424) => {
#line 1546 "platform"
R.CallM(a_3424, KG.k_fill, ((V)0));
return V.Undef;
}));
R.Method(_cls5323, false, KG.k_getFloatTimeDomainData, R.Fn("getFloatTimeDomainData", 1, (V th5326, V a_3425) => {
#line 1546 "platform"
R.CallM(a_3425, KG.k_fill, ((V)0));
return V.Undef;
}));
R.Method(_cls5323, false, KG.k_getByteTimeDomainData, R.Fn("getByteTimeDomainData", 1, (V th5327, V a_3426) => {
#line 1546 "platform"
R.CallM(a_3426, KG.k_fill, ((V)128));
return V.Undef;
}));
AnalyserNode_368 = _cls5323;
}
#line 1547 "platform"
{
V _par5328 = V.Undef;
JsFunction _cls5328 = R.Class(R.Fn("AudioBuffer", 1, (V th5329, V[] args5329) => {
V _t5330 = default, _t5331 = default;
V o_3427 = default;
o_3427 = R.Arg(args5329, 0);
#line 1547 "platform"
R.Set(th5329, KG.k_numberOfChannels, (R.T(_t5330 = R.Get(o_3427, KG.k_numberOfChannels)) ? _t5330 : ((V)1)));
#line 1547 "platform"
R.Set(th5329, KG.k_length, R.BitOr(R.Get(o_3427, KG.k_length), ((V)0)));
#line 1547 "platform"
R.Set(th5329, KG.k_sampleRate, (R.T(_t5331 = R.Get(o_3427, KG.k_sampleRate)) ? _t5331 : ((V)48000)));
#line 1547 "platform"
R.Set(th5329, KG.k_duration, R.Div(R.Get(th5329, KG.k_length), R.Get(th5329, KG.k_sampleRate)));
#line 1547 "platform"
R.Set(th5329, KG.k__ch, ((V)R.Arr()));
#line 1547 "platform"
{
V i_3428 = default;
i_3428 = ((V)0);
for (; R.Lt(i_3428, R.Get(th5329, KG.k_numberOfChannels)); R.PostInc(ref i_3428, 1))
{
#line 1547 "platform"
R.CallM(R.Get(th5329, KG.k__ch), KG.k_push, R.New(GL.c_Float32Array.Get(), R.Get(th5329, KG.k_length)));
}
}
#line 1547 "platform"
R.Set(th5329, KG.k__id, ((V)0));
#line 1547 "platform"
R.Set(th5329, KG.k__dirty, V.True);
return V.Undef;
}), _par5328);
R.Method(_cls5328, false, KG.k_getChannelData, R.Fn("getChannelData", 1, (V th5332, V i_3429) => {
#line 1548 "platform"
R.Set(th5332, KG.k__dirty, V.True);
#line 1548 "platform"
return R.GetI(R.Get(th5332, KG.k__ch), i_3429);
return V.Undef;
}));
R.Method(_cls5328, false, KG.k_copyToChannel, R.Fn("copyToChannel", 3, (V th5333, V src_3430, V i_3431, V o_3432) => {
V _t5334 = default;
#line 1548 "platform"
R.CallM(R.GetI(R.Get(th5333, KG.k__ch), i_3431), KG.k_set, src_3430, (R.T(_t5334 = o_3432) ? _t5334 : ((V)0)));
#line 1548 "platform"
R.Set(th5333, KG.k__dirty, V.True);
return V.Undef;
}));
R.Method(_cls5328, false, KG.k_copyFromChannel, R.Fn("copyFromChannel", 3, (V th5335, V dst_3433, V i_3434, V o_3435) => {
V _t5336 = default, _t5337 = default;
#line 1548 "platform"
R.CallM(dst_3433, KG.k_set, R.CallM(R.GetI(R.Get(th5335, KG.k__ch), i_3434), KG.k_subarray, (R.T(_t5336 = o_3435) ? _t5336 : ((V)0)), R.Add((R.T(_t5337 = o_3435) ? _t5337 : ((V)0)), R.Get(dst_3433, KG.k_length))));
return V.Undef;
}));
R.Method(_cls5328, false, KG.k__upload, R.Fn("_upload", 0, (V th5338) => {
#line 1549 "platform"
if (R.T(R.Get(th5338, KG.k__native)))
{
#line 1549 "platform"
return R.Get(th5338, KG.k__id);
}
#line 1549 "platform"
if (!R.T(R.Get(th5338, KG.k__id)))
{
#line 1549 "platform"
R.Set(th5338, KG.k__id, R.PostInc(ref __audioSeq_354, 1));
}
#line 1549 "platform"
if (R.T(R.Get(th5338, KG.k__dirty)))
{
V all_3436 = default;
#line 1549 "platform"
R.Set(th5338, KG.k__dirty, V.False);
#line 1549 "platform"
R.Call(__aflush_355, V.Undef);
#line 1549 "platform"
all_3436 = R.New(GL.c_Float32Array.Get(), R.Mul(R.Get(th5338, KG.k_length), R.Get(th5338, KG.k_numberOfChannels)));
#line 1549 "platform"
{
V c_3437 = default;
c_3437 = ((V)0);
for (; R.Lt(c_3437, R.Get(th5338, KG.k_numberOfChannels)); R.PostInc(ref c_3437, 1))
{
#line 1549 "platform"
R.CallM(all_3436, KG.k_set, R.GetI(R.Get(th5338, KG.k__ch), c_3437), R.Mul(c_3437, R.Get(th5338, KG.k_length)));
}
}
#line 1549 "platform"
R.CallM(__H_1, KG.k_audioBuffer, R.Get(th5338, KG.k__id), R.Get(th5338, KG.k_numberOfChannels), R.Get(th5338, KG.k_length), R.Get(th5338, KG.k_sampleRate), R.Get(all_3436, KG.k_buffer));
}
#line 1549 "platform"
return R.Get(th5338, KG.k__id);
return V.Undef;
}));
AudioBuffer_369 = _cls5328;
}
#line 1550 "platform"
{
V _par5339 = AudioNode_359;
JsFunction _cls5339 = R.Class(R.Fn("AudioBufferSourceNode", 1, (V th5340, V[] args5340) => {
V ctx_3438 = default;
ctx_3438 = R.Arg(args5340, 0);
#line 1550 "platform"
R.SuperCall(_par5339, th5340, ctx_3438, ((V)"src"));
#line 1550 "platform"
R.Set(th5340, KG.k_playbackRate, R.New(AudioParam_357, th5340, ((V)"playbackRate"), ((V)1)));
#line 1550 "platform"
R.Set(th5340, KG.k_detune, R.New(AudioParam_357, th5340, ((V)"detune"), ((V)0)));
#line 1550 "platform"
R.Set(th5340, KG.k__buf, V.Null);
#line 1550 "platform"
R.Set(th5340, KG.k__loop, V.False);
#line 1550 "platform"
R.Set(th5340, KG.k_loopStart, ((V)0));
#line 1550 "platform"
R.Set(th5340, KG.k_loopEnd, ((V)0));
#line 1550 "platform"
R.Set(th5340, KG.k_onended, V.Null);
return V.Undef;
}), _par5339);
R.Getter(_cls5339, false, KG.k_buffer, R.Fn("get buffer", 0, (V th5341) => {
#line 1551 "platform"
return R.Get(th5341, KG.k__buf);
return V.Undef;
}));
R.Setter(_cls5339, false, KG.k_buffer, R.Fn("set buffer", 1, (V th5342, V b_3439) => {
#line 1551 "platform"
R.Set(th5342, KG.k__buf, b_3439);
return V.Undef;
}));
R.Getter(_cls5339, false, KG.k_loop, R.Fn("get loop", 0, (V th5343) => {
#line 1552 "platform"
return R.Get(th5343, KG.k__loop);
return V.Undef;
}));
R.Setter(_cls5339, false, KG.k_loop, R.Fn("set loop", 1, (V th5344, V v_3440) => {
#line 1552 "platform"
R.Set(th5344, KG.k__loop, V.Bool(!!R.T(v_3440)));
#line 1552 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5344, KG.k__id), ((V)"loop"), R.Get(th5344, KG.k__loop));
return V.Undef;
}));
R.Method(_cls5339, false, KG.k_start, R.Fn("start", 3, (V th5345, V t_3441, V off_3442, V dur_3443) => {
V _t5346 = default, _t5347 = default;
#line 1553 "platform"
if (R.T(R.Get(th5345, KG.k__st)))
{
#line 1553 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"already started"), ((V)"InvalidStateError")));
}
#line 1553 "platform"
R.Set(th5345, KG.k__st, V.True);
#line 1553 "platform"
if (R.T(R.Get(th5345, KG.k__buf)))
{
V id_3444 = default;
#line 1553 "platform"
id_3444 = R.CallM(R.Get(th5345, KG.k__buf), KG.k__upload);
#line 1553 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5345, KG.k__id), ((V)"buffer"), id_3444);
}
#line 1553 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5345, KG.k__id), ((V)"loopRange"), ((V)R.Arr(R.Get(th5345, KG.k_loopStart), R.Get(th5345, KG.k_loopEnd))));
#line 1553 "platform"
R.Call(__acmd_356, V.Undef, ((V)"start"), R.Get(th5345, KG.k__id), (R.T(_t5346 = R.Pos(t_3441)) ? _t5346 : ((V)0)), (R.T(_t5347 = R.Pos(off_3442)) ? _t5347 : ((V)0)), ((dur_3443).IsUndef ? ((V)(-1)) : R.Pos(dur_3443)));
#line 1553 "platform"
R.CallM(__audioEnd_372, KG.k_set, R.Get(th5345, KG.k__id), th5345);
return V.Undef;
}));
R.Method(_cls5339, false, KG.k_stop, R.Fn("stop", 1, (V th5348, V t_3445) => {
V _t5349 = default;
#line 1554 "platform"
if (!R.T(R.Get(th5348, KG.k__st)))
{
#line 1554 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"not started"), ((V)"InvalidStateError")));
}
#line 1554 "platform"
R.Call(__acmd_356, V.Undef, ((V)"stop"), R.Get(th5348, KG.k__id), (R.T(_t5349 = R.Pos(t_3445)) ? _t5349 : ((V)0)));
return V.Undef;
}));
AudioBufferSourceNode_370 = _cls5339;
}
#line 1555 "platform"
{
V _par5350 = AudioNode_359;
JsFunction _cls5350 = R.Class(R.Fn("MediaElementAudioSourceNode", 2, (V th5351, V[] args5351) => {
V ctx_3446 = default;
V o_3447 = default;
V el_3448 = default;
ctx_3446 = R.Arg(args5351, 0);
o_3447 = R.Arg(args5351, 1);
#line 1555 "platform"
el_3448 = R.Get(o_3447, KG.k_mediaElement);
#line 1555 "platform"
if (R.T(R.Get(el_3448, KG.k__srcNode)))
{
#line 1555 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"already connected"), ((V)"InvalidStateError")));
}
#line 1555 "platform"
R.SuperCall(_par5350, th5351, ctx_3446, ((V)"media"), ((V)R.Arr(R.Get(el_3448, KG.k__mid))));
#line 1555 "platform"
R.Set(th5351, KG.k_mediaElement, el_3448);
#line 1555 "platform"
R.Set(el_3448, KG.k__srcNode, th5351);
return V.Undef;
}), _par5350);
MediaElementAudioSourceNode_371 = _cls5350;
}
#line 1556 "platform"
__audioEnd_372 = R.New(GL.c_Map.Get());
#line 1557 "platform"
{
V _par5352 = EventTarget_93;
JsFunction _cls5352 = R.Class(R.Fn("BaseAudioContext", 0, (V th5352, V[] a5352) => { R.SuperCall(_par5352, th5352, a5352); return V.Undef; }), _par5352);
BaseAudioContext_373 = _cls5352;
}
#line 1558 "platform"
__actx_374 = V.Null;
#line 1559 "platform"
{
V _par5353 = BaseAudioContext_373;
JsFunction _cls5353 = R.Class(R.Fn("AudioContext", 0, (V th5354, V[] args5354) => {
#line 1559 "platform"
R.SuperCall(_par5353, th5354);
#line 1559 "platform"
R.Set(th5354, KG.k__state, ((V)"suspended"));
#line 1559 "platform"
R.Set(th5354, KG.k_sampleRate, R.CallM(__H_1, KG.k_audioRate));
#line 1559 "platform"
R.Set(th5354, KG.k_destination, ((V)JsObject.New().P(KG.k__id, ((V)0)).P(KG.k_context, th5354).P(KG.k_maxChannelCount, ((V)2)).P(KG.k_channelCount, ((V)2))));
#line 1559 "platform"
R.Set(th5354, KG.k_listener, ((V)JsObject.New()));
#line 1559 "platform"
R.Set(th5354, KG.k_baseLatency, ((V)(0.01D)));
#line 1559 "platform"
R.Set(th5354, KG.k_outputLatency, ((V)(0.02D)));
#line 1559 "platform"
R.Set(th5354, KG.k_onstatechange, V.Null);
#line 1559 "platform"
__actx_374 = th5354;
#line 1559 "platform"
R.Call(__acmd_356, V.Undef, ((V)"ctx"), ((V)1));
#line 1560 "platform"
R.CallM(th5354, KG.k__setState, ((V)"running"));
return V.Undef;
}), _par5353);
R.Getter(_cls5353, false, KG.k_state, R.Fn("get state", 0, (V th5355) => {
#line 1561 "platform"
return R.Get(th5355, KG.k__state);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k__setState, R.Fn("_setState", 1, (V th5356, V s_3449) => {
#line 1561 "platform"
if (R.SEq(R.Get(th5356, KG.k__state), s_3449))
{
#line 1561 "platform"
return V.Undef;
}
#line 1561 "platform"
R.Set(th5356, KG.k__state, s_3449);
#line 1561 "platform"
R.Call(__acmd_356, V.Undef, ((V)"state"), s_3449);
#line 1561 "platform"
try
{
#line 1561 "platform"
R.CallM(th5356, KG.k_dispatchEvent, R.New(Event_78, ((V)"statechange")));
#line 1561 "platform"
if (R.T(R.Get(th5356, KG.k_onstatechange)))
{
#line 1561 "platform"
R.CallM(th5356, KG.k_onstatechange);
}
}
catch (Exception _ex5357)
{
V e_3450 = R.Caught(_ex5357);
}
return V.Undef;
}));
R.Getter(_cls5353, false, KG.k_currentTime, R.Fn("get currentTime", 0, (V th5358) => {
#line 1562 "platform"
return R.CallM(__H_1, KG.k_audioTime);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_resume, R.Fn("resume", 0, (V th5359) => {
#line 1563 "platform"
if (R.SNe(R.Get(th5359, KG.k__state), ((V)"closed")))
{
#line 1563 "platform"
R.CallM(th5359, KG.k__setState, ((V)"running"));
}
#line 1563 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_suspend, R.Fn("suspend", 0, (V th5360) => {
#line 1563 "platform"
if (R.SNe(R.Get(th5360, KG.k__state), ((V)"closed")))
{
#line 1563 "platform"
R.CallM(th5360, KG.k__setState, ((V)"suspended"));
}
#line 1563 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_close, R.Fn("close", 0, (V th5361) => {
#line 1563 "platform"
R.CallM(th5361, KG.k__setState, ((V)"closed"));
#line 1563 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createGain, R.Fn("createGain", 0, (V th5362) => {
#line 1564 "platform"
return R.New(GainNode_360, th5362);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createOscillator, R.Fn("createOscillator", 0, (V th5363) => {
#line 1564 "platform"
return R.New(OscillatorNode_361, th5363);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createBiquadFilter, R.Fn("createBiquadFilter", 0, (V th5364) => {
#line 1564 "platform"
return R.New(BiquadFilterNode_362, th5364);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createDynamicsCompressor, R.Fn("createDynamicsCompressor", 0, (V th5365) => {
#line 1564 "platform"
return R.New(DynamicsCompressorNode_363, th5365);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createStereoPanner, R.Fn("createStereoPanner", 0, (V th5366) => {
#line 1564 "platform"
return R.New(StereoPannerNode_364, th5366);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createDelay, R.Fn("createDelay", 1, (V th5367, V m_3451) => {
#line 1564 "platform"
return R.New(DelayNode_365, th5367, m_3451);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createWaveShaper, R.Fn("createWaveShaper", 0, (V th5368) => {
#line 1564 "platform"
return R.New(WaveShaperNode_366, th5368);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createConvolver, R.Fn("createConvolver", 0, (V th5369) => {
#line 1564 "platform"
return R.New(ConvolverNode_367, th5369);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createAnalyser, R.Fn("createAnalyser", 0, (V th5370) => {
#line 1564 "platform"
return R.New(AnalyserNode_368, th5370);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createBufferSource, R.Fn("createBufferSource", 0, (V th5371) => {
#line 1565 "platform"
return R.New(AudioBufferSourceNode_370, th5371);
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createBuffer, R.Fn("createBuffer", 3, (V th5372, V ch_3452, V len_3453, V sr_3454) => {
#line 1565 "platform"
return R.New(AudioBuffer_369, ((V)JsObject.New().P(KG.k_numberOfChannels, ch_3452).P(KG.k_length, len_3453).P(KG.k_sampleRate, sr_3454)));
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createMediaElementSource, R.Fn("createMediaElementSource", 1, (V th5373, V el_3455) => {
#line 1565 "platform"
return R.New(MediaElementAudioSourceNode_371, th5373, ((V)JsObject.New().P(KG.k_mediaElement, el_3455)));
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_createPeriodicWave, R.Fn("createPeriodicWave", 0, (V th5374) => {
#line 1566 "platform"
return ((V)JsObject.New());
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_getOutputTimestamp, R.Fn("getOutputTimestamp", 0, (V th5375) => {
#line 1567 "platform"
return ((V)JsObject.New().P(KG.k_contextTime, R.Get(th5375, KG.k_currentTime)).P(KG.k_performanceTime, R.CallM(GL.c_performance.Get(), KG.k_now)));
return V.Undef;
}));
R.Method(_cls5353, false, KG.k_decodeAudioData, R.Fn("decodeAudioData", 3, (V th5376, V ab_3456, V ok_3457, V err_3458) => {
#line 1568 "platform"
return R.New(GL.c_Promise.Get(), ((V)R.Fn("", 2, (V _ath5377, V res_3459, V rej_3460) => {
#line 1568 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5378) => {
V meta_3461 = default;
V p_3462 = default;
V b_3463 = default;
#line 1568 "platform"
meta_3461 = V.Null;
#line 1568 "platform"
try
{
V u_3464 = default;
#line 1568 "platform"
R.Call(__aflush_355, V.Undef);
#line 1568 "platform"
u_3464 = (R.InstOf(ab_3456, GL.c_ArrayBuffer.Get()) ? ab_3456 : R.Get(ab_3456, KG.k_buffer));
#line 1568 "platform"
meta_3461 = R.CallM(__H_1, KG.k_decodeAudio, u_3464);
}
catch (Exception _ex5379)
{
V e_3465 = R.Caught(_ex5379);
#line 1568 "platform"
meta_3461 = V.Null;
}
#line 1569 "platform"
if (!R.T(meta_3461))
{
V ex_3466 = default;
#line 1569 "platform"
ex_3466 = R.New(DOMException_77, ((V)"Unable to decode audio data"), ((V)"EncodingError"));
#line 1569 "platform"
if (R.T(err_3458))
{
#line 1569 "platform"
R.Call(err_3458, V.Undef, ex_3466);
}
#line 1569 "platform"
R.Call(rej_3460, V.Undef, ex_3466);
#line 1569 "platform"
return V.Undef;
}
#line 1569 "platform"
p_3462 = R.CallM(meta_3461, KG.k_split, ((V)","));
#line 1569 "platform"
b_3463 = R.New(AudioBuffer_369, ((V)JsObject.New().P(KG.k_numberOfChannels, R.Pos(R.GetI(p_3462, ((V)1)))).P(KG.k_length, R.Pos(R.GetI(p_3462, ((V)2)))).P(KG.k_sampleRate, R.Pos(R.GetI(p_3462, ((V)3))))));
#line 1569 "platform"
R.Set(b_3463, KG.k__id, R.Pos(R.GetI(p_3462, ((V)0))));
#line 1569 "platform"
R.Set(b_3463, KG.k__native, V.True);
#line 1569 "platform"
R.Set(b_3463, KG.k__dirty, V.False);
#line 1569 "platform"
if (R.T(ok_3457))
{
#line 1569 "platform"
R.Call(ok_3457, V.Undef, b_3463);
}
#line 1569 "platform"
R.Call(res_3459, V.Undef, b_3463);
return V.Undef;
})), ((V)0));
return V.Undef;
})));
return V.Undef;
}));
AudioContext_375 = _cls5353;
}
#line 1570 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioContext, AudioContext_375);
#line 1570 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_webkitAudioContext, AudioContext_375);
#line 1570 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioParam, AudioParam_357);
#line 1570 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioNode, AudioNode_359);
#line 1570 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_GainNode, GainNode_360);
#line 1570 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioBuffer, AudioBuffer_369);
#line 1570 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_OscillatorNode, OscillatorNode_361);
#line 1570 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioBufferSourceNode, AudioBufferSourceNode_370);
#line 1570 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_BiquadFilterNode, BiquadFilterNode_362);
#line 1571 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_OfflineAudioContext, V.Undef);
#line 1573 "platform"
__media_376 = R.New(GL.c_Map.Get());
#line 1573 "platform"
__mediaSeq_377 = ((V)1);
#line 1574 "platform"
{
V _par5380 = HTMLElement_111;
JsFunction _cls5380 = R.Class(R.Fn("HTMLMediaElement", 1, (V th5381, V[] args5381) => {
V tag_3467 = default;
tag_3467 = R.Arg(args5381, 0);
#line 1574 "platform"
R.SuperCall(_par5380, th5381, tag_3467);
#line 1574 "platform"
R.Set(th5381, KG.k__mid, R.PostInc(ref __mediaSeq_377, 1));
#line 1574 "platform"
R.CallM(__media_376, KG.k_set, R.Get(th5381, KG.k__mid), R.New(GL.c_WeakRef.Get(), th5381));
#line 1574 "platform"
R.Set(th5381, KG.k__paused, V.True);
#line 1574 "platform"
R.Set(th5381, KG.k__ended, V.False);
#line 1574 "platform"
R.Set(th5381, KG.k__ct, ((V)0));
#line 1574 "platform"
R.Set(th5381, KG.k__dur, V.NaN);
#line 1574 "platform"
R.Set(th5381, KG.k__vol, ((V)1));
#line 1574 "platform"
R.Set(th5381, KG.k__loop, V.False);
#line 1574 "platform"
R.Set(th5381, KG.k__muted, V.False);
#line 1574 "platform"
R.Set(th5381, KG.k__rate, ((V)1));
#line 1574 "platform"
R.Set(th5381, KG.k_readyState, ((V)0));
#line 1574 "platform"
R.Set(th5381, KG.k_preload, ((V)"auto"));
#line 1574 "platform"
R.Set(th5381, KG.k_autoplay, V.False);
#line 1574 "platform"
R.Set(th5381, KG.k_crossOrigin, V.Null);
#line 1574 "platform"
R.Set(th5381, KG.k__src, ((V)""));
#line 1574 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mnew"), R.Get(th5381, KG.k__mid));
return V.Undef;
}), _par5380);
R.Getter(_cls5380, false, KG.k_src, R.Fn("get src", 0, (V th5382) => {
#line 1575 "platform"
return R.Get(th5382, KG.k__src);
return V.Undef;
}));
R.Setter(_cls5380, false, KG.k_src, R.Fn("set src", 1, (V th5383, V v_3468) => {
#line 1575 "platform"
v_3468 = R.Call(GL.c_String.Get(), V.Undef, v_3468);
#line 1575 "platform"
R.Set(th5383, KG.k__src, v_3468);
#line 1575 "platform"
R.CallM(th5383, KG.k_setAttribute, ((V)"src"), v_3468);
#line 1575 "platform"
R.CallM(th5383, KG.k__load);
return V.Undef;
}));
R.Method(_cls5380, false, KG.k__load, R.Fn("_load", 0, (V th5384) => {
V _t5386 = default;
V v_3469 = default;
#line 1576 "platform"
v_3469 = R.Get(th5384, KG.k__src);
#line 1576 "platform"
R.Set(th5384, KG.k__ended, V.False);
#line 1576 "platform"
R.Set(th5384, KG.k__ct, ((V)0));
#line 1576 "platform"
R.Set(th5384, KG.k__dur, V.NaN);
#line 1576 "platform"
R.Set(th5384, KG.k_readyState, ((V)0));
#line 1576 "platform"
if (!R.T(v_3469))
{
#line 1576 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mload"), R.Get(th5384, KG.k__mid), ((V)""));
#line 1576 "platform"
return V.Undef;
}
#line 1577 "platform"
if (R.T(R.CallM(v_3469, KG.k_startsWith, ((V)"blob:"))))
{
V b_3470 = default;
#line 1577 "platform"
b_3470 = R.CallM(__blobUrls_25, KG.k_get, v_3469);
#line 1577 "platform"
if (!R.T(b_3470))
{
#line 1577 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5385) => {
return R.CallM(th5384, KG.k__fireErr);
})), ((V)0));
#line 1577 "platform"
return V.Undef;
}
#line 1577 "platform"
R.Call(__aflush_355, V.Undef);
#line 1577 "platform"
R.CallM(__H_1, KG.k_mediaBytes, R.Get(th5384, KG.k__mid), (R.SEq(R.Get(R.Get(R.Get(b_3470, KG.k__u), KG.k_buffer), KG.k_byteLength), R.Get(R.Get(b_3470, KG.k__u), KG.k_length)) ? R.Get(R.Get(b_3470, KG.k__u), KG.k_buffer) : R.Get(R.CallM(R.Get(b_3470, KG.k__u), KG.k_slice), KG.k_buffer)), (R.T(_t5386 = R.Get(b_3470, KG.k_type)) ? _t5386 : ((V)"")));
}
else
{
#line 1578 "platform"
if (R.T(R.CallM(v_3469, KG.k_startsWith, ((V)"data:"))))
{
V m_3471 = default;
V by_3472 = default;
#line 1578 "platform"
m_3471 = R.CallM(((V)R.Re("^data:([^;,]*)(;base64)?,(.*)$", "s")), KG.k_exec, v_3469);
#line 1578 "platform"
if (!R.T(m_3471))
{
#line 1578 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5387) => {
return R.CallM(th5384, KG.k__fireErr);
})), ((V)0));
#line 1578 "platform"
return V.Undef;
}
#line 1578 "platform"
by_3472 = (R.T(R.GetI(m_3471, ((V)2))) ? R.Call(__b64bytes_21, V.Undef, R.GetI(m_3471, ((V)3))) : R.CallM(R.New(TextEncoder_22), KG.k_encode, R.Call(GL.c_decodeURIComponent.Get(), V.Undef, R.GetI(m_3471, ((V)3)))));
#line 1578 "platform"
R.Call(__aflush_355, V.Undef);
#line 1578 "platform"
R.CallM(__H_1, KG.k_mediaBytes, R.Get(th5384, KG.k__mid), R.Get(R.CallM(by_3472, KG.k_slice), KG.k_buffer), R.GetI(m_3471, ((V)1)));
}
else
{
#line 1579 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mload"), R.Get(th5384, KG.k__mid), v_3469);
}
}
return V.Undef;
}));
R.Method(_cls5380, false, KG.k_load, R.Fn("load", 0, (V th5388) => {
#line 1580 "platform"
R.CallM(th5388, KG.k__load);
return V.Undef;
}));
R.Method(_cls5380, false, KG.k__fireErr, R.Fn("_fireErr", 0, (V th5389) => {
#line 1581 "platform"
R.Set(th5389, KG.k_error, ((V)JsObject.New().P(KG.k_code, ((V)4)).P(KG.k_message, ((V)"MEDIA_ERR_SRC_NOT_SUPPORTED"))));
#line 1581 "platform"
R.CallM(th5389, KG.k_dispatchEvent, R.New(Event_78, ((V)"error")));
return V.Undef;
}));
R.Getter(_cls5380, false, KG.k_currentTime, R.Fn("get currentTime", 0, (V th5390) => {
#line 1582 "platform"
return R.Get(th5390, KG.k__ct);
return V.Undef;
}));
R.Setter(_cls5380, false, KG.k_currentTime, R.Fn("set currentTime", 1, (V th5391, V v_3473) => {
#line 1582 "platform"
v_3473 = R.Pos(v_3473);
#line 1582 "platform"
if (!R.T(R.Call(GL.c_isFinite.Get(), V.Undef, v_3473)))
{
#line 1582 "platform"
return V.Undef;
}
#line 1582 "platform"
R.Set(th5391, KG.k__ct, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), v_3473));
#line 1582 "platform"
R.Set(th5391, KG.k__ended, V.False);
#line 1582 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mseek"), R.Get(th5391, KG.k__mid), R.Get(th5391, KG.k__ct));
return V.Undef;
}));
R.Getter(_cls5380, false, KG.k_duration, R.Fn("get duration", 0, (V th5392) => {
#line 1583 "platform"
return R.Get(th5392, KG.k__dur);
return V.Undef;
}));
R.Getter(_cls5380, false, KG.k_paused, R.Fn("get paused", 0, (V th5393) => {
#line 1583 "platform"
return R.Get(th5393, KG.k__paused);
return V.Undef;
}));
R.Getter(_cls5380, false, KG.k_ended, R.Fn("get ended", 0, (V th5394) => {
#line 1583 "platform"
return R.Get(th5394, KG.k__ended);
return V.Undef;
}));
R.Getter(_cls5380, false, KG.k_volume, R.Fn("get volume", 0, (V th5395) => {
#line 1584 "platform"
return R.Get(th5395, KG.k__vol);
return V.Undef;
}));
R.Setter(_cls5380, false, KG.k_volume, R.Fn("set volume", 1, (V th5396, V v_3474) => {
#line 1584 "platform"
v_3474 = R.Pos(v_3474);
#line 1584 "platform"
if (!(R.Ge(v_3474, ((V)0)) && R.Le(v_3474, ((V)1))))
{
#line 1584 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"volume out of range"), ((V)"IndexSizeError")));
}
#line 1584 "platform"
R.Set(th5396, KG.k__vol, v_3474);
#line 1584 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mvol"), R.Get(th5396, KG.k__mid), (R.T(R.Get(th5396, KG.k__muted)) ? ((V)0) : v_3474));
return V.Undef;
}));
R.Getter(_cls5380, false, KG.k_muted, R.Fn("get muted", 0, (V th5397) => {
#line 1585 "platform"
return R.Get(th5397, KG.k__muted);
return V.Undef;
}));
R.Setter(_cls5380, false, KG.k_muted, R.Fn("set muted", 1, (V th5398, V v_3475) => {
#line 1585 "platform"
R.Set(th5398, KG.k__muted, V.Bool(!!R.T(v_3475)));
#line 1585 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mvol"), R.Get(th5398, KG.k__mid), (R.T(R.Get(th5398, KG.k__muted)) ? ((V)0) : R.Get(th5398, KG.k__vol)));
return V.Undef;
}));
R.Getter(_cls5380, false, KG.k_loop, R.Fn("get loop", 0, (V th5399) => {
#line 1586 "platform"
return R.Get(th5399, KG.k__loop);
return V.Undef;
}));
R.Setter(_cls5380, false, KG.k_loop, R.Fn("set loop", 1, (V th5400, V v_3476) => {
#line 1586 "platform"
R.Set(th5400, KG.k__loop, V.Bool(!!R.T(v_3476)));
#line 1586 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mloop"), R.Get(th5400, KG.k__mid), R.Get(th5400, KG.k__loop));
return V.Undef;
}));
R.Getter(_cls5380, false, KG.k_playbackRate, R.Fn("get playbackRate", 0, (V th5401) => {
#line 1587 "platform"
return R.Get(th5401, KG.k__rate);
return V.Undef;
}));
R.Setter(_cls5380, false, KG.k_playbackRate, R.Fn("set playbackRate", 1, (V th5402, V v_3477) => {
V _t5403 = default;
#line 1587 "platform"
R.Set(th5402, KG.k__rate, (R.T(_t5403 = R.Pos(v_3477)) ? _t5403 : ((V)1)));
return V.Undef;
}));
R.Method(_cls5380, false, KG.k_play, R.Fn("play", 0, (V th5404) => {
#line 1588 "platform"
if (!R.T(R.Get(th5404, KG.k__src)))
{
#line 1588 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_reject, R.New(DOMException_77, ((V)"no source"), ((V)"NotSupportedError")));
}
#line 1588 "platform"
if ((R.T(R.Get(th5404, KG.k__ended)) && !R.T(R.Get(th5404, KG.k__loop))))
{
#line 1588 "platform"
R.Set(th5404, KG.k__ct, ((V)0));
#line 1588 "platform"
R.Set(th5404, KG.k__ended, V.False);
#line 1588 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mseek"), R.Get(th5404, KG.k__mid), ((V)0));
}
#line 1588 "platform"
R.Set(th5404, KG.k__paused, V.False);
#line 1588 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mplay"), R.Get(th5404, KG.k__mid));
#line 1588 "platform"
R.CallM(__mediaLive_380, KG.k_add, th5404);
#line 1588 "platform"
return R.New(GL.c_Promise.Get(), ((V)R.Fn("", 2, (V _ath5405, V res_3478, V rej_3479) => {
#line 1588 "platform"
R.Set(th5404, KG.k__playP, ((V)JsObject.New().P(KG.k_res, res_3478).P(KG.k_rej, rej_3479)));
return V.Undef;
})));
return V.Undef;
}));
R.Method(_cls5380, false, KG.k_pause, R.Fn("pause", 0, (V th5406) => {
#line 1589 "platform"
if (R.T(R.Get(th5406, KG.k__paused)))
{
#line 1589 "platform"
return V.Undef;
}
#line 1589 "platform"
R.Set(th5406, KG.k__paused, V.True);
#line 1589 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mpause"), R.Get(th5406, KG.k__mid));
#line 1589 "platform"
R.CallM(th5406, KG.k_dispatchEvent, R.New(Event_78, ((V)"pause")));
return V.Undef;
}));
R.Method(_cls5380, false, KG.k_canPlayType, R.Fn("canPlayType", 1, (V th5407, V t_3480) => {
#line 1590 "platform"
return (R.T(R.CallM(((V)R.Re("audio\\/(mpeg|mp3|ogg|wav)", "")), KG.k_test, t_3480)) ? ((V)"probably") : ((V)""));
return V.Undef;
}));
R.Getter(_cls5380, false, KG.k_buffered, R.Fn("get buffered", 0, (V th5408) => {
#line 1591 "platform"
return ((V)JsObject.New().P(KG.k_length, ((V)0)).P(KG.k_start, R.Fn("start", 0, (V _ath5409) => {
return ((V)0);
})).P(KG.k_end, R.Fn("end", 0, (V _ath5410) => {
return ((V)0);
})));
return V.Undef;
}));
HTMLMediaElement_378 = _cls5380;
}
#line 1593 "platform"
{
V _par5411 = HTMLMediaElement_378;
JsFunction _cls5411 = R.Class(R.Fn("HTMLAudioElement", 1, (V th5412, V[] args5412) => {
V src_3481 = default;
src_3481 = R.Arg(args5412, 0);
#line 1593 "platform"
R.SuperCall(_par5411, th5412, ((V)"audio"));
#line 1593 "platform"
if (!(src_3481).IsUndef)
{
#line 1593 "platform"
R.Set(th5412, KG.k_src, src_3481);
}
return V.Undef;
}), _par5411);
HTMLAudioElement_379 = _cls5411;
}
#line 1594 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_HTMLMediaElement, HTMLMediaElement_378);
#line 1594 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_HTMLAudioElement, HTMLAudioElement_379);
#line 1595 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_Audio, ((V)R.AsFn(_t5414 = R.Ctor(R.Fn("Audio", 1, (V th5413, V src_3483) => {
#line 1595 "platform"
return R.New(HTMLAudioElement_379, src_3483);
return V.Undef;
})))));
#line 1595 "platform"
R.Set(R.Get(GL.c_globalThis.Get(), KG.k_Audio), KG.k_prototype, R.Get(HTMLAudioElement_379, KG.k_prototype));
#line 1596 "platform"
__mediaLive_380 = R.New(GL.c_Set.Get());
#line 1598 "platform"
#line 1609 "platform"
#line 1610 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_WWLan, ((V)JsObject.New().P(KG.k_startHost, R.Fn("startHost", 2, (V _ath5415, V n_3497, V m_3498) => {
return R.CallM(__H_1, KG.k_lanStartHost, R.Call(GL.c_String.Get(), V.Undef, n_3497), R.BitOr(m_3498, ((V)0)));
})).P(KG.k_stopHost, R.Fn("stopHost", 0, (V _ath5416) => {
return R.CallM(__H_1, KG.k_lanStopHost);
})).P(KG.k_updateBeacon, R.Fn("updateBeacon", 1, (V _ath5417, V j_3499) => {
return R.CallM(__H_1, KG.k_lanUpdateBeacon, R.Call(GL.c_String.Get(), V.Undef, j_3499));
})).P(KG.k_localIp, R.Fn("localIp", 0, (V _ath5418) => {
return R.CallM(__H_1, KG.k_lanLocalIp);
})).P(KG.k_startDiscovery, R.Fn("startDiscovery", 0, (V _ath5419) => {
return R.CallM(__H_1, KG.k_lanStartDiscovery);
})).P(KG.k_stopDiscovery, R.Fn("stopDiscovery", 0, (V _ath5420) => {
return R.CallM(__H_1, KG.k_lanStopDiscovery);
})).P(KG.k_discovered, R.Fn("discovered", 0, (V _ath5421) => {
return R.CallM(__H_1, KG.k_lanDiscovered);
})).P(KG.k_startPresence, R.Fn("startPresence", 1, (V _ath5422, V j_3500) => {
return R.CallM(__H_1, KG.k_lanStartPresence, R.Call(GL.c_String.Get(), V.Undef, j_3500));
})).P(KG.k_stopPresence, R.Fn("stopPresence", 0, (V _ath5423) => {
return R.CallM(__H_1, KG.k_lanStopPresence);
})).P(KG.k_presence, R.Fn("presence", 0, (V _ath5424) => {
return R.CallM(__H_1, KG.k_lanPresence);
})).P(KG.k_sendUdp, R.Fn("sendUdp", 2, (V _ath5425, V ip_3501, V j_3502) => {
return R.CallM(__H_1, KG.k_lanSendUdp, R.Call(GL.c_String.Get(), V.Undef, ip_3501), R.Call(GL.c_String.Get(), V.Undef, j_3502));
})).P(KG.k_inbox, R.Fn("inbox", 0, (V _ath5426) => {
return R.CallM(__H_1, KG.k_lanInbox);
}))));
#line 1613 "platform"
__ws_382 = R.New(GL.c_Map.Get());
#line 1614 "platform"
{
V _par5427 = EventTarget_93;
JsFunction _cls5427 = R.Class(R.Fn("WebSocket", 2, (V th5428, V[] args5428) => {
V url_3503 = default;
V proto_3504 = default;
url_3503 = R.Arg(args5428, 0);
proto_3504 = R.Arg(args5428, 1);
#line 1614 "platform"
R.SuperCall(_par5427, th5428);
#line 1614 "platform"
url_3503 = R.Call(GL.c_String.Get(), V.Undef, url_3503);
#line 1614 "platform"
if (!R.T(R.CallM(((V)R.Re("^wss?:\\/\\/", "")), KG.k_test, url_3503)))
{
#line 1614 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"bad url"), ((V)"SyntaxError")));
}
#line 1614 "platform"
R.Set(th5428, KG.k_url, url_3503);
#line 1614 "platform"
R.Set(th5428, KG.k_protocol, ((V)""));
#line 1614 "platform"
R.Set(th5428, KG.k_extensions, ((V)""));
#line 1614 "platform"
R.Set(th5428, KG.k_binaryType, ((V)"blob"));
#line 1614 "platform"
R.Set(th5428, KG.k_bufferedAmount, ((V)0));
#line 1614 "platform"
R.Set(th5428, KG.k_readyState, ((V)0));
#line 1614 "platform"
R.Set(th5428, KG.k_onopen, R.Set(th5428, KG.k_onmessage, R.Set(th5428, KG.k_onerror, R.Set(th5428, KG.k_onclose, V.Null))));
#line 1614 "platform"
R.Set(th5428, KG.k__id, R.CallM(__H_1, KG.k_wsOpen, url_3503));
#line 1614 "platform"
R.CallM(__ws_382, KG.k_set, R.Get(th5428, KG.k__id), th5428);
return V.Undef;
}), _par5427);
R.Method(_cls5427, false, KG.k_send, R.Fn("send", 1, (V th5429, V d_3505) => {
#line 1615 "platform"
if (R.SEq(R.Get(th5429, KG.k_readyState), ((V)0)))
{
#line 1615 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"not open"), ((V)"InvalidStateError")));
}
#line 1615 "platform"
if (R.SNe(R.Get(th5429, KG.k_readyState), ((V)1)))
{
#line 1615 "platform"
return V.Undef;
}
#line 1615 "platform"
R.CallM(__H_1, KG.k_wsSend, R.Get(th5429, KG.k__id), R.Call(GL.c_String.Get(), V.Undef, d_3505));
return V.Undef;
}));
R.Method(_cls5427, false, KG.k_close, R.Fn("close", 0, (V th5430) => {
#line 1616 "platform"
if (R.Ge(R.Get(th5430, KG.k_readyState), ((V)2)))
{
#line 1616 "platform"
return V.Undef;
}
#line 1616 "platform"
R.Set(th5430, KG.k_readyState, ((V)2));
#line 1616 "platform"
R.CallM(__H_1, KG.k_wsClose, R.Get(th5430, KG.k__id));
return V.Undef;
}));
R.Method(_cls5427, false, KG.k__ev, R.Fn("_ev", 1, (V th5431, V e_3506) => {
V _t5432 = default;
V k_3507 = default;
#line 1617 "platform"
k_3507 = R.GetI(e_3506, ((V)0));
#line 1617 "platform"
if (R.SEq(k_3507, ((V)"o")))
{
#line 1617 "platform"
R.Set(th5431, KG.k_readyState, ((V)1));
#line 1617 "platform"
R.CallM(th5431, KG.k__emit, ((V)"open"), R.New(Event_78, ((V)"open")));
}
else
{
#line 1617 "platform"
if (R.SEq(k_3507, ((V)"m")))
{
V ev_3508 = default;
#line 1617 "platform"
if (R.SNe(R.Get(th5431, KG.k_readyState), ((V)1)))
{
#line 1617 "platform"
return V.Undef;
}
#line 1617 "platform"
ev_3508 = R.New(Event_78, ((V)"message"));
#line 1617 "platform"
R.Set(ev_3508, KG.k_data, R.CallM(e_3506, KG.k_slice, ((V)1)));
#line 1617 "platform"
R.Set(ev_3508, KG.k_origin, ((V)""));
#line 1617 "platform"
R.CallM(th5431, KG.k__emit, ((V)"message"), ev_3508);
}
else
{
#line 1617 "platform"
if (R.SEq(k_3507, ((V)"e")))
{
#line 1617 "platform"
R.CallM(th5431, KG.k__emit, ((V)"error"), R.New(Event_78, ((V)"error")));
}
else
{
#line 1617 "platform"
if (R.SEq(k_3507, ((V)"c")))
{
V b_3509 = default;
V code_3510 = default;
#line 1617 "platform"
b_3509 = R.CallM(e_3506, KG.k_indexOf, ((V)"|"));
#line 1617 "platform"
code_3510 = (R.T(_t5432 = R.Pos(R.CallM(e_3506, KG.k_slice, ((V)1), b_3509))) ? _t5432 : ((V)1005));
#line 1617 "platform"
R.Set(th5431, KG.k_readyState, ((V)3));
#line 1617 "platform"
R.CallM(__ws_382, KG.k_delete, R.Get(th5431, KG.k__id));
#line 1617 "platform"
R.CallM(th5431, KG.k__emit, ((V)"close"), R.New(CloseEvent_92, ((V)"close"), ((V)JsObject.New().P(KG.k_code, code_3510).P(KG.k_reason, R.CallM(e_3506, KG.k_slice, R.Add(b_3509, ((V)1)))).P(KG.k_wasClean, V.Bool(R.SNe(code_3510, ((V)1006)))))));
}
}
}
}
return V.Undef;
}));
R.Method(_cls5427, false, KG.k__emit, R.Fn("_emit", 2, (V th5433, V t_3511, V ev_3512) => {
#line 1618 "platform"
try
{
V h_3513 = default;
#line 1618 "platform"
R.CallM(th5433, KG.k_dispatchEvent, ev_3512);
#line 1618 "platform"
h_3513 = R.GetI(th5433, R.Add(((V)"on"), t_3511));
#line 1618 "platform"
if (R.SEq(((V)R.TypeOf(h_3513)), ((V)"function")))
{
#line 1618 "platform"
R.CallM(h_3513, KG.k_call, th5433, ev_3512);
}
}
catch (Exception _ex5434)
{
V x_3514 = R.Caught(_ex5434);
#line 1618 "platform"
R.Call(__reportError_95, V.Undef, x_3514);
}
return V.Undef;
}));
WebSocket_383 = _cls5427;
}
#line 1619 "platform"
R.Set(WebSocket_383, KG.k_CONNECTING, ((V)0));
#line 1619 "platform"
R.Set(WebSocket_383, KG.k_OPEN, ((V)1));
#line 1619 "platform"
R.Set(WebSocket_383, KG.k_CLOSING, ((V)2));
#line 1619 "platform"
R.Set(WebSocket_383, KG.k_CLOSED, ((V)3));
#line 1620 "platform"
#line 1624 "platform"
#line 1625 "platform"
document_385 = R.New(Document_139);
#line 1627 "platform"
{
foreach (V _it5435 in R.Iter(((V)R.Arr(((V)"addEventListener"), ((V)"removeEventListener"), ((V)"dispatchEvent"), ((V)"_fire"), ((V)"_fire2")))))
{
V k_3520 = default;
k_3520 = _it5435;
{
#line 1627 "platform"
R.SetI(GL.c_globalThis.Get(), k_3520, R.CallM(R.GetI(R.Get(EventTarget_93, KG.k_prototype), k_3520), KG.k_bind, GL.c_globalThis.Get()));
}
}
}
#line 1628 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_Window, ((V)R.AsFn(_t5437 = R.Ctor(R.Fn("Window", 0, (V th5436) => {
return V.Undef;
})))));
#line 1630 "platform"
R.Set(R.Get(HTMLScriptElement_119, KG.k_prototype), KG.k__inserted, ((V)R.Ctor(R.Fn("", 0, (V th5438) => {
V src_3522 = default;
#line 1630 "platform"
if ((R.T(R.Get(th5438, KG.k__ran)) || !R.T(R.Get(th5438, KG.k_isConnected))))
{
#line 1630 "platform"
return V.Undef;
}
#line 1630 "platform"
src_3522 = R.CallM(th5438, KG.k_getAttribute, ((V)"src"));
#line 1630 "platform"
if (!R.T(src_3522))
{
#line 1630 "platform"
return V.Undef;
}
#line 1630 "platform"
R.Set(th5438, KG.k__ran, V.True);
#line 1631 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5439) => {
V code_3523 = default;
#line 1631 "platform"
code_3523 = V.Null;
#line 1631 "platform"
try
{
#line 1631 "platform"
code_3523 = R.CallM(__H_1, KG.k_readFile, src_3522);
}
catch (Exception _ex5440)
{
V e_3524 = R.Caught(_ex5440);
#line 1631 "platform"
code_3523 = V.Null;
}
#line 1631 "platform"
if ((code_3523).IsNullish)
{
#line 1631 "platform"
R.CallM(th5438, KG.k_dispatchEvent, R.New(Event_78, ((V)"error")));
#line 1631 "platform"
return V.Undef;
}
#line 1631 "platform"
try
{
#line 1631 "platform"
R.Call(R.Seq(((V)0), GL.c_eval.Get()), V.Undef, R.Add(R.Add(code_3523, ((V)"\n//# sourceURL=")), src_3522));
}
catch (Exception _ex5441)
{
V e_3525 = R.Caught(_ex5441);
#line 1631 "platform"
R.Call(__reportError_95, V.Undef, e_3525);
#line 1631 "platform"
R.CallM(th5438, KG.k_dispatchEvent, R.New(Event_78, ((V)"error")));
#line 1631 "platform"
return V.Undef;
}
#line 1631 "platform"
R.CallM(th5438, KG.k_dispatchEvent, R.New(Event_78, ((V)"load")));
return V.Undef;
})), ((V)0));
return V.Undef;
}))));
#line 1632 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, R.Get(HTMLScriptElement_119, KG.k_prototype), ((V)"src"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th5442) => {
V _t5443 = default;
#line 1632 "platform"
return (R.T(_t5443 = R.CallM(th5442, KG.k_getAttribute, ((V)"src"))) ? _t5443 : ((V)""));
return V.Undef;
}))).P(KG.k_set, R.Ctor(R.Fn("set", 1, (V th5444, V v_3526) => {
#line 1632 "platform"
R.CallM(th5444, KG.k_setAttribute, ((V)"src"), v_3526);
#line 1632 "platform"
R.CallM(th5444, KG.k__inserted);
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 1633 "platform"
__booted_386 = V.False;
__frameNo_387 = ((V)0);
#line 1634 "platform"
#line 1649 "platform"
#line 1655 "platform"
__frameInfo_390 = ((V)"");
#line 1656 "platform"
__prof_391 = ((V)JsObject.New().P(KG.k_timers, ((V)0)).P(KG.k_raf, ((V)0)).P(KG.k_ui, ((V)0)).P(KG.k_flush, ((V)0)).P(KG.k_n, ((V)0)));
#line 1657 "platform"
#line 1674 "platform"
#line 1676 "platform"
R.Call(((V)R.Ctor(R.Fn("", 0, (V th5445) => {
V ex_3555 = default;
#line 1676 "platform"
ex_3555 = ((V)JsObject.New().P(KG.k_AnalyserNode, AnalyserNode_368).P(KG.k_AudioBuffer, AudioBuffer_369).P(KG.k_AudioBufferSourceNode, AudioBufferSourceNode_370).P(KG.k_AudioContext, AudioContext_375).P(KG.k_AudioNode, AudioNode_359).P(KG.k_AudioParam, AudioParam_357).P(KG.k_BaseAudioContext, BaseAudioContext_373).P(KG.k_BiquadFilterNode, BiquadFilterNode_362).P(KG.k_Blob, Blob_24).P(KG.k_CSSStyleDeclaration, CSSStyleDeclaration_106).P(KG.k_CanvasGradient, CanvasGradient_59).P(KG.k_CanvasPattern, CanvasPattern_61).P(KG.k_CanvasRenderingContext2D, CanvasRenderingContext2D_69).P(KG.k_CharacterData, CharacterData_99).P(KG.k_CloseEvent, CloseEvent_92).P(KG.k_Comment, Comment_101).P(KG.k_ConvolverNode, ConvolverNode_367).P(KG.k_CustomEvent, CustomEvent_89).P(KG.k_DOMException, DOMException_77).P(KG.k_DOMMatrix, DOMMatrix_70).P(KG.k_DOMRect, DOMRect_110).P(KG.k_DOMTokenList, DOMTokenList_103).P(KG.k_DelayNode, DelayNode_365).P(KG.k_Document, Document_139).P(KG.k_DocumentFragment, DocumentFragment_102).P(KG.k_DynamicsCompressorNode, DynamicsCompressorNode_363).P(KG.k_Element, Element_109).P(KG.k_ErrorEvent, ErrorEvent_90).P(KG.k_Event, Event_78).P(KG.k_EventTarget, EventTarget_93).P(KG.k_FocusEvent, FocusEvent_87).P(KG.k_GainNode, GainNode_360).P(KG.k_HTMLAudioElement, HTMLAudioElement_379).P(KG.k_HTMLButtonElement, HTMLButtonElement_114).P(KG.k_HTMLCanvasElement, HTMLCanvasElement_112).P(KG.k_HTMLElement, HTMLElement_111).P(KG.k_HTMLImageElement, HTMLImageElement_120).P(KG.k_HTMLInputElement, HTMLInputElement_113).P(KG.k_HTMLMediaElement, HTMLMediaElement_378).P(KG.k_HTMLOptionElement, HTMLOptionElement_115).P(KG.k_HTMLScriptElement, HTMLScriptElement_119).P(KG.k_HTMLSelectElement, HTMLSelectElement_116).P(KG.k_HTMLStyleElement, HTMLStyleElement_118).P(KG.k_HTMLTextAreaElement, HTMLTextAreaElement_117).P(KG.k_ImageData, ImageData_65).P(KG.k_InputEvent, InputEvent_88).P(KG.k_KeyboardEvent, KeyboardEvent_83).P(KG.k_MediaElementAudioSourceNode, MediaElementAudioSourceNode_371).P(KG.k_MessageEvent, MessageEvent_91).P(KG.k_MouseEvent, MouseEvent_80).P(KG.k_Node, Node_97).P(KG.k_OscillatorNode, OscillatorNode_361).P(KG.k_Path2D, Path2D_66).P(KG.k_PointerEvent, PointerEvent_81).P(KG.k_SVGElement, SVGElement_121).P(KG.k_StereoPannerNode, StereoPannerNode_364).P(KG.k_Storage, Storage_29).P(KG.k_Text, Text_100).P(KG.k_TextDecoder, TextDecoder_23).P(KG.k_TextEncoder, TextEncoder_22).P(KG.k_TextMetrics, TextMetrics_62).P(KG.k_Touch, Touch_84).P(KG.k_TouchEvent, TouchEvent_86).P(KG.k_TouchList, TouchList_85).P(KG.k_UIEvent, UIEvent_79).P(KG.k_URLSearchParams, URLSearchParams_28).P(KG.k_WaveShaperNode, WaveShaperNode_366).P(KG.k_WebSocket, WebSocket_383).P(KG.k_WheelEvent, WheelEvent_82).P(KG.k_getComputedStyle, getComputedStyle_187).P(KG.k_document, document_385).P(KG.k_Image, HTMLImageElement_120).P(KG.k_HTMLDivElement, HTMLElement_111).P(KG.k_HTMLSpanElement, HTMLElement_111).P(KG.k_HTMLDocument, Document_139).P(KG.k_SVGSVGElement, SVGElement_121).P(KG.k___wwi, R.Ctor(R.Fn("__wwi", 1, (V th5446, V n_3556) => {
#line 1678 "platform"
return R.Call(GL.c_eval.Get(), V.Undef, n_3556);
return V.Undef;
}))).P(KG.k___prof, __prof_391).P(KG.k___boot, __boot_388).P(KG.k___bootDone, __bootDone_389).P(KG.k___frame, __frame_392).P(KG.k___input, __input_349).P(KG.k___back, __back_352).P(KG.k___evalJSON, __evalJSON_393).P(KG.k___resize, __resize_350).P(KG.k___setVisible, __setVisible_351));
#line 1679 "platform"
{
foreach (V _it5447 in R.ForIn(ex_3555))
{
V k_3557 = default;
k_3557 = _it5447;
{
#line 1679 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), k_3557, ((V)JsObject.New().P(KG.k_value, R.GetI(ex_3555, k_3557)).P(KG.k_writable, V.True).P(KG.k_configurable, V.True).P(KG.k_enumerable, V.False)));
}
}
}
return V.Undef;
}))), V.Undef);
return V.Undef;
}))), V.Undef);
#line default
}
public static void Run() { Run0(); Run1(); }
}
}
