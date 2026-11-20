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
R.Call(((V)R.Ctor(R.Fn("", 0, (V th3552) => {
V _t4447 = default, _t4448 = default, _t4556 = default, _t4562 = default, _t4568 = default, _t5404 = default, _t5427 = default;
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
V AudioNode_358 = default;
V GainNode_359 = default;
V OscillatorNode_360 = default;
V BiquadFilterNode_361 = default;
V DynamicsCompressorNode_362 = default;
V StereoPannerNode_363 = default;
V DelayNode_364 = default;
V WaveShaperNode_365 = default;
V ConvolverNode_366 = default;
V AnalyserNode_367 = default;
V AudioBuffer_368 = default;
V AudioBufferSourceNode_369 = default;
V MediaElementAudioSourceNode_370 = default;
V __audioEnd_371 = default;
V BaseAudioContext_372 = default;
V __actx_373 = default;
V AudioContext_374 = default;
V __media_375 = default;
V __mediaSeq_376 = default;
V HTMLMediaElement_377 = default;
V HTMLAudioElement_378 = default;
V __mediaLive_379 = default;
V __audioPoll_380 = default;
V __ws_381 = default;
V WebSocket_382 = default;
V __wsPoll_383 = default;
V document_384 = default;
V __booted_385 = default;
V __frameNo_386 = default;
V __boot_387 = default;
V __bootDone_388 = default;
V __frameInfo_389 = default;
V __prof_390 = default;
V __frame_391 = default;
V __evalJSON_392 = default;
#line 22 "platform"
__hpush_11 = R.Ctor(R.Fn("__hpush", 1, (V th3553, V t_404) => {
V _t3554 = default, _t3556 = default, _t3557 = default;
V i_405 = default;
#line 22 "platform"
R.CallM(__theap_10, KG.k_push, t_404);
#line 22 "platform"
i_405 = R.Sub(R.Get(__theap_10, KG.k_length), ((V)1));
#line 22 "platform"
while (R.Gt(i_405, ((V)0)))
{
V p_406 = default;
#line 22 "platform"
p_406 = R.Shr(R.Sub(i_405, ((V)1)), ((V)1));
#line 22 "platform"
if (R.T(R.Call(__tless_12, V.Undef, R.GetI(__theap_10, i_405), R.GetI(__theap_10, p_406))))
{
#line 22 "platform"
_t3554 = ((V)R.Arr(R.GetI(__theap_10, p_406), R.GetI(__theap_10, i_405)));
var _a3555 = R.ToArr(_t3554);
_t3556 = _a3555.At(0);
R.SetI(__theap_10, i_405, _t3556);
_t3557 = _a3555.At(1);
R.SetI(__theap_10, p_406, _t3557);
#line 22 "platform"
i_405 = p_406;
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
__tless_12 = R.Ctor(R.Fn("__tless", 2, (V th3558, V a_407, V b_408) => {
V _t3559 = default, _t3560 = default;
#line 23 "platform"
return (R.T(_t3559 = V.Bool(R.Lt(R.Get(a_407, KG.k_due), R.Get(b_408, KG.k_due)))) ? _t3559 : (R.T(_t3560 = V.Bool(R.SEq(R.Get(a_407, KG.k_due), R.Get(b_408, KG.k_due)))) ? V.Bool(R.Lt(R.Get(a_407, KG.k_seq), R.Get(b_408, KG.k_seq))) : _t3560));
return V.Undef;
}));
#line 24 "platform"
__hpop_13 = R.Ctor(R.Fn("__hpop", 0, (V th3561) => {
V _t3562 = default, _t3564 = default, _t3565 = default;
V h_409 = default;
V top_410 = default;
V last_411 = default;
#line 24 "platform"
h_409 = __theap_10;
#line 24 "platform"
top_410 = R.GetI(h_409, ((V)0));
#line 24 "platform"
last_411 = R.CallM(h_409, KG.k_pop);
#line 24 "platform"
if (R.T(R.Get(h_409, KG.k_length)))
{
V i_412 = default;
#line 24 "platform"
R.SetI(h_409, ((V)0), last_411);
#line 24 "platform"
i_412 = ((V)0);
#line 24 "platform"
{
for (; true; )
{
V l_413 = default;
V r_414 = default;
V m_415 = default;
#line 24 "platform"
l_413 = R.Add(R.Mul(i_412, ((V)2)), ((V)1));
r_414 = R.Add(l_413, ((V)1));
#line 24 "platform"
m_415 = i_412;
#line 24 "platform"
if ((R.Lt(l_413, R.Get(h_409, KG.k_length)) && R.T(R.Call(__tless_12, V.Undef, R.GetI(h_409, l_413), R.GetI(h_409, m_415)))))
{
#line 24 "platform"
m_415 = l_413;
}
#line 24 "platform"
if ((R.Lt(r_414, R.Get(h_409, KG.k_length)) && R.T(R.Call(__tless_12, V.Undef, R.GetI(h_409, r_414), R.GetI(h_409, m_415)))))
{
#line 24 "platform"
m_415 = r_414;
}
#line 24 "platform"
if (R.SEq(m_415, i_412))
{
#line 24 "platform"
break;
}
#line 24 "platform"
_t3562 = ((V)R.Arr(R.GetI(h_409, m_415), R.GetI(h_409, i_412)));
var _a3563 = R.ToArr(_t3562);
_t3564 = _a3563.At(0);
R.SetI(h_409, i_412, _t3564);
_t3565 = _a3563.At(1);
R.SetI(h_409, m_415, _t3565);
#line 24 "platform"
i_412 = m_415;
}
}
}
#line 24 "platform"
return top_410;
return V.Undef;
}));
#line 25 "platform"
__addTimer_14 = R.Ctor(R.Fn("__addTimer", 4, (V th3566, V fn_416, V ms_417, V args_418, V rep_419) => {
V _t3568 = default;
V id_420 = default;
V t_421 = default;
#line 25 "platform"
if (R.SNe(((V)R.TypeOf(fn_416)), ((V)"function")))
{
V src_422 = default;
#line 25 "platform"
src_422 = R.Call(GL.c_String.Get(), V.Undef, fn_416);
#line 25 "platform"
fn_416 = ((V)R.Fn("fn", 0, (V _ath3567) => {
return R.Call(R.Seq(((V)0), GL.c_eval.Get()), V.Undef, src_422);
}));
}
#line 25 "platform"
ms_417 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), (R.T(_t3568 = R.Pos(ms_417)) ? _t3568 : ((V)0)));
#line 25 "platform"
id_420 = R.PostInc(ref __timerSeq_8, 1);
#line 25 "platform"
t_421 = ((V)JsObject.New().P(KG.k_id, id_420).P(KG.k_fn, fn_416).P(KG.k_args, args_418).P(KG.k_rep, (R.T(rep_419) ? R.CallM(GL.c_Math.Get(), KG.k_max, ms_417, ((V)1)) : ((V)0))).P(KG.k_due, R.Add(R.CallM(GL.c_performance.Get(), KG.k_now), ms_417)).P(KG.k_seq, id_420));
#line 25 "platform"
R.CallM(__timers_9, KG.k_set, id_420, t_421);
#line 25 "platform"
R.Call(__hpush_11, V.Undef, t_421);
#line 25 "platform"
return id_420;
return V.Undef;
}));
#line 31 "platform"
__runTimers_15 = R.Ctor(R.Fn("__runTimers", 0, (V th3569) => {
V now_433 = default;
V n_434 = default;
#line 31 "platform"
now_433 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 31 "platform"
n_434 = ((V)0);
#line 31 "platform"
while (((R.T(R.Get(__theap_10, KG.k_length)) && R.Le(R.Get(R.GetI(__theap_10, ((V)0)), KG.k_due), now_433)) && R.Lt(n_434, ((V)5000))))
{
V t_435 = default;
#line 31 "platform"
t_435 = R.Call(__hpop_13, V.Undef);
#line 31 "platform"
if (R.T(R.Get(t_435, KG.k_dead)))
{
#line 31 "platform"
continue;
}
#line 31 "platform"
R.PostInc(ref n_434, 1);
#line 31 "platform"
if (R.T(R.Get(t_435, KG.k_rep)))
{
#line 31 "platform"
R.Set(t_435, KG.k_due, R.CallM(GL.c_Math.Get(), KG.k_max, R.Add(R.Get(t_435, KG.k_due), R.Get(t_435, KG.k_rep)), now_433));
#line 31 "platform"
R.Set(t_435, KG.k_seq, R.PostInc(ref __timerSeq_8, 1));
#line 31 "platform"
R.Call(__hpush_11, V.Undef, t_435);
}
else
{
#line 31 "platform"
R.CallM(__timers_9, KG.k_delete, R.Get(t_435, KG.k_id));
}
#line 31 "platform"
try
{
#line 31 "platform"
R.CallM(R.Get(t_435, KG.k_fn), KG.k_apply, GL.c_globalThis.Get(), R.Get(t_435, KG.k_args));
}
catch (Exception _ex3570)
{
V e_436 = R.Caught(_ex3570);
#line 31 "platform"
R.Call(__reportError_95, V.Undef, e_436);
}
}
return V.Undef;
}));
#line 35 "platform"
__runRaf_18 = R.Ctor(R.Fn("__runRaf", 1, (V th3571, V ts_440) => {
V list_441 = default;
#line 35 "platform"
if (!R.T(R.Get(__rafs_17, KG.k_size)))
{
#line 35 "platform"
return V.Undef;
}
#line 35 "platform"
list_441 = __rafs_17;
#line 35 "platform"
__rafs_17 = R.New(GL.c_Map.Get());
#line 35 "platform"
{
foreach (V _it3572 in R.Iter(R.CallM(list_441, KG.k_values)))
{
V fn_442 = default;
fn_442 = _it3572;
{
#line 35 "platform"
try
{
#line 35 "platform"
R.Call(fn_442, V.Undef, ts_440);
}
catch (Exception _ex3573)
{
V e_443 = R.Caught(_ex3573);
#line 35 "platform"
R.Call(__reportError_95, V.Undef, e_443);
}
}
}
}
return V.Undef;
}));
#line 39 "platform"
__b64bytes_21 = R.Ctor(R.Fn("__b64bytes", 1, (V th3574, V s_450) => {
V n_451 = default;
V out_452 = default;
V o_453 = default;
V buf_454 = default;
V bits_455 = default;
#line 39 "platform"
s_450 = R.CallM(s_450, KG.k_replace, ((V)R.Re("[^A-Za-z0-9+/\\-_]", "g")), ((V)""));
#line 39 "platform"
n_451 = R.Get(s_450, KG.k_length);
#line 39 "platform"
out_452 = R.New(GL.c_Uint8Array.Get(), R.Shr(R.Mul(n_451, ((V)3)), ((V)2)));
#line 39 "platform"
o_453 = ((V)0);
buf_454 = ((V)0);
bits_455 = ((V)0);
#line 39 "platform"
{
V i_456 = default;
i_456 = ((V)0);
for (; R.Lt(i_456, n_451); R.PostInc(ref i_456, 1))
{
#line 39 "platform"
buf_454 = R.BitOr(R.Shl(buf_454, ((V)6)), R.GetI(__B64R_20, R.CallM(s_450, KG.k_charCodeAt, i_456)));
#line 39 "platform"
bits_455 = R.Add(bits_455, ((V)6));
#line 39 "platform"
if (R.Ge(bits_455, ((V)8)))
{
#line 39 "platform"
bits_455 = R.Sub(bits_455, ((V)8));
#line 39 "platform"
R.SetI(out_452, R.PostInc(ref o_453, 1), R.BitAnd(R.Shr(buf_454, bits_455), ((V)255)));
}
}
}
#line 39 "platform"
return (R.SEq(o_453, R.Get(out_452, KG.k_length)) ? out_452 : R.CallM(out_452, KG.k_subarray, ((V)0), o_453));
return V.Undef;
}));
#line 89 "platform"
__hue2rgb_36 = R.Ctor(R.Fn("__hue2rgb", 3, (V th3575, V p_562, V q_563, V t_564) => {
#line 89 "platform"
if (R.Lt(t_564, ((V)0)))
{
#line 89 "platform"
t_564 = R.Add(t_564, ((V)1));
}
#line 89 "platform"
if (R.Gt(t_564, ((V)1)))
{
#line 89 "platform"
t_564 = R.Sub(t_564, ((V)1));
}
#line 89 "platform"
if (R.Lt(t_564, R.Div(((V)1), ((V)6))))
{
#line 89 "platform"
return R.Add(p_562, R.Mul(R.Mul(R.Sub(q_563, p_562), ((V)6)), t_564));
}
#line 89 "platform"
if (R.Lt(t_564, R.Div(((V)1), ((V)2))))
{
#line 89 "platform"
return q_563;
}
#line 89 "platform"
if (R.Lt(t_564, R.Div(((V)2), ((V)3))))
{
#line 89 "platform"
return R.Add(p_562, R.Mul(R.Mul(R.Sub(q_563, p_562), R.Sub(R.Div(((V)2), ((V)3)), t_564)), ((V)6)));
}
#line 89 "platform"
return p_562;
return V.Undef;
}));
#line 90 "platform"
__num_37 = R.Ctor(R.Fn("__num", 2, (V th3576, V s_565, V pctScale_566) => {
#line 90 "platform"
s_565 = R.CallM(s_565, KG.k_trim);
#line 90 "platform"
if (R.T(R.CallM(s_565, KG.k_endsWith, ((V)"%"))))
{
#line 90 "platform"
return R.Div(R.Mul(R.Call(GL.c_parseFloat.Get(), V.Undef, s_565), pctScale_566), ((V)100));
}
#line 90 "platform"
return R.Call(GL.c_parseFloat.Get(), V.Undef, s_565);
return V.Undef;
}));
#line 92 "platform"
__parseColor_38 = R.Ctor(R.Fn("__parseColor", 1, (V th3577, V str_567) => {
V c_568 = default;
#line 93 "platform"
if (R.SNe(((V)R.TypeOf(str_567)), ((V)"string")))
{
#line 93 "platform"
if ((str_567).IsNullish)
{
#line 93 "platform"
return V.Null;
}
#line 93 "platform"
str_567 = R.Call(GL.c_String.Get(), V.Undef, str_567);
}
#line 94 "platform"
c_568 = R.CallM(__colCache_35, KG.k_get, str_567);
#line 94 "platform"
if (!(c_568).IsUndef)
{
#line 94 "platform"
return c_568;
}
#line 95 "platform"
c_568 = R.Call(__parseColor0_39, V.Undef, R.CallM(R.CallM(str_567, KG.k_trim), KG.k_toLowerCase));
#line 96 "platform"
if (R.Gt(R.Get(__colCache_35, KG.k_size), ((V)4000)))
{
#line 96 "platform"
R.CallM(__colCache_35, KG.k_clear);
}
#line 97 "platform"
R.CallM(__colCache_35, KG.k_set, str_567, c_568);
#line 97 "platform"
return c_568;
return V.Undef;
}));
#line 99 "platform"
__parseColor0_39 = R.Ctor(R.Fn("__parseColor0", 1, (V th3578, V s_569) => {
V m_570 = default;
V body_571 = default;
V parts_572 = default;
V a_573 = default;
V hh_574 = default;
V ss_575 = default;
V ll_576 = default;
V H_577 = default;
V S_578 = default;
V L_579 = default;
V r_580 = default;
V g_581 = default;
V b_582 = default;
#line 100 "platform"
if (!R.T(s_569))
{
#line 100 "platform"
return V.Null;
}
#line 101 "platform"
if (R.SEq(R.GetI(s_569, ((V)0)), ((V)"#")))
{
V h_583 = default;
#line 102 "platform"
h_583 = R.CallM(s_569, KG.k_slice, ((V)1));
#line 102 "platform"
if (!R.T(R.CallM(((V)R.Re("^[0-9a-f]+$", "")), KG.k_test, h_583)))
{
#line 102 "platform"
return V.Null;
}
#line 103 "platform"
if ((R.SEq(R.Get(h_583, KG.k_length), ((V)3)) || R.SEq(R.Get(h_583, KG.k_length), ((V)4))))
{
V r_584 = default;
V g_585 = default;
V b_586 = default;
V a_587 = default;
#line 103 "platform"
r_584 = R.Call(GL.c_parseInt.Get(), V.Undef, R.Add(R.GetI(h_583, ((V)0)), R.GetI(h_583, ((V)0))), ((V)16));
g_585 = R.Call(GL.c_parseInt.Get(), V.Undef, R.Add(R.GetI(h_583, ((V)1)), R.GetI(h_583, ((V)1))), ((V)16));
b_586 = R.Call(GL.c_parseInt.Get(), V.Undef, R.Add(R.GetI(h_583, ((V)2)), R.GetI(h_583, ((V)2))), ((V)16));
a_587 = (R.SEq(R.Get(h_583, KG.k_length), ((V)4)) ? R.Div(R.Call(GL.c_parseInt.Get(), V.Undef, R.Add(R.GetI(h_583, ((V)3)), R.GetI(h_583, ((V)3))), ((V)16)), ((V)255)) : ((V)1));
#line 103 "platform"
return ((V)R.Arr(r_584, g_585, b_586, a_587));
}
#line 104 "platform"
if ((R.SEq(R.Get(h_583, KG.k_length), ((V)6)) || R.SEq(R.Get(h_583, KG.k_length), ((V)8))))
{
V r_588 = default;
V g_589 = default;
V b_590 = default;
V a_591 = default;
#line 104 "platform"
r_588 = R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_583, KG.k_slice, ((V)0), ((V)2)), ((V)16));
g_589 = R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_583, KG.k_slice, ((V)2), ((V)4)), ((V)16));
b_590 = R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_583, KG.k_slice, ((V)4), ((V)6)), ((V)16));
a_591 = (R.SEq(R.Get(h_583, KG.k_length), ((V)8)) ? R.Div(R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_583, KG.k_slice, ((V)6), ((V)8)), ((V)16)), ((V)255)) : ((V)1));
#line 104 "platform"
return ((V)R.Arr(r_588, g_589, b_590, a_591));
}
#line 105 "platform"
return V.Null;
}
#line 107 "platform"
if (R.SEq(s_569, ((V)"transparent")))
{
#line 107 "platform"
return ((V)R.Arr(((V)0), ((V)0), ((V)0), ((V)0)));
}
#line 108 "platform"
if (R.T(R.GetI(__NAMED_34, s_569)))
{
V h_592 = default;
#line 108 "platform"
h_592 = R.GetI(__NAMED_34, s_569);
#line 108 "platform"
return ((V)R.Arr(R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_592, KG.k_slice, ((V)0), ((V)2)), ((V)16)), R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_592, KG.k_slice, ((V)2), ((V)4)), ((V)16)), R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(h_592, KG.k_slice, ((V)4), ((V)6)), ((V)16)), ((V)1)));
}
#line 109 "platform"
m_570 = R.CallM(((V)R.Re("^(rgba?|hsla?)\\((.*)\\)$", "")), KG.k_exec, s_569);
#line 109 "platform"
if (!R.T(m_570))
{
#line 109 "platform"
return V.Null;
}
#line 110 "platform"
body_571 = R.CallM(R.GetI(m_570, ((V)2)), KG.k_trim);
parts_572 = V.Undef;
#line 111 "platform"
if (R.Ge(R.CallM(body_571, KG.k_indexOf, ((V)",")), ((V)0)))
{
#line 111 "platform"
parts_572 = R.CallM(R.CallM(body_571, KG.k_split, ((V)",")), KG.k_map, ((V)R.Fn("", 1, (V _ath3579, V x_593) => {
return R.CallM(x_593, KG.k_trim);
})));
}
else
{
V sl_594 = default;
#line 112 "platform"
sl_594 = R.CallM(body_571, KG.k_split, ((V)"/"));
#line 112 "platform"
parts_572 = R.CallM(R.CallM(R.GetI(sl_594, ((V)0)), KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")));
#line 112 "platform"
if (!(R.GetI(sl_594, ((V)1))).IsUndef)
{
#line 112 "platform"
R.CallM(parts_572, KG.k_push, R.CallM(R.GetI(sl_594, ((V)1)), KG.k_trim));
}
}
#line 113 "platform"
if ((R.Lt(R.Get(parts_572, KG.k_length), ((V)3)) || R.Gt(R.Get(parts_572, KG.k_length), ((V)4))))
{
#line 113 "platform"
return V.Null;
}
#line 114 "platform"
a_573 = ((V)1);
#line 114 "platform"
if (R.SEq(R.Get(parts_572, KG.k_length), ((V)4)))
{
#line 114 "platform"
a_573 = R.Call(__num_37, V.Undef, R.GetI(parts_572, ((V)3)), ((V)1));
#line 114 "platform"
if (R.T(R.Call(GL.c_isNaN.Get(), V.Undef, a_573)))
{
#line 114 "platform"
return V.Null;
}
#line 114 "platform"
a_573 = (R.Lt(a_573, ((V)0)) ? ((V)0) : (R.Gt(a_573, ((V)1)) ? ((V)1) : a_573));
}
#line 115 "platform"
if (R.SEq(R.GetI(R.GetI(m_570, ((V)1)), ((V)0)), ((V)"r")))
{
V v_595 = default;
#line 116 "platform"
v_595 = R.CallM(R.CallM(parts_572, KG.k_slice, ((V)0), ((V)3)), KG.k_map, ((V)R.Fn("", 1, (V _ath3580, V p_596) => {
return R.Call(__num_37, V.Undef, p_596, ((V)255));
})));
#line 116 "platform"
if (R.T(R.CallM(v_595, KG.k_some, GL.c_isNaN.Get())))
{
#line 116 "platform"
return V.Null;
}
#line 117 "platform"
return ((V)R.Arr(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)255), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(v_595, ((V)0))))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)255), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(v_595, ((V)1))))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)255), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(v_595, ((V)2))))), a_573));
}
#line 119 "platform"
hh_574 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(parts_572, ((V)0)));
#line 119 "platform"
if (R.T(R.CallM(R.GetI(parts_572, ((V)0)), KG.k_endsWith, ((V)"turn"))))
{
#line 119 "platform"
hh_574 = R.Mul(hh_574, ((V)360));
}
else
{
#line 119 "platform"
if (R.T(R.CallM(R.GetI(parts_572, ((V)0)), KG.k_endsWith, ((V)"rad"))))
{
#line 119 "platform"
hh_574 = R.Mul(hh_574, R.Div(((V)180), R.Get(GL.c_Math.Get(), KG.k_PI)));
}
}
#line 120 "platform"
ss_575 = R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(parts_572, ((V)1))), ((V)100));
ll_576 = R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(parts_572, ((V)2))), ((V)100));
#line 120 "platform"
if (R.T(R.CallM(((V)R.Arr(hh_574, ss_575, ll_576)), KG.k_some, GL.c_isNaN.Get())))
{
#line 120 "platform"
return V.Null;
}
#line 121 "platform"
H_577 = R.Div(R.Mod(R.Add(R.Mod(hh_574, ((V)360)), ((V)360)), ((V)360)), ((V)360));
S_578 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), ss_575));
L_579 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), ll_576));
#line 122 "platform"
r_580 = V.Undef;
g_581 = V.Undef;
b_582 = V.Undef;
#line 122 "platform"
if (R.SEq(S_578, ((V)0)))
{
#line 122 "platform"
r_580 = (g_581 = (b_582 = L_579));
}
else
{
V q_597 = default;
V p_598 = default;
#line 122 "platform"
q_597 = (R.Lt(L_579, ((V)(0.5D))) ? R.Mul(L_579, R.Add(((V)1), S_578)) : R.Sub(R.Add(L_579, S_578), R.Mul(L_579, S_578)));
p_598 = R.Sub(R.Mul(((V)2), L_579), q_597);
#line 122 "platform"
r_580 = R.Call(__hue2rgb_36, V.Undef, p_598, q_597, R.Add(H_577, R.Div(((V)1), ((V)3))));
#line 122 "platform"
g_581 = R.Call(__hue2rgb_36, V.Undef, p_598, q_597, H_577);
#line 122 "platform"
b_582 = R.Call(__hue2rgb_36, V.Undef, p_598, q_597, R.Sub(H_577, R.Div(((V)1), ((V)3))));
}
#line 123 "platform"
return ((V)R.Arr(R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(r_580, ((V)255))), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(g_581, ((V)255))), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(b_582, ((V)255))), a_573));
return V.Undef;
}));
#line 125 "platform"
__colorToString_40 = R.Ctor(R.Fn("__colorToString", 1, (V th3581, V c_599) => {
#line 125 "platform"
if (!R.T(c_599))
{
#line 125 "platform"
return ((V)"#000000");
}
#line 125 "platform"
if (R.Ge(R.GetI(c_599, ((V)3)), ((V)1)))
{
#line 125 "platform"
return R.Add(((V)"#"), R.CallM(R.CallM(((V)R.Arr(R.GetI(c_599, ((V)0)), R.GetI(c_599, ((V)1)), R.GetI(c_599, ((V)2)))), KG.k_map, ((V)R.Fn("", 1, (V _ath3582, V v_600) => {
return R.CallM(R.CallM(R.CallM(GL.c_Math.Get(), KG.k_round, v_600), KG.k_toString, ((V)16)), KG.k_padStart, ((V)2), ((V)"0"));
}))), KG.k_join, ((V)"")));
}
#line 125 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(((V)"rgba("), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(c_599, ((V)0)))), ((V)", ")), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(c_599, ((V)1)))), ((V)", ")), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(c_599, ((V)2)))), ((V)", ")), R.Pos(R.CallM(R.GetI(c_599, ((V)3)), KG.k_toFixed, ((V)3)))), ((V)")"));
return V.Undef;
}));
#line 133 "platform"
__grow_47 = R.Ctor(R.Fn("__grow", 1, (V th3583, V n_601) => {
#line 133 "platform"
if (R.Gt(R.Add(__cn_43, n_601), R.Get(__cb_42, KG.k_length)))
{
V nb_602 = default;
#line 133 "platform"
nb_602 = R.New(GL.c_Float64Array.Get(), R.CallM(GL.c_Math.Get(), KG.k_max, R.Mul(R.Get(__cb_42, KG.k_length), ((V)2)), R.Add(R.Add(__cn_43, n_601), ((V)1024))));
#line 133 "platform"
R.CallM(nb_602, KG.k_set, R.CallM(__cb_42, KG.k_subarray, ((V)0), __cn_43));
#line 133 "platform"
__cb_42 = nb_602;
}
return V.Undef;
}));
#line 134 "platform"
__str_48 = R.Ctor(R.Fn("__str", 1, (V th3584, V s_603) => {
V i_604 = default;
#line 134 "platform"
s_603 = R.Call(GL.c_String.Get(), V.Undef, s_603);
#line 134 "platform"
i_604 = R.CallM(__csMap_45, KG.k_get, s_603);
#line 134 "platform"
if ((i_604).IsUndef)
{
#line 134 "platform"
i_604 = R.Get(__cs_44, KG.k_length);
#line 134 "platform"
R.CallM(__cs_44, KG.k_push, s_603);
#line 134 "platform"
R.CallM(__csMap_45, KG.k_set, s_603, i_604);
}
#line 134 "platform"
return i_604;
return V.Undef;
}));
#line 135 "platform"
__op1_49 = R.Ctor(R.Fn("__op1", 1, (V th3585, V o_605) => {
#line 135 "platform"
R.Call(__grow_47, V.Undef, ((V)1));
#line 135 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), o_605);
return V.Undef;
}));
#line 136 "platform"
__flushCanvas_50 = R.Ctor(R.Fn("__flushCanvas", 0, (V th3586) => {
V buf_606 = default;
V strs_607 = default;
#line 137 "platform"
if (R.SEq(__cn_43, ((V)0)))
{
#line 137 "platform"
return V.Undef;
}
#line 138 "platform"
buf_606 = R.CallM(R.Get(__cb_42, KG.k_buffer), KG.k_slice, ((V)0), R.Mul(__cn_43, ((V)8)));
#line 138 "platform"
strs_607 = R.CallM(__cs_44, KG.k_join, ((V)"\u0000"));
#line 139 "platform"
__cn_43 = ((V)0);
#line 139 "platform"
__cs_44 = ((V)R.Arr());
#line 139 "platform"
__csMap_45 = R.New(GL.c_Map.Get());
#line 139 "platform"
__curSel_46 = ((V)(-1));
#line 140 "platform"
R.CallM(__H_1, KG.k_exec, buf_606, strs_607);
return V.Undef;
}));
#line 160 "platform"
__measure_64 = R.Ctor(R.Fn("__measure", 2, (V th3587, V font_629, V text_630) => {
V k_631 = default;
V m_632 = default;
V r_633 = default;
#line 160 "platform"
k_631 = R.Add(R.Add(font_629, ((V)"\u0001")), text_630);
#line 160 "platform"
m_632 = R.CallM(__measureCache_63, KG.k_get, k_631);
#line 160 "platform"
if (R.T(m_632))
{
#line 160 "platform"
return m_632;
}
#line 161 "platform"
r_633 = R.CallM(R.CallM(R.CallM(__H_1, KG.k_measure, font_629, text_630), KG.k_split, ((V)",")), KG.k_map, GL.c_Number.Get());
#line 161 "platform"
m_632 = R.New(TextMetrics_62, R.GetI(r_633, ((V)0)), R.GetI(r_633, ((V)1)), R.GetI(r_633, ((V)2)), R.GetI(r_633, ((V)3)), R.GetI(r_633, ((V)4)), R.GetI(r_633, ((V)5)), R.GetI(r_633, ((V)6)));
#line 161 "platform"
if (R.Gt(R.Get(__measureCache_63, KG.k_size), ((V)20000)))
{
#line 161 "platform"
R.CallM(__measureCache_63, KG.k_clear);
}
#line 161 "platform"
R.CallM(__measureCache_63, KG.k_set, k_631, m_632);
#line 161 "platform"
return m_632;
return V.Undef;
}));
#line 176 "platform"
__finite_67 = R.Ctor(R.Fn("__finite", 0, (V th3588, V[] args3588) => {
V arguments3588 = R.Arguments(args3588);
#line 176 "platform"
{
V i_682 = default;
i_682 = ((V)0);
for (; R.Lt(i_682, R.Get(arguments3588, KG.k_length)); R.PostInc(ref i_682, 1))
{
V v_683 = default;
#line 176 "platform"
v_683 = R.GetI(arguments3588, i_682);
#line 176 "platform"
if (((!R.SEq(v_683, v_683) || R.SEq(v_683, ((V)double.PositiveInfinity))) || R.SEq(v_683, R.Neg(((V)double.PositiveInfinity)))))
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
__rrRadii_68 = R.Ctor(R.Fn("__rrRadii", 1, (V th3589, V r_684) => {
V _t3594 = default, _t3596 = default, _t3597 = default, _t3598 = default, _t3599 = default;
V arr_685 = default;
V v_686 = default;
V tl_687 = default;
V tr_688 = default;
V br_689 = default;
V bl_690 = default;
#line 177 "platform"
if ((r_684).IsUndef)
{
#line 177 "platform"
r_684 = ((V)0);
}
#line 177 "platform"
arr_685 = (R.T(R.CallM(GL.c_Array.Get(), KG.k_isArray, r_684)) ? r_684 : ((V)R.Arr(r_684)));
#line 177 "platform"
v_686 = R.CallM(arr_685, KG.k_map, ((V)R.Fn("", 1, (V _ath3590, V x_691) => {
V _t3591 = default, _t3592 = default;
return ((R.SEq(((V)R.TypeOf(x_691)), ((V)"object")) && R.T(x_691)) ? ((V)R.Arr((R.T(_t3591 = R.Pos(R.Get(x_691, KG.k_x))) ? _t3591 : ((V)0)), (R.T(_t3592 = R.Pos(R.Get(x_691, KG.k_y))) ? _t3592 : ((V)0)))) : ((V)R.Arr(R.Pos(x_691), R.Pos(x_691))));
})));
#line 178 "platform"
if ((R.Lt(R.Get(v_686, KG.k_length), ((V)1)) || R.Gt(R.Get(v_686, KG.k_length), ((V)4))))
{
#line 178 "platform"
throw new JsThrow(R.New(GL.c_RangeError.Get(), ((V)"roundRect radii")));
}
#line 178 "platform"
{
foreach (V _it3593 in R.Iter(v_686))
{
V q_692 = default;
q_692 = _it3593;
{
#line 178 "platform"
if ((R.Lt(R.GetI(q_692, ((V)0)), ((V)0)) || R.Lt(R.GetI(q_692, ((V)1)), ((V)0))))
{
#line 178 "platform"
throw new JsThrow(R.New(GL.c_RangeError.Get(), ((V)"negative radius")));
}
}
}
}
#line 179 "platform"
tl_687 = V.Undef;
tr_688 = V.Undef;
br_689 = V.Undef;
bl_690 = V.Undef;
#line 179 "platform"
if (R.SEq(R.Get(v_686, KG.k_length), ((V)1)))
{
#line 179 "platform"
tl_687 = (tr_688 = (br_689 = (bl_690 = R.GetI(v_686, ((V)0)))));
}
else
{
#line 179 "platform"
if (R.SEq(R.Get(v_686, KG.k_length), ((V)2)))
{
#line 179 "platform"
tl_687 = (br_689 = R.GetI(v_686, ((V)0)));
#line 179 "platform"
tr_688 = (bl_690 = R.GetI(v_686, ((V)1)));
}
else
{
#line 179 "platform"
if (R.SEq(R.Get(v_686, KG.k_length), ((V)3)))
{
#line 179 "platform"
tl_687 = R.GetI(v_686, ((V)0));
#line 179 "platform"
tr_688 = (bl_690 = R.GetI(v_686, ((V)1)));
#line 179 "platform"
br_689 = R.GetI(v_686, ((V)2));
}
else
{
#line 179 "platform"
_t3594 = v_686;
var _a3595 = R.ToArr(_t3594);
_t3596 = _a3595.At(0);
tl_687 = _t3596;
_t3597 = _a3595.At(1);
tr_688 = _t3597;
_t3598 = _a3595.At(2);
br_689 = _t3598;
_t3599 = _a3595.At(3);
bl_690 = _t3599;
}
}
}
#line 180 "platform"
return ((V)R.Arr(tl_687, tr_688, br_689, bl_690));
return V.Undef;
}));
#line 298 "platform"
__fontValid_71 = R.Ctor(R.Fn("__fontValid", 1, (V th3600, V v_918) => {
#line 298 "platform"
return R.CallM(((V)R.Re("(\\d*\\.?\\d+)(px|pt|em|rem|%)", "")), KG.k_test, v_918);
return V.Undef;
}));
#line 299 "platform"
__fontNorm_72 = R.Ctor(R.Fn("__fontNorm", 1, (V th3601, V v_919) => {
#line 299 "platform"
return R.CallM(R.CallM(v_919, KG.k_trim), KG.k_replace, ((V)R.Re("\\s+", "g")), ((V)" "));
return V.Undef;
}));
#line 301 "platform"
__canvasInit_73 = R.Ctor(R.Fn("__canvasInit", 1, (V th3602, V el_920) => {
#line 301 "platform"
R.Set(el_920, KG.k__cid, R.PostInc(ref __canvasIdSeq_51, 1));
#line 301 "platform"
R.Set(el_920, KG.k__w, ((V)300));
#line 301 "platform"
R.Set(el_920, KG.k__h, ((V)150));
#line 301 "platform"
R.Set(el_920, KG.k__ctx, V.Null);
#line 301 "platform"
R.Set(el_920, KG.k__touched, V.False);
#line 301 "platform"
R.Set(el_920, KG.k__alpha, V.True);
#line 301 "platform"
if (R.T(__canvasFree_52))
{
#line 301 "platform"
R.CallM(__canvasFree_52, KG.k_register, el_920, R.Get(el_920, KG.k__cid));
}
#line 301 "platform"
R.CallM(el_920, KG.k__resize);
return V.Undef;
}));
#line 306 "platform"
__touchDom_76 = R.Ctor(R.Fn("__touchDom", 0, (V th3603) => {
#line 306 "platform"
__domDirty_74 = V.True;
#line 306 "platform"
R.PostInc(ref __domVersion_75, 1);
return V.Undef;
}));
#line 342 "platform"
__call_94 = R.Ctor(R.Fn("__call", 3, (V th3604, V fn_984, V self_985, V ev_986) => {
#line 342 "platform"
try
{
#line 342 "platform"
if (R.SEq(((V)R.TypeOf(fn_984)), ((V)"function")))
{
#line 342 "platform"
return R.CallM(fn_984, KG.k_call, self_985, ev_986);
}
#line 342 "platform"
if ((R.T(fn_984) && R.SEq(((V)R.TypeOf(R.Get(fn_984, KG.k_handleEvent))), ((V)"function"))))
{
#line 342 "platform"
return R.CallM(fn_984, KG.k_handleEvent, ev_986);
}
}
catch (Exception _ex3605)
{
V e_987 = R.Caught(_ex3605);
#line 342 "platform"
R.Call(__reportError_95, V.Undef, e_987);
}
return V.Undef;
}));
#line 343 "platform"
__reportError_95 = R.Ctor(R.Fn("__reportError", 1, (V th3606, V e_988) => {
V _t3607 = default, _t3608 = default, _t3610 = default, _t3611 = default;
#line 343 "platform"
try
{
V ev_989 = default;
#line 343 "platform"
ev_989 = R.New(ErrorEvent_90, ((V)"error"), ((V)JsObject.New().P(KG.k_message, R.Call(GL.c_String.Get(), V.Undef, (R.T(_t3607 = (R.T(_t3608 = e_988) ? R.Get(e_988, KG.k_message) : _t3608)) ? _t3607 : e_988))).P(KG.k_error, e_988)));
#line 343 "platform"
R.Set(ev_989, KG.k_filename, ((V)"game"));
#line 343 "platform"
if (R.T(R.Get(window_2, KG.k__fire2))) {
R.CallM(window_2, KG.k__fire2, ev_989);
}
}
catch (Exception _ex3609)
{
V __990 = R.Caught(_ex3609);
}
#line 343 "platform"
R.CallM(GL.c_console.Get(), KG.k_error, R.Add(((V)"Uncaught "), (R.T(_t3610 = (R.T(_t3611 = e_988) ? R.Get(e_988, KG.k_stack) : _t3611)) ? _t3610 : e_988)));
return V.Undef;
}));
#line 384 "platform"
__walk_98 = R.Ctor(R.Fn("__walk", 2, (V th3612, V root_1064, V fn_1065) => {
V st_1066 = default;
#line 384 "platform"
st_1066 = ((V)R.Arr());
#line 384 "platform"
{
V i_1067 = default;
i_1067 = R.Sub(R.Get(R.Get(root_1064, KG.k_childNodes), KG.k_length), ((V)1));
for (; R.Ge(i_1067, ((V)0)); R.PostInc(ref i_1067, -1))
{
#line 384 "platform"
R.CallM(st_1066, KG.k_push, R.GetI(R.Get(root_1064, KG.k_childNodes), i_1067));
}
}
#line 384 "platform"
while (R.T(R.Get(st_1066, KG.k_length)))
{
V n_1068 = default;
V c_1069 = default;
#line 384 "platform"
n_1068 = R.CallM(st_1066, KG.k_pop);
#line 384 "platform"
if (R.SNe(R.Get(n_1068, KG.k_nodeType), ((V)1)))
{
#line 384 "platform"
continue;
}
#line 384 "platform"
if (R.T(R.Call(fn_1065, V.Undef, n_1068)))
{
#line 384 "platform"
return V.True;
}
#line 384 "platform"
c_1069 = R.Get(n_1068, KG.k_childNodes);
#line 384 "platform"
{
V i_1070 = default;
i_1070 = R.Sub(R.Get(c_1069, KG.k_length), ((V)1));
for (; R.Ge(i_1070, ((V)0)); R.PostInc(ref i_1070, -1))
{
#line 384 "platform"
R.CallM(st_1066, KG.k_push, R.GetI(c_1069, i_1070));
}
}
}
#line 384 "platform"
return V.False;
return V.Undef;
}));
#line 401 "platform"
__camelToKebab_104 = R.Ctor(R.Fn("__camelToKebab", 1, (V th3613, V p_1097) => {
#line 401 "platform"
return R.CallM(p_1097, KG.k_replace, ((V)R.Re("[A-Z]", "g")), ((V)R.Fn("", 1, (V _ath3614, V m_1098) => {
return R.Add(((V)"-"), R.CallM(m_1098, KG.k_toLowerCase));
})));
return V.Undef;
}));
#line 402 "platform"
__kebabToCamel_105 = R.Ctor(R.Fn("__kebabToCamel", 1, (V th3615, V p_1099) => {
#line 402 "platform"
return R.CallM(p_1099, KG.k_replace, ((V)R.Re("-([a-z])", "g")), ((V)R.Fn("", 2, (V _ath3616, V __1100, V c_1101) => {
return R.CallM(c_1101, KG.k_toUpperCase);
})));
return V.Undef;
}));
#line 529 "platform"
__mkEl_123 = R.Ctor(R.Fn("__mkEl", 2, (V th3617, V tag_1303, V svg_1304) => {
V C_1305 = default;
#line 529 "platform"
tag_1303 = (R.T(svg_1304) ? tag_1303 : R.CallM(tag_1303, KG.k_toLowerCase));
#line 529 "platform"
if ((R.T(svg_1304) || R.SEq(tag_1303, ((V)"svg"))))
{
#line 529 "platform"
return R.New(SVGElement_121, (R.T(svg_1304) ? tag_1303 : ((V)"svg")));
}
#line 529 "platform"
C_1305 = R.GetI(__TAGCLS_122, tag_1303);
#line 529 "platform"
if (R.T(C_1305))
{
V e_1306 = default;
#line 529 "platform"
e_1306 = R.New(C_1305);
#line 529 "platform"
return e_1306;
}
#line 529 "platform"
if ((R.SEq(tag_1303, ((V)"audio")) || R.SEq(tag_1303, ((V)"video"))))
{
#line 529 "platform"
return R.New(HTMLAudioElement_378);
}
#line 529 "platform"
return R.New(HTMLElement_111, tag_1303);
return V.Undef;
}));
#line 532 "platform"
__decodeEnt_125 = R.Ctor(R.Fn("__decodeEnt", 1, (V th3618, V s_1307) => {
#line 532 "platform"
if (R.Lt(R.CallM(s_1307, KG.k_indexOf, ((V)"&")), ((V)0)))
{
#line 532 "platform"
return s_1307;
}
#line 532 "platform"
return R.CallM(s_1307, KG.k_replace, ((V)R.Re("&(#x[0-9a-f]+|#\\d+|[a-z][a-z0-9]*);?", "gi")), ((V)R.Fn("", 2, (V _ath3619, V m_1308, V e_1309) => {
V v_1310 = default;
#line 532 "platform"
if (R.SEq(R.GetI(e_1309, ((V)0)), ((V)"#")))
{
V c_1311 = default;
#line 532 "platform"
c_1311 = ((R.SEq(R.GetI(e_1309, ((V)1)), ((V)"x")) || R.SEq(R.GetI(e_1309, ((V)1)), ((V)"X"))) ? R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(e_1309, KG.k_slice, ((V)2)), ((V)16)) : R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(e_1309, KG.k_slice, ((V)1)), ((V)10)));
#line 532 "platform"
return (R.T(R.Call(GL.c_isNaN.Get(), V.Undef, c_1311)) ? m_1308 : R.CallM(GL.c_String.Get(), KG.k_fromCodePoint, c_1311));
}
#line 532 "platform"
v_1310 = (!(R.GetI(__ENT_124, e_1309)).IsUndef ? R.GetI(__ENT_124, e_1309) : R.GetI(__ENT_124, R.CallM(e_1309, KG.k_toLowerCase)));
#line 532 "platform"
return (!(v_1310).IsUndef ? v_1310 : m_1308);
return V.Undef;
})));
return V.Undef;
}));
#line 533 "platform"
__parseHTML_126 = R.Ctor(R.Fn("__parseHTML", 2, (V th3620, V h_1312, V inSvg_1313) => {
V _t3622 = default, _t3623 = default;
V root_1314 = default;
V stack_1315 = default;
V i_1316 = default;
V n_1317 = default;
V svgStack_1318 = default;
V cur_1319 = default;
#line 534 "platform"
root_1314 = R.New(DocumentFragment_102);
#line 534 "platform"
stack_1315 = ((V)R.Arr(root_1314));
#line 534 "platform"
i_1316 = ((V)0);
#line 534 "platform"
n_1317 = R.Get(h_1312, KG.k_length);
#line 534 "platform"
svgStack_1318 = ((V)R.Arr(V.Bool(!!R.T(inSvg_1313))));
#line 535 "platform"
cur_1319 = ((V)R.Fn("cur", 0, (V _ath3621) => {
return R.GetI(stack_1315, R.Sub(R.Get(stack_1315, KG.k_length), ((V)1)));
}));
#line 536 "platform"
while (R.Lt(i_1316, n_1317))
{
V lt_1320 = default;
V m_1321 = default;
V j_1322 = default;
V tagRaw_1323 = default;
V svg_1324 = default;
V el_1325 = default;
V selfClose_1326 = default;
V tl_1327 = default;
#line 537 "platform"
lt_1320 = R.CallM(h_1312, KG.k_indexOf, ((V)"<"), i_1316);
#line 538 "platform"
if (R.Lt(lt_1320, ((V)0)))
{
#line 538 "platform"
R.Call(__addText_127, V.Undef, R.Call(cur_1319, V.Undef), R.CallM(h_1312, KG.k_slice, i_1316));
#line 538 "platform"
break;
}
#line 539 "platform"
if (R.Gt(lt_1320, i_1316))
{
#line 539 "platform"
R.Call(__addText_127, V.Undef, R.Call(cur_1319, V.Undef), R.CallM(h_1312, KG.k_slice, i_1316, lt_1320));
}
#line 540 "platform"
if (R.T(R.CallM(h_1312, KG.k_startsWith, ((V)"<!--"), lt_1320)))
{
V e_1328 = default;
V c_1329 = default;
#line 540 "platform"
e_1328 = R.CallM(h_1312, KG.k_indexOf, ((V)"-->"), R.Add(lt_1320, ((V)4)));
#line 540 "platform"
c_1329 = R.New(Comment_101, R.CallM(h_1312, KG.k_slice, R.Add(lt_1320, ((V)4)), (R.Lt(e_1328, ((V)0)) ? n_1317 : e_1328)));
#line 540 "platform"
R.CallM(R.Call(cur_1319, V.Undef), KG.k_appendChild, c_1329);
#line 540 "platform"
i_1316 = (R.Lt(e_1328, ((V)0)) ? n_1317 : R.Add(e_1328, ((V)3)));
#line 540 "platform"
continue;
}
#line 541 "platform"
if ((R.SEq(R.GetI(h_1312, R.Add(lt_1320, ((V)1))), ((V)"!")) || R.SEq(R.GetI(h_1312, R.Add(lt_1320, ((V)1))), ((V)"?"))))
{
V e_1330 = default;
#line 541 "platform"
e_1330 = R.CallM(h_1312, KG.k_indexOf, ((V)">"), lt_1320);
#line 541 "platform"
i_1316 = (R.Lt(e_1330, ((V)0)) ? n_1317 : R.Add(e_1330, ((V)1)));
#line 541 "platform"
continue;
}
#line 542 "platform"
if (R.SEq(R.GetI(h_1312, R.Add(lt_1320, ((V)1))), ((V)"/")))
{
V e_1331 = default;
V name_1332 = default;
#line 542 "platform"
e_1331 = R.CallM(h_1312, KG.k_indexOf, ((V)">"), lt_1320);
#line 542 "platform"
name_1332 = R.CallM(R.CallM(R.CallM(h_1312, KG.k_slice, R.Add(lt_1320, ((V)2)), (R.Lt(e_1331, ((V)0)) ? n_1317 : e_1331)), KG.k_trim), KG.k_toLowerCase);
#line 542 "platform"
i_1316 = (R.Lt(e_1331, ((V)0)) ? n_1317 : R.Add(e_1331, ((V)1)));
#line 543 "platform"
{
V k_1333 = default;
k_1333 = R.Sub(R.Get(stack_1315, KG.k_length), ((V)1));
for (; R.Gt(k_1333, ((V)0)); R.PostInc(ref k_1333, -1))
{
#line 543 "platform"
if (R.SEq(R.CallM(R.Get(R.GetI(stack_1315, k_1333), KG.k__tag), KG.k_toLowerCase), name_1332))
{
#line 543 "platform"
R.Set(stack_1315, KG.k_length, k_1333);
#line 543 "platform"
R.Set(svgStack_1318, KG.k_length, k_1333);
#line 543 "platform"
break;
}
}
}
#line 543 "platform"
continue;
}
#line 544 "platform"
m_1321 = R.CallM(((V)R.Re("^<([a-zA-Z][a-zA-Z0-9:-]*)", "")), KG.k_exec, R.CallM(h_1312, KG.k_slice, lt_1320, R.Add(lt_1320, ((V)64))));
#line 544 "platform"
if (!R.T(m_1321))
{
#line 544 "platform"
R.Call(__addText_127, V.Undef, R.Call(cur_1319, V.Undef), ((V)"<"));
#line 544 "platform"
i_1316 = R.Add(lt_1320, ((V)1));
#line 544 "platform"
continue;
}
#line 545 "platform"
j_1322 = R.Add(lt_1320, R.Get(R.GetI(m_1321, ((V)0)), KG.k_length));
#line 545 "platform"
tagRaw_1323 = R.GetI(m_1321, ((V)1));
#line 545 "platform"
svg_1324 = (R.T(_t3622 = R.GetI(svgStack_1318, R.Sub(R.Get(svgStack_1318, KG.k_length), ((V)1)))) ? _t3622 : V.Bool(R.SEq(R.CallM(tagRaw_1323, KG.k_toLowerCase), ((V)"svg"))));
#line 546 "platform"
el_1325 = R.Call(__mkEl_123, V.Undef, (R.T(svg_1324) ? (R.SEq(R.CallM(tagRaw_1323, KG.k_toLowerCase), ((V)"svg")) ? ((V)"svg") : tagRaw_1323) : tagRaw_1323), (R.T(_t3623 = svg_1324) ? V.Bool(R.SNe(R.CallM(tagRaw_1323, KG.k_toLowerCase), ((V)"svg"))) : _t3623));
#line 547 "platform"
selfClose_1326 = V.False;
#line 548 "platform"
while (R.Lt(j_1322, n_1317))
{
V am_1334 = default;
V an_1335 = default;
V av_1336 = default;
#line 548 "platform"
while ((R.Lt(j_1322, n_1317) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, R.GetI(h_1312, j_1322)))))
{
#line 548 "platform"
R.PostInc(ref j_1322, 1);
}
#line 548 "platform"
if (R.SEq(R.GetI(h_1312, j_1322), ((V)">")))
{
#line 548 "platform"
R.PostInc(ref j_1322, 1);
#line 548 "platform"
break;
}
#line 548 "platform"
if ((R.SEq(R.GetI(h_1312, j_1322), ((V)"/")) && R.SEq(R.GetI(h_1312, R.Add(j_1322, ((V)1))), ((V)">"))))
{
#line 548 "platform"
selfClose_1326 = V.True;
#line 548 "platform"
j_1322 = R.Add(j_1322, ((V)2));
#line 548 "platform"
break;
}
#line 548 "platform"
if (R.SEq(R.GetI(h_1312, j_1322), ((V)"/")))
{
#line 548 "platform"
R.PostInc(ref j_1322, 1);
#line 548 "platform"
continue;
}
#line 549 "platform"
am_1334 = R.CallM(((V)R.Re("^[^\\s=>\\/]+", "")), KG.k_exec, R.CallM(h_1312, KG.k_slice, j_1322, R.Add(j_1322, ((V)200))));
#line 549 "platform"
if (!R.T(am_1334))
{
#line 549 "platform"
R.PostInc(ref j_1322, 1);
#line 549 "platform"
continue;
}
#line 549 "platform"
an_1335 = R.GetI(am_1334, ((V)0));
#line 549 "platform"
j_1322 = R.Add(j_1322, R.Get(an_1335, KG.k_length));
#line 549 "platform"
while ((R.Lt(j_1322, n_1317) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, R.GetI(h_1312, j_1322)))))
{
#line 549 "platform"
R.PostInc(ref j_1322, 1);
}
#line 549 "platform"
av_1336 = ((V)"");
#line 550 "platform"
if (R.SEq(R.GetI(h_1312, j_1322), ((V)"=")))
{
V q_1337 = default;
#line 550 "platform"
R.PostInc(ref j_1322, 1);
#line 550 "platform"
while ((R.Lt(j_1322, n_1317) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, R.GetI(h_1312, j_1322)))))
{
#line 550 "platform"
R.PostInc(ref j_1322, 1);
}
#line 550 "platform"
q_1337 = R.GetI(h_1312, j_1322);
#line 550 "platform"
if ((R.SEq(q_1337, ((V)"\"")) || R.SEq(q_1337, ((V)"'"))))
{
V e_1338 = default;
#line 550 "platform"
e_1338 = R.CallM(h_1312, KG.k_indexOf, q_1337, R.Add(j_1322, ((V)1)));
#line 550 "platform"
av_1336 = R.CallM(h_1312, KG.k_slice, R.Add(j_1322, ((V)1)), (R.Lt(e_1338, ((V)0)) ? n_1317 : e_1338));
#line 550 "platform"
j_1322 = (R.Lt(e_1338, ((V)0)) ? n_1317 : R.Add(e_1338, ((V)1)));
}
else
{
V um_1339 = default;
#line 550 "platform"
um_1339 = R.CallM(((V)R.Re("^[^\\s>]*", "")), KG.k_exec, R.CallM(h_1312, KG.k_slice, j_1322));
#line 550 "platform"
av_1336 = R.GetI(um_1339, ((V)0));
#line 550 "platform"
j_1322 = R.Add(j_1322, R.Get(av_1336, KG.k_length));
}
}
#line 551 "platform"
R.CallM(R.Get(el_1325, KG.k__attrs), KG.k_set, R.CallM(an_1335, KG.k_toLowerCase), R.Call(__decodeEnt_125, V.Undef, av_1336));
}
#line 552 "platform"
if (R.SEq(R.Get(el_1325, KG.k__tag), ((V)"canvas")))
{
#line 552 "platform"
if (R.T(R.CallM(R.Get(el_1325, KG.k__attrs), KG.k_has, ((V)"width"))))
{
#line 552 "platform"
R.CallM(el_1325, KG.k__attrChanged, ((V)"width"));
}
#line 552 "platform"
if (R.T(R.CallM(R.Get(el_1325, KG.k__attrs), KG.k_has, ((V)"height"))))
{
#line 552 "platform"
R.CallM(el_1325, KG.k__attrChanged, ((V)"height"));
}
}
#line 553 "platform"
R.CallM(R.Call(cur_1319, V.Undef), KG.k_appendChild, el_1325);
#line 553 "platform"
i_1316 = j_1322;
#line 554 "platform"
tl_1327 = R.CallM(R.Get(el_1325, KG.k__tag), KG.k_toLowerCase);
#line 555 "platform"
if (((R.SEq(tl_1327, ((V)"style")) || R.SEq(tl_1327, ((V)"script"))) || R.SEq(tl_1327, ((V)"textarea"))))
{
V e_1340 = default;
V txt_1341 = default;
V e2_1342 = default;
#line 555 "platform"
e_1340 = R.CallM(R.CallM(h_1312, KG.k_toLowerCase), KG.k_indexOf, R.Add(((V)"</"), tl_1327), j_1322);
#line 555 "platform"
txt_1341 = R.CallM(h_1312, KG.k_slice, j_1322, (R.Lt(e_1340, ((V)0)) ? n_1317 : e_1340));
#line 555 "platform"
if (R.T(txt_1341))
{
#line 555 "platform"
R.CallM(el_1325, KG.k_appendChild, R.New(Text_100, (R.SEq(tl_1327, ((V)"textarea")) ? R.Call(__decodeEnt_125, V.Undef, txt_1341) : txt_1341)));
}
#line 555 "platform"
e2_1342 = (R.Lt(e_1340, ((V)0)) ? n_1317 : R.CallM(h_1312, KG.k_indexOf, ((V)">"), e_1340));
#line 555 "platform"
i_1316 = (R.Lt(e2_1342, ((V)0)) ? n_1317 : R.Add(e2_1342, ((V)1)));
#line 555 "platform"
continue;
}
#line 556 "platform"
if ((!R.T(selfClose_1326) && !(R.SEq(R.Get(el_1325, KG.k__ns), ((V)"html")) && R.T(R.CallM(__VOID_96, KG.k_has, tl_1327)))))
{
#line 556 "platform"
R.CallM(stack_1315, KG.k_push, el_1325);
#line 556 "platform"
R.CallM(svgStack_1318, KG.k_push, svg_1324);
}
}
#line 558 "platform"
return R.CallM(R.CallM(R.Get(root_1314, KG.k_childNodes), KG.k_slice), KG.k_map, ((V)R.Fn("", 1, (V _ath3624, V c_1343) => {
#line 558 "platform"
R.Set(c_1343, KG.k_parentNode, V.Null);
#line 558 "platform"
return c_1343;
return V.Undef;
})));
return V.Undef;
}));
#line 560 "platform"
__addText_127 = R.Ctor(R.Fn("__addText", 2, (V th3625, V p_1344, V s_1345) => {
V t_1346 = default;
V l_1347 = default;
#line 560 "platform"
if (!R.T(s_1345))
{
#line 560 "platform"
return V.Undef;
}
#line 560 "platform"
t_1346 = R.New(Text_100, R.Call(__decodeEnt_125, V.Undef, s_1345));
#line 560 "platform"
l_1347 = R.GetI(R.Get(p_1344, KG.k_childNodes), R.Sub(R.Get(R.Get(p_1344, KG.k_childNodes), KG.k_length), ((V)1)));
#line 560 "platform"
if ((R.T(l_1347) && R.SEq(R.Get(l_1347, KG.k_nodeType), ((V)3))))
{
#line 560 "platform"
R.Set(l_1347, KG.k__d, R.Add(R.Get(l_1347, KG.k__d), R.Get(t_1346, KG.k__d)));
#line 560 "platform"
return V.Undef;
}
#line 560 "platform"
R.CallM(p_1344, KG.k_appendChild, t_1346);
return V.Undef;
}));
#line 561 "platform"
__escText_128 = R.Ctor(R.Fn("__escText", 1, (V th3626, V s_1348) => {
#line 561 "platform"
return R.CallM(R.CallM(R.CallM(R.CallM(s_1348, KG.k_replace, ((V)R.Re("&", "g")), ((V)"&amp;")), KG.k_replace, ((V)R.Re("<", "g")), ((V)"&lt;")), KG.k_replace, ((V)R.Re(">", "g")), ((V)"&gt;")), KG.k_replace, ((V)R.Re("\\u00a0", "g")), ((V)"&nbsp;"));
return V.Undef;
}));
#line 562 "platform"
__escAttr_129 = R.Ctor(R.Fn("__escAttr", 1, (V th3627, V s_1349) => {
#line 562 "platform"
return R.CallM(R.CallM(R.CallM(s_1349, KG.k_replace, ((V)R.Re("&", "g")), ((V)"&amp;")), KG.k_replace, ((V)R.Re("\"", "g")), ((V)"&quot;")), KG.k_replace, ((V)R.Re("\\u00a0", "g")), ((V)"&nbsp;"));
return V.Undef;
}));
#line 563 "platform"
__serialize_130 = R.Ctor(R.Fn("__serialize", 1, (V th3628, V n_1350) => {
V _t3631 = default, _t3632 = default;
V t_1351 = default;
V s_1352 = default;
#line 563 "platform"
if (R.SEq(R.Get(n_1350, KG.k_nodeType), ((V)3)))
{
V p_1353 = default;
#line 563 "platform"
p_1353 = R.Get(n_1350, KG.k_parentNode);
#line 563 "platform"
if ((R.T(p_1353) && (R.SEq(R.Get(p_1353, KG.k__tag), ((V)"style")) || R.SEq(R.Get(p_1353, KG.k__tag), ((V)"script")))))
{
#line 563 "platform"
return R.Get(n_1350, KG.k__d);
}
#line 563 "platform"
return R.Call(__escText_128, V.Undef, R.Get(n_1350, KG.k__d));
}
#line 563 "platform"
if (R.SEq(R.Get(n_1350, KG.k_nodeType), ((V)8)))
{
#line 563 "platform"
return R.Add(R.Add(((V)"<!--"), R.Get(n_1350, KG.k__d)), ((V)"-->"));
}
#line 563 "platform"
if (R.SEq(R.Get(n_1350, KG.k_nodeType), ((V)11)))
{
#line 563 "platform"
return R.CallM(R.CallM(R.Get(n_1350, KG.k_childNodes), KG.k_map, __serialize_130), KG.k_join, ((V)""));
}
#line 564 "platform"
t_1351 = R.Get(n_1350, KG.k__tag);
#line 564 "platform"
s_1352 = R.Add(((V)"<"), t_1351);
#line 564 "platform"
{
foreach (V _it3629 in R.Iter(R.Get(n_1350, KG.k__attrs)))
{
V k_1354 = default;
V v_1355 = default;
var _a3630 = R.ToArr(_it3629);
_t3631 = _a3630.At(0);
k_1354 = _t3631;
_t3632 = _a3630.At(1);
v_1355 = _t3632;
{
#line 564 "platform"
s_1352 = R.Add(s_1352, R.Add(R.Add(R.Add(R.Add(((V)" "), (R.SEq(k_1354, ((V)"viewbox")) ? ((V)"viewBox") : k_1354)), ((V)"=\"")), R.Call(__escAttr_129, V.Undef, v_1355)), ((V)"\"")));
}
}
}
#line 564 "platform"
s_1352 = R.Add(s_1352, ((V)">"));
#line 564 "platform"
if ((R.SEq(R.Get(n_1350, KG.k__ns), ((V)"html")) && R.T(R.CallM(__VOID_96, KG.k_has, t_1351))))
{
#line 564 "platform"
return s_1352;
}
#line 564 "platform"
return R.Add(R.Add(R.Add(R.Add(s_1352, R.CallM(R.CallM(R.Get(n_1350, KG.k_childNodes), KG.k_map, __serialize_130), KG.k_join, ((V)""))), ((V)"</")), t_1351), ((V)">"));
return V.Undef;
}));
#line 567 "platform"
__selCompile_132 = R.Ctor(R.Fn("__selCompile", 1, (V th3633, V s_1356) => {
V c_1357 = default;
#line 567 "platform"
s_1356 = R.Call(GL.c_String.Get(), V.Undef, s_1356);
#line 567 "platform"
c_1357 = R.CallM(__selCache_131, KG.k_get, s_1356);
#line 567 "platform"
if (R.T(c_1357))
{
#line 567 "platform"
return c_1357;
}
#line 567 "platform"
c_1357 = R.Call(__selParse_133, V.Undef, s_1356);
#line 567 "platform"
R.CallM(__selCache_131, KG.k_set, s_1356, c_1357);
#line 567 "platform"
return c_1357;
return V.Undef;
}));
#line 568 "platform"
__selParse_133 = R.Ctor(R.Fn("__selParse", 1, (V th3634, V s_1358) => {
V _t3638 = default;
V groups_1359 = default;
V i_1360 = default;
V n_1361 = default;
V ws_1362 = default;
V ident_1363 = default;
V compound_1364 = default;
#line 570 "platform"
ws_1362 = R.Ctor(R.Fn("ws", 0, (V th3635) => {
#line 570 "platform"
while ((R.Lt(i_1360, n_1361) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, R.GetI(s_1358, i_1360)))))
{
#line 570 "platform"
R.PostInc(ref i_1360, 1);
}
return V.Undef;
}));
#line 571 "platform"
ident_1363 = R.Ctor(R.Fn("ident", 0, (V th3636) => {
V m_1365 = default;
#line 571 "platform"
m_1365 = R.CallM(((V)R.Re("^-?[_a-zA-Z\\u00a0-\\uffff][_a-zA-Z0-9\\u00a0-\\uffff-]*", "")), KG.k_exec, R.CallM(s_1358, KG.k_slice, i_1360));
#line 571 "platform"
if (!R.T(m_1365))
{
#line 571 "platform"
throw new JsThrow(R.New(DOMException_77, R.Add(R.Add(((V)"Failed to execute 'querySelector': '"), s_1358), ((V)"' is not a valid selector.")), ((V)"SyntaxError")));
}
#line 571 "platform"
i_1360 = R.Add(i_1360, R.Get(R.GetI(m_1365, ((V)0)), KG.k_length));
#line 571 "platform"
return R.GetI(m_1365, ((V)0));
return V.Undef;
}));
#line 572 "platform"
compound_1364 = R.Ctor(R.Fn("compound", 0, (V th3637) => {
V c_1366 = default;
V any_1367 = default;
#line 572 "platform"
c_1366 = ((V)JsObject.New().P(KG.k_tag, V.Null).P(KG.k_id, V.Null).P(KG.k_cls, ((V)R.Arr())).P(KG.k_attrs, ((V)R.Arr())).P(KG.k_pseudo, ((V)R.Arr())));
#line 572 "platform"
any_1367 = V.False;
#line 573 "platform"
while (R.Lt(i_1360, n_1361))
{
V ch_1368 = default;
#line 573 "platform"
ch_1368 = R.GetI(s_1358, i_1360);
#line 574 "platform"
if (R.SEq(ch_1368, ((V)"*")))
{
#line 574 "platform"
R.PostInc(ref i_1360, 1);
#line 574 "platform"
any_1367 = V.True;
#line 574 "platform"
continue;
}
#line 575 "platform"
if (R.SEq(ch_1368, ((V)"#")))
{
#line 575 "platform"
R.PostInc(ref i_1360, 1);
#line 575 "platform"
R.Set(c_1366, KG.k_id, R.Call(ident_1363, V.Undef));
#line 575 "platform"
any_1367 = V.True;
#line 575 "platform"
continue;
}
#line 576 "platform"
if (R.SEq(ch_1368, ((V)".")))
{
#line 576 "platform"
R.PostInc(ref i_1360, 1);
#line 576 "platform"
R.CallM(R.Get(c_1366, KG.k_cls), KG.k_push, R.Call(ident_1363, V.Undef));
#line 576 "platform"
any_1367 = V.True;
#line 576 "platform"
continue;
}
#line 577 "platform"
if (R.SEq(ch_1368, ((V)"[")))
{
V name_1369 = default;
V op_1370 = default;
V val_1371 = default;
#line 577 "platform"
R.PostInc(ref i_1360, 1);
#line 577 "platform"
R.Call(ws_1362, V.Undef);
#line 577 "platform"
name_1369 = R.CallM(R.Call(ident_1363, V.Undef), KG.k_toLowerCase);
#line 577 "platform"
R.Call(ws_1362, V.Undef);
#line 577 "platform"
op_1370 = V.Null;
val_1371 = V.Null;
#line 577 "platform"
if (R.SNe(R.GetI(s_1358, i_1360), ((V)"]")))
{
V om_1372 = default;
V q_1373 = default;
#line 577 "platform"
om_1372 = R.CallM(((V)R.Re("^([~|^$*]?=)", "")), KG.k_exec, R.CallM(s_1358, KG.k_slice, i_1360));
#line 577 "platform"
op_1370 = R.GetI(om_1372, ((V)1));
#line 577 "platform"
i_1360 = R.Add(i_1360, R.Get(op_1370, KG.k_length));
#line 577 "platform"
R.Call(ws_1362, V.Undef);
#line 577 "platform"
q_1373 = R.GetI(s_1358, i_1360);
#line 577 "platform"
if ((R.SEq(q_1373, ((V)"\"")) || R.SEq(q_1373, ((V)"'"))))
{
V e_1374 = default;
#line 577 "platform"
e_1374 = R.CallM(s_1358, KG.k_indexOf, q_1373, R.Add(i_1360, ((V)1)));
#line 577 "platform"
val_1371 = R.CallM(s_1358, KG.k_slice, R.Add(i_1360, ((V)1)), e_1374);
#line 577 "platform"
i_1360 = R.Add(e_1374, ((V)1));
}
else
{
V vm_1375 = default;
#line 577 "platform"
vm_1375 = R.CallM(((V)R.Re("^[^\\]\\s]+", "")), KG.k_exec, R.CallM(s_1358, KG.k_slice, i_1360));
#line 577 "platform"
val_1371 = R.GetI(vm_1375, ((V)0));
#line 577 "platform"
i_1360 = R.Add(i_1360, R.Get(val_1371, KG.k_length));
}
#line 577 "platform"
R.Call(ws_1362, V.Undef);
#line 577 "platform"
if ((R.SEq(R.GetI(s_1358, i_1360), ((V)"i")) || R.SEq(R.GetI(s_1358, i_1360), ((V)"s"))))
{
#line 577 "platform"
R.PostInc(ref i_1360, 1);
#line 577 "platform"
R.Call(ws_1362, V.Undef);
}
}
#line 577 "platform"
R.PostInc(ref i_1360, 1);
#line 577 "platform"
R.CallM(R.Get(c_1366, KG.k_attrs), KG.k_push, ((V)R.Arr(name_1369, op_1370, val_1371)));
#line 577 "platform"
any_1367 = V.True;
#line 577 "platform"
continue;
}
#line 578 "platform"
if (R.SEq(ch_1368, ((V)":")))
{
V el_1376 = default;
V name_1377 = default;
V arg_1378 = default;
#line 578 "platform"
R.PostInc(ref i_1360, 1);
#line 578 "platform"
el_1376 = V.False;
#line 578 "platform"
if (R.SEq(R.GetI(s_1358, i_1360), ((V)":")))
{
#line 578 "platform"
R.PostInc(ref i_1360, 1);
#line 578 "platform"
el_1376 = V.True;
}
#line 578 "platform"
name_1377 = R.CallM(R.Call(ident_1363, V.Undef), KG.k_toLowerCase);
#line 578 "platform"
arg_1378 = V.Null;
#line 578 "platform"
if (R.SEq(R.GetI(s_1358, i_1360), ((V)"(")))
{
V d_1379 = default;
V j_1380 = default;
#line 578 "platform"
d_1379 = ((V)1);
j_1380 = R.Add(i_1360, ((V)1));
#line 578 "platform"
while ((R.Lt(j_1380, n_1361) && R.T(d_1379)))
{
#line 578 "platform"
if (R.SEq(R.GetI(s_1358, j_1380), ((V)"(")))
{
#line 578 "platform"
R.PostInc(ref d_1379, 1);
}
else
{
#line 578 "platform"
if (R.SEq(R.GetI(s_1358, j_1380), ((V)")")))
{
#line 578 "platform"
R.PostInc(ref d_1379, -1);
}
}
#line 578 "platform"
R.PostInc(ref j_1380, 1);
}
#line 578 "platform"
arg_1378 = R.CallM(s_1358, KG.k_slice, R.Add(i_1360, ((V)1)), R.Sub(j_1380, ((V)1)));
#line 578 "platform"
i_1360 = j_1380;
}
#line 579 "platform"
if (((R.T(el_1376) || R.SEq(name_1377, ((V)"before"))) || R.SEq(name_1377, ((V)"after"))))
{
#line 579 "platform"
R.Set(c_1366, KG.k_pe, name_1377);
}
else
{
#line 579 "platform"
R.CallM(R.Get(c_1366, KG.k_pseudo), KG.k_push, ((V)R.Arr(name_1377, ((R.T(arg_1378) && (((R.SEq(name_1377, ((V)"not")) || R.SEq(name_1377, ((V)"is"))) || R.SEq(name_1377, ((V)"where"))) || R.SEq(name_1377, ((V)"has")))) ? R.Call(__selParse_133, V.Undef, arg_1378) : arg_1378))));
}
#line 579 "platform"
any_1367 = V.True;
#line 579 "platform"
continue;
}
#line 580 "platform"
if ((R.T(R.CallM(((V)R.Re("[a-zA-Z_\\-\\\\]", "")), KG.k_test, ch_1368)) && !R.T(any_1367)))
{
#line 580 "platform"
R.Set(c_1366, KG.k_tag, R.CallM(R.Call(ident_1363, V.Undef), KG.k_toLowerCase));
#line 580 "platform"
any_1367 = V.True;
#line 580 "platform"
continue;
}
#line 581 "platform"
break;
}
#line 582 "platform"
if (!R.T(any_1367))
{
#line 582 "platform"
throw new JsThrow(R.New(DOMException_77, R.Add(R.Add(((V)"'"), s_1358), ((V)"' is not a valid selector.")), ((V)"SyntaxError")));
}
#line 582 "platform"
return c_1366;
return V.Undef;
}));
#line 569 "platform"
groups_1359 = ((V)R.Arr());
#line 569 "platform"
i_1360 = ((V)0);
#line 569 "platform"
n_1361 = R.Get(s_1358, KG.k_length);
#line 570 "platform"
#line 571 "platform"
#line 572 "platform"
#line 583 "platform"
while (R.Lt(i_1360, n_1361))
{
V seq_1381 = default;
V comb_1382 = default;
#line 583 "platform"
R.Call(ws_1362, V.Undef);
#line 583 "platform"
seq_1381 = ((V)R.Arr());
#line 583 "platform"
comb_1382 = V.Null;
#line 584 "platform"
while (R.Lt(i_1360, n_1361))
{
V c_1383 = default;
V save_1384 = default;
#line 584 "platform"
R.Call(ws_1362, V.Undef);
#line 584 "platform"
if (R.SEq(R.GetI(s_1358, i_1360), ((V)",")))
{
#line 584 "platform"
R.PostInc(ref i_1360, 1);
#line 584 "platform"
break;
}
#line 585 "platform"
if (((R.SEq(R.GetI(s_1358, i_1360), ((V)">")) || R.SEq(R.GetI(s_1358, i_1360), ((V)"+"))) || R.SEq(R.GetI(s_1358, i_1360), ((V)"~"))))
{
#line 585 "platform"
comb_1382 = R.GetI(s_1358, i_1360);
#line 585 "platform"
R.PostInc(ref i_1360, 1);
#line 585 "platform"
R.Call(ws_1362, V.Undef);
#line 585 "platform"
continue;
}
#line 586 "platform"
c_1383 = R.Call(compound_1364, V.Undef);
#line 586 "platform"
R.CallM(seq_1381, KG.k_push, ((V)JsObject.New().P(KG.k_c, c_1383).P(KG.k_comb, (R.T(R.Get(seq_1381, KG.k_length)) ? (R.T(_t3638 = comb_1382) ? _t3638 : ((V)" ")) : V.Null))));
#line 586 "platform"
comb_1382 = V.Null;
#line 587 "platform"
save_1384 = i_1360;
#line 587 "platform"
R.Call(ws_1362, V.Undef);
#line 587 "platform"
if ((((((R.Lt(i_1360, n_1361) && R.SNe(R.GetI(s_1358, i_1360), ((V)","))) && R.SNe(R.GetI(s_1358, i_1360), ((V)">"))) && R.SNe(R.GetI(s_1358, i_1360), ((V)"+"))) && R.SNe(R.GetI(s_1358, i_1360), ((V)"~"))) && R.Gt(i_1360, save_1384)))
{
#line 587 "platform"
comb_1382 = ((V)" ");
}
else
{
#line 587 "platform"
if (((R.SEq(i_1360, save_1384) && R.Lt(i_1360, n_1361)) && R.SNe(R.GetI(s_1358, i_1360), ((V)","))))
{
}
}
}
#line 589 "platform"
if (R.T(R.Get(seq_1381, KG.k_length)))
{
#line 589 "platform"
R.CallM(groups_1359, KG.k_push, seq_1381);
}
}
#line 590 "platform"
return groups_1359;
return V.Undef;
}));
#line 591 "platform"
__matchCompound_134 = R.Ctor(R.Fn("__matchCompound", 3, (V th3639, V c_1385, V e_1386, V scope_1387) => {
V _t3640 = default, _t3644 = default, _t3645 = default, _t3646 = default, _t3649 = default, _t3650 = default;
#line 592 "platform"
if ((R.T(R.Get(c_1385, KG.k_tag)) && R.SNe(R.CallM(R.Get(e_1386, KG.k__tag), KG.k_toLowerCase), R.Get(c_1385, KG.k_tag))))
{
#line 592 "platform"
return V.False;
}
#line 593 "platform"
if ((R.T(R.Get(c_1385, KG.k_id)) && R.SNe(R.CallM(e_1386, KG.k_getAttribute, ((V)"id")), R.Get(c_1385, KG.k_id))))
{
#line 593 "platform"
return V.False;
}
#line 594 "platform"
if (R.T(R.Get(R.Get(c_1385, KG.k_cls), KG.k_length)))
{
V cl_1388 = default;
#line 594 "platform"
cl_1388 = R.Add(R.Add(((V)" "), R.CallM((R.T(_t3640 = R.CallM(e_1386, KG.k_getAttribute, ((V)"class"))) ? _t3640 : ((V)"")), KG.k_replace, ((V)R.Re("\\s+", "g")), ((V)" "))), ((V)" "));
#line 594 "platform"
{
foreach (V _it3641 in R.Iter(R.Get(c_1385, KG.k_cls)))
{
V k_1389 = default;
k_1389 = _it3641;
{
#line 594 "platform"
if (R.Lt(R.CallM(cl_1388, KG.k_indexOf, R.Add(R.Add(((V)" "), k_1389), ((V)" "))), ((V)0)))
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
foreach (V _it3642 in R.Iter(R.Get(c_1385, KG.k_attrs)))
{
V nm_1390 = default;
V op_1391 = default;
V v_1392 = default;
var _a3643 = R.ToArr(_it3642);
_t3644 = _a3643.At(0);
nm_1390 = _t3644;
_t3645 = _a3643.At(1);
op_1391 = _t3645;
_t3646 = _a3643.At(2);
v_1392 = _t3646;
{
V a_1393 = default;
#line 595 "platform"
a_1393 = R.CallM(e_1386, KG.k_getAttribute, nm_1390);
#line 595 "platform"
if ((a_1393).IsNull)
{
#line 595 "platform"
return V.False;
}
#line 595 "platform"
if (!R.T(op_1391))
{
#line 595 "platform"
continue;
}
#line 596 "platform"
if ((R.SEq(op_1391, ((V)"=")) && R.SNe(a_1393, v_1392)))
{
#line 596 "platform"
return V.False;
}
#line 596 "platform"
if ((R.SEq(op_1391, ((V)"~=")) && R.Lt(R.CallM(R.CallM(a_1393, KG.k_split, ((V)R.Re("\\s+", ""))), KG.k_indexOf, v_1392), ((V)0))))
{
#line 596 "platform"
return V.False;
}
#line 596 "platform"
if ((R.SEq(op_1391, ((V)"^=")) && !(R.T(v_1392) && R.T(R.CallM(a_1393, KG.k_startsWith, v_1392)))))
{
#line 596 "platform"
return V.False;
}
#line 596 "platform"
if ((R.SEq(op_1391, ((V)"$=")) && !(R.T(v_1392) && R.T(R.CallM(a_1393, KG.k_endsWith, v_1392)))))
{
#line 596 "platform"
return V.False;
}
#line 596 "platform"
if ((R.SEq(op_1391, ((V)"*=")) && !(R.T(v_1392) && R.Ge(R.CallM(a_1393, KG.k_indexOf, v_1392), ((V)0)))))
{
#line 596 "platform"
return V.False;
}
#line 596 "platform"
if ((R.SEq(op_1391, ((V)"|=")) && !(R.SEq(a_1393, v_1392) || R.T(R.CallM(a_1393, KG.k_startsWith, R.Add(v_1392, ((V)"-")))))))
{
#line 596 "platform"
return V.False;
}
}
}
}
#line 597 "platform"
{
foreach (V _it3647 in R.Iter(R.Get(c_1385, KG.k_pseudo)))
{
V p_1394 = default;
V arg_1395 = default;
var _a3648 = R.ToArr(_it3647);
_t3649 = _a3648.At(0);
p_1394 = _t3649;
_t3650 = _a3648.At(1);
arg_1395 = _t3650;
{
#line 598 "platform"
{
V _sd3651 = p_1394; int _sw3651 = -1;
if (R.SEq(_sd3651, ((V)"not"))) _sw3651 = 0;
else if (R.SEq(_sd3651, ((V)"is"))) _sw3651 = 1;
else if (R.SEq(_sd3651, ((V)"where"))) _sw3651 = 2;
else if (R.SEq(_sd3651, ((V)"has"))) _sw3651 = 3;
else if (R.SEq(_sd3651, ((V)"first-child"))) _sw3651 = 4;
else if (R.SEq(_sd3651, ((V)"last-child"))) _sw3651 = 5;
else if (R.SEq(_sd3651, ((V)"only-child"))) _sw3651 = 6;
else if (R.SEq(_sd3651, ((V)"first-of-type"))) _sw3651 = 7;
else if (R.SEq(_sd3651, ((V)"last-of-type"))) _sw3651 = 8;
else if (R.SEq(_sd3651, ((V)"nth-child"))) _sw3651 = 9;
else if (R.SEq(_sd3651, ((V)"nth-of-type"))) _sw3651 = 10;
else if (R.SEq(_sd3651, ((V)"nth-last-child"))) _sw3651 = 11;
else if (R.SEq(_sd3651, ((V)"empty"))) _sw3651 = 12;
else if (R.SEq(_sd3651, ((V)"root"))) _sw3651 = 13;
else if (R.SEq(_sd3651, ((V)"scope"))) _sw3651 = 14;
else if (R.SEq(_sd3651, ((V)"checked"))) _sw3651 = 15;
else if (R.SEq(_sd3651, ((V)"disabled"))) _sw3651 = 16;
else if (R.SEq(_sd3651, ((V)"enabled"))) _sw3651 = 17;
else if (R.SEq(_sd3651, ((V)"active"))) _sw3651 = 18;
else if (R.SEq(_sd3651, ((V)"hover"))) _sw3651 = 19;
else if (R.SEq(_sd3651, ((V)"focus"))) _sw3651 = 20;
else if (R.SEq(_sd3651, ((V)"focus-visible"))) _sw3651 = 21;
else if (R.SEq(_sd3651, ((V)"focus-within"))) _sw3651 = 22;
else if (R.SEq(_sd3651, ((V)"placeholder-shown"))) _sw3651 = 23;
if (_sw3651 < 0) _sw3651 = 24;
switch (_sw3651)
{
case 0:
{
#line 599 "platform"
if (R.T(R.Call(__selMatchGroups_137, V.Undef, arg_1395, e_1386, scope_1387)))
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
if (!R.T(R.Call(__selMatchGroups_137, V.Undef, arg_1395, e_1386, scope_1387)))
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
V f_1396 = default;
#line 601 "platform"
f_1396 = V.False;
#line 601 "platform"
R.Call(__walk_98, V.Undef, e_1386, ((V)R.Fn("", 1, (V _ath3652, V x_1397) => {
#line 601 "platform"
if (R.T(R.Call(__selMatchGroups_137, V.Undef, arg_1395, x_1397, e_1386)))
{
#line 601 "platform"
f_1396 = V.True;
#line 601 "platform"
return V.True;
}
return V.Undef;
})));
#line 601 "platform"
if (!R.T(f_1396))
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
if (R.T(R.Get(e_1386, KG.k_previousElementSibling)))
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
if (R.T(R.Get(e_1386, KG.k_nextElementSibling)))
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
if ((R.T(R.Get(e_1386, KG.k_previousElementSibling)) || R.T(R.Get(e_1386, KG.k_nextElementSibling))))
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
V s_1398 = default;
#line 605 "platform"
s_1398 = R.Get(e_1386, KG.k_previousElementSibling);
#line 605 "platform"
while (R.T(s_1398))
{
#line 605 "platform"
if (R.SEq(R.Get(s_1398, KG.k__tag), R.Get(e_1386, KG.k__tag)))
{
#line 605 "platform"
return V.False;
}
#line 605 "platform"
s_1398 = R.Get(s_1398, KG.k_previousElementSibling);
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
V s_1399 = default;
#line 606 "platform"
s_1399 = R.Get(e_1386, KG.k_nextElementSibling);
#line 606 "platform"
while (R.T(s_1399))
{
#line 606 "platform"
if (R.SEq(R.Get(s_1399, KG.k__tag), R.Get(e_1386, KG.k__tag)))
{
#line 606 "platform"
return V.False;
}
#line 606 "platform"
s_1399 = R.Get(s_1399, KG.k_nextElementSibling);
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
V p0_1400 = default;
V sibs_1401 = default;
V idx_1402 = default;
#line 607 "platform"
p0_1400 = R.Get(e_1386, KG.k_parentNode);
#line 607 "platform"
if (!R.T(p0_1400))
{
#line 607 "platform"
return V.False;
}
#line 607 "platform"
sibs_1401 = R.Get(p0_1400, KG.k_children);
#line 607 "platform"
if (R.SEq(p_1394, ((V)"nth-of-type")))
{
#line 607 "platform"
sibs_1401 = R.CallM(sibs_1401, KG.k_filter, ((V)R.Fn("", 1, (V _ath3653, V x_1403) => {
return V.Bool(R.SEq(R.Get(x_1403, KG.k__tag), R.Get(e_1386, KG.k__tag)));
})));
}
#line 607 "platform"
idx_1402 = R.Add(R.CallM(sibs_1401, KG.k_indexOf, e_1386), ((V)1));
#line 607 "platform"
if (R.SEq(p_1394, ((V)"nth-last-child")))
{
#line 607 "platform"
idx_1402 = R.Add(R.Sub(R.Get(sibs_1401, KG.k_length), idx_1402), ((V)1));
}
#line 607 "platform"
if (!R.T(R.Call(__nth_135, V.Undef, arg_1395, idx_1402)))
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
if (R.T(R.CallM(R.Get(e_1386, KG.k_childNodes), KG.k_some, ((V)R.Fn("", 1, (V _ath3654, V x_1404) => {
V _t3655 = default, _t3656 = default;
return (R.T(_t3655 = V.Bool(R.SEq(R.Get(x_1404, KG.k_nodeType), ((V)1)))) ? _t3655 : (R.T(_t3656 = V.Bool(R.SEq(R.Get(x_1404, KG.k_nodeType), ((V)3)))) ? R.Get(x_1404, KG.k__d) : _t3656));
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
if (R.SNe(e_1386, R.Get(document_384, KG.k_documentElement)))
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
if (R.T((R.T(scope_1387) ? V.Bool(R.SNe(e_1386, scope_1387)) : V.Bool(R.SNe(e_1386, R.Get(document_384, KG.k_documentElement))))))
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
if (!(R.T(R.Get(e_1386, KG.k_checked)) || R.T(R.Get(e_1386, KG.k_selected))))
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
if (!R.T(R.Get(e_1386, KG.k_disabled)))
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
if (R.T(R.Get(e_1386, KG.k_disabled)))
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
if (!R.T(R.CallM(__activeSet_142, KG.k_has, e_1386)))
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
if (!R.T(R.CallM(__hoverSet_143, KG.k_has, e_1386)))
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
if (R.SNe(R.Get(document_384, KG.k_activeElement), e_1386))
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
if (!(R.T(R.Get(document_384, KG.k_activeElement)) && R.T(R.CallM(e_1386, KG.k_contains, R.Get(document_384, KG.k_activeElement)))))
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
if (!(R.T(R.Get(e_1386, KG.k_placeholder)) && !R.T(R.Get(e_1386, KG.k_value))))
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
__nth_135 = R.Ctor(R.Fn("__nth", 2, (V th3657, V arg_1405, V idx_1406) => {
V _t3658 = default, _t3659 = default;
V m_1407 = default;
V a_1408 = default;
V b_1409 = default;
#line 622 "platform"
arg_1405 = R.CallM(R.CallM((R.T(_t3658 = arg_1405) ? _t3658 : ((V)"")), KG.k_trim), KG.k_toLowerCase);
#line 622 "platform"
if (R.SEq(arg_1405, ((V)"odd")))
{
#line 622 "platform"
return V.Bool(R.SEq(R.Mod(idx_1406, ((V)2)), ((V)1)));
}
#line 622 "platform"
if (R.SEq(arg_1405, ((V)"even")))
{
#line 622 "platform"
return V.Bool(R.SEq(R.Mod(idx_1406, ((V)2)), ((V)0)));
}
#line 622 "platform"
m_1407 = R.CallM(((V)R.Re("^([+-]?\\d*)n\\s*([+-]\\s*\\d+)?$", "")), KG.k_exec, arg_1405);
#line 622 "platform"
if (!R.T(m_1407))
{
#line 622 "platform"
return V.Bool(R.SEq(idx_1406, R.Call(GL.c_parseInt.Get(), V.Undef, arg_1405, ((V)10))));
}
#line 622 "platform"
a_1408 = ((R.SEq(R.GetI(m_1407, ((V)1)), ((V)"")) || R.SEq(R.GetI(m_1407, ((V)1)), ((V)"+"))) ? ((V)1) : (R.SEq(R.GetI(m_1407, ((V)1)), ((V)"-")) ? ((V)(-1)) : R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(m_1407, ((V)1)), ((V)10))));
#line 622 "platform"
b_1409 = (R.T(R.GetI(m_1407, ((V)2))) ? R.Call(GL.c_parseInt.Get(), V.Undef, R.CallM(R.GetI(m_1407, ((V)2)), KG.k_replace, ((V)R.Re("\\s", "g")), ((V)"")), ((V)10)) : ((V)0));
#line 622 "platform"
if (R.SEq(a_1408, ((V)0)))
{
#line 622 "platform"
return V.Bool(R.SEq(idx_1406, b_1409));
}
#line 622 "platform"
return (R.T(_t3659 = V.Bool(R.Ge(R.Div(R.Sub(idx_1406, b_1409), a_1408), ((V)0)))) ? V.Bool(R.SEq(R.Mod(R.Sub(idx_1406, b_1409), a_1408), ((V)0))) : _t3659);
return V.Undef;
}));
#line 623 "platform"
__selMatchSeq_136 = R.Ctor(R.Fn("__selMatchSeq", 4, (V th3660, V seq_1410, V k_1411, V e_1412, V scope_1413) => {
V comb_1414 = default;
#line 623 "platform"
if (!R.T(R.Call(__matchCompound_134, V.Undef, R.Get(R.GetI(seq_1410, k_1411), KG.k_c), e_1412, scope_1413)))
{
#line 623 "platform"
return V.False;
}
#line 623 "platform"
if (R.SEq(k_1411, ((V)0)))
{
#line 623 "platform"
return V.True;
}
#line 623 "platform"
comb_1414 = R.Get(R.GetI(seq_1410, k_1411), KG.k_comb);
#line 624 "platform"
if (R.SEq(comb_1414, ((V)" ")))
{
V p_1415 = default;
#line 624 "platform"
p_1415 = R.Get(e_1412, KG.k_parentNode);
#line 624 "platform"
while ((R.T(p_1415) && R.SEq(R.Get(p_1415, KG.k_nodeType), ((V)1))))
{
#line 624 "platform"
if (R.T(R.Call(__selMatchSeq_136, V.Undef, seq_1410, R.Sub(k_1411, ((V)1)), p_1415, scope_1413)))
{
#line 624 "platform"
return V.True;
}
#line 624 "platform"
p_1415 = R.Get(p_1415, KG.k_parentNode);
}
#line 624 "platform"
return V.False;
}
#line 625 "platform"
if (R.SEq(comb_1414, ((V)">")))
{
V p_1416 = default;
#line 625 "platform"
p_1416 = R.Get(e_1412, KG.k_parentNode);
#line 625 "platform"
return V.Bool(!!((R.T(p_1416) && R.SEq(R.Get(p_1416, KG.k_nodeType), ((V)1))) && R.T(R.Call(__selMatchSeq_136, V.Undef, seq_1410, R.Sub(k_1411, ((V)1)), p_1416, scope_1413))));
}
#line 626 "platform"
if (R.SEq(comb_1414, ((V)"+")))
{
V p_1417 = default;
#line 626 "platform"
p_1417 = R.Get(e_1412, KG.k_previousElementSibling);
#line 626 "platform"
return V.Bool(!!(R.T(p_1417) && R.T(R.Call(__selMatchSeq_136, V.Undef, seq_1410, R.Sub(k_1411, ((V)1)), p_1417, scope_1413))));
}
#line 627 "platform"
if (R.SEq(comb_1414, ((V)"~")))
{
V p_1418 = default;
#line 627 "platform"
p_1418 = R.Get(e_1412, KG.k_previousElementSibling);
#line 627 "platform"
while (R.T(p_1418))
{
#line 627 "platform"
if (R.T(R.Call(__selMatchSeq_136, V.Undef, seq_1410, R.Sub(k_1411, ((V)1)), p_1418, scope_1413)))
{
#line 627 "platform"
return V.True;
}
#line 627 "platform"
p_1418 = R.Get(p_1418, KG.k_previousElementSibling);
}
#line 627 "platform"
return V.False;
}
#line 628 "platform"
return V.False;
return V.Undef;
}));
#line 629 "platform"
__selMatchGroups_137 = R.Ctor(R.Fn("__selMatchGroups", 3, (V th3661, V groups_1419, V e_1420, V scope_1421) => {
#line 629 "platform"
{
foreach (V _it3662 in R.Iter(groups_1419))
{
V seq_1422 = default;
seq_1422 = _it3662;
{
#line 629 "platform"
if (R.T(R.Get(R.Get(R.GetI(seq_1422, R.Sub(R.Get(seq_1422, KG.k_length), ((V)1))), KG.k_c), KG.k_pe)))
{
#line 629 "platform"
continue;
}
#line 629 "platform"
if (R.T(R.Call(__selMatchSeq_136, V.Undef, seq_1422, R.Sub(R.Get(seq_1422, KG.k_length), ((V)1)), e_1420, scope_1421)))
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
__selMatch_138 = R.Ctor(R.Fn("__selMatch", 3, (V th3663, V groups_1423, V e_1424, V scope_1425) => {
#line 630 "platform"
return R.Call(__selMatchGroups_137, V.Undef, groups_1423, e_1424, scope_1425);
return V.Undef;
}));
#line 652 "platform"
__setFocus_140 = R.Ctor(R.Fn("__setFocus", 1, (V th3664, V el_1448) => {
V _t3665 = default;
V old_1449 = default;
#line 652 "platform"
old_1449 = R.Get(document_384, KG.k__focus);
#line 652 "platform"
if (R.SEq(old_1449, el_1448))
{
#line 652 "platform"
return V.Undef;
}
#line 652 "platform"
R.Set(document_384, KG.k__focus, el_1448);
#line 652 "platform"
if (R.T(old_1449))
{
#line 652 "platform"
R.CallM(old_1449, KG.k__fire2, R.New(FocusEvent_87, ((V)"blur")));
#line 652 "platform"
R.CallM(old_1449, KG.k_dispatchEvent, R.New(FocusEvent_87, ((V)"focusout"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
}
#line 652 "platform"
if (R.T(el_1448))
{
#line 652 "platform"
R.CallM(el_1448, KG.k__fire2, R.New(FocusEvent_87, ((V)"focus")));
#line 652 "platform"
R.CallM(el_1448, KG.k_dispatchEvent, R.New(FocusEvent_87, ((V)"focusin"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 652 "platform"
if (((R.SEq(R.Get(el_1448, KG.k__tag), ((V)"input")) && !R.T(R.CallM(((V)R.Re("^(range|checkbox|radio|button)$", "")), KG.k_test, R.Get(el_1448, KG.k_type)))) || R.SEq(R.Get(el_1448, KG.k__tag), ((V)"textarea"))))
{
#line 652 "platform"
R.CallM(__H_1, KG.k_showKeyboard, R.Get(el_1448, KG.k_value), R.Get(el_1448, KG.k_maxLength), (R.T(_t3665 = R.Get(el_1448, KG.k_placeholder)) ? _t3665 : ((V)"")));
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
__splitTop_148 = R.Ctor(R.Fn("__splitTop", 2, (V th3666, V s_1452, V sep_1453) => {
V out_1454 = default;
V d_1455 = default;
V q_1456 = default;
V st_1457 = default;
#line 685 "platform"
out_1454 = ((V)R.Arr());
#line 685 "platform"
d_1455 = ((V)0);
q_1456 = V.Null;
st_1457 = ((V)0);
#line 685 "platform"
{
V i_1458 = default;
i_1458 = ((V)0);
for (; R.Lt(i_1458, R.Get(s_1452, KG.k_length)); R.PostInc(ref i_1458, 1))
{
V c_1459 = default;
#line 685 "platform"
c_1459 = R.GetI(s_1452, i_1458);
#line 685 "platform"
if (R.T(q_1456))
{
#line 685 "platform"
if (R.SEq(c_1459, q_1456))
{
#line 685 "platform"
q_1456 = V.Null;
}
#line 685 "platform"
continue;
}
#line 685 "platform"
if ((R.SEq(c_1459, ((V)"\"")) || R.SEq(c_1459, ((V)"'"))))
{
#line 685 "platform"
q_1456 = c_1459;
#line 685 "platform"
continue;
}
#line 685 "platform"
if (R.SEq(c_1459, ((V)"(")))
{
#line 685 "platform"
R.PostInc(ref d_1455, 1);
}
else
{
#line 685 "platform"
if (R.SEq(c_1459, ((V)")")))
{
#line 685 "platform"
R.PostInc(ref d_1455, -1);
}
else
{
#line 685 "platform"
if ((R.SEq(d_1455, ((V)0)) && R.T((R.SEq(sep_1453, ((V)" ")) ? R.CallM(((V)R.Re("\\s", "")), KG.k_test, c_1459) : V.Bool(R.SEq(c_1459, sep_1453))))))
{
#line 685 "platform"
R.CallM(out_1454, KG.k_push, R.CallM(s_1452, KG.k_slice, st_1457, i_1458));
#line 685 "platform"
st_1457 = R.Add(i_1458, ((V)1));
}
}
}
}
}
#line 685 "platform"
R.CallM(out_1454, KG.k_push, R.CallM(s_1452, KG.k_slice, st_1457));
#line 685 "platform"
return (R.SEq(sep_1453, ((V)" ")) ? R.CallM(out_1454, KG.k_filter, ((V)R.Fn("", 1, (V _ath3667, V x_1460) => {
return R.Get(x_1460, KG.k_length);
}))) : R.CallM(out_1454, KG.k_map, ((V)R.Fn("", 1, (V _ath3668, V x_1461) => {
return R.CallM(x_1461, KG.k_trim);
}))));
return V.Undef;
}));
#line 686 "platform"
__stripComments_149 = R.Ctor(R.Fn("__stripComments", 1, (V th3669, V t_1462) => {
#line 686 "platform"
return R.CallM(t_1462, KG.k_replace, ((V)R.Re("\\/\\*[\\s\\S]*?\\*\\/", "g")), ((V)""));
return V.Undef;
}));
#line 687 "platform"
__parseDecls_150 = R.Ctor(R.Fn("__parseDecls", 1, (V th3670, V t_1463) => {
V out_1464 = default;
#line 687 "platform"
out_1464 = ((V)R.Arr());
#line 687 "platform"
{
foreach (V _it3671 in R.Iter(R.Call(__splitTop_148, V.Undef, R.Call(__stripComments_149, V.Undef, t_1463), ((V)";"))))
{
V part_1465 = default;
part_1465 = _it3671;
{
V i_1466 = default;
V p_1467 = default;
V v_1468 = default;
V imp_1469 = default;
V m_1470 = default;
#line 687 "platform"
i_1466 = R.CallM(part_1465, KG.k_indexOf, ((V)":"));
#line 687 "platform"
if (R.Lt(i_1466, ((V)0)))
{
#line 687 "platform"
continue;
}
#line 687 "platform"
p_1467 = R.CallM(R.CallM(part_1465, KG.k_slice, ((V)0), i_1466), KG.k_trim);
#line 687 "platform"
v_1468 = R.CallM(R.CallM(part_1465, KG.k_slice, R.Add(i_1466, ((V)1))), KG.k_trim);
#line 687 "platform"
if ((!R.T(p_1467) || !R.T(v_1468)))
{
#line 687 "platform"
continue;
}
#line 687 "platform"
if (!R.T(R.CallM(p_1467, KG.k_startsWith, ((V)"--"))))
{
#line 687 "platform"
p_1467 = R.CallM(p_1467, KG.k_toLowerCase);
}
#line 687 "platform"
imp_1469 = V.False;
#line 687 "platform"
m_1470 = R.CallM(((V)R.Re("!\\s*important\\s*$", "i")), KG.k_exec, v_1468);
#line 687 "platform"
if (R.T(m_1470))
{
#line 687 "platform"
imp_1469 = V.True;
#line 687 "platform"
v_1468 = R.CallM(R.CallM(v_1468, KG.k_slice, ((V)0), R.Get(m_1470, KG.k_index)), KG.k_trim);
}
#line 687 "platform"
R.CallM(out_1464, KG.k_push, ((V)R.Arr(p_1467, v_1468, imp_1469)));
}
}
}
#line 687 "platform"
return out_1464;
return V.Undef;
}));
#line 691 "platform"
__parseBorder_154 = R.Ctor(R.Fn("__parseBorder", 1, (V th3672, V v_1473) => {
V w_1474 = default;
V s_1475 = default;
V c_1476 = default;
#line 691 "platform"
w_1474 = ((V)"medium");
s_1475 = ((V)"none");
c_1476 = ((V)"currentcolor");
#line 691 "platform"
if ((R.SEq(v_1473, ((V)"none")) || R.SEq(v_1473, ((V)"0"))))
{
#line 691 "platform"
return ((V)R.Arr(((V)"0"), ((V)"none"), ((V)"currentcolor")));
}
#line 691 "platform"
{
foreach (V _it3673 in R.Iter(R.Call(__splitTop_148, V.Undef, v_1473, ((V)" "))))
{
V t_1477 = default;
t_1477 = _it3673;
{
V tl_1478 = default;
#line 691 "platform"
tl_1478 = R.CallM(t_1477, KG.k_toLowerCase);
#line 691 "platform"
if (R.T(R.CallM(__BSTYLES_153, KG.k_has, tl_1478)))
{
#line 691 "platform"
s_1475 = tl_1478;
}
else
{
#line 691 "platform"
if (((R.T(R.CallM(((V)R.Re("^[\\d.]", "")), KG.k_test, t_1477)) || R.T(R.CallM(((V)R.Re("^(thin|medium|thick)$", "")), KG.k_test, tl_1478))) || R.T(R.CallM(((V)R.Re("^calc\\(", "")), KG.k_test, tl_1478))))
{
#line 691 "platform"
w_1474 = t_1477;
}
else
{
#line 691 "platform"
c_1476 = t_1477;
}
}
}
}
}
#line 691 "platform"
return ((V)R.Arr(w_1474, s_1475, c_1476));
return V.Undef;
}));
#line 692 "platform"
__expandShorthand_155 = R.Ctor(R.Fn("__expandShorthand", 2, (V th3674, V n_1479, V v_1480) => {
V _t3678 = default, _t3680 = default, _t3681 = default, _t3682 = default, _t3684 = default, _t3686 = default, _t3687 = default, _t3688 = default, _t3696 = default, _t3697 = default, _t3698 = default, _t3699 = default;
#line 693 "platform"
if ((R.Ge(R.CallM(v_1480, KG.k_indexOf, ((V)"var(")), ((V)0)) && R.T(R.CallM(__SHORTHANDS_156, KG.k_has, n_1479))))
{
#line 693 "platform"
return ((V)R.Arr(((V)R.Arr(n_1479, v_1480))));
}
#line 694 "platform"
{
V _sd3675 = n_1479; int _sw3675 = -1;
if (R.SEq(_sd3675, ((V)"margin"))) _sw3675 = 0;
else if (R.SEq(_sd3675, ((V)"padding"))) _sw3675 = 1;
else if (R.SEq(_sd3675, ((V)"inset"))) _sw3675 = 2;
else if (R.SEq(_sd3675, ((V)"border"))) _sw3675 = 3;
else if (R.SEq(_sd3675, ((V)"border-top"))) _sw3675 = 4;
else if (R.SEq(_sd3675, ((V)"border-right"))) _sw3675 = 5;
else if (R.SEq(_sd3675, ((V)"border-bottom"))) _sw3675 = 6;
else if (R.SEq(_sd3675, ((V)"border-left"))) _sw3675 = 7;
else if (R.SEq(_sd3675, ((V)"border-width"))) _sw3675 = 8;
else if (R.SEq(_sd3675, ((V)"border-style"))) _sw3675 = 9;
else if (R.SEq(_sd3675, ((V)"border-color"))) _sw3675 = 10;
else if (R.SEq(_sd3675, ((V)"border-radius"))) _sw3675 = 11;
else if (R.SEq(_sd3675, ((V)"background"))) _sw3675 = 12;
else if (R.SEq(_sd3675, ((V)"font"))) _sw3675 = 13;
else if (R.SEq(_sd3675, ((V)"flex"))) _sw3675 = 14;
else if (R.SEq(_sd3675, ((V)"gap"))) _sw3675 = 15;
else if (R.SEq(_sd3675, ((V)"grid-gap"))) _sw3675 = 16;
else if (R.SEq(_sd3675, ((V)"overflow"))) _sw3675 = 17;
else if (R.SEq(_sd3675, ((V)"place-items"))) _sw3675 = 18;
else if (R.SEq(_sd3675, ((V)"place-content"))) _sw3675 = 19;
else if (R.SEq(_sd3675, ((V)"word-wrap"))) _sw3675 = 20;
else if (R.SEq(_sd3675, ((V)"list-style"))) _sw3675 = 21;
else if (R.SEq(_sd3675, ((V)"outline"))) _sw3675 = 22;
else if (R.SEq(_sd3675, ((V)"text-decoration"))) _sw3675 = 23;
else if (R.SEq(_sd3675, ((V)"flex-flow"))) _sw3675 = 24;
else if (R.SEq(_sd3675, ((V)"-webkit-user-select"))) _sw3675 = 25;
switch (_sw3675)
{
case 0:
{
}
goto case 1;
case 1:
{
#line 695 "platform"
{
V b_1481 = default;
#line 695 "platform"
b_1481 = R.Call(__BOX4_151, V.Undef, v_1480);
#line 695 "platform"
return R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 2, (V _ath3676, V s_1482, V i_1483) => {
return ((V)R.Arr(R.Add(R.Add(n_1479, ((V)"-")), s_1482), R.GetI(b_1481, i_1483)));
})));
}
}
goto case 2;
case 2:
{
#line 696 "platform"
{
V b_1484 = default;
#line 696 "platform"
b_1484 = R.Call(__BOX4_151, V.Undef, v_1480);
#line 696 "platform"
return R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 2, (V _ath3677, V s_1485, V i_1486) => {
return ((V)R.Arr(s_1485, R.GetI(b_1484, i_1486)));
})));
}
}
goto case 3;
case 3:
{
#line 697 "platform"
{
V w_1487 = default;
V s_1488 = default;
V c_1489 = default;
V o_1490 = default;
#line 697 "platform"
_t3678 = R.Call(__parseBorder_154, V.Undef, v_1480);
var _a3679 = R.ToArr(_t3678);
_t3680 = _a3679.At(0);
w_1487 = _t3680;
_t3681 = _a3679.At(1);
s_1488 = _t3681;
_t3682 = _a3679.At(2);
c_1489 = _t3682;
#line 697 "platform"
o_1490 = ((V)R.Arr());
#line 697 "platform"
{
foreach (V _it3683 in R.Iter(__SIDES_152))
{
V sd_1491 = default;
sd_1491 = _it3683;
{
#line 697 "platform"
R.CallM(o_1490, KG.k_push, ((V)R.Arr(R.Add(R.Add(((V)"border-"), sd_1491), ((V)"-width")), w_1487)), ((V)R.Arr(R.Add(R.Add(((V)"border-"), sd_1491), ((V)"-style")), s_1488)), ((V)R.Arr(R.Add(R.Add(((V)"border-"), sd_1491), ((V)"-color")), c_1489)));
}
}
}
#line 697 "platform"
return o_1490;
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
V w_1492 = default;
V s_1493 = default;
V c_1494 = default;
#line 698 "platform"
_t3684 = R.Call(__parseBorder_154, V.Undef, v_1480);
var _a3685 = R.ToArr(_t3684);
_t3686 = _a3685.At(0);
w_1492 = _t3686;
_t3687 = _a3685.At(1);
s_1493 = _t3687;
_t3688 = _a3685.At(2);
c_1494 = _t3688;
#line 698 "platform"
return ((V)R.Arr(((V)R.Arr(R.Add(n_1479, ((V)"-width")), w_1492)), ((V)R.Arr(R.Add(n_1479, ((V)"-style")), s_1493)), ((V)R.Arr(R.Add(n_1479, ((V)"-color")), c_1494))));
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
V b_1495 = default;
V k_1496 = default;
#line 699 "platform"
b_1495 = R.Call(__BOX4_151, V.Undef, v_1480);
#line 699 "platform"
k_1496 = R.GetI(R.CallM(n_1479, KG.k_split, ((V)"-")), ((V)1));
#line 699 "platform"
return R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 2, (V _ath3689, V s_1497, V i_1498) => {
return ((V)R.Arr(R.Add(R.Add(R.Add(((V)"border-"), s_1497), ((V)"-")), k_1496), R.GetI(b_1495, i_1498)));
})));
}
}
goto case 11;
case 11:
{
#line 700 "platform"
{
V sl_1499 = default;
V h_1500 = default;
V vv_1501 = default;
#line 700 "platform"
sl_1499 = R.CallM(v_1480, KG.k_split, ((V)"/"));
#line 700 "platform"
h_1500 = R.Call(__BOX4_151, V.Undef, R.CallM(R.GetI(sl_1499, ((V)0)), KG.k_trim));
#line 700 "platform"
vv_1501 = (R.T(R.GetI(sl_1499, ((V)1))) ? R.Call(__BOX4_151, V.Undef, R.CallM(R.GetI(sl_1499, ((V)1)), KG.k_trim)) : h_1500);
#line 700 "platform"
return R.CallM(((V)R.Arr(((V)"top-left"), ((V)"top-right"), ((V)"bottom-right"), ((V)"bottom-left"))), KG.k_map, ((V)R.Fn("", 2, (V _ath3690, V c_1502, V i_1503) => {
return ((V)R.Arr(R.Add(R.Add(((V)"border-"), c_1502), ((V)"-radius")), (R.SEq(R.GetI(h_1500, i_1503), R.GetI(vv_1501, i_1503)) ? R.GetI(h_1500, i_1503) : R.Add(R.Add(R.GetI(h_1500, i_1503), ((V)" ")), R.GetI(vv_1501, i_1503)))));
})));
}
}
goto case 12;
case 12:
{
#line 701 "platform"
{
V layers_1504 = default;
V color_1505 = default;
V imgs_1506 = default;
V size_1507 = default;
V pos_1508 = default;
V rep_1509 = default;
#line 701 "platform"
if (R.SEq(v_1480, ((V)"none")))
{
#line 701 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"background-color"), ((V)"transparent"))), ((V)R.Arr(((V)"background-image"), ((V)"none")))));
}
#line 701 "platform"
layers_1504 = R.Call(__splitTop_148, V.Undef, v_1480, ((V)","));
#line 701 "platform"
color_1505 = ((V)"transparent");
#line 701 "platform"
imgs_1506 = ((V)R.Arr());
#line 701 "platform"
size_1507 = ((V)"auto");
pos_1508 = ((V)"0% 0%");
rep_1509 = ((V)"repeat");
#line 702 "platform"
R.CallM(layers_1504, KG.k_forEach, ((V)R.Fn("", 2, (V _ath3691, V L_1510, V li_1511) => {
V _t3693 = default;
V img_1512 = default;
#line 702 "platform"
img_1512 = V.Null;
#line 702 "platform"
{
foreach (V _it3692 in R.Iter(R.Call(__splitTop_148, V.Undef, L_1510, ((V)" "))))
{
V t_1513 = default;
t_1513 = _it3692;
{
#line 702 "platform"
if ((R.T(R.CallM(((V)R.Re("^(linear|radial|conic|repeating-linear|repeating-radial)-gradient\\(", "i")), KG.k_test, t_1513)) || R.T(R.CallM(((V)R.Re("^url\\(", "i")), KG.k_test, t_1513))))
{
#line 702 "platform"
img_1512 = t_1513;
}
else
{
#line 702 "platform"
if (R.SEq(t_1513, ((V)"none")))
{
}
else
{
#line 702 "platform"
if (R.T(R.CallM(((V)R.Re("^(no-repeat|repeat|repeat-x|repeat-y)$", "")), KG.k_test, t_1513)))
{
#line 702 "platform"
rep_1509 = t_1513;
}
else
{
#line 702 "platform"
if ((R.SEq(li_1511, R.Sub(R.Get(layers_1504, KG.k_length), ((V)1))) && R.T(R.Call(__parseColor_38, V.Undef, t_1513))))
{
#line 702 "platform"
color_1505 = t_1513;
}
}
}
}
}
}
}
#line 702 "platform"
R.CallM(imgs_1506, KG.k_push, (R.T(_t3693 = img_1512) ? _t3693 : ((V)"none")));
return V.Undef;
})));
#line 703 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"background-color"), color_1505)), ((V)R.Arr(((V)"background-image"), (R.T(R.CallM(imgs_1506, KG.k_every, ((V)R.Fn("", 1, (V _ath3694, V x_1514) => {
return V.Bool(R.SEq(x_1514, ((V)"none")));
})))) ? ((V)"none") : R.CallM(imgs_1506, KG.k_join, ((V)", "))))), ((V)R.Arr(((V)"background-repeat"), rep_1509)), ((V)R.Arr(((V)"background-size"), size_1507)), ((V)R.Arr(((V)"background-position"), pos_1508))));
}
}
goto case 13;
case 13:
{
#line 704 "platform"
{
#line 704 "platform"
return R.Call(__expandFont_157, V.Undef, v_1480);
}
}
goto case 14;
case 14:
{
#line 705 "platform"
{
V p_1515 = default;
V g_1516 = default;
V s_1517 = default;
V b_1518 = default;
V nums_1519 = default;
#line 705 "platform"
if (R.SEq(v_1480, ((V)"none")))
{
#line 705 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"flex-grow"), ((V)"0"))), ((V)R.Arr(((V)"flex-shrink"), ((V)"0"))), ((V)R.Arr(((V)"flex-basis"), ((V)"auto")))));
}
#line 705 "platform"
if (R.SEq(v_1480, ((V)"auto")))
{
#line 705 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"flex-grow"), ((V)"1"))), ((V)R.Arr(((V)"flex-shrink"), ((V)"1"))), ((V)R.Arr(((V)"flex-basis"), ((V)"auto")))));
}
#line 705 "platform"
if (R.SEq(v_1480, ((V)"initial")))
{
#line 705 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"flex-grow"), ((V)"0"))), ((V)R.Arr(((V)"flex-shrink"), ((V)"1"))), ((V)R.Arr(((V)"flex-basis"), ((V)"auto")))));
}
#line 706 "platform"
p_1515 = R.Call(__splitTop_148, V.Undef, v_1480, ((V)" "));
#line 706 "platform"
g_1516 = ((V)"0");
s_1517 = ((V)"1");
b_1518 = ((V)"0%");
#line 706 "platform"
nums_1519 = ((V)R.Arr());
#line 706 "platform"
{
foreach (V _it3695 in R.Iter(p_1515))
{
V t_1520 = default;
t_1520 = _it3695;
{
#line 706 "platform"
if (R.T(R.CallM(((V)R.Re("^[\\d.]+$", "")), KG.k_test, t_1520)))
{
#line 706 "platform"
R.CallM(nums_1519, KG.k_push, t_1520);
}
else
{
#line 706 "platform"
b_1518 = t_1520;
}
}
}
}
#line 706 "platform"
if (!(R.GetI(nums_1519, ((V)0))).IsUndef)
{
#line 706 "platform"
g_1516 = R.GetI(nums_1519, ((V)0));
}
#line 706 "platform"
if (!(R.GetI(nums_1519, ((V)1))).IsUndef)
{
#line 706 "platform"
s_1517 = R.GetI(nums_1519, ((V)1));
}
#line 706 "platform"
if ((R.SEq(R.Get(p_1515, KG.k_length), ((V)1)) && R.SEq(R.Get(nums_1519, KG.k_length), ((V)0))))
{
#line 706 "platform"
g_1516 = ((V)"1");
#line 706 "platform"
s_1517 = ((V)"1");
#line 706 "platform"
b_1518 = R.GetI(p_1515, ((V)0));
}
#line 706 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"flex-grow"), g_1516)), ((V)R.Arr(((V)"flex-shrink"), s_1517)), ((V)R.Arr(((V)"flex-basis"), b_1518))));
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
V p_1521 = default;
#line 707 "platform"
p_1521 = R.Call(__splitTop_148, V.Undef, v_1480, ((V)" "));
#line 707 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"row-gap"), R.GetI(p_1521, ((V)0)))), ((V)R.Arr(((V)"column-gap"), (R.T(_t3696 = R.GetI(p_1521, ((V)1))) ? _t3696 : R.GetI(p_1521, ((V)0)))))));
}
}
goto case 17;
case 17:
{
#line 708 "platform"
{
V p_1522 = default;
#line 708 "platform"
p_1522 = R.Call(__splitTop_148, V.Undef, v_1480, ((V)" "));
#line 708 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"overflow-x"), R.GetI(p_1522, ((V)0)))), ((V)R.Arr(((V)"overflow-y"), (R.T(_t3697 = R.GetI(p_1522, ((V)1))) ? _t3697 : R.GetI(p_1522, ((V)0)))))));
}
}
goto case 18;
case 18:
{
#line 709 "platform"
{
V p_1523 = default;
#line 709 "platform"
p_1523 = R.Call(__splitTop_148, V.Undef, v_1480, ((V)" "));
#line 709 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"align-items"), R.GetI(p_1523, ((V)0)))), ((V)R.Arr(((V)"justify-items"), (R.T(_t3698 = R.GetI(p_1523, ((V)1))) ? _t3698 : R.GetI(p_1523, ((V)0)))))));
}
}
goto case 19;
case 19:
{
#line 710 "platform"
{
V p_1524 = default;
#line 710 "platform"
p_1524 = R.Call(__splitTop_148, V.Undef, v_1480, ((V)" "));
#line 710 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"align-content"), R.GetI(p_1524, ((V)0)))), ((V)R.Arr(((V)"justify-content"), (R.T(_t3699 = R.GetI(p_1524, ((V)1))) ? _t3699 : R.GetI(p_1524, ((V)0)))))));
}
}
goto case 20;
case 20:
{
#line 711 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"overflow-wrap"), v_1480))));
}
goto case 21;
case 21:
{
#line 712 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"list-style-type"), v_1480))));
}
goto case 22;
case 22:
{
#line 713 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"outline"), v_1480))));
}
goto case 23;
case 23:
{
#line 714 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"text-decoration"), v_1480))));
}
goto case 24;
case 24:
{
#line 715 "platform"
{
V p_1525 = default;
V o_1526 = default;
#line 715 "platform"
p_1525 = R.Call(__splitTop_148, V.Undef, v_1480, ((V)" "));
#line 715 "platform"
o_1526 = ((V)R.Arr());
#line 715 "platform"
{
foreach (V _it3700 in R.Iter(p_1525))
{
V t_1527 = default;
t_1527 = _it3700;
{
#line 715 "platform"
if (R.T(R.CallM(((V)R.Re("wrap", "")), KG.k_test, t_1527)))
{
#line 715 "platform"
R.CallM(o_1526, KG.k_push, ((V)R.Arr(((V)"flex-wrap"), t_1527)));
}
else
{
#line 715 "platform"
R.CallM(o_1526, KG.k_push, ((V)R.Arr(((V)"flex-direction"), t_1527)));
}
}
}
}
#line 715 "platform"
return o_1526;
}
}
goto case 25;
case 25:
{
#line 716 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"user-select"), v_1480))));
}
break;
}
}
#line 718 "platform"
return ((V)R.Arr(((V)R.Arr(n_1479, v_1480))));
return V.Undef;
}));
#line 720 "platform"
__expandFont_157 = R.Ctor(R.Fn("__expandFont", 1, (V th3701, V v_1528) => {
V _t3702 = default;
V o_1529 = default;
V parts_1530 = default;
V i_1531 = default;
#line 720 "platform"
o_1529 = ((V)JsObject.New().P(KG.k102_font_u2dstyle, ((V)"normal")).P(KG.k103_font_u2dweight, ((V)"normal")).P(KG.k104_font_u2dvariant, ((V)"normal")).P(KG.k105_line_u2dheight, ((V)"normal")));
#line 720 "platform"
parts_1530 = R.Call(__splitTop_148, V.Undef, v_1528, ((V)" "));
#line 720 "platform"
i_1531 = ((V)0);
#line 721 "platform"
{
for (; R.Lt(i_1531, R.Get(parts_1530, KG.k_length)); R.PostInc(ref i_1531, 1))
{
V t_1532 = default;
#line 721 "platform"
t_1532 = R.CallM(R.GetI(parts_1530, i_1531), KG.k_toLowerCase);
#line 721 "platform"
if ((R.SEq(t_1532, ((V)"italic")) || R.SEq(t_1532, ((V)"oblique"))))
{
#line 721 "platform"
R.Set(o_1529, KG.k102_font_u2dstyle, t_1532);
}
else
{
#line 721 "platform"
if ((((R.SEq(t_1532, ((V)"bold")) || R.SEq(t_1532, ((V)"bolder"))) || R.SEq(t_1532, ((V)"lighter"))) || R.T(R.CallM(((V)R.Re("^[1-9]00$", "")), KG.k_test, t_1532))))
{
#line 721 "platform"
R.Set(o_1529, KG.k103_font_u2dweight, t_1532);
}
else
{
#line 721 "platform"
if (R.SEq(t_1532, ((V)"normal")))
{
}
else
{
#line 721 "platform"
if (R.SEq(t_1532, ((V)"small-caps")))
{
#line 721 "platform"
R.Set(o_1529, KG.k104_font_u2dvariant, t_1532);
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
if (R.Lt(i_1531, R.Get(parts_1530, KG.k_length)))
{
V sz_1533 = default;
V sl_1534 = default;
#line 722 "platform"
sz_1533 = R.GetI(parts_1530, i_1531);
#line 722 "platform"
sl_1534 = R.CallM(sz_1533, KG.k_indexOf, ((V)"/"));
#line 722 "platform"
if (R.Ge(sl_1534, ((V)0)))
{
#line 722 "platform"
R.Set(o_1529, KG.k105_line_u2dheight, R.CallM(sz_1533, KG.k_slice, R.Add(sl_1534, ((V)1))));
#line 722 "platform"
sz_1533 = R.CallM(sz_1533, KG.k_slice, ((V)0), sl_1534);
}
else
{
#line 722 "platform"
if (R.SEq(R.GetI(parts_1530, R.Add(i_1531, ((V)1))), ((V)"/")))
{
#line 722 "platform"
R.Set(o_1529, KG.k105_line_u2dheight, R.GetI(parts_1530, R.Add(i_1531, ((V)2))));
#line 722 "platform"
i_1531 = R.Add(i_1531, ((V)2));
}
else
{
#line 722 "platform"
if ((R.T(R.GetI(parts_1530, R.Add(i_1531, ((V)1)))) && R.SEq(R.GetI(R.GetI(parts_1530, R.Add(i_1531, ((V)1))), ((V)0)), ((V)"/"))))
{
#line 722 "platform"
R.Set(o_1529, KG.k105_line_u2dheight, R.CallM(R.GetI(parts_1530, R.Add(i_1531, ((V)1))), KG.k_slice, ((V)1)));
#line 722 "platform"
R.PostInc(ref i_1531, 1);
}
}
}
#line 722 "platform"
R.Set(o_1529, KG.k106_font_u2dsize, sz_1533);
#line 722 "platform"
R.Set(o_1529, KG.k107_font_u2dfamily, (R.T(_t3702 = R.CallM(R.CallM(parts_1530, KG.k_slice, R.Add(i_1531, ((V)1))), KG.k_join, ((V)" "))) ? _t3702 : ((V)"sans-serif")));
}
#line 723 "platform"
return R.CallM(GL.c_Object.Get(), KG.k_entries, o_1529);
return V.Undef;
}));
#line 724 "platform"
__shorthandGet_158 = R.Ctor(R.Fn("__shorthandGet", 2, (V th3703, V map_1535, V n_1536) => {
V _t3709 = default, _t3710 = default;
V g_1537 = default;
#line 725 "platform"
g_1537 = ((V)R.Fn("g", 1, (V _ath3704, V k_1538) => {
V o_1539 = default;
#line 725 "platform"
o_1539 = R.CallM(map_1535, KG.k_get, k_1538);
#line 725 "platform"
return (R.T(o_1539) ? R.Get(o_1539, KG.k_v) : V.Null);
return V.Undef;
}));
#line 726 "platform"
if ((R.SEq(n_1536, ((V)"margin")) || R.SEq(n_1536, ((V)"padding"))))
{
V a_1540 = default;
#line 726 "platform"
a_1540 = R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 1, (V _ath3705, V s_1541) => {
return R.Call(g_1537, V.Undef, R.Add(R.Add(n_1536, ((V)"-")), s_1541));
})));
#line 726 "platform"
if (R.T(R.CallM(a_1540, KG.k_some, ((V)R.Fn("", 1, (V _ath3706, V x_1542) => {
return V.Bool((x_1542).IsNull);
})))))
{
#line 726 "platform"
return ((V)"");
}
#line 726 "platform"
return (((R.SEq(R.GetI(a_1540, ((V)0)), R.GetI(a_1540, ((V)1))) && R.SEq(R.GetI(a_1540, ((V)1)), R.GetI(a_1540, ((V)2)))) && R.SEq(R.GetI(a_1540, ((V)2)), R.GetI(a_1540, ((V)3)))) ? R.GetI(a_1540, ((V)0)) : R.CallM(a_1540, KG.k_join, ((V)" ")));
}
#line 727 "platform"
if (R.SEq(n_1536, ((V)"inset")))
{
V a_1543 = default;
#line 727 "platform"
a_1543 = R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 1, (V _ath3707, V s_1544) => {
return R.Call(g_1537, V.Undef, s_1544);
})));
#line 727 "platform"
if (R.T(R.CallM(a_1543, KG.k_some, ((V)R.Fn("", 1, (V _ath3708, V x_1545) => {
return V.Bool((x_1545).IsNull);
})))))
{
#line 727 "platform"
return ((V)"");
}
#line 727 "platform"
return (((R.SEq(R.GetI(a_1543, ((V)0)), R.GetI(a_1543, ((V)1))) && R.SEq(R.GetI(a_1543, ((V)1)), R.GetI(a_1543, ((V)2)))) && R.SEq(R.GetI(a_1543, ((V)2)), R.GetI(a_1543, ((V)3)))) ? R.GetI(a_1543, ((V)0)) : R.CallM(a_1543, KG.k_join, ((V)" ")));
}
#line 728 "platform"
if (R.SEq(n_1536, ((V)"background")))
{
V c_1546 = default;
V i_1547 = default;
#line 728 "platform"
c_1546 = R.Call(g_1537, V.Undef, ((V)"background-color"));
i_1547 = R.Call(g_1537, V.Undef, ((V)"background-image"));
#line 728 "platform"
if (((c_1546).IsNull && (i_1547).IsNull))
{
#line 728 "platform"
return ((V)"");
}
#line 728 "platform"
return R.Add(((R.T(i_1547) && R.SNe(i_1547, ((V)"none"))) ? R.Add(i_1547, ((V)" ")) : ((V)"")), (R.T(_t3709 = c_1546) ? _t3709 : ((V)"")));
}
#line 729 "platform"
if (R.SEq(n_1536, ((V)"flex")))
{
V a_1548 = default;
V b_1549 = default;
V c_1550 = default;
#line 729 "platform"
a_1548 = R.Call(g_1537, V.Undef, ((V)"flex-grow"));
b_1549 = R.Call(g_1537, V.Undef, ((V)"flex-shrink"));
c_1550 = R.Call(g_1537, V.Undef, ((V)"flex-basis"));
#line 729 "platform"
if ((a_1548).IsNull)
{
#line 729 "platform"
return ((V)"");
}
#line 729 "platform"
return R.Add(R.Add(R.Add(R.Add(a_1548, ((V)" ")), b_1549), ((V)" ")), c_1550);
}
#line 730 "platform"
if (R.SEq(n_1536, ((V)"gap")))
{
V a_1551 = default;
V b_1552 = default;
#line 730 "platform"
a_1551 = R.Call(g_1537, V.Undef, ((V)"row-gap"));
b_1552 = R.Call(g_1537, V.Undef, ((V)"column-gap"));
#line 730 "platform"
if ((a_1551).IsNull)
{
#line 730 "platform"
return ((V)"");
}
#line 730 "platform"
return (R.SEq(a_1551, b_1552) ? a_1551 : R.Add(R.Add(a_1551, ((V)" ")), b_1552));
}
#line 731 "platform"
if (R.SEq(n_1536, ((V)"overflow")))
{
V a_1553 = default;
V b_1554 = default;
#line 731 "platform"
a_1553 = R.Call(g_1537, V.Undef, ((V)"overflow-x"));
b_1554 = R.Call(g_1537, V.Undef, ((V)"overflow-y"));
#line 731 "platform"
if ((a_1553).IsNull)
{
#line 731 "platform"
return ((V)"");
}
#line 731 "platform"
return (R.SEq(a_1553, b_1554) ? a_1553 : R.Add(R.Add(a_1553, ((V)" ")), b_1554));
}
#line 732 "platform"
if (R.SEq(n_1536, ((V)"border-radius")))
{
V a_1555 = default;
#line 732 "platform"
a_1555 = R.Call(g_1537, V.Undef, ((V)"border-top-left-radius"));
#line 732 "platform"
return (R.T(_t3710 = a_1555) ? _t3710 : ((V)""));
}
#line 733 "platform"
if (R.SEq(n_1536, ((V)"border")))
{
V w_1556 = default;
V s_1557 = default;
V c_1558 = default;
#line 733 "platform"
w_1556 = R.Call(g_1537, V.Undef, ((V)"border-top-width"));
s_1557 = R.Call(g_1537, V.Undef, ((V)"border-top-style"));
c_1558 = R.Call(g_1537, V.Undef, ((V)"border-top-color"));
#line 733 "platform"
if ((w_1556).IsNull)
{
#line 733 "platform"
return ((V)"");
}
#line 733 "platform"
return R.Add(R.Add(R.Add(R.Add(w_1556, ((V)" ")), s_1557), ((V)" ")), c_1558);
}
#line 734 "platform"
return ((V)"");
return V.Undef;
}));
#line 736 "platform"
__parseSheet_159 = R.Ctor(R.Fn("__parseSheet", 2, (V th3711, V text_1559, V origin_1560) => {
V out_1561 = default;
V i_1562 = default;
V n_1563 = default;
V block_1564 = default;
V parseRules_1565 = default;
#line 737 "platform"
block_1564 = R.Ctor(R.Fn("block", 1, (V th3712, V start_1566) => {
V d_1567 = default;
V q_1568 = default;
#line 737 "platform"
d_1567 = ((V)0);
q_1568 = V.Null;
#line 737 "platform"
{
V j_1569 = default;
j_1569 = start_1566;
for (; R.Lt(j_1569, n_1563); R.PostInc(ref j_1569, 1))
{
V c_1570 = default;
#line 737 "platform"
c_1570 = R.GetI(text_1559, j_1569);
#line 737 "platform"
if (R.T(q_1568))
{
#line 737 "platform"
if ((R.SEq(c_1570, q_1568) && R.SNe(R.GetI(text_1559, R.Sub(j_1569, ((V)1))), ((V)"\\"))))
{
#line 737 "platform"
q_1568 = V.Null;
}
#line 737 "platform"
continue;
}
#line 737 "platform"
if ((R.SEq(c_1570, ((V)"\"")) || R.SEq(c_1570, ((V)"'"))))
{
#line 737 "platform"
q_1568 = c_1570;
#line 737 "platform"
continue;
}
#line 737 "platform"
if (R.SEq(c_1570, ((V)"{")))
{
#line 737 "platform"
R.PostInc(ref d_1567, 1);
}
else
{
#line 737 "platform"
if (R.SEq(c_1570, ((V)"}")))
{
#line 737 "platform"
R.PostInc(ref d_1567, -1);
#line 737 "platform"
if (R.SEq(d_1567, ((V)0)))
{
#line 737 "platform"
return j_1569;
}
}
}
}
}
#line 737 "platform"
return n_1563;
return V.Undef;
}));
#line 738 "platform"
parseRules_1565 = R.Ctor(R.Fn("parseRules", 3, (V th3713, V t_1571, V media_1572, V arr_1573) => {
V _t3717 = default, _t3718 = default, _t3723 = default, _t3724 = default, _t3725 = default, _t3728 = default;
V k_1574 = default;
V L_1575 = default;
#line 738 "platform"
k_1574 = ((V)0);
#line 738 "platform"
L_1575 = R.Get(t_1571, KG.k_length);
#line 738 "platform"
while (R.Lt(k_1574, L_1575))
{
V ob_1576 = default;
V pre_1577 = default;
V d_1578 = default;
V j_1579 = default;
V q_1580 = default;
V body_1581 = default;
V sel_1582 = default;
V decls_1583 = default;
#line 738 "platform"
ob_1576 = R.CallM(t_1571, KG.k_indexOf, ((V)"{"), k_1574);
#line 738 "platform"
if (R.Lt(ob_1576, ((V)0)))
{
#line 738 "platform"
break;
}
#line 738 "platform"
pre_1577 = R.CallM(R.CallM(t_1571, KG.k_slice, k_1574, ob_1576), KG.k_trim);
#line 738 "platform"
d_1578 = ((V)0);
j_1579 = ob_1576;
q_1580 = V.Null;
#line 738 "platform"
{
for (; R.Lt(j_1579, L_1575); R.PostInc(ref j_1579, 1))
{
V c_1584 = default;
#line 738 "platform"
c_1584 = R.GetI(t_1571, j_1579);
#line 738 "platform"
if (R.T(q_1580))
{
#line 738 "platform"
if (R.SEq(c_1584, q_1580))
{
#line 738 "platform"
q_1580 = V.Null;
}
#line 738 "platform"
continue;
}
#line 738 "platform"
if ((R.SEq(c_1584, ((V)"\"")) || R.SEq(c_1584, ((V)"'"))))
{
#line 738 "platform"
q_1580 = c_1584;
#line 738 "platform"
continue;
}
#line 738 "platform"
if (R.SEq(c_1584, ((V)"{")))
{
#line 738 "platform"
R.PostInc(ref d_1578, 1);
}
else
{
#line 738 "platform"
if (R.SEq(c_1584, ((V)"}")))
{
#line 738 "platform"
R.PostInc(ref d_1578, -1);
#line 738 "platform"
if (R.SEq(d_1578, ((V)0)))
{
#line 738 "platform"
break;
}
}
}
}
}
#line 739 "platform"
body_1581 = R.CallM(t_1571, KG.k_slice, R.Add(ob_1576, ((V)1)), j_1579);
#line 739 "platform"
k_1574 = R.Add(j_1579, ((V)1));
#line 740 "platform"
if (R.T(R.CallM(pre_1577, KG.k_startsWith, ((V)"@media"))))
{
#line 740 "platform"
R.Call(parseRules_1565, V.Undef, body_1581, R.Add((R.T(media_1572) ? R.Add(media_1572, ((V)" and ")) : ((V)"")), R.CallM(R.CallM(pre_1577, KG.k_slice, ((V)6)), KG.k_trim)), arr_1573);
#line 740 "platform"
continue;
}
#line 741 "platform"
if (R.T(R.CallM(pre_1577, KG.k_startsWith, ((V)"@supports"))))
{
#line 741 "platform"
R.Call(parseRules_1565, V.Undef, body_1581, media_1572, arr_1573);
#line 741 "platform"
continue;
}
#line 742 "platform"
if (R.T(R.CallM(((V)R.Re("^@(-webkit-)?keyframes", "")), KG.k_test, pre_1577)))
{
V name_1585 = default;
V frames_1586 = default;
V kk_1587 = default;
#line 742 "platform"
name_1585 = R.CallM(R.CallM(pre_1577, KG.k_replace, ((V)R.Re("^@(-webkit-)?keyframes", "")), ((V)"")), KG.k_trim);
#line 742 "platform"
frames_1586 = ((V)R.Arr());
#line 742 "platform"
kk_1587 = ((V)0);
#line 742 "platform"
while (R.Lt(kk_1587, R.Get(body_1581, KG.k_length)))
{
V o2_1588 = default;
V c2_1589 = default;
V sel_1590 = default;
V decl_1591 = default;
V offs_1592 = default;
V ds_1593 = default;
#line 742 "platform"
o2_1588 = R.CallM(body_1581, KG.k_indexOf, ((V)"{"), kk_1587);
#line 742 "platform"
if (R.Lt(o2_1588, ((V)0)))
{
#line 742 "platform"
break;
}
#line 742 "platform"
c2_1589 = R.CallM(body_1581, KG.k_indexOf, ((V)"}"), o2_1588);
#line 742 "platform"
sel_1590 = R.CallM(R.CallM(body_1581, KG.k_slice, kk_1587, o2_1588), KG.k_trim);
#line 742 "platform"
decl_1591 = R.CallM(body_1581, KG.k_slice, R.Add(o2_1588, ((V)1)), c2_1589);
#line 742 "platform"
kk_1587 = R.Add(c2_1589, ((V)1));
#line 742 "platform"
offs_1592 = R.CallM(R.CallM(sel_1590, KG.k_split, ((V)",")), KG.k_map, ((V)R.Fn("", 1, (V _ath3714, V s_1594) => {
#line 742 "platform"
s_1594 = R.CallM(s_1594, KG.k_trim);
#line 742 "platform"
return (R.SEq(s_1594, ((V)"from")) ? ((V)0) : (R.SEq(s_1594, ((V)"to")) ? ((V)1) : R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, s_1594), ((V)100))));
return V.Undef;
})));
#line 742 "platform"
ds_1593 = ((V)R.Arr());
#line 742 "platform"
{
foreach (V _it3715 in R.Iter(R.Call(__parseDecls_150, V.Undef, decl_1591)))
{
V p_1595 = default;
V v_1596 = default;
var _a3716 = R.ToArr(_it3715);
_t3717 = _a3716.At(0);
p_1595 = _t3717;
_t3718 = _a3716.At(1);
v_1596 = _t3718;
{
#line 742 "platform"
{
foreach (V _it3719 in R.Iter(R.Call(__expandShorthand_155, V.Undef, p_1595, v_1596)))
{
V e_1597 = default;
e_1597 = _it3719;
{
#line 742 "platform"
R.CallM(ds_1593, KG.k_push, e_1597);
}
}
}
}
}
}
#line 742 "platform"
R.CallM(frames_1586, KG.k_push, ((V)JsObject.New().P(KG.k_offs, offs_1592).P(KG.k_ds, ds_1593)));
}
#line 742 "platform"
R.SetI(R.Get(out_1561, KG.k_kf), name_1585, frames_1586);
#line 742 "platform"
continue;
}
#line 743 "platform"
if (R.T(R.CallM(pre_1577, KG.k_startsWith, ((V)"@"))))
{
#line 743 "platform"
continue;
}
#line 744 "platform"
sel_1582 = V.Undef;
#line 744 "platform"
try
{
#line 744 "platform"
sel_1582 = R.Call(__selCompile_132, V.Undef, pre_1577);
}
catch (Exception _ex3720)
{
V e_1598 = R.Caught(_ex3720);
#line 744 "platform"
continue;
}
#line 745 "platform"
decls_1583 = ((V)R.Arr());
#line 745 "platform"
{
foreach (V _it3721 in R.Iter(R.Call(__parseDecls_150, V.Undef, body_1581)))
{
V p_1599 = default;
V v_1600 = default;
V imp_1601 = default;
var _a3722 = R.ToArr(_it3721);
_t3723 = _a3722.At(0);
p_1599 = _t3723;
_t3724 = _a3722.At(1);
v_1600 = _t3724;
_t3725 = _a3722.At(2);
imp_1601 = _t3725;
{
#line 745 "platform"
{
foreach (V _it3726 in R.Iter(R.Call(__expandShorthand_155, V.Undef, p_1599, v_1600)))
{
V e_1602 = default;
e_1602 = _it3726;
{
#line 745 "platform"
R.CallM(decls_1583, KG.k_push, ((V)R.Arr(R.GetI(e_1602, ((V)0)), R.GetI(e_1602, ((V)1)), imp_1601)));
}
}
}
}
}
}
#line 746 "platform"
{
foreach (V _it3727 in R.Iter(sel_1582))
{
V seq_1603 = default;
seq_1603 = _it3727;
{
#line 746 "platform"
R.CallM(arr_1573, KG.k_push, ((V)JsObject.New().P(KG.k_seq, seq_1603).P(KG.k_spec, R.Call(__specificity_160, V.Undef, seq_1603)).P(KG.k_decls, decls_1583).P(KG.k_media, media_1572).P(KG.k_origin, origin_1560).P(KG.k_order, ((V)0)).P(KG.k_pe, (R.T(_t3728 = R.Get(R.Get(R.GetI(seq_1603, R.Sub(R.Get(seq_1603, KG.k_length), ((V)1))), KG.k_c), KG.k_pe)) ? _t3728 : V.Null))));
}
}
}
}
return V.Undef;
}));
#line 736 "platform"
out_1561 = ((V)JsObject.New().P(KG.k_rules, ((V)R.Arr())).P(KG.k_kf, ((V)JsObject.New())));
#line 736 "platform"
text_1559 = R.Call(__stripComments_149, V.Undef, text_1559);
#line 736 "platform"
i_1562 = ((V)0);
#line 736 "platform"
n_1563 = R.Get(text_1559, KG.k_length);
#line 737 "platform"
#line 738 "platform"
#line 747 "platform"
R.Call(parseRules_1565, V.Undef, text_1559, V.Null, R.Get(out_1561, KG.k_rules));
#line 747 "platform"
return out_1561;
return V.Undef;
}));
#line 748 "platform"
__specificity_160 = R.Ctor(R.Fn("__specificity", 1, (V th3729, V seq_1604) => {
V _t3731 = default, _t3734 = default, _t3735 = default;
V a_1605 = default;
V b_1606 = default;
V c_1607 = default;
#line 748 "platform"
a_1605 = ((V)0);
b_1606 = ((V)0);
c_1607 = ((V)0);
#line 748 "platform"
{
foreach (V _it3730 in R.Iter(seq_1604))
{
V cc_1608 = default;
_t3731 = R.Get(_it3730, KG.k_c);
cc_1608 = _t3731;
{
#line 748 "platform"
if (R.T(R.Get(cc_1608, KG.k_id)))
{
#line 748 "platform"
R.PostInc(ref a_1605, 1);
}
#line 748 "platform"
b_1606 = R.Add(b_1606, R.Add(R.Get(R.Get(cc_1608, KG.k_cls), KG.k_length), R.Get(R.Get(cc_1608, KG.k_attrs), KG.k_length)));
#line 748 "platform"
{
foreach (V _it3732 in R.Iter(R.Get(cc_1608, KG.k_pseudo)))
{
V p_1609 = default;
V arg_1610 = default;
var _a3733 = R.ToArr(_it3732);
_t3734 = _a3733.At(0);
p_1609 = _t3734;
_t3735 = _a3733.At(1);
arg_1610 = _t3735;
{
#line 748 "platform"
if (((R.SEq(p_1609, ((V)"not")) || R.SEq(p_1609, ((V)"is"))) || R.SEq(p_1609, ((V)"has"))))
{
V mx_1611 = default;
#line 748 "platform"
mx_1611 = ((V)0);
#line 748 "platform"
{
foreach (V _it3736 in R.Iter(arg_1610))
{
V s2_1612 = default;
s2_1612 = _it3736;
{
#line 748 "platform"
mx_1611 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_1611, R.Call(__specificity_160, V.Undef, s2_1612));
}
}
}
#line 748 "platform"
a_1605 = R.Add(a_1605, R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(mx_1611, ((V)10000))));
#line 748 "platform"
b_1606 = R.Add(b_1606, R.Mod(R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(mx_1611, ((V)100))), ((V)100)));
#line 748 "platform"
c_1607 = R.Add(c_1607, R.Mod(mx_1611, ((V)100)));
}
else
{
#line 748 "platform"
if (R.SNe(p_1609, ((V)"where")))
{
#line 748 "platform"
R.PostInc(ref b_1606, 1);
}
}
}
}
}
#line 748 "platform"
if (R.T(R.Get(cc_1608, KG.k_tag)))
{
#line 748 "platform"
R.PostInc(ref c_1607, 1);
}
#line 748 "platform"
if (R.T(R.Get(cc_1608, KG.k_pe)))
{
#line 748 "platform"
R.PostInc(ref c_1607, 1);
}
}
}
}
#line 748 "platform"
return R.Add(R.Add(R.Mul(a_1605, ((V)10000)), R.Mul(b_1606, ((V)100))), c_1607);
return V.Undef;
}));
#line 750 "platform"
__collectSheets_166 = R.Ctor(R.Fn("__collectSheets", 0, (V th3737) => {
V _t3743 = default, _t3744 = default, _t3745 = default;
V all_1613 = default;
V ord_1614 = default;
V idx_1615 = default;
#line 750 "platform"
if (!R.T(__uaSheet_162))
{
#line 750 "platform"
__uaSheet_162 = R.Call(__parseSheet_159, V.Undef, __UA_CSS_145, ((V)0));
}
#line 750 "platform"
all_1613 = ((V)R.ArrSpread(R.Sp(R.CallM(R.Get(__uaSheet_162, KG.k_rules), KG.k_map, ((V)R.Fn("", 1, (V _ath3738, V r_1616) => {
return r_1616;
}))))));
#line 750 "platform"
__keyframes_165 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), R.Get(__uaSheet_162, KG.k_kf));
#line 750 "platform"
ord_1614 = ((V)0);
#line 750 "platform"
{
foreach (V _it3739 in R.Iter(all_1613))
{
V r_1617 = default;
r_1617 = _it3739;
{
#line 750 "platform"
R.Set(r_1617, KG.k_order, R.PostInc(ref ord_1614, 1));
}
}
}
#line 751 "platform"
R.Call(__walk_98, V.Undef, document_384, ((V)R.Fn("", 1, (V _ath3740, V e_1618) => {
#line 751 "platform"
if (R.SEq(R.Get(e_1618, KG.k__tag), ((V)"style")))
{
#line 751 "platform"
if ((!R.T(R.Get(e_1618, KG.k__parsed)) || R.SNe(R.Get(e_1618, KG.k__parsedText), R.Get(e_1618, KG.k_textContent))))
{
#line 751 "platform"
R.Set(e_1618, KG.k__parsedText, R.Get(e_1618, KG.k_textContent));
#line 751 "platform"
R.Set(e_1618, KG.k__parsed, R.Call(__parseSheet_159, V.Undef, R.Get(e_1618, KG.k__parsedText), ((V)1)));
}
#line 751 "platform"
{
foreach (V _it3741 in R.Iter(R.Get(R.Get(e_1618, KG.k__parsed), KG.k_rules)))
{
V r_1619 = default;
r_1619 = _it3741;
{
#line 751 "platform"
R.Set(r_1619, KG.k_order, R.PostInc(ref ord_1614, 1));
#line 751 "platform"
R.CallM(all_1613, KG.k_push, r_1619);
}
}
}
#line 751 "platform"
R.CallM(GL.c_Object.Get(), KG.k_assign, __keyframes_165, R.Get(R.Get(e_1618, KG.k__parsed), KG.k_kf));
}
return V.Undef;
})));
#line 753 "platform"
idx_1615 = ((V)JsObject.New().P(KG.k_id, R.New(GL.c_Map.Get())).P(KG.k_cls, R.New(GL.c_Map.Get())).P(KG.k_tag, R.New(GL.c_Map.Get())).P(KG.k_any, ((V)R.Arr())));
#line 754 "platform"
{
foreach (V _it3742 in R.Iter(all_1613))
{
V r_1620 = default;
r_1620 = _it3742;
{
V c_1621 = default;
#line 754 "platform"
c_1621 = R.Get(R.GetI(R.Get(r_1620, KG.k_seq), R.Sub(R.Get(R.Get(r_1620, KG.k_seq), KG.k_length), ((V)1))), KG.k_c);
#line 754 "platform"
if (R.T(R.Get(c_1621, KG.k_id)))
{
V a_1622 = default;
#line 754 "platform"
a_1622 = (R.T(_t3743 = R.CallM(R.Get(idx_1615, KG.k_id), KG.k_get, R.Get(c_1621, KG.k_id))) ? _t3743 : ((V)R.Arr()));
#line 754 "platform"
R.CallM(a_1622, KG.k_push, r_1620);
#line 754 "platform"
R.CallM(R.Get(idx_1615, KG.k_id), KG.k_set, R.Get(c_1621, KG.k_id), a_1622);
}
else
{
#line 754 "platform"
if (R.T(R.Get(R.Get(c_1621, KG.k_cls), KG.k_length)))
{
V a_1623 = default;
#line 754 "platform"
a_1623 = (R.T(_t3744 = R.CallM(R.Get(idx_1615, KG.k_cls), KG.k_get, R.GetI(R.Get(c_1621, KG.k_cls), ((V)0)))) ? _t3744 : ((V)R.Arr()));
#line 754 "platform"
R.CallM(a_1623, KG.k_push, r_1620);
#line 754 "platform"
R.CallM(R.Get(idx_1615, KG.k_cls), KG.k_set, R.GetI(R.Get(c_1621, KG.k_cls), ((V)0)), a_1623);
}
else
{
#line 754 "platform"
if (R.T(R.Get(c_1621, KG.k_tag)))
{
V a_1624 = default;
#line 754 "platform"
a_1624 = (R.T(_t3745 = R.CallM(R.Get(idx_1615, KG.k_tag), KG.k_get, R.Get(c_1621, KG.k_tag))) ? _t3745 : ((V)R.Arr()));
#line 754 "platform"
R.CallM(a_1624, KG.k_push, r_1620);
#line 754 "platform"
R.CallM(R.Get(idx_1615, KG.k_tag), KG.k_set, R.Get(c_1621, KG.k_tag), a_1624);
}
else
{
#line 754 "platform"
R.CallM(R.Get(idx_1615, KG.k_any), KG.k_push, r_1620);
}
}
}
}
}
}
#line 755 "platform"
__ruleIdx_163 = idx_1615;
#line 755 "platform"
__cssDirty_144 = V.False;
#line 755 "platform"
__mediaCache_167 = R.New(GL.c_Map.Get());
return V.Undef;
}));
#line 757 "platform"
__mediaOk_168 = R.Ctor(R.Fn("__mediaOk", 1, (V th3746, V m_1625) => {
V r_1626 = default;
#line 757 "platform"
if (!R.T(m_1625))
{
#line 757 "platform"
return V.True;
}
#line 757 "platform"
r_1626 = R.CallM(__mediaCache_167, KG.k_get, m_1625);
#line 757 "platform"
if (!(r_1626).IsUndef)
{
#line 757 "platform"
return r_1626;
}
#line 757 "platform"
r_1626 = R.Call(__evalMedia_169, V.Undef, m_1625);
#line 757 "platform"
R.CallM(__mediaCache_167, KG.k_set, m_1625, r_1626);
#line 757 "platform"
return r_1626;
return V.Undef;
}));
#line 758 "platform"
__evalMedia_169 = R.Ctor(R.Fn("__evalMedia", 1, (V th3747, V m_1627) => {
#line 758 "platform"
return R.CallM(R.CallM(m_1627, KG.k_split, ((V)",")), KG.k_some, ((V)R.Fn("", 1, (V _ath3748, V q_1628) => {
V _t3751 = default, _t3752 = default, _t3753 = default, _t3754 = default, _t3755 = default, _t3756 = default, _t3757 = default, _t3758 = default, _t3759 = default, _t3761 = default, _t3762 = default, _t3763 = default, _t3764 = default, _t3766 = default, _t3767 = default, _t3768 = default;
V ok_1629 = default;
#line 758 "platform"
q_1628 = R.CallM(R.CallM(q_1628, KG.k_trim), KG.k_replace, ((V)R.Re("^only\\s+", "")), ((V)""));
#line 758 "platform"
ok_1629 = V.True;
#line 758 "platform"
{
foreach (V _it3749 in R.Iter(R.CallM(q_1628, KG.k_split, ((V)R.Re("\\s+and\\s+", "")))))
{
V part_1630 = default;
part_1630 = _it3749;
{
V p_1631 = default;
V mm_1632 = default;
V f_1633 = default;
V v_1634 = default;
V W_1635 = default;
V H_1636 = default;
V px_1637 = default;
#line 758 "platform"
p_1631 = R.CallM(part_1630, KG.k_trim);
#line 758 "platform"
if (((R.SEq(p_1631, ((V)"screen")) || R.SEq(p_1631, ((V)"all"))) || R.SEq(p_1631, ((V)""))))
{
#line 758 "platform"
continue;
}
#line 758 "platform"
if (R.SEq(p_1631, ((V)"print")))
{
#line 758 "platform"
ok_1629 = V.False;
#line 758 "platform"
continue;
}
#line 758 "platform"
mm_1632 = R.CallM(((V)R.Re("^\\(\\s*([a-z-]+)\\s*(?::\\s*([^)]+))?\\)$", "")), KG.k_exec, p_1631);
#line 758 "platform"
if (!R.T(mm_1632))
{
#line 758 "platform"
continue;
}
#line 758 "platform"
f_1633 = R.GetI(mm_1632, ((V)1));
v_1634 = (R.T(R.GetI(mm_1632, ((V)2))) ? R.CallM(R.GetI(mm_1632, ((V)2)), KG.k_trim) : V.Null);
#line 758 "platform"
W_1635 = R.Get(window_2, KG.k_innerWidth);
H_1636 = R.Get(window_2, KG.k_innerHeight);
#line 758 "platform"
px_1637 = ((V)R.Fn("px", 1, (V _ath3750, V x_1638) => {
return R.Call(__lenSimple_170, V.Undef, x_1638);
}));
#line 759 "platform"
if (R.SEq(f_1633, ((V)"max-width")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3751 = ok_1629) ? V.Bool(R.Le(W_1635, R.Call(px_1637, V.Undef, v_1634))) : _t3751);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"min-width")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3752 = ok_1629) ? V.Bool(R.Ge(W_1635, R.Call(px_1637, V.Undef, v_1634))) : _t3752);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"max-height")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3753 = ok_1629) ? V.Bool(R.Le(H_1636, R.Call(px_1637, V.Undef, v_1634))) : _t3753);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"min-height")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3754 = ok_1629) ? V.Bool(R.Ge(H_1636, R.Call(px_1637, V.Undef, v_1634))) : _t3754);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"orientation")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3755 = ok_1629) ? (R.SEq(v_1634, ((V)"landscape")) ? V.Bool(R.Ge(W_1635, H_1636)) : V.Bool(R.Gt(H_1636, W_1635))) : _t3755);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"hover")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3756 = ok_1629) ? V.Bool(R.SEq(v_1634, ((V)"none"))) : _t3756);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"pointer")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3757 = ok_1629) ? V.Bool(R.SEq(v_1634, ((V)"coarse"))) : _t3757);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"prefers-reduced-motion")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3758 = ok_1629) ? V.Bool(R.SEq(v_1634, ((V)"no-preference"))) : _t3758);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"min-aspect-ratio")))
{
V a_1639 = default;
V b_1640 = default;
#line 759 "platform"
_t3759 = R.CallM(R.CallM(v_1634, KG.k_split, ((V)"/")), KG.k_map, GL.c_Number.Get());
var _a3760 = R.ToArr(_t3759);
_t3761 = _a3760.At(0);
a_1639 = _t3761;
_t3762 = _a3760.At(1);
b_1640 = _t3762;
#line 759 "platform"
ok_1629 = (R.T(_t3763 = ok_1629) ? V.Bool(R.Ge(R.Div(W_1635, H_1636), R.Div(a_1639, b_1640))) : _t3763);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"max-aspect-ratio")))
{
V a_1641 = default;
V b_1642 = default;
#line 759 "platform"
_t3764 = R.CallM(R.CallM(v_1634, KG.k_split, ((V)"/")), KG.k_map, GL.c_Number.Get());
var _a3765 = R.ToArr(_t3764);
_t3766 = _a3765.At(0);
a_1641 = _t3766;
_t3767 = _a3765.At(1);
b_1642 = _t3767;
#line 759 "platform"
ok_1629 = (R.T(_t3768 = ok_1629) ? V.Bool(R.Le(R.Div(W_1635, H_1636), R.Div(a_1641, b_1642))) : _t3768);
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
return ok_1629;
return V.Undef;
})));
return V.Undef;
}));
#line 760 "platform"
__lenSimple_170 = R.Ctor(R.Fn("__lenSimple", 1, (V th3769, V v_1643) => {
V m_1644 = default;
#line 760 "platform"
m_1644 = R.CallM(((V)R.Re("^(-?[\\d.]+)(px|em|rem)?$", "")), KG.k_exec, R.CallM(v_1643, KG.k_trim));
#line 760 "platform"
if (!R.T(m_1644))
{
#line 760 "platform"
return ((V)0);
}
#line 760 "platform"
return R.Mul(R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(m_1644, ((V)1))), ((R.SEq(R.GetI(m_1644, ((V)2)), ((V)"em")) || R.SEq(R.GetI(m_1644, ((V)2)), ((V)"rem"))) ? ((V)16) : ((V)1)));
return V.Undef;
}));
#line 762 "platform"
__matchRules_171 = R.Ctor(R.Fn("__matchRules", 3, (V th3770, V e_1645, V out_1646, V outPE_1647) => {
V _t3773 = default;
V I_1648 = default;
V cand_1649 = default;
V id_1650 = default;
V cls_1651 = default;
V ta_1652 = default;
#line 762 "platform"
I_1648 = __ruleIdx_163;
#line 762 "platform"
cand_1649 = ((V)R.Arr());
#line 762 "platform"
id_1650 = R.CallM(R.Get(e_1645, KG.k__attrs), KG.k_get, ((V)"id"));
#line 762 "platform"
if (R.T(id_1650))
{
V a_1653 = default;
#line 762 "platform"
a_1653 = R.CallM(R.Get(I_1648, KG.k_id), KG.k_get, id_1650);
#line 762 "platform"
if (R.T(a_1653))
{
#line 762 "platform"
R.CallMA(cand_1649, KG.k_push, R.ArgsSpread(R.Sp(a_1653)));
}
}
#line 762 "platform"
cls_1651 = R.CallM(R.Get(e_1645, KG.k__attrs), KG.k_get, ((V)"class"));
#line 762 "platform"
if (R.T(cls_1651))
{
V seen_1654 = default;
#line 762 "platform"
seen_1654 = R.New(GL.c_Set.Get());
#line 762 "platform"
{
foreach (V _it3771 in R.Iter(R.CallM(R.CallM(cls_1651, KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")))))
{
V c_1655 = default;
c_1655 = _it3771;
{
V a_1656 = default;
#line 762 "platform"
if (R.T(R.CallM(seen_1654, KG.k_has, c_1655)))
{
#line 762 "platform"
continue;
}
#line 762 "platform"
R.CallM(seen_1654, KG.k_add, c_1655);
#line 762 "platform"
a_1656 = R.CallM(R.Get(I_1648, KG.k_cls), KG.k_get, c_1655);
#line 762 "platform"
if (R.T(a_1656))
{
#line 762 "platform"
R.CallMA(cand_1649, KG.k_push, R.ArgsSpread(R.Sp(a_1656)));
}
}
}
}
}
#line 762 "platform"
ta_1652 = R.CallM(R.Get(I_1648, KG.k_tag), KG.k_get, R.CallM(R.Get(e_1645, KG.k__tag), KG.k_toLowerCase));
#line 762 "platform"
if (R.T(ta_1652))
{
#line 762 "platform"
R.CallMA(cand_1649, KG.k_push, R.ArgsSpread(R.Sp(ta_1652)));
}
#line 762 "platform"
R.CallMA(cand_1649, KG.k_push, R.ArgsSpread(R.Sp(R.Get(I_1648, KG.k_any))));
#line 763 "platform"
{
foreach (V _it3772 in R.Iter(cand_1649))
{
V r_1657 = default;
r_1657 = _it3772;
{
#line 763 "platform"
if (!R.T(R.Call(__mediaOk_168, V.Undef, R.Get(r_1657, KG.k_media))))
{
#line 763 "platform"
continue;
}
#line 763 "platform"
if (R.T(R.Get(r_1657, KG.k_pe)))
{
#line 763 "platform"
if (R.T(R.Call(__selMatchSeqPE_172, V.Undef, R.Get(r_1657, KG.k_seq), e_1645)))
{
#line 763 "platform"
R.CallM((R.T(_t3773 = R.GetI(outPE_1647, R.Get(r_1657, KG.k_pe))) ? _t3773 : R.SetI(outPE_1647, R.Get(r_1657, KG.k_pe), ((V)R.Arr()))), KG.k_push, r_1657);
}
#line 763 "platform"
continue;
}
#line 763 "platform"
if (R.T(R.Call(__selMatchSeq_136, V.Undef, R.Get(r_1657, KG.k_seq), R.Sub(R.Get(R.Get(r_1657, KG.k_seq), KG.k_length), ((V)1)), e_1645, V.Null)))
{
#line 763 "platform"
R.CallM(out_1646, KG.k_push, r_1657);
}
}
}
}
return V.Undef;
}));
#line 764 "platform"
__selMatchSeqPE_172 = R.Ctor(R.Fn("__selMatchSeqPE", 2, (V th3774, V seq_1658, V e_1659) => {
V last_1660 = default;
V c_1661 = default;
V s2_1662 = default;
#line 764 "platform"
last_1660 = R.GetI(seq_1658, R.Sub(R.Get(seq_1658, KG.k_length), ((V)1)));
#line 764 "platform"
c_1661 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), R.Get(last_1660, KG.k_c), ((V)JsObject.New().P(KG.k_pe, V.Null)));
#line 764 "platform"
s2_1662 = R.CallM(R.CallM(seq_1658, KG.k_slice, ((V)0), ((V)(-1))), KG.k_concat, ((V)R.Arr(((V)JsObject.New().P(KG.k_c, c_1661).P(KG.k_comb, R.Get(last_1660, KG.k_comb))))));
#line 764 "platform"
return R.Call(__selMatchSeq_136, V.Undef, s2_1662, R.Sub(R.Get(s2_1662, KG.k_length), ((V)1)), e_1659, V.Null);
return V.Undef;
}));
#line 765 "platform"
__cascade_173 = R.Ctor(R.Fn("__cascade", 2, (V th3775, V rules_1663, V inline_1664) => {
V _t3782 = default, _t3783 = default, _t3784 = default, _t3787 = default, _t3788 = default, _t3791 = default, _t3792 = default;
V spec_1665 = default;
V imp_1666 = default;
#line 765 "platform"
R.CallM(rules_1663, KG.k_sort, ((V)R.Fn("", 2, (V _ath3776, V a_1667, V b_1668) => {
V _t3777 = default, _t3778 = default;
return (R.T(_t3777 = (R.T(_t3778 = R.Sub(R.Get(a_1667, KG.k_origin), R.Get(b_1668, KG.k_origin))) ? _t3778 : R.Sub(R.Get(a_1667, KG.k_spec), R.Get(b_1668, KG.k_spec)))) ? _t3777 : R.Sub(R.Get(a_1667, KG.k_order), R.Get(b_1668, KG.k_order)));
})));
#line 765 "platform"
spec_1665 = R.New(GL.c_Map.Get());
#line 765 "platform"
imp_1666 = R.New(GL.c_Map.Get());
#line 766 "platform"
{
foreach (V _it3779 in R.Iter(rules_1663))
{
V r_1669 = default;
r_1669 = _it3779;
{
#line 766 "platform"
{
foreach (V _it3780 in R.Iter(R.Get(r_1669, KG.k_decls)))
{
V p_1670 = default;
V v_1671 = default;
V i_1672 = default;
var _a3781 = R.ToArr(_it3780);
_t3782 = _a3781.At(0);
p_1670 = _t3782;
_t3783 = _a3781.At(1);
v_1671 = _t3783;
_t3784 = _a3781.At(2);
i_1672 = _t3784;
{
#line 766 "platform"
if (R.T(i_1672))
{
#line 766 "platform"
if (R.SEq(R.Get(r_1669, KG.k_origin), ((V)0)))
{
#line 766 "platform"
continue;
}
#line 766 "platform"
R.CallM(imp_1666, KG.k_set, p_1670, v_1671);
}
else
{
#line 766 "platform"
R.CallM(spec_1665, KG.k_set, p_1670, v_1671);
}
}
}
}
}
}
}
#line 767 "platform"
if (R.T(inline_1664))
{
#line 767 "platform"
{
foreach (V _it3785 in R.Iter(inline_1664))
{
V p_1673 = default;
V o_1674 = default;
var _a3786 = R.ToArr(_it3785);
_t3787 = _a3786.At(0);
p_1673 = _t3787;
_t3788 = _a3786.At(1);
o_1674 = _t3788;
{
#line 767 "platform"
if (R.T(R.Get(o_1674, KG.k_i)))
{
#line 767 "platform"
R.CallM(imp_1666, KG.k_set, p_1673, R.Get(o_1674, KG.k_v));
}
else
{
#line 767 "platform"
if (!R.T(R.CallM(imp_1666, KG.k_has, p_1673)))
{
#line 767 "platform"
R.CallM(spec_1665, KG.k_set, p_1673, R.Get(o_1674, KG.k_v));
}
}
}
}
}
}
#line 768 "platform"
{
foreach (V _it3789 in R.Iter(imp_1666))
{
V p_1675 = default;
V v_1676 = default;
var _a3790 = R.ToArr(_it3789);
_t3791 = _a3790.At(0);
p_1675 = _t3791;
_t3792 = _a3790.At(1);
v_1676 = _t3792;
{
#line 768 "platform"
R.CallM(spec_1665, KG.k_set, p_1675, v_1676);
}
}
}
#line 768 "platform"
return spec_1665;
return V.Undef;
}));
#line 770 "platform"
__computeAll_174 = R.Ctor(R.Fn("__computeAll", 0, (V th3793) => {
V root_1677 = default;
#line 770 "platform"
if ((R.T(__cssDirty_144) || !R.T(__ruleIdx_163)))
{
#line 770 "platform"
R.Call(__collectSheets_166, V.Undef);
}
#line 770 "platform"
root_1677 = R.Get(document_384, KG.k_documentElement);
#line 770 "platform"
if (!R.T(root_1677))
{
#line 770 "platform"
return V.Undef;
}
#line 770 "platform"
R.Call(__computeEl_175, V.Undef, root_1677, V.Null, V.False);
return V.Undef;
}));
#line 771 "platform"
__computeEl_175 = R.Ctor(R.Fn("__computeEl", 3, (V th3794, V e_1678, V pcs_1679, V parentNone_1680) => {
V _t3798 = default, _t3799 = default, _t3800 = default;
V rules_1681 = default;
V pe_1682 = default;
V inl_1683 = default;
V spec_1684 = default;
V cs_1685 = default;
V none_1686 = default;
#line 771 "platform"
rules_1681 = ((V)R.Arr());
#line 771 "platform"
pe_1682 = ((V)JsObject.New());
#line 771 "platform"
R.Call(__matchRules_171, V.Undef, e_1678, rules_1681, pe_1682);
#line 771 "platform"
inl_1683 = (R.T(R.Get(e_1678, KG.k__st)) ? R.Get(R.Get(e_1678, KG.k__st), KG.k__p) : (R.T(R.CallM(R.Get(e_1678, KG.k__attrs), KG.k_has, ((V)"style"))) ? R.Call(__inlineMap_177, V.Undef, e_1678) : V.Null));
#line 772 "platform"
spec_1684 = R.Call(__cascade_173, V.Undef, rules_1681, inl_1683);
#line 772 "platform"
cs_1685 = R.Call(__resolve_178, V.Undef, spec_1684, pcs_1679, e_1678);
#line 773 "platform"
R.Set(e_1678, KG.k__cs, cs_1685);
#line 773 "platform"
R.Set(e_1678, KG.k__pe, V.Null);
#line 773 "platform"
R.Set(e_1678, KG.k__peAbs, V.Null);
#line 774 "platform"
if ((R.SNe(R.Get(cs_1685, KG.k_display), ((V)"none")) && !R.T(parentNone_1680)))
{
#line 774 "platform"
{
foreach (V _it3795 in R.Iter(((V)R.Arr(((V)"before"), ((V)"after")))))
{
V k_1687 = default;
k_1687 = _it3795;
{
#line 774 "platform"
if (R.T(R.GetI(pe_1682, k_1687)))
{
V ps_1688 = default;
#line 774 "platform"
ps_1688 = R.Call(__resolve_178, V.Undef, R.Call(__cascade_173, V.Undef, R.GetI(pe_1682, k_1687), V.Null), cs_1685, e_1678);
#line 774 "platform"
if ((((R.T(R.Get(ps_1688, KG.k_content)) && R.SNe(R.Get(ps_1688, KG.k_content), ((V)"none"))) && R.SNe(R.Get(ps_1688, KG.k_content), ((V)"normal"))) && R.SNe(R.Get(ps_1688, KG.k_display), ((V)"none"))))
{
#line 774 "platform"
if ((R.SEq(R.Get(ps_1688, KG.k_position), ((V)"absolute")) || R.SEq(R.Get(ps_1688, KG.k_position), ((V)"fixed"))))
{
V old_1689 = default;
V t_1690 = default;
V pe_1691 = default;
#line 774 "platform"
old_1689 = R.GetI(e_1678, R.Add(((V)"_pp"), k_1687));
#line 774 "platform"
t_1690 = R.Call(__peContent_231, V.Undef, ps_1688);
#line 774 "platform"
pe_1691 = old_1689;
#line 774 "platform"
if (!R.T(pe_1691))
{
#line 774 "platform"
pe_1691 = ((V)JsObject.New().P(KG.k_nodeType, ((V)1)).P(KG.k__tag, ((V)"span")).P(KG.k__pseudo, V.True).P(KG.k__attrs, R.New(GL.c_Map.Get())).P(KG.k_children, ((V)R.Arr())).P(KG.k_parentNode, e_1678).P(KG.k_isConnected, V.True).P(KG.k_hasAttribute, R.Fn("hasAttribute", 0, (V _ath3796) => {
return V.False;
})).P(KG.k_getAttribute, R.Fn("getAttribute", 0, (V _ath3797) => {
return V.Null;
})).P(KG.k_childNodes, ((V)R.Arr(((V)JsObject.New().P(KG.k_nodeType, ((V)3)).P(KG.k__d, t_1690).P(KG.k_parentNode, V.Null))))));
#line 774 "platform"
R.Set(R.GetI(R.Get(pe_1691, KG.k_childNodes), ((V)0)), KG.k_parentNode, pe_1691);
#line 774 "platform"
R.SetI(e_1678, R.Add(((V)"_pp"), k_1687), pe_1691);
}
#line 774 "platform"
R.Set(R.GetI(R.Get(pe_1691, KG.k_childNodes), ((V)0)), KG.k__d, t_1690);
#line 774 "platform"
R.Set(pe_1691, KG.k__cs, ps_1688);
#line 774 "platform"
R.Set(pe_1691, KG.k__pe, V.Null);
#line 774 "platform"
R.CallM((R.T(_t3798 = R.Get(e_1678, KG.k__peAbs)) ? _t3798 : R.Set(e_1678, KG.k__peAbs, ((V)R.Arr()))), KG.k_push, pe_1691);
}
else
{
#line 774 "platform"
R.SetI((R.T(_t3799 = R.Get(e_1678, KG.k__pe)) ? _t3799 : R.Set(e_1678, KG.k__pe, ((V)JsObject.New()))), k_1687, ps_1688);
}
}
}
}
}
}
}
#line 775 "platform"
none_1686 = (R.T(_t3800 = parentNone_1680) ? _t3800 : V.Bool(R.SEq(R.Get(cs_1685, KG.k_display), ((V)"none"))));
#line 776 "platform"
{
foreach (V _it3801 in R.Iter(R.Get(e_1678, KG.k_childNodes)))
{
V c_1692 = default;
c_1692 = _it3801;
{
#line 776 "platform"
if (R.SEq(R.Get(c_1692, KG.k_nodeType), ((V)1)))
{
#line 776 "platform"
if (R.T(none_1686))
{
#line 776 "platform"
R.Set(c_1692, KG.k__cs, ((R.T(R.Get(c_1692, KG.k__cs)) && R.T(R.Get(R.Get(c_1692, KG.k__cs), KG.k___none))) ? R.Get(c_1692, KG.k__cs) : ((V)JsObject.New().P(KG.k_display, ((V)"none")).P(KG.k___none, V.True))));
#line 776 "platform"
R.Set(c_1692, KG.k__box, V.Null);
#line 776 "platform"
R.Call(__clearBoxes_176, V.Undef, c_1692);
#line 776 "platform"
continue;
}
#line 776 "platform"
R.Call(__computeEl_175, V.Undef, c_1692, cs_1685, none_1686);
}
}
}
}
return V.Undef;
}));
#line 777 "platform"
__clearBoxes_176 = R.Ctor(R.Fn("__clearBoxes", 1, (V th3802, V e_1693) => {
#line 777 "platform"
{
foreach (V _it3803 in R.Iter(R.Get(e_1693, KG.k_childNodes)))
{
V c_1694 = default;
c_1694 = _it3803;
{
#line 777 "platform"
if (R.SEq(R.Get(c_1694, KG.k_nodeType), ((V)1)))
{
#line 777 "platform"
R.Set(c_1694, KG.k__box, V.Null);
#line 777 "platform"
if (R.T(R.Get(R.Get(c_1694, KG.k_childNodes), KG.k_length)))
{
#line 777 "platform"
R.Call(__clearBoxes_176, V.Undef, c_1694);
}
}
}
}
}
return V.Undef;
}));
#line 778 "platform"
__inlineMap_177 = R.Ctor(R.Fn("__inlineMap", 1, (V th3804, V e_1695) => {
V m_1696 = default;
#line 778 "platform"
m_1696 = R.New(GL.c_Map.Get());
#line 778 "platform"
{
foreach (V _it3805 in R.Iter(R.Call(__parseDecls_150, V.Undef, R.CallM(R.Get(e_1695, KG.k__attrs), KG.k_get, ((V)"style")))))
{
V d_1697 = default;
d_1697 = _it3805;
{
#line 778 "platform"
{
foreach (V _it3806 in R.Iter(R.Call(__expandShorthand_155, V.Undef, R.GetI(d_1697, ((V)0)), R.GetI(d_1697, ((V)1)))))
{
V x_1698 = default;
x_1698 = _it3806;
{
#line 778 "platform"
R.CallM(m_1696, KG.k_set, R.GetI(x_1698, ((V)0)), ((V)JsObject.New().P(KG.k_v, R.GetI(x_1698, ((V)1))).P(KG.k_i, R.GetI(d_1697, ((V)2)))));
}
}
}
}
}
}
#line 778 "platform"
return m_1696;
return V.Undef;
}));
#line 779 "platform"
__resolve_178 = R.Ctor(R.Fn("__resolve", 3, (V th3807, V spec_1699, V pcs_1700, V e_1701) => {
V _t3811 = default, _t3812 = default, _t3816 = default, _t3817 = default, _t3821 = default, _t3822 = default;
V cs_1702 = default;
V sub_1703 = default;
V longs_1704 = default;
V pfs_1705 = default;
#line 779 "platform"
cs_1702 = R.CallM(GL.c_Object.Get(), KG.k_create, V.Null);
#line 781 "platform"
if (R.T(pcs_1700))
{
#line 781 "platform"
{
foreach (V _it3808 in R.ForIn(pcs_1700))
{
V k_1706 = default;
k_1706 = _it3808;
{
#line 781 "platform"
if (R.T(R.CallM(k_1706, KG.k_startsWith, ((V)"--"))))
{
#line 781 "platform"
R.SetI(cs_1702, k_1706, R.GetI(pcs_1700, k_1706));
}
}
}
}
}
#line 782 "platform"
{
foreach (V _it3809 in R.Iter(spec_1699))
{
V p_1707 = default;
V v_1708 = default;
var _a3810 = R.ToArr(_it3809);
_t3811 = _a3810.At(0);
p_1707 = _t3811;
_t3812 = _a3810.At(1);
v_1708 = _t3812;
{
#line 782 "platform"
if (R.T(R.CallM(p_1707, KG.k_startsWith, ((V)"--"))))
{
#line 782 "platform"
R.SetI(cs_1702, p_1707, v_1708);
}
}
}
}
#line 783 "platform"
sub_1703 = ((V)R.Fn("sub", 1, (V _ath3813, V v_1709) => {
return (R.Ge(R.CallM(v_1709, KG.k_indexOf, ((V)"var(")), ((V)0)) ? R.Call(__subVar_179, V.Undef, v_1709, cs_1702) : v_1709);
}));
#line 785 "platform"
longs_1704 = R.New(GL.c_Map.Get());
#line 785 "platform"
{
foreach (V _it3814 in R.Iter(spec_1699))
{
V p_1710 = default;
V v_1711 = default;
var _a3815 = R.ToArr(_it3814);
_t3816 = _a3815.At(0);
p_1710 = _t3816;
_t3817 = _a3815.At(1);
v_1711 = _t3817;
{
#line 785 "platform"
if (R.T(R.CallM(p_1710, KG.k_startsWith, ((V)"--"))))
{
#line 785 "platform"
continue;
}
#line 785 "platform"
if ((R.T(R.CallM(__SHORTHANDS_156, KG.k_has, p_1710)) && R.Ge(R.CallM(v_1711, KG.k_indexOf, ((V)"var(")), ((V)0))))
{
#line 785 "platform"
{
foreach (V _it3818 in R.Iter(R.Call(__expandShorthand_155, V.Undef, p_1710, R.Call(sub_1703, V.Undef, v_1711))))
{
V x_1712 = default;
x_1712 = _it3818;
{
#line 785 "platform"
R.CallM(longs_1704, KG.k_set, R.GetI(x_1712, ((V)0)), R.GetI(x_1712, ((V)1)));
}
}
}
}
else
{
#line 785 "platform"
R.CallM(longs_1704, KG.k_set, p_1710, v_1711);
}
}
}
}
#line 786 "platform"
{
foreach (V _it3819 in R.Iter(longs_1704))
{
V p_1713 = default;
V v0_1714 = default;
var _a3820 = R.ToArr(_it3819);
_t3821 = _a3820.At(0);
p_1713 = _t3821;
_t3822 = _a3820.At(1);
v0_1714 = _t3822;
{
V v_1715 = default;
#line 786 "platform"
v_1715 = R.Call(sub_1703, V.Undef, v0_1714);
#line 786 "platform"
if (R.SEq(v_1715, ((V)"inherit")))
{
#line 786 "platform"
R.SetI(cs_1702, p_1713, (R.T(pcs_1700) ? (!(R.GetI(pcs_1700, p_1713)).IsUndef ? R.GetI(pcs_1700, p_1713) : R.GetI(__INITIAL_147, p_1713)) : R.GetI(__INITIAL_147, p_1713)));
#line 786 "platform"
continue;
}
#line 786 "platform"
if (R.SEq(v_1715, ((V)"initial")))
{
#line 786 "platform"
R.SetI(cs_1702, p_1713, R.GetI(__INITIAL_147, p_1713));
#line 786 "platform"
continue;
}
#line 786 "platform"
if ((R.SEq(v_1715, ((V)"unset")) || R.SEq(v_1715, ((V)"revert"))))
{
#line 786 "platform"
if ((R.T(R.CallM(__INHERITED_146, KG.k_has, p_1713)) && R.T(pcs_1700)))
{
#line 786 "platform"
R.SetI(cs_1702, p_1713, R.GetI(pcs_1700, p_1713));
}
else
{
#line 786 "platform"
R.SetI(cs_1702, p_1713, R.GetI(__INITIAL_147, p_1713));
}
#line 786 "platform"
continue;
}
#line 786 "platform"
R.SetI(cs_1702, p_1713, v_1715);
}
}
}
#line 787 "platform"
{
foreach (V _it3823 in R.Iter(__INHERITED_146))
{
V p_1716 = default;
p_1716 = _it3823;
{
#line 787 "platform"
if ((((R.GetI(cs_1702, p_1716)).IsUndef && R.T(pcs_1700)) && !(R.GetI(pcs_1700, p_1716)).IsUndef))
{
#line 787 "platform"
R.SetI(cs_1702, p_1716, R.GetI(pcs_1700, p_1716));
}
}
}
}
#line 788 "platform"
{
foreach (V _it3824 in R.ForIn(__INITIAL_147))
{
V p_1717 = default;
p_1717 = _it3824;
{
#line 788 "platform"
if ((R.GetI(cs_1702, p_1717)).IsUndef)
{
#line 788 "platform"
R.SetI(cs_1702, p_1717, R.GetI(__INITIAL_147, p_1717));
}
}
}
}
#line 790 "platform"
pfs_1705 = (R.T(pcs_1700) ? R.Get(pcs_1700, KG.k___fs) : ((V)16));
#line 790 "platform"
R.Set(cs_1702, KG.k___fs, R.Call(__fontSizePx_180, V.Undef, R.Get(cs_1702, KG.k106_font_u2dsize), pfs_1705));
#line 792 "platform"
if (R.T(R.CallM(((V)R.Re("currentcolor", "i")), KG.k_test, R.Get(cs_1702, KG.k_color))))
{
#line 792 "platform"
R.Set(cs_1702, KG.k_color, (R.T(pcs_1700) ? R.Get(pcs_1700, KG.k_color) : ((V)"#000")));
}
#line 793 "platform"
R.Set(cs_1702, KG.k_display, R.CallM(R.Get(cs_1702, KG.k_display), KG.k_trim));
#line 793 "platform"
R.Set(cs_1702, KG.k_position, R.CallM(R.Get(cs_1702, KG.k_position), KG.k_trim));
#line 795 "platform"
R.Set(cs_1702, KG.k_overflowX, R.Get(cs_1702, KG.k148_overflow_u2dx));
#line 795 "platform"
R.Set(cs_1702, KG.k_overflowY, R.Get(cs_1702, KG.k150_overflow_u2dy));
#line 796 "platform"
return cs_1702;
return V.Undef;
}));
#line 797 "platform"
__subVar_179 = R.Ctor(R.Fn("__subVar", 3, (V th3825, V v_1718, V cs_1719, V depth_1720) => {
V _t3826 = default;
#line 797 "platform"
depth_1720 = (R.T(_t3826 = depth_1720) ? _t3826 : ((V)0));
#line 797 "platform"
if (R.Gt(depth_1720, ((V)8)))
{
#line 797 "platform"
return v_1718;
}
#line 797 "platform"
return R.CallM(v_1718, KG.k_replace, ((V)R.Re("var\\(\\s*(--[A-Za-z0-9_-]+)\\s*(?:,\\s*((?:[^()]|\\([^()]*\\))*))?\\)", "g")), ((V)R.Fn("", 3, (V _ath3827, V m_1721, V n_1722, V fb_1723) => {
V x_1724 = default;
#line 797 "platform"
x_1724 = R.GetI(cs_1719, n_1722);
#line 797 "platform"
if (!(x_1724).IsUndef)
{
#line 797 "platform"
return R.Call(__subVar_179, V.Undef, x_1724, cs_1719, R.Add(depth_1720, ((V)1)));
}
#line 797 "platform"
return (!(fb_1723).IsUndef ? R.Call(__subVar_179, V.Undef, R.CallM(fb_1723, KG.k_trim), cs_1719, R.Add(depth_1720, ((V)1))) : ((V)""));
return V.Undef;
})));
return V.Undef;
}));
#line 798 "platform"
__fontSizePx_180 = R.Ctor(R.Fn("__fontSizePx", 2, (V th3828, V v_1725, V pfs_1726) => {
V K_1727 = default;
V r_1728 = default;
#line 798 "platform"
v_1725 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, v_1725), KG.k_trim);
#line 798 "platform"
K_1727 = ((V)JsObject.New().P(KG.k151_xx_u2dsmall, ((V)9)).P(KG.k152_x_u2dsmall, ((V)10)).P(KG.k_small, ((V)13)).P(KG.k_medium, ((V)16)).P(KG.k_large, ((V)18)).P(KG.k156_x_u2dlarge, ((V)24)).P(KG.k157_xx_u2dlarge, ((V)32)).P(KG.k158_xxx_u2dlarge, ((V)48)));
#line 798 "platform"
if (R.T(R.GetI(K_1727, v_1725)))
{
#line 798 "platform"
return R.GetI(K_1727, v_1725);
}
#line 798 "platform"
if (R.SEq(v_1725, ((V)"smaller")))
{
#line 798 "platform"
return R.Div(pfs_1726, ((V)(1.2D)));
}
#line 798 "platform"
if (R.SEq(v_1725, ((V)"larger")))
{
#line 798 "platform"
return R.Mul(pfs_1726, ((V)(1.2D)));
}
#line 798 "platform"
r_1728 = R.Call(__lenEval_182, V.Undef, v_1725, ((V)JsObject.New().P(KG.k_pct, pfs_1726).P(KG.k_fs, pfs_1726).P(KG.k_em, pfs_1726)));
#line 798 "platform"
return ((r_1728).IsNullish ? pfs_1726 : r_1728);
return V.Undef;
}));
#line 801 "platform"
__lenEval_182 = R.Ctor(R.Fn("__lenEval", 2, (V th3829, V v_1729, V ctx_1730) => {
V ex_1731 = default;
#line 802 "platform"
if ((v_1729).IsNullish)
{
#line 802 "platform"
return V.Null;
}
#line 802 "platform"
if (R.SEq(((V)R.TypeOf(v_1729)), ((V)"number")))
{
#line 802 "platform"
return v_1729;
}
#line 802 "platform"
v_1729 = R.CallM(v_1729, KG.k_trim);
#line 802 "platform"
if ((((R.SEq(v_1729, ((V)"auto")) || R.SEq(v_1729, ((V)"none"))) || R.SEq(v_1729, ((V)"normal"))) || R.SEq(v_1729, ((V)""))))
{
#line 802 "platform"
return V.Null;
}
#line 803 "platform"
ex_1731 = R.CallM(__exprCache_181, KG.k_get, v_1729);
#line 803 "platform"
if ((ex_1731).IsUndef)
{
#line 803 "platform"
try
{
#line 803 "platform"
ex_1731 = R.Call(__parseExpr_183, V.Undef, v_1729);
}
catch (Exception _ex3830)
{
V e_1732 = R.Caught(_ex3830);
#line 803 "platform"
ex_1731 = V.Null;
}
#line 803 "platform"
R.CallM(__exprCache_181, KG.k_set, v_1729, ex_1731);
}
#line 803 "platform"
if (!R.T(ex_1731))
{
#line 803 "platform"
return V.Null;
}
#line 803 "platform"
return R.Call(__evalExpr_184, V.Undef, ex_1731, ctx_1730);
return V.Undef;
}));
#line 804 "platform"
__parseExpr_183 = R.Ctor(R.Fn("__parseExpr", 1, (V th3831, V s_1733) => {
V i_1734 = default;
V n_1735 = default;
V ws_1736 = default;
V prim_1737 = default;
V prod_1738 = default;
V sum_1739 = default;
V e_1740 = default;
#line 805 "platform"
ws_1736 = R.Ctor(R.Fn("ws", 0, (V th3832) => {
#line 805 "platform"
while ((R.Lt(i_1734, n_1735) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, R.GetI(s_1733, i_1734)))))
{
#line 805 "platform"
R.PostInc(ref i_1734, 1);
}
return V.Undef;
}));
#line 806 "platform"
prim_1737 = R.Ctor(R.Fn("prim", 0, (V th3833) => {
V _t3834 = default;
V fm_1741 = default;
V m_1742 = default;
#line 806 "platform"
R.Call(ws_1736, V.Undef);
#line 806 "platform"
if (R.SEq(R.GetI(s_1733, i_1734), ((V)"(")))
{
V e_1743 = default;
#line 806 "platform"
R.PostInc(ref i_1734, 1);
#line 806 "platform"
e_1743 = R.Call(sum_1739, V.Undef);
#line 806 "platform"
R.Call(ws_1736, V.Undef);
#line 806 "platform"
R.PostInc(ref i_1734, 1);
#line 806 "platform"
return e_1743;
}
#line 807 "platform"
fm_1741 = R.CallM(((V)R.Re("^(calc|min|max|clamp|env|-webkit-calc)\\(", "i")), KG.k_exec, R.CallM(s_1733, KG.k_slice, i_1734));
#line 807 "platform"
if (R.T(fm_1741))
{
V f_1744 = default;
V args_1745 = default;
#line 807 "platform"
i_1734 = R.Add(i_1734, R.Get(R.GetI(fm_1741, ((V)0)), KG.k_length));
#line 807 "platform"
f_1744 = R.CallM(R.CallM(R.GetI(fm_1741, ((V)1)), KG.k_toLowerCase), KG.k_replace, ((V)"-webkit-"), ((V)""));
#line 807 "platform"
if (R.SEq(f_1744, ((V)"env")))
{
V d_1746 = default;
V j_1747 = default;
V inner_1748 = default;
V parts_1749 = default;
V nm_1750 = default;
#line 807 "platform"
d_1746 = ((V)1);
j_1747 = i_1734;
#line 807 "platform"
while ((R.Lt(j_1747, n_1735) && R.T(d_1746)))
{
#line 807 "platform"
if (R.SEq(R.GetI(s_1733, j_1747), ((V)"(")))
{
#line 807 "platform"
R.PostInc(ref d_1746, 1);
}
else
{
#line 807 "platform"
if (R.SEq(R.GetI(s_1733, j_1747), ((V)")")))
{
#line 807 "platform"
R.PostInc(ref d_1746, -1);
}
}
#line 807 "platform"
R.PostInc(ref j_1747, 1);
}
#line 807 "platform"
inner_1748 = R.CallM(s_1733, KG.k_slice, i_1734, R.Sub(j_1747, ((V)1)));
#line 807 "platform"
i_1734 = j_1747;
#line 807 "platform"
parts_1749 = R.Call(__splitTop_148, V.Undef, inner_1748, ((V)","));
#line 807 "platform"
nm_1750 = R.CallM(R.GetI(parts_1749, ((V)0)), KG.k_trim);
#line 807 "platform"
return ((V)JsObject.New().P(KG.k_t, ((V)"env")).P(KG.k_n, nm_1750).P(KG.k_fb, (R.T(R.GetI(parts_1749, ((V)1))) ? R.Call(__parseExpr_183, V.Undef, R.GetI(parts_1749, ((V)1))) : V.Null)));
}
#line 808 "platform"
args_1745 = ((V)R.Arr());
#line 808 "platform"
{
for (; true; )
{
#line 808 "platform"
R.CallM(args_1745, KG.k_push, R.Call(sum_1739, V.Undef));
#line 808 "platform"
R.Call(ws_1736, V.Undef);
#line 808 "platform"
if (R.SEq(R.GetI(s_1733, i_1734), ((V)",")))
{
#line 808 "platform"
R.PostInc(ref i_1734, 1);
#line 808 "platform"
continue;
}
#line 808 "platform"
if (R.SEq(R.GetI(s_1733, i_1734), ((V)")")))
{
#line 808 "platform"
R.PostInc(ref i_1734, 1);
#line 808 "platform"
break;
}
#line 808 "platform"
throw new JsThrow(R.New(GL.c_Error.Get(), ((V)"bad")));
}
}
#line 808 "platform"
return (R.SEq(f_1744, ((V)"calc")) ? R.GetI(args_1745, ((V)0)) : ((V)JsObject.New().P(KG.k_t, f_1744).P(KG.k_a, args_1745)));
}
#line 809 "platform"
m_1742 = R.CallM(((V)R.Re("^([+-]?(?:\\d+\\.?\\d*|\\.\\d+)(?:e[+-]?\\d+)?)(px|%|em|rem|vh|vw|vmin|vmax|pt|cm|mm|in|ch|ex|dvh|svh|lvh|dvw|deg|s|ms|fr)?", "i")), KG.k_exec, R.CallM(s_1733, KG.k_slice, i_1734));
#line 809 "platform"
if (!R.T(m_1742))
{
#line 809 "platform"
throw new JsThrow(R.New(GL.c_Error.Get(), R.Add(((V)"bad len "), s_1733)));
}
#line 809 "platform"
i_1734 = R.Add(i_1734, R.Get(R.GetI(m_1742, ((V)0)), KG.k_length));
#line 809 "platform"
return ((V)JsObject.New().P(KG.k_t, ((V)"n")).P(KG.k_v, R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(m_1742, ((V)1)))).P(KG.k_u, R.CallM((R.T(_t3834 = R.GetI(m_1742, ((V)2))) ? _t3834 : ((V)"")), KG.k_toLowerCase)));
return V.Undef;
}));
#line 810 "platform"
prod_1738 = R.Ctor(R.Fn("prod", 0, (V th3835) => {
V a_1751 = default;
#line 810 "platform"
a_1751 = R.Call(prim_1737, V.Undef);
#line 810 "platform"
{
for (; true; )
{
V c_1752 = default;
#line 810 "platform"
R.Call(ws_1736, V.Undef);
#line 810 "platform"
c_1752 = R.GetI(s_1733, i_1734);
#line 810 "platform"
if ((R.SEq(c_1752, ((V)"*")) || R.SEq(c_1752, ((V)"/"))))
{
V b_1753 = default;
#line 810 "platform"
R.PostInc(ref i_1734, 1);
#line 810 "platform"
b_1753 = R.Call(prim_1737, V.Undef);
#line 810 "platform"
a_1751 = ((V)JsObject.New().P(KG.k_t, c_1752).P(KG.k_a, a_1751).P(KG.k_b, b_1753));
}
else
{
#line 810 "platform"
return a_1751;
}
}
}
return V.Undef;
}));
#line 811 "platform"
sum_1739 = R.Ctor(R.Fn("sum", 0, (V th3836) => {
V _t3837 = default;
V a_1754 = default;
#line 811 "platform"
a_1754 = R.Call(prod_1738, V.Undef);
#line 811 "platform"
{
for (; true; )
{
V c_1755 = default;
#line 811 "platform"
R.Call(ws_1736, V.Undef);
#line 811 "platform"
c_1755 = R.GetI(s_1733, i_1734);
#line 811 "platform"
if (((R.SEq(c_1755, ((V)"+")) || R.SEq(c_1755, ((V)"-"))) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, (R.T(_t3837 = R.GetI(s_1733, R.Add(i_1734, ((V)1)))) ? _t3837 : ((V)" "))))))
{
V b_1756 = default;
#line 811 "platform"
R.PostInc(ref i_1734, 1);
#line 811 "platform"
b_1756 = R.Call(prod_1738, V.Undef);
#line 811 "platform"
a_1754 = ((V)JsObject.New().P(KG.k_t, c_1755).P(KG.k_a, a_1754).P(KG.k_b, b_1756));
}
else
{
#line 811 "platform"
return a_1754;
}
}
}
return V.Undef;
}));
#line 804 "platform"
i_1734 = ((V)0);
#line 804 "platform"
n_1735 = R.Get(s_1733, KG.k_length);
#line 805 "platform"
#line 806 "platform"
#line 810 "platform"
#line 811 "platform"
#line 812 "platform"
e_1740 = R.Call(sum_1739, V.Undef);
#line 812 "platform"
R.Call(ws_1736, V.Undef);
#line 812 "platform"
if (R.Lt(i_1734, n_1735))
{
#line 812 "platform"
throw new JsThrow(R.New(GL.c_Error.Get(), ((V)"trailing")));
}
#line 812 "platform"
return e_1740;
return V.Undef;
}));
#line 813 "platform"
__evalExpr_184 = R.Ctor(R.Fn("__evalExpr", 2, (V th3838, V e_1757, V c_1758) => {
#line 813 "platform"
{
V _sd3839 = R.Get(e_1757, KG.k_t); int _sw3839 = -1;
if (R.SEq(_sd3839, ((V)"n"))) _sw3839 = 0;
else if (R.SEq(_sd3839, ((V)"+"))) _sw3839 = 1;
else if (R.SEq(_sd3839, ((V)"-"))) _sw3839 = 2;
else if (R.SEq(_sd3839, ((V)"*"))) _sw3839 = 3;
else if (R.SEq(_sd3839, ((V)"/"))) _sw3839 = 4;
else if (R.SEq(_sd3839, ((V)"min"))) _sw3839 = 5;
else if (R.SEq(_sd3839, ((V)"max"))) _sw3839 = 6;
else if (R.SEq(_sd3839, ((V)"clamp"))) _sw3839 = 7;
else if (R.SEq(_sd3839, ((V)"env"))) _sw3839 = 8;
switch (_sw3839)
{
case 0:
{
#line 814 "platform"
{
V v_1759 = default;
#line 814 "platform"
v_1759 = R.Get(e_1757, KG.k_v);
#line 814 "platform"
{
V _sd3840 = R.Get(e_1757, KG.k_u); int _sw3840 = -1;
if (R.SEq(_sd3840, ((V)""))) _sw3840 = 0;
else if (R.SEq(_sd3840, ((V)"px"))) _sw3840 = 1;
else if (R.SEq(_sd3840, ((V)"%"))) _sw3840 = 2;
else if (R.SEq(_sd3840, ((V)"em"))) _sw3840 = 3;
else if (R.SEq(_sd3840, ((V)"rem"))) _sw3840 = 4;
else if (R.SEq(_sd3840, ((V)"vh"))) _sw3840 = 5;
else if (R.SEq(_sd3840, ((V)"dvh"))) _sw3840 = 6;
else if (R.SEq(_sd3840, ((V)"svh"))) _sw3840 = 7;
else if (R.SEq(_sd3840, ((V)"lvh"))) _sw3840 = 8;
else if (R.SEq(_sd3840, ((V)"vw"))) _sw3840 = 9;
else if (R.SEq(_sd3840, ((V)"dvw"))) _sw3840 = 10;
else if (R.SEq(_sd3840, ((V)"vmin"))) _sw3840 = 11;
else if (R.SEq(_sd3840, ((V)"vmax"))) _sw3840 = 12;
else if (R.SEq(_sd3840, ((V)"pt"))) _sw3840 = 13;
else if (R.SEq(_sd3840, ((V)"cm"))) _sw3840 = 14;
else if (R.SEq(_sd3840, ((V)"mm"))) _sw3840 = 15;
else if (R.SEq(_sd3840, ((V)"in"))) _sw3840 = 16;
else if (R.SEq(_sd3840, ((V)"ch"))) _sw3840 = 17;
else if (R.SEq(_sd3840, ((V)"ex"))) _sw3840 = 18;
if (_sw3840 < 0) _sw3840 = 19;
switch (_sw3840)
{
case 0:
{
}
goto case 1;
case 1:
{
#line 814 "platform"
return v_1759;
}
goto case 2;
case 2:
{
#line 814 "platform"
return ((R.Get(c_1758, KG.k_pct)).IsNullish ? V.Null : R.Div(R.Mul(v_1759, R.Get(c_1758, KG.k_pct)), ((V)100)));
}
goto case 3;
case 3:
{
#line 814 "platform"
return R.Mul(v_1759, (!(R.Get(c_1758, KG.k_em)).IsNullish ? R.Get(c_1758, KG.k_em) : R.Get(c_1758, KG.k_fs)));
}
goto case 4;
case 4:
{
#line 814 "platform"
return R.Mul(v_1759, R.Call(__rootFs_186, V.Undef));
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
return R.Div(R.Mul(v_1759, R.Get(window_2, KG.k_innerHeight)), ((V)100));
}
goto case 9;
case 9:
{
}
goto case 10;
case 10:
{
#line 814 "platform"
return R.Div(R.Mul(v_1759, R.Get(window_2, KG.k_innerWidth)), ((V)100));
}
goto case 11;
case 11:
{
#line 814 "platform"
return R.Div(R.Mul(v_1759, R.CallM(GL.c_Math.Get(), KG.k_min, GL.c_innerWidth.Get(), GL.c_innerHeight.Get())), ((V)100));
}
goto case 12;
case 12:
{
#line 814 "platform"
return R.Div(R.Mul(v_1759, R.CallM(GL.c_Math.Get(), KG.k_max, GL.c_innerWidth.Get(), GL.c_innerHeight.Get())), ((V)100));
}
goto case 13;
case 13:
{
#line 814 "platform"
return R.Div(R.Mul(v_1759, ((V)4)), ((V)3));
}
goto case 14;
case 14:
{
#line 814 "platform"
return R.Div(R.Mul(v_1759, ((V)96)), ((V)(2.54D)));
}
goto case 15;
case 15:
{
#line 814 "platform"
return R.Div(R.Mul(v_1759, ((V)96)), ((V)(25.4D)));
}
goto case 16;
case 16:
{
#line 814 "platform"
return R.Mul(v_1759, ((V)96));
}
goto case 17;
case 17:
{
#line 814 "platform"
return R.Mul(R.Mul(v_1759, R.Get(c_1758, KG.k_fs)), ((V)(0.5D)));
}
goto case 18;
case 18:
{
#line 814 "platform"
return R.Mul(R.Mul(v_1759, R.Get(c_1758, KG.k_fs)), ((V)(0.5D)));
}
goto case 19;
case 19:
{
#line 814 "platform"
return v_1759;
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
V a_1760 = default;
V b_1761 = default;
#line 815 "platform"
a_1760 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1757, KG.k_a), c_1758);
b_1761 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1757, KG.k_b), c_1758);
#line 815 "platform"
return (((a_1760).IsNullish || (b_1761).IsNullish) ? V.Null : R.Add(a_1760, b_1761));
}
}
goto case 2;
case 2:
{
#line 816 "platform"
{
V a_1762 = default;
V b_1763 = default;
#line 816 "platform"
a_1762 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1757, KG.k_a), c_1758);
b_1763 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1757, KG.k_b), c_1758);
#line 816 "platform"
return (((a_1762).IsNullish || (b_1763).IsNullish) ? V.Null : R.Sub(a_1762, b_1763));
}
}
goto case 3;
case 3:
{
#line 817 "platform"
{
V a_1764 = default;
V b_1765 = default;
#line 817 "platform"
a_1764 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1757, KG.k_a), c_1758);
b_1765 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1757, KG.k_b), c_1758);
#line 817 "platform"
return (((a_1764).IsNullish || (b_1765).IsNullish) ? V.Null : R.Mul(a_1764, b_1765));
}
}
goto case 4;
case 4:
{
#line 818 "platform"
{
V a_1766 = default;
V b_1767 = default;
#line 818 "platform"
a_1766 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1757, KG.k_a), c_1758);
b_1767 = R.Call(__evalExpr_184, V.Undef, R.Get(e_1757, KG.k_b), c_1758);
#line 818 "platform"
return ((((a_1766).IsNullish || (b_1767).IsNullish) || R.SEq(b_1767, ((V)0))) ? V.Null : R.Div(a_1766, b_1767));
}
}
goto case 5;
case 5:
{
#line 819 "platform"
{
V r_1768 = default;
#line 819 "platform"
r_1768 = ((V)double.PositiveInfinity);
#line 819 "platform"
{
foreach (V _it3841 in R.Iter(R.Get(e_1757, KG.k_a)))
{
V x_1769 = default;
x_1769 = _it3841;
{
V v_1770 = default;
#line 819 "platform"
v_1770 = R.Call(__evalExpr_184, V.Undef, x_1769, c_1758);
#line 819 "platform"
if ((v_1770).IsNullish)
{
#line 819 "platform"
return V.Null;
}
#line 819 "platform"
r_1768 = R.CallM(GL.c_Math.Get(), KG.k_min, r_1768, v_1770);
}
}
}
#line 819 "platform"
return r_1768;
}
}
goto case 6;
case 6:
{
#line 820 "platform"
{
V r_1771 = default;
#line 820 "platform"
r_1771 = R.Neg(((V)double.PositiveInfinity));
#line 820 "platform"
{
foreach (V _it3842 in R.Iter(R.Get(e_1757, KG.k_a)))
{
V x_1772 = default;
x_1772 = _it3842;
{
V v_1773 = default;
#line 820 "platform"
v_1773 = R.Call(__evalExpr_184, V.Undef, x_1772, c_1758);
#line 820 "platform"
if ((v_1773).IsNullish)
{
#line 820 "platform"
return V.Null;
}
#line 820 "platform"
r_1771 = R.CallM(GL.c_Math.Get(), KG.k_max, r_1771, v_1773);
}
}
}
#line 820 "platform"
return r_1771;
}
}
goto case 7;
case 7:
{
#line 821 "platform"
{
V a_1774 = default;
V b_1775 = default;
V d_1776 = default;
#line 821 "platform"
a_1774 = R.Call(__evalExpr_184, V.Undef, R.GetI(R.Get(e_1757, KG.k_a), ((V)0)), c_1758);
b_1775 = R.Call(__evalExpr_184, V.Undef, R.GetI(R.Get(e_1757, KG.k_a), ((V)1)), c_1758);
d_1776 = R.Call(__evalExpr_184, V.Undef, R.GetI(R.Get(e_1757, KG.k_a), ((V)2)), c_1758);
#line 821 "platform"
if ((((a_1774).IsNullish || (b_1775).IsNullish) || (d_1776).IsNullish))
{
#line 821 "platform"
return V.Null;
}
#line 821 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_max, a_1774, R.CallM(GL.c_Math.Get(), KG.k_min, b_1775, d_1776));
}
}
goto case 8;
case 8:
{
#line 822 "platform"
{
V sa_1777 = default;
#line 822 "platform"
sa_1777 = R.GetI(__safeArea_185, R.Get(e_1757, KG.k_n));
#line 822 "platform"
if (!(sa_1777).IsUndef)
{
#line 822 "platform"
return sa_1777;
}
#line 822 "platform"
return (R.T(R.Get(e_1757, KG.k_fb)) ? R.Call(__evalExpr_184, V.Undef, R.Get(e_1757, KG.k_fb), c_1758) : ((V)0));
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
__rootFs_186 = R.Ctor(R.Fn("__rootFs", 0, (V th3843) => {
V r_1778 = default;
#line 825 "platform"
r_1778 = R.Get(document_384, KG.k_documentElement);
#line 825 "platform"
return ((R.T(r_1778) && R.T(R.Get(r_1778, KG.k__cs))) ? R.Get(R.Get(r_1778, KG.k__cs), KG.k___fs) : ((V)16));
return V.Undef;
}));
#line 827 "platform"
getComputedStyle_187 = R.Ctor(R.Fn("getComputedStyle", 2, (V th3844, V el_1779, V pe_1780) => {
V _t3845 = default, _t3846 = default, _t3847 = default, _t3848 = default;
V cs_1781 = default;
V b_1782 = default;
V o_1783 = default;
#line 827 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 827 "platform"
cs_1781 = (R.T(_t3845 = (R.T(_t3846 = (R.T(_t3847 = (R.T(_t3848 = pe_1780) ? R.Get(el_1779, KG.k__pe) : _t3848)) ? R.GetI(R.Get(el_1779, KG.k__pe), R.CallM(pe_1780, KG.k_replace, ((V)R.Re(":", "g")), ((V)""))) : _t3847)) ? _t3846 : R.Get(el_1779, KG.k__cs))) ? _t3845 : ((V)JsObject.New()));
#line 827 "platform"
b_1782 = R.Get(el_1779, KG.k__box);
#line 828 "platform"
o_1783 = ((V)JsObject.New().P(KG.k_getPropertyValue, R.Ctor(R.Fn("getPropertyValue", 1, (V th3849, V p_1784) => {
V _t3850 = default, _t3851 = default;
V v_1785 = default;
#line 828 "platform"
if (R.T(R.CallM(p_1784, KG.k_startsWith, ((V)"--"))))
{
#line 828 "platform"
return (R.T(_t3850 = R.GetI(cs_1781, p_1784)) ? _t3850 : ((V)""));
}
#line 828 "platform"
if ((R.SEq(p_1784, ((V)"width")) && R.T(b_1782)))
{
#line 828 "platform"
return R.Add(R.Get(b_1782, KG.k_cwid), ((V)"px"));
}
#line 828 "platform"
if ((R.SEq(p_1784, ((V)"height")) && R.T(b_1782)))
{
#line 828 "platform"
return R.Add(R.Get(b_1782, KG.k_chei), ((V)"px"));
}
#line 828 "platform"
if (R.SEq(p_1784, ((V)"font-size")))
{
#line 828 "platform"
return R.Add((R.T(_t3851 = R.Get(cs_1781, KG.k___fs)) ? _t3851 : ((V)16)), ((V)"px"));
}
#line 828 "platform"
v_1785 = R.GetI(cs_1781, p_1784);
#line 828 "platform"
if ((v_1785).IsUndef)
{
#line 828 "platform"
return ((V)"");
}
#line 828 "platform"
if (R.T(R.CallM(((V)R.Re("color$", "")), KG.k_test, p_1784)))
{
V c_1786 = default;
#line 828 "platform"
c_1786 = R.Call(__parseColor_38, V.Undef, v_1785);
#line 828 "platform"
if (R.T(c_1786))
{
#line 828 "platform"
return (R.Ge(R.GetI(c_1786, ((V)3)), ((V)1)) ? R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(((V)"rgb("), R.GetI(c_1786, ((V)0))), ((V)", ")), R.GetI(c_1786, ((V)1))), ((V)", ")), R.GetI(c_1786, ((V)2))), ((V)")")) : R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(((V)"rgba("), R.GetI(c_1786, ((V)0))), ((V)", ")), R.GetI(c_1786, ((V)1))), ((V)", ")), R.GetI(c_1786, ((V)2))), ((V)", ")), R.GetI(c_1786, ((V)3))), ((V)")")));
}
}
#line 828 "platform"
return v_1785;
return V.Undef;
}))));
#line 829 "platform"
return R.New(GL.c_Proxy.Get(), o_1783, ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 2, (V th3852, V t_1787, V p_1788) => {
#line 829 "platform"
if (R.In(p_1788, t_1787))
{
#line 829 "platform"
return R.GetI(t_1787, p_1788);
}
#line 829 "platform"
if (R.SNe(((V)R.TypeOf(p_1788)), ((V)"string")))
{
#line 829 "platform"
return V.Undef;
}
#line 829 "platform"
return R.CallM(t_1787, KG.k_getPropertyValue, (R.T(R.CallM(p_1788, KG.k_startsWith, ((V)"--"))) ? p_1788 : R.Call(__camelToKebab_104, V.Undef, p_1788)));
return V.Undef;
})))));
return V.Undef;
}));
#line 835 "platform"
__layoutNow_193 = R.Ctor(R.Fn("__layoutNow", 0, (V th3853) => {
V _t3855 = default, _t3856 = default;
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
catch (Exception _ex3854)
{
V e_1789 = R.Caught(_ex3854);
#line 835 "platform"
R.CallM(GL.c_console.Get(), KG.k_error, R.Add(((V)"layout error "), (R.T(_t3855 = (R.T(_t3856 = e_1789) ? R.Get(e_1789, KG.k_stack) : _t3856)) ? _t3855 : e_1789)));
}
#line 835 "platform"
R.Call(__touchPaint_262, V.Undef);
return V.Undef;
}));
#line 838 "platform"
__fontOf_196 = R.Ctor(R.Fn("__fontOf", 1, (V th3857, V cs_1793) => {
V w_1794 = default;
V st_1795 = default;
#line 838 "platform"
w_1794 = R.Get(cs_1793, KG.k103_font_u2dweight);
#line 838 "platform"
if ((R.SEq(w_1794, ((V)"bold")) || R.SEq(w_1794, ((V)"bolder"))))
{
#line 838 "platform"
w_1794 = ((V)"700");
}
else
{
#line 838 "platform"
if ((R.SEq(w_1794, ((V)"normal")) || R.SEq(w_1794, ((V)"lighter"))))
{
#line 838 "platform"
w_1794 = ((V)"400");
}
}
#line 838 "platform"
st_1795 = ((R.SEq(R.Get(cs_1793, KG.k102_font_u2dstyle), ((V)"italic")) || R.SEq(R.Get(cs_1793, KG.k102_font_u2dstyle), ((V)"oblique"))) ? ((V)"italic ") : ((V)""));
#line 838 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Add(st_1795, w_1794), ((V)" ")), R.Pos(R.CallM(R.Get(cs_1793, KG.k___fs), KG.k_toFixed, ((V)3)))), ((V)"px ")), R.Get(cs_1793, KG.k107_font_u2dfamily));
return V.Undef;
}));
#line 840 "platform"
__fontMetrics_198 = R.Ctor(R.Fn("__fontMetrics", 1, (V th3858, V font_1796) => {
V _t3859 = default;
V m_1797 = default;
V t_1798 = default;
#line 840 "platform"
m_1797 = R.CallM(__fmCache_197, KG.k_get, font_1796);
#line 840 "platform"
if (R.T(m_1797))
{
#line 840 "platform"
return m_1797;
}
#line 840 "platform"
t_1798 = R.CallM(R.CallM(R.CallM(__H_1, KG.k_measure, font_1796, ((V)"")), KG.k_split, ((V)",")), KG.k_map, GL.c_Number.Get());
#line 840 "platform"
m_1797 = ((V)JsObject.New().P(KG.k_asc, R.GetI(t_1798, ((V)5))).P(KG.k_desc, R.GetI(t_1798, ((V)6))).P(KG.k_gap, (R.T(_t3859 = R.GetI(t_1798, ((V)7))) ? _t3859 : ((V)0))));
#line 840 "platform"
R.CallM(__fmCache_197, KG.k_set, font_1796, m_1797);
#line 840 "platform"
return m_1797;
return V.Undef;
}));
#line 841 "platform"
__lineHeight_199 = R.Ctor(R.Fn("__lineHeight", 2, (V th3860, V cs_1799, V fm_1800) => {
V v_1801 = default;
#line 841 "platform"
v_1801 = R.Get(cs_1799, KG.k105_line_u2dheight);
#line 841 "platform"
if ((R.SEq(v_1801, ((V)"normal")) || !R.T(v_1801)))
{
#line 841 "platform"
return R.Add(R.Add(R.Get(fm_1800, KG.k_asc), R.Get(fm_1800, KG.k_desc)), R.Get(fm_1800, KG.k_gap));
}
#line 841 "platform"
if (R.T(R.CallM(((V)R.Re("^[\\d.]+$", "")), KG.k_test, v_1801)))
{
#line 841 "platform"
return R.Mul(R.Call(GL.c_parseFloat.Get(), V.Undef, v_1801), R.Get(cs_1799, KG.k___fs));
}
#line 841 "platform"
return R.Call(__px_195, V.Undef, v_1801, ((V)JsObject.New().P(KG.k_pct, R.Get(cs_1799, KG.k___fs)).P(KG.k_fs, R.Get(cs_1799, KG.k___fs))));
return V.Undef;
}));
#line 842 "platform"
__textW_200 = R.Ctor(R.Fn("__textW", 3, (V th3861, V font_1802, V s_1803, V ls_1804) => {
V w_1805 = default;
#line 842 "platform"
if (!R.T(s_1803))
{
#line 842 "platform"
return ((V)0);
}
#line 842 "platform"
w_1805 = R.Get(R.Call(__measure_64, V.Undef, font_1802, s_1803), KG.k_width);
#line 842 "platform"
if (R.T(ls_1804))
{
#line 842 "platform"
w_1805 = R.Add(w_1805, R.Mul(ls_1804, R.Get(((V)R.ArrSpread(R.Sp(s_1803))), KG.k_length)));
}
#line 842 "platform"
return w_1805;
return V.Undef;
}));
#line 843 "platform"
__ls_201 = R.Ctor(R.Fn("__ls", 1, (V th3862, V cs_1806) => {
V v_1807 = default;
#line 843 "platform"
v_1807 = R.Get(cs_1806, KG.k175_letter_u2dspaci);
#line 843 "platform"
if ((!R.T(v_1807) || R.SEq(v_1807, ((V)"normal"))))
{
#line 843 "platform"
return ((V)0);
}
#line 843 "platform"
return R.Call(__px_195, V.Undef, v_1807, ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_1806, KG.k___fs))));
return V.Undef;
}));
#line 844 "platform"
__isBlockLevel_202 = R.Ctor(R.Fn("__isBlockLevel", 1, (V th3863, V cs_1808) => {
V _t3864 = default, _t3865 = default, _t3866 = default, _t3867 = default, _t3868 = default;
V d_1809 = default;
#line 844 "platform"
d_1809 = R.Get(cs_1808, KG.k_display);
#line 844 "platform"
return (R.T(_t3864 = (R.T(_t3865 = (R.T(_t3866 = (R.T(_t3867 = (R.T(_t3868 = V.Bool(R.SEq(d_1809, ((V)"block")))) ? _t3868 : V.Bool(R.SEq(d_1809, ((V)"flex"))))) ? _t3867 : V.Bool(R.SEq(d_1809, ((V)"grid"))))) ? _t3866 : V.Bool(R.SEq(d_1809, ((V)"list-item"))))) ? _t3865 : V.Bool(R.SEq(d_1809, ((V)"table"))))) ? _t3864 : V.Bool(R.SEq(d_1809, ((V)"flow-root"))));
return V.Undef;
}));
#line 845 "platform"
__isAbs_203 = R.Ctor(R.Fn("__isAbs", 1, (V th3869, V cs_1810) => {
V _t3870 = default;
#line 845 "platform"
return (R.T(_t3870 = V.Bool(R.SEq(R.Get(cs_1810, KG.k_position), ((V)"absolute")))) ? _t3870 : V.Bool(R.SEq(R.Get(cs_1810, KG.k_position), ((V)"fixed"))));
return V.Undef;
}));
#line 847 "platform"
__isReplaced_205 = R.Ctor(R.Fn("__isReplaced", 1, (V th3871, V e_1811) => {
#line 847 "platform"
return R.CallM(__REPLACED_204, KG.k_has, R.Get(e_1811, KG.k__tag));
return V.Undef;
}));
#line 848 "platform"
__inner_206 = R.Ctor(R.Fn("__inner", 1, (V th3872, V cs_1812) => {
V d_1813 = default;
#line 848 "platform"
d_1813 = R.Get(cs_1812, KG.k_display);
#line 848 "platform"
if ((R.SEq(d_1813, ((V)"flex")) || R.SEq(d_1813, ((V)"inline-flex"))))
{
#line 848 "platform"
return ((V)"flex");
}
#line 848 "platform"
if ((R.SEq(d_1813, ((V)"grid")) || R.SEq(d_1813, ((V)"inline-grid"))))
{
#line 848 "platform"
return ((V)"grid");
}
#line 848 "platform"
return ((V)"flow");
return V.Undef;
}));
#line 849 "platform"
__blockify_207 = R.Ctor(R.Fn("__blockify", 1, (V th3873, V d_1814) => {
#line 849 "platform"
if (((R.SEq(d_1814, ((V)"inline")) || R.SEq(d_1814, ((V)"inline-block"))) || (R.SEq(d_1814, ((V)"contents")) && false)))
{
#line 849 "platform"
return ((V)"block");
}
#line 849 "platform"
if (R.SEq(d_1814, ((V)"inline-flex")))
{
#line 849 "platform"
return ((V)"flex");
}
#line 849 "platform"
if (R.SEq(d_1814, ((V)"inline-grid")))
{
#line 849 "platform"
return ((V)"grid");
}
#line 849 "platform"
return d_1814;
return V.Undef;
}));
#line 850 "platform"
__edges_208 = R.Ctor(R.Fn("__edges", 3, (V th3874, V e_1815, V cs_1816, V cbW_1817) => {
V c_1818 = default;
V bw_1819 = default;
V m_1820 = default;
#line 850 "platform"
c_1818 = ((V)JsObject.New().P(KG.k_pct, cbW_1817).P(KG.k_fs, R.Get(cs_1816, KG.k___fs)));
#line 850 "platform"
bw_1819 = ((V)R.Fn("bw", 1, (V _ath3875, V s_1821) => {
V st_1822 = default;
V w_1823 = default;
#line 850 "platform"
st_1822 = R.GetI(cs_1816, R.Add(R.Add(((V)"border-"), s_1821), ((V)"-style")));
#line 850 "platform"
if ((R.SEq(st_1822, ((V)"none")) || R.SEq(st_1822, ((V)"hidden"))))
{
#line 850 "platform"
return ((V)0);
}
#line 850 "platform"
w_1823 = R.GetI(cs_1816, R.Add(R.Add(((V)"border-"), s_1821), ((V)"-width")));
#line 850 "platform"
if (R.SEq(w_1823, ((V)"thin")))
{
#line 850 "platform"
return ((V)1);
}
#line 850 "platform"
if (R.SEq(w_1823, ((V)"medium")))
{
#line 850 "platform"
return ((V)3);
}
#line 850 "platform"
if (R.SEq(w_1823, ((V)"thick")))
{
#line 850 "platform"
return ((V)5);
}
#line 850 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(__px_195, V.Undef, w_1823, c_1818));
return V.Undef;
}));
#line 851 "platform"
m_1820 = ((V)R.Fn("m", 1, (V _ath3876, V s_1824) => {
V v_1825 = default;
#line 851 "platform"
v_1825 = R.GetI(cs_1816, R.Add(((V)"margin-"), s_1824));
#line 851 "platform"
return (R.SEq(v_1825, ((V)"auto")) ? ((V)"auto") : R.Call(__px_195, V.Undef, v_1825, c_1818));
return V.Undef;
}));
#line 852 "platform"
return ((V)JsObject.New().P(KG.k_mt, R.Call(m_1820, V.Undef, ((V)"top"))).P(KG.k_mr, R.Call(m_1820, V.Undef, ((V)"right"))).P(KG.k_mb, R.Call(m_1820, V.Undef, ((V)"bottom"))).P(KG.k_ml, R.Call(m_1820, V.Undef, ((V)"left"))).P(KG.k_pt, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(__px_195, V.Undef, R.Get(cs_1816, KG.k181_padding_u2dtop), c_1818))).P(KG.k_pr, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(__px_195, V.Undef, R.Get(cs_1816, KG.k183_padding_u2drigh), c_1818))).P(KG.k_pb, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(__px_195, V.Undef, R.Get(cs_1816, KG.k185_padding_u2dbott), c_1818))).P(KG.k_pl, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(__px_195, V.Undef, R.Get(cs_1816, KG.k187_padding_u2dleft), c_1818))).P(KG.k_bt, R.Call(bw_1819, V.Undef, ((V)"top"))).P(KG.k_br, R.Call(bw_1819, V.Undef, ((V)"right"))).P(KG.k_bb, R.Call(bw_1819, V.Undef, ((V)"bottom"))).P(KG.k_bl, R.Call(bw_1819, V.Undef, ((V)"left"))));
return V.Undef;
}));
#line 853 "platform"
__mnum_209 = R.Ctor(R.Fn("__mnum", 1, (V th3877, V v_1826) => {
#line 853 "platform"
return (R.SEq(v_1826, ((V)"auto")) ? ((V)0) : v_1826);
return V.Undef;
}));
#line 854 "platform"
__specW_210 = R.Ctor(R.Fn("__specW", 4, (V th3878, V e_1827, V cs_1828, V cbW_1829, V E_1830) => {
V v_1831 = default;
V r_1832 = default;
#line 854 "platform"
v_1831 = R.Get(cs_1828, KG.k_width);
#line 854 "platform"
r_1832 = R.Call(__lenEval_182, V.Undef, v_1831, ((V)JsObject.New().P(KG.k_pct, cbW_1829).P(KG.k_fs, R.Get(cs_1828, KG.k___fs))));
#line 854 "platform"
if ((r_1832).IsNullish)
{
#line 854 "platform"
return V.Null;
}
#line 854 "platform"
if ((R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, v_1831)) && (cbW_1829).IsNullish))
{
#line 854 "platform"
return V.Null;
}
#line 854 "platform"
return (R.SEq(R.Get(cs_1828, KG.k192_box_u2dsizing), ((V)"border-box")) ? r_1832 : R.Add(R.Add(R.Add(R.Add(r_1832, R.Get(E_1830, KG.k_pl)), R.Get(E_1830, KG.k_pr)), R.Get(E_1830, KG.k_bl)), R.Get(E_1830, KG.k_br)));
return V.Undef;
}));
#line 855 "platform"
__specH_211 = R.Ctor(R.Fn("__specH", 4, (V th3879, V e_1833, V cs_1834, V cbH_1835, V E_1836) => {
V v_1837 = default;
V r_1838 = default;
#line 855 "platform"
v_1837 = R.Get(cs_1834, KG.k_height);
#line 855 "platform"
if ((R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, v_1837)) && (cbH_1835).IsNullish))
{
#line 855 "platform"
return V.Null;
}
#line 855 "platform"
r_1838 = R.Call(__lenEval_182, V.Undef, v_1837, ((V)JsObject.New().P(KG.k_pct, cbH_1835).P(KG.k_fs, R.Get(cs_1834, KG.k___fs))));
#line 855 "platform"
if ((r_1838).IsNullish)
{
#line 855 "platform"
return V.Null;
}
#line 855 "platform"
return (R.SEq(R.Get(cs_1834, KG.k192_box_u2dsizing), ((V)"border-box")) ? r_1838 : R.Add(R.Add(R.Add(R.Add(r_1838, R.Get(E_1836, KG.k_pt)), R.Get(E_1836, KG.k_pb)), R.Get(E_1836, KG.k_bt)), R.Get(E_1836, KG.k_bb)));
return V.Undef;
}));
#line 856 "platform"
__clampW_212 = R.Ctor(R.Fn("__clampW", 4, (V th3880, V w_1839, V cs_1840, V cbW_1841, V E_1842) => {
V c_1843 = default;
V bb_1844 = default;
V adj_1845 = default;
V mx_1846 = default;
V mn_1847 = default;
#line 856 "platform"
c_1843 = ((V)JsObject.New().P(KG.k_pct, cbW_1841).P(KG.k_fs, R.Get(cs_1840, KG.k___fs)));
#line 856 "platform"
bb_1844 = V.Bool(R.SEq(R.Get(cs_1840, KG.k192_box_u2dsizing), ((V)"border-box")));
#line 856 "platform"
adj_1845 = (R.T(bb_1844) ? ((V)0) : R.Add(R.Add(R.Add(R.Get(E_1842, KG.k_pl), R.Get(E_1842, KG.k_pr)), R.Get(E_1842, KG.k_bl)), R.Get(E_1842, KG.k_br)));
#line 856 "platform"
mx_1846 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1840, KG.k194_max_u2dwidth), c_1843);
#line 856 "platform"
if ((!(mx_1846).IsNullish && !(R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, R.Get(cs_1840, KG.k194_max_u2dwidth))) && (cbW_1841).IsNullish)))
{
#line 856 "platform"
w_1839 = R.CallM(GL.c_Math.Get(), KG.k_min, w_1839, R.Add(mx_1846, adj_1845));
}
#line 856 "platform"
mn_1847 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1840, KG.k195_min_u2dwidth), c_1843);
#line 856 "platform"
if ((!(mn_1847).IsNullish && !(R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, R.Get(cs_1840, KG.k195_min_u2dwidth))) && (cbW_1841).IsNullish)))
{
#line 856 "platform"
w_1839 = R.CallM(GL.c_Math.Get(), KG.k_max, w_1839, R.Add(mn_1847, adj_1845));
}
#line 856 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_max, w_1839, R.Add(R.Add(R.Add(R.Get(E_1842, KG.k_pl), R.Get(E_1842, KG.k_pr)), R.Get(E_1842, KG.k_bl)), R.Get(E_1842, KG.k_br)));
return V.Undef;
}));
#line 857 "platform"
__clampH_213 = R.Ctor(R.Fn("__clampH", 4, (V th3881, V h_1848, V cs_1849, V cbH_1850, V E_1851) => {
V c_1852 = default;
V bb_1853 = default;
V adj_1854 = default;
V mxv_1855 = default;
V mnv_1856 = default;
#line 857 "platform"
c_1852 = ((V)JsObject.New().P(KG.k_pct, cbH_1850).P(KG.k_fs, R.Get(cs_1849, KG.k___fs)));
#line 857 "platform"
bb_1853 = V.Bool(R.SEq(R.Get(cs_1849, KG.k192_box_u2dsizing), ((V)"border-box")));
#line 857 "platform"
adj_1854 = (R.T(bb_1853) ? ((V)0) : R.Add(R.Add(R.Add(R.Get(E_1851, KG.k_pt), R.Get(E_1851, KG.k_pb)), R.Get(E_1851, KG.k_bt)), R.Get(E_1851, KG.k_bb)));
#line 857 "platform"
mxv_1855 = R.Get(cs_1849, KG.k196_max_u2dheight);
#line 857 "platform"
if (!(R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, mxv_1855)) && (cbH_1850).IsNullish))
{
V mx_1857 = default;
#line 857 "platform"
mx_1857 = R.Call(__lenEval_182, V.Undef, mxv_1855, c_1852);
#line 857 "platform"
if (!(mx_1857).IsNullish)
{
#line 857 "platform"
h_1848 = R.CallM(GL.c_Math.Get(), KG.k_min, h_1848, R.Add(mx_1857, adj_1854));
}
}
#line 857 "platform"
mnv_1856 = R.Get(cs_1849, KG.k197_min_u2dheight);
#line 857 "platform"
if (!(R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, mnv_1856)) && (cbH_1850).IsNullish))
{
V mn_1858 = default;
#line 857 "platform"
mn_1858 = R.Call(__lenEval_182, V.Undef, mnv_1856, c_1852);
#line 857 "platform"
if (!(mn_1858).IsNullish)
{
#line 857 "platform"
h_1848 = R.CallM(GL.c_Math.Get(), KG.k_max, h_1848, R.Add(mn_1858, adj_1854));
}
}
#line 857 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_max, h_1848, R.Add(R.Add(R.Add(R.Get(E_1851, KG.k_pt), R.Get(E_1851, KG.k_pb)), R.Get(E_1851, KG.k_bt)), R.Get(E_1851, KG.k_bb)));
return V.Undef;
}));
#line 858 "platform"
__aspect_214 = R.Ctor(R.Fn("__aspect", 1, (V th3882, V cs_1859) => {
V v_1860 = default;
V p_1861 = default;
#line 858 "platform"
v_1860 = R.Get(cs_1859, KG.k198_aspect_u2dratio);
#line 858 "platform"
if ((!R.T(v_1860) || R.SEq(v_1860, ((V)"auto"))))
{
#line 858 "platform"
return V.Null;
}
#line 858 "platform"
p_1861 = R.CallM(R.CallM(R.CallM(R.CallM(v_1860, KG.k_replace, ((V)"auto"), ((V)"")), KG.k_trim), KG.k_split, ((V)"/")), KG.k_map, ((V)R.Fn("", 1, (V _ath3883, V x_1862) => {
return R.Call(GL.c_parseFloat.Get(), V.Undef, x_1862);
})));
#line 858 "platform"
if (!R.T(R.GetI(p_1861, ((V)0))))
{
#line 858 "platform"
return V.Null;
}
#line 858 "platform"
return ((R.Gt(R.Get(p_1861, KG.k_length), ((V)1)) && R.T(R.GetI(p_1861, ((V)1)))) ? R.Div(R.GetI(p_1861, ((V)0)), R.GetI(p_1861, ((V)1))) : R.GetI(p_1861, ((V)0)));
return V.Undef;
}));
#line 860 "platform"
__layoutRoot_215 = R.Ctor(R.Fn("__layoutRoot", 0, (V th3884) => {
V _t3885 = default, _t3886 = default;
V W_1863 = default;
V H_1864 = default;
V root_1865 = default;
V vp_1866 = default;
V st_1867 = default;
#line 860 "platform"
W_1863 = R.Get(window_2, KG.k_innerWidth);
H_1864 = R.Get(window_2, KG.k_innerHeight);
#line 860 "platform"
root_1865 = R.Get(document_384, KG.k_documentElement);
#line 860 "platform"
__icache_192 = R.New(GL.c_Map.Get());
#line 860 "platform"
__absQ_190 = ((V)R.Arr());
#line 861 "platform"
vp_1866 = ((V)JsObject.New().P(KG.k_el, V.Null).P(KG.k_abs, ((V)R.Arr())));
#line 861 "platform"
R.CallM(__absQ_190, KG.k_push, vp_1866);
#line 862 "platform"
if (R.SEq(R.Get(R.Get(root_1865, KG.k__cs), KG.k_display), ((V)"none")))
{
#line 862 "platform"
return V.Undef;
}
#line 863 "platform"
R.CallN(__layoutBlockLevel_219, V.Undef, root_1865, ((V)0), ((V)0), W_1863, H_1864, ((V)JsObject.New().P(KG.k_vp, vp_1866)));
#line 864 "platform"
R.Call(__flushAbs_216, V.Undef, vp_1866, ((V)0), ((V)0), W_1863, H_1864);
#line 864 "platform"
__absQ_190 = V.Null;
#line 865 "platform"
st_1867 = ((V)R.Arr(root_1865));
#line 865 "platform"
while (R.T(R.Get(st_1867, KG.k_length)))
{
V n_1868 = default;
V b_1869 = default;
#line 865 "platform"
n_1868 = R.CallM(st_1867, KG.k_pop);
#line 865 "platform"
b_1869 = R.Get(n_1868, KG.k__box);
#line 865 "platform"
if (((R.T(b_1869) && (R.T(R.Get(b_1869, KG.k__relDx)) || R.T(R.Get(b_1869, KG.k__relDy)))) && !R.T(R.Get(b_1869, KG.k__relDone))))
{
#line 865 "platform"
R.Call(__shiftBox_218, V.Undef, n_1868, (R.T(_t3885 = R.Get(b_1869, KG.k__relDx)) ? _t3885 : ((V)0)), (R.T(_t3886 = R.Get(b_1869, KG.k__relDy)) ? _t3886 : ((V)0)));
}
#line 865 "platform"
{
foreach (V _it3887 in R.Iter(R.Get(n_1868, KG.k_childNodes)))
{
V c_1870 = default;
c_1870 = _it3887;
{
#line 865 "platform"
if ((R.SEq(R.Get(c_1870, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_1870, KG.k__box))))
{
#line 865 "platform"
R.CallM(st_1867, KG.k_push, c_1870);
}
}
}
}
}
return V.Undef;
}));
#line 866 "platform"
__flushAbs_216 = R.Ctor(R.Fn("__flushAbs", 5, (V th3888, V holder_1871, V x_1872, V y_1873, V w_1874, V h_1875) => {
V list_1876 = default;
#line 867 "platform"
list_1876 = R.Get(holder_1871, KG.k_abs);
#line 867 "platform"
R.Set(holder_1871, KG.k_abs, ((V)R.Arr()));
#line 867 "platform"
{
foreach (V _it3889 in R.Iter(list_1876))
{
V it_1877 = default;
it_1877 = _it3889;
{
V e_1878 = default;
V fixed_1879 = default;
#line 867 "platform"
e_1878 = R.Get(it_1877, KG.k_el);
#line 867 "platform"
if (((!R.T(R.Get(e_1878, KG.k_isConnected)) || !R.T(R.Get(e_1878, KG.k__cs))) || R.SEq(R.Get(R.Get(e_1878, KG.k__cs), KG.k_display), ((V)"none"))))
{
#line 867 "platform"
continue;
}
#line 867 "platform"
fixed_1879 = V.Bool(R.SEq(R.Get(R.Get(e_1878, KG.k__cs), KG.k_position), ((V)"fixed")));
#line 867 "platform"
if (R.T(fixed_1879))
{
#line 867 "platform"
R.CallN(__layoutAbs_217, V.Undef, e_1878, ((V)0), ((V)0), GL.c_innerWidth.Get(), GL.c_innerHeight.Get(), it_1877);
}
else
{
#line 867 "platform"
R.CallN(__layoutAbs_217, V.Undef, e_1878, x_1872, y_1873, w_1874, h_1875, it_1877);
}
}
}
}
return V.Undef;
}));
#line 868 "platform"
__layoutAbs_217 = R.Ctor(R.Fn("__layoutAbs", 6, (V th3890, V e_1880, V cx_1881, V cy_1882, V cw_1883, V ch_1884, V it_1885) => {
V _t3891 = default, _t3892 = default;
V cs_1886 = default;
V E_1887 = default;
V c_1888 = default;
V cv_1889 = default;
V L_1890 = default;
V R_1891 = default;
V T_1892 = default;
V B_1893 = default;
V w_1894 = default;
V h_1895 = default;
V mh_1896 = default;
V mv_1897 = default;
V ar_1898 = default;
V x_1899 = default;
V fh_1900 = default;
V b_1901 = default;
V hh_1902 = default;
V y_1903 = default;
#line 868 "platform"
cs_1886 = R.Get(e_1880, KG.k__cs);
#line 868 "platform"
E_1887 = R.Call(__edges_208, V.Undef, e_1880, cs_1886, cw_1883);
#line 868 "platform"
c_1888 = ((V)JsObject.New().P(KG.k_pct, cw_1883).P(KG.k_fs, R.Get(cs_1886, KG.k___fs)));
cv_1889 = ((V)JsObject.New().P(KG.k_pct, ch_1884).P(KG.k_fs, R.Get(cs_1886, KG.k___fs)));
#line 869 "platform"
L_1890 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1886, KG.k_left), c_1888);
R_1891 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1886, KG.k_right), c_1888);
T_1892 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1886, KG.k_top), cv_1889);
B_1893 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1886, KG.k_bottom), cv_1889);
#line 870 "platform"
w_1894 = R.Call(__specW_210, V.Undef, e_1880, cs_1886, cw_1883, E_1887);
h_1895 = R.Call(__specH_211, V.Undef, e_1880, cs_1886, ch_1884, E_1887);
#line 870 "platform"
mh_1896 = R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_ml)), R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_mr)));
mv_1897 = R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_mt)), R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_mb)));
#line 871 "platform"
ar_1898 = R.Call(__aspect_214, V.Undef, cs_1886);
#line 872 "platform"
if (((((w_1894).IsNullish && !(L_1890).IsNullish) && !(R_1891).IsNullish) && !R.T(R.Call(__isReplaced_205, V.Undef, e_1880))))
{
#line 872 "platform"
w_1894 = R.Sub(R.Sub(R.Sub(cw_1883, L_1890), R_1891), mh_1896);
}
#line 873 "platform"
if (((((h_1895).IsNullish && !(T_1892).IsNullish) && !(B_1893).IsNullish) && !R.T(R.Call(__isReplaced_205, V.Undef, e_1880))))
{
#line 873 "platform"
h_1895 = R.Sub(R.Sub(R.Sub(ch_1884, T_1892), B_1893), mv_1897);
}
#line 874 "platform"
if ((((w_1894).IsNullish && !(h_1895).IsNullish) && R.T(ar_1898)))
{
#line 874 "platform"
w_1894 = R.Mul(h_1895, ar_1898);
}
#line 875 "platform"
if ((w_1894).IsNullish)
{
V ii_1904 = default;
V avail_1905 = default;
#line 875 "platform"
ii_1904 = R.Call(__intrinsic_223, V.Undef, e_1880);
#line 875 "platform"
avail_1905 = R.Sub(R.Sub(R.Sub(cw_1883, (R.T(_t3891 = L_1890) ? _t3891 : ((V)0))), (R.T(_t3892 = R_1891) ? _t3892 : ((V)0))), mh_1896);
#line 875 "platform"
w_1894 = (R.T(R.Call(__isReplaced_205, V.Undef, e_1880)) ? R.Get(R.Call(__replacedSize_221, V.Undef, e_1880, cs_1886, E_1887, cw_1883, ch_1884), KG.k_w) : R.CallM(GL.c_Math.Get(), KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(ii_1904, KG.k_min), avail_1905), R.Get(ii_1904, KG.k_max)));
}
#line 876 "platform"
w_1894 = R.Call(__clampW_212, V.Undef, w_1894, cs_1886, cw_1883, E_1887);
#line 877 "platform"
x_1899 = (!(L_1890).IsNullish ? R.Add(R.Add(cx_1881, L_1890), R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_ml))) : (!(R_1891).IsNullish ? R.Sub(R.Sub(R.Sub(R.Add(cx_1881, cw_1883), R_1891), R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_mr))), w_1894) : (!(R.Get(it_1885, KG.k_sx)).IsNullish ? R.Add(R.Get(it_1885, KG.k_sx), R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_ml))) : R.Add(cx_1881, R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_ml))))));
#line 878 "platform"
if ((((!(L_1890).IsNullish && !(R_1891).IsNullish) && R.SEq(R.Get(E_1887, KG.k_ml), ((V)"auto"))) && R.SEq(R.Get(E_1887, KG.k_mr), ((V)"auto"))))
{
#line 878 "platform"
x_1899 = R.Add(R.Add(cx_1881, L_1890), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Div(R.Sub(R.Sub(R.Sub(cw_1883, L_1890), R_1891), w_1894), ((V)2))));
}
#line 879 "platform"
fh_1900 = h_1895;
#line 879 "platform"
b_1901 = R.CallN(__layoutBlockLevel_219, V.Undef, e_1880, R.Sub(x_1899, R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_ml))), ((V)0), R.Add(w_1894, mh_1896), ch_1884, ((V)JsObject.New().P(KG.k_forceW, w_1894).P(KG.k_forceH, (!(fh_1900).IsNullish ? R.Call(__clampH_213, V.Undef, fh_1900, cs_1886, ch_1884, E_1887) : V.Null)).P(KG.k_cbHdef, ch_1884).P(KG.k_abs, V.True).P(KG.k_E, E_1887)));
#line 880 "platform"
hh_1902 = R.Get(b_1901, KG.k_bh);
#line 880 "platform"
y_1903 = (!(T_1892).IsNullish ? R.Add(R.Add(cy_1882, T_1892), R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_mt))) : (!(B_1893).IsNullish ? R.Sub(R.Sub(R.Sub(R.Add(cy_1882, ch_1884), B_1893), R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_mb))), hh_1902) : (!(R.Get(it_1885, KG.k_sy)).IsNullish ? R.Add(R.Get(it_1885, KG.k_sy), R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_mt))) : R.Add(cy_1882, R.Call(__mnum_209, V.Undef, R.Get(E_1887, KG.k_mt))))));
#line 881 "platform"
if ((((!(T_1892).IsNullish && !(B_1893).IsNullish) && R.SEq(R.Get(E_1887, KG.k_mt), ((V)"auto"))) && R.SEq(R.Get(E_1887, KG.k_mb), ((V)"auto"))))
{
#line 881 "platform"
y_1903 = R.Add(R.Add(cy_1882, T_1892), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Div(R.Sub(R.Sub(R.Sub(ch_1884, T_1892), B_1893), hh_1902), ((V)2))));
}
#line 882 "platform"
R.Call(__shiftBox_218, V.Undef, e_1880, R.Sub(x_1899, R.Get(b_1901, KG.k_bx)), R.Sub(y_1903, R.Get(b_1901, KG.k_by)));
return V.Undef;
}));
#line 883 "platform"
__shiftBox_218 = R.Ctor(R.Fn("__shiftBox", 3, (V th3893, V e_1906, V dx_1907, V dy_1908) => {
V st_1909 = default;
#line 883 "platform"
if ((!R.T(dx_1907) && !R.T(dy_1908)))
{
#line 883 "platform"
return V.Undef;
}
#line 883 "platform"
st_1909 = ((V)R.Arr(e_1906));
#line 883 "platform"
while (R.T(R.Get(st_1909, KG.k_length)))
{
V n_1910 = default;
V b_1911 = default;
#line 883 "platform"
n_1910 = R.CallM(st_1909, KG.k_pop);
#line 883 "platform"
b_1911 = R.Get(n_1910, KG.k__box);
#line 883 "platform"
if (R.T(b_1911))
{
#line 883 "platform"
R.Set(b_1911, KG.k_bx, R.Add(R.Get(b_1911, KG.k_bx), dx_1907));
#line 883 "platform"
R.Set(b_1911, KG.k_by, R.Add(R.Get(b_1911, KG.k_by), dy_1908));
#line 883 "platform"
if (R.T(R.Get(b_1911, KG.k_lines)))
{
#line 883 "platform"
{
foreach (V _it3894 in R.Iter(R.Get(b_1911, KG.k_lines)))
{
V ln_1912 = default;
ln_1912 = _it3894;
{
#line 883 "platform"
R.Set(ln_1912, KG.k_y, R.Add(R.Get(ln_1912, KG.k_y), dy_1908));
#line 883 "platform"
{
foreach (V _it3895 in R.Iter(R.Get(ln_1912, KG.k_frags)))
{
V f_1913 = default;
f_1913 = _it3895;
{
#line 883 "platform"
if (!(R.Get(f_1913, KG.k_x)).IsUndef)
{
#line 883 "platform"
R.Set(f_1913, KG.k_x, R.Add(R.Get(f_1913, KG.k_x), dx_1907));
#line 883 "platform"
R.Set(f_1913, KG.k_y, R.Add(R.Get(f_1913, KG.k_y), dy_1908));
}
}
}
}
}
}
}
}
#line 883 "platform"
if (R.T(R.Get(b_1911, KG.k_anonLines)))
{
#line 883 "platform"
{
foreach (V _it3896 in R.Iter(R.Get(b_1911, KG.k_anonLines)))
{
V L_1914 = default;
L_1914 = _it3896;
{
#line 883 "platform"
if (R.T(L_1914))
{
#line 883 "platform"
{
foreach (V _it3897 in R.Iter(L_1914))
{
V ln_1915 = default;
ln_1915 = _it3897;
{
#line 883 "platform"
R.Set(ln_1915, KG.k_y, R.Add(R.Get(ln_1915, KG.k_y), dy_1908));
#line 883 "platform"
{
foreach (V _it3898 in R.Iter(R.Get(ln_1915, KG.k_frags)))
{
V f_1916 = default;
f_1916 = _it3898;
{
#line 883 "platform"
if (!(R.Get(f_1916, KG.k_x)).IsUndef)
{
#line 883 "platform"
R.Set(f_1916, KG.k_x, R.Add(R.Get(f_1916, KG.k_x), dx_1907));
#line 883 "platform"
R.Set(f_1916, KG.k_y, R.Add(R.Get(f_1916, KG.k_y), dy_1908));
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
if (!(R.Get(b_1911, KG.k_contentBottom)).IsNullish)
{
#line 883 "platform"
R.Set(b_1911, KG.k_contentBottom, R.Add(R.Get(b_1911, KG.k_contentBottom), dy_1908));
}
#line 883 "platform"
if (!(R.Get(b_1911, KG.k_contentRight)).IsNullish)
{
#line 883 "platform"
R.Set(b_1911, KG.k_contentRight, R.Add(R.Get(b_1911, KG.k_contentRight), dx_1907));
}
}
#line 883 "platform"
{
foreach (V _it3899 in R.Iter(R.Get(n_1910, KG.k_childNodes)))
{
V c_1917 = default;
c_1917 = _it3899;
{
#line 883 "platform"
if (((R.SEq(R.Get(c_1917, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_1917, KG.k__box))) && !(R.T(R.Get(c_1917, KG.k__cs)) && R.SEq(R.Get(R.Get(c_1917, KG.k__cs), KG.k_position), ((V)"fixed")))))
{
#line 883 "platform"
R.CallM(st_1909, KG.k_push, c_1917);
}
}
}
}
}
return V.Undef;
}));
#line 886 "platform"
__layoutBlockLevel_219 = R.Ctor(R.Fn("__layoutBlockLevel", 6, (V th3900, V e_1918, V x_1919, V y_1920, V cbW_1921, V cbH_1922, V o_1923) => {
V _t3901 = default, _t3902 = default;
V cs_1924 = default;
V E_1925 = default;
V w_1926 = default;
V ml_1927 = default;
V mr_1928 = default;
V mt_1929 = default;
V mb_1930 = default;
V bx_1931 = default;
V by_1932 = default;
V cx_1933 = default;
V cy_1934 = default;
V cw_1935 = default;
V hSpec_1936 = default;
V chDef_1937 = default;
V box_1938 = default;
V positioned_1939 = default;
V holder_1940 = default;
V vp_1941 = default;
V contentH_1942 = default;
V inner_1943 = default;
V h_1944 = default;
#line 886 "platform"
o_1923 = (R.T(_t3901 = o_1923) ? _t3901 : ((V)JsObject.New()));
#line 886 "platform"
cs_1924 = R.Get(e_1918, KG.k__cs);
#line 886 "platform"
E_1925 = (R.T(_t3902 = R.Get(o_1923, KG.k_E)) ? _t3902 : R.Call(__edges_208, V.Undef, e_1918, cs_1924, cbW_1921));
#line 887 "platform"
w_1926 = (!(R.Get(o_1923, KG.k_forceW)).IsNullish ? R.Get(o_1923, KG.k_forceW) : V.Null);
#line 888 "platform"
if ((w_1926).IsNullish)
{
#line 888 "platform"
w_1926 = R.Call(__specW_210, V.Undef, e_1918, cs_1924, cbW_1921, E_1925);
#line 888 "platform"
if (((w_1926).IsNullish && R.T(R.Call(__isReplaced_205, V.Undef, e_1918))))
{
#line 888 "platform"
w_1926 = R.Get(R.Call(__replacedSize_221, V.Undef, e_1918, cs_1924, E_1925, cbW_1921, cbH_1922), KG.k_w);
}
#line 889 "platform"
if (((w_1926).IsNullish && R.T(R.Get(o_1923, KG.k_shrink))))
{
V ii_1945 = default;
V avail_1946 = default;
#line 889 "platform"
ii_1945 = R.Call(__intrinsic_223, V.Undef, e_1918);
#line 889 "platform"
avail_1946 = R.Sub(R.Sub((!(R.Get(o_1923, KG.k_availW)).IsNullish ? R.Get(o_1923, KG.k_availW) : cbW_1921), R.Call(__mnum_209, V.Undef, R.Get(E_1925, KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(E_1925, KG.k_mr)));
#line 889 "platform"
w_1926 = R.CallM(GL.c_Math.Get(), KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(ii_1945, KG.k_min), avail_1946), R.Get(ii_1945, KG.k_max));
}
#line 890 "platform"
if ((w_1926).IsNullish)
{
V ar_1947 = default;
V sh_1948 = default;
#line 890 "platform"
ar_1947 = R.Call(__aspect_214, V.Undef, cs_1924);
#line 890 "platform"
sh_1948 = R.Call(__specH_211, V.Undef, e_1918, cs_1924, cbH_1922, E_1925);
#line 890 "platform"
if (((R.T(ar_1947) && !(sh_1948).IsNullish) && !R.T(R.Get(o_1923, KG.k_stretchW))))
{
#line 890 "platform"
w_1926 = R.Mul(sh_1948, ar_1947);
}
else
{
#line 890 "platform"
w_1926 = R.Sub(R.Sub(cbW_1921, R.Call(__mnum_209, V.Undef, R.Get(E_1925, KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(E_1925, KG.k_mr)));
}
}
#line 891 "platform"
w_1926 = R.Call(__clampW_212, V.Undef, w_1926, cs_1924, cbW_1921, E_1925);
}
#line 893 "platform"
ml_1927 = R.Get(E_1925, KG.k_ml);
mr_1928 = R.Get(E_1925, KG.k_mr);
#line 893 "platform"
if ((!R.T(R.Get(o_1923, KG.k_noAutoMargin)) && !R.T(R.Get(o_1923, KG.k_abs))))
{
V free_1949 = default;
#line 893 "platform"
free_1949 = R.Sub(R.Sub(R.Sub(cbW_1921, w_1926), R.Call(__mnum_209, V.Undef, ml_1927)), R.Call(__mnum_209, V.Undef, mr_1928));
#line 893 "platform"
if ((R.SEq(ml_1927, ((V)"auto")) && R.SEq(mr_1928, ((V)"auto"))))
{
#line 893 "platform"
ml_1927 = (mr_1928 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Div(free_1949, ((V)2))));
}
else
{
#line 893 "platform"
if (R.SEq(ml_1927, ((V)"auto")))
{
#line 893 "platform"
ml_1927 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), free_1949);
}
else
{
#line 893 "platform"
if (R.SEq(mr_1928, ((V)"auto")))
{
#line 893 "platform"
mr_1928 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), free_1949);
}
}
}
}
#line 894 "platform"
ml_1927 = R.Call(__mnum_209, V.Undef, ml_1927);
#line 894 "platform"
mr_1928 = R.Call(__mnum_209, V.Undef, mr_1928);
#line 894 "platform"
mt_1929 = R.Call(__mnum_209, V.Undef, R.Get(E_1925, KG.k_mt));
mb_1930 = R.Call(__mnum_209, V.Undef, R.Get(E_1925, KG.k_mb));
#line 895 "platform"
bx_1931 = R.Add(x_1919, ml_1927);
by_1932 = R.Add(y_1920, mt_1929);
#line 895 "platform"
cx_1933 = R.Add(R.Add(bx_1931, R.Get(E_1925, KG.k_bl)), R.Get(E_1925, KG.k_pl));
cy_1934 = R.Add(R.Add(by_1932, R.Get(E_1925, KG.k_bt)), R.Get(E_1925, KG.k_pt));
#line 895 "platform"
cw_1935 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(R.Sub(R.Sub(w_1926, R.Get(E_1925, KG.k_bl)), R.Get(E_1925, KG.k_br)), R.Get(E_1925, KG.k_pl)), R.Get(E_1925, KG.k_pr)));
#line 896 "platform"
hSpec_1936 = (!(R.Get(o_1923, KG.k_forceH)).IsNullish ? R.Get(o_1923, KG.k_forceH) : R.Call(__specH_211, V.Undef, e_1918, cs_1924, cbH_1922, E_1925));
#line 897 "platform"
if ((hSpec_1936).IsNullish)
{
V ar_1950 = default;
#line 897 "platform"
ar_1950 = R.Call(__aspect_214, V.Undef, cs_1924);
#line 897 "platform"
if ((R.T(ar_1950) && !R.T(R.Get(o_1923, KG.k_forceHauto))))
{
#line 897 "platform"
hSpec_1936 = R.Div(w_1926, ar_1950);
}
}
#line 898 "platform"
if (((hSpec_1936).IsNullish && R.T(R.Call(__isReplaced_205, V.Undef, e_1918))))
{
#line 898 "platform"
hSpec_1936 = R.Get(R.CallN(__replacedSize_221, V.Undef, e_1918, cs_1924, E_1925, cbW_1921, cbH_1922, w_1926), KG.k_h);
}
#line 899 "platform"
if ((!(hSpec_1936).IsNullish && (R.Get(o_1923, KG.k_forceH)).IsNullish))
{
#line 899 "platform"
hSpec_1936 = R.Call(__clampH_213, V.Undef, hSpec_1936, cs_1924, cbH_1922, E_1925);
}
#line 900 "platform"
chDef_1937 = (!(hSpec_1936).IsNullish ? R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(R.Sub(R.Sub(hSpec_1936, R.Get(E_1925, KG.k_bt)), R.Get(E_1925, KG.k_bb)), R.Get(E_1925, KG.k_pt)), R.Get(E_1925, KG.k_pb))) : V.Null);
#line 901 "platform"
box_1938 = ((V)JsObject.New().P(KG.k_bx, bx_1931).P(KG.k_by, by_1932).P(KG.k_bw, w_1926).P(KG.k_bh, ((V)0)).P(KG.k_ml, ml_1927).P(KG.k_mr, mr_1928).P(KG.k_mt, mt_1929).P(KG.k_mb, mb_1930).P(KG.k_blw, R.Get(E_1925, KG.k_bl)).P(KG.k_brw, R.Get(E_1925, KG.k_br)).P(KG.k_btw, R.Get(E_1925, KG.k_bt)).P(KG.k_bbw, R.Get(E_1925, KG.k_bb)).P(KG.k_pl, R.Get(E_1925, KG.k_pl)).P(KG.k_pr, R.Get(E_1925, KG.k_pr)).P(KG.k_pt, R.Get(E_1925, KG.k_pt)).P(KG.k_pb, R.Get(E_1925, KG.k_pb)).P(KG.k_cw, ((V)0)).P(KG.k_ch, ((V)0)).P(KG.k_pw, ((V)0)).P(KG.k_ph, ((V)0)).P(KG.k_lines, V.Null).P(KG.k_baseline, V.Null));
#line 902 "platform"
R.Set(e_1918, KG.k__box, box_1938);
#line 903 "platform"
positioned_1939 = V.Bool(R.SNe(R.Get(cs_1924, KG.k_position), ((V)"static")));
#line 903 "platform"
holder_1940 = (R.T(positioned_1939) ? ((V)JsObject.New().P(KG.k_el, e_1918).P(KG.k_abs, ((V)R.Arr()))) : V.Null);
#line 903 "platform"
vp_1941 = R.Get(o_1923, KG.k_vp);
#line 904 "platform"
if (R.T(holder_1940))
{
#line 904 "platform"
R.CallM(__absQ_190, KG.k_push, holder_1940);
}
#line 905 "platform"
contentH_1942 = ((V)0);
#line 905 "platform"
inner_1943 = (R.T(R.Call(__isReplaced_205, V.Undef, e_1918)) ? ((V)"replaced") : R.Call(__inner_206, V.Undef, cs_1924));
#line 906 "platform"
if (R.SEq(inner_1943, ((V)"flex")))
{
#line 906 "platform"
contentH_1942 = R.CallN(__layoutFlex_241, V.Undef, e_1918, cs_1924, cx_1933, cy_1934, cw_1935, chDef_1937, box_1938);
}
else
{
#line 907 "platform"
if (R.SEq(inner_1943, ((V)"grid")))
{
#line 907 "platform"
contentH_1942 = R.CallN(__layoutGrid_253, V.Undef, e_1918, cs_1924, cx_1933, cy_1934, cw_1935, chDef_1937, box_1938);
}
else
{
#line 908 "platform"
if (R.SEq(inner_1943, ((V)"flow")))
{
#line 908 "platform"
contentH_1942 = R.CallN(__layoutFlow_227, V.Undef, e_1918, cs_1924, cx_1933, cy_1934, cw_1935, chDef_1937, box_1938);
}
else
{
#line 909 "platform"
contentH_1942 = ((V)0);
}
}
}
#line 910 "platform"
h_1944 = (!(hSpec_1936).IsNullish ? hSpec_1936 : R.Call(__clampH_213, V.Undef, R.Add(R.Add(R.Add(R.Add(contentH_1942, R.Get(E_1925, KG.k_pt)), R.Get(E_1925, KG.k_pb)), R.Get(E_1925, KG.k_bt)), R.Get(E_1925, KG.k_bb)), cs_1924, cbH_1922, E_1925));
#line 911 "platform"
R.Set(box_1938, KG.k_bh, h_1944);
#line 911 "platform"
R.Set(box_1938, KG.k_pw, R.Sub(R.Sub(w_1926, R.Get(E_1925, KG.k_bl)), R.Get(E_1925, KG.k_br)));
#line 911 "platform"
R.Set(box_1938, KG.k_ph, R.Sub(R.Sub(h_1944, R.Get(E_1925, KG.k_bt)), R.Get(E_1925, KG.k_bb)));
#line 911 "platform"
R.Set(box_1938, KG.k_cwid, cw_1935);
#line 911 "platform"
R.Set(box_1938, KG.k_chei, R.Sub(R.Sub(R.Sub(R.Sub(h_1944, R.Get(E_1925, KG.k_bt)), R.Get(E_1925, KG.k_bb)), R.Get(E_1925, KG.k_pt)), R.Get(E_1925, KG.k_pb)));
#line 913 "platform"
R.Set(box_1938, KG.k_ch, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(box_1938, KG.k_ph), R.Add((!(R.Get(box_1938, KG.k_contentBottom)).IsNullish ? R.Sub(R.Get(box_1938, KG.k_contentBottom), R.Add(by_1932, R.Get(E_1925, KG.k_bt))) : R.Add(R.Add(contentH_1942, R.Get(E_1925, KG.k_pt)), R.Get(E_1925, KG.k_pb))), R.Mul(R.Get(E_1925, KG.k_pb), ((V)0)))));
#line 913 "platform"
R.Set(box_1938, KG.k_cw, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(box_1938, KG.k_pw), (!(R.Get(box_1938, KG.k_contentRight)).IsNullish ? R.Sub(R.Get(box_1938, KG.k_contentRight), R.Add(bx_1931, R.Get(E_1925, KG.k_bl))) : ((V)0))));
#line 914 "platform"
if ((R.T(R.Get(e_1918, KG.k__peAbs)) && R.T(holder_1940)))
{
#line 914 "platform"
{
foreach (V _it3903 in R.Iter(R.Get(e_1918, KG.k__peAbs)))
{
V pe_1951 = default;
pe_1951 = _it3903;
{
#line 914 "platform"
R.CallM(R.Get(holder_1940, KG.k_abs), KG.k_push, ((V)JsObject.New().P(KG.k_el, pe_1951).P(KG.k_sx, cx_1933).P(KG.k_sy, cy_1934)));
}
}
}
}
#line 915 "platform"
if (R.T(holder_1940))
{
#line 915 "platform"
R.CallM(__absQ_190, KG.k_pop);
#line 915 "platform"
R.Call(__flushAbs_216, V.Undef, holder_1940, R.Add(bx_1931, R.Get(E_1925, KG.k_bl)), R.Add(by_1932, R.Get(E_1925, KG.k_bt)), R.Get(box_1938, KG.k_pw), R.Get(box_1938, KG.k_ph));
}
#line 916 "platform"
if (R.T(vp_1941))
{
#line 916 "platform"
R.Call(__flushAbs_216, V.Undef, vp_1941, ((V)0), ((V)0), GL.c_innerWidth.Get(), GL.c_innerHeight.Get());
}
#line 917 "platform"
if (R.SEq(R.Get(cs_1924, KG.k_position), ((V)"relative")))
{
V c_1952 = default;
V L_1953 = default;
V R_1954 = default;
V T_1955 = default;
V B_1956 = default;
V dx_1957 = default;
V dy_1958 = default;
#line 917 "platform"
c_1952 = ((V)JsObject.New().P(KG.k_pct, cbW_1921).P(KG.k_fs, R.Get(cs_1924, KG.k___fs)));
#line 917 "platform"
L_1953 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1924, KG.k_left), c_1952);
R_1954 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1924, KG.k_right), c_1952);
T_1955 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1924, KG.k_top), ((V)JsObject.New().P(KG.k_pct, cbH_1922).P(KG.k_fs, R.Get(cs_1924, KG.k___fs))));
B_1956 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1924, KG.k_bottom), ((V)JsObject.New().P(KG.k_pct, cbH_1922).P(KG.k_fs, R.Get(cs_1924, KG.k___fs))));
#line 917 "platform"
dx_1957 = (!(L_1953).IsNullish ? L_1953 : (!(R_1954).IsNullish ? R.Neg(R_1954) : ((V)0)));
dy_1958 = (!(T_1955).IsNullish ? T_1955 : (!(B_1956).IsNullish ? R.Neg(B_1956) : ((V)0)));
#line 917 "platform"
if ((R.T(dx_1957) || R.T(dy_1958)))
{
#line 917 "platform"
R.Set(box_1938, KG.k__relDx, dx_1957);
#line 917 "platform"
R.Set(box_1938, KG.k__relDy, dy_1958);
}
}
#line 919 "platform"
if (R.Gt(R.Get(e_1918, KG.k_scrollTop_), ((V)0)))
{
V mx_1959 = default;
#line 919 "platform"
mx_1959 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Get(box_1938, KG.k_ch), R.Get(box_1938, KG.k_ph)));
#line 919 "platform"
if (R.Gt(R.Get(e_1918, KG.k_scrollTop_), mx_1959))
{
#line 919 "platform"
R.Set(e_1918, KG.k_scrollTop_, mx_1959);
}
}
#line 920 "platform"
if (R.Gt(R.Get(e_1918, KG.k_scrollLeft_), ((V)0)))
{
V mx_1960 = default;
#line 920 "platform"
mx_1960 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Get(box_1938, KG.k_cw), R.Get(box_1938, KG.k_pw)));
#line 920 "platform"
if (R.Gt(R.Get(e_1918, KG.k_scrollLeft_), mx_1960))
{
#line 920 "platform"
R.Set(e_1918, KG.k_scrollLeft_, mx_1960);
}
}
#line 921 "platform"
return box_1938;
return V.Undef;
}));
#line 922 "platform"
__applyRel_220 = R.Ctor(R.Fn("__applyRel", 0, (V th3904) => {
return V.Undef;
}));
#line 924 "platform"
__replacedSize_221 = R.Ctor(R.Fn("__replacedSize", 6, (V th3905, V e_1961, V cs_1962, V E_1963, V cbW_1964, V cbH_1965, V forcedW_1966) => {
V _t3906 = default;
V t_1967 = default;
V iw_1968 = default;
V ih_1969 = default;
#line 924 "platform"
t_1967 = R.Get(e_1961, KG.k__tag);
#line 924 "platform"
iw_1968 = ((V)300);
ih_1969 = ((V)150);
#line 925 "platform"
if (R.SEq(t_1967, ((V)"canvas")))
{
#line 925 "platform"
iw_1968 = R.Get(e_1961, KG.k_width);
#line 925 "platform"
ih_1969 = R.Get(e_1961, KG.k_height);
}
else
{
#line 925 "platform"
if (R.SEq(t_1967, ((V)"svg")))
{
V vb_1970 = default;
V aw_1971 = default;
V ah_1972 = default;
#line 925 "platform"
vb_1970 = R.CallM(R.CallM((R.T(_t3906 = R.CallM(e_1961, KG.k_getAttribute, ((V)"viewbox"))) ? _t3906 : ((V)"")), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_map, GL.c_Number.Get());
#line 925 "platform"
aw_1971 = R.CallM(e_1961, KG.k_getAttribute, ((V)"width"));
ah_1972 = R.CallM(e_1961, KG.k_getAttribute, ((V)"height"));
#line 925 "platform"
if ((R.T(aw_1971) && R.T(ah_1972)))
{
#line 925 "platform"
iw_1968 = R.Call(GL.c_parseFloat.Get(), V.Undef, aw_1971);
#line 925 "platform"
ih_1969 = R.Call(GL.c_parseFloat.Get(), V.Undef, ah_1972);
}
else
{
#line 925 "platform"
if ((R.SEq(R.Get(vb_1970, KG.k_length), ((V)4)) && R.T(R.GetI(vb_1970, ((V)2)))))
{
#line 925 "platform"
iw_1968 = ((V)300);
#line 925 "platform"
ih_1969 = R.Div(R.Mul(((V)300), R.GetI(vb_1970, ((V)3))), R.GetI(vb_1970, ((V)2)));
}
}
}
else
{
#line 926 "platform"
if (R.SEq(t_1967, ((V)"input")))
{
V ty_1973 = default;
#line 926 "platform"
ty_1973 = R.Get(e_1961, KG.k_type);
#line 926 "platform"
if (R.SEq(ty_1973, ((V)"range")))
{
#line 926 "platform"
iw_1968 = ((V)129);
#line 926 "platform"
ih_1969 = ((V)16);
}
else
{
#line 926 "platform"
if ((R.SEq(ty_1973, ((V)"checkbox")) || R.SEq(ty_1973, ((V)"radio"))))
{
#line 926 "platform"
iw_1968 = ((V)13);
#line 926 "platform"
ih_1969 = ((V)13);
}
else
{
V fm_1974 = default;
#line 926 "platform"
fm_1974 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, cs_1962));
#line 926 "platform"
iw_1968 = R.Add(R.Add(R.Add(R.Add(R.Mul(R.Call(__textW_200, V.Undef, R.Call(__fontOf_196, V.Undef, cs_1962), ((V)"x"), ((V)0)), ((V)20)), R.Get(E_1963, KG.k_pl)), R.Get(E_1963, KG.k_pr)), R.Get(E_1963, KG.k_bl)), R.Get(E_1963, KG.k_br));
#line 926 "platform"
ih_1969 = R.Add(R.Add(R.Add(R.Add(R.CallM(GL.c_Math.Get(), KG.k_round, R.Call(__lineHeight_199, V.Undef, R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), cs_1962, ((V)JsObject.New().P(KG.k105_line_u2dheight, ((V)"normal")))), fm_1974)), R.Get(E_1963, KG.k_pt)), R.Get(E_1963, KG.k_pb)), R.Get(E_1963, KG.k_bt)), R.Get(E_1963, KG.k_bb));
#line 926 "platform"
return R.CallN(__sizeWithSpec_222, V.Undef, cs_1962, E_1963, cbW_1964, cbH_1965, iw_1968, ih_1969, forcedW_1966, V.True);
}
}
}
else
{
#line 927 "platform"
if (R.SEq(t_1967, ((V)"select")))
{
V f_1975 = default;
V mw_1976 = default;
V fm_1977 = default;
#line 927 "platform"
f_1975 = R.Call(__fontOf_196, V.Undef, cs_1962);
#line 927 "platform"
mw_1976 = ((V)0);
#line 927 "platform"
{
foreach (V _it3907 in R.Iter(R.Get(e_1961, KG.k_options)))
{
V op_1978 = default;
op_1978 = _it3907;
{
#line 927 "platform"
mw_1976 = R.CallM(GL.c_Math.Get(), KG.k_max, mw_1976, R.Call(__textW_200, V.Undef, f_1975, R.Get(op_1978, KG.k_textContent), ((V)0)));
}
}
}
#line 927 "platform"
fm_1977 = R.Call(__fontMetrics_198, V.Undef, f_1975);
#line 927 "platform"
iw_1968 = R.Add(R.Add(R.Add(R.Add(R.Add(mw_1976, ((V)24)), R.Get(E_1963, KG.k_pl)), R.Get(E_1963, KG.k_pr)), R.Get(E_1963, KG.k_bl)), R.Get(E_1963, KG.k_br));
#line 927 "platform"
ih_1969 = R.Add(R.Add(R.Add(R.Add(R.Add(R.CallM(GL.c_Math.Get(), KG.k_round, R.Add(R.Get(fm_1977, KG.k_asc), R.Get(fm_1977, KG.k_desc))), ((V)4)), R.Get(E_1963, KG.k_pt)), R.Get(E_1963, KG.k_pb)), R.Get(E_1963, KG.k_bt)), R.Get(E_1963, KG.k_bb));
#line 927 "platform"
return R.CallN(__sizeWithSpec_222, V.Undef, cs_1962, E_1963, cbW_1964, cbH_1965, iw_1968, ih_1969, forcedW_1966, V.True);
}
else
{
#line 928 "platform"
if (R.SEq(t_1967, ((V)"textarea")))
{
#line 928 "platform"
iw_1968 = ((V)180);
#line 928 "platform"
ih_1969 = ((V)36);
}
}
}
}
}
#line 929 "platform"
return R.CallN(__sizeWithSpec_222, V.Undef, cs_1962, E_1963, cbW_1964, cbH_1965, R.Add(R.Add(R.Add(R.Add(iw_1968, R.Get(E_1963, KG.k_pl)), R.Get(E_1963, KG.k_pr)), R.Get(E_1963, KG.k_bl)), R.Get(E_1963, KG.k_br)), R.Add(R.Add(R.Add(R.Add(ih_1969, R.Get(E_1963, KG.k_pt)), R.Get(E_1963, KG.k_pb)), R.Get(E_1963, KG.k_bt)), R.Get(E_1963, KG.k_bb)), forcedW_1966, V.False, iw_1968, ih_1969);
return V.Undef;
}));
#line 930 "platform"
__sizeWithSpec_222 = R.Ctor(R.Fn("__sizeWithSpec", 10, (V th3908, V[] args3908) => {
V _t3909 = default;
V cs_1979 = default;
V E_1980 = default;
V cbW_1981 = default;
V cbH_1982 = default;
V iwB_1983 = default;
V ihB_1984 = default;
V forcedW_1985 = default;
V isBorderBoxIntrinsic_1986 = default;
V iw_1987 = default;
V ih_1988 = default;
V ex_1989 = default;
V ey_1990 = default;
V w_1991 = default;
V h_1992 = default;
V ar_1993 = default;
cs_1979 = R.Arg(args3908, 0);
E_1980 = R.Arg(args3908, 1);
cbW_1981 = R.Arg(args3908, 2);
cbH_1982 = R.Arg(args3908, 3);
iwB_1983 = R.Arg(args3908, 4);
ihB_1984 = R.Arg(args3908, 5);
forcedW_1985 = R.Arg(args3908, 6);
isBorderBoxIntrinsic_1986 = R.Arg(args3908, 7);
iw_1987 = R.Arg(args3908, 8);
ih_1988 = R.Arg(args3908, 9);
#line 930 "platform"
ex_1989 = R.Add(R.Add(R.Add(R.Get(E_1980, KG.k_pl), R.Get(E_1980, KG.k_pr)), R.Get(E_1980, KG.k_bl)), R.Get(E_1980, KG.k_br));
ey_1990 = R.Add(R.Add(R.Add(R.Get(E_1980, KG.k_pt), R.Get(E_1980, KG.k_pb)), R.Get(E_1980, KG.k_bt)), R.Get(E_1980, KG.k_bb));
#line 930 "platform"
w_1991 = (!(forcedW_1985).IsNullish ? forcedW_1985 : R.Call(__specW_210, V.Undef, V.Null, cs_1979, cbW_1981, E_1980));
h_1992 = R.Call(__specH_211, V.Undef, V.Null, cs_1979, cbH_1982, E_1980);
#line 931 "platform"
ar_1993 = (R.T(_t3909 = R.Call(__aspect_214, V.Undef, cs_1979)) ? _t3909 : ((R.T(iw_1987) && R.T(ih_1988)) ? R.Div(iw_1987, ih_1988) : V.Null));
#line 932 "platform"
if (((w_1991).IsNullish && (h_1992).IsNullish))
{
#line 932 "platform"
w_1991 = iwB_1983;
#line 932 "platform"
h_1992 = ihB_1984;
}
else
{
#line 932 "platform"
if ((w_1991).IsNullish)
{
#line 932 "platform"
w_1991 = (R.T(ar_1993) ? R.Add(R.Mul(R.Sub(h_1992, ey_1990), ar_1993), ex_1989) : iwB_1983);
}
else
{
#line 932 "platform"
if ((h_1992).IsNullish)
{
#line 932 "platform"
h_1992 = ((R.T(ar_1993) && !R.T(isBorderBoxIntrinsic_1986)) ? R.Add(R.Div(R.Sub(w_1991, ex_1989), ar_1993), ey_1990) : ihB_1984);
}
}
}
#line 933 "platform"
return ((V)JsObject.New().P(KG.k_w, R.Call(__clampW_212, V.Undef, w_1991, cs_1979, cbW_1981, E_1980)).P(KG.k_h, R.Call(__clampH_213, V.Undef, h_1992, cs_1979, cbH_1982, E_1980)));
return V.Undef;
}));
#line 935 "platform"
__intrinsic_223 = R.Ctor(R.Fn("__intrinsic", 1, (V th3910, V e_1994) => {
V r_1995 = default;
#line 935 "platform"
r_1995 = R.CallM(__icache_192, KG.k_get, e_1994);
#line 935 "platform"
if (R.T(r_1995))
{
#line 935 "platform"
return r_1995;
}
#line 935 "platform"
r_1995 = R.Call(__intrinsic0_224, V.Undef, e_1994);
#line 935 "platform"
R.CallM(__icache_192, KG.k_set, e_1994, r_1995);
#line 935 "platform"
return r_1995;
return V.Undef;
}));
#line 936 "platform"
__intrinsic0_224 = R.Ctor(R.Fn("__intrinsic0", 1, (V th3911, V e_1996) => {
V _t3912 = default, _t3913 = default, _t3914 = default, _t3919 = default;
V cs_1997 = default;
V E_1998 = default;
V ex_1999 = default;
V sw_2000 = default;
V inner_2001 = default;
V mn_2002 = default;
V mx_2003 = default;
V r_2004 = default;
#line 936 "platform"
cs_1997 = R.Get(e_1996, KG.k__cs);
#line 936 "platform"
E_1998 = R.Call(__edges_208, V.Undef, e_1996, cs_1997, ((V)0));
#line 936 "platform"
ex_1999 = R.Add(R.Add(R.Add(R.Get(E_1998, KG.k_pl), R.Get(E_1998, KG.k_pr)), R.Get(E_1998, KG.k_bl)), R.Get(E_1998, KG.k_br));
#line 937 "platform"
sw_2000 = R.Call(__specW_210, V.Undef, e_1996, cs_1997, V.Null, E_1998);
#line 937 "platform"
if (!(sw_2000).IsNullish)
{
V v_2005 = default;
#line 937 "platform"
v_2005 = R.Call(__clampW_212, V.Undef, sw_2000, cs_1997, V.Null, E_1998);
#line 937 "platform"
return ((V)JsObject.New().P(KG.k_min, v_2005).P(KG.k_max, v_2005));
}
#line 938 "platform"
if (R.T(R.Call(__isReplaced_205, V.Undef, e_1996)))
{
V s_2006 = default;
V pct_2007 = default;
#line 938 "platform"
s_2006 = R.Call(__replacedSize_221, V.Undef, e_1996, cs_1997, E_1998, V.Null, V.Null);
#line 938 "platform"
pct_2007 = (R.T(_t3912 = R.CallM(((V)R.Re("%", "")), KG.k_test, (R.T(_t3913 = R.Get(cs_1997, KG.k_width)) ? _t3913 : ((V)"")))) ? _t3912 : R.CallM(((V)R.Re("%", "")), KG.k_test, (R.T(_t3914 = R.Get(cs_1997, KG.k194_max_u2dwidth)) ? _t3914 : ((V)""))));
#line 938 "platform"
return ((V)JsObject.New().P(KG.k_min, (R.T(pct_2007) ? ex_1999 : R.Get(s_2006, KG.k_w))).P(KG.k_max, R.Get(s_2006, KG.k_w)));
}
#line 939 "platform"
inner_2001 = R.Call(__inner_206, V.Undef, cs_1997);
#line 939 "platform"
mn_2002 = ((V)0);
mx_2003 = ((V)0);
#line 940 "platform"
if (R.SEq(inner_2001, ((V)"flex")))
{
V col_2008 = default;
V wrap_2009 = default;
V gap_2010 = default;
V items_2011 = default;
V n_2012 = default;
#line 940 "platform"
col_2008 = R.CallM(((V)R.Re("column", "")), KG.k_test, R.Get(cs_1997, KG.k243_flex_u2ddirecti));
#line 940 "platform"
wrap_2009 = V.Bool(R.SNe(R.Get(cs_1997, KG.k244_flex_u2dwrap), ((V)"nowrap")));
#line 940 "platform"
gap_2010 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_1997, KG.k245_column_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_1997, KG.k245_column_u2dgap)), ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_1997, KG.k___fs))));
#line 940 "platform"
items_2011 = R.Call(__flexItems_240, V.Undef, e_1996);
#line 940 "platform"
n_2012 = ((V)0);
#line 941 "platform"
{
foreach (V _it3915 in R.Iter(items_2011))
{
V it_2013 = default;
it_2013 = _it3915;
{
V ii_2014 = default;
#line 941 "platform"
ii_2014 = (R.T(R.Get(it_2013, KG.k_anon)) ? R.Call(__inlineIntrinsic_226, V.Undef, R.Get(it_2013, KG.k_nodes), cs_1997, e_1996) : R.Call(__outerIntrinsic_225, V.Undef, R.Get(it_2013, KG.k_el)));
#line 941 "platform"
if (R.T(col_2008))
{
#line 941 "platform"
mn_2002 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2002, R.Get(ii_2014, KG.k_min));
#line 941 "platform"
mx_2003 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2003, R.Get(ii_2014, KG.k_max));
}
else
{
#line 941 "platform"
mx_2003 = R.Add(mx_2003, R.Get(ii_2014, KG.k_max));
#line 941 "platform"
if (R.T(wrap_2009))
{
#line 941 "platform"
mn_2002 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2002, R.Get(ii_2014, KG.k_min));
}
else
{
#line 941 "platform"
mn_2002 = R.Add(mn_2002, R.Get(ii_2014, KG.k_min));
}
#line 941 "platform"
R.PostInc(ref n_2012, 1);
}
}
}
}
#line 942 "platform"
if ((!R.T(col_2008) && R.Gt(n_2012, ((V)1))))
{
#line 942 "platform"
mx_2003 = R.Add(mx_2003, R.Mul(gap_2010, R.Sub(n_2012, ((V)1))));
#line 942 "platform"
if (!R.T(wrap_2009))
{
#line 942 "platform"
mn_2002 = R.Add(mn_2002, R.Mul(gap_2010, R.Sub(n_2012, ((V)1))));
}
}
}
else
{
#line 943 "platform"
if (R.SEq(inner_2001, ((V)"grid")))
{
V items_2015 = default;
V cols_2016 = default;
V gap_2017 = default;
V maxItem_2018 = default;
V minItem_2019 = default;
V fixed_2020 = default;
#line 943 "platform"
items_2015 = R.CallM(R.Get(e_1996, KG.k_children), KG.k_filter, ((V)R.Fn("", 1, (V _ath3916, V c_2021) => {
V _t3917 = default, _t3918 = default;
return (R.T(_t3917 = (R.T(_t3918 = R.Get(c_2021, KG.k__cs)) ? V.Bool(R.SNe(R.Get(R.Get(c_2021, KG.k__cs), KG.k_display), ((V)"none"))) : _t3918)) ? V.Bool(!R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2021, KG.k__cs)))) : _t3917);
})));
#line 943 "platform"
cols_2016 = (R.T(_t3919 = R.Call(__gridColCount_251, V.Undef, cs_1997, V.Null)) ? _t3919 : ((V)1));
#line 943 "platform"
gap_2017 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_1997, KG.k245_column_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_1997, KG.k245_column_u2dgap)), ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_1997, KG.k___fs))));
#line 943 "platform"
maxItem_2018 = ((V)0);
minItem_2019 = ((V)0);
#line 943 "platform"
{
foreach (V _it3920 in R.Iter(items_2015))
{
V c_2022 = default;
c_2022 = _it3920;
{
V ii_2023 = default;
#line 943 "platform"
ii_2023 = R.Call(__outerIntrinsic_225, V.Undef, c_2022);
#line 943 "platform"
maxItem_2018 = R.CallM(GL.c_Math.Get(), KG.k_max, maxItem_2018, R.Get(ii_2023, KG.k_max));
#line 943 "platform"
minItem_2019 = R.CallM(GL.c_Math.Get(), KG.k_max, minItem_2019, R.Get(ii_2023, KG.k_min));
}
}
}
#line 944 "platform"
fixed_2020 = R.Call(__gridFixedMin_252, V.Undef, cs_1997);
#line 944 "platform"
mx_2003 = R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(fixed_2020, KG.k_total), R.Add(R.Mul(maxItem_2018, cols_2016), R.Mul(gap_2017, R.Sub(cols_2016, ((V)1)))));
#line 944 "platform"
mn_2002 = R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(fixed_2020, KG.k_total), R.Add(R.Mul(minItem_2019, (R.T(R.Get(fixed_2020, KG.k_autoFill)) ? ((V)1) : cols_2016)), (R.T(R.Get(fixed_2020, KG.k_autoFill)) ? ((V)0) : R.Mul(gap_2017, R.Sub(cols_2016, ((V)1))))));
}
else
{
V ch_2024 = default;
V hasBlock_2025 = default;
#line 945 "platform"
ch_2024 = R.Get(e_1996, KG.k_childNodes);
#line 945 "platform"
hasBlock_2025 = V.False;
#line 945 "platform"
{
foreach (V _it3921 in R.Iter(ch_2024))
{
V c_2026 = default;
c_2026 = _it3921;
{
#line 945 "platform"
if (((((R.SEq(R.Get(c_2026, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_2026, KG.k__cs))) && R.SNe(R.Get(R.Get(c_2026, KG.k__cs), KG.k_display), ((V)"none"))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2026, KG.k__cs)))) && R.T(R.Call(__isBlockLevel_202, V.Undef, R.Get(c_2026, KG.k__cs)))))
{
#line 945 "platform"
hasBlock_2025 = V.True;
#line 945 "platform"
break;
}
}
}
}
#line 946 "platform"
if (R.T(hasBlock_2025))
{
V run_2027 = default;
V flush_2028 = default;
#line 946 "platform"
run_2027 = ((V)R.Arr());
#line 946 "platform"
flush_2028 = ((V)R.Fn("flush", 0, (V _ath3922) => {
#line 946 "platform"
if (R.T(R.Get(run_2027, KG.k_length)))
{
V ii_2029 = default;
#line 946 "platform"
ii_2029 = R.Call(__inlineIntrinsic_226, V.Undef, run_2027, cs_1997, e_1996);
#line 946 "platform"
mn_2002 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2002, R.Get(ii_2029, KG.k_min));
#line 946 "platform"
mx_2003 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2003, R.Get(ii_2029, KG.k_max));
#line 946 "platform"
run_2027 = ((V)R.Arr());
}
return V.Undef;
}));
#line 947 "platform"
{
foreach (V _it3923 in R.Iter(ch_2024))
{
V c_2030 = default;
c_2030 = _it3923;
{
#line 947 "platform"
if (((((R.SEq(R.Get(c_2030, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_2030, KG.k__cs))) && R.SNe(R.Get(R.Get(c_2030, KG.k__cs), KG.k_display), ((V)"none"))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2030, KG.k__cs)))) && R.T(R.Call(__isBlockLevel_202, V.Undef, R.Get(c_2030, KG.k__cs)))))
{
V ii_2031 = default;
#line 947 "platform"
R.Call(flush_2028, V.Undef);
#line 947 "platform"
ii_2031 = R.Call(__outerIntrinsic_225, V.Undef, c_2030);
#line 947 "platform"
mn_2002 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2002, R.Get(ii_2031, KG.k_min));
#line 947 "platform"
mx_2003 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2003, R.Get(ii_2031, KG.k_max));
}
else
{
#line 947 "platform"
R.CallM(run_2027, KG.k_push, c_2030);
}
}
}
}
#line 947 "platform"
R.Call(flush_2028, V.Undef);
}
else
{
V ii_2032 = default;
#line 948 "platform"
ii_2032 = R.Call(__inlineIntrinsic_226, V.Undef, ch_2024, cs_1997, e_1996, R.Get(e_1996, KG.k__pe));
#line 948 "platform"
mn_2002 = R.Get(ii_2032, KG.k_min);
#line 948 "platform"
mx_2003 = R.Get(ii_2032, KG.k_max);
}
}
}
#line 949 "platform"
r_2004 = ((V)JsObject.New().P(KG.k_min, R.Call(__clampW_212, V.Undef, R.Add(mn_2002, ex_1999), cs_1997, V.Null, E_1998)).P(KG.k_max, R.Call(__clampW_212, V.Undef, R.Add(R.CallM(GL.c_Math.Get(), KG.k_max, mn_2002, mx_2003), ex_1999), cs_1997, V.Null, E_1998)));
#line 949 "platform"
return r_2004;
return V.Undef;
}));
#line 950 "platform"
__outerIntrinsic_225 = R.Ctor(R.Fn("__outerIntrinsic", 1, (V th3924, V e_2033) => {
V ii_2034 = default;
V cs_2035 = default;
V E_2036 = default;
V m_2037 = default;
#line 950 "platform"
ii_2034 = R.Call(__intrinsic_223, V.Undef, e_2033);
#line 950 "platform"
cs_2035 = R.Get(e_2033, KG.k__cs);
#line 950 "platform"
E_2036 = R.Call(__edges_208, V.Undef, e_2033, cs_2035, ((V)0));
#line 950 "platform"
m_2037 = R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_2036, KG.k_ml)), R.Call(__mnum_209, V.Undef, R.Get(E_2036, KG.k_mr)));
#line 950 "platform"
return ((V)JsObject.New().P(KG.k_min, R.Add(R.Get(ii_2034, KG.k_min), m_2037)).P(KG.k_max, R.Add(R.Get(ii_2034, KG.k_max), m_2037)));
return V.Undef;
}));
#line 951 "platform"
__inlineIntrinsic_226 = R.Ctor(R.Fn("__inlineIntrinsic", 4, (V th3925, V nodes_2038, V cs_2039, V owner_2040, V pe_2041) => {
V pieces_2042 = default;
V mn_2043 = default;
V mx_2044 = default;
V cur_2045 = default;
V word_2046 = default;
#line 952 "platform"
pieces_2042 = R.Call(__inlinePieces_230, V.Undef, nodes_2038, cs_2039, owner_2040, pe_2041, V.True);
#line 952 "platform"
mn_2043 = ((V)0);
mx_2044 = ((V)0);
cur_2045 = ((V)0);
word_2046 = ((V)0);
#line 953 "platform"
{
foreach (V _it3926 in R.Iter(pieces_2042))
{
V p_2047 = default;
p_2047 = _it3926;
{
#line 953 "platform"
if (R.SEq(R.Get(p_2047, KG.k_t), ((V)"br")))
{
#line 953 "platform"
mx_2044 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2044, cur_2045);
#line 953 "platform"
cur_2045 = ((V)0);
#line 953 "platform"
mn_2043 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2043, word_2046);
#line 953 "platform"
word_2046 = ((V)0);
#line 953 "platform"
continue;
}
#line 954 "platform"
cur_2045 = R.Add(cur_2045, R.Get(p_2047, KG.k_w));
#line 954 "platform"
if ((R.SEq(R.Get(p_2047, KG.k_t), ((V)"sp")) && R.T(R.Get(p_2047, KG.k_brk))))
{
#line 954 "platform"
mn_2043 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2043, word_2046);
#line 954 "platform"
word_2046 = ((V)0);
}
else
{
#line 954 "platform"
word_2046 = R.Add(word_2046, R.Get(p_2047, KG.k_w));
}
}
}
}
#line 955 "platform"
mx_2044 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2044, cur_2045);
#line 955 "platform"
mn_2043 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2043, word_2046);
#line 955 "platform"
return ((V)JsObject.New().P(KG.k_min, mn_2043).P(KG.k_max, mx_2044));
return V.Undef;
}));
#line 957 "platform"
__layoutFlow_227 = R.Ctor(R.Fn("__layoutFlow", 7, (V th3927, V[] args3927) => {
V e_2048 = default;
V cs_2049 = default;
V cx_2050 = default;
V cy_2051 = default;
V cw_2052 = default;
V chDef_2053 = default;
V box_2054 = default;
V ch_2055 = default;
V hasBlock_2056 = default;
V y_2057 = default;
V prevMB_2058 = default;
V first_2059 = default;
V run_2060 = default;
V maxR_2061 = default;
V flushRun_2062 = default;
e_2048 = R.Arg(args3927, 0);
cs_2049 = R.Arg(args3927, 1);
cx_2050 = R.Arg(args3927, 2);
cy_2051 = R.Arg(args3927, 3);
cw_2052 = R.Arg(args3927, 4);
chDef_2053 = R.Arg(args3927, 5);
box_2054 = R.Arg(args3927, 6);
#line 957 "platform"
ch_2055 = R.Get(e_2048, KG.k_childNodes);
#line 957 "platform"
hasBlock_2056 = V.False;
#line 958 "platform"
{
foreach (V _it3928 in R.Iter(ch_2055))
{
V c_2063 = default;
c_2063 = _it3928;
{
#line 958 "platform"
if (((((R.SEq(R.Get(c_2063, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_2063, KG.k__cs))) && R.SNe(R.Get(R.Get(c_2063, KG.k__cs), KG.k_display), ((V)"none"))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2063, KG.k__cs)))) && R.T(R.Call(__isBlockLevel_202, V.Undef, R.Get(c_2063, KG.k__cs)))))
{
#line 958 "platform"
hasBlock_2056 = V.True;
#line 958 "platform"
break;
}
}
}
}
#line 959 "platform"
if (!R.T(hasBlock_2056))
{
#line 959 "platform"
return R.CallN(__layoutInline_232, V.Undef, e_2048, cs_2049, ch_2055, cx_2050, cy_2051, cw_2052, box_2054, R.Get(e_2048, KG.k__pe));
}
#line 960 "platform"
y_2057 = cy_2051;
prevMB_2058 = ((V)0);
first_2059 = V.True;
#line 960 "platform"
run_2060 = ((V)R.Arr());
#line 960 "platform"
maxR_2061 = R.Add(cx_2050, cw_2052);
#line 961 "platform"
flushRun_2062 = ((V)R.Fn("flushRun", 0, (V _ath3929) => {
V _t3936 = default;
V anon_2064 = default;
V h_2065 = default;
#line 961 "platform"
if (!R.T(R.Get(run_2060, KG.k_length)))
{
#line 961 "platform"
return V.Undef;
}
#line 961 "platform"
if (R.T(R.CallM(run_2060, KG.k_every, ((V)R.Fn("", 1, (V _ath3930, V n_2066) => {
V _t3931 = default, _t3932 = default, _t3933 = default, _t3934 = default;
return (R.T(_t3931 = (R.T(_t3932 = V.Bool(R.SEq(R.Get(n_2066, KG.k_nodeType), ((V)3)))) ? V.Bool(!R.T(R.CallM(((V)R.Re("[^\\s]", "")), KG.k_test, R.Get(n_2066, KG.k__d)))) : _t3932)) ? _t3931 : (R.T(_t3933 = V.Bool(R.SEq(R.Get(n_2066, KG.k_nodeType), ((V)1)))) ? (R.T(_t3934 = V.Bool(R.SEq(R.Get(R.Get(n_2066, KG.k__cs), KG.k_display), ((V)"none")))) ? _t3934 : R.Call(__isAbs_203, V.Undef, R.Get(n_2066, KG.k__cs))) : _t3933));
})))))
{
#line 961 "platform"
{
foreach (V _it3935 in R.Iter(run_2060))
{
V n_2067 = default;
n_2067 = _it3935;
{
#line 961 "platform"
if (((R.SEq(R.Get(n_2067, KG.k_nodeType), ((V)1)) && R.SNe(R.Get(R.Get(n_2067, KG.k__cs), KG.k_display), ((V)"none"))) && R.T(R.Call(__isAbs_203, V.Undef, R.Get(n_2067, KG.k__cs)))))
{
#line 961 "platform"
R.Call(__queueAbs_228, V.Undef, n_2067, cx_2050, y_2057);
}
}
}
}
#line 961 "platform"
run_2060 = ((V)R.Arr());
#line 961 "platform"
return V.Undef;
}
#line 962 "platform"
anon_2064 = ((V)JsObject.New().P(KG.k_lines, V.Null).P(KG.k_baseline, V.Null));
#line 962 "platform"
h_2065 = R.CallN(__layoutInline_232, V.Undef, e_2048, cs_2049, run_2060, cx_2050, R.Add(y_2057, R.Mul(prevMB_2058, ((V)0))), cw_2052, anon_2064, V.Null);
#line 962 "platform"
R.CallM((R.T(_t3936 = R.Get(box_2054, KG.k_anonLines)) ? _t3936 : R.Set(box_2054, KG.k_anonLines, ((V)R.Arr()))), KG.k_push, R.Get(anon_2064, KG.k_lines));
#line 962 "platform"
y_2057 = R.Add(y_2057, h_2065);
#line 962 "platform"
prevMB_2058 = ((V)0);
#line 962 "platform"
first_2059 = V.False;
#line 962 "platform"
run_2060 = ((V)R.Arr());
#line 962 "platform"
if (R.T(R.Get(anon_2064, KG.k_maxRight)))
{
#line 962 "platform"
maxR_2061 = R.CallM(GL.c_Math.Get(), KG.k_max, maxR_2061, R.Get(anon_2064, KG.k_maxRight));
}
return V.Undef;
}));
#line 963 "platform"
if ((R.T(R.Get(e_2048, KG.k__pe)) && R.T(R.Get(R.Get(e_2048, KG.k__pe), KG.k_before))))
{
#line 963 "platform"
R.CallM(run_2060, KG.k_push, ((V)JsObject.New().P(KG.k_nodeType, ((V)99)).P(KG.k_pe, ((V)"before"))));
}
#line 964 "platform"
{
foreach (V _it3937 in R.Iter(ch_2055))
{
V c_2068 = default;
c_2068 = _it3937;
{
V ccs_2069 = default;
V E_2070 = default;
V mt_2071 = default;
V collapse_2072 = default;
V yy_2073 = default;
V b_2074 = default;
#line 964 "platform"
if (R.SNe(R.Get(c_2068, KG.k_nodeType), ((V)1)))
{
#line 964 "platform"
if (R.SEq(R.Get(c_2068, KG.k_nodeType), ((V)3)))
{
#line 964 "platform"
R.CallM(run_2060, KG.k_push, c_2068);
}
#line 964 "platform"
continue;
}
#line 964 "platform"
ccs_2069 = R.Get(c_2068, KG.k__cs);
#line 964 "platform"
if ((!R.T(ccs_2069) || R.SEq(R.Get(ccs_2069, KG.k_display), ((V)"none"))))
{
#line 964 "platform"
R.Set(c_2068, KG.k__box, V.Null);
#line 964 "platform"
continue;
}
#line 965 "platform"
if (R.T(R.Call(__isAbs_203, V.Undef, ccs_2069)))
{
#line 965 "platform"
if (R.T(R.Get(run_2060, KG.k_length)))
{
#line 965 "platform"
R.CallM(run_2060, KG.k_push, c_2068);
}
else
{
#line 965 "platform"
R.Call(__queueAbs_228, V.Undef, c_2068, cx_2050, R.Add(y_2057, prevMB_2058));
}
#line 965 "platform"
continue;
}
#line 966 "platform"
if (!R.T(R.Call(__isBlockLevel_202, V.Undef, ccs_2069)))
{
#line 966 "platform"
R.CallM(run_2060, KG.k_push, c_2068);
#line 966 "platform"
continue;
}
#line 967 "platform"
R.Call(flushRun_2062, V.Undef);
#line 968 "platform"
E_2070 = R.Call(__edges_208, V.Undef, c_2068, ccs_2069, cw_2052);
#line 968 "platform"
mt_2071 = R.Call(__mnum_209, V.Undef, R.Get(E_2070, KG.k_mt));
#line 968 "platform"
collapse_2072 = (R.T(first_2059) ? ((V)0) : R.Sub(R.Add(R.CallM(GL.c_Math.Get(), KG.k_min, prevMB_2058, mt_2071), R.Sub(R.CallM(GL.c_Math.Get(), KG.k_max, prevMB_2058, mt_2071), prevMB_2058)), mt_2071));
#line 969 "platform"
yy_2073 = R.Sub(y_2057, (R.T(first_2059) ? ((V)0) : R.CallM(GL.c_Math.Get(), KG.k_min, prevMB_2058, mt_2071)));
#line 970 "platform"
b_2074 = R.CallN(__layoutBlockLevel_219, V.Undef, c_2068, cx_2050, yy_2073, cw_2052, chDef_2053, ((V)JsObject.New().P(KG.k_E, E_2070)));
#line 970 "platform"
y_2057 = R.Add(R.Add(R.Get(b_2074, KG.k_by), R.Get(b_2074, KG.k_bh)), R.Get(b_2074, KG.k_mb));
#line 970 "platform"
prevMB_2058 = R.Get(b_2074, KG.k_mb);
#line 970 "platform"
first_2059 = V.False;
#line 970 "platform"
maxR_2061 = R.CallM(GL.c_Math.Get(), KG.k_max, maxR_2061, R.Add(R.Add(R.Get(b_2074, KG.k_bx), R.Get(b_2074, KG.k_bw)), R.Get(b_2074, KG.k_mr)));
}
}
}
#line 971 "platform"
if ((R.T(R.Get(e_2048, KG.k__pe)) && R.T(R.Get(R.Get(e_2048, KG.k__pe), KG.k_after))))
{
#line 971 "platform"
R.CallM(run_2060, KG.k_push, ((V)JsObject.New().P(KG.k_nodeType, ((V)99)).P(KG.k_pe, ((V)"after"))));
}
#line 972 "platform"
R.Call(flushRun_2062, V.Undef);
#line 973 "platform"
R.Set(box_2054, KG.k_contentBottom, y_2057);
#line 973 "platform"
R.Set(box_2054, KG.k_contentRight, maxR_2061);
#line 974 "platform"
return R.Sub(y_2057, cy_2051);
return V.Undef;
}));
#line 975 "platform"
__queueAbs_228 = R.Ctor(R.Fn("__queueAbs", 3, (V th3938, V c_2075, V sx_2076, V sy_2077) => {
V _t3939 = default;
V h_2078 = default;
#line 975 "platform"
h_2078 = (R.T(_t3939 = __absQ_190) ? R.Call(__findHolder_229, V.Undef, c_2075) : _t3939);
#line 975 "platform"
if (R.T(h_2078))
{
#line 975 "platform"
R.CallM(R.Get(h_2078, KG.k_abs), KG.k_push, ((V)JsObject.New().P(KG.k_el, c_2075).P(KG.k_sx, sx_2076).P(KG.k_sy, sy_2077)));
}
return V.Undef;
}));
#line 976 "platform"
__findHolder_229 = R.Ctor(R.Fn("__findHolder", 1, (V th3940, V c_2079) => {
#line 976 "platform"
if (R.SEq(R.Get(R.Get(c_2079, KG.k__cs), KG.k_position), ((V)"fixed")))
{
#line 976 "platform"
return R.GetI(__absQ_190, ((V)0));
}
#line 976 "platform"
{
V i_2080 = default;
i_2080 = R.Sub(R.Get(__absQ_190, KG.k_length), ((V)1));
for (; R.Ge(i_2080, ((V)0)); R.PostInc(ref i_2080, -1))
{
V h_2081 = default;
#line 976 "platform"
h_2081 = R.GetI(__absQ_190, i_2080);
#line 976 "platform"
if ((!R.T(R.Get(h_2081, KG.k_el)) || R.T(R.CallM(R.Get(h_2081, KG.k_el), KG.k_contains, c_2079))))
{
#line 976 "platform"
return h_2081;
}
}
}
#line 976 "platform"
return R.GetI(__absQ_190, ((V)0));
return V.Undef;
}));
#line 979 "platform"
__inlinePieces_230 = R.Ctor(R.Fn("__inlinePieces", 5, (V th3941, V nodes_2082, V cs_2083, V owner_2084, V pe_2085, V measureOnly_2086) => {
V out_2087 = default;
V lastSpace_2088 = default;
V ws_2089 = default;
V pushText_2090 = default;
V walk_2091 = default;
V L_2092 = default;
#line 979 "platform"
out_2087 = ((V)R.Arr());
#line 979 "platform"
lastSpace_2088 = V.True;
#line 980 "platform"
ws_2089 = ((V)R.Fn("ws", 1, (V _ath3942, V c_2093) => {
V _t3943 = default;
return (R.T(_t3943 = R.Get(c_2093, KG.k254_white_u2dspace)) ? _t3943 : ((V)"normal"));
}));
#line 981 "platform"
pushText_2090 = ((V)R.Fn("pushText", 3, (V _ath3944, V text_2094, V tcs_2095, V el_2096) => {
V _t3946 = default, _t3947 = default, _t3948 = default, _t3950 = default;
V W_2097 = default;
V tt_2098 = default;
V font_2099 = default;
V ls_2100 = default;
V pre_2101 = default;
V preLine_2102 = default;
V nowrap_2103 = default;
V parts_2104 = default;
#line 981 "platform"
W_2097 = R.Call(ws_2089, V.Undef, tcs_2095);
#line 981 "platform"
tt_2098 = R.Get(tcs_2095, KG.k255_text_u2dtransfo);
#line 981 "platform"
if (R.SEq(tt_2098, ((V)"uppercase")))
{
#line 981 "platform"
text_2094 = R.CallM(text_2094, KG.k_toUpperCase);
}
else
{
#line 981 "platform"
if (R.SEq(tt_2098, ((V)"lowercase")))
{
#line 981 "platform"
text_2094 = R.CallM(text_2094, KG.k_toLowerCase);
}
else
{
#line 981 "platform"
if (R.SEq(tt_2098, ((V)"capitalize")))
{
#line 981 "platform"
text_2094 = R.CallM(text_2094, KG.k_replace, ((V)R.Re("(^|\\s)(\\S)", "g")), ((V)R.Fn("", 3, (V _ath3945, V m_2105, V a_2106, V b_2107) => {
return R.Add(a_2106, R.CallM(b_2107, KG.k_toUpperCase));
})));
}
}
}
#line 982 "platform"
font_2099 = R.Call(__fontOf_196, V.Undef, tcs_2095);
#line 982 "platform"
ls_2100 = R.Call(__ls_201, V.Undef, tcs_2095);
#line 982 "platform"
pre_2101 = (R.T(_t3946 = (R.T(_t3947 = V.Bool(R.SEq(W_2097, ((V)"pre")))) ? _t3947 : V.Bool(R.SEq(W_2097, ((V)"pre-wrap"))))) ? _t3946 : V.Bool(R.SEq(W_2097, ((V)"break-spaces"))));
#line 982 "platform"
preLine_2102 = V.Bool(R.SEq(W_2097, ((V)"pre-line")));
#line 982 "platform"
nowrap_2103 = (R.T(_t3948 = V.Bool(R.SEq(W_2097, ((V)"nowrap")))) ? _t3948 : V.Bool(R.SEq(W_2097, ((V)"pre"))));
#line 983 "platform"
if (!R.T(pre_2101))
{
#line 983 "platform"
text_2094 = R.CallM(text_2094, KG.k_replace, (R.T(preLine_2102) ? ((V)R.Re("[ \\t]+", "g")) : ((V)R.Re("[\\s]+", "g"))), ((V)" "));
#line 983 "platform"
if (R.T(preLine_2102))
{
#line 983 "platform"
text_2094 = R.CallM(text_2094, KG.k_replace, ((V)R.Re(" ?\\n ?", "g")), ((V)"\n"));
}
}
#line 984 "platform"
parts_2104 = R.CallM(text_2094, KG.k_split, ((V)R.Re("(\\n| )", "")));
#line 984 "platform"
{
foreach (V _it3949 in R.Iter(parts_2104))
{
V p_2108 = default;
p_2108 = _it3949;
{
V wb_2109 = default;
#line 984 "platform"
if (R.SEq(p_2108, ((V)"")))
{
#line 984 "platform"
continue;
}
#line 984 "platform"
if (R.SEq(p_2108, ((V)"\n")))
{
#line 984 "platform"
if ((R.T(pre_2101) || R.T(preLine_2102)))
{
#line 984 "platform"
R.CallM(out_2087, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"br"))));
#line 984 "platform"
lastSpace_2088 = V.True;
}
#line 984 "platform"
continue;
}
#line 985 "platform"
if (R.SEq(p_2108, ((V)" ")))
{
#line 985 "platform"
if ((!R.T(pre_2101) && R.T(lastSpace_2088)))
{
#line 985 "platform"
continue;
}
#line 985 "platform"
R.CallM(out_2087, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"sp")).P(KG.k_w, R.Call(__textW_200, V.Undef, font_2099, ((V)" "), ls_2100)).P(KG.k_brk, V.Bool(!R.T(nowrap_2103))).P(KG.k_cs, tcs_2095).P(KG.k_el, el_2096).P(KG.k_font, font_2099).P(KG.k_ls, ls_2100)));
#line 985 "platform"
lastSpace_2088 = V.True;
#line 985 "platform"
continue;
}
#line 986 "platform"
wb_2109 = (R.T(_t3950 = V.Bool(R.SEq(R.Get(tcs_2095, KG.k259_word_u2dbreak), ((V)"break-all")))) ? _t3950 : V.Bool(R.SEq(R.Get(tcs_2095, KG.k260_overflow_u2dwra), ((V)"anywhere"))));
#line 987 "platform"
R.CallM(out_2087, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"tx")).P(KG.k_text, p_2108).P(KG.k_w, R.Call(__textW_200, V.Undef, font_2099, p_2108, ls_2100)).P(KG.k_cs, tcs_2095).P(KG.k_el, el_2096).P(KG.k_font, font_2099).P(KG.k_ls, ls_2100).P(KG.k_wb, wb_2109)));
#line 987 "platform"
lastSpace_2088 = V.False;
}
}
}
return V.Undef;
}));
#line 988 "platform"
walk_2091 = ((V)R.Fn("walk", 3, (V _ath3951, V list_2110, V pcs_2111, V pel_2112) => {
#line 988 "platform"
{
foreach (V _it3952 in R.Iter(list_2110))
{
V n_2113 = default;
n_2113 = _it3952;
{
V c_2114 = default;
#line 989 "platform"
if (R.SEq(R.Get(n_2113, KG.k_nodeType), ((V)99)))
{
V ps_2115 = default;
V txt_2116 = default;
#line 989 "platform"
ps_2115 = R.GetI(R.Get(owner_2084, KG.k__pe), R.Get(n_2113, KG.k_pe));
#line 989 "platform"
txt_2116 = R.Call(__peContent_231, V.Undef, ps_2115);
#line 989 "platform"
if (((R.SEq(R.Get(ps_2115, KG.k_display), ((V)"inline-block")) || R.SEq(R.Get(ps_2115, KG.k_display), ((V)"block"))) || R.SEq(R.Get(ps_2115, KG.k_position), ((V)"absolute"))))
{
#line 989 "platform"
R.CallM(out_2087, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"atom")).P(KG.k_pe, ps_2115).P(KG.k_owner, owner_2084).P(KG.k_peName, R.Get(n_2113, KG.k_pe)).P(KG.k_text, txt_2116)));
#line 989 "platform"
lastSpace_2088 = V.False;
}
else
{
#line 989 "platform"
R.Call(pushText_2090, V.Undef, txt_2116, ps_2115, owner_2084);
}
#line 989 "platform"
continue;
}
#line 990 "platform"
if (R.SEq(R.Get(n_2113, KG.k_nodeType), ((V)3)))
{
#line 990 "platform"
R.Call(pushText_2090, V.Undef, R.Get(n_2113, KG.k__d), pcs_2111, pel_2112);
#line 990 "platform"
continue;
}
#line 991 "platform"
if (R.SNe(R.Get(n_2113, KG.k_nodeType), ((V)1)))
{
#line 991 "platform"
continue;
}
#line 991 "platform"
c_2114 = R.Get(n_2113, KG.k__cs);
#line 991 "platform"
if ((!R.T(c_2114) || R.SEq(R.Get(c_2114, KG.k_display), ((V)"none"))))
{
#line 991 "platform"
continue;
}
#line 991 "platform"
if (R.T(R.Call(__isAbs_203, V.Undef, c_2114)))
{
#line 991 "platform"
R.CallM(out_2087, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"abs")).P(KG.k_el, n_2113)));
#line 991 "platform"
continue;
}
#line 992 "platform"
if (R.SEq(R.Get(n_2113, KG.k__tag), ((V)"br")))
{
#line 992 "platform"
R.CallM(out_2087, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"br")).P(KG.k_el, n_2113)));
#line 992 "platform"
lastSpace_2088 = V.True;
#line 992 "platform"
continue;
}
#line 993 "platform"
if ((R.SEq(R.Get(c_2114, KG.k_display), ((V)"inline")) && !R.T(R.Call(__isReplaced_205, V.Undef, n_2113))))
{
V E_2117 = default;
#line 993 "platform"
E_2117 = R.Call(__edges_208, V.Undef, n_2113, c_2114, ((V)0));
#line 993 "platform"
R.CallM(out_2087, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"open")).P(KG.k_el, n_2113).P(KG.k_w, R.Add(R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_2117, KG.k_ml)), R.Get(E_2117, KG.k_bl)), R.Get(E_2117, KG.k_pl))).P(KG.k_E, E_2117)));
#line 993 "platform"
if ((R.T(R.Get(n_2113, KG.k__pe)) && R.T(R.Get(R.Get(n_2113, KG.k__pe), KG.k_before))))
{
V ps_2118 = default;
#line 993 "platform"
ps_2118 = R.Get(R.Get(n_2113, KG.k__pe), KG.k_before);
#line 993 "platform"
R.Call(pushText_2090, V.Undef, R.Call(__peContent_231, V.Undef, ps_2118), ps_2118, n_2113);
}
#line 993 "platform"
R.Call(walk_2091, V.Undef, R.Get(n_2113, KG.k_childNodes), c_2114, n_2113);
#line 993 "platform"
if ((R.T(R.Get(n_2113, KG.k__pe)) && R.T(R.Get(R.Get(n_2113, KG.k__pe), KG.k_after))))
{
V ps_2119 = default;
#line 993 "platform"
ps_2119 = R.Get(R.Get(n_2113, KG.k__pe), KG.k_after);
#line 993 "platform"
R.Call(pushText_2090, V.Undef, R.Call(__peContent_231, V.Undef, ps_2119), ps_2119, n_2113);
}
#line 993 "platform"
R.CallM(out_2087, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"close")).P(KG.k_el, n_2113).P(KG.k_w, R.Add(R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_2117, KG.k_mr)), R.Get(E_2117, KG.k_br)), R.Get(E_2117, KG.k_pr))).P(KG.k_E, E_2117)));
#line 993 "platform"
continue;
}
#line 994 "platform"
R.CallM(out_2087, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"atom")).P(KG.k_el, n_2113)));
#line 994 "platform"
lastSpace_2088 = V.False;
}
}
}
return V.Undef;
}));
#line 995 "platform"
L_2092 = (R.T(pe_2085) ? ((V)R.ArrSpread(R.Sp((R.T(R.Get(pe_2085, KG.k_before)) ? ((V)R.Arr(((V)JsObject.New().P(KG.k_nodeType, ((V)99)).P(KG.k_pe, ((V)"before"))))) : ((V)R.Arr()))), R.Sp(nodes_2082), R.Sp((R.T(R.Get(pe_2085, KG.k_after)) ? ((V)R.Arr(((V)JsObject.New().P(KG.k_nodeType, ((V)99)).P(KG.k_pe, ((V)"after"))))) : ((V)R.Arr()))))) : nodes_2082);
#line 996 "platform"
R.Call(walk_2091, V.Undef, L_2092, cs_2083, owner_2084);
#line 997 "platform"
if (R.T(measureOnly_2086))
{
#line 997 "platform"
{
foreach (V _it3953 in R.Iter(out_2087))
{
V p_2120 = default;
p_2120 = _it3953;
{
#line 997 "platform"
if (R.SEq(R.Get(p_2120, KG.k_t), ((V)"atom")))
{
#line 997 "platform"
if (R.T(R.Get(p_2120, KG.k_el)))
{
V ii_2121 = default;
#line 997 "platform"
ii_2121 = R.Call(__outerIntrinsic_225, V.Undef, R.Get(p_2120, KG.k_el));
#line 997 "platform"
R.Set(p_2120, KG.k_w, R.Get(ii_2121, KG.k_max));
#line 997 "platform"
R.Set(p_2120, KG.k_wmin, R.Get(ii_2121, KG.k_min));
}
else
{
V f_2122 = default;
#line 997 "platform"
f_2122 = R.Call(__fontOf_196, V.Undef, R.Get(p_2120, KG.k_pe));
#line 997 "platform"
R.Set(p_2120, KG.k_w, R.Call(__textW_200, V.Undef, f_2122, R.Get(p_2120, KG.k_text), R.Call(__ls_201, V.Undef, R.Get(p_2120, KG.k_pe))));
}
}
else
{
#line 997 "platform"
if (R.SEq(R.Get(p_2120, KG.k_t), ((V)"abs")))
{
#line 997 "platform"
R.Set(p_2120, KG.k_w, ((V)0));
}
}
}
}
}
}
#line 998 "platform"
return out_2087;
return V.Undef;
}));
#line 999 "platform"
__peContent_231 = R.Ctor(R.Fn("__peContent", 1, (V th3954, V ps_2123) => {
V _t3955 = default;
V c_2124 = default;
V m_2125 = default;
#line 999 "platform"
c_2124 = (R.T(_t3955 = R.Get(ps_2123, KG.k_content)) ? _t3955 : ((V)""));
#line 999 "platform"
c_2124 = R.CallM(c_2124, KG.k_trim);
#line 999 "platform"
m_2125 = R.CallM(((V)R.Re("^(['\"])(.*)\\1$", "")), KG.k_exec, c_2124);
#line 999 "platform"
return (R.T(m_2125) ? R.CallM(R.GetI(m_2125, ((V)2)), KG.k_replace, ((V)R.Re("\\\\([0-9a-f]{1,6})\\s?", "gi")), ((V)R.Fn("", 2, (V _ath3956, V x_2126, V h_2127) => {
return R.CallM(GL.c_String.Get(), KG.k_fromCodePoint, R.Call(GL.c_parseInt.Get(), V.Undef, h_2127, ((V)16)));
}))) : ((V)""));
return V.Undef;
}));
#line 1000 "platform"
__layoutInline_232 = R.Ctor(R.Fn("__layoutInline", 8, (V th3957, V[] args3957) => {
V _t3959 = default, _t3961 = default, _t3972 = default;
V e_2128 = default;
V cs_2129 = default;
V nodes_2130 = default;
V cx_2131 = default;
V cy_2132 = default;
V cw_2133 = default;
V box_2134 = default;
V pe_2135 = default;
V pieces_2136 = default;
V fontB_2137 = default;
V fmB_2138 = default;
V lhB_2139 = default;
V lines_2140 = default;
V cur_2141 = default;
V curW_2142 = default;
V nowrapAll_2143 = default;
V pushLine_2144 = default;
V y_2145 = default;
V outLines_2146 = default;
V ta_2147 = default;
V maxRight_2148 = default;
V carry_2149 = default;
V passTag_2150 = default;
e_2128 = R.Arg(args3957, 0);
cs_2129 = R.Arg(args3957, 1);
nodes_2130 = R.Arg(args3957, 2);
cx_2131 = R.Arg(args3957, 3);
cy_2132 = R.Arg(args3957, 4);
cw_2133 = R.Arg(args3957, 5);
box_2134 = R.Arg(args3957, 6);
pe_2135 = R.Arg(args3957, 7);
#line 1001 "platform"
pieces_2136 = R.Call(__inlinePieces_230, V.Undef, nodes_2130, cs_2129, e_2128, pe_2135, V.False);
#line 1002 "platform"
fontB_2137 = R.Call(__fontOf_196, V.Undef, cs_2129);
#line 1002 "platform"
fmB_2138 = R.Call(__fontMetrics_198, V.Undef, fontB_2137);
#line 1002 "platform"
lhB_2139 = R.Call(__lineHeight_199, V.Undef, cs_2129, fmB_2138);
#line 1004 "platform"
{
foreach (V _it3958 in R.Iter(pieces_2136))
{
V p_2151 = default;
p_2151 = _it3958;
{
#line 1004 "platform"
if (R.SEq(R.Get(p_2151, KG.k_t), ((V)"atom")))
{
#line 1004 "platform"
if (R.T(R.Get(p_2151, KG.k_el)))
{
V b_2152 = default;
#line 1004 "platform"
b_2152 = R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(p_2151, KG.k_el), ((V)0), ((V)0), cw_2133, V.Null, ((V)JsObject.New().P(KG.k_shrink, V.True).P(KG.k_availW, cw_2133).P(KG.k_noAutoMargin, V.True)));
#line 1004 "platform"
R.Set(p_2151, KG.k_w, R.Add(R.Add(R.Get(b_2152, KG.k_bw), R.Get(b_2152, KG.k_ml)), R.Get(b_2152, KG.k_mr)));
#line 1004 "platform"
R.Set(p_2151, KG.k_h, R.Add(R.Add(R.Get(b_2152, KG.k_bh), R.Get(b_2152, KG.k_mt)), R.Get(b_2152, KG.k_mb)));
#line 1004 "platform"
R.Set(p_2151, KG.k_box, b_2152);
#line 1004 "platform"
R.Set(R.Get(p_2151, KG.k_el), KG.k__atomic, V.True);
}
else
{
V f_2153 = default;
#line 1004 "platform"
f_2153 = R.Call(__fontOf_196, V.Undef, R.Get(p_2151, KG.k_pe));
#line 1004 "platform"
R.Set(p_2151, KG.k_w, R.Call(__textW_200, V.Undef, f_2153, R.Get(p_2151, KG.k_text), R.Call(__ls_201, V.Undef, R.Get(p_2151, KG.k_pe))));
#line 1004 "platform"
R.Set(p_2151, KG.k_h, R.Call(__lineHeight_199, V.Undef, R.Get(p_2151, KG.k_pe), R.Call(__fontMetrics_198, V.Undef, f_2153)));
}
}
else
{
#line 1004 "platform"
if (R.SEq(R.Get(p_2151, KG.k_t), ((V)"abs")))
{
#line 1004 "platform"
R.Set(p_2151, KG.k_w, ((V)0));
}
}
}
}
}
#line 1006 "platform"
lines_2140 = ((V)R.Arr());
#line 1006 "platform"
cur_2141 = ((V)R.Arr());
curW_2142 = ((V)0);
#line 1007 "platform"
nowrapAll_2143 = (R.T(_t3959 = V.Bool(R.SEq(R.Get(cs_2129, KG.k254_white_u2dspace), ((V)"nowrap")))) ? _t3959 : V.Bool(R.SEq(R.Get(cs_2129, KG.k254_white_u2dspace), ((V)"pre"))));
#line 1008 "platform"
pushLine_2144 = ((V)R.Fn("pushLine", 0, (V _ath3960) => {
#line 1008 "platform"
while ((R.T(R.Get(cur_2141, KG.k_length)) && R.SEq(R.Get(R.GetI(cur_2141, R.Sub(R.Get(cur_2141, KG.k_length), ((V)1))), KG.k_t), ((V)"sp"))))
{
#line 1008 "platform"
curW_2142 = R.Sub(curW_2142, R.Get(R.GetI(cur_2141, R.Sub(R.Get(cur_2141, KG.k_length), ((V)1))), KG.k_w));
#line 1008 "platform"
R.CallM(cur_2141, KG.k_pop);
}
#line 1008 "platform"
R.CallM(lines_2140, KG.k_push, ((V)JsObject.New().P(KG.k_items, cur_2141).P(KG.k_w, curW_2142)));
#line 1008 "platform"
cur_2141 = ((V)R.Arr());
#line 1008 "platform"
curW_2142 = ((V)0);
return V.Undef;
}));
#line 1009 "platform"
{
V i_2154 = default;
i_2154 = ((V)0);
for (; R.Lt(i_2154, R.Get(pieces_2136, KG.k_length)); R.PostInc(ref i_2154, 1))
{
V p_2155 = default;
V w_2156 = default;
V canBreakBefore_2157 = default;
#line 1009 "platform"
p_2155 = R.GetI(pieces_2136, i_2154);
#line 1010 "platform"
if (R.SEq(R.Get(p_2155, KG.k_t), ((V)"br")))
{
#line 1010 "platform"
R.Call(pushLine_2144, V.Undef);
#line 1010 "platform"
R.Set(R.GetI(lines_2140, R.Sub(R.Get(lines_2140, KG.k_length), ((V)1))), KG.k_br, V.True);
#line 1010 "platform"
continue;
}
#line 1011 "platform"
if ((R.SEq(R.Get(p_2155, KG.k_t), ((V)"sp")) && R.SEq(R.Get(cur_2141, KG.k_length), ((V)0))))
{
#line 1011 "platform"
continue;
}
#line 1012 "platform"
if (((R.SEq(R.Get(p_2155, KG.k_t), ((V)"open")) || R.SEq(R.Get(p_2155, KG.k_t), ((V)"close"))) || R.SEq(R.Get(p_2155, KG.k_t), ((V)"abs"))))
{
#line 1012 "platform"
R.CallM(cur_2141, KG.k_push, p_2155);
#line 1012 "platform"
curW_2142 = R.Add(curW_2142, R.Get(p_2155, KG.k_w));
#line 1012 "platform"
continue;
}
#line 1014 "platform"
w_2156 = R.Get(p_2155, KG.k_w);
#line 1015 "platform"
canBreakBefore_2157 = (R.T(_t3961 = V.Bool(R.Gt(R.Get(cur_2141, KG.k_length), ((V)0)))) ? R.Call(__canBreakBefore_234, V.Undef, cur_2141, p_2155) : _t3961);
#line 1016 "platform"
if (((R.T(canBreakBefore_2157) && R.Gt(R.Add(curW_2142, w_2156), R.Add(cw_2133, ((V)(0.01D))))) && !R.T(nowrapAll_2143)))
{
#line 1016 "platform"
R.Call(pushLine_2144, V.Undef);
#line 1016 "platform"
if (R.SEq(R.Get(p_2155, KG.k_t), ((V)"sp")))
{
#line 1016 "platform"
continue;
}
}
#line 1017 "platform"
if ((((R.SEq(R.Get(p_2155, KG.k_t), ((V)"tx")) && R.Gt(R.Get(p_2155, KG.k_w), cw_2133)) && R.T(R.Get(p_2155, KG.k_wb))) && !R.T(nowrapAll_2143)))
{
V s_2158 = default;
#line 1017 "platform"
s_2158 = R.Get(p_2155, KG.k_text);
#line 1017 "platform"
while (R.T(s_2158))
{
V k_2159 = default;
V part_2160 = default;
V q_2161 = default;
#line 1017 "platform"
k_2159 = ((V)1);
#line 1017 "platform"
while ((R.Le(k_2159, R.Get(s_2158, KG.k_length)) && R.Le(R.Add(curW_2142, R.Call(__textW_200, V.Undef, R.Get(p_2155, KG.k_font), R.CallM(s_2158, KG.k_slice, ((V)0), k_2159), R.Get(p_2155, KG.k_ls))), cw_2133)))
{
#line 1017 "platform"
R.PostInc(ref k_2159, 1);
}
#line 1017 "platform"
k_2159 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(k_2159, ((V)1)));
#line 1017 "platform"
part_2160 = R.CallM(s_2158, KG.k_slice, ((V)0), k_2159);
#line 1017 "platform"
q_2161 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), p_2155, ((V)JsObject.New().P(KG.k_text, part_2160).P(KG.k_w, R.Call(__textW_200, V.Undef, R.Get(p_2155, KG.k_font), part_2160, R.Get(p_2155, KG.k_ls)))));
#line 1017 "platform"
R.CallM(cur_2141, KG.k_push, q_2161);
#line 1017 "platform"
curW_2142 = R.Add(curW_2142, R.Get(q_2161, KG.k_w));
#line 1017 "platform"
s_2158 = R.CallM(s_2158, KG.k_slice, k_2159);
#line 1017 "platform"
if (R.T(s_2158))
{
#line 1017 "platform"
R.Call(pushLine_2144, V.Undef);
}
}
#line 1017 "platform"
continue;
}
#line 1018 "platform"
R.CallM(cur_2141, KG.k_push, p_2155);
#line 1018 "platform"
curW_2142 = R.Add(curW_2142, w_2156);
}
}
#line 1019 "platform"
if ((R.T(R.Get(cur_2141, KG.k_length)) || !R.T(R.Get(lines_2140, KG.k_length))))
{
#line 1019 "platform"
R.Call(pushLine_2144, V.Undef);
}
#line 1021 "platform"
y_2145 = cy_2132;
#line 1021 "platform"
outLines_2146 = ((V)R.Arr());
#line 1021 "platform"
ta_2147 = R.Get(cs_2129, KG.k269_text_u2dalign);
#line 1021 "platform"
maxRight_2148 = cx_2131;
#line 1021 "platform"
carry_2149 = ((V)R.Arr());
#line 1021 "platform"
passTag_2150 = ((V)JsObject.New());
#line 1022 "platform"
{
foreach (V _it3962 in R.Iter(lines_2140))
{
V ln_2162 = default;
ln_2162 = _it3962;
{
V asc_2163 = default;
V desc_2164 = default;
V stack_2165 = default;
V lineH_2166 = default;
V base_2167 = default;
V x_2168 = default;
V free_2169 = default;
V frags_2170 = default;
V open_2171 = default;
#line 1022 "platform"
if (((!R.T(R.Get(R.Get(ln_2162, KG.k_items), KG.k_length)) && !R.T(R.Get(ln_2162, KG.k_br))) && R.Gt(R.Get(lines_2140, KG.k_length), ((V)1))))
{
#line 1022 "platform"
continue;
}
#line 1023 "platform"
asc_2163 = R.Add(R.Get(fmB_2138, KG.k_asc), R.Div(R.Sub(lhB_2139, R.Add(R.Get(fmB_2138, KG.k_asc), R.Get(fmB_2138, KG.k_desc))), ((V)2)));
desc_2164 = R.Sub(lhB_2139, asc_2163);
#line 1024 "platform"
if (((!R.T(R.Get(R.Get(ln_2162, KG.k_items), KG.k_length)) && !R.T(R.Get(ln_2162, KG.k_br))) && !R.T(R.CallM(pieces_2136, KG.k_some, ((V)R.Fn("", 1, (V _ath3963, V p_2172) => {
return V.Bool(R.SNe(R.Get(p_2172, KG.k_t), ((V)"abs")));
}))))))
{
#line 1024 "platform"
continue;
}
#line 1025 "platform"
stack_2165 = ((V)R.Arr());
#line 1026 "platform"
{
foreach (V _it3964 in R.Iter(carry_2149))
{
V cc_2173 = default;
cc_2173 = _it3964;
{
V c_2174 = default;
V fm_2175 = default;
V lh_2176 = default;
V hl_2177 = default;
V sh_2178 = default;
#line 1026 "platform"
c_2174 = R.Get(R.Get(cc_2173, KG.k_el), KG.k__cs);
#line 1026 "platform"
fm_2175 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, c_2174));
#line 1026 "platform"
lh_2176 = R.Call(__lineHeight_199, V.Undef, c_2174, fm_2175);
#line 1026 "platform"
hl_2177 = R.Div(R.Sub(lh_2176, R.Add(R.Get(fm_2175, KG.k_asc), R.Get(fm_2175, KG.k_desc))), ((V)2));
#line 1026 "platform"
sh_2178 = R.Call(__vshift_236, V.Undef, c_2174, R.Get(cc_2173, KG.k_el), fm_2175);
#line 1026 "platform"
asc_2163 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2163, R.Add(R.Add(R.Get(fm_2175, KG.k_asc), hl_2177), sh_2178));
#line 1026 "platform"
desc_2164 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2164, R.Sub(R.Add(R.Get(fm_2175, KG.k_desc), hl_2177), sh_2178));
}
}
}
#line 1027 "platform"
{
foreach (V _it3965 in R.Iter(R.Get(ln_2162, KG.k_items)))
{
V it_2179 = default;
it_2179 = _it3965;
{
#line 1027 "platform"
if ((R.SEq(R.Get(it_2179, KG.k_t), ((V)"tx")) || R.SEq(R.Get(it_2179, KG.k_t), ((V)"sp"))))
{
V fm_2180 = default;
V lh_2181 = default;
V hl_2182 = default;
V sh_2183 = default;
#line 1027 "platform"
fm_2180 = R.Call(__fontMetrics_198, V.Undef, R.Get(it_2179, KG.k_font));
#line 1027 "platform"
lh_2181 = R.Call(__lineHeight_199, V.Undef, R.Get(it_2179, KG.k_cs), fm_2180);
#line 1027 "platform"
hl_2182 = R.Div(R.Sub(lh_2181, R.Add(R.Get(fm_2180, KG.k_asc), R.Get(fm_2180, KG.k_desc))), ((V)2));
#line 1027 "platform"
sh_2183 = R.Call(__vshift_236, V.Undef, R.Get(it_2179, KG.k_cs), R.Get(it_2179, KG.k_el), fm_2180);
#line 1027 "platform"
asc_2163 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2163, R.Add(R.Add(R.Get(fm_2180, KG.k_asc), hl_2182), sh_2183));
#line 1027 "platform"
desc_2164 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2164, R.Sub(R.Add(R.Get(fm_2180, KG.k_desc), hl_2182), sh_2183));
}
else
{
#line 1028 "platform"
if (R.SEq(R.Get(it_2179, KG.k_t), ((V)"atom")))
{
V ab_2184 = default;
V va_2185 = default;
#line 1028 "platform"
ab_2184 = (R.T(R.Get(it_2179, KG.k_el)) ? R.Call(__atomBaseline_238, V.Undef, it_2179) : R.Mul(R.Get(it_2179, KG.k_h), ((V)(0.8D))));
#line 1028 "platform"
va_2185 = R.Get((R.T(R.Get(it_2179, KG.k_el)) ? R.Get(R.Get(it_2179, KG.k_el), KG.k__cs) : R.Get(it_2179, KG.k_pe)), KG.k270_vertical_u2dali);
#line 1028 "platform"
if (R.SEq(va_2185, ((V)"middle")))
{
V xh_2186 = default;
V half_2187 = default;
#line 1028 "platform"
xh_2186 = R.Mul(R.Get(fmB_2138, KG.k_asc), ((V)(0.5D)));
#line 1028 "platform"
half_2187 = R.Div(R.Get(it_2179, KG.k_h), ((V)2));
#line 1028 "platform"
asc_2163 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2163, R.Add(half_2187, R.Mul(xh_2186, ((V)(0.5D)))));
#line 1028 "platform"
desc_2164 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2164, R.Sub(half_2187, R.Mul(xh_2186, ((V)(0.5D)))));
}
else
{
#line 1028 "platform"
if ((R.SEq(va_2185, ((V)"top")) || R.SEq(va_2185, ((V)"text-top"))))
{
#line 1028 "platform"
desc_2164 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2164, R.Sub(R.Get(it_2179, KG.k_h), asc_2163));
}
else
{
#line 1028 "platform"
if ((R.SEq(va_2185, ((V)"bottom")) || R.SEq(va_2185, ((V)"text-bottom"))))
{
#line 1028 "platform"
asc_2163 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2163, R.Sub(R.Get(it_2179, KG.k_h), desc_2164));
}
else
{
V sh_2188 = default;
#line 1028 "platform"
sh_2188 = R.Call(__vshiftLen_237, V.Undef, va_2185, (R.T(R.Get(it_2179, KG.k_el)) ? R.Get(R.Get(it_2179, KG.k_el), KG.k__cs) : R.Get(it_2179, KG.k_pe)));
#line 1028 "platform"
asc_2163 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2163, R.Add(ab_2184, sh_2188));
#line 1028 "platform"
desc_2164 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2164, R.Sub(R.Sub(R.Get(it_2179, KG.k_h), ab_2184), sh_2188));
}
}
}
}
else
{
#line 1029 "platform"
if (R.SEq(R.Get(it_2179, KG.k_t), ((V)"open")))
{
V c_2189 = default;
V fm_2190 = default;
V lh_2191 = default;
V hl_2192 = default;
V sh_2193 = default;
#line 1029 "platform"
c_2189 = R.Get(R.Get(it_2179, KG.k_el), KG.k__cs);
#line 1029 "platform"
fm_2190 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, c_2189));
#line 1029 "platform"
lh_2191 = R.Call(__lineHeight_199, V.Undef, c_2189, fm_2190);
#line 1029 "platform"
hl_2192 = R.Div(R.Sub(lh_2191, R.Add(R.Get(fm_2190, KG.k_asc), R.Get(fm_2190, KG.k_desc))), ((V)2));
#line 1029 "platform"
sh_2193 = R.Call(__vshift_236, V.Undef, c_2189, R.Get(it_2179, KG.k_el), fm_2190);
#line 1029 "platform"
asc_2163 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2163, R.Add(R.Add(R.Get(fm_2190, KG.k_asc), hl_2192), sh_2193));
#line 1029 "platform"
desc_2164 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2164, R.Sub(R.Add(R.Get(fm_2190, KG.k_desc), hl_2192), sh_2193));
}
}
}
}
}
}
#line 1030 "platform"
lineH_2166 = R.Add(asc_2163, desc_2164);
#line 1030 "platform"
base_2167 = R.Add(y_2145, asc_2163);
#line 1031 "platform"
x_2168 = cx_2131;
#line 1031 "platform"
free_2169 = R.Sub(cw_2133, R.Get(ln_2162, KG.k_w));
#line 1031 "platform"
if (R.SEq(ta_2147, ((V)"center")))
{
#line 1031 "platform"
x_2168 = R.Add(x_2168, R.Div(free_2169, ((V)2)));
}
else
{
#line 1031 "platform"
if ((R.SEq(ta_2147, ((V)"right")) || R.SEq(ta_2147, ((V)"end"))))
{
#line 1031 "platform"
x_2168 = R.Add(x_2168, free_2169);
}
}
#line 1032 "platform"
if ((R.Lt(free_2169, ((V)0)) && R.SEq(ta_2147, ((V)"center"))))
{
#line 1032 "platform"
x_2168 = R.Add(cx_2131, R.Div(free_2169, ((V)2)));
}
#line 1033 "platform"
frags_2170 = ((V)R.Arr());
#line 1033 "platform"
open_2171 = ((V)R.Arr());
#line 1034 "platform"
{
foreach (V _it3966 in R.Iter(carry_2149))
{
V cc_2194 = default;
cc_2194 = _it3966;
{
V fm_2195 = default;
V sh_2196 = default;
V fr_2197 = default;
V b_2198 = default;
#line 1034 "platform"
fm_2195 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, R.Get(R.Get(cc_2194, KG.k_el), KG.k__cs)));
#line 1034 "platform"
sh_2196 = R.Call(__vshift_236, V.Undef, R.Get(R.Get(cc_2194, KG.k_el), KG.k__cs), R.Get(cc_2194, KG.k_el), fm_2195);
#line 1034 "platform"
fr_2197 = ((V)JsObject.New().P(KG.k_t, ((V)"ib")).P(KG.k_el, R.Get(cc_2194, KG.k_el)).P(KG.k_x, x_2168).P(KG.k_y, R.Sub(R.Sub(R.Sub(R.Sub(base_2167, sh_2196), R.Get(fm_2195, KG.k_asc)), R.Get(R.Get(cc_2194, KG.k_E), KG.k_pt)), R.Get(R.Get(cc_2194, KG.k_E), KG.k_bt))).P(KG.k_h, R.Add(R.Add(R.Add(R.Add(R.Add(R.Get(fm_2195, KG.k_asc), R.Get(fm_2195, KG.k_desc)), R.Get(R.Get(cc_2194, KG.k_E), KG.k_pt)), R.Get(R.Get(cc_2194, KG.k_E), KG.k_pb)), R.Get(R.Get(cc_2194, KG.k_E), KG.k_bt)), R.Get(R.Get(cc_2194, KG.k_E), KG.k_bb))).P(KG.k_w, ((V)0)).P(KG.k_first, V.False).P(KG.k_last, V.False).P(KG.k_E, R.Get(cc_2194, KG.k_E)));
#line 1034 "platform"
R.CallM(frags_2170, KG.k_push, fr_2197);
#line 1034 "platform"
R.CallM(open_2171, KG.k_push, fr_2197);
#line 1034 "platform"
b_2198 = R.Get(R.Get(cc_2194, KG.k_el), KG.k__box);
#line 1034 "platform"
if ((R.T(b_2198) && R.T(R.Get(b_2198, KG.k_frs))))
{
#line 1034 "platform"
R.CallM(R.Get(b_2198, KG.k_frs), KG.k_push, fr_2197);
}
}
}
}
#line 1035 "platform"
{
foreach (V _it3967 in R.Iter(R.Get(ln_2162, KG.k_items)))
{
V it_2199 = default;
it_2199 = _it3967;
{
#line 1036 "platform"
if (R.SEq(R.Get(it_2199, KG.k_t), ((V)"open")))
{
V fm_2200 = default;
V sh_2201 = default;
V fr_2202 = default;
#line 1036 "platform"
fm_2200 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, R.Get(R.Get(it_2199, KG.k_el), KG.k__cs)));
#line 1036 "platform"
sh_2201 = R.Call(__vshift_236, V.Undef, R.Get(R.Get(it_2199, KG.k_el), KG.k__cs), R.Get(it_2199, KG.k_el), fm_2200);
#line 1036 "platform"
fr_2202 = ((V)JsObject.New().P(KG.k_t, ((V)"ib")).P(KG.k_el, R.Get(it_2199, KG.k_el)).P(KG.k_x, R.Add(x_2168, R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2199, KG.k_E), KG.k_ml)))).P(KG.k_y, R.Sub(R.Sub(R.Sub(R.Sub(base_2167, sh_2201), R.Get(fm_2200, KG.k_asc)), R.Get(R.Get(it_2199, KG.k_E), KG.k_pt)), R.Get(R.Get(it_2199, KG.k_E), KG.k_bt))).P(KG.k_h, R.Add(R.Add(R.Add(R.Add(R.Add(R.Get(fm_2200, KG.k_asc), R.Get(fm_2200, KG.k_desc)), R.Get(R.Get(it_2199, KG.k_E), KG.k_pt)), R.Get(R.Get(it_2199, KG.k_E), KG.k_pb)), R.Get(R.Get(it_2199, KG.k_E), KG.k_bt)), R.Get(R.Get(it_2199, KG.k_E), KG.k_bb))).P(KG.k_w, ((V)0)).P(KG.k_first, V.True).P(KG.k_last, V.False).P(KG.k_E, R.Get(it_2199, KG.k_E)));
#line 1036 "platform"
R.CallM(frags_2170, KG.k_push, fr_2202);
#line 1036 "platform"
R.CallM(open_2171, KG.k_push, fr_2202);
#line 1036 "platform"
x_2168 = R.Add(x_2168, R.Get(it_2199, KG.k_w));
#line 1036 "platform"
R.Set(R.Get(it_2199, KG.k_el), KG.k__box, (((R.T(R.Get(R.Get(it_2199, KG.k_el), KG.k__box)) && R.T(R.Get(R.Get(R.Get(it_2199, KG.k_el), KG.k__box), KG.k_inl))) && R.SEq(R.Get(R.Get(R.Get(it_2199, KG.k_el), KG.k__box), KG.k_lineSet), passTag_2150)) ? R.Get(R.Get(it_2199, KG.k_el), KG.k__box) : ((V)JsObject.New().P(KG.k_inl, V.True).P(KG.k_bx, R.Get(fr_2202, KG.k_x)).P(KG.k_by, R.Get(fr_2202, KG.k_y)).P(KG.k_bw, ((V)0)).P(KG.k_bh, R.Get(fr_2202, KG.k_h)).P(KG.k_lineSet, passTag_2150).P(KG.k_blw, R.Get(R.Get(it_2199, KG.k_E), KG.k_bl)).P(KG.k_btw, R.Get(R.Get(it_2199, KG.k_E), KG.k_bt)).P(KG.k_pw, ((V)0)).P(KG.k_ph, R.Get(fr_2202, KG.k_h)).P(KG.k_cw, ((V)0)).P(KG.k_ch, ((V)0)).P(KG.k_frs, ((V)R.Arr())))));
#line 1036 "platform"
R.CallM(R.Get(R.Get(R.Get(it_2199, KG.k_el), KG.k__box), KG.k_frs), KG.k_push, fr_2202);
#line 1036 "platform"
continue;
}
#line 1037 "platform"
if (R.SEq(R.Get(it_2199, KG.k_t), ((V)"close")))
{
V fr_2203 = default;
#line 1037 "platform"
fr_2203 = R.CallM(open_2171, KG.k_pop);
#line 1037 "platform"
if (R.T(fr_2203))
{
V b_2204 = default;
#line 1037 "platform"
R.Set(fr_2203, KG.k_w, R.Sub(R.Sub(R.Add(x_2168, R.Get(it_2199, KG.k_w)), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2199, KG.k_E), KG.k_mr))), R.Get(fr_2203, KG.k_x)));
#line 1037 "platform"
R.Set(fr_2203, KG.k_last, V.True);
#line 1037 "platform"
b_2204 = R.Get(R.Get(it_2199, KG.k_el), KG.k__box);
#line 1037 "platform"
if ((R.T(b_2204) && R.T(R.Get(b_2204, KG.k_frs))))
{
#line 1037 "platform"
R.Call(__inlBoxUnion_233, V.Undef, b_2204);
}
}
#line 1037 "platform"
x_2168 = R.Add(x_2168, R.Get(it_2199, KG.k_w));
#line 1037 "platform"
continue;
}
#line 1038 "platform"
if (R.SEq(R.Get(it_2199, KG.k_t), ((V)"abs")))
{
#line 1038 "platform"
R.Call(__queueAbs_228, V.Undef, R.Get(it_2199, KG.k_el), x_2168, y_2145);
#line 1038 "platform"
continue;
}
#line 1039 "platform"
if ((R.SEq(R.Get(it_2199, KG.k_t), ((V)"tx")) || R.SEq(R.Get(it_2199, KG.k_t), ((V)"sp"))))
{
V fm_2205 = default;
V sh_2206 = default;
#line 1039 "platform"
fm_2205 = R.Call(__fontMetrics_198, V.Undef, R.Get(it_2199, KG.k_font));
#line 1039 "platform"
sh_2206 = R.Call(__vshift_236, V.Undef, R.Get(it_2199, KG.k_cs), R.Get(it_2199, KG.k_el), fm_2205);
#line 1039 "platform"
if ((R.SEq(R.Get(it_2199, KG.k_t), ((V)"tx")) || R.T(R.Get(frags_2170, KG.k_length))))
{
#line 1039 "platform"
R.CallM(frags_2170, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"tx")).P(KG.k_text, (R.SEq(R.Get(it_2199, KG.k_t), ((V)"sp")) ? ((V)" ") : R.Get(it_2199, KG.k_text))).P(KG.k_x, x_2168).P(KG.k_y, R.Sub(base_2167, sh_2206)).P(KG.k_w, R.Get(it_2199, KG.k_w)).P(KG.k_cs, R.Get(it_2199, KG.k_cs)).P(KG.k_font, R.Get(it_2199, KG.k_font)).P(KG.k_ls, R.Get(it_2199, KG.k_ls)).P(KG.k_el, R.Get(it_2199, KG.k_el))));
}
#line 1039 "platform"
x_2168 = R.Add(x_2168, R.Get(it_2199, KG.k_w));
#line 1039 "platform"
continue;
}
#line 1040 "platform"
if (R.SEq(R.Get(it_2199, KG.k_t), ((V)"atom")))
{
#line 1040 "platform"
if (R.T(R.Get(it_2199, KG.k_el)))
{
V b_2207 = default;
V va_2208 = default;
V ab_2209 = default;
V ty_2210 = default;
#line 1040 "platform"
b_2207 = R.Get(it_2199, KG.k_box);
#line 1040 "platform"
va_2208 = R.Get(R.Get(R.Get(it_2199, KG.k_el), KG.k__cs), KG.k270_vertical_u2dali);
#line 1040 "platform"
ab_2209 = R.Call(__atomBaseline_238, V.Undef, it_2199);
#line 1040 "platform"
ty_2210 = V.Undef;
#line 1040 "platform"
if (R.SEq(va_2208, ((V)"middle")))
{
#line 1040 "platform"
ty_2210 = R.Sub(R.Sub(base_2167, R.Mul(R.Get(fmB_2138, KG.k_asc), ((V)(0.25D)))), R.Div(R.Get(it_2199, KG.k_h), ((V)2)));
}
else
{
#line 1040 "platform"
if ((R.SEq(va_2208, ((V)"top")) || R.SEq(va_2208, ((V)"text-top"))))
{
#line 1040 "platform"
ty_2210 = y_2145;
}
else
{
#line 1040 "platform"
if ((R.SEq(va_2208, ((V)"bottom")) || R.SEq(va_2208, ((V)"text-bottom"))))
{
#line 1040 "platform"
ty_2210 = R.Sub(R.Add(y_2145, lineH_2166), R.Get(it_2199, KG.k_h));
}
else
{
#line 1040 "platform"
ty_2210 = R.Sub(R.Sub(base_2167, ab_2209), R.Call(__vshiftLen_237, V.Undef, va_2208, R.Get(R.Get(it_2199, KG.k_el), KG.k__cs)));
}
}
}
#line 1040 "platform"
R.Call(__shiftBox_218, V.Undef, R.Get(it_2199, KG.k_el), R.Sub(x_2168, R.Sub(R.Get(b_2207, KG.k_bx), R.Get(b_2207, KG.k_ml))), R.Sub(ty_2210, R.Sub(R.Get(b_2207, KG.k_by), R.Get(b_2207, KG.k_mt))));
#line 1040 "platform"
R.CallM(frags_2170, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"atom")).P(KG.k_el, R.Get(it_2199, KG.k_el))));
}
else
{
#line 1040 "platform"
R.CallM(frags_2170, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"tx")).P(KG.k_text, R.Get(it_2199, KG.k_text)).P(KG.k_x, x_2168).P(KG.k_y, base_2167).P(KG.k_w, R.Get(it_2199, KG.k_w)).P(KG.k_cs, R.Get(it_2199, KG.k_pe)).P(KG.k_font, R.Call(__fontOf_196, V.Undef, R.Get(it_2199, KG.k_pe))).P(KG.k_ls, R.Call(__ls_201, V.Undef, R.Get(it_2199, KG.k_pe))).P(KG.k_el, R.Get(it_2199, KG.k_owner))));
}
#line 1040 "platform"
x_2168 = R.Add(x_2168, R.Get(it_2199, KG.k_w));
#line 1040 "platform"
continue;
}
}
}
}
#line 1041 "platform"
{
foreach (V _it3968 in R.Iter(open_2171))
{
V fr_2211 = default;
fr_2211 = _it3968;
{
V b_2212 = default;
#line 1041 "platform"
R.Set(fr_2211, KG.k_w, R.Sub(x_2168, R.Get(fr_2211, KG.k_x)));
#line 1041 "platform"
b_2212 = R.Get(R.Get(fr_2211, KG.k_el), KG.k__box);
#line 1041 "platform"
if ((R.T(b_2212) && R.T(R.Get(b_2212, KG.k_frs))))
{
#line 1041 "platform"
R.Call(__inlBoxUnion_233, V.Undef, b_2212);
}
}
}
}
#line 1042 "platform"
carry_2149 = R.CallM(open_2171, KG.k_map, ((V)R.Fn("", 1, (V _ath3969, V fr_2213) => {
return ((V)JsObject.New().P(KG.k_el, R.Get(fr_2213, KG.k_el)).P(KG.k_E, R.Get(fr_2213, KG.k_E)));
})));
#line 1043 "platform"
maxRight_2148 = R.CallM(GL.c_Math.Get(), KG.k_max, maxRight_2148, x_2168);
#line 1044 "platform"
R.CallM(outLines_2146, KG.k_push, ((V)JsObject.New().P(KG.k_frags, frags_2170).P(KG.k_y, y_2145).P(KG.k_h, lineH_2166).P(KG.k_base, base_2167).P(KG.k_bo, R.Sub(base_2167, y_2145)).P(KG.k_w, R.Get(ln_2162, KG.k_w)).P(KG.k_x0, cx_2131)));
#line 1045 "platform"
if ((R.Get(box_2134, KG.k_baseline)).IsNullish)
{
#line 1045 "platform"
R.Set(box_2134, KG.k_baseline, base_2167);
}
#line 1045 "platform"
R.Set(box_2134, KG.k_lastBaseline, base_2167);
#line 1046 "platform"
y_2145 = R.Add(y_2145, lineH_2166);
}
}
}
#line 1048 "platform"
if (((R.SEq(R.Get(cs_2129, KG.k280_text_u2doverflo), ((V)"ellipsis")) && R.SNe(R.Get(cs_2129, KG.k_overflowX), ((V)"visible"))) && R.T(R.Get(outLines_2146, KG.k_length))))
{
#line 1048 "platform"
{
foreach (V _it3970 in R.Iter(outLines_2146))
{
V L_2214 = default;
L_2214 = _it3970;
{
V right_2215 = default;
V tf_2216 = default;
V last_2217 = default;
V ell_2218 = default;
#line 1048 "platform"
right_2215 = R.Add(cx_2131, cw_2133);
#line 1048 "platform"
tf_2216 = R.CallM(R.Get(L_2214, KG.k_frags), KG.k_filter, ((V)R.Fn("", 1, (V _ath3971, V f_2219) => {
return V.Bool(R.SEq(R.Get(f_2219, KG.k_t), ((V)"tx")));
})));
#line 1048 "platform"
if (!R.T(R.Get(tf_2216, KG.k_length)))
{
#line 1048 "platform"
continue;
}
#line 1048 "platform"
last_2217 = R.GetI(tf_2216, R.Sub(R.Get(tf_2216, KG.k_length), ((V)1)));
#line 1048 "platform"
if (R.Le(R.Add(R.Get(last_2217, KG.k_x), R.Get(last_2217, KG.k_w)), R.Add(right_2215, ((V)(0.5D)))))
{
#line 1048 "platform"
continue;
}
#line 1048 "platform"
ell_2218 = ((V)"…");
#line 1048 "platform"
{
V k_2220 = default;
k_2220 = R.Sub(R.Get(tf_2216, KG.k_length), ((V)1));
for (; R.Ge(k_2220, ((V)0)); R.PostInc(ref k_2220, -1))
{
V f_2221 = default;
V s_2222 = default;
V ew_2223 = default;
#line 1048 "platform"
f_2221 = R.GetI(tf_2216, k_2220);
#line 1048 "platform"
if (R.Ge(R.Get(f_2221, KG.k_x), right_2215))
{
#line 1048 "platform"
R.Set(f_2221, KG.k_text, ((V)""));
#line 1048 "platform"
continue;
}
#line 1048 "platform"
s_2222 = R.Get(f_2221, KG.k_text);
#line 1048 "platform"
ew_2223 = R.Call(__textW_200, V.Undef, R.Get(f_2221, KG.k_font), ell_2218, R.Get(f_2221, KG.k_ls));
#line 1048 "platform"
while ((R.T(R.Get(s_2222, KG.k_length)) && R.Gt(R.Add(R.Add(R.Get(f_2221, KG.k_x), R.Call(__textW_200, V.Undef, R.Get(f_2221, KG.k_font), s_2222, R.Get(f_2221, KG.k_ls))), ew_2223), right_2215)))
{
#line 1048 "platform"
s_2222 = R.CallM(s_2222, KG.k_slice, ((V)0), ((V)(-1)));
}
#line 1048 "platform"
R.Set(f_2221, KG.k_text, R.Add(R.CallM(s_2222, KG.k_replace, ((V)R.Re("\\s+$", "")), ((V)"")), ell_2218));
#line 1048 "platform"
R.Set(f_2221, KG.k_w, R.Call(__textW_200, V.Undef, R.Get(f_2221, KG.k_font), R.Get(f_2221, KG.k_text), R.Get(f_2221, KG.k_ls)));
#line 1048 "platform"
break;
}
}
}
}
}
}
#line 1049 "platform"
R.Set(box_2134, KG.k_lines, (R.T(R.Get(box_2134, KG.k_lines)) ? R.CallM(R.Get(box_2134, KG.k_lines), KG.k_concat, outLines_2146) : outLines_2146));
#line 1049 "platform"
R.Set(box_2134, KG.k_maxRight, maxRight_2148);
#line 1050 "platform"
R.Set(box_2134, KG.k_contentRight, R.CallM(GL.c_Math.Get(), KG.k_max, (R.T(_t3972 = R.Get(box_2134, KG.k_contentRight)) ? _t3972 : ((V)0)), maxRight_2148));
#line 1051 "platform"
return R.Sub(y_2145, cy_2132);
return V.Undef;
}));
#line 1052 "platform"
__inlBoxUnion_233 = R.Ctor(R.Fn("__inlBoxUnion", 1, (V th3973, V b_2224) => {
V x0_2225 = default;
V y0_2226 = default;
V x1_2227 = default;
V y1_2228 = default;
#line 1052 "platform"
x0_2225 = ((V)double.PositiveInfinity);
y0_2226 = ((V)double.PositiveInfinity);
x1_2227 = R.Neg(((V)double.PositiveInfinity));
y1_2228 = R.Neg(((V)double.PositiveInfinity));
#line 1052 "platform"
{
foreach (V _it3974 in R.Iter(R.Get(b_2224, KG.k_frs)))
{
V f_2229 = default;
f_2229 = _it3974;
{
#line 1052 "platform"
x0_2225 = R.CallM(GL.c_Math.Get(), KG.k_min, x0_2225, R.Get(f_2229, KG.k_x));
#line 1052 "platform"
y0_2226 = R.CallM(GL.c_Math.Get(), KG.k_min, y0_2226, R.Get(f_2229, KG.k_y));
#line 1052 "platform"
x1_2227 = R.CallM(GL.c_Math.Get(), KG.k_max, x1_2227, R.Add(R.Get(f_2229, KG.k_x), R.Get(f_2229, KG.k_w)));
#line 1052 "platform"
y1_2228 = R.CallM(GL.c_Math.Get(), KG.k_max, y1_2228, R.Add(R.Get(f_2229, KG.k_y), R.Get(f_2229, KG.k_h)));
}
}
}
#line 1052 "platform"
R.Set(b_2224, KG.k_bx, x0_2225);
#line 1052 "platform"
R.Set(b_2224, KG.k_by, y0_2226);
#line 1052 "platform"
R.Set(b_2224, KG.k_bw, R.Sub(x1_2227, x0_2225));
#line 1052 "platform"
R.Set(b_2224, KG.k_bh, R.Sub(y1_2228, y0_2226));
#line 1052 "platform"
R.Set(b_2224, KG.k_pw, R.Get(b_2224, KG.k_bw));
#line 1052 "platform"
R.Set(b_2224, KG.k_ph, R.Get(b_2224, KG.k_bh));
return V.Undef;
}));
#line 1053 "platform"
__canBreakBefore_234 = R.Ctor(R.Fn("__canBreakBefore", 2, (V th3975, V cur_2230, V p_2231) => {
V _t3976 = default;
V prev_2232 = default;
V k_2233 = default;
V q_2234 = default;
#line 1053 "platform"
if (R.SEq(R.Get(p_2231, KG.k_t), ((V)"sp")))
{
#line 1053 "platform"
return V.False;
}
#line 1053 "platform"
prev_2232 = R.GetI(cur_2230, R.Sub(R.Get(cur_2230, KG.k_length), ((V)1)));
#line 1053 "platform"
k_2233 = R.Sub(R.Get(cur_2230, KG.k_length), ((V)1));
#line 1053 "platform"
while ((R.Ge(k_2233, ((V)0)) && ((R.SEq(R.Get(R.GetI(cur_2230, k_2233), KG.k_t), ((V)"open")) || R.SEq(R.Get(R.GetI(cur_2230, k_2233), KG.k_t), ((V)"close"))) || R.SEq(R.Get(R.GetI(cur_2230, k_2233), KG.k_t), ((V)"abs")))))
{
#line 1053 "platform"
R.PostInc(ref k_2233, -1);
}
#line 1053 "platform"
if (R.Lt(k_2233, ((V)0)))
{
#line 1053 "platform"
return V.False;
}
#line 1053 "platform"
q_2234 = R.GetI(cur_2230, k_2233);
#line 1053 "platform"
if (R.SEq(R.Get(q_2234, KG.k_t), ((V)"sp")))
{
#line 1053 "platform"
return R.Get(q_2234, KG.k_brk);
}
#line 1053 "platform"
if ((R.SEq(R.Get(p_2231, KG.k_t), ((V)"atom")) || R.SEq(R.Get(q_2234, KG.k_t), ((V)"atom"))))
{
#line 1053 "platform"
return (R.T(_t3976 = V.Bool(!(((R.SEq(R.Get(p_2231, KG.k_t), ((V)"atom")) && R.T(R.Get(p_2231, KG.k_el))) && R.T(R.Get(R.Get(p_2231, KG.k_el), KG.k__cs))) && R.SEq(R.Get(R.Get(R.Get(p_2231, KG.k_el), KG.k__cs), KG.k254_white_u2dspace), ((V)"nowrap"))))) ? R.Call(__wrapAllowed_235, V.Undef, q_2234, p_2231) : _t3976);
}
#line 1053 "platform"
return V.False;
return V.Undef;
}));
#line 1054 "platform"
__wrapAllowed_235 = R.Ctor(R.Fn("__wrapAllowed", 2, (V th3977, V q_2235, V p_2236) => {
V _t3978 = default, _t3979 = default, _t3980 = default, _t3981 = default;
V c_2237 = default;
#line 1054 "platform"
c_2237 = (R.T(_t3978 = (R.T(_t3979 = (R.T(_t3980 = R.Get(p_2236, KG.k_el)) ? R.Get(R.Get(p_2236, KG.k_el), KG.k_parentNode) : _t3980)) ? R.Get(R.Get(R.Get(p_2236, KG.k_el), KG.k_parentNode), KG.k__cs) : _t3979)) ? _t3978 : (R.T(_t3981 = R.Get(q_2235, KG.k_el)) ? R.Get(R.Get(q_2235, KG.k_el), KG.k__cs) : _t3981));
#line 1054 "platform"
if ((R.T(c_2237) && (R.SEq(R.Get(c_2237, KG.k254_white_u2dspace), ((V)"nowrap")) || R.SEq(R.Get(c_2237, KG.k254_white_u2dspace), ((V)"pre")))))
{
#line 1054 "platform"
return V.False;
}
#line 1054 "platform"
return V.True;
return V.Undef;
}));
#line 1055 "platform"
__vshift_236 = R.Ctor(R.Fn("__vshift", 3, (V th3982, V cs_2238, V el_2239, V fm_2240) => {
V va_2241 = default;
#line 1055 "platform"
va_2241 = R.Get(cs_2238, KG.k270_vertical_u2dali);
#line 1055 "platform"
if ((!R.T(va_2241) || R.SEq(va_2241, ((V)"baseline"))))
{
#line 1055 "platform"
return ((V)0);
}
#line 1055 "platform"
if (R.SEq(va_2241, ((V)"super")))
{
#line 1055 "platform"
return R.Mul(R.Get(fm_2240, KG.k_asc), ((V)(0.33D)));
}
#line 1055 "platform"
if (R.SEq(va_2241, ((V)"sub")))
{
#line 1055 "platform"
return R.Mul(R.Neg(R.Get(fm_2240, KG.k_desc)), ((V)(0.8D)));
}
#line 1055 "platform"
if (((((R.SEq(va_2241, ((V)"middle")) || R.SEq(va_2241, ((V)"top"))) || R.SEq(va_2241, ((V)"bottom"))) || R.SEq(va_2241, ((V)"text-top"))) || R.SEq(va_2241, ((V)"text-bottom"))))
{
#line 1055 "platform"
return ((V)0);
}
#line 1055 "platform"
return R.Call(__vshiftLen_237, V.Undef, va_2241, cs_2238);
return V.Undef;
}));
#line 1056 "platform"
__vshiftLen_237 = R.Ctor(R.Fn("__vshiftLen", 2, (V th3983, V va_2242, V cs_2243) => {
#line 1056 "platform"
if (((!R.T(va_2242) || R.SEq(va_2242, ((V)"baseline"))) || !R.T(R.CallM(((V)R.Re("^-?[\\d.]", "")), KG.k_test, va_2242))))
{
#line 1056 "platform"
return ((V)0);
}
#line 1056 "platform"
return R.Call(__px_195, V.Undef, va_2242, ((V)JsObject.New().P(KG.k_pct, R.Call(__lineHeight_199, V.Undef, cs_2243, R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, cs_2243)))).P(KG.k_fs, R.Get(cs_2243, KG.k___fs))));
return V.Undef;
}));
#line 1057 "platform"
__atomBaseline_238 = R.Ctor(R.Fn("__atomBaseline", 1, (V th3984, V it_2244) => {
V e_2245 = default;
V b_2246 = default;
V cs_2247 = default;
V lb_2248 = default;
#line 1057 "platform"
e_2245 = R.Get(it_2244, KG.k_el);
b_2246 = R.Get(it_2244, KG.k_box);
#line 1057 "platform"
cs_2247 = R.Get(e_2245, KG.k__cs);
#line 1058 "platform"
if (R.T(R.Call(__isReplaced_205, V.Undef, e_2245)))
{
#line 1058 "platform"
if ((R.SEq(R.Get(e_2245, KG.k__tag), ((V)"input")) || R.SEq(R.Get(e_2245, KG.k__tag), ((V)"select"))))
{
V fm_2249 = default;
#line 1058 "platform"
fm_2249 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, cs_2247));
#line 1058 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Get(b_2246, KG.k_mt), R.Get(b_2246, KG.k_btw)), R.Get(b_2246, KG.k_pt)), R.Div(R.Sub(R.Sub(R.Sub(R.Sub(R.Sub(R.Get(b_2246, KG.k_bh), R.Get(b_2246, KG.k_btw)), R.Get(b_2246, KG.k_bbw)), R.Get(b_2246, KG.k_pt)), R.Get(b_2246, KG.k_pb)), R.Add(R.Get(fm_2249, KG.k_asc), R.Get(fm_2249, KG.k_desc))), ((V)2))), R.Get(fm_2249, KG.k_asc));
}
#line 1058 "platform"
return R.Sub(R.Get(it_2244, KG.k_h), R.Mul(R.Get(b_2246, KG.k_mb), ((V)0)));
}
#line 1059 "platform"
lb_2248 = R.Call(__lastBaseline_239, V.Undef, e_2245);
#line 1059 "platform"
if (((lb_2248).IsNullish || ((R.SNe(R.Get(cs_2247, KG.k_overflowY), ((V)"visible")) && !(R.Get(cs_2247, KG.k_overflowY)).IsUndef) && R.SEq(R.Get(cs_2247, KG.k_display), ((V)"inline-block")))))
{
#line 1059 "platform"
return R.Add(R.Get(b_2246, KG.k_mt), R.Get(b_2246, KG.k_bh));
}
#line 1059 "platform"
return R.Sub(lb_2248, R.Sub(R.Get(b_2246, KG.k_by), R.Get(b_2246, KG.k_mt)));
return V.Undef;
}));
#line 1060 "platform"
__lastBaseline_239 = R.Ctor(R.Fn("__lastBaseline", 1, (V th3985, V e_2250) => {
V b_2251 = default;
V last_2252 = default;
#line 1060 "platform"
b_2251 = R.Get(e_2250, KG.k__box);
#line 1060 "platform"
if (!R.T(b_2251))
{
#line 1060 "platform"
return V.Null;
}
#line 1060 "platform"
if ((R.SEq(R.Call(__inner_206, V.Undef, R.Get(e_2250, KG.k__cs)), ((V)"flex")) || R.SEq(R.Call(__inner_206, V.Undef, R.Get(e_2250, KG.k__cs)), ((V)"grid"))))
{
#line 1060 "platform"
{
foreach (V _it3986 in R.Iter(R.Get(e_2250, KG.k_children)))
{
V c_2253 = default;
c_2253 = _it3986;
{
#line 1060 "platform"
if (((R.T(R.Get(c_2253, KG.k__box)) && R.T(R.Get(c_2253, KG.k__cs))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2253, KG.k__cs)))))
{
V v_2254 = default;
#line 1060 "platform"
v_2254 = R.Call(__lastBaseline_239, V.Undef, c_2253);
#line 1060 "platform"
if (!(v_2254).IsNullish)
{
#line 1060 "platform"
return v_2254;
}
}
}
}
}
#line 1060 "platform"
return V.Null;
}
#line 1061 "platform"
if ((!(R.Get(b_2251, KG.k_lastBaseline)).IsNullish && !R.T(R.Get(b_2251, KG.k_anonLines))))
{
#line 1061 "platform"
return R.Get(b_2251, KG.k_lastBaseline);
}
#line 1061 "platform"
last_2252 = V.Null;
#line 1061 "platform"
if (!(R.Get(b_2251, KG.k_lastBaseline)).IsNullish)
{
#line 1061 "platform"
last_2252 = R.Get(b_2251, KG.k_lastBaseline);
}
#line 1061 "platform"
{
foreach (V _it3987 in R.Iter(R.Get(e_2250, KG.k_children)))
{
V c_2255 = default;
c_2255 = _it3987;
{
#line 1061 "platform"
if (((((R.T(R.Get(c_2255, KG.k__box)) && !R.T(R.Get(c_2255, KG.k__atomic))) && R.T(R.Get(c_2255, KG.k__cs))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2255, KG.k__cs)))) && R.T(R.Call(__isBlockLevel_202, V.Undef, R.Get(c_2255, KG.k__cs)))))
{
V v_2256 = default;
#line 1061 "platform"
v_2256 = R.Call(__lastBaseline_239, V.Undef, c_2255);
#line 1061 "platform"
if (!(v_2256).IsNullish)
{
#line 1061 "platform"
last_2252 = v_2256;
}
}
}
}
}
#line 1061 "platform"
return last_2252;
return V.Undef;
}));
#line 1063 "platform"
__flexItems_240 = R.Ctor(R.Fn("__flexItems", 1, (V th3988, V e_2257) => {
V out_2258 = default;
V anon_2259 = default;
V nodes_2260 = default;
V add_2261 = default;
#line 1063 "platform"
out_2258 = ((V)R.Arr());
#line 1063 "platform"
anon_2259 = V.Null;
#line 1063 "platform"
nodes_2260 = R.Get(e_2257, KG.k_childNodes);
#line 1064 "platform"
add_2261 = ((V)R.Fn("add", 1, (V _ath3989, V n_2262) => {
#line 1064 "platform"
if (!R.T(anon_2259))
{
#line 1064 "platform"
anon_2259 = ((V)JsObject.New().P(KG.k_anon, V.True).P(KG.k_nodes, ((V)R.Arr())));
#line 1064 "platform"
R.CallM(out_2258, KG.k_push, anon_2259);
}
#line 1064 "platform"
R.CallM(R.Get(anon_2259, KG.k_nodes), KG.k_push, n_2262);
return V.Undef;
}));
#line 1065 "platform"
if (((R.T(R.Get(e_2257, KG.k__pe)) && R.T(R.Get(R.Get(e_2257, KG.k__pe), KG.k_before))) && R.T(R.Get(R.Get(R.Get(e_2257, KG.k__pe), KG.k_before), KG.k_content))))
{
#line 1065 "platform"
R.CallM(out_2258, KG.k_push, ((V)JsObject.New().P(KG.k_anon, V.True).P(KG.k_nodes, ((V)R.Arr())).P(KG.k_pe, ((V)"before"))));
}
#line 1066 "platform"
{
foreach (V _it3990 in R.Iter(nodes_2260))
{
V n_2263 = default;
n_2263 = _it3990;
{
V c_2264 = default;
#line 1066 "platform"
if (R.SEq(R.Get(n_2263, KG.k_nodeType), ((V)3)))
{
#line 1066 "platform"
if (R.T(R.CallM(((V)R.Re("[^\\s]", "")), KG.k_test, R.Get(n_2263, KG.k__d))))
{
#line 1066 "platform"
R.Call(add_2261, V.Undef, n_2263);
}
else
{
#line 1066 "platform"
if (R.T(anon_2259))
{
#line 1066 "platform"
R.CallM(R.Get(anon_2259, KG.k_nodes), KG.k_push, n_2263);
}
}
#line 1066 "platform"
continue;
}
#line 1066 "platform"
if (R.SNe(R.Get(n_2263, KG.k_nodeType), ((V)1)))
{
#line 1066 "platform"
continue;
}
#line 1066 "platform"
c_2264 = R.Get(n_2263, KG.k__cs);
#line 1066 "platform"
if ((!R.T(c_2264) || R.SEq(R.Get(c_2264, KG.k_display), ((V)"none"))))
{
#line 1066 "platform"
R.Set(n_2263, KG.k__box, V.Null);
#line 1066 "platform"
continue;
}
#line 1066 "platform"
if (R.T(R.Call(__isAbs_203, V.Undef, c_2264)))
{
#line 1066 "platform"
R.CallM(out_2258, KG.k_push, ((V)JsObject.New().P(KG.k_abs, V.True).P(KG.k_el, n_2263)));
#line 1066 "platform"
continue;
}
#line 1066 "platform"
anon_2259 = V.Null;
#line 1066 "platform"
R.CallM(out_2258, KG.k_push, ((V)JsObject.New().P(KG.k_el, n_2263)));
}
}
}
#line 1067 "platform"
if (((R.T(R.Get(e_2257, KG.k__pe)) && R.T(R.Get(R.Get(e_2257, KG.k__pe), KG.k_after))) && R.T(R.Get(R.Get(R.Get(e_2257, KG.k__pe), KG.k_after), KG.k_content))))
{
#line 1067 "platform"
R.CallM(out_2258, KG.k_push, ((V)JsObject.New().P(KG.k_anon, V.True).P(KG.k_nodes, ((V)R.Arr())).P(KG.k_pe, ((V)"after"))));
}
#line 1068 "platform"
return out_2258;
return V.Undef;
}));
#line 1069 "platform"
__layoutFlex_241 = R.Ctor(R.Fn("__layoutFlex", 7, (V th3991, V[] args3991) => {
V _t3992 = default, _t3994 = default, _t3999 = default, _t4000 = default;
V e_2265 = default;
V cs_2266 = default;
V cx_2267 = default;
V cy_2268 = default;
V cw_2269 = default;
V chDef_2270 = default;
V box_2271 = default;
V dir_2272 = default;
V col_2273 = default;
V rev_2274 = default;
V wrap_2275 = default;
V rg_2276 = default;
V cg_2277 = default;
V mainGap_2278 = default;
V crossGap_2279 = default;
V raw_2280 = default;
V items_2281 = default;
V mainSize_2282 = default;
V crossSize_2283 = default;
V lines_2284 = default;
V avail_2285 = default;
V containerMain_2286 = default;
V containerCross_2287 = default;
V sumCross_2288 = default;
V cOff_2289 = default;
V cExtra_2290 = default;
V ac_2291 = default;
V freeC_2292 = default;
V cpos_2293 = default;
V maxMainEnd_2294 = default;
V maxCrossEnd_2295 = default;
e_2265 = R.Arg(args3991, 0);
cs_2266 = R.Arg(args3991, 1);
cx_2267 = R.Arg(args3991, 2);
cy_2268 = R.Arg(args3991, 3);
cw_2269 = R.Arg(args3991, 4);
chDef_2270 = R.Arg(args3991, 5);
box_2271 = R.Arg(args3991, 6);
#line 1070 "platform"
dir_2272 = (R.T(_t3992 = R.Get(cs_2266, KG.k243_flex_u2ddirecti)) ? _t3992 : ((V)"row"));
#line 1070 "platform"
col_2273 = R.CallM(dir_2272, KG.k_startsWith, ((V)"column"));
#line 1070 "platform"
rev_2274 = R.CallM(dir_2272, KG.k_endsWith, ((V)"reverse"));
#line 1070 "platform"
wrap_2275 = V.Bool(R.SNe(R.Get(cs_2266, KG.k244_flex_u2dwrap), ((V)"nowrap")));
#line 1071 "platform"
rg_2276 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2266, KG.k281_row_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2266, KG.k281_row_u2dgap)), ((V)JsObject.New().P(KG.k_pct, chDef_2270).P(KG.k_fs, R.Get(cs_2266, KG.k___fs))));
cg_2277 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2266, KG.k245_column_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2266, KG.k245_column_u2dgap)), ((V)JsObject.New().P(KG.k_pct, cw_2269).P(KG.k_fs, R.Get(cs_2266, KG.k___fs))));
#line 1072 "platform"
mainGap_2278 = (R.T(col_2273) ? rg_2276 : cg_2277);
crossGap_2279 = (R.T(col_2273) ? cg_2277 : rg_2276);
#line 1073 "platform"
raw_2280 = R.Call(__flexItems_240, V.Undef, e_2265);
#line 1073 "platform"
items_2281 = ((V)R.Arr());
#line 1074 "platform"
{
foreach (V _it3993 in R.Iter(raw_2280))
{
V it_2296 = default;
it_2296 = _it3993;
{
V c_2297 = default;
#line 1074 "platform"
if (R.T(R.Get(it_2296, KG.k_abs)))
{
#line 1074 "platform"
R.Call(__queueAbs_228, V.Undef, R.Get(it_2296, KG.k_el), cx_2267, cy_2268);
#line 1074 "platform"
continue;
}
#line 1074 "platform"
if (R.T(R.Get(it_2296, KG.k_anon)))
{
V fake_2298 = default;
#line 1074 "platform"
fake_2298 = R.Call(__anonItem_246, V.Undef, e_2265, cs_2266, it_2296);
#line 1074 "platform"
R.CallM(items_2281, KG.k_push, fake_2298);
#line 1074 "platform"
continue;
}
#line 1074 "platform"
c_2297 = R.Get(R.Get(it_2296, KG.k_el), KG.k__cs);
#line 1074 "platform"
R.CallM(items_2281, KG.k_push, ((V)JsObject.New().P(KG.k_el, R.Get(it_2296, KG.k_el)).P(KG.k_cs, c_2297).P(KG.k_order, (R.T(_t3994 = R.Pos(R.Get(c_2297, KG.k_order))) ? _t3994 : ((V)0)))));
}
}
}
#line 1075 "platform"
R.CallM(items_2281, KG.k_forEach, ((V)R.Fn("", 2, (V _ath3995, V it_2299, V i_2300) => {
return R.Set(it_2299, KG.k_idx, i_2300);
})));
#line 1075 "platform"
R.CallM(items_2281, KG.k_sort, ((V)R.Fn("", 2, (V _ath3996, V a_2301, V b_2302) => {
V _t3997 = default;
return (R.T(_t3997 = R.Sub(R.Get(a_2301, KG.k_order), R.Get(b_2302, KG.k_order))) ? _t3997 : R.Sub(R.Get(a_2301, KG.k_idx), R.Get(b_2302, KG.k_idx)));
})));
#line 1076 "platform"
mainSize_2282 = (R.T(col_2273) ? chDef_2270 : cw_2269);
#line 1077 "platform"
crossSize_2283 = (R.T(col_2273) ? cw_2269 : chDef_2270);
#line 1078 "platform"
{
foreach (V _it3998 in R.Iter(items_2281))
{
V it_2303 = default;
it_2303 = _it3998;
{
V c_2304 = default;
V E_2305 = default;
V mm_2306 = default;
V cm_2307 = default;
V fb_2308 = default;
V base_2309 = default;
V pbm_2310 = default;
V minProp_2311 = default;
V mn_2312 = default;
V maxProp_2313 = default;
V mx_2314 = default;
#line 1078 "platform"
c_2304 = R.Get(it_2303, KG.k_cs);
#line 1078 "platform"
E_2305 = (R.T(R.Get(it_2303, KG.k_anon)) ? ((V)JsObject.New().P(KG.k_ml, ((V)0)).P(KG.k_mr, ((V)0)).P(KG.k_mt, ((V)0)).P(KG.k_mb, ((V)0)).P(KG.k_pl, ((V)0)).P(KG.k_pr, ((V)0)).P(KG.k_pt, ((V)0)).P(KG.k_pb, ((V)0)).P(KG.k_bl, ((V)0)).P(KG.k_br, ((V)0)).P(KG.k_bt, ((V)0)).P(KG.k_bb, ((V)0))) : R.Call(__edges_208, V.Undef, R.Get(it_2303, KG.k_el), c_2304, cw_2269));
#line 1078 "platform"
R.Set(it_2303, KG.k_E, E_2305);
#line 1079 "platform"
mm_2306 = (R.T(col_2273) ? ((V)R.Arr(R.Get(E_2305, KG.k_mt), R.Get(E_2305, KG.k_mb))) : ((V)R.Arr(R.Get(E_2305, KG.k_ml), R.Get(E_2305, KG.k_mr))));
#line 1079 "platform"
R.Set(it_2303, KG.k_mStart, R.GetI(mm_2306, ((V)0)));
#line 1079 "platform"
R.Set(it_2303, KG.k_mEnd, R.GetI(mm_2306, ((V)1)));
#line 1079 "platform"
cm_2307 = (R.T(col_2273) ? ((V)R.Arr(R.Get(E_2305, KG.k_ml), R.Get(E_2305, KG.k_mr))) : ((V)R.Arr(R.Get(E_2305, KG.k_mt), R.Get(E_2305, KG.k_mb))));
#line 1079 "platform"
R.Set(it_2303, KG.k_cStart, R.GetI(cm_2307, ((V)0)));
#line 1079 "platform"
R.Set(it_2303, KG.k_cEnd, R.GetI(cm_2307, ((V)1)));
#line 1080 "platform"
R.Set(it_2303, KG.k_grow, (R.T(_t3999 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(c_2304, KG.k288_flex_u2dgrow))) ? _t3999 : ((V)0)));
#line 1080 "platform"
R.Set(it_2303, KG.k_shrink, ((R.Get(c_2304, KG.k289_flex_u2dshrink)).IsUndef ? ((V)1) : R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(c_2304, KG.k289_flex_u2dshrink))));
#line 1080 "platform"
if (R.T(R.Call(GL.c_isNaN.Get(), V.Undef, R.Get(it_2303, KG.k_shrink))))
{
#line 1080 "platform"
R.Set(it_2303, KG.k_shrink, ((V)1));
}
#line 1081 "platform"
fb_2308 = R.Get(c_2304, KG.k290_flex_u2dbasis);
#line 1081 "platform"
base_2309 = V.Null;
#line 1082 "platform"
if (((R.T(fb_2308) && R.SNe(fb_2308, ((V)"auto"))) && R.SNe(fb_2308, ((V)"content"))))
{
#line 1082 "platform"
if (R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, fb_2308)))
{
#line 1082 "platform"
if (!(mainSize_2282).IsNullish)
{
#line 1082 "platform"
base_2309 = R.Call(__px_195, V.Undef, fb_2308, ((V)JsObject.New().P(KG.k_pct, mainSize_2282).P(KG.k_fs, R.Get(c_2304, KG.k___fs))));
}
}
else
{
#line 1082 "platform"
base_2309 = R.Call(__lenEval_182, V.Undef, fb_2308, ((V)JsObject.New().P(KG.k_pct, mainSize_2282).P(KG.k_fs, R.Get(c_2304, KG.k___fs))));
}
#line 1082 "platform"
if ((!(base_2309).IsNullish && R.SNe(R.Get(c_2304, KG.k192_box_u2dsizing), ((V)"border-box"))))
{
#line 1082 "platform"
base_2309 = R.Add(base_2309, (R.T(col_2273) ? R.Add(R.Add(R.Add(R.Get(E_2305, KG.k_pt), R.Get(E_2305, KG.k_pb)), R.Get(E_2305, KG.k_bt)), R.Get(E_2305, KG.k_bb)) : R.Add(R.Add(R.Add(R.Get(E_2305, KG.k_pl), R.Get(E_2305, KG.k_pr)), R.Get(E_2305, KG.k_bl)), R.Get(E_2305, KG.k_br))));
}
}
#line 1083 "platform"
if (((base_2309).IsNullish && !R.T(R.Get(it_2303, KG.k_anon))))
{
#line 1083 "platform"
base_2309 = (R.T(col_2273) ? R.Call(__specH_211, V.Undef, R.Get(it_2303, KG.k_el), c_2304, chDef_2270, E_2305) : R.Call(__specW_210, V.Undef, R.Get(it_2303, KG.k_el), c_2304, cw_2269, E_2305));
#line 1083 "platform"
if ((((base_2309).IsNullish && !R.T(col_2273)) && R.T(R.Call(__isReplaced_205, V.Undef, R.Get(it_2303, KG.k_el)))))
{
#line 1083 "platform"
base_2309 = R.Get(R.Call(__replacedSize_221, V.Undef, R.Get(it_2303, KG.k_el), c_2304, E_2305, cw_2269, chDef_2270), KG.k_w);
}
}
#line 1084 "platform"
if ((base_2309).IsNullish)
{
#line 1084 "platform"
if (R.T(col_2273))
{
V w_2315 = default;
#line 1084 "platform"
w_2315 = R.Call(__flexCrossSizeGuess_243, V.Undef, it_2303, crossSize_2283, cs_2266);
#line 1084 "platform"
R.Set(it_2303, KG.k_measW, w_2315);
#line 1084 "platform"
base_2309 = R.Call(__measureHeight_244, V.Undef, it_2303, w_2315, chDef_2270);
}
else
{
V ii_2316 = default;
#line 1084 "platform"
ii_2316 = (R.T(R.Get(it_2303, KG.k_anon)) ? R.Get(it_2303, KG.k_ii) : R.Call(__intrinsic_223, V.Undef, R.Get(it_2303, KG.k_el)));
#line 1084 "platform"
base_2309 = R.Get(ii_2316, KG.k_max);
}
}
#line 1085 "platform"
pbm_2310 = (R.T(R.Get(it_2303, KG.k_anon)) ? ((V)0) : (R.T(col_2273) ? R.Add(R.Add(R.Add(R.Get(E_2305, KG.k_pt), R.Get(E_2305, KG.k_pb)), R.Get(E_2305, KG.k_bt)), R.Get(E_2305, KG.k_bb)) : R.Add(R.Add(R.Add(R.Get(E_2305, KG.k_pl), R.Get(E_2305, KG.k_pr)), R.Get(E_2305, KG.k_bl)), R.Get(E_2305, KG.k_br))));
#line 1085 "platform"
base_2309 = R.CallM(GL.c_Math.Get(), KG.k_max, base_2309, pbm_2310);
#line 1086 "platform"
R.Set(it_2303, KG.k_base, base_2309);
#line 1088 "platform"
minProp_2311 = (R.T(col_2273) ? R.Get(c_2304, KG.k197_min_u2dheight) : R.Get(c_2304, KG.k195_min_u2dwidth));
#line 1088 "platform"
mn_2312 = V.Undef;
#line 1089 "platform"
if (R.T(R.Get(it_2303, KG.k_anon)))
{
#line 1089 "platform"
mn_2312 = (R.T(col_2273) ? ((V)0) : R.Get(R.Get(it_2303, KG.k_ii), KG.k_min));
}
else
{
#line 1090 "platform"
if ((R.SEq(minProp_2311, ((V)"auto")) || (minProp_2311).IsUndef))
{
#line 1090 "platform"
if ((R.SNe((R.T(col_2273) ? R.Get(c_2304, KG.k_overflowY) : R.Get(c_2304, KG.k_overflowX)), ((V)"visible")) && !((R.T(col_2273) ? R.Get(c_2304, KG.k_overflowY) : R.Get(c_2304, KG.k_overflowX))).IsUndef))
{
#line 1090 "platform"
mn_2312 = ((V)0);
}
else
{
#line 1090 "platform"
if (R.T(col_2273))
{
V sh_2317 = default;
#line 1090 "platform"
sh_2317 = R.Call(__specH_211, V.Undef, R.Get(it_2303, KG.k_el), c_2304, chDef_2270, E_2305);
#line 1090 "platform"
mn_2312 = (!(sh_2317).IsNullish ? R.CallM(GL.c_Math.Get(), KG.k_min, sh_2317, base_2309) : R.CallM(GL.c_Math.Get(), KG.k_min, base_2309, R.Call(__measureHeight_244, V.Undef, it_2303, R.Call(__flexCrossSizeGuess_243, V.Undef, it_2303, crossSize_2283, cs_2266), chDef_2270)));
}
else
{
V ii_2318 = default;
V sw_2319 = default;
#line 1090 "platform"
ii_2318 = R.Call(__intrinsic_223, V.Undef, R.Get(it_2303, KG.k_el));
#line 1090 "platform"
sw_2319 = R.Call(__specW_210, V.Undef, R.Get(it_2303, KG.k_el), c_2304, cw_2269, E_2305);
#line 1090 "platform"
mn_2312 = (!(sw_2319).IsNullish ? R.CallM(GL.c_Math.Get(), KG.k_min, sw_2319, R.Get(ii_2318, KG.k_min)) : R.Get(ii_2318, KG.k_min));
#line 1090 "platform"
if (R.T(R.Call(__isReplaced_205, V.Undef, R.Get(it_2303, KG.k_el))))
{
#line 1090 "platform"
mn_2312 = R.CallM(GL.c_Math.Get(), KG.k_min, mn_2312, base_2309);
}
}
}
}
else
{
#line 1091 "platform"
mn_2312 = (R.T(_t4000 = R.Call(__lenEval_182, V.Undef, minProp_2311, ((V)JsObject.New().P(KG.k_pct, (R.T(col_2273) ? chDef_2270 : cw_2269)).P(KG.k_fs, R.Get(c_2304, KG.k___fs))))) ? _t4000 : ((V)0));
#line 1091 "platform"
if (R.SNe(R.Get(c_2304, KG.k192_box_u2dsizing), ((V)"border-box")))
{
#line 1091 "platform"
mn_2312 = R.Add(mn_2312, (R.T(col_2273) ? R.Add(R.Add(R.Add(R.Get(E_2305, KG.k_pt), R.Get(E_2305, KG.k_pb)), R.Get(E_2305, KG.k_bt)), R.Get(E_2305, KG.k_bb)) : R.Add(R.Add(R.Add(R.Get(E_2305, KG.k_pl), R.Get(E_2305, KG.k_pr)), R.Get(E_2305, KG.k_bl)), R.Get(E_2305, KG.k_br))));
}
}
}
#line 1092 "platform"
maxProp_2313 = (R.T(col_2273) ? R.Get(c_2304, KG.k196_max_u2dheight) : R.Get(c_2304, KG.k194_max_u2dwidth));
#line 1092 "platform"
mx_2314 = ((V)double.PositiveInfinity);
#line 1092 "platform"
if ((((!R.T(R.Get(it_2303, KG.k_anon)) && R.T(maxProp_2313)) && R.SNe(maxProp_2313, ((V)"none"))) && !(R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, maxProp_2313)) && ((R.T(col_2273) ? chDef_2270 : cw_2269)).IsNullish)))
{
V v_2320 = default;
#line 1092 "platform"
v_2320 = R.Call(__lenEval_182, V.Undef, maxProp_2313, ((V)JsObject.New().P(KG.k_pct, (R.T(col_2273) ? chDef_2270 : cw_2269)).P(KG.k_fs, R.Get(c_2304, KG.k___fs))));
#line 1092 "platform"
if (!(v_2320).IsNullish)
{
#line 1092 "platform"
mx_2314 = R.Add(v_2320, (R.SNe(R.Get(c_2304, KG.k192_box_u2dsizing), ((V)"border-box")) ? (R.T(col_2273) ? R.Add(R.Add(R.Add(R.Get(E_2305, KG.k_pt), R.Get(E_2305, KG.k_pb)), R.Get(E_2305, KG.k_bt)), R.Get(E_2305, KG.k_bb)) : R.Add(R.Add(R.Add(R.Get(E_2305, KG.k_pl), R.Get(E_2305, KG.k_pr)), R.Get(E_2305, KG.k_bl)), R.Get(E_2305, KG.k_br))) : ((V)0)));
}
}
#line 1093 "platform"
mn_2312 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2312, pbm_2310);
#line 1093 "platform"
R.Set(it_2303, KG.k_min, mn_2312);
#line 1093 "platform"
R.Set(it_2303, KG.k_max, R.CallM(GL.c_Math.Get(), KG.k_max, mn_2312, mx_2314));
#line 1093 "platform"
R.Set(it_2303, KG.k_hyp, R.CallM(GL.c_Math.Get(), KG.k_max, mn_2312, R.CallM(GL.c_Math.Get(), KG.k_min, mx_2314, base_2309)));
}
}
}
#line 1095 "platform"
lines_2284 = ((V)R.Arr());
#line 1095 "platform"
avail_2285 = (!(mainSize_2282).IsNullish ? mainSize_2282 : ((V)double.PositiveInfinity));
#line 1096 "platform"
if ((!R.T(wrap_2275) || !R.T(R.Call(GL.c_isFinite.Get(), V.Undef, avail_2285))))
{
#line 1096 "platform"
R.CallM(lines_2284, KG.k_push, R.CallM(items_2281, KG.k_slice));
}
else
{
V cur_2321 = default;
V used_2322 = default;
#line 1096 "platform"
cur_2321 = ((V)R.Arr());
used_2322 = ((V)0);
#line 1096 "platform"
{
foreach (V _it4001 in R.Iter(items_2281))
{
V it_2323 = default;
it_2323 = _it4001;
{
V ow_2324 = default;
#line 1096 "platform"
ow_2324 = R.Add(R.Add(R.Get(it_2323, KG.k_hyp), R.Call(__mnum_209, V.Undef, R.Get(it_2323, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2323, KG.k_mEnd)));
#line 1096 "platform"
if ((R.T(R.Get(cur_2321, KG.k_length)) && R.Gt(R.Add(R.Add(used_2322, mainGap_2278), ow_2324), R.Add(avail_2285, ((V)(0.01D))))))
{
#line 1096 "platform"
R.CallM(lines_2284, KG.k_push, cur_2321);
#line 1096 "platform"
cur_2321 = ((V)R.Arr());
#line 1096 "platform"
used_2322 = ((V)0);
}
#line 1096 "platform"
used_2322 = R.Add(used_2322, R.Add((R.T(R.Get(cur_2321, KG.k_length)) ? mainGap_2278 : ((V)0)), ow_2324));
#line 1096 "platform"
R.CallM(cur_2321, KG.k_push, it_2323);
}
}
}
#line 1096 "platform"
if (R.T(R.Get(cur_2321, KG.k_length)))
{
#line 1096 "platform"
R.CallM(lines_2284, KG.k_push, cur_2321);
}
}
#line 1098 "platform"
containerMain_2286 = mainSize_2282;
#line 1099 "platform"
if ((containerMain_2286).IsNullish)
{
V mx_2325 = default;
#line 1099 "platform"
mx_2325 = ((V)0);
#line 1099 "platform"
{
foreach (V _it4002 in R.Iter(lines_2284))
{
V L_2326 = default;
L_2326 = _it4002;
{
V s_2327 = default;
#line 1099 "platform"
s_2327 = ((V)0);
#line 1099 "platform"
R.CallM(L_2326, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4003, V it_2328, V i_2329) => {
#line 1099 "platform"
s_2327 = R.Add(s_2327, R.Add(R.Add(R.Add(R.Get(it_2328, KG.k_hyp), R.Call(__mnum_209, V.Undef, R.Get(it_2328, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2328, KG.k_mEnd))), (R.T(i_2329) ? mainGap_2278 : ((V)0))));
return V.Undef;
})));
#line 1099 "platform"
mx_2325 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2325, s_2327);
}
}
}
#line 1099 "platform"
containerMain_2286 = mx_2325;
}
#line 1100 "platform"
{
foreach (V _it4004 in R.Iter(lines_2284))
{
V L_2330 = default;
L_2330 = _it4004;
{
#line 1100 "platform"
R.Call(__resolveFlex_245, V.Undef, L_2330, containerMain_2286, mainGap_2278);
}
}
}
#line 1102 "platform"
{
foreach (V _it4005 in R.Iter(lines_2284))
{
V L_2331 = default;
L_2331 = _it4005;
{
V lc_2332 = default;
#line 1102 "platform"
lc_2332 = ((V)0);
#line 1102 "platform"
{
foreach (V _it4006 in R.Iter(L_2331))
{
V it_2333 = default;
it_2333 = _it4006;
{
V mainB_2334 = default;
V cross_2335 = default;
#line 1102 "platform"
mainB_2334 = R.Get(it_2333, KG.k_size);
#line 1102 "platform"
cross_2335 = V.Undef;
#line 1103 "platform"
if (R.T(col_2273))
{
V sw_2336 = default;
#line 1103 "platform"
sw_2336 = (R.T(R.Get(it_2333, KG.k_anon)) ? V.Null : R.Call(__specW_210, V.Undef, R.Get(it_2333, KG.k_el), R.Get(it_2333, KG.k_cs), cw_2269, R.Get(it_2333, KG.k_E)));
#line 1103 "platform"
if (!(sw_2336).IsNullish)
{
#line 1103 "platform"
cross_2335 = sw_2336;
}
else
{
#line 1103 "platform"
if ((((R.SEq(R.Call(__alignSelf_242, V.Undef, it_2333, cs_2266), ((V)"stretch")) && R.SNe(R.Get(it_2333, KG.k_cStart), ((V)"auto"))) && R.SNe(R.Get(it_2333, KG.k_cEnd), ((V)"auto"))) && !(crossSize_2283).IsNullish))
{
#line 1103 "platform"
cross_2335 = R.Sub(R.Sub(crossSize_2283, R.Call(__mnum_209, V.Undef, R.Get(it_2333, KG.k_cStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2333, KG.k_cEnd)));
}
else
{
V ii_2337 = default;
V av_2338 = default;
#line 1103 "platform"
ii_2337 = (R.T(R.Get(it_2333, KG.k_anon)) ? R.Get(it_2333, KG.k_ii) : R.Call(__intrinsic_223, V.Undef, R.Get(it_2333, KG.k_el)));
#line 1103 "platform"
av_2338 = R.Sub(R.Sub((!(crossSize_2283).IsNullish ? crossSize_2283 : cw_2269), R.Call(__mnum_209, V.Undef, R.Get(it_2333, KG.k_cStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2333, KG.k_cEnd)));
#line 1103 "platform"
cross_2335 = R.CallM(GL.c_Math.Get(), KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(ii_2337, KG.k_min), av_2338), R.Get(ii_2337, KG.k_max));
}
}
#line 1103 "platform"
if (!R.T(R.Get(it_2333, KG.k_anon)))
{
#line 1103 "platform"
cross_2335 = R.Call(__clampW_212, V.Undef, cross_2335, R.Get(it_2333, KG.k_cs), cw_2269, R.Get(it_2333, KG.k_E));
}
#line 1103 "platform"
R.Set(it_2333, KG.k_cross, cross_2335);
#line 1103 "platform"
R.Set(it_2333, KG.k_lay, R.CallN(__layoutItem_247, V.Undef, it_2333, cx_2267, cy_2268, cross_2335, mainB_2334, cw_2269, chDef_2270, V.True));
}
else
{
V sh_2339 = default;
V lay_2340 = default;
#line 1104 "platform"
sh_2339 = (R.T(R.Get(it_2333, KG.k_anon)) ? V.Null : R.Call(__specH_211, V.Undef, R.Get(it_2333, KG.k_el), R.Get(it_2333, KG.k_cs), chDef_2270, R.Get(it_2333, KG.k_E)));
#line 1104 "platform"
lay_2340 = R.CallN(__layoutItem_247, V.Undef, it_2333, cx_2267, cy_2268, mainB_2334, sh_2339, cw_2269, chDef_2270, V.False);
#line 1104 "platform"
R.Set(it_2333, KG.k_lay, lay_2340);
#line 1104 "platform"
R.Set(it_2333, KG.k_cross, R.Get(lay_2340, KG.k_bh));
}
#line 1105 "platform"
lc_2332 = R.CallM(GL.c_Math.Get(), KG.k_max, lc_2332, R.Add(R.Add(R.Get(it_2333, KG.k_cross), R.Call(__mnum_209, V.Undef, R.Get(it_2333, KG.k_cStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2333, KG.k_cEnd))));
}
}
}
#line 1106 "platform"
R.Set(L_2331, KG.k_cross, lc_2332);
}
}
}
#line 1107 "platform"
containerCross_2287 = crossSize_2283;
#line 1108 "platform"
if (((!R.T(wrap_2275) && R.SEq(R.Get(lines_2284, KG.k_length), ((V)1))) && !(containerCross_2287).IsNullish))
{
#line 1108 "platform"
R.Set(R.GetI(lines_2284, ((V)0)), KG.k_cross, containerCross_2287);
}
#line 1109 "platform"
sumCross_2288 = ((V)0);
#line 1109 "platform"
R.CallM(lines_2284, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4007, V L_2341, V i_2342) => {
#line 1109 "platform"
sumCross_2288 = R.Add(sumCross_2288, R.Add(R.Get(L_2341, KG.k_cross), (R.T(i_2342) ? crossGap_2279 : ((V)0))));
return V.Undef;
})));
#line 1110 "platform"
if ((containerCross_2287).IsNullish)
{
#line 1110 "platform"
containerCross_2287 = sumCross_2288;
}
#line 1112 "platform"
cOff_2289 = ((V)0);
cExtra_2290 = ((V)0);
#line 1112 "platform"
ac_2291 = R.Get(cs_2266, KG.k296_align_u2dconten);
#line 1112 "platform"
freeC_2292 = R.Sub(containerCross_2287, sumCross_2288);
#line 1113 "platform"
if ((R.T(wrap_2275) && R.T(R.Get(lines_2284, KG.k_length))))
{
#line 1113 "platform"
if (R.SEq(ac_2291, ((V)"center")))
{
#line 1113 "platform"
cOff_2289 = R.Div(freeC_2292, ((V)2));
}
else
{
#line 1113 "platform"
if ((R.SEq(ac_2291, ((V)"flex-end")) || R.SEq(ac_2291, ((V)"end"))))
{
#line 1113 "platform"
cOff_2289 = freeC_2292;
}
else
{
#line 1113 "platform"
if ((R.SEq(ac_2291, ((V)"space-between")) && R.Gt(R.Get(lines_2284, KG.k_length), ((V)1))))
{
#line 1113 "platform"
cExtra_2290 = R.Div(freeC_2292, R.Sub(R.Get(lines_2284, KG.k_length), ((V)1)));
}
else
{
#line 1113 "platform"
if (R.SEq(ac_2291, ((V)"space-around")))
{
#line 1113 "platform"
cExtra_2290 = R.Div(freeC_2292, R.Get(lines_2284, KG.k_length));
#line 1113 "platform"
cOff_2289 = R.Div(cExtra_2290, ((V)2));
}
else
{
#line 1113 "platform"
if (((R.SEq(ac_2291, ((V)"normal")) || R.SEq(ac_2291, ((V)"stretch"))) && R.Gt(freeC_2292, ((V)0))))
{
V add_2343 = default;
#line 1113 "platform"
add_2343 = R.Div(freeC_2292, R.Get(lines_2284, KG.k_length));
#line 1113 "platform"
{
foreach (V _it4008 in R.Iter(lines_2284))
{
V L_2344 = default;
L_2344 = _it4008;
{
#line 1113 "platform"
R.Set(L_2344, KG.k_cross, R.Add(R.Get(L_2344, KG.k_cross), add_2343));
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
#line 1114 "platform"
if ((!R.T(wrap_2275) && R.SEq(R.Get(lines_2284, KG.k_length), ((V)1))))
{
#line 1114 "platform"
R.Set(R.GetI(lines_2284, ((V)0)), KG.k_cross, containerCross_2287);
}
}
#line 1116 "platform"
cpos_2293 = cOff_2289;
#line 1116 "platform"
maxMainEnd_2294 = ((V)0);
maxCrossEnd_2295 = ((V)0);
#line 1117 "platform"
{
foreach (V _it4009 in R.Iter(lines_2284))
{
V L_2345 = default;
L_2345 = _it4009;
{
V used_2346 = default;
V free_2347 = default;
V autoM_2348 = default;
V pos_2349 = default;
V between_2350 = default;
V jc_2351 = default;
V am_2352 = default;
V seq_2353 = default;
#line 1117 "platform"
used_2346 = ((V)0);
#line 1117 "platform"
R.CallM(L_2345, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4010, V it_2354, V i_2355) => {
#line 1117 "platform"
used_2346 = R.Add(used_2346, R.Add(R.Add(R.Add(R.Get(it_2354, KG.k_size), R.Call(__mnum_209, V.Undef, R.Get(it_2354, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2354, KG.k_mEnd))), (R.T(i_2355) ? mainGap_2278 : ((V)0))));
return V.Undef;
})));
#line 1117 "platform"
free_2347 = R.Sub(containerMain_2286, used_2346);
#line 1118 "platform"
autoM_2348 = ((V)0);
#line 1118 "platform"
{
foreach (V _it4011 in R.Iter(L_2345))
{
V it_2356 = default;
it_2356 = _it4011;
{
#line 1118 "platform"
if (R.SEq(R.Get(it_2356, KG.k_mStart), ((V)"auto")))
{
#line 1118 "platform"
R.PostInc(ref autoM_2348, 1);
}
#line 1118 "platform"
if (R.SEq(R.Get(it_2356, KG.k_mEnd), ((V)"auto")))
{
#line 1118 "platform"
R.PostInc(ref autoM_2348, 1);
}
}
}
}
#line 1119 "platform"
pos_2349 = ((V)0);
between_2350 = ((V)0);
#line 1119 "platform"
jc_2351 = R.Get(cs_2266, KG.k297_justify_u2dcont);
#line 1120 "platform"
if ((R.T(autoM_2348) && R.Gt(free_2347, ((V)0))))
{
}
else
{
#line 1120 "platform"
if (R.SEq(jc_2351, ((V)"center")))
{
#line 1120 "platform"
pos_2349 = R.Div(free_2347, ((V)2));
}
else
{
#line 1120 "platform"
if (((R.SEq(jc_2351, ((V)"flex-end")) || R.SEq(jc_2351, ((V)"end"))) || (R.SEq(jc_2351, ((V)"right")) && !R.T(col_2273))))
{
#line 1120 "platform"
pos_2349 = free_2347;
}
else
{
#line 1120 "platform"
if ((R.SEq(jc_2351, ((V)"space-between")) && R.Gt(R.Get(L_2345, KG.k_length), ((V)1))))
{
#line 1120 "platform"
between_2350 = R.Div(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), free_2347), R.Sub(R.Get(L_2345, KG.k_length), ((V)1)));
}
else
{
#line 1120 "platform"
if ((R.SEq(jc_2351, ((V)"space-between")) && R.Lt(free_2347, ((V)0))))
{
}
else
{
#line 1120 "platform"
if (R.SEq(jc_2351, ((V)"space-around")))
{
#line 1120 "platform"
between_2350 = R.Div(free_2347, R.Get(L_2345, KG.k_length));
#line 1120 "platform"
pos_2349 = R.Div(between_2350, ((V)2));
}
else
{
#line 1120 "platform"
if (R.SEq(jc_2351, ((V)"space-evenly")))
{
#line 1120 "platform"
between_2350 = R.Div(free_2347, R.Add(R.Get(L_2345, KG.k_length), ((V)1)));
#line 1120 "platform"
pos_2349 = between_2350;
}
}
}
}
}
}
}
#line 1121 "platform"
if ((R.Lt(free_2347, ((V)0)) && ((R.SEq(jc_2351, ((V)"space-between")) || R.SEq(jc_2351, ((V)"space-around"))) || R.SEq(jc_2351, ((V)"space-evenly")))))
{
#line 1121 "platform"
between_2350 = ((V)0);
pos_2349 = (R.SEq(jc_2351, ((V)"space-between")) ? ((V)0) : ((R.Lt(pos_2349, ((V)0)) && R.SNe(jc_2351, ((V)"center"))) ? ((V)0) : pos_2349));
}
#line 1122 "platform"
am_2352 = ((R.T(autoM_2348) && R.Gt(free_2347, ((V)0))) ? R.Div(free_2347, autoM_2348) : ((V)0));
#line 1123 "platform"
seq_2353 = (R.T(rev_2274) ? R.CallM(R.CallM(L_2345, KG.k_slice), KG.k_reverse) : L_2345);
#line 1124 "platform"
{
foreach (V _it4012 in R.Iter(seq_2353))
{
V it_2357 = default;
it_2357 = _it4012;
{
V ms_2358 = default;
V me_2359 = default;
V mainStart_2360 = default;
V as_2361 = default;
V cs0_2362 = default;
V ce0_2363 = default;
V cross_2364 = default;
V lineCross_2365 = default;
V cpos2_2366 = default;
V freeI_2367 = default;
V ix_2368 = default;
V iy_2369 = default;
#line 1124 "platform"
ms_2358 = (R.SEq(R.Get(it_2357, KG.k_mStart), ((V)"auto")) ? am_2352 : R.Call(__mnum_209, V.Undef, R.Get(it_2357, KG.k_mStart)));
me_2359 = (R.SEq(R.Get(it_2357, KG.k_mEnd), ((V)"auto")) ? am_2352 : R.Call(__mnum_209, V.Undef, R.Get(it_2357, KG.k_mEnd)));
#line 1125 "platform"
mainStart_2360 = R.Add(pos_2349, ms_2358);
#line 1125 "platform"
pos_2349 = R.Add(pos_2349, R.Add(R.Add(R.Add(R.Add(ms_2358, R.Get(it_2357, KG.k_size)), me_2359), mainGap_2278), between_2350));
#line 1126 "platform"
as_2361 = R.Call(__alignSelf_242, V.Undef, it_2357, cs_2266);
#line 1126 "platform"
cs0_2362 = (R.SEq(R.Get(it_2357, KG.k_cStart), ((V)"auto")) ? ((V)0) : R.Call(__mnum_209, V.Undef, R.Get(it_2357, KG.k_cStart)));
ce0_2363 = (R.SEq(R.Get(it_2357, KG.k_cEnd), ((V)"auto")) ? ((V)0) : R.Call(__mnum_209, V.Undef, R.Get(it_2357, KG.k_cEnd)));
#line 1127 "platform"
cross_2364 = R.Get(it_2357, KG.k_cross);
#line 1127 "platform"
lineCross_2365 = R.Get(L_2345, KG.k_cross);
#line 1128 "platform"
if (((R.SEq(as_2361, ((V)"stretch")) && R.SNe(R.Get(it_2357, KG.k_cStart), ((V)"auto"))) && R.SNe(R.Get(it_2357, KG.k_cEnd), ((V)"auto"))))
{
V hasSpec_2370 = default;
#line 1128 "platform"
hasSpec_2370 = (R.T(R.Get(it_2357, KG.k_anon)) ? V.False : V.Bool(!((R.T(col_2273) ? R.Call(__specW_210, V.Undef, R.Get(it_2357, KG.k_el), R.Get(it_2357, KG.k_cs), cw_2269, R.Get(it_2357, KG.k_E)) : R.Call(__specH_211, V.Undef, R.Get(it_2357, KG.k_el), R.Get(it_2357, KG.k_cs), chDef_2270, R.Get(it_2357, KG.k_E)))).IsNullish));
#line 1128 "platform"
if (!R.T(hasSpec_2370))
{
V nc_2371 = default;
#line 1128 "platform"
nc_2371 = R.Sub(R.Sub(lineCross_2365, cs0_2362), ce0_2363);
#line 1128 "platform"
if (!R.T(R.Get(it_2357, KG.k_anon)))
{
#line 1128 "platform"
nc_2371 = (R.T(col_2273) ? R.Call(__clampW_212, V.Undef, nc_2371, R.Get(it_2357, KG.k_cs), cw_2269, R.Get(it_2357, KG.k_E)) : R.Call(__clampH_213, V.Undef, nc_2371, R.Get(it_2357, KG.k_cs), chDef_2270, R.Get(it_2357, KG.k_E)));
}
#line 1128 "platform"
if ((R.Gt(R.CallM(GL.c_Math.Get(), KG.k_abs, R.Sub(nc_2371, cross_2364)), ((V)(0.01D))) || !R.T(col_2273)))
{
#line 1128 "platform"
cross_2364 = nc_2371;
#line 1128 "platform"
R.Set(it_2357, KG.k_lay, R.CallN(__layoutItem_247, V.Undef, it_2357, cx_2267, cy_2268, (R.T(col_2273) ? cross_2364 : R.Get(it_2357, KG.k_size)), (R.T(col_2273) ? R.Get(it_2357, KG.k_size) : cross_2364), cw_2269, chDef_2270, col_2273, V.True));
}
}
}
#line 1129 "platform"
cpos2_2366 = V.Undef;
#line 1129 "platform"
freeI_2367 = R.Sub(R.Sub(R.Sub(lineCross_2365, cross_2364), cs0_2362), ce0_2363);
#line 1130 "platform"
if ((R.SEq(R.Get(it_2357, KG.k_cStart), ((V)"auto")) && R.SEq(R.Get(it_2357, KG.k_cEnd), ((V)"auto"))))
{
#line 1130 "platform"
cpos2_2366 = R.Add(cs0_2362, R.Div(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), freeI_2367), ((V)2)));
}
else
{
#line 1130 "platform"
if (R.SEq(R.Get(it_2357, KG.k_cStart), ((V)"auto")))
{
#line 1130 "platform"
cpos2_2366 = R.Add(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), freeI_2367), cs0_2362);
}
else
{
#line 1130 "platform"
if (R.SEq(R.Get(it_2357, KG.k_cEnd), ((V)"auto")))
{
#line 1130 "platform"
cpos2_2366 = cs0_2362;
}
else
{
#line 1131 "platform"
if (R.SEq(as_2361, ((V)"center")))
{
#line 1131 "platform"
cpos2_2366 = R.Add(cs0_2362, R.Div(freeI_2367, ((V)2)));
}
else
{
#line 1131 "platform"
if (((R.SEq(as_2361, ((V)"flex-end")) || R.SEq(as_2361, ((V)"end"))) || R.SEq(as_2361, ((V)"self-end"))))
{
#line 1131 "platform"
cpos2_2366 = R.Add(cs0_2362, freeI_2367);
}
else
{
#line 1131 "platform"
cpos2_2366 = cs0_2362;
}
}
}
}
}
#line 1132 "platform"
ix_2368 = (R.T(col_2273) ? R.Add(R.Add(cx_2267, cpos_2293), cpos2_2366) : R.Add(cx_2267, mainStart_2360));
iy_2369 = (R.T(col_2273) ? R.Add(cy_2268, mainStart_2360) : R.Add(R.Add(cy_2268, cpos_2293), cpos2_2366));
#line 1133 "platform"
R.Call(__placeItem_248, V.Undef, it_2357, ix_2368, iy_2369);
#line 1134 "platform"
maxMainEnd_2294 = R.CallM(GL.c_Math.Get(), KG.k_max, maxMainEnd_2294, R.Add(R.Add(mainStart_2360, R.Get(it_2357, KG.k_size)), me_2359));
#line 1134 "platform"
maxCrossEnd_2295 = R.CallM(GL.c_Math.Get(), KG.k_max, maxCrossEnd_2295, R.Add(R.Add(R.Add(cpos_2293, cpos2_2366), cross_2364), ce0_2363));
}
}
}
#line 1135 "platform"
if (R.T(rev_2274))
{
#line 1135 "platform"
{
foreach (V _it4013 in R.Iter(L_2345))
{
V it_2372 = default;
it_2372 = _it4013;
{
V b_2373 = default;
#line 1135 "platform"
b_2373 = R.Get(it_2372, KG.k_lay);
#line 1135 "platform"
if (!R.T(b_2373))
{
#line 1135 "platform"
continue;
}
#line 1135 "platform"
if (R.T(col_2273))
{
V ny_2374 = default;
#line 1135 "platform"
ny_2374 = R.Sub(R.Sub(R.Add(cy_2268, containerMain_2286), R.Sub(R.Get(b_2373, KG.k_by), cy_2268)), R.Get(b_2373, KG.k_bh));
#line 1135 "platform"
R.Call(__placeItemAbs_249, V.Undef, it_2372, R.Get(b_2373, KG.k_bx), ny_2374);
}
else
{
V nx_2375 = default;
#line 1135 "platform"
nx_2375 = R.Sub(R.Sub(R.Add(cx_2267, containerMain_2286), R.Sub(R.Get(b_2373, KG.k_bx), cx_2267)), R.Get(b_2373, KG.k_bw));
#line 1135 "platform"
R.Call(__placeItemAbs_249, V.Undef, it_2372, nx_2375, R.Get(b_2373, KG.k_by));
}
}
}
}
}
#line 1136 "platform"
cpos_2293 = R.Add(cpos_2293, R.Add(R.Add(R.Get(L_2345, KG.k_cross), crossGap_2279), cExtra_2290));
}
}
}
#line 1137 "platform"
R.Set(box_2271, KG.k_contentRight, (R.T(col_2273) ? R.Add(cx_2267, R.CallM(GL.c_Math.Get(), KG.k_max, cw_2269, maxCrossEnd_2295)) : R.Add(cx_2267, R.CallM(GL.c_Math.Get(), KG.k_max, cw_2269, maxMainEnd_2294))));
#line 1137 "platform"
R.Set(box_2271, KG.k_contentBottom, (R.T(col_2273) ? R.Add(cy_2268, R.CallM(GL.c_Math.Get(), KG.k_max, maxMainEnd_2294, ((V)0))) : R.Add(cy_2268, R.CallM(GL.c_Math.Get(), KG.k_max, maxCrossEnd_2295, ((V)0)))));
#line 1139 "platform"
return (R.T(col_2273) ? (!(mainSize_2282).IsNullish ? mainSize_2282 : containerMain_2286) : containerCross_2287);
return V.Undef;
}));
#line 1140 "platform"
__alignSelf_242 = R.Ctor(R.Fn("__alignSelf", 2, (V th4014, V it_2376, V cs_2377) => {
V a_2378 = default;
#line 1140 "platform"
a_2378 = (R.T(R.Get(it_2376, KG.k_anon)) ? ((V)"auto") : R.Get(R.Get(it_2376, KG.k_cs), KG.k299_align_u2dself));
#line 1140 "platform"
if ((!R.T(a_2378) || R.SEq(a_2378, ((V)"auto"))))
{
#line 1140 "platform"
a_2378 = R.Get(cs_2377, KG.k300_align_u2ditems);
}
#line 1140 "platform"
if ((!R.T(a_2378) || R.SEq(a_2378, ((V)"normal"))))
{
#line 1140 "platform"
a_2378 = ((V)"stretch");
}
#line 1140 "platform"
if (((R.SEq(a_2378, ((V)"baseline")) || R.SEq(a_2378, ((V)"first baseline"))) || R.SEq(a_2378, ((V)"last baseline"))))
{
#line 1140 "platform"
a_2378 = ((V)"flex-start");
}
#line 1140 "platform"
if ((R.SEq(a_2378, ((V)"start")) || R.SEq(a_2378, ((V)"self-start"))))
{
#line 1140 "platform"
a_2378 = ((V)"flex-start");
}
#line 1140 "platform"
return a_2378;
return V.Undef;
}));
#line 1141 "platform"
__flexCrossSizeGuess_243 = R.Ctor(R.Fn("__flexCrossSizeGuess", 3, (V th4015, V it_2379, V crossSize_2380, V cs_2381) => {
V sw_2382 = default;
V st_2383 = default;
V ii_2384 = default;
V av_2385 = default;
#line 1141 "platform"
if (R.T(R.Get(it_2379, KG.k_anon)))
{
#line 1141 "platform"
return (!(crossSize_2380).IsNullish ? crossSize_2380 : R.CallM(GL.c_Math.Get(), KG.k_min, R.Get(R.Get(it_2379, KG.k_ii), KG.k_max), GL.c_innerWidth.Get()));
}
#line 1141 "platform"
sw_2382 = R.Call(__specW_210, V.Undef, R.Get(it_2379, KG.k_el), R.Get(it_2379, KG.k_cs), crossSize_2380, R.Get(it_2379, KG.k_E));
#line 1141 "platform"
if (!(sw_2382).IsNullish)
{
#line 1141 "platform"
return sw_2382;
}
#line 1141 "platform"
st_2383 = V.Bool(R.SEq(R.Call(__alignSelf_242, V.Undef, it_2379, cs_2381), ((V)"stretch")));
#line 1141 "platform"
if ((R.T(st_2383) && !(crossSize_2380).IsNullish))
{
#line 1141 "platform"
return R.Sub(R.Sub(crossSize_2380, R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2379, KG.k_E), KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2379, KG.k_E), KG.k_mr)));
}
#line 1141 "platform"
ii_2384 = R.Call(__intrinsic_223, V.Undef, R.Get(it_2379, KG.k_el));
#line 1141 "platform"
av_2385 = R.Sub(R.Sub((!(crossSize_2380).IsNullish ? crossSize_2380 : GL.c_innerWidth.Get()), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2379, KG.k_E), KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2379, KG.k_E), KG.k_mr)));
#line 1141 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(ii_2384, KG.k_min), av_2385), R.Get(ii_2384, KG.k_max));
return V.Undef;
}));
#line 1142 "platform"
__measureHeight_244 = R.Ctor(R.Fn("__measureHeight", 3, (V th4016, V it_2386, V w_2387, V chDef_2388) => {
#line 1142 "platform"
R.PostInc(ref __measuring_191, 1);
#line 1142 "platform"
try
{
V b_2389 = default;
#line 1142 "platform"
if (R.T(R.Get(it_2386, KG.k_anon)))
{
V tmp_2390 = default;
V h_2391 = default;
#line 1142 "platform"
tmp_2390 = ((V)JsObject.New().P(KG.k_lines, V.Null));
#line 1142 "platform"
h_2391 = R.CallN(__layoutInline_232, V.Undef, R.Get(it_2386, KG.k_owner), R.Get(R.Get(it_2386, KG.k_owner), KG.k__cs), R.Get(it_2386, KG.k_nodes), ((V)0), ((V)0), w_2387, tmp_2390, R.Get(it_2386, KG.k_pe));
#line 1142 "platform"
return h_2391;
}
#line 1142 "platform"
b_2389 = R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(it_2386, KG.k_el), ((V)0), ((V)0), w_2387, V.Null, ((V)JsObject.New().P(KG.k_forceW, w_2387).P(KG.k_E, R.Get(it_2386, KG.k_E)).P(KG.k_noAutoMargin, V.True)));
#line 1142 "platform"
return R.Get(b_2389, KG.k_bh);
}
finally
{
#line 1142 "platform"
R.PostInc(ref __measuring_191, -1);
}
return V.Undef;
}));
#line 1143 "platform"
__resolveFlex_245 = R.Ctor(R.Fn("__resolveFlex", 3, (V th4017, V L_2392, V containerMain_2393, V gap_2394) => {
V _t4020 = default, _t4021 = default;
V used_2395 = default;
V growing_2396 = default;
#line 1143 "platform"
used_2395 = ((V)0);
#line 1143 "platform"
R.CallM(L_2392, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4018, V it_2397, V i_2398) => {
#line 1143 "platform"
used_2395 = R.Add(used_2395, R.Add(R.Add(R.Add(R.Get(it_2397, KG.k_hyp), R.Call(__mnum_209, V.Undef, R.Get(it_2397, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2397, KG.k_mEnd))), (R.T(i_2398) ? gap_2394 : ((V)0))));
return V.Undef;
})));
#line 1143 "platform"
growing_2396 = V.Bool(R.Lt(used_2395, containerMain_2393));
#line 1144 "platform"
{
foreach (V _it4019 in R.Iter(L_2392))
{
V it_2399 = default;
it_2399 = _it4019;
{
#line 1144 "platform"
R.Set(it_2399, KG.k_size, R.Get(it_2399, KG.k_hyp));
#line 1144 "platform"
R.Set(it_2399, KG.k_frozen, (R.T(growing_2396) ? (R.T(_t4020 = V.Bool(R.SEq(R.Get(it_2399, KG.k_grow), ((V)0)))) ? _t4020 : (R.T(_t4021 = V.Bool(R.Gt(R.Get(it_2399, KG.k_base), R.Get(it_2399, KG.k_hyp)))) ? V.False : _t4021)) : V.Bool(R.SEq(R.Get(it_2399, KG.k_shrink), ((V)0)))));
#line 1144 "platform"
if ((R.T(growing_2396) && R.SEq(R.Get(it_2399, KG.k_grow), ((V)0))))
{
#line 1144 "platform"
R.Set(it_2399, KG.k_frozen, V.True);
}
#line 1144 "platform"
if ((!R.T(growing_2396) && R.SEq(R.Get(it_2399, KG.k_shrink), ((V)0))))
{
#line 1144 "platform"
R.Set(it_2399, KG.k_frozen, V.True);
}
#line 1144 "platform"
if ((R.T(growing_2396) && R.Gt(R.Get(it_2399, KG.k_base), R.Get(it_2399, KG.k_hyp))))
{
#line 1144 "platform"
R.Set(it_2399, KG.k_frozen, V.True);
}
#line 1144 "platform"
if ((!R.T(growing_2396) && R.Lt(R.Get(it_2399, KG.k_base), R.Get(it_2399, KG.k_hyp))))
{
#line 1144 "platform"
R.Set(it_2399, KG.k_frozen, V.True);
}
#line 1144 "platform"
if (R.T(R.Get(it_2399, KG.k_frozen)))
{
#line 1144 "platform"
R.Set(it_2399, KG.k_size, R.Get(it_2399, KG.k_hyp));
}
}
}
}
#line 1145 "platform"
{
V iter_2400 = default;
iter_2400 = ((V)0);
for (; R.Lt(iter_2400, ((V)10)); R.PostInc(ref iter_2400, 1))
{
V unf_2401 = default;
V free_2402 = default;
V sumF_2403 = default;
V totalV_2404 = default;
#line 1145 "platform"
unf_2401 = R.CallM(L_2392, KG.k_filter, ((V)R.Fn("", 1, (V _ath4022, V it_2405) => {
return V.Bool(!R.T(R.Get(it_2405, KG.k_frozen)));
})));
#line 1145 "platform"
if (!R.T(R.Get(unf_2401, KG.k_length)))
{
#line 1145 "platform"
break;
}
#line 1145 "platform"
free_2402 = containerMain_2393;
#line 1145 "platform"
R.CallM(L_2392, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4023, V it_2406, V i_2407) => {
#line 1145 "platform"
free_2402 = R.Sub(free_2402, R.Add(R.Add(R.Add((R.T(R.Get(it_2406, KG.k_frozen)) ? R.Get(it_2406, KG.k_size) : R.Get(it_2406, KG.k_base)), R.Call(__mnum_209, V.Undef, R.Get(it_2406, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2406, KG.k_mEnd))), (R.T(i_2407) ? gap_2394 : ((V)0))));
return V.Undef;
})));
#line 1146 "platform"
sumF_2403 = ((V)0);
#line 1146 "platform"
{
foreach (V _it4024 in R.Iter(unf_2401))
{
V it_2408 = default;
it_2408 = _it4024;
{
#line 1146 "platform"
sumF_2403 = R.Add(sumF_2403, (R.T(growing_2396) ? R.Get(it_2408, KG.k_grow) : R.Mul(R.Get(it_2408, KG.k_shrink), R.Get(it_2408, KG.k_base))));
}
}
}
#line 1146 "platform"
if (R.T(growing_2396))
{
V sg_2409 = default;
#line 1146 "platform"
sg_2409 = ((V)0);
#line 1146 "platform"
{
foreach (V _it4025 in R.Iter(unf_2401))
{
V it_2410 = default;
it_2410 = _it4025;
{
#line 1146 "platform"
sg_2409 = R.Add(sg_2409, R.Get(it_2410, KG.k_grow));
}
}
}
#line 1146 "platform"
if (R.Lt(sg_2409, ((V)1)))
{
#line 1146 "platform"
free_2402 = R.Mul(free_2402, sg_2409);
}
}
#line 1147 "platform"
totalV_2404 = ((V)0);
#line 1147 "platform"
{
foreach (V _it4026 in R.Iter(unf_2401))
{
V it_2411 = default;
it_2411 = _it4026;
{
V t_2412 = default;
V c_2413 = default;
#line 1147 "platform"
t_2412 = V.Undef;
#line 1147 "platform"
if (R.T(growing_2396))
{
#line 1147 "platform"
t_2412 = R.Add(R.Get(it_2411, KG.k_base), (R.T(sumF_2403) ? R.Div(R.Mul(free_2402, R.Get(it_2411, KG.k_grow)), sumF_2403) : ((V)0)));
}
else
{
#line 1147 "platform"
t_2412 = R.Add(R.Get(it_2411, KG.k_base), (R.T(sumF_2403) ? R.Div(R.Mul(R.Mul(free_2402, R.Get(it_2411, KG.k_shrink)), R.Get(it_2411, KG.k_base)), sumF_2403) : ((V)0)));
}
#line 1147 "platform"
c_2413 = R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(it_2411, KG.k_min), R.CallM(GL.c_Math.Get(), KG.k_min, R.Get(it_2411, KG.k_max), t_2412));
#line 1147 "platform"
R.Set(it_2411, KG.k_tsize, c_2413);
#line 1147 "platform"
totalV_2404 = R.Add(totalV_2404, R.Sub(c_2413, t_2412));
}
}
}
#line 1148 "platform"
if (R.Lt(R.CallM(GL.c_Math.Get(), KG.k_abs, totalV_2404), ((V)(0.01D))))
{
#line 1148 "platform"
{
foreach (V _it4027 in R.Iter(unf_2401))
{
V it_2414 = default;
it_2414 = _it4027;
{
#line 1148 "platform"
R.Set(it_2414, KG.k_size, R.Get(it_2414, KG.k_tsize));
#line 1148 "platform"
R.Set(it_2414, KG.k_frozen, V.True);
}
}
}
#line 1148 "platform"
break;
}
#line 1149 "platform"
{
foreach (V _it4028 in R.Iter(unf_2401))
{
V it_2415 = default;
it_2415 = _it4028;
{
#line 1149 "platform"
if (((R.Gt(totalV_2404, ((V)0)) && R.Gt(R.Get(it_2415, KG.k_tsize), R.Sub((R.T(growing_2396) ? R.Add(R.Get(it_2415, KG.k_base), (R.T(sumF_2403) ? R.Div(R.Mul(free_2402, R.Get(it_2415, KG.k_grow)), sumF_2403) : ((V)0))) : R.Add(R.Get(it_2415, KG.k_base), (R.T(sumF_2403) ? R.Div(R.Mul(R.Mul(free_2402, R.Get(it_2415, KG.k_shrink)), R.Get(it_2415, KG.k_base)), sumF_2403) : ((V)0)))), ((V)(0.001D))))) && R.SEq(R.Get(it_2415, KG.k_tsize), R.Get(it_2415, KG.k_min))))
{
#line 1149 "platform"
R.Set(it_2415, KG.k_size, R.Get(it_2415, KG.k_tsize));
#line 1149 "platform"
R.Set(it_2415, KG.k_frozen, V.True);
}
else
{
#line 1149 "platform"
if ((R.Lt(totalV_2404, ((V)0)) && R.SEq(R.Get(it_2415, KG.k_tsize), R.Get(it_2415, KG.k_max))))
{
#line 1149 "platform"
R.Set(it_2415, KG.k_size, R.Get(it_2415, KG.k_tsize));
#line 1149 "platform"
R.Set(it_2415, KG.k_frozen, V.True);
}
}
}
}
}
#line 1150 "platform"
if (R.T(R.CallM(L_2392, KG.k_every, ((V)R.Fn("", 1, (V _ath4029, V it_2416) => {
return R.Get(it_2416, KG.k_frozen);
})))))
{
#line 1150 "platform"
break;
}
#line 1151 "platform"
if (R.SEq(iter_2400, ((V)9)))
{
#line 1151 "platform"
{
foreach (V _it4030 in R.Iter(unf_2401))
{
V it_2417 = default;
it_2417 = _it4030;
{
#line 1151 "platform"
R.Set(it_2417, KG.k_size, R.Get(it_2417, KG.k_tsize));
#line 1151 "platform"
R.Set(it_2417, KG.k_frozen, V.True);
}
}
}
}
}
}
#line 1152 "platform"
{
foreach (V _it4031 in R.Iter(L_2392))
{
V it_2418 = default;
it_2418 = _it4031;
{
#line 1152 "platform"
if (((R.Get(it_2418, KG.k_size)).IsNullish || R.T(R.Call(GL.c_isNaN.Get(), V.Undef, R.Get(it_2418, KG.k_size)))))
{
#line 1152 "platform"
R.Set(it_2418, KG.k_size, R.Get(it_2418, KG.k_hyp));
}
}
}
}
return V.Undef;
}));
#line 1153 "platform"
__anonItem_246 = R.Ctor(R.Fn("__anonItem", 3, (V th4032, V e_2419, V cs_2420, V it_2421) => {
V nodes_2422 = default;
V pe_2423 = default;
V ii_2424 = default;
#line 1153 "platform"
nodes_2422 = (R.T(R.Get(it_2421, KG.k_pe)) ? ((V)R.Arr()) : R.Get(it_2421, KG.k_nodes));
#line 1153 "platform"
pe_2423 = (R.T(R.Get(it_2421, KG.k_pe)) ? ((V)JsObject.New().PD(R.Get(it_2421, KG.k_pe), R.GetI(R.Get(e_2419, KG.k__pe), R.Get(it_2421, KG.k_pe)))) : V.Null);
#line 1153 "platform"
ii_2424 = R.Call(__inlineIntrinsic_226, V.Undef, nodes_2422, cs_2420, e_2419, pe_2423);
#line 1153 "platform"
return ((V)JsObject.New().P(KG.k_anon, V.True).P(KG.k_owner, e_2419).P(KG.k_nodes, nodes_2422).P(KG.k_pe, pe_2423).P(KG.k_cs, cs_2420).P(KG.k_ii, ii_2424).P(KG.k_order, ((V)0)));
return V.Undef;
}));
#line 1154 "platform"
__layoutItem_247 = R.Ctor(R.Fn("__layoutItem", 9, (V th4033, V[] args4033) => {
V it_2425 = default;
V cx_2426 = default;
V cy_2427 = default;
V w_2428 = default;
V h_2429 = default;
V cbW_2430 = default;
V cbH_2431 = default;
V col_2432 = default;
V final_2433 = default;
it_2425 = R.Arg(args4033, 0);
cx_2426 = R.Arg(args4033, 1);
cy_2427 = R.Arg(args4033, 2);
w_2428 = R.Arg(args4033, 3);
h_2429 = R.Arg(args4033, 4);
cbW_2430 = R.Arg(args4033, 5);
cbH_2431 = R.Arg(args4033, 6);
col_2432 = R.Arg(args4033, 7);
final_2433 = R.Arg(args4033, 8);
#line 1154 "platform"
if (R.T(R.Get(it_2425, KG.k_anon)))
{
V tmp_2434 = default;
V hh_2435 = default;
#line 1154 "platform"
tmp_2434 = ((V)JsObject.New().P(KG.k_lines, V.Null).P(KG.k_baseline, V.Null));
#line 1154 "platform"
hh_2435 = R.CallN(__layoutInline_232, V.Undef, R.Get(it_2425, KG.k_owner), R.Get(R.Get(it_2425, KG.k_owner), KG.k__cs), R.Get(it_2425, KG.k_nodes), ((V)0), ((V)0), w_2428, tmp_2434, R.Get(it_2425, KG.k_pe));
#line 1154 "platform"
R.Set(it_2425, KG.k_anonBox, tmp_2434);
#line 1154 "platform"
return ((V)JsObject.New().P(KG.k_bx, ((V)0)).P(KG.k_by, ((V)0)).P(KG.k_bw, w_2428).P(KG.k_bh, (!(h_2429).IsNullish ? h_2429 : hh_2435)).P(KG.k_anon, tmp_2434));
}
#line 1155 "platform"
if (R.T(col_2432))
{
#line 1155 "platform"
return R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(it_2425, KG.k_el), ((V)0), ((V)0), R.Add(R.Add(w_2428, R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2425, KG.k_E), KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2425, KG.k_E), KG.k_mr))), cbH_2431, ((V)JsObject.New().P(KG.k_forceW, w_2428).P(KG.k_forceH, h_2429).P(KG.k_E, R.Get(it_2425, KG.k_E)).P(KG.k_noAutoMargin, V.True).P(KG.k_cbHdef, cbH_2431)));
}
#line 1156 "platform"
return R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(it_2425, KG.k_el), ((V)0), ((V)0), R.Add(R.Add(w_2428, R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2425, KG.k_E), KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2425, KG.k_E), KG.k_mr))), cbH_2431, ((V)JsObject.New().P(KG.k_forceW, w_2428).P(KG.k_forceH, (!(h_2429).IsNullish ? h_2429 : V.Null)).P(KG.k_E, R.Get(it_2425, KG.k_E)).P(KG.k_noAutoMargin, V.True)));
return V.Undef;
}));
#line 1157 "platform"
__placeItem_248 = R.Ctor(R.Fn("__placeItem", 3, (V th4034, V it_2436, V x_2437, V y_2438) => {
V _t4037 = default;
V b_2439 = default;
#line 1157 "platform"
b_2439 = R.Get(it_2436, KG.k_lay);
#line 1157 "platform"
if (R.T(R.Get(it_2436, KG.k_anon)))
{
V tmp_2440 = default;
#line 1157 "platform"
tmp_2440 = R.Get(it_2436, KG.k_anonBox);
#line 1157 "platform"
if ((R.T(tmp_2440) && R.T(R.Get(tmp_2440, KG.k_lines))))
{
V dx_2441 = default;
V dy_2442 = default;
V ob_2443 = default;
#line 1157 "platform"
dx_2441 = x_2437;
dy_2442 = y_2438;
#line 1157 "platform"
{
foreach (V _it4035 in R.Iter(R.Get(tmp_2440, KG.k_lines)))
{
V ln_2444 = default;
ln_2444 = _it4035;
{
#line 1157 "platform"
{
foreach (V _it4036 in R.Iter(R.Get(ln_2444, KG.k_frags)))
{
V f_2445 = default;
f_2445 = _it4036;
{
#line 1157 "platform"
if (R.SEq(R.Get(f_2445, KG.k_t), ((V)"atom")))
{
#line 1157 "platform"
R.Call(__shiftBox_218, V.Undef, R.Get(f_2445, KG.k_el), dx_2441, dy_2442);
}
else
{
#line 1157 "platform"
R.Set(f_2445, KG.k_x, R.Add(R.Get(f_2445, KG.k_x), dx_2441));
#line 1157 "platform"
R.Set(f_2445, KG.k_y, R.Add(R.Get(f_2445, KG.k_y), dy_2442));
}
}
}
}
#line 1157 "platform"
R.Set(ln_2444, KG.k_y, R.Add(R.Get(ln_2444, KG.k_y), dy_2442));
#line 1157 "platform"
R.Set(ln_2444, KG.k_base, R.Add(R.Get(ln_2444, KG.k_base), dy_2442));
}
}
}
#line 1157 "platform"
ob_2443 = R.Get(R.Get(it_2436, KG.k_owner), KG.k__box);
#line 1157 "platform"
R.CallM((R.T(_t4037 = R.Get(ob_2443, KG.k_anonLines)) ? _t4037 : R.Set(ob_2443, KG.k_anonLines, ((V)R.Arr()))), KG.k_push, R.Get(tmp_2440, KG.k_lines));
#line 1157 "platform"
if (((R.Get(ob_2443, KG.k_baseline)).IsNullish && !(R.Get(tmp_2440, KG.k_baseline)).IsNullish))
{
#line 1157 "platform"
R.Set(ob_2443, KG.k_baseline, R.Add(R.Get(tmp_2440, KG.k_baseline), dy_2442));
}
}
#line 1157 "platform"
return V.Undef;
}
#line 1158 "platform"
R.Call(__shiftBox_218, V.Undef, R.Get(it_2436, KG.k_el), R.Sub(x_2437, R.Get(b_2439, KG.k_bx)), R.Sub(y_2438, R.Get(b_2439, KG.k_by)));
return V.Undef;
}));
#line 1159 "platform"
__placeItemAbs_249 = R.Ctor(R.Fn("__placeItemAbs", 3, (V th4038, V it_2446, V x_2447, V y_2448) => {
V b_2449 = default;
#line 1159 "platform"
if (R.T(R.Get(it_2446, KG.k_anon)))
{
#line 1159 "platform"
return V.Undef;
}
#line 1159 "platform"
b_2449 = R.Get(it_2446, KG.k_lay);
#line 1159 "platform"
R.Call(__shiftBox_218, V.Undef, R.Get(it_2446, KG.k_el), R.Sub(x_2447, R.Get(b_2449, KG.k_bx)), R.Sub(y_2448, R.Get(b_2449, KG.k_by)));
return V.Undef;
}));
#line 1161 "platform"
__gridTracks_250 = R.Ctor(R.Fn("__gridTracks", 2, (V th4039, V cs_2450, V cw_2451) => {
V v_2452 = default;
V gap_2453 = default;
V out_2454 = default;
#line 1161 "platform"
v_2452 = R.Get(cs_2450, KG.k304_grid_u2dtemplat);
#line 1161 "platform"
if ((!R.T(v_2452) || R.SEq(v_2452, ((V)"none"))))
{
#line 1161 "platform"
return V.Null;
}
#line 1161 "platform"
gap_2453 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2450, KG.k245_column_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2450, KG.k245_column_u2dgap)), ((V)JsObject.New().P(KG.k_pct, cw_2451).P(KG.k_fs, R.Get(cs_2450, KG.k___fs))));
#line 1161 "platform"
out_2454 = ((V)R.Arr());
#line 1162 "platform"
{
foreach (V _it4040 in R.Iter(R.Call(__splitTop_148, V.Undef, v_2452, ((V)" "))))
{
V t_2455 = default;
t_2455 = _it4040;
{
V m_2456 = default;
#line 1162 "platform"
m_2456 = R.CallM(((V)R.Re("^repeat\\(\\s*([^,]+)\\s*,(.*)\\)$", "")), KG.k_exec, t_2455);
#line 1162 "platform"
if (R.T(m_2456))
{
V cnt_2457 = default;
V tr_2458 = default;
#line 1162 "platform"
cnt_2457 = R.CallM(R.GetI(m_2456, ((V)1)), KG.k_trim);
#line 1162 "platform"
tr_2458 = R.Call(__splitTop_148, V.Undef, R.CallM(R.GetI(m_2456, ((V)2)), KG.k_trim), ((V)" "));
#line 1162 "platform"
if ((R.SEq(cnt_2457, ((V)"auto-fill")) || R.SEq(cnt_2457, ((V)"auto-fit"))))
{
V minW_2459 = default;
V n_2460 = default;
#line 1162 "platform"
minW_2459 = ((V)0);
#line 1162 "platform"
{
foreach (V _it4041 in R.Iter(tr_2458))
{
V x_2461 = default;
x_2461 = _it4041;
{
V mm_2462 = default;
#line 1162 "platform"
mm_2462 = R.CallM(((V)R.Re("^minmax\\(([^,]+),(.+)\\)$", "")), KG.k_exec, x_2461);
#line 1162 "platform"
minW_2459 = R.Add(minW_2459, R.Call(__px_195, V.Undef, (R.T(mm_2462) ? R.GetI(mm_2462, ((V)1)) : x_2461), ((V)JsObject.New().P(KG.k_pct, cw_2451).P(KG.k_fs, R.Get(cs_2450, KG.k___fs)))));
}
}
}
#line 1162 "platform"
n_2460 = ((cw_2451).IsNullish ? ((V)1) : R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(R.Add(cw_2451, gap_2453), R.Add(minW_2459, R.Mul(gap_2453, R.Get(tr_2458, KG.k_length)))))));
#line 1162 "platform"
{
V i_2463 = default;
i_2463 = ((V)0);
for (; R.Lt(i_2463, n_2460); R.PostInc(ref i_2463, 1))
{
#line 1162 "platform"
R.CallMA(out_2454, KG.k_push, R.ArgsSpread(R.Sp(tr_2458)));
}
}
}
else
{
#line 1162 "platform"
{
V i_2464 = default;
i_2464 = ((V)0);
for (; R.Lt(i_2464, R.Call(GL.c_parseInt.Get(), V.Undef, cnt_2457, ((V)10))); R.PostInc(ref i_2464, 1))
{
#line 1162 "platform"
R.CallMA(out_2454, KG.k_push, R.ArgsSpread(R.Sp(tr_2458)));
}
}
}
}
else
{
#line 1162 "platform"
R.CallM(out_2454, KG.k_push, t_2455);
}
}
}
}
#line 1163 "platform"
return ((V)JsObject.New().P(KG.k_tracks, out_2454).P(KG.k_gap, gap_2453));
return V.Undef;
}));
#line 1164 "platform"
__gridColCount_251 = R.Ctor(R.Fn("__gridColCount", 2, (V th4042, V cs_2465, V cw_2466) => {
V t_2467 = default;
#line 1164 "platform"
t_2467 = R.Call(__gridTracks_250, V.Undef, cs_2465, cw_2466);
#line 1164 "platform"
return (R.T(t_2467) ? R.Get(R.Get(t_2467, KG.k_tracks), KG.k_length) : ((V)1));
return V.Undef;
}));
#line 1165 "platform"
__gridFixedMin_252 = R.Ctor(R.Fn("__gridFixedMin", 1, (V th4043, V cs_2468) => {
V _t4044 = default;
V v_2469 = default;
V auto_2470 = default;
V total_2471 = default;
V m_2472 = default;
#line 1165 "platform"
v_2469 = (R.T(_t4044 = R.Get(cs_2468, KG.k304_grid_u2dtemplat)) ? _t4044 : ((V)""));
#line 1165 "platform"
auto_2470 = R.CallM(((V)R.Re("auto-fill|auto-fit", "")), KG.k_test, v_2469);
#line 1165 "platform"
total_2471 = ((V)0);
#line 1165 "platform"
m_2472 = R.CallM(((V)R.Re("minmax\\(([^,]+),", "")), KG.k_exec, v_2469);
#line 1165 "platform"
if ((R.T(auto_2470) && R.T(m_2472)))
{
#line 1165 "platform"
total_2471 = R.Call(__px_195, V.Undef, R.GetI(m_2472, ((V)1)), ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_2468, KG.k___fs))));
}
#line 1165 "platform"
return ((V)JsObject.New().P(KG.k_total, total_2471).P(KG.k_autoFill, auto_2470));
return V.Undef;
}));
#line 1166 "platform"
__layoutGrid_253 = R.Ctor(R.Fn("__layoutGrid", 7, (V th4045, V[] args4045) => {
V _t4046 = default, _t4049 = default, _t4061 = default, _t4063 = default, _t4064 = default;
V e_2473 = default;
V cs_2474 = default;
V cx_2475 = default;
V cy_2476 = default;
V cw_2477 = default;
V chDef_2478 = default;
V box_2479 = default;
V T_2480 = default;
V gap_2481 = default;
V rg_2482 = default;
V items_2483 = default;
V n_2484 = default;
V r_2485 = default;
V col_2486 = default;
V place_2487 = default;
V widths_2488 = default;
V fixed_2489 = default;
V fr_2490 = default;
V autoIdx_2491 = default;
V used_2492 = default;
V frs_2493 = default;
V colX_2494 = default;
V xx_2495 = default;
V rows_2496 = default;
V rowH_2497 = default;
V rowY_2498 = default;
V yy_2499 = default;
V ai_2500 = default;
e_2473 = R.Arg(args4045, 0);
cs_2474 = R.Arg(args4045, 1);
cx_2475 = R.Arg(args4045, 2);
cy_2476 = R.Arg(args4045, 3);
cw_2477 = R.Arg(args4045, 4);
chDef_2478 = R.Arg(args4045, 5);
box_2479 = R.Arg(args4045, 6);
#line 1166 "platform"
T_2480 = (R.T(_t4046 = R.Call(__gridTracks_250, V.Undef, cs_2474, cw_2477)) ? _t4046 : ((V)JsObject.New().P(KG.k_tracks, ((V)R.Arr(((V)"1fr")))).P(KG.k_gap, ((V)0))));
#line 1166 "platform"
gap_2481 = R.Get(T_2480, KG.k_gap);
#line 1166 "platform"
rg_2482 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2474, KG.k281_row_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2474, KG.k281_row_u2dgap)), ((V)JsObject.New().P(KG.k_pct, chDef_2478).P(KG.k_fs, R.Get(cs_2474, KG.k___fs))));
#line 1167 "platform"
items_2483 = ((V)R.Arr());
#line 1167 "platform"
{
foreach (V _it4047 in R.Iter(R.Get(e_2473, KG.k_childNodes)))
{
V c_2501 = default;
c_2501 = _it4047;
{
V ccs_2502 = default;
#line 1167 "platform"
if (R.SNe(R.Get(c_2501, KG.k_nodeType), ((V)1)))
{
#line 1167 "platform"
continue;
}
#line 1167 "platform"
ccs_2502 = R.Get(c_2501, KG.k__cs);
#line 1167 "platform"
if ((!R.T(ccs_2502) || R.SEq(R.Get(ccs_2502, KG.k_display), ((V)"none"))))
{
#line 1167 "platform"
R.Set(c_2501, KG.k__box, V.Null);
#line 1167 "platform"
continue;
}
#line 1167 "platform"
if (R.T(R.Call(__isAbs_203, V.Undef, ccs_2502)))
{
#line 1167 "platform"
R.Call(__queueAbs_228, V.Undef, c_2501, cx_2475, cy_2476);
#line 1167 "platform"
continue;
}
#line 1167 "platform"
R.CallM(items_2483, KG.k_push, c_2501);
}
}
}
#line 1168 "platform"
n_2484 = R.Get(R.Get(T_2480, KG.k_tracks), KG.k_length);
#line 1169 "platform"
r_2485 = ((V)0);
col_2486 = ((V)0);
#line 1169 "platform"
place_2487 = ((V)R.Arr());
#line 1170 "platform"
{
foreach (V _it4048 in R.Iter(items_2483))
{
V c_2503 = default;
c_2503 = _it4048;
{
V gc_2504 = default;
V span_2505 = default;
V start_2506 = default;
V m_2507 = default;
#line 1170 "platform"
gc_2504 = (R.T(_t4049 = R.Get(R.Get(c_2503, KG.k__cs), KG.k306_grid_u2dcolumn)) ? _t4049 : ((V)"auto"));
#line 1170 "platform"
span_2505 = ((V)1);
start_2506 = V.Null;
#line 1170 "platform"
m_2507 = R.CallM(((V)R.Re("span\\s+(\\d+)", "")), KG.k_exec, gc_2504);
#line 1170 "platform"
if (R.T(m_2507))
{
#line 1170 "platform"
span_2505 = R.CallM(GL.c_Math.Get(), KG.k_min, n_2484, R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(m_2507, ((V)1)), ((V)10)));
}
else
{
#line 1170 "platform"
if (R.SNe(gc_2504, ((V)"auto")))
{
V p_2508 = default;
V a_2509 = default;
V b_2510 = default;
#line 1170 "platform"
p_2508 = R.CallM(R.CallM(gc_2504, KG.k_split, ((V)"/")), KG.k_map, ((V)R.Fn("", 1, (V _ath4050, V s_2511) => {
return R.CallM(s_2511, KG.k_trim);
})));
#line 1170 "platform"
a_2509 = R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(p_2508, ((V)0)), ((V)10));
b_2510 = (!(R.GetI(p_2508, ((V)1))).IsUndef ? R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(p_2508, ((V)1)), ((V)10)) : V.NaN);
#line 1170 "platform"
if (!R.T(R.Call(GL.c_isNaN.Get(), V.Undef, a_2509)))
{
#line 1170 "platform"
if (R.Lt(a_2509, ((V)0)))
{
#line 1170 "platform"
a_2509 = R.Add(R.Add(n_2484, ((V)2)), a_2509);
}
#line 1170 "platform"
if (!R.T(R.Call(GL.c_isNaN.Get(), V.Undef, b_2510)))
{
#line 1170 "platform"
if (R.Lt(b_2510, ((V)0)))
{
#line 1170 "platform"
b_2510 = R.Add(R.Add(n_2484, ((V)2)), b_2510);
}
#line 1170 "platform"
span_2505 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(b_2510, a_2509));
}
#line 1170 "platform"
start_2506 = R.Sub(a_2509, ((V)1));
#line 1170 "platform"
if ((R.T(R.GetI(p_2508, ((V)1))) && R.T(R.CallM(((V)R.Re("span\\s+(\\d+)", "")), KG.k_test, R.GetI(p_2508, ((V)1))))))
{
#line 1170 "platform"
span_2505 = R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(R.CallM(((V)R.Re("span\\s+(\\d+)", "")), KG.k_exec, R.GetI(p_2508, ((V)1))), ((V)1)), ((V)10));
}
}
}
}
#line 1171 "platform"
if (!(start_2506).IsNullish)
{
#line 1171 "platform"
if (R.Lt(start_2506, col_2486))
{
#line 1171 "platform"
R.PostInc(ref r_2485, 1);
}
#line 1171 "platform"
col_2486 = start_2506;
}
#line 1171 "platform"
if (R.Gt(R.Add(col_2486, span_2505), n_2484))
{
#line 1171 "platform"
R.PostInc(ref r_2485, 1);
#line 1171 "platform"
col_2486 = (!(start_2506).IsNullish ? start_2506 : ((V)0));
}
#line 1171 "platform"
R.CallM(place_2487, KG.k_push, ((V)JsObject.New().P(KG.k_c, c_2503).P(KG.k_r, r_2485).P(KG.k_col, col_2486).P(KG.k_span, span_2505)));
#line 1171 "platform"
col_2486 = R.Add(col_2486, span_2505);
#line 1171 "platform"
if (R.Ge(col_2486, n_2484))
{
#line 1171 "platform"
col_2486 = ((V)0);
#line 1171 "platform"
R.PostInc(ref r_2485, 1);
}
}
}
}
#line 1172 "platform"
widths_2488 = R.CallM(R.New(GL.c_Array.Get(), n_2484), KG.k_fill, ((V)0));
#line 1172 "platform"
fixed_2489 = ((V)0);
#line 1172 "platform"
fr_2490 = R.CallM(R.New(GL.c_Array.Get(), n_2484), KG.k_fill, ((V)0));
#line 1172 "platform"
autoIdx_2491 = ((V)R.Arr());
#line 1173 "platform"
R.CallM(R.Get(T_2480, KG.k_tracks), KG.k_forEach, ((V)R.Fn("", 2, (V _ath4051, V t_2512, V i_2513) => {
V mm_2514 = default;
V hi_2515 = default;
V lo_2516 = default;
#line 1173 "platform"
mm_2514 = R.CallM(((V)R.Re("^minmax\\(([^,]+),(.+)\\)$", "")), KG.k_exec, t_2512);
#line 1173 "platform"
hi_2515 = (R.T(mm_2514) ? R.CallM(R.GetI(mm_2514, ((V)2)), KG.k_trim) : t_2512);
#line 1173 "platform"
lo_2516 = (R.T(mm_2514) ? R.CallM(R.GetI(mm_2514, ((V)1)), KG.k_trim) : V.Null);
#line 1174 "platform"
if (R.T(R.CallM(((V)R.Re("fr$", "")), KG.k_test, hi_2515)))
{
#line 1174 "platform"
R.SetI(fr_2490, i_2513, R.Call(GL.c_parseFloat.Get(), V.Undef, hi_2515));
#line 1174 "platform"
R.SetI(widths_2488, i_2513, (R.T(lo_2516) ? R.Call(__px_195, V.Undef, lo_2516, ((V)JsObject.New().P(KG.k_pct, cw_2477).P(KG.k_fs, R.Get(cs_2474, KG.k___fs)))) : ((V)0)));
}
else
{
#line 1174 "platform"
if (((R.SEq(hi_2515, ((V)"auto")) || R.SEq(hi_2515, ((V)"min-content"))) || R.SEq(hi_2515, ((V)"max-content"))))
{
#line 1174 "platform"
R.CallM(autoIdx_2491, KG.k_push, i_2513);
}
else
{
#line 1174 "platform"
R.SetI(widths_2488, i_2513, R.Call(__px_195, V.Undef, hi_2515, ((V)JsObject.New().P(KG.k_pct, cw_2477).P(KG.k_fs, R.Get(cs_2474, KG.k___fs)))));
}
}
return V.Undef;
})));
#line 1175 "platform"
{
foreach (V _it4052 in R.Iter(autoIdx_2491))
{
V i_2517 = default;
i_2517 = _it4052;
{
V mx_2518 = default;
#line 1175 "platform"
mx_2518 = ((V)0);
#line 1175 "platform"
{
foreach (V _it4053 in R.Iter(place_2487))
{
V p_2519 = default;
p_2519 = _it4053;
{
#line 1175 "platform"
if ((R.SEq(R.Get(p_2519, KG.k_col), i_2517) && R.SEq(R.Get(p_2519, KG.k_span), ((V)1))))
{
#line 1175 "platform"
mx_2518 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2518, R.Get(R.Call(__outerIntrinsic_225, V.Undef, R.Get(p_2519, KG.k_c)), KG.k_max));
}
}
}
}
#line 1175 "platform"
R.SetI(widths_2488, i_2517, mx_2518);
}
}
}
#line 1176 "platform"
{
V i_2520 = default;
i_2520 = ((V)0);
for (; R.Lt(i_2520, n_2484); R.PostInc(ref i_2520, 1))
{
#line 1176 "platform"
if (R.T(R.GetI(fr_2490, i_2520)))
{
V mn_2521 = default;
#line 1176 "platform"
mn_2521 = ((V)0);
#line 1176 "platform"
{
foreach (V _it4054 in R.Iter(place_2487))
{
V p_2522 = default;
p_2522 = _it4054;
{
#line 1176 "platform"
if ((R.SEq(R.Get(p_2522, KG.k_col), i_2520) && R.SEq(R.Get(p_2522, KG.k_span), ((V)1))))
{
#line 1176 "platform"
mn_2521 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2521, R.Get(R.Call(__outerIntrinsic_225, V.Undef, R.Get(p_2522, KG.k_c)), KG.k_min));
}
}
}
}
#line 1176 "platform"
R.SetI(fr_2490, i_2520, ((V)JsObject.New().P(KG.k_f, R.GetI(fr_2490, i_2520)).P(KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.GetI(widths_2488, i_2520), (R.T(R.CallM(R.GetI(R.Get(T_2480, KG.k_tracks), i_2520), KG.k_startsWith, ((V)"minmax"))) ? R.GetI(widths_2488, i_2520) : mn_2521)))));
}
}
}
#line 1177 "platform"
used_2492 = R.Mul(gap_2481, R.Sub(n_2484, ((V)1)));
#line 1177 "platform"
{
V i_2523 = default;
i_2523 = ((V)0);
for (; R.Lt(i_2523, n_2484); R.PostInc(ref i_2523, 1))
{
#line 1177 "platform"
if (!R.T(R.GetI(fr_2490, i_2523)))
{
#line 1177 "platform"
used_2492 = R.Add(used_2492, R.GetI(widths_2488, i_2523));
}
}
}
#line 1178 "platform"
frs_2493 = ((V)R.Arr());
#line 1178 "platform"
{
V i_2524 = default;
i_2524 = ((V)0);
for (; R.Lt(i_2524, n_2484); R.PostInc(ref i_2524, 1))
{
#line 1178 "platform"
if (R.T(R.GetI(fr_2490, i_2524)))
{
#line 1178 "platform"
R.CallM(frs_2493, KG.k_push, i_2524);
}
}
}
#line 1179 "platform"
if (R.T(R.Get(frs_2493, KG.k_length)))
{
V left_2525 = default;
V active_2526 = default;
#line 1179 "platform"
left_2525 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(cw_2477, used_2492));
#line 1179 "platform"
active_2526 = R.CallM(frs_2493, KG.k_slice);
#line 1179 "platform"
{
V it_2527 = default;
it_2527 = ((V)0);
for (; R.Lt(it_2527, ((V)5)); R.PostInc(ref it_2527, 1))
{
V sf_2528 = default;
V unit_2529 = default;
V viol_2530 = default;
V nact_2531 = default;
#line 1179 "platform"
sf_2528 = R.CallM(active_2526, KG.k_reduce, ((V)R.Fn("", 2, (V _ath4055, V s_2532, V i_2533) => {
return R.Add(s_2532, R.Get(R.GetI(fr_2490, i_2533), KG.k_f));
})), ((V)0));
#line 1179 "platform"
unit_2529 = (R.T(sf_2528) ? R.Div(left_2525, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), sf_2528)) : ((V)0));
#line 1179 "platform"
viol_2530 = V.False;
#line 1179 "platform"
{
foreach (V _it4056 in R.Iter(active_2526))
{
V i_2534 = default;
i_2534 = _it4056;
{
#line 1179 "platform"
if (R.Lt(R.Mul(unit_2529, R.Get(R.GetI(fr_2490, i_2534), KG.k_f)), R.Get(R.GetI(fr_2490, i_2534), KG.k_min)))
{
#line 1179 "platform"
viol_2530 = V.True;
}
}
}
}
#line 1179 "platform"
if ((!R.T(viol_2530) || R.SEq(it_2527, ((V)4))))
{
#line 1179 "platform"
{
foreach (V _it4057 in R.Iter(active_2526))
{
V i_2535 = default;
i_2535 = _it4057;
{
#line 1179 "platform"
R.SetI(widths_2488, i_2535, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(R.GetI(fr_2490, i_2535), KG.k_min), R.Mul(unit_2529, R.Get(R.GetI(fr_2490, i_2535), KG.k_f))));
}
}
}
#line 1179 "platform"
break;
}
#line 1179 "platform"
nact_2531 = ((V)R.Arr());
#line 1179 "platform"
{
foreach (V _it4058 in R.Iter(active_2526))
{
V i_2536 = default;
i_2536 = _it4058;
{
#line 1179 "platform"
if (R.Lt(R.Mul(unit_2529, R.Get(R.GetI(fr_2490, i_2536), KG.k_f)), R.Get(R.GetI(fr_2490, i_2536), KG.k_min)))
{
#line 1179 "platform"
R.SetI(widths_2488, i_2536, R.Get(R.GetI(fr_2490, i_2536), KG.k_min));
#line 1179 "platform"
left_2525 = R.Sub(left_2525, R.Get(R.GetI(fr_2490, i_2536), KG.k_min));
}
else
{
#line 1179 "platform"
R.CallM(nact_2531, KG.k_push, i_2536);
}
}
}
}
#line 1179 "platform"
active_2526 = nact_2531;
#line 1179 "platform"
if (!R.T(R.Get(active_2526, KG.k_length)))
{
#line 1179 "platform"
break;
}
}
}
}
#line 1180 "platform"
colX_2494 = ((V)R.Arr());
#line 1180 "platform"
xx_2495 = ((V)0);
#line 1180 "platform"
{
V i_2537 = default;
i_2537 = ((V)0);
for (; R.Lt(i_2537, n_2484); R.PostInc(ref i_2537, 1))
{
#line 1180 "platform"
R.CallM(colX_2494, KG.k_push, xx_2495);
#line 1180 "platform"
xx_2495 = R.Add(xx_2495, R.Add(R.GetI(widths_2488, i_2537), gap_2481));
}
}
#line 1181 "platform"
rows_2496 = R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Bx(((V)0)), R.Sp(R.CallM(place_2487, KG.k_map, ((V)R.Fn("", 1, (V _ath4059, V p_2538) => {
return R.Add(R.Get(p_2538, KG.k_r), ((V)1));
}))))));
#line 1181 "platform"
rowH_2497 = R.CallM(R.New(GL.c_Array.Get(), rows_2496), KG.k_fill, ((V)0));
#line 1182 "platform"
{
foreach (V _it4060 in R.Iter(place_2487))
{
V p_2539 = default;
p_2539 = _it4060;
{
V w_2540 = default;
V b_2541 = default;
#line 1182 "platform"
w_2540 = ((V)0);
#line 1182 "platform"
{
V k_2542 = default;
k_2542 = ((V)0);
for (; R.Lt(k_2542, R.Get(p_2539, KG.k_span)); R.PostInc(ref k_2542, 1))
{
#line 1182 "platform"
w_2540 = R.Add(w_2540, R.Add(R.GetI(widths_2488, R.Add(R.Get(p_2539, KG.k_col), k_2542)), (R.T(k_2542) ? gap_2481 : ((V)0))));
}
}
#line 1182 "platform"
R.Set(p_2539, KG.k_w, w_2540);
#line 1182 "platform"
b_2541 = R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(p_2539, KG.k_c), ((V)0), ((V)0), w_2540, V.Null, ((V)JsObject.New().P(KG.k_E, R.Call(__edges_208, V.Undef, R.Get(p_2539, KG.k_c), R.Get(R.Get(p_2539, KG.k_c), KG.k__cs), w_2540)).P(KG.k_noAutoMargin, V.False)));
#line 1182 "platform"
R.Set(p_2539, KG.k_h, R.Add(R.Add(R.Get(b_2541, KG.k_bh), R.Get(b_2541, KG.k_mt)), R.Get(b_2541, KG.k_mb)));
#line 1182 "platform"
R.SetI(rowH_2497, R.Get(p_2539, KG.k_r), R.CallM(GL.c_Math.Get(), KG.k_max, R.GetI(rowH_2497, R.Get(p_2539, KG.k_r)), R.Get(p_2539, KG.k_h)));
}
}
}
#line 1184 "platform"
rowY_2498 = ((V)R.Arr());
#line 1184 "platform"
yy_2499 = ((V)0);
#line 1184 "platform"
{
V i_2543 = default;
i_2543 = ((V)0);
for (; R.Lt(i_2543, rows_2496); R.PostInc(ref i_2543, 1))
{
#line 1184 "platform"
R.CallM(rowY_2498, KG.k_push, yy_2499);
#line 1184 "platform"
yy_2499 = R.Add(yy_2499, R.Add(R.GetI(rowH_2497, i_2543), (R.Lt(i_2543, R.Sub(rows_2496, ((V)1))) ? rg_2482 : ((V)0))));
}
}
#line 1185 "platform"
ai_2500 = (R.T(_t4061 = R.Get(cs_2474, KG.k300_align_u2ditems)) ? _t4061 : ((V)"normal"));
#line 1186 "platform"
{
foreach (V _it4062 in R.Iter(place_2487))
{
V p_2544 = default;
p_2544 = _it4062;
{
V c_2545 = default;
V ccs_2546 = default;
V E_2547 = default;
V as_2548 = default;
V hasH_2549 = default;
V b_2550 = default;
V oy_2551 = default;
V fh_2552 = default;
V ox_2553 = default;
V ji_2554 = default;
#line 1186 "platform"
c_2545 = R.Get(p_2544, KG.k_c);
#line 1186 "platform"
ccs_2546 = R.Get(c_2545, KG.k__cs);
#line 1186 "platform"
E_2547 = R.Call(__edges_208, V.Undef, c_2545, ccs_2546, R.Get(p_2544, KG.k_w));
#line 1186 "platform"
as_2548 = R.Get(ccs_2546, KG.k299_align_u2dself);
#line 1186 "platform"
if ((!R.T(as_2548) || R.SEq(as_2548, ((V)"auto"))))
{
#line 1186 "platform"
as_2548 = ai_2500;
}
#line 1186 "platform"
if (R.SEq(as_2548, ((V)"normal")))
{
#line 1186 "platform"
as_2548 = ((V)"stretch");
}
#line 1187 "platform"
hasH_2549 = (R.T(_t4063 = V.Bool(!(R.Call(__specH_211, V.Undef, c_2545, ccs_2546, V.Null, E_2547)).IsNullish)) ? _t4063 : R.Call(__aspect_214, V.Undef, ccs_2546));
#line 1187 "platform"
b_2550 = R.Get(c_2545, KG.k__box);
#line 1188 "platform"
if (((R.SEq(as_2548, ((V)"stretch")) && !R.T(hasH_2549)) && R.Gt(R.CallM(GL.c_Math.Get(), KG.k_abs, R.Sub(R.Add(R.Add(R.Get(b_2550, KG.k_bh), R.Get(b_2550, KG.k_mt)), R.Get(b_2550, KG.k_mb)), R.GetI(rowH_2497, R.Get(p_2544, KG.k_r)))), ((V)(0.01D)))))
{
#line 1188 "platform"
b_2550 = R.CallN(__layoutBlockLevel_219, V.Undef, c_2545, ((V)0), ((V)0), R.Get(p_2544, KG.k_w), V.Null, ((V)JsObject.New().P(KG.k_forceH, R.Sub(R.Sub(R.GetI(rowH_2497, R.Get(p_2544, KG.k_r)), R.Call(__mnum_209, V.Undef, R.Get(E_2547, KG.k_mt))), R.Call(__mnum_209, V.Undef, R.Get(E_2547, KG.k_mb)))).P(KG.k_E, E_2547)));
}
#line 1189 "platform"
oy_2551 = ((V)0);
#line 1189 "platform"
fh_2552 = R.Sub(R.GetI(rowH_2497, R.Get(p_2544, KG.k_r)), R.Add(R.Add(R.Get(b_2550, KG.k_bh), R.Get(b_2550, KG.k_mt)), R.Get(b_2550, KG.k_mb)));
#line 1189 "platform"
if (R.SEq(as_2548, ((V)"center")))
{
#line 1189 "platform"
oy_2551 = R.Div(fh_2552, ((V)2));
}
else
{
#line 1189 "platform"
if ((R.SEq(as_2548, ((V)"end")) || R.SEq(as_2548, ((V)"flex-end"))))
{
#line 1189 "platform"
oy_2551 = fh_2552;
}
}
#line 1190 "platform"
ox_2553 = ((V)0);
#line 1190 "platform"
ji_2554 = ((R.T(R.Get(ccs_2546, KG.k313_justify_u2dself)) && R.SNe(R.Get(ccs_2546, KG.k313_justify_u2dself), ((V)"auto"))) ? R.Get(ccs_2546, KG.k313_justify_u2dself) : (R.T(_t4064 = R.Get(cs_2474, KG.k314_justify_u2ditem)) ? _t4064 : ((V)"normal")));
#line 1191 "platform"
R.Call(__shiftBox_218, V.Undef, c_2545, R.Sub(R.Add(R.Add(cx_2475, R.GetI(colX_2494, R.Get(p_2544, KG.k_col))), ox_2553), R.Sub(R.Get(b_2550, KG.k_bx), R.Get(b_2550, KG.k_ml))), R.Sub(R.Add(R.Add(cy_2476, R.GetI(rowY_2498, R.Get(p_2544, KG.k_r))), oy_2551), R.Sub(R.Get(b_2550, KG.k_by), R.Get(b_2550, KG.k_mt))));
}
}
}
#line 1192 "platform"
R.Set(box_2479, KG.k_contentBottom, R.Add(cy_2476, yy_2499));
#line 1192 "platform"
R.Set(box_2479, KG.k_contentRight, R.Add(cx_2475, R.CallM(GL.c_Math.Get(), KG.k_max, cw_2477, R.Sub(xx_2495, gap_2481))));
#line 1193 "platform"
return yy_2499;
return V.Undef;
}));
#line 1199 "platform"
__touchPaint_262 = R.Ctor(R.Fn("__touchPaint", 0, (V th4065) => {
#line 1199 "platform"
__paintDirty_254 = V.True;
return V.Undef;
}));
#line 1201 "platform"
__animTime_264 = R.Ctor(R.Fn("__animTime", 0, (V th4066) => {
#line 1201 "platform"
return __nowMs_260;
return V.Undef;
}));
#line 1203 "platform"
__parseTime_265 = R.Ctor(R.Fn("__parseTime", 1, (V th4067, V s_2555) => {
V _t4068 = default;
#line 1203 "platform"
if (!R.T(s_2555))
{
#line 1203 "platform"
return ((V)0);
}
#line 1203 "platform"
s_2555 = R.CallM(s_2555, KG.k_trim);
#line 1203 "platform"
if (R.T(R.CallM(s_2555, KG.k_endsWith, ((V)"ms"))))
{
#line 1203 "platform"
return R.Call(GL.c_parseFloat.Get(), V.Undef, s_2555);
}
#line 1203 "platform"
if (R.T(R.CallM(s_2555, KG.k_endsWith, ((V)"s"))))
{
#line 1203 "platform"
return R.Mul(R.Call(GL.c_parseFloat.Get(), V.Undef, s_2555), ((V)1000));
}
#line 1203 "platform"
return (R.T(_t4068 = R.Call(GL.c_parseFloat.Get(), V.Undef, s_2555)) ? _t4068 : ((V)0));
return V.Undef;
}));
#line 1204 "platform"
__parseAnim_266 = R.Ctor(R.Fn("__parseAnim", 1, (V th4069, V v_2556) => {
V out_2557 = default;
#line 1204 "platform"
out_2557 = ((V)R.Arr());
#line 1204 "platform"
{
foreach (V _it4070 in R.Iter(R.Call(__splitTop_148, V.Undef, v_2556, ((V)","))))
{
V part_2558 = default;
part_2558 = _it4070;
{
V t_2559 = default;
V a_2560 = default;
V times_2561 = default;
#line 1204 "platform"
t_2559 = R.Call(__splitTop_148, V.Undef, part_2558, ((V)" "));
#line 1204 "platform"
a_2560 = ((V)JsObject.New().P(KG.k_name, V.Null).P(KG.k_dur, ((V)0)).P(KG.k_delay, ((V)0)).P(KG.k_iter, ((V)1)).P(KG.k_ease, ((V)"ease")).P(KG.k_fill, ((V)"none")).P(KG.k_dir, ((V)"normal")));
#line 1204 "platform"
times_2561 = ((V)0);
#line 1204 "platform"
{
foreach (V _it4071 in R.Iter(t_2559))
{
V x_2562 = default;
x_2562 = _it4071;
{
#line 1204 "platform"
if (R.T(R.CallM(((V)R.Re("^-?[\\d.]+m?s$", "")), KG.k_test, x_2562)))
{
#line 1204 "platform"
if (R.SEq(times_2561, ((V)0)))
{
#line 1204 "platform"
R.Set(a_2560, KG.k_dur, R.Call(__parseTime_265, V.Undef, x_2562));
}
else
{
#line 1204 "platform"
R.Set(a_2560, KG.k_delay, R.Call(__parseTime_265, V.Undef, x_2562));
}
#line 1204 "platform"
R.PostInc(ref times_2561, 1);
}
else
{
#line 1204 "platform"
if (R.SEq(x_2562, ((V)"infinite")))
{
#line 1204 "platform"
R.Set(a_2560, KG.k_iter, ((V)double.PositiveInfinity));
}
else
{
#line 1204 "platform"
if (R.T(R.CallM(((V)R.Re("^[\\d.]+$", "")), KG.k_test, x_2562)))
{
#line 1204 "platform"
R.Set(a_2560, KG.k_iter, R.Call(GL.c_parseFloat.Get(), V.Undef, x_2562));
}
else
{
#line 1204 "platform"
if ((R.T(R.CallM(((V)R.Re("^(ease|linear|ease-in|ease-out|ease-in-out|step-start|step-end)$", "")), KG.k_test, x_2562)) || R.T(R.CallM(((V)R.Re("^(cubic-bezier|steps)\\(", "")), KG.k_test, x_2562))))
{
#line 1204 "platform"
R.Set(a_2560, KG.k_ease, x_2562);
}
else
{
#line 1204 "platform"
if (R.T(R.CallM(((V)R.Re("^(forwards|backwards|both|none)$", "")), KG.k_test, x_2562)))
{
#line 1204 "platform"
R.Set(a_2560, KG.k_fill, x_2562);
}
else
{
#line 1204 "platform"
if (R.T(R.CallM(((V)R.Re("^(normal|reverse|alternate|alternate-reverse)$", "")), KG.k_test, x_2562)))
{
#line 1204 "platform"
R.Set(a_2560, KG.k_dir, x_2562);
}
else
{
#line 1204 "platform"
if ((R.SNe(x_2562, ((V)"running")) && R.SNe(x_2562, ((V)"paused"))))
{
#line 1204 "platform"
R.Set(a_2560, KG.k_name, x_2562);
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
#line 1204 "platform"
if (R.T(R.Get(a_2560, KG.k_name)))
{
#line 1204 "platform"
R.CallM(out_2557, KG.k_push, a_2560);
}
}
}
}
#line 1204 "platform"
return out_2557;
return V.Undef;
}));
#line 1205 "platform"
__bez_267 = R.Ctor(R.Fn("__bez", 4, (V th4072, V x1_2563, V y1_2564, V x2_2565, V y2_2566) => {
#line 1205 "platform"
return ((V)R.Fn("", 1, (V _ath4073, V t_2567) => {
V lo_2568 = default;
V hi_2569 = default;
V u_2570 = default;
#line 1205 "platform"
if (R.Le(t_2567, ((V)0)))
{
#line 1205 "platform"
return ((V)0);
}
#line 1205 "platform"
if (R.Ge(t_2567, ((V)1)))
{
#line 1205 "platform"
return ((V)1);
}
#line 1205 "platform"
lo_2568 = ((V)0);
hi_2569 = ((V)1);
u_2570 = t_2567;
#line 1205 "platform"
{
V i_2571 = default;
i_2571 = ((V)0);
for (; R.Lt(i_2571, ((V)30)); R.PostInc(ref i_2571, 1))
{
V x_2572 = default;
#line 1205 "platform"
u_2570 = R.Div(R.Add(lo_2568, hi_2569), ((V)2));
#line 1205 "platform"
x_2572 = R.Add(R.Add(R.Mul(R.Mul(R.Mul(R.Mul(((V)3), R.Sub(((V)1), u_2570)), R.Sub(((V)1), u_2570)), u_2570), x1_2563), R.Mul(R.Mul(R.Mul(R.Mul(((V)3), R.Sub(((V)1), u_2570)), u_2570), u_2570), x2_2565)), R.Mul(R.Mul(u_2570, u_2570), u_2570));
#line 1205 "platform"
if (R.Lt(x_2572, t_2567))
{
#line 1205 "platform"
lo_2568 = u_2570;
}
else
{
#line 1205 "platform"
hi_2569 = u_2570;
}
}
}
#line 1205 "platform"
return R.Add(R.Add(R.Mul(R.Mul(R.Mul(R.Mul(((V)3), R.Sub(((V)1), u_2570)), R.Sub(((V)1), u_2570)), u_2570), y1_2564), R.Mul(R.Mul(R.Mul(R.Mul(((V)3), R.Sub(((V)1), u_2570)), u_2570), u_2570), y2_2566)), R.Mul(R.Mul(u_2570, u_2570), u_2570));
return V.Undef;
}));
return V.Undef;
}));
#line 1207 "platform"
__easeFn_269 = R.Ctor(R.Fn("__easeFn", 1, (V th4074, V e_2574) => {
V m_2575 = default;
V s_2576 = default;
#line 1207 "platform"
if (R.T(R.GetI(__EASE_268, e_2574)))
{
#line 1207 "platform"
return R.GetI(__EASE_268, e_2574);
}
#line 1207 "platform"
m_2575 = R.CallM(((V)R.Re("^cubic-bezier\\(([^)]+)\\)$", "")), KG.k_exec, e_2574);
#line 1207 "platform"
if (R.T(m_2575))
{
V p_2577 = default;
#line 1207 "platform"
p_2577 = R.CallM(R.CallM(R.GetI(m_2575, ((V)1)), KG.k_split, ((V)",")), KG.k_map, GL.c_Number.Get());
#line 1207 "platform"
return R.SetI(__EASE_268, e_2574, R.Call(__bez_267, V.Undef, R.GetI(p_2577, ((V)0)), R.GetI(p_2577, ((V)1)), R.GetI(p_2577, ((V)2)), R.GetI(p_2577, ((V)3))));
}
#line 1207 "platform"
s_2576 = R.CallM(((V)R.Re("^steps\\((\\d+)", "")), KG.k_exec, e_2574);
#line 1207 "platform"
if (R.T(s_2576))
{
V n_2578 = default;
#line 1207 "platform"
n_2578 = R.Pos(R.GetI(s_2576, ((V)1)));
#line 1207 "platform"
return ((V)R.Fn("", 1, (V _ath4075, V t_2579) => {
return R.Div(R.CallM(GL.c_Math.Get(), KG.k_floor, R.Mul(t_2579, n_2578)), n_2578);
}));
}
#line 1207 "platform"
if (R.SEq(e_2574, ((V)"step-start")))
{
#line 1207 "platform"
return ((V)R.Fn("", 1, (V _ath4076, V t_2580) => {
return (R.Gt(t_2580, ((V)0)) ? ((V)1) : ((V)0));
}));
}
#line 1207 "platform"
if (R.SEq(e_2574, ((V)"step-end")))
{
#line 1207 "platform"
return ((V)R.Fn("", 1, (V _ath4077, V t_2581) => {
return (R.Ge(t_2581, ((V)1)) ? ((V)1) : ((V)0));
}));
}
#line 1207 "platform"
return R.Get(__EASE_268, KG.k_ease);
return V.Undef;
}));
#line 1208 "platform"
__animValues_270 = R.Ctor(R.Fn("__animValues", 2, (V th4078, V e_2582, V cs_2583) => {
V _t4080 = default, _t4085 = default, _t4086 = default, _t4087 = default;
V av_2584 = default;
V st_2585 = default;
V now_2586 = default;
V out_2587 = default;
V active_2588 = default;
#line 1208 "platform"
av_2584 = R.Get(cs_2583, KG.k_animation);
#line 1208 "platform"
if ((!R.T(av_2584) || R.SEq(av_2584, ((V)"none"))))
{
#line 1208 "platform"
if (R.T(R.CallM(__animState_263, KG.k_has, e_2582)))
{
#line 1208 "platform"
R.CallM(__animState_263, KG.k_delete, e_2582);
}
#line 1208 "platform"
return V.Null;
}
#line 1209 "platform"
st_2585 = R.CallM(__animState_263, KG.k_get, e_2582);
#line 1209 "platform"
now_2586 = R.Call(__animTime_264, V.Undef);
#line 1209 "platform"
if ((!R.T(st_2585) || R.SNe(R.Get(st_2585, KG.k_key), av_2584)))
{
#line 1209 "platform"
st_2585 = ((V)JsObject.New().P(KG.k_key, av_2584).P(KG.k_start, now_2586).P(KG.k_list, R.Call(__parseAnim_266, V.Undef, av_2584)));
#line 1209 "platform"
R.CallM(__animState_263, KG.k_set, e_2582, st_2585);
}
#line 1210 "platform"
out_2587 = ((V)JsObject.New());
#line 1210 "platform"
active_2588 = V.False;
#line 1211 "platform"
{
foreach (V _it4079 in R.Iter(R.Get(st_2585, KG.k_list)))
{
V a_2589 = default;
a_2589 = _it4079;
{
V kf_2590 = default;
V t_2591 = default;
V it_2592 = default;
V p_2593 = default;
V props_2594 = default;
#line 1211 "platform"
kf_2590 = R.GetI(__keyframes_165, R.Get(a_2589, KG.k_name));
#line 1211 "platform"
if ((!R.T(kf_2590) || !R.Gt(R.Get(a_2589, KG.k_dur), ((V)0))))
{
#line 1211 "platform"
continue;
}
#line 1211 "platform"
t_2591 = R.Div(R.Sub(R.Sub(now_2586, R.Get(st_2585, KG.k_start)), R.Get(a_2589, KG.k_delay)), R.Get(a_2589, KG.k_dur));
#line 1211 "platform"
if (R.Lt(t_2591, ((V)0)))
{
#line 1211 "platform"
if ((R.SNe(R.Get(a_2589, KG.k_fill), ((V)"backwards")) && R.SNe(R.Get(a_2589, KG.k_fill), ((V)"both"))))
{
#line 1211 "platform"
continue;
}
#line 1211 "platform"
t_2591 = ((V)0);
}
#line 1212 "platform"
it_2592 = R.CallM(GL.c_Math.Get(), KG.k_floor, t_2591);
#line 1212 "platform"
if (R.Ge(t_2591, R.Get(a_2589, KG.k_iter)))
{
#line 1212 "platform"
if ((R.SNe(R.Get(a_2589, KG.k_fill), ((V)"forwards")) && R.SNe(R.Get(a_2589, KG.k_fill), ((V)"both"))))
{
#line 1212 "platform"
continue;
}
#line 1212 "platform"
t_2591 = R.Get(a_2589, KG.k_iter);
#line 1212 "platform"
it_2592 = R.Sub(R.CallM(GL.c_Math.Get(), KG.k_ceil, R.Get(a_2589, KG.k_iter)), ((V)1));
}
else
{
#line 1212 "platform"
active_2588 = V.True;
}
#line 1213 "platform"
p_2593 = R.Sub(t_2591, it_2592);
#line 1213 "platform"
if (R.Ge(t_2591, R.Get(a_2589, KG.k_iter)))
{
#line 1213 "platform"
p_2593 = (R.T(_t4080 = R.Sub(R.Get(a_2589, KG.k_iter), it_2592)) ? _t4080 : ((V)1));
}
#line 1213 "platform"
if (((R.SEq(R.Get(a_2589, KG.k_dir), ((V)"reverse")) || (R.SEq(R.Get(a_2589, KG.k_dir), ((V)"alternate")) && R.T(R.Mod(it_2592, ((V)2))))) || (R.SEq(R.Get(a_2589, KG.k_dir), ((V)"alternate-reverse")) && !R.T(R.Mod(it_2592, ((V)2))))))
{
#line 1213 "platform"
p_2593 = R.Sub(((V)1), p_2593);
}
#line 1214 "platform"
props_2594 = ((V)JsObject.New());
#line 1214 "platform"
{
foreach (V _it4081 in R.Iter(kf_2590))
{
V f_2595 = default;
f_2595 = _it4081;
{
#line 1214 "platform"
{
foreach (V _it4082 in R.Iter(R.Get(f_2595, KG.k_offs)))
{
V off_2596 = default;
off_2596 = _it4082;
{
#line 1214 "platform"
{
foreach (V _it4083 in R.Iter(R.Get(f_2595, KG.k_ds)))
{
V k_2597 = default;
V v_2598 = default;
var _a4084 = R.ToArr(_it4083);
_t4085 = _a4084.At(0);
k_2597 = _t4085;
_t4086 = _a4084.At(1);
v_2598 = _t4086;
{
#line 1214 "platform"
R.CallM((R.T(_t4087 = R.GetI(props_2594, k_2597)) ? _t4087 : R.SetI(props_2594, k_2597, ((V)R.Arr()))), KG.k_push, ((V)JsObject.New().P(KG.k_off, off_2596).P(KG.k_v, v_2598)));
}
}
}
}
}
}
}
}
}
#line 1215 "platform"
{
foreach (V _it4088 in R.ForIn(props_2594))
{
V k_2599 = default;
k_2599 = _it4088;
{
V fr_2600 = default;
V base_2601 = default;
V i_2602 = default;
V A_2603 = default;
V B_2604 = default;
V loc_2605 = default;
V ep_2606 = default;
#line 1215 "platform"
fr_2600 = R.CallM(R.GetI(props_2594, k_2599), KG.k_sort, ((V)R.Fn("", 2, (V _ath4089, V x_2607, V y_2608) => {
return R.Sub(R.Get(x_2607, KG.k_off), R.Get(y_2608, KG.k_off));
})));
#line 1215 "platform"
base_2601 = (R.SEq(k_2599, ((V)"opacity")) ? R.Get(cs_2583, KG.k_opacity) : (R.SEq(k_2599, ((V)"transform")) ? R.Get(cs_2583, KG.k_transform) : (R.SEq(k_2599, ((V)"filter")) ? R.Get(cs_2583, KG.k_filter) : R.GetI(cs_2583, k_2599))));
#line 1215 "platform"
if (R.Gt(R.Get(R.GetI(fr_2600, ((V)0)), KG.k_off), ((V)0)))
{
#line 1215 "platform"
R.CallM(fr_2600, KG.k_unshift, ((V)JsObject.New().P(KG.k_off, ((V)0)).P(KG.k_v, base_2601)));
}
#line 1215 "platform"
if (R.Lt(R.Get(R.GetI(fr_2600, R.Sub(R.Get(fr_2600, KG.k_length), ((V)1))), KG.k_off), ((V)1)))
{
#line 1215 "platform"
R.CallM(fr_2600, KG.k_push, ((V)JsObject.New().P(KG.k_off, ((V)1)).P(KG.k_v, base_2601)));
}
#line 1216 "platform"
i_2602 = ((V)0);
#line 1216 "platform"
while ((R.Lt(i_2602, R.Sub(R.Get(fr_2600, KG.k_length), ((V)2))) && R.Gt(p_2593, R.Get(R.GetI(fr_2600, R.Add(i_2602, ((V)1))), KG.k_off))))
{
#line 1216 "platform"
R.PostInc(ref i_2602, 1);
}
#line 1216 "platform"
A_2603 = R.GetI(fr_2600, i_2602);
B_2604 = R.GetI(fr_2600, R.Add(i_2602, ((V)1)));
#line 1216 "platform"
loc_2605 = (R.Gt(R.Get(B_2604, KG.k_off), R.Get(A_2603, KG.k_off)) ? R.Div(R.Sub(p_2593, R.Get(A_2603, KG.k_off)), R.Sub(R.Get(B_2604, KG.k_off), R.Get(A_2603, KG.k_off))) : ((V)0));
#line 1216 "platform"
ep_2606 = R.Call(R.Call(__easeFn_269, V.Undef, R.Get(a_2589, KG.k_ease)), V.Undef, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), loc_2605)));
#line 1216 "platform"
R.SetI(out_2587, k_2599, R.Call(__interp_271, V.Undef, k_2599, R.Get(A_2603, KG.k_v), R.Get(B_2604, KG.k_v), ep_2606));
}
}
}
}
}
}
#line 1217 "platform"
if (R.T(active_2588))
{
#line 1217 "platform"
__anyAnim_259 = V.True;
}
#line 1217 "platform"
return out_2587;
return V.Undef;
}));
#line 1218 "platform"
__interp_271 = R.Ctor(R.Fn("__interp", 4, (V th4090, V k_2609, V a_2610, V b_2611, V t_2612) => {
V _t4102 = default;
V na_2613 = default;
V nb_2614 = default;
#line 1218 "platform"
if (R.SEq(k_2609, ((V)"opacity")))
{
#line 1218 "platform"
return R.Call(GL.c_String.Get(), V.Undef, R.Add(R.Call(GL.c_parseFloat.Get(), V.Undef, a_2610), R.Mul(R.Sub(R.Call(GL.c_parseFloat.Get(), V.Undef, b_2611), R.Call(GL.c_parseFloat.Get(), V.Undef, a_2610)), t_2612)));
}
#line 1219 "platform"
if ((R.SEq(k_2609, ((V)"transform")) || R.SEq(k_2609, ((V)"filter"))))
{
V fa_2615 = default;
V fb_2616 = default;
#line 1219 "platform"
fa_2615 = R.Call(__parseFns_272, V.Undef, a_2610);
fb_2616 = R.Call(__parseFns_272, V.Undef, b_2611);
#line 1219 "platform"
if ((R.SEq(R.Get(fa_2615, KG.k_length), R.Get(fb_2616, KG.k_length)) && R.T(R.CallM(fa_2615, KG.k_every, ((V)R.Fn("", 2, (V _ath4091, V f_2617, V i_2618) => {
return V.Bool(R.SEq(R.Get(f_2617, KG.k_n), R.Get(R.GetI(fb_2616, i_2618), KG.k_n)));
}))))))
{
#line 1219 "platform"
return R.CallM(R.CallM(fa_2615, KG.k_map, ((V)R.Fn("", 2, (V _ath4092, V f_2619, V i_2620) => {
return R.Add(R.Add(R.Add(R.Get(f_2619, KG.k_n), ((V)"(")), R.CallM(R.CallM(R.Get(f_2619, KG.k_a), KG.k_map, ((V)R.Fn("", 2, (V _ath4093, V x_2621, V j_2622) => {
V _t4094 = default, _t4095 = default, _t4096 = default;
V y_2623 = default;
V nx_2624 = default;
V ny_2625 = default;
V u_2626 = default;
#line 1219 "platform"
y_2623 = R.GetI(R.Get(R.GetI(fb_2616, i_2620), KG.k_a), j_2622);
#line 1219 "platform"
nx_2624 = R.Call(GL.c_parseFloat.Get(), V.Undef, x_2621);
ny_2625 = R.Call(GL.c_parseFloat.Get(), V.Undef, y_2623);
#line 1219 "platform"
u_2626 = R.GetI((R.T(_t4094 = (R.T(_t4095 = R.CallM(((V)R.Re("[a-z%]+$", "")), KG.k_exec, x_2621)) ? _t4095 : R.CallM(((V)R.Re("[a-z%]+$", "")), KG.k_exec, (R.T(_t4096 = y_2623) ? _t4096 : ((V)""))))) ? _t4094 : ((V)R.Arr(((V)"")))), ((V)0));
#line 1219 "platform"
return R.Add(R.Add(nx_2624, R.Mul(R.Sub(ny_2625, nx_2624), t_2612)), u_2626);
return V.Undef;
}))), KG.k_join, ((V)","))), ((V)")"));
}))), KG.k_join, ((V)" "));
}
#line 1220 "platform"
if ((R.SEq(R.Get(fa_2615, KG.k_length), ((V)0)) || R.SEq(R.Get(fb_2616, KG.k_length), ((V)0))))
{
V src_2627 = default;
V id_2628 = default;
V z_2629 = default;
V A_2630 = default;
V B_2631 = default;
#line 1220 "platform"
src_2627 = (R.T(R.Get(fa_2615, KG.k_length)) ? fa_2615 : fb_2616);
#line 1220 "platform"
id_2628 = ((V)JsObject.New().P(KG.k_translate, ((V)"0")).P(KG.k_translatex, ((V)"0")).P(KG.k_translatey, ((V)"0")).P(KG.k_scale, ((V)"1")).P(KG.k_scalex, ((V)"1")).P(KG.k_scaley, ((V)"1")).P(KG.k_rotate, ((V)"0deg")).P(KG.k_blur, ((V)"0px")).P(KG.k_brightness, ((V)"1")).P(KG.k_grayscale, ((V)"0")).P(KG.k_opacity, ((V)"1")).P(KG.k_saturate, ((V)"1")).P(KG.k_contrast, ((V)"1")));
#line 1220 "platform"
z_2629 = R.CallM(src_2627, KG.k_map, ((V)R.Fn("", 1, (V _ath4097, V f_2632) => {
return ((V)JsObject.New().P(KG.k_n, R.Get(f_2632, KG.k_n)).P(KG.k_a, R.CallM(R.Get(f_2632, KG.k_a), KG.k_map, ((V)R.Fn("", 0, (V _ath4098) => {
V _t4099 = default;
return (R.T(_t4099 = R.GetI(id_2628, R.CallM(R.Get(f_2632, KG.k_n), KG.k_toLowerCase))) ? _t4099 : ((V)"0"));
})))));
})));
#line 1220 "platform"
A_2630 = (R.T(R.Get(fa_2615, KG.k_length)) ? fa_2615 : z_2629);
B_2631 = (R.T(R.Get(fb_2616, KG.k_length)) ? fb_2616 : z_2629);
#line 1220 "platform"
return R.Call(__interp_271, V.Undef, k_2609, R.CallM(R.CallM(A_2630, KG.k_map, ((V)R.Fn("", 1, (V _ath4100, V f_2633) => {
return R.Add(R.Add(R.Add(R.Get(f_2633, KG.k_n), ((V)"(")), R.CallM(R.Get(f_2633, KG.k_a), KG.k_join, ((V)","))), ((V)")"));
}))), KG.k_join, ((V)" ")), R.CallM(R.CallM(B_2631, KG.k_map, ((V)R.Fn("", 1, (V _ath4101, V f_2634) => {
return R.Add(R.Add(R.Add(R.Get(f_2634, KG.k_n), ((V)"(")), R.CallM(R.Get(f_2634, KG.k_a), KG.k_join, ((V)","))), ((V)")"));
}))), KG.k_join, ((V)" ")), t_2612);
}
#line 1221 "platform"
return (R.Lt(t_2612, ((V)(0.5D))) ? a_2610 : b_2611);
}
#line 1222 "platform"
na_2613 = R.Call(GL.c_parseFloat.Get(), V.Undef, a_2610);
nb_2614 = R.Call(GL.c_parseFloat.Get(), V.Undef, b_2611);
#line 1222 "platform"
if ((!R.T(R.Call(GL.c_isNaN.Get(), V.Undef, na_2613)) && !R.T(R.Call(GL.c_isNaN.Get(), V.Undef, nb_2614))))
{
V u_2635 = default;
#line 1222 "platform"
u_2635 = R.GetI((R.T(_t4102 = R.CallM(((V)R.Re("[a-z%]+$", "")), KG.k_exec, b_2611)) ? _t4102 : ((V)R.Arr(((V)"")))), ((V)0));
#line 1222 "platform"
return R.Add(R.Add(na_2613, R.Mul(R.Sub(nb_2614, na_2613), t_2612)), u_2635);
}
#line 1222 "platform"
return (R.Lt(t_2612, ((V)(0.5D))) ? a_2610 : b_2611);
return V.Undef;
}));
#line 1223 "platform"
__parseFns_272 = R.Ctor(R.Fn("__parseFns", 1, (V th4103, V s_2636) => {
V out_2637 = default;
V re_2638 = default;
V m_2639 = default;
#line 1223 "platform"
out_2637 = ((V)R.Arr());
#line 1223 "platform"
if ((!R.T(s_2636) || R.SEq(s_2636, ((V)"none"))))
{
#line 1223 "platform"
return out_2637;
}
#line 1223 "platform"
re_2638 = ((V)R.Re("([a-zA-Z-]+)\\(([^)]*)\\)", "g"));
#line 1223 "platform"
m_2639 = V.Undef;
#line 1223 "platform"
while (R.T((m_2639 = R.CallM(re_2638, KG.k_exec, s_2636))))
{
#line 1223 "platform"
R.CallM(out_2637, KG.k_push, ((V)JsObject.New().P(KG.k_n, R.GetI(m_2639, ((V)1))).P(KG.k_a, R.CallM(R.CallM(R.GetI(m_2639, ((V)2)), KG.k_split, ((V)R.Re("\\s*,\\s*|\\s+", ""))), KG.k_filter, GL.c_Boolean.Get()))));
}
#line 1223 "platform"
return out_2637;
return V.Undef;
}));
#line 1226 "platform"
__transitionVal_274 = R.Ctor(R.Fn("__transitionVal", 4, (V th4104, V e_2640, V cs_2641, V prop_2642, V cur_2643) => {
V _t4106 = default, _t4110 = default;
V tv_2644 = default;
V dur_2645 = default;
V delay_2646 = default;
V ease_2647 = default;
V match_2648 = default;
V m_2649 = default;
V s_2650 = default;
V now_2651 = default;
V S_2652 = default;
V t_2653 = default;
V v_2654 = default;
#line 1226 "platform"
tv_2644 = R.Get(cs_2641, KG.k_transition);
#line 1226 "platform"
if (((!R.T(tv_2644) || R.SEq(tv_2644, ((V)"none"))) || R.SEq(tv_2644, ((V)"all 0s ease 0s"))))
{
#line 1226 "platform"
return cur_2643;
}
#line 1226 "platform"
dur_2645 = ((V)0);
delay_2646 = ((V)0);
ease_2647 = ((V)"ease");
#line 1226 "platform"
match_2648 = V.False;
#line 1226 "platform"
{
foreach (V _it4105 in R.Iter(R.Call(__splitTop_148, V.Undef, tv_2644, ((V)","))))
{
V part_2655 = default;
part_2655 = _it4105;
{
V t_2656 = default;
V p_2657 = default;
#line 1226 "platform"
t_2656 = R.Call(__splitTop_148, V.Undef, part_2655, ((V)" "));
#line 1226 "platform"
p_2657 = (R.T(_t4106 = R.CallM(t_2656, KG.k_find, ((V)R.Fn("", 1, (V _ath4107, V x_2658) => {
V _t4108 = default;
return (R.T(_t4108 = R.CallM(((V)R.Re("^[a-z-]+$", "")), KG.k_test, x_2658)) ? V.Bool(!R.T(R.CallM(((V)R.Re("^(ease|linear|ease-in|ease-out|ease-in-out)$", "")), KG.k_test, x_2658))) : _t4108);
})))) ? _t4106 : ((V)"all"));
#line 1226 "platform"
if ((R.SEq(p_2657, prop_2642) || R.SEq(p_2657, ((V)"all"))))
{
V ts_2659 = default;
#line 1226 "platform"
match_2648 = V.True;
#line 1226 "platform"
ts_2659 = R.CallM(t_2656, KG.k_filter, ((V)R.Fn("", 1, (V _ath4109, V x_2660) => {
return R.CallM(((V)R.Re("^-?[\\d.]+m?s$", "")), KG.k_test, x_2660);
})));
#line 1226 "platform"
dur_2645 = R.Call(__parseTime_265, V.Undef, R.GetI(ts_2659, ((V)0)));
#line 1226 "platform"
delay_2646 = R.Call(__parseTime_265, V.Undef, R.GetI(ts_2659, ((V)1)));
#line 1226 "platform"
ease_2647 = (R.T(_t4110 = R.CallM(t_2656, KG.k_find, ((V)R.Fn("", 1, (V _ath4111, V x_2661) => {
return R.CallM(((V)R.Re("^(ease|linear|ease-in|ease-out|ease-in-out)$|^cubic-bezier", "")), KG.k_test, x_2661);
})))) ? _t4110 : ((V)"ease"));
}
}
}
}
#line 1227 "platform"
if ((!R.T(match_2648) || !R.Gt(dur_2645, ((V)0))))
{
#line 1227 "platform"
return cur_2643;
}
#line 1227 "platform"
m_2649 = R.CallM(__trState_273, KG.k_get, e_2640);
#line 1227 "platform"
if (!R.T(m_2649))
{
#line 1227 "platform"
m_2649 = ((V)JsObject.New());
#line 1227 "platform"
R.CallM(__trState_273, KG.k_set, e_2640, m_2649);
}
#line 1227 "platform"
s_2650 = R.GetI(m_2649, prop_2642);
#line 1227 "platform"
now_2651 = R.Call(__animTime_264, V.Undef);
#line 1228 "platform"
if (!R.T(s_2650))
{
#line 1228 "platform"
R.SetI(m_2649, prop_2642, ((V)JsObject.New().P(KG.k_from, cur_2643).P(KG.k_to, cur_2643).P(KG.k_start, R.Sub(now_2651, ((V)1000000))).P(KG.k_dur, dur_2645).P(KG.k_delay, delay_2646).P(KG.k_ease, ease_2647).P(KG.k_last, cur_2643)));
#line 1228 "platform"
return cur_2643;
}
#line 1229 "platform"
if (R.SNe(R.Get(s_2650, KG.k_to), cur_2643))
{
V shown_2662 = default;
#line 1229 "platform"
shown_2662 = R.Get(s_2650, KG.k_last);
#line 1229 "platform"
R.SetI(m_2649, prop_2642, ((V)JsObject.New().P(KG.k_from, shown_2662).P(KG.k_to, cur_2643).P(KG.k_start, now_2651).P(KG.k_dur, dur_2645).P(KG.k_delay, delay_2646).P(KG.k_ease, ease_2647).P(KG.k_last, shown_2662)));
}
#line 1230 "platform"
S_2652 = R.GetI(m_2649, prop_2642);
#line 1230 "platform"
t_2653 = R.Div(R.Sub(R.Sub(now_2651, R.Get(S_2652, KG.k_start)), R.Get(S_2652, KG.k_delay)), R.Get(S_2652, KG.k_dur));
#line 1230 "platform"
if (R.Ge(t_2653, ((V)1)))
{
#line 1230 "platform"
R.Set(S_2652, KG.k_last, R.Get(S_2652, KG.k_to));
#line 1230 "platform"
return R.Get(S_2652, KG.k_to);
}
#line 1230 "platform"
if (R.Lt(t_2653, ((V)0)))
{
#line 1230 "platform"
__anyAnim_259 = V.True;
#line 1230 "platform"
R.Set(S_2652, KG.k_last, R.Get(S_2652, KG.k_from));
#line 1230 "platform"
return R.Get(S_2652, KG.k_from);
}
#line 1230 "platform"
__anyAnim_259 = V.True;
#line 1230 "platform"
v_2654 = R.Call(__interp_271, V.Undef, prop_2642, R.Get(S_2652, KG.k_from), R.Get(S_2652, KG.k_to), R.Call(R.Call(__easeFn_269, V.Undef, R.Get(S_2652, KG.k_ease)), V.Undef, t_2653));
#line 1230 "platform"
R.Set(S_2652, KG.k_last, v_2654);
#line 1230 "platform"
return v_2654;
return V.Undef;
}));
#line 1232 "platform"
__rr_275 = R.Ctor(R.Fn("__rr", 1, (V th4112, V b_2663) => {
V _t4114 = default, _t4115 = default, _t4117 = default;
V cs_2664 = default;
V w_2665 = default;
V h_2666 = default;
V r_2667 = default;
V f_2668 = default;
V chk_2669 = default;
#line 1232 "platform"
cs_2664 = R.Get(b_2663, KG.k_cs);
#line 1232 "platform"
w_2665 = R.Get(b_2663, KG.k_bw);
h_2666 = R.Get(b_2663, KG.k_bh);
#line 1232 "platform"
r_2667 = ((V)R.Arr());
#line 1232 "platform"
{
foreach (V _it4113 in R.Iter(((V)R.Arr(((V)"top-left"), ((V)"top-right"), ((V)"bottom-right"), ((V)"bottom-left")))))
{
V c_2670 = default;
c_2670 = _it4113;
{
V v_2671 = default;
V p_2672 = default;
V rx_2673 = default;
V ry_2674 = default;
#line 1232 "platform"
v_2671 = (R.T(_t4114 = R.GetI(cs_2664, R.Add(R.Add(((V)"border-"), c_2670), ((V)"-radius")))) ? _t4114 : ((V)"0"));
#line 1232 "platform"
p_2672 = R.Call(__splitTop_148, V.Undef, v_2671, ((V)" "));
#line 1232 "platform"
rx_2673 = R.Call(__px_195, V.Undef, R.GetI(p_2672, ((V)0)), ((V)JsObject.New().P(KG.k_pct, w_2665).P(KG.k_fs, R.Get(cs_2664, KG.k___fs))));
ry_2674 = R.Call(__px_195, V.Undef, (R.T(_t4115 = R.GetI(p_2672, ((V)1))) ? _t4115 : R.GetI(p_2672, ((V)0))), ((V)JsObject.New().P(KG.k_pct, h_2666).P(KG.k_fs, R.Get(cs_2664, KG.k___fs))));
#line 1232 "platform"
R.CallM(r_2667, KG.k_push, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), rx_2673), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), ry_2674));
}
}
}
#line 1233 "platform"
f_2668 = ((V)1);
#line 1233 "platform"
chk_2669 = ((V)R.Fn("chk", 3, (V _ath4116, V a_2675, V bb_2676, V len_2677) => {
#line 1233 "platform"
if ((R.Gt(R.Add(a_2675, bb_2676), len_2677) && R.Gt(R.Add(a_2675, bb_2676), ((V)0))))
{
#line 1233 "platform"
f_2668 = R.CallM(GL.c_Math.Get(), KG.k_min, f_2668, R.Div(len_2677, R.Add(a_2675, bb_2676)));
}
return V.Undef;
}));
#line 1233 "platform"
R.Call(chk_2669, V.Undef, R.GetI(r_2667, ((V)0)), R.GetI(r_2667, ((V)2)), w_2665);
#line 1233 "platform"
R.Call(chk_2669, V.Undef, R.GetI(r_2667, ((V)4)), R.GetI(r_2667, ((V)6)), w_2665);
#line 1233 "platform"
R.Call(chk_2669, V.Undef, R.GetI(r_2667, ((V)1)), R.GetI(r_2667, ((V)7)), h_2666);
#line 1233 "platform"
R.Call(chk_2669, V.Undef, R.GetI(r_2667, ((V)3)), R.GetI(r_2667, ((V)5)), h_2666);
#line 1233 "platform"
if (R.Lt(f_2668, ((V)1)))
{
#line 1233 "platform"
{
V i_2678 = default;
i_2678 = ((V)0);
for (; R.Lt(i_2678, ((V)8)); R.PostInc(ref i_2678, 1))
{
#line 1233 "platform"
R.SetI(r_2667, _t4117 = i_2678, R.Mul(R.GetI(r_2667, _t4117), f_2668));
}
}
}
#line 1233 "platform"
return r_2667;
return V.Undef;
}));
#line 1234 "platform"
__rrPath_276 = R.Ctor(R.Fn("__rrPath", 6, (V th4118, V c_2679, V x_2680, V y_2681, V w_2682, V h_2683, V r_2684) => {
V _t4120 = default, _t4123 = default, _t4124 = default, _t4125 = default, _t4126 = default, _t4127 = default, _t4128 = default, _t4129 = default, _t4130 = default;
V k_2685 = default;
V tlx_2686 = default;
V tly_2687 = default;
V trx_2688 = default;
V tryy_2689 = default;
V brx_2690 = default;
V bry_2691 = default;
V blx_2692 = default;
V bly_2693 = default;
#line 1234 "platform"
R.CallM(c_2679, KG.k_beginPath);
#line 1234 "platform"
if ((!R.T(r_2684) || R.T(R.CallM(r_2684, KG.k_every, ((V)R.Fn("", 1, (V _ath4119, V v_2694) => {
return V.Bool(R.Le(v_2694, ((V)0)));
}))))))
{
#line 1234 "platform"
R.CallM(c_2679, KG.k_rect, x_2680, y_2681, w_2682, h_2683);
#line 1234 "platform"
return V.Undef;
}
#line 1234 "platform"
w_2682 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), w_2682);
#line 1234 "platform"
h_2683 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), h_2683);
#line 1235 "platform"
k_2685 = ((V)(0.5522847498D));
#line 1235 "platform"
_t4120 = R.CallM(r_2684, KG.k_map, ((V)R.Fn("", 1, (V _ath4121, V v_2695) => {
return R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), v_2695);
})));
var _a4122 = R.ToArr(_t4120);
_t4123 = _a4122.At(0);
tlx_2686 = _t4123;
_t4124 = _a4122.At(1);
tly_2687 = _t4124;
_t4125 = _a4122.At(2);
trx_2688 = _t4125;
_t4126 = _a4122.At(3);
tryy_2689 = _t4126;
_t4127 = _a4122.At(4);
brx_2690 = _t4127;
_t4128 = _a4122.At(5);
bry_2691 = _t4128;
_t4129 = _a4122.At(6);
blx_2692 = _t4129;
_t4130 = _a4122.At(7);
bly_2693 = _t4130;
#line 1236 "platform"
R.CallM(c_2679, KG.k_moveTo, R.Add(x_2680, tlx_2686), y_2681);
#line 1236 "platform"
R.CallM(c_2679, KG.k_lineTo, R.Sub(R.Add(x_2680, w_2682), trx_2688), y_2681);
#line 1236 "platform"
if ((R.Gt(trx_2688, ((V)0)) || R.Gt(tryy_2689, ((V)0))))
{
#line 1236 "platform"
R.CallMN(c_2679, KG.k_bezierCurveTo, R.Add(R.Sub(R.Add(x_2680, w_2682), trx_2688), R.Mul(trx_2688, k_2685)), y_2681, R.Add(x_2680, w_2682), R.Sub(R.Add(y_2681, tryy_2689), R.Mul(tryy_2689, k_2685)), R.Add(x_2680, w_2682), R.Add(y_2681, tryy_2689));
}
#line 1236 "platform"
R.CallM(c_2679, KG.k_lineTo, R.Add(x_2680, w_2682), R.Sub(R.Add(y_2681, h_2683), bry_2691));
#line 1236 "platform"
if ((R.Gt(brx_2690, ((V)0)) || R.Gt(bry_2691, ((V)0))))
{
#line 1236 "platform"
R.CallMN(c_2679, KG.k_bezierCurveTo, R.Add(x_2680, w_2682), R.Add(R.Sub(R.Add(y_2681, h_2683), bry_2691), R.Mul(bry_2691, k_2685)), R.Add(R.Sub(R.Add(x_2680, w_2682), brx_2690), R.Mul(brx_2690, k_2685)), R.Add(y_2681, h_2683), R.Sub(R.Add(x_2680, w_2682), brx_2690), R.Add(y_2681, h_2683));
}
#line 1236 "platform"
R.CallM(c_2679, KG.k_lineTo, R.Add(x_2680, blx_2692), R.Add(y_2681, h_2683));
#line 1236 "platform"
if ((R.Gt(blx_2692, ((V)0)) || R.Gt(bly_2693, ((V)0))))
{
#line 1236 "platform"
R.CallMN(c_2679, KG.k_bezierCurveTo, R.Sub(R.Add(x_2680, blx_2692), R.Mul(blx_2692, k_2685)), R.Add(y_2681, h_2683), x_2680, R.Add(R.Sub(R.Add(y_2681, h_2683), bly_2693), R.Mul(bly_2693, k_2685)), x_2680, R.Sub(R.Add(y_2681, h_2683), bly_2693));
}
#line 1236 "platform"
R.CallM(c_2679, KG.k_lineTo, x_2680, R.Add(y_2681, tly_2687));
#line 1236 "platform"
if ((R.Gt(tlx_2686, ((V)0)) || R.Gt(tly_2687, ((V)0))))
{
#line 1236 "platform"
R.CallMN(c_2679, KG.k_bezierCurveTo, x_2680, R.Sub(R.Add(y_2681, tly_2687), R.Mul(tly_2687, k_2685)), R.Sub(R.Add(x_2680, tlx_2686), R.Mul(tlx_2686, k_2685)), y_2681, R.Add(x_2680, tlx_2686), y_2681);
}
#line 1236 "platform"
R.CallM(c_2679, KG.k_closePath);
return V.Undef;
}));
#line 1237 "platform"
__rrAppend_277 = R.Ctor(R.Fn("__rrAppend", 6, (V th4131, V c_2696, V x_2697, V y_2698, V w_2699, V h_2700, V r_2701) => {
V _t4132 = default, _t4135 = default, _t4136 = default, _t4137 = default, _t4138 = default, _t4139 = default, _t4140 = default, _t4141 = default, _t4142 = default;
V k_2702 = default;
V tlx_2703 = default;
V tly_2704 = default;
V trx_2705 = default;
V tryy_2706 = default;
V brx_2707 = default;
V bry_2708 = default;
V blx_2709 = default;
V bly_2710 = default;
#line 1237 "platform"
k_2702 = ((V)(0.5522847498D));
#line 1237 "platform"
_t4132 = R.CallM(r_2701, KG.k_map, ((V)R.Fn("", 1, (V _ath4133, V v_2711) => {
return R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), v_2711);
})));
var _a4134 = R.ToArr(_t4132);
_t4135 = _a4134.At(0);
tlx_2703 = _t4135;
_t4136 = _a4134.At(1);
tly_2704 = _t4136;
_t4137 = _a4134.At(2);
trx_2705 = _t4137;
_t4138 = _a4134.At(3);
tryy_2706 = _t4138;
_t4139 = _a4134.At(4);
brx_2707 = _t4139;
_t4140 = _a4134.At(5);
bry_2708 = _t4140;
_t4141 = _a4134.At(6);
blx_2709 = _t4141;
_t4142 = _a4134.At(7);
bly_2710 = _t4142;
#line 1237 "platform"
R.CallM(c_2696, KG.k_moveTo, R.Add(x_2697, tlx_2703), y_2698);
#line 1237 "platform"
R.CallM(c_2696, KG.k_lineTo, R.Sub(R.Add(x_2697, w_2699), trx_2705), y_2698);
#line 1237 "platform"
R.CallMN(c_2696, KG.k_bezierCurveTo, R.Add(R.Sub(R.Add(x_2697, w_2699), trx_2705), R.Mul(trx_2705, k_2702)), y_2698, R.Add(x_2697, w_2699), R.Sub(R.Add(y_2698, tryy_2706), R.Mul(tryy_2706, k_2702)), R.Add(x_2697, w_2699), R.Add(y_2698, tryy_2706));
#line 1237 "platform"
R.CallM(c_2696, KG.k_lineTo, R.Add(x_2697, w_2699), R.Sub(R.Add(y_2698, h_2700), bry_2708));
#line 1237 "platform"
R.CallMN(c_2696, KG.k_bezierCurveTo, R.Add(x_2697, w_2699), R.Add(R.Sub(R.Add(y_2698, h_2700), bry_2708), R.Mul(bry_2708, k_2702)), R.Add(R.Sub(R.Add(x_2697, w_2699), brx_2707), R.Mul(brx_2707, k_2702)), R.Add(y_2698, h_2700), R.Sub(R.Add(x_2697, w_2699), brx_2707), R.Add(y_2698, h_2700));
#line 1237 "platform"
R.CallM(c_2696, KG.k_lineTo, R.Add(x_2697, blx_2709), R.Add(y_2698, h_2700));
#line 1237 "platform"
R.CallMN(c_2696, KG.k_bezierCurveTo, R.Sub(R.Add(x_2697, blx_2709), R.Mul(blx_2709, k_2702)), R.Add(y_2698, h_2700), x_2697, R.Add(R.Sub(R.Add(y_2698, h_2700), bly_2710), R.Mul(bly_2710, k_2702)), x_2697, R.Sub(R.Add(y_2698, h_2700), bly_2710));
#line 1237 "platform"
R.CallM(c_2696, KG.k_lineTo, x_2697, R.Add(y_2698, tly_2704));
#line 1237 "platform"
R.CallMN(c_2696, KG.k_bezierCurveTo, x_2697, R.Sub(R.Add(y_2698, tly_2704), R.Mul(tly_2704, k_2702)), R.Sub(R.Add(x_2697, tlx_2703), R.Mul(tlx_2703, k_2702)), y_2698, R.Add(x_2697, tlx_2703), y_2698);
#line 1237 "platform"
R.CallM(c_2696, KG.k_closePath);
return V.Undef;
}));
#line 1238 "platform"
__shrinkR_278 = R.Ctor(R.Fn("__shrinkR", 5, (V th4143, V r_2712, V t_2713, V ri_2714, V b_2715, V l_2716) => {
#line 1238 "platform"
return ((V)R.Arr(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2712, ((V)0)), l_2716)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2712, ((V)1)), t_2713)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2712, ((V)2)), ri_2714)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2712, ((V)3)), t_2713)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2712, ((V)4)), ri_2714)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2712, ((V)5)), b_2715)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2712, ((V)6)), l_2716)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2712, ((V)7)), b_2715))));
return V.Undef;
}));
#line 1239 "platform"
__expandR_279 = R.Ctor(R.Fn("__expandR", 2, (V th4144, V r_2717, V s_2718) => {
#line 1239 "platform"
return R.CallM(r_2717, KG.k_map, ((V)R.Fn("", 1, (V _ath4145, V v_2719) => {
return (R.Gt(v_2719, ((V)0)) ? R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Add(v_2719, s_2718)) : ((V)0));
})));
return V.Undef;
}));
#line 1240 "platform"
__shadows_280 = R.Ctor(R.Fn("__shadows", 1, (V th4146, V v_2720) => {
#line 1240 "platform"
if ((!R.T(v_2720) || R.SEq(v_2720, ((V)"none"))))
{
#line 1240 "platform"
return ((V)R.Arr());
}
#line 1240 "platform"
return R.CallM(R.Call(__splitTop_148, V.Undef, v_2720, ((V)",")), KG.k_map, ((V)R.Fn("", 1, (V _ath4147, V s_2721) => {
V _t4149 = default, _t4150 = default, _t4151 = default, _t4152 = default, _t4153 = default;
V t_2722 = default;
V inset_2723 = default;
V col_2724 = default;
V nums_2725 = default;
#line 1240 "platform"
t_2722 = R.Call(__splitTop_148, V.Undef, s_2721, ((V)" "));
#line 1240 "platform"
inset_2723 = V.False;
col_2724 = V.Null;
#line 1240 "platform"
nums_2725 = ((V)R.Arr());
#line 1240 "platform"
{
foreach (V _it4148 in R.Iter(t_2722))
{
V x_2726 = default;
x_2726 = _it4148;
{
#line 1240 "platform"
if (R.SEq(x_2726, ((V)"inset")))
{
#line 1240 "platform"
inset_2723 = V.True;
}
else
{
#line 1240 "platform"
if ((R.T(R.CallM(((V)R.Re("^-?[\\d.]+(px|em)?$", "")), KG.k_test, x_2726)) || R.SEq(x_2726, ((V)"0"))))
{
#line 1240 "platform"
R.CallM(nums_2725, KG.k_push, x_2726);
}
else
{
#line 1240 "platform"
col_2724 = x_2726;
}
}
}
}
}
#line 1240 "platform"
return ((V)JsObject.New().P(KG.k_inset, inset_2723).P(KG.k_ox, (R.T(_t4149 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(nums_2725, ((V)0)))) ? _t4149 : ((V)0))).P(KG.k_oy, (R.T(_t4150 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(nums_2725, ((V)1)))) ? _t4150 : ((V)0))).P(KG.k_blur, (R.T(_t4151 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(nums_2725, ((V)2)))) ? _t4151 : ((V)0))).P(KG.k_spread, (R.T(_t4152 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(nums_2725, ((V)3)))) ? _t4152 : ((V)0))).P(KG.k_col, (R.T(_t4153 = col_2724) ? _t4153 : ((V)"rgba(0,0,0,1)"))));
return V.Undef;
})));
return V.Undef;
}));
#line 1241 "platform"
__gradStops_281 = R.Ctor(R.Fn("__gradStops", 4, (V th4154, V c_2727, V g_2728, V parts_2729, V len_2730) => {
V stops_2731 = default;
V last_2732 = default;
#line 1241 "platform"
stops_2731 = ((V)R.Arr());
#line 1241 "platform"
{
foreach (V _it4155 in R.Iter(parts_2729))
{
V p_2733 = default;
p_2733 = _it4155;
{
V t_2734 = default;
V col_2735 = default;
V pos_2736 = default;
#line 1241 "platform"
t_2734 = R.Call(__splitTop_148, V.Undef, p_2733, ((V)" "));
#line 1241 "platform"
if (!R.T(R.Get(t_2734, KG.k_length)))
{
#line 1241 "platform"
continue;
}
#line 1241 "platform"
col_2735 = R.GetI(t_2734, ((V)0));
#line 1241 "platform"
pos_2736 = R.CallM(R.CallM(t_2734, KG.k_slice, ((V)1)), KG.k_map, ((V)R.Fn("", 1, (V _ath4156, V x_2737) => {
return (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, x_2737)) ? R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, x_2737), ((V)100)) : R.Div(R.Call(__px_195, V.Undef, x_2737, ((V)JsObject.New().P(KG.k_pct, len_2730).P(KG.k_fs, ((V)16)))), len_2730));
})));
#line 1241 "platform"
if (!R.T(R.Call(__parseColor_38, V.Undef, col_2735)))
{
#line 1241 "platform"
continue;
}
#line 1241 "platform"
if (R.SEq(R.Get(pos_2736, KG.k_length), ((V)0)))
{
#line 1241 "platform"
R.CallM(stops_2731, KG.k_push, ((V)JsObject.New().P(KG.k_col, col_2735).P(KG.k_pos, V.Null)));
}
else
{
#line 1241 "platform"
{
foreach (V _it4157 in R.Iter(pos_2736))
{
V q_2738 = default;
q_2738 = _it4157;
{
#line 1241 "platform"
R.CallM(stops_2731, KG.k_push, ((V)JsObject.New().P(KG.k_col, col_2735).P(KG.k_pos, q_2738)));
}
}
}
}
}
}
}
#line 1242 "platform"
if (!R.T(R.Get(stops_2731, KG.k_length)))
{
#line 1242 "platform"
return V.Undef;
}
#line 1242 "platform"
if ((R.Get(R.GetI(stops_2731, ((V)0)), KG.k_pos)).IsNullish)
{
#line 1242 "platform"
R.Set(R.GetI(stops_2731, ((V)0)), KG.k_pos, ((V)0));
}
#line 1242 "platform"
if ((R.Get(R.GetI(stops_2731, R.Sub(R.Get(stops_2731, KG.k_length), ((V)1))), KG.k_pos)).IsNullish)
{
#line 1242 "platform"
R.Set(R.GetI(stops_2731, R.Sub(R.Get(stops_2731, KG.k_length), ((V)1))), KG.k_pos, ((V)1));
}
#line 1242 "platform"
last_2732 = ((V)0);
#line 1242 "platform"
{
V i_2739 = default;
i_2739 = ((V)0);
for (; R.Lt(i_2739, R.Get(stops_2731, KG.k_length)); R.PostInc(ref i_2739, 1))
{
#line 1242 "platform"
if (!(R.Get(R.GetI(stops_2731, i_2739), KG.k_pos)).IsNullish)
{
#line 1242 "platform"
R.Set(R.GetI(stops_2731, i_2739), KG.k_pos, R.CallM(GL.c_Math.Get(), KG.k_max, last_2732, R.Get(R.GetI(stops_2731, i_2739), KG.k_pos)));
#line 1242 "platform"
last_2732 = R.Get(R.GetI(stops_2731, i_2739), KG.k_pos);
}
else
{
V j_2740 = default;
V a_2741 = default;
V b_2742 = default;
#line 1242 "platform"
j_2740 = i_2739;
#line 1242 "platform"
while ((R.Get(R.GetI(stops_2731, j_2740), KG.k_pos)).IsNullish)
{
#line 1242 "platform"
R.PostInc(ref j_2740, 1);
}
#line 1242 "platform"
a_2741 = R.Get(R.GetI(stops_2731, R.Sub(i_2739, ((V)1))), KG.k_pos);
b_2742 = R.Get(R.GetI(stops_2731, j_2740), KG.k_pos);
#line 1242 "platform"
{
V k_2743 = default;
k_2743 = i_2739;
for (; R.Lt(k_2743, j_2740); R.PostInc(ref k_2743, 1))
{
#line 1242 "platform"
R.Set(R.GetI(stops_2731, k_2743), KG.k_pos, R.Add(a_2741, R.Div(R.Mul(R.Sub(b_2742, a_2741), R.Add(R.Sub(k_2743, i_2739), ((V)1))), R.Add(R.Sub(j_2740, i_2739), ((V)1)))));
}
}
#line 1242 "platform"
i_2739 = R.Sub(j_2740, ((V)1));
}
}
}
#line 1243 "platform"
{
foreach (V _it4158 in R.Iter(stops_2731))
{
V s_2744 = default;
s_2744 = _it4158;
{
#line 1243 "platform"
R.CallM(g_2728, KG.k_addColorStop, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), R.Get(s_2744, KG.k_pos))), R.Get(s_2744, KG.k_col));
}
}
}
return V.Undef;
}));
#line 1244 "platform"
__paintGradient_282 = R.Ctor(R.Fn("__paintGradient", 6, (V th4159, V c_2745, V img_2746, V x_2747, V y_2748, V w_2749, V h_2750) => {
V _t4162 = default;
V m_2751 = default;
V kind_2752 = default;
V parts_2753 = default;
V g_2754 = default;
#line 1244 "platform"
m_2751 = R.CallM(((V)R.Re("^(repeating-)?(linear|radial|conic)-gradient\\((.*)\\)$", "s")), KG.k_exec, R.CallM(img_2746, KG.k_trim));
#line 1244 "platform"
if (!R.T(m_2751))
{
#line 1244 "platform"
return V.Undef;
}
#line 1244 "platform"
kind_2752 = R.GetI(m_2751, ((V)2));
#line 1244 "platform"
parts_2753 = R.Call(__splitTop_148, V.Undef, R.GetI(m_2751, ((V)3)), ((V)","));
#line 1244 "platform"
g_2754 = V.Undef;
#line 1245 "platform"
if (R.SEq(kind_2752, ((V)"linear")))
{
V ang_2755 = default;
V f_2756 = default;
V sx_2757 = default;
V sy_2758 = default;
V L_2759 = default;
V cx_2760 = default;
V cy_2761 = default;
#line 1245 "platform"
ang_2755 = R.Get(GL.c_Math.Get(), KG.k_PI);
#line 1245 "platform"
f_2756 = R.CallM(R.GetI(parts_2753, ((V)0)), KG.k_trim);
#line 1245 "platform"
if (R.T(R.CallM(((V)R.Re("^-?[\\d.]+(deg|rad|turn|grad)$", "")), KG.k_test, f_2756)))
{
V n_2762 = default;
#line 1245 "platform"
n_2762 = R.Call(GL.c_parseFloat.Get(), V.Undef, f_2756);
#line 1245 "platform"
ang_2755 = (R.T(R.CallM(f_2756, KG.k_endsWith, ((V)"rad"))) ? n_2762 : (R.T(R.CallM(f_2756, KG.k_endsWith, ((V)"turn"))) ? R.Mul(R.Mul(n_2762, ((V)2)), R.Get(GL.c_Math.Get(), KG.k_PI)) : (R.T(R.CallM(f_2756, KG.k_endsWith, ((V)"grad"))) ? R.Div(R.Mul(n_2762, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)200)) : R.Div(R.Mul(n_2762, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180)))));
#line 1245 "platform"
R.CallM(parts_2753, KG.k_shift);
}
else
{
#line 1245 "platform"
if (R.T(R.CallM(f_2756, KG.k_startsWith, ((V)"to "))))
{
V d_2763 = default;
V has_2764 = default;
#line 1245 "platform"
d_2763 = R.CallM(R.CallM(R.CallM(f_2756, KG.k_slice, ((V)3)), KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")));
#line 1245 "platform"
has_2764 = ((V)R.Fn("has", 1, (V _ath4160, V s_2765) => {
return V.Bool(R.Ge(R.CallM(d_2763, KG.k_indexOf, s_2765), ((V)0)));
}));
#line 1245 "platform"
if (R.SEq(R.Get(d_2763, KG.k_length), ((V)1)))
{
#line 1245 "platform"
ang_2755 = R.GetI(((V)JsObject.New().P(KG.k_top, ((V)0)).P(KG.k_right, R.Div(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2))).P(KG.k_bottom, R.Get(GL.c_Math.Get(), KG.k_PI)).P(KG.k_left, R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)(1.5D))))), R.GetI(d_2763, ((V)0)));
}
else
{
V ax_2766 = default;
V ay_2767 = default;
#line 1245 "platform"
ax_2766 = (R.T(R.Call(has_2764, V.Undef, ((V)"right"))) ? ((V)1) : ((V)(-1)));
ay_2767 = (R.T(R.Call(has_2764, V.Undef, ((V)"bottom"))) ? ((V)1) : ((V)(-1)));
#line 1245 "platform"
ang_2755 = R.CallM(GL.c_Math.Get(), KG.k_atan2, R.Mul(ax_2766, h_2750), R.Mul(R.Neg(ay_2767), w_2749));
#line 1245 "platform"
ang_2755 = R.CallM(GL.c_Math.Get(), KG.k_atan2, R.Mul(ax_2766, h_2750), R.Mul(R.Neg(ay_2767), w_2749));
#line 1245 "platform"
ang_2755 = R.CallM(GL.c_Math.Get(), KG.k_atan2, R.Div(ax_2766, w_2749), R.Div(R.Neg(ay_2767), h_2750));
}
#line 1245 "platform"
R.CallM(parts_2753, KG.k_shift);
}
}
#line 1246 "platform"
sx_2757 = R.CallM(GL.c_Math.Get(), KG.k_sin, ang_2755);
sy_2758 = R.Neg(R.CallM(GL.c_Math.Get(), KG.k_cos, ang_2755));
#line 1246 "platform"
L_2759 = R.Add(R.CallM(GL.c_Math.Get(), KG.k_abs, R.Mul(w_2749, R.CallM(GL.c_Math.Get(), KG.k_sin, ang_2755))), R.CallM(GL.c_Math.Get(), KG.k_abs, R.Mul(h_2750, R.CallM(GL.c_Math.Get(), KG.k_cos, ang_2755))));
#line 1246 "platform"
cx_2760 = R.Add(x_2747, R.Div(w_2749, ((V)2)));
cy_2761 = R.Add(y_2748, R.Div(h_2750, ((V)2)));
#line 1246 "platform"
g_2754 = R.CallM(c_2745, KG.k_createLinearGradient, R.Sub(cx_2760, R.Div(R.Mul(sx_2757, L_2759), ((V)2))), R.Sub(cy_2761, R.Div(R.Mul(sy_2758, L_2759), ((V)2))), R.Add(cx_2760, R.Div(R.Mul(sx_2757, L_2759), ((V)2))), R.Add(cy_2761, R.Div(R.Mul(sy_2758, L_2759), ((V)2))));
#line 1246 "platform"
R.Call(__gradStops_281, V.Undef, c_2745, g_2754, parts_2753, L_2759);
#line 1246 "platform"
R.Set(c_2745, KG.k_fillStyle, g_2754);
#line 1246 "platform"
R.CallM(c_2745, KG.k_fillRect, x_2747, y_2748, w_2749, h_2750);
#line 1246 "platform"
return V.Undef;
}
#line 1247 "platform"
if (R.SEq(kind_2752, ((V)"radial")))
{
V shape_2768 = default;
V size_2769 = default;
V px_2770 = default;
V py_2771 = default;
V rx0_2772 = default;
V ry0_2773 = default;
V f_2774 = default;
V cx_2775 = default;
V cy_2776 = default;
V dl_2777 = default;
V dr_2778 = default;
V dt_2779 = default;
V db_2780 = default;
V rx_2781 = default;
V ry_2782 = default;
#line 1247 "platform"
shape_2768 = ((V)"ellipse");
size_2769 = ((V)"farthest-corner");
px_2770 = ((V)(0.5D));
py_2771 = ((V)(0.5D));
#line 1247 "platform"
rx0_2772 = V.Null;
ry0_2773 = V.Null;
#line 1247 "platform"
f_2774 = R.CallM(R.GetI(parts_2753, ((V)0)), KG.k_trim);
#line 1247 "platform"
if (!R.T(R.Call(__parseColor_38, V.Undef, R.GetI(R.Call(__splitTop_148, V.Undef, f_2774, ((V)" ")), ((V)0)))))
{
V at_2783 = default;
V pre_2784 = default;
#line 1247 "platform"
R.CallM(parts_2753, KG.k_shift);
#line 1247 "platform"
at_2783 = R.CallM(f_2774, KG.k_split, ((V)R.Re("\\bat\\b", "")));
#line 1247 "platform"
pre_2784 = R.CallM(R.GetI(at_2783, ((V)0)), KG.k_trim);
#line 1247 "platform"
if (R.T(pre_2784))
{
#line 1247 "platform"
{
foreach (V _it4161 in R.Iter(R.CallM(pre_2784, KG.k_split, ((V)R.Re("\\s+", "")))))
{
V t_2785 = default;
t_2785 = _it4161;
{
#line 1247 "platform"
if ((R.SEq(t_2785, ((V)"circle")) || R.SEq(t_2785, ((V)"ellipse"))))
{
#line 1247 "platform"
shape_2768 = t_2785;
}
else
{
#line 1247 "platform"
if (R.T(R.CallM(((V)R.Re("^(closest|farthest)-(side|corner)$", "")), KG.k_test, t_2785)))
{
#line 1247 "platform"
size_2769 = t_2785;
}
else
{
#line 1247 "platform"
if (R.T(R.CallM(((V)R.Re("^[\\d.]", "")), KG.k_test, t_2785)))
{
#line 1247 "platform"
if ((rx0_2772).IsNullish)
{
#line 1247 "platform"
rx0_2772 = t_2785;
}
else
{
#line 1247 "platform"
ry0_2773 = t_2785;
}
}
}
}
}
}
}
}
#line 1248 "platform"
if (R.T(R.GetI(at_2783, ((V)1))))
{
V p_2786 = default;
V kw_2787 = default;
V v0_2788 = default;
V v1_2789 = default;
V pv_2790 = default;
#line 1248 "platform"
p_2786 = R.CallM(R.CallM(R.GetI(at_2783, ((V)1)), KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")));
#line 1248 "platform"
kw_2787 = ((V)JsObject.New().P(KG.k_left, ((V)0)).P(KG.k_center, ((V)(0.5D))).P(KG.k_right, ((V)1)).P(KG.k_top, ((V)0)).P(KG.k_bottom, ((V)1)));
#line 1248 "platform"
v0_2788 = R.GetI(p_2786, ((V)0));
v1_2789 = (R.T(_t4162 = R.GetI(p_2786, ((V)1))) ? _t4162 : ((V)"center"));
#line 1248 "platform"
pv_2790 = ((V)R.Fn("pv", 2, (V _ath4163, V v_2791, V dim_2792) => {
return (!(R.GetI(kw_2787, v_2791)).IsUndef ? R.GetI(kw_2787, v_2791) : (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, v_2791)) ? R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, v_2791), ((V)100)) : R.Div(R.Call(__px_195, V.Undef, v_2791, ((V)JsObject.New().P(KG.k_pct, dim_2792).P(KG.k_fs, ((V)16)))), dim_2792)));
}));
#line 1248 "platform"
if ((R.SEq(v0_2788, ((V)"top")) || R.SEq(v0_2788, ((V)"bottom"))))
{
#line 1248 "platform"
py_2771 = R.Call(pv_2790, V.Undef, v0_2788, h_2750);
#line 1248 "platform"
px_2770 = R.Call(pv_2790, V.Undef, v1_2789, w_2749);
}
else
{
#line 1248 "platform"
px_2770 = R.Call(pv_2790, V.Undef, v0_2788, w_2749);
#line 1248 "platform"
py_2771 = R.Call(pv_2790, V.Undef, v1_2789, h_2750);
}
}
}
#line 1249 "platform"
cx_2775 = R.Add(x_2747, R.Mul(px_2770, w_2749));
cy_2776 = R.Add(y_2748, R.Mul(py_2771, h_2750));
#line 1249 "platform"
dl_2777 = R.Sub(cx_2775, x_2747);
dr_2778 = R.Sub(R.Add(x_2747, w_2749), cx_2775);
dt_2779 = R.Sub(cy_2776, y_2748);
db_2780 = R.Sub(R.Add(y_2748, h_2750), cy_2776);
#line 1249 "platform"
rx_2781 = V.Undef;
ry_2782 = V.Undef;
#line 1250 "platform"
if (!(rx0_2772).IsNullish)
{
#line 1250 "platform"
rx_2781 = (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, rx0_2772)) ? R.Mul(R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, rx0_2772), ((V)100)), w_2749) : R.Call(GL.c_parseFloat.Get(), V.Undef, rx0_2772));
#line 1250 "platform"
ry_2782 = (!(ry0_2773).IsNullish ? (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, ry0_2773)) ? R.Mul(R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, ry0_2773), ((V)100)), h_2750) : R.Call(GL.c_parseFloat.Get(), V.Undef, ry0_2773)) : rx_2781);
}
else
{
#line 1251 "platform"
if (R.SEq(shape_2768, ((V)"circle")))
{
V cs_2793 = default;
V ss_2794 = default;
#line 1251 "platform"
cs_2793 = ((V)R.Arr(R.CallM(GL.c_Math.Get(), KG.k_hypot, dl_2777, dt_2779), R.CallM(GL.c_Math.Get(), KG.k_hypot, dr_2778, dt_2779), R.CallM(GL.c_Math.Get(), KG.k_hypot, dl_2777, db_2780), R.CallM(GL.c_Math.Get(), KG.k_hypot, dr_2778, db_2780)));
#line 1251 "platform"
ss_2794 = ((V)R.Arr(dl_2777, dr_2778, dt_2779, db_2780));
#line 1251 "platform"
rx_2781 = (ry_2782 = (R.SEq(size_2769, ((V)"closest-side")) ? R.CallMA(GL.c_Math.Get(), KG.k_min, R.ArgsSpread(R.Sp(ss_2794))) : (R.SEq(size_2769, ((V)"farthest-side")) ? R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Sp(ss_2794))) : (R.SEq(size_2769, ((V)"closest-corner")) ? R.CallMA(GL.c_Math.Get(), KG.k_min, R.ArgsSpread(R.Sp(cs_2793))) : R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Sp(cs_2793)))))));
}
else
{
V sx_2795 = default;
V sy_2796 = default;
#line 1252 "platform"
sx_2795 = (R.SEq(R.CallM(size_2769, KG.k_indexOf, ((V)"closest")), ((V)0)) ? R.CallM(GL.c_Math.Get(), KG.k_min, dl_2777, dr_2778) : R.CallM(GL.c_Math.Get(), KG.k_max, dl_2777, dr_2778));
sy_2796 = (R.SEq(R.CallM(size_2769, KG.k_indexOf, ((V)"closest")), ((V)0)) ? R.CallM(GL.c_Math.Get(), KG.k_min, dt_2779, db_2780) : R.CallM(GL.c_Math.Get(), KG.k_max, dt_2779, db_2780));
#line 1252 "platform"
if (R.T(R.CallM(size_2769, KG.k_endsWith, ((V)"side"))))
{
#line 1252 "platform"
rx_2781 = sx_2795;
#line 1252 "platform"
ry_2782 = sy_2796;
}
else
{
#line 1252 "platform"
rx_2781 = R.Mul(sx_2795, R.Get(GL.c_Math.Get(), KG.k_SQRT2));
#line 1252 "platform"
ry_2782 = R.Mul(sy_2796, R.Get(GL.c_Math.Get(), KG.k_SQRT2));
}
}
}
#line 1253 "platform"
rx_2781 = R.CallM(GL.c_Math.Get(), KG.k_max, rx_2781, ((V)(0.01D)));
#line 1253 "platform"
ry_2782 = R.CallM(GL.c_Math.Get(), KG.k_max, ry_2782, ((V)(0.01D)));
#line 1253 "platform"
R.CallM(c_2745, KG.k_save);
#line 1253 "platform"
R.CallM(c_2745, KG.k_translate, cx_2775, cy_2776);
#line 1253 "platform"
R.CallM(c_2745, KG.k_scale, ((V)1), R.Div(ry_2782, rx_2781));
#line 1253 "platform"
g_2754 = R.CallMN(c_2745, KG.k_createRadialGradient, ((V)0), ((V)0), ((V)0), ((V)0), ((V)0), rx_2781);
#line 1253 "platform"
R.Call(__gradStops_281, V.Undef, c_2745, g_2754, parts_2753, rx_2781);
#line 1253 "platform"
R.Set(c_2745, KG.k_fillStyle, g_2754);
#line 1253 "platform"
R.CallM(c_2745, KG.k_fillRect, R.Sub(R.Neg(dl_2777), ((V)1)), R.Div(R.Mul(R.Sub(R.Neg(dt_2779), ((V)1)), rx_2781), ry_2782), R.Add(w_2749, ((V)2)), R.Div(R.Mul(R.Add(h_2750, ((V)2)), rx_2781), ry_2782));
#line 1253 "platform"
R.CallM(c_2745, KG.k_restore);
#line 1253 "platform"
return V.Undef;
}
#line 1254 "platform"
if (R.SEq(kind_2752, ((V)"conic")))
{
V from_2797 = default;
V px_2798 = default;
V py_2799 = default;
V f_2800 = default;
V pp_2801 = default;
#line 1254 "platform"
from_2797 = ((V)0);
px_2798 = ((V)(0.5D));
py_2799 = ((V)(0.5D));
#line 1254 "platform"
f_2800 = R.CallM(R.GetI(parts_2753, ((V)0)), KG.k_trim);
#line 1254 "platform"
if (R.T(R.CallM(((V)R.Re("^(from|at)\\b", "")), KG.k_test, f_2800)))
{
V fm_2802 = default;
V am_2803 = default;
#line 1254 "platform"
R.CallM(parts_2753, KG.k_shift);
#line 1254 "platform"
fm_2802 = R.CallM(((V)R.Re("from\\s+(-?[\\d.]+)(deg|turn|rad)?", "")), KG.k_exec, f_2800);
#line 1254 "platform"
if (R.T(fm_2802))
{
V n_2804 = default;
#line 1254 "platform"
n_2804 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(fm_2802, ((V)1)));
#line 1254 "platform"
from_2797 = (R.SEq(R.GetI(fm_2802, ((V)2)), ((V)"turn")) ? R.Mul(R.Mul(n_2804, ((V)2)), R.Get(GL.c_Math.Get(), KG.k_PI)) : (R.SEq(R.GetI(fm_2802, ((V)2)), ((V)"rad")) ? n_2804 : R.Div(R.Mul(n_2804, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180))));
}
#line 1254 "platform"
am_2803 = R.CallM(((V)R.Re("at\\s+([\\d.]+)%\\s+([\\d.]+)%", "")), KG.k_exec, f_2800);
#line 1254 "platform"
if (R.T(am_2803))
{
#line 1254 "platform"
px_2798 = R.Div(R.Pos(R.GetI(am_2803, ((V)1))), ((V)100));
#line 1254 "platform"
py_2799 = R.Div(R.Pos(R.GetI(am_2803, ((V)2))), ((V)100));
}
}
#line 1255 "platform"
pp_2801 = R.CallM(parts_2753, KG.k_map, ((V)R.Fn("", 1, (V _ath4164, V p_2805) => {
return R.CallM(R.CallM(p_2805, KG.k_replace, ((V)R.Re("(-?[\\d.]+)turn", "g")), ((V)R.Fn("", 2, (V _ath4166, V m_2806, V n_2807) => {
return R.Add(R.Mul(n_2807, ((V)100)), ((V)"%"));
}))), KG.k_replace, ((V)R.Re("(-?[\\d.]+)deg", "g")), ((V)R.Fn("", 2, (V _ath4165, V m_2808, V n_2809) => {
return R.Add(R.Div(n_2809, ((V)(3.6D))), ((V)"%"));
})));
})));
#line 1255 "platform"
g_2754 = R.CallM(c_2745, KG.k_createConicGradient, R.Sub(from_2797, R.Div(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2))), R.Add(x_2747, R.Mul(px_2798, w_2749)), R.Add(y_2748, R.Mul(py_2799, h_2750)));
#line 1255 "platform"
R.Call(__gradStops_281, V.Undef, c_2745, g_2754, pp_2801, ((V)1));
#line 1255 "platform"
R.Set(c_2745, KG.k_fillStyle, g_2754);
#line 1255 "platform"
R.CallM(c_2745, KG.k_fillRect, x_2747, y_2748, w_2749, h_2750);
}
return V.Undef;
}));
#line 1257 "platform"
__renderUI_283 = R.Ctor(R.Fn("__renderUI", 1, (V th4167, V force_2810) => {
V W_2811 = default;
V H_2812 = default;
V dpr_2813 = default;
V pw_2814 = default;
V ph_2815 = default;
V c_2816 = default;
V root_2817 = default;
#line 1257 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 1257 "platform"
if (((!R.T(__paintDirty_254) && !R.T(__anyAnim_259)) && !R.T(force_2810)))
{
#line 1257 "platform"
return V.False;
}
#line 1257 "platform"
__paintDirty_254 = V.False;
#line 1257 "platform"
__anyAnim_259 = V.False;
#line 1258 "platform"
W_2811 = R.Get(window_2, KG.k_innerWidth);
H_2812 = R.Get(window_2, KG.k_innerHeight);
dpr_2813 = __dprUI_261;
#line 1258 "platform"
if (!R.T(__uiCanvas_255))
{
#line 1258 "platform"
__uiCanvas_255 = R.CallM(document_384, KG.k_createElement, ((V)"canvas"));
#line 1258 "platform"
__uiCtx_256 = R.CallM(__uiCanvas_255, KG.k_getContext, ((V)"2d"));
}
#line 1259 "platform"
pw_2814 = R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(W_2811, dpr_2813));
ph_2815 = R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(H_2812, dpr_2813));
#line 1259 "platform"
if ((R.SNe(R.Get(__uiCanvas_255, KG.k_width), pw_2814) || R.SNe(R.Get(__uiCanvas_255, KG.k_height), ph_2815)))
{
#line 1259 "platform"
R.Set(__uiCanvas_255, KG.k_width, pw_2814);
#line 1259 "platform"
R.Set(__uiCanvas_255, KG.k_height, ph_2815);
}
#line 1260 "platform"
c_2816 = __uiCtx_256;
#line 1260 "platform"
R.CallMN(c_2816, KG.k_setTransform, ((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0));
#line 1260 "platform"
R.Set(c_2816, KG.k_globalCompositeOperation, ((V)"copy"));
#line 1260 "platform"
R.Set(c_2816, KG.k_fillStyle, ((V)"rgba(0,0,0,0)"));
#line 1260 "platform"
R.CallM(c_2816, KG.k_fillRect, ((V)0), ((V)0), pw_2814, ph_2815);
#line 1260 "platform"
R.Set(c_2816, KG.k_globalCompositeOperation, ((V)"source-over"));
#line 1260 "platform"
R.CallMN(c_2816, KG.k_setTransform, dpr_2813, ((V)0), ((V)0), dpr_2813, ((V)0), ((V)0));
#line 1261 "platform"
__hitList_257 = ((V)R.Arr());
#line 1261 "platform"
__gameRect_284 = V.Null;
#line 1261 "platform"
root_2817 = R.Get(document_384, KG.k_documentElement);
#line 1261 "platform"
if ((R.T(root_2817) && R.T(R.Get(root_2817, KG.k__box))))
{
#line 1261 "platform"
R.Call(__paintContext_288, V.Undef, c_2816, root_2817, ((V)R.Arr()));
}
#line 1262 "platform"
return V.True;
return V.Undef;
}));
#line 1264 "platform"
__isStacking_285 = R.Ctor(R.Fn("__isStacking", 2, (V th4168, V e_2818, V cs_2819) => {
V pos_2820 = default;
V z_2821 = default;
#line 1264 "platform"
if (R.SEq(e_2818, R.Get(document_384, KG.k_documentElement)))
{
#line 1264 "platform"
return V.True;
}
#line 1264 "platform"
pos_2820 = V.Bool(R.SNe(R.Get(cs_2819, KG.k_position), ((V)"static")));
#line 1264 "platform"
z_2821 = R.Get(cs_2819, KG.k376_z_u2dindex);
#line 1264 "platform"
if ((R.T(pos_2820) && R.SNe(z_2821, ((V)"auto"))))
{
#line 1264 "platform"
return V.True;
}
#line 1264 "platform"
if (R.Lt(R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(cs_2819, KG.k_opacity)), ((V)1)))
{
#line 1264 "platform"
return V.True;
}
#line 1264 "platform"
if ((R.SNe(R.Get(cs_2819, KG.k_transform), ((V)"none")) || R.SNe(R.Get(cs_2819, KG.k_filter), ((V)"none"))))
{
#line 1264 "platform"
return V.True;
}
#line 1264 "platform"
if ((R.T(R.Get(cs_2819, KG.k_animation)) && R.SNe(R.Get(cs_2819, KG.k_animation), ((V)"none"))))
{
#line 1264 "platform"
return V.True;
}
#line 1264 "platform"
if (((R.T(R.Get(cs_2819, KG.k_transition)) && R.SNe(R.Get(cs_2819, KG.k_transition), ((V)"none"))) && R.T(R.CallM(((V)R.Re("opacity|transform|all", "")), KG.k_test, R.Get(cs_2819, KG.k_transition)))))
{
#line 1264 "platform"
return V.True;
}
#line 1264 "platform"
if ((R.T(pos_2820) && R.SEq(R.Get(cs_2819, KG.k_position), ((V)"fixed"))))
{
#line 1264 "platform"
return V.True;
}
#line 1264 "platform"
return V.False;
return V.Undef;
}));
#line 1265 "platform"
__zOf_286 = R.Ctor(R.Fn("__zOf", 1, (V th4169, V cs_2822) => {
V _t4170 = default;
V z_2823 = default;
#line 1265 "platform"
z_2823 = R.Get(cs_2822, KG.k376_z_u2dindex);
#line 1265 "platform"
return (R.SEq(z_2823, ((V)"auto")) ? ((V)0) : (R.T(_t4170 = R.Call(GL.c_parseInt.Get(), V.Undef, z_2823, ((V)10))) ? _t4170 : ((V)0)));
return V.Undef;
}));
#line 1266 "platform"
__hidden_287 = R.Ctor(R.Fn("__hidden", 1, (V th4171, V cs_2824) => {
V _t4172 = default;
#line 1266 "platform"
return (R.T(_t4172 = V.Bool(R.SEq(R.Get(cs_2824, KG.k_visibility), ((V)"hidden")))) ? _t4172 : V.Bool(R.SEq(R.Get(cs_2824, KG.k_visibility), ((V)"collapse"))));
return V.Undef;
}));
#line 1268 "platform"
__paintContext_288 = R.Ctor(R.Fn("__paintContext", 3, (V th4173, V c_2825, V e_2826, V chain_2827) => {
V _t4174 = default, _t4175 = default, _t4176 = default, _t4177 = default, _t4178 = default, _t4179 = default, _t4180 = default;
V cs_2828 = default;
V b_2829 = default;
V opacity_2830 = default;
V tf_2831 = default;
V flt_2832 = default;
V av_2833 = default;
V rdx_2834 = default;
V rdy_2835 = default;
V layer_2836 = default;
V neg_2837 = default;
V zero_2838 = default;
V pos_2839 = default;
V own_2840 = default;
V innerChain_2841 = default;
#line 1268 "platform"
cs_2828 = R.Get(e_2826, KG.k__cs);
b_2829 = R.Get(e_2826, KG.k__box);
#line 1268 "platform"
if ((!R.T(b_2829) || R.SEq(R.Get(cs_2828, KG.k_display), ((V)"none"))))
{
#line 1268 "platform"
return V.Undef;
}
#line 1269 "platform"
R.CallM(c_2825, KG.k_save);
#line 1271 "platform"
if (R.SNe(R.Get(cs_2828, KG.k_position), ((V)"fixed")))
{
#line 1271 "platform"
R.Call(__applyChain_289, V.Undef, c_2825, chain_2827);
}
#line 1272 "platform"
opacity_2830 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(cs_2828, KG.k_opacity));
tf_2831 = R.Get(cs_2828, KG.k_transform);
flt_2832 = R.Get(cs_2828, KG.k_filter);
#line 1272 "platform"
av_2833 = R.Call(__animValues_270, V.Undef, e_2826, cs_2828);
#line 1272 "platform"
if (R.T(av_2833))
{
#line 1272 "platform"
if (!(R.Get(av_2833, KG.k_opacity)).IsNullish)
{
#line 1272 "platform"
opacity_2830 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(av_2833, KG.k_opacity));
}
#line 1272 "platform"
if (!(R.Get(av_2833, KG.k_transform)).IsNullish)
{
#line 1272 "platform"
tf_2831 = R.Get(av_2833, KG.k_transform);
}
#line 1272 "platform"
if (!(R.Get(av_2833, KG.k_filter)).IsNullish)
{
#line 1272 "platform"
flt_2832 = R.Get(av_2833, KG.k_filter);
}
}
#line 1273 "platform"
opacity_2830 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(__transitionVal_274, V.Undef, e_2826, cs_2828, ((V)"opacity"), R.Call(GL.c_String.Get(), V.Undef, opacity_2830)));
#line 1273 "platform"
tf_2831 = R.Call(__transitionVal_274, V.Undef, e_2826, cs_2828, ((V)"transform"), tf_2831);
#line 1274 "platform"
if (!R.Gt(opacity_2830, ((V)(0.001D))))
{
#line 1274 "platform"
R.CallM(c_2825, KG.k_restore);
#line 1274 "platform"
return V.Undef;
}
#line 1275 "platform"
rdx_2834 = (R.T(_t4174 = R.Get(b_2829, KG.k__relDx)) ? _t4174 : ((V)0));
rdy_2835 = (R.T(_t4175 = R.Get(b_2829, KG.k__relDy)) ? _t4175 : ((V)0));
#line 1276 "platform"
if ((R.T(tf_2831) && R.SNe(tf_2831, ((V)"none"))))
{
V o_2842 = default;
V ox_2843 = default;
V oy_2844 = default;
#line 1276 "platform"
o_2842 = R.Call(__splitTop_148, V.Undef, (R.T(_t4176 = R.Get(cs_2828, KG.k378_transform_u2dor)) ? _t4176 : ((V)"50% 50%")), ((V)" "));
#line 1276 "platform"
ox_2843 = R.Add(R.Get(b_2829, KG.k_bx), R.Call(__px_195, V.Undef, (R.T(_t4177 = R.GetI(o_2842, ((V)0))) ? _t4177 : ((V)"50%")), ((V)JsObject.New().P(KG.k_pct, R.Get(b_2829, KG.k_bw)).P(KG.k_fs, R.Get(cs_2828, KG.k___fs)))));
oy_2844 = R.Add(R.Get(b_2829, KG.k_by), R.Call(__px_195, V.Undef, (R.T(_t4178 = R.GetI(o_2842, ((V)1))) ? _t4178 : ((V)"50%")), ((V)JsObject.New().P(KG.k_pct, R.Get(b_2829, KG.k_bh)).P(KG.k_fs, R.Get(cs_2828, KG.k___fs)))));
#line 1276 "platform"
R.CallM(c_2825, KG.k_translate, ox_2843, oy_2844);
#line 1276 "platform"
R.Call(__applyTransform_302, V.Undef, c_2825, tf_2831, b_2829);
#line 1276 "platform"
R.CallM(c_2825, KG.k_translate, R.Neg(ox_2843), R.Neg(oy_2844));
}
#line 1277 "platform"
layer_2836 = (R.T(_t4179 = V.Bool(R.Lt(opacity_2830, ((V)1)))) ? _t4179 : (R.T(_t4180 = flt_2832) ? V.Bool(R.SNe(flt_2832, ((V)"none"))) : _t4180));
#line 1277 "platform"
if (R.T(layer_2836))
{
#line 1277 "platform"
R.CallM(c_2825, KG.k__layer, opacity_2830, ((R.T(flt_2832) && R.SNe(flt_2832, ((V)"none"))) ? flt_2832 : ((V)"none")));
}
#line 1279 "platform"
neg_2837 = ((V)R.Arr());
zero_2838 = ((V)R.Arr());
pos_2839 = ((V)R.Arr());
#line 1279 "platform"
R.CallN(__gather_291, V.Undef, e_2826, neg_2837, zero_2838, pos_2839, ((V)R.Arr()), e_2826);
#line 1280 "platform"
R.Call(__paintBox_298, V.Undef, c_2825, e_2826);
#line 1281 "platform"
own_2840 = R.Call(__ownClip_290, V.Undef, c_2825, e_2826);
#line 1282 "platform"
innerChain_2841 = (R.T(own_2840) ? ((V)R.Arr(own_2840)) : ((V)R.Arr()));
#line 1283 "platform"
R.CallM(neg_2837, KG.k_sort, ((V)R.Fn("", 2, (V _ath4181, V a_2845, V b2_2846) => {
return R.Sub(R.Get(a_2845, KG.k_z), R.Get(b2_2846, KG.k_z));
})));
#line 1283 "platform"
{
foreach (V _it4182 in R.Iter(neg_2837))
{
V it_2847 = default;
it_2847 = _it4182;
{
#line 1283 "platform"
R.Call(__paintContext_288, V.Undef, c_2825, R.Get(it_2847, KG.k_el), R.CallM(innerChain_2841, KG.k_concat, R.Get(it_2847, KG.k_chain)));
}
}
}
#line 1284 "platform"
R.Call(__paintFlow_293, V.Undef, c_2825, e_2826, innerChain_2841);
#line 1285 "platform"
{
foreach (V _it4183 in R.Iter(zero_2838))
{
V it_2848 = default;
it_2848 = _it4183;
{
#line 1285 "platform"
R.Call(__paintContext_288, V.Undef, c_2825, R.Get(it_2848, KG.k_el), R.CallM(innerChain_2841, KG.k_concat, R.Get(it_2848, KG.k_chain)));
}
}
}
#line 1286 "platform"
R.CallM(pos_2839, KG.k_sort, ((V)R.Fn("", 2, (V _ath4184, V a_2849, V b2_2850) => {
return R.Sub(R.Get(a_2849, KG.k_z), R.Get(b2_2850, KG.k_z));
})));
#line 1286 "platform"
{
foreach (V _it4185 in R.Iter(pos_2839))
{
V it_2851 = default;
it_2851 = _it4185;
{
#line 1286 "platform"
R.Call(__paintContext_288, V.Undef, c_2825, R.Get(it_2851, KG.k_el), R.CallM(innerChain_2841, KG.k_concat, R.Get(it_2851, KG.k_chain)));
}
}
}
#line 1287 "platform"
if (R.T(layer_2836))
{
#line 1287 "platform"
R.CallM(c_2825, KG.k_restore);
}
#line 1288 "platform"
R.CallM(c_2825, KG.k_restore);
return V.Undef;
}));
#line 1289 "platform"
__applyChain_289 = R.Ctor(R.Fn("__applyChain", 2, (V th4186, V c_2852, V chain_2853) => {
#line 1289 "platform"
{
foreach (V _it4187 in R.Iter(chain_2853))
{
V k_2854 = default;
k_2854 = _it4187;
{
#line 1289 "platform"
if (R.T(R.Get(k_2854, KG.k_clip)))
{
V r_2855 = default;
V m_2856 = default;
V d_2857 = default;
#line 1289 "platform"
r_2855 = R.Get(k_2854, KG.k_clip);
#line 1289 "platform"
R.CallM(c_2852, KG.k_beginPath);
#line 1289 "platform"
if (R.T(R.GetI(r_2855, ((V)4))))
{
#line 1289 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2852, R.GetI(r_2855, ((V)0)), R.GetI(r_2855, ((V)1)), R.GetI(r_2855, ((V)2)), R.GetI(r_2855, ((V)3)), R.GetI(r_2855, ((V)4)));
}
else
{
#line 1289 "platform"
R.CallM(c_2852, KG.k_rect, R.GetI(r_2855, ((V)0)), R.GetI(r_2855, ((V)1)), R.GetI(r_2855, ((V)2)), R.GetI(r_2855, ((V)3)));
}
#line 1289 "platform"
R.CallM(c_2852, KG.k_clip);
#line 1289 "platform"
m_2856 = R.Get(R.Get(c_2852, KG.k__s), KG.k_m);
d_2857 = __dprUI_261;
#line 1289 "platform"
R.CallM(R.Get(R.Get(c_2852, KG.k__s), KG.k_clips), KG.k_push, ((V)JsObject.New().P(KG.k_x, R.GetI(r_2855, ((V)0))).P(KG.k_y, R.GetI(r_2855, ((V)1))).P(KG.k_w, R.GetI(r_2855, ((V)2))).P(KG.k_h, R.GetI(r_2855, ((V)3))).P(KG.k_m, ((V)R.Arr(R.Div(R.GetI(m_2856, ((V)0)), d_2857), R.Div(R.GetI(m_2856, ((V)1)), d_2857), R.Div(R.GetI(m_2856, ((V)2)), d_2857), R.Div(R.GetI(m_2856, ((V)3)), d_2857), R.Div(R.GetI(m_2856, ((V)4)), d_2857), R.Div(R.GetI(m_2856, ((V)5)), d_2857))))));
}
#line 1289 "platform"
if ((R.T(R.Get(k_2854, KG.k_sx)) || R.T(R.Get(k_2854, KG.k_sy))))
{
#line 1289 "platform"
R.CallM(c_2852, KG.k_translate, R.Neg(R.Get(k_2854, KG.k_sx)), R.Neg(R.Get(k_2854, KG.k_sy)));
}
}
}
}
return V.Undef;
}));
#line 1290 "platform"
__ownClip_290 = R.Ctor(R.Fn("__ownClip", 2, (V th4188, V c_2858, V e_2859) => {
V _t4190 = default, _t4191 = default;
V cs_2860 = default;
V b_2861 = default;
V r_2862 = default;
V ir_2863 = default;
V has_2864 = default;
#line 1290 "platform"
cs_2860 = R.Get(e_2859, KG.k__cs);
b_2861 = R.Get(e_2859, KG.k__box);
#line 1290 "platform"
if ((R.SEq(R.Get(cs_2860, KG.k_overflowX), ((V)"visible")) && R.SEq(R.Get(cs_2860, KG.k_overflowY), ((V)"visible"))))
{
#line 1290 "platform"
return V.Null;
}
#line 1290 "platform"
if ((R.SEq(e_2859, R.Get(document_384, KG.k_documentElement)) || R.SEq(e_2859, R.Get(document_384, KG.k_body))))
{
#line 1290 "platform"
return ((V)JsObject.New().P(KG.k_clip, ((V)R.Arr(((V)0), ((V)0), GL.c_innerWidth.Get(), GL.c_innerHeight.Get(), V.Null))).P(KG.k_sx, R.Get(e_2859, KG.k_scrollLeft_)).P(KG.k_sy, R.Get(e_2859, KG.k_scrollTop_)));
}
#line 1291 "platform"
r_2862 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_2860).P(KG.k_bw, R.Get(b_2861, KG.k_bw)).P(KG.k_bh, R.Get(b_2861, KG.k_bh))));
#line 1291 "platform"
ir_2863 = R.Call(__shrinkR_278, V.Undef, r_2862, R.Get(b_2861, KG.k_btw), R.Get(b_2861, KG.k_brw), R.Get(b_2861, KG.k_bbw), R.Get(b_2861, KG.k_blw));
#line 1291 "platform"
has_2864 = R.CallM(ir_2863, KG.k_some, ((V)R.Fn("", 1, (V _ath4189, V v_2865) => {
return V.Bool(R.Gt(v_2865, ((V)0)));
})));
#line 1291 "platform"
return ((V)JsObject.New().P(KG.k_clip, ((V)R.Arr(R.Add(R.Get(b_2861, KG.k_bx), R.Get(b_2861, KG.k_blw)), R.Add(R.Get(b_2861, KG.k_by), R.Get(b_2861, KG.k_btw)), R.Get(b_2861, KG.k_pw), R.Get(b_2861, KG.k_ph), (R.T(has_2864) ? ir_2863 : V.Null)))).P(KG.k_sx, (R.T(_t4190 = R.Get(e_2859, KG.k_scrollLeft_)) ? _t4190 : ((V)0))).P(KG.k_sy, (R.T(_t4191 = R.Get(e_2859, KG.k_scrollTop_)) ? _t4191 : ((V)0))));
return V.Undef;
}));
#line 1292 "platform"
__gather_291 = R.Ctor(R.Fn("__gather", 6, (V th4192, V e_2866, V neg_2867, V zero_2868, V pos_2869, V chain_2870, V root_2871) => {
#line 1292 "platform"
if (R.T(R.Get(e_2866, KG.k__peAbs)))
{
#line 1292 "platform"
{
foreach (V _it4193 in R.Iter(R.Get(e_2866, KG.k__peAbs)))
{
V pe_2872 = default;
pe_2872 = _it4193;
{
#line 1292 "platform"
if (R.T(R.Get(pe_2872, KG.k__box)))
{
#line 1292 "platform"
R.CallM(zero_2868, KG.k_push, ((V)JsObject.New().P(KG.k_el, pe_2872).P(KG.k_z, R.Call(__zOf_286, V.Undef, R.Get(pe_2872, KG.k__cs))).P(KG.k_chain, R.CallM(chain_2870, KG.k_slice))));
}
}
}
}
}
#line 1292 "platform"
{
foreach (V _it4194 in R.Iter(R.Get(e_2866, KG.k_childNodes)))
{
V ch_2873 = default;
ch_2873 = _it4194;
{
V cs_2874 = default;
V own_2875 = default;
#line 1292 "platform"
if (R.SNe(R.Get(ch_2873, KG.k_nodeType), ((V)1)))
{
#line 1292 "platform"
continue;
}
#line 1292 "platform"
cs_2874 = R.Get(ch_2873, KG.k__cs);
#line 1292 "platform"
if (((!R.T(cs_2874) || R.SEq(R.Get(cs_2874, KG.k_display), ((V)"none"))) || !R.T(R.Get(ch_2873, KG.k__box))))
{
#line 1292 "platform"
continue;
}
#line 1293 "platform"
if ((R.SNe(ch_2873, root_2871) && R.T(R.Call(__isStacking_285, V.Undef, ch_2873, cs_2874))))
{
V z_2876 = default;
V it_2877 = default;
#line 1293 "platform"
z_2876 = R.Call(__zOf_286, V.Undef, cs_2874);
#line 1293 "platform"
it_2877 = ((V)JsObject.New().P(KG.k_el, ch_2873).P(KG.k_z, z_2876).P(KG.k_chain, R.CallM(chain_2870, KG.k_slice)));
#line 1293 "platform"
if (R.Lt(z_2876, ((V)0)))
{
#line 1293 "platform"
R.CallM(neg_2867, KG.k_push, it_2877);
}
else
{
#line 1293 "platform"
if (R.Gt(z_2876, ((V)0)))
{
#line 1293 "platform"
R.CallM(pos_2869, KG.k_push, it_2877);
}
else
{
#line 1293 "platform"
R.CallM(zero_2868, KG.k_push, it_2877);
}
}
#line 1293 "platform"
continue;
}
#line 1294 "platform"
if (R.SNe(R.Get(cs_2874, KG.k_position), ((V)"static")))
{
#line 1294 "platform"
R.CallM(zero_2868, KG.k_push, ((V)JsObject.New().P(KG.k_el, ch_2873).P(KG.k_z, ((V)0)).P(KG.k_chain, R.CallM(chain_2870, KG.k_slice)).P(KG.k_pseudo, V.True)));
#line 1294 "platform"
continue;
}
#line 1295 "platform"
own_2875 = R.Call(__ownClipFor_292, V.Undef, ch_2873);
#line 1295 "platform"
R.CallN(__gather_291, V.Undef, ch_2873, neg_2867, zero_2868, pos_2869, (R.T(own_2875) ? R.CallM(chain_2870, KG.k_concat, ((V)R.Arr(own_2875))) : chain_2870), root_2871);
}
}
}
return V.Undef;
}));
#line 1296 "platform"
__ownClipFor_292 = R.Ctor(R.Fn("__ownClipFor", 1, (V th4195, V e_2878) => {
V _t4197 = default, _t4198 = default;
V cs_2879 = default;
V b_2880 = default;
V r_2881 = default;
V ir_2882 = default;
#line 1296 "platform"
cs_2879 = R.Get(e_2878, KG.k__cs);
#line 1296 "platform"
if ((R.SEq(R.Get(cs_2879, KG.k_overflowX), ((V)"visible")) && R.SEq(R.Get(cs_2879, KG.k_overflowY), ((V)"visible"))))
{
#line 1296 "platform"
return V.Null;
}
#line 1296 "platform"
b_2880 = R.Get(e_2878, KG.k__box);
#line 1296 "platform"
r_2881 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_2879).P(KG.k_bw, R.Get(b_2880, KG.k_bw)).P(KG.k_bh, R.Get(b_2880, KG.k_bh))));
#line 1296 "platform"
ir_2882 = R.Call(__shrinkR_278, V.Undef, r_2881, R.Get(b_2880, KG.k_btw), R.Get(b_2880, KG.k_brw), R.Get(b_2880, KG.k_bbw), R.Get(b_2880, KG.k_blw));
#line 1296 "platform"
return ((V)JsObject.New().P(KG.k_clip, ((V)R.Arr(R.Add(R.Get(b_2880, KG.k_bx), R.Get(b_2880, KG.k_blw)), R.Add(R.Get(b_2880, KG.k_by), R.Get(b_2880, KG.k_btw)), R.Get(b_2880, KG.k_pw), R.Get(b_2880, KG.k_ph), (R.T(R.CallM(ir_2882, KG.k_some, ((V)R.Fn("", 1, (V _ath4196, V v_2883) => {
return V.Bool(R.Gt(v_2883, ((V)0)));
})))) ? ir_2882 : V.Null)))).P(KG.k_sx, (R.T(_t4197 = R.Get(e_2878, KG.k_scrollLeft_)) ? _t4197 : ((V)0))).P(KG.k_sy, (R.T(_t4198 = R.Get(e_2878, KG.k_scrollTop_)) ? _t4198 : ((V)0))));
return V.Undef;
}));
#line 1297 "platform"
__paintFlow_293 = R.Ctor(R.Fn("__paintFlow", 3, (V th4199, V c_2884, V e_2885, V chain_2886) => {
V b_2887 = default;
#line 1297 "platform"
b_2887 = R.Get(e_2885, KG.k__box);
#line 1298 "platform"
R.Call(__paintLines_294, V.Undef, c_2884, e_2885, b_2887);
#line 1299 "platform"
{
foreach (V _it4200 in R.Iter(R.Get(e_2885, KG.k_childNodes)))
{
V ch_2888 = default;
ch_2888 = _it4200;
{
V cs_2889 = default;
V own_2890 = default;
#line 1299 "platform"
if (R.SNe(R.Get(ch_2888, KG.k_nodeType), ((V)1)))
{
#line 1299 "platform"
continue;
}
#line 1299 "platform"
cs_2889 = R.Get(ch_2888, KG.k__cs);
#line 1299 "platform"
if (((!R.T(cs_2889) || R.SEq(R.Get(cs_2889, KG.k_display), ((V)"none"))) || !R.T(R.Get(ch_2888, KG.k__box))))
{
#line 1299 "platform"
continue;
}
#line 1299 "platform"
if ((R.T(R.Call(__isStacking_285, V.Undef, ch_2888, cs_2889)) || R.SNe(R.Get(cs_2889, KG.k_position), ((V)"static"))))
{
#line 1299 "platform"
continue;
}
#line 1299 "platform"
if (R.T(R.Get(ch_2888, KG.k__atomic)))
{
#line 1299 "platform"
continue;
}
#line 1300 "platform"
R.Call(__paintBox_298, V.Undef, c_2884, ch_2888);
#line 1300 "platform"
own_2890 = R.Call(__ownClipFor_292, V.Undef, ch_2888);
#line 1300 "platform"
if (R.T(own_2890))
{
#line 1300 "platform"
R.CallM(c_2884, KG.k_save);
#line 1300 "platform"
R.Call(__applyChain_289, V.Undef, c_2884, ((V)R.Arr(own_2890)));
#line 1300 "platform"
R.Call(__paintFlow_293, V.Undef, c_2884, ch_2888, ((V)R.Arr()));
#line 1300 "platform"
R.CallM(c_2884, KG.k_restore);
}
else
{
#line 1300 "platform"
R.Call(__paintFlow_293, V.Undef, c_2884, ch_2888, chain_2886);
}
}
}
}
return V.Undef;
}));
#line 1301 "platform"
__paintLines_294 = R.Ctor(R.Fn("__paintLines", 3, (V th4201, V c_2891, V e_2892, V b_2893) => {
V all_2894 = default;
#line 1301 "platform"
all_2894 = ((V)R.Arr());
#line 1301 "platform"
if (R.T(R.Get(b_2893, KG.k_lines)))
{
#line 1301 "platform"
R.CallM(all_2894, KG.k_push, R.Get(b_2893, KG.k_lines));
}
#line 1301 "platform"
if (R.T(R.Get(b_2893, KG.k_anonLines)))
{
#line 1301 "platform"
R.CallMA(all_2894, KG.k_push, R.ArgsSpread(R.Sp(R.Get(b_2893, KG.k_anonLines))));
}
#line 1301 "platform"
if (!R.T(R.Get(all_2894, KG.k_length)))
{
#line 1301 "platform"
return V.Undef;
}
#line 1302 "platform"
{
foreach (V _it4202 in R.Iter(all_2894))
{
V lines_2895 = default;
lines_2895 = _it4202;
{
#line 1302 "platform"
{
foreach (V _it4203 in R.Iter(lines_2895))
{
V ln_2896 = default;
ln_2896 = _it4203;
{
#line 1302 "platform"
{
foreach (V _it4204 in R.Iter(R.Get(ln_2896, KG.k_frags)))
{
V f_2897 = default;
f_2897 = _it4204;
{
#line 1302 "platform"
if (R.SEq(R.Get(f_2897, KG.k_t), ((V)"ib")))
{
#line 1302 "platform"
R.Call(__paintInlineBox_295, V.Undef, c_2891, f_2897);
}
}
}
}
#line 1303 "platform"
{
foreach (V _it4205 in R.Iter(R.Get(ln_2896, KG.k_frags)))
{
V f_2898 = default;
f_2898 = _it4205;
{
#line 1303 "platform"
if (R.SEq(R.Get(f_2898, KG.k_t), ((V)"tx")))
{
#line 1303 "platform"
if ((R.T(R.Get(f_2898, KG.k_text)) && R.SNe(R.Get(f_2898, KG.k_text), ((V)" "))))
{
#line 1303 "platform"
R.Call(__paintText_296, V.Undef, c_2891, f_2898);
}
#line 1303 "platform"
R.CallN(__hitPush_309, V.Undef, c_2891, R.Get(f_2898, KG.k_el), R.Get(f_2898, KG.k_x), R.Get(ln_2896, KG.k_y), R.Get(f_2898, KG.k_w), R.Get(ln_2896, KG.k_h));
}
else
{
#line 1303 "platform"
if (R.SEq(R.Get(f_2898, KG.k_t), ((V)"atom")))
{
V a_2899 = default;
V cs_2900 = default;
V own_2901 = default;
#line 1303 "platform"
a_2899 = R.Get(f_2898, KG.k_el);
#line 1303 "platform"
cs_2900 = R.Get(a_2899, KG.k__cs);
#line 1303 "platform"
if ((R.T(R.Call(__isStacking_285, V.Undef, a_2899, cs_2900)) || R.SNe(R.Get(cs_2900, KG.k_position), ((V)"static"))))
{
#line 1303 "platform"
continue;
}
#line 1303 "platform"
R.Call(__paintBox_298, V.Undef, c_2891, a_2899);
#line 1303 "platform"
own_2901 = R.Call(__ownClipFor_292, V.Undef, a_2899);
#line 1303 "platform"
if (R.T(own_2901))
{
#line 1303 "platform"
R.CallM(c_2891, KG.k_save);
#line 1303 "platform"
R.Call(__applyChain_289, V.Undef, c_2891, ((V)R.Arr(own_2901)));
#line 1303 "platform"
R.Call(__paintFlow_293, V.Undef, c_2891, a_2899, ((V)R.Arr()));
#line 1303 "platform"
R.CallM(c_2891, KG.k_restore);
}
else
{
#line 1303 "platform"
R.Call(__paintFlow_293, V.Undef, c_2891, a_2899, ((V)R.Arr()));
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
#line 1304 "platform"
__paintInlineBox_295 = R.Ctor(R.Fn("__paintInlineBox", 2, (V th4206, V c_2902, V f_2903) => {
V cs_2904 = default;
V E_2905 = default;
V x_2906 = default;
V y_2907 = default;
V w_2908 = default;
V h_2909 = default;
V r_2910 = default;
V bg_2911 = default;
#line 1304 "platform"
cs_2904 = R.Get(R.Get(f_2903, KG.k_el), KG.k__cs);
#line 1304 "platform"
if (R.T(R.Call(__hidden_287, V.Undef, cs_2904)))
{
#line 1304 "platform"
return V.Undef;
}
#line 1304 "platform"
E_2905 = R.Get(f_2903, KG.k_E);
#line 1304 "platform"
x_2906 = R.Get(f_2903, KG.k_x);
y_2907 = R.Get(f_2903, KG.k_y);
w_2908 = R.Get(f_2903, KG.k_w);
h_2909 = R.Get(f_2903, KG.k_h);
#line 1304 "platform"
r_2910 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_2904).P(KG.k_bw, w_2908).P(KG.k_bh, h_2909)));
#line 1305 "platform"
bg_2911 = R.Call(__parseColor_38, V.Undef, R.Get(cs_2904, KG.k387_background_u2dc));
#line 1305 "platform"
if ((R.T(bg_2911) && R.Gt(R.GetI(bg_2911, ((V)3)), ((V)0))))
{
#line 1305 "platform"
R.Set(c_2902, KG.k_fillStyle, R.Get(cs_2904, KG.k387_background_u2dc));
#line 1305 "platform"
R.CallN(__rrPath_276, V.Undef, c_2902, x_2906, y_2907, w_2908, h_2909, r_2910);
#line 1305 "platform"
R.CallM(c_2902, KG.k_fill);
}
#line 1306 "platform"
if ((R.T(R.Get(cs_2904, KG.k388_background_u2di)) && R.SNe(R.Get(cs_2904, KG.k388_background_u2di), ((V)"none"))))
{
#line 1306 "platform"
R.CallM(c_2902, KG.k_save);
#line 1306 "platform"
R.CallN(__rrPath_276, V.Undef, c_2902, x_2906, y_2907, w_2908, h_2909, r_2910);
#line 1306 "platform"
R.CallM(c_2902, KG.k_clip);
#line 1306 "platform"
{
foreach (V _it4207 in R.Iter(R.CallM(R.Call(__splitTop_148, V.Undef, R.Get(cs_2904, KG.k388_background_u2di), ((V)",")), KG.k_reverse)))
{
V img_2912 = default;
img_2912 = _it4207;
{
#line 1306 "platform"
if (R.SNe(img_2912, ((V)"none")))
{
#line 1306 "platform"
R.CallN(__paintGradient_282, V.Undef, c_2902, img_2912, x_2906, y_2907, w_2908, h_2909);
}
}
}
}
#line 1306 "platform"
R.CallM(c_2902, KG.k_restore);
}
#line 1307 "platform"
if ((((R.T(R.Get(E_2905, KG.k_bt)) || R.T(R.Get(E_2905, KG.k_bb))) || R.T(R.Get(E_2905, KG.k_bl))) || R.T(R.Get(E_2905, KG.k_br))))
{
#line 1307 "platform"
R.CallN(__paintBorders_297, V.Undef, c_2902, cs_2904, x_2906, y_2907, w_2908, h_2909, r_2910, (R.T(R.Get(f_2903, KG.k_first)) ? R.Get(E_2905, KG.k_bl) : ((V)0)), R.Get(E_2905, KG.k_bt), (R.T(R.Get(f_2903, KG.k_last)) ? R.Get(E_2905, KG.k_br) : ((V)0)), R.Get(E_2905, KG.k_bb));
}
#line 1308 "platform"
R.CallN(__hitPush_309, V.Undef, c_2902, R.Get(f_2903, KG.k_el), x_2906, y_2907, w_2908, h_2909);
return V.Undef;
}));
#line 1309 "platform"
__paintText_296 = R.Ctor(R.Fn("__paintText", 2, (V th4208, V c_2913, V f_2914) => {
V _t4209 = default;
V cs_2915 = default;
V sh_2916 = default;
V dpr_2917 = default;
V td_2918 = default;
#line 1309 "platform"
cs_2915 = R.Get(f_2914, KG.k_cs);
#line 1309 "platform"
if (R.T(R.Call(__hidden_287, V.Undef, cs_2915)))
{
#line 1309 "platform"
return V.Undef;
}
#line 1309 "platform"
R.Set(c_2913, KG.k_font, R.Get(f_2914, KG.k_font));
#line 1309 "platform"
R.Set(c_2913, KG.k_textBaseline, ((V)"alphabetic"));
#line 1309 "platform"
R.Set(c_2913, KG.k_textAlign, ((V)"left"));
#line 1309 "platform"
R.CallM(c_2913, KG.k__letterSpacing, (R.T(_t4209 = R.Get(f_2914, KG.k_ls)) ? _t4209 : ((V)0)));
#line 1310 "platform"
sh_2916 = R.Call(__shadows_280, V.Undef, R.Get(cs_2915, KG.k392_text_u2dshadow));
#line 1310 "platform"
dpr_2917 = __dprUI_261;
#line 1311 "platform"
if (R.T(R.Get(sh_2916, KG.k_length)))
{
#line 1311 "platform"
{
V i_2919 = default;
i_2919 = R.Sub(R.Get(sh_2916, KG.k_length), ((V)1));
for (; R.Ge(i_2919, ((V)0)); R.PostInc(ref i_2919, -1))
{
V s_2920 = default;
#line 1311 "platform"
s_2920 = R.GetI(sh_2916, i_2919);
#line 1311 "platform"
R.CallM(c_2913, KG.k_save);
#line 1311 "platform"
R.Set(c_2913, KG.k_shadowColor, R.Get(s_2920, KG.k_col));
#line 1311 "platform"
R.Set(c_2913, KG.k_shadowBlur, R.Mul(R.Get(s_2920, KG.k_blur), dpr_2917));
#line 1311 "platform"
R.Set(c_2913, KG.k_shadowOffsetX, R.Mul(R.Add(R.Get(s_2920, KG.k_ox), ((V)10000)), dpr_2917));
#line 1311 "platform"
R.Set(c_2913, KG.k_shadowOffsetY, R.Mul(R.Get(s_2920, KG.k_oy), dpr_2917));
#line 1311 "platform"
R.Set(c_2913, KG.k_fillStyle, ((V)"#000"));
#line 1311 "platform"
R.CallM(c_2913, KG.k_fillText, R.Get(f_2914, KG.k_text), R.Sub(R.Get(f_2914, KG.k_x), ((V)10000)), R.Get(f_2914, KG.k_y));
#line 1311 "platform"
R.CallM(c_2913, KG.k_restore);
}
}
}
#line 1312 "platform"
R.Set(c_2913, KG.k_fillStyle, R.Get(cs_2915, KG.k_color));
#line 1312 "platform"
R.CallM(c_2913, KG.k_fillText, R.Get(f_2914, KG.k_text), R.Get(f_2914, KG.k_x), R.Get(f_2914, KG.k_y));
#line 1312 "platform"
td_2918 = R.Get(cs_2915, KG.k398_text_u2ddecorat);
#line 1312 "platform"
if ((R.T(td_2918) && R.Ge(R.CallM(td_2918, KG.k_indexOf, ((V)"underline")), ((V)0))))
{
#line 1312 "platform"
R.CallM(c_2913, KG.k_fillRect, R.Get(f_2914, KG.k_x), R.Add(R.Get(f_2914, KG.k_y), ((V)(1.5D))), R.Get(f_2914, KG.k_w), ((V)1));
}
#line 1312 "platform"
if ((R.T(td_2918) && R.Ge(R.CallM(td_2918, KG.k_indexOf, ((V)"line-through")), ((V)0))))
{
#line 1312 "platform"
R.CallM(c_2913, KG.k_fillRect, R.Get(f_2914, KG.k_x), R.Sub(R.Get(f_2914, KG.k_y), R.Mul(R.Get(cs_2915, KG.k___fs), ((V)(0.3D)))), R.Get(f_2914, KG.k_w), ((V)1));
}
#line 1312 "platform"
R.CallM(c_2913, KG.k__letterSpacing, ((V)0));
return V.Undef;
}));
#line 1313 "platform"
__paintBorders_297 = R.Ctor(R.Fn("__paintBorders", 11, (V th4210, V[] args4210) => {
V _t4212 = default, _t4213 = default, _t4214 = default, _t4215 = default;
V c_2921 = default;
V cs_2922 = default;
V x_2923 = default;
V y_2924 = default;
V w_2925 = default;
V h_2926 = default;
V r_2927 = default;
V bl_2928 = default;
V bt_2929 = default;
V br_2930 = default;
V bb_2931 = default;
V cols_2932 = default;
V sty_2933 = default;
V ir_2934 = default;
V same_2935 = default;
V dashed_2936 = default;
V ring_2937 = default;
V inset3d_2938 = default;
V cx_2939 = default;
V cy_2940 = default;
V side_2941 = default;
c_2921 = R.Arg(args4210, 0);
cs_2922 = R.Arg(args4210, 1);
x_2923 = R.Arg(args4210, 2);
y_2924 = R.Arg(args4210, 3);
w_2925 = R.Arg(args4210, 4);
h_2926 = R.Arg(args4210, 5);
r_2927 = R.Arg(args4210, 6);
bl_2928 = R.Arg(args4210, 7);
bt_2929 = R.Arg(args4210, 8);
br_2930 = R.Arg(args4210, 9);
bb_2931 = R.Arg(args4210, 10);
#line 1313 "platform"
cols_2932 = ((V)JsObject.New().P(KG.k_t, R.Get(cs_2922, KG.k399_border_u2dtop_u2dc)).P(KG.k_r, R.Get(cs_2922, KG.k400_border_u2dright)).P(KG.k_b, R.Get(cs_2922, KG.k401_border_u2dbotto)).P(KG.k_l, R.Get(cs_2922, KG.k403_border_u2dleft_u2d)));
#line 1313 "platform"
{
foreach (V _it4211 in R.ForIn(cols_2932))
{
V k_2942 = default;
k_2942 = _it4211;
{
#line 1313 "platform"
if (R.T(R.CallM(((V)R.Re("currentcolor", "i")), KG.k_test, R.GetI(cols_2932, k_2942))))
{
#line 1313 "platform"
R.SetI(cols_2932, k_2942, R.Get(cs_2922, KG.k_color));
}
}
}
}
#line 1314 "platform"
sty_2933 = ((V)JsObject.New().P(KG.k_t, R.Get(cs_2922, KG.k404_border_u2dtop_u2ds)).P(KG.k_r, R.Get(cs_2922, KG.k405_border_u2dright)).P(KG.k_b, R.Get(cs_2922, KG.k406_border_u2dbotto)).P(KG.k_l, R.Get(cs_2922, KG.k407_border_u2dleft_u2d)));
#line 1315 "platform"
ir_2934 = R.Call(__shrinkR_278, V.Undef, r_2927, bt_2929, br_2930, bb_2931, bl_2928);
#line 1315 "platform"
same_2935 = (R.T(_t4212 = (R.T(_t4213 = (R.T(_t4214 = V.Bool(R.SEq(R.Get(cols_2932, KG.k_t), R.Get(cols_2932, KG.k_r)))) ? V.Bool(R.SEq(R.Get(cols_2932, KG.k_r), R.Get(cols_2932, KG.k_b))) : _t4214)) ? V.Bool(R.SEq(R.Get(cols_2932, KG.k_b), R.Get(cols_2932, KG.k_l))) : _t4213)) ? V.Bool(R.SEq(R.Add(R.Add(R.Add(V.Bool(R.Gt(bt_2929, ((V)0))), V.Bool(R.Gt(br_2930, ((V)0)))), V.Bool(R.Gt(bb_2931, ((V)0)))), V.Bool(R.Gt(bl_2928, ((V)0)))), ((V)4))) : _t4212);
#line 1316 "platform"
dashed_2936 = (R.T(_t4215 = V.Bool(R.SEq(R.Get(sty_2933, KG.k_t), ((V)"dashed")))) ? _t4215 : V.Bool(R.SEq(R.Get(sty_2933, KG.k_t), ((V)"dotted"))));
#line 1317 "platform"
if (((((R.T(dashed_2936) && R.T(same_2935)) && R.SEq(bt_2929, br_2930)) && R.SEq(bt_2929, bb_2931)) && R.SEq(bt_2929, bl_2928)))
{
#line 1317 "platform"
R.CallM(c_2921, KG.k_save);
#line 1317 "platform"
R.Set(c_2921, KG.k_strokeStyle, R.Get(cols_2932, KG.k_t));
#line 1317 "platform"
R.Set(c_2921, KG.k_lineWidth, bt_2929);
#line 1317 "platform"
R.CallM(c_2921, KG.k_setLineDash, (R.SEq(R.Get(sty_2933, KG.k_t), ((V)"dotted")) ? ((V)R.Arr(bt_2929, bt_2929)) : ((V)R.Arr(R.Mul(bt_2929, ((V)3)), R.Mul(bt_2929, ((V)3))))));
#line 1317 "platform"
R.CallN(__rrPath_276, V.Undef, c_2921, R.Add(x_2923, R.Div(bt_2929, ((V)2))), R.Add(y_2924, R.Div(bt_2929, ((V)2))), R.Sub(w_2925, bt_2929), R.Sub(h_2926, bt_2929), R.Call(__shrinkR_278, V.Undef, r_2927, R.Div(bt_2929, ((V)2)), R.Div(bt_2929, ((V)2)), R.Div(bt_2929, ((V)2)), R.Div(bt_2929, ((V)2))));
#line 1317 "platform"
R.CallM(c_2921, KG.k_stroke);
#line 1317 "platform"
R.CallM(c_2921, KG.k_restore);
#line 1317 "platform"
return V.Undef;
}
#line 1318 "platform"
ring_2937 = ((V)R.Fn("ring", 0, (V _ath4216) => {
#line 1318 "platform"
R.CallM(c_2921, KG.k_beginPath);
#line 1318 "platform"
if (R.T(R.CallM(r_2927, KG.k_some, ((V)R.Fn("", 1, (V _ath4217, V v_2943) => {
return V.Bool(R.Gt(v_2943, ((V)0)));
})))))
{
#line 1318 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2921, x_2923, y_2924, w_2925, h_2926, r_2927);
#line 1318 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2921, R.Add(x_2923, bl_2928), R.Add(y_2924, bt_2929), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(w_2925, bl_2928), br_2930)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(h_2926, bt_2929), bb_2931)), ir_2934);
}
else
{
#line 1318 "platform"
R.CallM(c_2921, KG.k_rect, x_2923, y_2924, w_2925, h_2926);
#line 1318 "platform"
R.CallM(c_2921, KG.k_rect, R.Add(x_2923, bl_2928), R.Add(y_2924, bt_2929), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(w_2925, bl_2928), br_2930)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(h_2926, bt_2929), bb_2931)));
}
return V.Undef;
}));
#line 1319 "platform"
inset3d_2938 = ((V)R.Fn("inset3d", 1, (V _ath4218, V s_2944) => {
V _t4219 = default, _t4220 = default, _t4221 = default;
return (R.T(_t4219 = (R.T(_t4220 = (R.T(_t4221 = V.Bool(R.SEq(s_2944, ((V)"inset")))) ? _t4221 : V.Bool(R.SEq(s_2944, ((V)"outset"))))) ? _t4220 : V.Bool(R.SEq(s_2944, ((V)"groove"))))) ? _t4219 : V.Bool(R.SEq(s_2944, ((V)"ridge"))));
}));
#line 1320 "platform"
if ((R.T(same_2935) && !R.T(R.Call(inset3d_2938, V.Undef, R.Get(sty_2933, KG.k_t)))))
{
#line 1320 "platform"
R.Set(c_2921, KG.k_fillStyle, R.Get(cols_2932, KG.k_t));
#line 1320 "platform"
R.Call(ring_2937, V.Undef);
#line 1320 "platform"
R.CallM(c_2921, KG.k_fill, ((V)"evenodd"));
#line 1320 "platform"
return V.Undef;
}
#line 1321 "platform"
cx_2939 = R.Add(x_2923, R.Div(w_2925, ((V)2)));
cy_2940 = R.Add(y_2924, R.Div(h_2926, ((V)2)));
#line 1322 "platform"
side_2941 = ((V)R.Fn("side", 5, (V _ath4222, V k_2945, V wd_2946, V poly_2947, V col_2948, V st_2949) => {
V _t4223 = default, _t4224 = default, _t4225 = default;
V cc_2950 = default;
#line 1322 "platform"
if (((R.Le(wd_2946, ((V)0)) || R.SEq(st_2949, ((V)"none"))) || R.SEq(st_2949, ((V)"hidden"))))
{
#line 1322 "platform"
return V.Undef;
}
#line 1322 "platform"
cc_2950 = col_2948;
#line 1322 "platform"
if (R.T(R.Call(inset3d_2938, V.Undef, st_2949)))
{
V p_2951 = default;
V dark_2952 = default;
V f_2953 = default;
#line 1322 "platform"
p_2951 = (R.T(_t4223 = R.Call(__parseColor_38, V.Undef, col_2948)) ? _t4223 : ((V)R.Arr(((V)0), ((V)0), ((V)0), ((V)1))));
#line 1322 "platform"
dark_2952 = V.Bool(R.SEq((R.T(_t4224 = V.Bool(R.SEq(k_2945, ((V)"t")))) ? _t4224 : V.Bool(R.SEq(k_2945, ((V)"l")))), (R.T(_t4225 = V.Bool(R.SEq(st_2949, ((V)"inset")))) ? _t4225 : V.Bool(R.SEq(st_2949, ((V)"groove"))))));
#line 1322 "platform"
f_2953 = (R.T(dark_2952) ? ((V)(0.6D)) : ((V)1));
#line 1322 "platform"
cc_2950 = R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(((V)"rgba("), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(R.GetI(p_2951, ((V)0)), f_2953))), ((V)",")), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(R.GetI(p_2951, ((V)1)), f_2953))), ((V)",")), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(R.GetI(p_2951, ((V)2)), f_2953))), ((V)",")), R.GetI(p_2951, ((V)3))), ((V)")"));
}
#line 1322 "platform"
R.CallM(c_2921, KG.k_save);
#line 1322 "platform"
R.Call(ring_2937, V.Undef);
#line 1322 "platform"
R.CallM(c_2921, KG.k_clip, ((V)"evenodd"));
#line 1322 "platform"
R.CallM(c_2921, KG.k_beginPath);
#line 1322 "platform"
R.CallM(c_2921, KG.k_moveTo, R.GetI(poly_2947, ((V)0)), R.GetI(poly_2947, ((V)1)));
#line 1322 "platform"
{
V i_2954 = default;
i_2954 = ((V)2);
for (; R.Lt(i_2954, R.Get(poly_2947, KG.k_length)); i_2954 = R.Add(i_2954, ((V)2)))
{
#line 1322 "platform"
R.CallM(c_2921, KG.k_lineTo, R.GetI(poly_2947, i_2954), R.GetI(poly_2947, R.Add(i_2954, ((V)1))));
}
}
#line 1322 "platform"
R.CallM(c_2921, KG.k_closePath);
#line 1322 "platform"
R.CallM(c_2921, KG.k_clip);
#line 1322 "platform"
R.Set(c_2921, KG.k_fillStyle, cc_2950);
#line 1322 "platform"
R.CallM(c_2921, KG.k_fillRect, x_2923, y_2924, w_2925, h_2926);
#line 1322 "platform"
R.CallM(c_2921, KG.k_restore);
return V.Undef;
}));
#line 1323 "platform"
R.Call(side_2941, V.Undef, ((V)"t"), bt_2929, ((V)R.Arr(x_2923, y_2924, R.Add(x_2923, w_2925), y_2924, R.Sub(R.Add(x_2923, w_2925), br_2930), R.Add(y_2924, bt_2929), R.Add(x_2923, bl_2928), R.Add(y_2924, bt_2929))), R.Get(cols_2932, KG.k_t), R.Get(sty_2933, KG.k_t));
#line 1324 "platform"
R.Call(side_2941, V.Undef, ((V)"r"), br_2930, ((V)R.Arr(R.Add(x_2923, w_2925), y_2924, R.Add(x_2923, w_2925), R.Add(y_2924, h_2926), R.Sub(R.Add(x_2923, w_2925), br_2930), R.Sub(R.Add(y_2924, h_2926), bb_2931), R.Sub(R.Add(x_2923, w_2925), br_2930), R.Add(y_2924, bt_2929))), R.Get(cols_2932, KG.k_r), R.Get(sty_2933, KG.k_r));
#line 1325 "platform"
R.Call(side_2941, V.Undef, ((V)"b"), bb_2931, ((V)R.Arr(x_2923, R.Add(y_2924, h_2926), R.Add(x_2923, w_2925), R.Add(y_2924, h_2926), R.Sub(R.Add(x_2923, w_2925), br_2930), R.Sub(R.Add(y_2924, h_2926), bb_2931), R.Add(x_2923, bl_2928), R.Sub(R.Add(y_2924, h_2926), bb_2931))), R.Get(cols_2932, KG.k_b), R.Get(sty_2933, KG.k_b));
#line 1326 "platform"
R.Call(side_2941, V.Undef, ((V)"l"), bl_2928, ((V)R.Arr(x_2923, y_2924, x_2923, R.Add(y_2924, h_2926), R.Add(x_2923, bl_2928), R.Sub(R.Add(y_2924, h_2926), bb_2931), R.Add(x_2923, bl_2928), R.Add(y_2924, bt_2929))), R.Get(cols_2932, KG.k_l), R.Get(sty_2933, KG.k_l));
return V.Undef;
}));
#line 1327 "platform"
__paintBox_298 = R.Ctor(R.Fn("__paintBox", 2, (V th4226, V c_2955, V e_2956) => {
V cs_2957 = default;
V b_2958 = default;
V x_2959 = default;
V y_2960 = default;
V w_2961 = default;
V h_2962 = default;
V r_2963 = default;
V dpr_2964 = default;
V shs_2965 = default;
V bgc_2966 = default;
V pc_2967 = default;
V bimg_2968 = default;
#line 1327 "platform"
cs_2957 = R.Get(e_2956, KG.k__cs);
b_2958 = R.Get(e_2956, KG.k__box);
#line 1327 "platform"
if ((!R.T(b_2958) || R.T(R.Get(b_2958, KG.k_inl))))
{
#line 1327 "platform"
return V.Undef;
}
#line 1327 "platform"
x_2959 = R.Get(b_2958, KG.k_bx);
y_2960 = R.Get(b_2958, KG.k_by);
w_2961 = R.Get(b_2958, KG.k_bw);
h_2962 = R.Get(b_2958, KG.k_bh);
#line 1327 "platform"
if (R.SEq(e_2956, __gameCanvasEl_258))
{
#line 1327 "platform"
__gameRect_284 = ((V)R.Arr(x_2959, y_2960, w_2961, h_2962));
#line 1327 "platform"
R.CallM(c_2955, KG.k_clearRect, x_2959, y_2960, w_2961, h_2962);
#line 1327 "platform"
R.CallN(__hitPush_309, V.Undef, c_2955, e_2956, x_2959, y_2960, w_2961, h_2962);
#line 1327 "platform"
return V.Undef;
}
#line 1328 "platform"
if (R.T(R.Call(__hidden_287, V.Undef, cs_2957)))
{
#line 1328 "platform"
if (R.SNe(R.Get(e_2956, KG.k__tag), ((V)"svg")))
{
#line 1328 "platform"
R.Call(__paintReplaced_301, V.Undef, c_2955, e_2956, V.True);
}
#line 1328 "platform"
return V.Undef;
}
#line 1329 "platform"
r_2963 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_2957).P(KG.k_bw, w_2961).P(KG.k_bh, h_2962)));
#line 1329 "platform"
dpr_2964 = __dprUI_261;
#line 1331 "platform"
shs_2965 = R.Call(__shadows_280, V.Undef, R.Get(cs_2957, KG.k413_box_u2dshadow));
#line 1332 "platform"
{
V i_2969 = default;
i_2969 = R.Sub(R.Get(shs_2965, KG.k_length), ((V)1));
for (; R.Ge(i_2969, ((V)0)); R.PostInc(ref i_2969, -1))
{
V s_2970 = default;
V sp_2971 = default;
#line 1332 "platform"
s_2970 = R.GetI(shs_2965, i_2969);
#line 1332 "platform"
if (R.T(R.Get(s_2970, KG.k_inset)))
{
#line 1332 "platform"
continue;
}
#line 1332 "platform"
R.CallM(c_2955, KG.k_save);
#line 1332 "platform"
R.CallM(c_2955, KG.k_beginPath);
#line 1332 "platform"
R.CallM(c_2955, KG.k_rect, ((V)(-100000)), ((V)(-100000)), R.Add(((V)200000), GL.c_innerWidth.Get()), R.Add(((V)200000), GL.c_innerHeight.Get()));
#line 1332 "platform"
if (R.T(R.CallM(r_2963, KG.k_some, ((V)R.Fn("", 1, (V _ath4227, V v_2972) => {
return V.Bool(R.Gt(v_2972, ((V)0)));
})))))
{
#line 1332 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2955, x_2959, y_2960, w_2961, h_2962, r_2963);
}
else
{
#line 1332 "platform"
R.CallM(c_2955, KG.k_rect, x_2959, y_2960, w_2961, h_2962);
}
#line 1332 "platform"
R.CallM(c_2955, KG.k_clip, ((V)"evenodd"));
#line 1333 "platform"
R.Set(c_2955, KG.k_shadowColor, R.Get(s_2970, KG.k_col));
#line 1333 "platform"
R.Set(c_2955, KG.k_shadowBlur, R.Mul(R.Get(s_2970, KG.k_blur), dpr_2964));
#line 1333 "platform"
R.Set(c_2955, KG.k_shadowOffsetX, R.Mul(R.Add(R.Get(s_2970, KG.k_ox), ((V)20000)), dpr_2964));
#line 1333 "platform"
R.Set(c_2955, KG.k_shadowOffsetY, R.Mul(R.Get(s_2970, KG.k_oy), dpr_2964));
#line 1333 "platform"
R.Set(c_2955, KG.k_fillStyle, ((V)"#000"));
#line 1333 "platform"
sp_2971 = R.Get(s_2970, KG.k_spread);
#line 1333 "platform"
R.CallN(__rrPath_276, V.Undef, c_2955, R.Sub(R.Sub(x_2959, sp_2971), ((V)20000)), R.Sub(y_2960, sp_2971), R.Add(w_2961, R.Mul(sp_2971, ((V)2))), R.Add(h_2962, R.Mul(sp_2971, ((V)2))), R.Call(__expandR_279, V.Undef, r_2963, sp_2971));
#line 1333 "platform"
R.CallM(c_2955, KG.k_fill);
#line 1333 "platform"
R.CallM(c_2955, KG.k_restore);
}
}
#line 1335 "platform"
bgc_2966 = R.Get(cs_2957, KG.k387_background_u2dc);
#line 1335 "platform"
pc_2967 = R.Call(__parseColor_38, V.Undef, bgc_2966);
#line 1336 "platform"
bimg_2968 = R.Get(cs_2957, KG.k388_background_u2di);
#line 1337 "platform"
if (((R.T(pc_2967) && R.Gt(R.GetI(pc_2967, ((V)3)), ((V)0))) || (R.T(bimg_2968) && R.SNe(bimg_2968, ((V)"none")))))
{
#line 1337 "platform"
R.CallM(c_2955, KG.k_save);
#line 1337 "platform"
R.CallN(__rrPath_276, V.Undef, c_2955, x_2959, y_2960, w_2961, h_2962, r_2963);
#line 1337 "platform"
R.CallM(c_2955, KG.k_clip);
#line 1337 "platform"
if ((R.T(pc_2967) && R.Gt(R.GetI(pc_2967, ((V)3)), ((V)0))))
{
#line 1337 "platform"
R.Set(c_2955, KG.k_fillStyle, bgc_2966);
#line 1337 "platform"
R.CallM(c_2955, KG.k_fillRect, x_2959, y_2960, w_2961, h_2962);
}
#line 1337 "platform"
if ((R.T(bimg_2968) && R.SNe(bimg_2968, ((V)"none"))))
{
#line 1337 "platform"
{
foreach (V _it4228 in R.Iter(R.CallM(R.Call(__splitTop_148, V.Undef, bimg_2968, ((V)",")), KG.k_reverse)))
{
V img_2973 = default;
img_2973 = _it4228;
{
#line 1337 "platform"
if ((R.SNe(img_2973, ((V)"none")) && R.Ge(R.CallM(img_2973, KG.k_indexOf, ((V)"gradient")), ((V)0))))
{
#line 1337 "platform"
R.CallN(__paintGradient_282, V.Undef, c_2955, img_2973, x_2959, y_2960, w_2961, h_2962);
}
}
}
}
}
#line 1337 "platform"
R.CallM(c_2955, KG.k_restore);
}
#line 1339 "platform"
{
V i_2974 = default;
i_2974 = R.Sub(R.Get(shs_2965, KG.k_length), ((V)1));
for (; R.Ge(i_2974, ((V)0)); R.PostInc(ref i_2974, -1))
{
V s_2975 = default;
V px_2976 = default;
V py_2977 = default;
V pw_2978 = default;
V ph_2979 = default;
V ir_2980 = default;
#line 1339 "platform"
s_2975 = R.GetI(shs_2965, i_2974);
#line 1339 "platform"
if (!R.T(R.Get(s_2975, KG.k_inset)))
{
#line 1339 "platform"
continue;
}
#line 1339 "platform"
px_2976 = R.Add(x_2959, R.Get(b_2958, KG.k_blw));
py_2977 = R.Add(y_2960, R.Get(b_2958, KG.k_btw));
pw_2978 = R.Get(b_2958, KG.k_pw);
ph_2979 = R.Get(b_2958, KG.k_ph);
#line 1339 "platform"
ir_2980 = R.Call(__shrinkR_278, V.Undef, r_2963, R.Get(b_2958, KG.k_btw), R.Get(b_2958, KG.k_brw), R.Get(b_2958, KG.k_bbw), R.Get(b_2958, KG.k_blw));
#line 1339 "platform"
R.CallM(c_2955, KG.k_save);
#line 1339 "platform"
R.CallN(__rrPath_276, V.Undef, c_2955, px_2976, py_2977, pw_2978, ph_2979, ir_2980);
#line 1339 "platform"
R.CallM(c_2955, KG.k_clip);
#line 1339 "platform"
R.Set(c_2955, KG.k_shadowColor, R.Get(s_2975, KG.k_col));
#line 1339 "platform"
R.Set(c_2955, KG.k_shadowBlur, R.Mul(R.Get(s_2975, KG.k_blur), dpr_2964));
#line 1339 "platform"
R.Set(c_2955, KG.k_shadowOffsetX, R.Mul(R.Add(R.Get(s_2975, KG.k_ox), ((V)20000)), dpr_2964));
#line 1339 "platform"
R.Set(c_2955, KG.k_shadowOffsetY, R.Mul(R.Get(s_2975, KG.k_oy), dpr_2964));
#line 1339 "platform"
R.Set(c_2955, KG.k_fillStyle, ((V)"#000"));
#line 1339 "platform"
R.CallM(c_2955, KG.k_beginPath);
#line 1339 "platform"
R.CallM(c_2955, KG.k_rect, R.Sub(R.Sub(px_2976, ((V)1000)), ((V)20000)), R.Sub(py_2977, ((V)1000)), R.Add(pw_2978, ((V)2000)), R.Add(ph_2979, ((V)2000)));
#line 1339 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2955, R.Sub(R.Add(px_2976, R.Get(s_2975, KG.k_spread)), ((V)20000)), R.Add(py_2977, R.Get(s_2975, KG.k_spread)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(pw_2978, R.Mul(R.Get(s_2975, KG.k_spread), ((V)2)))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(ph_2979, R.Mul(R.Get(s_2975, KG.k_spread), ((V)2)))), R.Call(__shrinkR_278, V.Undef, ir_2980, R.Get(s_2975, KG.k_spread), R.Get(s_2975, KG.k_spread), R.Get(s_2975, KG.k_spread), R.Get(s_2975, KG.k_spread)));
#line 1339 "platform"
R.CallM(c_2955, KG.k_fill, ((V)"evenodd"));
#line 1339 "platform"
R.CallM(c_2955, KG.k_restore);
}
}
#line 1340 "platform"
if ((((R.T(R.Get(b_2958, KG.k_btw)) || R.T(R.Get(b_2958, KG.k_brw))) || R.T(R.Get(b_2958, KG.k_bbw))) || R.T(R.Get(b_2958, KG.k_blw))))
{
#line 1340 "platform"
R.CallN(__paintBorders_297, V.Undef, c_2955, cs_2957, x_2959, y_2960, w_2961, h_2962, r_2963, R.Get(b_2958, KG.k_blw), R.Get(b_2958, KG.k_btw), R.Get(b_2958, KG.k_brw), R.Get(b_2958, KG.k_bbw));
}
#line 1341 "platform"
if (((R.T(R.Get(cs_2957, KG.k_outline)) && R.SNe(R.Get(cs_2957, KG.k_outline), ((V)"none"))) && !R.T(R.CallM(((V)R.Re("^0", "")), KG.k_test, R.Get(cs_2957, KG.k_outline)))))
{
V p_2981 = default;
V ow_2982 = default;
#line 1341 "platform"
p_2981 = R.Call(__parseBorder_154, V.Undef, R.Get(cs_2957, KG.k_outline));
#line 1341 "platform"
ow_2982 = R.Call(__px_195, V.Undef, R.GetI(p_2981, ((V)0)), ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_2957, KG.k___fs))));
#line 1341 "platform"
if ((R.Gt(ow_2982, ((V)0)) && R.SNe(R.GetI(p_2981, ((V)1)), ((V)"none"))))
{
#line 1341 "platform"
R.CallM(c_2955, KG.k_save);
#line 1341 "platform"
R.Set(c_2955, KG.k_strokeStyle, (R.SEq(R.GetI(p_2981, ((V)2)), ((V)"currentcolor")) ? R.Get(cs_2957, KG.k_color) : R.GetI(p_2981, ((V)2))));
#line 1341 "platform"
R.Set(c_2955, KG.k_lineWidth, ow_2982);
#line 1341 "platform"
R.CallN(__rrPath_276, V.Undef, c_2955, R.Sub(x_2959, R.Div(ow_2982, ((V)2))), R.Sub(y_2960, R.Div(ow_2982, ((V)2))), R.Add(w_2961, ow_2982), R.Add(h_2962, ow_2982), R.Call(__expandR_279, V.Undef, r_2963, R.Div(ow_2982, ((V)2))));
#line 1341 "platform"
R.CallM(c_2955, KG.k_stroke);
#line 1341 "platform"
R.CallM(c_2955, KG.k_restore);
}
}
#line 1342 "platform"
R.Call(__paintReplaced_301, V.Undef, c_2955, e_2956, V.False);
#line 1343 "platform"
if (R.SEq(R.Get(cs_2957, KG.k_display), ((V)"list-item")))
{
#line 1343 "platform"
R.Call(__paintMarker_300, V.Undef, c_2955, e_2956, cs_2957, b_2958);
}
#line 1344 "platform"
R.CallN(__hitPush_309, V.Undef, c_2955, e_2956, x_2959, y_2960, w_2961, h_2962);
return V.Undef;
}));
#line 1345 "platform"
__firstLine_299 = R.Ctor(R.Fn("__firstLine", 1, (V th4229, V b_2983) => {
#line 1345 "platform"
if ((R.T(R.Get(b_2983, KG.k_lines)) && R.T(R.Get(R.Get(b_2983, KG.k_lines), KG.k_length))))
{
#line 1345 "platform"
return R.GetI(R.Get(b_2983, KG.k_lines), ((V)0));
}
#line 1345 "platform"
if (R.T(R.Get(b_2983, KG.k_anonLines)))
{
#line 1345 "platform"
{
foreach (V _it4230 in R.Iter(R.Get(b_2983, KG.k_anonLines)))
{
V L_2984 = default;
L_2984 = _it4230;
{
#line 1345 "platform"
if ((R.T(L_2984) && R.T(R.Get(L_2984, KG.k_length))))
{
#line 1345 "platform"
return R.GetI(L_2984, ((V)0));
}
}
}
}
}
#line 1345 "platform"
return V.Null;
return V.Undef;
}));
#line 1346 "platform"
__paintMarker_300 = R.Ctor(R.Fn("__paintMarker", 4, (V th4231, V c_2985, V e_2986, V cs_2987, V b_2988) => {
V _t4232 = default;
V t_2989 = default;
V m_2990 = default;
V f_2991 = default;
V fm_2992 = default;
V ln_2993 = default;
V base_2994 = default;
V cx_2995 = default;
#line 1346 "platform"
t_2989 = (R.T(_t4232 = R.Get(cs_2987, KG.k415_list_u2dstyle_u2dt)) ? _t4232 : ((V)"disc"));
#line 1346 "platform"
if ((R.SEq(t_2989, ((V)"none")) || R.SEq(R.Get(cs_2987, KG.k416_list_u2dstyle_u2dp), ((V)"inside"))))
{
#line 1346 "platform"
return V.Undef;
}
#line 1346 "platform"
m_2990 = V.Undef;
#line 1347 "platform"
if (R.SEq(t_2989, ((V)"disc")))
{
#line 1347 "platform"
m_2990 = ((V)"• ");
}
else
{
#line 1347 "platform"
if (R.SEq(t_2989, ((V)"circle")))
{
#line 1347 "platform"
m_2990 = ((V)"◦ ");
}
else
{
#line 1347 "platform"
if (R.SEq(t_2989, ((V)"square")))
{
#line 1347 "platform"
m_2990 = ((V)"▪ ");
}
else
{
#line 1347 "platform"
if (R.SEq(t_2989, ((V)"decimal")))
{
V n_2996 = default;
V p_2997 = default;
#line 1347 "platform"
n_2996 = ((V)1);
#line 1347 "platform"
p_2997 = R.Get(e_2986, KG.k_previousElementSibling);
#line 1347 "platform"
while (R.T(p_2997))
{
#line 1347 "platform"
if (R.SEq(R.Get(p_2997, KG.k__tag), ((V)"li")))
{
#line 1347 "platform"
R.PostInc(ref n_2996, 1);
}
#line 1347 "platform"
p_2997 = R.Get(p_2997, KG.k_previousElementSibling);
}
#line 1347 "platform"
m_2990 = R.Add(n_2996, ((V)". "));
}
else
{
#line 1347 "platform"
m_2990 = ((V)"• ");
}
}
}
}
#line 1348 "platform"
f_2991 = R.Call(__fontOf_196, V.Undef, cs_2987);
#line 1348 "platform"
fm_2992 = R.Call(__fontMetrics_198, V.Undef, f_2991);
#line 1348 "platform"
ln_2993 = R.Call(__firstLine_299, V.Undef, b_2988);
#line 1348 "platform"
base_2994 = ((R.T(ln_2993) && !(R.Get(ln_2993, KG.k_bo)).IsUndef) ? R.Add(R.Get(ln_2993, KG.k_y), R.Get(ln_2993, KG.k_bo)) : V.Null);
#line 1349 "platform"
if ((base_2994).IsNullish)
{
V k_2998 = default;
#line 1349 "platform"
k_2998 = R.Get(e_2986, KG.k_firstElementChild);
#line 1349 "platform"
while (((R.T(k_2998) && R.T(R.Get(k_2998, KG.k__box))) && (base_2994).IsNullish))
{
V l2_2999 = default;
#line 1349 "platform"
l2_2999 = R.Call(__firstLine_299, V.Undef, R.Get(k_2998, KG.k__box));
#line 1349 "platform"
if ((R.T(l2_2999) && !(R.Get(l2_2999, KG.k_bo)).IsUndef))
{
#line 1349 "platform"
base_2994 = R.Add(R.Get(l2_2999, KG.k_y), R.Get(l2_2999, KG.k_bo));
}
#line 1349 "platform"
k_2998 = R.Get(k_2998, KG.k_firstElementChild);
}
}
#line 1350 "platform"
if ((base_2994).IsNullish)
{
#line 1350 "platform"
base_2994 = R.Add(R.Add(R.Add(R.Get(b_2988, KG.k_by), R.Get(b_2988, KG.k_btw)), R.Get(b_2988, KG.k_pt)), R.Get(fm_2992, KG.k_asc));
}
#line 1351 "platform"
cx_2995 = R.Add(R.Add(R.Get(b_2988, KG.k_bx), R.Get(b_2988, KG.k_blw)), R.Get(b_2988, KG.k_pl));
#line 1351 "platform"
R.CallM(c_2985, KG.k_save);
#line 1351 "platform"
R.Set(c_2985, KG.k_font, f_2991);
#line 1351 "platform"
R.Set(c_2985, KG.k_fillStyle, R.Get(cs_2987, KG.k_color));
#line 1351 "platform"
R.Set(c_2985, KG.k_textAlign, ((V)"right"));
#line 1351 "platform"
R.Set(c_2985, KG.k_textBaseline, ((V)"alphabetic"));
#line 1351 "platform"
R.CallM(c_2985, KG.k_fillText, m_2990, cx_2995, base_2994);
#line 1351 "platform"
R.CallM(c_2985, KG.k_restore);
return V.Undef;
}));
#line 1352 "platform"
__paintReplaced_301 = R.Ctor(R.Fn("__paintReplaced", 3, (V th4233, V c_3000, V e_3001, V hidden_3002) => {
V _t4235 = default;
V b_3003 = default;
V cs_3004 = default;
V t_3005 = default;
V cx_3006 = default;
V cy_3007 = default;
V cw_3008 = default;
V ch_3009 = default;
#line 1352 "platform"
if (R.T(hidden_3002))
{
#line 1352 "platform"
return V.Undef;
}
#line 1352 "platform"
b_3003 = R.Get(e_3001, KG.k__box);
cs_3004 = R.Get(e_3001, KG.k__cs);
#line 1352 "platform"
t_3005 = R.Get(e_3001, KG.k__tag);
#line 1352 "platform"
cx_3006 = R.Add(R.Add(R.Get(b_3003, KG.k_bx), R.Get(b_3003, KG.k_blw)), R.Get(b_3003, KG.k_pl));
cy_3007 = R.Add(R.Add(R.Get(b_3003, KG.k_by), R.Get(b_3003, KG.k_btw)), R.Get(b_3003, KG.k_pt));
cw_3008 = R.Sub(R.Sub(R.Sub(R.Sub(R.Get(b_3003, KG.k_bw), R.Get(b_3003, KG.k_blw)), R.Get(b_3003, KG.k_brw)), R.Get(b_3003, KG.k_pl)), R.Get(b_3003, KG.k_pr));
ch_3009 = R.Sub(R.Sub(R.Sub(R.Sub(R.Get(b_3003, KG.k_bh), R.Get(b_3003, KG.k_btw)), R.Get(b_3003, KG.k_bbw)), R.Get(b_3003, KG.k_pt)), R.Get(b_3003, KG.k_pb));
#line 1353 "platform"
if (R.SEq(t_3005, ((V)"canvas")))
{
V dx_3010 = default;
V dy_3011 = default;
V dw_3012 = default;
V dh_3013 = default;
V sx_3014 = default;
V sy_3015 = default;
V sw_3016 = default;
V sh_3017 = default;
V of_3018 = default;
V r_3019 = default;
V ir_3020 = default;
V rounded_3021 = default;
V pix_3022 = default;
#line 1353 "platform"
if ((((!R.T(R.Get(e_3001, KG.k_width)) || !R.T(R.Get(e_3001, KG.k_height))) || R.Le(cw_3008, ((V)0))) || R.Le(ch_3009, ((V)0))))
{
#line 1353 "platform"
return V.Undef;
}
#line 1353 "platform"
dx_3010 = cx_3006;
dy_3011 = cy_3007;
dw_3012 = cw_3008;
dh_3013 = ch_3009;
sx_3014 = ((V)0);
sy_3015 = ((V)0);
sw_3016 = R.Get(e_3001, KG.k_width);
sh_3017 = R.Get(e_3001, KG.k_height);
#line 1353 "platform"
of_3018 = R.Get(cs_3004, KG.k418_object_u2dfit);
#line 1353 "platform"
if ((R.SEq(of_3018, ((V)"cover")) || R.SEq(of_3018, ((V)"contain"))))
{
V ar_3023 = default;
V br_3024 = default;
#line 1353 "platform"
ar_3023 = R.Div(sw_3016, sh_3017);
br_3024 = R.Div(cw_3008, ch_3009);
#line 1353 "platform"
if (R.SEq(V.Bool(R.SEq(of_3018, ((V)"cover"))), V.Bool(R.Gt(ar_3023, br_3024))))
{
#line 1353 "platform"
if (R.SEq(of_3018, ((V)"cover")))
{
V nw_3025 = default;
#line 1353 "platform"
nw_3025 = R.Mul(sh_3017, br_3024);
#line 1353 "platform"
sx_3014 = R.Div(R.Sub(sw_3016, nw_3025), ((V)2));
#line 1353 "platform"
sw_3016 = nw_3025;
}
else
{
V nh_3026 = default;
#line 1353 "platform"
nh_3026 = R.Div(cw_3008, ar_3023);
#line 1353 "platform"
dy_3011 = R.Add(cy_3007, R.Div(R.Sub(ch_3009, nh_3026), ((V)2)));
#line 1353 "platform"
dh_3013 = nh_3026;
}
}
else
{
#line 1353 "platform"
if (R.SEq(of_3018, ((V)"cover")))
{
V nh_3027 = default;
#line 1353 "platform"
nh_3027 = R.Div(sw_3016, br_3024);
#line 1353 "platform"
sy_3015 = R.Div(R.Sub(sh_3017, nh_3027), ((V)2));
#line 1353 "platform"
sh_3017 = nh_3027;
}
else
{
V nw_3028 = default;
#line 1353 "platform"
nw_3028 = R.Mul(ch_3009, ar_3023);
#line 1353 "platform"
dx_3010 = R.Add(cx_3006, R.Div(R.Sub(cw_3008, nw_3028), ((V)2)));
#line 1353 "platform"
dw_3012 = nw_3028;
}
}
}
#line 1354 "platform"
r_3019 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_3004).P(KG.k_bw, R.Get(b_3003, KG.k_bw)).P(KG.k_bh, R.Get(b_3003, KG.k_bh))));
#line 1354 "platform"
ir_3020 = R.Call(__shrinkR_278, V.Undef, r_3019, R.Add(R.Get(b_3003, KG.k_btw), R.Get(b_3003, KG.k_pt)), R.Add(R.Get(b_3003, KG.k_brw), R.Get(b_3003, KG.k_pr)), R.Add(R.Get(b_3003, KG.k_bbw), R.Get(b_3003, KG.k_pb)), R.Add(R.Get(b_3003, KG.k_blw), R.Get(b_3003, KG.k_pl)));
#line 1354 "platform"
rounded_3021 = R.CallM(ir_3020, KG.k_some, ((V)R.Fn("", 1, (V _ath4234, V v_3029) => {
return V.Bool(R.Gt(v_3029, ((V)0)));
})));
#line 1354 "platform"
if (R.T(rounded_3021))
{
#line 1354 "platform"
R.CallM(c_3000, KG.k_save);
#line 1354 "platform"
R.CallN(__rrPath_276, V.Undef, c_3000, cx_3006, cy_3007, cw_3008, ch_3009, ir_3020);
#line 1354 "platform"
R.CallM(c_3000, KG.k_clip);
}
#line 1354 "platform"
pix_3022 = (R.T(_t4235 = V.Bool(R.SEq(R.Get(cs_3004, KG.k419_image_u2drender), ((V)"pixelated")))) ? _t4235 : V.Bool(R.SEq(R.Get(cs_3004, KG.k419_image_u2drender), ((V)"crisp-edges"))));
#line 1354 "platform"
if (R.T(pix_3022))
{
#line 1354 "platform"
R.Set(c_3000, KG.k_imageSmoothingEnabled, V.False);
}
#line 1354 "platform"
R.CallMN(c_3000, KG.k_drawImage, e_3001, sx_3014, sy_3015, sw_3016, sh_3017, dx_3010, dy_3011, dw_3012, dh_3013);
#line 1354 "platform"
if (R.T(pix_3022))
{
#line 1354 "platform"
R.Set(c_3000, KG.k_imageSmoothingEnabled, V.True);
}
#line 1354 "platform"
if (R.T(rounded_3021))
{
#line 1354 "platform"
R.CallM(c_3000, KG.k_restore);
}
#line 1354 "platform"
return V.Undef;
}
#line 1355 "platform"
if (R.SEq(t_3005, ((V)"svg")))
{
#line 1355 "platform"
R.CallN(__paintSvg_303, V.Undef, c_3000, e_3001, cx_3006, cy_3007, cw_3008, ch_3009);
#line 1355 "platform"
return V.Undef;
}
#line 1356 "platform"
if (R.SEq(t_3005, ((V)"input")))
{
#line 1356 "platform"
R.CallN(__paintInput_307, V.Undef, c_3000, e_3001, cx_3006, cy_3007, cw_3008, ch_3009);
#line 1356 "platform"
return V.Undef;
}
#line 1357 "platform"
if (R.SEq(t_3005, ((V)"select")))
{
#line 1357 "platform"
R.CallN(__paintSelect_308, V.Undef, c_3000, e_3001, cx_3006, cy_3007, cw_3008, ch_3009);
#line 1357 "platform"
return V.Undef;
}
#line 1358 "platform"
if (R.SEq(t_3005, ((V)"textarea")))
{
#line 1358 "platform"
R.CallM(c_3000, KG.k_save);
#line 1358 "platform"
R.CallM(c_3000, KG.k_beginPath);
#line 1358 "platform"
R.CallM(c_3000, KG.k_rect, cx_3006, cy_3007, cw_3008, ch_3009);
#line 1358 "platform"
R.CallM(c_3000, KG.k_clip);
#line 1358 "platform"
R.Set(c_3000, KG.k_font, R.Call(__fontOf_196, V.Undef, cs_3004));
#line 1358 "platform"
R.Set(c_3000, KG.k_fillStyle, R.Get(cs_3004, KG.k_color));
#line 1358 "platform"
R.Set(c_3000, KG.k_textBaseline, ((V)"top"));
#line 1358 "platform"
R.CallM(c_3000, KG.k_fillText, R.Get(e_3001, KG.k_value), cx_3006, cy_3007);
#line 1358 "platform"
R.CallM(c_3000, KG.k_restore);
}
return V.Undef;
}));
#line 1359 "platform"
__applyTransform_302 = R.Ctor(R.Fn("__applyTransform", 3, (V th4236, V c_3030, V tf_3031, V b_3032) => {
V _t4241 = default;
#line 1359 "platform"
{
foreach (V _it4237 in R.Iter(R.Call(__parseFns_272, V.Undef, tf_3031)))
{
V f_3033 = default;
f_3033 = _it4237;
{
V n_3034 = default;
V a_3035 = default;
V L_3036 = default;
V ang_3037 = default;
#line 1359 "platform"
n_3034 = R.CallM(R.Get(f_3033, KG.k_n), KG.k_toLowerCase);
a_3035 = R.Get(f_3033, KG.k_a);
#line 1359 "platform"
L_3036 = ((V)R.Fn("L", 2, (V _ath4238, V v_3038, V d_3039) => {
V _t4239 = default;
return (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, v_3038)) ? R.Mul(R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, v_3038), ((V)100)), d_3039) : (R.T(_t4239 = R.Call(GL.c_parseFloat.Get(), V.Undef, v_3038)) ? _t4239 : ((V)0)));
}));
#line 1359 "platform"
ang_3037 = ((V)R.Fn("ang", 1, (V _ath4240, V v_3040) => {
V x_3041 = default;
#line 1359 "platform"
x_3041 = R.Call(GL.c_parseFloat.Get(), V.Undef, v_3040);
#line 1359 "platform"
return (R.T(R.CallM(((V)R.Re("rad$", "")), KG.k_test, v_3040)) ? x_3041 : (R.T(R.CallM(((V)R.Re("turn$", "")), KG.k_test, v_3040)) ? R.Mul(R.Mul(x_3041, ((V)2)), R.Get(GL.c_Math.Get(), KG.k_PI)) : (R.T(R.CallM(((V)R.Re("grad$", "")), KG.k_test, v_3040)) ? R.Div(R.Mul(x_3041, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)200)) : R.Div(R.Mul(x_3041, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180)))));
return V.Undef;
}));
#line 1360 "platform"
if (R.SEq(n_3034, ((V)"translate")))
{
#line 1360 "platform"
R.CallM(c_3030, KG.k_translate, R.Call(L_3036, V.Undef, R.GetI(a_3035, ((V)0)), R.Get(b_3032, KG.k_bw)), R.Call(L_3036, V.Undef, (R.T(_t4241 = R.GetI(a_3035, ((V)1))) ? _t4241 : ((V)"0")), R.Get(b_3032, KG.k_bh)));
}
else
{
#line 1360 "platform"
if (R.SEq(n_3034, ((V)"translatex")))
{
#line 1360 "platform"
R.CallM(c_3030, KG.k_translate, R.Call(L_3036, V.Undef, R.GetI(a_3035, ((V)0)), R.Get(b_3032, KG.k_bw)), ((V)0));
}
else
{
#line 1360 "platform"
if (R.SEq(n_3034, ((V)"translatey")))
{
#line 1360 "platform"
R.CallM(c_3030, KG.k_translate, ((V)0), R.Call(L_3036, V.Undef, R.GetI(a_3035, ((V)0)), R.Get(b_3032, KG.k_bh)));
}
else
{
#line 1360 "platform"
if (R.SEq(n_3034, ((V)"scale")))
{
V sx_3042 = default;
#line 1360 "platform"
sx_3042 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(a_3035, ((V)0)));
#line 1360 "platform"
R.CallM(c_3030, KG.k_scale, sx_3042, (!(R.GetI(a_3035, ((V)1))).IsUndef ? R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(a_3035, ((V)1))) : sx_3042));
}
else
{
#line 1360 "platform"
if (R.SEq(n_3034, ((V)"scalex")))
{
#line 1360 "platform"
R.CallM(c_3030, KG.k_scale, R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(a_3035, ((V)0))), ((V)1));
}
else
{
#line 1360 "platform"
if (R.SEq(n_3034, ((V)"scaley")))
{
#line 1360 "platform"
R.CallM(c_3030, KG.k_scale, ((V)1), R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(a_3035, ((V)0))));
}
else
{
#line 1360 "platform"
if ((R.SEq(n_3034, ((V)"rotate")) || R.SEq(n_3034, ((V)"rotatez"))))
{
#line 1360 "platform"
R.CallM(c_3030, KG.k_rotate, R.Call(ang_3037, V.Undef, R.GetI(a_3035, ((V)0))));
}
else
{
#line 1360 "platform"
if (R.SEq(n_3034, ((V)"skewx")))
{
#line 1360 "platform"
R.CallMN(c_3030, KG.k_transform, ((V)1), ((V)0), R.CallM(GL.c_Math.Get(), KG.k_tan, R.Call(ang_3037, V.Undef, R.GetI(a_3035, ((V)0)))), ((V)1), ((V)0), ((V)0));
}
else
{
#line 1360 "platform"
if (R.SEq(n_3034, ((V)"skewy")))
{
#line 1360 "platform"
R.CallMN(c_3030, KG.k_transform, ((V)1), R.CallM(GL.c_Math.Get(), KG.k_tan, R.Call(ang_3037, V.Undef, R.GetI(a_3035, ((V)0)))), ((V)0), ((V)1), ((V)0), ((V)0));
}
else
{
#line 1360 "platform"
if (R.SEq(n_3034, ((V)"matrix")))
{
V m_3043 = default;
#line 1360 "platform"
m_3043 = R.CallM(a_3035, KG.k_map, GL.c_Number.Get());
#line 1360 "platform"
R.CallMN(c_3030, KG.k_transform, R.GetI(m_3043, ((V)0)), R.GetI(m_3043, ((V)1)), R.GetI(m_3043, ((V)2)), R.GetI(m_3043, ((V)3)), R.GetI(m_3043, ((V)4)), R.GetI(m_3043, ((V)5)));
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
#line 1362 "platform"
__paintSvg_303 = R.Ctor(R.Fn("__paintSvg", 6, (V th4242, V c_3044, V e_3045, V x_3046, V y_3047, V w_3048, V h_3049) => {
V _t4243 = default, _t4244 = default, _t4245 = default, _t4246 = default, _t4247 = default, _t4248 = default;
V vb_3050 = default;
V st_3051 = default;
#line 1362 "platform"
if ((R.Le(w_3048, ((V)0)) || R.Le(h_3049, ((V)0))))
{
#line 1362 "platform"
return V.Undef;
}
#line 1362 "platform"
vb_3050 = R.CallM(R.CallM((R.T(_t4243 = R.CallM(e_3045, KG.k_getAttribute, ((V)"viewbox"))) ? _t4243 : ((V)"")), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_map, GL.c_Number.Get());
#line 1362 "platform"
R.CallM(c_3044, KG.k_save);
#line 1362 "platform"
R.CallM(c_3044, KG.k_beginPath);
#line 1362 "platform"
R.CallM(c_3044, KG.k_rect, x_3046, y_3047, w_3048, h_3049);
#line 1362 "platform"
R.CallM(c_3044, KG.k_clip);
#line 1362 "platform"
R.CallM(c_3044, KG.k_translate, x_3046, y_3047);
#line 1362 "platform"
if (((R.SEq(R.Get(vb_3050, KG.k_length), ((V)4)) && R.Gt(R.GetI(vb_3050, ((V)2)), ((V)0))) && R.Gt(R.GetI(vb_3050, ((V)3)), ((V)0))))
{
V s_3052 = default;
#line 1362 "platform"
s_3052 = R.CallM(GL.c_Math.Get(), KG.k_min, R.Div(w_3048, R.GetI(vb_3050, ((V)2))), R.Div(h_3049, R.GetI(vb_3050, ((V)3))));
#line 1362 "platform"
R.CallM(c_3044, KG.k_translate, R.Div(R.Sub(w_3048, R.Mul(R.GetI(vb_3050, ((V)2)), s_3052)), ((V)2)), R.Div(R.Sub(h_3049, R.Mul(R.GetI(vb_3050, ((V)3)), s_3052)), ((V)2)));
#line 1362 "platform"
R.CallM(c_3044, KG.k_scale, s_3052, s_3052);
#line 1362 "platform"
R.CallM(c_3044, KG.k_translate, R.Neg(R.GetI(vb_3050, ((V)0))), R.Neg(R.GetI(vb_3050, ((V)1))));
}
#line 1363 "platform"
st_3051 = ((V)JsObject.New().P(KG.k_fill, (R.T(_t4244 = R.CallM(e_3045, KG.k_getAttribute, ((V)"fill"))) ? _t4244 : (((R.T(R.Get(e_3045, KG.k__cs)) && R.T(R.Get(R.Get(e_3045, KG.k__cs), KG.k_fill))) && R.SNe(R.Get(R.Get(e_3045, KG.k__cs), KG.k_fill), ((V)"black"))) ? R.Get(R.Get(e_3045, KG.k__cs), KG.k_fill) : ((V)"black")))).P(KG.k_stroke, (R.T(_t4245 = R.CallM(e_3045, KG.k_getAttribute, ((V)"stroke"))) ? _t4245 : ((V)"none"))).P(KG.k_sw, R.Call(GL.c_parseFloat.Get(), V.Undef, (R.T(_t4246 = R.CallM(e_3045, KG.k_getAttribute, ((V)"stroke-width"))) ? _t4246 : ((V)"1")))).P(KG.k_cap, (R.T(_t4247 = R.CallM(e_3045, KG.k_getAttribute, ((V)"stroke-linecap"))) ? _t4247 : ((V)"butt"))).P(KG.k_join, (R.T(_t4248 = R.CallM(e_3045, KG.k_getAttribute, ((V)"stroke-linejoin"))) ? _t4248 : ((V)"miter"))).P(KG.k_op, ((V)1)).P(KG.k_fop, ((V)1)).P(KG.k_sop, ((V)1)).P(KG.k_dash, V.Null).P(KG.k_color, (R.T(R.Get(e_3045, KG.k__cs)) ? R.Get(R.Get(e_3045, KG.k__cs), KG.k_color) : ((V)"#000"))));
#line 1364 "platform"
R.Call(__svgChildren_304, V.Undef, c_3044, e_3045, st_3051);
#line 1364 "platform"
R.CallM(c_3044, KG.k_restore);
return V.Undef;
}));
#line 1365 "platform"
__svgChildren_304 = R.Ctor(R.Fn("__svgChildren", 3, (V th4249, V c_3053, V e_3054, V pst_3055) => {
V _t4255 = default, _t4256 = default, _t4257 = default;
#line 1365 "platform"
{
foreach (V _it4250 in R.Iter(R.Get(e_3054, KG.k_childNodes)))
{
V n_3056 = default;
n_3056 = _it4250;
{
V g_3057 = default;
V st_3058 = default;
V tag_3059 = default;
V tr_3060 = default;
V p_3061 = default;
V N_3062 = default;
#line 1365 "platform"
if (R.SNe(R.Get(n_3056, KG.k_nodeType), ((V)1)))
{
#line 1365 "platform"
continue;
}
#line 1365 "platform"
g_3057 = ((V)R.Fn("g", 1, (V _ath4251, V k_3063) => {
return R.CallM(n_3056, KG.k_getAttribute, k_3063);
}));
#line 1365 "platform"
st_3058 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), pst_3055);
#line 1365 "platform"
if (!(R.Call(g_3057, V.Undef, ((V)"fill"))).IsNull)
{
#line 1365 "platform"
R.Set(st_3058, KG.k_fill, R.Call(g_3057, V.Undef, ((V)"fill")));
}
#line 1365 "platform"
if (!(R.Call(g_3057, V.Undef, ((V)"stroke"))).IsNull)
{
#line 1365 "platform"
R.Set(st_3058, KG.k_stroke, R.Call(g_3057, V.Undef, ((V)"stroke")));
}
#line 1365 "platform"
if (!(R.Call(g_3057, V.Undef, ((V)"stroke-width"))).IsNull)
{
#line 1365 "platform"
R.Set(st_3058, KG.k_sw, R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(g_3057, V.Undef, ((V)"stroke-width"))));
}
#line 1365 "platform"
if (!(R.Call(g_3057, V.Undef, ((V)"stroke-linecap"))).IsNull)
{
#line 1365 "platform"
R.Set(st_3058, KG.k_cap, R.Call(g_3057, V.Undef, ((V)"stroke-linecap")));
}
#line 1365 "platform"
if (!(R.Call(g_3057, V.Undef, ((V)"stroke-linejoin"))).IsNull)
{
#line 1365 "platform"
R.Set(st_3058, KG.k_join, R.Call(g_3057, V.Undef, ((V)"stroke-linejoin")));
}
#line 1365 "platform"
if (!(R.Call(g_3057, V.Undef, ((V)"opacity"))).IsNull)
{
#line 1365 "platform"
R.Set(st_3058, KG.k_op, R.Mul(R.Get(pst_3055, KG.k_op), R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(g_3057, V.Undef, ((V)"opacity")))));
}
#line 1365 "platform"
if (!(R.Call(g_3057, V.Undef, ((V)"fill-opacity"))).IsNull)
{
#line 1365 "platform"
R.Set(st_3058, KG.k_fop, R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(g_3057, V.Undef, ((V)"fill-opacity"))));
}
#line 1365 "platform"
if (!(R.Call(g_3057, V.Undef, ((V)"stroke-opacity"))).IsNull)
{
#line 1365 "platform"
R.Set(st_3058, KG.k_sop, R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(g_3057, V.Undef, ((V)"stroke-opacity"))));
}
#line 1365 "platform"
if (!(R.Call(g_3057, V.Undef, ((V)"stroke-dasharray"))).IsNull)
{
#line 1365 "platform"
R.Set(st_3058, KG.k_dash, R.CallM(R.CallM(R.Call(g_3057, V.Undef, ((V)"stroke-dasharray")), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_map, GL.c_Number.Get()));
}
#line 1366 "platform"
if (R.T(R.Call(g_3057, V.Undef, ((V)"style"))))
{
#line 1366 "platform"
{
foreach (V _it4252 in R.Iter(R.Call(__parseDecls_150, V.Undef, R.Call(g_3057, V.Undef, ((V)"style")))))
{
V d_3064 = default;
d_3064 = _it4252;
{
#line 1366 "platform"
if (R.SEq(R.GetI(d_3064, ((V)0)), ((V)"fill")))
{
#line 1366 "platform"
R.Set(st_3058, KG.k_fill, R.GetI(d_3064, ((V)1)));
}
else
{
#line 1366 "platform"
if (R.SEq(R.GetI(d_3064, ((V)0)), ((V)"stroke")))
{
#line 1366 "platform"
R.Set(st_3058, KG.k_stroke, R.GetI(d_3064, ((V)1)));
}
else
{
#line 1366 "platform"
if (R.SEq(R.GetI(d_3064, ((V)0)), ((V)"opacity")))
{
#line 1366 "platform"
R.Set(st_3058, KG.k_op, R.Mul(R.Get(st_3058, KG.k_op), R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(d_3064, ((V)1)))));
}
}
}
}
}
}
}
#line 1367 "platform"
tag_3059 = R.CallM(R.Get(n_3056, KG.k__tag), KG.k_toLowerCase);
#line 1367 "platform"
R.CallM(c_3053, KG.k_save);
#line 1367 "platform"
tr_3060 = R.Call(g_3057, V.Undef, ((V)"transform"));
#line 1367 "platform"
if (R.T(tr_3060))
{
#line 1367 "platform"
R.Call(__svgTransform_305, V.Undef, c_3053, tr_3060);
}
#line 1368 "platform"
p_3061 = V.Null;
#line 1368 "platform"
N_3062 = ((V)R.Fn("N", 1, (V _ath4253, V k_3065) => {
V _t4254 = default;
return R.Call(GL.c_parseFloat.Get(), V.Undef, (R.T(_t4254 = R.Call(g_3057, V.Undef, k_3065)) ? _t4254 : ((V)"0")));
}));
#line 1369 "platform"
if (R.SEq(tag_3059, ((V)"g")))
{
#line 1369 "platform"
R.Call(__svgChildren_304, V.Undef, c_3053, n_3056, st_3058);
#line 1369 "platform"
R.CallM(c_3053, KG.k_restore);
#line 1369 "platform"
continue;
}
#line 1370 "platform"
if (R.SEq(tag_3059, ((V)"path")))
{
#line 1370 "platform"
p_3061 = R.New(Path2D_66, (R.T(_t4255 = R.Call(g_3057, V.Undef, ((V)"d"))) ? _t4255 : ((V)"")));
}
else
{
#line 1370 "platform"
if (R.SEq(tag_3059, ((V)"circle")))
{
#line 1370 "platform"
p_3061 = R.New(Path2D_66);
#line 1370 "platform"
R.CallM(p_3061, KG.k_arc, R.Call(N_3062, V.Undef, ((V)"cx")), R.Call(N_3062, V.Undef, ((V)"cy")), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(N_3062, V.Undef, ((V)"r"))), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
}
else
{
#line 1370 "platform"
if (R.SEq(tag_3059, ((V)"ellipse")))
{
#line 1370 "platform"
p_3061 = R.New(Path2D_66);
#line 1370 "platform"
R.CallMN(p_3061, KG.k_ellipse, R.Call(N_3062, V.Undef, ((V)"cx")), R.Call(N_3062, V.Undef, ((V)"cy")), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(N_3062, V.Undef, ((V)"rx"))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(N_3062, V.Undef, ((V)"ry"))), ((V)0), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
}
else
{
#line 1370 "platform"
if (R.SEq(tag_3059, ((V)"rect")))
{
V rx_3066 = default;
#line 1370 "platform"
p_3061 = R.New(Path2D_66);
#line 1370 "platform"
rx_3066 = (R.T(_t4256 = R.Call(N_3062, V.Undef, ((V)"rx"))) ? _t4256 : R.Call(N_3062, V.Undef, ((V)"ry")));
#line 1370 "platform"
if (R.Gt(rx_3066, ((V)0)))
{
#line 1370 "platform"
R.CallM(p_3061, KG.k_roundRect, R.Call(N_3062, V.Undef, ((V)"x")), R.Call(N_3062, V.Undef, ((V)"y")), R.Call(N_3062, V.Undef, ((V)"width")), R.Call(N_3062, V.Undef, ((V)"height")), rx_3066);
}
else
{
#line 1370 "platform"
R.CallM(p_3061, KG.k_rect, R.Call(N_3062, V.Undef, ((V)"x")), R.Call(N_3062, V.Undef, ((V)"y")), R.Call(N_3062, V.Undef, ((V)"width")), R.Call(N_3062, V.Undef, ((V)"height")));
}
}
else
{
#line 1370 "platform"
if (R.SEq(tag_3059, ((V)"line")))
{
#line 1370 "platform"
p_3061 = R.New(Path2D_66);
#line 1370 "platform"
R.CallM(p_3061, KG.k_moveTo, R.Call(N_3062, V.Undef, ((V)"x1")), R.Call(N_3062, V.Undef, ((V)"y1")));
#line 1370 "platform"
R.CallM(p_3061, KG.k_lineTo, R.Call(N_3062, V.Undef, ((V)"x2")), R.Call(N_3062, V.Undef, ((V)"y2")));
#line 1370 "platform"
R.Set(st_3058, KG.k_fill, ((V)"none"));
}
else
{
#line 1370 "platform"
if ((R.SEq(tag_3059, ((V)"polyline")) || R.SEq(tag_3059, ((V)"polygon"))))
{
V pts_3067 = default;
#line 1370 "platform"
p_3061 = R.New(Path2D_66);
#line 1370 "platform"
pts_3067 = R.CallM(R.CallM(R.CallM((R.T(_t4257 = R.Call(g_3057, V.Undef, ((V)"points"))) ? _t4257 : ((V)"")), KG.k_trim), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_map, GL.c_Number.Get());
#line 1370 "platform"
{
V i_3068 = default;
i_3068 = ((V)0);
for (; R.Lt(R.Add(i_3068, ((V)1)), R.Get(pts_3067, KG.k_length)); i_3068 = R.Add(i_3068, ((V)2)))
{
#line 1370 "platform"
if (R.T(i_3068))
{
#line 1370 "platform"
R.CallM(p_3061, KG.k_lineTo, R.GetI(pts_3067, i_3068), R.GetI(pts_3067, R.Add(i_3068, ((V)1))));
}
else
{
#line 1370 "platform"
R.CallM(p_3061, KG.k_moveTo, R.GetI(pts_3067, i_3068), R.GetI(pts_3067, R.Add(i_3068, ((V)1))));
}
}
}
#line 1370 "platform"
if (R.SEq(tag_3059, ((V)"polygon")))
{
#line 1370 "platform"
R.CallM(p_3061, KG.k_closePath);
}
}
}
}
}
}
}
#line 1371 "platform"
if (R.T(p_3061))
{
V col_3069 = default;
#line 1371 "platform"
col_3069 = ((V)R.Fn("col", 1, (V _ath4258, V v_3070) => {
return ((R.SEq(v_3070, ((V)"currentColor")) || R.SEq(v_3070, ((V)"currentcolor"))) ? R.Get(st_3058, KG.k_color) : v_3070);
}));
#line 1371 "platform"
if ((R.T(R.Get(st_3058, KG.k_fill)) && R.SNe(R.Get(st_3058, KG.k_fill), ((V)"none"))))
{
#line 1371 "platform"
R.Set(c_3053, KG.k_globalAlpha, R.Mul(R.Get(st_3058, KG.k_op), R.Get(st_3058, KG.k_fop)));
#line 1371 "platform"
R.Set(c_3053, KG.k_fillStyle, R.Call(col_3069, V.Undef, R.Get(st_3058, KG.k_fill)));
#line 1371 "platform"
R.CallM(c_3053, KG.k_fill, p_3061, (R.SEq(R.Call(g_3057, V.Undef, ((V)"fill-rule")), ((V)"evenodd")) ? ((V)"evenodd") : ((V)"nonzero")));
}
#line 1371 "platform"
if ((R.T(R.Get(st_3058, KG.k_stroke)) && R.SNe(R.Get(st_3058, KG.k_stroke), ((V)"none"))))
{
#line 1371 "platform"
R.Set(c_3053, KG.k_globalAlpha, R.Mul(R.Get(st_3058, KG.k_op), R.Get(st_3058, KG.k_sop)));
#line 1371 "platform"
R.Set(c_3053, KG.k_strokeStyle, R.Call(col_3069, V.Undef, R.Get(st_3058, KG.k_stroke)));
#line 1371 "platform"
R.Set(c_3053, KG.k_lineWidth, R.Get(st_3058, KG.k_sw));
#line 1371 "platform"
R.Set(c_3053, KG.k_lineCap, R.Get(st_3058, KG.k_cap));
#line 1371 "platform"
R.Set(c_3053, KG.k_lineJoin, R.Get(st_3058, KG.k_join));
#line 1371 "platform"
if (R.T(R.Get(st_3058, KG.k_dash)))
{
#line 1371 "platform"
R.CallM(c_3053, KG.k_setLineDash, R.Get(st_3058, KG.k_dash));
}
#line 1371 "platform"
R.CallM(c_3053, KG.k_stroke, p_3061);
}
}
#line 1372 "platform"
R.CallM(c_3053, KG.k_restore);
}
}
}
return V.Undef;
}));
#line 1373 "platform"
__svgTransform_305 = R.Ctor(R.Fn("__svgTransform", 2, (V th4259, V c_3071, V tr_3072) => {
V _t4260 = default;
V re_3073 = default;
V m_3074 = default;
#line 1373 "platform"
re_3073 = ((V)R.Re("(\\w+)\\(([^)]*)\\)", "g"));
#line 1373 "platform"
m_3074 = V.Undef;
#line 1373 "platform"
while (R.T((m_3074 = R.CallM(re_3073, KG.k_exec, tr_3072))))
{
V a_3075 = default;
V n_3076 = default;
#line 1373 "platform"
a_3075 = R.CallM(R.CallM(R.CallM(R.GetI(m_3074, ((V)2)), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_filter, GL.c_Boolean.Get()), KG.k_map, GL.c_Number.Get());
#line 1373 "platform"
n_3076 = R.GetI(m_3074, ((V)1));
#line 1373 "platform"
if (R.SEq(n_3076, ((V)"translate")))
{
#line 1373 "platform"
R.CallM(c_3071, KG.k_translate, R.GetI(a_3075, ((V)0)), (R.T(_t4260 = R.GetI(a_3075, ((V)1))) ? _t4260 : ((V)0)));
}
else
{
#line 1373 "platform"
if (R.SEq(n_3076, ((V)"scale")))
{
#line 1373 "platform"
R.CallM(c_3071, KG.k_scale, R.GetI(a_3075, ((V)0)), (!(R.GetI(a_3075, ((V)1))).IsUndef ? R.GetI(a_3075, ((V)1)) : R.GetI(a_3075, ((V)0))));
}
else
{
#line 1373 "platform"
if (R.SEq(n_3076, ((V)"rotate")))
{
#line 1373 "platform"
if (R.Ge(R.Get(a_3075, KG.k_length), ((V)3)))
{
#line 1373 "platform"
R.CallM(c_3071, KG.k_translate, R.GetI(a_3075, ((V)1)), R.GetI(a_3075, ((V)2)));
#line 1373 "platform"
R.CallM(c_3071, KG.k_rotate, R.Div(R.Mul(R.GetI(a_3075, ((V)0)), R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180)));
#line 1373 "platform"
R.CallM(c_3071, KG.k_translate, R.Neg(R.GetI(a_3075, ((V)1))), R.Neg(R.GetI(a_3075, ((V)2))));
}
else
{
#line 1373 "platform"
R.CallM(c_3071, KG.k_rotate, R.Div(R.Mul(R.GetI(a_3075, ((V)0)), R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180)));
}
}
else
{
#line 1373 "platform"
if (R.SEq(n_3076, ((V)"matrix")))
{
#line 1373 "platform"
R.CallMN(c_3071, KG.k_transform, R.GetI(a_3075, ((V)0)), R.GetI(a_3075, ((V)1)), R.GetI(a_3075, ((V)2)), R.GetI(a_3075, ((V)3)), R.GetI(a_3075, ((V)4)), R.GetI(a_3075, ((V)5)));
}
}
}
}
}
return V.Undef;
}));
#line 1375 "platform"
__accent_306 = R.Ctor(R.Fn("__accent", 1, (V th4261, V cs_3077) => {
V a_3078 = default;
#line 1375 "platform"
a_3078 = R.Get(cs_3077, KG.k435_accent_u2dcolor);
#line 1375 "platform"
return ((R.T(a_3078) && R.SNe(a_3078, ((V)"auto"))) ? a_3078 : ((V)"#1a73e8"));
return V.Undef;
}));
#line 1376 "platform"
__paintInput_307 = R.Ctor(R.Fn("__paintInput", 6, (V th4262, V c_3079, V e_3080, V x_3081, V y_3082, V w_3083, V h_3084) => {
V cs_3085 = default;
V t_3086 = default;
V font_3087 = default;
V fm_3088 = default;
V base_3089 = default;
V txt_3090 = default;
V col_3091 = default;
V ta_3092 = default;
V tx_3093 = default;
V tw_3094 = default;
V focused_3095 = default;
#line 1376 "platform"
cs_3085 = R.Get(e_3080, KG.k__cs);
#line 1376 "platform"
t_3086 = R.Get(e_3080, KG.k_type);
#line 1377 "platform"
if (R.SEq(t_3086, ((V)"range")))
{
V mn_3096 = default;
V mx_3097 = default;
V v_3098 = default;
V f_3099 = default;
V ty_3100 = default;
V tr_3101 = default;
V ac_3102 = default;
V tx_3103 = default;
#line 1377 "platform"
mn_3096 = (R.SEq(R.Get(e_3080, KG.k_min), ((V)"")) ? ((V)0) : R.Pos(R.Get(e_3080, KG.k_min)));
mx_3097 = (R.SEq(R.Get(e_3080, KG.k_max), ((V)"")) ? ((V)100) : R.Pos(R.Get(e_3080, KG.k_max)));
#line 1377 "platform"
v_3098 = R.Pos(R.Get(e_3080, KG.k_value));
#line 1377 "platform"
f_3099 = (R.Gt(mx_3097, mn_3096) ? R.Div(R.Sub(v_3098, mn_3096), R.Sub(mx_3097, mn_3096)) : ((V)0));
#line 1377 "platform"
ty_3100 = R.Add(y_3082, R.Div(h_3084, ((V)2)));
#line 1377 "platform"
tr_3101 = ((V)8);
#line 1377 "platform"
ac_3102 = R.Call(__accent_306, V.Undef, cs_3085);
#line 1378 "platform"
R.Set(c_3079, KG.k_fillStyle, ((V)"#d7d7d7"));
#line 1378 "platform"
R.CallM(c_3079, KG.k_beginPath);
#line 1378 "platform"
R.CallM(c_3079, KG.k_roundRect, x_3081, R.Sub(ty_3100, ((V)2)), w_3083, ((V)4), ((V)2));
#line 1378 "platform"
R.CallM(c_3079, KG.k_fill);
#line 1378 "platform"
R.Set(c_3079, KG.k_fillStyle, ac_3102);
#line 1378 "platform"
R.CallM(c_3079, KG.k_beginPath);
#line 1378 "platform"
R.CallM(c_3079, KG.k_roundRect, x_3081, R.Sub(ty_3100, ((V)2)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Mul(f_3099, w_3083)), ((V)4), ((V)2));
#line 1378 "platform"
R.CallM(c_3079, KG.k_fill);
#line 1378 "platform"
tx_3103 = R.Add(R.Add(x_3081, tr_3101), R.Mul(f_3099, R.Sub(w_3083, R.Mul(tr_3101, ((V)2)))));
#line 1378 "platform"
R.CallM(c_3079, KG.k_beginPath);
#line 1378 "platform"
R.CallM(c_3079, KG.k_arc, tx_3103, ty_3100, tr_3101, ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
#line 1378 "platform"
R.CallM(c_3079, KG.k_fill);
#line 1378 "platform"
return V.Undef;
}
#line 1379 "platform"
if ((R.SEq(t_3086, ((V)"checkbox")) || R.SEq(t_3086, ((V)"radio"))))
{
V ac_3104 = default;
#line 1379 "platform"
ac_3104 = R.Call(__accent_306, V.Undef, cs_3085);
#line 1379 "platform"
R.CallM(c_3079, KG.k_save);
#line 1379 "platform"
if (R.T(R.Get(e_3080, KG.k_checked)))
{
#line 1379 "platform"
R.Set(c_3079, KG.k_fillStyle, ac_3104);
#line 1379 "platform"
R.CallM(c_3079, KG.k_beginPath);
#line 1379 "platform"
if (R.SEq(t_3086, ((V)"radio")))
{
#line 1379 "platform"
R.CallM(c_3079, KG.k_arc, R.Add(x_3081, R.Div(w_3083, ((V)2))), R.Add(y_3082, R.Div(h_3084, ((V)2))), R.Div(w_3083, ((V)2)), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
}
else
{
#line 1379 "platform"
R.CallM(c_3079, KG.k_roundRect, x_3081, y_3082, w_3083, h_3084, ((V)2));
}
#line 1379 "platform"
R.CallM(c_3079, KG.k_fill);
#line 1379 "platform"
R.Set(c_3079, KG.k_strokeStyle, ((V)"#fff"));
#line 1379 "platform"
R.Set(c_3079, KG.k_lineWidth, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)(1.5D)), R.Mul(w_3083, ((V)(0.14D)))));
#line 1379 "platform"
R.CallM(c_3079, KG.k_beginPath);
#line 1379 "platform"
if (R.SEq(t_3086, ((V)"radio")))
{
#line 1379 "platform"
R.Set(c_3079, KG.k_fillStyle, ((V)"#fff"));
#line 1379 "platform"
R.CallM(c_3079, KG.k_arc, R.Add(x_3081, R.Div(w_3083, ((V)2))), R.Add(y_3082, R.Div(h_3084, ((V)2))), R.Mul(w_3083, ((V)(0.2D))), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
#line 1379 "platform"
R.CallM(c_3079, KG.k_fill);
}
else
{
#line 1379 "platform"
R.CallM(c_3079, KG.k_moveTo, R.Add(x_3081, R.Mul(w_3083, ((V)(0.22D)))), R.Add(y_3082, R.Mul(h_3084, ((V)(0.52D)))));
#line 1379 "platform"
R.CallM(c_3079, KG.k_lineTo, R.Add(x_3081, R.Mul(w_3083, ((V)(0.42D)))), R.Add(y_3082, R.Mul(h_3084, ((V)(0.72D)))));
#line 1379 "platform"
R.CallM(c_3079, KG.k_lineTo, R.Add(x_3081, R.Mul(w_3083, ((V)(0.78D)))), R.Add(y_3082, R.Mul(h_3084, ((V)(0.3D)))));
#line 1379 "platform"
R.CallM(c_3079, KG.k_stroke);
}
}
else
{
#line 1379 "platform"
R.Set(c_3079, KG.k_strokeStyle, ((V)"#767676"));
#line 1379 "platform"
R.Set(c_3079, KG.k_lineWidth, ((V)1));
#line 1379 "platform"
R.CallM(c_3079, KG.k_beginPath);
#line 1379 "platform"
if (R.SEq(t_3086, ((V)"radio")))
{
#line 1379 "platform"
R.CallM(c_3079, KG.k_arc, R.Add(x_3081, R.Div(w_3083, ((V)2))), R.Add(y_3082, R.Div(h_3084, ((V)2))), R.Sub(R.Div(w_3083, ((V)2)), ((V)(0.5D))), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
}
else
{
#line 1379 "platform"
R.CallM(c_3079, KG.k_roundRect, R.Add(x_3081, ((V)(0.5D))), R.Add(y_3082, ((V)(0.5D))), R.Sub(w_3083, ((V)1)), R.Sub(h_3084, ((V)1)), ((V)2));
}
#line 1379 "platform"
R.CallM(c_3079, KG.k_stroke);
}
#line 1379 "platform"
R.CallM(c_3079, KG.k_restore);
#line 1379 "platform"
return V.Undef;
}
#line 1380 "platform"
font_3087 = R.Call(__fontOf_196, V.Undef, cs_3085);
#line 1380 "platform"
fm_3088 = R.Call(__fontMetrics_198, V.Undef, font_3087);
#line 1380 "platform"
R.CallM(c_3079, KG.k_save);
#line 1380 "platform"
R.CallM(c_3079, KG.k_beginPath);
#line 1380 "platform"
R.CallM(c_3079, KG.k_rect, x_3081, y_3082, w_3083, h_3084);
#line 1380 "platform"
R.CallM(c_3079, KG.k_clip);
#line 1380 "platform"
R.Set(c_3079, KG.k_font, font_3087);
#line 1380 "platform"
R.Set(c_3079, KG.k_textBaseline, ((V)"alphabetic"));
#line 1380 "platform"
base_3089 = R.Add(R.Add(y_3082, R.Div(R.Sub(h_3084, R.Add(R.Get(fm_3088, KG.k_asc), R.Get(fm_3088, KG.k_desc))), ((V)2))), R.Get(fm_3088, KG.k_asc));
#line 1380 "platform"
txt_3090 = R.Get(e_3080, KG.k_value);
#line 1380 "platform"
col_3091 = R.Get(cs_3085, KG.k_color);
#line 1380 "platform"
if (!R.T(txt_3090))
{
#line 1380 "platform"
txt_3090 = R.Get(e_3080, KG.k_placeholder);
#line 1380 "platform"
col_3091 = ((V)"#757575");
}
#line 1381 "platform"
ta_3092 = R.Get(cs_3085, KG.k269_text_u2dalign);
#line 1381 "platform"
tx_3093 = x_3081;
#line 1381 "platform"
tw_3094 = R.Call(__textW_200, V.Undef, font_3087, txt_3090, R.Call(__ls_201, V.Undef, cs_3085));
#line 1381 "platform"
if (R.SEq(ta_3092, ((V)"center")))
{
#line 1381 "platform"
tx_3093 = R.Add(x_3081, R.Div(R.Sub(w_3083, tw_3094), ((V)2)));
}
else
{
#line 1381 "platform"
if ((R.SEq(ta_3092, ((V)"right")) || R.SEq(ta_3092, ((V)"end"))))
{
#line 1381 "platform"
tx_3093 = R.Sub(R.Add(x_3081, w_3083), tw_3094);
}
}
#line 1382 "platform"
focused_3095 = V.Bool(R.SEq(R.Get(document_384, KG.k_activeElement), e_3080));
#line 1382 "platform"
if ((R.T(focused_3095) && R.T(R.Get(e_3080, KG.k_value))))
{
V vw_3105 = default;
#line 1382 "platform"
vw_3105 = R.Call(__textW_200, V.Undef, font_3087, R.Get(e_3080, KG.k_value), R.Call(__ls_201, V.Undef, cs_3085));
#line 1382 "platform"
if (R.Gt(vw_3105, R.Sub(w_3083, ((V)2))))
{
#line 1382 "platform"
tx_3093 = R.Sub(R.Sub(R.Add(x_3081, w_3083), ((V)2)), vw_3105);
}
}
#line 1383 "platform"
R.Set(c_3079, KG.k_fillStyle, col_3091);
#line 1383 "platform"
R.CallM(c_3079, KG.k__letterSpacing, R.Call(__ls_201, V.Undef, cs_3085));
#line 1383 "platform"
R.CallM(c_3079, KG.k_fillText, txt_3090, tx_3093, base_3089);
#line 1383 "platform"
R.CallM(c_3079, KG.k__letterSpacing, ((V)0));
#line 1384 "platform"
if ((R.T(focused_3095) && R.SEq(R.Mod(R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(__nowMs_260, ((V)530))), ((V)2)), ((V)0))))
{
V cx2_3106 = default;
#line 1384 "platform"
cx2_3106 = (R.T(R.Get(e_3080, KG.k_value)) ? R.Add(R.Add(tx_3093, R.Call(__textW_200, V.Undef, font_3087, R.Get(e_3080, KG.k_value), R.Call(__ls_201, V.Undef, cs_3085))), ((V)1)) : R.Add(tx_3093, (R.SEq(ta_3092, ((V)"center")) ? R.Add(R.Sub(R.Div(tw_3094, ((V)2)), R.Div(R.Call(__textW_200, V.Undef, font_3087, txt_3090, ((V)0)), ((V)2))), (R.T(R.Get(e_3080, KG.k_value)) ? ((V)0) : ((V)0))) : ((V)0))));
#line 1384 "platform"
R.Set(c_3079, KG.k_fillStyle, ((R.T(R.Get(cs_3085, KG.k436_caret_u2dcolor)) && R.SNe(R.Get(cs_3085, KG.k436_caret_u2dcolor), ((V)"auto"))) ? R.Get(cs_3085, KG.k436_caret_u2dcolor) : R.Get(cs_3085, KG.k_color)));
#line 1384 "platform"
R.CallM(c_3079, KG.k_fillRect, (R.T(R.Get(e_3080, KG.k_value)) ? cx2_3106 : (R.SEq(ta_3092, ((V)"center")) ? R.Add(x_3081, R.Div(w_3083, ((V)2))) : x_3081)), R.Sub(base_3089, R.Get(fm_3088, KG.k_asc)), ((V)(1.2D)), R.Add(R.Get(fm_3088, KG.k_asc), R.Get(fm_3088, KG.k_desc)));
}
#line 1384 "platform"
if (R.T(focused_3095))
{
#line 1384 "platform"
__anyAnim_259 = V.True;
}
#line 1384 "platform"
R.CallM(c_3079, KG.k_restore);
return V.Undef;
}));
#line 1385 "platform"
__paintSelect_308 = R.Ctor(R.Fn("__paintSelect", 6, (V th4263, V c_3107, V e_3108, V x_3109, V y_3110, V w_3111, V h_3112) => {
V cs_3113 = default;
V font_3114 = default;
V fm_3115 = default;
V o_3116 = default;
V txt_3117 = default;
V ax_3118 = default;
V ay_3119 = default;
#line 1385 "platform"
cs_3113 = R.Get(e_3108, KG.k__cs);
#line 1385 "platform"
font_3114 = R.Call(__fontOf_196, V.Undef, cs_3113);
#line 1385 "platform"
fm_3115 = R.Call(__fontMetrics_198, V.Undef, font_3114);
#line 1385 "platform"
o_3116 = R.GetI(R.Get(e_3108, KG.k_options), R.Get(e_3108, KG.k_selectedIndex));
#line 1385 "platform"
txt_3117 = (R.T(o_3116) ? R.Get(o_3116, KG.k_textContent) : ((V)""));
#line 1385 "platform"
R.CallM(c_3107, KG.k_save);
#line 1385 "platform"
R.CallM(c_3107, KG.k_beginPath);
#line 1385 "platform"
R.CallM(c_3107, KG.k_rect, x_3109, y_3110, w_3111, h_3112);
#line 1385 "platform"
R.CallM(c_3107, KG.k_clip);
#line 1385 "platform"
R.Set(c_3107, KG.k_font, font_3114);
#line 1385 "platform"
R.Set(c_3107, KG.k_fillStyle, R.Get(cs_3113, KG.k_color));
#line 1385 "platform"
R.Set(c_3107, KG.k_textBaseline, ((V)"alphabetic"));
#line 1385 "platform"
R.CallM(c_3107, KG.k_fillText, txt_3117, x_3109, R.Add(R.Add(y_3110, R.Div(R.Sub(h_3112, R.Add(R.Get(fm_3115, KG.k_asc), R.Get(fm_3115, KG.k_desc))), ((V)2))), R.Get(fm_3115, KG.k_asc)));
#line 1385 "platform"
R.CallM(c_3107, KG.k_restore);
#line 1386 "platform"
R.CallM(c_3107, KG.k_save);
#line 1386 "platform"
R.Set(c_3107, KG.k_fillStyle, R.Get(cs_3113, KG.k_color));
#line 1386 "platform"
ax_3118 = R.Sub(R.Add(x_3109, w_3111), ((V)10));
ay_3119 = R.Add(y_3110, R.Div(h_3112, ((V)2)));
#line 1386 "platform"
R.CallM(c_3107, KG.k_beginPath);
#line 1386 "platform"
R.CallM(c_3107, KG.k_moveTo, R.Sub(ax_3118, ((V)4)), R.Sub(ay_3119, ((V)2)));
#line 1386 "platform"
R.CallM(c_3107, KG.k_lineTo, R.Add(ax_3118, ((V)4)), R.Sub(ay_3119, ((V)2)));
#line 1386 "platform"
R.CallM(c_3107, KG.k_lineTo, ax_3118, R.Add(ay_3119, ((V)3)));
#line 1386 "platform"
R.CallM(c_3107, KG.k_closePath);
#line 1386 "platform"
R.CallM(c_3107, KG.k_fill);
#line 1386 "platform"
R.CallM(c_3107, KG.k_restore);
return V.Undef;
}));
#line 1388 "platform"
__hitPush_309 = R.Ctor(R.Fn("__hitPush", 6, (V th4264, V c_3120, V el_3121, V x_3122, V y_3123, V w_3124, V h_3125) => {
V m_3126 = default;
V dpr_3127 = default;
V mm_3128 = default;
#line 1388 "platform"
if ((R.T(el_3121) && R.T(R.Get(el_3121, KG.k__pseudo))))
{
#line 1388 "platform"
el_3121 = R.Get(el_3121, KG.k_parentNode);
}
#line 1388 "platform"
if (((!R.T(el_3121) || R.Le(w_3124, ((V)0))) || R.Le(h_3125, ((V)0))))
{
#line 1388 "platform"
return V.Undef;
}
#line 1388 "platform"
m_3126 = R.CallM(R.Get(R.Get(c_3120, KG.k__s), KG.k_m), KG.k_slice);
#line 1388 "platform"
dpr_3127 = __dprUI_261;
#line 1388 "platform"
mm_3128 = ((V)R.Arr(R.Div(R.GetI(m_3126, ((V)0)), dpr_3127), R.Div(R.GetI(m_3126, ((V)1)), dpr_3127), R.Div(R.GetI(m_3126, ((V)2)), dpr_3127), R.Div(R.GetI(m_3126, ((V)3)), dpr_3127), R.Div(R.GetI(m_3126, ((V)4)), dpr_3127), R.Div(R.GetI(m_3126, ((V)5)), dpr_3127)));
#line 1388 "platform"
R.CallM(__hitList_257, KG.k_push, ((V)JsObject.New().P(KG.k_el, el_3121).P(KG.k_x, x_3122).P(KG.k_y, y_3123).P(KG.k_w, w_3124).P(KG.k_h, h_3125).P(KG.k_m, mm_3128).P(KG.k_clips, R.Get(R.Get(c_3120, KG.k__s), KG.k_clips))));
return V.Undef;
}));
#line 1389 "platform"
__hitTest_310 = R.Ctor(R.Fn("__hitTest", 2, (V th4265, V px_3129, V py_3130) => {
#line 1389 "platform"
if ((R.T(__paintDirty_254) || R.SNe(__layoutVer_188, __domVersion_75)))
{
#line 1389 "platform"
R.Call(__renderUI_283, V.Undef, V.True);
}
#line 1389 "platform"
{
V i_3131 = default;
i_3131 = R.Sub(R.Get(__hitList_257, KG.k_length), ((V)1));
for (; R.Ge(i_3131, ((V)0)); R.PostInc(ref i_3131, -1))
{
V r_3132 = default;
V el_3133 = default;
V cs_3134 = default;
V inv_3135 = default;
V lx_3136 = default;
V ly_3137 = default;
V ok_3138 = default;
#line 1389 "platform"
r_3132 = R.GetI(__hitList_257, i_3131);
#line 1389 "platform"
el_3133 = R.Get(r_3132, KG.k_el);
#line 1389 "platform"
if (!R.T(R.Get(el_3133, KG.k_isConnected)))
{
#line 1389 "platform"
continue;
}
#line 1389 "platform"
cs_3134 = R.Get(el_3133, KG.k__cs);
#line 1389 "platform"
if (((!R.T(cs_3134) || R.SEq(R.Get(cs_3134, KG.k438_pointer_u2deven), ((V)"none"))) || R.SEq(R.Get(cs_3134, KG.k_visibility), ((V)"hidden"))))
{
#line 1389 "platform"
continue;
}
#line 1390 "platform"
inv_3135 = R.Call(__invM_311, V.Undef, R.Get(r_3132, KG.k_m));
#line 1390 "platform"
if (!R.T(inv_3135))
{
#line 1390 "platform"
continue;
}
#line 1390 "platform"
lx_3136 = R.Add(R.Add(R.Mul(R.GetI(inv_3135, ((V)0)), px_3129), R.Mul(R.GetI(inv_3135, ((V)2)), py_3130)), R.GetI(inv_3135, ((V)4)));
ly_3137 = R.Add(R.Add(R.Mul(R.GetI(inv_3135, ((V)1)), px_3129), R.Mul(R.GetI(inv_3135, ((V)3)), py_3130)), R.GetI(inv_3135, ((V)5)));
#line 1390 "platform"
if ((((R.Lt(lx_3136, R.Get(r_3132, KG.k_x)) || R.Lt(ly_3137, R.Get(r_3132, KG.k_y))) || R.Gt(lx_3136, R.Add(R.Get(r_3132, KG.k_x), R.Get(r_3132, KG.k_w)))) || R.Gt(ly_3137, R.Add(R.Get(r_3132, KG.k_y), R.Get(r_3132, KG.k_h)))))
{
#line 1390 "platform"
continue;
}
#line 1391 "platform"
ok_3138 = V.True;
#line 1391 "platform"
{
foreach (V _it4266 in R.Iter(R.Get(r_3132, KG.k_clips)))
{
V cl_3139 = default;
cl_3139 = _it4266;
{
V ci_3140 = default;
V qx_3141 = default;
V qy_3142 = default;
#line 1391 "platform"
ci_3140 = R.Call(__invM_311, V.Undef, R.Get(cl_3139, KG.k_m));
#line 1391 "platform"
qx_3141 = R.Add(R.Add(R.Mul(R.GetI(ci_3140, ((V)0)), px_3129), R.Mul(R.GetI(ci_3140, ((V)2)), py_3130)), R.GetI(ci_3140, ((V)4)));
qy_3142 = R.Add(R.Add(R.Mul(R.GetI(ci_3140, ((V)1)), px_3129), R.Mul(R.GetI(ci_3140, ((V)3)), py_3130)), R.GetI(ci_3140, ((V)5)));
#line 1391 "platform"
if ((((R.Lt(qx_3141, R.Get(cl_3139, KG.k_x)) || R.Lt(qy_3142, R.Get(cl_3139, KG.k_y))) || R.Gt(qx_3141, R.Add(R.Get(cl_3139, KG.k_x), R.Get(cl_3139, KG.k_w)))) || R.Gt(qy_3142, R.Add(R.Get(cl_3139, KG.k_y), R.Get(cl_3139, KG.k_h)))))
{
#line 1391 "platform"
ok_3138 = V.False;
#line 1391 "platform"
break;
}
}
}
}
#line 1391 "platform"
if (!R.T(ok_3138))
{
#line 1391 "platform"
continue;
}
#line 1393 "platform"
return el_3133;
}
}
#line 1394 "platform"
return R.Get(document_384, KG.k_body);
return V.Undef;
}));
#line 1395 "platform"
__invM_311 = R.Ctor(R.Fn("__invM", 1, (V th4267, V m_3143) => {
V det_3144 = default;
#line 1395 "platform"
det_3144 = R.Sub(R.Mul(R.GetI(m_3143, ((V)0)), R.GetI(m_3143, ((V)3))), R.Mul(R.GetI(m_3143, ((V)1)), R.GetI(m_3143, ((V)2))));
#line 1395 "platform"
if (!R.T(det_3144))
{
#line 1395 "platform"
return V.Null;
}
#line 1395 "platform"
return ((V)R.Arr(R.Div(R.GetI(m_3143, ((V)3)), det_3144), R.Div(R.Neg(R.GetI(m_3143, ((V)1))), det_3144), R.Div(R.Neg(R.GetI(m_3143, ((V)2))), det_3144), R.Div(R.GetI(m_3143, ((V)0)), det_3144), R.Div(R.Sub(R.Mul(R.GetI(m_3143, ((V)2)), R.GetI(m_3143, ((V)5))), R.Mul(R.GetI(m_3143, ((V)3)), R.GetI(m_3143, ((V)4)))), det_3144), R.Div(R.Sub(R.Mul(R.GetI(m_3143, ((V)1)), R.GetI(m_3143, ((V)4))), R.Mul(R.GetI(m_3143, ((V)0)), R.GetI(m_3143, ((V)5)))), det_3144)));
return V.Undef;
}));
#line 1397 "platform"
__mMul_312 = R.Ctor(R.Fn("__mMul", 2, (V th4268, V A_3145, V B_3146) => {
#line 1397 "platform"
return ((V)R.Arr(R.Add(R.Mul(R.GetI(A_3145, ((V)0)), R.GetI(B_3146, ((V)0))), R.Mul(R.GetI(A_3145, ((V)2)), R.GetI(B_3146, ((V)1)))), R.Add(R.Mul(R.GetI(A_3145, ((V)1)), R.GetI(B_3146, ((V)0))), R.Mul(R.GetI(A_3145, ((V)3)), R.GetI(B_3146, ((V)1)))), R.Add(R.Mul(R.GetI(A_3145, ((V)0)), R.GetI(B_3146, ((V)2))), R.Mul(R.GetI(A_3145, ((V)2)), R.GetI(B_3146, ((V)3)))), R.Add(R.Mul(R.GetI(A_3145, ((V)1)), R.GetI(B_3146, ((V)2))), R.Mul(R.GetI(A_3145, ((V)3)), R.GetI(B_3146, ((V)3)))), R.Add(R.Add(R.Mul(R.GetI(A_3145, ((V)0)), R.GetI(B_3146, ((V)4))), R.Mul(R.GetI(A_3145, ((V)2)), R.GetI(B_3146, ((V)5)))), R.GetI(A_3145, ((V)4))), R.Add(R.Add(R.Mul(R.GetI(A_3145, ((V)1)), R.GetI(B_3146, ((V)4))), R.Mul(R.GetI(A_3145, ((V)3)), R.GetI(B_3146, ((V)5)))), R.GetI(A_3145, ((V)5)))));
return V.Undef;
}));
#line 1398 "platform"
__tfMatrix_313 = R.Ctor(R.Fn("__tfMatrix", 1, (V th4269, V e_3147) => {
V _t4274 = default, _t4275 = default, _t4276 = default;
V cs_3148 = default;
V b_3149 = default;
V tf_3150 = default;
V av_3151 = default;
V rec_3152 = default;
V o_3153 = default;
V ox_3154 = default;
V oy_3155 = default;
#line 1398 "platform"
cs_3148 = R.Get(e_3147, KG.k__cs);
b_3149 = R.Get(e_3147, KG.k__box);
#line 1398 "platform"
tf_3150 = R.Get(cs_3148, KG.k_transform);
#line 1398 "platform"
av_3151 = (R.T(R.CallM(__animState_263, KG.k_has, e_3147)) ? R.Call(__animValues_270, V.Undef, e_3147, cs_3148) : V.Null);
#line 1398 "platform"
if ((R.T(av_3151) && !(R.Get(av_3151, KG.k_transform)).IsNullish))
{
#line 1398 "platform"
tf_3150 = R.Get(av_3151, KG.k_transform);
}
#line 1398 "platform"
if ((!R.T(tf_3150) || R.SEq(tf_3150, ((V)"none"))))
{
#line 1398 "platform"
return V.Null;
}
#line 1399 "platform"
rec_3152 = ((V)JsObject.New().P(KG.k_m, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0)))).P(KG.k_translate, R.Ctor(R.Fn("translate", 2, (V th4270, V x_3156, V y_3157) => {
#line 1399 "platform"
R.Set(th4270, KG.k_m, R.Call(__mMul_312, V.Undef, R.Get(th4270, KG.k_m), ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), x_3156, y_3157))));
return V.Undef;
}))).P(KG.k_scale, R.Ctor(R.Fn("scale", 2, (V th4271, V x_3158, V y_3159) => {
#line 1399 "platform"
R.Set(th4271, KG.k_m, R.Call(__mMul_312, V.Undef, R.Get(th4271, KG.k_m), ((V)R.Arr(x_3158, ((V)0), ((V)0), y_3159, ((V)0), ((V)0)))));
return V.Undef;
}))).P(KG.k_rotate, R.Ctor(R.Fn("rotate", 1, (V th4272, V a_3160) => {
V c_3161 = default;
V s_3162 = default;
#line 1399 "platform"
c_3161 = R.CallM(GL.c_Math.Get(), KG.k_cos, a_3160);
s_3162 = R.CallM(GL.c_Math.Get(), KG.k_sin, a_3160);
#line 1399 "platform"
R.Set(th4272, KG.k_m, R.Call(__mMul_312, V.Undef, R.Get(th4272, KG.k_m), ((V)R.Arr(c_3161, s_3162, R.Neg(s_3162), c_3161, ((V)0), ((V)0)))));
return V.Undef;
}))).P(KG.k_transform, R.Ctor(R.Fn("transform", 6, (V th4273, V a_3163, V b2_3164, V c_3165, V d_3166, V e2_3167, V f_3168) => {
#line 1399 "platform"
R.Set(th4273, KG.k_m, R.Call(__mMul_312, V.Undef, R.Get(th4273, KG.k_m), ((V)R.Arr(a_3163, b2_3164, c_3165, d_3166, e2_3167, f_3168))));
return V.Undef;
}))));
#line 1400 "platform"
o_3153 = R.Call(__splitTop_148, V.Undef, (R.T(_t4274 = R.Get(cs_3148, KG.k378_transform_u2dor)) ? _t4274 : ((V)"50% 50%")), ((V)" "));
#line 1400 "platform"
ox_3154 = R.Add(R.Get(b_3149, KG.k_bx), R.Call(__px_195, V.Undef, (R.T(_t4275 = R.GetI(o_3153, ((V)0))) ? _t4275 : ((V)"50%")), ((V)JsObject.New().P(KG.k_pct, R.Get(b_3149, KG.k_bw)).P(KG.k_fs, R.Get(cs_3148, KG.k___fs)))));
oy_3155 = R.Add(R.Get(b_3149, KG.k_by), R.Call(__px_195, V.Undef, (R.T(_t4276 = R.GetI(o_3153, ((V)1))) ? _t4276 : ((V)"50%")), ((V)JsObject.New().P(KG.k_pct, R.Get(b_3149, KG.k_bh)).P(KG.k_fs, R.Get(cs_3148, KG.k___fs)))));
#line 1400 "platform"
R.CallM(rec_3152, KG.k_translate, ox_3154, oy_3155);
#line 1400 "platform"
R.Call(__applyTransform_302, V.Undef, rec_3152, tf_3150, b_3149);
#line 1400 "platform"
R.CallM(rec_3152, KG.k_translate, R.Neg(ox_3154), R.Neg(oy_3155));
#line 1400 "platform"
return R.Get(rec_3152, KG.k_m);
return V.Undef;
}));
#line 1401 "platform"
__visualRect_314 = R.Ctor(R.Fn("__visualRect", 1, (V th4277, V el_3169) => {
V _t4280 = default, _t4281 = default;
V b_3170 = default;
V pts_3171 = default;
V ap_3172 = default;
V n_3173 = default;
V fixed_3174 = default;
V xs_3175 = default;
V ys_3176 = default;
V x_3177 = default;
V y_3178 = default;
#line 1401 "platform"
b_3170 = R.Get(el_3169, KG.k__box);
#line 1401 "platform"
pts_3171 = ((V)R.Arr(((V)R.Arr(R.Get(b_3170, KG.k_bx), R.Get(b_3170, KG.k_by))), ((V)R.Arr(R.Add(R.Get(b_3170, KG.k_bx), R.Get(b_3170, KG.k_bw)), R.Get(b_3170, KG.k_by))), ((V)R.Arr(R.Get(b_3170, KG.k_bx), R.Add(R.Get(b_3170, KG.k_by), R.Get(b_3170, KG.k_bh)))), ((V)R.Arr(R.Add(R.Get(b_3170, KG.k_bx), R.Get(b_3170, KG.k_bw)), R.Add(R.Get(b_3170, KG.k_by), R.Get(b_3170, KG.k_bh))))));
#line 1402 "platform"
ap_3172 = ((V)R.Fn("ap", 1, (V _ath4278, V m_3179) => {
#line 1402 "platform"
pts_3171 = R.CallM(pts_3171, KG.k_map, ((V)R.Fn("", 1, (V _ath4279, V p_3180) => {
return ((V)R.Arr(R.Add(R.Add(R.Mul(R.GetI(m_3179, ((V)0)), R.GetI(p_3180, ((V)0))), R.Mul(R.GetI(m_3179, ((V)2)), R.GetI(p_3180, ((V)1)))), R.GetI(m_3179, ((V)4))), R.Add(R.Add(R.Mul(R.GetI(m_3179, ((V)1)), R.GetI(p_3180, ((V)0))), R.Mul(R.GetI(m_3179, ((V)3)), R.GetI(p_3180, ((V)1)))), R.GetI(m_3179, ((V)5)))));
})));
return V.Undef;
}));
#line 1403 "platform"
n_3173 = el_3169;
fixed_3174 = V.False;
#line 1403 "platform"
while (((R.T(n_3173) && R.SEq(R.Get(n_3173, KG.k_nodeType), ((V)1))) && R.T(R.Get(n_3173, KG.k__box))))
{
V m_3181 = default;
#line 1403 "platform"
if (((R.SNe(n_3173, el_3169) && !R.T(fixed_3174)) && (R.T(R.Get(n_3173, KG.k_scrollLeft_)) || R.T(R.Get(n_3173, KG.k_scrollTop_)))))
{
#line 1403 "platform"
R.Call(ap_3172, V.Undef, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), R.Neg((R.T(_t4280 = R.Get(n_3173, KG.k_scrollLeft_)) ? _t4280 : ((V)0))), R.Neg((R.T(_t4281 = R.Get(n_3173, KG.k_scrollTop_)) ? _t4281 : ((V)0))))));
}
#line 1403 "platform"
m_3181 = R.Call(__tfMatrix_313, V.Undef, n_3173);
#line 1403 "platform"
if (R.T(m_3181))
{
#line 1403 "platform"
R.Call(ap_3172, V.Undef, m_3181);
}
#line 1403 "platform"
if (R.SEq(R.Get(R.Get(n_3173, KG.k__cs), KG.k_position), ((V)"fixed")))
{
#line 1403 "platform"
fixed_3174 = V.True;
}
#line 1403 "platform"
n_3173 = R.Get(n_3173, KG.k_parentNode);
}
#line 1404 "platform"
xs_3175 = R.CallM(pts_3171, KG.k_map, ((V)R.Fn("", 1, (V _ath4282, V p_3182) => {
return R.GetI(p_3182, ((V)0));
})));
ys_3176 = R.CallM(pts_3171, KG.k_map, ((V)R.Fn("", 1, (V _ath4283, V p_3183) => {
return R.GetI(p_3183, ((V)1));
})));
#line 1404 "platform"
x_3177 = R.CallMA(GL.c_Math.Get(), KG.k_min, R.ArgsSpread(R.Sp(xs_3175)));
y_3178 = R.CallMA(GL.c_Math.Get(), KG.k_min, R.ArgsSpread(R.Sp(ys_3176)));
#line 1404 "platform"
return ((V)R.Arr(x_3177, y_3178, R.Sub(R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Sp(xs_3175))), x_3177), R.Sub(R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Sp(ys_3176))), y_3178)));
return V.Undef;
}));
#line 1413 "platform"
__mods_321 = R.Ctor(R.Fn("__mods", 1, (V th4284, V o_3184) => {
#line 1413 "platform"
return ((V)JsObject.New().P(KG.k_shiftKey, V.Bool(!!R.T(R.Get(o_3184, KG.k_sh)))).P(KG.k_ctrlKey, V.Bool(!!R.T(R.Get(o_3184, KG.k_ct)))).P(KG.k_altKey, V.Bool(!!R.T(R.Get(o_3184, KG.k_al)))).P(KG.k_metaKey, V.False));
return V.Undef;
}));
#line 1414 "platform"
__mkTouch_322 = R.Ctor(R.Fn("__mkTouch", 1, (V th4285, V p_3185) => {
#line 1414 "platform"
return R.New(Touch_84, ((V)JsObject.New().P(KG.k_identifier, R.Get(p_3185, KG.k_id)).P(KG.k_target, R.Get(p_3185, KG.k_target)).P(KG.k_clientX, R.Get(p_3185, KG.k_x)).P(KG.k_clientY, R.Get(p_3185, KG.k_y)).P(KG.k_pageX, R.Get(p_3185, KG.k_x)).P(KG.k_pageY, R.Get(p_3185, KG.k_y)).P(KG.k_screenX, R.Get(p_3185, KG.k_x)).P(KG.k_screenY, R.Get(p_3185, KG.k_y)).P(KG.k_radiusX, ((V)10)).P(KG.k_radiusY, ((V)10)).P(KG.k_force, ((V)1))));
return V.Undef;
}));
#line 1415 "platform"
__touchEv_323 = R.Ctor(R.Fn("__touchEv", 3, (V th4286, V type_3186, V p_3187, V changed_3188) => {
V all_3189 = default;
V tgt_3190 = default;
V ch_3191 = default;
#line 1415 "platform"
all_3189 = R.CallM(__touchList_316, KG.k_map, __mkTouch_322);
#line 1415 "platform"
tgt_3190 = R.CallM(all_3189, KG.k_filter, ((V)R.Fn("", 1, (V _ath4287, V t_3192) => {
return V.Bool(R.SEq(R.Get(t_3192, KG.k_target), R.Get(p_3187, KG.k_target)));
})));
#line 1415 "platform"
ch_3191 = R.CallM(changed_3188, KG.k_map, __mkTouch_322);
#line 1415 "platform"
return R.New(TouchEvent_86, type_3186, ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_touches, R.New(TouchList_85, all_3189)).P(KG.k_targetTouches, R.New(TouchList_85, tgt_3190)).P(KG.k_changedTouches, R.New(TouchList_85, ch_3191))));
return V.Undef;
}));
#line 1416 "platform"
__ptrEv_324 = R.Ctor(R.Fn("__ptrEv", 3, (V th4288, V type_3193, V p_3194, V extra_3195) => {
V _t4289 = default, _t4290 = default, _t4291 = default, _t4292 = default;
V o_3196 = default;
#line 1416 "platform"
o_3196 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New().P(KG.k_bubbles, (R.T(_t4289 = V.Bool(R.SNe(type_3193, ((V)"pointerenter")))) ? V.Bool(R.SNe(type_3193, ((V)"pointerleave"))) : _t4289)).P(KG.k_cancelable, (R.T(_t4290 = (R.T(_t4291 = V.Bool(R.SNe(type_3193, ((V)"pointercancel")))) ? V.Bool(R.SNe(type_3193, ((V)"pointerenter"))) : _t4291)) ? V.Bool(R.SNe(type_3193, ((V)"pointerleave"))) : _t4290)).P(KG.k_clientX, R.Get(p_3194, KG.k_x)).P(KG.k_clientY, R.Get(p_3194, KG.k_y)).P(KG.k_screenX, R.Get(p_3194, KG.k_x)).P(KG.k_screenY, R.Get(p_3194, KG.k_y)).P(KG.k_pageX, R.Get(p_3194, KG.k_x)).P(KG.k_pageY, R.Get(p_3194, KG.k_y)).P(KG.k_pointerId, R.Get(p_3194, KG.k_pid)).P(KG.k_pointerType, (R.T(R.Get(p_3194, KG.k_mouse)) ? ((V)"mouse") : ((V)"touch"))).P(KG.k_isPrimary, R.Get(p_3194, KG.k_primary)).P(KG.k_button, R.Get(p_3194, KG.k_btn)).P(KG.k_buttons, R.Get(p_3194, KG.k_buttons)).P(KG.k_width, (R.T(R.Get(p_3194, KG.k_mouse)) ? ((V)1) : ((V)20))).P(KG.k_height, (R.T(R.Get(p_3194, KG.k_mouse)) ? ((V)1) : ((V)20))).P(KG.k_pressure, (R.T(R.Get(p_3194, KG.k_buttons)) ? ((V)(0.5D)) : ((V)0)))), (R.T(_t4292 = extra_3195) ? _t4292 : ((V)JsObject.New())));
#line 1416 "platform"
return R.New(PointerEvent_81, type_3193, o_3196);
return V.Undef;
}));
#line 1417 "platform"
__mouseEv_325 = R.Ctor(R.Fn("__mouseEv", 3, (V th4293, V type_3197, V p_3198, V detail_3199) => {
V _t4294 = default, _t4295 = default;
#line 1417 "platform"
return R.New(MouseEvent_80, type_3197, ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_clientX, R.Get(p_3198, KG.k_x)).P(KG.k_clientY, R.Get(p_3198, KG.k_y)).P(KG.k_screenX, R.Get(p_3198, KG.k_x)).P(KG.k_screenY, R.Get(p_3198, KG.k_y)).P(KG.k_pageX, R.Get(p_3198, KG.k_x)).P(KG.k_pageY, R.Get(p_3198, KG.k_y)).P(KG.k_button, (R.T(_t4294 = R.Get(p_3198, KG.k_btn)) ? _t4294 : ((V)0))).P(KG.k_buttons, R.Get(p_3198, KG.k_buttons)).P(KG.k_detail, (R.T(_t4295 = detail_3199) ? _t4295 : ((V)1)))));
return V.Undef;
}));
#line 1418 "platform"
__ptrTarget_326 = R.Ctor(R.Fn("__ptrTarget", 1, (V th4296, V p_3200) => {
V cap_3201 = default;
#line 1418 "platform"
cap_3201 = R.CallM(__pointerCapture_141, KG.k_get, R.Get(p_3200, KG.k_pid));
#line 1418 "platform"
if ((R.T(cap_3201) && R.T(R.Get(cap_3201, KG.k_isConnected))))
{
#line 1418 "platform"
return cap_3201;
}
#line 1418 "platform"
return V.Null;
return V.Undef;
}));
#line 1419 "platform"
__setActive_327 = R.Ctor(R.Fn("__setActive", 1, (V th4297, V el_3202) => {
V s_3203 = default;
V n_3204 = default;
#line 1419 "platform"
s_3203 = R.New(GL.c_Set.Get());
#line 1419 "platform"
n_3204 = el_3202;
#line 1419 "platform"
while ((R.T(n_3204) && R.SEq(R.Get(n_3204, KG.k_nodeType), ((V)1))))
{
#line 1419 "platform"
R.CallM(s_3203, KG.k_add, n_3204);
#line 1419 "platform"
n_3204 = R.Get(n_3204, KG.k_parentNode);
}
#line 1419 "platform"
R.CallM(__activeSet_142, KG.k_clear);
#line 1419 "platform"
{
foreach (V _it4298 in R.Iter(s_3203))
{
V x_3205 = default;
x_3205 = _it4298;
{
#line 1419 "platform"
R.CallM(__activeSet_142, KG.k_add, x_3205);
}
}
}
#line 1419 "platform"
R.Call(__restyleState_329, V.Undef);
return V.Undef;
}));
#line 1420 "platform"
__clearActive_328 = R.Ctor(R.Fn("__clearActive", 0, (V th4299) => {
#line 1420 "platform"
if (R.T(R.Get(__activeSet_142, KG.k_size)))
{
#line 1420 "platform"
R.CallM(__activeSet_142, KG.k_clear);
#line 1420 "platform"
R.Call(__restyleState_329, V.Undef);
}
return V.Undef;
}));
#line 1421 "platform"
__restyleState_329 = R.Ctor(R.Fn("__restyleState", 0, (V th4300) => {
#line 1421 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
#line 1422 "platform"
__commonAncestor_330 = R.Ctor(R.Fn("__commonAncestor", 2, (V th4301, V a_3206, V b_3207) => {
V s_3208 = default;
V n_3209 = default;
#line 1422 "platform"
s_3208 = R.New(GL.c_Set.Get());
#line 1422 "platform"
n_3209 = a_3206;
#line 1422 "platform"
while (R.T(n_3209))
{
#line 1422 "platform"
R.CallM(s_3208, KG.k_add, n_3209);
#line 1422 "platform"
n_3209 = R.Get(n_3209, KG.k_parentNode);
}
#line 1422 "platform"
n_3209 = b_3207;
#line 1422 "platform"
while ((R.T(n_3209) && !R.T(R.CallM(s_3208, KG.k_has, n_3209))))
{
#line 1422 "platform"
n_3209 = R.Get(n_3209, KG.k_parentNode);
}
#line 1422 "platform"
return n_3209;
return V.Undef;
}));
#line 1423 "platform"
__focusable_331 = R.Ctor(R.Fn("__focusable", 1, (V th4302, V el_3210) => {
V n_3211 = default;
#line 1423 "platform"
n_3211 = el_3210;
#line 1423 "platform"
while ((R.T(n_3211) && R.SEq(R.Get(n_3211, KG.k_nodeType), ((V)1))))
{
V t_3212 = default;
#line 1423 "platform"
t_3212 = R.Get(n_3211, KG.k__tag);
#line 1423 "platform"
if (((((R.SEq(t_3212, ((V)"input")) || R.SEq(t_3212, ((V)"select"))) || R.SEq(t_3212, ((V)"textarea"))) || R.SEq(t_3212, ((V)"button"))) && !R.T(R.Get(n_3211, KG.k_disabled))))
{
#line 1423 "platform"
return n_3211;
}
#line 1423 "platform"
if ((R.T(R.Get(n_3211, KG.k_hasAttribute)) && R.T(R.CallM(n_3211, KG.k_hasAttribute, ((V)"tabindex")))))
{
#line 1423 "platform"
return n_3211;
}
#line 1423 "platform"
n_3211 = R.Get(n_3211, KG.k_parentNode);
}
#line 1423 "platform"
return V.Null;
return V.Undef;
}));
#line 1424 "platform"
__scrollableAt_332 = R.Ctor(R.Fn("__scrollableAt", 3, (V th4303, V el_3213, V dx_3214, V dy_3215) => {
V _t4304 = default, _t4305 = default;
V n_3216 = default;
#line 1424 "platform"
n_3216 = el_3213;
#line 1424 "platform"
while ((R.T(n_3216) && R.SEq(R.Get(n_3216, KG.k_nodeType), ((V)1))))
{
V cs_3217 = default;
V b_3218 = default;
#line 1424 "platform"
cs_3217 = R.Get(n_3216, KG.k__cs);
b_3218 = R.Get(n_3216, KG.k__box);
#line 1424 "platform"
if (((R.T(cs_3217) && R.T(b_3218)) && !R.T(R.Get(b_3218, KG.k_inl))))
{
V oy_3219 = default;
V ox_3220 = default;
#line 1424 "platform"
oy_3219 = (R.T(_t4304 = R.CallM(((V)R.Re("(auto|scroll)", "")), KG.k_test, R.Get(cs_3217, KG.k_overflowY))) ? V.Bool(R.Gt(R.Get(b_3218, KG.k_ch), R.Add(R.Get(b_3218, KG.k_ph), ((V)1)))) : _t4304);
ox_3220 = (R.T(_t4305 = R.CallM(((V)R.Re("(auto|scroll)", "")), KG.k_test, R.Get(cs_3217, KG.k_overflowX))) ? V.Bool(R.Gt(R.Get(b_3218, KG.k_cw), R.Add(R.Get(b_3218, KG.k_pw), ((V)1)))) : _t4305);
#line 1424 "platform"
if (((R.T(oy_3219) && R.Ge(R.CallM(GL.c_Math.Get(), KG.k_abs, dy_3215), R.CallM(GL.c_Math.Get(), KG.k_abs, dx_3214))) || (R.T(ox_3220) && R.Gt(R.CallM(GL.c_Math.Get(), KG.k_abs, dx_3214), R.CallM(GL.c_Math.Get(), KG.k_abs, dy_3215)))))
{
#line 1424 "platform"
return n_3216;
}
#line 1424 "platform"
if ((R.T(oy_3219) || R.T(ox_3220)))
{
}
}
#line 1424 "platform"
n_3216 = R.Get(n_3216, KG.k_parentNode);
}
#line 1425 "platform"
n_3216 = el_3213;
#line 1425 "platform"
while ((R.T(n_3216) && R.SEq(R.Get(n_3216, KG.k_nodeType), ((V)1))))
{
V cs_3221 = default;
V b_3222 = default;
#line 1425 "platform"
cs_3221 = R.Get(n_3216, KG.k__cs);
b_3222 = R.Get(n_3216, KG.k__box);
#line 1425 "platform"
if ((((R.T(cs_3221) && R.T(b_3222)) && !R.T(R.Get(b_3222, KG.k_inl))) && ((R.T(R.CallM(((V)R.Re("(auto|scroll)", "")), KG.k_test, R.Get(cs_3221, KG.k_overflowY))) && R.Gt(R.Get(b_3222, KG.k_ch), R.Add(R.Get(b_3222, KG.k_ph), ((V)1)))) || (R.T(R.CallM(((V)R.Re("(auto|scroll)", "")), KG.k_test, R.Get(cs_3221, KG.k_overflowX))) && R.Gt(R.Get(b_3222, KG.k_cw), R.Add(R.Get(b_3222, KG.k_pw), ((V)1)))))))
{
#line 1425 "platform"
return n_3216;
}
#line 1425 "platform"
n_3216 = R.Get(n_3216, KG.k_parentNode);
}
#line 1425 "platform"
return V.Null;
return V.Undef;
}));
#line 1426 "platform"
__scrollBy_333 = R.Ctor(R.Fn("__scrollBy", 3, (V th4306, V el_3223, V dx_3224, V dy_3225) => {
V _t4307 = default, _t4308 = default;
V b_3226 = default;
V ox_3227 = default;
V oy_3228 = default;
V nx_3229 = default;
V ny_3230 = default;
#line 1426 "platform"
b_3226 = R.Get(el_3223, KG.k__box);
#line 1426 "platform"
if (!R.T(b_3226))
{
#line 1426 "platform"
return V.False;
}
#line 1426 "platform"
ox_3227 = (R.T(_t4307 = R.Get(el_3223, KG.k_scrollLeft_)) ? _t4307 : ((V)0));
oy_3228 = (R.T(_t4308 = R.Get(el_3223, KG.k_scrollTop_)) ? _t4308 : ((V)0));
#line 1426 "platform"
nx_3229 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, R.Sub(R.Get(b_3226, KG.k_cw), R.Get(b_3226, KG.k_pw)), R.Add(ox_3227, dx_3224)));
ny_3230 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, R.Sub(R.Get(b_3226, KG.k_ch), R.Get(b_3226, KG.k_ph)), R.Add(oy_3228, dy_3225)));
#line 1426 "platform"
if ((R.SEq(nx_3229, ox_3227) && R.SEq(ny_3230, oy_3228)))
{
#line 1426 "platform"
return V.False;
}
#line 1426 "platform"
R.Set(el_3223, KG.k_scrollLeft_, nx_3229);
#line 1426 "platform"
R.Set(el_3223, KG.k_scrollTop_, ny_3230);
#line 1426 "platform"
R.Call(__touchPaint_262, V.Undef);
#line 1426 "platform"
R.CallM(el_3223, KG.k_dispatchEvent, R.New(Event_78, ((V)"scroll")));
#line 1426 "platform"
return V.True;
return V.Undef;
}));
#line 1427 "platform"
__rangeSet_334 = R.Ctor(R.Fn("__rangeSet", 2, (V th4309, V el_3231, V x_3232) => {
V _t4310 = default, _t4311 = default;
V b_3233 = default;
V mn_3234 = default;
V mx_3235 = default;
V st_3236 = default;
V r_3237 = default;
V cx_3238 = default;
V cw_3239 = default;
V sx_3240 = default;
V n_3241 = default;
V f_3242 = default;
V v_3243 = default;
V s_3244 = default;
#line 1427 "platform"
b_3233 = R.Get(el_3231, KG.k__box);
#line 1427 "platform"
if (!R.T(b_3233))
{
#line 1427 "platform"
return V.Undef;
}
#line 1427 "platform"
mn_3234 = (R.SEq(R.Get(el_3231, KG.k_min), ((V)"")) ? ((V)0) : R.Pos(R.Get(el_3231, KG.k_min)));
mx_3235 = (R.SEq(R.Get(el_3231, KG.k_max), ((V)"")) ? ((V)100) : R.Pos(R.Get(el_3231, KG.k_max)));
#line 1427 "platform"
st_3236 = ((R.SEq(R.Get(el_3231, KG.k_step), ((V)"")) || R.SEq(R.Get(el_3231, KG.k_step), ((V)"any"))) ? ((V)1) : (R.T(_t4310 = R.Pos(R.Get(el_3231, KG.k_step))) ? _t4310 : ((V)1)));
#line 1427 "platform"
r_3237 = ((V)8);
#line 1427 "platform"
cx_3238 = R.Add(R.Add(R.Add(R.Get(b_3233, KG.k_bx), R.Get(b_3233, KG.k_blw)), R.Get(b_3233, KG.k_pl)), r_3237);
cw_3239 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(R.Sub(R.Sub(R.Sub(R.Sub(R.Get(b_3233, KG.k_bw), R.Get(b_3233, KG.k_blw)), R.Get(b_3233, KG.k_brw)), R.Get(b_3233, KG.k_pl)), R.Get(b_3233, KG.k_pr)), R.Mul(r_3237, ((V)2))));
#line 1427 "platform"
sx_3240 = ((V)0);
#line 1427 "platform"
n_3241 = R.Get(el_3231, KG.k_parentNode);
#line 1427 "platform"
while ((R.T(n_3241) && R.SEq(R.Get(n_3241, KG.k_nodeType), ((V)1))))
{
#line 1427 "platform"
sx_3240 = R.Add(sx_3240, (R.T(_t4311 = R.Get(n_3241, KG.k_scrollLeft_)) ? _t4311 : ((V)0)));
#line 1427 "platform"
n_3241 = R.Get(n_3241, KG.k_parentNode);
}
#line 1427 "platform"
f_3242 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), R.Div(R.Sub(R.Add(x_3232, sx_3240), cx_3238), cw_3239)));
#line 1427 "platform"
v_3243 = R.Add(mn_3234, R.Mul(f_3242, R.Sub(mx_3235, mn_3234)));
#line 1427 "platform"
v_3243 = R.Add(R.Mul(R.CallM(GL.c_Math.Get(), KG.k_round, R.Div(R.Sub(v_3243, mn_3234), st_3236)), st_3236), mn_3234);
#line 1427 "platform"
v_3243 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_3234, R.CallM(GL.c_Math.Get(), KG.k_min, mx_3235, v_3243));
#line 1427 "platform"
s_3244 = R.Call(GL.c_String.Get(), V.Undef, R.Pos(R.CallM(v_3243, KG.k_toFixed, ((V)6))));
#line 1427 "platform"
if (R.SNe(R.Get(el_3231, KG.k_value), s_3244))
{
#line 1427 "platform"
R.Set(el_3231, KG.k_value, s_3244);
#line 1427 "platform"
R.CallM(el_3231, KG.k_dispatchEvent, R.New(Event_78, ((V)"input"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1427 "platform"
R.Call(__touchPaint_262, V.Undef);
}
return V.Undef;
}));
#line 1428 "platform"
__pDown_335 = R.Ctor(R.Fn("__pDown", 5, (V th4312, V id_3245, V x_3246, V y_3247, V mouse_3248, V btn_3249) => {
V _t4313 = default, _t4314 = default;
V target_3250 = default;
V primary_3251 = default;
V p_3252 = default;
V pd_3253 = default;
V f_3254 = default;
#line 1428 "platform"
if (R.T(__selPopup_318))
{
#line 1428 "platform"
R.Call(__selPopupTap_347, V.Undef, x_3246, y_3247);
#line 1428 "platform"
return V.Undef;
}
#line 1429 "platform"
if (R.T(__scrollFling_317))
{
#line 1429 "platform"
__scrollFling_317 = V.Null;
}
#line 1430 "platform"
target_3250 = R.Call(__hitTest_310, V.Undef, x_3246, y_3247);
#line 1430 "platform"
primary_3251 = (R.T(_t4313 = mouse_3248) ? _t4313 : V.Bool(R.SEq(R.Get(__touchList_316, KG.k_length), ((V)0))));
#line 1430 "platform"
p_3252 = ((V)JsObject.New().P(KG.k_id, id_3245).P(KG.k_pid, (R.T(mouse_3248) ? ((V)1) : R.Add(id_3245, ((V)2)))).P(KG.k_x, x_3246).P(KG.k_y, y_3247).P(KG.k_x0, x_3246).P(KG.k_y0, y_3247).P(KG.k_mouse, mouse_3248).P(KG.k_btn, (R.T(_t4314 = btn_3249) ? _t4314 : ((V)0))).P(KG.k_buttons, (R.T(mouse_3248) ? (R.SEq(btn_3249, ((V)2)) ? ((V)2) : (R.SEq(btn_3249, ((V)1)) ? ((V)4) : ((V)1))) : ((V)1))).P(KG.k_primary, primary_3251).P(KG.k_target, target_3250).P(KG.k_t0, R.CallM(GL.c_performance.Get(), KG.k_now)).P(KG.k_moved, V.False).P(KG.k_scrolling, V.Null).P(KG.k_cancelled, V.False).P(KG.k_touchPrevented, V.False).P(KG.k_range, V.Null).P(KG.k_lastX, x_3246).P(KG.k_lastY, y_3247).P(KG.k_vel, ((V)R.Arr(((V)0), ((V)0)))).P(KG.k_lastT, R.CallM(GL.c_performance.Get(), KG.k_now)));
#line 1430 "platform"
R.CallM(__ptr_315, KG.k_set, id_3245, p_3252);
#line 1431 "platform"
if (!R.T(mouse_3248))
{
#line 1431 "platform"
R.CallM(__touchList_316, KG.k_push, p_3252);
}
#line 1432 "platform"
pd_3253 = R.Call(__ptrEv_324, V.Undef, ((V)"pointerdown"), p_3252);
#line 1432 "platform"
R.CallM(target_3250, KG.k_dispatchEvent, pd_3253);
#line 1433 "platform"
if (!R.T(mouse_3248))
{
V te_3255 = default;
#line 1433 "platform"
if ((!R.T(R.CallM(__pointerCapture_141, KG.k_has, R.Get(p_3252, KG.k_pid))) && R.T(R.Get(target_3250, KG.k_isConnected))))
{
#line 1433 "platform"
R.CallM(__pointerCapture_141, KG.k_set, R.Get(p_3252, KG.k_pid), target_3250);
}
#line 1433 "platform"
te_3255 = R.Call(__touchEv_323, V.Undef, ((V)"touchstart"), p_3252, ((V)R.Arr(p_3252)));
#line 1433 "platform"
R.CallM(target_3250, KG.k_dispatchEvent, te_3255);
#line 1433 "platform"
if (R.T(R.Get(te_3255, KG.k_defaultPrevented)))
{
#line 1433 "platform"
R.Set(p_3252, KG.k_touchPrevented, V.True);
}
}
else
{
#line 1434 "platform"
if (!R.T(R.Get(pd_3253, KG.k_defaultPrevented)))
{
#line 1434 "platform"
R.CallM(target_3250, KG.k_dispatchEvent, R.Call(__mouseEv_325, V.Undef, ((V)"mousedown"), p_3252));
}
}
#line 1435 "platform"
R.Call(__setActive_327, V.Undef, target_3250);
#line 1436 "platform"
f_3254 = R.Call(__focusable_331, V.Undef, target_3250);
#line 1436 "platform"
if (R.SNe(f_3254, R.Get(document_384, KG.k__focus)))
{
#line 1436 "platform"
if (R.T(f_3254))
{
#line 1436 "platform"
R.Call(__setFocus_140, V.Undef, f_3254);
}
else
{
#line 1436 "platform"
if (R.T(R.Get(document_384, KG.k__focus)))
{
#line 1436 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
}
}
#line 1437 "platform"
if (((R.SEq(R.Get(target_3250, KG.k__tag), ((V)"input")) && R.SEq(R.Get(target_3250, KG.k_type), ((V)"range"))) && !R.T(R.Get(target_3250, KG.k_disabled))))
{
#line 1437 "platform"
R.Set(p_3252, KG.k_range, target_3250);
#line 1437 "platform"
if (R.T(mouse_3248))
{
#line 1437 "platform"
R.Call(__rangeSet_334, V.Undef, target_3250, x_3246);
}
}
return V.Undef;
}));
#line 1438 "platform"
__pMove_336 = R.Ctor(R.Fn("__pMove", 5, (V th4315, V id_3256, V x_3257, V y_3258, V mouse_3259, V buttons_3260) => {
V _t4316 = default;
V p_3261 = default;
V now_3262 = default;
V dt_3263 = default;
V dxs_3264 = default;
V dys_3265 = default;
V tgt_3266 = default;
#line 1438 "platform"
p_3261 = R.CallM(__ptr_315, KG.k_get, id_3256);
#line 1438 "platform"
if (!R.T(p_3261))
{
V t_3267 = default;
V hp_3268 = default;
#line 1438 "platform"
if (!R.T(mouse_3259))
{
#line 1438 "platform"
return V.Undef;
}
#line 1438 "platform"
t_3267 = R.Call(__hitTest_310, V.Undef, x_3257, y_3258);
#line 1438 "platform"
R.Call(__hover_339, V.Undef, t_3267);
#line 1438 "platform"
hp_3268 = ((V)JsObject.New().P(KG.k_pid, ((V)1)).P(KG.k_x, x_3257).P(KG.k_y, y_3258).P(KG.k_mouse, V.True).P(KG.k_btn, ((V)(-1))).P(KG.k_buttons, ((V)0)).P(KG.k_primary, V.True));
#line 1438 "platform"
R.CallM(t_3267, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointermove"), hp_3268));
#line 1438 "platform"
R.CallM(t_3267, KG.k_dispatchEvent, R.Call(__mouseEv_325, V.Undef, ((V)"mousemove"), hp_3268));
#line 1438 "platform"
return V.Undef;
}
#line 1439 "platform"
now_3262 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1439 "platform"
dt_3263 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(now_3262, R.Get(p_3261, KG.k_lastT)));
#line 1439 "platform"
R.Set(p_3261, KG.k_vel, ((V)R.Arr(R.Add(R.Mul(R.Mul(R.Div(R.Sub(x_3257, R.Get(p_3261, KG.k_lastX)), dt_3263), ((V)(16.67D))), ((V)(0.6D))), R.Mul(R.GetI(R.Get(p_3261, KG.k_vel), ((V)0)), ((V)(0.4D)))), R.Add(R.Mul(R.Mul(R.Div(R.Sub(y_3258, R.Get(p_3261, KG.k_lastY)), dt_3263), ((V)(16.67D))), ((V)(0.6D))), R.Mul(R.GetI(R.Get(p_3261, KG.k_vel), ((V)1)), ((V)(0.4D)))))));
#line 1440 "platform"
dxs_3264 = R.Sub(x_3257, R.Get(p_3261, KG.k_lastX));
dys_3265 = R.Sub(y_3258, R.Get(p_3261, KG.k_lastY));
#line 1440 "platform"
R.Set(p_3261, KG.k_lastX, x_3257);
#line 1440 "platform"
R.Set(p_3261, KG.k_lastY, y_3258);
#line 1440 "platform"
R.Set(p_3261, KG.k_lastT, now_3262);
#line 1440 "platform"
R.Set(p_3261, KG.k_x, x_3257);
#line 1440 "platform"
R.Set(p_3261, KG.k_y, y_3258);
#line 1441 "platform"
if ((!R.T(R.Get(p_3261, KG.k_moved)) && R.Gt(R.CallM(GL.c_Math.Get(), KG.k_hypot, R.Sub(x_3257, R.Get(p_3261, KG.k_x0)), R.Sub(y_3258, R.Get(p_3261, KG.k_y0))), __SLOP_320)))
{
#line 1441 "platform"
R.Set(p_3261, KG.k_moved, V.True);
}
#line 1442 "platform"
if (R.T(R.Get(p_3261, KG.k_scrolling)))
{
#line 1442 "platform"
R.Call(__scrollBy_333, V.Undef, R.Get(p_3261, KG.k_scrolling), R.Neg(dxs_3264), R.Neg(dys_3265));
#line 1442 "platform"
return V.Undef;
}
#line 1443 "platform"
if (R.T(R.Get(p_3261, KG.k_cancelled)))
{
#line 1443 "platform"
return V.Undef;
}
#line 1444 "platform"
tgt_3266 = (R.T(_t4316 = R.Call(__ptrTarget_326, V.Undef, p_3261)) ? _t4316 : (R.T(mouse_3259) ? R.Call(__hitTest_310, V.Undef, x_3257, y_3258) : R.Get(p_3261, KG.k_target)));
#line 1445 "platform"
R.CallM(tgt_3266, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointermove"), p_3261));
#line 1446 "platform"
if (!R.T(mouse_3259))
{
V te_3269 = default;
#line 1446 "platform"
te_3269 = R.Call(__touchEv_323, V.Undef, ((V)"touchmove"), p_3261, ((V)R.Arr(p_3261)));
#line 1446 "platform"
R.CallM(R.Get(p_3261, KG.k_target), KG.k_dispatchEvent, te_3269);
#line 1446 "platform"
if (R.T(R.Get(te_3269, KG.k_defaultPrevented)))
{
#line 1446 "platform"
R.Set(p_3261, KG.k_touchPrevented, V.True);
}
#line 1447 "platform"
if (R.T(R.Get(p_3261, KG.k_range)))
{
#line 1447 "platform"
R.Call(__rangeSet_334, V.Undef, R.Get(p_3261, KG.k_range), x_3257);
#line 1447 "platform"
return V.Undef;
}
#line 1448 "platform"
if ((R.T(R.Get(p_3261, KG.k_moved)) && !R.T(R.Get(p_3261, KG.k_touchPrevented))))
{
V sc_3270 = default;
#line 1448 "platform"
sc_3270 = R.Call(__scrollableAt_332, V.Undef, R.Get(p_3261, KG.k_target), R.Sub(x_3257, R.Get(p_3261, KG.k_x0)), R.Sub(y_3258, R.Get(p_3261, KG.k_y0)));
#line 1448 "platform"
if (R.T(sc_3270))
{
#line 1448 "platform"
R.Set(p_3261, KG.k_scrolling, sc_3270);
#line 1448 "platform"
R.Set(p_3261, KG.k_cancelled, V.True);
#line 1448 "platform"
R.Call(__clearActive_328, V.Undef);
#line 1448 "platform"
R.CallM(tgt_3266, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointercancel"), p_3261));
#line 1448 "platform"
R.CallM(__pointerCapture_141, KG.k_delete, R.Get(p_3261, KG.k_pid));
#line 1448 "platform"
R.Call(__scrollBy_333, V.Undef, sc_3270, R.Neg(R.Sub(x_3257, R.Get(p_3261, KG.k_x0))), R.Neg(R.Sub(y_3258, R.Get(p_3261, KG.k_y0))));
}
}
}
else
{
#line 1449 "platform"
R.CallM(tgt_3266, KG.k_dispatchEvent, R.Call(__mouseEv_325, V.Undef, ((V)"mousemove"), p_3261));
#line 1449 "platform"
if (R.T(R.Get(p_3261, KG.k_range)))
{
#line 1449 "platform"
R.Call(__rangeSet_334, V.Undef, R.Get(p_3261, KG.k_range), x_3257);
}
}
#line 1450 "platform"
if ((R.T(R.Get(p_3261, KG.k_moved)) && !R.T(mouse_3259)))
{
#line 1450 "platform"
R.Call(__clearActive_328, V.Undef);
}
return V.Undef;
}));
#line 1451 "platform"
__pUp_337 = R.Ctor(R.Fn("__pUp", 5, (V th4317, V id_3271, V x_3272, V y_3273, V mouse_3274, V btn_3275) => {
V _t4319 = default;
V p_3276 = default;
V cap_3277 = default;
V tgt_3278 = default;
V ct_3279 = default;
V now_3280 = default;
V det_3281 = default;
#line 1451 "platform"
p_3276 = R.CallM(__ptr_315, KG.k_get, id_3271);
#line 1451 "platform"
if (!R.T(p_3276))
{
#line 1451 "platform"
return V.Undef;
}
#line 1451 "platform"
R.CallM(__ptr_315, KG.k_delete, id_3271);
#line 1451 "platform"
if (!R.T(mouse_3274))
{
#line 1451 "platform"
__touchList_316 = R.CallM(__touchList_316, KG.k_filter, ((V)R.Fn("", 1, (V _ath4318, V q_3282) => {
return V.Bool(R.SNe(q_3282, p_3276));
})));
}
#line 1451 "platform"
R.Set(p_3276, KG.k_x, x_3272);
#line 1451 "platform"
R.Set(p_3276, KG.k_y, y_3273);
#line 1451 "platform"
R.Set(p_3276, KG.k_buttons, ((V)0));
#line 1452 "platform"
if (R.T(R.Get(p_3276, KG.k_scrolling)))
{
V v_3283 = default;
#line 1452 "platform"
v_3283 = R.Get(p_3276, KG.k_vel);
#line 1452 "platform"
if (R.Gt(R.CallM(GL.c_Math.Get(), KG.k_hypot, R.GetI(v_3283, ((V)0)), R.GetI(v_3283, ((V)1))), ((V)1)))
{
#line 1452 "platform"
__scrollFling_317 = ((V)JsObject.New().P(KG.k_el, R.Get(p_3276, KG.k_scrolling)).P(KG.k_vx, R.Neg(R.GetI(v_3283, ((V)0)))).P(KG.k_vy, R.Neg(R.GetI(v_3283, ((V)1)))));
}
#line 1452 "platform"
return V.Undef;
}
#line 1453 "platform"
R.Call(__clearActive_328, V.Undef);
#line 1454 "platform"
if (R.T(R.Get(p_3276, KG.k_cancelled)))
{
#line 1454 "platform"
return V.Undef;
}
#line 1455 "platform"
cap_3277 = R.Call(__ptrTarget_326, V.Undef, p_3276);
#line 1455 "platform"
tgt_3278 = (R.T(_t4319 = cap_3277) ? _t4319 : (R.T(mouse_3274) ? R.Call(__hitTest_310, V.Undef, x_3272, y_3273) : R.Get(p_3276, KG.k_target)));
#line 1456 "platform"
R.CallM(tgt_3278, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointerup"), p_3276));
#line 1456 "platform"
R.CallM(__pointerCapture_141, KG.k_delete, R.Get(p_3276, KG.k_pid));
#line 1457 "platform"
if (!R.T(mouse_3274))
{
V te_3284 = default;
#line 1457 "platform"
te_3284 = R.Call(__touchEv_323, V.Undef, ((V)"touchend"), p_3276, ((V)R.Arr(p_3276)));
#line 1457 "platform"
R.CallM(R.Get(p_3276, KG.k_target), KG.k_dispatchEvent, te_3284);
#line 1457 "platform"
if (R.T(R.Get(te_3284, KG.k_defaultPrevented)))
{
#line 1457 "platform"
R.Set(p_3276, KG.k_touchPrevented, V.True);
}
}
else
{
#line 1457 "platform"
R.CallM(tgt_3278, KG.k_dispatchEvent, R.Call(__mouseEv_325, V.Undef, ((V)"mouseup"), p_3276));
}
#line 1458 "platform"
if (R.T(R.Get(p_3276, KG.k_range)))
{
#line 1458 "platform"
if (!R.T(mouse_3274))
{
#line 1458 "platform"
R.Call(__rangeSet_334, V.Undef, R.Get(p_3276, KG.k_range), x_3272);
}
#line 1458 "platform"
R.CallM(R.Get(p_3276, KG.k_range), KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1458 "platform"
return V.Undef;
}
#line 1460 "platform"
if (R.T(R.Get(p_3276, KG.k_touchPrevented)))
{
#line 1460 "platform"
return V.Undef;
}
#line 1460 "platform"
if ((!R.T(mouse_3274) && R.T(R.Get(p_3276, KG.k_moved))))
{
#line 1460 "platform"
return V.Undef;
}
#line 1461 "platform"
ct_3279 = V.Undef;
#line 1461 "platform"
if (R.T(mouse_3274))
{
V up_3285 = default;
#line 1461 "platform"
up_3285 = R.Call(__hitTest_310, V.Undef, x_3272, y_3273);
#line 1461 "platform"
ct_3279 = R.Call(__commonAncestor_330, V.Undef, R.Get(p_3276, KG.k_target), up_3285);
}
else
{
#line 1461 "platform"
ct_3279 = R.Call(__hitTest_310, V.Undef, x_3272, y_3273);
}
#line 1462 "platform"
if ((!R.T(ct_3279) || !R.T(R.Get(ct_3279, KG.k_isConnected))))
{
#line 1462 "platform"
return V.Undef;
}
#line 1462 "platform"
if ((R.T(mouse_3274) && R.SNe(R.Get(p_3276, KG.k_btn), ((V)0))))
{
#line 1462 "platform"
return V.Undef;
}
#line 1463 "platform"
now_3280 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1463 "platform"
det_3281 = (R.Lt(R.Sub(now_3280, __lastClickT_319), ((V)300)) ? ((V)2) : ((V)1));
#line 1463 "platform"
__lastClickT_319 = now_3280;
#line 1464 "platform"
{
V n_3286 = default;
#line 1464 "platform"
n_3286 = ct_3279;
#line 1464 "platform"
while ((R.T(n_3286) && R.SEq(R.Get(n_3286, KG.k_nodeType), ((V)1))))
{
#line 1464 "platform"
if ((((R.SEq(R.Get(n_3286, KG.k__tag), ((V)"button")) || R.SEq(R.Get(n_3286, KG.k__tag), ((V)"input"))) || R.SEq(R.Get(n_3286, KG.k__tag), ((V)"select"))) && R.T(R.Get(n_3286, KG.k_disabled))))
{
#line 1464 "platform"
return V.Undef;
}
#line 1464 "platform"
n_3286 = R.Get(n_3286, KG.k_parentNode);
}
}
#line 1465 "platform"
R.CallM(ct_3279, KG.k_dispatchEvent, R.New(MouseEvent_80, ((V)"click"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_clientX, x_3272).P(KG.k_clientY, y_3273).P(KG.k_pageX, x_3272).P(KG.k_pageY, y_3273).P(KG.k_screenX, x_3272).P(KG.k_screenY, y_3273).P(KG.k_detail, det_3281).P(KG.k_button, ((V)0)).P(KG.k_pointerType, (R.T(mouse_3274) ? ((V)"mouse") : ((V)"touch"))))));
#line 1466 "platform"
if ((R.SEq(R.Get(ct_3279, KG.k__tag), ((V)"select")) || (R.T(R.Get(ct_3279, KG.k_closest)) && R.T(R.CallM(ct_3279, KG.k_closest, ((V)"select"))))))
{
#line 1466 "platform"
R.Call(__openSelect_345, V.Undef, (R.SEq(R.Get(ct_3279, KG.k__tag), ((V)"select")) ? ct_3279 : R.CallM(ct_3279, KG.k_closest, ((V)"select"))));
}
else
{
#line 1467 "platform"
if (R.T(R.Get(ct_3279, KG.k__activate)))
{
}
}
return V.Undef;
}));
#line 1468 "platform"
__pCancel_338 = R.Ctor(R.Fn("__pCancel", 1, (V th4320, V id_3287) => {
V _t4322 = default;
V p_3288 = default;
V t_3289 = default;
#line 1468 "platform"
p_3288 = R.CallM(__ptr_315, KG.k_get, id_3287);
#line 1468 "platform"
if (!R.T(p_3288))
{
#line 1468 "platform"
return V.Undef;
}
#line 1468 "platform"
R.CallM(__ptr_315, KG.k_delete, id_3287);
#line 1468 "platform"
__touchList_316 = R.CallM(__touchList_316, KG.k_filter, ((V)R.Fn("", 1, (V _ath4321, V q_3290) => {
return V.Bool(R.SNe(q_3290, p_3288));
})));
#line 1468 "platform"
R.Call(__clearActive_328, V.Undef);
#line 1468 "platform"
if ((R.T(R.Get(p_3288, KG.k_cancelled)) || R.T(R.Get(p_3288, KG.k_scrolling))))
{
#line 1468 "platform"
return V.Undef;
}
#line 1468 "platform"
t_3289 = (R.T(_t4322 = R.Call(__ptrTarget_326, V.Undef, p_3288)) ? _t4322 : R.Get(p_3288, KG.k_target));
#line 1468 "platform"
R.CallM(t_3289, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointercancel"), p_3288));
#line 1468 "platform"
R.CallM(__pointerCapture_141, KG.k_delete, R.Get(p_3288, KG.k_pid));
#line 1468 "platform"
if (!R.T(R.Get(p_3288, KG.k_mouse)))
{
#line 1468 "platform"
R.CallM(R.Get(p_3288, KG.k_target), KG.k_dispatchEvent, R.Call(__touchEv_323, V.Undef, ((V)"touchcancel"), p_3288, ((V)R.Arr(p_3288))));
}
return V.Undef;
}));
#line 1469 "platform"
__hover_339 = R.Ctor(R.Fn("__hover", 1, (V th4323, V t_3291) => {
V s_3292 = default;
V n_3293 = default;
V ch_3294 = default;
#line 1469 "platform"
s_3292 = R.New(GL.c_Set.Get());
#line 1469 "platform"
n_3293 = t_3291;
#line 1469 "platform"
while ((R.T(n_3293) && R.SEq(R.Get(n_3293, KG.k_nodeType), ((V)1))))
{
#line 1469 "platform"
R.CallM(s_3292, KG.k_add, n_3293);
#line 1469 "platform"
n_3293 = R.Get(n_3293, KG.k_parentNode);
}
#line 1469 "platform"
ch_3294 = V.False;
#line 1469 "platform"
{
foreach (V _it4324 in R.Iter(__hoverSet_143))
{
V x_3295 = default;
x_3295 = _it4324;
{
#line 1469 "platform"
if (!R.T(R.CallM(s_3292, KG.k_has, x_3295)))
{
#line 1469 "platform"
ch_3294 = V.True;
#line 1469 "platform"
break;
}
}
}
}
#line 1469 "platform"
if (!R.T(ch_3294))
{
#line 1469 "platform"
{
foreach (V _it4325 in R.Iter(s_3292))
{
V x_3296 = default;
x_3296 = _it4325;
{
#line 1469 "platform"
if (!R.T(R.CallM(__hoverSet_143, KG.k_has, x_3296)))
{
#line 1469 "platform"
ch_3294 = V.True;
#line 1469 "platform"
break;
}
}
}
}
}
#line 1469 "platform"
if (R.T(ch_3294))
{
#line 1469 "platform"
R.CallM(__hoverSet_143, KG.k_clear);
#line 1469 "platform"
{
foreach (V _it4326 in R.Iter(s_3292))
{
V x_3297 = default;
x_3297 = _it4326;
{
#line 1469 "platform"
R.CallM(__hoverSet_143, KG.k_add, x_3297);
}
}
}
#line 1469 "platform"
R.Call(__restyleState_329, V.Undef);
}
return V.Undef;
}));
#line 1470 "platform"
__wheel_340 = R.Ctor(R.Fn("__wheel", 4, (V th4327, V x_3298, V y_3299, V dx_3300, V dy_3301) => {
V t_3302 = default;
V ev_3303 = default;
V sc_3304 = default;
#line 1470 "platform"
t_3302 = R.Call(__hitTest_310, V.Undef, x_3298, y_3299);
#line 1470 "platform"
ev_3303 = R.New(WheelEvent_82, ((V)"wheel"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_clientX, x_3298).P(KG.k_clientY, y_3299).P(KG.k_deltaX, dx_3300).P(KG.k_deltaY, dy_3301).P(KG.k_deltaMode, ((V)0))));
#line 1470 "platform"
R.CallM(t_3302, KG.k_dispatchEvent, ev_3303);
#line 1470 "platform"
if (R.T(R.Get(ev_3303, KG.k_defaultPrevented)))
{
#line 1470 "platform"
return V.Undef;
}
#line 1470 "platform"
sc_3304 = R.Call(__scrollableAt_332, V.Undef, t_3302, dx_3300, dy_3301);
#line 1470 "platform"
if (R.T(sc_3304))
{
#line 1470 "platform"
R.Call(__scrollBy_333, V.Undef, sc_3304, dx_3300, dy_3301);
}
return V.Undef;
}));
#line 1471 "platform"
__stepFling_341 = R.Ctor(R.Fn("__stepFling", 0, (V th4328) => {
V f_3305 = default;
#line 1471 "platform"
f_3305 = __scrollFling_317;
#line 1471 "platform"
if (!R.T(f_3305))
{
#line 1471 "platform"
return V.Undef;
}
#line 1471 "platform"
if (!R.T(R.Call(__scrollBy_333, V.Undef, R.Get(f_3305, KG.k_el), R.Get(f_3305, KG.k_vx), R.Get(f_3305, KG.k_vy))))
{
#line 1471 "platform"
__scrollFling_317 = V.Null;
#line 1471 "platform"
return V.Undef;
}
#line 1471 "platform"
R.Set(f_3305, KG.k_vx, R.Mul(R.Get(f_3305, KG.k_vx), ((V)(0.95D))));
#line 1471 "platform"
R.Set(f_3305, KG.k_vy, R.Mul(R.Get(f_3305, KG.k_vy), ((V)(0.95D))));
#line 1471 "platform"
if (R.Lt(R.CallM(GL.c_Math.Get(), KG.k_hypot, R.Get(f_3305, KG.k_vx), R.Get(f_3305, KG.k_vy)), ((V)(0.3D))))
{
#line 1471 "platform"
__scrollFling_317 = V.Null;
}
return V.Undef;
}));
#line 1473 "platform"
__keyTarget_342 = R.Ctor(R.Fn("__keyTarget", 0, (V th4329) => {
V _t4330 = default, _t4331 = default;
#line 1473 "platform"
return (R.T(_t4330 = (R.T(_t4331 = R.Get(document_384, KG.k__focus)) ? _t4331 : R.Get(document_384, KG.k_body))) ? _t4330 : document_384);
return V.Undef;
}));
#line 1474 "platform"
__key_343 = R.Ctor(R.Fn("__key", 5, (V th4332, V type_3306, V key_3307, V code_3308, V rep_3309, V mods_3310) => {
V t_3311 = default;
V ev_3312 = default;
#line 1474 "platform"
t_3311 = R.Call(__keyTarget_342, V.Undef);
#line 1474 "platform"
ev_3312 = R.New(KeyboardEvent_83, type_3306, R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_key, key_3307).P(KG.k_code, code_3308).P(KG.k_repeat, V.Bool(!!R.T(rep_3309)))), R.Call(__mods_321, V.Undef, mods_3310)));
#line 1474 "platform"
R.CallM(t_3311, KG.k_dispatchEvent, ev_3312);
#line 1475 "platform"
if ((R.SEq(type_3306, ((V)"keydown")) && !R.T(R.Get(ev_3312, KG.k_defaultPrevented))))
{
V f_3313 = default;
#line 1475 "platform"
f_3313 = R.Get(document_384, KG.k__focus);
#line 1475 "platform"
if (((R.T(f_3313) && (R.SEq(R.Get(f_3313, KG.k__tag), ((V)"input")) || R.SEq(R.Get(f_3313, KG.k__tag), ((V)"textarea")))) && !R.T(R.CallM(((V)R.Re("^(range|checkbox|radio|button)$", "")), KG.k_test, R.Get(f_3313, KG.k_type)))))
{
#line 1475 "platform"
if (R.SEq(key_3307, ((V)"Backspace")))
{
#line 1475 "platform"
R.Call(__setText_344, V.Undef, f_3313, R.CallM(R.Get(f_3313, KG.k_value), KG.k_slice, ((V)0), ((V)(-1))));
}
else
{
#line 1475 "platform"
if (R.SEq(key_3307, ((V)"Enter")))
{
#line 1475 "platform"
R.CallM(f_3313, KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1475 "platform"
if (R.SEq(R.Get(f_3313, KG.k__tag), ((V)"input")))
{
#line 1475 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
}
else
{
#line 1475 "platform"
if ((R.SEq(R.Get(key_3307, KG.k_length), ((V)1)) || R.SEq(R.Get(((V)R.ArrSpread(R.Sp(key_3307))), KG.k_length), ((V)1))))
{
#line 1475 "platform"
R.Call(__setText_344, V.Undef, f_3313, R.Add(R.Get(f_3313, KG.k_value), key_3307));
}
}
}
}
else
{
#line 1476 "platform"
if ((R.SEq(key_3307, ((V)"Enter")) || R.SEq(key_3307, ((V)" "))))
{
#line 1476 "platform"
if ((R.T(f_3313) && R.SEq(R.Get(f_3313, KG.k__tag), ((V)"button"))))
{
#line 1476 "platform"
R.CallM(f_3313, KG.k_click);
}
}
}
}
return V.Undef;
}));
#line 1477 "platform"
__setText_344 = R.Ctor(R.Fn("__setText", 2, (V th4333, V f_3314, V v_3315) => {
#line 1477 "platform"
if ((R.Gt(R.Get(f_3314, KG.k_maxLength), ((V)0)) && R.Gt(R.Get(((V)R.ArrSpread(R.Sp(v_3315))), KG.k_length), R.Get(f_3314, KG.k_maxLength))))
{
#line 1477 "platform"
v_3315 = R.CallM(R.CallM(((V)R.ArrSpread(R.Sp(v_3315))), KG.k_slice, ((V)0), R.Get(f_3314, KG.k_maxLength)), KG.k_join, ((V)""));
}
#line 1477 "platform"
if (R.SEq(R.Get(f_3314, KG.k_value), v_3315))
{
#line 1477 "platform"
return V.Undef;
}
#line 1477 "platform"
R.Set(f_3314, KG.k_value, v_3315);
#line 1477 "platform"
R.CallM(f_3314, KG.k_dispatchEvent, R.New(InputEvent_88, ((V)"input"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_inputType, ((V)"insertText")))));
#line 1477 "platform"
R.Call(__touchPaint_262, V.Undef);
return V.Undef;
}));
#line 1479 "platform"
__openSelect_345 = R.Ctor(R.Fn("__openSelect", 1, (V th4334, V sel_3316) => {
#line 1479 "platform"
if (R.T(R.Get(sel_3316, KG.k_disabled)))
{
#line 1479 "platform"
return V.Undef;
}
#line 1479 "platform"
__selPopup_318 = ((V)JsObject.New().P(KG.k_sel, sel_3316).P(KG.k_scroll, ((V)0)));
#line 1479 "platform"
R.Call(__touchPaint_262, V.Undef);
return V.Undef;
}));
#line 1480 "platform"
__selPopupGeom_346 = R.Ctor(R.Fn("__selPopupGeom", 0, (V th4335) => {
V s_3317 = default;
V n_3318 = default;
V rowH_3319 = default;
V w_3320 = default;
V h_3321 = default;
#line 1480 "platform"
s_3317 = R.Get(__selPopup_318, KG.k_sel);
#line 1480 "platform"
n_3318 = R.Get(R.Get(s_3317, KG.k_options), KG.k_length);
#line 1480 "platform"
rowH_3319 = ((V)44);
#line 1480 "platform"
w_3320 = R.CallM(GL.c_Math.Get(), KG.k_min, R.Mul(GL.c_innerWidth.Get(), ((V)(0.8D))), ((V)420));
#line 1480 "platform"
h_3321 = R.CallM(GL.c_Math.Get(), KG.k_min, R.Mul(GL.c_innerHeight.Get(), ((V)(0.8D))), R.Add(R.Mul(n_3318, rowH_3319), ((V)16)));
#line 1480 "platform"
return ((V)JsObject.New().P(KG.k_x, R.Div(R.Sub(GL.c_innerWidth.Get(), w_3320), ((V)2))).P(KG.k_y, R.Div(R.Sub(GL.c_innerHeight.Get(), h_3321), ((V)2))).P(KG.k_w, w_3320).P(KG.k_h, h_3321).P(KG.k_rowH, rowH_3319).P(KG.k_n, n_3318));
return V.Undef;
}));
#line 1481 "platform"
__selPopupTap_347 = R.Ctor(R.Fn("__selPopupTap", 2, (V th4336, V x_3322, V y_3323) => {
V g_3324 = default;
V s_3325 = default;
#line 1481 "platform"
g_3324 = R.Call(__selPopupGeom_346, V.Undef);
#line 1481 "platform"
s_3325 = R.Get(__selPopup_318, KG.k_sel);
#line 1481 "platform"
if ((((R.Ge(x_3322, R.Get(g_3324, KG.k_x)) && R.Le(x_3322, R.Add(R.Get(g_3324, KG.k_x), R.Get(g_3324, KG.k_w)))) && R.Ge(y_3323, R.Add(R.Get(g_3324, KG.k_y), ((V)8)))) && R.Le(y_3323, R.Sub(R.Add(R.Get(g_3324, KG.k_y), R.Get(g_3324, KG.k_h)), ((V)8)))))
{
V i_3326 = default;
#line 1481 "platform"
i_3326 = R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(R.Add(R.Sub(R.Sub(y_3323, R.Get(g_3324, KG.k_y)), ((V)8)), R.Get(__selPopup_318, KG.k_scroll)), R.Get(g_3324, KG.k_rowH)));
#line 1481 "platform"
if (((R.Ge(i_3326, ((V)0)) && R.Lt(i_3326, R.Get(g_3324, KG.k_n))) && !R.T(R.Get(R.GetI(R.Get(s_3325, KG.k_options), i_3326), KG.k_disabled))))
{
#line 1481 "platform"
if (R.SNe(R.Get(s_3325, KG.k_selectedIndex), i_3326))
{
#line 1481 "platform"
R.Set(s_3325, KG.k_selectedIndex, i_3326);
#line 1481 "platform"
R.CallM(s_3325, KG.k_dispatchEvent, R.New(Event_78, ((V)"input"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1481 "platform"
R.CallM(s_3325, KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
}
}
}
#line 1481 "platform"
__selPopup_318 = V.Null;
#line 1481 "platform"
R.Call(__touchPaint_262, V.Undef);
return V.Undef;
}));
#line 1482 "platform"
__paintSelPopup_348 = R.Ctor(R.Fn("__paintSelPopup", 1, (V th4337, V c_3327) => {
V g_3328 = default;
V s_3329 = default;
#line 1482 "platform"
if (!R.T(__selPopup_318))
{
#line 1482 "platform"
return V.Undef;
}
#line 1482 "platform"
g_3328 = R.Call(__selPopupGeom_346, V.Undef);
#line 1482 "platform"
s_3329 = R.Get(__selPopup_318, KG.k_sel);
#line 1482 "platform"
R.CallM(c_3327, KG.k_save);
#line 1482 "platform"
R.Set(c_3327, KG.k_fillStyle, ((V)"rgba(0,0,0,0.6)"));
#line 1482 "platform"
R.CallM(c_3327, KG.k_fillRect, ((V)0), ((V)0), GL.c_innerWidth.Get(), GL.c_innerHeight.Get());
#line 1482 "platform"
R.Set(c_3327, KG.k_fillStyle, ((V)"#2b2b2b"));
#line 1482 "platform"
R.Set(c_3327, KG.k_shadowColor, ((V)"rgba(0,0,0,0.6)"));
#line 1482 "platform"
R.Set(c_3327, KG.k_shadowBlur, R.Mul(((V)24), __dprUI_261));
#line 1482 "platform"
R.CallM(c_3327, KG.k_beginPath);
#line 1482 "platform"
R.CallM(c_3327, KG.k_roundRect, R.Get(g_3328, KG.k_x), R.Get(g_3328, KG.k_y), R.Get(g_3328, KG.k_w), R.Get(g_3328, KG.k_h), ((V)8));
#line 1482 "platform"
R.CallM(c_3327, KG.k_fill);
#line 1482 "platform"
R.Set(c_3327, KG.k_shadowColor, ((V)"transparent"));
#line 1482 "platform"
R.Set(c_3327, KG.k_shadowBlur, ((V)0));
#line 1482 "platform"
R.CallM(c_3327, KG.k_beginPath);
#line 1482 "platform"
R.CallM(c_3327, KG.k_rect, R.Get(g_3328, KG.k_x), R.Add(R.Get(g_3328, KG.k_y), ((V)8)), R.Get(g_3328, KG.k_w), R.Sub(R.Get(g_3328, KG.k_h), ((V)16)));
#line 1482 "platform"
R.CallM(c_3327, KG.k_clip);
#line 1482 "platform"
R.Set(c_3327, KG.k_font, ((V)"16px sans-serif"));
#line 1482 "platform"
R.Set(c_3327, KG.k_textBaseline, ((V)"middle"));
#line 1483 "platform"
{
V i_3330 = default;
i_3330 = ((V)0);
for (; R.Lt(i_3330, R.Get(g_3328, KG.k_n)); R.PostInc(ref i_3330, 1))
{
V y_3331 = default;
V o_3332 = default;
#line 1483 "platform"
y_3331 = R.Sub(R.Add(R.Add(R.Get(g_3328, KG.k_y), ((V)8)), R.Mul(i_3330, R.Get(g_3328, KG.k_rowH))), R.Get(__selPopup_318, KG.k_scroll));
#line 1483 "platform"
o_3332 = R.GetI(R.Get(s_3329, KG.k_options), i_3330);
#line 1483 "platform"
if (R.SEq(i_3330, R.Get(s_3329, KG.k_selectedIndex)))
{
#line 1483 "platform"
R.Set(c_3327, KG.k_fillStyle, ((V)"rgba(255,255,255,0.08)"));
#line 1483 "platform"
R.CallM(c_3327, KG.k_fillRect, R.Get(g_3328, KG.k_x), y_3331, R.Get(g_3328, KG.k_w), R.Get(g_3328, KG.k_rowH));
}
#line 1483 "platform"
R.Set(c_3327, KG.k_fillStyle, (R.T(R.Get(o_3332, KG.k_disabled)) ? ((V)"#777") : ((V)"#eee")));
#line 1483 "platform"
R.CallM(c_3327, KG.k_fillText, R.Get(o_3332, KG.k_textContent), R.Add(R.Get(g_3328, KG.k_x), ((V)20)), R.Add(y_3331, R.Div(R.Get(g_3328, KG.k_rowH), ((V)2))));
#line 1483 "platform"
R.Set(c_3327, KG.k_strokeStyle, (R.SEq(i_3330, R.Get(s_3329, KG.k_selectedIndex)) ? ((V)"#80cbc4") : ((V)"#888")));
#line 1483 "platform"
R.Set(c_3327, KG.k_lineWidth, ((V)2));
#line 1483 "platform"
R.CallM(c_3327, KG.k_beginPath);
#line 1483 "platform"
R.CallM(c_3327, KG.k_arc, R.Sub(R.Add(R.Get(g_3328, KG.k_x), R.Get(g_3328, KG.k_w)), ((V)24)), R.Add(y_3331, R.Div(R.Get(g_3328, KG.k_rowH), ((V)2))), ((V)8), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
#line 1483 "platform"
R.CallM(c_3327, KG.k_stroke);
#line 1483 "platform"
if (R.SEq(i_3330, R.Get(s_3329, KG.k_selectedIndex)))
{
#line 1483 "platform"
R.Set(c_3327, KG.k_fillStyle, ((V)"#80cbc4"));
#line 1483 "platform"
R.CallM(c_3327, KG.k_beginPath);
#line 1483 "platform"
R.CallM(c_3327, KG.k_arc, R.Sub(R.Add(R.Get(g_3328, KG.k_x), R.Get(g_3328, KG.k_w)), ((V)24)), R.Add(y_3331, R.Div(R.Get(g_3328, KG.k_rowH), ((V)2))), ((V)4), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
#line 1483 "platform"
R.CallM(c_3327, KG.k_fill);
}
}
}
#line 1483 "platform"
R.CallM(c_3327, KG.k_restore);
return V.Undef;
}));
#line 1485 "platform"
__input_349 = R.Ctor(R.Fn("__input", 1, (V th4338, V json_3333) => {
V _t4342 = default, _t4343 = default, _t4344 = default, _t4345 = default, _t4346 = default, _t4347 = default;
V evs_3334 = default;
#line 1485 "platform"
evs_3334 = V.Undef;
#line 1485 "platform"
try
{
#line 1485 "platform"
evs_3334 = R.CallM(GL.c_JSON.Get(), KG.k_parse, json_3333);
}
catch (Exception _ex4339)
{
V e_3335 = R.Caught(_ex4339);
#line 1485 "platform"
return V.Undef;
}
#line 1485 "platform"
{
foreach (V _it4340 in R.Iter(evs_3334))
{
V e_3336 = default;
e_3336 = _it4340;
{
#line 1485 "platform"
try
{
#line 1485 "platform"
{
V _sd4341 = R.GetI(e_3336, ((V)0)); int _sw4341 = -1;
if (R.SEq(_sd4341, ((V)"pd"))) _sw4341 = 0;
else if (R.SEq(_sd4341, ((V)"pm"))) _sw4341 = 1;
else if (R.SEq(_sd4341, ((V)"pu"))) _sw4341 = 2;
else if (R.SEq(_sd4341, ((V)"pc"))) _sw4341 = 3;
else if (R.SEq(_sd4341, ((V)"wh"))) _sw4341 = 4;
else if (R.SEq(_sd4341, ((V)"kd"))) _sw4341 = 5;
else if (R.SEq(_sd4341, ((V)"ku"))) _sw4341 = 6;
else if (R.SEq(_sd4341, ((V)"tx"))) _sw4341 = 7;
else if (R.SEq(_sd4341, ((V)"te"))) _sw4341 = 8;
else if (R.SEq(_sd4341, ((V)"tc"))) _sw4341 = 9;
else if (R.SEq(_sd4341, ((V)"rs"))) _sw4341 = 10;
else if (R.SEq(_sd4341, ((V)"vis"))) _sw4341 = 11;
switch (_sw4341)
{
case 0:
{
#line 1486 "platform"
R.Call(__pDown_335, V.Undef, R.GetI(e_3336, ((V)1)), R.GetI(e_3336, ((V)2)), R.GetI(e_3336, ((V)3)), V.Bool(!!R.T(R.GetI(e_3336, ((V)4)))), R.GetI(e_3336, ((V)5)));
#line 1486 "platform"
break;
}
goto case 1;
case 1:
{
#line 1487 "platform"
R.Call(__pMove_336, V.Undef, R.GetI(e_3336, ((V)1)), R.GetI(e_3336, ((V)2)), R.GetI(e_3336, ((V)3)), V.Bool(!!R.T(R.GetI(e_3336, ((V)4)))), R.GetI(e_3336, ((V)5)));
#line 1487 "platform"
break;
}
goto case 2;
case 2:
{
#line 1488 "platform"
R.Call(__pUp_337, V.Undef, R.GetI(e_3336, ((V)1)), R.GetI(e_3336, ((V)2)), R.GetI(e_3336, ((V)3)), V.Bool(!!R.T(R.GetI(e_3336, ((V)4)))), R.GetI(e_3336, ((V)5)));
#line 1488 "platform"
break;
}
goto case 3;
case 3:
{
#line 1489 "platform"
R.Call(__pCancel_338, V.Undef, R.GetI(e_3336, ((V)1)));
#line 1489 "platform"
break;
}
goto case 4;
case 4:
{
#line 1490 "platform"
R.Call(__wheel_340, V.Undef, R.GetI(e_3336, ((V)1)), R.GetI(e_3336, ((V)2)), R.GetI(e_3336, ((V)3)), R.GetI(e_3336, ((V)4)));
#line 1490 "platform"
break;
}
goto case 5;
case 5:
{
#line 1491 "platform"
R.Call(__key_343, V.Undef, ((V)"keydown"), R.GetI(e_3336, ((V)1)), R.GetI(e_3336, ((V)2)), R.GetI(e_3336, ((V)3)), (R.T(_t4342 = R.GetI(e_3336, ((V)4))) ? _t4342 : ((V)JsObject.New())));
#line 1491 "platform"
break;
}
goto case 6;
case 6:
{
#line 1492 "platform"
R.Call(__key_343, V.Undef, ((V)"keyup"), R.GetI(e_3336, ((V)1)), R.GetI(e_3336, ((V)2)), ((V)0), (R.T(_t4343 = R.GetI(e_3336, ((V)4))) ? _t4343 : ((V)JsObject.New())));
#line 1492 "platform"
break;
}
goto case 7;
case 7:
{
#line 1493 "platform"
{
V f_3337 = default;
#line 1493 "platform"
f_3337 = R.Get(document_384, KG.k__focus);
#line 1493 "platform"
if ((R.T(f_3337) && (R.SEq(R.Get(f_3337, KG.k__tag), ((V)"input")) || R.SEq(R.Get(f_3337, KG.k__tag), ((V)"textarea")))))
{
#line 1493 "platform"
R.Call(__setText_344, V.Undef, f_3337, R.Call(GL.c_String.Get(), V.Undef, R.GetI(e_3336, ((V)1))));
}
#line 1493 "platform"
break;
}
}
goto case 8;
case 8:
{
#line 1494 "platform"
{
V f_3338 = default;
#line 1494 "platform"
f_3338 = R.Get(document_384, KG.k__focus);
#line 1494 "platform"
if (R.T(f_3338))
{
#line 1494 "platform"
R.CallM(f_3338, KG.k_dispatchEvent, R.New(KeyboardEvent_83, ((V)"keydown"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_key, ((V)"Enter")).P(KG.k_code, ((V)"Enter")))));
#line 1494 "platform"
R.CallM(f_3338, KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1494 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
#line 1494 "platform"
break;
}
}
goto case 9;
case 9:
{
#line 1495 "platform"
{
#line 1495 "platform"
if (R.T(R.Get(document_384, KG.k__focus)))
{
#line 1495 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
#line 1495 "platform"
break;
}
}
goto case 10;
case 10:
{
#line 1496 "platform"
R.CallN(__resize_350, V.Undef, R.GetI(e_3336, ((V)1)), R.GetI(e_3336, ((V)2)), R.GetI(e_3336, ((V)3)), (R.T(_t4344 = R.GetI(e_3336, ((V)4))) ? _t4344 : ((V)0)), (R.T(_t4345 = R.GetI(e_3336, ((V)5))) ? _t4345 : ((V)0)), (R.T(_t4346 = R.GetI(e_3336, ((V)6))) ? _t4346 : ((V)0)), (R.T(_t4347 = R.GetI(e_3336, ((V)7))) ? _t4347 : ((V)0)));
#line 1496 "platform"
break;
}
goto case 11;
case 11:
{
#line 1497 "platform"
R.Call(__setVisible_351, V.Undef, V.Bool(!!R.T(R.GetI(e_3336, ((V)1)))));
#line 1497 "platform"
break;
}
break;
}
}
}
catch (Exception _ex4348)
{
V err_3339 = R.Caught(_ex4348);
#line 1498 "platform"
R.Call(__reportError_95, V.Undef, err_3339);
}
}
}
}
return V.Undef;
}));
#line 1499 "platform"
__resize_350 = R.Ctor(R.Fn("__resize", 7, (V th4349, V[] args4349) => {
V _t4350 = default, _t4351 = default;
V w_3340 = default;
V h_3341 = default;
V dpr_3342 = default;
V st_3343 = default;
V sr_3344 = default;
V sb_3345 = default;
V sl_3346 = default;
V ch_3347 = default;
w_3340 = R.Arg(args4349, 0);
h_3341 = R.Arg(args4349, 1);
dpr_3342 = R.Arg(args4349, 2);
st_3343 = R.Arg(args4349, 3);
sr_3344 = R.Arg(args4349, 4);
sb_3345 = R.Arg(args4349, 5);
sl_3346 = R.Arg(args4349, 6);
#line 1499 "platform"
ch_3347 = (R.T(_t4350 = (R.T(_t4351 = V.Bool(R.SNe(w_3340, __vw_3))) ? _t4351 : V.Bool(R.SNe(h_3341, __vh_4)))) ? _t4350 : V.Bool(R.SNe(dpr_3342, __dpr_5)));
#line 1499 "platform"
__vw_3 = w_3340;
#line 1499 "platform"
__vh_4 = h_3341;
#line 1499 "platform"
__dpr_5 = dpr_3342;
#line 1499 "platform"
__dprUI_261 = R.CallM(GL.c_Math.Get(), KG.k_min, ((V)3), dpr_3342);
#line 1499 "platform"
__safe_6 = ((V)JsObject.New().P(KG.k_t, st_3343).P(KG.k_r, sr_3344).P(KG.k_b, sb_3345).P(KG.k_l, sl_3346));
#line 1499 "platform"
if (R.SNe(((V)R.TypeOf(__safeArea_185)), ((V)"undefined")))
{
#line 1499 "platform"
R.Set(__safeArea_185, KG.k500_safe_u2darea_u2din, st_3343);
#line 1499 "platform"
R.Set(__safeArea_185, KG.k501_safe_u2darea_u2din, sr_3344);
#line 1499 "platform"
R.Set(__safeArea_185, KG.k502_safe_u2darea_u2din, sb_3345);
#line 1499 "platform"
R.Set(__safeArea_185, KG.k503_safe_u2darea_u2din, sl_3346);
}
#line 1499 "platform"
if ((R.SNe(((V)R.TypeOf(__mediaCache_167)), ((V)"undefined")) && R.T(R.Get(__mediaCache_167, KG.k_clear))))
{
#line 1499 "platform"
R.CallM(__mediaCache_167, KG.k_clear);
}
#line 1499 "platform"
__cssDirty_144 = V.True;
#line 1499 "platform"
R.Call(__touchDom_76, V.Undef);
#line 1499 "platform"
if (R.T(ch_3347))
{
#line 1499 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"resize")));
#line 1499 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"orientationchange")));
}
return V.Undef;
}));
#line 1500 "platform"
__setVisible_351 = R.Ctor(R.Fn("__setVisible", 1, (V th4352, V v_3348) => {
V nv_3349 = default;
#line 1500 "platform"
nv_3349 = (R.T(v_3348) ? ((V)"visible") : ((V)"hidden"));
#line 1500 "platform"
if (R.SEq(R.Get(document_384, KG.k_visibilityState), nv_3349))
{
#line 1500 "platform"
return V.Undef;
}
#line 1500 "platform"
R.Set(document_384, KG.k_visibilityState, nv_3349);
#line 1500 "platform"
R.CallM(document_384, KG.k_dispatchEvent, R.New(Event_78, ((V)"visibilitychange")));
#line 1500 "platform"
if (!R.T(v_3348))
{
#line 1500 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"pagehide")));
}
else
{
#line 1500 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"pageshow")));
}
return V.Undef;
}));
#line 1501 "platform"
__back_352 = R.Ctor(R.Fn("__back", 0, (V th4353) => {
#line 1501 "platform"
try
{
#line 1501 "platform"
return V.Bool(!!(R.T(R.Get(window_2, KG.k___gameBack)) && R.T(R.CallM(window_2, KG.k___gameBack))));
}
catch (Exception _ex4354)
{
V e_3350 = R.Caught(_ex4354);
#line 1501 "platform"
R.Call(__reportError_95, V.Undef, e_3350);
#line 1501 "platform"
return V.False;
}
return V.Undef;
}));
#line 1507 "platform"
__aflush_355 = R.Ctor(R.Fn("__aflush", 0, (V th4355) => {
V s_3351 = default;
#line 1507 "platform"
if (!R.T(R.Get(__aq_353, KG.k_length)))
{
#line 1507 "platform"
return V.Undef;
}
#line 1507 "platform"
s_3351 = R.CallM(GL.c_JSON.Get(), KG.k_stringify, __aq_353);
#line 1507 "platform"
__aq_353 = ((V)R.Arr());
#line 1507 "platform"
R.CallM(__H_1, KG.k_audio, s_3351);
return V.Undef;
}));
#line 1508 "platform"
__acmd_356 = R.Ctor(R.Fn("__acmd", 0, (V th4356, V[] args4356) => {
V a_3352 = default;
a_3352 = R.Rest(args4356, 0);
#line 1508 "platform"
R.CallM(__aq_353, KG.k_push, a_3352);
#line 1508 "platform"
if (R.Gt(R.Get(__aq_353, KG.k_length), ((V)400)))
{
#line 1508 "platform"
R.Call(__aflush_355, V.Undef);
}
return V.Undef;
}));
#line 1591 "platform"
__audioPoll_380 = R.Ctor(R.Fn("__audioPoll", 0, (V th4357) => {
V _t4363 = default, _t4364 = default;
V s_3478 = default;
V o_3479 = default;
#line 1591 "platform"
R.Call(__aflush_355, V.Undef);
#line 1591 "platform"
s_3478 = V.Undef;
#line 1591 "platform"
try
{
#line 1591 "platform"
s_3478 = R.CallM(__H_1, KG.k_audioPoll);
}
catch (Exception _ex4358)
{
V e_3480 = R.Caught(_ex4358);
#line 1591 "platform"
return V.Undef;
}
#line 1591 "platform"
if ((!R.T(s_3478) || R.SEq(s_3478, ((V)"{}"))))
{
#line 1591 "platform"
return V.Undef;
}
#line 1591 "platform"
o_3479 = V.Undef;
#line 1591 "platform"
try
{
#line 1591 "platform"
o_3479 = R.CallM(GL.c_JSON.Get(), KG.k_parse, s_3478);
}
catch (Exception _ex4359)
{
V e_3481 = R.Caught(_ex4359);
#line 1591 "platform"
return V.Undef;
}
#line 1592 "platform"
{
foreach (V _it4360 in R.ForIn(o_3479))
{
V k_3482 = default;
k_3482 = _it4360;
{
V r_3483 = default;
V el_3484 = default;
V v_3485 = default;
V ev_3486 = default;
#line 1592 "platform"
if (R.SEq(k_3482, ((V)"ended")))
{
#line 1592 "platform"
{
foreach (V _it4361 in R.Iter(R.Get(o_3479, KG.k_ended)))
{
V id_3487 = default;
id_3487 = _it4361;
{
V n_3488 = default;
#line 1592 "platform"
n_3488 = R.CallM(__audioEnd_371, KG.k_get, id_3487);
#line 1592 "platform"
if (R.T(n_3488))
{
#line 1592 "platform"
R.CallM(__audioEnd_371, KG.k_delete, id_3487);
#line 1592 "platform"
try
{
#line 1592 "platform"
R.CallM(n_3488, KG.k_dispatchEvent, R.New(Event_78, ((V)"ended")));
#line 1592 "platform"
if (R.SEq(((V)R.TypeOf(R.Get(n_3488, KG.k_onended))), ((V)"function")))
{
#line 1592 "platform"
R.CallM(n_3488, KG.k_onended, R.New(Event_78, ((V)"ended")));
}
}
catch (Exception _ex4362)
{
V e_3489 = R.Caught(_ex4362);
#line 1592 "platform"
R.Call(__reportError_95, V.Undef, e_3489);
}
}
}
}
}
#line 1592 "platform"
continue;
}
#line 1593 "platform"
r_3483 = R.CallM(__media_375, KG.k_get, R.Pos(k_3482));
#line 1593 "platform"
el_3484 = (R.T(_t4363 = r_3483) ? R.CallM(r_3483, KG.k_deref) : _t4363);
#line 1593 "platform"
if (!R.T(el_3484))
{
#line 1593 "platform"
continue;
}
#line 1593 "platform"
v_3485 = R.GetI(o_3479, k_3482);
#line 1593 "platform"
R.Set(el_3484, KG.k__ct, R.GetI(v_3485, ((V)0)));
#line 1593 "platform"
if (R.Gt(R.GetI(v_3485, ((V)1)), ((V)0)))
{
#line 1593 "platform"
R.Set(el_3484, KG.k__dur, R.GetI(v_3485, ((V)1)));
}
#line 1593 "platform"
ev_3486 = (R.T(_t4364 = R.GetI(v_3485, ((V)3))) ? _t4364 : ((V)""));
#line 1594 "platform"
{
foreach (V _it4365 in R.Iter(ev_3486))
{
V c_3490 = default;
c_3490 = _it4365;
{
#line 1594 "platform"
if (R.SEq(c_3490, ((V)"m")))
{
#line 1594 "platform"
R.Set(el_3484, KG.k_readyState, ((V)4));
#line 1594 "platform"
R.CallM(el_3484, KG.k_dispatchEvent, R.New(Event_78, ((V)"loadedmetadata")));
#line 1594 "platform"
R.CallM(el_3484, KG.k_dispatchEvent, R.New(Event_78, ((V)"loadeddata")));
#line 1594 "platform"
R.CallM(el_3484, KG.k_dispatchEvent, R.New(Event_78, ((V)"canplay")));
#line 1594 "platform"
R.CallM(el_3484, KG.k_dispatchEvent, R.New(Event_78, ((V)"canplaythrough")));
}
else
{
#line 1595 "platform"
if (R.SEq(c_3490, ((V)"p")))
{
#line 1595 "platform"
if (R.T(R.Get(el_3484, KG.k__playP)))
{
#line 1595 "platform"
R.CallM(R.Get(el_3484, KG.k__playP), KG.k_res);
#line 1595 "platform"
R.Set(el_3484, KG.k__playP, V.Null);
}
#line 1595 "platform"
R.CallM(el_3484, KG.k_dispatchEvent, R.New(Event_78, ((V)"play")));
#line 1595 "platform"
R.CallM(el_3484, KG.k_dispatchEvent, R.New(Event_78, ((V)"playing")));
}
else
{
#line 1596 "platform"
if (R.SEq(c_3490, ((V)"e")))
{
#line 1596 "platform"
R.Set(el_3484, KG.k__ended, V.True);
#line 1596 "platform"
R.Set(el_3484, KG.k__paused, V.True);
#line 1596 "platform"
R.CallM(el_3484, KG.k_dispatchEvent, R.New(Event_78, ((V)"pause")));
#line 1596 "platform"
R.CallM(el_3484, KG.k_dispatchEvent, R.New(Event_78, ((V)"ended")));
}
else
{
#line 1597 "platform"
if (R.SEq(c_3490, ((V)"x")))
{
#line 1597 "platform"
if (R.T(R.Get(el_3484, KG.k__playP)))
{
#line 1597 "platform"
R.CallM(R.Get(el_3484, KG.k__playP), KG.k_rej, R.New(DOMException_77, ((V)"failed to load"), ((V)"NotSupportedError")));
#line 1597 "platform"
R.Set(el_3484, KG.k__playP, V.Null);
}
#line 1597 "platform"
R.Set(el_3484, KG.k__paused, V.True);
#line 1597 "platform"
R.CallM(el_3484, KG.k__fireErr);
}
}
}
}
}
}
}
#line 1598 "platform"
R.CallM(el_3484, KG.k_dispatchEvent, R.New(Event_78, ((V)"timeupdate")));
}
}
}
return V.Undef;
}));
#line 1613 "platform"
__wsPoll_383 = R.Ctor(R.Fn("__wsPoll", 0, (V th4366) => {
V _t4370 = default, _t4371 = default;
V a_3509 = default;
#line 1613 "platform"
if (!R.T(R.Get(__ws_381, KG.k_size)))
{
#line 1613 "platform"
return V.Undef;
}
#line 1613 "platform"
a_3509 = V.Undef;
#line 1613 "platform"
try
{
#line 1613 "platform"
a_3509 = R.CallM(GL.c_JSON.Get(), KG.k_parse, R.CallM(__H_1, KG.k_wsPoll));
}
catch (Exception _ex4367)
{
V e_3510 = R.Caught(_ex4367);
#line 1613 "platform"
return V.Undef;
}
#line 1613 "platform"
{
foreach (V _it4368 in R.Iter(a_3509))
{
V id_3511 = default;
V e_3512 = default;
var _a4369 = R.ToArr(_it4368);
_t4370 = _a4369.At(0);
id_3511 = _t4370;
_t4371 = _a4369.At(1);
e_3512 = _t4371;
{
V w_3513 = default;
#line 1613 "platform"
w_3513 = R.CallM(__ws_381, KG.k_get, id_3511);
#line 1613 "platform"
if (R.T(w_3513))
{
#line 1613 "platform"
R.CallM(w_3513, KG.k__ev, e_3512);
}
}
}
}
return V.Undef;
}));
#line 1627 "platform"
__boot_387 = R.Ctor(R.Fn("__boot", 3, (V th4372, V html_3521, V href_3522, V isTest_3523) => {
V t0_3524 = default;
V frag_3525 = default;
V htmlEl_3526 = default;
V head_3527 = default;
V body_3528 = default;
#line 1627 "platform"
if (R.T(href_3522))
{
#line 1627 "platform"
__locHref_32 = href_3522;
}
#line 1627 "platform"
__isTest_31 = V.Bool(!!R.T(isTest_3523));
#line 1628 "platform"
t0_3524 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1629 "platform"
frag_3525 = R.Call(__parseHTML_126, V.Undef, R.Call(GL.c_String.Get(), V.Undef, html_3521));
#line 1630 "platform"
{
foreach (V _it4373 in R.Iter(frag_3525))
{
V n_3529 = default;
n_3529 = _it4373;
{
#line 1630 "platform"
R.CallM(document_384, KG.k_appendChild, n_3529);
}
}
}
#line 1631 "platform"
htmlEl_3526 = R.Get(document_384, KG.k_documentElement);
#line 1631 "platform"
if (!R.T(htmlEl_3526))
{
#line 1631 "platform"
htmlEl_3526 = R.CallM(document_384, KG.k_createElement, ((V)"html"));
#line 1631 "platform"
R.CallM(document_384, KG.k_appendChild, htmlEl_3526);
}
#line 1632 "platform"
head_3527 = R.CallM(R.Get(htmlEl_3526, KG.k_childNodes), KG.k_find, ((V)R.Fn("", 1, (V _ath4374, V n_3530) => {
return V.Bool(R.SEq(R.Get(n_3530, KG.k__tag), ((V)"head")));
})));
body_3528 = R.CallM(R.Get(htmlEl_3526, KG.k_childNodes), KG.k_find, ((V)R.Fn("", 1, (V _ath4375, V n_3531) => {
return V.Bool(R.SEq(R.Get(n_3531, KG.k__tag), ((V)"body")));
})));
#line 1633 "platform"
if (!R.T(head_3527))
{
#line 1633 "platform"
head_3527 = R.CallM(document_384, KG.k_createElement, ((V)"head"));
#line 1633 "platform"
R.CallM(htmlEl_3526, KG.k_insertBefore, head_3527, R.Get(htmlEl_3526, KG.k_firstChild));
}
#line 1633 "platform"
if (!R.T(body_3528))
{
#line 1633 "platform"
body_3528 = R.CallM(document_384, KG.k_createElement, ((V)"body"));
#line 1633 "platform"
R.CallM(htmlEl_3526, KG.k_appendChild, body_3528);
}
#line 1634 "platform"
R.Set(document_384, KG.k__head, head_3527);
#line 1634 "platform"
R.Set(document_384, KG.k__body, body_3528);
#line 1636 "platform"
R.Call(__walk_98, V.Undef, document_384, ((V)R.Fn("", 1, (V _ath4376, V e_3532) => {
#line 1636 "platform"
if (R.SEq(R.Get(e_3532, KG.k__tag), ((V)"script")))
{
#line 1636 "platform"
R.Set(e_3532, KG.k__ran, V.True);
}
return V.Undef;
})));
#line 1637 "platform"
__gameCanvasEl_258 = R.CallM(document_384, KG.k_getElementById, ((V)"cv"));
#line 1638 "platform"
R.Set(document_384, KG.k_readyState, ((V)"interactive"));
#line 1639 "platform"
R.CallM(__H_1, KG.k_log, ((V)0), R.Add(R.Add(((V)"WW_BOOT dom parsed in "), R.CallM(R.Sub(R.CallM(GL.c_performance.Get(), KG.k_now), t0_3524), KG.k_toFixed, ((V)1))), ((V)"ms")));
return V.Undef;
}));
#line 1642 "platform"
__bootDone_388 = R.Ctor(R.Fn("__bootDone", 0, (V th4377) => {
#line 1643 "platform"
R.CallM(document_384, KG.k_dispatchEvent, R.New(Event_78, ((V)"DOMContentLoaded"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1644 "platform"
R.Set(document_384, KG.k_readyState, ((V)"complete"));
#line 1645 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath4378) => {
#line 1645 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"load")));
#line 1645 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"pageshow")));
return V.Undef;
})), ((V)0));
#line 1646 "platform"
__booted_385 = V.True;
return V.Undef;
}));
#line 1650 "platform"
__frame_391 = R.Ctor(R.Fn("__frame", 0, (V th4379) => {
V P_3533 = default;
V t_3534 = default;
V t2_3535 = default;
V uiChanged_3536 = default;
V g_3537 = default;
V gc_3538 = default;
#line 1650 "platform"
R.PostInc(ref __frameNo_386, 1);
#line 1650 "platform"
__nowMs_260 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1650 "platform"
P_3533 = __prof_390;
#line 1650 "platform"
t_3534 = R.CallM(GL.c_performance.Get(), KG.k_now);
t2_3535 = V.Undef;
#line 1651 "platform"
try
{
#line 1651 "platform"
R.Call(__runTimers_15, V.Undef);
}
catch (Exception _ex4380)
{
V e_3539 = R.Caught(_ex4380);
#line 1651 "platform"
R.Call(__reportError_95, V.Undef, e_3539);
}
#line 1652 "platform"
R.Call(__stepFling_341, V.Undef);
#line 1653 "platform"
t2_3535 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1653 "platform"
R.Set(P_3533, KG.k_timers, R.Sub(t2_3535, t_3534));
#line 1653 "platform"
t_3534 = t2_3535;
#line 1654 "platform"
try
{
#line 1654 "platform"
R.Call(__runRaf_18, V.Undef, R.CallM(GL.c_performance.Get(), KG.k_now));
}
catch (Exception _ex4381)
{
V e_3540 = R.Caught(_ex4381);
#line 1654 "platform"
R.Call(__reportError_95, V.Undef, e_3540);
}
#line 1655 "platform"
t2_3535 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1655 "platform"
R.Set(P_3533, KG.k_raf, R.Sub(t2_3535, t_3534));
#line 1655 "platform"
t_3534 = t2_3535;
#line 1656 "platform"
try
{
#line 1656 "platform"
R.Call(__audioPoll_380, V.Undef);
}
catch (Exception _ex4382)
{
V e_3541 = R.Caught(_ex4382);
#line 1656 "platform"
R.Call(__reportError_95, V.Undef, e_3541);
}
#line 1657 "platform"
try
{
#line 1657 "platform"
R.Call(__wsPoll_383, V.Undef);
}
catch (Exception _ex4383)
{
V e_3542 = R.Caught(_ex4383);
#line 1657 "platform"
R.Call(__reportError_95, V.Undef, e_3542);
}
#line 1658 "platform"
uiChanged_3536 = V.False;
#line 1659 "platform"
try
{
#line 1659 "platform"
uiChanged_3536 = R.Call(__renderUI_283, V.Undef, V.False);
#line 1659 "platform"
if (R.T(__selPopup_318))
{
#line 1659 "platform"
R.Call(__paintSelPopup_348, V.Undef, __uiCtx_256);
#line 1659 "platform"
uiChanged_3536 = V.True;
}
}
catch (Exception _ex4384)
{
V e_3543 = R.Caught(_ex4384);
#line 1659 "platform"
R.Call(__reportError_95, V.Undef, e_3543);
}
#line 1660 "platform"
t2_3535 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1660 "platform"
R.Set(P_3533, KG.k_ui, R.Sub(t2_3535, t_3534));
#line 1660 "platform"
t_3534 = t2_3535;
#line 1661 "platform"
R.Call(__flushCanvas_50, V.Undef);
#line 1661 "platform"
R.Call(__aflush_355, V.Undef);
#line 1662 "platform"
R.Set(P_3533, KG.k_flush, R.Sub(R.CallM(GL.c_performance.Get(), KG.k_now), t_3534));
#line 1662 "platform"
R.PostIncM(P_3533, KG.k_n, 1);
#line 1663 "platform"
g_3537 = __gameRect_284;
gc_3538 = __gameCanvasEl_258;
#line 1665 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add((R.T(gc_3538) ? R.Get(gc_3538, KG.k__cid) : ((V)0)), ((V)",")), (R.T(g_3537) ? R.GetI(g_3537, ((V)0)) : ((V)0))), ((V)",")), (R.T(g_3537) ? R.GetI(g_3537, ((V)1)) : ((V)0))), ((V)",")), (R.T(g_3537) ? R.GetI(g_3537, ((V)2)) : ((V)0))), ((V)",")), (R.T(g_3537) ? R.GetI(g_3537, ((V)3)) : ((V)0))), ((V)",")), (R.T(__uiCanvas_255) ? R.Get(__uiCanvas_255, KG.k__cid) : ((V)0))), ((V)",")), (R.T(uiChanged_3536) ? ((V)1) : ((V)0))), ((V)",")), ((((R.T(gc_3538) && R.T(R.Get(gc_3538, KG.k__cs))) && R.SNe(R.Get(R.Get(gc_3538, KG.k__cs), KG.k_display), ((V)"none"))) && R.T(g_3537)) ? ((V)1) : ((V)0)));
return V.Undef;
}));
#line 1667 "platform"
__evalJSON_392 = R.Ctor(R.Fn("__evalJSON", 1, (V th4385, V src_3544) => {
V _t4388 = default, _t4389 = default;
#line 1667 "platform"
try
{
V r_3545 = default;
#line 1667 "platform"
r_3545 = R.Call(R.Seq(((V)0), GL.c_eval.Get()), V.Undef, src_3544);
#line 1667 "platform"
if ((R.T(r_3545) && R.SEq(((V)R.TypeOf(R.Get(r_3545, KG.k_then))), ((V)"function"))))
{
#line 1667 "platform"
return R.CallM(GL.c_JSON.Get(), KG.k_stringify, ((V)JsObject.New().P(KG.k_pending, V.True)));
}
#line 1667 "platform"
return R.CallM(GL.c_JSON.Get(), KG.k_stringify, ((V)JsObject.New().P(KG.k_ok, V.True).P(KG.k_v, ((r_3545).IsUndef ? V.Null : r_3545))), ((V)R.Fn("", 2, (V _ath4386, V k_3546, V v_3547) => {
return (R.SEq(((V)R.TypeOf(v_3547)), ((V)"function")) ? V.Undef : (R.InstOf(v_3547, Element_109) ? R.Add(R.Add(R.Add(((V)"<"), R.Get(v_3547, KG.k__tag)), (R.T(R.Get(v_3547, KG.k_id)) ? R.Add(((V)"#"), R.Get(v_3547, KG.k_id)) : ((V)""))), ((V)">")) : v_3547));
})));
}
catch (Exception _ex4387)
{
V e_3548 = R.Caught(_ex4387);
#line 1667 "platform"
return R.CallM(GL.c_JSON.Get(), KG.k_stringify, ((V)JsObject.New().P(KG.k_ok, V.False).P(KG.k_err, R.Call(GL.c_String.Get(), V.Undef, (R.T(_t4388 = (R.T(_t4389 = e_3548) ? R.Get(e_3548, KG.k_stack) : _t4389)) ? _t4388 : e_3548)))));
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
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"innerWidth"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4390) => {
#line 8 "platform"
return __vw_3;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 9 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"innerHeight"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4391) => {
#line 9 "platform"
return __vh_4;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 10 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"outerWidth"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4392) => {
#line 10 "platform"
return __vw_3;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 11 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"outerHeight"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4393) => {
#line 11 "platform"
return __vh_4;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 12 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"devicePixelRatio"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4394) => {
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
R.Set(GL.c_globalThis.Get(), KG.k_scrollTo, ((V)R.Ctor(R.Fn("", 0, (V th4395) => {
return V.Undef;
}))));
#line 13 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_scrollBy, ((V)R.Ctor(R.Fn("", 0, (V th4396) => {
return V.Undef;
}))));
#line 15 "platform"
R.Call(((V)R.Ctor(R.Fn("", 0, (V th4397) => {
V fmt_393 = default;
#line 15 "platform"
fmt_393 = ((V)R.Fn("fmt", 1, (V _ath4398, V a_394) => {
return R.CallM(R.CallM(a_394, KG.k_map, ((V)R.Fn("", 1, (V _ath4399, V x_395) => {
V _t4400 = default;
#line 15 "platform"
if (R.SEq(((V)R.TypeOf(x_395)), ((V)"string")))
{
#line 15 "platform"
return x_395;
}
#line 15 "platform"
if (R.InstOf(x_395, GL.c_Error.Get()))
{
#line 15 "platform"
return (R.T(_t4400 = R.Get(x_395, KG.k_stack)) ? _t4400 : R.Call(GL.c_String.Get(), V.Undef, x_395));
}
#line 15 "platform"
try
{
#line 15 "platform"
return R.CallM(GL.c_JSON.Get(), KG.k_stringify, x_395);
}
catch (Exception _ex4401)
{
V e_396 = R.Caught(_ex4401);
#line 15 "platform"
return R.Call(GL.c_String.Get(), V.Undef, x_395);
}
return V.Undef;
}))), KG.k_join, ((V)" "));
}));
#line 16 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_console, ((V)JsObject.New().P(KG.k_log, R.Fn("log", 0, (V _ath4402, V[] args4402) => {
V a_397 = default;
a_397 = R.Rest(args4402, 0);
return R.CallM(__H_1, KG.k_log, ((V)0), R.Call(fmt_393, V.Undef, a_397));
})).P(KG.k_info, R.Fn("info", 0, (V _ath4403, V[] args4403) => {
V a_398 = default;
a_398 = R.Rest(args4403, 0);
return R.CallM(__H_1, KG.k_log, ((V)0), R.Call(fmt_393, V.Undef, a_398));
})).P(KG.k_debug, R.Fn("debug", 0, (V _ath4404) => {
return V.Undef;
})).P(KG.k_warn, R.Fn("warn", 0, (V _ath4405, V[] args4405) => {
V a_399 = default;
a_399 = R.Rest(args4405, 0);
return R.CallM(__H_1, KG.k_log, ((V)1), R.Call(fmt_393, V.Undef, a_399));
})).P(KG.k_error, R.Fn("error", 0, (V _ath4406, V[] args4406) => {
V a_400 = default;
a_400 = R.Rest(args4406, 0);
return R.CallM(__H_1, KG.k_log, ((V)2), R.Call(fmt_393, V.Undef, a_400));
})).P(KG.k_trace, R.Fn("trace", 0, (V _ath4407) => {
return V.Undef;
})).P(KG.k_assert, R.Fn("assert", 1, (V _ath4408, V[] args4408) => {
V c_401 = default;
V a_402 = default;
c_401 = R.Arg(args4408, 0);
a_402 = R.Rest(args4408, 1);
#line 16 "platform"
if (!R.T(c_401))
{
#line 16 "platform"
R.CallM(__H_1, KG.k_log, ((V)2), R.Add(((V)"Assertion failed "), R.Call(fmt_393, V.Undef, a_402)));
}
return V.Undef;
})).P(KG.k_time, R.Fn("time", 0, (V _ath4409) => {
return V.Undef;
})).P(KG.k_timeEnd, R.Fn("timeEnd", 0, (V _ath4410) => {
return V.Undef;
})).P(KG.k_group, R.Fn("group", 0, (V _ath4411) => {
return V.Undef;
})).P(KG.k_groupEnd, R.Fn("groupEnd", 0, (V _ath4412) => {
return V.Undef;
})).P(KG.k_table, R.Fn("table", 0, (V _ath4413, V[] args4413) => {
V a_403 = default;
a_403 = R.Rest(args4413, 0);
return R.CallM(__H_1, KG.k_log, ((V)0), R.Call(fmt_393, V.Undef, a_403));
}))));
return V.Undef;
}))), V.Undef);
#line 18 "platform"
__t0_7 = R.CallM(__H_1, KG.k_now);
#line 19 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_performance, ((V)JsObject.New().P(KG.k_now, R.Fn("now", 0, (V _ath4414) => {
return R.Sub(R.CallM(__H_1, KG.k_now), __t0_7);
})).P(KG.k_timeOrigin, R.CallM(GL.c_Date.Get(), KG.k_now)).P(KG.k_mark, R.Ctor(R.Fn("mark", 0, (V th4415) => {
return V.Undef;
}))).P(KG.k_measure, R.Ctor(R.Fn("measure", 0, (V th4416) => {
return V.Undef;
}))).P(KG.k_getEntriesByName, R.Ctor(R.Fn("getEntriesByName", 0, (V th4417) => {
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
R.Set(GL.c_globalThis.Get(), KG.k_setTimeout, ((V)R.Fn("", 2, (V _ath4418, V[] args4418) => {
V fn_423 = default;
V ms_424 = default;
V a_425 = default;
fn_423 = R.Arg(args4418, 0);
ms_424 = R.Arg(args4418, 1);
a_425 = R.Rest(args4418, 2);
return R.Call(__addTimer_14, V.Undef, fn_423, ms_424, a_425, V.False);
})));
#line 27 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_setInterval, ((V)R.Fn("", 2, (V _ath4419, V[] args4419) => {
V fn_426 = default;
V ms_427 = default;
V a_428 = default;
fn_426 = R.Arg(args4419, 0);
ms_427 = R.Arg(args4419, 1);
a_428 = R.Rest(args4419, 2);
return R.Call(__addTimer_14, V.Undef, fn_426, ms_427, a_428, V.True);
})));
#line 28 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_clearTimeout, R.Set(GL.c_globalThis.Get(), KG.k_clearInterval, ((V)R.Fn("", 1, (V _ath4420, V id_429) => {
V t_430 = default;
#line 28 "platform"
t_430 = R.CallM(__timers_9, KG.k_get, id_429);
#line 28 "platform"
if (R.T(t_430))
{
#line 28 "platform"
R.Set(t_430, KG.k_dead, V.True);
#line 28 "platform"
R.CallM(__timers_9, KG.k_delete, id_429);
}
return V.Undef;
}))));
#line 29 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_queueMicrotask, ((V)R.Fn("", 1, (V _ath4421, V fn_431) => {
return R.CallM(R.CallM(GL.c_Promise.Get(), KG.k_resolve), KG.k_then, fn_431);
})));
#line 30 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_requestIdleCallback, ((V)R.Fn("", 1, (V _ath4422, V fn_432) => {
return R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath4423) => {
return R.Call(fn_432, V.Undef, ((V)JsObject.New().P(KG.k_didTimeout, V.False).P(KG.k_timeRemaining, R.Fn("timeRemaining", 0, (V _ath4424) => {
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
R.Set(GL.c_globalThis.Get(), KG.k_requestAnimationFrame, ((V)R.Fn("", 1, (V _ath4425, V fn_437) => {
V id_438 = default;
#line 33 "platform"
id_438 = R.PostInc(ref __rafSeq_16, 1);
#line 33 "platform"
R.CallM(__rafs_17, KG.k_set, id_438, fn_437);
#line 33 "platform"
return id_438;
return V.Undef;
})));
#line 34 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_cancelAnimationFrame, ((V)R.Fn("", 1, (V _ath4426, V id_439) => {
#line 34 "platform"
R.CallM(__rafs_17, KG.k_delete, id_439);
return V.Undef;
})));
#line 35 "platform"
#line 37 "platform"
__B64_19 = ((V)"ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/");
#line 37 "platform"
__B64R_20 = R.CallM(R.New(GL.c_Int16Array.Get(), ((V)256)), KG.k_fill, ((V)(-1)));
#line 37 "platform"
{
V i_444 = default;
i_444 = ((V)0);
for (; R.Lt(i_444, ((V)64)); R.PostInc(ref i_444, 1))
{
#line 37 "platform"
R.SetI(__B64R_20, R.CallM(__B64_19, KG.k_charCodeAt, i_444), i_444);
}
}
#line 37 "platform"
R.SetI(__B64R_20, ((V)45), ((V)62));
#line 37 "platform"
R.SetI(__B64R_20, ((V)95), ((V)63));
#line 38 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_atob, ((V)R.Ctor(R.Fn("", 1, (V th4427, V s_445) => {
V bytes_446 = default;
V out_447 = default;
V CH_448 = default;
#line 38 "platform"
s_445 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, s_445), KG.k_replace, ((V)R.Re("[\\t\\n\\f\\r ]+", "g")), ((V)""));
#line 38 "platform"
if (R.SEq(R.Mod(R.Get(s_445, KG.k_length), ((V)4)), ((V)0)))
{
#line 38 "platform"
s_445 = R.CallM(s_445, KG.k_replace, ((V)R.Re("==?$", "")), ((V)""));
}
#line 38 "platform"
if ((R.SEq(R.Mod(R.Get(s_445, KG.k_length), ((V)4)), ((V)1)) || R.T(R.CallM(((V)R.Re("[^A-Za-z0-9+/]", "")), KG.k_test, s_445))))
{
#line 38 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"Invalid character"), ((V)"InvalidCharacterError")));
}
#line 38 "platform"
bytes_446 = R.Call(__b64bytes_21, V.Undef, s_445);
#line 38 "platform"
out_447 = ((V)"");
#line 38 "platform"
CH_448 = ((V)8192);
#line 38 "platform"
{
V i_449 = default;
i_449 = ((V)0);
for (; R.Lt(i_449, R.Get(bytes_446, KG.k_length)); i_449 = R.Add(i_449, CH_448))
{
#line 38 "platform"
out_447 = R.Add(out_447, R.CallM(R.Get(GL.c_String.Get(), KG.k_fromCharCode), KG.k_apply, V.Null, R.CallM(bytes_446, KG.k_subarray, i_449, R.Add(i_449, CH_448))));
}
}
#line 38 "platform"
return out_447;
return V.Undef;
}))));
#line 39 "platform"
#line 40 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_btoa, ((V)R.Ctor(R.Fn("", 1, (V th4428, V s_457) => {
V out_458 = default;
V i_459 = default;
V r_460 = default;
#line 40 "platform"
s_457 = R.Call(GL.c_String.Get(), V.Undef, s_457);
#line 40 "platform"
out_458 = ((V)"");
#line 40 "platform"
i_459 = ((V)0);
#line 40 "platform"
{
for (; R.Lt(R.Add(i_459, ((V)2)), R.Get(s_457, KG.k_length)); i_459 = R.Add(i_459, ((V)3)))
{
V n_461 = default;
#line 40 "platform"
n_461 = R.BitOr(R.BitOr(R.Shl(R.CallM(s_457, KG.k_charCodeAt, i_459), ((V)16)), R.Shl(R.CallM(s_457, KG.k_charCodeAt, R.Add(i_459, ((V)1))), ((V)8))), R.CallM(s_457, KG.k_charCodeAt, R.Add(i_459, ((V)2))));
#line 40 "platform"
if (R.T(R.UShr(n_461, ((V)24))))
{
#line 40 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"Invalid character"), ((V)"InvalidCharacterError")));
}
#line 40 "platform"
out_458 = R.Add(out_458, R.Add(R.Add(R.Add(R.GetI(__B64_19, R.BitAnd(R.Shr(n_461, ((V)18)), ((V)63))), R.GetI(__B64_19, R.BitAnd(R.Shr(n_461, ((V)12)), ((V)63)))), R.GetI(__B64_19, R.BitAnd(R.Shr(n_461, ((V)6)), ((V)63)))), R.GetI(__B64_19, R.BitAnd(n_461, ((V)63)))));
}
}
#line 40 "platform"
r_460 = R.Sub(R.Get(s_457, KG.k_length), i_459);
#line 40 "platform"
if (R.SEq(r_460, ((V)1)))
{
V n_462 = default;
#line 40 "platform"
n_462 = R.Shl(R.CallM(s_457, KG.k_charCodeAt, i_459), ((V)16));
#line 40 "platform"
out_458 = R.Add(out_458, R.Add(R.Add(R.GetI(__B64_19, R.BitAnd(R.Shr(n_462, ((V)18)), ((V)63))), R.GetI(__B64_19, R.BitAnd(R.Shr(n_462, ((V)12)), ((V)63)))), ((V)"==")));
}
else
{
#line 40 "platform"
if (R.SEq(r_460, ((V)2)))
{
V n_463 = default;
#line 40 "platform"
n_463 = R.BitOr(R.Shl(R.CallM(s_457, KG.k_charCodeAt, i_459), ((V)16)), R.Shl(R.CallM(s_457, KG.k_charCodeAt, R.Add(i_459, ((V)1))), ((V)8)));
#line 40 "platform"
out_458 = R.Add(out_458, R.Add(R.Add(R.Add(R.GetI(__B64_19, R.BitAnd(R.Shr(n_463, ((V)18)), ((V)63))), R.GetI(__B64_19, R.BitAnd(R.Shr(n_463, ((V)12)), ((V)63)))), R.GetI(__B64_19, R.BitAnd(R.Shr(n_463, ((V)6)), ((V)63)))), ((V)"=")));
}
}
#line 40 "platform"
return out_458;
return V.Undef;
}))));
#line 41 "platform"
{
V _par4429 = V.Undef;
JsFunction _cls4429 = R.Class(R.Fn("TextEncoder", 0, (V th4429, V[] a4429) => V.Undef), _par4429);
R.Method(_cls4429, false, KG.k_encode, R.Fn("encode", 1, (V th4430, V s_464) => {
V out_465 = default;
#line 41 "platform"
s_464 = R.Call(GL.c_String.Get(), V.Undef, s_464);
#line 41 "platform"
out_465 = ((V)R.Arr());
#line 41 "platform"
{
foreach (V _it4431 in R.Iter(s_464))
{
V ch_466 = default;
ch_466 = _it4431;
{
V c_467 = default;
#line 41 "platform"
c_467 = R.CallM(ch_466, KG.k_codePointAt, ((V)0));
#line 41 "platform"
if (R.Lt(c_467, ((V)128)))
{
#line 41 "platform"
R.CallM(out_465, KG.k_push, c_467);
}
else
{
#line 41 "platform"
if (R.Lt(c_467, ((V)2048)))
{
#line 41 "platform"
R.CallM(out_465, KG.k_push, R.BitOr(((V)192), R.Shr(c_467, ((V)6))), R.BitOr(((V)128), R.BitAnd(c_467, ((V)63))));
}
else
{
#line 41 "platform"
if (R.Lt(c_467, ((V)65536)))
{
#line 41 "platform"
R.CallM(out_465, KG.k_push, R.BitOr(((V)224), R.Shr(c_467, ((V)12))), R.BitOr(((V)128), R.BitAnd(R.Shr(c_467, ((V)6)), ((V)63))), R.BitOr(((V)128), R.BitAnd(c_467, ((V)63))));
}
else
{
#line 41 "platform"
R.CallM(out_465, KG.k_push, R.BitOr(((V)240), R.Shr(c_467, ((V)18))), R.BitOr(((V)128), R.BitAnd(R.Shr(c_467, ((V)12)), ((V)63))), R.BitOr(((V)128), R.BitAnd(R.Shr(c_467, ((V)6)), ((V)63))), R.BitOr(((V)128), R.BitAnd(c_467, ((V)63))));
}
}
}
}
}
}
#line 41 "platform"
return R.New(GL.c_Uint8Array.Get(), out_465);
return V.Undef;
}));
TextEncoder_22 = _cls4429;
}
#line 42 "platform"
{
V _par4432 = V.Undef;
JsFunction _cls4432 = R.Class(R.Fn("TextDecoder", 0, (V th4432, V[] a4432) => V.Undef), _par4432);
R.Method(_cls4432, false, KG.k_decode, R.Fn("decode", 1, (V th4433, V b_468) => {
V _t4434 = default;
V u_469 = default;
V s_470 = default;
V i_471 = default;
#line 42 "platform"
if (!R.T(b_468))
{
#line 42 "platform"
return ((V)"");
}
#line 42 "platform"
u_469 = (R.InstOf(b_468, GL.c_Uint8Array.Get()) ? b_468 : R.New(GL.c_Uint8Array.Get(), (R.T(_t4434 = R.Get(b_468, KG.k_buffer)) ? _t4434 : b_468)));
#line 42 "platform"
s_470 = ((V)"");
i_471 = ((V)0);
#line 42 "platform"
while (R.Lt(i_471, R.Get(u_469, KG.k_length)))
{
V c_472 = default;
#line 42 "platform"
c_472 = R.GetI(u_469, R.PostInc(ref i_471, 1));
#line 42 "platform"
if (R.Ge(c_472, ((V)240)))
{
#line 42 "platform"
c_472 = R.BitOr(R.BitOr(R.BitOr(R.Shl(R.BitAnd(c_472, ((V)7)), ((V)18)), R.Shl(R.BitAnd(R.GetI(u_469, R.PostInc(ref i_471, 1)), ((V)63)), ((V)12))), R.Shl(R.BitAnd(R.GetI(u_469, R.PostInc(ref i_471, 1)), ((V)63)), ((V)6))), R.BitAnd(R.GetI(u_469, R.PostInc(ref i_471, 1)), ((V)63)));
}
else
{
#line 42 "platform"
if (R.Ge(c_472, ((V)224)))
{
#line 42 "platform"
c_472 = R.BitOr(R.BitOr(R.Shl(R.BitAnd(c_472, ((V)15)), ((V)12)), R.Shl(R.BitAnd(R.GetI(u_469, R.PostInc(ref i_471, 1)), ((V)63)), ((V)6))), R.BitAnd(R.GetI(u_469, R.PostInc(ref i_471, 1)), ((V)63)));
}
else
{
#line 42 "platform"
if (R.Ge(c_472, ((V)192)))
{
#line 42 "platform"
c_472 = R.BitOr(R.Shl(R.BitAnd(c_472, ((V)31)), ((V)6)), R.BitAnd(R.GetI(u_469, R.PostInc(ref i_471, 1)), ((V)63)));
}
}
}
#line 42 "platform"
s_470 = R.Add(s_470, R.CallM(GL.c_String.Get(), KG.k_fromCodePoint, c_472));
}
#line 42 "platform"
return s_470;
return V.Undef;
}));
TextDecoder_23 = _cls4432;
}
#line 43 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_TextEncoder, TextEncoder_22);
#line 43 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_TextDecoder, TextDecoder_23);
#line 44 "platform"
if (R.SNe(((V)R.TypeOf(GL.c_structuredClone.TypeofGet())), ((V)"function")))
{
#line 44 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_structuredClone, ((V)R.Fn("", 1, (V _ath4435, V v_473) => {
return ((v_473).IsUndef ? V.Undef : R.CallM(GL.c_JSON.Get(), KG.k_parse, R.CallM(GL.c_JSON.Get(), KG.k_stringify, v_473)));
})));
}
#line 46 "platform"
{
V _par4436 = V.Undef;
JsFunction _cls4436 = R.Class(R.Fn("Blob", 2, (V th4437, V[] args4437) => {
V _t4438 = default, _t4439 = default, _t4441 = default;
V parts_474 = default;
V opt_475 = default;
V bufs_476 = default;
V n_477 = default;
V all_478 = default;
V o_479 = default;
parts_474 = R.Arg(args4437, 0);
opt_475 = R.Arg(args4437, 1);
#line 46 "platform"
R.Set(th4437, KG.k_type, (R.T(_t4438 = (R.T(_t4439 = opt_475) ? R.Get(opt_475, KG.k_type) : _t4439)) ? _t4438 : ((V)"")));
#line 46 "platform"
bufs_476 = ((V)R.Arr());
#line 46 "platform"
n_477 = ((V)0);
#line 46 "platform"
{
foreach (V _it4440 in R.Iter((R.T(_t4441 = parts_474) ? _t4441 : ((V)R.Arr()))))
{
V p_480 = default;
p_480 = _it4440;
{
V u_481 = default;
#line 46 "platform"
u_481 = V.Undef;
#line 46 "platform"
if (R.SEq(((V)R.TypeOf(p_480)), ((V)"string")))
{
#line 46 "platform"
u_481 = R.CallM(R.New(TextEncoder_22), KG.k_encode, p_480);
}
else
{
#line 46 "platform"
if (R.InstOf(p_480, Blob_24))
{
#line 46 "platform"
u_481 = R.Get(p_480, KG.k__u);
}
else
{
#line 46 "platform"
if (R.InstOf(p_480, GL.c_ArrayBuffer.Get()))
{
#line 46 "platform"
u_481 = R.New(GL.c_Uint8Array.Get(), p_480);
}
else
{
#line 46 "platform"
if (R.T(R.CallM(GL.c_ArrayBuffer.Get(), KG.k_isView, p_480)))
{
#line 46 "platform"
u_481 = R.New(GL.c_Uint8Array.Get(), R.Get(p_480, KG.k_buffer), R.Get(p_480, KG.k_byteOffset), R.Get(p_480, KG.k_byteLength));
}
else
{
#line 46 "platform"
u_481 = R.CallM(R.New(TextEncoder_22), KG.k_encode, R.Call(GL.c_String.Get(), V.Undef, p_480));
}
}
}
}
#line 46 "platform"
R.CallM(bufs_476, KG.k_push, u_481);
#line 46 "platform"
n_477 = R.Add(n_477, R.Get(u_481, KG.k_length));
}
}
}
#line 46 "platform"
all_478 = R.New(GL.c_Uint8Array.Get(), n_477);
#line 46 "platform"
o_479 = ((V)0);
#line 46 "platform"
{
foreach (V _it4442 in R.Iter(bufs_476))
{
V u_482 = default;
u_482 = _it4442;
{
#line 46 "platform"
R.CallM(all_478, KG.k_set, u_482, o_479);
#line 46 "platform"
o_479 = R.Add(o_479, R.Get(u_482, KG.k_length));
}
}
}
#line 46 "platform"
R.Set(th4437, KG.k__u, all_478);
#line 46 "platform"
R.Set(th4437, KG.k_size, n_477);
return V.Undef;
}), _par4436);
R.Method(_cls4436, false, KG.k_arrayBuffer, R.Fn("arrayBuffer", 0, (V th4443) => {
#line 47 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, R.Get(R.CallM(R.Get(th4443, KG.k__u), KG.k_slice), KG.k_buffer));
return V.Undef;
}));
R.Method(_cls4436, false, KG.k_text, R.Fn("text", 0, (V th4444) => {
#line 47 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, R.CallM(R.New(TextDecoder_23), KG.k_decode, R.Get(th4444, KG.k__u)));
return V.Undef;
}));
R.Method(_cls4436, false, KG.k_slice, R.Fn("slice", 3, (V th4445, V a_483, V b_484, V t_485) => {
V _t4446 = default;
V x_486 = default;
#line 47 "platform"
x_486 = R.New(Blob_24, ((V)R.Arr()), ((V)JsObject.New().P(KG.k_type, (R.T(_t4446 = t_485) ? _t4446 : R.Get(th4445, KG.k_type)))));
#line 47 "platform"
R.Set(x_486, KG.k__u, R.CallM(R.Get(th4445, KG.k__u), KG.k_slice, a_483, b_484));
#line 47 "platform"
R.Set(x_486, KG.k_size, R.Get(R.Get(x_486, KG.k__u), KG.k_length));
#line 47 "platform"
return x_486;
return V.Undef;
}));
Blob_24 = _cls4436;
}
#line 48 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_Blob, Blob_24);
#line 48 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_File, ((Func<V>)(() => { V _par4449 = Blob_24; JsFunction _cls4449 = R.Class(R.Fn("File", 3, (V th4450, V[] args4450) => {
V p_488 = default;
V name_489 = default;
V o_490 = default;
p_488 = R.Arg(args4450, 0);
name_489 = R.Arg(args4450, 1);
o_490 = R.Arg(args4450, 2);
#line 48 "platform"
R.SuperCall(_par4449, th4450, p_488, o_490);
#line 48 "platform"
R.Set(th4450, KG.k_name, name_489);
return V.Undef;
}), _par4449); _t4447 = _cls4449; _t4448 = _cls4449; return _t4448; }))());
#line 49 "platform"
__blobUrls_25 = R.New(GL.c_Map.Get());
#line 49 "platform"
__blobSeq_26 = ((V)1);
#line 50 "platform"
{
V _par4451 = V.Undef;
JsFunction _cls4451 = R.Class(R.Fn("URLImpl", 2, (V th4452, V[] args4452) => {
V _t4453 = default, _t4454 = default, _t4455 = default, _t4456 = default, _t4457 = default, _t4458 = default;
V u_491 = default;
V base_492 = default;
V m_493 = default;
u_491 = R.Arg(args4452, 0);
base_492 = R.Arg(args4452, 1);
#line 50 "platform"
u_491 = R.Call(GL.c_String.Get(), V.Undef, u_491);
#line 50 "platform"
if ((R.T(base_492) && !R.T(R.CallM(((V)R.Re("^[a-z]+:", "i")), KG.k_test, u_491))))
{
V b_494 = default;
#line 50 "platform"
b_494 = R.Call(GL.c_String.Get(), V.Undef, base_492);
#line 50 "platform"
u_491 = R.Add(R.CallM(b_494, KG.k_replace, ((V)R.Re("[^/]*$", "")), ((V)"")), u_491);
}
#line 50 "platform"
R.Set(th4452, KG.k_href, u_491);
#line 50 "platform"
m_493 = R.CallM(((V)R.Re("^([a-z][a-z0-9+.-]*:)(\\/\\/([^/?#]*))?([^?#]*)(\\?[^#]*)?(#.*)?$", "i")), KG.k_exec, u_491);
#line 50 "platform"
if (!R.T(m_493))
{
#line 50 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"Invalid URL")));
}
#line 50 "platform"
R.Set(th4452, KG.k_protocol, R.GetI(m_493, ((V)1)));
#line 50 "platform"
R.Set(th4452, KG.k_host, (R.T(_t4453 = R.GetI(m_493, ((V)3))) ? _t4453 : ((V)"")));
#line 50 "platform"
R.Set(th4452, KG.k_hostname, R.CallM(R.Get(th4452, KG.k_host), KG.k_replace, ((V)R.Re(":\\d+$", "")), ((V)"")));
#line 50 "platform"
R.Set(th4452, KG.k_port, (R.T(_t4454 = R.GetI((R.T(_t4455 = R.CallM(((V)R.Re(":(\\d+)$", "")), KG.k_exec, R.Get(th4452, KG.k_host))) ? _t4455 : ((V)R.Arr())), ((V)1))) ? _t4454 : ((V)"")));
#line 50 "platform"
R.Set(th4452, KG.k_pathname, (R.T(_t4456 = R.GetI(m_493, ((V)4))) ? _t4456 : ((V)"/")));
#line 50 "platform"
R.Set(th4452, KG.k_search, (R.T(_t4457 = R.GetI(m_493, ((V)5))) ? _t4457 : ((V)"")));
#line 50 "platform"
R.Set(th4452, KG.k_hash, (R.T(_t4458 = R.GetI(m_493, ((V)6))) ? _t4458 : ((V)"")));
#line 50 "platform"
R.Set(th4452, KG.k_origin, (R.SEq(R.Get(th4452, KG.k_protocol), ((V)"file:")) ? ((V)"null") : R.Add(R.Add(R.Get(th4452, KG.k_protocol), ((V)"//")), R.Get(th4452, KG.k_host))));
#line 50 "platform"
R.Set(th4452, KG.k_searchParams, R.New(URLSearchParams_28, R.Get(th4452, KG.k_search)));
return V.Undef;
}), _par4451);
R.Method(_cls4451, false, KG.k_toString, R.Fn("toString", 0, (V th4459) => {
#line 50 "platform"
return R.Get(th4459, KG.k_href);
return V.Undef;
}));
R.Method(_cls4451, true, KG.k_createObjectURL, R.Fn("createObjectURL", 1, (V th4460, V b_495) => {
V id_496 = default;
#line 51 "platform"
id_496 = R.Add(((V)"blob:ww/"), R.PostInc(ref __blobSeq_26, 1));
#line 51 "platform"
R.CallM(__blobUrls_25, KG.k_set, id_496, b_495);
#line 51 "platform"
return id_496;
return V.Undef;
}));
R.Method(_cls4451, true, KG.k_revokeObjectURL, R.Fn("revokeObjectURL", 1, (V th4461, V id_497) => {
#line 51 "platform"
R.CallM(__blobUrls_25, KG.k_delete, id_497);
return V.Undef;
}));
URLImpl_27 = _cls4451;
}
#line 52 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_URL, URLImpl_27);
#line 52 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_webkitURL, URLImpl_27);
#line 53 "platform"
{
V _par4462 = V.Undef;
JsFunction _cls4462 = R.Class(R.Fn("URLSearchParams", 1, (V th4463, V[] args4463) => {
V _t4464 = default;
V s_498 = default;
s_498 = R.Arg(args4463, 0);
#line 53 "platform"
R.Set(th4463, KG.k__p, ((V)R.Arr()));
#line 53 "platform"
s_498 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, (R.T(_t4464 = s_498) ? _t4464 : ((V)""))), KG.k_replace, ((V)R.Re("^\\?", "")), ((V)""));
#line 53 "platform"
if (R.T(s_498))
{
#line 53 "platform"
{
foreach (V _it4465 in R.Iter(R.CallM(s_498, KG.k_split, ((V)"&"))))
{
V kv_499 = default;
kv_499 = _it4465;
{
V i_500 = default;
V k_501 = default;
V v_502 = default;
#line 53 "platform"
i_500 = R.CallM(kv_499, KG.k_indexOf, ((V)"="));
#line 53 "platform"
k_501 = (R.Lt(i_500, ((V)0)) ? kv_499 : R.CallM(kv_499, KG.k_slice, ((V)0), i_500));
v_502 = (R.Lt(i_500, ((V)0)) ? ((V)"") : R.CallM(kv_499, KG.k_slice, R.Add(i_500, ((V)1))));
#line 53 "platform"
R.CallM(R.Get(th4463, KG.k__p), KG.k_push, ((V)R.Arr(R.Call(GL.c_decodeURIComponent.Get(), V.Undef, R.CallM(k_501, KG.k_replace, ((V)R.Re("\\+", "g")), ((V)" "))), R.Call(GL.c_decodeURIComponent.Get(), V.Undef, R.CallM(v_502, KG.k_replace, ((V)R.Re("\\+", "g")), ((V)" "))))));
}
}
}
}
return V.Undef;
}), _par4462);
R.Method(_cls4462, false, KG.k_get, R.Fn("get", 1, (V th4466, V k_503) => {
V e_504 = default;
#line 53 "platform"
e_504 = R.CallM(R.Get(th4466, KG.k__p), KG.k_find, ((V)R.Fn("", 1, (V _ath4467, V x_505) => {
return V.Bool(R.SEq(R.GetI(x_505, ((V)0)), k_503));
})));
#line 53 "platform"
return (R.T(e_504) ? R.GetI(e_504, ((V)1)) : V.Null);
return V.Undef;
}));
R.Method(_cls4462, false, KG.k_has, R.Fn("has", 1, (V th4468, V k_506) => {
#line 53 "platform"
return R.CallM(R.Get(th4468, KG.k__p), KG.k_some, ((V)R.Fn("", 1, (V _ath4469, V x_507) => {
return V.Bool(R.SEq(R.GetI(x_507, ((V)0)), k_506));
})));
return V.Undef;
}));
R.Method(_cls4462, false, KG.k_set, R.Fn("set", 2, (V th4470, V k_508, V v_509) => {
#line 53 "platform"
R.CallM(th4470, KG.k_delete, k_508);
#line 53 "platform"
R.CallM(R.Get(th4470, KG.k__p), KG.k_push, ((V)R.Arr(k_508, R.Call(GL.c_String.Get(), V.Undef, v_509))));
return V.Undef;
}));
R.Method(_cls4462, false, KG.k_append, R.Fn("append", 2, (V th4471, V k_510, V v_511) => {
#line 53 "platform"
R.CallM(R.Get(th4471, KG.k__p), KG.k_push, ((V)R.Arr(k_510, R.Call(GL.c_String.Get(), V.Undef, v_511))));
return V.Undef;
}));
R.Method(_cls4462, false, KG.k_delete, R.Fn("delete", 1, (V th4472, V k_512) => {
#line 53 "platform"
R.Set(th4472, KG.k__p, R.CallM(R.Get(th4472, KG.k__p), KG.k_filter, ((V)R.Fn("", 1, (V _ath4473, V x_513) => {
return V.Bool(R.SNe(R.GetI(x_513, ((V)0)), k_512));
}))));
return V.Undef;
}));
R.Method(_cls4462, false, KG.k_toString, R.Fn("toString", 0, (V th4474) => {
#line 53 "platform"
return R.CallM(R.CallM(R.Get(th4474, KG.k__p), KG.k_map, ((V)R.Fn("", 1, (V _ath4475, V[] args4475) => {
V _t4477 = default, _t4478 = default;
V k_514 = default;
V v_515 = default;
var _a4476 = R.ToArr(R.Arg(args4475, 0));
_t4477 = _a4476.At(0);
k_514 = _t4477;
_t4478 = _a4476.At(1);
v_515 = _t4478;
return R.Add(R.Add(R.Call(GL.c_encodeURIComponent.Get(), V.Undef, k_514), ((V)"=")), R.Call(GL.c_encodeURIComponent.Get(), V.Undef, v_515));
}))), KG.k_join, ((V)"&"));
return V.Undef;
}));
R.Method(_cls4462, false, KG.k_forEach, R.Fn("forEach", 1, (V th4479, V f_516) => {
V _t4482 = default, _t4483 = default;
#line 53 "platform"
{
foreach (V _it4480 in R.Iter(R.Get(th4479, KG.k__p)))
{
V k_517 = default;
V v_518 = default;
var _a4481 = R.ToArr(_it4480);
_t4482 = _a4481.At(0);
k_517 = _t4482;
_t4483 = _a4481.At(1);
v_518 = _t4483;
{
#line 53 "platform"
R.Call(f_516, V.Undef, v_518, k_517, th4479);
}
}
}
return V.Undef;
}));
URLSearchParams_28 = _cls4462;
}
#line 54 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_URLSearchParams, URLSearchParams_28);
#line 56 "platform"
{
V _par4484 = V.Undef;
JsFunction _cls4484 = R.Class(R.Fn("Storage", 1, (V th4485, V[] args4485) => {
V _t4486 = default;
V persist_519 = default;
persist_519 = R.Arg(args4485, 0);
#line 56 "platform"
R.Set(th4485, KG.k__m, R.New(GL.c_Map.Get()));
#line 56 "platform"
R.Set(th4485, KG.k__persist, persist_519);
#line 56 "platform"
if (R.T(persist_519))
{
#line 56 "platform"
try
{
V all_520 = default;
#line 56 "platform"
all_520 = R.CallM(GL.c_JSON.Get(), KG.k_parse, (R.T(_t4486 = R.CallM(__H_1, KG.k_storeLoad)) ? _t4486 : ((V)"{}")));
#line 56 "platform"
{
foreach (V _it4487 in R.ForIn(all_520))
{
V k_521 = default;
k_521 = _it4487;
{
#line 56 "platform"
R.CallM(R.Get(th4485, KG.k__m), KG.k_set, k_521, R.Call(GL.c_String.Get(), V.Undef, R.GetI(all_520, k_521)));
}
}
}
}
catch (Exception _ex4488)
{
V e_522 = R.Caught(_ex4488);
#line 56 "platform"
R.CallM(__H_1, KG.k_log, ((V)2), R.Add(((V)"storage load failed "), e_522));
}
}
return V.Undef;
}), _par4484);
R.Getter(_cls4484, false, KG.k_length, R.Fn("get length", 0, (V th4489) => {
#line 57 "platform"
return R.Get(R.Get(th4489, KG.k__m), KG.k_size);
return V.Undef;
}));
R.Method(_cls4484, false, KG.k_key, R.Fn("key", 1, (V th4490, V i_523) => {
V _t4491 = default;
#line 57 "platform"
return ((_t4491 = R.GetI(((V)R.ArrSpread(R.Sp(R.CallM(R.Get(th4490, KG.k__m), KG.k_keys)))), i_523)).IsNullish ? V.Null : _t4491);
return V.Undef;
}));
R.Method(_cls4484, false, KG.k_getItem, R.Fn("getItem", 1, (V th4492, V k_524) => {
#line 57 "platform"
k_524 = R.Call(GL.c_String.Get(), V.Undef, k_524);
#line 57 "platform"
return (R.T(R.CallM(R.Get(th4492, KG.k__m), KG.k_has, k_524)) ? R.CallM(R.Get(th4492, KG.k__m), KG.k_get, k_524) : V.Null);
return V.Undef;
}));
R.Method(_cls4484, false, KG.k_setItem, R.Fn("setItem", 2, (V th4493, V k_525, V v_526) => {
#line 58 "platform"
k_525 = R.Call(GL.c_String.Get(), V.Undef, k_525);
#line 58 "platform"
v_526 = R.Call(GL.c_String.Get(), V.Undef, v_526);
#line 58 "platform"
R.CallM(R.Get(th4493, KG.k__m), KG.k_set, k_525, v_526);
#line 58 "platform"
if (R.T(R.Get(th4493, KG.k__persist)))
{
#line 58 "platform"
R.CallM(__H_1, KG.k_storeSet, k_525, v_526);
}
return V.Undef;
}));
R.Method(_cls4484, false, KG.k_removeItem, R.Fn("removeItem", 1, (V th4494, V k_527) => {
#line 58 "platform"
k_527 = R.Call(GL.c_String.Get(), V.Undef, k_527);
#line 58 "platform"
R.CallM(R.Get(th4494, KG.k__m), KG.k_delete, k_527);
#line 58 "platform"
if (R.T(R.Get(th4494, KG.k__persist)))
{
#line 58 "platform"
R.CallM(__H_1, KG.k_storeRemove, k_527);
}
return V.Undef;
}));
R.Method(_cls4484, false, KG.k_clear, R.Fn("clear", 0, (V th4495) => {
#line 58 "platform"
{
foreach (V _it4496 in R.Iter(((V)R.ArrSpread(R.Sp(R.CallM(R.Get(th4495, KG.k__m), KG.k_keys))))))
{
V k_528 = default;
k_528 = _it4496;
{
#line 58 "platform"
R.CallM(th4495, KG.k_removeItem, k_528);
}
}
}
return V.Undef;
}));
Storage_29 = _cls4484;
}
#line 59 "platform"
__storageProxy_30 = ((V)R.Fn("__storageProxy", 1, (V _ath4497, V s_529) => {
return R.New(GL.c_Proxy.Get(), s_529, ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 2, (V th4498, V t_530, V k_531) => {
V _t4499 = default;
#line 59 "platform"
if (R.In(k_531, t_530))
{
#line 59 "platform"
return (R.SEq(((V)R.TypeOf(R.GetI(t_530, k_531))), ((V)"function")) ? R.CallM(R.GetI(t_530, k_531), KG.k_bind, t_530) : R.GetI(t_530, k_531));
}
#line 59 "platform"
if (R.SEq(((V)R.TypeOf(k_531)), ((V)"string")))
{
#line 59 "platform"
return ((_t4499 = R.CallM(t_530, KG.k_getItem, k_531)).IsNullish ? V.Undef : _t4499);
}
#line 59 "platform"
return V.Undef;
return V.Undef;
}))).P(KG.k_set, R.Ctor(R.Fn("set", 3, (V th4500, V t_532, V k_533, V v_534) => {
#line 59 "platform"
if ((R.In(k_533, t_532) || R.T(R.CallM(k_533, KG.k_startsWith, ((V)"_")))))
{
#line 59 "platform"
R.SetI(t_532, k_533, v_534);
}
else
{
#line 59 "platform"
R.CallM(t_532, KG.k_setItem, k_533, v_534);
}
#line 59 "platform"
return V.True;
return V.Undef;
}))).P(KG.k_deleteProperty, R.Ctor(R.Fn("deleteProperty", 2, (V th4501, V t_535, V k_536) => {
#line 59 "platform"
R.CallM(t_535, KG.k_removeItem, k_536);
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
R.Set(GL.c_globalThis.Get(), KG.k_navigator, ((V)JsObject.New().P(KG.k_userAgent, ((V)"Mozilla/5.0 (Linux; Android 13; WindupWonderland) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Mobile Safari/537.36 WWUnity")).P(KG.k_platform, ((V)"Linux armv8l")).P(KG.k_language, ((V)"ru-RU")).P(KG.k_languages, ((V)R.Arr(((V)"ru-RU"), ((V)"ru")))).P(KG.k_onLine, V.True).P(KG.k_cookieEnabled, V.False).P(KG.k_hardwareConcurrency, ((V)4)).P(KG.k_deviceMemory, ((V)4)).PG(KG.k_webdriver, R.Ctor(R.Fn("get", 0, (V th4502) => {
#line 64 "platform"
return __isTest_31;
return V.Undef;
}))).PG(KG.k_maxTouchPoints, R.Ctor(R.Fn("get", 0, (V th4503) => {
#line 64 "platform"
return (R.T(R.CallM(__H_1, KG.k_touchSupported)) ? ((V)5) : ((V)0));
return V.Undef;
}))).P(KG.k_vibrate, R.Ctor(R.Fn("vibrate", 1, (V th4504, V p_537) => {
V _t4506 = default;
#line 64 "platform"
try
{
#line 64 "platform"
R.CallM(__H_1, KG.k_vibrate, (R.T(R.CallM(GL.c_Array.Get(), KG.k_isArray, p_537)) ? R.CallM(p_537, KG.k_reduce, ((V)R.Fn("", 3, (V _ath4505, V a_538, V b_539, V i_540) => {
return (R.T(R.Mod(i_540, ((V)2))) ? a_538 : R.Add(a_538, b_539));
})), ((V)0)) : (R.T(_t4506 = R.Pos(p_537)) ? _t4506 : ((V)0))));
}
catch (Exception _ex4507)
{
V e_541 = R.Caught(_ex4507);
}
#line 64 "platform"
return V.True;
return V.Undef;
}))).P(KG.k_clipboard, ((V)JsObject.New().P(KG.k_writeText, R.Fn("writeText", 1, (V _ath4508, V t_542) => {
#line 65 "platform"
R.CallM(__H_1, KG.k_clipboardSet, R.Call(GL.c_String.Get(), V.Undef, t_542));
#line 65 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
})).P(KG.k_readText, R.Fn("readText", 0, (V _ath4509) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, R.CallM(__H_1, KG.k_clipboardGet));
})))).P(KG.k_getGamepads, R.Fn("getGamepads", 0, (V _ath4510) => {
return ((V)R.Arr());
})).P(KG.k_sendBeacon, R.Fn("sendBeacon", 0, (V _ath4511) => {
return V.False;
})).P(KG.k_wakeLock, ((V)JsObject.New().P(KG.k_request, R.Fn("request", 0, (V _ath4512) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, ((V)JsObject.New().P(KG.k_release, R.Fn("release", 0, (V _ath4513) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
}))));
}))))));
#line 67 "platform"
__locHref_32 = ((V)"file:///android_asset/index.html");
#line 68 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_location, ((V)JsObject.New().PG(KG.k_href, R.Ctor(R.Fn("get", 0, (V th4514) => {
#line 68 "platform"
return __locHref_32;
return V.Undef;
}))).PS(KG.k_href, R.Ctor(R.Fn("set", 1, (V th4515, V v_543) => {
#line 68 "platform"
R.CallM(__H_1, KG.k_log, ((V)1), R.Add(((V)"navigation ignored: "), v_543));
return V.Undef;
}))).P(KG.k_protocol, ((V)"file:")).P(KG.k_host, ((V)"")).P(KG.k_hostname, ((V)"")).P(KG.k_port, ((V)"")).P(KG.k_pathname, ((V)"/android_asset/index.html")).PG(KG.k_search, R.Ctor(R.Fn("get", 0, (V th4516) => {
V i_544 = default;
#line 68 "platform"
i_544 = R.CallM(__locHref_32, KG.k_indexOf, ((V)"?"));
#line 68 "platform"
return (R.Lt(i_544, ((V)0)) ? ((V)"") : R.CallM(R.CallM(__locHref_32, KG.k_slice, i_544), KG.k_replace, ((V)R.Re("#.*", "")), ((V)"")));
return V.Undef;
}))).P(KG.k_hash, ((V)"")).P(KG.k_origin, ((V)"null")).P(KG.k_reload, R.Ctor(R.Fn("reload", 0, (V th4517) => {
#line 68 "platform"
R.CallM(__H_1, KG.k_reload);
return V.Undef;
}))).P(KG.k_assign, R.Ctor(R.Fn("assign", 0, (V th4518) => {
return V.Undef;
}))).P(KG.k_replace, R.Ctor(R.Fn("replace", 0, (V th4519) => {
return V.Undef;
}))).P(KG.k_toString, R.Ctor(R.Fn("toString", 0, (V th4520) => {
#line 68 "platform"
return __locHref_32;
return V.Undef;
})))));
#line 69 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_history, ((V)JsObject.New().P(KG.k_length, ((V)1)).P(KG.k_state, V.Null).P(KG.k_pushState, R.Ctor(R.Fn("pushState", 0, (V th4521) => {
return V.Undef;
}))).P(KG.k_replaceState, R.Ctor(R.Fn("replaceState", 0, (V th4522) => {
return V.Undef;
}))).P(KG.k_back, R.Ctor(R.Fn("back", 0, (V th4523) => {
return V.Undef;
}))).P(KG.k_forward, R.Ctor(R.Fn("forward", 0, (V th4524) => {
return V.Undef;
}))).P(KG.k_go, R.Ctor(R.Fn("go", 0, (V th4525) => {
return V.Undef;
})))));
#line 70 "platform"
__orient_33 = ((V)JsObject.New().P(KG.k_type, ((V)"landscape-primary")).P(KG.k_angle, ((V)90)).P(KG.k_lock, R.Fn("lock", 0, (V _ath4526) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
})).P(KG.k_unlock, R.Ctor(R.Fn("unlock", 0, (V th4527) => {
return V.Undef;
}))).P(KG.k_addEventListener, R.Ctor(R.Fn("addEventListener", 0, (V th4528) => {
return V.Undef;
}))).P(KG.k_removeEventListener, R.Ctor(R.Fn("removeEventListener", 0, (V th4529) => {
return V.Undef;
}))));
#line 71 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_screen, ((V)JsObject.New().PG(KG.k_width, R.Ctor(R.Fn("get", 0, (V th4530) => {
#line 71 "platform"
return __vw_3;
return V.Undef;
}))).PG(KG.k_height, R.Ctor(R.Fn("get", 0, (V th4531) => {
#line 71 "platform"
return __vh_4;
return V.Undef;
}))).PG(KG.k_availWidth, R.Ctor(R.Fn("get", 0, (V th4532) => {
#line 71 "platform"
return __vw_3;
return V.Undef;
}))).PG(KG.k_availHeight, R.Ctor(R.Fn("get", 0, (V th4533) => {
#line 71 "platform"
return __vh_4;
return V.Undef;
}))).P(KG.k_colorDepth, ((V)24)).P(KG.k_pixelDepth, ((V)24)).P(KG.k_orientation, __orient_33)));
#line 73 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_crypto, ((V)JsObject.New().P(KG.k_getRandomValues, R.Ctor(R.Fn("getRandomValues", 1, (V th4534, V a_545) => {
V b_546 = default;
V s_547 = default;
#line 73 "platform"
b_546 = R.New(GL.c_Uint8Array.Get(), R.Get(a_545, KG.k_buffer), R.Get(a_545, KG.k_byteOffset), R.Get(a_545, KG.k_byteLength));
#line 73 "platform"
s_547 = R.CallM(__H_1, KG.k_randomBytes, R.Get(b_546, KG.k_length));
#line 73 "platform"
{
V i_548 = default;
i_548 = ((V)0);
for (; R.Lt(i_548, R.Get(b_546, KG.k_length)); R.PostInc(ref i_548, 1))
{
#line 73 "platform"
R.SetI(b_546, i_548, R.BitAnd(R.CallM(s_547, KG.k_charCodeAt, i_548), ((V)255)));
}
}
#line 73 "platform"
return a_545;
return V.Undef;
}))).P(KG.k_randomUUID, R.Ctor(R.Fn("randomUUID", 0, (V th4535) => {
V a_549 = default;
V h_550 = default;
#line 73 "platform"
a_549 = R.CallM(GL.c_crypto.Get(), KG.k_getRandomValues, R.New(GL.c_Uint8Array.Get(), ((V)16)));
#line 73 "platform"
R.SetI(a_549, ((V)6), R.BitOr(R.BitAnd(R.GetI(a_549, ((V)6)), ((V)15)), ((V)64)));
#line 73 "platform"
R.SetI(a_549, ((V)8), R.BitOr(R.BitAnd(R.GetI(a_549, ((V)8)), ((V)63)), ((V)128)));
#line 73 "platform"
h_550 = R.CallM(R.CallM(((V)R.ArrSpread(R.Sp(a_549))), KG.k_map, ((V)R.Fn("", 1, (V _ath4536, V x_551) => {
return R.CallM(R.CallM(x_551, KG.k_toString, ((V)16)), KG.k_padStart, ((V)2), ((V)"0"));
}))), KG.k_join, ((V)""));
#line 73 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.CallM(h_550, KG.k_slice, ((V)0), ((V)8)), ((V)"-")), R.CallM(h_550, KG.k_slice, ((V)8), ((V)12))), ((V)"-")), R.CallM(h_550, KG.k_slice, ((V)12), ((V)16))), ((V)"-")), R.CallM(h_550, KG.k_slice, ((V)16), ((V)20))), ((V)"-")), R.CallM(h_550, KG.k_slice, ((V)20)));
return V.Undef;
})))));
#line 75 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_matchMedia, ((V)R.Fn("", 1, (V _ath4537, V q_552) => {
V mq_553 = default;
#line 75 "platform"
mq_553 = ((V)JsObject.New().P(KG.k_media, q_552).PG(KG.k_matches, R.Ctor(R.Fn("get", 0, (V th4538) => {
#line 75 "platform"
return (R.T(__evalMedia_169) ? R.Call(__evalMedia_169, V.Undef, q_552) : V.False);
return V.Undef;
}))).P(KG.k_onchange, V.Null).P(KG.k_addListener, R.Ctor(R.Fn("addListener", 0, (V th4539) => {
return V.Undef;
}))).P(KG.k_removeListener, R.Ctor(R.Fn("removeListener", 0, (V th4540) => {
return V.Undef;
}))).P(KG.k_addEventListener, R.Ctor(R.Fn("addEventListener", 0, (V th4541) => {
return V.Undef;
}))).P(KG.k_removeEventListener, R.Ctor(R.Fn("removeEventListener", 0, (V th4542) => {
return V.Undef;
}))));
#line 75 "platform"
return mq_553;
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_alert, ((V)R.Fn("", 1, (V _ath4543, V m_554) => {
return R.CallM(__H_1, KG.k_log, ((V)1), R.Add(((V)"alert: "), m_554));
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_confirm, ((V)R.Fn("", 1, (V _ath4544, V m_555) => {
#line 77 "platform"
R.CallM(__H_1, KG.k_log, ((V)1), R.Add(((V)"confirm: "), m_555));
#line 77 "platform"
return V.True;
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_prompt, ((V)R.Fn("", 0, (V _ath4545) => {
return V.Null;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_open, ((V)R.Fn("", 0, (V _ath4546) => {
return V.Null;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_close, ((V)R.Fn("", 0, (V _ath4547) => {
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_focus, ((V)R.Fn("", 0, (V _ath4548) => {
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_blur, ((V)R.Fn("", 0, (V _ath4549) => {
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_print, ((V)R.Fn("", 0, (V _ath4550) => {
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_stop, ((V)R.Fn("", 0, (V _ath4551) => {
return V.Undef;
})));
#line 78 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_getSelection, ((V)R.Fn("", 0, (V _ath4552) => {
return ((V)JsObject.New().P(KG.k_removeAllRanges, R.Ctor(R.Fn("removeAllRanges", 0, (V th4553) => {
return V.Undef;
}))).P(KG.k_addRange, R.Ctor(R.Fn("addRange", 0, (V th4554) => {
return V.Undef;
}))).P(KG.k_toString, R.Fn("toString", 0, (V _ath4555) => {
return ((V)"");
})).P(KG.k_rangeCount, ((V)0)));
})));
#line 79 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_ResizeObserver, ((Func<V>)(() => { V _par4557 = V.Undef; JsFunction _cls4557 = R.Class(R.Fn("", 1, (V th4558, V[] args4558) => {
V cb_556 = default;
cb_556 = R.Arg(args4558, 0);
#line 79 "platform"
R.Set(th4558, KG.k_cb, cb_556);
return V.Undef;
}), _par4557); R.Method(_cls4557, false, KG.k_observe, R.Fn("observe", 0, (V th4559) => {
return V.Undef;
})); R.Method(_cls4557, false, KG.k_unobserve, R.Fn("unobserve", 0, (V th4560) => {
return V.Undef;
})); R.Method(_cls4557, false, KG.k_disconnect, R.Fn("disconnect", 0, (V th4561) => {
return V.Undef;
})); _t4556 = _cls4557; return _t4556; }))());
#line 80 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_MutationObserver, ((Func<V>)(() => { V _par4563 = V.Undef; JsFunction _cls4563 = R.Class(R.Fn("", 1, (V th4564, V[] args4564) => {
V cb_557 = default;
cb_557 = R.Arg(args4564, 0);
#line 80 "platform"
R.Set(th4564, KG.k_cb, cb_557);
return V.Undef;
}), _par4563); R.Method(_cls4563, false, KG.k_observe, R.Fn("observe", 0, (V th4565) => {
return V.Undef;
})); R.Method(_cls4563, false, KG.k_disconnect, R.Fn("disconnect", 0, (V th4566) => {
return V.Undef;
})); R.Method(_cls4563, false, KG.k_takeRecords, R.Fn("takeRecords", 0, (V th4567) => {
#line 80 "platform"
return ((V)R.Arr());
return V.Undef;
})); _t4562 = _cls4563; return _t4562; }))());
#line 81 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_IntersectionObserver, ((Func<V>)(() => { V _par4569 = V.Undef; JsFunction _cls4569 = R.Class(R.Fn("", 1, (V th4570, V[] args4570) => {
V cb_558 = default;
cb_558 = R.Arg(args4570, 0);
#line 81 "platform"
R.Set(th4570, KG.k_cb, cb_558);
return V.Undef;
}), _par4569); R.Method(_cls4569, false, KG.k_observe, R.Fn("observe", 0, (V th4571) => {
return V.Undef;
})); R.Method(_cls4569, false, KG.k_unobserve, R.Fn("unobserve", 0, (V th4572) => {
return V.Undef;
})); R.Method(_cls4569, false, KG.k_disconnect, R.Fn("disconnect", 0, (V th4573) => {
return V.Undef;
})); _t4568 = _cls4569; return _t4568; }))());
#line 82 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_fetch, ((V)R.Fn("", 1, (V _ath4574, V u_559) => {
#line 82 "platform"
try
{
V s_560 = default;
#line 82 "platform"
s_560 = R.CallM(__H_1, KG.k_readFile, R.Call(GL.c_String.Get(), V.Undef, u_559));
#line 82 "platform"
if ((s_560).IsNullish)
{
#line 82 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_reject, R.New(GL.c_TypeError.Get(), ((V)"Failed to fetch")));
}
#line 82 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, ((V)JsObject.New().P(KG.k_ok, V.True).P(KG.k_status, ((V)200)).P(KG.k_text, R.Fn("text", 0, (V _ath4575) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, s_560);
})).P(KG.k_json, R.Fn("json", 0, (V _ath4576) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, R.CallM(GL.c_JSON.Get(), KG.k_parse, s_560));
}))));
}
catch (Exception _ex4577)
{
V e_561 = R.Caught(_ex4577);
#line 82 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_reject, e_561);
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
__canvasFree_52 = (R.SNe(((V)R.TypeOf(GL.c_FinalizationRegistry.TypeofGet())), ((V)"undefined")) ? R.New(GL.c_FinalizationRegistry.Get(), ((V)R.Fn("", 1, (V _ath4578, V id_608) => {
#line 143 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 143 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_FREE));
#line 143 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), id_608);
#line 143 "platform"
if (R.SEq(__curSel_46, id_608))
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
V _par4579 = V.Undef;
JsFunction _cls4579 = R.Class(R.Fn("CanvasGradient", 2, (V th4580, V[] args4580) => {
V type_609 = default;
V args_610 = default;
type_609 = R.Arg(args4580, 0);
args_610 = R.Arg(args4580, 1);
#line 149 "platform"
R.Set(th4580, KG.k__id, R.PostInc(ref __gradSeq_58, 1));
#line 149 "platform"
R.Set(th4580, KG.k__type, type_609);
#line 149 "platform"
R.Set(th4580, KG.k__args, args_610);
#line 149 "platform"
R.Set(th4580, KG.k__stops, ((V)R.Arr()));
#line 149 "platform"
R.Set(th4580, KG.k__dirty, V.True);
return V.Undef;
}), _par4579);
R.Method(_cls4579, false, KG.k_addColorStop, R.Fn("addColorStop", 2, (V th4581, V off_611, V col_612) => {
V c_613 = default;
#line 150 "platform"
off_611 = R.Pos(off_611);
#line 150 "platform"
if (!(R.Ge(off_611, ((V)0)) && R.Le(off_611, ((V)1))))
{
#line 150 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"offset out of range"), ((V)"IndexSizeError")));
}
#line 150 "platform"
c_613 = R.Call(__parseColor_38, V.Undef, col_612);
#line 150 "platform"
if (!R.T(c_613))
{
#line 150 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"bad color"), ((V)"SyntaxError")));
}
#line 150 "platform"
R.CallM(R.Get(th4581, KG.k__stops), KG.k_push, ((V)R.Arr(off_611, c_613)));
#line 150 "platform"
R.Set(th4581, KG.k__dirty, V.True);
return V.Undef;
}));
R.Method(_cls4579, false, KG.k__emit, R.Fn("_emit", 0, (V th4582) => {
V _t4584 = default;
V st_614 = default;
V a_615 = default;
#line 151 "platform"
if (!R.T(R.Get(th4582, KG.k__dirty)))
{
#line 151 "platform"
return V.Undef;
}
#line 151 "platform"
R.Set(th4582, KG.k__dirty, V.False);
#line 151 "platform"
st_614 = R.CallM(R.CallM(R.Get(th4582, KG.k__stops), KG.k_slice), KG.k_sort, ((V)R.Fn("", 2, (V _ath4583, V a_616, V b_617) => {
return R.Sub(R.GetI(a_616, ((V)0)), R.GetI(b_617, ((V)0)));
})));
#line 152 "platform"
a_615 = R.Get(th4582, KG.k__args);
#line 152 "platform"
R.Call(__grow_47, V.Undef, R.Add(((V)10), R.Mul(R.Get(st_614, KG.k_length), ((V)5))));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_GRAD));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th4582, KG.k__id));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th4582, KG.k__type));
#line 152 "platform"
{
V i_618 = default;
i_618 = ((V)0);
for (; R.Lt(i_618, ((V)6)); R.PostInc(ref i_618, 1))
{
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(_t4584 = R.GetI(a_615, i_618)) ? _t4584 : ((V)0)));
}
}
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(st_614, KG.k_length));
#line 152 "platform"
{
foreach (V _it4585 in R.Iter(st_614))
{
V s_619 = default;
s_619 = _it4585;
{
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(s_619, ((V)0)));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(R.GetI(s_619, ((V)1)), ((V)0)));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(R.GetI(s_619, ((V)1)), ((V)1)));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(R.GetI(s_619, ((V)1)), ((V)2)));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(R.GetI(s_619, ((V)1)), ((V)3)));
}
}
}
return V.Undef;
}));
CanvasGradient_59 = _cls4579;
}
#line 154 "platform"
__patSeq_60 = ((V)1);
#line 155 "platform"
{
V _par4586 = V.Undef;
JsFunction _cls4586 = R.Class(R.Fn("CanvasPattern", 2, (V th4587, V[] args4587) => {
V _t4588 = default, _t4589 = default;
V src_620 = default;
V rep_621 = default;
src_620 = R.Arg(args4587, 0);
rep_621 = R.Arg(args4587, 1);
#line 155 "platform"
R.Set(th4587, KG.k__id, R.PostInc(ref __patSeq_60, 1));
#line 155 "platform"
R.Set(th4587, KG.k__src, src_620);
#line 155 "platform"
R.Set(th4587, KG.k__rep, (R.T(_t4588 = R.GetI(((V)JsObject.New().P(KG.k_repeat, ((V)0)).P(KG.k919_repeat_u2dx, ((V)1)).P(KG.k920_repeat_u2dy, ((V)2)).P(KG.k921_no_u2drepeat, ((V)3))), (R.T(_t4589 = rep_621) ? _t4589 : ((V)"repeat")))) ? _t4588 : ((V)0)));
#line 155 "platform"
R.Set(th4587, KG.k__sent, V.False);
return V.Undef;
}), _par4586);
R.Method(_cls4586, false, KG.k__emit, R.Fn("_emit", 0, (V th4590) => {
#line 156 "platform"
if (R.T(R.Get(th4590, KG.k__sent)))
{
#line 156 "platform"
return V.Undef;
}
#line 156 "platform"
R.Set(th4590, KG.k__sent, V.True);
#line 156 "platform"
R.Call(__grow_47, V.Undef, ((V)4));
#line 156 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_PAT));
#line 156 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th4590, KG.k__id));
#line 156 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(R.Get(th4590, KG.k__src), KG.k__cid));
#line 156 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th4590, KG.k__rep));
return V.Undef;
}));
R.Method(_cls4586, false, KG.k_setTransform, R.Fn("setTransform", 0, (V th4591) => {
return V.Undef;
}));
CanvasPattern_61 = _cls4586;
}
#line 158 "platform"
{
V _par4592 = V.Undef;
JsFunction _cls4592 = R.Class(R.Fn("TextMetrics", 7, (V th4593, V[] args4593) => {
V w_622 = default;
V a_623 = default;
V d_624 = default;
V l_625 = default;
V r_626 = default;
V fa_627 = default;
V fd_628 = default;
w_622 = R.Arg(args4593, 0);
a_623 = R.Arg(args4593, 1);
d_624 = R.Arg(args4593, 2);
l_625 = R.Arg(args4593, 3);
r_626 = R.Arg(args4593, 4);
fa_627 = R.Arg(args4593, 5);
fd_628 = R.Arg(args4593, 6);
#line 158 "platform"
R.Set(th4593, KG.k_width, w_622);
#line 158 "platform"
R.Set(th4593, KG.k_actualBoundingBoxAscent, a_623);
#line 158 "platform"
R.Set(th4593, KG.k_actualBoundingBoxDescent, d_624);
#line 158 "platform"
R.Set(th4593, KG.k_actualBoundingBoxLeft, l_625);
#line 158 "platform"
R.Set(th4593, KG.k_actualBoundingBoxRight, r_626);
#line 158 "platform"
R.Set(th4593, KG.k_fontBoundingBoxAscent, fa_627);
#line 158 "platform"
R.Set(th4593, KG.k_fontBoundingBoxDescent, fd_628);
return V.Undef;
}), _par4592);
TextMetrics_62 = _cls4592;
}
#line 159 "platform"
__measureCache_63 = R.New(GL.c_Map.Get());
#line 160 "platform"
#line 162 "platform"
{
V _par4594 = V.Undef;
JsFunction _cls4594 = R.Class(R.Fn("ImageData", 3, (V th4595, V[] args4595) => {
V a_634 = default;
V b_635 = default;
V c_636 = default;
a_634 = R.Arg(args4595, 0);
b_635 = R.Arg(args4595, 1);
c_636 = R.Arg(args4595, 2);
#line 162 "platform"
if (R.InstOf(a_634, GL.c_Uint8ClampedArray.Get()))
{
#line 162 "platform"
R.Set(th4595, KG.k_data, a_634);
#line 162 "platform"
R.Set(th4595, KG.k_width, b_635);
#line 162 "platform"
R.Set(th4595, KG.k_height, (!(c_636).IsUndef ? c_636 : R.Div(R.Div(R.Get(a_634, KG.k_length), ((V)4)), b_635)));
}
else
{
#line 162 "platform"
R.Set(th4595, KG.k_width, R.BitOr(a_634, ((V)0)));
#line 162 "platform"
R.Set(th4595, KG.k_height, R.BitOr(b_635, ((V)0)));
#line 162 "platform"
R.Set(th4595, KG.k_data, R.New(GL.c_Uint8ClampedArray.Get(), R.Mul(R.Mul(R.Get(th4595, KG.k_width), R.Get(th4595, KG.k_height)), ((V)4))));
}
#line 162 "platform"
R.Set(th4595, KG.k_colorSpace, ((V)"srgb"));
return V.Undef;
}), _par4594);
ImageData_65 = _cls4594;
}
#line 164 "platform"
{
V _par4596 = V.Undef;
JsFunction _cls4596 = R.Class(R.Fn("Path2D", 1, (V th4597, V[] args4597) => {
V p_637 = default;
p_637 = R.Arg(args4597, 0);
#line 165 "platform"
R.Set(th4597, KG.k__ops, ((V)R.Arr()));
#line 165 "platform"
if (R.InstOf(p_637, Path2D_66))
{
#line 165 "platform"
R.Set(th4597, KG.k__ops, R.CallM(R.Get(p_637, KG.k__ops), KG.k_slice));
}
else
{
#line 165 "platform"
if (R.SEq(((V)R.TypeOf(p_637)), ((V)"string")))
{
#line 165 "platform"
R.CallM(R.Get(th4597, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_SVGPATH), p_637)));
}
}
return V.Undef;
}), _par4596);
R.Method(_cls4596, false, KG.k_addPath, R.Fn("addPath", 2, (V th4598, V p_638, V m_639) => {
#line 166 "platform"
if ((R.T(p_638) && R.T(R.Get(p_638, KG.k__ops))))
{
#line 166 "platform"
if (R.T(m_639))
{
#line 166 "platform"
R.CallM(R.Get(th4598, KG.k__ops), KG.k_push, ((V)R.Arr(((V)"M"), m_639)));
}
#line 166 "platform"
R.CallMA(R.Get(th4598, KG.k__ops), KG.k_push, R.ArgsSpread(R.Sp(R.Get(p_638, KG.k__ops))));
#line 166 "platform"
if (R.T(m_639))
{
#line 166 "platform"
R.CallM(R.Get(th4598, KG.k__ops), KG.k_push, ((V)R.Arr(((V)"M"), V.Null)));
}
}
return V.Undef;
}));
R.Method(_cls4596, false, KG.k_moveTo, R.Fn("moveTo", 2, (V th4599, V x_640, V y_641) => {
#line 167 "platform"
R.CallM(R.Get(th4599, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_MOVE), R.Pos(x_640), R.Pos(y_641))));
return V.Undef;
}));
R.Method(_cls4596, false, KG.k_lineTo, R.Fn("lineTo", 2, (V th4600, V x_642, V y_643) => {
#line 167 "platform"
R.CallM(R.Get(th4600, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_LINE), R.Pos(x_642), R.Pos(y_643))));
return V.Undef;
}));
R.Method(_cls4596, false, KG.k_quadraticCurveTo, R.Fn("quadraticCurveTo", 4, (V th4601, V a_644, V b_645, V c_646, V d_647) => {
#line 168 "platform"
R.CallM(R.Get(th4601, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_QUAD), R.Pos(a_644), R.Pos(b_645), R.Pos(c_646), R.Pos(d_647))));
return V.Undef;
}));
R.Method(_cls4596, false, KG.k_bezierCurveTo, R.Fn("bezierCurveTo", 6, (V th4602, V a_648, V b_649, V c_650, V d_651, V e_652, V f_653) => {
#line 168 "platform"
R.CallM(R.Get(th4602, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_BEZ), R.Pos(a_648), R.Pos(b_649), R.Pos(c_650), R.Pos(d_651), R.Pos(e_652), R.Pos(f_653))));
return V.Undef;
}));
R.Method(_cls4596, false, KG.k_arc, R.Fn("arc", 6, (V th4603, V x_654, V y_655, V r_656, V s_657, V e_658, V ccw_659) => {
#line 169 "platform"
if (R.Lt(r_656, ((V)0)))
{
#line 169 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"negative radius"), ((V)"IndexSizeError")));
}
#line 169 "platform"
R.CallM(R.Get(th4603, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_ARC), R.Pos(x_654), R.Pos(y_655), R.Pos(r_656), R.Pos(s_657), R.Pos(e_658), (R.T(ccw_659) ? ((V)1) : ((V)0)))));
return V.Undef;
}));
R.Method(_cls4596, false, KG.k_arcTo, R.Fn("arcTo", 5, (V th4604, V a_660, V b_661, V c_662, V d_663, V r_664) => {
#line 170 "platform"
if (R.Lt(r_664, ((V)0)))
{
#line 170 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"negative radius"), ((V)"IndexSizeError")));
}
#line 170 "platform"
R.CallM(R.Get(th4604, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_ARCTO), R.Pos(a_660), R.Pos(b_661), R.Pos(c_662), R.Pos(d_663), R.Pos(r_664))));
return V.Undef;
}));
R.Method(_cls4596, false, KG.k_ellipse, R.Fn("ellipse", 8, (V th4605, V[] args4605) => {
V x_665 = default;
V y_666 = default;
V rx_667 = default;
V ry_668 = default;
V rot_669 = default;
V s_670 = default;
V e_671 = default;
V ccw_672 = default;
x_665 = R.Arg(args4605, 0);
y_666 = R.Arg(args4605, 1);
rx_667 = R.Arg(args4605, 2);
ry_668 = R.Arg(args4605, 3);
rot_669 = R.Arg(args4605, 4);
s_670 = R.Arg(args4605, 5);
e_671 = R.Arg(args4605, 6);
ccw_672 = R.Arg(args4605, 7);
#line 171 "platform"
if ((R.Lt(rx_667, ((V)0)) || R.Lt(ry_668, ((V)0))))
{
#line 171 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"negative radius"), ((V)"IndexSizeError")));
}
#line 171 "platform"
R.CallM(R.Get(th4605, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_ELL), R.Pos(x_665), R.Pos(y_666), R.Pos(rx_667), R.Pos(ry_668), R.Pos(rot_669), R.Pos(s_670), R.Pos(e_671), (R.T(ccw_672) ? ((V)1) : ((V)0)))));
return V.Undef;
}));
R.Method(_cls4596, false, KG.k_rect, R.Fn("rect", 4, (V th4606, V x_673, V y_674, V w_675, V h_676) => {
#line 172 "platform"
R.CallM(R.Get(th4606, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_RECT), R.Pos(x_673), R.Pos(y_674), R.Pos(w_675), R.Pos(h_676))));
return V.Undef;
}));
R.Method(_cls4596, false, KG.k_roundRect, R.Fn("roundRect", 5, (V th4607, V x_677, V y_678, V w_679, V h_680, V r_681) => {
#line 173 "platform"
R.CallM(R.Get(th4607, KG.k__ops), KG.k_push, ((V)R.Arr(((V)"RR"), x_677, y_678, w_679, h_680, r_681)));
return V.Undef;
}));
R.Method(_cls4596, false, KG.k_closePath, R.Fn("closePath", 0, (V th4608) => {
#line 174 "platform"
R.CallM(R.Get(th4608, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_CLOSE))));
return V.Undef;
}));
Path2D_66 = _cls4596;
}
#line 176 "platform"
#line 177 "platform"
#line 181 "platform"
{
V _par4609 = V.Undef;
JsFunction _cls4609 = R.Class(R.Fn("CanvasRenderingContext2D", 1, (V th4610, V[] args4610) => {
V canvas_693 = default;
canvas_693 = R.Arg(args4610, 0);
#line 182 "platform"
R.Set(th4610, KG.k_canvas, canvas_693);
#line 182 "platform"
R.CallM(th4610, KG.k__reset);
return V.Undef;
}), _par4609);
R.Method(_cls4609, false, KG.k__reset, R.Fn("_reset", 0, (V th4611) => {
#line 183 "platform"
R.Set(th4611, KG.k__s, ((V)JsObject.New().P(KG.k_m, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0)))).P(KG.k_fs, ((V)"#000000")).P(KG.k_ss, ((V)"#000000")).P(KG.k_lw, ((V)1)).P(KG.k_cap, ((V)"butt")).P(KG.k_join, ((V)"miter")).P(KG.k_ml, ((V)10)).P(KG.k_ga, ((V)1)).P(KG.k_gco, ((V)"source-over")).P(KG.k_sb, ((V)0)).P(KG.k_sc, ((V)"rgba(0, 0, 0, 0)")).P(KG.k_sox, ((V)0)).P(KG.k_soy, ((V)0)).P(KG.k_font, ((V)"10px sans-serif")).P(KG.k_ta, ((V)"start")).P(KG.k_tb, ((V)"alphabetic")).P(KG.k_dash, ((V)R.Arr())).P(KG.k_ldo, ((V)0)).P(KG.k_filter, ((V)"none")).P(KG.k_ise, V.True).P(KG.k_isq, ((V)"low")).P(KG.k_dir, ((V)"ltr")).P(KG.k_clips, ((V)R.Arr())).P(KG.k_ls, ((V)0))));
#line 183 "platform"
R.Set(th4611, KG.k__stack, ((V)R.Arr()));
#line 183 "platform"
R.Set(th4611, KG.k__sentM, V.Null);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__sel, R.Fn("_sel", 0, (V th4612) => {
V id_694 = default;
#line 184 "platform"
id_694 = R.Get(R.Get(th4612, KG.k_canvas), KG.k__cid);
#line 184 "platform"
if (R.SNe(__curSel_46, id_694))
{
#line 184 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 184 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_SEL));
#line 184 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), id_694);
#line 184 "platform"
__curSel_46 = id_694;
#line 184 "platform"
R.Set(th4612, KG.k__sentM, V.Null);
}
#line 184 "platform"
R.Set(R.Get(th4612, KG.k_canvas), KG.k__touched, V.True);
#line 184 "platform"
if (R.T(R.Get(R.Get(th4612, KG.k_canvas), KG.k__onDraw)))
{
#line 184 "platform"
R.CallM(R.Get(th4612, KG.k_canvas), KG.k__onDraw);
}
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__mat, R.Fn("_mat", 0, (V th4613) => {
V m_695 = default;
V sm_696 = default;
#line 185 "platform"
m_695 = R.Get(R.Get(th4613, KG.k__s), KG.k_m);
sm_696 = R.Get(th4613, KG.k__sentM);
#line 185 "platform"
if (((((((R.T(sm_696) && R.SEq(R.GetI(sm_696, ((V)0)), R.GetI(m_695, ((V)0)))) && R.SEq(R.GetI(sm_696, ((V)1)), R.GetI(m_695, ((V)1)))) && R.SEq(R.GetI(sm_696, ((V)2)), R.GetI(m_695, ((V)2)))) && R.SEq(R.GetI(sm_696, ((V)3)), R.GetI(m_695, ((V)3)))) && R.SEq(R.GetI(sm_696, ((V)4)), R.GetI(m_695, ((V)4)))) && R.SEq(R.GetI(sm_696, ((V)5)), R.GetI(m_695, ((V)5)))))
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
V i_697 = default;
i_697 = ((V)0);
for (; R.Lt(i_697, ((V)6)); R.PostInc(ref i_697, 1))
{
#line 185 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(m_695, i_697));
}
}
#line 185 "platform"
R.Set(th4613, KG.k__sentM, R.CallM(m_695, KG.k_slice));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__o, R.Fn("_o", 2, (V th4614, V op_698, V n_699) => {
#line 186 "platform"
R.CallM(th4614, KG.k__sel);
#line 186 "platform"
R.Call(__grow_47, V.Undef, R.Add(n_699, ((V)1)));
#line 186 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), op_698);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_save, R.Fn("save", 0, (V th4615) => {
#line 188 "platform"
R.CallM(R.Get(th4615, KG.k__stack), KG.k_push, R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), R.Get(th4615, KG.k__s), ((V)JsObject.New().P(KG.k_m, R.CallM(R.Get(R.Get(th4615, KG.k__s), KG.k_m), KG.k_slice)).P(KG.k_dash, R.CallM(R.Get(R.Get(th4615, KG.k__s), KG.k_dash), KG.k_slice)).P(KG.k_clips, R.CallM(R.Get(R.Get(th4615, KG.k__s), KG.k_clips), KG.k_slice)))));
#line 188 "platform"
R.CallM(th4615, KG.k__o, R.Get(__CMD_41, KG.k_SAVE), ((V)0));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_restore, R.Fn("restore", 0, (V th4616) => {
#line 189 "platform"
if (!R.T(R.Get(R.Get(th4616, KG.k__stack), KG.k_length)))
{
#line 189 "platform"
return V.Undef;
}
#line 189 "platform"
R.Set(th4616, KG.k__s, R.CallM(R.Get(th4616, KG.k__stack), KG.k_pop));
#line 189 "platform"
R.CallM(th4616, KG.k__o, R.Get(__CMD_41, KG.k_RESTORE), ((V)0));
#line 189 "platform"
R.Set(th4616, KG.k__sentM, V.Null);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__layer, R.Fn("_layer", 2, (V th4617, V alpha_700, V filter_701) => {
V _t4618 = default;
#line 190 "platform"
R.CallM(R.Get(th4617, KG.k__stack), KG.k_push, R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), R.Get(th4617, KG.k__s), ((V)JsObject.New().P(KG.k_m, R.CallM(R.Get(R.Get(th4617, KG.k__s), KG.k_m), KG.k_slice)).P(KG.k_dash, R.CallM(R.Get(R.Get(th4617, KG.k__s), KG.k_dash), KG.k_slice)).P(KG.k_clips, R.CallM(R.Get(R.Get(th4617, KG.k__s), KG.k_clips), KG.k_slice)))));
#line 190 "platform"
R.CallM(th4617, KG.k__o, R.Get(__CMD_41, KG.k_LAYER), ((V)2));
#line 190 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), alpha_700);
#line 190 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, (R.T(_t4618 = filter_701) ? _t4618 : ((V)"none"))));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__letterSpacing, R.Fn("_letterSpacing", 1, (V th4619, V px_702) => {
#line 191 "platform"
if (R.SEq(R.Get(R.Get(th4619, KG.k__s), KG.k_ls), px_702))
{
#line 191 "platform"
return V.Undef;
}
#line 191 "platform"
R.Set(R.Get(th4619, KG.k__s), KG.k_ls, px_702);
#line 191 "platform"
R.CallM(th4619, KG.k__o, R.Get(__CMD_41, KG.k_LSPACE), ((V)1));
#line 191 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), px_702);
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_letterSpacing, R.Fn("get letterSpacing", 0, (V th4620) => {
#line 192 "platform"
return R.Add(R.Get(R.Get(th4620, KG.k__s), KG.k_ls), ((V)"px"));
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_letterSpacing, R.Fn("set letterSpacing", 1, (V th4621, V v_703) => {
V n_704 = default;
#line 192 "platform"
n_704 = R.Call(GL.c_parseFloat.Get(), V.Undef, v_703);
#line 192 "platform"
if (R.T(R.Call(GL.c_isFinite.Get(), V.Undef, n_704)))
{
#line 192 "platform"
R.CallM(th4621, KG.k__letterSpacing, n_704);
}
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_reset, R.Fn("reset", 0, (V th4622) => {
#line 193 "platform"
R.CallM(th4622, KG.k__reset);
#line 193 "platform"
R.CallM(R.Get(th4622, KG.k_canvas), KG.k__resize);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__setM, R.Fn("_setM", 6, (V th4623, V a_705, V b_706, V c_707, V d_708, V e_709, V f_710) => {
#line 195 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, a_705, b_706, c_707, d_708, e_709, f_710)))
{
#line 195 "platform"
return V.Undef;
}
#line 195 "platform"
R.Set(R.Get(th4623, KG.k__s), KG.k_m, ((V)R.Arr(a_705, b_706, c_707, d_708, e_709, f_710)));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_transform, R.Fn("transform", 6, (V th4624, V a_711, V b_712, V c_713, V d_714, V e_715, V f_716) => {
V m_717 = default;
#line 196 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, a_711, b_712, c_713, d_714, e_715, f_716)))
{
#line 196 "platform"
return V.Undef;
}
#line 196 "platform"
m_717 = R.Get(R.Get(th4624, KG.k__s), KG.k_m);
#line 196 "platform"
R.Set(R.Get(th4624, KG.k__s), KG.k_m, ((V)R.Arr(R.Add(R.Mul(R.GetI(m_717, ((V)0)), a_711), R.Mul(R.GetI(m_717, ((V)2)), b_712)), R.Add(R.Mul(R.GetI(m_717, ((V)1)), a_711), R.Mul(R.GetI(m_717, ((V)3)), b_712)), R.Add(R.Mul(R.GetI(m_717, ((V)0)), c_713), R.Mul(R.GetI(m_717, ((V)2)), d_714)), R.Add(R.Mul(R.GetI(m_717, ((V)1)), c_713), R.Mul(R.GetI(m_717, ((V)3)), d_714)), R.Add(R.Add(R.Mul(R.GetI(m_717, ((V)0)), e_715), R.Mul(R.GetI(m_717, ((V)2)), f_716)), R.GetI(m_717, ((V)4))), R.Add(R.Add(R.Mul(R.GetI(m_717, ((V)1)), e_715), R.Mul(R.GetI(m_717, ((V)3)), f_716)), R.GetI(m_717, ((V)5))))));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_translate, R.Fn("translate", 2, (V th4625, V x_718, V y_719) => {
V m_720 = default;
#line 197 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_718, y_719)))
{
#line 197 "platform"
return V.Undef;
}
#line 197 "platform"
m_720 = R.Get(R.Get(th4625, KG.k__s), KG.k_m);
#line 197 "platform"
R.Set(R.Get(th4625, KG.k__s), KG.k_m, ((V)R.Arr(R.GetI(m_720, ((V)0)), R.GetI(m_720, ((V)1)), R.GetI(m_720, ((V)2)), R.GetI(m_720, ((V)3)), R.Add(R.Add(R.Mul(R.GetI(m_720, ((V)0)), x_718), R.Mul(R.GetI(m_720, ((V)2)), y_719)), R.GetI(m_720, ((V)4))), R.Add(R.Add(R.Mul(R.GetI(m_720, ((V)1)), x_718), R.Mul(R.GetI(m_720, ((V)3)), y_719)), R.GetI(m_720, ((V)5))))));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_scale, R.Fn("scale", 2, (V th4626, V x_721, V y_722) => {
V m_723 = default;
#line 198 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_721, y_722)))
{
#line 198 "platform"
return V.Undef;
}
#line 198 "platform"
m_723 = R.Get(R.Get(th4626, KG.k__s), KG.k_m);
#line 198 "platform"
R.Set(R.Get(th4626, KG.k__s), KG.k_m, ((V)R.Arr(R.Mul(R.GetI(m_723, ((V)0)), x_721), R.Mul(R.GetI(m_723, ((V)1)), x_721), R.Mul(R.GetI(m_723, ((V)2)), y_722), R.Mul(R.GetI(m_723, ((V)3)), y_722), R.GetI(m_723, ((V)4)), R.GetI(m_723, ((V)5)))));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_rotate, R.Fn("rotate", 1, (V th4627, V a_724) => {
V c_725 = default;
V s_726 = default;
#line 199 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, a_724)))
{
#line 199 "platform"
return V.Undef;
}
#line 199 "platform"
c_725 = R.CallM(GL.c_Math.Get(), KG.k_cos, a_724);
s_726 = R.CallM(GL.c_Math.Get(), KG.k_sin, a_724);
#line 199 "platform"
R.CallMN(th4627, KG.k_transform, c_725, s_726, R.Neg(s_726), c_725, ((V)0), ((V)0));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_setTransform, R.Fn("setTransform", 6, (V th4628, V a_727, V b_728, V c_729, V d_730, V e_731, V f_732) => {
V _t4629 = default, _t4630 = default, _t4631 = default, _t4632 = default, _t4633 = default, _t4634 = default, _t4635 = default, _t4636 = default;
#line 200 "platform"
if ((R.SEq(((V)R.TypeOf(a_727)), ((V)"object")) && R.T(a_727)))
{
V m_733 = default;
#line 200 "platform"
m_733 = a_727;
#line 200 "platform"
R.CallMN(th4628, KG.k__setM, (!(R.Get(m_733, KG.k_a)).IsUndef ? R.Get(m_733, KG.k_a) : (!(R.Get(m_733, KG.k_m11)).IsUndef ? R.Get(m_733, KG.k_m11) : ((V)1))), (R.T(_t4629 = (R.T(_t4630 = R.Get(m_733, KG.k_b)) ? _t4630 : R.Get(m_733, KG.k_m12))) ? _t4629 : ((V)0)), (R.T(_t4631 = (R.T(_t4632 = R.Get(m_733, KG.k_c)) ? _t4632 : R.Get(m_733, KG.k_m21))) ? _t4631 : ((V)0)), (!(R.Get(m_733, KG.k_d)).IsUndef ? R.Get(m_733, KG.k_d) : (!(R.Get(m_733, KG.k_m22)).IsUndef ? R.Get(m_733, KG.k_m22) : ((V)1))), (R.T(_t4633 = (R.T(_t4634 = R.Get(m_733, KG.k_e)) ? _t4634 : R.Get(m_733, KG.k_m41))) ? _t4633 : ((V)0)), (R.T(_t4635 = (R.T(_t4636 = R.Get(m_733, KG.k_f)) ? _t4636 : R.Get(m_733, KG.k_m42))) ? _t4635 : ((V)0)));
}
else
{
#line 200 "platform"
if ((a_727).IsUndef)
{
#line 200 "platform"
R.Set(R.Get(th4628, KG.k__s), KG.k_m, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0))));
}
else
{
#line 200 "platform"
R.CallMN(th4628, KG.k__setM, R.Pos(a_727), R.Pos(b_728), R.Pos(c_729), R.Pos(d_730), R.Pos(e_731), R.Pos(f_732));
}
}
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_resetTransform, R.Fn("resetTransform", 0, (V th4637) => {
#line 201 "platform"
R.Set(R.Get(th4637, KG.k__s), KG.k_m, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0))));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_getTransform, R.Fn("getTransform", 0, (V th4638) => {
V m_734 = default;
#line 202 "platform"
m_734 = R.Get(R.Get(th4638, KG.k__s), KG.k_m);
#line 202 "platform"
return R.New(DOMMatrix_70, ((V)R.Arr(R.GetI(m_734, ((V)0)), R.GetI(m_734, ((V)1)), R.GetI(m_734, ((V)2)), R.GetI(m_734, ((V)3)), R.GetI(m_734, ((V)4)), R.GetI(m_734, ((V)5)))));
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_fillStyle, R.Fn("get fillStyle", 0, (V th4639) => {
#line 204 "platform"
return R.Get(R.Get(th4639, KG.k__s), KG.k_fs);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_fillStyle, R.Fn("set fillStyle", 1, (V th4640, V v_735) => {
#line 205 "platform"
R.CallM(th4640, KG.k__style, v_735, V.True);
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_strokeStyle, R.Fn("get strokeStyle", 0, (V th4641) => {
#line 206 "platform"
return R.Get(R.Get(th4641, KG.k__s), KG.k_ss);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_strokeStyle, R.Fn("set strokeStyle", 1, (V th4642, V v_736) => {
#line 207 "platform"
R.CallM(th4642, KG.k__style, v_736, V.False);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__style, R.Fn("_style", 2, (V th4643, V v_737, V fill_738) => {
#line 209 "platform"
if (R.InstOf(v_737, CanvasGradient_59))
{
#line 209 "platform"
R.CallM(th4643, KG.k__sel);
#line 209 "platform"
R.CallM(v_737, KG.k__emit);
#line 209 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 209 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(fill_738) ? R.Get(__CMD_41, KG.k_FILLG) : R.Get(__CMD_41, KG.k_STROKEG)));
#line 209 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(v_737, KG.k__id));
}
else
{
#line 210 "platform"
if (R.InstOf(v_737, CanvasPattern_61))
{
#line 210 "platform"
R.CallM(th4643, KG.k__sel);
#line 210 "platform"
R.CallM(v_737, KG.k__emit);
#line 210 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 210 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(fill_738) ? R.Get(__CMD_41, KG.k_FILLP) : R.Get(__CMD_41, KG.k_STROKEP)));
#line 210 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(v_737, KG.k__id));
}
else
{
V c_739 = default;
#line 211 "platform"
c_739 = R.Call(__parseColor_38, V.Undef, v_737);
#line 211 "platform"
if (!R.T(c_739))
{
#line 211 "platform"
return V.Undef;
}
#line 211 "platform"
R.CallM(th4643, KG.k__o, (R.T(fill_738) ? R.Get(__CMD_41, KG.k_FILLC) : R.Get(__CMD_41, KG.k_STROKEC)), ((V)4));
#line 211 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_739, ((V)0)));
#line 211 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_739, ((V)1)));
#line 211 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_739, ((V)2)));
#line 211 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_739, ((V)3)));
#line 211 "platform"
v_737 = R.Call(__colorToString_40, V.Undef, c_739);
}
}
#line 212 "platform"
if (R.T(fill_738))
{
#line 212 "platform"
R.Set(R.Get(th4643, KG.k__s), KG.k_fs, v_737);
}
else
{
#line 212 "platform"
R.Set(R.Get(th4643, KG.k__s), KG.k_ss, v_737);
}
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_lineWidth, R.Fn("get lineWidth", 0, (V th4644) => {
#line 213 "platform"
return R.Get(R.Get(th4644, KG.k__s), KG.k_lw);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_lineWidth, R.Fn("set lineWidth", 1, (V th4645, V v_740) => {
#line 213 "platform"
v_740 = R.Pos(v_740);
#line 213 "platform"
if ((!R.Gt(v_740, ((V)0)) || R.SEq(v_740, ((V)double.PositiveInfinity))))
{
#line 213 "platform"
return V.Undef;
}
#line 213 "platform"
R.Set(R.Get(th4645, KG.k__s), KG.k_lw, v_740);
#line 213 "platform"
R.CallM(th4645, KG.k__o, R.Get(__CMD_41, KG.k_LW), ((V)1));
#line 213 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), v_740);
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_lineCap, R.Fn("get lineCap", 0, (V th4646) => {
#line 214 "platform"
return R.Get(R.Get(th4646, KG.k__s), KG.k_cap);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_lineCap, R.Fn("set lineCap", 1, (V th4647, V v_741) => {
#line 214 "platform"
if (!R.In(v_741, __CAPS_53))
{
#line 214 "platform"
return V.Undef;
}
#line 214 "platform"
R.Set(R.Get(th4647, KG.k__s), KG.k_cap, v_741);
#line 214 "platform"
R.CallM(th4647, KG.k__o, R.Get(__CMD_41, KG.k_CAP), ((V)1));
#line 214 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(__CAPS_53, v_741));
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_lineJoin, R.Fn("get lineJoin", 0, (V th4648) => {
#line 215 "platform"
return R.Get(R.Get(th4648, KG.k__s), KG.k_join);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_lineJoin, R.Fn("set lineJoin", 1, (V th4649, V v_742) => {
#line 215 "platform"
if (!R.In(v_742, __JOINS_54))
{
#line 215 "platform"
return V.Undef;
}
#line 215 "platform"
R.Set(R.Get(th4649, KG.k__s), KG.k_join, v_742);
#line 215 "platform"
R.CallM(th4649, KG.k__o, R.Get(__CMD_41, KG.k_JOIN), ((V)1));
#line 215 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(__JOINS_54, v_742));
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_miterLimit, R.Fn("get miterLimit", 0, (V th4650) => {
#line 216 "platform"
return R.Get(R.Get(th4650, KG.k__s), KG.k_ml);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_miterLimit, R.Fn("set miterLimit", 1, (V th4651, V v_743) => {
#line 216 "platform"
v_743 = R.Pos(v_743);
#line 216 "platform"
if ((!R.Gt(v_743, ((V)0)) || R.SEq(v_743, ((V)double.PositiveInfinity))))
{
#line 216 "platform"
return V.Undef;
}
#line 216 "platform"
R.Set(R.Get(th4651, KG.k__s), KG.k_ml, v_743);
#line 216 "platform"
R.CallM(th4651, KG.k__o, R.Get(__CMD_41, KG.k_MITER), ((V)1));
#line 216 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), v_743);
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_globalAlpha, R.Fn("get globalAlpha", 0, (V th4652) => {
#line 217 "platform"
return R.Get(R.Get(th4652, KG.k__s), KG.k_ga);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_globalAlpha, R.Fn("set globalAlpha", 1, (V th4653, V v_744) => {
#line 217 "platform"
v_744 = R.Pos(v_744);
#line 217 "platform"
if (!(R.Ge(v_744, ((V)0)) && R.Le(v_744, ((V)1))))
{
#line 217 "platform"
return V.Undef;
}
#line 217 "platform"
R.Set(R.Get(th4653, KG.k__s), KG.k_ga, v_744);
#line 217 "platform"
R.CallM(th4653, KG.k__o, R.Get(__CMD_41, KG.k_ALPHA), ((V)1));
#line 217 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), v_744);
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_globalCompositeOperation, R.Fn("get globalCompositeOperation", 0, (V th4654) => {
#line 218 "platform"
return R.Get(R.Get(th4654, KG.k__s), KG.k_gco);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_globalCompositeOperation, R.Fn("set globalCompositeOperation", 1, (V th4655, V v_745) => {
V i_746 = default;
#line 218 "platform"
i_746 = R.CallM(__COMPS_55, KG.k_indexOf, v_745);
#line 218 "platform"
if (R.Lt(i_746, ((V)0)))
{
#line 218 "platform"
return V.Undef;
}
#line 218 "platform"
R.Set(R.Get(th4655, KG.k__s), KG.k_gco, v_745);
#line 218 "platform"
R.CallM(th4655, KG.k__o, R.Get(__CMD_41, KG.k_COMP), ((V)1));
#line 218 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), i_746);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__shadow, R.Fn("_shadow", 0, (V th4656) => {
V _t4657 = default;
V s_747 = default;
V c_748 = default;
#line 219 "platform"
s_747 = R.Get(th4656, KG.k__s);
#line 219 "platform"
c_748 = (R.T(_t4657 = R.Call(__parseColor_38, V.Undef, R.Get(s_747, KG.k_sc))) ? _t4657 : ((V)R.Arr(((V)0), ((V)0), ((V)0), ((V)0))));
#line 219 "platform"
R.CallM(th4656, KG.k__o, R.Get(__CMD_41, KG.k_SHADOW), ((V)7));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(s_747, KG.k_sb));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_748, ((V)0)));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_748, ((V)1)));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_748, ((V)2)));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(c_748, ((V)3)));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(s_747, KG.k_sox));
#line 219 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(s_747, KG.k_soy));
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_shadowBlur, R.Fn("get shadowBlur", 0, (V th4658) => {
#line 220 "platform"
return R.Get(R.Get(th4658, KG.k__s), KG.k_sb);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_shadowBlur, R.Fn("set shadowBlur", 1, (V th4659, V v_749) => {
#line 220 "platform"
v_749 = R.Pos(v_749);
#line 220 "platform"
if ((!R.Ge(v_749, ((V)0)) || R.SEq(v_749, ((V)double.PositiveInfinity))))
{
#line 220 "platform"
return V.Undef;
}
#line 220 "platform"
R.Set(R.Get(th4659, KG.k__s), KG.k_sb, v_749);
#line 220 "platform"
R.CallM(th4659, KG.k__shadow);
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_shadowColor, R.Fn("get shadowColor", 0, (V th4660) => {
#line 221 "platform"
return R.Get(R.Get(th4660, KG.k__s), KG.k_sc);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_shadowColor, R.Fn("set shadowColor", 1, (V th4661, V v_750) => {
V c_751 = default;
#line 221 "platform"
c_751 = R.Call(__parseColor_38, V.Undef, v_750);
#line 221 "platform"
if (!R.T(c_751))
{
#line 221 "platform"
return V.Undef;
}
#line 221 "platform"
R.Set(R.Get(th4661, KG.k__s), KG.k_sc, R.Call(__colorToString_40, V.Undef, c_751));
#line 221 "platform"
R.CallM(th4661, KG.k__shadow);
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_shadowOffsetX, R.Fn("get shadowOffsetX", 0, (V th4662) => {
#line 222 "platform"
return R.Get(R.Get(th4662, KG.k__s), KG.k_sox);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_shadowOffsetX, R.Fn("set shadowOffsetX", 1, (V th4663, V v_752) => {
#line 222 "platform"
v_752 = R.Pos(v_752);
#line 222 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, v_752)))
{
#line 222 "platform"
return V.Undef;
}
#line 222 "platform"
R.Set(R.Get(th4663, KG.k__s), KG.k_sox, v_752);
#line 222 "platform"
R.CallM(th4663, KG.k__shadow);
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_shadowOffsetY, R.Fn("get shadowOffsetY", 0, (V th4664) => {
#line 223 "platform"
return R.Get(R.Get(th4664, KG.k__s), KG.k_soy);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_shadowOffsetY, R.Fn("set shadowOffsetY", 1, (V th4665, V v_753) => {
#line 223 "platform"
v_753 = R.Pos(v_753);
#line 223 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, v_753)))
{
#line 223 "platform"
return V.Undef;
}
#line 223 "platform"
R.Set(R.Get(th4665, KG.k__s), KG.k_soy, v_753);
#line 223 "platform"
R.CallM(th4665, KG.k__shadow);
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_font, R.Fn("get font", 0, (V th4666) => {
#line 224 "platform"
return R.Get(R.Get(th4666, KG.k__s), KG.k_font);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_font, R.Fn("set font", 1, (V th4667, V v_754) => {
#line 224 "platform"
v_754 = R.Call(GL.c_String.Get(), V.Undef, v_754);
#line 224 "platform"
if (!R.T(R.Call(__fontValid_71, V.Undef, v_754)))
{
#line 224 "platform"
return V.Undef;
}
#line 224 "platform"
R.Set(R.Get(th4667, KG.k__s), KG.k_font, R.Call(__fontNorm_72, V.Undef, v_754));
#line 224 "platform"
R.CallM(th4667, KG.k__o, R.Get(__CMD_41, KG.k_FONT), ((V)1));
#line 224 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, R.Get(R.Get(th4667, KG.k__s), KG.k_font)));
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_textAlign, R.Fn("get textAlign", 0, (V th4668) => {
#line 225 "platform"
return R.Get(R.Get(th4668, KG.k__s), KG.k_ta);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_textAlign, R.Fn("set textAlign", 1, (V th4669, V v_755) => {
#line 225 "platform"
if (!R.In(v_755, __ALIGNS_56))
{
#line 225 "platform"
return V.Undef;
}
#line 225 "platform"
R.Set(R.Get(th4669, KG.k__s), KG.k_ta, v_755);
#line 225 "platform"
R.CallM(th4669, KG.k__o, R.Get(__CMD_41, KG.k_ALIGN), ((V)1));
#line 225 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(__ALIGNS_56, v_755));
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_textBaseline, R.Fn("get textBaseline", 0, (V th4670) => {
#line 226 "platform"
return R.Get(R.Get(th4670, KG.k__s), KG.k_tb);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_textBaseline, R.Fn("set textBaseline", 1, (V th4671, V v_756) => {
#line 226 "platform"
if (!R.In(v_756, __BASES_57))
{
#line 226 "platform"
return V.Undef;
}
#line 226 "platform"
R.Set(R.Get(th4671, KG.k__s), KG.k_tb, v_756);
#line 226 "platform"
R.CallM(th4671, KG.k__o, R.Get(__CMD_41, KG.k_BASE), ((V)1));
#line 226 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(__BASES_57, v_756));
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_direction, R.Fn("get direction", 0, (V th4672) => {
#line 227 "platform"
return R.Get(R.Get(th4672, KG.k__s), KG.k_dir);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_direction, R.Fn("set direction", 1, (V th4673, V v_757) => {
#line 227 "platform"
R.Set(R.Get(th4673, KG.k__s), KG.k_dir, v_757);
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_filter, R.Fn("get filter", 0, (V th4674) => {
#line 228 "platform"
return R.Get(R.Get(th4674, KG.k__s), KG.k_filter);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_filter, R.Fn("set filter", 1, (V th4675, V v_758) => {
#line 228 "platform"
v_758 = R.Call(GL.c_String.Get(), V.Undef, v_758);
#line 228 "platform"
R.Set(R.Get(th4675, KG.k__s), KG.k_filter, v_758);
#line 228 "platform"
R.CallM(th4675, KG.k__o, R.Get(__CMD_41, KG.k_FILTER), ((V)1));
#line 228 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, v_758));
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_imageSmoothingEnabled, R.Fn("get imageSmoothingEnabled", 0, (V th4676) => {
#line 229 "platform"
return R.Get(R.Get(th4676, KG.k__s), KG.k_ise);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_imageSmoothingEnabled, R.Fn("set imageSmoothingEnabled", 1, (V th4677, V v_759) => {
#line 229 "platform"
R.Set(R.Get(th4677, KG.k__s), KG.k_ise, V.Bool(!!R.T(v_759)));
#line 229 "platform"
R.CallM(th4677, KG.k__o, R.Get(__CMD_41, KG.k_SMOOTH), ((V)1));
#line 229 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(v_759) ? ((V)1) : ((V)0)));
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_imageSmoothingQuality, R.Fn("get imageSmoothingQuality", 0, (V th4678) => {
#line 230 "platform"
return R.Get(R.Get(th4678, KG.k__s), KG.k_isq);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_imageSmoothingQuality, R.Fn("set imageSmoothingQuality", 1, (V th4679, V v_760) => {
#line 230 "platform"
R.Set(R.Get(th4679, KG.k__s), KG.k_isq, v_760);
return V.Undef;
}));
R.Getter(_cls4609, false, KG.k_lineDashOffset, R.Fn("get lineDashOffset", 0, (V th4680) => {
#line 231 "platform"
return R.Get(R.Get(th4680, KG.k__s), KG.k_ldo);
return V.Undef;
}));
R.Setter(_cls4609, false, KG.k_lineDashOffset, R.Fn("set lineDashOffset", 1, (V th4681, V v_761) => {
#line 231 "platform"
v_761 = R.Pos(v_761);
#line 231 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, v_761)))
{
#line 231 "platform"
return V.Undef;
}
#line 231 "platform"
R.Set(R.Get(th4681, KG.k__s), KG.k_ldo, v_761);
#line 231 "platform"
R.CallM(th4681, KG.k__dash);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_setLineDash, R.Fn("setLineDash", 1, (V th4682, V a_762) => {
V d_763 = default;
#line 232 "platform"
if (!R.T(R.CallM(GL.c_Array.Get(), KG.k_isArray, a_762)))
{
#line 232 "platform"
return V.Undef;
}
#line 232 "platform"
{
foreach (V _it4683 in R.Iter(a_762))
{
V x_764 = default;
x_764 = _it4683;
{
#line 232 "platform"
if ((!R.Ge(x_764, ((V)0)) || R.SEq(x_764, ((V)double.PositiveInfinity))))
{
#line 232 "platform"
return V.Undef;
}
}
}
}
#line 232 "platform"
d_763 = R.CallM(a_762, KG.k_map, GL.c_Number.Get());
#line 232 "platform"
if (R.T(R.Mod(R.Get(d_763, KG.k_length), ((V)2))))
{
#line 232 "platform"
d_763 = R.CallM(d_763, KG.k_concat, d_763);
}
#line 232 "platform"
R.Set(R.Get(th4682, KG.k__s), KG.k_dash, d_763);
#line 232 "platform"
R.CallM(th4682, KG.k__dash);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_getLineDash, R.Fn("getLineDash", 0, (V th4684) => {
#line 233 "platform"
return R.CallM(R.Get(R.Get(th4684, KG.k__s), KG.k_dash), KG.k_slice);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__dash, R.Fn("_dash", 0, (V th4685) => {
V d_765 = default;
#line 234 "platform"
d_765 = R.Get(R.Get(th4685, KG.k__s), KG.k_dash);
#line 234 "platform"
R.CallM(th4685, KG.k__o, R.Get(__CMD_41, KG.k_DASH), R.Add(R.Get(d_765, KG.k_length), ((V)2)));
#line 234 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(d_765, KG.k_length));
#line 234 "platform"
{
foreach (V _it4686 in R.Iter(d_765))
{
V x_766 = default;
x_766 = _it4686;
{
#line 234 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_766);
}
}
}
#line 234 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(R.Get(th4685, KG.k__s), KG.k_ldo));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_createLinearGradient, R.Fn("createLinearGradient", 4, (V th4687, V x0_767, V y0_768, V x1_769, V y1_770) => {
#line 235 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x0_767, y0_768, x1_769, y1_770)))
{
#line 235 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"non-finite")));
}
#line 235 "platform"
return R.New(CanvasGradient_59, ((V)0), ((V)R.Arr(x0_767, y0_768, ((V)0), x1_769, y1_770, ((V)0))));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_createRadialGradient, R.Fn("createRadialGradient", 6, (V th4688, V x0_771, V y0_772, V r0_773, V x1_774, V y1_775, V r1_776) => {
#line 236 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, x0_771, y0_772, r0_773, x1_774, y1_775, r1_776)))
{
#line 236 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"non-finite")));
}
#line 236 "platform"
if ((R.Lt(r0_773, ((V)0)) || R.Lt(r1_776, ((V)0))))
{
#line 236 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"negative radius"), ((V)"IndexSizeError")));
}
#line 236 "platform"
return R.New(CanvasGradient_59, ((V)1), ((V)R.Arr(x0_771, y0_772, r0_773, x1_774, y1_775, r1_776)));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_createConicGradient, R.Fn("createConicGradient", 3, (V th4689, V a_777, V x_778, V y_779) => {
#line 237 "platform"
return R.New(CanvasGradient_59, ((V)2), ((V)R.Arr(x_778, y_779, a_777, ((V)0), ((V)0), ((V)0))));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_createPattern, R.Fn("createPattern", 2, (V th4690, V src_780, V rep_781) => {
#line 238 "platform"
if ((!R.T(src_780) || !R.T(R.Get(src_780, KG.k__cid))))
{
#line 238 "platform"
return V.Null;
}
#line 238 "platform"
return R.New(CanvasPattern_61, src_780, rep_781);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_beginPath, R.Fn("beginPath", 0, (V th4691) => {
#line 240 "platform"
R.CallM(th4691, KG.k__o, R.Get(__CMD_41, KG.k_BEGIN), ((V)0));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_closePath, R.Fn("closePath", 0, (V th4692) => {
#line 241 "platform"
R.CallM(th4692, KG.k__o, R.Get(__CMD_41, KG.k_CLOSE), ((V)0));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_moveTo, R.Fn("moveTo", 2, (V th4693, V x_782, V y_783) => {
#line 242 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_782, y_783)))
{
#line 242 "platform"
return V.Undef;
}
#line 242 "platform"
R.CallM(th4693, KG.k__p2, R.Get(__CMD_41, KG.k_MOVE), x_782, y_783);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_lineTo, R.Fn("lineTo", 2, (V th4694, V x_784, V y_785) => {
#line 243 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_784, y_785)))
{
#line 243 "platform"
return V.Undef;
}
#line 243 "platform"
R.CallM(th4694, KG.k__p2, R.Get(__CMD_41, KG.k_LINE), x_784, y_785);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__p2, R.Fn("_p2", 3, (V th4695, V op_786, V x_787, V y_788) => {
#line 244 "platform"
R.CallM(th4695, KG.k__sel);
#line 244 "platform"
R.CallM(th4695, KG.k__mat);
#line 244 "platform"
R.Call(__grow_47, V.Undef, ((V)3));
#line 244 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), op_786);
#line 244 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_787);
#line 244 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_788);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_quadraticCurveTo, R.Fn("quadraticCurveTo", 4, (V th4696, V a_789, V b_790, V c_791, V d_792) => {
#line 245 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, a_789, b_790, c_791, d_792)))
{
#line 245 "platform"
return V.Undef;
}
#line 245 "platform"
R.CallM(th4696, KG.k__sel);
#line 245 "platform"
R.CallM(th4696, KG.k__mat);
#line 245 "platform"
R.Call(__grow_47, V.Undef, ((V)5));
#line 245 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_QUAD));
#line 245 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), a_789);
#line 245 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), b_790);
#line 245 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), c_791);
#line 245 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), d_792);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_bezierCurveTo, R.Fn("bezierCurveTo", 6, (V th4697, V a_793, V b_794, V c_795, V d_796, V e_797, V f_798) => {
#line 246 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, a_793, b_794, c_795, d_796, e_797, f_798)))
{
#line 246 "platform"
return V.Undef;
}
#line 246 "platform"
R.CallM(th4697, KG.k__sel);
#line 246 "platform"
R.CallM(th4697, KG.k__mat);
#line 246 "platform"
R.Call(__grow_47, V.Undef, ((V)7));
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_BEZ));
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), a_793);
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), b_794);
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), c_795);
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), d_796);
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), e_797);
#line 246 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), f_798);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_arc, R.Fn("arc", 6, (V th4698, V x_799, V y_800, V r_801, V s_802, V e_803, V ccw_804) => {
#line 247 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_799, y_800, r_801, s_802, e_803)))
{
#line 247 "platform"
return V.Undef;
}
#line 247 "platform"
if (R.Lt(r_801, ((V)0)))
{
#line 247 "platform"
throw new JsThrow(R.New(DOMException_77, R.Add(R.Add(((V)"The radius provided ("), r_801), ((V)") is negative.")), ((V)"IndexSizeError")));
}
#line 247 "platform"
R.CallM(th4698, KG.k__sel);
#line 247 "platform"
R.CallM(th4698, KG.k__mat);
#line 247 "platform"
R.Call(__grow_47, V.Undef, ((V)7));
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_ARC));
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_799);
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_800);
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), r_801);
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), s_802);
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), e_803);
#line 247 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(ccw_804) ? ((V)1) : ((V)0)));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_arcTo, R.Fn("arcTo", 5, (V th4699, V a_805, V b_806, V c_807, V d_808, V r_809) => {
#line 248 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, a_805, b_806, c_807, d_808, r_809)))
{
#line 248 "platform"
return V.Undef;
}
#line 248 "platform"
if (R.Lt(r_809, ((V)0)))
{
#line 248 "platform"
throw new JsThrow(R.New(DOMException_77, R.Add(R.Add(((V)"The radius provided ("), r_809), ((V)") is negative.")), ((V)"IndexSizeError")));
}
#line 248 "platform"
R.CallM(th4699, KG.k__sel);
#line 248 "platform"
R.CallM(th4699, KG.k__mat);
#line 248 "platform"
R.Call(__grow_47, V.Undef, ((V)6));
#line 248 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_ARCTO));
#line 248 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), a_805);
#line 248 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), b_806);
#line 248 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), c_807);
#line 248 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), d_808);
#line 248 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), r_809);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_ellipse, R.Fn("ellipse", 8, (V th4700, V[] args4700) => {
V x_810 = default;
V y_811 = default;
V rx_812 = default;
V ry_813 = default;
V rot_814 = default;
V s_815 = default;
V e_816 = default;
V ccw_817 = default;
x_810 = R.Arg(args4700, 0);
y_811 = R.Arg(args4700, 1);
rx_812 = R.Arg(args4700, 2);
ry_813 = R.Arg(args4700, 3);
rot_814 = R.Arg(args4700, 4);
s_815 = R.Arg(args4700, 5);
e_816 = R.Arg(args4700, 6);
ccw_817 = R.Arg(args4700, 7);
#line 249 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, x_810, y_811, rx_812, ry_813, rot_814, s_815, e_816)))
{
#line 249 "platform"
return V.Undef;
}
#line 249 "platform"
if ((R.Lt(rx_812, ((V)0)) || R.Lt(ry_813, ((V)0))))
{
#line 249 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"The radius provided is negative."), ((V)"IndexSizeError")));
}
#line 249 "platform"
R.CallM(th4700, KG.k__sel);
#line 249 "platform"
R.CallM(th4700, KG.k__mat);
#line 249 "platform"
R.Call(__grow_47, V.Undef, ((V)9));
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_ELL));
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_810);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_811);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), rx_812);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), ry_813);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), rot_814);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), s_815);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), e_816);
#line 249 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(ccw_817) ? ((V)1) : ((V)0)));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_rect, R.Fn("rect", 4, (V th4701, V x_818, V y_819, V w_820, V h_821) => {
#line 250 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_818, y_819, w_820, h_821)))
{
#line 250 "platform"
return V.Undef;
}
#line 250 "platform"
R.CallM(th4701, KG.k__sel);
#line 250 "platform"
R.CallM(th4701, KG.k__mat);
#line 250 "platform"
R.Call(__grow_47, V.Undef, ((V)5));
#line 250 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_RECT));
#line 250 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_818);
#line 250 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_819);
#line 250 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), w_820);
#line 250 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), h_821);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_roundRect, R.Fn("roundRect", 5, (V th4702, V x_822, V y_823, V w_824, V h_825, V r_826) => {
V R_827 = default;
#line 251 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_822, y_823, w_824, h_825)))
{
#line 251 "platform"
return V.Undef;
}
#line 251 "platform"
R_827 = R.Call(__rrRadii_68, V.Undef, r_826);
#line 251 "platform"
R.CallM(th4702, KG.k__sel);
#line 251 "platform"
R.CallM(th4702, KG.k__mat);
#line 251 "platform"
R.Call(__grow_47, V.Undef, ((V)14));
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_RRECT));
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_822);
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_823);
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), w_824);
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), h_825);
#line 251 "platform"
{
foreach (V _it4703 in R.Iter(R_827))
{
V q_828 = default;
q_828 = _it4703;
{
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(q_828, ((V)0)));
#line 251 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(q_828, ((V)1)));
}
}
}
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__replay, R.Fn("_replay", 1, (V th4704, V p_829) => {
V saveM_830 = default;
#line 252 "platform"
R.CallM(th4704, KG.k__mat);
#line 252 "platform"
saveM_830 = R.CallM(R.Get(R.Get(th4704, KG.k__s), KG.k_m), KG.k_slice);
#line 252 "platform"
{
foreach (V _it4705 in R.Iter(R.Get(p_829, KG.k__ops)))
{
V o_831 = default;
o_831 = _it4705;
{
V op_832 = default;
#line 252 "platform"
op_832 = R.GetI(o_831, ((V)0));
#line 253 "platform"
if (R.SEq(op_832, ((V)"M")))
{
#line 253 "platform"
if (R.T(R.GetI(o_831, ((V)1))))
{
V m_833 = default;
#line 253 "platform"
m_833 = R.GetI(o_831, ((V)1));
#line 253 "platform"
R.CallMN(th4704, KG.k_transform, R.Get(m_833, KG.k_a), R.Get(m_833, KG.k_b), R.Get(m_833, KG.k_c), R.Get(m_833, KG.k_d), R.Get(m_833, KG.k_e), R.Get(m_833, KG.k_f));
}
else
{
#line 253 "platform"
R.Set(R.Get(th4704, KG.k__s), KG.k_m, R.CallM(saveM_830, KG.k_slice));
}
#line 253 "platform"
R.CallM(th4704, KG.k__mat);
#line 253 "platform"
continue;
}
#line 254 "platform"
if (R.SEq(op_832, ((V)"RR")))
{
#line 254 "platform"
R.CallM(th4704, KG.k_roundRect, R.GetI(o_831, ((V)1)), R.GetI(o_831, ((V)2)), R.GetI(o_831, ((V)3)), R.GetI(o_831, ((V)4)), R.GetI(o_831, ((V)5)));
#line 254 "platform"
continue;
}
#line 255 "platform"
if (R.SEq(op_832, R.Get(__CMD_41, KG.k_SVGPATH)))
{
#line 255 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 255 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), op_832);
#line 255 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, R.GetI(o_831, ((V)1))));
#line 255 "platform"
continue;
}
#line 256 "platform"
if ((((((((R.SEq(op_832, R.Get(__CMD_41, KG.k_ARC)) || R.SEq(op_832, R.Get(__CMD_41, KG.k_ELL))) || R.SEq(op_832, R.Get(__CMD_41, KG.k_ARCTO))) || R.SEq(op_832, R.Get(__CMD_41, KG.k_QUAD))) || R.SEq(op_832, R.Get(__CMD_41, KG.k_BEZ))) || R.SEq(op_832, R.Get(__CMD_41, KG.k_MOVE))) || R.SEq(op_832, R.Get(__CMD_41, KG.k_LINE))) || R.SEq(op_832, R.Get(__CMD_41, KG.k_RECT))))
{
V ok_834 = default;
#line 256 "platform"
ok_834 = V.True;
#line 256 "platform"
{
V i_835 = default;
i_835 = ((V)1);
for (; R.Lt(i_835, R.Get(o_831, KG.k_length)); R.PostInc(ref i_835, 1))
{
V v_836 = default;
#line 256 "platform"
v_836 = R.GetI(o_831, i_835);
#line 256 "platform"
if (((!R.SEq(v_836, v_836) || R.SEq(v_836, ((V)double.PositiveInfinity))) || R.SEq(v_836, R.Neg(((V)double.PositiveInfinity)))))
{
#line 256 "platform"
ok_834 = V.False;
#line 256 "platform"
break;
}
}
}
#line 256 "platform"
if (!R.T(ok_834))
{
#line 256 "platform"
continue;
}
}
#line 257 "platform"
R.Call(__grow_47, V.Undef, R.Get(o_831, KG.k_length));
#line 257 "platform"
{
V i_837 = default;
i_837 = ((V)0);
for (; R.Lt(i_837, R.Get(o_831, KG.k_length)); R.PostInc(ref i_837, 1))
{
#line 257 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(o_831, i_837));
}
}
}
}
}
#line 258 "platform"
R.Set(R.Get(th4704, KG.k__s), KG.k_m, saveM_830);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__withPath, R.Fn("_withPath", 2, (V th4706, V p_838, V fn_839) => {
#line 259 "platform"
R.CallM(th4706, KG.k__o, R.Get(__CMD_41, KG.k_PSAVE), ((V)0));
#line 259 "platform"
R.CallM(th4706, KG.k__o, R.Get(__CMD_41, KG.k_BEGIN), ((V)0));
#line 259 "platform"
R.CallM(th4706, KG.k__replay, p_838);
#line 259 "platform"
R.Call(fn_839, V.Undef);
#line 259 "platform"
R.CallM(th4706, KG.k__o, R.Get(__CMD_41, KG.k_PRESTORE), ((V)0));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__rule, R.Fn("_rule", 1, (V th4707, V r_840) => {
#line 260 "platform"
return (R.SEq(r_840, ((V)"evenodd")) ? ((V)1) : ((V)0));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_fill, R.Fn("fill", 2, (V th4708, V a_841, V b_842) => {
#line 261 "platform"
if (R.InstOf(a_841, Path2D_66))
{
#line 261 "platform"
R.CallM(th4708, KG.k__withPath, a_841, ((V)R.Fn("", 0, (V _ath4709) => {
return R.CallM(th4708, KG.k__fill, R.CallM(th4708, KG.k__rule, b_842));
})));
}
else
{
#line 261 "platform"
R.CallM(th4708, KG.k__fill, R.CallM(th4708, KG.k__rule, a_841));
}
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__fill, R.Fn("_fill", 1, (V th4710, V rule_843) => {
#line 262 "platform"
R.CallM(th4710, KG.k__sel);
#line 262 "platform"
R.CallM(th4710, KG.k__mat);
#line 262 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 262 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_FILL));
#line 262 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), rule_843);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_stroke, R.Fn("stroke", 1, (V th4711, V p_844) => {
#line 263 "platform"
if (R.InstOf(p_844, Path2D_66))
{
#line 263 "platform"
R.CallM(th4711, KG.k__withPath, p_844, ((V)R.Fn("", 0, (V _ath4712) => {
return R.CallM(th4711, KG.k__stroke);
})));
}
else
{
#line 263 "platform"
R.CallM(th4711, KG.k__stroke);
}
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__stroke, R.Fn("_stroke", 0, (V th4713) => {
#line 264 "platform"
R.CallM(th4713, KG.k__sel);
#line 264 "platform"
R.CallM(th4713, KG.k__mat);
#line 264 "platform"
R.Call(__grow_47, V.Undef, ((V)1));
#line 264 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_STROKE));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_clip, R.Fn("clip", 2, (V th4714, V a_845, V b_846) => {
#line 265 "platform"
if (R.InstOf(a_845, Path2D_66))
{
#line 265 "platform"
R.CallM(th4714, KG.k__o, R.Get(__CMD_41, KG.k_PSAVE), ((V)0));
#line 265 "platform"
R.CallM(th4714, KG.k__o, R.Get(__CMD_41, KG.k_BEGIN), ((V)0));
#line 265 "platform"
R.CallM(th4714, KG.k__replay, a_845);
#line 265 "platform"
R.CallM(th4714, KG.k__clip, R.CallM(th4714, KG.k__rule, b_846));
#line 265 "platform"
R.CallM(th4714, KG.k__o, R.Get(__CMD_41, KG.k_PRESTORE), ((V)0));
}
else
{
#line 265 "platform"
R.CallM(th4714, KG.k__clip, R.CallM(th4714, KG.k__rule, a_845));
}
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__clip, R.Fn("_clip", 1, (V th4715, V rule_847) => {
#line 266 "platform"
R.CallM(th4715, KG.k__sel);
#line 266 "platform"
R.CallM(th4715, KG.k__mat);
#line 266 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 266 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_CLIP));
#line 266 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), rule_847);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_isPointInPath, R.Fn("isPointInPath", 0, (V th4716) => {
#line 267 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_isPointInStroke, R.Fn("isPointInStroke", 0, (V th4717) => {
#line 267 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_fillRect, R.Fn("fillRect", 4, (V th4718, V x_848, V y_849, V w_850, V h_851) => {
#line 268 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_848, y_849, w_850, h_851)))
{
#line 268 "platform"
return V.Undef;
}
#line 268 "platform"
R.CallM(th4718, KG.k__r, R.Get(__CMD_41, KG.k_FILLRECT), x_848, y_849, w_850, h_851);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_strokeRect, R.Fn("strokeRect", 4, (V th4719, V x_852, V y_853, V w_854, V h_855) => {
#line 269 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_852, y_853, w_854, h_855)))
{
#line 269 "platform"
return V.Undef;
}
#line 269 "platform"
R.CallM(th4719, KG.k__r, R.Get(__CMD_41, KG.k_STROKERECT), x_852, y_853, w_854, h_855);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_clearRect, R.Fn("clearRect", 4, (V th4720, V x_856, V y_857, V w_858, V h_859) => {
#line 270 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_856, y_857, w_858, h_859)))
{
#line 270 "platform"
return V.Undef;
}
#line 270 "platform"
R.CallM(th4720, KG.k__r, R.Get(__CMD_41, KG.k_CLEARRECT), x_856, y_857, w_858, h_859);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__r, R.Fn("_r", 5, (V th4721, V op_860, V x_861, V y_862, V w_863, V h_864) => {
#line 271 "platform"
R.CallM(th4721, KG.k__sel);
#line 271 "platform"
R.CallM(th4721, KG.k__mat);
#line 271 "platform"
R.Call(__grow_47, V.Undef, ((V)5));
#line 271 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), op_860);
#line 271 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_861);
#line 271 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_862);
#line 271 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), w_863);
#line 271 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), h_864);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_fillText, R.Fn("fillText", 4, (V th4722, V t_865, V x_866, V y_867, V mw_868) => {
#line 273 "platform"
R.CallM(th4722, KG.k__text, R.Get(__CMD_41, KG.k_FILLTEXT), t_865, x_866, y_867, mw_868);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_strokeText, R.Fn("strokeText", 4, (V th4723, V t_869, V x_870, V y_871, V mw_872) => {
#line 274 "platform"
R.CallM(th4723, KG.k__text, R.Get(__CMD_41, KG.k_STROKETEXT), t_869, x_870, y_871, mw_872);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k__text, R.Fn("_text", 5, (V th4724, V op_873, V t_874, V x_875, V y_876, V mw_877) => {
#line 275 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_875, y_876)))
{
#line 275 "platform"
return V.Undef;
}
#line 275 "platform"
if ((!(mw_877).IsUndef && (!R.T(R.Call(__finite_67, V.Undef, mw_877)) || R.Le(mw_877, ((V)0)))))
{
#line 275 "platform"
return V.Undef;
}
#line 275 "platform"
t_874 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, t_874), KG.k_replace, ((V)R.Re("[\\t\\n\\f\\r]", "g")), ((V)" "));
#line 275 "platform"
R.CallM(th4724, KG.k__sel);
#line 275 "platform"
R.CallM(th4724, KG.k__mat);
#line 275 "platform"
R.Call(__grow_47, V.Undef, ((V)5));
#line 275 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), op_873);
#line 275 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, t_874));
#line 275 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_875);
#line 275 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), y_876);
#line 275 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), ((mw_877).IsUndef ? ((V)(-1)) : mw_877));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_measureText, R.Fn("measureText", 1, (V th4725, V t_878) => {
#line 276 "platform"
return R.Call(__measure_64, V.Undef, R.Get(R.Get(th4725, KG.k__s), KG.k_font), R.CallM(R.Call(GL.c_String.Get(), V.Undef, t_878), KG.k_replace, ((V)R.Re("[\\t\\n\\f\\r]", "g")), ((V)" ")));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_drawImage, R.Fn("drawImage", 9, (V th4726, V[] args4726) => {
V _t4727 = default;
V img_879 = default;
V a_880 = default;
V b_881 = default;
V c_882 = default;
V d_883 = default;
V e_884 = default;
V f_885 = default;
V g_886 = default;
V h_887 = default;
V src_888 = default;
V iw_889 = default;
V ih_890 = default;
V sx_891 = default;
V sy_892 = default;
V sw_893 = default;
V sh_894 = default;
V dx_895 = default;
V dy_896 = default;
V dw_897 = default;
V dh_898 = default;
img_879 = R.Arg(args4726, 0);
a_880 = R.Arg(args4726, 1);
b_881 = R.Arg(args4726, 2);
c_882 = R.Arg(args4726, 3);
d_883 = R.Arg(args4726, 4);
e_884 = R.Arg(args4726, 5);
f_885 = R.Arg(args4726, 6);
g_886 = R.Arg(args4726, 7);
h_887 = R.Arg(args4726, 8);
#line 279 "platform"
if (!R.T(img_879))
{
#line 279 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"Failed to execute 'drawImage': parameter 1 is not of type 'CanvasImageSource'.")));
}
#line 280 "platform"
src_888 = (R.T(R.Get(img_879, KG.k__cid)) ? img_879 : (R.T(_t4727 = R.Get(img_879, KG.k__canvas)) ? _t4727 : V.Null));
#line 280 "platform"
if (!R.T(src_888))
{
#line 280 "platform"
return V.Undef;
}
#line 281 "platform"
iw_889 = R.Get(src_888, KG.k_width);
ih_890 = R.Get(src_888, KG.k_height);
#line 281 "platform"
if ((!R.T(iw_889) || !R.T(ih_890)))
{
#line 281 "platform"
return V.Undef;
}
#line 282 "platform"
sx_891 = ((V)0);
sy_892 = ((V)0);
sw_893 = iw_889;
sh_894 = ih_890;
dx_895 = V.Undef;
dy_896 = V.Undef;
dw_897 = V.Undef;
dh_898 = V.Undef;
#line 283 "platform"
if ((c_882).IsUndef)
{
#line 283 "platform"
dx_895 = a_880;
#line 283 "platform"
dy_896 = b_881;
#line 283 "platform"
dw_897 = iw_889;
#line 283 "platform"
dh_898 = ih_890;
}
else
{
#line 283 "platform"
if ((e_884).IsUndef)
{
#line 283 "platform"
dx_895 = a_880;
#line 283 "platform"
dy_896 = b_881;
#line 283 "platform"
dw_897 = c_882;
#line 283 "platform"
dh_898 = d_883;
}
else
{
#line 283 "platform"
sx_891 = a_880;
#line 283 "platform"
sy_892 = b_881;
#line 283 "platform"
sw_893 = c_882;
#line 283 "platform"
sh_894 = d_883;
#line 283 "platform"
dx_895 = e_884;
#line 283 "platform"
dy_896 = f_885;
#line 283 "platform"
dw_897 = g_886;
#line 283 "platform"
dh_898 = h_887;
}
}
#line 284 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, sx_891, sy_892, sw_893, sh_894, dx_895, dy_896, dw_897, dh_898)))
{
#line 284 "platform"
return V.Undef;
}
#line 284 "platform"
if ((((R.SEq(sw_893, ((V)0)) || R.SEq(sh_894, ((V)0))) || R.SEq(dw_897, ((V)0))) || R.SEq(dh_898, ((V)0))))
{
#line 284 "platform"
return V.Undef;
}
#line 285 "platform"
if (R.SEq(src_888, R.Get(th4726, KG.k_canvas)))
{
}
#line 286 "platform"
if (R.T(R.Get(src_888, KG.k__flushPending))) {
R.CallM(src_888, KG.k__flushPending);
}
#line 287 "platform"
R.CallM(th4726, KG.k__sel);
#line 287 "platform"
R.CallM(th4726, KG.k__mat);
#line 287 "platform"
R.Call(__grow_47, V.Undef, ((V)10));
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_DRAWIMG));
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(src_888, KG.k__cid));
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), sx_891);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), sy_892);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), sw_893);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), sh_894);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), dx_895);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), dy_896);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), dw_897);
#line 287 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), dh_898);
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_createImageData, R.Fn("createImageData", 2, (V th4728, V w_899, V h_900) => {
#line 288 "platform"
if (R.InstOf(w_899, ImageData_65))
{
#line 288 "platform"
return R.New(ImageData_65, R.Get(w_899, KG.k_width), R.Get(w_899, KG.k_height));
}
#line 288 "platform"
return R.New(ImageData_65, R.CallM(GL.c_Math.Get(), KG.k_abs, R.BitOr(w_899, ((V)0))), R.CallM(GL.c_Math.Get(), KG.k_abs, R.BitOr(h_900, ((V)0))));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_getImageData, R.Fn("getImageData", 4, (V th4729, V x_901, V y_902, V w_903, V h_904) => {
V ab_905 = default;
#line 289 "platform"
R.CallM(th4729, KG.k__sel);
#line 289 "platform"
R.Call(__flushCanvas_50, V.Undef);
#line 289 "platform"
ab_905 = R.CallM(__H_1, KG.k_getImageData, R.Get(R.Get(th4729, KG.k_canvas), KG.k__cid), R.BitOr(x_901, ((V)0)), R.BitOr(y_902, ((V)0)), R.BitOr(w_903, ((V)0)), R.BitOr(h_904, ((V)0)));
#line 289 "platform"
return R.New(ImageData_65, R.New(GL.c_Uint8ClampedArray.Get(), ab_905), R.BitOr(w_903, ((V)0)), R.BitOr(h_904, ((V)0)));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_putImageData, R.Fn("putImageData", 3, (V th4730, V id_906, V x_907, V y_908) => {
#line 290 "platform"
R.CallM(th4730, KG.k__sel);
#line 290 "platform"
R.Call(__flushCanvas_50, V.Undef);
#line 290 "platform"
R.CallMN(__H_1, KG.k_putImageData, R.Get(R.Get(th4730, KG.k_canvas), KG.k__cid), R.BitOr(x_907, ((V)0)), R.BitOr(y_908, ((V)0)), R.Get(id_906, KG.k_width), R.Get(id_906, KG.k_height), (R.SEq(R.Get(R.Get(R.Get(id_906, KG.k_data), KG.k_buffer), KG.k_byteLength), R.Get(R.Get(id_906, KG.k_data), KG.k_length)) ? R.Get(R.Get(id_906, KG.k_data), KG.k_buffer) : R.Get(R.CallM(R.Get(id_906, KG.k_data), KG.k_slice), KG.k_buffer)));
return V.Undef;
}));
R.Method(_cls4609, false, KG.k_getContextAttributes, R.Fn("getContextAttributes", 0, (V th4731) => {
#line 291 "platform"
return ((V)JsObject.New().P(KG.k_alpha, V.Bool(R.SNe(R.Get(R.Get(th4731, KG.k_canvas), KG.k__alpha), V.False))).P(KG.k_desynchronized, V.False).P(KG.k_colorSpace, ((V)"srgb")).P(KG.k_willReadFrequently, V.False));
return V.Undef;
}));
CanvasRenderingContext2D_69 = _cls4609;
}
#line 293 "platform"
{
V _par4732 = V.Undef;
JsFunction _cls4732 = R.Class(R.Fn("DOMMatrix", 1, (V th4733, V[] args4733) => {
V _t4734 = default;
V a_909 = default;
a_909 = R.Arg(args4733, 0);
#line 293 "platform"
a_909 = (R.T(_t4734 = a_909) ? _t4734 : ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0))));
#line 293 "platform"
R.Set(th4733, KG.k_a, R.GetI(a_909, ((V)0)));
#line 293 "platform"
R.Set(th4733, KG.k_b, R.GetI(a_909, ((V)1)));
#line 293 "platform"
R.Set(th4733, KG.k_c, R.GetI(a_909, ((V)2)));
#line 293 "platform"
R.Set(th4733, KG.k_d, R.GetI(a_909, ((V)3)));
#line 293 "platform"
R.Set(th4733, KG.k_e, R.GetI(a_909, ((V)4)));
#line 293 "platform"
R.Set(th4733, KG.k_f, R.GetI(a_909, ((V)5)));
#line 293 "platform"
R.Set(th4733, KG.k_m11, R.Get(th4733, KG.k_a));
#line 293 "platform"
R.Set(th4733, KG.k_m12, R.Get(th4733, KG.k_b));
#line 293 "platform"
R.Set(th4733, KG.k_m21, R.Get(th4733, KG.k_c));
#line 293 "platform"
R.Set(th4733, KG.k_m22, R.Get(th4733, KG.k_d));
#line 293 "platform"
R.Set(th4733, KG.k_m41, R.Get(th4733, KG.k_e));
#line 293 "platform"
R.Set(th4733, KG.k_m42, R.Get(th4733, KG.k_f));
#line 293 "platform"
R.Set(th4733, KG.k_is2D, V.True);
return V.Undef;
}), _par4732);
R.Getter(_cls4732, false, KG.k_isIdentity, R.Fn("get isIdentity", 0, (V th4735) => {
V _t4736 = default, _t4737 = default, _t4738 = default, _t4739 = default, _t4740 = default;
#line 294 "platform"
return (R.T(_t4736 = (R.T(_t4737 = (R.T(_t4738 = (R.T(_t4739 = (R.T(_t4740 = V.Bool(R.SEq(R.Get(th4735, KG.k_a), ((V)1)))) ? V.Bool(R.SEq(R.Get(th4735, KG.k_b), ((V)0))) : _t4740)) ? V.Bool(R.SEq(R.Get(th4735, KG.k_c), ((V)0))) : _t4739)) ? V.Bool(R.SEq(R.Get(th4735, KG.k_d), ((V)1))) : _t4738)) ? V.Bool(R.SEq(R.Get(th4735, KG.k_e), ((V)0))) : _t4737)) ? V.Bool(R.SEq(R.Get(th4735, KG.k_f), ((V)0))) : _t4736);
return V.Undef;
}));
R.Method(_cls4732, false, KG.k_inverse, R.Fn("inverse", 0, (V th4741) => {
V _t4742 = default, _t4743 = default, _t4744 = default, _t4745 = default, _t4746 = default, _t4747 = default, _t4748 = default;
V a_910 = default;
V b_911 = default;
V c_912 = default;
V d_913 = default;
V e_914 = default;
V f_915 = default;
V det_916 = default;
#line 295 "platform"
_t4742 = th4741;
_t4743 = R.Get(_t4742, KG.k_a);
a_910 = _t4743;
_t4744 = R.Get(_t4742, KG.k_b);
b_911 = _t4744;
_t4745 = R.Get(_t4742, KG.k_c);
c_912 = _t4745;
_t4746 = R.Get(_t4742, KG.k_d);
d_913 = _t4746;
_t4747 = R.Get(_t4742, KG.k_e);
e_914 = _t4747;
_t4748 = R.Get(_t4742, KG.k_f);
f_915 = _t4748;
#line 295 "platform"
det_916 = R.Sub(R.Mul(a_910, d_913), R.Mul(b_911, c_912));
#line 295 "platform"
if (!R.T(det_916))
{
#line 295 "platform"
return R.New(DOMMatrix_70, ((V)R.Arr(V.NaN, V.NaN, V.NaN, V.NaN, V.NaN, V.NaN)));
}
#line 295 "platform"
return R.New(DOMMatrix_70, ((V)R.Arr(R.Div(d_913, det_916), R.Div(R.Neg(b_911), det_916), R.Div(R.Neg(c_912), det_916), R.Div(a_910, det_916), R.Div(R.Sub(R.Mul(c_912, f_915), R.Mul(d_913, e_914)), det_916), R.Div(R.Sub(R.Mul(b_911, e_914), R.Mul(a_910, f_915)), det_916))));
return V.Undef;
}));
R.Method(_cls4732, false, KG.k_transformPoint, R.Fn("transformPoint", 1, (V th4749, V p_917) => {
#line 296 "platform"
return ((V)JsObject.New().P(KG.k_x, R.Add(R.Add(R.Mul(R.Get(th4749, KG.k_a), R.Get(p_917, KG.k_x)), R.Mul(R.Get(th4749, KG.k_c), R.Get(p_917, KG.k_y))), R.Get(th4749, KG.k_e))).P(KG.k_y, R.Add(R.Add(R.Mul(R.Get(th4749, KG.k_b), R.Get(p_917, KG.k_x)), R.Mul(R.Get(th4749, KG.k_d), R.Get(p_917, KG.k_y))), R.Get(th4749, KG.k_f))).P(KG.k_z, ((V)0)).P(KG.k_w, ((V)1)));
return V.Undef;
}));
DOMMatrix_70 = _cls4732;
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
V _par4750 = GL.c_Error.Get();
JsFunction _cls4750 = R.Class(R.Fn("DOMException", 2, (V th4751, V[] args4751) => {
V _t4752 = default;
V m_921 = default;
V n_922 = default;
m_921 = R.Arg(args4751, 0);
n_922 = R.Arg(args4751, 1);
#line 307 "platform"
R.SuperCall(_par4750, th4751, m_921);
#line 307 "platform"
R.Set(th4751, KG.k_name, (R.T(_t4752 = n_922) ? _t4752 : ((V)"Error")));
return V.Undef;
}), _par4750);
DOMException_77 = _cls4750;
}
#line 309 "platform"
{
V _par4753 = V.Undef;
JsFunction _cls4753 = R.Class(R.Fn("Event", 2, (V th4754, V[] args4754) => {
V _t4755 = default;
V type_923 = default;
V o_924 = default;
type_923 = R.Arg(args4754, 0);
o_924 = R.Arg(args4754, 1);
#line 309 "platform"
o_924 = (R.T(_t4755 = o_924) ? _t4755 : ((V)JsObject.New()));
#line 309 "platform"
R.Set(th4754, KG.k_type, type_923);
#line 309 "platform"
R.Set(th4754, KG.k_bubbles, V.Bool(!!R.T(R.Get(o_924, KG.k_bubbles))));
#line 309 "platform"
R.Set(th4754, KG.k_cancelable, V.Bool(!!R.T(R.Get(o_924, KG.k_cancelable))));
#line 309 "platform"
R.Set(th4754, KG.k_composed, V.Bool(!!R.T(R.Get(o_924, KG.k_composed))));
#line 309 "platform"
R.Set(th4754, KG.k_defaultPrevented, V.False);
#line 309 "platform"
R.Set(th4754, KG.k_target, V.Null);
#line 309 "platform"
R.Set(th4754, KG.k_currentTarget, V.Null);
#line 309 "platform"
R.Set(th4754, KG.k_eventPhase, ((V)0));
#line 309 "platform"
R.Set(th4754, KG.k_timeStamp, R.CallM(GL.c_performance.Get(), KG.k_now));
#line 309 "platform"
R.Set(th4754, KG.k_isTrusted, V.False);
#line 309 "platform"
R.Set(th4754, KG.k__stop, V.False);
#line 309 "platform"
R.Set(th4754, KG.k__stopImm, V.False);
return V.Undef;
}), _par4753);
R.Method(_cls4753, false, KG.k_preventDefault, R.Fn("preventDefault", 0, (V th4756) => {
#line 310 "platform"
if ((R.T(R.Get(th4756, KG.k_cancelable)) && !R.T(R.Get(th4756, KG.k__passive))))
{
#line 310 "platform"
R.Set(th4756, KG.k_defaultPrevented, V.True);
}
return V.Undef;
}));
R.Method(_cls4753, false, KG.k_stopPropagation, R.Fn("stopPropagation", 0, (V th4757) => {
#line 310 "platform"
R.Set(th4757, KG.k__stop, V.True);
return V.Undef;
}));
R.Method(_cls4753, false, KG.k_stopImmediatePropagation, R.Fn("stopImmediatePropagation", 0, (V th4758) => {
#line 310 "platform"
R.Set(th4758, KG.k__stop, V.True);
#line 310 "platform"
R.Set(th4758, KG.k__stopImm, V.True);
return V.Undef;
}));
R.Method(_cls4753, false, KG.k_composedPath, R.Fn("composedPath", 0, (V th4759) => {
V _t4760 = default;
V p_925 = default;
V n_926 = default;
#line 311 "platform"
p_925 = ((V)R.Arr());
#line 311 "platform"
n_926 = R.Get(th4759, KG.k_target);
#line 311 "platform"
while (R.T(n_926))
{
#line 311 "platform"
R.CallM(p_925, KG.k_push, n_926);
#line 311 "platform"
n_926 = (R.T(_t4760 = R.Get(n_926, KG.k_parentNode)) ? _t4760 : (R.SEq(n_926, document_384) ? window_2 : V.Null));
}
#line 311 "platform"
return p_925;
return V.Undef;
}));
R.Getter(_cls4753, false, KG.k_returnValue, R.Fn("get returnValue", 0, (V th4761) => {
#line 312 "platform"
return V.Bool(!R.T(R.Get(th4761, KG.k_defaultPrevented)));
return V.Undef;
}));
R.Getter(_cls4753, false, KG.k_cancelBubble, R.Fn("get cancelBubble", 0, (V th4762) => {
#line 312 "platform"
return R.Get(th4762, KG.k__stop);
return V.Undef;
}));
R.Setter(_cls4753, false, KG.k_cancelBubble, R.Fn("set cancelBubble", 1, (V th4763, V v_927) => {
#line 312 "platform"
if (R.T(v_927))
{
#line 312 "platform"
R.Set(th4763, KG.k__stop, V.True);
}
return V.Undef;
}));
Event_78 = _cls4753;
}
#line 313 "platform"
{
V _par4764 = Event_78;
JsFunction _cls4764 = R.Class(R.Fn("UIEvent", 2, (V th4765, V[] args4765) => {
V _t4766 = default, _t4767 = default;
V t_928 = default;
V o_929 = default;
t_928 = R.Arg(args4765, 0);
o_929 = R.Arg(args4765, 1);
#line 313 "platform"
R.SuperCall(_par4764, th4765, t_928, o_929);
#line 313 "platform"
o_929 = (R.T(_t4766 = o_929) ? _t4766 : ((V)JsObject.New()));
#line 313 "platform"
R.Set(th4765, KG.k_detail, (R.T(_t4767 = R.Get(o_929, KG.k_detail)) ? _t4767 : ((V)0)));
#line 313 "platform"
R.Set(th4765, KG.k_view, window_2);
return V.Undef;
}), _par4764);
UIEvent_79 = _cls4764;
}
#line 314 "platform"
{
V _par4768 = UIEvent_79;
JsFunction _cls4768 = R.Class(R.Fn("MouseEvent", 2, (V th4769, V[] args4769) => {
V _t4770 = default, _t4771 = default, _t4772 = default, _t4773 = default, _t4774 = default, _t4775 = default, _t4776 = default, _t4777 = default, _t4778 = default, _t4779 = default;
V t_930 = default;
V o_931 = default;
t_930 = R.Arg(args4769, 0);
o_931 = R.Arg(args4769, 1);
#line 314 "platform"
R.SuperCall(_par4768, th4769, t_930, o_931);
#line 314 "platform"
o_931 = (R.T(_t4770 = o_931) ? _t4770 : ((V)JsObject.New()));
#line 314 "platform"
R.Set(th4769, KG.k_clientX, (R.T(_t4771 = R.Get(o_931, KG.k_clientX)) ? _t4771 : ((V)0)));
#line 314 "platform"
R.Set(th4769, KG.k_clientY, (R.T(_t4772 = R.Get(o_931, KG.k_clientY)) ? _t4772 : ((V)0)));
#line 314 "platform"
R.Set(th4769, KG.k_pageX, R.Get(th4769, KG.k_clientX));
#line 314 "platform"
R.Set(th4769, KG.k_pageY, R.Get(th4769, KG.k_clientY));
#line 314 "platform"
R.Set(th4769, KG.k_screenX, R.Get(th4769, KG.k_clientX));
#line 314 "platform"
R.Set(th4769, KG.k_screenY, R.Get(th4769, KG.k_clientY));
#line 314 "platform"
R.Set(th4769, KG.k_offsetX, (R.T(_t4773 = R.Get(o_931, KG.k_offsetX)) ? _t4773 : ((V)0)));
#line 314 "platform"
R.Set(th4769, KG.k_offsetY, (R.T(_t4774 = R.Get(o_931, KG.k_offsetY)) ? _t4774 : ((V)0)));
#line 314 "platform"
R.Set(th4769, KG.k_button, (R.T(_t4775 = R.Get(o_931, KG.k_button)) ? _t4775 : ((V)0)));
#line 314 "platform"
R.Set(th4769, KG.k_buttons, (R.T(_t4776 = R.Get(o_931, KG.k_buttons)) ? _t4776 : ((V)0)));
#line 314 "platform"
R.Set(th4769, KG.k_ctrlKey, V.Bool(!!R.T(R.Get(o_931, KG.k_ctrlKey))));
#line 314 "platform"
R.Set(th4769, KG.k_shiftKey, V.Bool(!!R.T(R.Get(o_931, KG.k_shiftKey))));
#line 314 "platform"
R.Set(th4769, KG.k_altKey, V.Bool(!!R.T(R.Get(o_931, KG.k_altKey))));
#line 314 "platform"
R.Set(th4769, KG.k_metaKey, V.Bool(!!R.T(R.Get(o_931, KG.k_metaKey))));
#line 314 "platform"
R.Set(th4769, KG.k_relatedTarget, (R.T(_t4777 = R.Get(o_931, KG.k_relatedTarget)) ? _t4777 : V.Null));
#line 314 "platform"
R.Set(th4769, KG.k_movementX, (R.T(_t4778 = R.Get(o_931, KG.k_movementX)) ? _t4778 : ((V)0)));
#line 314 "platform"
R.Set(th4769, KG.k_movementY, (R.T(_t4779 = R.Get(o_931, KG.k_movementY)) ? _t4779 : ((V)0)));
return V.Undef;
}), _par4768);
R.Getter(_cls4768, false, KG.k_x, R.Fn("get x", 0, (V th4780) => {
#line 315 "platform"
return R.Get(th4780, KG.k_clientX);
return V.Undef;
}));
R.Getter(_cls4768, false, KG.k_y, R.Fn("get y", 0, (V th4781) => {
#line 315 "platform"
return R.Get(th4781, KG.k_clientY);
return V.Undef;
}));
MouseEvent_80 = _cls4768;
}
#line 316 "platform"
{
V _par4782 = MouseEvent_80;
JsFunction _cls4782 = R.Class(R.Fn("PointerEvent", 2, (V th4783, V[] args4783) => {
V _t4784 = default, _t4785 = default, _t4786 = default, _t4787 = default, _t4788 = default, _t4789 = default;
V t_932 = default;
V o_933 = default;
t_932 = R.Arg(args4783, 0);
o_933 = R.Arg(args4783, 1);
#line 316 "platform"
R.SuperCall(_par4782, th4783, t_932, o_933);
#line 316 "platform"
o_933 = (R.T(_t4784 = o_933) ? _t4784 : ((V)JsObject.New()));
#line 316 "platform"
R.Set(th4783, KG.k_pointerId, (R.T(_t4785 = R.Get(o_933, KG.k_pointerId)) ? _t4785 : ((V)0)));
#line 316 "platform"
R.Set(th4783, KG.k_pointerType, (R.T(_t4786 = R.Get(o_933, KG.k_pointerType)) ? _t4786 : ((V)"mouse")));
#line 316 "platform"
R.Set(th4783, KG.k_isPrimary, (!(R.Get(o_933, KG.k_isPrimary)).IsUndef ? R.Get(o_933, KG.k_isPrimary) : V.True));
#line 316 "platform"
R.Set(th4783, KG.k_width, (R.T(_t4787 = R.Get(o_933, KG.k_width)) ? _t4787 : ((V)1)));
#line 316 "platform"
R.Set(th4783, KG.k_height, (R.T(_t4788 = R.Get(o_933, KG.k_height)) ? _t4788 : ((V)1)));
#line 316 "platform"
R.Set(th4783, KG.k_pressure, (R.T(_t4789 = R.Get(o_933, KG.k_pressure)) ? _t4789 : ((V)0)));
return V.Undef;
}), _par4782);
PointerEvent_81 = _cls4782;
}
#line 317 "platform"
{
V _par4790 = MouseEvent_80;
JsFunction _cls4790 = R.Class(R.Fn("WheelEvent", 2, (V th4791, V[] args4791) => {
V _t4792 = default, _t4793 = default, _t4794 = default;
V t_934 = default;
V o_935 = default;
t_934 = R.Arg(args4791, 0);
o_935 = R.Arg(args4791, 1);
#line 317 "platform"
R.SuperCall(_par4790, th4791, t_934, o_935);
#line 317 "platform"
o_935 = (R.T(_t4792 = o_935) ? _t4792 : ((V)JsObject.New()));
#line 317 "platform"
R.Set(th4791, KG.k_deltaX, (R.T(_t4793 = R.Get(o_935, KG.k_deltaX)) ? _t4793 : ((V)0)));
#line 317 "platform"
R.Set(th4791, KG.k_deltaY, (R.T(_t4794 = R.Get(o_935, KG.k_deltaY)) ? _t4794 : ((V)0)));
#line 317 "platform"
R.Set(th4791, KG.k_deltaMode, ((V)0));
return V.Undef;
}), _par4790);
WheelEvent_82 = _cls4790;
}
#line 318 "platform"
{
V _par4795 = UIEvent_79;
JsFunction _cls4795 = R.Class(R.Fn("KeyboardEvent", 2, (V th4796, V[] args4796) => {
V _t4797 = default, _t4798 = default, _t4799 = default, _t4800 = default;
V t_936 = default;
V o_937 = default;
t_936 = R.Arg(args4796, 0);
o_937 = R.Arg(args4796, 1);
#line 318 "platform"
R.SuperCall(_par4795, th4796, t_936, o_937);
#line 318 "platform"
o_937 = (R.T(_t4797 = o_937) ? _t4797 : ((V)JsObject.New()));
#line 318 "platform"
R.Set(th4796, KG.k_key, (R.T(_t4798 = R.Get(o_937, KG.k_key)) ? _t4798 : ((V)"")));
#line 318 "platform"
R.Set(th4796, KG.k_code, (R.T(_t4799 = R.Get(o_937, KG.k_code)) ? _t4799 : ((V)"")));
#line 318 "platform"
R.Set(th4796, KG.k_repeat, V.Bool(!!R.T(R.Get(o_937, KG.k_repeat))));
#line 318 "platform"
R.Set(th4796, KG.k_ctrlKey, V.Bool(!!R.T(R.Get(o_937, KG.k_ctrlKey))));
#line 318 "platform"
R.Set(th4796, KG.k_shiftKey, V.Bool(!!R.T(R.Get(o_937, KG.k_shiftKey))));
#line 318 "platform"
R.Set(th4796, KG.k_altKey, V.Bool(!!R.T(R.Get(o_937, KG.k_altKey))));
#line 318 "platform"
R.Set(th4796, KG.k_metaKey, V.Bool(!!R.T(R.Get(o_937, KG.k_metaKey))));
#line 318 "platform"
R.Set(th4796, KG.k_keyCode, (R.T(_t4800 = R.Get(o_937, KG.k_keyCode)) ? _t4800 : ((V)0)));
#line 318 "platform"
R.Set(th4796, KG.k_which, R.Get(th4796, KG.k_keyCode));
#line 318 "platform"
R.Set(th4796, KG.k_location, ((V)0));
#line 318 "platform"
R.Set(th4796, KG.k_isComposing, V.False);
return V.Undef;
}), _par4795);
KeyboardEvent_83 = _cls4795;
}
#line 319 "platform"
{
V _par4801 = V.Undef;
JsFunction _cls4801 = R.Class(R.Fn("Touch", 1, (V th4802, V[] args4802) => {
V o_938 = default;
o_938 = R.Arg(args4802, 0);
#line 319 "platform"
R.Set(th4802, KG.k_identifier, R.Get(o_938, KG.k_identifier));
#line 319 "platform"
R.Set(th4802, KG.k_target, R.Get(o_938, KG.k_target));
#line 319 "platform"
R.Set(th4802, KG.k_clientX, R.Get(o_938, KG.k_clientX));
#line 319 "platform"
R.Set(th4802, KG.k_clientY, R.Get(o_938, KG.k_clientY));
#line 319 "platform"
R.Set(th4802, KG.k_pageX, R.Get(o_938, KG.k_clientX));
#line 319 "platform"
R.Set(th4802, KG.k_pageY, R.Get(o_938, KG.k_clientY));
#line 319 "platform"
R.Set(th4802, KG.k_screenX, R.Get(o_938, KG.k_clientX));
#line 319 "platform"
R.Set(th4802, KG.k_screenY, R.Get(o_938, KG.k_clientY));
#line 319 "platform"
R.Set(th4802, KG.k_radiusX, ((V)1));
#line 319 "platform"
R.Set(th4802, KG.k_radiusY, ((V)1));
#line 319 "platform"
R.Set(th4802, KG.k_force, ((V)1));
return V.Undef;
}), _par4801);
Touch_84 = _cls4801;
}
#line 320 "platform"
{
V _par4803 = GL.c_Array.Get();
JsFunction _cls4803 = R.Class(R.Fn("TouchList", 0, (V th4803, V[] a4803) => { R.SuperCall(_par4803, th4803, a4803); return V.Undef; }), _par4803);
R.Method(_cls4803, false, KG.k_item, R.Fn("item", 1, (V th4804, V i_939) => {
V _t4805 = default;
#line 320 "platform"
return (R.T(_t4805 = R.GetI(th4804, i_939)) ? _t4805 : V.Null);
return V.Undef;
}));
TouchList_85 = _cls4803;
}
#line 321 "platform"
{
V _par4806 = UIEvent_79;
JsFunction _cls4806 = R.Class(R.Fn("TouchEvent", 2, (V th4807, V[] args4807) => {
V _t4808 = default, _t4809 = default, _t4810 = default, _t4811 = default;
V t_940 = default;
V o_941 = default;
t_940 = R.Arg(args4807, 0);
o_941 = R.Arg(args4807, 1);
#line 321 "platform"
R.SuperCall(_par4806, th4807, t_940, o_941);
#line 321 "platform"
o_941 = (R.T(_t4808 = o_941) ? _t4808 : ((V)JsObject.New()));
#line 321 "platform"
R.Set(th4807, KG.k_touches, (R.T(_t4809 = R.Get(o_941, KG.k_touches)) ? _t4809 : R.New(TouchList_85)));
#line 321 "platform"
R.Set(th4807, KG.k_targetTouches, (R.T(_t4810 = R.Get(o_941, KG.k_targetTouches)) ? _t4810 : R.New(TouchList_85)));
#line 321 "platform"
R.Set(th4807, KG.k_changedTouches, (R.T(_t4811 = R.Get(o_941, KG.k_changedTouches)) ? _t4811 : R.New(TouchList_85)));
#line 321 "platform"
R.Set(th4807, KG.k_ctrlKey, R.Set(th4807, KG.k_shiftKey, R.Set(th4807, KG.k_altKey, R.Set(th4807, KG.k_metaKey, V.False))));
return V.Undef;
}), _par4806);
TouchEvent_86 = _cls4806;
}
#line 322 "platform"
{
V _par4812 = UIEvent_79;
JsFunction _cls4812 = R.Class(R.Fn("FocusEvent", 2, (V th4813, V[] args4813) => {
V _t4814 = default, _t4815 = default;
V t_942 = default;
V o_943 = default;
t_942 = R.Arg(args4813, 0);
o_943 = R.Arg(args4813, 1);
#line 322 "platform"
R.SuperCall(_par4812, th4813, t_942, o_943);
#line 322 "platform"
R.Set(th4813, KG.k_relatedTarget, (R.T(_t4814 = (R.T(_t4815 = o_943) ? R.Get(o_943, KG.k_relatedTarget) : _t4815)) ? _t4814 : V.Null));
return V.Undef;
}), _par4812);
FocusEvent_87 = _cls4812;
}
#line 323 "platform"
{
V _par4816 = UIEvent_79;
JsFunction _cls4816 = R.Class(R.Fn("InputEvent", 2, (V th4817, V[] args4817) => {
V _t4818 = default, _t4819 = default, _t4820 = default;
V t_944 = default;
V o_945 = default;
t_944 = R.Arg(args4817, 0);
o_945 = R.Arg(args4817, 1);
#line 323 "platform"
R.SuperCall(_par4816, th4817, t_944, o_945);
#line 323 "platform"
o_945 = (R.T(_t4818 = o_945) ? _t4818 : ((V)JsObject.New()));
#line 323 "platform"
R.Set(th4817, KG.k_data, (R.T(_t4819 = R.Get(o_945, KG.k_data)) ? _t4819 : V.Null));
#line 323 "platform"
R.Set(th4817, KG.k_inputType, (R.T(_t4820 = R.Get(o_945, KG.k_inputType)) ? _t4820 : ((V)"")));
return V.Undef;
}), _par4816);
InputEvent_88 = _cls4816;
}
#line 324 "platform"
{
V _par4821 = Event_78;
JsFunction _cls4821 = R.Class(R.Fn("CustomEvent", 2, (V th4822, V[] args4822) => {
V t_946 = default;
V o_947 = default;
t_946 = R.Arg(args4822, 0);
o_947 = R.Arg(args4822, 1);
#line 324 "platform"
R.SuperCall(_par4821, th4822, t_946, o_947);
#line 324 "platform"
R.Set(th4822, KG.k_detail, ((R.T(o_947) && !(R.Get(o_947, KG.k_detail)).IsUndef) ? R.Get(o_947, KG.k_detail) : V.Null));
return V.Undef;
}), _par4821);
CustomEvent_89 = _cls4821;
}
#line 325 "platform"
{
V _par4823 = Event_78;
JsFunction _cls4823 = R.Class(R.Fn("ErrorEvent", 2, (V th4824, V[] args4824) => {
V _t4825 = default, _t4826 = default, _t4827 = default;
V t_948 = default;
V o_949 = default;
t_948 = R.Arg(args4824, 0);
o_949 = R.Arg(args4824, 1);
#line 325 "platform"
R.SuperCall(_par4823, th4824, t_948, o_949);
#line 325 "platform"
o_949 = (R.T(_t4825 = o_949) ? _t4825 : ((V)JsObject.New()));
#line 325 "platform"
R.Set(th4824, KG.k_message, (R.T(_t4826 = R.Get(o_949, KG.k_message)) ? _t4826 : ((V)"")));
#line 325 "platform"
R.Set(th4824, KG.k_error, (R.T(_t4827 = R.Get(o_949, KG.k_error)) ? _t4827 : V.Null));
return V.Undef;
}), _par4823);
ErrorEvent_90 = _cls4823;
}
#line 326 "platform"
{
V _par4828 = Event_78;
JsFunction _cls4828 = R.Class(R.Fn("MessageEvent", 2, (V th4829, V[] args4829) => {
V _t4830 = default;
V t_950 = default;
V o_951 = default;
t_950 = R.Arg(args4829, 0);
o_951 = R.Arg(args4829, 1);
#line 326 "platform"
R.SuperCall(_par4828, th4829, t_950, o_951);
#line 326 "platform"
o_951 = (R.T(_t4830 = o_951) ? _t4830 : ((V)JsObject.New()));
#line 326 "platform"
R.Set(th4829, KG.k_data, R.Get(o_951, KG.k_data));
return V.Undef;
}), _par4828);
MessageEvent_91 = _cls4828;
}
#line 327 "platform"
{
V _par4831 = Event_78;
JsFunction _cls4831 = R.Class(R.Fn("CloseEvent", 2, (V th4832, V[] args4832) => {
V _t4833 = default, _t4834 = default, _t4835 = default;
V t_952 = default;
V o_953 = default;
t_952 = R.Arg(args4832, 0);
o_953 = R.Arg(args4832, 1);
#line 327 "platform"
R.SuperCall(_par4831, th4832, t_952, o_953);
#line 327 "platform"
o_953 = (R.T(_t4833 = o_953) ? _t4833 : ((V)JsObject.New()));
#line 327 "platform"
R.Set(th4832, KG.k_code, (R.T(_t4834 = R.Get(o_953, KG.k_code)) ? _t4834 : ((V)1000)));
#line 327 "platform"
R.Set(th4832, KG.k_reason, (R.T(_t4835 = R.Get(o_953, KG.k_reason)) ? _t4835 : ((V)"")));
#line 327 "platform"
R.Set(th4832, KG.k_wasClean, V.Bool(!!R.T(R.Get(o_953, KG.k_wasClean))));
return V.Undef;
}), _par4831);
CloseEvent_92 = _cls4831;
}
#line 328 "platform"
{
V _par4836 = V.Undef;
JsFunction _cls4836 = R.Class(R.Fn("EventTarget", 0, (V th4836, V[] a4836) => V.Undef), _par4836);
R.Method(_cls4836, false, KG.k_addEventListener, R.Fn("addEventListener", 3, (V th4837, V t_954, V fn_955, V o_956) => {
V _t4838 = default, _t4839 = default;
V cap_957 = default;
V L_958 = default;
V a_959 = default;
#line 329 "platform"
if (!R.T(fn_955))
{
#line 329 "platform"
return V.Undef;
}
#line 329 "platform"
cap_957 = (R.SEq(((V)R.TypeOf(o_956)), ((V)"boolean")) ? o_956 : V.Bool(!!(R.T(o_956) && R.T(R.Get(o_956, KG.k_capture)))));
#line 329 "platform"
L_958 = (R.T(_t4838 = R.Get(th4837, KG.k__ls)) ? _t4838 : R.Set(th4837, KG.k__ls, ((V)JsObject.New())));
#line 329 "platform"
a_959 = (R.T(_t4839 = R.GetI(L_958, t_954)) ? _t4839 : R.SetI(L_958, t_954, ((V)R.Arr())));
#line 329 "platform"
{
foreach (V _it4840 in R.Iter(a_959))
{
V e_960 = default;
e_960 = _it4840;
{
#line 329 "platform"
if ((R.SEq(R.Get(e_960, KG.k_fn), fn_955) && R.SEq(R.Get(e_960, KG.k_cap), cap_957)))
{
#line 329 "platform"
return V.Undef;
}
}
}
}
#line 329 "platform"
R.CallM(a_959, KG.k_push, ((V)JsObject.New().P(KG.k_fn, fn_955).P(KG.k_cap, cap_957).P(KG.k_once, V.Bool(!!(R.T(o_956) && R.T(R.Get(o_956, KG.k_once))))).P(KG.k_passive, V.Bool(!!(R.T(o_956) && R.T(R.Get(o_956, KG.k_passive)))))));
return V.Undef;
}));
R.Method(_cls4836, false, KG.k_removeEventListener, R.Fn("removeEventListener", 3, (V th4841, V t_961, V fn_962, V o_963) => {
V _t4842 = default;
V cap_964 = default;
V a_965 = default;
V i_966 = default;
#line 330 "platform"
cap_964 = (R.SEq(((V)R.TypeOf(o_963)), ((V)"boolean")) ? o_963 : V.Bool(!!(R.T(o_963) && R.T(R.Get(o_963, KG.k_capture)))));
#line 330 "platform"
a_965 = (R.T(_t4842 = R.Get(th4841, KG.k__ls)) ? R.GetI(R.Get(th4841, KG.k__ls), t_961) : _t4842);
#line 330 "platform"
if (!R.T(a_965))
{
#line 330 "platform"
return V.Undef;
}
#line 330 "platform"
i_966 = R.CallM(a_965, KG.k_findIndex, ((V)R.Fn("", 1, (V _ath4843, V e_967) => {
V _t4844 = default;
return (R.T(_t4844 = V.Bool(R.SEq(R.Get(e_967, KG.k_fn), fn_962))) ? V.Bool(R.SEq(R.Get(e_967, KG.k_cap), cap_964)) : _t4844);
})));
#line 330 "platform"
if (R.Ge(i_966, ((V)0)))
{
#line 330 "platform"
R.CallM(a_965, KG.k_splice, i_966, ((V)1));
}
return V.Undef;
}));
R.Method(_cls4836, false, KG.k__fire, R.Fn("_fire", 2, (V th4845, V ev_968, V phaseCap_969) => {
V _t4846 = default;
V a_970 = default;
#line 331 "platform"
a_970 = (R.T(_t4846 = R.Get(th4845, KG.k__ls)) ? R.GetI(R.Get(th4845, KG.k__ls), R.Get(ev_968, KG.k_type)) : _t4846);
#line 331 "platform"
R.Set(ev_968, KG.k_currentTarget, th4845);
#line 332 "platform"
if ((R.T(a_970) && R.T(R.Get(a_970, KG.k_length))))
{
#line 332 "platform"
{
foreach (V _it4847 in R.Iter(R.CallM(a_970, KG.k_slice)))
{
V e_971 = default;
e_971 = _it4847;
{
#line 332 "platform"
if (R.T(R.Get(ev_968, KG.k__stopImm)))
{
#line 332 "platform"
break;
}
#line 332 "platform"
if ((R.SEq(R.Get(ev_968, KG.k_eventPhase), ((V)1)) && !R.T(R.Get(e_971, KG.k_cap))))
{
#line 332 "platform"
continue;
}
#line 332 "platform"
if ((R.SEq(R.Get(ev_968, KG.k_eventPhase), ((V)3)) && R.T(R.Get(e_971, KG.k_cap))))
{
#line 332 "platform"
continue;
}
#line 332 "platform"
if (R.T(R.Get(e_971, KG.k_once)))
{
#line 332 "platform"
R.CallM(th4845, KG.k_removeEventListener, R.Get(ev_968, KG.k_type), R.Get(e_971, KG.k_fn), R.Get(e_971, KG.k_cap));
}
#line 332 "platform"
R.Set(ev_968, KG.k__passive, R.Get(e_971, KG.k_passive));
#line 332 "platform"
R.Call(__call_94, V.Undef, R.Get(e_971, KG.k_fn), th4845, ev_968);
#line 332 "platform"
R.Set(ev_968, KG.k__passive, V.False);
}
}
}
}
#line 333 "platform"
if ((R.SNe(R.Get(ev_968, KG.k_eventPhase), ((V)1)) && !R.T(R.Get(ev_968, KG.k__stopImm))))
{
V h_972 = default;
#line 333 "platform"
h_972 = R.GetI(th4845, R.Add(((V)"on"), R.Get(ev_968, KG.k_type)));
#line 333 "platform"
if ((R.SEq(((V)R.TypeOf(h_972)), ((V)"function")) && !R.T(R.Get(th4845, KG.k__onSkip))))
{
V r_973 = default;
#line 333 "platform"
r_973 = R.Call(__call_94, V.Undef, h_972, th4845, ev_968);
#line 333 "platform"
if (R.SEq(r_973, V.False))
{
#line 333 "platform"
R.CallM(ev_968, KG.k_preventDefault);
}
}
}
return V.Undef;
}));
R.Method(_cls4836, false, KG.k_dispatchEvent, R.Fn("dispatchEvent", 1, (V th4848, V ev_974) => {
V _t4849 = default, _t4850 = default;
V path_975 = default;
V n_976 = default;
#line 334 "platform"
R.Set(ev_974, KG.k_target, th4848);
#line 334 "platform"
path_975 = ((V)R.Arr());
#line 334 "platform"
n_976 = (R.T(_t4849 = R.Get(th4848, KG.k_parentNode)) ? _t4849 : (R.SEq(th4848, document_384) ? window_2 : V.Null));
#line 334 "platform"
while (R.T(n_976))
{
#line 334 "platform"
R.CallM(path_975, KG.k_push, n_976);
#line 334 "platform"
n_976 = (R.T(_t4850 = R.Get(n_976, KG.k_parentNode)) ? _t4850 : (R.SEq(n_976, document_384) ? window_2 : V.Null));
}
#line 335 "platform"
R.Set(ev_974, KG.k_eventPhase, ((V)1));
#line 335 "platform"
{
V i_977 = default;
i_977 = R.Sub(R.Get(path_975, KG.k_length), ((V)1));
for (; (R.Ge(i_977, ((V)0)) && !R.T(R.Get(ev_974, KG.k__stop))); R.PostInc(ref i_977, -1))
{
#line 335 "platform"
R.CallM(R.GetI(path_975, i_977), KG.k__fire, ev_974);
}
}
#line 336 "platform"
if (!R.T(R.Get(ev_974, KG.k__stop)))
{
#line 336 "platform"
R.Set(ev_974, KG.k_eventPhase, ((V)2));
#line 336 "platform"
R.CallM(th4848, KG.k__fire2, ev_974);
}
#line 337 "platform"
if (R.T(R.Get(ev_974, KG.k_bubbles)))
{
#line 337 "platform"
R.Set(ev_974, KG.k_eventPhase, ((V)3));
#line 337 "platform"
{
V i_978 = default;
i_978 = ((V)0);
for (; (R.Lt(i_978, R.Get(path_975, KG.k_length)) && !R.T(R.Get(ev_974, KG.k__stop))); R.PostInc(ref i_978, 1))
{
#line 337 "platform"
R.CallM(R.GetI(path_975, i_978), KG.k__fire, ev_974);
}
}
}
#line 338 "platform"
R.Set(ev_974, KG.k_eventPhase, ((V)0));
#line 338 "platform"
R.Set(ev_974, KG.k_currentTarget, V.Null);
#line 338 "platform"
return V.Bool(!R.T(R.Get(ev_974, KG.k_defaultPrevented)));
return V.Undef;
}));
R.Method(_cls4836, false, KG.k__fire2, R.Fn("_fire2", 1, (V th4851, V ev_979) => {
V _t4852 = default;
V a_980 = default;
#line 339 "platform"
a_980 = (R.T(_t4852 = R.Get(th4851, KG.k__ls)) ? R.GetI(R.Get(th4851, KG.k__ls), R.Get(ev_979, KG.k_type)) : _t4852);
#line 339 "platform"
R.Set(ev_979, KG.k_currentTarget, th4851);
#line 339 "platform"
if (R.T(a_980))
{
#line 339 "platform"
{
foreach (V _it4853 in R.Iter(R.CallM(a_980, KG.k_slice)))
{
V e_981 = default;
e_981 = _it4853;
{
#line 339 "platform"
if (R.T(R.Get(ev_979, KG.k__stopImm)))
{
#line 339 "platform"
break;
}
#line 339 "platform"
if (R.T(R.Get(e_981, KG.k_once)))
{
#line 339 "platform"
R.CallM(th4851, KG.k_removeEventListener, R.Get(ev_979, KG.k_type), R.Get(e_981, KG.k_fn), R.Get(e_981, KG.k_cap));
}
#line 339 "platform"
R.Set(ev_979, KG.k__passive, R.Get(e_981, KG.k_passive));
#line 339 "platform"
R.Call(__call_94, V.Undef, R.Get(e_981, KG.k_fn), th4851, ev_979);
#line 339 "platform"
R.Set(ev_979, KG.k__passive, V.False);
}
}
}
}
#line 340 "platform"
if (!R.T(R.Get(ev_979, KG.k__stopImm)))
{
V h_982 = default;
#line 340 "platform"
h_982 = R.GetI(th4851, R.Add(((V)"on"), R.Get(ev_979, KG.k_type)));
#line 340 "platform"
if (R.SEq(((V)R.TypeOf(h_982)), ((V)"function")))
{
V r_983 = default;
#line 340 "platform"
r_983 = R.Call(__call_94, V.Undef, h_982, th4851, ev_979);
#line 340 "platform"
if (R.SEq(r_983, V.False))
{
#line 340 "platform"
R.CallM(ev_979, KG.k_preventDefault);
}
}
}
return V.Undef;
}));
EventTarget_93 = _cls4836;
}
#line 342 "platform"
#line 343 "platform"
#line 345 "platform"
__VOID_96 = R.New(GL.c_Set.Get(), ((V)R.Arr(((V)"area"), ((V)"base"), ((V)"br"), ((V)"col"), ((V)"embed"), ((V)"hr"), ((V)"img"), ((V)"input"), ((V)"link"), ((V)"meta"), ((V)"param"), ((V)"source"), ((V)"track"), ((V)"wbr"))));
#line 346 "platform"
{
V _par4854 = EventTarget_93;
JsFunction _cls4854 = R.Class(R.Fn("Node", 0, (V th4855, V[] args4855) => {
V _t4856 = default;
#line 347 "platform"
R.SuperCall(_par4854, th4855);
#line 347 "platform"
R.Set(th4855, KG.k_parentNode, V.Null);
#line 347 "platform"
R.Set(th4855, KG.k_childNodes, ((V)R.Arr()));
#line 347 "platform"
R.Set(th4855, KG.k_ownerDocument, (R.T(_t4856 = R.Get(GL.c_globalThis.Get(), KG.k_document)) ? _t4856 : V.Null));
return V.Undef;
}), _par4854);
R.Getter(_cls4854, false, KG.k_parentElement, R.Fn("get parentElement", 0, (V th4857) => {
V p_991 = default;
#line 348 "platform"
p_991 = R.Get(th4857, KG.k_parentNode);
#line 348 "platform"
return ((R.T(p_991) && R.SEq(R.Get(p_991, KG.k_nodeType), ((V)1))) ? p_991 : V.Null);
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_firstChild, R.Fn("get firstChild", 0, (V th4858) => {
V _t4859 = default;
#line 349 "platform"
return (R.T(_t4859 = R.GetI(R.Get(th4858, KG.k_childNodes), ((V)0))) ? _t4859 : V.Null);
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_lastChild, R.Fn("get lastChild", 0, (V th4860) => {
V _t4861 = default;
#line 349 "platform"
return (R.T(_t4861 = R.GetI(R.Get(th4860, KG.k_childNodes), R.Sub(R.Get(R.Get(th4860, KG.k_childNodes), KG.k_length), ((V)1)))) ? _t4861 : V.Null);
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_nextSibling, R.Fn("get nextSibling", 0, (V th4862) => {
V _t4863 = default;
V p_992 = default;
V i_993 = default;
#line 350 "platform"
p_992 = R.Get(th4862, KG.k_parentNode);
#line 350 "platform"
if (!R.T(p_992))
{
#line 350 "platform"
return V.Null;
}
#line 350 "platform"
i_993 = R.CallM(R.Get(p_992, KG.k_childNodes), KG.k_indexOf, th4862);
#line 350 "platform"
return (R.T(_t4863 = R.GetI(R.Get(p_992, KG.k_childNodes), R.Add(i_993, ((V)1)))) ? _t4863 : V.Null);
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_previousSibling, R.Fn("get previousSibling", 0, (V th4864) => {
V p_994 = default;
V i_995 = default;
#line 351 "platform"
p_994 = R.Get(th4864, KG.k_parentNode);
#line 351 "platform"
if (!R.T(p_994))
{
#line 351 "platform"
return V.Null;
}
#line 351 "platform"
i_995 = R.CallM(R.Get(p_994, KG.k_childNodes), KG.k_indexOf, th4864);
#line 351 "platform"
return (R.Gt(i_995, ((V)0)) ? R.GetI(R.Get(p_994, KG.k_childNodes), R.Sub(i_995, ((V)1))) : V.Null);
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_isConnected, R.Fn("get isConnected", 0, (V th4865) => {
V n_996 = default;
#line 352 "platform"
n_996 = th4865;
#line 352 "platform"
while (R.T(n_996))
{
#line 352 "platform"
if (R.SEq(n_996, document_384))
{
#line 352 "platform"
return V.True;
}
#line 352 "platform"
n_996 = R.Get(n_996, KG.k_parentNode);
}
#line 352 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_hasChildNodes, R.Fn("hasChildNodes", 0, (V th4866) => {
#line 353 "platform"
return V.Bool(R.Gt(R.Get(R.Get(th4866, KG.k_childNodes), KG.k_length), ((V)0)));
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_contains, R.Fn("contains", 1, (V th4867, V o_997) => {
#line 354 "platform"
while (R.T(o_997))
{
#line 354 "platform"
if (R.SEq(o_997, th4867))
{
#line 354 "platform"
return V.True;
}
#line 354 "platform"
o_997 = R.Get(o_997, KG.k_parentNode);
}
#line 354 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_getRootNode, R.Fn("getRootNode", 0, (V th4868) => {
V n_998 = default;
#line 355 "platform"
n_998 = th4868;
#line 355 "platform"
while (R.T(R.Get(n_998, KG.k_parentNode)))
{
#line 355 "platform"
n_998 = R.Get(n_998, KG.k_parentNode);
}
#line 355 "platform"
return n_998;
return V.Undef;
}));
R.Method(_cls4854, false, KG.k__adopt, R.Fn("_adopt", 1, (V th4869, V n_999) => {
#line 356 "platform"
if (R.SEq(R.Get(n_999, KG.k_nodeType), ((V)11)))
{
V k_1000 = default;
#line 356 "platform"
k_1000 = R.CallM(R.Get(n_999, KG.k_childNodes), KG.k_slice);
#line 356 "platform"
{
foreach (V _it4870 in R.Iter(k_1000))
{
V c_1001 = default;
c_1001 = _it4870;
{
#line 356 "platform"
R.Set(c_1001, KG.k_parentNode, V.Null);
}
}
}
#line 356 "platform"
R.Set(R.Get(n_999, KG.k_childNodes), KG.k_length, ((V)0));
#line 356 "platform"
return k_1000;
}
#line 356 "platform"
if (R.T(R.CallM(n_999, KG.k_contains, th4869)))
{
#line 356 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"HierarchyRequestError"), ((V)"HierarchyRequestError")));
}
#line 356 "platform"
if (R.T(R.Get(n_999, KG.k_parentNode)))
{
#line 356 "platform"
R.CallM(R.Get(n_999, KG.k_parentNode), KG.k_removeChild, n_999);
}
#line 356 "platform"
return ((V)R.Arr(n_999));
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_appendChild, R.Fn("appendChild", 1, (V th4871, V n_1002) => {
V ks_1003 = default;
#line 357 "platform"
ks_1003 = R.CallM(th4871, KG.k__adopt, n_1002);
#line 357 "platform"
{
foreach (V _it4872 in R.Iter(ks_1003))
{
V k_1004 = default;
k_1004 = _it4872;
{
#line 357 "platform"
R.Set(k_1004, KG.k_parentNode, th4871);
#line 357 "platform"
R.CallM(R.Get(th4871, KG.k_childNodes), KG.k_push, k_1004);
#line 357 "platform"
if (R.T(R.Get(k_1004, KG.k__inserted))) {
R.CallM(k_1004, KG.k__inserted);
}
}
}
}
#line 357 "platform"
R.Call(__touchDom_76, V.Undef);
#line 357 "platform"
return n_1002;
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_insertBefore, R.Fn("insertBefore", 2, (V th4873, V n_1005, V ref_1006) => {
V ks_1007 = default;
V i_1008 = default;
#line 358 "platform"
if (!R.T(ref_1006))
{
#line 358 "platform"
return R.CallM(th4873, KG.k_appendChild, n_1005);
}
#line 358 "platform"
if (R.SNe(R.Get(ref_1006, KG.k_parentNode), th4873))
{
#line 358 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"NotFoundError"), ((V)"NotFoundError")));
}
#line 358 "platform"
ks_1007 = R.CallM(th4873, KG.k__adopt, n_1005);
#line 358 "platform"
i_1008 = R.CallM(R.Get(th4873, KG.k_childNodes), KG.k_indexOf, ref_1006);
#line 358 "platform"
{
foreach (V _it4874 in R.Iter(ks_1007))
{
V k_1009 = default;
k_1009 = _it4874;
{
#line 358 "platform"
R.Set(k_1009, KG.k_parentNode, th4873);
#line 358 "platform"
R.CallM(R.Get(th4873, KG.k_childNodes), KG.k_splice, R.PostInc(ref i_1008, 1), ((V)0), k_1009);
#line 358 "platform"
if (R.T(R.Get(k_1009, KG.k__inserted))) {
R.CallM(k_1009, KG.k__inserted);
}
}
}
}
#line 358 "platform"
R.Call(__touchDom_76, V.Undef);
#line 358 "platform"
return n_1005;
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_removeChild, R.Fn("removeChild", 1, (V th4875, V n_1010) => {
V i_1011 = default;
#line 359 "platform"
i_1011 = R.CallM(R.Get(th4875, KG.k_childNodes), KG.k_indexOf, n_1010);
#line 359 "platform"
if (R.Lt(i_1011, ((V)0)))
{
#line 359 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"Failed to execute 'removeChild' on 'Node': The node to be removed is not a child of this node."), ((V)"NotFoundError")));
}
#line 359 "platform"
R.CallM(R.Get(th4875, KG.k_childNodes), KG.k_splice, i_1011, ((V)1));
#line 359 "platform"
R.Set(n_1010, KG.k_parentNode, V.Null);
#line 359 "platform"
if (R.T(R.Get(n_1010, KG.k__removed))) {
R.CallM(n_1010, KG.k__removed);
}
#line 359 "platform"
R.Call(__touchDom_76, V.Undef);
#line 359 "platform"
return n_1010;
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_replaceChild, R.Fn("replaceChild", 2, (V th4876, V n_1012, V old_1013) => {
#line 360 "platform"
R.CallM(th4876, KG.k_insertBefore, n_1012, old_1013);
#line 360 "platform"
R.CallM(th4876, KG.k_removeChild, old_1013);
#line 360 "platform"
return old_1013;
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_cloneNode, R.Fn("cloneNode", 1, (V th4877, V deep_1014) => {
V c_1015 = default;
#line 361 "platform"
c_1015 = R.CallM(th4877, KG.k__clone);
#line 361 "platform"
if (R.T(deep_1014))
{
#line 361 "platform"
{
foreach (V _it4878 in R.Iter(R.Get(th4877, KG.k_childNodes)))
{
V k_1016 = default;
k_1016 = _it4878;
{
#line 361 "platform"
R.CallM(c_1015, KG.k_appendChild, R.CallM(k_1016, KG.k_cloneNode, V.True));
}
}
}
}
#line 361 "platform"
return c_1015;
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_textContent, R.Fn("get textContent", 0, (V th4879) => {
V s_1017 = default;
#line 362 "platform"
s_1017 = ((V)"");
#line 362 "platform"
{
foreach (V _it4880 in R.Iter(R.Get(th4879, KG.k_childNodes)))
{
V c_1018 = default;
c_1018 = _it4880;
{
#line 362 "platform"
if (R.SEq(R.Get(c_1018, KG.k_nodeType), ((V)3)))
{
#line 362 "platform"
s_1017 = R.Add(s_1017, R.Get(c_1018, KG.k_data));
}
else
{
#line 362 "platform"
if ((R.SEq(R.Get(c_1018, KG.k_nodeType), ((V)1)) || R.SEq(R.Get(c_1018, KG.k_nodeType), ((V)11))))
{
#line 362 "platform"
s_1017 = R.Add(s_1017, R.Get(c_1018, KG.k_textContent));
}
}
}
}
}
#line 362 "platform"
return s_1017;
return V.Undef;
}));
R.Setter(_cls4854, false, KG.k_textContent, R.Fn("set textContent", 1, (V th4881, V v_1019) => {
#line 363 "platform"
{
foreach (V _it4882 in R.Iter(R.Get(th4881, KG.k_childNodes)))
{
V c_1020 = default;
c_1020 = _it4882;
{
#line 363 "platform"
R.Set(c_1020, KG.k_parentNode, V.Null);
#line 363 "platform"
if (R.T(R.Get(c_1020, KG.k__removed))) {
R.CallM(c_1020, KG.k__removed);
}
}
}
}
#line 363 "platform"
R.Set(th4881, KG.k_childNodes, ((V)R.Arr()));
#line 363 "platform"
v_1019 = ((v_1019).IsNullish ? ((V)"") : R.Call(GL.c_String.Get(), V.Undef, v_1019));
#line 363 "platform"
if (R.SNe(v_1019, ((V)"")))
{
V t_1021 = default;
#line 363 "platform"
t_1021 = R.New(Text_100, v_1019);
#line 363 "platform"
R.Set(t_1021, KG.k_parentNode, th4881);
#line 363 "platform"
R.CallM(R.Get(th4881, KG.k_childNodes), KG.k_push, t_1021);
}
#line 363 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_nodeValue, R.Fn("get nodeValue", 0, (V th4883) => {
#line 364 "platform"
return V.Null;
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_remove, R.Fn("remove", 0, (V th4884) => {
#line 365 "platform"
if (R.T(R.Get(th4884, KG.k_parentNode)))
{
#line 365 "platform"
R.CallM(R.Get(th4884, KG.k_parentNode), KG.k_removeChild, th4884);
}
return V.Undef;
}));
R.Method(_cls4854, false, KG.k__nodes, R.Fn("_nodes", 1, (V th4885, V args_1022) => {
#line 366 "platform"
return R.CallM(args_1022, KG.k_map, ((V)R.Fn("", 1, (V _ath4886, V a_1023) => {
return (R.SEq(((V)R.TypeOf(a_1023)), ((V)"string")) ? R.New(Text_100, a_1023) : a_1023);
})));
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_before, R.Fn("before", 0, (V th4887, V[] args4887) => {
V a_1024 = default;
V p_1025 = default;
a_1024 = R.Rest(args4887, 0);
#line 367 "platform"
p_1025 = R.Get(th4887, KG.k_parentNode);
#line 367 "platform"
if (!R.T(p_1025))
{
#line 367 "platform"
return V.Undef;
}
#line 367 "platform"
{
foreach (V _it4888 in R.Iter(R.CallM(th4887, KG.k__nodes, a_1024)))
{
V n_1026 = default;
n_1026 = _it4888;
{
#line 367 "platform"
R.CallM(p_1025, KG.k_insertBefore, n_1026, th4887);
}
}
}
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_after, R.Fn("after", 0, (V th4889, V[] args4889) => {
V a_1027 = default;
V p_1028 = default;
V ref_1029 = default;
a_1027 = R.Rest(args4889, 0);
#line 368 "platform"
p_1028 = R.Get(th4889, KG.k_parentNode);
#line 368 "platform"
if (!R.T(p_1028))
{
#line 368 "platform"
return V.Undef;
}
#line 368 "platform"
ref_1029 = R.Get(th4889, KG.k_nextSibling);
#line 368 "platform"
{
foreach (V _it4890 in R.Iter(R.CallM(th4889, KG.k__nodes, a_1027)))
{
V n_1030 = default;
n_1030 = _it4890;
{
#line 368 "platform"
R.CallM(p_1028, KG.k_insertBefore, n_1030, ref_1029);
}
}
}
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_replaceWith, R.Fn("replaceWith", 0, (V th4891, V[] args4891) => {
V a_1031 = default;
V p_1032 = default;
V ref_1033 = default;
a_1031 = R.Rest(args4891, 0);
#line 369 "platform"
p_1032 = R.Get(th4891, KG.k_parentNode);
#line 369 "platform"
if (!R.T(p_1032))
{
#line 369 "platform"
return V.Undef;
}
#line 369 "platform"
ref_1033 = R.Get(th4891, KG.k_nextSibling);
#line 369 "platform"
R.CallM(p_1032, KG.k_removeChild, th4891);
#line 369 "platform"
{
foreach (V _it4892 in R.Iter(R.CallM(th4891, KG.k__nodes, a_1031)))
{
V n_1034 = default;
n_1034 = _it4892;
{
#line 369 "platform"
R.CallM(p_1032, KG.k_insertBefore, n_1034, ref_1033);
}
}
}
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_append, R.Fn("append", 0, (V th4893, V[] args4893) => {
V a_1035 = default;
a_1035 = R.Rest(args4893, 0);
#line 370 "platform"
{
foreach (V _it4894 in R.Iter(R.CallM(th4893, KG.k__nodes, a_1035)))
{
V n_1036 = default;
n_1036 = _it4894;
{
#line 370 "platform"
R.CallM(th4893, KG.k_appendChild, n_1036);
}
}
}
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_prepend, R.Fn("prepend", 0, (V th4895, V[] args4895) => {
V a_1037 = default;
V f_1038 = default;
a_1037 = R.Rest(args4895, 0);
#line 371 "platform"
f_1038 = R.Get(th4895, KG.k_firstChild);
#line 371 "platform"
{
foreach (V _it4896 in R.Iter(R.CallM(th4895, KG.k__nodes, a_1037)))
{
V n_1039 = default;
n_1039 = _it4896;
{
#line 371 "platform"
R.CallM(th4895, KG.k_insertBefore, n_1039, f_1038);
}
}
}
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_replaceChildren, R.Fn("replaceChildren", 0, (V th4897, V[] args4897) => {
V a_1040 = default;
a_1040 = R.Rest(args4897, 0);
#line 372 "platform"
{
foreach (V _it4898 in R.Iter(R.CallM(R.Get(th4897, KG.k_childNodes), KG.k_slice)))
{
V c_1041 = default;
c_1041 = _it4898;
{
#line 372 "platform"
R.CallM(th4897, KG.k_removeChild, c_1041);
}
}
}
#line 372 "platform"
R.CallMA(th4897, KG.k_append, R.ArgsSpread(R.Sp(a_1040)));
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_children, R.Fn("get children", 0, (V th4899) => {
#line 373 "platform"
return R.CallM(R.Get(th4899, KG.k_childNodes), KG.k_filter, ((V)R.Fn("", 1, (V _ath4900, V c_1042) => {
return V.Bool(R.SEq(R.Get(c_1042, KG.k_nodeType), ((V)1)));
})));
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_childElementCount, R.Fn("get childElementCount", 0, (V th4901) => {
#line 374 "platform"
return R.Get(R.Get(th4901, KG.k_children), KG.k_length);
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_firstElementChild, R.Fn("get firstElementChild", 0, (V th4902) => {
V _t4903 = default;
#line 375 "platform"
return (R.T(_t4903 = R.CallM(R.Get(th4902, KG.k_childNodes), KG.k_find, ((V)R.Fn("", 1, (V _ath4904, V c_1043) => {
return V.Bool(R.SEq(R.Get(c_1043, KG.k_nodeType), ((V)1)));
})))) ? _t4903 : V.Null);
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_lastElementChild, R.Fn("get lastElementChild", 0, (V th4905) => {
#line 376 "platform"
{
V i_1044 = default;
i_1044 = R.Sub(R.Get(R.Get(th4905, KG.k_childNodes), KG.k_length), ((V)1));
for (; R.Ge(i_1044, ((V)0)); R.PostInc(ref i_1044, -1))
{
#line 376 "platform"
if (R.SEq(R.Get(R.GetI(R.Get(th4905, KG.k_childNodes), i_1044), KG.k_nodeType), ((V)1)))
{
#line 376 "platform"
return R.GetI(R.Get(th4905, KG.k_childNodes), i_1044);
}
}
}
#line 376 "platform"
return V.Null;
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_nextElementSibling, R.Fn("get nextElementSibling", 0, (V th4906) => {
V n_1045 = default;
#line 377 "platform"
n_1045 = R.Get(th4906, KG.k_nextSibling);
#line 377 "platform"
while ((R.T(n_1045) && R.SNe(R.Get(n_1045, KG.k_nodeType), ((V)1))))
{
#line 377 "platform"
n_1045 = R.Get(n_1045, KG.k_nextSibling);
}
#line 377 "platform"
return n_1045;
return V.Undef;
}));
R.Getter(_cls4854, false, KG.k_previousElementSibling, R.Fn("get previousElementSibling", 0, (V th4907) => {
V n_1046 = default;
#line 378 "platform"
n_1046 = R.Get(th4907, KG.k_previousSibling);
#line 378 "platform"
while ((R.T(n_1046) && R.SNe(R.Get(n_1046, KG.k_nodeType), ((V)1))))
{
#line 378 "platform"
n_1046 = R.Get(n_1046, KG.k_previousSibling);
}
#line 378 "platform"
return n_1046;
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_querySelector, R.Fn("querySelector", 1, (V th4908, V s_1047) => {
V sel_1048 = default;
V r_1049 = default;
#line 379 "platform"
sel_1048 = R.Call(__selCompile_132, V.Undef, s_1047);
#line 379 "platform"
r_1049 = V.Null;
#line 379 "platform"
R.Call(__walk_98, V.Undef, th4908, ((V)R.Fn("", 1, (V _ath4909, V e_1050) => {
#line 379 "platform"
if (R.T(R.Call(__selMatch_138, V.Undef, sel_1048, e_1050, th4908)))
{
#line 379 "platform"
r_1049 = e_1050;
#line 379 "platform"
return V.True;
}
return V.Undef;
})));
#line 379 "platform"
return r_1049;
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_querySelectorAll, R.Fn("querySelectorAll", 1, (V th4910, V s_1051) => {
V sel_1052 = default;
V r_1053 = default;
#line 380 "platform"
sel_1052 = R.Call(__selCompile_132, V.Undef, s_1051);
#line 380 "platform"
r_1053 = ((V)R.Arr());
#line 380 "platform"
R.Call(__walk_98, V.Undef, th4910, ((V)R.Fn("", 1, (V _ath4911, V e_1054) => {
#line 380 "platform"
if (R.T(R.Call(__selMatch_138, V.Undef, sel_1052, e_1054, th4910)))
{
#line 380 "platform"
R.CallM(r_1053, KG.k_push, e_1054);
}
return V.Undef;
})));
#line 380 "platform"
R.Set(r_1053, KG.k_item, ((V)R.Fn("", 1, (V _ath4912, V i_1055) => {
V _t4913 = default;
return (R.T(_t4913 = R.GetI(r_1053, i_1055)) ? _t4913 : V.Null);
})));
#line 380 "platform"
return r_1053;
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_getElementsByClassName, R.Fn("getElementsByClassName", 1, (V th4914, V c_1056) => {
V cs_1057 = default;
V r_1058 = default;
#line 381 "platform"
cs_1057 = R.CallM(R.CallM(c_1056, KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")));
#line 381 "platform"
r_1058 = ((V)R.Arr());
#line 381 "platform"
R.Call(__walk_98, V.Undef, th4914, ((V)R.Fn("", 1, (V _ath4915, V e_1059) => {
#line 381 "platform"
if (R.T(R.CallM(cs_1057, KG.k_every, ((V)R.Fn("", 1, (V _ath4916, V x_1060) => {
return R.CallM(R.Get(e_1059, KG.k_classList), KG.k_contains, x_1060);
})))))
{
#line 381 "platform"
R.CallM(r_1058, KG.k_push, e_1059);
}
return V.Undef;
})));
#line 381 "platform"
return r_1058;
return V.Undef;
}));
R.Method(_cls4854, false, KG.k_getElementsByTagName, R.Fn("getElementsByTagName", 1, (V th4917, V t_1061) => {
V r_1062 = default;
#line 382 "platform"
t_1061 = R.CallM(t_1061, KG.k_toLowerCase);
#line 382 "platform"
r_1062 = ((V)R.Arr());
#line 382 "platform"
R.Call(__walk_98, V.Undef, th4917, ((V)R.Fn("", 1, (V _ath4918, V e_1063) => {
#line 382 "platform"
if ((R.SEq(t_1061, ((V)"*")) || R.SEq(R.Get(e_1063, KG.k_localName), t_1061)))
{
#line 382 "platform"
R.CallM(r_1062, KG.k_push, e_1063);
}
return V.Undef;
})));
#line 382 "platform"
return r_1062;
return V.Undef;
}));
Node_97 = _cls4854;
}
#line 384 "platform"
#line 385 "platform"
{
V _par4919 = Node_97;
JsFunction _cls4919 = R.Class(R.Fn("CharacterData", 1, (V th4920, V[] args4920) => {
V d_1071 = default;
d_1071 = R.Arg(args4920, 0);
#line 385 "platform"
R.SuperCall(_par4919, th4920);
#line 385 "platform"
R.Set(th4920, KG.k__d, R.Call(GL.c_String.Get(), V.Undef, d_1071));
return V.Undef;
}), _par4919);
R.Getter(_cls4919, false, KG.k_data, R.Fn("get data", 0, (V th4921) => {
#line 385 "platform"
return R.Get(th4921, KG.k__d);
return V.Undef;
}));
R.Setter(_cls4919, false, KG.k_data, R.Fn("set data", 1, (V th4922, V v_1072) => {
#line 385 "platform"
R.Set(th4922, KG.k__d, R.Call(GL.c_String.Get(), V.Undef, v_1072));
#line 385 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls4919, false, KG.k_nodeValue, R.Fn("get nodeValue", 0, (V th4923) => {
#line 385 "platform"
return R.Get(th4923, KG.k__d);
return V.Undef;
}));
R.Setter(_cls4919, false, KG.k_nodeValue, R.Fn("set nodeValue", 1, (V th4924, V v_1073) => {
#line 385 "platform"
R.Set(th4924, KG.k_data, v_1073);
return V.Undef;
}));
R.Getter(_cls4919, false, KG.k_textContent, R.Fn("get textContent", 0, (V th4925) => {
#line 385 "platform"
return R.Get(th4925, KG.k__d);
return V.Undef;
}));
R.Setter(_cls4919, false, KG.k_textContent, R.Fn("set textContent", 1, (V th4926, V v_1074) => {
#line 385 "platform"
R.Set(th4926, KG.k_data, ((v_1074).IsNullish ? ((V)"") : v_1074));
return V.Undef;
}));
R.Getter(_cls4919, false, KG.k_length, R.Fn("get length", 0, (V th4927) => {
#line 385 "platform"
return R.Get(R.Get(th4927, KG.k__d), KG.k_length);
return V.Undef;
}));
CharacterData_99 = _cls4919;
}
#line 386 "platform"
{
V _par4928 = CharacterData_99;
JsFunction _cls4928 = R.Class(R.Fn("Text", 0, (V th4928, V[] a4928) => { R.SuperCall(_par4928, th4928, a4928); return V.Undef; }), _par4928);
R.Getter(_cls4928, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th4929) => {
#line 386 "platform"
return ((V)3);
return V.Undef;
}));
R.Getter(_cls4928, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th4930) => {
#line 386 "platform"
return ((V)"#text");
return V.Undef;
}));
R.Method(_cls4928, false, KG.k__clone, R.Fn("_clone", 0, (V th4931) => {
#line 386 "platform"
return R.New(Text_100, R.Get(th4931, KG.k__d));
return V.Undef;
}));
R.Getter(_cls4928, false, KG.k_wholeText, R.Fn("get wholeText", 0, (V th4932) => {
#line 386 "platform"
return R.Get(th4932, KG.k__d);
return V.Undef;
}));
Text_100 = _cls4928;
}
#line 387 "platform"
{
V _par4933 = CharacterData_99;
JsFunction _cls4933 = R.Class(R.Fn("Comment", 0, (V th4933, V[] a4933) => { R.SuperCall(_par4933, th4933, a4933); return V.Undef; }), _par4933);
R.Getter(_cls4933, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th4934) => {
#line 387 "platform"
return ((V)8);
return V.Undef;
}));
R.Getter(_cls4933, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th4935) => {
#line 387 "platform"
return ((V)"#comment");
return V.Undef;
}));
R.Method(_cls4933, false, KG.k__clone, R.Fn("_clone", 0, (V th4936) => {
#line 387 "platform"
return R.New(Comment_101, R.Get(th4936, KG.k__d));
return V.Undef;
}));
Comment_101 = _cls4933;
}
#line 388 "platform"
{
V _par4937 = Node_97;
JsFunction _cls4937 = R.Class(R.Fn("DocumentFragment", 0, (V th4937, V[] a4937) => { R.SuperCall(_par4937, th4937, a4937); return V.Undef; }), _par4937);
R.Getter(_cls4937, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th4938) => {
#line 388 "platform"
return ((V)11);
return V.Undef;
}));
R.Getter(_cls4937, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th4939) => {
#line 388 "platform"
return ((V)"#document-fragment");
return V.Undef;
}));
R.Method(_cls4937, false, KG.k__clone, R.Fn("_clone", 0, (V th4940) => {
#line 388 "platform"
return R.New(DocumentFragment_102);
return V.Undef;
}));
R.Getter(_cls4937, false, KG.k_innerHTML, R.Fn("get innerHTML", 0, (V th4941) => {
#line 389 "platform"
return R.CallM(R.CallM(R.Get(th4941, KG.k_childNodes), KG.k_map, __serialize_130), KG.k_join, ((V)""));
return V.Undef;
}));
DocumentFragment_102 = _cls4937;
}
#line 391 "platform"
{
V _par4942 = V.Undef;
JsFunction _cls4942 = R.Class(R.Fn("DOMTokenList", 1, (V th4943, V[] args4943) => {
V el_1075 = default;
el_1075 = R.Arg(args4943, 0);
#line 391 "platform"
R.Set(th4943, KG.k__el, el_1075);
return V.Undef;
}), _par4942);
R.Method(_cls4942, false, KG.k__get, R.Fn("_get", 0, (V th4944) => {
V c_1076 = default;
#line 392 "platform"
c_1076 = R.CallM(R.Get(th4944, KG.k__el), KG.k_getAttribute, ((V)"class"));
#line 392 "platform"
return (R.T(c_1076) ? R.CallM(R.CallM(R.CallM(c_1076, KG.k_trim), KG.k_split, ((V)R.Re("\\s+", ""))), KG.k_filter, GL.c_Boolean.Get()) : ((V)R.Arr()));
return V.Undef;
}));
R.Method(_cls4942, false, KG.k__set, R.Fn("_set", 1, (V th4945, V a_1077) => {
#line 393 "platform"
R.CallM(R.Get(th4945, KG.k__el), KG.k_setAttribute, ((V)"class"), R.CallM(a_1077, KG.k_join, ((V)" ")));
return V.Undef;
}));
R.Getter(_cls4942, false, KG.k_length, R.Fn("get length", 0, (V th4946) => {
#line 394 "platform"
return R.Get(R.CallM(th4946, KG.k__get), KG.k_length);
return V.Undef;
}));
R.Method(_cls4942, false, KG.k_item, R.Fn("item", 1, (V th4947, V i_1078) => {
V _t4948 = default;
#line 394 "platform"
return (R.T(_t4948 = R.GetI(R.CallM(th4947, KG.k__get), i_1078)) ? _t4948 : V.Null);
return V.Undef;
}));
R.Getter(_cls4942, false, KG.k_value, R.Fn("get value", 0, (V th4949) => {
V _t4950 = default;
#line 394 "platform"
return (R.T(_t4950 = R.CallM(R.Get(th4949, KG.k__el), KG.k_getAttribute, ((V)"class"))) ? _t4950 : ((V)""));
return V.Undef;
}));
R.Method(_cls4942, false, KG.k_contains, R.Fn("contains", 1, (V th4951, V c_1079) => {
#line 395 "platform"
return V.Bool(R.Ge(R.CallM(R.CallM(th4951, KG.k__get), KG.k_indexOf, c_1079), ((V)0)));
return V.Undef;
}));
R.Method(_cls4942, false, KG.k_add, R.Fn("add", 0, (V th4952, V[] args4952) => {
V cs_1080 = default;
V a_1081 = default;
V ch_1082 = default;
cs_1080 = R.Rest(args4952, 0);
#line 396 "platform"
a_1081 = R.CallM(th4952, KG.k__get);
#line 396 "platform"
ch_1082 = V.False;
#line 396 "platform"
{
foreach (V _it4953 in R.Iter(cs_1080))
{
V c_1083 = default;
c_1083 = _it4953;
{
#line 396 "platform"
if (R.Lt(R.CallM(a_1081, KG.k_indexOf, c_1083), ((V)0)))
{
#line 396 "platform"
R.CallM(a_1081, KG.k_push, c_1083);
#line 396 "platform"
ch_1082 = V.True;
}
}
}
}
#line 396 "platform"
if ((R.T(ch_1082) || !R.T(R.CallM(R.Get(th4952, KG.k__el), KG.k_hasAttribute, ((V)"class")))))
{
#line 396 "platform"
R.CallM(th4952, KG.k__set, a_1081);
}
return V.Undef;
}));
R.Method(_cls4942, false, KG.k_remove, R.Fn("remove", 0, (V th4954, V[] args4954) => {
V cs_1084 = default;
V a_1085 = default;
V b_1086 = default;
cs_1084 = R.Rest(args4954, 0);
#line 397 "platform"
a_1085 = R.CallM(th4954, KG.k__get);
#line 397 "platform"
b_1086 = R.CallM(a_1085, KG.k_filter, ((V)R.Fn("", 1, (V _ath4955, V x_1087) => {
return V.Bool(R.Lt(R.CallM(cs_1084, KG.k_indexOf, x_1087), ((V)0)));
})));
#line 397 "platform"
if (R.SNe(R.Get(b_1086, KG.k_length), R.Get(a_1085, KG.k_length)))
{
#line 397 "platform"
R.CallM(th4954, KG.k__set, b_1086);
}
return V.Undef;
}));
R.Method(_cls4942, false, KG.k_toggle, R.Fn("toggle", 2, (V th4956, V c_1088, V force_1089) => {
V has_1090 = default;
V want_1091 = default;
#line 398 "platform"
has_1090 = R.CallM(th4956, KG.k_contains, c_1088);
#line 398 "platform"
want_1091 = ((force_1089).IsUndef ? V.Bool(!R.T(has_1090)) : V.Bool(!!R.T(force_1089)));
#line 398 "platform"
if ((R.T(want_1091) && !R.T(has_1090)))
{
#line 398 "platform"
R.CallM(th4956, KG.k_add, c_1088);
}
else
{
#line 398 "platform"
if ((!R.T(want_1091) && R.T(has_1090)))
{
#line 398 "platform"
R.CallM(th4956, KG.k_remove, c_1088);
}
}
#line 398 "platform"
return want_1091;
return V.Undef;
}));
R.Method(_cls4942, false, KG.k_replace, R.Fn("replace", 2, (V th4957, V a_1092, V b_1093) => {
V l_1094 = default;
V i_1095 = default;
#line 399 "platform"
l_1094 = R.CallM(th4957, KG.k__get);
#line 399 "platform"
i_1095 = R.CallM(l_1094, KG.k_indexOf, a_1092);
#line 399 "platform"
if (R.Lt(i_1095, ((V)0)))
{
#line 399 "platform"
return V.False;
}
#line 399 "platform"
R.SetI(l_1094, i_1095, b_1093);
#line 399 "platform"
R.CallM(th4957, KG.k__set, l_1094);
#line 399 "platform"
return V.True;
return V.Undef;
}));
R.Method(_cls4942, false, KG.k_forEach, R.Fn("forEach", 1, (V th4958, V f_1096) => {
#line 400 "platform"
R.CallM(R.CallM(th4958, KG.k__get), KG.k_forEach, f_1096);
return V.Undef;
}));
R.Method(_cls4942, false, R.ToKey(R.Get(GL.c_Symbol.Get(), KG.k_iterator)), R.Fn("", 0, (V th4959) => {
#line 400 "platform"
return R.CallMI(R.CallM(th4959, KG.k__get), R.Get(GL.c_Symbol.Get(), KG.k_iterator));
return V.Undef;
}));
R.Method(_cls4942, false, KG.k_toString, R.Fn("toString", 0, (V th4960) => {
#line 400 "platform"
return R.Get(th4960, KG.k_value);
return V.Undef;
}));
DOMTokenList_103 = _cls4942;
}
#line 401 "platform"
#line 402 "platform"
#line 403 "platform"
{
V _par4961 = V.Undef;
JsFunction _cls4961 = R.Class(R.Fn("CSSStyleDeclaration", 1, (V th4962, V[] args4962) => {
V el_1102 = default;
el_1102 = R.Arg(args4962, 0);
#line 404 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, th4962, ((V)"_el"), ((V)JsObject.New().P(KG.k_value, el_1102)));
#line 404 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, th4962, ((V)"_p"), ((V)JsObject.New().P(KG.k_value, R.New(GL.c_Map.Get())).P(KG.k_writable, V.True)));
return V.Undef;
}), _par4961);
R.Method(_cls4961, false, KG.k_setProperty, R.Fn("setProperty", 3, (V th4963, V n_1103, V v_1104, V pr_1105) => {
V _t4964 = default, _t4967 = default, _t4968 = default;
V imp_1106 = default;
V ex_1107 = default;
#line 405 "platform"
n_1103 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1103), KG.k_trim);
#line 405 "platform"
if (!R.T(R.CallM(n_1103, KG.k_startsWith, ((V)"--"))))
{
#line 405 "platform"
n_1103 = R.CallM(n_1103, KG.k_toLowerCase);
}
#line 405 "platform"
if ((((v_1104).IsNull || (v_1104).IsUndef) || R.SEq(v_1104, ((V)""))))
{
#line 405 "platform"
R.CallM(th4963, KG.k_removeProperty, n_1103);
#line 405 "platform"
return V.Undef;
}
#line 405 "platform"
v_1104 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, v_1104), KG.k_trim);
#line 405 "platform"
imp_1106 = (R.T(_t4964 = V.Bool(R.SEq(pr_1105, ((V)"important")))) ? _t4964 : R.CallM(((V)R.Re("!\\s*important$", "")), KG.k_test, v_1104));
#line 405 "platform"
v_1104 = R.CallM(R.CallM(v_1104, KG.k_replace, ((V)R.Re("!\\s*important$", "")), ((V)"")), KG.k_trim);
#line 406 "platform"
ex_1107 = R.Call(__expandShorthand_155, V.Undef, n_1103, v_1104);
#line 406 "platform"
{
foreach (V _it4965 in R.Iter(ex_1107))
{
V k_1108 = default;
V vv_1109 = default;
var _a4966 = R.ToArr(_it4965);
_t4967 = _a4966.At(0);
k_1108 = _t4967;
_t4968 = _a4966.At(1);
vv_1109 = _t4968;
{
V o_1110 = default;
#line 406 "platform"
o_1110 = R.CallM(R.Get(th4963, KG.k__p), KG.k_get, k_1108);
#line 406 "platform"
if (((!R.T(o_1110) || R.SNe(R.Get(o_1110, KG.k_v), vv_1109)) || R.SNe(R.Get(o_1110, KG.k_i), imp_1106)))
{
#line 406 "platform"
R.CallM(R.Get(th4963, KG.k__p), KG.k_set, k_1108, ((V)JsObject.New().P(KG.k_v, vv_1109).P(KG.k_i, imp_1106)));
#line 406 "platform"
R.CallM(th4963, KG.k__ch);
}
}
}
}
return V.Undef;
}));
R.Method(_cls4961, false, KG.k_getPropertyValue, R.Fn("getPropertyValue", 1, (V th4969, V n_1111) => {
V _t4970 = default;
V o_1112 = default;
V sh_1113 = default;
#line 407 "platform"
n_1111 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1111), KG.k_trim);
#line 407 "platform"
if (!R.T(R.CallM(n_1111, KG.k_startsWith, ((V)"--"))))
{
#line 407 "platform"
n_1111 = R.CallM(n_1111, KG.k_toLowerCase);
}
#line 407 "platform"
o_1112 = R.CallM(R.Get(th4969, KG.k__p), KG.k_get, n_1111);
#line 407 "platform"
if (R.T(o_1112))
{
#line 407 "platform"
return R.Get(o_1112, KG.k_v);
}
#line 407 "platform"
sh_1113 = R.Call(__shorthandGet_158, V.Undef, R.Get(th4969, KG.k__p), n_1111);
#line 407 "platform"
return (R.T(_t4970 = sh_1113) ? _t4970 : ((V)""));
return V.Undef;
}));
R.Method(_cls4961, false, KG.k_getPropertyPriority, R.Fn("getPropertyPriority", 1, (V th4971, V n_1114) => {
V o_1115 = default;
#line 408 "platform"
o_1115 = R.CallM(R.Get(th4971, KG.k__p), KG.k_get, n_1114);
#line 408 "platform"
return ((R.T(o_1115) && R.T(R.Get(o_1115, KG.k_i))) ? ((V)"important") : ((V)""));
return V.Undef;
}));
R.Method(_cls4961, false, KG.k_removeProperty, R.Fn("removeProperty", 1, (V th4972, V n_1116) => {
V old_1117 = default;
V ks_1118 = default;
V ch_1119 = default;
#line 409 "platform"
n_1116 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1116), KG.k_trim);
#line 409 "platform"
old_1117 = R.CallM(th4972, KG.k_getPropertyValue, n_1116);
#line 409 "platform"
ks_1118 = R.CallM(R.Call(__expandShorthand_155, V.Undef, n_1116, ((V)"initial")), KG.k_map, ((V)R.Fn("", 1, (V _ath4973, V x_1120) => {
return R.GetI(x_1120, ((V)0));
})));
#line 409 "platform"
ch_1119 = V.False;
#line 409 "platform"
{
foreach (V _it4974 in R.Iter(ks_1118))
{
V k_1121 = default;
k_1121 = _it4974;
{
#line 409 "platform"
if (R.T(R.CallM(R.Get(th4972, KG.k__p), KG.k_delete, k_1121)))
{
#line 409 "platform"
ch_1119 = V.True;
}
}
}
}
#line 409 "platform"
if (R.T(R.CallM(R.Get(th4972, KG.k__p), KG.k_delete, n_1116)))
{
#line 409 "platform"
ch_1119 = V.True;
}
#line 409 "platform"
if (R.T(ch_1119))
{
#line 409 "platform"
R.CallM(th4972, KG.k__ch);
}
#line 409 "platform"
return old_1117;
return V.Undef;
}));
R.Getter(_cls4961, false, KG.k_cssText, R.Fn("get cssText", 0, (V th4975) => {
V _t4978 = default, _t4979 = default;
V a_1122 = default;
#line 410 "platform"
a_1122 = ((V)R.Arr());
#line 410 "platform"
{
foreach (V _it4976 in R.Iter(R.Get(th4975, KG.k__p)))
{
V k_1123 = default;
V o_1124 = default;
var _a4977 = R.ToArr(_it4976);
_t4978 = _a4977.At(0);
k_1123 = _t4978;
_t4979 = _a4977.At(1);
o_1124 = _t4979;
{
#line 410 "platform"
R.CallM(a_1122, KG.k_push, R.Add(R.Add(R.Add(R.Add(k_1123, ((V)": ")), R.Get(o_1124, KG.k_v)), (R.T(R.Get(o_1124, KG.k_i)) ? ((V)" !important") : ((V)""))), ((V)";")));
}
}
}
#line 410 "platform"
return R.CallM(a_1122, KG.k_join, ((V)" "));
return V.Undef;
}));
R.Setter(_cls4961, false, KG.k_cssText, R.Fn("set cssText", 1, (V th4980, V t_1125) => {
#line 411 "platform"
R.Set(th4980, KG.k__p, R.New(GL.c_Map.Get()));
#line 411 "platform"
{
foreach (V _it4981 in R.Iter(R.Call(__parseDecls_150, V.Undef, R.Call(GL.c_String.Get(), V.Undef, t_1125))))
{
V d_1126 = default;
d_1126 = _it4981;
{
#line 411 "platform"
R.CallM(th4980, KG.k_setProperty, R.GetI(d_1126, ((V)0)), R.GetI(d_1126, ((V)1)), (R.T(R.GetI(d_1126, ((V)2))) ? ((V)"important") : ((V)"")));
}
}
}
#line 411 "platform"
R.CallM(th4980, KG.k__ch);
return V.Undef;
}));
R.Getter(_cls4961, false, KG.k_length, R.Fn("get length", 0, (V th4982) => {
#line 412 "platform"
return R.Get(R.Get(th4982, KG.k__p), KG.k_size);
return V.Undef;
}));
R.Method(_cls4961, false, KG.k_item, R.Fn("item", 1, (V th4983, V i_1127) => {
V _t4984 = default;
#line 412 "platform"
return (R.T(_t4984 = R.GetI(((V)R.ArrSpread(R.Sp(R.CallM(R.Get(th4983, KG.k__p), KG.k_keys)))), i_1127)) ? _t4984 : ((V)""));
return V.Undef;
}));
R.Method(_cls4961, false, KG.k__ch, R.Fn("_ch", 0, (V th4985) => {
#line 413 "platform"
if (R.T(R.Get(th4985, KG.k__el)))
{
#line 413 "platform"
R.Set(R.Get(th4985, KG.k__el), KG.k__styleAttrSync, V.True);
#line 413 "platform"
R.CallM(R.Get(R.Get(th4985, KG.k__el), KG.k__attrs), KG.k_set, ((V)"style"), R.Get(th4985, KG.k_cssText));
#line 413 "platform"
R.Set(R.Get(th4985, KG.k__el), KG.k__styleAttrSync, V.False);
}
#line 413 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
CSSStyleDeclaration_106 = _cls4961;
}
#line 415 "platform"
__styleProxyHandler_107 = ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 2, (V th4986, V t_1128, V p_1129) => {
#line 415 "platform"
if ((R.SNe(((V)R.TypeOf(p_1129)), ((V)"string")) || R.In(p_1129, t_1128)))
{
#line 415 "platform"
return R.CallM(GL.c_Reflect.Get(), KG.k_get, t_1128, p_1129);
}
#line 415 "platform"
if (R.SEq(p_1129, ((V)"cssFloat")))
{
#line 415 "platform"
p_1129 = ((V)"float");
}
#line 415 "platform"
return R.CallM(t_1128, KG.k_getPropertyValue, (R.T(R.CallM(p_1129, KG.k_startsWith, ((V)"--"))) ? p_1129 : R.Call(__camelToKebab_104, V.Undef, p_1129)));
return V.Undef;
}))).P(KG.k_set, R.Ctor(R.Fn("set", 3, (V th4987, V t_1130, V p_1131, V v_1132) => {
#line 416 "platform"
if (((R.SNe(((V)R.TypeOf(p_1131)), ((V)"string")) || R.In(p_1131, t_1130)) || R.SEq(p_1131, ((V)"_p"))))
{
#line 416 "platform"
if (R.SEq(p_1131, ((V)"cssText")))
{
#line 416 "platform"
R.Set(t_1130, KG.k_cssText, v_1132);
#line 416 "platform"
return V.True;
}
#line 416 "platform"
return R.CallM(GL.c_Reflect.Get(), KG.k_set, t_1130, p_1131, v_1132);
}
#line 416 "platform"
R.CallM(t_1130, KG.k_setProperty, (R.T(R.CallM(p_1131, KG.k_startsWith, ((V)"--"))) ? p_1131 : R.Call(__camelToKebab_104, V.Undef, p_1131)), v_1132);
#line 416 "platform"
return V.True;
return V.Undef;
}))));
#line 418 "platform"
__elSeq_108 = ((V)0);
#line 419 "platform"
{
V _par4988 = Node_97;
JsFunction _cls4988 = R.Class(R.Fn("Element", 2, (V th4989, V[] args4989) => {
V _t4990 = default;
V tag_1133 = default;
V ns_1134 = default;
tag_1133 = R.Arg(args4989, 0);
ns_1134 = R.Arg(args4989, 1);
#line 420 "platform"
R.SuperCall(_par4988, th4989);
#line 420 "platform"
R.Set(th4989, KG.k__tag, tag_1133);
#line 420 "platform"
R.Set(th4989, KG.k__ns, (R.T(_t4990 = ns_1134) ? _t4990 : ((V)"html")));
#line 420 "platform"
R.Set(th4989, KG.k__attrs, R.New(GL.c_Map.Get()));
#line 420 "platform"
R.Set(th4989, KG.k__uid, R.PreInc(ref __elSeq_108, 1));
#line 420 "platform"
R.Set(th4989, KG.k__cl, V.Null);
#line 420 "platform"
R.Set(th4989, KG.k__st, V.Null);
#line 420 "platform"
R.Set(th4989, KG.k__ds, V.Null);
#line 420 "platform"
R.Set(th4989, KG.k_scrollTop_, ((V)0));
#line 420 "platform"
R.Set(th4989, KG.k_scrollLeft_, ((V)0));
return V.Undef;
}), _par4988);
R.Getter(_cls4988, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th4991) => {
#line 421 "platform"
return ((V)1);
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_localName, R.Fn("get localName", 0, (V th4992) => {
#line 422 "platform"
return R.Get(th4992, KG.k__tag);
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_tagName, R.Fn("get tagName", 0, (V th4993) => {
#line 423 "platform"
return (R.SEq(R.Get(th4993, KG.k__ns), ((V)"html")) ? R.CallM(R.Get(th4993, KG.k__tag), KG.k_toUpperCase) : R.Get(th4993, KG.k__tag));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th4994) => {
#line 423 "platform"
return R.Get(th4994, KG.k_tagName);
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_namespaceURI, R.Fn("get namespaceURI", 0, (V th4995) => {
#line 424 "platform"
return (R.SEq(R.Get(th4995, KG.k__ns), ((V)"svg")) ? ((V)"http://www.w3.org/2000/svg") : ((V)"http://www.w3.org/1999/xhtml"));
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_getAttribute, R.Fn("getAttribute", 1, (V th4996, V n_1135) => {
V v_1136 = default;
#line 425 "platform"
n_1135 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1135), KG.k_toLowerCase);
#line 425 "platform"
v_1136 = R.CallM(R.Get(th4996, KG.k__attrs), KG.k_get, n_1135);
#line 425 "platform"
return ((v_1136).IsUndef ? V.Null : v_1136);
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_setAttribute, R.Fn("setAttribute", 2, (V th4997, V n_1137, V v_1138) => {
#line 426 "platform"
n_1137 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1137), KG.k_toLowerCase);
#line 426 "platform"
v_1138 = R.Call(GL.c_String.Get(), V.Undef, v_1138);
#line 426 "platform"
if ((R.SEq(R.CallM(R.Get(th4997, KG.k__attrs), KG.k_get, n_1137), v_1138) && R.SNe(n_1137, ((V)"style"))))
{
#line 426 "platform"
return V.Undef;
}
#line 426 "platform"
R.CallM(R.Get(th4997, KG.k__attrs), KG.k_set, n_1137, v_1138);
#line 426 "platform"
if ((R.SEq(n_1137, ((V)"style")) && !R.T(R.Get(th4997, KG.k__styleAttrSync))))
{
#line 426 "platform"
if (R.T(R.Get(th4997, KG.k__st)))
{
#line 426 "platform"
R.Set(R.Get(th4997, KG.k__st), KG.k__p, R.New(GL.c_Map.Get()));
#line 426 "platform"
{
foreach (V _it4998 in R.Iter(R.Call(__parseDecls_150, V.Undef, v_1138)))
{
V d_1139 = default;
d_1139 = _it4998;
{
#line 426 "platform"
R.CallM(R.Get(th4997, KG.k__st), KG.k_setProperty, R.GetI(d_1139, ((V)0)), R.GetI(d_1139, ((V)1)), (R.T(R.GetI(d_1139, ((V)2))) ? ((V)"important") : ((V)"")));
}
}
}
}
}
#line 426 "platform"
if (R.T(R.Get(th4997, KG.k__attrChanged))) {
R.CallM(th4997, KG.k__attrChanged, n_1137);
}
#line 426 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_removeAttribute, R.Fn("removeAttribute", 1, (V th4999, V n_1140) => {
#line 427 "platform"
n_1140 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1140), KG.k_toLowerCase);
#line 427 "platform"
if (!R.T(R.CallM(R.Get(th4999, KG.k__attrs), KG.k_has, n_1140)))
{
#line 427 "platform"
return V.Undef;
}
#line 427 "platform"
R.CallM(R.Get(th4999, KG.k__attrs), KG.k_delete, n_1140);
#line 427 "platform"
if ((R.SEq(n_1140, ((V)"style")) && R.T(R.Get(th4999, KG.k__st))))
{
#line 427 "platform"
R.Set(R.Get(th4999, KG.k__st), KG.k__p, R.New(GL.c_Map.Get()));
}
#line 427 "platform"
if (R.T(R.Get(th4999, KG.k__attrChanged))) {
R.CallM(th4999, KG.k__attrChanged, n_1140);
}
#line 427 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_hasAttribute, R.Fn("hasAttribute", 1, (V th5000, V n_1141) => {
#line 428 "platform"
return R.CallM(R.Get(th5000, KG.k__attrs), KG.k_has, R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1141), KG.k_toLowerCase));
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_toggleAttribute, R.Fn("toggleAttribute", 2, (V th5001, V n_1142, V f_1143) => {
V h_1144 = default;
V w_1145 = default;
#line 429 "platform"
h_1144 = R.CallM(th5001, KG.k_hasAttribute, n_1142);
#line 429 "platform"
w_1145 = ((f_1143).IsUndef ? V.Bool(!R.T(h_1144)) : V.Bool(!!R.T(f_1143)));
#line 429 "platform"
if ((R.T(w_1145) && !R.T(h_1144)))
{
#line 429 "platform"
R.CallM(th5001, KG.k_setAttribute, n_1142, ((V)""));
}
else
{
#line 429 "platform"
if ((!R.T(w_1145) && R.T(h_1144)))
{
#line 429 "platform"
R.CallM(th5001, KG.k_removeAttribute, n_1142);
}
}
#line 429 "platform"
return w_1145;
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_getAttributeNames, R.Fn("getAttributeNames", 0, (V th5002) => {
#line 430 "platform"
return ((V)R.ArrSpread(R.Sp(R.CallM(R.Get(th5002, KG.k__attrs), KG.k_keys))));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_attributes, R.Fn("get attributes", 0, (V th5003) => {
V a_1146 = default;
#line 431 "platform"
a_1146 = R.CallM(((V)R.ArrSpread(R.Sp(R.Get(th5003, KG.k__attrs)))), KG.k_map, ((V)R.Fn("", 1, (V _ath5004, V[] args5004) => {
V _t5006 = default, _t5007 = default;
V name_1147 = default;
V value_1148 = default;
var _a5005 = R.ToArr(R.Arg(args5004, 0));
_t5006 = _a5005.At(0);
name_1147 = _t5006;
_t5007 = _a5005.At(1);
value_1148 = _t5007;
return ((V)JsObject.New().P(KG.k_name, name_1147).P(KG.k_value, value_1148));
})));
#line 431 "platform"
return a_1146;
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_id, R.Fn("get id", 0, (V th5008) => {
V _t5009 = default;
#line 432 "platform"
return (R.T(_t5009 = R.CallM(th5008, KG.k_getAttribute, ((V)"id"))) ? _t5009 : ((V)""));
return V.Undef;
}));
R.Setter(_cls4988, false, KG.k_id, R.Fn("set id", 1, (V th5010, V v_1149) => {
#line 432 "platform"
R.CallM(th5010, KG.k_setAttribute, ((V)"id"), v_1149);
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_className, R.Fn("get className", 0, (V th5011) => {
V _t5012 = default;
#line 433 "platform"
return (R.T(_t5012 = R.CallM(th5011, KG.k_getAttribute, ((V)"class"))) ? _t5012 : ((V)""));
return V.Undef;
}));
R.Setter(_cls4988, false, KG.k_className, R.Fn("set className", 1, (V th5013, V v_1150) => {
#line 433 "platform"
R.CallM(th5013, KG.k_setAttribute, ((V)"class"), v_1150);
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_classList, R.Fn("get classList", 0, (V th5014) => {
V _t5015 = default;
#line 434 "platform"
return (R.T(_t5015 = R.Get(th5014, KG.k__cl)) ? _t5015 : R.Set(th5014, KG.k__cl, R.New(DOMTokenList_103, th5014)));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_style, R.Fn("get style", 0, (V th5016) => {
#line 435 "platform"
if (!R.T(R.Get(th5016, KG.k__st)))
{
V s_1151 = default;
V a_1152 = default;
#line 435 "platform"
s_1151 = R.New(CSSStyleDeclaration_106, th5016);
#line 435 "platform"
a_1152 = R.CallM(th5016, KG.k_getAttribute, ((V)"style"));
#line 435 "platform"
if (R.T(a_1152))
{
#line 435 "platform"
{
foreach (V _it5017 in R.Iter(R.Call(__parseDecls_150, V.Undef, a_1152)))
{
V d_1153 = default;
d_1153 = _it5017;
{
#line 435 "platform"
R.CallM(R.Get(s_1151, KG.k__p), KG.k_set, R.GetI(d_1153, ((V)0)), ((V)JsObject.New().P(KG.k_v, R.GetI(d_1153, ((V)1))).P(KG.k_i, R.GetI(d_1153, ((V)2)))));
}
}
}
}
#line 435 "platform"
R.Set(th5016, KG.k__st, R.New(GL.c_Proxy.Get(), s_1151, __styleProxyHandler_107));
}
#line 435 "platform"
return R.Get(th5016, KG.k__st);
return V.Undef;
}));
R.Setter(_cls4988, false, KG.k_style, R.Fn("set style", 1, (V th5018, V v_1154) => {
#line 436 "platform"
R.Set(R.Get(th5018, KG.k_style), KG.k_cssText, v_1154);
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_dataset, R.Fn("get dataset", 0, (V th5019) => {
#line 437 "platform"
if (!R.T(R.Get(th5019, KG.k__ds)))
{
V el_1155 = default;
#line 437 "platform"
el_1155 = th5019;
#line 437 "platform"
R.Set(th5019, KG.k__ds, R.New(GL.c_Proxy.Get(), ((V)JsObject.New()), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 2, (V th5020, V t_1156, V p_1157) => {
V v_1158 = default;
#line 437 "platform"
if (R.SNe(((V)R.TypeOf(p_1157)), ((V)"string")))
{
#line 437 "platform"
return V.Undef;
}
#line 437 "platform"
v_1158 = R.CallM(el_1155, KG.k_getAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1157)));
#line 437 "platform"
return ((v_1158).IsNull ? V.Undef : v_1158);
return V.Undef;
}))).P(KG.k_set, R.Ctor(R.Fn("set", 3, (V th5021, V t_1159, V p_1160, V v_1161) => {
#line 437 "platform"
R.CallM(el_1155, KG.k_setAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1160)), v_1161);
#line 437 "platform"
return V.True;
return V.Undef;
}))).P(KG.k_deleteProperty, R.Ctor(R.Fn("deleteProperty", 2, (V th5022, V t_1162, V p_1163) => {
#line 437 "platform"
R.CallM(el_1155, KG.k_removeAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1163)));
#line 437 "platform"
return V.True;
return V.Undef;
}))).P(KG.k_has, R.Ctor(R.Fn("has", 2, (V th5023, V t_1164, V p_1165) => {
#line 437 "platform"
return R.CallM(el_1155, KG.k_hasAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1165)));
return V.Undef;
}))).P(KG.k_ownKeys, R.Ctor(R.Fn("ownKeys", 0, (V th5024) => {
#line 437 "platform"
return R.CallM(R.CallM(R.CallM(el_1155, KG.k_getAttributeNames), KG.k_filter, ((V)R.Fn("", 1, (V _ath5026, V n_1166) => {
return R.CallM(n_1166, KG.k_startsWith, ((V)"data-"));
}))), KG.k_map, ((V)R.Fn("", 1, (V _ath5025, V n_1167) => {
return R.Call(__kebabToCamel_105, V.Undef, R.CallM(n_1167, KG.k_slice, ((V)5)));
})));
return V.Undef;
}))).P(KG.k_getOwnPropertyDescriptor, R.Ctor(R.Fn("getOwnPropertyDescriptor", 2, (V th5027, V t_1168, V p_1169) => {
V v_1170 = default;
#line 437 "platform"
v_1170 = R.CallM(el_1155, KG.k_getAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1169)));
#line 437 "platform"
return ((v_1170).IsNull ? V.Undef : ((V)JsObject.New().P(KG.k_value, v_1170).P(KG.k_enumerable, V.True).P(KG.k_configurable, V.True).P(KG.k_writable, V.True)));
return V.Undef;
}))))));
}
#line 437 "platform"
return R.Get(th5019, KG.k__ds);
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_hidden, R.Fn("get hidden", 0, (V th5028) => {
#line 438 "platform"
return R.CallM(th5028, KG.k_hasAttribute, ((V)"hidden"));
return V.Undef;
}));
R.Setter(_cls4988, false, KG.k_hidden, R.Fn("set hidden", 1, (V th5029, V v_1171) => {
#line 438 "platform"
R.CallM(th5029, KG.k_toggleAttribute, ((V)"hidden"), V.Bool(!!R.T(v_1171)));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_title, R.Fn("get title", 0, (V th5030) => {
V _t5031 = default;
#line 439 "platform"
return (R.T(_t5031 = R.CallM(th5030, KG.k_getAttribute, ((V)"title"))) ? _t5031 : ((V)""));
return V.Undef;
}));
R.Setter(_cls4988, false, KG.k_title, R.Fn("set title", 1, (V th5032, V v_1172) => {
#line 439 "platform"
R.CallM(th5032, KG.k_setAttribute, ((V)"title"), v_1172);
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_tabIndex, R.Fn("get tabIndex", 0, (V th5033) => {
V v_1173 = default;
#line 440 "platform"
v_1173 = R.CallM(th5033, KG.k_getAttribute, ((V)"tabindex"));
#line 440 "platform"
return ((v_1173).IsNull ? (R.T(R.CallM(((V)R.Re("^(button|input|select|textarea|a)$", "")), KG.k_test, R.Get(th5033, KG.k__tag))) ? ((V)0) : ((V)(-1))) : R.Pos(v_1173));
return V.Undef;
}));
R.Setter(_cls4988, false, KG.k_tabIndex, R.Fn("set tabIndex", 1, (V th5034, V v_1174) => {
#line 440 "platform"
R.CallM(th5034, KG.k_setAttribute, ((V)"tabindex"), v_1174);
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_innerHTML, R.Fn("get innerHTML", 0, (V th5035) => {
#line 441 "platform"
return R.CallM(R.CallM(R.Get(th5035, KG.k_childNodes), KG.k_map, __serialize_130), KG.k_join, ((V)""));
return V.Undef;
}));
R.Setter(_cls4988, false, KG.k_innerHTML, R.Fn("set innerHTML", 1, (V th5036, V h_1175) => {
V _t5038 = default;
V frag_1176 = default;
#line 442 "platform"
{
foreach (V _it5037 in R.Iter(R.Get(th5036, KG.k_childNodes)))
{
V c_1177 = default;
c_1177 = _it5037;
{
#line 442 "platform"
R.Set(c_1177, KG.k_parentNode, V.Null);
#line 442 "platform"
if (R.T(R.Get(c_1177, KG.k__removed))) {
R.CallM(c_1177, KG.k__removed);
}
}
}
}
#line 442 "platform"
R.Set(th5036, KG.k_childNodes, ((V)R.Arr()));
#line 442 "platform"
frag_1176 = R.Call(__parseHTML_126, V.Undef, R.Call(GL.c_String.Get(), V.Undef, ((h_1175).IsNullish ? ((V)"") : h_1175)), (R.T(_t5038 = V.Bool(R.SEq(R.Get(th5036, KG.k__ns), ((V)"svg")))) ? _t5038 : V.Bool(R.SEq(R.Get(th5036, KG.k__tag), ((V)"svg")))));
#line 442 "platform"
{
foreach (V _it5039 in R.Iter(frag_1176))
{
V k_1178 = default;
k_1178 = _it5039;
{
#line 442 "platform"
R.Set(k_1178, KG.k_parentNode, th5036);
#line 442 "platform"
R.CallM(R.Get(th5036, KG.k_childNodes), KG.k_push, k_1178);
#line 442 "platform"
if (R.T(R.Get(k_1178, KG.k__inserted))) {
R.CallM(k_1178, KG.k__inserted);
}
}
}
}
#line 442 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_outerHTML, R.Fn("get outerHTML", 0, (V th5040) => {
#line 443 "platform"
return R.Call(__serialize_130, V.Undef, th5040);
return V.Undef;
}));
R.Setter(_cls4988, false, KG.k_outerHTML, R.Fn("set outerHTML", 1, (V th5041, V h_1179) => {
V p_1180 = default;
V frag_1181 = default;
V ref_1182 = default;
#line 444 "platform"
p_1180 = R.Get(th5041, KG.k_parentNode);
#line 444 "platform"
if (!R.T(p_1180))
{
#line 444 "platform"
return V.Undef;
}
#line 444 "platform"
frag_1181 = R.Call(__parseHTML_126, V.Undef, R.Call(GL.c_String.Get(), V.Undef, h_1179), V.Bool(R.SEq(R.Get(th5041, KG.k__ns), ((V)"svg"))));
#line 444 "platform"
ref_1182 = R.Get(th5041, KG.k_nextSibling);
#line 444 "platform"
R.CallM(p_1180, KG.k_removeChild, th5041);
#line 444 "platform"
{
foreach (V _it5042 in R.Iter(frag_1181))
{
V k_1183 = default;
k_1183 = _it5042;
{
#line 444 "platform"
R.CallM(p_1180, KG.k_insertBefore, k_1183, ref_1182);
}
}
}
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_insertAdjacentHTML, R.Fn("insertAdjacentHTML", 2, (V th5043, V pos_1184, V h_1185) => {
V nodes_1186 = default;
#line 445 "platform"
nodes_1186 = R.Call(__parseHTML_126, V.Undef, R.Call(GL.c_String.Get(), V.Undef, h_1185), V.Bool(R.SEq(R.Get(th5043, KG.k__ns), ((V)"svg"))));
#line 445 "platform"
R.CallM(th5043, KG.k__insAdj, pos_1184, nodes_1186);
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_insertAdjacentElement, R.Fn("insertAdjacentElement", 2, (V th5044, V pos_1187, V el_1188) => {
#line 446 "platform"
R.CallM(th5044, KG.k__insAdj, pos_1187, ((V)R.Arr(el_1188)));
#line 446 "platform"
return el_1188;
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_insertAdjacentText, R.Fn("insertAdjacentText", 2, (V th5045, V pos_1189, V t_1190) => {
#line 447 "platform"
R.CallM(th5045, KG.k__insAdj, pos_1189, ((V)R.Arr(R.New(Text_100, t_1190))));
return V.Undef;
}));
R.Method(_cls4988, false, KG.k__insAdj, R.Fn("_insAdj", 2, (V th5046, V pos_1191, V nodes_1192) => {
#line 448 "platform"
pos_1191 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, pos_1191), KG.k_toLowerCase);
#line 448 "platform"
if (R.SEq(pos_1191, ((V)"beforebegin")))
{
#line 448 "platform"
{
foreach (V _it5047 in R.Iter(nodes_1192))
{
V n_1193 = default;
n_1193 = _it5047;
{
#line 448 "platform"
if (R.T(R.Get(th5046, KG.k_parentNode))) {
R.CallM(R.Get(th5046, KG.k_parentNode), KG.k_insertBefore, n_1193, th5046);
}
}
}
}
}
else
{
#line 448 "platform"
if (R.SEq(pos_1191, ((V)"afterend")))
{
V ref_1194 = default;
#line 448 "platform"
ref_1194 = R.Get(th5046, KG.k_nextSibling);
#line 448 "platform"
{
foreach (V _it5048 in R.Iter(nodes_1192))
{
V n_1195 = default;
n_1195 = _it5048;
{
#line 448 "platform"
if (R.T(R.Get(th5046, KG.k_parentNode))) {
R.CallM(R.Get(th5046, KG.k_parentNode), KG.k_insertBefore, n_1195, ref_1194);
}
}
}
}
}
else
{
#line 448 "platform"
if (R.SEq(pos_1191, ((V)"afterbegin")))
{
V f_1196 = default;
#line 448 "platform"
f_1196 = R.Get(th5046, KG.k_firstChild);
#line 448 "platform"
{
foreach (V _it5049 in R.Iter(nodes_1192))
{
V n_1197 = default;
n_1197 = _it5049;
{
#line 448 "platform"
R.CallM(th5046, KG.k_insertBefore, n_1197, f_1196);
}
}
}
}
else
{
#line 448 "platform"
{
foreach (V _it5050 in R.Iter(nodes_1192))
{
V n_1198 = default;
n_1198 = _it5050;
{
#line 448 "platform"
R.CallM(th5046, KG.k_appendChild, n_1198);
}
}
}
}
}
}
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_innerText, R.Fn("get innerText", 0, (V th5051) => {
#line 449 "platform"
return R.Get(th5051, KG.k_textContent);
return V.Undef;
}));
R.Setter(_cls4988, false, KG.k_innerText, R.Fn("set innerText", 1, (V th5052, V v_1199) => {
V parts_1200 = default;
#line 449 "platform"
v_1199 = ((v_1199).IsNullish ? ((V)"") : R.Call(GL.c_String.Get(), V.Undef, v_1199));
#line 449 "platform"
R.Set(th5052, KG.k_textContent, ((V)""));
#line 449 "platform"
parts_1200 = R.CallM(v_1199, KG.k_split, ((V)"\n"));
#line 449 "platform"
R.CallM(parts_1200, KG.k_forEach, ((V)R.Fn("", 2, (V _ath5053, V p_1201, V i_1202) => {
#line 449 "platform"
if (R.T(i_1202))
{
#line 449 "platform"
R.CallM(th5052, KG.k_appendChild, R.CallM(document_384, KG.k_createElement, ((V)"br")));
}
#line 449 "platform"
if (R.T(p_1201))
{
#line 449 "platform"
R.CallM(th5052, KG.k_appendChild, R.New(Text_100, p_1201));
}
return V.Undef;
})));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_outerText, R.Fn("get outerText", 0, (V th5054) => {
#line 450 "platform"
return R.Get(th5054, KG.k_innerText);
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_matches, R.Fn("matches", 1, (V th5055, V s_1203) => {
#line 451 "platform"
return R.Call(__selMatch_138, V.Undef, R.Call(__selCompile_132, V.Undef, s_1203), th5055, V.Null);
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_closest, R.Fn("closest", 1, (V th5056, V s_1204) => {
V sel_1205 = default;
V n_1206 = default;
#line 452 "platform"
sel_1205 = R.Call(__selCompile_132, V.Undef, s_1204);
#line 452 "platform"
n_1206 = th5056;
#line 452 "platform"
while ((R.T(n_1206) && R.SEq(R.Get(n_1206, KG.k_nodeType), ((V)1))))
{
#line 452 "platform"
if (R.T(R.Call(__selMatch_138, V.Undef, sel_1205, n_1206, V.Null)))
{
#line 452 "platform"
return n_1206;
}
#line 452 "platform"
n_1206 = R.Get(n_1206, KG.k_parentNode);
}
#line 452 "platform"
return V.Null;
return V.Undef;
}));
R.Method(_cls4988, false, KG.k__clone, R.Fn("_clone", 0, (V th5057) => {
V _t5060 = default, _t5061 = default;
V c_1207 = default;
#line 453 "platform"
c_1207 = R.CallM(document_384, KG.k_createElementNS, (R.SEq(R.Get(th5057, KG.k__ns), ((V)"svg")) ? ((V)"http://www.w3.org/2000/svg") : V.Null), R.Get(th5057, KG.k__tag));
#line 453 "platform"
{
foreach (V _it5058 in R.Iter(R.Get(th5057, KG.k__attrs)))
{
V k_1208 = default;
V v_1209 = default;
var _a5059 = R.ToArr(_it5058);
_t5060 = _a5059.At(0);
k_1208 = _t5060;
_t5061 = _a5059.At(1);
v_1209 = _t5061;
{
#line 453 "platform"
R.CallM(R.Get(c_1207, KG.k__attrs), KG.k_set, k_1208, v_1209);
}
}
}
#line 453 "platform"
if (R.T(R.Get(th5057, KG.k__st)))
{
#line 453 "platform"
R.CallM(c_1207, KG.k_setAttribute, ((V)"style"), R.Get(R.Get(th5057, KG.k__st), KG.k_cssText));
}
#line 453 "platform"
if (R.In(((V)"_value"), th5057))
{
#line 453 "platform"
R.Set(c_1207, KG.k__value, R.Get(th5057, KG.k__value));
}
#line 453 "platform"
if (R.SEq(R.Get(th5057, KG.k__tag), ((V)"canvas")))
{
#line 453 "platform"
R.Set(c_1207, KG.k_width, R.Get(th5057, KG.k_width));
#line 453 "platform"
R.Set(c_1207, KG.k_height, R.Get(th5057, KG.k_height));
}
#line 453 "platform"
return c_1207;
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_getBoundingClientRect, R.Fn("getBoundingClientRect", 0, (V th5062) => {
V b_1210 = default;
V r_1211 = default;
#line 454 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 454 "platform"
b_1210 = R.Get(th5062, KG.k__box);
#line 454 "platform"
if ((!R.T(b_1210) || !R.T(R.Get(th5062, KG.k_isConnected))))
{
#line 454 "platform"
return R.New(DOMRect_110, ((V)0), ((V)0), ((V)0), ((V)0));
}
#line 454 "platform"
r_1211 = R.Call(__visualRect_314, V.Undef, th5062);
#line 454 "platform"
return R.New(DOMRect_110, R.GetI(r_1211, ((V)0)), R.GetI(r_1211, ((V)1)), R.GetI(r_1211, ((V)2)), R.GetI(r_1211, ((V)3)));
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_getClientRects, R.Fn("getClientRects", 0, (V th5063) => {
V r_1212 = default;
#line 455 "platform"
r_1212 = R.CallM(th5063, KG.k_getBoundingClientRect);
#line 455 "platform"
return ((R.T(R.Get(r_1212, KG.k_width)) || R.T(R.Get(r_1212, KG.k_height))) ? ((V)R.Arr(r_1212)) : ((V)R.Arr()));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_offsetWidth, R.Fn("get offsetWidth", 0, (V th5064) => {
#line 456 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 456 "platform"
return (R.T(R.Get(th5064, KG.k__box)) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.Get(R.Get(th5064, KG.k__box), KG.k_bw)) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_offsetHeight, R.Fn("get offsetHeight", 0, (V th5065) => {
#line 456 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 456 "platform"
return (R.T(R.Get(th5065, KG.k__box)) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.Get(R.Get(th5065, KG.k__box), KG.k_bh)) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_offsetLeft, R.Fn("get offsetLeft", 0, (V th5066) => {
V b_1213 = default;
V p_1214 = default;
#line 457 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 457 "platform"
b_1213 = R.Get(th5066, KG.k__box);
#line 457 "platform"
if (!R.T(b_1213))
{
#line 457 "platform"
return ((V)0);
}
#line 457 "platform"
p_1214 = R.Get(th5066, KG.k_offsetParent);
#line 457 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_round, R.Sub(R.Get(b_1213, KG.k_bx), ((R.T(p_1214) && R.T(R.Get(p_1214, KG.k__box))) ? R.Add(R.Get(R.Get(p_1214, KG.k__box), KG.k_bx), R.Get(R.Get(p_1214, KG.k__box), KG.k_blw)) : ((V)0))));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_offsetTop, R.Fn("get offsetTop", 0, (V th5067) => {
V b_1215 = default;
V p_1216 = default;
#line 458 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 458 "platform"
b_1215 = R.Get(th5067, KG.k__box);
#line 458 "platform"
if (!R.T(b_1215))
{
#line 458 "platform"
return ((V)0);
}
#line 458 "platform"
p_1216 = R.Get(th5067, KG.k_offsetParent);
#line 458 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_round, R.Sub(R.Get(b_1215, KG.k_by), ((R.T(p_1216) && R.T(R.Get(p_1216, KG.k__box))) ? R.Add(R.Get(R.Get(p_1216, KG.k__box), KG.k_by), R.Get(R.Get(p_1216, KG.k__box), KG.k_btw)) : ((V)0))));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_offsetParent, R.Fn("get offsetParent", 0, (V th5068) => {
V n_1217 = default;
#line 459 "platform"
n_1217 = R.Get(th5068, KG.k_parentNode);
#line 459 "platform"
while ((R.T(n_1217) && R.SEq(R.Get(n_1217, KG.k_nodeType), ((V)1))))
{
V cs_1218 = default;
#line 459 "platform"
cs_1218 = R.Get(n_1217, KG.k__cs);
#line 459 "platform"
if ((R.SEq(n_1217, R.Get(document_384, KG.k_body)) || (R.T(cs_1218) && R.SNe(R.Get(cs_1218, KG.k_position), ((V)"static")))))
{
#line 459 "platform"
return n_1217;
}
#line 459 "platform"
n_1217 = R.Get(n_1217, KG.k_parentNode);
}
#line 459 "platform"
return R.Get(document_384, KG.k_body);
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_clientWidth, R.Fn("get clientWidth", 0, (V th5069) => {
V b_1219 = default;
#line 460 "platform"
if (R.SEq(th5069, R.Get(document_384, KG.k_documentElement)))
{
#line 460 "platform"
return R.Get(window_2, KG.k_innerWidth);
}
#line 460 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 460 "platform"
b_1219 = R.Get(th5069, KG.k__box);
#line 460 "platform"
return (R.T(b_1219) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.Get(b_1219, KG.k_pw)) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_clientHeight, R.Fn("get clientHeight", 0, (V th5070) => {
V b_1220 = default;
#line 461 "platform"
if (R.SEq(th5070, R.Get(document_384, KG.k_documentElement)))
{
#line 461 "platform"
return R.Get(window_2, KG.k_innerHeight);
}
#line 461 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 461 "platform"
b_1220 = R.Get(th5070, KG.k__box);
#line 461 "platform"
return (R.T(b_1220) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.Get(b_1220, KG.k_ph)) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_clientLeft, R.Fn("get clientLeft", 0, (V th5071) => {
#line 462 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 462 "platform"
return (R.T(R.Get(th5071, KG.k__box)) ? R.Get(R.Get(th5071, KG.k__box), KG.k_blw) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_clientTop, R.Fn("get clientTop", 0, (V th5072) => {
#line 462 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 462 "platform"
return (R.T(R.Get(th5072, KG.k__box)) ? R.Get(R.Get(th5072, KG.k__box), KG.k_btw) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_scrollWidth, R.Fn("get scrollWidth", 0, (V th5073) => {
V _t5074 = default;
V b_1221 = default;
#line 463 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 463 "platform"
b_1221 = R.Get(th5073, KG.k__box);
#line 463 "platform"
return (R.T(b_1221) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(b_1221, KG.k_pw), (R.T(_t5074 = R.Get(b_1221, KG.k_cw)) ? _t5074 : ((V)0)))) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_scrollHeight, R.Fn("get scrollHeight", 0, (V th5075) => {
V _t5076 = default;
V b_1222 = default;
#line 464 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 464 "platform"
b_1222 = R.Get(th5075, KG.k__box);
#line 464 "platform"
return (R.T(b_1222) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(b_1222, KG.k_ph), (R.T(_t5076 = R.Get(b_1222, KG.k_ch)) ? _t5076 : ((V)0)))) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_scrollTop, R.Fn("get scrollTop", 0, (V th5077) => {
#line 465 "platform"
return R.Get(th5077, KG.k_scrollTop_);
return V.Undef;
}));
R.Setter(_cls4988, false, KG.k_scrollTop, R.Fn("set scrollTop", 1, (V th5078, V v_1223) => {
V _t5079 = default, _t5080 = default;
V b_1224 = default;
V max_1225 = default;
#line 465 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 465 "platform"
b_1224 = R.Get(th5078, KG.k__box);
#line 465 "platform"
max_1225 = (R.T(b_1224) ? R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub((R.T(_t5079 = R.Get(b_1224, KG.k_ch)) ? _t5079 : ((V)0)), R.Get(b_1224, KG.k_ph))) : ((V)0));
#line 465 "platform"
v_1223 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, max_1225, (R.T(_t5080 = R.Pos(v_1223)) ? _t5080 : ((V)0))));
#line 465 "platform"
if (R.SNe(v_1223, R.Get(th5078, KG.k_scrollTop_)))
{
#line 465 "platform"
R.Set(th5078, KG.k_scrollTop_, v_1223);
#line 465 "platform"
R.Call(__touchPaint_262, V.Undef);
#line 465 "platform"
R.CallM(th5078, KG.k__fire2, R.New(Event_78, ((V)"scroll")));
}
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_scrollLeft, R.Fn("get scrollLeft", 0, (V th5081) => {
#line 466 "platform"
return R.Get(th5081, KG.k_scrollLeft_);
return V.Undef;
}));
R.Setter(_cls4988, false, KG.k_scrollLeft, R.Fn("set scrollLeft", 1, (V th5082, V v_1226) => {
V _t5083 = default, _t5084 = default;
V b_1227 = default;
V max_1228 = default;
#line 466 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 466 "platform"
b_1227 = R.Get(th5082, KG.k__box);
#line 466 "platform"
max_1228 = (R.T(b_1227) ? R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub((R.T(_t5083 = R.Get(b_1227, KG.k_cw)) ? _t5083 : ((V)0)), R.Get(b_1227, KG.k_pw))) : ((V)0));
#line 466 "platform"
v_1226 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, max_1228, (R.T(_t5084 = R.Pos(v_1226)) ? _t5084 : ((V)0))));
#line 466 "platform"
if (R.SNe(v_1226, R.Get(th5082, KG.k_scrollLeft_)))
{
#line 466 "platform"
R.Set(th5082, KG.k_scrollLeft_, v_1226);
#line 466 "platform"
R.Call(__touchPaint_262, V.Undef);
#line 466 "platform"
R.CallM(th5082, KG.k__fire2, R.New(Event_78, ((V)"scroll")));
}
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_scrollTo, R.Fn("scrollTo", 2, (V th5085, V x_1229, V y_1230) => {
#line 467 "platform"
if ((R.SEq(((V)R.TypeOf(x_1229)), ((V)"object")) && R.T(x_1229)))
{
#line 467 "platform"
if (!(R.Get(x_1229, KG.k_left)).IsUndef)
{
#line 467 "platform"
R.Set(th5085, KG.k_scrollLeft, R.Get(x_1229, KG.k_left));
}
#line 467 "platform"
if (!(R.Get(x_1229, KG.k_top)).IsUndef)
{
#line 467 "platform"
R.Set(th5085, KG.k_scrollTop, R.Get(x_1229, KG.k_top));
}
}
else
{
#line 467 "platform"
R.Set(th5085, KG.k_scrollLeft, x_1229);
#line 467 "platform"
R.Set(th5085, KG.k_scrollTop, y_1230);
}
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_scrollBy, R.Fn("scrollBy", 2, (V th5086, V x_1231, V y_1232) => {
V _t5087 = default, _t5088 = default, _t5089 = default, _t5090 = default;
#line 468 "platform"
if ((R.SEq(((V)R.TypeOf(x_1231)), ((V)"object")) && R.T(x_1231)))
{
#line 468 "platform"
R.CallM(th5086, KG.k_scrollTo, ((V)JsObject.New().P(KG.k_left, R.Add(R.Get(th5086, KG.k_scrollLeft), (R.T(_t5087 = R.Get(x_1231, KG.k_left)) ? _t5087 : ((V)0)))).P(KG.k_top, R.Add(R.Get(th5086, KG.k_scrollTop), (R.T(_t5088 = R.Get(x_1231, KG.k_top)) ? _t5088 : ((V)0))))));
}
else
{
#line 468 "platform"
R.CallM(th5086, KG.k_scrollTo, R.Add(R.Get(th5086, KG.k_scrollLeft), (R.T(_t5089 = x_1231) ? _t5089 : ((V)0))), R.Add(R.Get(th5086, KG.k_scrollTop), (R.T(_t5090 = y_1232) ? _t5090 : ((V)0))));
}
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_scrollIntoView, R.Fn("scrollIntoView", 0, (V th5091) => {
V p_1233 = default;
V b_1234 = default;
#line 469 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 469 "platform"
p_1233 = R.Get(th5091, KG.k_parentNode);
#line 469 "platform"
b_1234 = R.Get(th5091, KG.k__box);
#line 469 "platform"
if (!R.T(b_1234))
{
#line 469 "platform"
return V.Undef;
}
#line 469 "platform"
while ((R.T(p_1233) && R.SEq(R.Get(p_1233, KG.k_nodeType), ((V)1))))
{
V pb_1235 = default;
V cs_1236 = default;
#line 469 "platform"
pb_1235 = R.Get(p_1233, KG.k__box);
cs_1236 = R.Get(p_1233, KG.k__cs);
#line 469 "platform"
if (((R.T(pb_1235) && R.T(cs_1236)) && (R.SEq(R.Get(cs_1236, KG.k_overflowY), ((V)"auto")) || R.SEq(R.Get(cs_1236, KG.k_overflowY), ((V)"scroll")))))
{
V top_1237 = default;
#line 469 "platform"
top_1237 = R.Add(R.Sub(R.Sub(R.Get(b_1234, KG.k_by), R.Get(pb_1235, KG.k_by)), R.Get(pb_1235, KG.k_btw)), R.Get(p_1233, KG.k_scrollTop_));
#line 469 "platform"
if (R.Lt(top_1237, R.Get(p_1233, KG.k_scrollTop_)))
{
#line 469 "platform"
R.Set(p_1233, KG.k_scrollTop, top_1237);
}
else
{
#line 469 "platform"
if (R.Gt(R.Add(top_1237, R.Get(b_1234, KG.k_bh)), R.Add(R.Get(p_1233, KG.k_scrollTop_), R.Get(pb_1235, KG.k_ph))))
{
#line 469 "platform"
R.Set(p_1233, KG.k_scrollTop, R.Sub(R.Add(top_1237, R.Get(b_1234, KG.k_bh)), R.Get(pb_1235, KG.k_ph)));
}
}
}
#line 469 "platform"
p_1233 = R.Get(p_1233, KG.k_parentNode);
}
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_focus, R.Fn("focus", 0, (V th5092) => {
#line 470 "platform"
R.Call(__setFocus_140, V.Undef, th5092);
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_blur, R.Fn("blur", 0, (V th5093) => {
#line 470 "platform"
if (R.SEq(R.Get(document_384, KG.k_activeElement), th5093))
{
#line 470 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_click, R.Fn("click", 0, (V th5094) => {
V ev_1238 = default;
#line 471 "platform"
if (R.T(R.Get(th5094, KG.k_disabled)))
{
#line 471 "platform"
return V.Undef;
}
#line 471 "platform"
ev_1238 = R.New(MouseEvent_80, ((V)"click"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True)));
#line 471 "platform"
R.Set(ev_1238, KG.k_pointerType, ((V)""));
#line 471 "platform"
R.CallM(th5094, KG.k_dispatchEvent, ev_1238);
#line 471 "platform"
if (!R.T(R.Get(ev_1238, KG.k_defaultPrevented)))
{
#line 471 "platform"
if (R.T(R.Get(th5094, KG.k__activate))) {
R.CallM(th5094, KG.k__activate);
}
}
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_setPointerCapture, R.Fn("setPointerCapture", 1, (V th5095, V id_1239) => {
#line 472 "platform"
R.CallM(__pointerCapture_141, KG.k_set, id_1239, th5095);
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_releasePointerCapture, R.Fn("releasePointerCapture", 1, (V th5096, V id_1240) => {
#line 472 "platform"
if (R.SEq(R.CallM(__pointerCapture_141, KG.k_get, id_1240), th5096))
{
#line 472 "platform"
R.CallM(__pointerCapture_141, KG.k_delete, id_1240);
#line 472 "platform"
R.CallM(th5096, KG.k__fire2, R.New(PointerEvent_81, ((V)"lostpointercapture"), ((V)JsObject.New().P(KG.k_pointerId, id_1240))));
}
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_hasPointerCapture, R.Fn("hasPointerCapture", 1, (V th5097, V id_1241) => {
#line 472 "platform"
return V.Bool(R.SEq(R.CallM(__pointerCapture_141, KG.k_get, id_1241), th5097));
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_animate, R.Fn("animate", 0, (V th5098) => {
#line 473 "platform"
return ((V)JsObject.New().P(KG.k_finished, R.CallM(GL.c_Promise.Get(), KG.k_resolve)).P(KG.k_cancel, R.Ctor(R.Fn("cancel", 0, (V th5099) => {
return V.Undef;
}))).P(KG.k_play, R.Ctor(R.Fn("play", 0, (V th5100) => {
return V.Undef;
}))).P(KG.k_pause, R.Ctor(R.Fn("pause", 0, (V th5101) => {
return V.Undef;
}))).P(KG.k_onfinish, V.Null));
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_getAnimations, R.Fn("getAnimations", 0, (V th5102) => {
#line 474 "platform"
return ((V)R.Arr());
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_requestFullscreen, R.Fn("requestFullscreen", 0, (V th5103) => {
#line 475 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_webkitRequestFullscreen, R.Fn("webkitRequestFullscreen", 0, (V th5104) => {
#line 475 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Getter(_cls4988, false, KG.k_isContentEditable, R.Fn("get isContentEditable", 0, (V th5105) => {
#line 476 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4988, false, KG.k_attachShadow, R.Fn("attachShadow", 0, (V th5106) => {
#line 477 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"NotSupportedError"), ((V)"NotSupportedError")));
return V.Undef;
}));
Element_109 = _cls4988;
}
#line 479 "platform"
{
V _par5107 = V.Undef;
JsFunction _cls5107 = R.Class(R.Fn("DOMRect", 4, (V th5108, V[] args5108) => {
V x_1242 = default;
V y_1243 = default;
V w_1244 = default;
V h_1245 = default;
x_1242 = R.Arg(args5108, 0);
y_1243 = R.Arg(args5108, 1);
w_1244 = R.Arg(args5108, 2);
h_1245 = R.Arg(args5108, 3);
#line 479 "platform"
R.Set(th5108, KG.k_x, x_1242);
#line 479 "platform"
R.Set(th5108, KG.k_y, y_1243);
#line 479 "platform"
R.Set(th5108, KG.k_width, w_1244);
#line 479 "platform"
R.Set(th5108, KG.k_height, h_1245);
#line 479 "platform"
R.Set(th5108, KG.k_left, (R.Lt(w_1244, ((V)0)) ? R.Add(x_1242, w_1244) : x_1242));
#line 479 "platform"
R.Set(th5108, KG.k_top, (R.Lt(h_1245, ((V)0)) ? R.Add(y_1243, h_1245) : y_1243));
#line 479 "platform"
R.Set(th5108, KG.k_right, (R.Lt(w_1244, ((V)0)) ? x_1242 : R.Add(x_1242, w_1244)));
#line 479 "platform"
R.Set(th5108, KG.k_bottom, (R.Lt(h_1245, ((V)0)) ? y_1243 : R.Add(y_1243, h_1245)));
return V.Undef;
}), _par5107);
R.Method(_cls5107, false, KG.k_toJSON, R.Fn("toJSON", 0, (V th5109) => {
#line 479 "platform"
return ((V)JsObject.New().P(KG.k_x, R.Get(th5109, KG.k_x)).P(KG.k_y, R.Get(th5109, KG.k_y)).P(KG.k_width, R.Get(th5109, KG.k_width)).P(KG.k_height, R.Get(th5109, KG.k_height)).P(KG.k_top, R.Get(th5109, KG.k_top)).P(KG.k_left, R.Get(th5109, KG.k_left)).P(KG.k_right, R.Get(th5109, KG.k_right)).P(KG.k_bottom, R.Get(th5109, KG.k_bottom)));
return V.Undef;
}));
DOMRect_110 = _cls5107;
}
#line 480 "platform"
{
V _par5110 = Element_109;
JsFunction _cls5110 = R.Class(R.Fn("HTMLElement", 0, (V th5110, V[] a5110) => { R.SuperCall(_par5110, th5110, a5110); return V.Undef; }), _par5110);
HTMLElement_111 = _cls5110;
}
#line 481 "platform"
{
V _par5111 = HTMLElement_111;
JsFunction _cls5111 = R.Class(R.Fn("HTMLCanvasElement", 0, (V th5112, V[] args5112) => {
#line 482 "platform"
R.SuperCall(_par5111, th5112, ((V)"canvas"));
#line 482 "platform"
R.Call(__canvasInit_73, V.Undef, th5112);
return V.Undef;
}), _par5111);
R.Getter(_cls5111, false, KG.k_width, R.Fn("get width", 0, (V th5113) => {
#line 483 "platform"
return R.Get(th5113, KG.k__w);
return V.Undef;
}));
R.Setter(_cls5111, false, KG.k_width, R.Fn("set width", 1, (V th5114, V v_1246) => {
#line 483 "platform"
v_1246 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.BitOr(R.Pos(v_1246), ((V)0)));
#line 483 "platform"
R.Set(th5114, KG.k__w, v_1246);
#line 483 "platform"
R.CallM(R.Get(th5114, KG.k__attrs), KG.k_set, ((V)"width"), R.Call(GL.c_String.Get(), V.Undef, v_1246));
#line 483 "platform"
R.CallM(th5114, KG.k__resize);
#line 483 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls5111, false, KG.k_height, R.Fn("get height", 0, (V th5115) => {
#line 484 "platform"
return R.Get(th5115, KG.k__h);
return V.Undef;
}));
R.Setter(_cls5111, false, KG.k_height, R.Fn("set height", 1, (V th5116, V v_1247) => {
#line 484 "platform"
v_1247 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.BitOr(R.Pos(v_1247), ((V)0)));
#line 484 "platform"
R.Set(th5116, KG.k__h, v_1247);
#line 484 "platform"
R.CallM(R.Get(th5116, KG.k__attrs), KG.k_set, ((V)"height"), R.Call(GL.c_String.Get(), V.Undef, v_1247));
#line 484 "platform"
R.CallM(th5116, KG.k__resize);
#line 484 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Method(_cls5111, false, KG.k__attrChanged, R.Fn("_attrChanged", 1, (V th5117, V n_1248) => {
#line 485 "platform"
if ((R.SEq(n_1248, ((V)"width")) || R.SEq(n_1248, ((V)"height"))))
{
V v_1249 = default;
V d_1250 = default;
V x_1251 = default;
#line 485 "platform"
v_1249 = R.CallM(th5117, KG.k_getAttribute, n_1248);
#line 485 "platform"
d_1250 = (R.SEq(n_1248, ((V)"width")) ? ((V)300) : ((V)150));
#line 485 "platform"
x_1251 = ((v_1249).IsNull ? d_1250 : (R.T(R.CallM(((V)R.Re("^\\d+$", "")), KG.k_test, R.CallM(v_1249, KG.k_trim))) ? R.Pos(R.CallM(v_1249, KG.k_trim)) : d_1250));
#line 485 "platform"
if (R.SEq(n_1248, ((V)"width")))
{
#line 485 "platform"
R.Set(th5117, KG.k__w, x_1251);
}
else
{
#line 485 "platform"
R.Set(th5117, KG.k__h, x_1251);
}
#line 485 "platform"
R.CallM(th5117, KG.k__resize);
}
return V.Undef;
}));
R.Method(_cls5111, false, KG.k__resize, R.Fn("_resize", 0, (V th5118) => {
#line 486 "platform"
R.Call(__grow_47, V.Undef, ((V)4));
#line 486 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_RESIZE));
#line 486 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th5118, KG.k__cid));
#line 486 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th5118, KG.k__w));
#line 486 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th5118, KG.k__h));
#line 486 "platform"
__curSel_46 = R.Get(th5118, KG.k__cid);
#line 486 "platform"
if (R.T(R.Get(th5118, KG.k__ctx)))
{
#line 486 "platform"
R.CallM(R.Get(th5118, KG.k__ctx), KG.k__reset);
}
#line 486 "platform"
R.Set(th5118, KG.k__touched, V.True);
return V.Undef;
}));
R.Method(_cls5111, false, KG.k_getContext, R.Fn("getContext", 2, (V th5119, V t_1252, V o_1253) => {
#line 487 "platform"
if (R.SNe(t_1252, ((V)"2d")))
{
#line 487 "platform"
return V.Null;
}
#line 487 "platform"
if (!R.T(R.Get(th5119, KG.k__ctx)))
{
#line 487 "platform"
R.Set(th5119, KG.k__ctx, R.New(CanvasRenderingContext2D_69, th5119));
#line 487 "platform"
if ((R.T(o_1253) && R.SEq(R.Get(o_1253, KG.k_alpha), V.False)))
{
#line 487 "platform"
R.Set(th5119, KG.k__alpha, V.False);
#line 487 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 487 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_DIRECT));
#line 487 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th5119, KG.k__cid));
}
}
#line 487 "platform"
return R.Get(th5119, KG.k__ctx);
return V.Undef;
}));
R.Method(_cls5111, false, KG.k_toDataURL, R.Fn("toDataURL", 0, (V th5120) => {
#line 488 "platform"
R.Call(__flushCanvas_50, V.Undef);
#line 488 "platform"
return R.CallM(__H_1, KG.k_toDataURL, R.Get(th5120, KG.k__cid));
return V.Undef;
}));
R.Method(_cls5111, false, KG.k_toBlob, R.Fn("toBlob", 1, (V th5121, V cb_1254) => {
V u_1255 = default;
#line 489 "platform"
u_1255 = R.CallM(th5121, KG.k_toDataURL);
#line 489 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5122) => {
return R.Call(cb_1254, V.Undef, R.New(Blob_24, ((V)R.Arr(u_1255)), ((V)JsObject.New().P(KG.k_type, ((V)"image/png")))));
})), ((V)0));
return V.Undef;
}));
R.Method(_cls5111, false, KG.k_transferControlToOffscreen, R.Fn("transferControlToOffscreen", 0, (V th5123) => {
#line 490 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"NotSupportedError"), ((V)"NotSupportedError")));
return V.Undef;
}));
HTMLCanvasElement_112 = _cls5111;
}
#line 492 "platform"
{
V _par5124 = HTMLElement_111;
JsFunction _cls5124 = R.Class(R.Fn("HTMLInputElement", 0, (V th5125, V[] args5125) => {
#line 493 "platform"
R.SuperCall(_par5124, th5125, ((V)"input"));
#line 493 "platform"
R.Set(th5125, KG.k__value, V.Null);
#line 493 "platform"
R.Set(th5125, KG.k__checked, V.Null);
return V.Undef;
}), _par5124);
R.Getter(_cls5124, false, KG.k_type, R.Fn("get type", 0, (V th5126) => {
V _t5127 = default;
#line 494 "platform"
return R.CallM((R.T(_t5127 = R.CallM(th5126, KG.k_getAttribute, ((V)"type"))) ? _t5127 : ((V)"text")), KG.k_toLowerCase);
return V.Undef;
}));
R.Setter(_cls5124, false, KG.k_type, R.Fn("set type", 1, (V th5128, V v_1256) => {
#line 494 "platform"
R.CallM(th5128, KG.k_setAttribute, ((V)"type"), v_1256);
return V.Undef;
}));
R.Getter(_cls5124, false, KG.k_value, R.Fn("get value", 0, (V th5129) => {
V a_1257 = default;
#line 495 "platform"
if (!(R.Get(th5129, KG.k__value)).IsNull)
{
#line 495 "platform"
return R.Get(th5129, KG.k__value);
}
#line 495 "platform"
a_1257 = R.CallM(th5129, KG.k_getAttribute, ((V)"value"));
#line 495 "platform"
if (R.SEq(R.Get(th5129, KG.k_type), ((V)"range")))
{
#line 495 "platform"
return R.Call(GL.c_String.Get(), V.Undef, R.CallM(th5129, KG.k__clampRange, ((a_1257).IsNull ? V.NaN : R.Pos(a_1257))));
}
#line 495 "platform"
if ((R.SEq(R.Get(th5129, KG.k_type), ((V)"checkbox")) || R.SEq(R.Get(th5129, KG.k_type), ((V)"radio"))))
{
#line 495 "platform"
return ((a_1257).IsNull ? ((V)"on") : a_1257);
}
#line 495 "platform"
return ((a_1257).IsNull ? ((V)"") : a_1257);
return V.Undef;
}));
R.Setter(_cls5124, false, KG.k_value, R.Fn("set value", 1, (V th5130, V v_1258) => {
#line 496 "platform"
v_1258 = ((v_1258).IsNullish ? ((V)"") : R.Call(GL.c_String.Get(), V.Undef, v_1258));
#line 496 "platform"
if (R.SEq(R.Get(th5130, KG.k_type), ((V)"range")))
{
#line 496 "platform"
v_1258 = R.Call(GL.c_String.Get(), V.Undef, R.CallM(th5130, KG.k__clampRange, R.Pos(v_1258)));
}
#line 496 "platform"
if ((R.SEq(R.Get(th5130, KG.k_type), ((V)"text")) || !R.T(R.CallM(th5130, KG.k_hasAttribute, ((V)"type")))))
{
#line 496 "platform"
v_1258 = R.CallM(v_1258, KG.k_replace, ((V)R.Re("[\\r\\n]", "g")), ((V)""));
}
#line 496 "platform"
R.Set(th5130, KG.k__value, v_1258);
#line 496 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Method(_cls5124, false, KG.k__clampRange, R.Fn("_clampRange", 1, (V th5131, V n_1259) => {
V _t5132 = default;
V mn_1260 = default;
V mx_1261 = default;
V stp_1262 = default;
#line 497 "platform"
mn_1260 = (R.SEq(R.Get(th5131, KG.k_min), ((V)"")) ? ((V)0) : R.Pos(R.Get(th5131, KG.k_min)));
mx_1261 = (R.SEq(R.Get(th5131, KG.k_max), ((V)"")) ? ((V)100) : R.Pos(R.Get(th5131, KG.k_max)));
stp_1262 = ((R.SEq(R.Get(th5131, KG.k_step), ((V)"")) || R.SEq(R.Get(th5131, KG.k_step), ((V)"any"))) ? ((V)1) : (R.T(_t5132 = R.Pos(R.Get(th5131, KG.k_step))) ? _t5132 : ((V)1)));
#line 497 "platform"
if (R.T(R.Call(GL.c_isNaN.Get(), V.Undef, n_1259)))
{
#line 497 "platform"
n_1259 = (R.Lt(mx_1261, mn_1260) ? mn_1260 : R.Add(mn_1260, R.Div(R.Sub(mx_1261, mn_1260), ((V)2))));
}
#line 497 "platform"
n_1259 = R.Add(R.Mul(R.CallM(GL.c_Math.Get(), KG.k_round, R.Div(R.Sub(n_1259, mn_1260), stp_1262)), stp_1262), mn_1260);
#line 497 "platform"
if (R.Gt(n_1259, mx_1261))
{
#line 497 "platform"
n_1259 = mx_1261;
}
#line 497 "platform"
if (R.Lt(n_1259, mn_1260))
{
#line 497 "platform"
n_1259 = mn_1260;
}
#line 497 "platform"
return R.Pos(R.CallM(n_1259, KG.k_toFixed, ((V)10)));
return V.Undef;
}));
R.Getter(_cls5124, false, KG.k_valueAsNumber, R.Fn("get valueAsNumber", 0, (V th5133) => {
#line 498 "platform"
return R.Pos(R.Get(th5133, KG.k_value));
return V.Undef;
}));
R.Setter(_cls5124, false, KG.k_valueAsNumber, R.Fn("set valueAsNumber", 1, (V th5134, V v_1263) => {
#line 498 "platform"
R.Set(th5134, KG.k_value, R.Call(GL.c_String.Get(), V.Undef, v_1263));
return V.Undef;
}));
R.Getter(_cls5124, false, KG.k_defaultValue, R.Fn("get defaultValue", 0, (V th5135) => {
V _t5136 = default;
#line 499 "platform"
return (R.T(_t5136 = R.CallM(th5135, KG.k_getAttribute, ((V)"value"))) ? _t5136 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5124, false, KG.k_defaultValue, R.Fn("set defaultValue", 1, (V th5137, V v_1264) => {
#line 499 "platform"
R.CallM(th5137, KG.k_setAttribute, ((V)"value"), v_1264);
return V.Undef;
}));
R.Getter(_cls5124, false, KG.k_checked, R.Fn("get checked", 0, (V th5138) => {
#line 500 "platform"
return (!(R.Get(th5138, KG.k__checked)).IsNull ? R.Get(th5138, KG.k__checked) : R.CallM(th5138, KG.k_hasAttribute, ((V)"checked")));
return V.Undef;
}));
R.Setter(_cls5124, false, KG.k_checked, R.Fn("set checked", 1, (V th5139, V v_1265) => {
#line 500 "platform"
R.Set(th5139, KG.k__checked, V.Bool(!!R.T(v_1265)));
#line 500 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls5124, false, KG.k_disabled, R.Fn("get disabled", 0, (V th5140) => {
#line 501 "platform"
return R.CallM(th5140, KG.k_hasAttribute, ((V)"disabled"));
return V.Undef;
}));
R.Setter(_cls5124, false, KG.k_disabled, R.Fn("set disabled", 1, (V th5141, V v_1266) => {
#line 501 "platform"
R.CallM(th5141, KG.k_toggleAttribute, ((V)"disabled"), V.Bool(!!R.T(v_1266)));
return V.Undef;
}));
R.Getter(_cls5124, false, KG.k_min, R.Fn("get min", 0, (V th5142) => {
V _t5143 = default;
#line 502 "platform"
return (R.T(_t5143 = R.CallM(th5142, KG.k_getAttribute, ((V)"min"))) ? _t5143 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5124, false, KG.k_min, R.Fn("set min", 1, (V th5144, V v_1267) => {
#line 502 "platform"
R.CallM(th5144, KG.k_setAttribute, ((V)"min"), v_1267);
return V.Undef;
}));
R.Getter(_cls5124, false, KG.k_max, R.Fn("get max", 0, (V th5145) => {
V _t5146 = default;
#line 502 "platform"
return (R.T(_t5146 = R.CallM(th5145, KG.k_getAttribute, ((V)"max"))) ? _t5146 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5124, false, KG.k_max, R.Fn("set max", 1, (V th5147, V v_1268) => {
#line 502 "platform"
R.CallM(th5147, KG.k_setAttribute, ((V)"max"), v_1268);
return V.Undef;
}));
R.Getter(_cls5124, false, KG.k_step, R.Fn("get step", 0, (V th5148) => {
V _t5149 = default;
#line 502 "platform"
return (R.T(_t5149 = R.CallM(th5148, KG.k_getAttribute, ((V)"step"))) ? _t5149 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5124, false, KG.k_step, R.Fn("set step", 1, (V th5150, V v_1269) => {
#line 502 "platform"
R.CallM(th5150, KG.k_setAttribute, ((V)"step"), v_1269);
return V.Undef;
}));
R.Getter(_cls5124, false, KG.k_placeholder, R.Fn("get placeholder", 0, (V th5151) => {
V _t5152 = default;
#line 503 "platform"
return (R.T(_t5152 = R.CallM(th5151, KG.k_getAttribute, ((V)"placeholder"))) ? _t5152 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5124, false, KG.k_placeholder, R.Fn("set placeholder", 1, (V th5153, V v_1270) => {
#line 503 "platform"
R.CallM(th5153, KG.k_setAttribute, ((V)"placeholder"), v_1270);
return V.Undef;
}));
R.Getter(_cls5124, false, KG.k_maxLength, R.Fn("get maxLength", 0, (V th5154) => {
V v_1271 = default;
#line 504 "platform"
v_1271 = R.CallM(th5154, KG.k_getAttribute, ((V)"maxlength"));
#line 504 "platform"
return ((v_1271).IsNull ? ((V)(-1)) : R.Pos(v_1271));
return V.Undef;
}));
R.Setter(_cls5124, false, KG.k_maxLength, R.Fn("set maxLength", 1, (V th5155, V v_1272) => {
#line 504 "platform"
R.CallM(th5155, KG.k_setAttribute, ((V)"maxlength"), v_1272);
return V.Undef;
}));
R.Getter(_cls5124, false, KG.k_name, R.Fn("get name", 0, (V th5156) => {
V _t5157 = default;
#line 505 "platform"
return (R.T(_t5157 = R.CallM(th5156, KG.k_getAttribute, ((V)"name"))) ? _t5157 : ((V)""));
return V.Undef;
}));
R.Method(_cls5124, false, KG.k_select, R.Fn("select", 0, (V th5158) => {
#line 506 "platform"
R.CallM(th5158, KG.k_focus);
return V.Undef;
}));
R.Method(_cls5124, false, KG.k_setSelectionRange, R.Fn("setSelectionRange", 0, (V th5159) => {
return V.Undef;
}));
R.Method(_cls5124, false, KG.k__activate, R.Fn("_activate", 0, (V th5160) => {
#line 507 "platform"
if (R.SEq(R.Get(th5160, KG.k_type), ((V)"checkbox")))
{
#line 507 "platform"
R.Set(th5160, KG.k_checked, V.Bool(!R.T(R.Get(th5160, KG.k_checked))));
#line 507 "platform"
R.CallM(th5160, KG.k_dispatchEvent, R.New(Event_78, ((V)"input"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 507 "platform"
R.CallM(th5160, KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
}
return V.Undef;
}));
HTMLInputElement_113 = _cls5124;
}
#line 509 "platform"
{
V _par5161 = HTMLElement_111;
JsFunction _cls5161 = R.Class(R.Fn("HTMLButtonElement", 0, (V th5162, V[] args5162) => {
#line 509 "platform"
R.SuperCall(_par5161, th5162, ((V)"button"));
return V.Undef;
}), _par5161);
R.Getter(_cls5161, false, KG.k_disabled, R.Fn("get disabled", 0, (V th5163) => {
#line 509 "platform"
return R.CallM(th5163, KG.k_hasAttribute, ((V)"disabled"));
return V.Undef;
}));
R.Setter(_cls5161, false, KG.k_disabled, R.Fn("set disabled", 1, (V th5164, V v_1273) => {
#line 509 "platform"
R.CallM(th5164, KG.k_toggleAttribute, ((V)"disabled"), V.Bool(!!R.T(v_1273)));
return V.Undef;
}));
R.Getter(_cls5161, false, KG.k_type, R.Fn("get type", 0, (V th5165) => {
V _t5166 = default;
#line 509 "platform"
return (R.T(_t5166 = R.CallM(th5165, KG.k_getAttribute, ((V)"type"))) ? _t5166 : ((V)"submit"));
return V.Undef;
}));
R.Setter(_cls5161, false, KG.k_type, R.Fn("set type", 1, (V th5167, V v_1274) => {
#line 509 "platform"
R.CallM(th5167, KG.k_setAttribute, ((V)"type"), v_1274);
return V.Undef;
}));
R.Getter(_cls5161, false, KG.k_value, R.Fn("get value", 0, (V th5168) => {
V _t5169 = default;
#line 509 "platform"
return (R.T(_t5169 = R.CallM(th5168, KG.k_getAttribute, ((V)"value"))) ? _t5169 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5161, false, KG.k_value, R.Fn("set value", 1, (V th5170, V v_1275) => {
#line 509 "platform"
R.CallM(th5170, KG.k_setAttribute, ((V)"value"), v_1275);
return V.Undef;
}));
HTMLButtonElement_114 = _cls5161;
}
#line 510 "platform"
{
V _par5171 = HTMLElement_111;
JsFunction _cls5171 = R.Class(R.Fn("HTMLOptionElement", 0, (V th5172, V[] args5172) => {
#line 510 "platform"
R.SuperCall(_par5171, th5172, ((V)"option"));
#line 510 "platform"
R.Set(th5172, KG.k__selected, V.Null);
return V.Undef;
}), _par5171);
R.Getter(_cls5171, false, KG.k_value, R.Fn("get value", 0, (V th5173) => {
V v_1276 = default;
#line 511 "platform"
v_1276 = R.CallM(th5173, KG.k_getAttribute, ((V)"value"));
#line 511 "platform"
return ((v_1276).IsNull ? R.CallM(R.Get(th5173, KG.k_textContent), KG.k_trim) : v_1276);
return V.Undef;
}));
R.Setter(_cls5171, false, KG.k_value, R.Fn("set value", 1, (V th5174, V v_1277) => {
#line 511 "platform"
R.CallM(th5174, KG.k_setAttribute, ((V)"value"), v_1277);
return V.Undef;
}));
R.Getter(_cls5171, false, KG.k_text, R.Fn("get text", 0, (V th5175) => {
#line 512 "platform"
return R.Get(th5175, KG.k_textContent);
return V.Undef;
}));
R.Setter(_cls5171, false, KG.k_text, R.Fn("set text", 1, (V th5176, V v_1278) => {
#line 512 "platform"
R.Set(th5176, KG.k_textContent, v_1278);
return V.Undef;
}));
R.Getter(_cls5171, false, KG.k_selected, R.Fn("get selected", 0, (V th5177) => {
#line 513 "platform"
if (!(R.Get(th5177, KG.k__selected)).IsNull)
{
#line 513 "platform"
return R.Get(th5177, KG.k__selected);
}
#line 513 "platform"
return R.CallM(th5177, KG.k_hasAttribute, ((V)"selected"));
return V.Undef;
}));
R.Setter(_cls5171, false, KG.k_selected, R.Fn("set selected", 1, (V th5178, V v_1279) => {
V s_1280 = default;
#line 513 "platform"
s_1280 = R.CallM(th5178, KG.k_closest, ((V)"select"));
#line 513 "platform"
if ((R.T(s_1280) && R.T(v_1279)))
{
#line 513 "platform"
{
foreach (V _it5179 in R.Iter(R.Get(s_1280, KG.k_options)))
{
V o_1281 = default;
o_1281 = _it5179;
{
#line 513 "platform"
R.Set(o_1281, KG.k__selected, V.False);
}
}
}
}
#line 513 "platform"
R.Set(th5178, KG.k__selected, V.Bool(!!R.T(v_1279)));
#line 513 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls5171, false, KG.k_disabled, R.Fn("get disabled", 0, (V th5180) => {
#line 514 "platform"
return R.CallM(th5180, KG.k_hasAttribute, ((V)"disabled"));
return V.Undef;
}));
R.Getter(_cls5171, false, KG.k_index, R.Fn("get index", 0, (V th5181) => {
V s_1282 = default;
#line 514 "platform"
s_1282 = R.CallM(th5181, KG.k_closest, ((V)"select"));
#line 514 "platform"
return (R.T(s_1282) ? R.CallM(R.Get(s_1282, KG.k_options), KG.k_indexOf, th5181) : ((V)0));
return V.Undef;
}));
HTMLOptionElement_115 = _cls5171;
}
#line 515 "platform"
{
V _par5182 = HTMLElement_111;
JsFunction _cls5182 = R.Class(R.Fn("HTMLSelectElement", 0, (V th5183, V[] args5183) => {
#line 515 "platform"
R.SuperCall(_par5182, th5183, ((V)"select"));
return V.Undef;
}), _par5182);
R.Getter(_cls5182, false, KG.k_options, R.Fn("get options", 0, (V th5184) => {
V r_1283 = default;
#line 516 "platform"
r_1283 = R.CallM(th5184, KG.k_querySelectorAll, ((V)"option"));
#line 516 "platform"
R.Set(r_1283, KG.k_add, ((V)R.Fn("", 1, (V _ath5185, V o_1284) => {
return R.CallM(th5184, KG.k_appendChild, o_1284);
})));
#line 516 "platform"
return r_1283;
return V.Undef;
}));
R.Getter(_cls5182, false, KG.k_selectedIndex, R.Fn("get selectedIndex", 0, (V th5186) => {
V o_1285 = default;
V idx_1286 = default;
#line 517 "platform"
o_1285 = R.Get(th5186, KG.k_options);
#line 517 "platform"
idx_1286 = ((V)(-1));
#line 517 "platform"
{
V i_1287 = default;
i_1287 = ((V)0);
for (; R.Lt(i_1287, R.Get(o_1285, KG.k_length)); R.PostInc(ref i_1287, 1))
{
#line 517 "platform"
if (R.SEq(R.Get(R.GetI(o_1285, i_1287), KG.k__selected), V.True))
{
#line 517 "platform"
return i_1287;
}
}
}
#line 517 "platform"
{
V i_1288 = default;
i_1288 = ((V)0);
for (; R.Lt(i_1288, R.Get(o_1285, KG.k_length)); R.PostInc(ref i_1288, 1))
{
#line 517 "platform"
if (((R.Get(R.GetI(o_1285, i_1288), KG.k__selected)).IsNull && R.T(R.CallM(R.GetI(o_1285, i_1288), KG.k_hasAttribute, ((V)"selected")))))
{
#line 517 "platform"
idx_1286 = i_1288;
}
}
}
#line 517 "platform"
return (R.Ge(idx_1286, ((V)0)) ? idx_1286 : (R.T(R.Get(o_1285, KG.k_length)) ? ((V)0) : ((V)(-1))));
return V.Undef;
}));
R.Setter(_cls5182, false, KG.k_selectedIndex, R.Fn("set selectedIndex", 1, (V th5187, V i_1289) => {
V o_1290 = default;
#line 518 "platform"
o_1290 = R.Get(th5187, KG.k_options);
#line 518 "platform"
{
V k_1291 = default;
k_1291 = ((V)0);
for (; R.Lt(k_1291, R.Get(o_1290, KG.k_length)); R.PostInc(ref k_1291, 1))
{
#line 518 "platform"
R.Set(R.GetI(o_1290, k_1291), KG.k__selected, V.Bool(R.SEq(k_1291, i_1289)));
}
}
#line 518 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls5182, false, KG.k_value, R.Fn("get value", 0, (V th5188) => {
V i_1292 = default;
#line 519 "platform"
i_1292 = R.Get(th5188, KG.k_selectedIndex);
#line 519 "platform"
return (R.Ge(i_1292, ((V)0)) ? R.Get(R.GetI(R.Get(th5188, KG.k_options), i_1292), KG.k_value) : ((V)""));
return V.Undef;
}));
R.Setter(_cls5182, false, KG.k_value, R.Fn("set value", 1, (V th5189, V v_1293) => {
V o_1294 = default;
V f_1295 = default;
#line 519 "platform"
o_1294 = R.Get(th5189, KG.k_options);
#line 519 "platform"
f_1295 = ((V)(-1));
#line 519 "platform"
{
V k_1296 = default;
k_1296 = ((V)0);
for (; R.Lt(k_1296, R.Get(o_1294, KG.k_length)); R.PostInc(ref k_1296, 1))
{
#line 519 "platform"
if (R.SEq(R.Get(R.GetI(o_1294, k_1296), KG.k_value), R.Call(GL.c_String.Get(), V.Undef, v_1293)))
{
#line 519 "platform"
f_1295 = k_1296;
#line 519 "platform"
break;
}
}
}
#line 519 "platform"
R.Set(th5189, KG.k_selectedIndex, f_1295);
return V.Undef;
}));
R.Getter(_cls5182, false, KG.k_selectedOptions, R.Fn("get selectedOptions", 0, (V th5190) => {
V i_1297 = default;
#line 520 "platform"
i_1297 = R.Get(th5190, KG.k_selectedIndex);
#line 520 "platform"
return (R.Ge(i_1297, ((V)0)) ? ((V)R.Arr(R.GetI(R.Get(th5190, KG.k_options), i_1297))) : ((V)R.Arr()));
return V.Undef;
}));
R.Getter(_cls5182, false, KG.k_disabled, R.Fn("get disabled", 0, (V th5191) => {
#line 521 "platform"
return R.CallM(th5191, KG.k_hasAttribute, ((V)"disabled"));
return V.Undef;
}));
R.Setter(_cls5182, false, KG.k_disabled, R.Fn("set disabled", 1, (V th5192, V v_1298) => {
#line 521 "platform"
R.CallM(th5192, KG.k_toggleAttribute, ((V)"disabled"), V.Bool(!!R.T(v_1298)));
return V.Undef;
}));
R.Getter(_cls5182, false, KG.k_length, R.Fn("get length", 0, (V th5193) => {
#line 522 "platform"
return R.Get(R.Get(th5193, KG.k_options), KG.k_length);
return V.Undef;
}));
R.Method(_cls5182, false, KG.k_add, R.Fn("add", 1, (V th5194, V o_1299) => {
#line 522 "platform"
R.CallM(th5194, KG.k_appendChild, o_1299);
return V.Undef;
}));
HTMLSelectElement_116 = _cls5182;
}
#line 523 "platform"
{
V _par5195 = HTMLElement_111;
JsFunction _cls5195 = R.Class(R.Fn("HTMLTextAreaElement", 0, (V th5196, V[] args5196) => {
#line 523 "platform"
R.SuperCall(_par5195, th5196, ((V)"textarea"));
#line 523 "platform"
R.Set(th5196, KG.k__value, V.Null);
return V.Undef;
}), _par5195);
R.Getter(_cls5195, false, KG.k_value, R.Fn("get value", 0, (V th5197) => {
#line 523 "platform"
return (!(R.Get(th5197, KG.k__value)).IsNull ? R.Get(th5197, KG.k__value) : R.Get(th5197, KG.k_textContent));
return V.Undef;
}));
R.Setter(_cls5195, false, KG.k_value, R.Fn("set value", 1, (V th5198, V v_1300) => {
#line 523 "platform"
R.Set(th5198, KG.k__value, R.Call(GL.c_String.Get(), V.Undef, v_1300));
#line 523 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
HTMLTextAreaElement_117 = _cls5195;
}
#line 524 "platform"
{
V _par5199 = HTMLElement_111;
JsFunction _cls5199 = R.Class(R.Fn("HTMLStyleElement", 0, (V th5200, V[] args5200) => {
#line 524 "platform"
R.SuperCall(_par5199, th5200, ((V)"style"));
return V.Undef;
}), _par5199);
R.Method(_cls5199, false, KG.k__inserted, R.Fn("_inserted", 0, (V th5201) => {
#line 524 "platform"
__cssDirty_144 = V.True;
return V.Undef;
}));
R.Method(_cls5199, false, KG.k__removed, R.Fn("_removed", 0, (V th5202) => {
#line 524 "platform"
__cssDirty_144 = V.True;
return V.Undef;
}));
R.Getter(_cls5199, false, KG.k_sheet, R.Fn("get sheet", 0, (V th5203) => {
#line 524 "platform"
return ((V)JsObject.New().P(KG.k_cssRules, ((V)R.Arr())).P(KG.k_insertRule, R.Ctor(R.Fn("insertRule", 0, (V th5204) => {
return V.Undef;
}))));
return V.Undef;
}));
HTMLStyleElement_118 = _cls5199;
}
#line 525 "platform"
{
V _par5205 = HTMLElement_111;
JsFunction _cls5205 = R.Class(R.Fn("HTMLScriptElement", 0, (V th5206, V[] args5206) => {
#line 525 "platform"
R.SuperCall(_par5205, th5206, ((V)"script"));
return V.Undef;
}), _par5205);
HTMLScriptElement_119 = _cls5205;
}
#line 526 "platform"
{
V _par5207 = HTMLElement_111;
JsFunction _cls5207 = R.Class(R.Fn("HTMLImageElement", 0, (V th5208, V[] args5208) => {
#line 526 "platform"
R.SuperCall(_par5207, th5208, ((V)"img"));
#line 526 "platform"
R.Set(th5208, KG.k_complete, V.True);
#line 526 "platform"
R.Set(th5208, KG.k_naturalWidth, ((V)0));
#line 526 "platform"
R.Set(th5208, KG.k_naturalHeight, ((V)0));
return V.Undef;
}), _par5207);
R.Getter(_cls5207, false, KG.k_src, R.Fn("get src", 0, (V th5209) => {
V _t5210 = default;
#line 526 "platform"
return (R.T(_t5210 = R.CallM(th5209, KG.k_getAttribute, ((V)"src"))) ? _t5210 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5207, false, KG.k_src, R.Fn("set src", 1, (V th5211, V v_1301) => {
#line 526 "platform"
R.CallM(th5211, KG.k_setAttribute, ((V)"src"), v_1301);
#line 526 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5212) => {
#line 526 "platform"
if (R.T(R.Get(th5211, KG.k_onerror))) {
R.CallM(th5211, KG.k_onerror, R.New(Event_78, ((V)"error")));
}
return V.Undef;
})), ((V)0));
return V.Undef;
}));
R.Getter(_cls5207, false, KG.k_width, R.Fn("get width", 0, (V th5213) => {
#line 526 "platform"
return ((V)0);
return V.Undef;
}));
R.Getter(_cls5207, false, KG.k_height, R.Fn("get height", 0, (V th5214) => {
#line 526 "platform"
return ((V)0);
return V.Undef;
}));
HTMLImageElement_120 = _cls5207;
}
#line 527 "platform"
{
V _par5215 = Element_109;
JsFunction _cls5215 = R.Class(R.Fn("SVGElement", 1, (V th5216, V[] args5216) => {
V t_1302 = default;
t_1302 = R.Arg(args5216, 0);
#line 527 "platform"
R.SuperCall(_par5215, th5216, t_1302, ((V)"svg"));
return V.Undef;
}), _par5215);
SVGElement_121 = _cls5215;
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
V _par5217 = Node_97;
JsFunction _cls5217 = R.Class(R.Fn("Document", 0, (V th5218, V[] args5218) => {
#line 633 "platform"
R.SuperCall(_par5217, th5218);
#line 633 "platform"
R.Set(th5218, KG.k_ownerDocument, V.Null);
#line 633 "platform"
R.Set(th5218, KG.k__focus, V.Null);
#line 633 "platform"
R.Set(th5218, KG.k_readyState, ((V)"loading"));
#line 633 "platform"
R.Set(th5218, KG.k_visibilityState, ((V)"visible"));
#line 633 "platform"
R.Set(th5218, KG.k_cookie, ((V)""));
#line 633 "platform"
R.Set(th5218, KG.k_title, ((V)"Windup Wonderland"));
#line 633 "platform"
R.Set(th5218, KG.k_fonts, ((V)JsObject.New().P(KG.k_ready, R.CallM(GL.c_Promise.Get(), KG.k_resolve)).P(KG.k_load, R.Fn("load", 0, (V _ath5219) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, ((V)R.Arr()));
})).P(KG.k_check, R.Fn("check", 0, (V _ath5220) => {
return V.True;
})).P(KG.k_add, R.Ctor(R.Fn("add", 0, (V th5221) => {
return V.Undef;
}))).P(KG.k_addEventListener, R.Ctor(R.Fn("addEventListener", 0, (V th5222) => {
return V.Undef;
})))));
return V.Undef;
}), _par5217);
R.Getter(_cls5217, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th5223) => {
#line 634 "platform"
return ((V)9);
return V.Undef;
}));
R.Getter(_cls5217, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th5224) => {
#line 634 "platform"
return ((V)"#document");
return V.Undef;
}));
R.Getter(_cls5217, false, KG.k_documentElement, R.Fn("get documentElement", 0, (V th5225) => {
V _t5226 = default;
#line 635 "platform"
return (R.T(_t5226 = R.CallM(R.Get(th5225, KG.k_childNodes), KG.k_find, ((V)R.Fn("", 1, (V _ath5227, V c_1426) => {
return V.Bool(R.SEq(R.Get(c_1426, KG.k_nodeType), ((V)1)));
})))) ? _t5226 : V.Null);
return V.Undef;
}));
R.Getter(_cls5217, false, KG.k_head, R.Fn("get head", 0, (V th5228) => {
#line 636 "platform"
return R.Get(th5228, KG.k__head);
return V.Undef;
}));
R.Getter(_cls5217, false, KG.k_body, R.Fn("get body", 0, (V th5229) => {
#line 636 "platform"
return R.Get(th5229, KG.k__body);
return V.Undef;
}));
R.Getter(_cls5217, false, KG.k_hidden, R.Fn("get hidden", 0, (V th5230) => {
#line 637 "platform"
return V.Bool(R.SEq(R.Get(th5230, KG.k_visibilityState), ((V)"hidden")));
return V.Undef;
}));
R.Getter(_cls5217, false, KG.k_activeElement, R.Fn("get activeElement", 0, (V th5231) => {
V _t5232 = default;
#line 638 "platform"
return (R.T(_t5232 = R.Get(th5231, KG.k__focus)) ? _t5232 : R.Get(th5231, KG.k__body));
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_createElement, R.Fn("createElement", 1, (V th5233, V t_1427) => {
V e_1428 = default;
#line 639 "platform"
e_1428 = R.Call(__mkEl_123, V.Undef, R.Call(GL.c_String.Get(), V.Undef, t_1427), V.False);
#line 639 "platform"
R.Set(e_1428, KG.k_ownerDocument, th5233);
#line 639 "platform"
return e_1428;
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_createElementNS, R.Fn("createElementNS", 2, (V th5234, V ns_1429, V t_1430) => {
V e_1431 = default;
#line 640 "platform"
e_1431 = ((R.T(ns_1429) && R.Ge(R.CallM(ns_1429, KG.k_indexOf, ((V)"svg")), ((V)0))) ? R.New(SVGElement_121, t_1430) : R.Call(__mkEl_123, V.Undef, t_1430, V.False));
#line 640 "platform"
R.Set(e_1431, KG.k_ownerDocument, th5234);
#line 640 "platform"
return e_1431;
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_createTextNode, R.Fn("createTextNode", 1, (V th5235, V t_1432) => {
#line 641 "platform"
return R.New(Text_100, t_1432);
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_createComment, R.Fn("createComment", 1, (V th5236, V t_1433) => {
#line 641 "platform"
return R.New(Comment_101, t_1433);
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_createDocumentFragment, R.Fn("createDocumentFragment", 0, (V th5237) => {
#line 641 "platform"
return R.New(DocumentFragment_102);
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_createEvent, R.Fn("createEvent", 0, (V th5238) => {
#line 642 "platform"
return R.New(Event_78, ((V)""));
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_getElementById, R.Fn("getElementById", 1, (V th5239, V id_1434) => {
V _t5240 = default, _t5243 = default, _t5244 = default;
V m_1435 = default;
V c_1436 = default;
V r_1437 = default;
#line 643 "platform"
id_1434 = R.Call(GL.c_String.Get(), V.Undef, id_1434);
#line 643 "platform"
m_1435 = (R.T(_t5240 = R.Get(th5239, KG.k__idc)) ? _t5240 : R.Set(th5239, KG.k__idc, R.New(GL.c_Map.Get())));
#line 643 "platform"
c_1436 = R.CallM(m_1435, KG.k_get, id_1434);
#line 643 "platform"
if (!(c_1436).IsUndef)
{
#line 643 "platform"
if ((c_1436).IsNull)
{
#line 643 "platform"
if (R.SEq(R.Get(th5239, KG.k__idv), __domVersion_75))
{
#line 643 "platform"
return V.Null;
}
}
else
{
#line 643 "platform"
if ((R.T(R.Get(c_1436, KG.k_isConnected)) && R.SEq(R.CallM(R.Get(c_1436, KG.k__attrs), KG.k_get, ((V)"id")), id_1434)))
{
#line 643 "platform"
return c_1436;
}
}
}
#line 643 "platform"
if (R.SNe(R.Get(th5239, KG.k__idv), __domVersion_75))
{
#line 643 "platform"
{
foreach (V _it5241 in R.Iter(m_1435))
{
V k_1438 = default;
V v_1439 = default;
var _a5242 = R.ToArr(_it5241);
_t5243 = _a5242.At(0);
k_1438 = _t5243;
_t5244 = _a5242.At(1);
v_1439 = _t5244;
{
#line 643 "platform"
if ((v_1439).IsNull)
{
#line 643 "platform"
R.CallM(m_1435, KG.k_delete, k_1438);
}
}
}
}
#line 643 "platform"
R.Set(th5239, KG.k__idv, __domVersion_75);
}
#line 643 "platform"
r_1437 = V.Null;
#line 643 "platform"
R.Call(__walk_98, V.Undef, th5239, ((V)R.Fn("", 1, (V _ath5245, V e_1440) => {
#line 643 "platform"
if (R.SEq(R.CallM(R.Get(e_1440, KG.k__attrs), KG.k_get, ((V)"id")), id_1434))
{
#line 643 "platform"
r_1437 = e_1440;
#line 643 "platform"
return V.True;
}
return V.Undef;
})));
#line 643 "platform"
R.CallM(m_1435, KG.k_set, id_1434, r_1437);
#line 643 "platform"
return r_1437;
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_elementFromPoint, R.Fn("elementFromPoint", 2, (V th5246, V x_1441, V y_1442) => {
#line 644 "platform"
return R.Call(__hitTest_310, V.Undef, x_1441, y_1442);
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_elementsFromPoint, R.Fn("elementsFromPoint", 2, (V th5247, V x_1443, V y_1444) => {
V e_1445 = default;
V r_1446 = default;
V n_1447 = default;
#line 645 "platform"
e_1445 = R.Call(__hitTest_310, V.Undef, x_1443, y_1444);
#line 645 "platform"
r_1446 = ((V)R.Arr());
#line 645 "platform"
n_1447 = e_1445;
#line 645 "platform"
while ((R.T(n_1447) && R.SEq(R.Get(n_1447, KG.k_nodeType), ((V)1))))
{
#line 645 "platform"
R.CallM(r_1446, KG.k_push, n_1447);
#line 645 "platform"
n_1447 = R.Get(n_1447, KG.k_parentNode);
}
#line 645 "platform"
return r_1446;
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_hasFocus, R.Fn("hasFocus", 0, (V th5248) => {
#line 646 "platform"
return V.True;
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_exitFullscreen, R.Fn("exitFullscreen", 0, (V th5249) => {
#line 647 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_webkitExitFullscreen, R.Fn("webkitExitFullscreen", 0, (V th5250) => {
#line 647 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Getter(_cls5217, false, KG.k_fullscreenElement, R.Fn("get fullscreenElement", 0, (V th5251) => {
#line 648 "platform"
return V.Null;
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_execCommand, R.Fn("execCommand", 0, (V th5252) => {
#line 649 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls5217, false, KG.k_getSelection, R.Fn("getSelection", 0, (V th5253) => {
#line 650 "platform"
return ((V)JsObject.New().P(KG.k_removeAllRanges, R.Ctor(R.Fn("removeAllRanges", 0, (V th5254) => {
return V.Undef;
}))).P(KG.k_addRange, R.Ctor(R.Fn("addRange", 0, (V th5255) => {
return V.Undef;
}))).P(KG.k_toString, R.Ctor(R.Fn("toString", 0, (V th5256) => {
#line 650 "platform"
return ((V)"");
return V.Undef;
}))));
return V.Undef;
}));
Document_139 = _cls5217;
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
foreach (V _it5257 in R.Iter(((V)R.Arr(((V)"top"), ((V)"right"), ((V)"bottom"), ((V)"left")))))
{
V s_1450 = default;
s_1450 = _it5257;
{
#line 682 "platform"
R.SetI(__INITIAL_147, R.Add(((V)"margin-"), s_1450), ((V)"0"));
#line 682 "platform"
R.SetI(__INITIAL_147, R.Add(((V)"padding-"), s_1450), ((V)"0"));
#line 682 "platform"
R.SetI(__INITIAL_147, R.Add(R.Add(((V)"border-"), s_1450), ((V)"-width")), ((V)"medium"));
#line 682 "platform"
R.SetI(__INITIAL_147, R.Add(R.Add(((V)"border-"), s_1450), ((V)"-style")), ((V)"none"));
#line 682 "platform"
R.SetI(__INITIAL_147, R.Add(R.Add(((V)"border-"), s_1450), ((V)"-color")), ((V)"currentcolor"));
}
}
}
#line 683 "platform"
{
foreach (V _it5258 in R.Iter(((V)R.Arr(((V)"top-left"), ((V)"top-right"), ((V)"bottom-right"), ((V)"bottom-left")))))
{
V c_1451 = default;
c_1451 = _it5258;
{
#line 683 "platform"
R.SetI(__INITIAL_147, R.Add(R.Add(((V)"border-"), c_1451), ((V)"-radius")), ((V)"0"));
}
}
}
#line 685 "platform"
#line 686 "platform"
#line 687 "platform"
#line 688 "platform"
__BOX4_151 = ((V)R.Fn("__BOX4", 1, (V _ath5259, V v_1471) => {
V p_1472 = default;
#line 688 "platform"
p_1472 = R.Call(__splitTop_148, V.Undef, v_1471, ((V)" "));
#line 688 "platform"
if (R.SEq(R.Get(p_1472, KG.k_length), ((V)1)))
{
#line 688 "platform"
return ((V)R.Arr(R.GetI(p_1472, ((V)0)), R.GetI(p_1472, ((V)0)), R.GetI(p_1472, ((V)0)), R.GetI(p_1472, ((V)0))));
}
#line 688 "platform"
if (R.SEq(R.Get(p_1472, KG.k_length), ((V)2)))
{
#line 688 "platform"
return ((V)R.Arr(R.GetI(p_1472, ((V)0)), R.GetI(p_1472, ((V)1)), R.GetI(p_1472, ((V)0)), R.GetI(p_1472, ((V)1))));
}
#line 688 "platform"
if (R.SEq(R.Get(p_1472, KG.k_length), ((V)3)))
{
#line 688 "platform"
return ((V)R.Arr(R.GetI(p_1472, ((V)0)), R.GetI(p_1472, ((V)1)), R.GetI(p_1472, ((V)2)), R.GetI(p_1472, ((V)1))));
}
#line 688 "platform"
return ((V)R.Arr(R.GetI(p_1472, ((V)0)), R.GetI(p_1472, ((V)1)), R.GetI(p_1472, ((V)2)), R.GetI(p_1472, ((V)3))));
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
__px_195 = ((V)R.Fn("__px", 2, (V _ath5260, V v_1790, V c_1791) => {
V r_1792 = default;
#line 837 "platform"
r_1792 = R.Call(__lenEval_182, V.Undef, v_1790, c_1791);
#line 837 "platform"
return ((r_1792).IsNullish ? ((V)0) : r_1792);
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
#line 922 "platform"
#line 924 "platform"
#line 930 "platform"
#line 935 "platform"
#line 936 "platform"
#line 950 "platform"
#line 951 "platform"
#line 957 "platform"
#line 975 "platform"
#line 976 "platform"
#line 979 "platform"
#line 999 "platform"
#line 1000 "platform"
#line 1052 "platform"
#line 1053 "platform"
#line 1054 "platform"
#line 1055 "platform"
#line 1056 "platform"
#line 1057 "platform"
#line 1060 "platform"
#line 1063 "platform"
#line 1069 "platform"
#line 1140 "platform"
#line 1141 "platform"
#line 1142 "platform"
#line 1143 "platform"
#line 1153 "platform"
#line 1154 "platform"
#line 1157 "platform"
#line 1159 "platform"
#line 1161 "platform"
#line 1164 "platform"
#line 1165 "platform"
#line 1166 "platform"
#line 1197 "platform"
#line 1198 "platform"
__paintDirty_254 = V.True;
__uiCanvas_255 = V.Null;
__uiCtx_256 = V.Null;
__hitList_257 = ((V)R.Arr());
__gameCanvasEl_258 = V.Null;
__anyAnim_259 = V.False;
__nowMs_260 = ((V)0);
__dprUI_261 = ((V)1);
#line 1199 "platform"
#line 1200 "platform"
__animState_263 = R.New(GL.c_WeakMap.Get());
#line 1201 "platform"
#line 1203 "platform"
#line 1204 "platform"
#line 1205 "platform"
#line 1206 "platform"
__EASE_268 = ((V)JsObject.New().P(KG.k_ease, R.Call(__bez_267, V.Undef, ((V)(0.25D)), ((V)(0.1D)), ((V)(0.25D)), ((V)1))).P(KG.k_linear, R.Fn("linear", 1, (V _ath5261, V t_2573) => {
return t_2573;
})).P(KG.k1249_ease_u2din, R.Call(__bez_267, V.Undef, ((V)(0.42D)), ((V)0), ((V)1), ((V)1))).P(KG.k1250_ease_u2dout, R.Call(__bez_267, V.Undef, ((V)0), ((V)0), ((V)(0.58D)), ((V)1))).P(KG.k1251_ease_u2din_u2dout, R.Call(__bez_267, V.Undef, ((V)(0.42D)), ((V)0), ((V)(0.58D)), ((V)1))));
#line 1207 "platform"
#line 1208 "platform"
#line 1218 "platform"
#line 1223 "platform"
#line 1225 "platform"
__trState_273 = R.New(GL.c_WeakMap.Get());
#line 1226 "platform"
#line 1232 "platform"
#line 1234 "platform"
#line 1237 "platform"
#line 1238 "platform"
#line 1239 "platform"
#line 1240 "platform"
#line 1241 "platform"
#line 1244 "platform"
#line 1257 "platform"
#line 1263 "platform"
__gameRect_284 = V.Null;
#line 1264 "platform"
#line 1265 "platform"
#line 1266 "platform"
#line 1268 "platform"
#line 1289 "platform"
#line 1290 "platform"
#line 1292 "platform"
#line 1296 "platform"
#line 1297 "platform"
#line 1301 "platform"
#line 1304 "platform"
#line 1309 "platform"
#line 1313 "platform"
#line 1327 "platform"
#line 1345 "platform"
#line 1346 "platform"
#line 1352 "platform"
#line 1359 "platform"
#line 1362 "platform"
#line 1365 "platform"
#line 1373 "platform"
#line 1375 "platform"
#line 1376 "platform"
#line 1385 "platform"
#line 1388 "platform"
#line 1389 "platform"
#line 1395 "platform"
#line 1397 "platform"
#line 1398 "platform"
#line 1401 "platform"
#line 1408 "platform"
#line 1409 "platform"
__ptr_315 = R.New(GL.c_Map.Get());
#line 1410 "platform"
__touchList_316 = ((V)R.Arr());
#line 1411 "platform"
__scrollFling_317 = V.Null;
__selPopup_318 = V.Null;
__lastClickT_319 = ((V)0);
#line 1412 "platform"
__SLOP_320 = ((V)10);
#line 1413 "platform"
#line 1414 "platform"
#line 1415 "platform"
#line 1416 "platform"
#line 1417 "platform"
#line 1418 "platform"
#line 1419 "platform"
#line 1420 "platform"
#line 1421 "platform"
#line 1422 "platform"
#line 1423 "platform"
#line 1424 "platform"
#line 1426 "platform"
#line 1427 "platform"
#line 1428 "platform"
#line 1438 "platform"
#line 1451 "platform"
#line 1468 "platform"
#line 1469 "platform"
#line 1470 "platform"
#line 1471 "platform"
#line 1473 "platform"
#line 1474 "platform"
#line 1477 "platform"
#line 1479 "platform"
#line 1480 "platform"
#line 1481 "platform"
#line 1482 "platform"
#line 1485 "platform"
#line 1499 "platform"
#line 1500 "platform"
#line 1501 "platform"
#line 1505 "platform"
#line 1506 "platform"
__aq_353 = ((V)R.Arr());
#line 1506 "platform"
__audioSeq_354 = ((V)1);
#line 1507 "platform"
#line 1508 "platform"
#line 1509 "platform"
{
V _par5262 = V.Undef;
JsFunction _cls5262 = R.Class(R.Fn("AudioParam", 5, (V th5263, V[] args5263) => {
V _t5264 = default, _t5265 = default;
V node_3353 = default;
V name_3354 = default;
V def_3355 = default;
V min_3356 = default;
V max_3357 = default;
node_3353 = R.Arg(args5263, 0);
name_3354 = R.Arg(args5263, 1);
def_3355 = R.Arg(args5263, 2);
min_3356 = R.Arg(args5263, 3);
max_3357 = R.Arg(args5263, 4);
#line 1509 "platform"
R.Set(th5263, KG.k__n, node_3353);
#line 1509 "platform"
R.Set(th5263, KG.k__name, name_3354);
#line 1509 "platform"
R.Set(th5263, KG.k__v, def_3355);
#line 1509 "platform"
R.Set(th5263, KG.k_defaultValue, def_3355);
#line 1509 "platform"
R.Set(th5263, KG.k_minValue, ((_t5264 = min_3356).IsNullish ? ((V)(-3.4e38D)) : _t5264));
#line 1509 "platform"
R.Set(th5263, KG.k_maxValue, ((_t5265 = max_3357).IsNullish ? ((V)(3.4e38D)) : _t5265));
#line 1509 "platform"
R.Set(th5263, KG.k__ev, ((V)R.Arr()));
return V.Undef;
}), _par5262);
R.Getter(_cls5262, false, KG.k_value, R.Fn("get value", 0, (V th5266) => {
#line 1510 "platform"
return R.CallM(th5266, KG.k__eval, R.Get(R.Get(R.Get(th5266, KG.k__n), KG.k_context), KG.k_currentTime));
return V.Undef;
}));
R.Setter(_cls5262, false, KG.k_value, R.Fn("set value", 1, (V th5267, V v_3358) => {
V t_3359 = default;
#line 1511 "platform"
v_3358 = R.Pos(v_3358);
#line 1511 "platform"
if (!R.T(R.Call(GL.c_isFinite.Get(), V.Undef, v_3358)))
{
#line 1511 "platform"
return V.Undef;
}
#line 1511 "platform"
R.Set(th5267, KG.k__v, v_3358);
#line 1511 "platform"
t_3359 = R.Get(R.Get(R.Get(th5267, KG.k__n), KG.k_context), KG.k_currentTime);
#line 1511 "platform"
R.CallM(th5267, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)0)).P(KG.k_v, v_3358).P(KG.k_t, t_3359)));
#line 1511 "platform"
R.Call(__acmd_356, V.Undef, ((V)"pv"), R.Get(R.Get(th5267, KG.k__n), KG.k__id), R.Get(th5267, KG.k__name), v_3358);
return V.Undef;
}));
R.Method(_cls5262, false, KG.k__ins, R.Fn("_ins", 1, (V th5268, V e_3360) => {
V ev_3361 = default;
V i_3362 = default;
#line 1512 "platform"
ev_3361 = R.Get(th5268, KG.k__ev);
#line 1512 "platform"
i_3362 = R.Get(ev_3361, KG.k_length);
#line 1512 "platform"
while ((R.Gt(i_3362, ((V)0)) && R.Gt(R.Get(R.GetI(ev_3361, R.Sub(i_3362, ((V)1))), KG.k_t), R.Get(e_3360, KG.k_t))))
{
#line 1512 "platform"
R.PostInc(ref i_3362, -1);
}
#line 1512 "platform"
R.CallM(ev_3361, KG.k_splice, i_3362, ((V)0), e_3360);
#line 1512 "platform"
if (R.Gt(R.Get(ev_3361, KG.k_length), ((V)64)))
{
V now_3363 = default;
V k_3364 = default;
#line 1512 "platform"
now_3363 = R.Get(R.Get(R.Get(th5268, KG.k__n), KG.k_context), KG.k_currentTime);
#line 1512 "platform"
k_3364 = ((V)0);
#line 1512 "platform"
while ((R.Lt(k_3364, R.Sub(R.Get(ev_3361, KG.k_length), ((V)2))) && R.Le(R.Get(R.GetI(ev_3361, R.Add(k_3364, ((V)1))), KG.k_t), now_3363)))
{
#line 1512 "platform"
R.PostInc(ref k_3364, 1);
}
#line 1512 "platform"
if (R.Gt(k_3364, ((V)0)))
{
V base_3365 = default;
#line 1512 "platform"
base_3365 = R.CallM(th5268, KG.k__eval, R.Get(R.GetI(ev_3361, k_3364), KG.k_t));
#line 1512 "platform"
R.CallM(ev_3361, KG.k_splice, ((V)0), k_3364);
#line 1512 "platform"
R.SetI(ev_3361, ((V)0), ((V)JsObject.New().P(KG.k_k, ((V)0)).P(KG.k_v, base_3365).P(KG.k_t, R.Get(R.GetI(ev_3361, ((V)0)), KG.k_t))));
}
}
return V.Undef;
}));
R.Method(_cls5262, false, KG.k__eval, R.Fn("_eval", 1, (V th5269, V t_3366) => {
V ev_3367 = default;
V v_3368 = default;
V pt_3369 = default;
V pv_3370 = default;
#line 1513 "platform"
ev_3367 = R.Get(th5269, KG.k__ev);
#line 1513 "platform"
if (!R.T(R.Get(ev_3367, KG.k_length)))
{
#line 1513 "platform"
return R.Get(th5269, KG.k__v);
}
#line 1513 "platform"
v_3368 = R.Get(th5269, KG.k__v);
pt_3369 = ((V)0);
pv_3370 = R.Get(th5269, KG.k__v);
#line 1513 "platform"
{
V i_3371 = default;
i_3371 = ((V)0);
for (; R.Lt(i_3371, R.Get(ev_3367, KG.k_length)); R.PostInc(ref i_3371, 1))
{
V e_3372 = default;
#line 1513 "platform"
e_3372 = R.GetI(ev_3367, i_3371);
#line 1513 "platform"
if ((R.SEq(R.Get(e_3372, KG.k_k), ((V)1)) || R.SEq(R.Get(e_3372, KG.k_k), ((V)2))))
{
#line 1513 "platform"
if (R.Lt(t_3366, R.Get(e_3372, KG.k_t)))
{
V f_3373 = default;
#line 1513 "platform"
if (R.Lt(t_3366, pt_3369))
{
#line 1513 "platform"
return pv_3370;
}
#line 1513 "platform"
f_3373 = R.Div(R.Sub(t_3366, pt_3369), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)(1.0e-9D)), R.Sub(R.Get(e_3372, KG.k_t), pt_3369)));
#line 1513 "platform"
if (R.SEq(R.Get(e_3372, KG.k_k), ((V)1)))
{
#line 1513 "platform"
return R.Add(pv_3370, R.Mul(R.Sub(R.Get(e_3372, KG.k_v), pv_3370), f_3373));
}
#line 1513 "platform"
if ((R.Le(pv_3370, ((V)0)) || R.Le(R.Get(e_3372, KG.k_v), ((V)0))))
{
#line 1513 "platform"
return pv_3370;
}
#line 1513 "platform"
return R.Mul(pv_3370, R.CallM(GL.c_Math.Get(), KG.k_pow, R.Div(R.Get(e_3372, KG.k_v), pv_3370), f_3373));
}
#line 1513 "platform"
pv_3370 = R.Get(e_3372, KG.k_v);
#line 1513 "platform"
pt_3369 = R.Get(e_3372, KG.k_t);
#line 1513 "platform"
continue;
}
#line 1514 "platform"
if (R.Gt(R.Get(e_3372, KG.k_t), t_3366))
{
#line 1514 "platform"
return pv_3370;
}
#line 1514 "platform"
if (R.SEq(R.Get(e_3372, KG.k_k), ((V)0)))
{
#line 1514 "platform"
pv_3370 = R.Get(e_3372, KG.k_v);
#line 1514 "platform"
pt_3369 = R.Get(e_3372, KG.k_t);
}
else
{
#line 1514 "platform"
if (R.SEq(R.Get(e_3372, KG.k_k), ((V)3)))
{
V nx_3374 = default;
V end_3375 = default;
V vv_3376 = default;
#line 1514 "platform"
nx_3374 = R.GetI(ev_3367, R.Add(i_3371, ((V)1)));
#line 1514 "platform"
end_3375 = ((R.T(nx_3374) && R.Le(R.Get(nx_3374, KG.k_t), t_3366)) ? R.Get(nx_3374, KG.k_t) : t_3366);
#line 1514 "platform"
vv_3376 = R.Add(R.Get(e_3372, KG.k_v), R.Mul(R.Sub(pv_3370, R.Get(e_3372, KG.k_v)), R.CallM(GL.c_Math.Get(), KG.k_exp, R.Div(R.Neg(R.Sub(end_3375, R.Get(e_3372, KG.k_t))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)(0.000001D)), R.Get(e_3372, KG.k_tc))))));
#line 1514 "platform"
if ((R.T(nx_3374) && R.Le(R.Get(nx_3374, KG.k_t), t_3366)))
{
#line 1514 "platform"
pv_3370 = vv_3376;
#line 1514 "platform"
pt_3369 = R.Get(nx_3374, KG.k_t);
#line 1514 "platform"
continue;
}
#line 1514 "platform"
return vv_3376;
}
}
}
}
#line 1514 "platform"
return pv_3370;
return V.Undef;
}));
R.Method(_cls5262, false, KG.k_setValueAtTime, R.Fn("setValueAtTime", 2, (V th5270, V v_3377, V t_3378) => {
#line 1515 "platform"
v_3377 = R.Pos(v_3377);
#line 1515 "platform"
t_3378 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Pos(t_3378));
#line 1515 "platform"
if ((!R.T(R.Call(GL.c_isFinite.Get(), V.Undef, v_3377)) || !R.T(R.Call(GL.c_isFinite.Get(), V.Undef, t_3378))))
{
#line 1515 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"non-finite")));
}
#line 1515 "platform"
R.CallM(th5270, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)0)).P(KG.k_v, v_3377).P(KG.k_t, t_3378)));
#line 1515 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5270, KG.k__n), KG.k__id), R.Get(th5270, KG.k__name), ((V)0), v_3377, t_3378, ((V)0));
#line 1515 "platform"
return th5270;
return V.Undef;
}));
R.Method(_cls5262, false, KG.k_linearRampToValueAtTime, R.Fn("linearRampToValueAtTime", 2, (V th5271, V v_3379, V t_3380) => {
#line 1516 "platform"
v_3379 = R.Pos(v_3379);
#line 1516 "platform"
t_3380 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Pos(t_3380));
#line 1516 "platform"
R.CallM(th5271, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)1)).P(KG.k_v, v_3379).P(KG.k_t, t_3380)));
#line 1516 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5271, KG.k__n), KG.k__id), R.Get(th5271, KG.k__name), ((V)1), v_3379, t_3380, ((V)0));
#line 1516 "platform"
return th5271;
return V.Undef;
}));
R.Method(_cls5262, false, KG.k_exponentialRampToValueAtTime, R.Fn("exponentialRampToValueAtTime", 2, (V th5272, V v_3381, V t_3382) => {
#line 1517 "platform"
v_3381 = R.Pos(v_3381);
#line 1517 "platform"
t_3382 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Pos(t_3382));
#line 1517 "platform"
if (R.SEq(v_3381, ((V)0)))
{
#line 1517 "platform"
throw new JsThrow(R.New(GL.c_RangeError.Get(), ((V)"exponential ramp to 0")));
}
#line 1517 "platform"
R.CallM(th5272, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)2)).P(KG.k_v, v_3381).P(KG.k_t, t_3382)));
#line 1517 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5272, KG.k__n), KG.k__id), R.Get(th5272, KG.k__name), ((V)2), v_3381, t_3382, ((V)0));
#line 1517 "platform"
return th5272;
return V.Undef;
}));
R.Method(_cls5262, false, KG.k_setTargetAtTime, R.Fn("setTargetAtTime", 3, (V th5273, V v_3383, V t_3384, V tc_3385) => {
#line 1518 "platform"
v_3383 = R.Pos(v_3383);
#line 1518 "platform"
t_3384 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Pos(t_3384));
#line 1518 "platform"
tc_3385 = R.Pos(tc_3385);
#line 1518 "platform"
R.CallM(th5273, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)3)).P(KG.k_v, v_3383).P(KG.k_t, t_3384).P(KG.k_tc, tc_3385)));
#line 1518 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5273, KG.k__n), KG.k__id), R.Get(th5273, KG.k__name), ((V)3), v_3383, t_3384, tc_3385);
#line 1518 "platform"
return th5273;
return V.Undef;
}));
R.Method(_cls5262, false, KG.k_setValueCurveAtTime, R.Fn("setValueCurveAtTime", 3, (V th5274, V curve_3386, V t_3387, V d_3388) => {
V n_3389 = default;
#line 1519 "platform"
n_3389 = R.Get(curve_3386, KG.k_length);
#line 1519 "platform"
{
V i_3390 = default;
i_3390 = ((V)0);
for (; R.Lt(i_3390, n_3389); R.PostInc(ref i_3390, 1))
{
#line 1519 "platform"
R.CallM(th5274, KG.k_linearRampToValueAtTime, R.GetI(curve_3386, i_3390), R.Add(t_3387, R.Div(R.Mul(d_3388, i_3390), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(n_3389, ((V)1))))));
}
}
#line 1519 "platform"
return th5274;
return V.Undef;
}));
R.Method(_cls5262, false, KG.k_cancelScheduledValues, R.Fn("cancelScheduledValues", 1, (V th5275, V t_3391) => {
V base_3392 = default;
#line 1520 "platform"
t_3391 = R.Pos(t_3391);
#line 1520 "platform"
base_3392 = R.CallM(th5275, KG.k__eval, t_3391);
#line 1520 "platform"
R.Set(th5275, KG.k__ev, R.CallM(R.Get(th5275, KG.k__ev), KG.k_filter, ((V)R.Fn("", 1, (V _ath5276, V e_3393) => {
return V.Bool(R.Lt(R.Get(e_3393, KG.k_t), t_3391));
}))));
#line 1520 "platform"
if (!R.T(R.Get(R.Get(th5275, KG.k__ev), KG.k_length)))
{
#line 1520 "platform"
R.Set(th5275, KG.k__v, base_3392);
}
#line 1520 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5275, KG.k__n), KG.k__id), R.Get(th5275, KG.k__name), ((V)4), ((V)0), t_3391, ((V)0));
#line 1520 "platform"
return th5275;
return V.Undef;
}));
R.Method(_cls5262, false, KG.k_cancelAndHoldAtTime, R.Fn("cancelAndHoldAtTime", 1, (V th5277, V t_3394) => {
V v_3395 = default;
#line 1521 "platform"
v_3395 = R.CallM(th5277, KG.k__eval, t_3394);
#line 1521 "platform"
R.CallM(th5277, KG.k_cancelScheduledValues, t_3394);
#line 1521 "platform"
R.CallM(th5277, KG.k_setValueAtTime, v_3395, t_3394);
#line 1521 "platform"
return th5277;
return V.Undef;
}));
R.Method(_cls5262, false, KG.k_connect, R.Fn("connect", 0, (V th5278) => {
return V.Undef;
}));
AudioParam_357 = _cls5262;
}
#line 1523 "platform"
{
V _par5279 = EventTarget_93;
JsFunction _cls5279 = R.Class(R.Fn("AudioNode", 3, (V th5280, V[] args5280) => {
V _t5281 = default;
V ctx_3396 = default;
V kind_3397 = default;
V args_3398 = default;
ctx_3396 = R.Arg(args5280, 0);
kind_3397 = R.Arg(args5280, 1);
args_3398 = R.Arg(args5280, 2);
#line 1523 "platform"
R.SuperCall(_par5279, th5280);
#line 1523 "platform"
R.Set(th5280, KG.k_context, ctx_3396);
#line 1523 "platform"
R.Set(th5280, KG.k__id, R.PostInc(ref __audioSeq_354, 1));
#line 1523 "platform"
R.Set(th5280, KG.k__kind, kind_3397);
#line 1523 "platform"
R.Set(th5280, KG.k_numberOfInputs, ((V)1));
#line 1523 "platform"
R.Set(th5280, KG.k_numberOfOutputs, ((V)1));
#line 1523 "platform"
R.Set(th5280, KG.k_channelCount, ((V)2));
#line 1523 "platform"
R.Call(__acmd_356, V.Undef, ((V)"new"), R.Get(th5280, KG.k__id), kind_3397, (R.T(_t5281 = args_3398) ? _t5281 : V.Null));
return V.Undef;
}), _par5279);
R.Method(_cls5279, false, KG.k_connect, R.Fn("connect", 3, (V th5282, V dst_3399, V out_3400, V inp_3401) => {
#line 1524 "platform"
if (R.InstOf(dst_3399, AudioParam_357))
{
#line 1524 "platform"
R.Call(__acmd_356, V.Undef, ((V)"con"), R.Get(th5282, KG.k__id), R.Get(R.Get(dst_3399, KG.k__n), KG.k__id), R.Get(dst_3399, KG.k__name));
#line 1524 "platform"
return V.Undef;
}
#line 1524 "platform"
if ((!R.T(dst_3399) || (R.Get(dst_3399, KG.k__id)).IsUndef))
{
#line 1524 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"connect target")));
}
#line 1524 "platform"
R.Call(__acmd_356, V.Undef, ((V)"con"), R.Get(th5282, KG.k__id), R.Get(dst_3399, KG.k__id), V.Null);
#line 1524 "platform"
return dst_3399;
return V.Undef;
}));
R.Method(_cls5279, false, KG.k_disconnect, R.Fn("disconnect", 1, (V th5283, V dst_3402) => {
#line 1525 "platform"
if (((dst_3402).IsUndef || R.SEq(((V)R.TypeOf(dst_3402)), ((V)"number"))))
{
#line 1525 "platform"
R.Call(__acmd_356, V.Undef, ((V)"dis"), R.Get(th5283, KG.k__id), V.Null, V.Null);
}
else
{
#line 1525 "platform"
if (R.InstOf(dst_3402, AudioParam_357))
{
#line 1525 "platform"
R.Call(__acmd_356, V.Undef, ((V)"dis"), R.Get(th5283, KG.k__id), R.Get(R.Get(dst_3402, KG.k__n), KG.k__id), R.Get(dst_3402, KG.k__name));
}
else
{
#line 1525 "platform"
R.Call(__acmd_356, V.Undef, ((V)"dis"), R.Get(th5283, KG.k__id), R.Get(dst_3402, KG.k__id), V.Null);
}
}
return V.Undef;
}));
AudioNode_358 = _cls5279;
}
#line 1526 "platform"
{
V _par5284 = AudioNode_358;
JsFunction _cls5284 = R.Class(R.Fn("GainNode", 1, (V th5285, V[] args5285) => {
V ctx_3403 = default;
ctx_3403 = R.Arg(args5285, 0);
#line 1526 "platform"
R.SuperCall(_par5284, th5285, ctx_3403, ((V)"gain"));
#line 1526 "platform"
R.Set(th5285, KG.k_gain, R.New(AudioParam_357, th5285, ((V)"gain"), ((V)1)));
return V.Undef;
}), _par5284);
GainNode_359 = _cls5284;
}
#line 1527 "platform"
{
V _par5286 = AudioNode_358;
JsFunction _cls5286 = R.Class(R.Fn("OscillatorNode", 1, (V th5287, V[] args5287) => {
V ctx_3404 = default;
ctx_3404 = R.Arg(args5287, 0);
#line 1527 "platform"
R.SuperCall(_par5286, th5287, ctx_3404, ((V)"osc"));
#line 1527 "platform"
R.Set(th5287, KG.k_frequency, R.New(AudioParam_357, th5287, ((V)"frequency"), ((V)440)));
#line 1527 "platform"
R.Set(th5287, KG.k_detune, R.New(AudioParam_357, th5287, ((V)"detune"), ((V)0)));
#line 1527 "platform"
R.Set(th5287, KG.k__type, ((V)"sine"));
#line 1527 "platform"
R.Set(th5287, KG.k_onended, V.Null);
return V.Undef;
}), _par5286);
R.Getter(_cls5286, false, KG.k_type, R.Fn("get type", 0, (V th5288) => {
#line 1528 "platform"
return R.Get(th5288, KG.k__type);
return V.Undef;
}));
R.Setter(_cls5286, false, KG.k_type, R.Fn("set type", 1, (V th5289, V v_3405) => {
#line 1528 "platform"
if (!R.T(R.CallM(((V)R.Re("^(sine|square|sawtooth|triangle)$", "")), KG.k_test, v_3405)))
{
#line 1528 "platform"
return V.Undef;
}
#line 1528 "platform"
R.Set(th5289, KG.k__type, v_3405);
#line 1528 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5289, KG.k__id), ((V)"type"), v_3405);
return V.Undef;
}));
R.Method(_cls5286, false, KG.k_setPeriodicWave, R.Fn("setPeriodicWave", 0, (V th5290) => {
return V.Undef;
}));
R.Method(_cls5286, false, KG.k_start, R.Fn("start", 1, (V th5291, V t_3406) => {
V _t5292 = default;
#line 1530 "platform"
if (R.T(R.Get(th5291, KG.k__st)))
{
#line 1530 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"already started"), ((V)"InvalidStateError")));
}
#line 1530 "platform"
R.Set(th5291, KG.k__st, V.True);
#line 1530 "platform"
R.Call(__acmd_356, V.Undef, ((V)"start"), R.Get(th5291, KG.k__id), (R.T(_t5292 = R.Pos(t_3406)) ? _t5292 : ((V)0)), ((V)0), ((V)(-1)));
#line 1530 "platform"
R.CallM(__audioEnd_371, KG.k_set, R.Get(th5291, KG.k__id), th5291);
return V.Undef;
}));
R.Method(_cls5286, false, KG.k_stop, R.Fn("stop", 1, (V th5293, V t_3407) => {
V _t5294 = default;
#line 1531 "platform"
if (!R.T(R.Get(th5293, KG.k__st)))
{
#line 1531 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"not started"), ((V)"InvalidStateError")));
}
#line 1531 "platform"
R.Call(__acmd_356, V.Undef, ((V)"stop"), R.Get(th5293, KG.k__id), (R.T(_t5294 = R.Pos(t_3407)) ? _t5294 : ((V)0)));
return V.Undef;
}));
OscillatorNode_360 = _cls5286;
}
#line 1532 "platform"
{
V _par5295 = AudioNode_358;
JsFunction _cls5295 = R.Class(R.Fn("BiquadFilterNode", 1, (V th5296, V[] args5296) => {
V ctx_3408 = default;
ctx_3408 = R.Arg(args5296, 0);
#line 1532 "platform"
R.SuperCall(_par5295, th5296, ctx_3408, ((V)"biquad"));
#line 1532 "platform"
R.Set(th5296, KG.k_frequency, R.New(AudioParam_357, th5296, ((V)"frequency"), ((V)350)));
#line 1532 "platform"
R.Set(th5296, KG.k_Q, R.New(AudioParam_357, th5296, ((V)"Q"), ((V)1)));
#line 1532 "platform"
R.Set(th5296, KG.k_gain, R.New(AudioParam_357, th5296, ((V)"gain"), ((V)0)));
#line 1532 "platform"
R.Set(th5296, KG.k_detune, R.New(AudioParam_357, th5296, ((V)"detune"), ((V)0)));
#line 1532 "platform"
R.Set(th5296, KG.k__type, ((V)"lowpass"));
return V.Undef;
}), _par5295);
R.Getter(_cls5295, false, KG.k_type, R.Fn("get type", 0, (V th5297) => {
#line 1533 "platform"
return R.Get(th5297, KG.k__type);
return V.Undef;
}));
R.Setter(_cls5295, false, KG.k_type, R.Fn("set type", 1, (V th5298, V v_3409) => {
#line 1533 "platform"
R.Set(th5298, KG.k__type, v_3409);
#line 1533 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5298, KG.k__id), ((V)"type"), v_3409);
return V.Undef;
}));
R.Method(_cls5295, false, KG.k_getFrequencyResponse, R.Fn("getFrequencyResponse", 0, (V th5299) => {
return V.Undef;
}));
BiquadFilterNode_361 = _cls5295;
}
#line 1534 "platform"
{
V _par5300 = AudioNode_358;
JsFunction _cls5300 = R.Class(R.Fn("DynamicsCompressorNode", 1, (V th5301, V[] args5301) => {
V ctx_3410 = default;
ctx_3410 = R.Arg(args5301, 0);
#line 1534 "platform"
R.SuperCall(_par5300, th5301, ctx_3410, ((V)"comp"));
#line 1534 "platform"
R.Set(th5301, KG.k_threshold, R.New(AudioParam_357, th5301, ((V)"threshold"), ((V)(-24))));
#line 1534 "platform"
R.Set(th5301, KG.k_knee, R.New(AudioParam_357, th5301, ((V)"knee"), ((V)30)));
#line 1534 "platform"
R.Set(th5301, KG.k_ratio, R.New(AudioParam_357, th5301, ((V)"ratio"), ((V)12)));
#line 1534 "platform"
R.Set(th5301, KG.k_attack, R.New(AudioParam_357, th5301, ((V)"attack"), ((V)(0.003D))));
#line 1534 "platform"
R.Set(th5301, KG.k_release, R.New(AudioParam_357, th5301, ((V)"release"), ((V)(0.25D))));
#line 1534 "platform"
R.Set(th5301, KG.k_reduction, ((V)0));
return V.Undef;
}), _par5300);
DynamicsCompressorNode_362 = _cls5300;
}
#line 1535 "platform"
{
V _par5302 = AudioNode_358;
JsFunction _cls5302 = R.Class(R.Fn("StereoPannerNode", 1, (V th5303, V[] args5303) => {
V ctx_3411 = default;
ctx_3411 = R.Arg(args5303, 0);
#line 1535 "platform"
R.SuperCall(_par5302, th5303, ctx_3411, ((V)"pan"));
#line 1535 "platform"
R.Set(th5303, KG.k_pan, R.New(AudioParam_357, th5303, ((V)"pan"), ((V)0)));
return V.Undef;
}), _par5302);
StereoPannerNode_363 = _cls5302;
}
#line 1536 "platform"
{
V _par5304 = AudioNode_358;
JsFunction _cls5304 = R.Class(R.Fn("DelayNode", 2, (V th5305, V[] args5305) => {
V _t5306 = default;
V ctx_3412 = default;
V max_3413 = default;
ctx_3412 = R.Arg(args5305, 0);
max_3413 = R.Arg(args5305, 1);
#line 1536 "platform"
R.SuperCall(_par5304, th5305, ctx_3412, ((V)"delay"), ((V)R.Arr((R.T(_t5306 = max_3413) ? _t5306 : ((V)1)))));
#line 1536 "platform"
R.Set(th5305, KG.k_delayTime, R.New(AudioParam_357, th5305, ((V)"delayTime"), ((V)0)));
return V.Undef;
}), _par5304);
DelayNode_364 = _cls5304;
}
#line 1537 "platform"
{
V _par5307 = AudioNode_358;
JsFunction _cls5307 = R.Class(R.Fn("WaveShaperNode", 1, (V th5308, V[] args5308) => {
V ctx_3414 = default;
ctx_3414 = R.Arg(args5308, 0);
#line 1537 "platform"
R.SuperCall(_par5307, th5308, ctx_3414, ((V)"shaper"));
#line 1537 "platform"
R.Set(th5308, KG.k__curve, V.Null);
#line 1537 "platform"
R.Set(th5308, KG.k_oversample, ((V)"none"));
return V.Undef;
}), _par5307);
R.Getter(_cls5307, false, KG.k_curve, R.Fn("get curve", 0, (V th5309) => {
#line 1537 "platform"
return R.Get(th5309, KG.k__curve);
return V.Undef;
}));
R.Setter(_cls5307, false, KG.k_curve, R.Fn("set curve", 1, (V th5310, V c_3415) => {
#line 1537 "platform"
R.Set(th5310, KG.k__curve, c_3415);
#line 1537 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5310, KG.k__id), ((V)"curve"), (R.T(c_3415) ? R.CallM(GL.c_Array.Get(), KG.k_from, c_3415) : V.Null));
return V.Undef;
}));
WaveShaperNode_365 = _cls5307;
}
#line 1538 "platform"
{
V _par5311 = AudioNode_358;
JsFunction _cls5311 = R.Class(R.Fn("ConvolverNode", 1, (V th5312, V[] args5312) => {
V ctx_3416 = default;
ctx_3416 = R.Arg(args5312, 0);
#line 1538 "platform"
R.SuperCall(_par5311, th5312, ctx_3416, ((V)"gain"));
#line 1538 "platform"
R.Set(th5312, KG.k_buffer, V.Null);
#line 1538 "platform"
R.Set(th5312, KG.k_normalize, V.True);
return V.Undef;
}), _par5311);
ConvolverNode_366 = _cls5311;
}
#line 1539 "platform"
{
V _par5313 = AudioNode_358;
JsFunction _cls5313 = R.Class(R.Fn("AnalyserNode", 1, (V th5314, V[] args5314) => {
V ctx_3417 = default;
ctx_3417 = R.Arg(args5314, 0);
#line 1539 "platform"
R.SuperCall(_par5313, th5314, ctx_3417, ((V)"gain"));
#line 1539 "platform"
R.Set(th5314, KG.k_fftSize, ((V)2048));
#line 1539 "platform"
R.Set(th5314, KG.k_frequencyBinCount, ((V)1024));
return V.Undef;
}), _par5313);
R.Method(_cls5313, false, KG.k_getByteFrequencyData, R.Fn("getByteFrequencyData", 1, (V th5315, V a_3418) => {
#line 1539 "platform"
R.CallM(a_3418, KG.k_fill, ((V)0));
return V.Undef;
}));
R.Method(_cls5313, false, KG.k_getFloatTimeDomainData, R.Fn("getFloatTimeDomainData", 1, (V th5316, V a_3419) => {
#line 1539 "platform"
R.CallM(a_3419, KG.k_fill, ((V)0));
return V.Undef;
}));
R.Method(_cls5313, false, KG.k_getByteTimeDomainData, R.Fn("getByteTimeDomainData", 1, (V th5317, V a_3420) => {
#line 1539 "platform"
R.CallM(a_3420, KG.k_fill, ((V)128));
return V.Undef;
}));
AnalyserNode_367 = _cls5313;
}
#line 1540 "platform"
{
V _par5318 = V.Undef;
JsFunction _cls5318 = R.Class(R.Fn("AudioBuffer", 1, (V th5319, V[] args5319) => {
V _t5320 = default, _t5321 = default;
V o_3421 = default;
o_3421 = R.Arg(args5319, 0);
#line 1540 "platform"
R.Set(th5319, KG.k_numberOfChannels, (R.T(_t5320 = R.Get(o_3421, KG.k_numberOfChannels)) ? _t5320 : ((V)1)));
#line 1540 "platform"
R.Set(th5319, KG.k_length, R.BitOr(R.Get(o_3421, KG.k_length), ((V)0)));
#line 1540 "platform"
R.Set(th5319, KG.k_sampleRate, (R.T(_t5321 = R.Get(o_3421, KG.k_sampleRate)) ? _t5321 : ((V)48000)));
#line 1540 "platform"
R.Set(th5319, KG.k_duration, R.Div(R.Get(th5319, KG.k_length), R.Get(th5319, KG.k_sampleRate)));
#line 1540 "platform"
R.Set(th5319, KG.k__ch, ((V)R.Arr()));
#line 1540 "platform"
{
V i_3422 = default;
i_3422 = ((V)0);
for (; R.Lt(i_3422, R.Get(th5319, KG.k_numberOfChannels)); R.PostInc(ref i_3422, 1))
{
#line 1540 "platform"
R.CallM(R.Get(th5319, KG.k__ch), KG.k_push, R.New(GL.c_Float32Array.Get(), R.Get(th5319, KG.k_length)));
}
}
#line 1540 "platform"
R.Set(th5319, KG.k__id, ((V)0));
#line 1540 "platform"
R.Set(th5319, KG.k__dirty, V.True);
return V.Undef;
}), _par5318);
R.Method(_cls5318, false, KG.k_getChannelData, R.Fn("getChannelData", 1, (V th5322, V i_3423) => {
#line 1541 "platform"
R.Set(th5322, KG.k__dirty, V.True);
#line 1541 "platform"
return R.GetI(R.Get(th5322, KG.k__ch), i_3423);
return V.Undef;
}));
R.Method(_cls5318, false, KG.k_copyToChannel, R.Fn("copyToChannel", 3, (V th5323, V src_3424, V i_3425, V o_3426) => {
V _t5324 = default;
#line 1541 "platform"
R.CallM(R.GetI(R.Get(th5323, KG.k__ch), i_3425), KG.k_set, src_3424, (R.T(_t5324 = o_3426) ? _t5324 : ((V)0)));
#line 1541 "platform"
R.Set(th5323, KG.k__dirty, V.True);
return V.Undef;
}));
R.Method(_cls5318, false, KG.k_copyFromChannel, R.Fn("copyFromChannel", 3, (V th5325, V dst_3427, V i_3428, V o_3429) => {
V _t5326 = default, _t5327 = default;
#line 1541 "platform"
R.CallM(dst_3427, KG.k_set, R.CallM(R.GetI(R.Get(th5325, KG.k__ch), i_3428), KG.k_subarray, (R.T(_t5326 = o_3429) ? _t5326 : ((V)0)), R.Add((R.T(_t5327 = o_3429) ? _t5327 : ((V)0)), R.Get(dst_3427, KG.k_length))));
return V.Undef;
}));
R.Method(_cls5318, false, KG.k__upload, R.Fn("_upload", 0, (V th5328) => {
#line 1542 "platform"
if (R.T(R.Get(th5328, KG.k__native)))
{
#line 1542 "platform"
return R.Get(th5328, KG.k__id);
}
#line 1542 "platform"
if (!R.T(R.Get(th5328, KG.k__id)))
{
#line 1542 "platform"
R.Set(th5328, KG.k__id, R.PostInc(ref __audioSeq_354, 1));
}
#line 1542 "platform"
if (R.T(R.Get(th5328, KG.k__dirty)))
{
V all_3430 = default;
#line 1542 "platform"
R.Set(th5328, KG.k__dirty, V.False);
#line 1542 "platform"
R.Call(__aflush_355, V.Undef);
#line 1542 "platform"
all_3430 = R.New(GL.c_Float32Array.Get(), R.Mul(R.Get(th5328, KG.k_length), R.Get(th5328, KG.k_numberOfChannels)));
#line 1542 "platform"
{
V c_3431 = default;
c_3431 = ((V)0);
for (; R.Lt(c_3431, R.Get(th5328, KG.k_numberOfChannels)); R.PostInc(ref c_3431, 1))
{
#line 1542 "platform"
R.CallM(all_3430, KG.k_set, R.GetI(R.Get(th5328, KG.k__ch), c_3431), R.Mul(c_3431, R.Get(th5328, KG.k_length)));
}
}
#line 1542 "platform"
R.CallM(__H_1, KG.k_audioBuffer, R.Get(th5328, KG.k__id), R.Get(th5328, KG.k_numberOfChannels), R.Get(th5328, KG.k_length), R.Get(th5328, KG.k_sampleRate), R.Get(all_3430, KG.k_buffer));
}
#line 1542 "platform"
return R.Get(th5328, KG.k__id);
return V.Undef;
}));
AudioBuffer_368 = _cls5318;
}
#line 1543 "platform"
{
V _par5329 = AudioNode_358;
JsFunction _cls5329 = R.Class(R.Fn("AudioBufferSourceNode", 1, (V th5330, V[] args5330) => {
V ctx_3432 = default;
ctx_3432 = R.Arg(args5330, 0);
#line 1543 "platform"
R.SuperCall(_par5329, th5330, ctx_3432, ((V)"src"));
#line 1543 "platform"
R.Set(th5330, KG.k_playbackRate, R.New(AudioParam_357, th5330, ((V)"playbackRate"), ((V)1)));
#line 1543 "platform"
R.Set(th5330, KG.k_detune, R.New(AudioParam_357, th5330, ((V)"detune"), ((V)0)));
#line 1543 "platform"
R.Set(th5330, KG.k__buf, V.Null);
#line 1543 "platform"
R.Set(th5330, KG.k__loop, V.False);
#line 1543 "platform"
R.Set(th5330, KG.k_loopStart, ((V)0));
#line 1543 "platform"
R.Set(th5330, KG.k_loopEnd, ((V)0));
#line 1543 "platform"
R.Set(th5330, KG.k_onended, V.Null);
return V.Undef;
}), _par5329);
R.Getter(_cls5329, false, KG.k_buffer, R.Fn("get buffer", 0, (V th5331) => {
#line 1544 "platform"
return R.Get(th5331, KG.k__buf);
return V.Undef;
}));
R.Setter(_cls5329, false, KG.k_buffer, R.Fn("set buffer", 1, (V th5332, V b_3433) => {
#line 1544 "platform"
R.Set(th5332, KG.k__buf, b_3433);
return V.Undef;
}));
R.Getter(_cls5329, false, KG.k_loop, R.Fn("get loop", 0, (V th5333) => {
#line 1545 "platform"
return R.Get(th5333, KG.k__loop);
return V.Undef;
}));
R.Setter(_cls5329, false, KG.k_loop, R.Fn("set loop", 1, (V th5334, V v_3434) => {
#line 1545 "platform"
R.Set(th5334, KG.k__loop, V.Bool(!!R.T(v_3434)));
#line 1545 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5334, KG.k__id), ((V)"loop"), R.Get(th5334, KG.k__loop));
return V.Undef;
}));
R.Method(_cls5329, false, KG.k_start, R.Fn("start", 3, (V th5335, V t_3435, V off_3436, V dur_3437) => {
V _t5336 = default, _t5337 = default;
#line 1546 "platform"
if (R.T(R.Get(th5335, KG.k__st)))
{
#line 1546 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"already started"), ((V)"InvalidStateError")));
}
#line 1546 "platform"
R.Set(th5335, KG.k__st, V.True);
#line 1546 "platform"
if (R.T(R.Get(th5335, KG.k__buf)))
{
V id_3438 = default;
#line 1546 "platform"
id_3438 = R.CallM(R.Get(th5335, KG.k__buf), KG.k__upload);
#line 1546 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5335, KG.k__id), ((V)"buffer"), id_3438);
}
#line 1546 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5335, KG.k__id), ((V)"loopRange"), ((V)R.Arr(R.Get(th5335, KG.k_loopStart), R.Get(th5335, KG.k_loopEnd))));
#line 1546 "platform"
R.Call(__acmd_356, V.Undef, ((V)"start"), R.Get(th5335, KG.k__id), (R.T(_t5336 = R.Pos(t_3435)) ? _t5336 : ((V)0)), (R.T(_t5337 = R.Pos(off_3436)) ? _t5337 : ((V)0)), ((dur_3437).IsUndef ? ((V)(-1)) : R.Pos(dur_3437)));
#line 1546 "platform"
R.CallM(__audioEnd_371, KG.k_set, R.Get(th5335, KG.k__id), th5335);
return V.Undef;
}));
R.Method(_cls5329, false, KG.k_stop, R.Fn("stop", 1, (V th5338, V t_3439) => {
V _t5339 = default;
#line 1547 "platform"
if (!R.T(R.Get(th5338, KG.k__st)))
{
#line 1547 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"not started"), ((V)"InvalidStateError")));
}
#line 1547 "platform"
R.Call(__acmd_356, V.Undef, ((V)"stop"), R.Get(th5338, KG.k__id), (R.T(_t5339 = R.Pos(t_3439)) ? _t5339 : ((V)0)));
return V.Undef;
}));
AudioBufferSourceNode_369 = _cls5329;
}
#line 1548 "platform"
{
V _par5340 = AudioNode_358;
JsFunction _cls5340 = R.Class(R.Fn("MediaElementAudioSourceNode", 2, (V th5341, V[] args5341) => {
V ctx_3440 = default;
V o_3441 = default;
V el_3442 = default;
ctx_3440 = R.Arg(args5341, 0);
o_3441 = R.Arg(args5341, 1);
#line 1548 "platform"
el_3442 = R.Get(o_3441, KG.k_mediaElement);
#line 1548 "platform"
if (R.T(R.Get(el_3442, KG.k__srcNode)))
{
#line 1548 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"already connected"), ((V)"InvalidStateError")));
}
#line 1548 "platform"
R.SuperCall(_par5340, th5341, ctx_3440, ((V)"media"), ((V)R.Arr(R.Get(el_3442, KG.k__mid))));
#line 1548 "platform"
R.Set(th5341, KG.k_mediaElement, el_3442);
#line 1548 "platform"
R.Set(el_3442, KG.k__srcNode, th5341);
return V.Undef;
}), _par5340);
MediaElementAudioSourceNode_370 = _cls5340;
}
#line 1549 "platform"
__audioEnd_371 = R.New(GL.c_Map.Get());
#line 1550 "platform"
{
V _par5342 = EventTarget_93;
JsFunction _cls5342 = R.Class(R.Fn("BaseAudioContext", 0, (V th5342, V[] a5342) => { R.SuperCall(_par5342, th5342, a5342); return V.Undef; }), _par5342);
BaseAudioContext_372 = _cls5342;
}
#line 1551 "platform"
__actx_373 = V.Null;
#line 1552 "platform"
{
V _par5343 = BaseAudioContext_372;
JsFunction _cls5343 = R.Class(R.Fn("AudioContext", 0, (V th5344, V[] args5344) => {
#line 1552 "platform"
R.SuperCall(_par5343, th5344);
#line 1552 "platform"
R.Set(th5344, KG.k__state, ((V)"suspended"));
#line 1552 "platform"
R.Set(th5344, KG.k_sampleRate, R.CallM(__H_1, KG.k_audioRate));
#line 1552 "platform"
R.Set(th5344, KG.k_destination, ((V)JsObject.New().P(KG.k__id, ((V)0)).P(KG.k_context, th5344).P(KG.k_maxChannelCount, ((V)2)).P(KG.k_channelCount, ((V)2))));
#line 1552 "platform"
R.Set(th5344, KG.k_listener, ((V)JsObject.New()));
#line 1552 "platform"
R.Set(th5344, KG.k_baseLatency, ((V)(0.01D)));
#line 1552 "platform"
R.Set(th5344, KG.k_outputLatency, ((V)(0.02D)));
#line 1552 "platform"
R.Set(th5344, KG.k_onstatechange, V.Null);
#line 1552 "platform"
__actx_373 = th5344;
#line 1552 "platform"
R.Call(__acmd_356, V.Undef, ((V)"ctx"), ((V)1));
#line 1553 "platform"
R.CallM(th5344, KG.k__setState, ((V)"running"));
return V.Undef;
}), _par5343);
R.Getter(_cls5343, false, KG.k_state, R.Fn("get state", 0, (V th5345) => {
#line 1554 "platform"
return R.Get(th5345, KG.k__state);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k__setState, R.Fn("_setState", 1, (V th5346, V s_3443) => {
#line 1554 "platform"
if (R.SEq(R.Get(th5346, KG.k__state), s_3443))
{
#line 1554 "platform"
return V.Undef;
}
#line 1554 "platform"
R.Set(th5346, KG.k__state, s_3443);
#line 1554 "platform"
R.Call(__acmd_356, V.Undef, ((V)"state"), s_3443);
#line 1554 "platform"
try
{
#line 1554 "platform"
R.CallM(th5346, KG.k_dispatchEvent, R.New(Event_78, ((V)"statechange")));
#line 1554 "platform"
if (R.T(R.Get(th5346, KG.k_onstatechange)))
{
#line 1554 "platform"
R.CallM(th5346, KG.k_onstatechange);
}
}
catch (Exception _ex5347)
{
V e_3444 = R.Caught(_ex5347);
}
return V.Undef;
}));
R.Getter(_cls5343, false, KG.k_currentTime, R.Fn("get currentTime", 0, (V th5348) => {
#line 1555 "platform"
return R.CallM(__H_1, KG.k_audioTime);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_resume, R.Fn("resume", 0, (V th5349) => {
#line 1556 "platform"
if (R.SNe(R.Get(th5349, KG.k__state), ((V)"closed")))
{
#line 1556 "platform"
R.CallM(th5349, KG.k__setState, ((V)"running"));
}
#line 1556 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_suspend, R.Fn("suspend", 0, (V th5350) => {
#line 1556 "platform"
if (R.SNe(R.Get(th5350, KG.k__state), ((V)"closed")))
{
#line 1556 "platform"
R.CallM(th5350, KG.k__setState, ((V)"suspended"));
}
#line 1556 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_close, R.Fn("close", 0, (V th5351) => {
#line 1556 "platform"
R.CallM(th5351, KG.k__setState, ((V)"closed"));
#line 1556 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createGain, R.Fn("createGain", 0, (V th5352) => {
#line 1557 "platform"
return R.New(GainNode_359, th5352);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createOscillator, R.Fn("createOscillator", 0, (V th5353) => {
#line 1557 "platform"
return R.New(OscillatorNode_360, th5353);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createBiquadFilter, R.Fn("createBiquadFilter", 0, (V th5354) => {
#line 1557 "platform"
return R.New(BiquadFilterNode_361, th5354);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createDynamicsCompressor, R.Fn("createDynamicsCompressor", 0, (V th5355) => {
#line 1557 "platform"
return R.New(DynamicsCompressorNode_362, th5355);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createStereoPanner, R.Fn("createStereoPanner", 0, (V th5356) => {
#line 1557 "platform"
return R.New(StereoPannerNode_363, th5356);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createDelay, R.Fn("createDelay", 1, (V th5357, V m_3445) => {
#line 1557 "platform"
return R.New(DelayNode_364, th5357, m_3445);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createWaveShaper, R.Fn("createWaveShaper", 0, (V th5358) => {
#line 1557 "platform"
return R.New(WaveShaperNode_365, th5358);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createConvolver, R.Fn("createConvolver", 0, (V th5359) => {
#line 1557 "platform"
return R.New(ConvolverNode_366, th5359);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createAnalyser, R.Fn("createAnalyser", 0, (V th5360) => {
#line 1557 "platform"
return R.New(AnalyserNode_367, th5360);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createBufferSource, R.Fn("createBufferSource", 0, (V th5361) => {
#line 1558 "platform"
return R.New(AudioBufferSourceNode_369, th5361);
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createBuffer, R.Fn("createBuffer", 3, (V th5362, V ch_3446, V len_3447, V sr_3448) => {
#line 1558 "platform"
return R.New(AudioBuffer_368, ((V)JsObject.New().P(KG.k_numberOfChannels, ch_3446).P(KG.k_length, len_3447).P(KG.k_sampleRate, sr_3448)));
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createMediaElementSource, R.Fn("createMediaElementSource", 1, (V th5363, V el_3449) => {
#line 1558 "platform"
return R.New(MediaElementAudioSourceNode_370, th5363, ((V)JsObject.New().P(KG.k_mediaElement, el_3449)));
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_createPeriodicWave, R.Fn("createPeriodicWave", 0, (V th5364) => {
#line 1559 "platform"
return ((V)JsObject.New());
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_getOutputTimestamp, R.Fn("getOutputTimestamp", 0, (V th5365) => {
#line 1560 "platform"
return ((V)JsObject.New().P(KG.k_contextTime, R.Get(th5365, KG.k_currentTime)).P(KG.k_performanceTime, R.CallM(GL.c_performance.Get(), KG.k_now)));
return V.Undef;
}));
R.Method(_cls5343, false, KG.k_decodeAudioData, R.Fn("decodeAudioData", 3, (V th5366, V ab_3450, V ok_3451, V err_3452) => {
#line 1561 "platform"
return R.New(GL.c_Promise.Get(), ((V)R.Fn("", 2, (V _ath5367, V res_3453, V rej_3454) => {
#line 1561 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5368) => {
V meta_3455 = default;
V p_3456 = default;
V b_3457 = default;
#line 1561 "platform"
meta_3455 = V.Null;
#line 1561 "platform"
try
{
V u_3458 = default;
#line 1561 "platform"
R.Call(__aflush_355, V.Undef);
#line 1561 "platform"
u_3458 = (R.InstOf(ab_3450, GL.c_ArrayBuffer.Get()) ? ab_3450 : R.Get(ab_3450, KG.k_buffer));
#line 1561 "platform"
meta_3455 = R.CallM(__H_1, KG.k_decodeAudio, u_3458);
}
catch (Exception _ex5369)
{
V e_3459 = R.Caught(_ex5369);
#line 1561 "platform"
meta_3455 = V.Null;
}
#line 1562 "platform"
if (!R.T(meta_3455))
{
V ex_3460 = default;
#line 1562 "platform"
ex_3460 = R.New(DOMException_77, ((V)"Unable to decode audio data"), ((V)"EncodingError"));
#line 1562 "platform"
if (R.T(err_3452))
{
#line 1562 "platform"
R.Call(err_3452, V.Undef, ex_3460);
}
#line 1562 "platform"
R.Call(rej_3454, V.Undef, ex_3460);
#line 1562 "platform"
return V.Undef;
}
#line 1562 "platform"
p_3456 = R.CallM(meta_3455, KG.k_split, ((V)","));
#line 1562 "platform"
b_3457 = R.New(AudioBuffer_368, ((V)JsObject.New().P(KG.k_numberOfChannels, R.Pos(R.GetI(p_3456, ((V)1)))).P(KG.k_length, R.Pos(R.GetI(p_3456, ((V)2)))).P(KG.k_sampleRate, R.Pos(R.GetI(p_3456, ((V)3))))));
#line 1562 "platform"
R.Set(b_3457, KG.k__id, R.Pos(R.GetI(p_3456, ((V)0))));
#line 1562 "platform"
R.Set(b_3457, KG.k__native, V.True);
#line 1562 "platform"
R.Set(b_3457, KG.k__dirty, V.False);
#line 1562 "platform"
if (R.T(ok_3451))
{
#line 1562 "platform"
R.Call(ok_3451, V.Undef, b_3457);
}
#line 1562 "platform"
R.Call(res_3453, V.Undef, b_3457);
return V.Undef;
})), ((V)0));
return V.Undef;
})));
return V.Undef;
}));
AudioContext_374 = _cls5343;
}
#line 1563 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioContext, AudioContext_374);
#line 1563 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_webkitAudioContext, AudioContext_374);
#line 1563 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioParam, AudioParam_357);
#line 1563 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioNode, AudioNode_358);
#line 1563 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_GainNode, GainNode_359);
#line 1563 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioBuffer, AudioBuffer_368);
#line 1563 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_OscillatorNode, OscillatorNode_360);
#line 1563 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioBufferSourceNode, AudioBufferSourceNode_369);
#line 1563 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_BiquadFilterNode, BiquadFilterNode_361);
#line 1564 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_OfflineAudioContext, V.Undef);
#line 1566 "platform"
__media_375 = R.New(GL.c_Map.Get());
#line 1566 "platform"
__mediaSeq_376 = ((V)1);
#line 1567 "platform"
{
V _par5370 = HTMLElement_111;
JsFunction _cls5370 = R.Class(R.Fn("HTMLMediaElement", 1, (V th5371, V[] args5371) => {
V tag_3461 = default;
tag_3461 = R.Arg(args5371, 0);
#line 1567 "platform"
R.SuperCall(_par5370, th5371, tag_3461);
#line 1567 "platform"
R.Set(th5371, KG.k__mid, R.PostInc(ref __mediaSeq_376, 1));
#line 1567 "platform"
R.CallM(__media_375, KG.k_set, R.Get(th5371, KG.k__mid), R.New(GL.c_WeakRef.Get(), th5371));
#line 1567 "platform"
R.Set(th5371, KG.k__paused, V.True);
#line 1567 "platform"
R.Set(th5371, KG.k__ended, V.False);
#line 1567 "platform"
R.Set(th5371, KG.k__ct, ((V)0));
#line 1567 "platform"
R.Set(th5371, KG.k__dur, V.NaN);
#line 1567 "platform"
R.Set(th5371, KG.k__vol, ((V)1));
#line 1567 "platform"
R.Set(th5371, KG.k__loop, V.False);
#line 1567 "platform"
R.Set(th5371, KG.k__muted, V.False);
#line 1567 "platform"
R.Set(th5371, KG.k__rate, ((V)1));
#line 1567 "platform"
R.Set(th5371, KG.k_readyState, ((V)0));
#line 1567 "platform"
R.Set(th5371, KG.k_preload, ((V)"auto"));
#line 1567 "platform"
R.Set(th5371, KG.k_autoplay, V.False);
#line 1567 "platform"
R.Set(th5371, KG.k_crossOrigin, V.Null);
#line 1567 "platform"
R.Set(th5371, KG.k__src, ((V)""));
#line 1567 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mnew"), R.Get(th5371, KG.k__mid));
return V.Undef;
}), _par5370);
R.Getter(_cls5370, false, KG.k_src, R.Fn("get src", 0, (V th5372) => {
#line 1568 "platform"
return R.Get(th5372, KG.k__src);
return V.Undef;
}));
R.Setter(_cls5370, false, KG.k_src, R.Fn("set src", 1, (V th5373, V v_3462) => {
#line 1568 "platform"
v_3462 = R.Call(GL.c_String.Get(), V.Undef, v_3462);
#line 1568 "platform"
R.Set(th5373, KG.k__src, v_3462);
#line 1568 "platform"
R.CallM(th5373, KG.k_setAttribute, ((V)"src"), v_3462);
#line 1568 "platform"
R.CallM(th5373, KG.k__load);
return V.Undef;
}));
R.Method(_cls5370, false, KG.k__load, R.Fn("_load", 0, (V th5374) => {
V _t5376 = default;
V v_3463 = default;
#line 1569 "platform"
v_3463 = R.Get(th5374, KG.k__src);
#line 1569 "platform"
R.Set(th5374, KG.k__ended, V.False);
#line 1569 "platform"
R.Set(th5374, KG.k__ct, ((V)0));
#line 1569 "platform"
R.Set(th5374, KG.k__dur, V.NaN);
#line 1569 "platform"
R.Set(th5374, KG.k_readyState, ((V)0));
#line 1569 "platform"
if (!R.T(v_3463))
{
#line 1569 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mload"), R.Get(th5374, KG.k__mid), ((V)""));
#line 1569 "platform"
return V.Undef;
}
#line 1570 "platform"
if (R.T(R.CallM(v_3463, KG.k_startsWith, ((V)"blob:"))))
{
V b_3464 = default;
#line 1570 "platform"
b_3464 = R.CallM(__blobUrls_25, KG.k_get, v_3463);
#line 1570 "platform"
if (!R.T(b_3464))
{
#line 1570 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5375) => {
return R.CallM(th5374, KG.k__fireErr);
})), ((V)0));
#line 1570 "platform"
return V.Undef;
}
#line 1570 "platform"
R.Call(__aflush_355, V.Undef);
#line 1570 "platform"
R.CallM(__H_1, KG.k_mediaBytes, R.Get(th5374, KG.k__mid), (R.SEq(R.Get(R.Get(R.Get(b_3464, KG.k__u), KG.k_buffer), KG.k_byteLength), R.Get(R.Get(b_3464, KG.k__u), KG.k_length)) ? R.Get(R.Get(b_3464, KG.k__u), KG.k_buffer) : R.Get(R.CallM(R.Get(b_3464, KG.k__u), KG.k_slice), KG.k_buffer)), (R.T(_t5376 = R.Get(b_3464, KG.k_type)) ? _t5376 : ((V)"")));
}
else
{
#line 1571 "platform"
if (R.T(R.CallM(v_3463, KG.k_startsWith, ((V)"data:"))))
{
V m_3465 = default;
V by_3466 = default;
#line 1571 "platform"
m_3465 = R.CallM(((V)R.Re("^data:([^;,]*)(;base64)?,(.*)$", "s")), KG.k_exec, v_3463);
#line 1571 "platform"
if (!R.T(m_3465))
{
#line 1571 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5377) => {
return R.CallM(th5374, KG.k__fireErr);
})), ((V)0));
#line 1571 "platform"
return V.Undef;
}
#line 1571 "platform"
by_3466 = (R.T(R.GetI(m_3465, ((V)2))) ? R.Call(__b64bytes_21, V.Undef, R.GetI(m_3465, ((V)3))) : R.CallM(R.New(TextEncoder_22), KG.k_encode, R.Call(GL.c_decodeURIComponent.Get(), V.Undef, R.GetI(m_3465, ((V)3)))));
#line 1571 "platform"
R.Call(__aflush_355, V.Undef);
#line 1571 "platform"
R.CallM(__H_1, KG.k_mediaBytes, R.Get(th5374, KG.k__mid), R.Get(R.CallM(by_3466, KG.k_slice), KG.k_buffer), R.GetI(m_3465, ((V)1)));
}
else
{
#line 1572 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mload"), R.Get(th5374, KG.k__mid), v_3463);
}
}
return V.Undef;
}));
R.Method(_cls5370, false, KG.k_load, R.Fn("load", 0, (V th5378) => {
#line 1573 "platform"
R.CallM(th5378, KG.k__load);
return V.Undef;
}));
R.Method(_cls5370, false, KG.k__fireErr, R.Fn("_fireErr", 0, (V th5379) => {
#line 1574 "platform"
R.Set(th5379, KG.k_error, ((V)JsObject.New().P(KG.k_code, ((V)4)).P(KG.k_message, ((V)"MEDIA_ERR_SRC_NOT_SUPPORTED"))));
#line 1574 "platform"
R.CallM(th5379, KG.k_dispatchEvent, R.New(Event_78, ((V)"error")));
return V.Undef;
}));
R.Getter(_cls5370, false, KG.k_currentTime, R.Fn("get currentTime", 0, (V th5380) => {
#line 1575 "platform"
return R.Get(th5380, KG.k__ct);
return V.Undef;
}));
R.Setter(_cls5370, false, KG.k_currentTime, R.Fn("set currentTime", 1, (V th5381, V v_3467) => {
#line 1575 "platform"
v_3467 = R.Pos(v_3467);
#line 1575 "platform"
if (!R.T(R.Call(GL.c_isFinite.Get(), V.Undef, v_3467)))
{
#line 1575 "platform"
return V.Undef;
}
#line 1575 "platform"
R.Set(th5381, KG.k__ct, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), v_3467));
#line 1575 "platform"
R.Set(th5381, KG.k__ended, V.False);
#line 1575 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mseek"), R.Get(th5381, KG.k__mid), R.Get(th5381, KG.k__ct));
return V.Undef;
}));
R.Getter(_cls5370, false, KG.k_duration, R.Fn("get duration", 0, (V th5382) => {
#line 1576 "platform"
return R.Get(th5382, KG.k__dur);
return V.Undef;
}));
R.Getter(_cls5370, false, KG.k_paused, R.Fn("get paused", 0, (V th5383) => {
#line 1576 "platform"
return R.Get(th5383, KG.k__paused);
return V.Undef;
}));
R.Getter(_cls5370, false, KG.k_ended, R.Fn("get ended", 0, (V th5384) => {
#line 1576 "platform"
return R.Get(th5384, KG.k__ended);
return V.Undef;
}));
R.Getter(_cls5370, false, KG.k_volume, R.Fn("get volume", 0, (V th5385) => {
#line 1577 "platform"
return R.Get(th5385, KG.k__vol);
return V.Undef;
}));
R.Setter(_cls5370, false, KG.k_volume, R.Fn("set volume", 1, (V th5386, V v_3468) => {
#line 1577 "platform"
v_3468 = R.Pos(v_3468);
#line 1577 "platform"
if (!(R.Ge(v_3468, ((V)0)) && R.Le(v_3468, ((V)1))))
{
#line 1577 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"volume out of range"), ((V)"IndexSizeError")));
}
#line 1577 "platform"
R.Set(th5386, KG.k__vol, v_3468);
#line 1577 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mvol"), R.Get(th5386, KG.k__mid), (R.T(R.Get(th5386, KG.k__muted)) ? ((V)0) : v_3468));
return V.Undef;
}));
R.Getter(_cls5370, false, KG.k_muted, R.Fn("get muted", 0, (V th5387) => {
#line 1578 "platform"
return R.Get(th5387, KG.k__muted);
return V.Undef;
}));
R.Setter(_cls5370, false, KG.k_muted, R.Fn("set muted", 1, (V th5388, V v_3469) => {
#line 1578 "platform"
R.Set(th5388, KG.k__muted, V.Bool(!!R.T(v_3469)));
#line 1578 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mvol"), R.Get(th5388, KG.k__mid), (R.T(R.Get(th5388, KG.k__muted)) ? ((V)0) : R.Get(th5388, KG.k__vol)));
return V.Undef;
}));
R.Getter(_cls5370, false, KG.k_loop, R.Fn("get loop", 0, (V th5389) => {
#line 1579 "platform"
return R.Get(th5389, KG.k__loop);
return V.Undef;
}));
R.Setter(_cls5370, false, KG.k_loop, R.Fn("set loop", 1, (V th5390, V v_3470) => {
#line 1579 "platform"
R.Set(th5390, KG.k__loop, V.Bool(!!R.T(v_3470)));
#line 1579 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mloop"), R.Get(th5390, KG.k__mid), R.Get(th5390, KG.k__loop));
return V.Undef;
}));
R.Getter(_cls5370, false, KG.k_playbackRate, R.Fn("get playbackRate", 0, (V th5391) => {
#line 1580 "platform"
return R.Get(th5391, KG.k__rate);
return V.Undef;
}));
R.Setter(_cls5370, false, KG.k_playbackRate, R.Fn("set playbackRate", 1, (V th5392, V v_3471) => {
V _t5393 = default;
#line 1580 "platform"
R.Set(th5392, KG.k__rate, (R.T(_t5393 = R.Pos(v_3471)) ? _t5393 : ((V)1)));
return V.Undef;
}));
R.Method(_cls5370, false, KG.k_play, R.Fn("play", 0, (V th5394) => {
#line 1581 "platform"
if (!R.T(R.Get(th5394, KG.k__src)))
{
#line 1581 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_reject, R.New(DOMException_77, ((V)"no source"), ((V)"NotSupportedError")));
}
#line 1581 "platform"
if ((R.T(R.Get(th5394, KG.k__ended)) && !R.T(R.Get(th5394, KG.k__loop))))
{
#line 1581 "platform"
R.Set(th5394, KG.k__ct, ((V)0));
#line 1581 "platform"
R.Set(th5394, KG.k__ended, V.False);
#line 1581 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mseek"), R.Get(th5394, KG.k__mid), ((V)0));
}
#line 1581 "platform"
R.Set(th5394, KG.k__paused, V.False);
#line 1581 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mplay"), R.Get(th5394, KG.k__mid));
#line 1581 "platform"
R.CallM(__mediaLive_379, KG.k_add, th5394);
#line 1581 "platform"
return R.New(GL.c_Promise.Get(), ((V)R.Fn("", 2, (V _ath5395, V res_3472, V rej_3473) => {
#line 1581 "platform"
R.Set(th5394, KG.k__playP, ((V)JsObject.New().P(KG.k_res, res_3472).P(KG.k_rej, rej_3473)));
return V.Undef;
})));
return V.Undef;
}));
R.Method(_cls5370, false, KG.k_pause, R.Fn("pause", 0, (V th5396) => {
#line 1582 "platform"
if (R.T(R.Get(th5396, KG.k__paused)))
{
#line 1582 "platform"
return V.Undef;
}
#line 1582 "platform"
R.Set(th5396, KG.k__paused, V.True);
#line 1582 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mpause"), R.Get(th5396, KG.k__mid));
#line 1582 "platform"
R.CallM(th5396, KG.k_dispatchEvent, R.New(Event_78, ((V)"pause")));
return V.Undef;
}));
R.Method(_cls5370, false, KG.k_canPlayType, R.Fn("canPlayType", 1, (V th5397, V t_3474) => {
#line 1583 "platform"
return (R.T(R.CallM(((V)R.Re("audio\\/(mpeg|mp3|ogg|wav)", "")), KG.k_test, t_3474)) ? ((V)"probably") : ((V)""));
return V.Undef;
}));
R.Getter(_cls5370, false, KG.k_buffered, R.Fn("get buffered", 0, (V th5398) => {
#line 1584 "platform"
return ((V)JsObject.New().P(KG.k_length, ((V)0)).P(KG.k_start, R.Fn("start", 0, (V _ath5399) => {
return ((V)0);
})).P(KG.k_end, R.Fn("end", 0, (V _ath5400) => {
return ((V)0);
})));
return V.Undef;
}));
HTMLMediaElement_377 = _cls5370;
}
#line 1586 "platform"
{
V _par5401 = HTMLMediaElement_377;
JsFunction _cls5401 = R.Class(R.Fn("HTMLAudioElement", 1, (V th5402, V[] args5402) => {
V src_3475 = default;
src_3475 = R.Arg(args5402, 0);
#line 1586 "platform"
R.SuperCall(_par5401, th5402, ((V)"audio"));
#line 1586 "platform"
if (!(src_3475).IsUndef)
{
#line 1586 "platform"
R.Set(th5402, KG.k_src, src_3475);
}
return V.Undef;
}), _par5401);
HTMLAudioElement_378 = _cls5401;
}
#line 1587 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_HTMLMediaElement, HTMLMediaElement_377);
#line 1587 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_HTMLAudioElement, HTMLAudioElement_378);
#line 1588 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_Audio, ((V)R.AsFn(_t5404 = R.Ctor(R.Fn("Audio", 1, (V th5403, V src_3477) => {
#line 1588 "platform"
return R.New(HTMLAudioElement_378, src_3477);
return V.Undef;
})))));
#line 1588 "platform"
R.Set(R.Get(GL.c_globalThis.Get(), KG.k_Audio), KG.k_prototype, R.Get(HTMLAudioElement_378, KG.k_prototype));
#line 1589 "platform"
__mediaLive_379 = R.New(GL.c_Set.Get());
#line 1591 "platform"
#line 1602 "platform"
#line 1603 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_WWLan, ((V)JsObject.New().P(KG.k_startHost, R.Fn("startHost", 2, (V _ath5405, V n_3491, V m_3492) => {
return R.CallM(__H_1, KG.k_lanStartHost, R.Call(GL.c_String.Get(), V.Undef, n_3491), R.BitOr(m_3492, ((V)0)));
})).P(KG.k_stopHost, R.Fn("stopHost", 0, (V _ath5406) => {
return R.CallM(__H_1, KG.k_lanStopHost);
})).P(KG.k_updateBeacon, R.Fn("updateBeacon", 1, (V _ath5407, V j_3493) => {
return R.CallM(__H_1, KG.k_lanUpdateBeacon, R.Call(GL.c_String.Get(), V.Undef, j_3493));
})).P(KG.k_localIp, R.Fn("localIp", 0, (V _ath5408) => {
return R.CallM(__H_1, KG.k_lanLocalIp);
})).P(KG.k_startDiscovery, R.Fn("startDiscovery", 0, (V _ath5409) => {
return R.CallM(__H_1, KG.k_lanStartDiscovery);
})).P(KG.k_stopDiscovery, R.Fn("stopDiscovery", 0, (V _ath5410) => {
return R.CallM(__H_1, KG.k_lanStopDiscovery);
})).P(KG.k_discovered, R.Fn("discovered", 0, (V _ath5411) => {
return R.CallM(__H_1, KG.k_lanDiscovered);
})).P(KG.k_startPresence, R.Fn("startPresence", 1, (V _ath5412, V j_3494) => {
return R.CallM(__H_1, KG.k_lanStartPresence, R.Call(GL.c_String.Get(), V.Undef, j_3494));
})).P(KG.k_stopPresence, R.Fn("stopPresence", 0, (V _ath5413) => {
return R.CallM(__H_1, KG.k_lanStopPresence);
})).P(KG.k_presence, R.Fn("presence", 0, (V _ath5414) => {
return R.CallM(__H_1, KG.k_lanPresence);
})).P(KG.k_sendUdp, R.Fn("sendUdp", 2, (V _ath5415, V ip_3495, V j_3496) => {
return R.CallM(__H_1, KG.k_lanSendUdp, R.Call(GL.c_String.Get(), V.Undef, ip_3495), R.Call(GL.c_String.Get(), V.Undef, j_3496));
})).P(KG.k_inbox, R.Fn("inbox", 0, (V _ath5416) => {
return R.CallM(__H_1, KG.k_lanInbox);
}))));
#line 1606 "platform"
__ws_381 = R.New(GL.c_Map.Get());
#line 1607 "platform"
{
V _par5417 = EventTarget_93;
JsFunction _cls5417 = R.Class(R.Fn("WebSocket", 2, (V th5418, V[] args5418) => {
V url_3497 = default;
V proto_3498 = default;
url_3497 = R.Arg(args5418, 0);
proto_3498 = R.Arg(args5418, 1);
#line 1607 "platform"
R.SuperCall(_par5417, th5418);
#line 1607 "platform"
url_3497 = R.Call(GL.c_String.Get(), V.Undef, url_3497);
#line 1607 "platform"
if (!R.T(R.CallM(((V)R.Re("^wss?:\\/\\/", "")), KG.k_test, url_3497)))
{
#line 1607 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"bad url"), ((V)"SyntaxError")));
}
#line 1607 "platform"
R.Set(th5418, KG.k_url, url_3497);
#line 1607 "platform"
R.Set(th5418, KG.k_protocol, ((V)""));
#line 1607 "platform"
R.Set(th5418, KG.k_extensions, ((V)""));
#line 1607 "platform"
R.Set(th5418, KG.k_binaryType, ((V)"blob"));
#line 1607 "platform"
R.Set(th5418, KG.k_bufferedAmount, ((V)0));
#line 1607 "platform"
R.Set(th5418, KG.k_readyState, ((V)0));
#line 1607 "platform"
R.Set(th5418, KG.k_onopen, R.Set(th5418, KG.k_onmessage, R.Set(th5418, KG.k_onerror, R.Set(th5418, KG.k_onclose, V.Null))));
#line 1607 "platform"
R.Set(th5418, KG.k__id, R.CallM(__H_1, KG.k_wsOpen, url_3497));
#line 1607 "platform"
R.CallM(__ws_381, KG.k_set, R.Get(th5418, KG.k__id), th5418);
return V.Undef;
}), _par5417);
R.Method(_cls5417, false, KG.k_send, R.Fn("send", 1, (V th5419, V d_3499) => {
#line 1608 "platform"
if (R.SEq(R.Get(th5419, KG.k_readyState), ((V)0)))
{
#line 1608 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"not open"), ((V)"InvalidStateError")));
}
#line 1608 "platform"
if (R.SNe(R.Get(th5419, KG.k_readyState), ((V)1)))
{
#line 1608 "platform"
return V.Undef;
}
#line 1608 "platform"
R.CallM(__H_1, KG.k_wsSend, R.Get(th5419, KG.k__id), R.Call(GL.c_String.Get(), V.Undef, d_3499));
return V.Undef;
}));
R.Method(_cls5417, false, KG.k_close, R.Fn("close", 0, (V th5420) => {
#line 1609 "platform"
if (R.Ge(R.Get(th5420, KG.k_readyState), ((V)2)))
{
#line 1609 "platform"
return V.Undef;
}
#line 1609 "platform"
R.Set(th5420, KG.k_readyState, ((V)2));
#line 1609 "platform"
R.CallM(__H_1, KG.k_wsClose, R.Get(th5420, KG.k__id));
return V.Undef;
}));
R.Method(_cls5417, false, KG.k__ev, R.Fn("_ev", 1, (V th5421, V e_3500) => {
V _t5422 = default;
V k_3501 = default;
#line 1610 "platform"
k_3501 = R.GetI(e_3500, ((V)0));
#line 1610 "platform"
if (R.SEq(k_3501, ((V)"o")))
{
#line 1610 "platform"
R.Set(th5421, KG.k_readyState, ((V)1));
#line 1610 "platform"
R.CallM(th5421, KG.k__emit, ((V)"open"), R.New(Event_78, ((V)"open")));
}
else
{
#line 1610 "platform"
if (R.SEq(k_3501, ((V)"m")))
{
V ev_3502 = default;
#line 1610 "platform"
if (R.SNe(R.Get(th5421, KG.k_readyState), ((V)1)))
{
#line 1610 "platform"
return V.Undef;
}
#line 1610 "platform"
ev_3502 = R.New(Event_78, ((V)"message"));
#line 1610 "platform"
R.Set(ev_3502, KG.k_data, R.CallM(e_3500, KG.k_slice, ((V)1)));
#line 1610 "platform"
R.Set(ev_3502, KG.k_origin, ((V)""));
#line 1610 "platform"
R.CallM(th5421, KG.k__emit, ((V)"message"), ev_3502);
}
else
{
#line 1610 "platform"
if (R.SEq(k_3501, ((V)"e")))
{
#line 1610 "platform"
R.CallM(th5421, KG.k__emit, ((V)"error"), R.New(Event_78, ((V)"error")));
}
else
{
#line 1610 "platform"
if (R.SEq(k_3501, ((V)"c")))
{
V b_3503 = default;
V code_3504 = default;
#line 1610 "platform"
b_3503 = R.CallM(e_3500, KG.k_indexOf, ((V)"|"));
#line 1610 "platform"
code_3504 = (R.T(_t5422 = R.Pos(R.CallM(e_3500, KG.k_slice, ((V)1), b_3503))) ? _t5422 : ((V)1005));
#line 1610 "platform"
R.Set(th5421, KG.k_readyState, ((V)3));
#line 1610 "platform"
R.CallM(__ws_381, KG.k_delete, R.Get(th5421, KG.k__id));
#line 1610 "platform"
R.CallM(th5421, KG.k__emit, ((V)"close"), R.New(CloseEvent_92, ((V)"close"), ((V)JsObject.New().P(KG.k_code, code_3504).P(KG.k_reason, R.CallM(e_3500, KG.k_slice, R.Add(b_3503, ((V)1)))).P(KG.k_wasClean, V.Bool(R.SNe(code_3504, ((V)1006)))))));
}
}
}
}
return V.Undef;
}));
R.Method(_cls5417, false, KG.k__emit, R.Fn("_emit", 2, (V th5423, V t_3505, V ev_3506) => {
#line 1611 "platform"
try
{
V h_3507 = default;
#line 1611 "platform"
R.CallM(th5423, KG.k_dispatchEvent, ev_3506);
#line 1611 "platform"
h_3507 = R.GetI(th5423, R.Add(((V)"on"), t_3505));
#line 1611 "platform"
if (R.SEq(((V)R.TypeOf(h_3507)), ((V)"function")))
{
#line 1611 "platform"
R.CallM(h_3507, KG.k_call, th5423, ev_3506);
}
}
catch (Exception _ex5424)
{
V x_3508 = R.Caught(_ex5424);
#line 1611 "platform"
R.Call(__reportError_95, V.Undef, x_3508);
}
return V.Undef;
}));
WebSocket_382 = _cls5417;
}
#line 1612 "platform"
R.Set(WebSocket_382, KG.k_CONNECTING, ((V)0));
#line 1612 "platform"
R.Set(WebSocket_382, KG.k_OPEN, ((V)1));
#line 1612 "platform"
R.Set(WebSocket_382, KG.k_CLOSING, ((V)2));
#line 1612 "platform"
R.Set(WebSocket_382, KG.k_CLOSED, ((V)3));
#line 1613 "platform"
#line 1617 "platform"
#line 1618 "platform"
document_384 = R.New(Document_139);
#line 1620 "platform"
{
foreach (V _it5425 in R.Iter(((V)R.Arr(((V)"addEventListener"), ((V)"removeEventListener"), ((V)"dispatchEvent"), ((V)"_fire"), ((V)"_fire2")))))
{
V k_3514 = default;
k_3514 = _it5425;
{
#line 1620 "platform"
R.SetI(GL.c_globalThis.Get(), k_3514, R.CallM(R.GetI(R.Get(EventTarget_93, KG.k_prototype), k_3514), KG.k_bind, GL.c_globalThis.Get()));
}
}
}
#line 1621 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_Window, ((V)R.AsFn(_t5427 = R.Ctor(R.Fn("Window", 0, (V th5426) => {
return V.Undef;
})))));
#line 1623 "platform"
R.Set(R.Get(HTMLScriptElement_119, KG.k_prototype), KG.k__inserted, ((V)R.Ctor(R.Fn("", 0, (V th5428) => {
V src_3516 = default;
#line 1623 "platform"
if ((R.T(R.Get(th5428, KG.k__ran)) || !R.T(R.Get(th5428, KG.k_isConnected))))
{
#line 1623 "platform"
return V.Undef;
}
#line 1623 "platform"
src_3516 = R.CallM(th5428, KG.k_getAttribute, ((V)"src"));
#line 1623 "platform"
if (!R.T(src_3516))
{
#line 1623 "platform"
return V.Undef;
}
#line 1623 "platform"
R.Set(th5428, KG.k__ran, V.True);
#line 1624 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5429) => {
V code_3517 = default;
#line 1624 "platform"
code_3517 = V.Null;
#line 1624 "platform"
try
{
#line 1624 "platform"
code_3517 = R.CallM(__H_1, KG.k_readFile, src_3516);
}
catch (Exception _ex5430)
{
V e_3518 = R.Caught(_ex5430);
#line 1624 "platform"
code_3517 = V.Null;
}
#line 1624 "platform"
if ((code_3517).IsNullish)
{
#line 1624 "platform"
R.CallM(th5428, KG.k_dispatchEvent, R.New(Event_78, ((V)"error")));
#line 1624 "platform"
return V.Undef;
}
#line 1624 "platform"
try
{
#line 1624 "platform"
R.Call(R.Seq(((V)0), GL.c_eval.Get()), V.Undef, R.Add(R.Add(code_3517, ((V)"\n//# sourceURL=")), src_3516));
}
catch (Exception _ex5431)
{
V e_3519 = R.Caught(_ex5431);
#line 1624 "platform"
R.Call(__reportError_95, V.Undef, e_3519);
#line 1624 "platform"
R.CallM(th5428, KG.k_dispatchEvent, R.New(Event_78, ((V)"error")));
#line 1624 "platform"
return V.Undef;
}
#line 1624 "platform"
R.CallM(th5428, KG.k_dispatchEvent, R.New(Event_78, ((V)"load")));
return V.Undef;
})), ((V)0));
return V.Undef;
}))));
#line 1625 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, R.Get(HTMLScriptElement_119, KG.k_prototype), ((V)"src"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th5432) => {
V _t5433 = default;
#line 1625 "platform"
return (R.T(_t5433 = R.CallM(th5432, KG.k_getAttribute, ((V)"src"))) ? _t5433 : ((V)""));
return V.Undef;
}))).P(KG.k_set, R.Ctor(R.Fn("set", 1, (V th5434, V v_3520) => {
#line 1625 "platform"
R.CallM(th5434, KG.k_setAttribute, ((V)"src"), v_3520);
#line 1625 "platform"
R.CallM(th5434, KG.k__inserted);
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 1626 "platform"
__booted_385 = V.False;
__frameNo_386 = ((V)0);
#line 1627 "platform"
#line 1642 "platform"
#line 1648 "platform"
__frameInfo_389 = ((V)"");
#line 1649 "platform"
__prof_390 = ((V)JsObject.New().P(KG.k_timers, ((V)0)).P(KG.k_raf, ((V)0)).P(KG.k_ui, ((V)0)).P(KG.k_flush, ((V)0)).P(KG.k_n, ((V)0)));
#line 1650 "platform"
#line 1667 "platform"
#line 1669 "platform"
R.Call(((V)R.Ctor(R.Fn("", 0, (V th5435) => {
V ex_3549 = default;
#line 1669 "platform"
ex_3549 = ((V)JsObject.New().P(KG.k_AnalyserNode, AnalyserNode_367).P(KG.k_AudioBuffer, AudioBuffer_368).P(KG.k_AudioBufferSourceNode, AudioBufferSourceNode_369).P(KG.k_AudioContext, AudioContext_374).P(KG.k_AudioNode, AudioNode_358).P(KG.k_AudioParam, AudioParam_357).P(KG.k_BaseAudioContext, BaseAudioContext_372).P(KG.k_BiquadFilterNode, BiquadFilterNode_361).P(KG.k_Blob, Blob_24).P(KG.k_CSSStyleDeclaration, CSSStyleDeclaration_106).P(KG.k_CanvasGradient, CanvasGradient_59).P(KG.k_CanvasPattern, CanvasPattern_61).P(KG.k_CanvasRenderingContext2D, CanvasRenderingContext2D_69).P(KG.k_CharacterData, CharacterData_99).P(KG.k_CloseEvent, CloseEvent_92).P(KG.k_Comment, Comment_101).P(KG.k_ConvolverNode, ConvolverNode_366).P(KG.k_CustomEvent, CustomEvent_89).P(KG.k_DOMException, DOMException_77).P(KG.k_DOMMatrix, DOMMatrix_70).P(KG.k_DOMRect, DOMRect_110).P(KG.k_DOMTokenList, DOMTokenList_103).P(KG.k_DelayNode, DelayNode_364).P(KG.k_Document, Document_139).P(KG.k_DocumentFragment, DocumentFragment_102).P(KG.k_DynamicsCompressorNode, DynamicsCompressorNode_362).P(KG.k_Element, Element_109).P(KG.k_ErrorEvent, ErrorEvent_90).P(KG.k_Event, Event_78).P(KG.k_EventTarget, EventTarget_93).P(KG.k_FocusEvent, FocusEvent_87).P(KG.k_GainNode, GainNode_359).P(KG.k_HTMLAudioElement, HTMLAudioElement_378).P(KG.k_HTMLButtonElement, HTMLButtonElement_114).P(KG.k_HTMLCanvasElement, HTMLCanvasElement_112).P(KG.k_HTMLElement, HTMLElement_111).P(KG.k_HTMLImageElement, HTMLImageElement_120).P(KG.k_HTMLInputElement, HTMLInputElement_113).P(KG.k_HTMLMediaElement, HTMLMediaElement_377).P(KG.k_HTMLOptionElement, HTMLOptionElement_115).P(KG.k_HTMLScriptElement, HTMLScriptElement_119).P(KG.k_HTMLSelectElement, HTMLSelectElement_116).P(KG.k_HTMLStyleElement, HTMLStyleElement_118).P(KG.k_HTMLTextAreaElement, HTMLTextAreaElement_117).P(KG.k_ImageData, ImageData_65).P(KG.k_InputEvent, InputEvent_88).P(KG.k_KeyboardEvent, KeyboardEvent_83).P(KG.k_MediaElementAudioSourceNode, MediaElementAudioSourceNode_370).P(KG.k_MessageEvent, MessageEvent_91).P(KG.k_MouseEvent, MouseEvent_80).P(KG.k_Node, Node_97).P(KG.k_OscillatorNode, OscillatorNode_360).P(KG.k_Path2D, Path2D_66).P(KG.k_PointerEvent, PointerEvent_81).P(KG.k_SVGElement, SVGElement_121).P(KG.k_StereoPannerNode, StereoPannerNode_363).P(KG.k_Storage, Storage_29).P(KG.k_Text, Text_100).P(KG.k_TextDecoder, TextDecoder_23).P(KG.k_TextEncoder, TextEncoder_22).P(KG.k_TextMetrics, TextMetrics_62).P(KG.k_Touch, Touch_84).P(KG.k_TouchEvent, TouchEvent_86).P(KG.k_TouchList, TouchList_85).P(KG.k_UIEvent, UIEvent_79).P(KG.k_URLSearchParams, URLSearchParams_28).P(KG.k_WaveShaperNode, WaveShaperNode_365).P(KG.k_WebSocket, WebSocket_382).P(KG.k_WheelEvent, WheelEvent_82).P(KG.k_getComputedStyle, getComputedStyle_187).P(KG.k_document, document_384).P(KG.k_Image, HTMLImageElement_120).P(KG.k_HTMLDivElement, HTMLElement_111).P(KG.k_HTMLSpanElement, HTMLElement_111).P(KG.k_HTMLDocument, Document_139).P(KG.k_SVGSVGElement, SVGElement_121).P(KG.k___wwi, R.Ctor(R.Fn("__wwi", 1, (V th5436, V n_3550) => {
#line 1671 "platform"
return R.Call(GL.c_eval.Get(), V.Undef, n_3550);
return V.Undef;
}))).P(KG.k___prof, __prof_390).P(KG.k___boot, __boot_387).P(KG.k___bootDone, __bootDone_388).P(KG.k___frame, __frame_391).P(KG.k___input, __input_349).P(KG.k___back, __back_352).P(KG.k___evalJSON, __evalJSON_392).P(KG.k___resize, __resize_350).P(KG.k___setVisible, __setVisible_351));
#line 1672 "platform"
{
foreach (V _it5437 in R.ForIn(ex_3549))
{
V k_3551 = default;
k_3551 = _it5437;
{
#line 1672 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), k_3551, ((V)JsObject.New().P(KG.k_value, R.GetI(ex_3549, k_3551)).P(KG.k_writable, V.True).P(KG.k_configurable, V.True).P(KG.k_enumerable, V.False)));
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
