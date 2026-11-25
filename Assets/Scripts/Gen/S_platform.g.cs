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
R.Call(((V)R.Ctor(R.Fn("", 0, (V th3556) => {
V _t4454 = default, _t4455 = default, _t4563 = default, _t4569 = default, _t4575 = default, _t5411 = default, _t5434 = default;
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
__hpush_11 = R.Ctor(R.Fn("__hpush", 1, (V th3557, V t_404) => {
V _t3558 = default, _t3560 = default, _t3561 = default;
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
_t3558 = ((V)R.Arr(R.GetI(__theap_10, p_406), R.GetI(__theap_10, i_405)));
var _a3559 = R.ToArr(_t3558);
_t3560 = _a3559.At(0);
R.SetI(__theap_10, i_405, _t3560);
_t3561 = _a3559.At(1);
R.SetI(__theap_10, p_406, _t3561);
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
__tless_12 = R.Ctor(R.Fn("__tless", 2, (V th3562, V a_407, V b_408) => {
V _t3563 = default, _t3564 = default;
#line 23 "platform"
return (R.T(_t3563 = V.Bool(R.Lt(R.Get(a_407, KG.k_due), R.Get(b_408, KG.k_due)))) ? _t3563 : (R.T(_t3564 = V.Bool(R.SEq(R.Get(a_407, KG.k_due), R.Get(b_408, KG.k_due)))) ? V.Bool(R.Lt(R.Get(a_407, KG.k_seq), R.Get(b_408, KG.k_seq))) : _t3564));
return V.Undef;
}));
#line 24 "platform"
__hpop_13 = R.Ctor(R.Fn("__hpop", 0, (V th3565) => {
V _t3566 = default, _t3568 = default, _t3569 = default;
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
_t3566 = ((V)R.Arr(R.GetI(h_409, m_415), R.GetI(h_409, i_412)));
var _a3567 = R.ToArr(_t3566);
_t3568 = _a3567.At(0);
R.SetI(h_409, i_412, _t3568);
_t3569 = _a3567.At(1);
R.SetI(h_409, m_415, _t3569);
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
__addTimer_14 = R.Ctor(R.Fn("__addTimer", 4, (V th3570, V fn_416, V ms_417, V args_418, V rep_419) => {
V _t3572 = default;
V id_420 = default;
V t_421 = default;
#line 25 "platform"
if (R.SNe(((V)R.TypeOf(fn_416)), ((V)"function")))
{
V src_422 = default;
#line 25 "platform"
src_422 = R.Call(GL.c_String.Get(), V.Undef, fn_416);
#line 25 "platform"
fn_416 = ((V)R.Fn("fn", 0, (V _ath3571) => {
return R.Call(R.Seq(((V)0), GL.c_eval.Get()), V.Undef, src_422);
}));
}
#line 25 "platform"
ms_417 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), (R.T(_t3572 = R.Pos(ms_417)) ? _t3572 : ((V)0)));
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
__runTimers_15 = R.Ctor(R.Fn("__runTimers", 0, (V th3573) => {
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
catch (Exception _ex3574)
{
V e_436 = R.Caught(_ex3574);
#line 31 "platform"
R.Call(__reportError_95, V.Undef, e_436);
}
}
return V.Undef;
}));
#line 35 "platform"
__runRaf_18 = R.Ctor(R.Fn("__runRaf", 1, (V th3575, V ts_440) => {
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
foreach (V _it3576 in R.Iter(R.CallM(list_441, KG.k_values)))
{
V fn_442 = default;
fn_442 = _it3576;
{
#line 35 "platform"
try
{
#line 35 "platform"
R.Call(fn_442, V.Undef, ts_440);
}
catch (Exception _ex3577)
{
V e_443 = R.Caught(_ex3577);
#line 35 "platform"
R.Call(__reportError_95, V.Undef, e_443);
}
}
}
}
return V.Undef;
}));
#line 39 "platform"
__b64bytes_21 = R.Ctor(R.Fn("__b64bytes", 1, (V th3578, V s_450) => {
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
__hue2rgb_36 = R.Ctor(R.Fn("__hue2rgb", 3, (V th3579, V p_562, V q_563, V t_564) => {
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
__num_37 = R.Ctor(R.Fn("__num", 2, (V th3580, V s_565, V pctScale_566) => {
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
__parseColor_38 = R.Ctor(R.Fn("__parseColor", 1, (V th3581, V str_567) => {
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
__parseColor0_39 = R.Ctor(R.Fn("__parseColor0", 1, (V th3582, V s_569) => {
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
parts_572 = R.CallM(R.CallM(body_571, KG.k_split, ((V)",")), KG.k_map, ((V)R.Fn("", 1, (V _ath3583, V x_593) => {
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
v_595 = R.CallM(R.CallM(parts_572, KG.k_slice, ((V)0), ((V)3)), KG.k_map, ((V)R.Fn("", 1, (V _ath3584, V p_596) => {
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
__colorToString_40 = R.Ctor(R.Fn("__colorToString", 1, (V th3585, V c_599) => {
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
return R.Add(((V)"#"), R.CallM(R.CallM(((V)R.Arr(R.GetI(c_599, ((V)0)), R.GetI(c_599, ((V)1)), R.GetI(c_599, ((V)2)))), KG.k_map, ((V)R.Fn("", 1, (V _ath3586, V v_600) => {
return R.CallM(R.CallM(R.CallM(GL.c_Math.Get(), KG.k_round, v_600), KG.k_toString, ((V)16)), KG.k_padStart, ((V)2), ((V)"0"));
}))), KG.k_join, ((V)"")));
}
#line 125 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(((V)"rgba("), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(c_599, ((V)0)))), ((V)", ")), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(c_599, ((V)1)))), ((V)", ")), R.CallM(GL.c_Math.Get(), KG.k_round, R.GetI(c_599, ((V)2)))), ((V)", ")), R.Pos(R.CallM(R.GetI(c_599, ((V)3)), KG.k_toFixed, ((V)3)))), ((V)")"));
return V.Undef;
}));
#line 133 "platform"
__grow_47 = R.Ctor(R.Fn("__grow", 1, (V th3587, V n_601) => {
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
__str_48 = R.Ctor(R.Fn("__str", 1, (V th3588, V s_603) => {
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
__op1_49 = R.Ctor(R.Fn("__op1", 1, (V th3589, V o_605) => {
#line 135 "platform"
R.Call(__grow_47, V.Undef, ((V)1));
#line 135 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), o_605);
return V.Undef;
}));
#line 136 "platform"
__flushCanvas_50 = R.Ctor(R.Fn("__flushCanvas", 0, (V th3590) => {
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
__measure_64 = R.Ctor(R.Fn("__measure", 2, (V th3591, V font_629, V text_630) => {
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
__finite_67 = R.Ctor(R.Fn("__finite", 0, (V th3592, V[] args3592) => {
V arguments3592 = R.Arguments(args3592);
#line 176 "platform"
{
V i_682 = default;
i_682 = ((V)0);
for (; R.Lt(i_682, R.Get(arguments3592, KG.k_length)); R.PostInc(ref i_682, 1))
{
V v_683 = default;
#line 176 "platform"
v_683 = R.GetI(arguments3592, i_682);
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
__rrRadii_68 = R.Ctor(R.Fn("__rrRadii", 1, (V th3593, V r_684) => {
V _t3598 = default, _t3600 = default, _t3601 = default, _t3602 = default, _t3603 = default;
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
v_686 = R.CallM(arr_685, KG.k_map, ((V)R.Fn("", 1, (V _ath3594, V x_691) => {
V _t3595 = default, _t3596 = default;
return ((R.SEq(((V)R.TypeOf(x_691)), ((V)"object")) && R.T(x_691)) ? ((V)R.Arr((R.T(_t3595 = R.Pos(R.Get(x_691, KG.k_x))) ? _t3595 : ((V)0)), (R.T(_t3596 = R.Pos(R.Get(x_691, KG.k_y))) ? _t3596 : ((V)0)))) : ((V)R.Arr(R.Pos(x_691), R.Pos(x_691))));
})));
#line 178 "platform"
if ((R.Lt(R.Get(v_686, KG.k_length), ((V)1)) || R.Gt(R.Get(v_686, KG.k_length), ((V)4))))
{
#line 178 "platform"
throw new JsThrow(R.New(GL.c_RangeError.Get(), ((V)"roundRect radii")));
}
#line 178 "platform"
{
foreach (V _it3597 in R.Iter(v_686))
{
V q_692 = default;
q_692 = _it3597;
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
_t3598 = v_686;
var _a3599 = R.ToArr(_t3598);
_t3600 = _a3599.At(0);
tl_687 = _t3600;
_t3601 = _a3599.At(1);
tr_688 = _t3601;
_t3602 = _a3599.At(2);
br_689 = _t3602;
_t3603 = _a3599.At(3);
bl_690 = _t3603;
}
}
}
#line 180 "platform"
return ((V)R.Arr(tl_687, tr_688, br_689, bl_690));
return V.Undef;
}));
#line 298 "platform"
__fontValid_71 = R.Ctor(R.Fn("__fontValid", 1, (V th3604, V v_918) => {
#line 298 "platform"
return R.CallM(((V)R.Re("(\\d*\\.?\\d+)(px|pt|em|rem|%)", "")), KG.k_test, v_918);
return V.Undef;
}));
#line 299 "platform"
__fontNorm_72 = R.Ctor(R.Fn("__fontNorm", 1, (V th3605, V v_919) => {
#line 299 "platform"
return R.CallM(R.CallM(v_919, KG.k_trim), KG.k_replace, ((V)R.Re("\\s+", "g")), ((V)" "));
return V.Undef;
}));
#line 301 "platform"
__canvasInit_73 = R.Ctor(R.Fn("__canvasInit", 1, (V th3606, V el_920) => {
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
__touchDom_76 = R.Ctor(R.Fn("__touchDom", 0, (V th3607) => {
#line 306 "platform"
__domDirty_74 = V.True;
#line 306 "platform"
R.PostInc(ref __domVersion_75, 1);
return V.Undef;
}));
#line 342 "platform"
__call_94 = R.Ctor(R.Fn("__call", 3, (V th3608, V fn_984, V self_985, V ev_986) => {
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
catch (Exception _ex3609)
{
V e_987 = R.Caught(_ex3609);
#line 342 "platform"
R.Call(__reportError_95, V.Undef, e_987);
}
return V.Undef;
}));
#line 343 "platform"
__reportError_95 = R.Ctor(R.Fn("__reportError", 1, (V th3610, V e_988) => {
V _t3611 = default, _t3612 = default, _t3614 = default, _t3615 = default;
#line 343 "platform"
try
{
V ev_989 = default;
#line 343 "platform"
ev_989 = R.New(ErrorEvent_90, ((V)"error"), ((V)JsObject.New().P(KG.k_message, R.Call(GL.c_String.Get(), V.Undef, (R.T(_t3611 = (R.T(_t3612 = e_988) ? R.Get(e_988, KG.k_message) : _t3612)) ? _t3611 : e_988))).P(KG.k_error, e_988)));
#line 343 "platform"
R.Set(ev_989, KG.k_filename, ((V)"game"));
#line 343 "platform"
if (R.T(R.Get(window_2, KG.k__fire2))) {
R.CallM(window_2, KG.k__fire2, ev_989);
}
}
catch (Exception _ex3613)
{
V __990 = R.Caught(_ex3613);
}
#line 343 "platform"
R.CallM(GL.c_console.Get(), KG.k_error, R.Add(((V)"Uncaught "), (R.T(_t3614 = (R.T(_t3615 = e_988) ? R.Get(e_988, KG.k_stack) : _t3615)) ? _t3614 : e_988)));
return V.Undef;
}));
#line 384 "platform"
__walk_98 = R.Ctor(R.Fn("__walk", 2, (V th3616, V root_1064, V fn_1065) => {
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
__camelToKebab_104 = R.Ctor(R.Fn("__camelToKebab", 1, (V th3617, V p_1097) => {
#line 401 "platform"
return R.CallM(p_1097, KG.k_replace, ((V)R.Re("[A-Z]", "g")), ((V)R.Fn("", 1, (V _ath3618, V m_1098) => {
return R.Add(((V)"-"), R.CallM(m_1098, KG.k_toLowerCase));
})));
return V.Undef;
}));
#line 402 "platform"
__kebabToCamel_105 = R.Ctor(R.Fn("__kebabToCamel", 1, (V th3619, V p_1099) => {
#line 402 "platform"
return R.CallM(p_1099, KG.k_replace, ((V)R.Re("-([a-z])", "g")), ((V)R.Fn("", 2, (V _ath3620, V __1100, V c_1101) => {
return R.CallM(c_1101, KG.k_toUpperCase);
})));
return V.Undef;
}));
#line 529 "platform"
__mkEl_123 = R.Ctor(R.Fn("__mkEl", 2, (V th3621, V tag_1303, V svg_1304) => {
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
__decodeEnt_125 = R.Ctor(R.Fn("__decodeEnt", 1, (V th3622, V s_1307) => {
#line 532 "platform"
if (R.Lt(R.CallM(s_1307, KG.k_indexOf, ((V)"&")), ((V)0)))
{
#line 532 "platform"
return s_1307;
}
#line 532 "platform"
return R.CallM(s_1307, KG.k_replace, ((V)R.Re("&(#x[0-9a-f]+|#\\d+|[a-z][a-z0-9]*);?", "gi")), ((V)R.Fn("", 2, (V _ath3623, V m_1308, V e_1309) => {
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
__parseHTML_126 = R.Ctor(R.Fn("__parseHTML", 2, (V th3624, V h_1312, V inSvg_1313) => {
V _t3626 = default, _t3627 = default;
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
cur_1319 = ((V)R.Fn("cur", 0, (V _ath3625) => {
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
svg_1324 = (R.T(_t3626 = R.GetI(svgStack_1318, R.Sub(R.Get(svgStack_1318, KG.k_length), ((V)1)))) ? _t3626 : V.Bool(R.SEq(R.CallM(tagRaw_1323, KG.k_toLowerCase), ((V)"svg"))));
#line 546 "platform"
el_1325 = R.Call(__mkEl_123, V.Undef, (R.T(svg_1324) ? (R.SEq(R.CallM(tagRaw_1323, KG.k_toLowerCase), ((V)"svg")) ? ((V)"svg") : tagRaw_1323) : tagRaw_1323), (R.T(_t3627 = svg_1324) ? V.Bool(R.SNe(R.CallM(tagRaw_1323, KG.k_toLowerCase), ((V)"svg"))) : _t3627));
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
return R.CallM(R.CallM(R.Get(root_1314, KG.k_childNodes), KG.k_slice), KG.k_map, ((V)R.Fn("", 1, (V _ath3628, V c_1343) => {
#line 558 "platform"
R.Set(c_1343, KG.k_parentNode, V.Null);
#line 558 "platform"
return c_1343;
return V.Undef;
})));
return V.Undef;
}));
#line 560 "platform"
__addText_127 = R.Ctor(R.Fn("__addText", 2, (V th3629, V p_1344, V s_1345) => {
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
__escText_128 = R.Ctor(R.Fn("__escText", 1, (V th3630, V s_1348) => {
#line 561 "platform"
return R.CallM(R.CallM(R.CallM(R.CallM(s_1348, KG.k_replace, ((V)R.Re("&", "g")), ((V)"&amp;")), KG.k_replace, ((V)R.Re("<", "g")), ((V)"&lt;")), KG.k_replace, ((V)R.Re(">", "g")), ((V)"&gt;")), KG.k_replace, ((V)R.Re("\\u00a0", "g")), ((V)"&nbsp;"));
return V.Undef;
}));
#line 562 "platform"
__escAttr_129 = R.Ctor(R.Fn("__escAttr", 1, (V th3631, V s_1349) => {
#line 562 "platform"
return R.CallM(R.CallM(R.CallM(s_1349, KG.k_replace, ((V)R.Re("&", "g")), ((V)"&amp;")), KG.k_replace, ((V)R.Re("\"", "g")), ((V)"&quot;")), KG.k_replace, ((V)R.Re("\\u00a0", "g")), ((V)"&nbsp;"));
return V.Undef;
}));
#line 563 "platform"
__serialize_130 = R.Ctor(R.Fn("__serialize", 1, (V th3632, V n_1350) => {
V _t3635 = default, _t3636 = default;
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
foreach (V _it3633 in R.Iter(R.Get(n_1350, KG.k__attrs)))
{
V k_1354 = default;
V v_1355 = default;
var _a3634 = R.ToArr(_it3633);
_t3635 = _a3634.At(0);
k_1354 = _t3635;
_t3636 = _a3634.At(1);
v_1355 = _t3636;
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
__selCompile_132 = R.Ctor(R.Fn("__selCompile", 1, (V th3637, V s_1356) => {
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
__selParse_133 = R.Ctor(R.Fn("__selParse", 1, (V th3638, V s_1358) => {
V _t3642 = default;
V groups_1359 = default;
V i_1360 = default;
V n_1361 = default;
V ws_1362 = default;
V ident_1363 = default;
V compound_1364 = default;
#line 570 "platform"
ws_1362 = R.Ctor(R.Fn("ws", 0, (V th3639) => {
#line 570 "platform"
while ((R.Lt(i_1360, n_1361) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, R.GetI(s_1358, i_1360)))))
{
#line 570 "platform"
R.PostInc(ref i_1360, 1);
}
return V.Undef;
}));
#line 571 "platform"
ident_1363 = R.Ctor(R.Fn("ident", 0, (V th3640) => {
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
compound_1364 = R.Ctor(R.Fn("compound", 0, (V th3641) => {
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
R.CallM(seq_1381, KG.k_push, ((V)JsObject.New().P(KG.k_c, c_1383).P(KG.k_comb, (R.T(R.Get(seq_1381, KG.k_length)) ? (R.T(_t3642 = comb_1382) ? _t3642 : ((V)" ")) : V.Null))));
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
__matchCompound_134 = R.Ctor(R.Fn("__matchCompound", 3, (V th3643, V c_1385, V e_1386, V scope_1387) => {
V _t3644 = default, _t3648 = default, _t3649 = default, _t3650 = default, _t3653 = default, _t3654 = default;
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
cl_1388 = R.Add(R.Add(((V)" "), R.CallM((R.T(_t3644 = R.CallM(e_1386, KG.k_getAttribute, ((V)"class"))) ? _t3644 : ((V)"")), KG.k_replace, ((V)R.Re("\\s+", "g")), ((V)" "))), ((V)" "));
#line 594 "platform"
{
foreach (V _it3645 in R.Iter(R.Get(c_1385, KG.k_cls)))
{
V k_1389 = default;
k_1389 = _it3645;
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
foreach (V _it3646 in R.Iter(R.Get(c_1385, KG.k_attrs)))
{
V nm_1390 = default;
V op_1391 = default;
V v_1392 = default;
var _a3647 = R.ToArr(_it3646);
_t3648 = _a3647.At(0);
nm_1390 = _t3648;
_t3649 = _a3647.At(1);
op_1391 = _t3649;
_t3650 = _a3647.At(2);
v_1392 = _t3650;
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
foreach (V _it3651 in R.Iter(R.Get(c_1385, KG.k_pseudo)))
{
V p_1394 = default;
V arg_1395 = default;
var _a3652 = R.ToArr(_it3651);
_t3653 = _a3652.At(0);
p_1394 = _t3653;
_t3654 = _a3652.At(1);
arg_1395 = _t3654;
{
#line 598 "platform"
{
V _sd3655 = p_1394; int _sw3655 = -1;
if (R.SEq(_sd3655, ((V)"not"))) _sw3655 = 0;
else if (R.SEq(_sd3655, ((V)"is"))) _sw3655 = 1;
else if (R.SEq(_sd3655, ((V)"where"))) _sw3655 = 2;
else if (R.SEq(_sd3655, ((V)"has"))) _sw3655 = 3;
else if (R.SEq(_sd3655, ((V)"first-child"))) _sw3655 = 4;
else if (R.SEq(_sd3655, ((V)"last-child"))) _sw3655 = 5;
else if (R.SEq(_sd3655, ((V)"only-child"))) _sw3655 = 6;
else if (R.SEq(_sd3655, ((V)"first-of-type"))) _sw3655 = 7;
else if (R.SEq(_sd3655, ((V)"last-of-type"))) _sw3655 = 8;
else if (R.SEq(_sd3655, ((V)"nth-child"))) _sw3655 = 9;
else if (R.SEq(_sd3655, ((V)"nth-of-type"))) _sw3655 = 10;
else if (R.SEq(_sd3655, ((V)"nth-last-child"))) _sw3655 = 11;
else if (R.SEq(_sd3655, ((V)"empty"))) _sw3655 = 12;
else if (R.SEq(_sd3655, ((V)"root"))) _sw3655 = 13;
else if (R.SEq(_sd3655, ((V)"scope"))) _sw3655 = 14;
else if (R.SEq(_sd3655, ((V)"checked"))) _sw3655 = 15;
else if (R.SEq(_sd3655, ((V)"disabled"))) _sw3655 = 16;
else if (R.SEq(_sd3655, ((V)"enabled"))) _sw3655 = 17;
else if (R.SEq(_sd3655, ((V)"active"))) _sw3655 = 18;
else if (R.SEq(_sd3655, ((V)"hover"))) _sw3655 = 19;
else if (R.SEq(_sd3655, ((V)"focus"))) _sw3655 = 20;
else if (R.SEq(_sd3655, ((V)"focus-visible"))) _sw3655 = 21;
else if (R.SEq(_sd3655, ((V)"focus-within"))) _sw3655 = 22;
else if (R.SEq(_sd3655, ((V)"placeholder-shown"))) _sw3655 = 23;
if (_sw3655 < 0) _sw3655 = 24;
switch (_sw3655)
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
R.Call(__walk_98, V.Undef, e_1386, ((V)R.Fn("", 1, (V _ath3656, V x_1397) => {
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
sibs_1401 = R.CallM(sibs_1401, KG.k_filter, ((V)R.Fn("", 1, (V _ath3657, V x_1403) => {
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
if (R.T(R.CallM(R.Get(e_1386, KG.k_childNodes), KG.k_some, ((V)R.Fn("", 1, (V _ath3658, V x_1404) => {
V _t3659 = default, _t3660 = default;
return (R.T(_t3659 = V.Bool(R.SEq(R.Get(x_1404, KG.k_nodeType), ((V)1)))) ? _t3659 : (R.T(_t3660 = V.Bool(R.SEq(R.Get(x_1404, KG.k_nodeType), ((V)3)))) ? R.Get(x_1404, KG.k__d) : _t3660));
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
__nth_135 = R.Ctor(R.Fn("__nth", 2, (V th3661, V arg_1405, V idx_1406) => {
V _t3662 = default, _t3663 = default;
V m_1407 = default;
V a_1408 = default;
V b_1409 = default;
#line 622 "platform"
arg_1405 = R.CallM(R.CallM((R.T(_t3662 = arg_1405) ? _t3662 : ((V)"")), KG.k_trim), KG.k_toLowerCase);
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
return (R.T(_t3663 = V.Bool(R.Ge(R.Div(R.Sub(idx_1406, b_1409), a_1408), ((V)0)))) ? V.Bool(R.SEq(R.Mod(R.Sub(idx_1406, b_1409), a_1408), ((V)0))) : _t3663);
return V.Undef;
}));
#line 623 "platform"
__selMatchSeq_136 = R.Ctor(R.Fn("__selMatchSeq", 4, (V th3664, V seq_1410, V k_1411, V e_1412, V scope_1413) => {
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
__selMatchGroups_137 = R.Ctor(R.Fn("__selMatchGroups", 3, (V th3665, V groups_1419, V e_1420, V scope_1421) => {
#line 629 "platform"
{
foreach (V _it3666 in R.Iter(groups_1419))
{
V seq_1422 = default;
seq_1422 = _it3666;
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
__selMatch_138 = R.Ctor(R.Fn("__selMatch", 3, (V th3667, V groups_1423, V e_1424, V scope_1425) => {
#line 630 "platform"
return R.Call(__selMatchGroups_137, V.Undef, groups_1423, e_1424, scope_1425);
return V.Undef;
}));
#line 652 "platform"
__setFocus_140 = R.Ctor(R.Fn("__setFocus", 1, (V th3668, V el_1448) => {
V _t3669 = default;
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
R.CallM(__H_1, KG.k_showKeyboard, R.Get(el_1448, KG.k_value), R.Get(el_1448, KG.k_maxLength), (R.T(_t3669 = R.Get(el_1448, KG.k_placeholder)) ? _t3669 : ((V)"")));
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
__splitTop_148 = R.Ctor(R.Fn("__splitTop", 2, (V th3670, V s_1452, V sep_1453) => {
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
return (R.SEq(sep_1453, ((V)" ")) ? R.CallM(out_1454, KG.k_filter, ((V)R.Fn("", 1, (V _ath3671, V x_1460) => {
return R.Get(x_1460, KG.k_length);
}))) : R.CallM(out_1454, KG.k_map, ((V)R.Fn("", 1, (V _ath3672, V x_1461) => {
return R.CallM(x_1461, KG.k_trim);
}))));
return V.Undef;
}));
#line 686 "platform"
__stripComments_149 = R.Ctor(R.Fn("__stripComments", 1, (V th3673, V t_1462) => {
#line 686 "platform"
return R.CallM(t_1462, KG.k_replace, ((V)R.Re("\\/\\*[\\s\\S]*?\\*\\/", "g")), ((V)""));
return V.Undef;
}));
#line 687 "platform"
__parseDecls_150 = R.Ctor(R.Fn("__parseDecls", 1, (V th3674, V t_1463) => {
V out_1464 = default;
#line 687 "platform"
out_1464 = ((V)R.Arr());
#line 687 "platform"
{
foreach (V _it3675 in R.Iter(R.Call(__splitTop_148, V.Undef, R.Call(__stripComments_149, V.Undef, t_1463), ((V)";"))))
{
V part_1465 = default;
part_1465 = _it3675;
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
__parseBorder_154 = R.Ctor(R.Fn("__parseBorder", 1, (V th3676, V v_1473) => {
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
foreach (V _it3677 in R.Iter(R.Call(__splitTop_148, V.Undef, v_1473, ((V)" "))))
{
V t_1477 = default;
t_1477 = _it3677;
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
__expandShorthand_155 = R.Ctor(R.Fn("__expandShorthand", 2, (V th3678, V n_1479, V v_1480) => {
V _t3682 = default, _t3684 = default, _t3685 = default, _t3686 = default, _t3688 = default, _t3690 = default, _t3691 = default, _t3692 = default, _t3700 = default, _t3701 = default, _t3702 = default, _t3703 = default;
#line 693 "platform"
if ((R.Ge(R.CallM(v_1480, KG.k_indexOf, ((V)"var(")), ((V)0)) && R.T(R.CallM(__SHORTHANDS_156, KG.k_has, n_1479))))
{
#line 693 "platform"
return ((V)R.Arr(((V)R.Arr(n_1479, v_1480))));
}
#line 694 "platform"
{
V _sd3679 = n_1479; int _sw3679 = -1;
if (R.SEq(_sd3679, ((V)"margin"))) _sw3679 = 0;
else if (R.SEq(_sd3679, ((V)"padding"))) _sw3679 = 1;
else if (R.SEq(_sd3679, ((V)"inset"))) _sw3679 = 2;
else if (R.SEq(_sd3679, ((V)"border"))) _sw3679 = 3;
else if (R.SEq(_sd3679, ((V)"border-top"))) _sw3679 = 4;
else if (R.SEq(_sd3679, ((V)"border-right"))) _sw3679 = 5;
else if (R.SEq(_sd3679, ((V)"border-bottom"))) _sw3679 = 6;
else if (R.SEq(_sd3679, ((V)"border-left"))) _sw3679 = 7;
else if (R.SEq(_sd3679, ((V)"border-width"))) _sw3679 = 8;
else if (R.SEq(_sd3679, ((V)"border-style"))) _sw3679 = 9;
else if (R.SEq(_sd3679, ((V)"border-color"))) _sw3679 = 10;
else if (R.SEq(_sd3679, ((V)"border-radius"))) _sw3679 = 11;
else if (R.SEq(_sd3679, ((V)"background"))) _sw3679 = 12;
else if (R.SEq(_sd3679, ((V)"font"))) _sw3679 = 13;
else if (R.SEq(_sd3679, ((V)"flex"))) _sw3679 = 14;
else if (R.SEq(_sd3679, ((V)"gap"))) _sw3679 = 15;
else if (R.SEq(_sd3679, ((V)"grid-gap"))) _sw3679 = 16;
else if (R.SEq(_sd3679, ((V)"overflow"))) _sw3679 = 17;
else if (R.SEq(_sd3679, ((V)"place-items"))) _sw3679 = 18;
else if (R.SEq(_sd3679, ((V)"place-content"))) _sw3679 = 19;
else if (R.SEq(_sd3679, ((V)"word-wrap"))) _sw3679 = 20;
else if (R.SEq(_sd3679, ((V)"list-style"))) _sw3679 = 21;
else if (R.SEq(_sd3679, ((V)"outline"))) _sw3679 = 22;
else if (R.SEq(_sd3679, ((V)"text-decoration"))) _sw3679 = 23;
else if (R.SEq(_sd3679, ((V)"flex-flow"))) _sw3679 = 24;
else if (R.SEq(_sd3679, ((V)"-webkit-user-select"))) _sw3679 = 25;
switch (_sw3679)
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
return R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 2, (V _ath3680, V s_1482, V i_1483) => {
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
return R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 2, (V _ath3681, V s_1485, V i_1486) => {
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
_t3682 = R.Call(__parseBorder_154, V.Undef, v_1480);
var _a3683 = R.ToArr(_t3682);
_t3684 = _a3683.At(0);
w_1487 = _t3684;
_t3685 = _a3683.At(1);
s_1488 = _t3685;
_t3686 = _a3683.At(2);
c_1489 = _t3686;
#line 697 "platform"
o_1490 = ((V)R.Arr());
#line 697 "platform"
{
foreach (V _it3687 in R.Iter(__SIDES_152))
{
V sd_1491 = default;
sd_1491 = _it3687;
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
_t3688 = R.Call(__parseBorder_154, V.Undef, v_1480);
var _a3689 = R.ToArr(_t3688);
_t3690 = _a3689.At(0);
w_1492 = _t3690;
_t3691 = _a3689.At(1);
s_1493 = _t3691;
_t3692 = _a3689.At(2);
c_1494 = _t3692;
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
return R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 2, (V _ath3693, V s_1497, V i_1498) => {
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
return R.CallM(((V)R.Arr(((V)"top-left"), ((V)"top-right"), ((V)"bottom-right"), ((V)"bottom-left"))), KG.k_map, ((V)R.Fn("", 2, (V _ath3694, V c_1502, V i_1503) => {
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
R.CallM(layers_1504, KG.k_forEach, ((V)R.Fn("", 2, (V _ath3695, V L_1510, V li_1511) => {
V _t3697 = default;
V img_1512 = default;
#line 702 "platform"
img_1512 = V.Null;
#line 702 "platform"
{
foreach (V _it3696 in R.Iter(R.Call(__splitTop_148, V.Undef, L_1510, ((V)" "))))
{
V t_1513 = default;
t_1513 = _it3696;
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
R.CallM(imgs_1506, KG.k_push, (R.T(_t3697 = img_1512) ? _t3697 : ((V)"none")));
return V.Undef;
})));
#line 703 "platform"
return ((V)R.Arr(((V)R.Arr(((V)"background-color"), color_1505)), ((V)R.Arr(((V)"background-image"), (R.T(R.CallM(imgs_1506, KG.k_every, ((V)R.Fn("", 1, (V _ath3698, V x_1514) => {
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
foreach (V _it3699 in R.Iter(p_1515))
{
V t_1520 = default;
t_1520 = _it3699;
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
return ((V)R.Arr(((V)R.Arr(((V)"row-gap"), R.GetI(p_1521, ((V)0)))), ((V)R.Arr(((V)"column-gap"), (R.T(_t3700 = R.GetI(p_1521, ((V)1))) ? _t3700 : R.GetI(p_1521, ((V)0)))))));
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
return ((V)R.Arr(((V)R.Arr(((V)"overflow-x"), R.GetI(p_1522, ((V)0)))), ((V)R.Arr(((V)"overflow-y"), (R.T(_t3701 = R.GetI(p_1522, ((V)1))) ? _t3701 : R.GetI(p_1522, ((V)0)))))));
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
return ((V)R.Arr(((V)R.Arr(((V)"align-items"), R.GetI(p_1523, ((V)0)))), ((V)R.Arr(((V)"justify-items"), (R.T(_t3702 = R.GetI(p_1523, ((V)1))) ? _t3702 : R.GetI(p_1523, ((V)0)))))));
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
return ((V)R.Arr(((V)R.Arr(((V)"align-content"), R.GetI(p_1524, ((V)0)))), ((V)R.Arr(((V)"justify-content"), (R.T(_t3703 = R.GetI(p_1524, ((V)1))) ? _t3703 : R.GetI(p_1524, ((V)0)))))));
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
foreach (V _it3704 in R.Iter(p_1525))
{
V t_1527 = default;
t_1527 = _it3704;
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
__expandFont_157 = R.Ctor(R.Fn("__expandFont", 1, (V th3705, V v_1528) => {
V _t3706 = default;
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
R.Set(o_1529, KG.k107_font_u2dfamily, (R.T(_t3706 = R.CallM(R.CallM(parts_1530, KG.k_slice, R.Add(i_1531, ((V)1))), KG.k_join, ((V)" "))) ? _t3706 : ((V)"sans-serif")));
}
#line 723 "platform"
return R.CallM(GL.c_Object.Get(), KG.k_entries, o_1529);
return V.Undef;
}));
#line 724 "platform"
__shorthandGet_158 = R.Ctor(R.Fn("__shorthandGet", 2, (V th3707, V map_1535, V n_1536) => {
V _t3713 = default, _t3714 = default;
V g_1537 = default;
#line 725 "platform"
g_1537 = ((V)R.Fn("g", 1, (V _ath3708, V k_1538) => {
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
a_1540 = R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 1, (V _ath3709, V s_1541) => {
return R.Call(g_1537, V.Undef, R.Add(R.Add(n_1536, ((V)"-")), s_1541));
})));
#line 726 "platform"
if (R.T(R.CallM(a_1540, KG.k_some, ((V)R.Fn("", 1, (V _ath3710, V x_1542) => {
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
a_1543 = R.CallM(__SIDES_152, KG.k_map, ((V)R.Fn("", 1, (V _ath3711, V s_1544) => {
return R.Call(g_1537, V.Undef, s_1544);
})));
#line 727 "platform"
if (R.T(R.CallM(a_1543, KG.k_some, ((V)R.Fn("", 1, (V _ath3712, V x_1545) => {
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
return R.Add(((R.T(i_1547) && R.SNe(i_1547, ((V)"none"))) ? R.Add(i_1547, ((V)" ")) : ((V)"")), (R.T(_t3713 = c_1546) ? _t3713 : ((V)"")));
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
return (R.T(_t3714 = a_1555) ? _t3714 : ((V)""));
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
__parseSheet_159 = R.Ctor(R.Fn("__parseSheet", 2, (V th3715, V text_1559, V origin_1560) => {
V out_1561 = default;
V i_1562 = default;
V n_1563 = default;
V block_1564 = default;
V parseRules_1565 = default;
#line 737 "platform"
block_1564 = R.Ctor(R.Fn("block", 1, (V th3716, V start_1566) => {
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
parseRules_1565 = R.Ctor(R.Fn("parseRules", 3, (V th3717, V t_1571, V media_1572, V arr_1573) => {
V _t3721 = default, _t3722 = default, _t3727 = default, _t3728 = default, _t3729 = default, _t3732 = default;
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
offs_1592 = R.CallM(R.CallM(sel_1590, KG.k_split, ((V)",")), KG.k_map, ((V)R.Fn("", 1, (V _ath3718, V s_1594) => {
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
foreach (V _it3719 in R.Iter(R.Call(__parseDecls_150, V.Undef, decl_1591)))
{
V p_1595 = default;
V v_1596 = default;
var _a3720 = R.ToArr(_it3719);
_t3721 = _a3720.At(0);
p_1595 = _t3721;
_t3722 = _a3720.At(1);
v_1596 = _t3722;
{
#line 742 "platform"
{
foreach (V _it3723 in R.Iter(R.Call(__expandShorthand_155, V.Undef, p_1595, v_1596)))
{
V e_1597 = default;
e_1597 = _it3723;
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
catch (Exception _ex3724)
{
V e_1598 = R.Caught(_ex3724);
#line 744 "platform"
continue;
}
#line 745 "platform"
decls_1583 = ((V)R.Arr());
#line 745 "platform"
{
foreach (V _it3725 in R.Iter(R.Call(__parseDecls_150, V.Undef, body_1581)))
{
V p_1599 = default;
V v_1600 = default;
V imp_1601 = default;
var _a3726 = R.ToArr(_it3725);
_t3727 = _a3726.At(0);
p_1599 = _t3727;
_t3728 = _a3726.At(1);
v_1600 = _t3728;
_t3729 = _a3726.At(2);
imp_1601 = _t3729;
{
#line 745 "platform"
{
foreach (V _it3730 in R.Iter(R.Call(__expandShorthand_155, V.Undef, p_1599, v_1600)))
{
V e_1602 = default;
e_1602 = _it3730;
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
foreach (V _it3731 in R.Iter(sel_1582))
{
V seq_1603 = default;
seq_1603 = _it3731;
{
#line 746 "platform"
R.CallM(arr_1573, KG.k_push, ((V)JsObject.New().P(KG.k_seq, seq_1603).P(KG.k_spec, R.Call(__specificity_160, V.Undef, seq_1603)).P(KG.k_decls, decls_1583).P(KG.k_media, media_1572).P(KG.k_origin, origin_1560).P(KG.k_order, ((V)0)).P(KG.k_pe, (R.T(_t3732 = R.Get(R.Get(R.GetI(seq_1603, R.Sub(R.Get(seq_1603, KG.k_length), ((V)1))), KG.k_c), KG.k_pe)) ? _t3732 : V.Null))));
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
__specificity_160 = R.Ctor(R.Fn("__specificity", 1, (V th3733, V seq_1604) => {
V _t3735 = default, _t3738 = default, _t3739 = default;
V a_1605 = default;
V b_1606 = default;
V c_1607 = default;
#line 748 "platform"
a_1605 = ((V)0);
b_1606 = ((V)0);
c_1607 = ((V)0);
#line 748 "platform"
{
foreach (V _it3734 in R.Iter(seq_1604))
{
V cc_1608 = default;
_t3735 = R.Get(_it3734, KG.k_c);
cc_1608 = _t3735;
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
foreach (V _it3736 in R.Iter(R.Get(cc_1608, KG.k_pseudo)))
{
V p_1609 = default;
V arg_1610 = default;
var _a3737 = R.ToArr(_it3736);
_t3738 = _a3737.At(0);
p_1609 = _t3738;
_t3739 = _a3737.At(1);
arg_1610 = _t3739;
{
#line 748 "platform"
if (((R.SEq(p_1609, ((V)"not")) || R.SEq(p_1609, ((V)"is"))) || R.SEq(p_1609, ((V)"has"))))
{
V mx_1611 = default;
#line 748 "platform"
mx_1611 = ((V)0);
#line 748 "platform"
{
foreach (V _it3740 in R.Iter(arg_1610))
{
V s2_1612 = default;
s2_1612 = _it3740;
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
__collectSheets_166 = R.Ctor(R.Fn("__collectSheets", 0, (V th3741) => {
V _t3747 = default, _t3748 = default, _t3749 = default;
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
all_1613 = ((V)R.ArrSpread(R.Sp(R.CallM(R.Get(__uaSheet_162, KG.k_rules), KG.k_map, ((V)R.Fn("", 1, (V _ath3742, V r_1616) => {
return r_1616;
}))))));
#line 750 "platform"
__keyframes_165 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), R.Get(__uaSheet_162, KG.k_kf));
#line 750 "platform"
ord_1614 = ((V)0);
#line 750 "platform"
{
foreach (V _it3743 in R.Iter(all_1613))
{
V r_1617 = default;
r_1617 = _it3743;
{
#line 750 "platform"
R.Set(r_1617, KG.k_order, R.PostInc(ref ord_1614, 1));
}
}
}
#line 751 "platform"
R.Call(__walk_98, V.Undef, document_384, ((V)R.Fn("", 1, (V _ath3744, V e_1618) => {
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
foreach (V _it3745 in R.Iter(R.Get(R.Get(e_1618, KG.k__parsed), KG.k_rules)))
{
V r_1619 = default;
r_1619 = _it3745;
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
foreach (V _it3746 in R.Iter(all_1613))
{
V r_1620 = default;
r_1620 = _it3746;
{
V c_1621 = default;
#line 754 "platform"
c_1621 = R.Get(R.GetI(R.Get(r_1620, KG.k_seq), R.Sub(R.Get(R.Get(r_1620, KG.k_seq), KG.k_length), ((V)1))), KG.k_c);
#line 754 "platform"
if (R.T(R.Get(c_1621, KG.k_id)))
{
V a_1622 = default;
#line 754 "platform"
a_1622 = (R.T(_t3747 = R.CallM(R.Get(idx_1615, KG.k_id), KG.k_get, R.Get(c_1621, KG.k_id))) ? _t3747 : ((V)R.Arr()));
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
a_1623 = (R.T(_t3748 = R.CallM(R.Get(idx_1615, KG.k_cls), KG.k_get, R.GetI(R.Get(c_1621, KG.k_cls), ((V)0)))) ? _t3748 : ((V)R.Arr()));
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
a_1624 = (R.T(_t3749 = R.CallM(R.Get(idx_1615, KG.k_tag), KG.k_get, R.Get(c_1621, KG.k_tag))) ? _t3749 : ((V)R.Arr()));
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
__mediaOk_168 = R.Ctor(R.Fn("__mediaOk", 1, (V th3750, V m_1625) => {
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
__evalMedia_169 = R.Ctor(R.Fn("__evalMedia", 1, (V th3751, V m_1627) => {
#line 758 "platform"
return R.CallM(R.CallM(m_1627, KG.k_split, ((V)",")), KG.k_some, ((V)R.Fn("", 1, (V _ath3752, V q_1628) => {
V _t3755 = default, _t3756 = default, _t3757 = default, _t3758 = default, _t3759 = default, _t3760 = default, _t3761 = default, _t3762 = default, _t3763 = default, _t3765 = default, _t3766 = default, _t3767 = default, _t3768 = default, _t3770 = default, _t3771 = default, _t3772 = default;
V ok_1629 = default;
#line 758 "platform"
q_1628 = R.CallM(R.CallM(q_1628, KG.k_trim), KG.k_replace, ((V)R.Re("^only\\s+", "")), ((V)""));
#line 758 "platform"
ok_1629 = V.True;
#line 758 "platform"
{
foreach (V _it3753 in R.Iter(R.CallM(q_1628, KG.k_split, ((V)R.Re("\\s+and\\s+", "")))))
{
V part_1630 = default;
part_1630 = _it3753;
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
px_1637 = ((V)R.Fn("px", 1, (V _ath3754, V x_1638) => {
return R.Call(__lenSimple_170, V.Undef, x_1638);
}));
#line 759 "platform"
if (R.SEq(f_1633, ((V)"max-width")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3755 = ok_1629) ? V.Bool(R.Le(W_1635, R.Call(px_1637, V.Undef, v_1634))) : _t3755);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"min-width")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3756 = ok_1629) ? V.Bool(R.Ge(W_1635, R.Call(px_1637, V.Undef, v_1634))) : _t3756);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"max-height")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3757 = ok_1629) ? V.Bool(R.Le(H_1636, R.Call(px_1637, V.Undef, v_1634))) : _t3757);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"min-height")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3758 = ok_1629) ? V.Bool(R.Ge(H_1636, R.Call(px_1637, V.Undef, v_1634))) : _t3758);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"orientation")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3759 = ok_1629) ? (R.SEq(v_1634, ((V)"landscape")) ? V.Bool(R.Ge(W_1635, H_1636)) : V.Bool(R.Gt(H_1636, W_1635))) : _t3759);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"hover")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3760 = ok_1629) ? V.Bool(R.SEq(v_1634, ((V)"none"))) : _t3760);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"pointer")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3761 = ok_1629) ? V.Bool(R.SEq(v_1634, ((V)"coarse"))) : _t3761);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"prefers-reduced-motion")))
{
#line 759 "platform"
ok_1629 = (R.T(_t3762 = ok_1629) ? V.Bool(R.SEq(v_1634, ((V)"no-preference"))) : _t3762);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"min-aspect-ratio")))
{
V a_1639 = default;
V b_1640 = default;
#line 759 "platform"
_t3763 = R.CallM(R.CallM(v_1634, KG.k_split, ((V)"/")), KG.k_map, GL.c_Number.Get());
var _a3764 = R.ToArr(_t3763);
_t3765 = _a3764.At(0);
a_1639 = _t3765;
_t3766 = _a3764.At(1);
b_1640 = _t3766;
#line 759 "platform"
ok_1629 = (R.T(_t3767 = ok_1629) ? V.Bool(R.Ge(R.Div(W_1635, H_1636), R.Div(a_1639, b_1640))) : _t3767);
}
else
{
#line 759 "platform"
if (R.SEq(f_1633, ((V)"max-aspect-ratio")))
{
V a_1641 = default;
V b_1642 = default;
#line 759 "platform"
_t3768 = R.CallM(R.CallM(v_1634, KG.k_split, ((V)"/")), KG.k_map, GL.c_Number.Get());
var _a3769 = R.ToArr(_t3768);
_t3770 = _a3769.At(0);
a_1641 = _t3770;
_t3771 = _a3769.At(1);
b_1642 = _t3771;
#line 759 "platform"
ok_1629 = (R.T(_t3772 = ok_1629) ? V.Bool(R.Le(R.Div(W_1635, H_1636), R.Div(a_1641, b_1642))) : _t3772);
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
__lenSimple_170 = R.Ctor(R.Fn("__lenSimple", 1, (V th3773, V v_1643) => {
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
__matchRules_171 = R.Ctor(R.Fn("__matchRules", 3, (V th3774, V e_1645, V out_1646, V outPE_1647) => {
V _t3777 = default;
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
foreach (V _it3775 in R.Iter(R.CallM(R.CallM(cls_1651, KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")))))
{
V c_1655 = default;
c_1655 = _it3775;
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
foreach (V _it3776 in R.Iter(cand_1649))
{
V r_1657 = default;
r_1657 = _it3776;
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
R.CallM((R.T(_t3777 = R.GetI(outPE_1647, R.Get(r_1657, KG.k_pe))) ? _t3777 : R.SetI(outPE_1647, R.Get(r_1657, KG.k_pe), ((V)R.Arr()))), KG.k_push, r_1657);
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
__selMatchSeqPE_172 = R.Ctor(R.Fn("__selMatchSeqPE", 2, (V th3778, V seq_1658, V e_1659) => {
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
__cascade_173 = R.Ctor(R.Fn("__cascade", 2, (V th3779, V rules_1663, V inline_1664) => {
V _t3786 = default, _t3787 = default, _t3788 = default, _t3791 = default, _t3792 = default, _t3795 = default, _t3796 = default;
V spec_1665 = default;
V imp_1666 = default;
#line 765 "platform"
R.CallM(rules_1663, KG.k_sort, ((V)R.Fn("", 2, (V _ath3780, V a_1667, V b_1668) => {
V _t3781 = default, _t3782 = default;
return (R.T(_t3781 = (R.T(_t3782 = R.Sub(R.Get(a_1667, KG.k_origin), R.Get(b_1668, KG.k_origin))) ? _t3782 : R.Sub(R.Get(a_1667, KG.k_spec), R.Get(b_1668, KG.k_spec)))) ? _t3781 : R.Sub(R.Get(a_1667, KG.k_order), R.Get(b_1668, KG.k_order)));
})));
#line 765 "platform"
spec_1665 = R.New(GL.c_Map.Get());
#line 765 "platform"
imp_1666 = R.New(GL.c_Map.Get());
#line 766 "platform"
{
foreach (V _it3783 in R.Iter(rules_1663))
{
V r_1669 = default;
r_1669 = _it3783;
{
#line 766 "platform"
{
foreach (V _it3784 in R.Iter(R.Get(r_1669, KG.k_decls)))
{
V p_1670 = default;
V v_1671 = default;
V i_1672 = default;
var _a3785 = R.ToArr(_it3784);
_t3786 = _a3785.At(0);
p_1670 = _t3786;
_t3787 = _a3785.At(1);
v_1671 = _t3787;
_t3788 = _a3785.At(2);
i_1672 = _t3788;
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
foreach (V _it3789 in R.Iter(inline_1664))
{
V p_1673 = default;
V o_1674 = default;
var _a3790 = R.ToArr(_it3789);
_t3791 = _a3790.At(0);
p_1673 = _t3791;
_t3792 = _a3790.At(1);
o_1674 = _t3792;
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
foreach (V _it3793 in R.Iter(imp_1666))
{
V p_1675 = default;
V v_1676 = default;
var _a3794 = R.ToArr(_it3793);
_t3795 = _a3794.At(0);
p_1675 = _t3795;
_t3796 = _a3794.At(1);
v_1676 = _t3796;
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
__computeAll_174 = R.Ctor(R.Fn("__computeAll", 0, (V th3797) => {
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
__computeEl_175 = R.Ctor(R.Fn("__computeEl", 3, (V th3798, V e_1678, V pcs_1679, V parentNone_1680) => {
V _t3802 = default, _t3803 = default, _t3804 = default;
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
foreach (V _it3799 in R.Iter(((V)R.Arr(((V)"before"), ((V)"after")))))
{
V k_1687 = default;
k_1687 = _it3799;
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
pe_1691 = ((V)JsObject.New().P(KG.k_nodeType, ((V)1)).P(KG.k__tag, ((V)"span")).P(KG.k__pseudo, V.True).P(KG.k__attrs, R.New(GL.c_Map.Get())).P(KG.k_children, ((V)R.Arr())).P(KG.k_parentNode, e_1678).P(KG.k_isConnected, V.True).P(KG.k_hasAttribute, R.Fn("hasAttribute", 0, (V _ath3800) => {
return V.False;
})).P(KG.k_getAttribute, R.Fn("getAttribute", 0, (V _ath3801) => {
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
R.CallM((R.T(_t3802 = R.Get(e_1678, KG.k__peAbs)) ? _t3802 : R.Set(e_1678, KG.k__peAbs, ((V)R.Arr()))), KG.k_push, pe_1691);
}
else
{
#line 774 "platform"
R.SetI((R.T(_t3803 = R.Get(e_1678, KG.k__pe)) ? _t3803 : R.Set(e_1678, KG.k__pe, ((V)JsObject.New()))), k_1687, ps_1688);
}
}
}
}
}
}
}
#line 775 "platform"
none_1686 = (R.T(_t3804 = parentNone_1680) ? _t3804 : V.Bool(R.SEq(R.Get(cs_1685, KG.k_display), ((V)"none"))));
#line 776 "platform"
{
foreach (V _it3805 in R.Iter(R.Get(e_1678, KG.k_childNodes)))
{
V c_1692 = default;
c_1692 = _it3805;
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
__clearBoxes_176 = R.Ctor(R.Fn("__clearBoxes", 1, (V th3806, V e_1693) => {
#line 777 "platform"
{
foreach (V _it3807 in R.Iter(R.Get(e_1693, KG.k_childNodes)))
{
V c_1694 = default;
c_1694 = _it3807;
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
__inlineMap_177 = R.Ctor(R.Fn("__inlineMap", 1, (V th3808, V e_1695) => {
V m_1696 = default;
#line 778 "platform"
m_1696 = R.New(GL.c_Map.Get());
#line 778 "platform"
{
foreach (V _it3809 in R.Iter(R.Call(__parseDecls_150, V.Undef, R.CallM(R.Get(e_1695, KG.k__attrs), KG.k_get, ((V)"style")))))
{
V d_1697 = default;
d_1697 = _it3809;
{
#line 778 "platform"
{
foreach (V _it3810 in R.Iter(R.Call(__expandShorthand_155, V.Undef, R.GetI(d_1697, ((V)0)), R.GetI(d_1697, ((V)1)))))
{
V x_1698 = default;
x_1698 = _it3810;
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
__resolve_178 = R.Ctor(R.Fn("__resolve", 3, (V th3811, V spec_1699, V pcs_1700, V e_1701) => {
V _t3815 = default, _t3816 = default, _t3820 = default, _t3821 = default, _t3825 = default, _t3826 = default;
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
foreach (V _it3812 in R.ForIn(pcs_1700))
{
V k_1706 = default;
k_1706 = _it3812;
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
foreach (V _it3813 in R.Iter(spec_1699))
{
V p_1707 = default;
V v_1708 = default;
var _a3814 = R.ToArr(_it3813);
_t3815 = _a3814.At(0);
p_1707 = _t3815;
_t3816 = _a3814.At(1);
v_1708 = _t3816;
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
sub_1703 = ((V)R.Fn("sub", 1, (V _ath3817, V v_1709) => {
return (R.Ge(R.CallM(v_1709, KG.k_indexOf, ((V)"var(")), ((V)0)) ? R.Call(__subVar_179, V.Undef, v_1709, cs_1702) : v_1709);
}));
#line 785 "platform"
longs_1704 = R.New(GL.c_Map.Get());
#line 785 "platform"
{
foreach (V _it3818 in R.Iter(spec_1699))
{
V p_1710 = default;
V v_1711 = default;
var _a3819 = R.ToArr(_it3818);
_t3820 = _a3819.At(0);
p_1710 = _t3820;
_t3821 = _a3819.At(1);
v_1711 = _t3821;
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
foreach (V _it3822 in R.Iter(R.Call(__expandShorthand_155, V.Undef, p_1710, R.Call(sub_1703, V.Undef, v_1711))))
{
V x_1712 = default;
x_1712 = _it3822;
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
foreach (V _it3823 in R.Iter(longs_1704))
{
V p_1713 = default;
V v0_1714 = default;
var _a3824 = R.ToArr(_it3823);
_t3825 = _a3824.At(0);
p_1713 = _t3825;
_t3826 = _a3824.At(1);
v0_1714 = _t3826;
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
foreach (V _it3827 in R.Iter(__INHERITED_146))
{
V p_1716 = default;
p_1716 = _it3827;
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
foreach (V _it3828 in R.ForIn(__INITIAL_147))
{
V p_1717 = default;
p_1717 = _it3828;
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
__subVar_179 = R.Ctor(R.Fn("__subVar", 3, (V th3829, V v_1718, V cs_1719, V depth_1720) => {
V _t3830 = default;
#line 797 "platform"
depth_1720 = (R.T(_t3830 = depth_1720) ? _t3830 : ((V)0));
#line 797 "platform"
if (R.Gt(depth_1720, ((V)8)))
{
#line 797 "platform"
return v_1718;
}
#line 797 "platform"
return R.CallM(v_1718, KG.k_replace, ((V)R.Re("var\\(\\s*(--[A-Za-z0-9_-]+)\\s*(?:,\\s*((?:[^()]|\\([^()]*\\))*))?\\)", "g")), ((V)R.Fn("", 3, (V _ath3831, V m_1721, V n_1722, V fb_1723) => {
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
__fontSizePx_180 = R.Ctor(R.Fn("__fontSizePx", 2, (V th3832, V v_1725, V pfs_1726) => {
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
__lenEval_182 = R.Ctor(R.Fn("__lenEval", 2, (V th3833, V v_1729, V ctx_1730) => {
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
catch (Exception _ex3834)
{
V e_1732 = R.Caught(_ex3834);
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
__parseExpr_183 = R.Ctor(R.Fn("__parseExpr", 1, (V th3835, V s_1733) => {
V i_1734 = default;
V n_1735 = default;
V ws_1736 = default;
V prim_1737 = default;
V prod_1738 = default;
V sum_1739 = default;
V e_1740 = default;
#line 805 "platform"
ws_1736 = R.Ctor(R.Fn("ws", 0, (V th3836) => {
#line 805 "platform"
while ((R.Lt(i_1734, n_1735) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, R.GetI(s_1733, i_1734)))))
{
#line 805 "platform"
R.PostInc(ref i_1734, 1);
}
return V.Undef;
}));
#line 806 "platform"
prim_1737 = R.Ctor(R.Fn("prim", 0, (V th3837) => {
V _t3838 = default;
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
return ((V)JsObject.New().P(KG.k_t, ((V)"n")).P(KG.k_v, R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(m_1742, ((V)1)))).P(KG.k_u, R.CallM((R.T(_t3838 = R.GetI(m_1742, ((V)2))) ? _t3838 : ((V)"")), KG.k_toLowerCase)));
return V.Undef;
}));
#line 810 "platform"
prod_1738 = R.Ctor(R.Fn("prod", 0, (V th3839) => {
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
sum_1739 = R.Ctor(R.Fn("sum", 0, (V th3840) => {
V _t3841 = default;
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
if (((R.SEq(c_1755, ((V)"+")) || R.SEq(c_1755, ((V)"-"))) && R.T(R.CallM(((V)R.Re("\\s", "")), KG.k_test, (R.T(_t3841 = R.GetI(s_1733, R.Add(i_1734, ((V)1)))) ? _t3841 : ((V)" "))))))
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
__evalExpr_184 = R.Ctor(R.Fn("__evalExpr", 2, (V th3842, V e_1757, V c_1758) => {
#line 813 "platform"
{
V _sd3843 = R.Get(e_1757, KG.k_t); int _sw3843 = -1;
if (R.SEq(_sd3843, ((V)"n"))) _sw3843 = 0;
else if (R.SEq(_sd3843, ((V)"+"))) _sw3843 = 1;
else if (R.SEq(_sd3843, ((V)"-"))) _sw3843 = 2;
else if (R.SEq(_sd3843, ((V)"*"))) _sw3843 = 3;
else if (R.SEq(_sd3843, ((V)"/"))) _sw3843 = 4;
else if (R.SEq(_sd3843, ((V)"min"))) _sw3843 = 5;
else if (R.SEq(_sd3843, ((V)"max"))) _sw3843 = 6;
else if (R.SEq(_sd3843, ((V)"clamp"))) _sw3843 = 7;
else if (R.SEq(_sd3843, ((V)"env"))) _sw3843 = 8;
switch (_sw3843)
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
V _sd3844 = R.Get(e_1757, KG.k_u); int _sw3844 = -1;
if (R.SEq(_sd3844, ((V)""))) _sw3844 = 0;
else if (R.SEq(_sd3844, ((V)"px"))) _sw3844 = 1;
else if (R.SEq(_sd3844, ((V)"%"))) _sw3844 = 2;
else if (R.SEq(_sd3844, ((V)"em"))) _sw3844 = 3;
else if (R.SEq(_sd3844, ((V)"rem"))) _sw3844 = 4;
else if (R.SEq(_sd3844, ((V)"vh"))) _sw3844 = 5;
else if (R.SEq(_sd3844, ((V)"dvh"))) _sw3844 = 6;
else if (R.SEq(_sd3844, ((V)"svh"))) _sw3844 = 7;
else if (R.SEq(_sd3844, ((V)"lvh"))) _sw3844 = 8;
else if (R.SEq(_sd3844, ((V)"vw"))) _sw3844 = 9;
else if (R.SEq(_sd3844, ((V)"dvw"))) _sw3844 = 10;
else if (R.SEq(_sd3844, ((V)"vmin"))) _sw3844 = 11;
else if (R.SEq(_sd3844, ((V)"vmax"))) _sw3844 = 12;
else if (R.SEq(_sd3844, ((V)"pt"))) _sw3844 = 13;
else if (R.SEq(_sd3844, ((V)"cm"))) _sw3844 = 14;
else if (R.SEq(_sd3844, ((V)"mm"))) _sw3844 = 15;
else if (R.SEq(_sd3844, ((V)"in"))) _sw3844 = 16;
else if (R.SEq(_sd3844, ((V)"ch"))) _sw3844 = 17;
else if (R.SEq(_sd3844, ((V)"ex"))) _sw3844 = 18;
if (_sw3844 < 0) _sw3844 = 19;
switch (_sw3844)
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
foreach (V _it3845 in R.Iter(R.Get(e_1757, KG.k_a)))
{
V x_1769 = default;
x_1769 = _it3845;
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
foreach (V _it3846 in R.Iter(R.Get(e_1757, KG.k_a)))
{
V x_1772 = default;
x_1772 = _it3846;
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
__rootFs_186 = R.Ctor(R.Fn("__rootFs", 0, (V th3847) => {
V r_1778 = default;
#line 825 "platform"
r_1778 = R.Get(document_384, KG.k_documentElement);
#line 825 "platform"
return ((R.T(r_1778) && R.T(R.Get(r_1778, KG.k__cs))) ? R.Get(R.Get(r_1778, KG.k__cs), KG.k___fs) : ((V)16));
return V.Undef;
}));
#line 827 "platform"
getComputedStyle_187 = R.Ctor(R.Fn("getComputedStyle", 2, (V th3848, V el_1779, V pe_1780) => {
V _t3849 = default, _t3850 = default, _t3851 = default, _t3852 = default;
V cs_1781 = default;
V b_1782 = default;
V o_1783 = default;
#line 827 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 827 "platform"
cs_1781 = (R.T(_t3849 = (R.T(_t3850 = (R.T(_t3851 = (R.T(_t3852 = pe_1780) ? R.Get(el_1779, KG.k__pe) : _t3852)) ? R.GetI(R.Get(el_1779, KG.k__pe), R.CallM(pe_1780, KG.k_replace, ((V)R.Re(":", "g")), ((V)""))) : _t3851)) ? _t3850 : R.Get(el_1779, KG.k__cs))) ? _t3849 : ((V)JsObject.New()));
#line 827 "platform"
b_1782 = R.Get(el_1779, KG.k__box);
#line 828 "platform"
o_1783 = ((V)JsObject.New().P(KG.k_getPropertyValue, R.Ctor(R.Fn("getPropertyValue", 1, (V th3853, V p_1784) => {
V _t3854 = default, _t3855 = default;
V v_1785 = default;
#line 828 "platform"
if (R.T(R.CallM(p_1784, KG.k_startsWith, ((V)"--"))))
{
#line 828 "platform"
return (R.T(_t3854 = R.GetI(cs_1781, p_1784)) ? _t3854 : ((V)""));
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
return R.Add((R.T(_t3855 = R.Get(cs_1781, KG.k___fs)) ? _t3855 : ((V)16)), ((V)"px"));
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
return R.New(GL.c_Proxy.Get(), o_1783, ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 2, (V th3856, V t_1787, V p_1788) => {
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
__layoutNow_193 = R.Ctor(R.Fn("__layoutNow", 0, (V th3857) => {
V _t3859 = default, _t3860 = default;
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
catch (Exception _ex3858)
{
V e_1789 = R.Caught(_ex3858);
#line 835 "platform"
R.CallM(GL.c_console.Get(), KG.k_error, R.Add(((V)"layout error "), (R.T(_t3859 = (R.T(_t3860 = e_1789) ? R.Get(e_1789, KG.k_stack) : _t3860)) ? _t3859 : e_1789)));
}
#line 835 "platform"
R.Call(__touchPaint_262, V.Undef);
return V.Undef;
}));
#line 838 "platform"
__fontOf_196 = R.Ctor(R.Fn("__fontOf", 1, (V th3861, V cs_1793) => {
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
__fontMetrics_198 = R.Ctor(R.Fn("__fontMetrics", 1, (V th3862, V font_1796) => {
V _t3863 = default;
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
m_1797 = ((V)JsObject.New().P(KG.k_asc, R.GetI(t_1798, ((V)5))).P(KG.k_desc, R.GetI(t_1798, ((V)6))).P(KG.k_gap, (R.T(_t3863 = R.GetI(t_1798, ((V)7))) ? _t3863 : ((V)0))));
#line 840 "platform"
R.CallM(__fmCache_197, KG.k_set, font_1796, m_1797);
#line 840 "platform"
return m_1797;
return V.Undef;
}));
#line 841 "platform"
__lineHeight_199 = R.Ctor(R.Fn("__lineHeight", 2, (V th3864, V cs_1799, V fm_1800) => {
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
__textW_200 = R.Ctor(R.Fn("__textW", 3, (V th3865, V font_1802, V s_1803, V ls_1804) => {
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
__ls_201 = R.Ctor(R.Fn("__ls", 1, (V th3866, V cs_1806) => {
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
__isBlockLevel_202 = R.Ctor(R.Fn("__isBlockLevel", 1, (V th3867, V cs_1808) => {
V _t3868 = default, _t3869 = default, _t3870 = default, _t3871 = default, _t3872 = default;
V d_1809 = default;
#line 844 "platform"
d_1809 = R.Get(cs_1808, KG.k_display);
#line 844 "platform"
return (R.T(_t3868 = (R.T(_t3869 = (R.T(_t3870 = (R.T(_t3871 = (R.T(_t3872 = V.Bool(R.SEq(d_1809, ((V)"block")))) ? _t3872 : V.Bool(R.SEq(d_1809, ((V)"flex"))))) ? _t3871 : V.Bool(R.SEq(d_1809, ((V)"grid"))))) ? _t3870 : V.Bool(R.SEq(d_1809, ((V)"list-item"))))) ? _t3869 : V.Bool(R.SEq(d_1809, ((V)"table"))))) ? _t3868 : V.Bool(R.SEq(d_1809, ((V)"flow-root"))));
return V.Undef;
}));
#line 845 "platform"
__isAbs_203 = R.Ctor(R.Fn("__isAbs", 1, (V th3873, V cs_1810) => {
V _t3874 = default;
#line 845 "platform"
return (R.T(_t3874 = V.Bool(R.SEq(R.Get(cs_1810, KG.k_position), ((V)"absolute")))) ? _t3874 : V.Bool(R.SEq(R.Get(cs_1810, KG.k_position), ((V)"fixed"))));
return V.Undef;
}));
#line 847 "platform"
__isReplaced_205 = R.Ctor(R.Fn("__isReplaced", 1, (V th3875, V e_1811) => {
#line 847 "platform"
return R.CallM(__REPLACED_204, KG.k_has, R.Get(e_1811, KG.k__tag));
return V.Undef;
}));
#line 848 "platform"
__inner_206 = R.Ctor(R.Fn("__inner", 1, (V th3876, V cs_1812) => {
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
__blockify_207 = R.Ctor(R.Fn("__blockify", 1, (V th3877, V d_1814) => {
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
__edges_208 = R.Ctor(R.Fn("__edges", 3, (V th3878, V e_1815, V cs_1816, V cbW_1817) => {
V c_1818 = default;
V bw_1819 = default;
V m_1820 = default;
#line 850 "platform"
c_1818 = ((V)JsObject.New().P(KG.k_pct, cbW_1817).P(KG.k_fs, R.Get(cs_1816, KG.k___fs)));
#line 850 "platform"
bw_1819 = ((V)R.Fn("bw", 1, (V _ath3879, V s_1821) => {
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
m_1820 = ((V)R.Fn("m", 1, (V _ath3880, V s_1824) => {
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
__mnum_209 = R.Ctor(R.Fn("__mnum", 1, (V th3881, V v_1826) => {
#line 853 "platform"
return (R.SEq(v_1826, ((V)"auto")) ? ((V)0) : v_1826);
return V.Undef;
}));
#line 854 "platform"
__specW_210 = R.Ctor(R.Fn("__specW", 4, (V th3882, V e_1827, V cs_1828, V cbW_1829, V E_1830) => {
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
__specH_211 = R.Ctor(R.Fn("__specH", 4, (V th3883, V e_1833, V cs_1834, V cbH_1835, V E_1836) => {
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
__clampW_212 = R.Ctor(R.Fn("__clampW", 4, (V th3884, V w_1839, V cs_1840, V cbW_1841, V E_1842) => {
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
__clampH_213 = R.Ctor(R.Fn("__clampH", 4, (V th3885, V h_1848, V cs_1849, V cbH_1850, V E_1851) => {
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
__aspect_214 = R.Ctor(R.Fn("__aspect", 1, (V th3886, V cs_1859) => {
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
p_1861 = R.CallM(R.CallM(R.CallM(R.CallM(v_1860, KG.k_replace, ((V)"auto"), ((V)"")), KG.k_trim), KG.k_split, ((V)"/")), KG.k_map, ((V)R.Fn("", 1, (V _ath3887, V x_1862) => {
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
__layoutRoot_215 = R.Ctor(R.Fn("__layoutRoot", 0, (V th3888) => {
V _t3889 = default, _t3890 = default;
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
R.Call(__shiftBox_218, V.Undef, n_1868, (R.T(_t3889 = R.Get(b_1869, KG.k__relDx)) ? _t3889 : ((V)0)), (R.T(_t3890 = R.Get(b_1869, KG.k__relDy)) ? _t3890 : ((V)0)));
}
#line 865 "platform"
{
foreach (V _it3891 in R.Iter(R.Get(n_1868, KG.k_childNodes)))
{
V c_1870 = default;
c_1870 = _it3891;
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
__flushAbs_216 = R.Ctor(R.Fn("__flushAbs", 5, (V th3892, V holder_1871, V x_1872, V y_1873, V w_1874, V h_1875) => {
V list_1876 = default;
#line 867 "platform"
list_1876 = R.Get(holder_1871, KG.k_abs);
#line 867 "platform"
R.Set(holder_1871, KG.k_abs, ((V)R.Arr()));
#line 867 "platform"
{
foreach (V _it3893 in R.Iter(list_1876))
{
V it_1877 = default;
it_1877 = _it3893;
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
__layoutAbs_217 = R.Ctor(R.Fn("__layoutAbs", 6, (V th3894, V e_1880, V cx_1881, V cy_1882, V cw_1883, V ch_1884, V it_1885) => {
V _t3895 = default, _t3896 = default;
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
avail_1905 = R.Sub(R.Sub(R.Sub(cw_1883, (R.T(_t3895 = L_1890) ? _t3895 : ((V)0))), (R.T(_t3896 = R_1891) ? _t3896 : ((V)0))), mh_1896);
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
__shiftBox_218 = R.Ctor(R.Fn("__shiftBox", 3, (V th3897, V e_1906, V dx_1907, V dy_1908) => {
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
foreach (V _it3898 in R.Iter(R.Get(b_1911, KG.k_lines)))
{
V ln_1912 = default;
ln_1912 = _it3898;
{
#line 883 "platform"
R.Set(ln_1912, KG.k_y, R.Add(R.Get(ln_1912, KG.k_y), dy_1908));
#line 883 "platform"
{
foreach (V _it3899 in R.Iter(R.Get(ln_1912, KG.k_frags)))
{
V f_1913 = default;
f_1913 = _it3899;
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
foreach (V _it3900 in R.Iter(R.Get(b_1911, KG.k_anonLines)))
{
V L_1914 = default;
L_1914 = _it3900;
{
#line 883 "platform"
if (R.T(L_1914))
{
#line 883 "platform"
{
foreach (V _it3901 in R.Iter(L_1914))
{
V ln_1915 = default;
ln_1915 = _it3901;
{
#line 883 "platform"
R.Set(ln_1915, KG.k_y, R.Add(R.Get(ln_1915, KG.k_y), dy_1908));
#line 883 "platform"
{
foreach (V _it3902 in R.Iter(R.Get(ln_1915, KG.k_frags)))
{
V f_1916 = default;
f_1916 = _it3902;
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
foreach (V _it3903 in R.Iter(R.Get(n_1910, KG.k_childNodes)))
{
V c_1917 = default;
c_1917 = _it3903;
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
__layoutBlockLevel_219 = R.Ctor(R.Fn("__layoutBlockLevel", 6, (V th3904, V e_1918, V x_1919, V y_1920, V cbW_1921, V cbH_1922, V o_1923) => {
V _t3905 = default, _t3906 = default;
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
o_1923 = (R.T(_t3905 = o_1923) ? _t3905 : ((V)JsObject.New()));
#line 886 "platform"
cs_1924 = R.Get(e_1918, KG.k__cs);
#line 886 "platform"
E_1925 = (R.T(_t3906 = R.Get(o_1923, KG.k_E)) ? _t3906 : R.Call(__edges_208, V.Undef, e_1918, cs_1924, cbW_1921));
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
if ((((R.SEq(R.Get(e_1918, KG.k__tag), ((V)"button")) && R.SEq(inner_1943, ((V)"flow"))) && !(hSpec_1936).IsNullish) && R.Gt(R.Get(box_1938, KG.k_chei), contentH_1942)))
{
V d_1951 = default;
#line 913 "platform"
d_1951 = R.Div(R.Sub(R.Get(box_1938, KG.k_chei), contentH_1942), ((V)2));
#line 914 "platform"
if (R.T(R.Get(box_1938, KG.k_lines)))
{
#line 914 "platform"
{
foreach (V _it3907 in R.Iter(R.Get(box_1938, KG.k_lines)))
{
V ln_1952 = default;
ln_1952 = _it3907;
{
#line 914 "platform"
R.Set(ln_1952, KG.k_y, R.Add(R.Get(ln_1952, KG.k_y), d_1951));
#line 914 "platform"
{
foreach (V _it3908 in R.Iter(R.Get(ln_1952, KG.k_frags)))
{
V f_1953 = default;
f_1953 = _it3908;
{
#line 914 "platform"
if (!(R.Get(f_1953, KG.k_x)).IsUndef)
{
#line 914 "platform"
R.Set(f_1953, KG.k_y, R.Add(R.Get(f_1953, KG.k_y), d_1951));
}
}
}
}
}
}
}
}
#line 915 "platform"
if (!(R.Get(box_1938, KG.k_contentBottom)).IsNullish)
{
#line 915 "platform"
R.Set(box_1938, KG.k_contentBottom, R.Add(R.Get(box_1938, KG.k_contentBottom), d_1951));
}
#line 916 "platform"
{
foreach (V _it3909 in R.Iter(R.Get(e_1918, KG.k_childNodes)))
{
V c_1954 = default;
c_1954 = _it3909;
{
#line 916 "platform"
if ((((R.SEq(R.Get(c_1954, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_1954, KG.k__box))) && R.T(R.Get(c_1954, KG.k__cs))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_1954, KG.k__cs)))))
{
#line 916 "platform"
R.Call(__shiftBox_218, V.Undef, c_1954, ((V)0), d_1951);
}
}
}
}
}
#line 918 "platform"
R.Set(box_1938, KG.k_ch, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(box_1938, KG.k_ph), R.Add((!(R.Get(box_1938, KG.k_contentBottom)).IsNullish ? R.Sub(R.Get(box_1938, KG.k_contentBottom), R.Add(by_1932, R.Get(E_1925, KG.k_bt))) : R.Add(R.Add(contentH_1942, R.Get(E_1925, KG.k_pt)), R.Get(E_1925, KG.k_pb))), R.Mul(R.Get(E_1925, KG.k_pb), ((V)0)))));
#line 918 "platform"
R.Set(box_1938, KG.k_cw, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(box_1938, KG.k_pw), (!(R.Get(box_1938, KG.k_contentRight)).IsNullish ? R.Sub(R.Get(box_1938, KG.k_contentRight), R.Add(bx_1931, R.Get(E_1925, KG.k_bl))) : ((V)0))));
#line 919 "platform"
if ((R.T(R.Get(e_1918, KG.k__peAbs)) && R.T(holder_1940)))
{
#line 919 "platform"
{
foreach (V _it3910 in R.Iter(R.Get(e_1918, KG.k__peAbs)))
{
V pe_1955 = default;
pe_1955 = _it3910;
{
#line 919 "platform"
R.CallM(R.Get(holder_1940, KG.k_abs), KG.k_push, ((V)JsObject.New().P(KG.k_el, pe_1955).P(KG.k_sx, cx_1933).P(KG.k_sy, cy_1934)));
}
}
}
}
#line 920 "platform"
if (R.T(holder_1940))
{
#line 920 "platform"
R.CallM(__absQ_190, KG.k_pop);
#line 920 "platform"
R.Call(__flushAbs_216, V.Undef, holder_1940, R.Add(bx_1931, R.Get(E_1925, KG.k_bl)), R.Add(by_1932, R.Get(E_1925, KG.k_bt)), R.Get(box_1938, KG.k_pw), R.Get(box_1938, KG.k_ph));
}
#line 921 "platform"
if (R.T(vp_1941))
{
#line 921 "platform"
R.Call(__flushAbs_216, V.Undef, vp_1941, ((V)0), ((V)0), GL.c_innerWidth.Get(), GL.c_innerHeight.Get());
}
#line 922 "platform"
if (R.SEq(R.Get(cs_1924, KG.k_position), ((V)"relative")))
{
V c_1956 = default;
V L_1957 = default;
V R_1958 = default;
V T_1959 = default;
V B_1960 = default;
V dx_1961 = default;
V dy_1962 = default;
#line 922 "platform"
c_1956 = ((V)JsObject.New().P(KG.k_pct, cbW_1921).P(KG.k_fs, R.Get(cs_1924, KG.k___fs)));
#line 922 "platform"
L_1957 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1924, KG.k_left), c_1956);
R_1958 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1924, KG.k_right), c_1956);
T_1959 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1924, KG.k_top), ((V)JsObject.New().P(KG.k_pct, cbH_1922).P(KG.k_fs, R.Get(cs_1924, KG.k___fs))));
B_1960 = R.Call(__lenEval_182, V.Undef, R.Get(cs_1924, KG.k_bottom), ((V)JsObject.New().P(KG.k_pct, cbH_1922).P(KG.k_fs, R.Get(cs_1924, KG.k___fs))));
#line 922 "platform"
dx_1961 = (!(L_1957).IsNullish ? L_1957 : (!(R_1958).IsNullish ? R.Neg(R_1958) : ((V)0)));
dy_1962 = (!(T_1959).IsNullish ? T_1959 : (!(B_1960).IsNullish ? R.Neg(B_1960) : ((V)0)));
#line 922 "platform"
if ((R.T(dx_1961) || R.T(dy_1962)))
{
#line 922 "platform"
R.Set(box_1938, KG.k__relDx, dx_1961);
#line 922 "platform"
R.Set(box_1938, KG.k__relDy, dy_1962);
}
}
#line 924 "platform"
if (R.Gt(R.Get(e_1918, KG.k_scrollTop_), ((V)0)))
{
V mx_1963 = default;
#line 924 "platform"
mx_1963 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Get(box_1938, KG.k_ch), R.Get(box_1938, KG.k_ph)));
#line 924 "platform"
if (R.Gt(R.Get(e_1918, KG.k_scrollTop_), mx_1963))
{
#line 924 "platform"
R.Set(e_1918, KG.k_scrollTop_, mx_1963);
}
}
#line 925 "platform"
if (R.Gt(R.Get(e_1918, KG.k_scrollLeft_), ((V)0)))
{
V mx_1964 = default;
#line 925 "platform"
mx_1964 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Get(box_1938, KG.k_cw), R.Get(box_1938, KG.k_pw)));
#line 925 "platform"
if (R.Gt(R.Get(e_1918, KG.k_scrollLeft_), mx_1964))
{
#line 925 "platform"
R.Set(e_1918, KG.k_scrollLeft_, mx_1964);
}
}
#line 926 "platform"
return box_1938;
return V.Undef;
}));
#line 927 "platform"
__applyRel_220 = R.Ctor(R.Fn("__applyRel", 0, (V th3911) => {
return V.Undef;
}));
#line 929 "platform"
__replacedSize_221 = R.Ctor(R.Fn("__replacedSize", 6, (V th3912, V e_1965, V cs_1966, V E_1967, V cbW_1968, V cbH_1969, V forcedW_1970) => {
V _t3913 = default;
V t_1971 = default;
V iw_1972 = default;
V ih_1973 = default;
#line 929 "platform"
t_1971 = R.Get(e_1965, KG.k__tag);
#line 929 "platform"
iw_1972 = ((V)300);
ih_1973 = ((V)150);
#line 930 "platform"
if (R.SEq(t_1971, ((V)"canvas")))
{
#line 930 "platform"
iw_1972 = R.Get(e_1965, KG.k_width);
#line 930 "platform"
ih_1973 = R.Get(e_1965, KG.k_height);
}
else
{
#line 930 "platform"
if (R.SEq(t_1971, ((V)"svg")))
{
V vb_1974 = default;
V aw_1975 = default;
V ah_1976 = default;
#line 930 "platform"
vb_1974 = R.CallM(R.CallM((R.T(_t3913 = R.CallM(e_1965, KG.k_getAttribute, ((V)"viewbox"))) ? _t3913 : ((V)"")), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_map, GL.c_Number.Get());
#line 930 "platform"
aw_1975 = R.CallM(e_1965, KG.k_getAttribute, ((V)"width"));
ah_1976 = R.CallM(e_1965, KG.k_getAttribute, ((V)"height"));
#line 930 "platform"
if ((R.T(aw_1975) && R.T(ah_1976)))
{
#line 930 "platform"
iw_1972 = R.Call(GL.c_parseFloat.Get(), V.Undef, aw_1975);
#line 930 "platform"
ih_1973 = R.Call(GL.c_parseFloat.Get(), V.Undef, ah_1976);
}
else
{
#line 930 "platform"
if ((R.SEq(R.Get(vb_1974, KG.k_length), ((V)4)) && R.T(R.GetI(vb_1974, ((V)2)))))
{
#line 930 "platform"
iw_1972 = ((V)300);
#line 930 "platform"
ih_1973 = R.Div(R.Mul(((V)300), R.GetI(vb_1974, ((V)3))), R.GetI(vb_1974, ((V)2)));
}
}
}
else
{
#line 931 "platform"
if (R.SEq(t_1971, ((V)"input")))
{
V ty_1977 = default;
#line 931 "platform"
ty_1977 = R.Get(e_1965, KG.k_type);
#line 931 "platform"
if (R.SEq(ty_1977, ((V)"range")))
{
#line 931 "platform"
iw_1972 = ((V)129);
#line 931 "platform"
ih_1973 = ((V)16);
}
else
{
#line 931 "platform"
if ((R.SEq(ty_1977, ((V)"checkbox")) || R.SEq(ty_1977, ((V)"radio"))))
{
#line 931 "platform"
iw_1972 = ((V)13);
#line 931 "platform"
ih_1973 = ((V)13);
}
else
{
V fm_1978 = default;
#line 931 "platform"
fm_1978 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, cs_1966));
#line 931 "platform"
iw_1972 = R.Add(R.Add(R.Add(R.Add(R.Mul(R.Call(__textW_200, V.Undef, R.Call(__fontOf_196, V.Undef, cs_1966), ((V)"x"), ((V)0)), ((V)20)), R.Get(E_1967, KG.k_pl)), R.Get(E_1967, KG.k_pr)), R.Get(E_1967, KG.k_bl)), R.Get(E_1967, KG.k_br));
#line 931 "platform"
ih_1973 = R.Add(R.Add(R.Add(R.Add(R.CallM(GL.c_Math.Get(), KG.k_round, R.Call(__lineHeight_199, V.Undef, R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), cs_1966, ((V)JsObject.New().P(KG.k105_line_u2dheight, ((V)"normal")))), fm_1978)), R.Get(E_1967, KG.k_pt)), R.Get(E_1967, KG.k_pb)), R.Get(E_1967, KG.k_bt)), R.Get(E_1967, KG.k_bb));
#line 931 "platform"
return R.CallN(__sizeWithSpec_222, V.Undef, cs_1966, E_1967, cbW_1968, cbH_1969, iw_1972, ih_1973, forcedW_1970, V.True);
}
}
}
else
{
#line 932 "platform"
if (R.SEq(t_1971, ((V)"select")))
{
V f_1979 = default;
V mw_1980 = default;
V fm_1981 = default;
#line 932 "platform"
f_1979 = R.Call(__fontOf_196, V.Undef, cs_1966);
#line 932 "platform"
mw_1980 = ((V)0);
#line 932 "platform"
{
foreach (V _it3914 in R.Iter(R.Get(e_1965, KG.k_options)))
{
V op_1982 = default;
op_1982 = _it3914;
{
#line 932 "platform"
mw_1980 = R.CallM(GL.c_Math.Get(), KG.k_max, mw_1980, R.Call(__textW_200, V.Undef, f_1979, R.Get(op_1982, KG.k_textContent), ((V)0)));
}
}
}
#line 932 "platform"
fm_1981 = R.Call(__fontMetrics_198, V.Undef, f_1979);
#line 932 "platform"
iw_1972 = R.Add(R.Add(R.Add(R.Add(R.Add(mw_1980, ((V)24)), R.Get(E_1967, KG.k_pl)), R.Get(E_1967, KG.k_pr)), R.Get(E_1967, KG.k_bl)), R.Get(E_1967, KG.k_br));
#line 932 "platform"
ih_1973 = R.Add(R.Add(R.Add(R.Add(R.Add(R.CallM(GL.c_Math.Get(), KG.k_round, R.Add(R.Get(fm_1981, KG.k_asc), R.Get(fm_1981, KG.k_desc))), ((V)4)), R.Get(E_1967, KG.k_pt)), R.Get(E_1967, KG.k_pb)), R.Get(E_1967, KG.k_bt)), R.Get(E_1967, KG.k_bb));
#line 932 "platform"
return R.CallN(__sizeWithSpec_222, V.Undef, cs_1966, E_1967, cbW_1968, cbH_1969, iw_1972, ih_1973, forcedW_1970, V.True);
}
else
{
#line 933 "platform"
if (R.SEq(t_1971, ((V)"textarea")))
{
#line 933 "platform"
iw_1972 = ((V)180);
#line 933 "platform"
ih_1973 = ((V)36);
}
}
}
}
}
#line 934 "platform"
return R.CallN(__sizeWithSpec_222, V.Undef, cs_1966, E_1967, cbW_1968, cbH_1969, R.Add(R.Add(R.Add(R.Add(iw_1972, R.Get(E_1967, KG.k_pl)), R.Get(E_1967, KG.k_pr)), R.Get(E_1967, KG.k_bl)), R.Get(E_1967, KG.k_br)), R.Add(R.Add(R.Add(R.Add(ih_1973, R.Get(E_1967, KG.k_pt)), R.Get(E_1967, KG.k_pb)), R.Get(E_1967, KG.k_bt)), R.Get(E_1967, KG.k_bb)), forcedW_1970, V.False, iw_1972, ih_1973);
return V.Undef;
}));
#line 935 "platform"
__sizeWithSpec_222 = R.Ctor(R.Fn("__sizeWithSpec", 10, (V th3915, V[] args3915) => {
V _t3916 = default;
V cs_1983 = default;
V E_1984 = default;
V cbW_1985 = default;
V cbH_1986 = default;
V iwB_1987 = default;
V ihB_1988 = default;
V forcedW_1989 = default;
V isBorderBoxIntrinsic_1990 = default;
V iw_1991 = default;
V ih_1992 = default;
V ex_1993 = default;
V ey_1994 = default;
V w_1995 = default;
V h_1996 = default;
V ar_1997 = default;
cs_1983 = R.Arg(args3915, 0);
E_1984 = R.Arg(args3915, 1);
cbW_1985 = R.Arg(args3915, 2);
cbH_1986 = R.Arg(args3915, 3);
iwB_1987 = R.Arg(args3915, 4);
ihB_1988 = R.Arg(args3915, 5);
forcedW_1989 = R.Arg(args3915, 6);
isBorderBoxIntrinsic_1990 = R.Arg(args3915, 7);
iw_1991 = R.Arg(args3915, 8);
ih_1992 = R.Arg(args3915, 9);
#line 935 "platform"
ex_1993 = R.Add(R.Add(R.Add(R.Get(E_1984, KG.k_pl), R.Get(E_1984, KG.k_pr)), R.Get(E_1984, KG.k_bl)), R.Get(E_1984, KG.k_br));
ey_1994 = R.Add(R.Add(R.Add(R.Get(E_1984, KG.k_pt), R.Get(E_1984, KG.k_pb)), R.Get(E_1984, KG.k_bt)), R.Get(E_1984, KG.k_bb));
#line 935 "platform"
w_1995 = (!(forcedW_1989).IsNullish ? forcedW_1989 : R.Call(__specW_210, V.Undef, V.Null, cs_1983, cbW_1985, E_1984));
h_1996 = R.Call(__specH_211, V.Undef, V.Null, cs_1983, cbH_1986, E_1984);
#line 936 "platform"
ar_1997 = (R.T(_t3916 = R.Call(__aspect_214, V.Undef, cs_1983)) ? _t3916 : ((R.T(iw_1991) && R.T(ih_1992)) ? R.Div(iw_1991, ih_1992) : V.Null));
#line 937 "platform"
if (((w_1995).IsNullish && (h_1996).IsNullish))
{
#line 937 "platform"
w_1995 = iwB_1987;
#line 937 "platform"
h_1996 = ihB_1988;
}
else
{
#line 937 "platform"
if ((w_1995).IsNullish)
{
#line 937 "platform"
w_1995 = (R.T(ar_1997) ? R.Add(R.Mul(R.Sub(h_1996, ey_1994), ar_1997), ex_1993) : iwB_1987);
}
else
{
#line 937 "platform"
if ((h_1996).IsNullish)
{
#line 937 "platform"
h_1996 = ((R.T(ar_1997) && !R.T(isBorderBoxIntrinsic_1990)) ? R.Add(R.Div(R.Sub(w_1995, ex_1993), ar_1997), ey_1994) : ihB_1988);
}
}
}
#line 938 "platform"
return ((V)JsObject.New().P(KG.k_w, R.Call(__clampW_212, V.Undef, w_1995, cs_1983, cbW_1985, E_1984)).P(KG.k_h, R.Call(__clampH_213, V.Undef, h_1996, cs_1983, cbH_1986, E_1984)));
return V.Undef;
}));
#line 940 "platform"
__intrinsic_223 = R.Ctor(R.Fn("__intrinsic", 1, (V th3917, V e_1998) => {
V r_1999 = default;
#line 940 "platform"
r_1999 = R.CallM(__icache_192, KG.k_get, e_1998);
#line 940 "platform"
if (R.T(r_1999))
{
#line 940 "platform"
return r_1999;
}
#line 940 "platform"
r_1999 = R.Call(__intrinsic0_224, V.Undef, e_1998);
#line 940 "platform"
R.CallM(__icache_192, KG.k_set, e_1998, r_1999);
#line 940 "platform"
return r_1999;
return V.Undef;
}));
#line 941 "platform"
__intrinsic0_224 = R.Ctor(R.Fn("__intrinsic0", 1, (V th3918, V e_2000) => {
V _t3919 = default, _t3920 = default, _t3921 = default, _t3926 = default;
V cs_2001 = default;
V E_2002 = default;
V ex_2003 = default;
V sw_2004 = default;
V inner_2005 = default;
V mn_2006 = default;
V mx_2007 = default;
V r_2008 = default;
#line 941 "platform"
cs_2001 = R.Get(e_2000, KG.k__cs);
#line 941 "platform"
E_2002 = R.Call(__edges_208, V.Undef, e_2000, cs_2001, ((V)0));
#line 941 "platform"
ex_2003 = R.Add(R.Add(R.Add(R.Get(E_2002, KG.k_pl), R.Get(E_2002, KG.k_pr)), R.Get(E_2002, KG.k_bl)), R.Get(E_2002, KG.k_br));
#line 942 "platform"
sw_2004 = R.Call(__specW_210, V.Undef, e_2000, cs_2001, V.Null, E_2002);
#line 942 "platform"
if (!(sw_2004).IsNullish)
{
V v_2009 = default;
#line 942 "platform"
v_2009 = R.Call(__clampW_212, V.Undef, sw_2004, cs_2001, V.Null, E_2002);
#line 942 "platform"
return ((V)JsObject.New().P(KG.k_min, v_2009).P(KG.k_max, v_2009));
}
#line 943 "platform"
if (R.T(R.Call(__isReplaced_205, V.Undef, e_2000)))
{
V s_2010 = default;
V pct_2011 = default;
#line 943 "platform"
s_2010 = R.Call(__replacedSize_221, V.Undef, e_2000, cs_2001, E_2002, V.Null, V.Null);
#line 943 "platform"
pct_2011 = (R.T(_t3919 = R.CallM(((V)R.Re("%", "")), KG.k_test, (R.T(_t3920 = R.Get(cs_2001, KG.k_width)) ? _t3920 : ((V)"")))) ? _t3919 : R.CallM(((V)R.Re("%", "")), KG.k_test, (R.T(_t3921 = R.Get(cs_2001, KG.k194_max_u2dwidth)) ? _t3921 : ((V)""))));
#line 943 "platform"
return ((V)JsObject.New().P(KG.k_min, (R.T(pct_2011) ? ex_2003 : R.Get(s_2010, KG.k_w))).P(KG.k_max, R.Get(s_2010, KG.k_w)));
}
#line 944 "platform"
inner_2005 = R.Call(__inner_206, V.Undef, cs_2001);
#line 944 "platform"
mn_2006 = ((V)0);
mx_2007 = ((V)0);
#line 945 "platform"
if (R.SEq(inner_2005, ((V)"flex")))
{
V col_2012 = default;
V wrap_2013 = default;
V gap_2014 = default;
V items_2015 = default;
V n_2016 = default;
#line 945 "platform"
col_2012 = R.CallM(((V)R.Re("column", "")), KG.k_test, R.Get(cs_2001, KG.k243_flex_u2ddirecti));
#line 945 "platform"
wrap_2013 = V.Bool(R.SNe(R.Get(cs_2001, KG.k244_flex_u2dwrap), ((V)"nowrap")));
#line 945 "platform"
gap_2014 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2001, KG.k245_column_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2001, KG.k245_column_u2dgap)), ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_2001, KG.k___fs))));
#line 945 "platform"
items_2015 = R.Call(__flexItems_240, V.Undef, e_2000);
#line 945 "platform"
n_2016 = ((V)0);
#line 946 "platform"
{
foreach (V _it3922 in R.Iter(items_2015))
{
V it_2017 = default;
it_2017 = _it3922;
{
V ii_2018 = default;
#line 946 "platform"
ii_2018 = (R.T(R.Get(it_2017, KG.k_anon)) ? R.Call(__inlineIntrinsic_226, V.Undef, R.Get(it_2017, KG.k_nodes), cs_2001, e_2000) : R.Call(__outerIntrinsic_225, V.Undef, R.Get(it_2017, KG.k_el)));
#line 946 "platform"
if (R.T(col_2012))
{
#line 946 "platform"
mn_2006 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2006, R.Get(ii_2018, KG.k_min));
#line 946 "platform"
mx_2007 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2007, R.Get(ii_2018, KG.k_max));
}
else
{
#line 946 "platform"
mx_2007 = R.Add(mx_2007, R.Get(ii_2018, KG.k_max));
#line 946 "platform"
if (R.T(wrap_2013))
{
#line 946 "platform"
mn_2006 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2006, R.Get(ii_2018, KG.k_min));
}
else
{
#line 946 "platform"
mn_2006 = R.Add(mn_2006, R.Get(ii_2018, KG.k_min));
}
#line 946 "platform"
R.PostInc(ref n_2016, 1);
}
}
}
}
#line 947 "platform"
if ((!R.T(col_2012) && R.Gt(n_2016, ((V)1))))
{
#line 947 "platform"
mx_2007 = R.Add(mx_2007, R.Mul(gap_2014, R.Sub(n_2016, ((V)1))));
#line 947 "platform"
if (!R.T(wrap_2013))
{
#line 947 "platform"
mn_2006 = R.Add(mn_2006, R.Mul(gap_2014, R.Sub(n_2016, ((V)1))));
}
}
}
else
{
#line 948 "platform"
if (R.SEq(inner_2005, ((V)"grid")))
{
V items_2019 = default;
V cols_2020 = default;
V gap_2021 = default;
V maxItem_2022 = default;
V minItem_2023 = default;
V fixed_2024 = default;
#line 948 "platform"
items_2019 = R.CallM(R.Get(e_2000, KG.k_children), KG.k_filter, ((V)R.Fn("", 1, (V _ath3923, V c_2025) => {
V _t3924 = default, _t3925 = default;
return (R.T(_t3924 = (R.T(_t3925 = R.Get(c_2025, KG.k__cs)) ? V.Bool(R.SNe(R.Get(R.Get(c_2025, KG.k__cs), KG.k_display), ((V)"none"))) : _t3925)) ? V.Bool(!R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2025, KG.k__cs)))) : _t3924);
})));
#line 948 "platform"
cols_2020 = (R.T(_t3926 = R.Call(__gridColCount_251, V.Undef, cs_2001, V.Null)) ? _t3926 : ((V)1));
#line 948 "platform"
gap_2021 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2001, KG.k245_column_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2001, KG.k245_column_u2dgap)), ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_2001, KG.k___fs))));
#line 948 "platform"
maxItem_2022 = ((V)0);
minItem_2023 = ((V)0);
#line 948 "platform"
{
foreach (V _it3927 in R.Iter(items_2019))
{
V c_2026 = default;
c_2026 = _it3927;
{
V ii_2027 = default;
#line 948 "platform"
ii_2027 = R.Call(__outerIntrinsic_225, V.Undef, c_2026);
#line 948 "platform"
maxItem_2022 = R.CallM(GL.c_Math.Get(), KG.k_max, maxItem_2022, R.Get(ii_2027, KG.k_max));
#line 948 "platform"
minItem_2023 = R.CallM(GL.c_Math.Get(), KG.k_max, minItem_2023, R.Get(ii_2027, KG.k_min));
}
}
}
#line 949 "platform"
fixed_2024 = R.Call(__gridFixedMin_252, V.Undef, cs_2001);
#line 949 "platform"
mx_2007 = R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(fixed_2024, KG.k_total), R.Add(R.Mul(maxItem_2022, cols_2020), R.Mul(gap_2021, R.Sub(cols_2020, ((V)1)))));
#line 949 "platform"
mn_2006 = R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(fixed_2024, KG.k_total), R.Add(R.Mul(minItem_2023, (R.T(R.Get(fixed_2024, KG.k_autoFill)) ? ((V)1) : cols_2020)), (R.T(R.Get(fixed_2024, KG.k_autoFill)) ? ((V)0) : R.Mul(gap_2021, R.Sub(cols_2020, ((V)1))))));
}
else
{
V ch_2028 = default;
V hasBlock_2029 = default;
#line 950 "platform"
ch_2028 = R.Get(e_2000, KG.k_childNodes);
#line 950 "platform"
hasBlock_2029 = V.False;
#line 950 "platform"
{
foreach (V _it3928 in R.Iter(ch_2028))
{
V c_2030 = default;
c_2030 = _it3928;
{
#line 950 "platform"
if (((((R.SEq(R.Get(c_2030, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_2030, KG.k__cs))) && R.SNe(R.Get(R.Get(c_2030, KG.k__cs), KG.k_display), ((V)"none"))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2030, KG.k__cs)))) && R.T(R.Call(__isBlockLevel_202, V.Undef, R.Get(c_2030, KG.k__cs)))))
{
#line 950 "platform"
hasBlock_2029 = V.True;
#line 950 "platform"
break;
}
}
}
}
#line 951 "platform"
if (R.T(hasBlock_2029))
{
V run_2031 = default;
V flush_2032 = default;
#line 951 "platform"
run_2031 = ((V)R.Arr());
#line 951 "platform"
flush_2032 = ((V)R.Fn("flush", 0, (V _ath3929) => {
#line 951 "platform"
if (R.T(R.Get(run_2031, KG.k_length)))
{
V ii_2033 = default;
#line 951 "platform"
ii_2033 = R.Call(__inlineIntrinsic_226, V.Undef, run_2031, cs_2001, e_2000);
#line 951 "platform"
mn_2006 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2006, R.Get(ii_2033, KG.k_min));
#line 951 "platform"
mx_2007 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2007, R.Get(ii_2033, KG.k_max));
#line 951 "platform"
run_2031 = ((V)R.Arr());
}
return V.Undef;
}));
#line 952 "platform"
{
foreach (V _it3930 in R.Iter(ch_2028))
{
V c_2034 = default;
c_2034 = _it3930;
{
#line 952 "platform"
if (((((R.SEq(R.Get(c_2034, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_2034, KG.k__cs))) && R.SNe(R.Get(R.Get(c_2034, KG.k__cs), KG.k_display), ((V)"none"))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2034, KG.k__cs)))) && R.T(R.Call(__isBlockLevel_202, V.Undef, R.Get(c_2034, KG.k__cs)))))
{
V ii_2035 = default;
#line 952 "platform"
R.Call(flush_2032, V.Undef);
#line 952 "platform"
ii_2035 = R.Call(__outerIntrinsic_225, V.Undef, c_2034);
#line 952 "platform"
mn_2006 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2006, R.Get(ii_2035, KG.k_min));
#line 952 "platform"
mx_2007 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2007, R.Get(ii_2035, KG.k_max));
}
else
{
#line 952 "platform"
R.CallM(run_2031, KG.k_push, c_2034);
}
}
}
}
#line 952 "platform"
R.Call(flush_2032, V.Undef);
}
else
{
V ii_2036 = default;
#line 953 "platform"
ii_2036 = R.Call(__inlineIntrinsic_226, V.Undef, ch_2028, cs_2001, e_2000, R.Get(e_2000, KG.k__pe));
#line 953 "platform"
mn_2006 = R.Get(ii_2036, KG.k_min);
#line 953 "platform"
mx_2007 = R.Get(ii_2036, KG.k_max);
}
}
}
#line 954 "platform"
r_2008 = ((V)JsObject.New().P(KG.k_min, R.Call(__clampW_212, V.Undef, R.Add(mn_2006, ex_2003), cs_2001, V.Null, E_2002)).P(KG.k_max, R.Call(__clampW_212, V.Undef, R.Add(R.CallM(GL.c_Math.Get(), KG.k_max, mn_2006, mx_2007), ex_2003), cs_2001, V.Null, E_2002)));
#line 954 "platform"
return r_2008;
return V.Undef;
}));
#line 955 "platform"
__outerIntrinsic_225 = R.Ctor(R.Fn("__outerIntrinsic", 1, (V th3931, V e_2037) => {
V ii_2038 = default;
V cs_2039 = default;
V E_2040 = default;
V m_2041 = default;
#line 955 "platform"
ii_2038 = R.Call(__intrinsic_223, V.Undef, e_2037);
#line 955 "platform"
cs_2039 = R.Get(e_2037, KG.k__cs);
#line 955 "platform"
E_2040 = R.Call(__edges_208, V.Undef, e_2037, cs_2039, ((V)0));
#line 955 "platform"
m_2041 = R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_2040, KG.k_ml)), R.Call(__mnum_209, V.Undef, R.Get(E_2040, KG.k_mr)));
#line 955 "platform"
return ((V)JsObject.New().P(KG.k_min, R.Add(R.Get(ii_2038, KG.k_min), m_2041)).P(KG.k_max, R.Add(R.Get(ii_2038, KG.k_max), m_2041)));
return V.Undef;
}));
#line 956 "platform"
__inlineIntrinsic_226 = R.Ctor(R.Fn("__inlineIntrinsic", 4, (V th3932, V nodes_2042, V cs_2043, V owner_2044, V pe_2045) => {
V pieces_2046 = default;
V mn_2047 = default;
V mx_2048 = default;
V cur_2049 = default;
V word_2050 = default;
#line 957 "platform"
pieces_2046 = R.Call(__inlinePieces_230, V.Undef, nodes_2042, cs_2043, owner_2044, pe_2045, V.True);
#line 957 "platform"
mn_2047 = ((V)0);
mx_2048 = ((V)0);
cur_2049 = ((V)0);
word_2050 = ((V)0);
#line 958 "platform"
{
foreach (V _it3933 in R.Iter(pieces_2046))
{
V p_2051 = default;
p_2051 = _it3933;
{
#line 958 "platform"
if (R.SEq(R.Get(p_2051, KG.k_t), ((V)"br")))
{
#line 958 "platform"
mx_2048 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2048, cur_2049);
#line 958 "platform"
cur_2049 = ((V)0);
#line 958 "platform"
mn_2047 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2047, word_2050);
#line 958 "platform"
word_2050 = ((V)0);
#line 958 "platform"
continue;
}
#line 959 "platform"
cur_2049 = R.Add(cur_2049, R.Get(p_2051, KG.k_w));
#line 959 "platform"
if ((R.SEq(R.Get(p_2051, KG.k_t), ((V)"sp")) && R.T(R.Get(p_2051, KG.k_brk))))
{
#line 959 "platform"
mn_2047 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2047, word_2050);
#line 959 "platform"
word_2050 = ((V)0);
}
else
{
#line 959 "platform"
word_2050 = R.Add(word_2050, R.Get(p_2051, KG.k_w));
}
}
}
}
#line 960 "platform"
mx_2048 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2048, cur_2049);
#line 960 "platform"
mn_2047 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2047, word_2050);
#line 960 "platform"
return ((V)JsObject.New().P(KG.k_min, mn_2047).P(KG.k_max, mx_2048));
return V.Undef;
}));
#line 962 "platform"
__layoutFlow_227 = R.Ctor(R.Fn("__layoutFlow", 7, (V th3934, V[] args3934) => {
V e_2052 = default;
V cs_2053 = default;
V cx_2054 = default;
V cy_2055 = default;
V cw_2056 = default;
V chDef_2057 = default;
V box_2058 = default;
V ch_2059 = default;
V hasBlock_2060 = default;
V y_2061 = default;
V prevMB_2062 = default;
V first_2063 = default;
V run_2064 = default;
V maxR_2065 = default;
V flushRun_2066 = default;
e_2052 = R.Arg(args3934, 0);
cs_2053 = R.Arg(args3934, 1);
cx_2054 = R.Arg(args3934, 2);
cy_2055 = R.Arg(args3934, 3);
cw_2056 = R.Arg(args3934, 4);
chDef_2057 = R.Arg(args3934, 5);
box_2058 = R.Arg(args3934, 6);
#line 962 "platform"
ch_2059 = R.Get(e_2052, KG.k_childNodes);
#line 962 "platform"
hasBlock_2060 = V.False;
#line 963 "platform"
{
foreach (V _it3935 in R.Iter(ch_2059))
{
V c_2067 = default;
c_2067 = _it3935;
{
#line 963 "platform"
if (((((R.SEq(R.Get(c_2067, KG.k_nodeType), ((V)1)) && R.T(R.Get(c_2067, KG.k__cs))) && R.SNe(R.Get(R.Get(c_2067, KG.k__cs), KG.k_display), ((V)"none"))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2067, KG.k__cs)))) && R.T(R.Call(__isBlockLevel_202, V.Undef, R.Get(c_2067, KG.k__cs)))))
{
#line 963 "platform"
hasBlock_2060 = V.True;
#line 963 "platform"
break;
}
}
}
}
#line 964 "platform"
if (!R.T(hasBlock_2060))
{
#line 964 "platform"
return R.CallN(__layoutInline_232, V.Undef, e_2052, cs_2053, ch_2059, cx_2054, cy_2055, cw_2056, box_2058, R.Get(e_2052, KG.k__pe));
}
#line 965 "platform"
y_2061 = cy_2055;
prevMB_2062 = ((V)0);
first_2063 = V.True;
#line 965 "platform"
run_2064 = ((V)R.Arr());
#line 965 "platform"
maxR_2065 = R.Add(cx_2054, cw_2056);
#line 966 "platform"
flushRun_2066 = ((V)R.Fn("flushRun", 0, (V _ath3936) => {
V _t3943 = default;
V anon_2068 = default;
V h_2069 = default;
#line 966 "platform"
if (!R.T(R.Get(run_2064, KG.k_length)))
{
#line 966 "platform"
return V.Undef;
}
#line 966 "platform"
if (R.T(R.CallM(run_2064, KG.k_every, ((V)R.Fn("", 1, (V _ath3937, V n_2070) => {
V _t3938 = default, _t3939 = default, _t3940 = default, _t3941 = default;
return (R.T(_t3938 = (R.T(_t3939 = V.Bool(R.SEq(R.Get(n_2070, KG.k_nodeType), ((V)3)))) ? V.Bool(!R.T(R.CallM(((V)R.Re("[^\\s]", "")), KG.k_test, R.Get(n_2070, KG.k__d)))) : _t3939)) ? _t3938 : (R.T(_t3940 = V.Bool(R.SEq(R.Get(n_2070, KG.k_nodeType), ((V)1)))) ? (R.T(_t3941 = V.Bool(R.SEq(R.Get(R.Get(n_2070, KG.k__cs), KG.k_display), ((V)"none")))) ? _t3941 : R.Call(__isAbs_203, V.Undef, R.Get(n_2070, KG.k__cs))) : _t3940));
})))))
{
#line 966 "platform"
{
foreach (V _it3942 in R.Iter(run_2064))
{
V n_2071 = default;
n_2071 = _it3942;
{
#line 966 "platform"
if (((R.SEq(R.Get(n_2071, KG.k_nodeType), ((V)1)) && R.SNe(R.Get(R.Get(n_2071, KG.k__cs), KG.k_display), ((V)"none"))) && R.T(R.Call(__isAbs_203, V.Undef, R.Get(n_2071, KG.k__cs)))))
{
#line 966 "platform"
R.Call(__queueAbs_228, V.Undef, n_2071, cx_2054, y_2061);
}
}
}
}
#line 966 "platform"
run_2064 = ((V)R.Arr());
#line 966 "platform"
return V.Undef;
}
#line 967 "platform"
anon_2068 = ((V)JsObject.New().P(KG.k_lines, V.Null).P(KG.k_baseline, V.Null));
#line 967 "platform"
h_2069 = R.CallN(__layoutInline_232, V.Undef, e_2052, cs_2053, run_2064, cx_2054, R.Add(y_2061, R.Mul(prevMB_2062, ((V)0))), cw_2056, anon_2068, V.Null);
#line 967 "platform"
R.CallM((R.T(_t3943 = R.Get(box_2058, KG.k_anonLines)) ? _t3943 : R.Set(box_2058, KG.k_anonLines, ((V)R.Arr()))), KG.k_push, R.Get(anon_2068, KG.k_lines));
#line 967 "platform"
y_2061 = R.Add(y_2061, h_2069);
#line 967 "platform"
prevMB_2062 = ((V)0);
#line 967 "platform"
first_2063 = V.False;
#line 967 "platform"
run_2064 = ((V)R.Arr());
#line 967 "platform"
if (R.T(R.Get(anon_2068, KG.k_maxRight)))
{
#line 967 "platform"
maxR_2065 = R.CallM(GL.c_Math.Get(), KG.k_max, maxR_2065, R.Get(anon_2068, KG.k_maxRight));
}
return V.Undef;
}));
#line 968 "platform"
if ((R.T(R.Get(e_2052, KG.k__pe)) && R.T(R.Get(R.Get(e_2052, KG.k__pe), KG.k_before))))
{
#line 968 "platform"
R.CallM(run_2064, KG.k_push, ((V)JsObject.New().P(KG.k_nodeType, ((V)99)).P(KG.k_pe, ((V)"before"))));
}
#line 969 "platform"
{
foreach (V _it3944 in R.Iter(ch_2059))
{
V c_2072 = default;
c_2072 = _it3944;
{
V ccs_2073 = default;
V E_2074 = default;
V mt_2075 = default;
V collapse_2076 = default;
V yy_2077 = default;
V b_2078 = default;
#line 969 "platform"
if (R.SNe(R.Get(c_2072, KG.k_nodeType), ((V)1)))
{
#line 969 "platform"
if (R.SEq(R.Get(c_2072, KG.k_nodeType), ((V)3)))
{
#line 969 "platform"
R.CallM(run_2064, KG.k_push, c_2072);
}
#line 969 "platform"
continue;
}
#line 969 "platform"
ccs_2073 = R.Get(c_2072, KG.k__cs);
#line 969 "platform"
if ((!R.T(ccs_2073) || R.SEq(R.Get(ccs_2073, KG.k_display), ((V)"none"))))
{
#line 969 "platform"
R.Set(c_2072, KG.k__box, V.Null);
#line 969 "platform"
continue;
}
#line 970 "platform"
if (R.T(R.Call(__isAbs_203, V.Undef, ccs_2073)))
{
#line 970 "platform"
if (R.T(R.Get(run_2064, KG.k_length)))
{
#line 970 "platform"
R.CallM(run_2064, KG.k_push, c_2072);
}
else
{
#line 970 "platform"
R.Call(__queueAbs_228, V.Undef, c_2072, cx_2054, R.Add(y_2061, prevMB_2062));
}
#line 970 "platform"
continue;
}
#line 971 "platform"
if (!R.T(R.Call(__isBlockLevel_202, V.Undef, ccs_2073)))
{
#line 971 "platform"
R.CallM(run_2064, KG.k_push, c_2072);
#line 971 "platform"
continue;
}
#line 972 "platform"
R.Call(flushRun_2066, V.Undef);
#line 973 "platform"
E_2074 = R.Call(__edges_208, V.Undef, c_2072, ccs_2073, cw_2056);
#line 973 "platform"
mt_2075 = R.Call(__mnum_209, V.Undef, R.Get(E_2074, KG.k_mt));
#line 973 "platform"
collapse_2076 = (R.T(first_2063) ? ((V)0) : R.Sub(R.Add(R.CallM(GL.c_Math.Get(), KG.k_min, prevMB_2062, mt_2075), R.Sub(R.CallM(GL.c_Math.Get(), KG.k_max, prevMB_2062, mt_2075), prevMB_2062)), mt_2075));
#line 974 "platform"
yy_2077 = R.Sub(y_2061, (R.T(first_2063) ? ((V)0) : R.CallM(GL.c_Math.Get(), KG.k_min, prevMB_2062, mt_2075)));
#line 975 "platform"
b_2078 = R.CallN(__layoutBlockLevel_219, V.Undef, c_2072, cx_2054, yy_2077, cw_2056, chDef_2057, ((V)JsObject.New().P(KG.k_E, E_2074)));
#line 975 "platform"
y_2061 = R.Add(R.Add(R.Get(b_2078, KG.k_by), R.Get(b_2078, KG.k_bh)), R.Get(b_2078, KG.k_mb));
#line 975 "platform"
prevMB_2062 = R.Get(b_2078, KG.k_mb);
#line 975 "platform"
first_2063 = V.False;
#line 975 "platform"
maxR_2065 = R.CallM(GL.c_Math.Get(), KG.k_max, maxR_2065, R.Add(R.Add(R.Get(b_2078, KG.k_bx), R.Get(b_2078, KG.k_bw)), R.Get(b_2078, KG.k_mr)));
}
}
}
#line 976 "platform"
if ((R.T(R.Get(e_2052, KG.k__pe)) && R.T(R.Get(R.Get(e_2052, KG.k__pe), KG.k_after))))
{
#line 976 "platform"
R.CallM(run_2064, KG.k_push, ((V)JsObject.New().P(KG.k_nodeType, ((V)99)).P(KG.k_pe, ((V)"after"))));
}
#line 977 "platform"
R.Call(flushRun_2066, V.Undef);
#line 978 "platform"
R.Set(box_2058, KG.k_contentBottom, y_2061);
#line 978 "platform"
R.Set(box_2058, KG.k_contentRight, maxR_2065);
#line 979 "platform"
return R.Sub(y_2061, cy_2055);
return V.Undef;
}));
#line 980 "platform"
__queueAbs_228 = R.Ctor(R.Fn("__queueAbs", 3, (V th3945, V c_2079, V sx_2080, V sy_2081) => {
V _t3946 = default;
V h_2082 = default;
#line 980 "platform"
h_2082 = (R.T(_t3946 = __absQ_190) ? R.Call(__findHolder_229, V.Undef, c_2079) : _t3946);
#line 980 "platform"
if (R.T(h_2082))
{
#line 980 "platform"
R.CallM(R.Get(h_2082, KG.k_abs), KG.k_push, ((V)JsObject.New().P(KG.k_el, c_2079).P(KG.k_sx, sx_2080).P(KG.k_sy, sy_2081)));
}
return V.Undef;
}));
#line 981 "platform"
__findHolder_229 = R.Ctor(R.Fn("__findHolder", 1, (V th3947, V c_2083) => {
#line 981 "platform"
if (R.SEq(R.Get(R.Get(c_2083, KG.k__cs), KG.k_position), ((V)"fixed")))
{
#line 981 "platform"
return R.GetI(__absQ_190, ((V)0));
}
#line 981 "platform"
{
V i_2084 = default;
i_2084 = R.Sub(R.Get(__absQ_190, KG.k_length), ((V)1));
for (; R.Ge(i_2084, ((V)0)); R.PostInc(ref i_2084, -1))
{
V h_2085 = default;
#line 981 "platform"
h_2085 = R.GetI(__absQ_190, i_2084);
#line 981 "platform"
if ((!R.T(R.Get(h_2085, KG.k_el)) || R.T(R.CallM(R.Get(h_2085, KG.k_el), KG.k_contains, c_2083))))
{
#line 981 "platform"
return h_2085;
}
}
}
#line 981 "platform"
return R.GetI(__absQ_190, ((V)0));
return V.Undef;
}));
#line 984 "platform"
__inlinePieces_230 = R.Ctor(R.Fn("__inlinePieces", 5, (V th3948, V nodes_2086, V cs_2087, V owner_2088, V pe_2089, V measureOnly_2090) => {
V out_2091 = default;
V lastSpace_2092 = default;
V ws_2093 = default;
V pushText_2094 = default;
V walk_2095 = default;
V L_2096 = default;
#line 984 "platform"
out_2091 = ((V)R.Arr());
#line 984 "platform"
lastSpace_2092 = V.True;
#line 985 "platform"
ws_2093 = ((V)R.Fn("ws", 1, (V _ath3949, V c_2097) => {
V _t3950 = default;
return (R.T(_t3950 = R.Get(c_2097, KG.k254_white_u2dspace)) ? _t3950 : ((V)"normal"));
}));
#line 986 "platform"
pushText_2094 = ((V)R.Fn("pushText", 3, (V _ath3951, V text_2098, V tcs_2099, V el_2100) => {
V _t3953 = default, _t3954 = default, _t3955 = default, _t3957 = default;
V W_2101 = default;
V tt_2102 = default;
V font_2103 = default;
V ls_2104 = default;
V pre_2105 = default;
V preLine_2106 = default;
V nowrap_2107 = default;
V parts_2108 = default;
#line 986 "platform"
W_2101 = R.Call(ws_2093, V.Undef, tcs_2099);
#line 986 "platform"
tt_2102 = R.Get(tcs_2099, KG.k255_text_u2dtransfo);
#line 986 "platform"
if (R.SEq(tt_2102, ((V)"uppercase")))
{
#line 986 "platform"
text_2098 = R.CallM(text_2098, KG.k_toUpperCase);
}
else
{
#line 986 "platform"
if (R.SEq(tt_2102, ((V)"lowercase")))
{
#line 986 "platform"
text_2098 = R.CallM(text_2098, KG.k_toLowerCase);
}
else
{
#line 986 "platform"
if (R.SEq(tt_2102, ((V)"capitalize")))
{
#line 986 "platform"
text_2098 = R.CallM(text_2098, KG.k_replace, ((V)R.Re("(^|\\s)(\\S)", "g")), ((V)R.Fn("", 3, (V _ath3952, V m_2109, V a_2110, V b_2111) => {
return R.Add(a_2110, R.CallM(b_2111, KG.k_toUpperCase));
})));
}
}
}
#line 987 "platform"
font_2103 = R.Call(__fontOf_196, V.Undef, tcs_2099);
#line 987 "platform"
ls_2104 = R.Call(__ls_201, V.Undef, tcs_2099);
#line 987 "platform"
pre_2105 = (R.T(_t3953 = (R.T(_t3954 = V.Bool(R.SEq(W_2101, ((V)"pre")))) ? _t3954 : V.Bool(R.SEq(W_2101, ((V)"pre-wrap"))))) ? _t3953 : V.Bool(R.SEq(W_2101, ((V)"break-spaces"))));
#line 987 "platform"
preLine_2106 = V.Bool(R.SEq(W_2101, ((V)"pre-line")));
#line 987 "platform"
nowrap_2107 = (R.T(_t3955 = V.Bool(R.SEq(W_2101, ((V)"nowrap")))) ? _t3955 : V.Bool(R.SEq(W_2101, ((V)"pre"))));
#line 988 "platform"
if (!R.T(pre_2105))
{
#line 988 "platform"
text_2098 = R.CallM(text_2098, KG.k_replace, (R.T(preLine_2106) ? ((V)R.Re("[ \\t]+", "g")) : ((V)R.Re("[\\s]+", "g"))), ((V)" "));
#line 988 "platform"
if (R.T(preLine_2106))
{
#line 988 "platform"
text_2098 = R.CallM(text_2098, KG.k_replace, ((V)R.Re(" ?\\n ?", "g")), ((V)"\n"));
}
}
#line 989 "platform"
parts_2108 = R.CallM(text_2098, KG.k_split, ((V)R.Re("(\\n| )", "")));
#line 989 "platform"
{
foreach (V _it3956 in R.Iter(parts_2108))
{
V p_2112 = default;
p_2112 = _it3956;
{
V wb_2113 = default;
#line 989 "platform"
if (R.SEq(p_2112, ((V)"")))
{
#line 989 "platform"
continue;
}
#line 989 "platform"
if (R.SEq(p_2112, ((V)"\n")))
{
#line 989 "platform"
if ((R.T(pre_2105) || R.T(preLine_2106)))
{
#line 989 "platform"
R.CallM(out_2091, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"br"))));
#line 989 "platform"
lastSpace_2092 = V.True;
}
#line 989 "platform"
continue;
}
#line 990 "platform"
if (R.SEq(p_2112, ((V)" ")))
{
#line 990 "platform"
if ((!R.T(pre_2105) && R.T(lastSpace_2092)))
{
#line 990 "platform"
continue;
}
#line 990 "platform"
R.CallM(out_2091, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"sp")).P(KG.k_w, R.Call(__textW_200, V.Undef, font_2103, ((V)" "), ls_2104)).P(KG.k_brk, V.Bool(!R.T(nowrap_2107))).P(KG.k_cs, tcs_2099).P(KG.k_el, el_2100).P(KG.k_font, font_2103).P(KG.k_ls, ls_2104)));
#line 990 "platform"
lastSpace_2092 = V.True;
#line 990 "platform"
continue;
}
#line 991 "platform"
wb_2113 = (R.T(_t3957 = V.Bool(R.SEq(R.Get(tcs_2099, KG.k259_word_u2dbreak), ((V)"break-all")))) ? _t3957 : V.Bool(R.SEq(R.Get(tcs_2099, KG.k260_overflow_u2dwra), ((V)"anywhere"))));
#line 992 "platform"
R.CallM(out_2091, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"tx")).P(KG.k_text, p_2112).P(KG.k_w, R.Call(__textW_200, V.Undef, font_2103, p_2112, ls_2104)).P(KG.k_cs, tcs_2099).P(KG.k_el, el_2100).P(KG.k_font, font_2103).P(KG.k_ls, ls_2104).P(KG.k_wb, wb_2113)));
#line 992 "platform"
lastSpace_2092 = V.False;
}
}
}
return V.Undef;
}));
#line 993 "platform"
walk_2095 = ((V)R.Fn("walk", 3, (V _ath3958, V list_2114, V pcs_2115, V pel_2116) => {
#line 993 "platform"
{
foreach (V _it3959 in R.Iter(list_2114))
{
V n_2117 = default;
n_2117 = _it3959;
{
V c_2118 = default;
#line 994 "platform"
if (R.SEq(R.Get(n_2117, KG.k_nodeType), ((V)99)))
{
V ps_2119 = default;
V txt_2120 = default;
#line 994 "platform"
ps_2119 = R.GetI(R.Get(owner_2088, KG.k__pe), R.Get(n_2117, KG.k_pe));
#line 994 "platform"
txt_2120 = R.Call(__peContent_231, V.Undef, ps_2119);
#line 994 "platform"
if (((R.SEq(R.Get(ps_2119, KG.k_display), ((V)"inline-block")) || R.SEq(R.Get(ps_2119, KG.k_display), ((V)"block"))) || R.SEq(R.Get(ps_2119, KG.k_position), ((V)"absolute"))))
{
#line 994 "platform"
R.CallM(out_2091, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"atom")).P(KG.k_pe, ps_2119).P(KG.k_owner, owner_2088).P(KG.k_peName, R.Get(n_2117, KG.k_pe)).P(KG.k_text, txt_2120)));
#line 994 "platform"
lastSpace_2092 = V.False;
}
else
{
#line 994 "platform"
R.Call(pushText_2094, V.Undef, txt_2120, ps_2119, owner_2088);
}
#line 994 "platform"
continue;
}
#line 995 "platform"
if (R.SEq(R.Get(n_2117, KG.k_nodeType), ((V)3)))
{
#line 995 "platform"
R.Call(pushText_2094, V.Undef, R.Get(n_2117, KG.k__d), pcs_2115, pel_2116);
#line 995 "platform"
continue;
}
#line 996 "platform"
if (R.SNe(R.Get(n_2117, KG.k_nodeType), ((V)1)))
{
#line 996 "platform"
continue;
}
#line 996 "platform"
c_2118 = R.Get(n_2117, KG.k__cs);
#line 996 "platform"
if ((!R.T(c_2118) || R.SEq(R.Get(c_2118, KG.k_display), ((V)"none"))))
{
#line 996 "platform"
continue;
}
#line 996 "platform"
if (R.T(R.Call(__isAbs_203, V.Undef, c_2118)))
{
#line 996 "platform"
R.CallM(out_2091, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"abs")).P(KG.k_el, n_2117)));
#line 996 "platform"
continue;
}
#line 997 "platform"
if (R.SEq(R.Get(n_2117, KG.k__tag), ((V)"br")))
{
#line 997 "platform"
R.CallM(out_2091, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"br")).P(KG.k_el, n_2117)));
#line 997 "platform"
lastSpace_2092 = V.True;
#line 997 "platform"
continue;
}
#line 998 "platform"
if ((R.SEq(R.Get(c_2118, KG.k_display), ((V)"inline")) && !R.T(R.Call(__isReplaced_205, V.Undef, n_2117))))
{
V E_2121 = default;
#line 998 "platform"
E_2121 = R.Call(__edges_208, V.Undef, n_2117, c_2118, ((V)0));
#line 998 "platform"
R.CallM(out_2091, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"open")).P(KG.k_el, n_2117).P(KG.k_w, R.Add(R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_2121, KG.k_ml)), R.Get(E_2121, KG.k_bl)), R.Get(E_2121, KG.k_pl))).P(KG.k_E, E_2121)));
#line 998 "platform"
if ((R.T(R.Get(n_2117, KG.k__pe)) && R.T(R.Get(R.Get(n_2117, KG.k__pe), KG.k_before))))
{
V ps_2122 = default;
#line 998 "platform"
ps_2122 = R.Get(R.Get(n_2117, KG.k__pe), KG.k_before);
#line 998 "platform"
R.Call(pushText_2094, V.Undef, R.Call(__peContent_231, V.Undef, ps_2122), ps_2122, n_2117);
}
#line 998 "platform"
R.Call(walk_2095, V.Undef, R.Get(n_2117, KG.k_childNodes), c_2118, n_2117);
#line 998 "platform"
if ((R.T(R.Get(n_2117, KG.k__pe)) && R.T(R.Get(R.Get(n_2117, KG.k__pe), KG.k_after))))
{
V ps_2123 = default;
#line 998 "platform"
ps_2123 = R.Get(R.Get(n_2117, KG.k__pe), KG.k_after);
#line 998 "platform"
R.Call(pushText_2094, V.Undef, R.Call(__peContent_231, V.Undef, ps_2123), ps_2123, n_2117);
}
#line 998 "platform"
R.CallM(out_2091, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"close")).P(KG.k_el, n_2117).P(KG.k_w, R.Add(R.Add(R.Call(__mnum_209, V.Undef, R.Get(E_2121, KG.k_mr)), R.Get(E_2121, KG.k_br)), R.Get(E_2121, KG.k_pr))).P(KG.k_E, E_2121)));
#line 998 "platform"
continue;
}
#line 999 "platform"
R.CallM(out_2091, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"atom")).P(KG.k_el, n_2117)));
#line 999 "platform"
lastSpace_2092 = V.False;
}
}
}
return V.Undef;
}));
#line 1000 "platform"
L_2096 = (R.T(pe_2089) ? ((V)R.ArrSpread(R.Sp((R.T(R.Get(pe_2089, KG.k_before)) ? ((V)R.Arr(((V)JsObject.New().P(KG.k_nodeType, ((V)99)).P(KG.k_pe, ((V)"before"))))) : ((V)R.Arr()))), R.Sp(nodes_2086), R.Sp((R.T(R.Get(pe_2089, KG.k_after)) ? ((V)R.Arr(((V)JsObject.New().P(KG.k_nodeType, ((V)99)).P(KG.k_pe, ((V)"after"))))) : ((V)R.Arr()))))) : nodes_2086);
#line 1001 "platform"
R.Call(walk_2095, V.Undef, L_2096, cs_2087, owner_2088);
#line 1002 "platform"
if (R.T(measureOnly_2090))
{
#line 1002 "platform"
{
foreach (V _it3960 in R.Iter(out_2091))
{
V p_2124 = default;
p_2124 = _it3960;
{
#line 1002 "platform"
if (R.SEq(R.Get(p_2124, KG.k_t), ((V)"atom")))
{
#line 1002 "platform"
if (R.T(R.Get(p_2124, KG.k_el)))
{
V ii_2125 = default;
#line 1002 "platform"
ii_2125 = R.Call(__outerIntrinsic_225, V.Undef, R.Get(p_2124, KG.k_el));
#line 1002 "platform"
R.Set(p_2124, KG.k_w, R.Get(ii_2125, KG.k_max));
#line 1002 "platform"
R.Set(p_2124, KG.k_wmin, R.Get(ii_2125, KG.k_min));
}
else
{
V f_2126 = default;
#line 1002 "platform"
f_2126 = R.Call(__fontOf_196, V.Undef, R.Get(p_2124, KG.k_pe));
#line 1002 "platform"
R.Set(p_2124, KG.k_w, R.Call(__textW_200, V.Undef, f_2126, R.Get(p_2124, KG.k_text), R.Call(__ls_201, V.Undef, R.Get(p_2124, KG.k_pe))));
}
}
else
{
#line 1002 "platform"
if (R.SEq(R.Get(p_2124, KG.k_t), ((V)"abs")))
{
#line 1002 "platform"
R.Set(p_2124, KG.k_w, ((V)0));
}
}
}
}
}
}
#line 1003 "platform"
return out_2091;
return V.Undef;
}));
#line 1004 "platform"
__peContent_231 = R.Ctor(R.Fn("__peContent", 1, (V th3961, V ps_2127) => {
V _t3962 = default;
V c_2128 = default;
V m_2129 = default;
#line 1004 "platform"
c_2128 = (R.T(_t3962 = R.Get(ps_2127, KG.k_content)) ? _t3962 : ((V)""));
#line 1004 "platform"
c_2128 = R.CallM(c_2128, KG.k_trim);
#line 1004 "platform"
m_2129 = R.CallM(((V)R.Re("^(['\"])(.*)\\1$", "")), KG.k_exec, c_2128);
#line 1004 "platform"
return (R.T(m_2129) ? R.CallM(R.GetI(m_2129, ((V)2)), KG.k_replace, ((V)R.Re("\\\\([0-9a-f]{1,6})\\s?", "gi")), ((V)R.Fn("", 2, (V _ath3963, V x_2130, V h_2131) => {
return R.CallM(GL.c_String.Get(), KG.k_fromCodePoint, R.Call(GL.c_parseInt.Get(), V.Undef, h_2131, ((V)16)));
}))) : ((V)""));
return V.Undef;
}));
#line 1005 "platform"
__layoutInline_232 = R.Ctor(R.Fn("__layoutInline", 8, (V th3964, V[] args3964) => {
V _t3966 = default, _t3968 = default, _t3979 = default;
V e_2132 = default;
V cs_2133 = default;
V nodes_2134 = default;
V cx_2135 = default;
V cy_2136 = default;
V cw_2137 = default;
V box_2138 = default;
V pe_2139 = default;
V pieces_2140 = default;
V fontB_2141 = default;
V fmB_2142 = default;
V lhB_2143 = default;
V lines_2144 = default;
V cur_2145 = default;
V curW_2146 = default;
V nowrapAll_2147 = default;
V pushLine_2148 = default;
V y_2149 = default;
V outLines_2150 = default;
V ta_2151 = default;
V maxRight_2152 = default;
V carry_2153 = default;
V passTag_2154 = default;
e_2132 = R.Arg(args3964, 0);
cs_2133 = R.Arg(args3964, 1);
nodes_2134 = R.Arg(args3964, 2);
cx_2135 = R.Arg(args3964, 3);
cy_2136 = R.Arg(args3964, 4);
cw_2137 = R.Arg(args3964, 5);
box_2138 = R.Arg(args3964, 6);
pe_2139 = R.Arg(args3964, 7);
#line 1006 "platform"
pieces_2140 = R.Call(__inlinePieces_230, V.Undef, nodes_2134, cs_2133, e_2132, pe_2139, V.False);
#line 1007 "platform"
fontB_2141 = R.Call(__fontOf_196, V.Undef, cs_2133);
#line 1007 "platform"
fmB_2142 = R.Call(__fontMetrics_198, V.Undef, fontB_2141);
#line 1007 "platform"
lhB_2143 = R.Call(__lineHeight_199, V.Undef, cs_2133, fmB_2142);
#line 1009 "platform"
{
foreach (V _it3965 in R.Iter(pieces_2140))
{
V p_2155 = default;
p_2155 = _it3965;
{
#line 1009 "platform"
if (R.SEq(R.Get(p_2155, KG.k_t), ((V)"atom")))
{
#line 1009 "platform"
if (R.T(R.Get(p_2155, KG.k_el)))
{
V b_2156 = default;
#line 1009 "platform"
b_2156 = R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(p_2155, KG.k_el), ((V)0), ((V)0), cw_2137, V.Null, ((V)JsObject.New().P(KG.k_shrink, V.True).P(KG.k_availW, cw_2137).P(KG.k_noAutoMargin, V.True)));
#line 1009 "platform"
R.Set(p_2155, KG.k_w, R.Add(R.Add(R.Get(b_2156, KG.k_bw), R.Get(b_2156, KG.k_ml)), R.Get(b_2156, KG.k_mr)));
#line 1009 "platform"
R.Set(p_2155, KG.k_h, R.Add(R.Add(R.Get(b_2156, KG.k_bh), R.Get(b_2156, KG.k_mt)), R.Get(b_2156, KG.k_mb)));
#line 1009 "platform"
R.Set(p_2155, KG.k_box, b_2156);
#line 1009 "platform"
R.Set(R.Get(p_2155, KG.k_el), KG.k__atomic, V.True);
}
else
{
V f_2157 = default;
#line 1009 "platform"
f_2157 = R.Call(__fontOf_196, V.Undef, R.Get(p_2155, KG.k_pe));
#line 1009 "platform"
R.Set(p_2155, KG.k_w, R.Call(__textW_200, V.Undef, f_2157, R.Get(p_2155, KG.k_text), R.Call(__ls_201, V.Undef, R.Get(p_2155, KG.k_pe))));
#line 1009 "platform"
R.Set(p_2155, KG.k_h, R.Call(__lineHeight_199, V.Undef, R.Get(p_2155, KG.k_pe), R.Call(__fontMetrics_198, V.Undef, f_2157)));
}
}
else
{
#line 1009 "platform"
if (R.SEq(R.Get(p_2155, KG.k_t), ((V)"abs")))
{
#line 1009 "platform"
R.Set(p_2155, KG.k_w, ((V)0));
}
}
}
}
}
#line 1011 "platform"
lines_2144 = ((V)R.Arr());
#line 1011 "platform"
cur_2145 = ((V)R.Arr());
curW_2146 = ((V)0);
#line 1012 "platform"
nowrapAll_2147 = (R.T(_t3966 = V.Bool(R.SEq(R.Get(cs_2133, KG.k254_white_u2dspace), ((V)"nowrap")))) ? _t3966 : V.Bool(R.SEq(R.Get(cs_2133, KG.k254_white_u2dspace), ((V)"pre"))));
#line 1013 "platform"
pushLine_2148 = ((V)R.Fn("pushLine", 0, (V _ath3967) => {
#line 1013 "platform"
while ((R.T(R.Get(cur_2145, KG.k_length)) && R.SEq(R.Get(R.GetI(cur_2145, R.Sub(R.Get(cur_2145, KG.k_length), ((V)1))), KG.k_t), ((V)"sp"))))
{
#line 1013 "platform"
curW_2146 = R.Sub(curW_2146, R.Get(R.GetI(cur_2145, R.Sub(R.Get(cur_2145, KG.k_length), ((V)1))), KG.k_w));
#line 1013 "platform"
R.CallM(cur_2145, KG.k_pop);
}
#line 1013 "platform"
R.CallM(lines_2144, KG.k_push, ((V)JsObject.New().P(KG.k_items, cur_2145).P(KG.k_w, curW_2146)));
#line 1013 "platform"
cur_2145 = ((V)R.Arr());
#line 1013 "platform"
curW_2146 = ((V)0);
return V.Undef;
}));
#line 1014 "platform"
{
V i_2158 = default;
i_2158 = ((V)0);
for (; R.Lt(i_2158, R.Get(pieces_2140, KG.k_length)); R.PostInc(ref i_2158, 1))
{
V p_2159 = default;
V w_2160 = default;
V canBreakBefore_2161 = default;
#line 1014 "platform"
p_2159 = R.GetI(pieces_2140, i_2158);
#line 1015 "platform"
if (R.SEq(R.Get(p_2159, KG.k_t), ((V)"br")))
{
#line 1015 "platform"
R.Call(pushLine_2148, V.Undef);
#line 1015 "platform"
R.Set(R.GetI(lines_2144, R.Sub(R.Get(lines_2144, KG.k_length), ((V)1))), KG.k_br, V.True);
#line 1015 "platform"
continue;
}
#line 1016 "platform"
if ((R.SEq(R.Get(p_2159, KG.k_t), ((V)"sp")) && R.SEq(R.Get(cur_2145, KG.k_length), ((V)0))))
{
#line 1016 "platform"
continue;
}
#line 1017 "platform"
if (((R.SEq(R.Get(p_2159, KG.k_t), ((V)"open")) || R.SEq(R.Get(p_2159, KG.k_t), ((V)"close"))) || R.SEq(R.Get(p_2159, KG.k_t), ((V)"abs"))))
{
#line 1017 "platform"
R.CallM(cur_2145, KG.k_push, p_2159);
#line 1017 "platform"
curW_2146 = R.Add(curW_2146, R.Get(p_2159, KG.k_w));
#line 1017 "platform"
continue;
}
#line 1019 "platform"
w_2160 = R.Get(p_2159, KG.k_w);
#line 1020 "platform"
canBreakBefore_2161 = (R.T(_t3968 = V.Bool(R.Gt(R.Get(cur_2145, KG.k_length), ((V)0)))) ? R.Call(__canBreakBefore_234, V.Undef, cur_2145, p_2159) : _t3968);
#line 1021 "platform"
if (((R.T(canBreakBefore_2161) && R.Gt(R.Add(curW_2146, w_2160), R.Add(cw_2137, ((V)(0.01D))))) && !R.T(nowrapAll_2147)))
{
#line 1021 "platform"
R.Call(pushLine_2148, V.Undef);
#line 1021 "platform"
if (R.SEq(R.Get(p_2159, KG.k_t), ((V)"sp")))
{
#line 1021 "platform"
continue;
}
}
#line 1022 "platform"
if ((((R.SEq(R.Get(p_2159, KG.k_t), ((V)"tx")) && R.Gt(R.Get(p_2159, KG.k_w), cw_2137)) && R.T(R.Get(p_2159, KG.k_wb))) && !R.T(nowrapAll_2147)))
{
V s_2162 = default;
#line 1022 "platform"
s_2162 = R.Get(p_2159, KG.k_text);
#line 1022 "platform"
while (R.T(s_2162))
{
V k_2163 = default;
V part_2164 = default;
V q_2165 = default;
#line 1022 "platform"
k_2163 = ((V)1);
#line 1022 "platform"
while ((R.Le(k_2163, R.Get(s_2162, KG.k_length)) && R.Le(R.Add(curW_2146, R.Call(__textW_200, V.Undef, R.Get(p_2159, KG.k_font), R.CallM(s_2162, KG.k_slice, ((V)0), k_2163), R.Get(p_2159, KG.k_ls))), cw_2137)))
{
#line 1022 "platform"
R.PostInc(ref k_2163, 1);
}
#line 1022 "platform"
k_2163 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(k_2163, ((V)1)));
#line 1022 "platform"
part_2164 = R.CallM(s_2162, KG.k_slice, ((V)0), k_2163);
#line 1022 "platform"
q_2165 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), p_2159, ((V)JsObject.New().P(KG.k_text, part_2164).P(KG.k_w, R.Call(__textW_200, V.Undef, R.Get(p_2159, KG.k_font), part_2164, R.Get(p_2159, KG.k_ls)))));
#line 1022 "platform"
R.CallM(cur_2145, KG.k_push, q_2165);
#line 1022 "platform"
curW_2146 = R.Add(curW_2146, R.Get(q_2165, KG.k_w));
#line 1022 "platform"
s_2162 = R.CallM(s_2162, KG.k_slice, k_2163);
#line 1022 "platform"
if (R.T(s_2162))
{
#line 1022 "platform"
R.Call(pushLine_2148, V.Undef);
}
}
#line 1022 "platform"
continue;
}
#line 1023 "platform"
R.CallM(cur_2145, KG.k_push, p_2159);
#line 1023 "platform"
curW_2146 = R.Add(curW_2146, w_2160);
}
}
#line 1024 "platform"
if ((R.T(R.Get(cur_2145, KG.k_length)) || !R.T(R.Get(lines_2144, KG.k_length))))
{
#line 1024 "platform"
R.Call(pushLine_2148, V.Undef);
}
#line 1026 "platform"
y_2149 = cy_2136;
#line 1026 "platform"
outLines_2150 = ((V)R.Arr());
#line 1026 "platform"
ta_2151 = R.Get(cs_2133, KG.k269_text_u2dalign);
#line 1026 "platform"
maxRight_2152 = cx_2135;
#line 1026 "platform"
carry_2153 = ((V)R.Arr());
#line 1026 "platform"
passTag_2154 = ((V)JsObject.New());
#line 1027 "platform"
{
foreach (V _it3969 in R.Iter(lines_2144))
{
V ln_2166 = default;
ln_2166 = _it3969;
{
V asc_2167 = default;
V desc_2168 = default;
V stack_2169 = default;
V lineH_2170 = default;
V base_2171 = default;
V x_2172 = default;
V free_2173 = default;
V frags_2174 = default;
V open_2175 = default;
#line 1027 "platform"
if (((!R.T(R.Get(R.Get(ln_2166, KG.k_items), KG.k_length)) && !R.T(R.Get(ln_2166, KG.k_br))) && R.Gt(R.Get(lines_2144, KG.k_length), ((V)1))))
{
#line 1027 "platform"
continue;
}
#line 1028 "platform"
asc_2167 = R.Add(R.Get(fmB_2142, KG.k_asc), R.Div(R.Sub(lhB_2143, R.Add(R.Get(fmB_2142, KG.k_asc), R.Get(fmB_2142, KG.k_desc))), ((V)2)));
desc_2168 = R.Sub(lhB_2143, asc_2167);
#line 1029 "platform"
if (((!R.T(R.Get(R.Get(ln_2166, KG.k_items), KG.k_length)) && !R.T(R.Get(ln_2166, KG.k_br))) && !R.T(R.CallM(pieces_2140, KG.k_some, ((V)R.Fn("", 1, (V _ath3970, V p_2176) => {
return V.Bool(R.SNe(R.Get(p_2176, KG.k_t), ((V)"abs")));
}))))))
{
#line 1029 "platform"
continue;
}
#line 1030 "platform"
stack_2169 = ((V)R.Arr());
#line 1031 "platform"
{
foreach (V _it3971 in R.Iter(carry_2153))
{
V cc_2177 = default;
cc_2177 = _it3971;
{
V c_2178 = default;
V fm_2179 = default;
V lh_2180 = default;
V hl_2181 = default;
V sh_2182 = default;
#line 1031 "platform"
c_2178 = R.Get(R.Get(cc_2177, KG.k_el), KG.k__cs);
#line 1031 "platform"
fm_2179 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, c_2178));
#line 1031 "platform"
lh_2180 = R.Call(__lineHeight_199, V.Undef, c_2178, fm_2179);
#line 1031 "platform"
hl_2181 = R.Div(R.Sub(lh_2180, R.Add(R.Get(fm_2179, KG.k_asc), R.Get(fm_2179, KG.k_desc))), ((V)2));
#line 1031 "platform"
sh_2182 = R.Call(__vshift_236, V.Undef, c_2178, R.Get(cc_2177, KG.k_el), fm_2179);
#line 1031 "platform"
asc_2167 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2167, R.Add(R.Add(R.Get(fm_2179, KG.k_asc), hl_2181), sh_2182));
#line 1031 "platform"
desc_2168 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2168, R.Sub(R.Add(R.Get(fm_2179, KG.k_desc), hl_2181), sh_2182));
}
}
}
#line 1032 "platform"
{
foreach (V _it3972 in R.Iter(R.Get(ln_2166, KG.k_items)))
{
V it_2183 = default;
it_2183 = _it3972;
{
#line 1032 "platform"
if ((R.SEq(R.Get(it_2183, KG.k_t), ((V)"tx")) || R.SEq(R.Get(it_2183, KG.k_t), ((V)"sp"))))
{
V fm_2184 = default;
V lh_2185 = default;
V hl_2186 = default;
V sh_2187 = default;
#line 1032 "platform"
fm_2184 = R.Call(__fontMetrics_198, V.Undef, R.Get(it_2183, KG.k_font));
#line 1032 "platform"
lh_2185 = R.Call(__lineHeight_199, V.Undef, R.Get(it_2183, KG.k_cs), fm_2184);
#line 1032 "platform"
hl_2186 = R.Div(R.Sub(lh_2185, R.Add(R.Get(fm_2184, KG.k_asc), R.Get(fm_2184, KG.k_desc))), ((V)2));
#line 1032 "platform"
sh_2187 = R.Call(__vshift_236, V.Undef, R.Get(it_2183, KG.k_cs), R.Get(it_2183, KG.k_el), fm_2184);
#line 1032 "platform"
asc_2167 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2167, R.Add(R.Add(R.Get(fm_2184, KG.k_asc), hl_2186), sh_2187));
#line 1032 "platform"
desc_2168 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2168, R.Sub(R.Add(R.Get(fm_2184, KG.k_desc), hl_2186), sh_2187));
}
else
{
#line 1033 "platform"
if (R.SEq(R.Get(it_2183, KG.k_t), ((V)"atom")))
{
V ab_2188 = default;
V va_2189 = default;
#line 1033 "platform"
ab_2188 = (R.T(R.Get(it_2183, KG.k_el)) ? R.Call(__atomBaseline_238, V.Undef, it_2183) : R.Mul(R.Get(it_2183, KG.k_h), ((V)(0.8D))));
#line 1033 "platform"
va_2189 = R.Get((R.T(R.Get(it_2183, KG.k_el)) ? R.Get(R.Get(it_2183, KG.k_el), KG.k__cs) : R.Get(it_2183, KG.k_pe)), KG.k270_vertical_u2dali);
#line 1033 "platform"
if (R.SEq(va_2189, ((V)"middle")))
{
V xh_2190 = default;
V half_2191 = default;
#line 1033 "platform"
xh_2190 = R.Mul(R.Get(fmB_2142, KG.k_asc), ((V)(0.5D)));
#line 1033 "platform"
half_2191 = R.Div(R.Get(it_2183, KG.k_h), ((V)2));
#line 1033 "platform"
asc_2167 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2167, R.Add(half_2191, R.Mul(xh_2190, ((V)(0.5D)))));
#line 1033 "platform"
desc_2168 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2168, R.Sub(half_2191, R.Mul(xh_2190, ((V)(0.5D)))));
}
else
{
#line 1033 "platform"
if ((R.SEq(va_2189, ((V)"top")) || R.SEq(va_2189, ((V)"text-top"))))
{
#line 1033 "platform"
desc_2168 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2168, R.Sub(R.Get(it_2183, KG.k_h), asc_2167));
}
else
{
#line 1033 "platform"
if ((R.SEq(va_2189, ((V)"bottom")) || R.SEq(va_2189, ((V)"text-bottom"))))
{
#line 1033 "platform"
asc_2167 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2167, R.Sub(R.Get(it_2183, KG.k_h), desc_2168));
}
else
{
V sh_2192 = default;
#line 1033 "platform"
sh_2192 = R.Call(__vshiftLen_237, V.Undef, va_2189, (R.T(R.Get(it_2183, KG.k_el)) ? R.Get(R.Get(it_2183, KG.k_el), KG.k__cs) : R.Get(it_2183, KG.k_pe)));
#line 1033 "platform"
asc_2167 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2167, R.Add(ab_2188, sh_2192));
#line 1033 "platform"
desc_2168 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2168, R.Sub(R.Sub(R.Get(it_2183, KG.k_h), ab_2188), sh_2192));
}
}
}
}
else
{
#line 1034 "platform"
if (R.SEq(R.Get(it_2183, KG.k_t), ((V)"open")))
{
V c_2193 = default;
V fm_2194 = default;
V lh_2195 = default;
V hl_2196 = default;
V sh_2197 = default;
#line 1034 "platform"
c_2193 = R.Get(R.Get(it_2183, KG.k_el), KG.k__cs);
#line 1034 "platform"
fm_2194 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, c_2193));
#line 1034 "platform"
lh_2195 = R.Call(__lineHeight_199, V.Undef, c_2193, fm_2194);
#line 1034 "platform"
hl_2196 = R.Div(R.Sub(lh_2195, R.Add(R.Get(fm_2194, KG.k_asc), R.Get(fm_2194, KG.k_desc))), ((V)2));
#line 1034 "platform"
sh_2197 = R.Call(__vshift_236, V.Undef, c_2193, R.Get(it_2183, KG.k_el), fm_2194);
#line 1034 "platform"
asc_2167 = R.CallM(GL.c_Math.Get(), KG.k_max, asc_2167, R.Add(R.Add(R.Get(fm_2194, KG.k_asc), hl_2196), sh_2197));
#line 1034 "platform"
desc_2168 = R.CallM(GL.c_Math.Get(), KG.k_max, desc_2168, R.Sub(R.Add(R.Get(fm_2194, KG.k_desc), hl_2196), sh_2197));
}
}
}
}
}
}
#line 1035 "platform"
lineH_2170 = R.Add(asc_2167, desc_2168);
#line 1035 "platform"
base_2171 = R.Add(y_2149, asc_2167);
#line 1036 "platform"
x_2172 = cx_2135;
#line 1036 "platform"
free_2173 = R.Sub(cw_2137, R.Get(ln_2166, KG.k_w));
#line 1036 "platform"
if (R.SEq(ta_2151, ((V)"center")))
{
#line 1036 "platform"
x_2172 = R.Add(x_2172, R.Div(free_2173, ((V)2)));
}
else
{
#line 1036 "platform"
if ((R.SEq(ta_2151, ((V)"right")) || R.SEq(ta_2151, ((V)"end"))))
{
#line 1036 "platform"
x_2172 = R.Add(x_2172, free_2173);
}
}
#line 1037 "platform"
if ((R.Lt(free_2173, ((V)0)) && R.SEq(ta_2151, ((V)"center"))))
{
#line 1037 "platform"
x_2172 = R.Add(cx_2135, R.Div(free_2173, ((V)2)));
}
#line 1038 "platform"
frags_2174 = ((V)R.Arr());
#line 1038 "platform"
open_2175 = ((V)R.Arr());
#line 1039 "platform"
{
foreach (V _it3973 in R.Iter(carry_2153))
{
V cc_2198 = default;
cc_2198 = _it3973;
{
V fm_2199 = default;
V sh_2200 = default;
V fr_2201 = default;
V b_2202 = default;
#line 1039 "platform"
fm_2199 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, R.Get(R.Get(cc_2198, KG.k_el), KG.k__cs)));
#line 1039 "platform"
sh_2200 = R.Call(__vshift_236, V.Undef, R.Get(R.Get(cc_2198, KG.k_el), KG.k__cs), R.Get(cc_2198, KG.k_el), fm_2199);
#line 1039 "platform"
fr_2201 = ((V)JsObject.New().P(KG.k_t, ((V)"ib")).P(KG.k_el, R.Get(cc_2198, KG.k_el)).P(KG.k_x, x_2172).P(KG.k_y, R.Sub(R.Sub(R.Sub(R.Sub(base_2171, sh_2200), R.Get(fm_2199, KG.k_asc)), R.Get(R.Get(cc_2198, KG.k_E), KG.k_pt)), R.Get(R.Get(cc_2198, KG.k_E), KG.k_bt))).P(KG.k_h, R.Add(R.Add(R.Add(R.Add(R.Add(R.Get(fm_2199, KG.k_asc), R.Get(fm_2199, KG.k_desc)), R.Get(R.Get(cc_2198, KG.k_E), KG.k_pt)), R.Get(R.Get(cc_2198, KG.k_E), KG.k_pb)), R.Get(R.Get(cc_2198, KG.k_E), KG.k_bt)), R.Get(R.Get(cc_2198, KG.k_E), KG.k_bb))).P(KG.k_w, ((V)0)).P(KG.k_first, V.False).P(KG.k_last, V.False).P(KG.k_E, R.Get(cc_2198, KG.k_E)));
#line 1039 "platform"
R.CallM(frags_2174, KG.k_push, fr_2201);
#line 1039 "platform"
R.CallM(open_2175, KG.k_push, fr_2201);
#line 1039 "platform"
b_2202 = R.Get(R.Get(cc_2198, KG.k_el), KG.k__box);
#line 1039 "platform"
if ((R.T(b_2202) && R.T(R.Get(b_2202, KG.k_frs))))
{
#line 1039 "platform"
R.CallM(R.Get(b_2202, KG.k_frs), KG.k_push, fr_2201);
}
}
}
}
#line 1040 "platform"
{
foreach (V _it3974 in R.Iter(R.Get(ln_2166, KG.k_items)))
{
V it_2203 = default;
it_2203 = _it3974;
{
#line 1041 "platform"
if (R.SEq(R.Get(it_2203, KG.k_t), ((V)"open")))
{
V fm_2204 = default;
V sh_2205 = default;
V fr_2206 = default;
#line 1041 "platform"
fm_2204 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, R.Get(R.Get(it_2203, KG.k_el), KG.k__cs)));
#line 1041 "platform"
sh_2205 = R.Call(__vshift_236, V.Undef, R.Get(R.Get(it_2203, KG.k_el), KG.k__cs), R.Get(it_2203, KG.k_el), fm_2204);
#line 1041 "platform"
fr_2206 = ((V)JsObject.New().P(KG.k_t, ((V)"ib")).P(KG.k_el, R.Get(it_2203, KG.k_el)).P(KG.k_x, R.Add(x_2172, R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2203, KG.k_E), KG.k_ml)))).P(KG.k_y, R.Sub(R.Sub(R.Sub(R.Sub(base_2171, sh_2205), R.Get(fm_2204, KG.k_asc)), R.Get(R.Get(it_2203, KG.k_E), KG.k_pt)), R.Get(R.Get(it_2203, KG.k_E), KG.k_bt))).P(KG.k_h, R.Add(R.Add(R.Add(R.Add(R.Add(R.Get(fm_2204, KG.k_asc), R.Get(fm_2204, KG.k_desc)), R.Get(R.Get(it_2203, KG.k_E), KG.k_pt)), R.Get(R.Get(it_2203, KG.k_E), KG.k_pb)), R.Get(R.Get(it_2203, KG.k_E), KG.k_bt)), R.Get(R.Get(it_2203, KG.k_E), KG.k_bb))).P(KG.k_w, ((V)0)).P(KG.k_first, V.True).P(KG.k_last, V.False).P(KG.k_E, R.Get(it_2203, KG.k_E)));
#line 1041 "platform"
R.CallM(frags_2174, KG.k_push, fr_2206);
#line 1041 "platform"
R.CallM(open_2175, KG.k_push, fr_2206);
#line 1041 "platform"
x_2172 = R.Add(x_2172, R.Get(it_2203, KG.k_w));
#line 1041 "platform"
R.Set(R.Get(it_2203, KG.k_el), KG.k__box, (((R.T(R.Get(R.Get(it_2203, KG.k_el), KG.k__box)) && R.T(R.Get(R.Get(R.Get(it_2203, KG.k_el), KG.k__box), KG.k_inl))) && R.SEq(R.Get(R.Get(R.Get(it_2203, KG.k_el), KG.k__box), KG.k_lineSet), passTag_2154)) ? R.Get(R.Get(it_2203, KG.k_el), KG.k__box) : ((V)JsObject.New().P(KG.k_inl, V.True).P(KG.k_bx, R.Get(fr_2206, KG.k_x)).P(KG.k_by, R.Get(fr_2206, KG.k_y)).P(KG.k_bw, ((V)0)).P(KG.k_bh, R.Get(fr_2206, KG.k_h)).P(KG.k_lineSet, passTag_2154).P(KG.k_blw, R.Get(R.Get(it_2203, KG.k_E), KG.k_bl)).P(KG.k_btw, R.Get(R.Get(it_2203, KG.k_E), KG.k_bt)).P(KG.k_pw, ((V)0)).P(KG.k_ph, R.Get(fr_2206, KG.k_h)).P(KG.k_cw, ((V)0)).P(KG.k_ch, ((V)0)).P(KG.k_frs, ((V)R.Arr())))));
#line 1041 "platform"
R.CallM(R.Get(R.Get(R.Get(it_2203, KG.k_el), KG.k__box), KG.k_frs), KG.k_push, fr_2206);
#line 1041 "platform"
continue;
}
#line 1042 "platform"
if (R.SEq(R.Get(it_2203, KG.k_t), ((V)"close")))
{
V fr_2207 = default;
#line 1042 "platform"
fr_2207 = R.CallM(open_2175, KG.k_pop);
#line 1042 "platform"
if (R.T(fr_2207))
{
V b_2208 = default;
#line 1042 "platform"
R.Set(fr_2207, KG.k_w, R.Sub(R.Sub(R.Add(x_2172, R.Get(it_2203, KG.k_w)), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2203, KG.k_E), KG.k_mr))), R.Get(fr_2207, KG.k_x)));
#line 1042 "platform"
R.Set(fr_2207, KG.k_last, V.True);
#line 1042 "platform"
b_2208 = R.Get(R.Get(it_2203, KG.k_el), KG.k__box);
#line 1042 "platform"
if ((R.T(b_2208) && R.T(R.Get(b_2208, KG.k_frs))))
{
#line 1042 "platform"
R.Call(__inlBoxUnion_233, V.Undef, b_2208);
}
}
#line 1042 "platform"
x_2172 = R.Add(x_2172, R.Get(it_2203, KG.k_w));
#line 1042 "platform"
continue;
}
#line 1043 "platform"
if (R.SEq(R.Get(it_2203, KG.k_t), ((V)"abs")))
{
#line 1043 "platform"
R.Call(__queueAbs_228, V.Undef, R.Get(it_2203, KG.k_el), x_2172, y_2149);
#line 1043 "platform"
continue;
}
#line 1044 "platform"
if ((R.SEq(R.Get(it_2203, KG.k_t), ((V)"tx")) || R.SEq(R.Get(it_2203, KG.k_t), ((V)"sp"))))
{
V fm_2209 = default;
V sh_2210 = default;
#line 1044 "platform"
fm_2209 = R.Call(__fontMetrics_198, V.Undef, R.Get(it_2203, KG.k_font));
#line 1044 "platform"
sh_2210 = R.Call(__vshift_236, V.Undef, R.Get(it_2203, KG.k_cs), R.Get(it_2203, KG.k_el), fm_2209);
#line 1044 "platform"
if ((R.SEq(R.Get(it_2203, KG.k_t), ((V)"tx")) || R.T(R.Get(frags_2174, KG.k_length))))
{
#line 1044 "platform"
R.CallM(frags_2174, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"tx")).P(KG.k_text, (R.SEq(R.Get(it_2203, KG.k_t), ((V)"sp")) ? ((V)" ") : R.Get(it_2203, KG.k_text))).P(KG.k_x, x_2172).P(KG.k_y, R.Sub(base_2171, sh_2210)).P(KG.k_w, R.Get(it_2203, KG.k_w)).P(KG.k_cs, R.Get(it_2203, KG.k_cs)).P(KG.k_font, R.Get(it_2203, KG.k_font)).P(KG.k_ls, R.Get(it_2203, KG.k_ls)).P(KG.k_el, R.Get(it_2203, KG.k_el))));
}
#line 1044 "platform"
x_2172 = R.Add(x_2172, R.Get(it_2203, KG.k_w));
#line 1044 "platform"
continue;
}
#line 1045 "platform"
if (R.SEq(R.Get(it_2203, KG.k_t), ((V)"atom")))
{
#line 1045 "platform"
if (R.T(R.Get(it_2203, KG.k_el)))
{
V b_2211 = default;
V va_2212 = default;
V ab_2213 = default;
V ty_2214 = default;
#line 1045 "platform"
b_2211 = R.Get(it_2203, KG.k_box);
#line 1045 "platform"
va_2212 = R.Get(R.Get(R.Get(it_2203, KG.k_el), KG.k__cs), KG.k270_vertical_u2dali);
#line 1045 "platform"
ab_2213 = R.Call(__atomBaseline_238, V.Undef, it_2203);
#line 1045 "platform"
ty_2214 = V.Undef;
#line 1045 "platform"
if (R.SEq(va_2212, ((V)"middle")))
{
#line 1045 "platform"
ty_2214 = R.Sub(R.Sub(base_2171, R.Mul(R.Get(fmB_2142, KG.k_asc), ((V)(0.25D)))), R.Div(R.Get(it_2203, KG.k_h), ((V)2)));
}
else
{
#line 1045 "platform"
if ((R.SEq(va_2212, ((V)"top")) || R.SEq(va_2212, ((V)"text-top"))))
{
#line 1045 "platform"
ty_2214 = y_2149;
}
else
{
#line 1045 "platform"
if ((R.SEq(va_2212, ((V)"bottom")) || R.SEq(va_2212, ((V)"text-bottom"))))
{
#line 1045 "platform"
ty_2214 = R.Sub(R.Add(y_2149, lineH_2170), R.Get(it_2203, KG.k_h));
}
else
{
#line 1045 "platform"
ty_2214 = R.Sub(R.Sub(base_2171, ab_2213), R.Call(__vshiftLen_237, V.Undef, va_2212, R.Get(R.Get(it_2203, KG.k_el), KG.k__cs)));
}
}
}
#line 1045 "platform"
R.Call(__shiftBox_218, V.Undef, R.Get(it_2203, KG.k_el), R.Sub(x_2172, R.Sub(R.Get(b_2211, KG.k_bx), R.Get(b_2211, KG.k_ml))), R.Sub(ty_2214, R.Sub(R.Get(b_2211, KG.k_by), R.Get(b_2211, KG.k_mt))));
#line 1045 "platform"
R.CallM(frags_2174, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"atom")).P(KG.k_el, R.Get(it_2203, KG.k_el))));
}
else
{
#line 1045 "platform"
R.CallM(frags_2174, KG.k_push, ((V)JsObject.New().P(KG.k_t, ((V)"tx")).P(KG.k_text, R.Get(it_2203, KG.k_text)).P(KG.k_x, x_2172).P(KG.k_y, base_2171).P(KG.k_w, R.Get(it_2203, KG.k_w)).P(KG.k_cs, R.Get(it_2203, KG.k_pe)).P(KG.k_font, R.Call(__fontOf_196, V.Undef, R.Get(it_2203, KG.k_pe))).P(KG.k_ls, R.Call(__ls_201, V.Undef, R.Get(it_2203, KG.k_pe))).P(KG.k_el, R.Get(it_2203, KG.k_owner))));
}
#line 1045 "platform"
x_2172 = R.Add(x_2172, R.Get(it_2203, KG.k_w));
#line 1045 "platform"
continue;
}
}
}
}
#line 1046 "platform"
{
foreach (V _it3975 in R.Iter(open_2175))
{
V fr_2215 = default;
fr_2215 = _it3975;
{
V b_2216 = default;
#line 1046 "platform"
R.Set(fr_2215, KG.k_w, R.Sub(x_2172, R.Get(fr_2215, KG.k_x)));
#line 1046 "platform"
b_2216 = R.Get(R.Get(fr_2215, KG.k_el), KG.k__box);
#line 1046 "platform"
if ((R.T(b_2216) && R.T(R.Get(b_2216, KG.k_frs))))
{
#line 1046 "platform"
R.Call(__inlBoxUnion_233, V.Undef, b_2216);
}
}
}
}
#line 1047 "platform"
carry_2153 = R.CallM(open_2175, KG.k_map, ((V)R.Fn("", 1, (V _ath3976, V fr_2217) => {
return ((V)JsObject.New().P(KG.k_el, R.Get(fr_2217, KG.k_el)).P(KG.k_E, R.Get(fr_2217, KG.k_E)));
})));
#line 1048 "platform"
maxRight_2152 = R.CallM(GL.c_Math.Get(), KG.k_max, maxRight_2152, x_2172);
#line 1049 "platform"
R.CallM(outLines_2150, KG.k_push, ((V)JsObject.New().P(KG.k_frags, frags_2174).P(KG.k_y, y_2149).P(KG.k_h, lineH_2170).P(KG.k_base, base_2171).P(KG.k_bo, R.Sub(base_2171, y_2149)).P(KG.k_w, R.Get(ln_2166, KG.k_w)).P(KG.k_x0, cx_2135)));
#line 1050 "platform"
if ((R.Get(box_2138, KG.k_baseline)).IsNullish)
{
#line 1050 "platform"
R.Set(box_2138, KG.k_baseline, base_2171);
}
#line 1050 "platform"
R.Set(box_2138, KG.k_lastBaseline, base_2171);
#line 1051 "platform"
y_2149 = R.Add(y_2149, lineH_2170);
}
}
}
#line 1053 "platform"
if (((R.SEq(R.Get(cs_2133, KG.k280_text_u2doverflo), ((V)"ellipsis")) && R.SNe(R.Get(cs_2133, KG.k_overflowX), ((V)"visible"))) && R.T(R.Get(outLines_2150, KG.k_length))))
{
#line 1053 "platform"
{
foreach (V _it3977 in R.Iter(outLines_2150))
{
V L_2218 = default;
L_2218 = _it3977;
{
V right_2219 = default;
V tf_2220 = default;
V last_2221 = default;
V ell_2222 = default;
#line 1053 "platform"
right_2219 = R.Add(cx_2135, cw_2137);
#line 1053 "platform"
tf_2220 = R.CallM(R.Get(L_2218, KG.k_frags), KG.k_filter, ((V)R.Fn("", 1, (V _ath3978, V f_2223) => {
return V.Bool(R.SEq(R.Get(f_2223, KG.k_t), ((V)"tx")));
})));
#line 1053 "platform"
if (!R.T(R.Get(tf_2220, KG.k_length)))
{
#line 1053 "platform"
continue;
}
#line 1053 "platform"
last_2221 = R.GetI(tf_2220, R.Sub(R.Get(tf_2220, KG.k_length), ((V)1)));
#line 1053 "platform"
if (R.Le(R.Add(R.Get(last_2221, KG.k_x), R.Get(last_2221, KG.k_w)), R.Add(right_2219, ((V)(0.5D)))))
{
#line 1053 "platform"
continue;
}
#line 1053 "platform"
ell_2222 = ((V)"…");
#line 1053 "platform"
{
V k_2224 = default;
k_2224 = R.Sub(R.Get(tf_2220, KG.k_length), ((V)1));
for (; R.Ge(k_2224, ((V)0)); R.PostInc(ref k_2224, -1))
{
V f_2225 = default;
V s_2226 = default;
V ew_2227 = default;
#line 1053 "platform"
f_2225 = R.GetI(tf_2220, k_2224);
#line 1053 "platform"
if (R.Ge(R.Get(f_2225, KG.k_x), right_2219))
{
#line 1053 "platform"
R.Set(f_2225, KG.k_text, ((V)""));
#line 1053 "platform"
continue;
}
#line 1053 "platform"
s_2226 = R.Get(f_2225, KG.k_text);
#line 1053 "platform"
ew_2227 = R.Call(__textW_200, V.Undef, R.Get(f_2225, KG.k_font), ell_2222, R.Get(f_2225, KG.k_ls));
#line 1053 "platform"
while ((R.T(R.Get(s_2226, KG.k_length)) && R.Gt(R.Add(R.Add(R.Get(f_2225, KG.k_x), R.Call(__textW_200, V.Undef, R.Get(f_2225, KG.k_font), s_2226, R.Get(f_2225, KG.k_ls))), ew_2227), right_2219)))
{
#line 1053 "platform"
s_2226 = R.CallM(s_2226, KG.k_slice, ((V)0), ((V)(-1)));
}
#line 1053 "platform"
R.Set(f_2225, KG.k_text, R.Add(R.CallM(s_2226, KG.k_replace, ((V)R.Re("\\s+$", "")), ((V)"")), ell_2222));
#line 1053 "platform"
R.Set(f_2225, KG.k_w, R.Call(__textW_200, V.Undef, R.Get(f_2225, KG.k_font), R.Get(f_2225, KG.k_text), R.Get(f_2225, KG.k_ls)));
#line 1053 "platform"
break;
}
}
}
}
}
}
#line 1054 "platform"
R.Set(box_2138, KG.k_lines, (R.T(R.Get(box_2138, KG.k_lines)) ? R.CallM(R.Get(box_2138, KG.k_lines), KG.k_concat, outLines_2150) : outLines_2150));
#line 1054 "platform"
R.Set(box_2138, KG.k_maxRight, maxRight_2152);
#line 1055 "platform"
R.Set(box_2138, KG.k_contentRight, R.CallM(GL.c_Math.Get(), KG.k_max, (R.T(_t3979 = R.Get(box_2138, KG.k_contentRight)) ? _t3979 : ((V)0)), maxRight_2152));
#line 1056 "platform"
return R.Sub(y_2149, cy_2136);
return V.Undef;
}));
#line 1057 "platform"
__inlBoxUnion_233 = R.Ctor(R.Fn("__inlBoxUnion", 1, (V th3980, V b_2228) => {
V x0_2229 = default;
V y0_2230 = default;
V x1_2231 = default;
V y1_2232 = default;
#line 1057 "platform"
x0_2229 = ((V)double.PositiveInfinity);
y0_2230 = ((V)double.PositiveInfinity);
x1_2231 = R.Neg(((V)double.PositiveInfinity));
y1_2232 = R.Neg(((V)double.PositiveInfinity));
#line 1057 "platform"
{
foreach (V _it3981 in R.Iter(R.Get(b_2228, KG.k_frs)))
{
V f_2233 = default;
f_2233 = _it3981;
{
#line 1057 "platform"
x0_2229 = R.CallM(GL.c_Math.Get(), KG.k_min, x0_2229, R.Get(f_2233, KG.k_x));
#line 1057 "platform"
y0_2230 = R.CallM(GL.c_Math.Get(), KG.k_min, y0_2230, R.Get(f_2233, KG.k_y));
#line 1057 "platform"
x1_2231 = R.CallM(GL.c_Math.Get(), KG.k_max, x1_2231, R.Add(R.Get(f_2233, KG.k_x), R.Get(f_2233, KG.k_w)));
#line 1057 "platform"
y1_2232 = R.CallM(GL.c_Math.Get(), KG.k_max, y1_2232, R.Add(R.Get(f_2233, KG.k_y), R.Get(f_2233, KG.k_h)));
}
}
}
#line 1057 "platform"
R.Set(b_2228, KG.k_bx, x0_2229);
#line 1057 "platform"
R.Set(b_2228, KG.k_by, y0_2230);
#line 1057 "platform"
R.Set(b_2228, KG.k_bw, R.Sub(x1_2231, x0_2229));
#line 1057 "platform"
R.Set(b_2228, KG.k_bh, R.Sub(y1_2232, y0_2230));
#line 1057 "platform"
R.Set(b_2228, KG.k_pw, R.Get(b_2228, KG.k_bw));
#line 1057 "platform"
R.Set(b_2228, KG.k_ph, R.Get(b_2228, KG.k_bh));
return V.Undef;
}));
#line 1058 "platform"
__canBreakBefore_234 = R.Ctor(R.Fn("__canBreakBefore", 2, (V th3982, V cur_2234, V p_2235) => {
V _t3983 = default;
V prev_2236 = default;
V k_2237 = default;
V q_2238 = default;
#line 1058 "platform"
if (R.SEq(R.Get(p_2235, KG.k_t), ((V)"sp")))
{
#line 1058 "platform"
return V.False;
}
#line 1058 "platform"
prev_2236 = R.GetI(cur_2234, R.Sub(R.Get(cur_2234, KG.k_length), ((V)1)));
#line 1058 "platform"
k_2237 = R.Sub(R.Get(cur_2234, KG.k_length), ((V)1));
#line 1058 "platform"
while ((R.Ge(k_2237, ((V)0)) && ((R.SEq(R.Get(R.GetI(cur_2234, k_2237), KG.k_t), ((V)"open")) || R.SEq(R.Get(R.GetI(cur_2234, k_2237), KG.k_t), ((V)"close"))) || R.SEq(R.Get(R.GetI(cur_2234, k_2237), KG.k_t), ((V)"abs")))))
{
#line 1058 "platform"
R.PostInc(ref k_2237, -1);
}
#line 1058 "platform"
if (R.Lt(k_2237, ((V)0)))
{
#line 1058 "platform"
return V.False;
}
#line 1058 "platform"
q_2238 = R.GetI(cur_2234, k_2237);
#line 1058 "platform"
if (R.SEq(R.Get(q_2238, KG.k_t), ((V)"sp")))
{
#line 1058 "platform"
return R.Get(q_2238, KG.k_brk);
}
#line 1058 "platform"
if ((R.SEq(R.Get(p_2235, KG.k_t), ((V)"atom")) || R.SEq(R.Get(q_2238, KG.k_t), ((V)"atom"))))
{
#line 1058 "platform"
return (R.T(_t3983 = V.Bool(!(((R.SEq(R.Get(p_2235, KG.k_t), ((V)"atom")) && R.T(R.Get(p_2235, KG.k_el))) && R.T(R.Get(R.Get(p_2235, KG.k_el), KG.k__cs))) && R.SEq(R.Get(R.Get(R.Get(p_2235, KG.k_el), KG.k__cs), KG.k254_white_u2dspace), ((V)"nowrap"))))) ? R.Call(__wrapAllowed_235, V.Undef, q_2238, p_2235) : _t3983);
}
#line 1058 "platform"
return V.False;
return V.Undef;
}));
#line 1059 "platform"
__wrapAllowed_235 = R.Ctor(R.Fn("__wrapAllowed", 2, (V th3984, V q_2239, V p_2240) => {
V _t3985 = default, _t3986 = default, _t3987 = default, _t3988 = default;
V c_2241 = default;
#line 1059 "platform"
c_2241 = (R.T(_t3985 = (R.T(_t3986 = (R.T(_t3987 = R.Get(p_2240, KG.k_el)) ? R.Get(R.Get(p_2240, KG.k_el), KG.k_parentNode) : _t3987)) ? R.Get(R.Get(R.Get(p_2240, KG.k_el), KG.k_parentNode), KG.k__cs) : _t3986)) ? _t3985 : (R.T(_t3988 = R.Get(q_2239, KG.k_el)) ? R.Get(R.Get(q_2239, KG.k_el), KG.k__cs) : _t3988));
#line 1059 "platform"
if ((R.T(c_2241) && (R.SEq(R.Get(c_2241, KG.k254_white_u2dspace), ((V)"nowrap")) || R.SEq(R.Get(c_2241, KG.k254_white_u2dspace), ((V)"pre")))))
{
#line 1059 "platform"
return V.False;
}
#line 1059 "platform"
return V.True;
return V.Undef;
}));
#line 1060 "platform"
__vshift_236 = R.Ctor(R.Fn("__vshift", 3, (V th3989, V cs_2242, V el_2243, V fm_2244) => {
V va_2245 = default;
#line 1060 "platform"
va_2245 = R.Get(cs_2242, KG.k270_vertical_u2dali);
#line 1060 "platform"
if ((!R.T(va_2245) || R.SEq(va_2245, ((V)"baseline"))))
{
#line 1060 "platform"
return ((V)0);
}
#line 1060 "platform"
if (R.SEq(va_2245, ((V)"super")))
{
#line 1060 "platform"
return R.Mul(R.Get(fm_2244, KG.k_asc), ((V)(0.33D)));
}
#line 1060 "platform"
if (R.SEq(va_2245, ((V)"sub")))
{
#line 1060 "platform"
return R.Mul(R.Neg(R.Get(fm_2244, KG.k_desc)), ((V)(0.8D)));
}
#line 1060 "platform"
if (((((R.SEq(va_2245, ((V)"middle")) || R.SEq(va_2245, ((V)"top"))) || R.SEq(va_2245, ((V)"bottom"))) || R.SEq(va_2245, ((V)"text-top"))) || R.SEq(va_2245, ((V)"text-bottom"))))
{
#line 1060 "platform"
return ((V)0);
}
#line 1060 "platform"
return R.Call(__vshiftLen_237, V.Undef, va_2245, cs_2242);
return V.Undef;
}));
#line 1061 "platform"
__vshiftLen_237 = R.Ctor(R.Fn("__vshiftLen", 2, (V th3990, V va_2246, V cs_2247) => {
#line 1061 "platform"
if (((!R.T(va_2246) || R.SEq(va_2246, ((V)"baseline"))) || !R.T(R.CallM(((V)R.Re("^-?[\\d.]", "")), KG.k_test, va_2246))))
{
#line 1061 "platform"
return ((V)0);
}
#line 1061 "platform"
return R.Call(__px_195, V.Undef, va_2246, ((V)JsObject.New().P(KG.k_pct, R.Call(__lineHeight_199, V.Undef, cs_2247, R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, cs_2247)))).P(KG.k_fs, R.Get(cs_2247, KG.k___fs))));
return V.Undef;
}));
#line 1062 "platform"
__atomBaseline_238 = R.Ctor(R.Fn("__atomBaseline", 1, (V th3991, V it_2248) => {
V e_2249 = default;
V b_2250 = default;
V cs_2251 = default;
V lb_2252 = default;
#line 1062 "platform"
e_2249 = R.Get(it_2248, KG.k_el);
b_2250 = R.Get(it_2248, KG.k_box);
#line 1062 "platform"
cs_2251 = R.Get(e_2249, KG.k__cs);
#line 1063 "platform"
if (R.T(R.Call(__isReplaced_205, V.Undef, e_2249)))
{
#line 1063 "platform"
if ((R.SEq(R.Get(e_2249, KG.k__tag), ((V)"input")) || R.SEq(R.Get(e_2249, KG.k__tag), ((V)"select"))))
{
V fm_2253 = default;
#line 1063 "platform"
fm_2253 = R.Call(__fontMetrics_198, V.Undef, R.Call(__fontOf_196, V.Undef, cs_2251));
#line 1063 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Get(b_2250, KG.k_mt), R.Get(b_2250, KG.k_btw)), R.Get(b_2250, KG.k_pt)), R.Div(R.Sub(R.Sub(R.Sub(R.Sub(R.Sub(R.Get(b_2250, KG.k_bh), R.Get(b_2250, KG.k_btw)), R.Get(b_2250, KG.k_bbw)), R.Get(b_2250, KG.k_pt)), R.Get(b_2250, KG.k_pb)), R.Add(R.Get(fm_2253, KG.k_asc), R.Get(fm_2253, KG.k_desc))), ((V)2))), R.Get(fm_2253, KG.k_asc));
}
#line 1063 "platform"
return R.Sub(R.Get(it_2248, KG.k_h), R.Mul(R.Get(b_2250, KG.k_mb), ((V)0)));
}
#line 1064 "platform"
lb_2252 = R.Call(__lastBaseline_239, V.Undef, e_2249);
#line 1064 "platform"
if (((lb_2252).IsNullish || ((R.SNe(R.Get(cs_2251, KG.k_overflowY), ((V)"visible")) && !(R.Get(cs_2251, KG.k_overflowY)).IsUndef) && R.SEq(R.Get(cs_2251, KG.k_display), ((V)"inline-block")))))
{
#line 1064 "platform"
return R.Add(R.Get(b_2250, KG.k_mt), R.Get(b_2250, KG.k_bh));
}
#line 1064 "platform"
return R.Sub(lb_2252, R.Sub(R.Get(b_2250, KG.k_by), R.Get(b_2250, KG.k_mt)));
return V.Undef;
}));
#line 1065 "platform"
__lastBaseline_239 = R.Ctor(R.Fn("__lastBaseline", 1, (V th3992, V e_2254) => {
V b_2255 = default;
V last_2256 = default;
#line 1065 "platform"
b_2255 = R.Get(e_2254, KG.k__box);
#line 1065 "platform"
if (!R.T(b_2255))
{
#line 1065 "platform"
return V.Null;
}
#line 1065 "platform"
if ((R.SEq(R.Call(__inner_206, V.Undef, R.Get(e_2254, KG.k__cs)), ((V)"flex")) || R.SEq(R.Call(__inner_206, V.Undef, R.Get(e_2254, KG.k__cs)), ((V)"grid"))))
{
#line 1065 "platform"
{
foreach (V _it3993 in R.Iter(R.Get(e_2254, KG.k_children)))
{
V c_2257 = default;
c_2257 = _it3993;
{
#line 1065 "platform"
if (((R.T(R.Get(c_2257, KG.k__box)) && R.T(R.Get(c_2257, KG.k__cs))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2257, KG.k__cs)))))
{
V v_2258 = default;
#line 1065 "platform"
v_2258 = R.Call(__lastBaseline_239, V.Undef, c_2257);
#line 1065 "platform"
if (!(v_2258).IsNullish)
{
#line 1065 "platform"
return v_2258;
}
}
}
}
}
#line 1065 "platform"
return V.Null;
}
#line 1066 "platform"
if ((!(R.Get(b_2255, KG.k_lastBaseline)).IsNullish && !R.T(R.Get(b_2255, KG.k_anonLines))))
{
#line 1066 "platform"
return R.Get(b_2255, KG.k_lastBaseline);
}
#line 1066 "platform"
last_2256 = V.Null;
#line 1066 "platform"
if (!(R.Get(b_2255, KG.k_lastBaseline)).IsNullish)
{
#line 1066 "platform"
last_2256 = R.Get(b_2255, KG.k_lastBaseline);
}
#line 1066 "platform"
{
foreach (V _it3994 in R.Iter(R.Get(e_2254, KG.k_children)))
{
V c_2259 = default;
c_2259 = _it3994;
{
#line 1066 "platform"
if (((((R.T(R.Get(c_2259, KG.k__box)) && !R.T(R.Get(c_2259, KG.k__atomic))) && R.T(R.Get(c_2259, KG.k__cs))) && !R.T(R.Call(__isAbs_203, V.Undef, R.Get(c_2259, KG.k__cs)))) && R.T(R.Call(__isBlockLevel_202, V.Undef, R.Get(c_2259, KG.k__cs)))))
{
V v_2260 = default;
#line 1066 "platform"
v_2260 = R.Call(__lastBaseline_239, V.Undef, c_2259);
#line 1066 "platform"
if (!(v_2260).IsNullish)
{
#line 1066 "platform"
last_2256 = v_2260;
}
}
}
}
}
#line 1066 "platform"
return last_2256;
return V.Undef;
}));
#line 1068 "platform"
__flexItems_240 = R.Ctor(R.Fn("__flexItems", 1, (V th3995, V e_2261) => {
V out_2262 = default;
V anon_2263 = default;
V nodes_2264 = default;
V add_2265 = default;
#line 1068 "platform"
out_2262 = ((V)R.Arr());
#line 1068 "platform"
anon_2263 = V.Null;
#line 1068 "platform"
nodes_2264 = R.Get(e_2261, KG.k_childNodes);
#line 1069 "platform"
add_2265 = ((V)R.Fn("add", 1, (V _ath3996, V n_2266) => {
#line 1069 "platform"
if (!R.T(anon_2263))
{
#line 1069 "platform"
anon_2263 = ((V)JsObject.New().P(KG.k_anon, V.True).P(KG.k_nodes, ((V)R.Arr())));
#line 1069 "platform"
R.CallM(out_2262, KG.k_push, anon_2263);
}
#line 1069 "platform"
R.CallM(R.Get(anon_2263, KG.k_nodes), KG.k_push, n_2266);
return V.Undef;
}));
#line 1070 "platform"
if (((R.T(R.Get(e_2261, KG.k__pe)) && R.T(R.Get(R.Get(e_2261, KG.k__pe), KG.k_before))) && R.T(R.Get(R.Get(R.Get(e_2261, KG.k__pe), KG.k_before), KG.k_content))))
{
#line 1070 "platform"
R.CallM(out_2262, KG.k_push, ((V)JsObject.New().P(KG.k_anon, V.True).P(KG.k_nodes, ((V)R.Arr())).P(KG.k_pe, ((V)"before"))));
}
#line 1071 "platform"
{
foreach (V _it3997 in R.Iter(nodes_2264))
{
V n_2267 = default;
n_2267 = _it3997;
{
V c_2268 = default;
#line 1071 "platform"
if (R.SEq(R.Get(n_2267, KG.k_nodeType), ((V)3)))
{
#line 1071 "platform"
if (R.T(R.CallM(((V)R.Re("[^\\s]", "")), KG.k_test, R.Get(n_2267, KG.k__d))))
{
#line 1071 "platform"
R.Call(add_2265, V.Undef, n_2267);
}
else
{
#line 1071 "platform"
if (R.T(anon_2263))
{
#line 1071 "platform"
R.CallM(R.Get(anon_2263, KG.k_nodes), KG.k_push, n_2267);
}
}
#line 1071 "platform"
continue;
}
#line 1071 "platform"
if (R.SNe(R.Get(n_2267, KG.k_nodeType), ((V)1)))
{
#line 1071 "platform"
continue;
}
#line 1071 "platform"
c_2268 = R.Get(n_2267, KG.k__cs);
#line 1071 "platform"
if ((!R.T(c_2268) || R.SEq(R.Get(c_2268, KG.k_display), ((V)"none"))))
{
#line 1071 "platform"
R.Set(n_2267, KG.k__box, V.Null);
#line 1071 "platform"
continue;
}
#line 1071 "platform"
if (R.T(R.Call(__isAbs_203, V.Undef, c_2268)))
{
#line 1071 "platform"
R.CallM(out_2262, KG.k_push, ((V)JsObject.New().P(KG.k_abs, V.True).P(KG.k_el, n_2267)));
#line 1071 "platform"
continue;
}
#line 1071 "platform"
anon_2263 = V.Null;
#line 1071 "platform"
R.CallM(out_2262, KG.k_push, ((V)JsObject.New().P(KG.k_el, n_2267)));
}
}
}
#line 1072 "platform"
if (((R.T(R.Get(e_2261, KG.k__pe)) && R.T(R.Get(R.Get(e_2261, KG.k__pe), KG.k_after))) && R.T(R.Get(R.Get(R.Get(e_2261, KG.k__pe), KG.k_after), KG.k_content))))
{
#line 1072 "platform"
R.CallM(out_2262, KG.k_push, ((V)JsObject.New().P(KG.k_anon, V.True).P(KG.k_nodes, ((V)R.Arr())).P(KG.k_pe, ((V)"after"))));
}
#line 1073 "platform"
return out_2262;
return V.Undef;
}));
#line 1074 "platform"
__layoutFlex_241 = R.Ctor(R.Fn("__layoutFlex", 7, (V th3998, V[] args3998) => {
V _t3999 = default, _t4001 = default, _t4006 = default, _t4007 = default;
V e_2269 = default;
V cs_2270 = default;
V cx_2271 = default;
V cy_2272 = default;
V cw_2273 = default;
V chDef_2274 = default;
V box_2275 = default;
V dir_2276 = default;
V col_2277 = default;
V rev_2278 = default;
V wrap_2279 = default;
V rg_2280 = default;
V cg_2281 = default;
V mainGap_2282 = default;
V crossGap_2283 = default;
V raw_2284 = default;
V items_2285 = default;
V mainSize_2286 = default;
V crossSize_2287 = default;
V lines_2288 = default;
V avail_2289 = default;
V containerMain_2290 = default;
V containerCross_2291 = default;
V sumCross_2292 = default;
V cOff_2293 = default;
V cExtra_2294 = default;
V ac_2295 = default;
V freeC_2296 = default;
V cpos_2297 = default;
V maxMainEnd_2298 = default;
V maxCrossEnd_2299 = default;
e_2269 = R.Arg(args3998, 0);
cs_2270 = R.Arg(args3998, 1);
cx_2271 = R.Arg(args3998, 2);
cy_2272 = R.Arg(args3998, 3);
cw_2273 = R.Arg(args3998, 4);
chDef_2274 = R.Arg(args3998, 5);
box_2275 = R.Arg(args3998, 6);
#line 1075 "platform"
dir_2276 = (R.T(_t3999 = R.Get(cs_2270, KG.k243_flex_u2ddirecti)) ? _t3999 : ((V)"row"));
#line 1075 "platform"
col_2277 = R.CallM(dir_2276, KG.k_startsWith, ((V)"column"));
#line 1075 "platform"
rev_2278 = R.CallM(dir_2276, KG.k_endsWith, ((V)"reverse"));
#line 1075 "platform"
wrap_2279 = V.Bool(R.SNe(R.Get(cs_2270, KG.k244_flex_u2dwrap), ((V)"nowrap")));
#line 1076 "platform"
rg_2280 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2270, KG.k281_row_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2270, KG.k281_row_u2dgap)), ((V)JsObject.New().P(KG.k_pct, chDef_2274).P(KG.k_fs, R.Get(cs_2270, KG.k___fs))));
cg_2281 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2270, KG.k245_column_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2270, KG.k245_column_u2dgap)), ((V)JsObject.New().P(KG.k_pct, cw_2273).P(KG.k_fs, R.Get(cs_2270, KG.k___fs))));
#line 1077 "platform"
mainGap_2282 = (R.T(col_2277) ? rg_2280 : cg_2281);
crossGap_2283 = (R.T(col_2277) ? cg_2281 : rg_2280);
#line 1078 "platform"
raw_2284 = R.Call(__flexItems_240, V.Undef, e_2269);
#line 1078 "platform"
items_2285 = ((V)R.Arr());
#line 1079 "platform"
{
foreach (V _it4000 in R.Iter(raw_2284))
{
V it_2300 = default;
it_2300 = _it4000;
{
V c_2301 = default;
#line 1079 "platform"
if (R.T(R.Get(it_2300, KG.k_abs)))
{
#line 1079 "platform"
R.Call(__queueAbs_228, V.Undef, R.Get(it_2300, KG.k_el), cx_2271, cy_2272);
#line 1079 "platform"
continue;
}
#line 1079 "platform"
if (R.T(R.Get(it_2300, KG.k_anon)))
{
V fake_2302 = default;
#line 1079 "platform"
fake_2302 = R.Call(__anonItem_246, V.Undef, e_2269, cs_2270, it_2300);
#line 1079 "platform"
R.CallM(items_2285, KG.k_push, fake_2302);
#line 1079 "platform"
continue;
}
#line 1079 "platform"
c_2301 = R.Get(R.Get(it_2300, KG.k_el), KG.k__cs);
#line 1079 "platform"
R.CallM(items_2285, KG.k_push, ((V)JsObject.New().P(KG.k_el, R.Get(it_2300, KG.k_el)).P(KG.k_cs, c_2301).P(KG.k_order, (R.T(_t4001 = R.Pos(R.Get(c_2301, KG.k_order))) ? _t4001 : ((V)0)))));
}
}
}
#line 1080 "platform"
R.CallM(items_2285, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4002, V it_2303, V i_2304) => {
return R.Set(it_2303, KG.k_idx, i_2304);
})));
#line 1080 "platform"
R.CallM(items_2285, KG.k_sort, ((V)R.Fn("", 2, (V _ath4003, V a_2305, V b_2306) => {
V _t4004 = default;
return (R.T(_t4004 = R.Sub(R.Get(a_2305, KG.k_order), R.Get(b_2306, KG.k_order))) ? _t4004 : R.Sub(R.Get(a_2305, KG.k_idx), R.Get(b_2306, KG.k_idx)));
})));
#line 1081 "platform"
mainSize_2286 = (R.T(col_2277) ? chDef_2274 : cw_2273);
#line 1082 "platform"
crossSize_2287 = (R.T(col_2277) ? cw_2273 : chDef_2274);
#line 1083 "platform"
{
foreach (V _it4005 in R.Iter(items_2285))
{
V it_2307 = default;
it_2307 = _it4005;
{
V c_2308 = default;
V E_2309 = default;
V mm_2310 = default;
V cm_2311 = default;
V fb_2312 = default;
V base_2313 = default;
V pbm_2314 = default;
V minProp_2315 = default;
V mn_2316 = default;
V maxProp_2317 = default;
V mx_2318 = default;
#line 1083 "platform"
c_2308 = R.Get(it_2307, KG.k_cs);
#line 1083 "platform"
E_2309 = (R.T(R.Get(it_2307, KG.k_anon)) ? ((V)JsObject.New().P(KG.k_ml, ((V)0)).P(KG.k_mr, ((V)0)).P(KG.k_mt, ((V)0)).P(KG.k_mb, ((V)0)).P(KG.k_pl, ((V)0)).P(KG.k_pr, ((V)0)).P(KG.k_pt, ((V)0)).P(KG.k_pb, ((V)0)).P(KG.k_bl, ((V)0)).P(KG.k_br, ((V)0)).P(KG.k_bt, ((V)0)).P(KG.k_bb, ((V)0))) : R.Call(__edges_208, V.Undef, R.Get(it_2307, KG.k_el), c_2308, cw_2273));
#line 1083 "platform"
R.Set(it_2307, KG.k_E, E_2309);
#line 1084 "platform"
mm_2310 = (R.T(col_2277) ? ((V)R.Arr(R.Get(E_2309, KG.k_mt), R.Get(E_2309, KG.k_mb))) : ((V)R.Arr(R.Get(E_2309, KG.k_ml), R.Get(E_2309, KG.k_mr))));
#line 1084 "platform"
R.Set(it_2307, KG.k_mStart, R.GetI(mm_2310, ((V)0)));
#line 1084 "platform"
R.Set(it_2307, KG.k_mEnd, R.GetI(mm_2310, ((V)1)));
#line 1084 "platform"
cm_2311 = (R.T(col_2277) ? ((V)R.Arr(R.Get(E_2309, KG.k_ml), R.Get(E_2309, KG.k_mr))) : ((V)R.Arr(R.Get(E_2309, KG.k_mt), R.Get(E_2309, KG.k_mb))));
#line 1084 "platform"
R.Set(it_2307, KG.k_cStart, R.GetI(cm_2311, ((V)0)));
#line 1084 "platform"
R.Set(it_2307, KG.k_cEnd, R.GetI(cm_2311, ((V)1)));
#line 1085 "platform"
R.Set(it_2307, KG.k_grow, (R.T(_t4006 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(c_2308, KG.k288_flex_u2dgrow))) ? _t4006 : ((V)0)));
#line 1085 "platform"
R.Set(it_2307, KG.k_shrink, ((R.Get(c_2308, KG.k289_flex_u2dshrink)).IsUndef ? ((V)1) : R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(c_2308, KG.k289_flex_u2dshrink))));
#line 1085 "platform"
if (R.T(R.Call(GL.c_isNaN.Get(), V.Undef, R.Get(it_2307, KG.k_shrink))))
{
#line 1085 "platform"
R.Set(it_2307, KG.k_shrink, ((V)1));
}
#line 1086 "platform"
fb_2312 = R.Get(c_2308, KG.k290_flex_u2dbasis);
#line 1086 "platform"
base_2313 = V.Null;
#line 1087 "platform"
if (((R.T(fb_2312) && R.SNe(fb_2312, ((V)"auto"))) && R.SNe(fb_2312, ((V)"content"))))
{
#line 1087 "platform"
if (R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, fb_2312)))
{
#line 1087 "platform"
if (!(mainSize_2286).IsNullish)
{
#line 1087 "platform"
base_2313 = R.Call(__px_195, V.Undef, fb_2312, ((V)JsObject.New().P(KG.k_pct, mainSize_2286).P(KG.k_fs, R.Get(c_2308, KG.k___fs))));
}
}
else
{
#line 1087 "platform"
base_2313 = R.Call(__lenEval_182, V.Undef, fb_2312, ((V)JsObject.New().P(KG.k_pct, mainSize_2286).P(KG.k_fs, R.Get(c_2308, KG.k___fs))));
}
#line 1087 "platform"
if ((!(base_2313).IsNullish && R.SNe(R.Get(c_2308, KG.k192_box_u2dsizing), ((V)"border-box"))))
{
#line 1087 "platform"
base_2313 = R.Add(base_2313, (R.T(col_2277) ? R.Add(R.Add(R.Add(R.Get(E_2309, KG.k_pt), R.Get(E_2309, KG.k_pb)), R.Get(E_2309, KG.k_bt)), R.Get(E_2309, KG.k_bb)) : R.Add(R.Add(R.Add(R.Get(E_2309, KG.k_pl), R.Get(E_2309, KG.k_pr)), R.Get(E_2309, KG.k_bl)), R.Get(E_2309, KG.k_br))));
}
}
#line 1088 "platform"
if (((base_2313).IsNullish && !R.T(R.Get(it_2307, KG.k_anon))))
{
#line 1088 "platform"
base_2313 = (R.T(col_2277) ? R.Call(__specH_211, V.Undef, R.Get(it_2307, KG.k_el), c_2308, chDef_2274, E_2309) : R.Call(__specW_210, V.Undef, R.Get(it_2307, KG.k_el), c_2308, cw_2273, E_2309));
#line 1088 "platform"
if ((((base_2313).IsNullish && !R.T(col_2277)) && R.T(R.Call(__isReplaced_205, V.Undef, R.Get(it_2307, KG.k_el)))))
{
#line 1088 "platform"
base_2313 = R.Get(R.Call(__replacedSize_221, V.Undef, R.Get(it_2307, KG.k_el), c_2308, E_2309, cw_2273, chDef_2274), KG.k_w);
}
}
#line 1089 "platform"
if ((base_2313).IsNullish)
{
#line 1089 "platform"
if (R.T(col_2277))
{
V w_2319 = default;
#line 1089 "platform"
w_2319 = R.Call(__flexCrossSizeGuess_243, V.Undef, it_2307, crossSize_2287, cs_2270);
#line 1089 "platform"
R.Set(it_2307, KG.k_measW, w_2319);
#line 1089 "platform"
base_2313 = R.Call(__measureHeight_244, V.Undef, it_2307, w_2319, chDef_2274);
}
else
{
V ii_2320 = default;
#line 1089 "platform"
ii_2320 = (R.T(R.Get(it_2307, KG.k_anon)) ? R.Get(it_2307, KG.k_ii) : R.Call(__intrinsic_223, V.Undef, R.Get(it_2307, KG.k_el)));
#line 1089 "platform"
base_2313 = R.Get(ii_2320, KG.k_max);
}
}
#line 1090 "platform"
pbm_2314 = (R.T(R.Get(it_2307, KG.k_anon)) ? ((V)0) : (R.T(col_2277) ? R.Add(R.Add(R.Add(R.Get(E_2309, KG.k_pt), R.Get(E_2309, KG.k_pb)), R.Get(E_2309, KG.k_bt)), R.Get(E_2309, KG.k_bb)) : R.Add(R.Add(R.Add(R.Get(E_2309, KG.k_pl), R.Get(E_2309, KG.k_pr)), R.Get(E_2309, KG.k_bl)), R.Get(E_2309, KG.k_br))));
#line 1090 "platform"
base_2313 = R.CallM(GL.c_Math.Get(), KG.k_max, base_2313, pbm_2314);
#line 1091 "platform"
R.Set(it_2307, KG.k_base, base_2313);
#line 1093 "platform"
minProp_2315 = (R.T(col_2277) ? R.Get(c_2308, KG.k197_min_u2dheight) : R.Get(c_2308, KG.k195_min_u2dwidth));
#line 1093 "platform"
mn_2316 = V.Undef;
#line 1094 "platform"
if (R.T(R.Get(it_2307, KG.k_anon)))
{
#line 1094 "platform"
mn_2316 = (R.T(col_2277) ? ((V)0) : R.Get(R.Get(it_2307, KG.k_ii), KG.k_min));
}
else
{
#line 1095 "platform"
if ((R.SEq(minProp_2315, ((V)"auto")) || (minProp_2315).IsUndef))
{
#line 1095 "platform"
if ((R.SNe((R.T(col_2277) ? R.Get(c_2308, KG.k_overflowY) : R.Get(c_2308, KG.k_overflowX)), ((V)"visible")) && !((R.T(col_2277) ? R.Get(c_2308, KG.k_overflowY) : R.Get(c_2308, KG.k_overflowX))).IsUndef))
{
#line 1095 "platform"
mn_2316 = ((V)0);
}
else
{
#line 1095 "platform"
if (R.T(col_2277))
{
V sh_2321 = default;
#line 1095 "platform"
sh_2321 = R.Call(__specH_211, V.Undef, R.Get(it_2307, KG.k_el), c_2308, chDef_2274, E_2309);
#line 1095 "platform"
mn_2316 = (!(sh_2321).IsNullish ? R.CallM(GL.c_Math.Get(), KG.k_min, sh_2321, base_2313) : R.CallM(GL.c_Math.Get(), KG.k_min, base_2313, R.Call(__measureHeight_244, V.Undef, it_2307, R.Call(__flexCrossSizeGuess_243, V.Undef, it_2307, crossSize_2287, cs_2270), chDef_2274)));
}
else
{
V ii_2322 = default;
V sw_2323 = default;
#line 1095 "platform"
ii_2322 = R.Call(__intrinsic_223, V.Undef, R.Get(it_2307, KG.k_el));
#line 1095 "platform"
sw_2323 = R.Call(__specW_210, V.Undef, R.Get(it_2307, KG.k_el), c_2308, cw_2273, E_2309);
#line 1095 "platform"
mn_2316 = (!(sw_2323).IsNullish ? R.CallM(GL.c_Math.Get(), KG.k_min, sw_2323, R.Get(ii_2322, KG.k_min)) : R.Get(ii_2322, KG.k_min));
#line 1095 "platform"
if (R.T(R.Call(__isReplaced_205, V.Undef, R.Get(it_2307, KG.k_el))))
{
#line 1095 "platform"
mn_2316 = R.CallM(GL.c_Math.Get(), KG.k_min, mn_2316, base_2313);
}
}
}
}
else
{
#line 1096 "platform"
mn_2316 = (R.T(_t4007 = R.Call(__lenEval_182, V.Undef, minProp_2315, ((V)JsObject.New().P(KG.k_pct, (R.T(col_2277) ? chDef_2274 : cw_2273)).P(KG.k_fs, R.Get(c_2308, KG.k___fs))))) ? _t4007 : ((V)0));
#line 1096 "platform"
if (R.SNe(R.Get(c_2308, KG.k192_box_u2dsizing), ((V)"border-box")))
{
#line 1096 "platform"
mn_2316 = R.Add(mn_2316, (R.T(col_2277) ? R.Add(R.Add(R.Add(R.Get(E_2309, KG.k_pt), R.Get(E_2309, KG.k_pb)), R.Get(E_2309, KG.k_bt)), R.Get(E_2309, KG.k_bb)) : R.Add(R.Add(R.Add(R.Get(E_2309, KG.k_pl), R.Get(E_2309, KG.k_pr)), R.Get(E_2309, KG.k_bl)), R.Get(E_2309, KG.k_br))));
}
}
}
#line 1097 "platform"
maxProp_2317 = (R.T(col_2277) ? R.Get(c_2308, KG.k196_max_u2dheight) : R.Get(c_2308, KG.k194_max_u2dwidth));
#line 1097 "platform"
mx_2318 = ((V)double.PositiveInfinity);
#line 1097 "platform"
if ((((!R.T(R.Get(it_2307, KG.k_anon)) && R.T(maxProp_2317)) && R.SNe(maxProp_2317, ((V)"none"))) && !(R.T(R.CallM(((V)R.Re("%", "")), KG.k_test, maxProp_2317)) && ((R.T(col_2277) ? chDef_2274 : cw_2273)).IsNullish)))
{
V v_2324 = default;
#line 1097 "platform"
v_2324 = R.Call(__lenEval_182, V.Undef, maxProp_2317, ((V)JsObject.New().P(KG.k_pct, (R.T(col_2277) ? chDef_2274 : cw_2273)).P(KG.k_fs, R.Get(c_2308, KG.k___fs))));
#line 1097 "platform"
if (!(v_2324).IsNullish)
{
#line 1097 "platform"
mx_2318 = R.Add(v_2324, (R.SNe(R.Get(c_2308, KG.k192_box_u2dsizing), ((V)"border-box")) ? (R.T(col_2277) ? R.Add(R.Add(R.Add(R.Get(E_2309, KG.k_pt), R.Get(E_2309, KG.k_pb)), R.Get(E_2309, KG.k_bt)), R.Get(E_2309, KG.k_bb)) : R.Add(R.Add(R.Add(R.Get(E_2309, KG.k_pl), R.Get(E_2309, KG.k_pr)), R.Get(E_2309, KG.k_bl)), R.Get(E_2309, KG.k_br))) : ((V)0)));
}
}
#line 1098 "platform"
mn_2316 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2316, pbm_2314);
#line 1098 "platform"
R.Set(it_2307, KG.k_min, mn_2316);
#line 1098 "platform"
R.Set(it_2307, KG.k_max, R.CallM(GL.c_Math.Get(), KG.k_max, mn_2316, mx_2318));
#line 1098 "platform"
R.Set(it_2307, KG.k_hyp, R.CallM(GL.c_Math.Get(), KG.k_max, mn_2316, R.CallM(GL.c_Math.Get(), KG.k_min, mx_2318, base_2313)));
}
}
}
#line 1100 "platform"
lines_2288 = ((V)R.Arr());
#line 1100 "platform"
avail_2289 = (!(mainSize_2286).IsNullish ? mainSize_2286 : ((V)double.PositiveInfinity));
#line 1101 "platform"
if ((!R.T(wrap_2279) || !R.T(R.Call(GL.c_isFinite.Get(), V.Undef, avail_2289))))
{
#line 1101 "platform"
R.CallM(lines_2288, KG.k_push, R.CallM(items_2285, KG.k_slice));
}
else
{
V cur_2325 = default;
V used_2326 = default;
#line 1101 "platform"
cur_2325 = ((V)R.Arr());
used_2326 = ((V)0);
#line 1101 "platform"
{
foreach (V _it4008 in R.Iter(items_2285))
{
V it_2327 = default;
it_2327 = _it4008;
{
V ow_2328 = default;
#line 1101 "platform"
ow_2328 = R.Add(R.Add(R.Get(it_2327, KG.k_hyp), R.Call(__mnum_209, V.Undef, R.Get(it_2327, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2327, KG.k_mEnd)));
#line 1101 "platform"
if ((R.T(R.Get(cur_2325, KG.k_length)) && R.Gt(R.Add(R.Add(used_2326, mainGap_2282), ow_2328), R.Add(avail_2289, ((V)(0.01D))))))
{
#line 1101 "platform"
R.CallM(lines_2288, KG.k_push, cur_2325);
#line 1101 "platform"
cur_2325 = ((V)R.Arr());
#line 1101 "platform"
used_2326 = ((V)0);
}
#line 1101 "platform"
used_2326 = R.Add(used_2326, R.Add((R.T(R.Get(cur_2325, KG.k_length)) ? mainGap_2282 : ((V)0)), ow_2328));
#line 1101 "platform"
R.CallM(cur_2325, KG.k_push, it_2327);
}
}
}
#line 1101 "platform"
if (R.T(R.Get(cur_2325, KG.k_length)))
{
#line 1101 "platform"
R.CallM(lines_2288, KG.k_push, cur_2325);
}
}
#line 1103 "platform"
containerMain_2290 = mainSize_2286;
#line 1104 "platform"
if ((containerMain_2290).IsNullish)
{
V mx_2329 = default;
#line 1104 "platform"
mx_2329 = ((V)0);
#line 1104 "platform"
{
foreach (V _it4009 in R.Iter(lines_2288))
{
V L_2330 = default;
L_2330 = _it4009;
{
V s_2331 = default;
#line 1104 "platform"
s_2331 = ((V)0);
#line 1104 "platform"
R.CallM(L_2330, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4010, V it_2332, V i_2333) => {
#line 1104 "platform"
s_2331 = R.Add(s_2331, R.Add(R.Add(R.Add(R.Get(it_2332, KG.k_hyp), R.Call(__mnum_209, V.Undef, R.Get(it_2332, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2332, KG.k_mEnd))), (R.T(i_2333) ? mainGap_2282 : ((V)0))));
return V.Undef;
})));
#line 1104 "platform"
mx_2329 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2329, s_2331);
}
}
}
#line 1104 "platform"
containerMain_2290 = mx_2329;
}
#line 1105 "platform"
{
foreach (V _it4011 in R.Iter(lines_2288))
{
V L_2334 = default;
L_2334 = _it4011;
{
#line 1105 "platform"
R.Call(__resolveFlex_245, V.Undef, L_2334, containerMain_2290, mainGap_2282);
}
}
}
#line 1107 "platform"
{
foreach (V _it4012 in R.Iter(lines_2288))
{
V L_2335 = default;
L_2335 = _it4012;
{
V lc_2336 = default;
#line 1107 "platform"
lc_2336 = ((V)0);
#line 1107 "platform"
{
foreach (V _it4013 in R.Iter(L_2335))
{
V it_2337 = default;
it_2337 = _it4013;
{
V mainB_2338 = default;
V cross_2339 = default;
#line 1107 "platform"
mainB_2338 = R.Get(it_2337, KG.k_size);
#line 1107 "platform"
cross_2339 = V.Undef;
#line 1108 "platform"
if (R.T(col_2277))
{
V sw_2340 = default;
#line 1108 "platform"
sw_2340 = (R.T(R.Get(it_2337, KG.k_anon)) ? V.Null : R.Call(__specW_210, V.Undef, R.Get(it_2337, KG.k_el), R.Get(it_2337, KG.k_cs), cw_2273, R.Get(it_2337, KG.k_E)));
#line 1108 "platform"
if (!(sw_2340).IsNullish)
{
#line 1108 "platform"
cross_2339 = sw_2340;
}
else
{
#line 1108 "platform"
if ((((R.SEq(R.Call(__alignSelf_242, V.Undef, it_2337, cs_2270), ((V)"stretch")) && R.SNe(R.Get(it_2337, KG.k_cStart), ((V)"auto"))) && R.SNe(R.Get(it_2337, KG.k_cEnd), ((V)"auto"))) && !(crossSize_2287).IsNullish))
{
#line 1108 "platform"
cross_2339 = R.Sub(R.Sub(crossSize_2287, R.Call(__mnum_209, V.Undef, R.Get(it_2337, KG.k_cStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2337, KG.k_cEnd)));
}
else
{
V ii_2341 = default;
V av_2342 = default;
#line 1108 "platform"
ii_2341 = (R.T(R.Get(it_2337, KG.k_anon)) ? R.Get(it_2337, KG.k_ii) : R.Call(__intrinsic_223, V.Undef, R.Get(it_2337, KG.k_el)));
#line 1108 "platform"
av_2342 = R.Sub(R.Sub((!(crossSize_2287).IsNullish ? crossSize_2287 : cw_2273), R.Call(__mnum_209, V.Undef, R.Get(it_2337, KG.k_cStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2337, KG.k_cEnd)));
#line 1108 "platform"
cross_2339 = R.CallM(GL.c_Math.Get(), KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(ii_2341, KG.k_min), av_2342), R.Get(ii_2341, KG.k_max));
}
}
#line 1108 "platform"
if (!R.T(R.Get(it_2337, KG.k_anon)))
{
#line 1108 "platform"
cross_2339 = R.Call(__clampW_212, V.Undef, cross_2339, R.Get(it_2337, KG.k_cs), cw_2273, R.Get(it_2337, KG.k_E));
}
#line 1108 "platform"
R.Set(it_2337, KG.k_cross, cross_2339);
#line 1108 "platform"
R.Set(it_2337, KG.k_lay, R.CallN(__layoutItem_247, V.Undef, it_2337, cx_2271, cy_2272, cross_2339, mainB_2338, cw_2273, chDef_2274, V.True));
}
else
{
V sh_2343 = default;
V lay_2344 = default;
#line 1109 "platform"
sh_2343 = (R.T(R.Get(it_2337, KG.k_anon)) ? V.Null : R.Call(__specH_211, V.Undef, R.Get(it_2337, KG.k_el), R.Get(it_2337, KG.k_cs), chDef_2274, R.Get(it_2337, KG.k_E)));
#line 1109 "platform"
lay_2344 = R.CallN(__layoutItem_247, V.Undef, it_2337, cx_2271, cy_2272, mainB_2338, sh_2343, cw_2273, chDef_2274, V.False);
#line 1109 "platform"
R.Set(it_2337, KG.k_lay, lay_2344);
#line 1109 "platform"
R.Set(it_2337, KG.k_cross, R.Get(lay_2344, KG.k_bh));
}
#line 1110 "platform"
lc_2336 = R.CallM(GL.c_Math.Get(), KG.k_max, lc_2336, R.Add(R.Add(R.Get(it_2337, KG.k_cross), R.Call(__mnum_209, V.Undef, R.Get(it_2337, KG.k_cStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2337, KG.k_cEnd))));
}
}
}
#line 1111 "platform"
R.Set(L_2335, KG.k_cross, lc_2336);
}
}
}
#line 1112 "platform"
containerCross_2291 = crossSize_2287;
#line 1113 "platform"
if (((!R.T(wrap_2279) && R.SEq(R.Get(lines_2288, KG.k_length), ((V)1))) && !(containerCross_2291).IsNullish))
{
#line 1113 "platform"
R.Set(R.GetI(lines_2288, ((V)0)), KG.k_cross, containerCross_2291);
}
#line 1114 "platform"
sumCross_2292 = ((V)0);
#line 1114 "platform"
R.CallM(lines_2288, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4014, V L_2345, V i_2346) => {
#line 1114 "platform"
sumCross_2292 = R.Add(sumCross_2292, R.Add(R.Get(L_2345, KG.k_cross), (R.T(i_2346) ? crossGap_2283 : ((V)0))));
return V.Undef;
})));
#line 1115 "platform"
if ((containerCross_2291).IsNullish)
{
#line 1115 "platform"
containerCross_2291 = sumCross_2292;
}
#line 1117 "platform"
cOff_2293 = ((V)0);
cExtra_2294 = ((V)0);
#line 1117 "platform"
ac_2295 = R.Get(cs_2270, KG.k296_align_u2dconten);
#line 1117 "platform"
freeC_2296 = R.Sub(containerCross_2291, sumCross_2292);
#line 1118 "platform"
if ((R.T(wrap_2279) && R.T(R.Get(lines_2288, KG.k_length))))
{
#line 1118 "platform"
if (R.SEq(ac_2295, ((V)"center")))
{
#line 1118 "platform"
cOff_2293 = R.Div(freeC_2296, ((V)2));
}
else
{
#line 1118 "platform"
if ((R.SEq(ac_2295, ((V)"flex-end")) || R.SEq(ac_2295, ((V)"end"))))
{
#line 1118 "platform"
cOff_2293 = freeC_2296;
}
else
{
#line 1118 "platform"
if ((R.SEq(ac_2295, ((V)"space-between")) && R.Gt(R.Get(lines_2288, KG.k_length), ((V)1))))
{
#line 1118 "platform"
cExtra_2294 = R.Div(freeC_2296, R.Sub(R.Get(lines_2288, KG.k_length), ((V)1)));
}
else
{
#line 1118 "platform"
if (R.SEq(ac_2295, ((V)"space-around")))
{
#line 1118 "platform"
cExtra_2294 = R.Div(freeC_2296, R.Get(lines_2288, KG.k_length));
#line 1118 "platform"
cOff_2293 = R.Div(cExtra_2294, ((V)2));
}
else
{
#line 1118 "platform"
if (((R.SEq(ac_2295, ((V)"normal")) || R.SEq(ac_2295, ((V)"stretch"))) && R.Gt(freeC_2296, ((V)0))))
{
V add_2347 = default;
#line 1118 "platform"
add_2347 = R.Div(freeC_2296, R.Get(lines_2288, KG.k_length));
#line 1118 "platform"
{
foreach (V _it4015 in R.Iter(lines_2288))
{
V L_2348 = default;
L_2348 = _it4015;
{
#line 1118 "platform"
R.Set(L_2348, KG.k_cross, R.Add(R.Get(L_2348, KG.k_cross), add_2347));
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
if ((!R.T(wrap_2279) && R.SEq(R.Get(lines_2288, KG.k_length), ((V)1))))
{
#line 1119 "platform"
R.Set(R.GetI(lines_2288, ((V)0)), KG.k_cross, containerCross_2291);
}
}
#line 1121 "platform"
cpos_2297 = cOff_2293;
#line 1121 "platform"
maxMainEnd_2298 = ((V)0);
maxCrossEnd_2299 = ((V)0);
#line 1122 "platform"
{
foreach (V _it4016 in R.Iter(lines_2288))
{
V L_2349 = default;
L_2349 = _it4016;
{
V used_2350 = default;
V free_2351 = default;
V autoM_2352 = default;
V pos_2353 = default;
V between_2354 = default;
V jc_2355 = default;
V am_2356 = default;
V seq_2357 = default;
#line 1122 "platform"
used_2350 = ((V)0);
#line 1122 "platform"
R.CallM(L_2349, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4017, V it_2358, V i_2359) => {
#line 1122 "platform"
used_2350 = R.Add(used_2350, R.Add(R.Add(R.Add(R.Get(it_2358, KG.k_size), R.Call(__mnum_209, V.Undef, R.Get(it_2358, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2358, KG.k_mEnd))), (R.T(i_2359) ? mainGap_2282 : ((V)0))));
return V.Undef;
})));
#line 1122 "platform"
free_2351 = R.Sub(containerMain_2290, used_2350);
#line 1123 "platform"
autoM_2352 = ((V)0);
#line 1123 "platform"
{
foreach (V _it4018 in R.Iter(L_2349))
{
V it_2360 = default;
it_2360 = _it4018;
{
#line 1123 "platform"
if (R.SEq(R.Get(it_2360, KG.k_mStart), ((V)"auto")))
{
#line 1123 "platform"
R.PostInc(ref autoM_2352, 1);
}
#line 1123 "platform"
if (R.SEq(R.Get(it_2360, KG.k_mEnd), ((V)"auto")))
{
#line 1123 "platform"
R.PostInc(ref autoM_2352, 1);
}
}
}
}
#line 1124 "platform"
pos_2353 = ((V)0);
between_2354 = ((V)0);
#line 1124 "platform"
jc_2355 = R.Get(cs_2270, KG.k297_justify_u2dcont);
#line 1125 "platform"
if ((R.T(autoM_2352) && R.Gt(free_2351, ((V)0))))
{
}
else
{
#line 1125 "platform"
if (R.SEq(jc_2355, ((V)"center")))
{
#line 1125 "platform"
pos_2353 = R.Div(free_2351, ((V)2));
}
else
{
#line 1125 "platform"
if (((R.SEq(jc_2355, ((V)"flex-end")) || R.SEq(jc_2355, ((V)"end"))) || (R.SEq(jc_2355, ((V)"right")) && !R.T(col_2277))))
{
#line 1125 "platform"
pos_2353 = free_2351;
}
else
{
#line 1125 "platform"
if ((R.SEq(jc_2355, ((V)"space-between")) && R.Gt(R.Get(L_2349, KG.k_length), ((V)1))))
{
#line 1125 "platform"
between_2354 = R.Div(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), free_2351), R.Sub(R.Get(L_2349, KG.k_length), ((V)1)));
}
else
{
#line 1125 "platform"
if ((R.SEq(jc_2355, ((V)"space-between")) && R.Lt(free_2351, ((V)0))))
{
}
else
{
#line 1125 "platform"
if (R.SEq(jc_2355, ((V)"space-around")))
{
#line 1125 "platform"
between_2354 = R.Div(free_2351, R.Get(L_2349, KG.k_length));
#line 1125 "platform"
pos_2353 = R.Div(between_2354, ((V)2));
}
else
{
#line 1125 "platform"
if (R.SEq(jc_2355, ((V)"space-evenly")))
{
#line 1125 "platform"
between_2354 = R.Div(free_2351, R.Add(R.Get(L_2349, KG.k_length), ((V)1)));
#line 1125 "platform"
pos_2353 = between_2354;
}
}
}
}
}
}
}
#line 1126 "platform"
if ((R.Lt(free_2351, ((V)0)) && ((R.SEq(jc_2355, ((V)"space-between")) || R.SEq(jc_2355, ((V)"space-around"))) || R.SEq(jc_2355, ((V)"space-evenly")))))
{
#line 1126 "platform"
between_2354 = ((V)0);
pos_2353 = (R.SEq(jc_2355, ((V)"space-between")) ? ((V)0) : ((R.Lt(pos_2353, ((V)0)) && R.SNe(jc_2355, ((V)"center"))) ? ((V)0) : pos_2353));
}
#line 1127 "platform"
am_2356 = ((R.T(autoM_2352) && R.Gt(free_2351, ((V)0))) ? R.Div(free_2351, autoM_2352) : ((V)0));
#line 1128 "platform"
seq_2357 = (R.T(rev_2278) ? R.CallM(R.CallM(L_2349, KG.k_slice), KG.k_reverse) : L_2349);
#line 1129 "platform"
{
foreach (V _it4019 in R.Iter(seq_2357))
{
V it_2361 = default;
it_2361 = _it4019;
{
V ms_2362 = default;
V me_2363 = default;
V mainStart_2364 = default;
V as_2365 = default;
V cs0_2366 = default;
V ce0_2367 = default;
V cross_2368 = default;
V lineCross_2369 = default;
V cpos2_2370 = default;
V freeI_2371 = default;
V ix_2372 = default;
V iy_2373 = default;
#line 1129 "platform"
ms_2362 = (R.SEq(R.Get(it_2361, KG.k_mStart), ((V)"auto")) ? am_2356 : R.Call(__mnum_209, V.Undef, R.Get(it_2361, KG.k_mStart)));
me_2363 = (R.SEq(R.Get(it_2361, KG.k_mEnd), ((V)"auto")) ? am_2356 : R.Call(__mnum_209, V.Undef, R.Get(it_2361, KG.k_mEnd)));
#line 1130 "platform"
mainStart_2364 = R.Add(pos_2353, ms_2362);
#line 1130 "platform"
pos_2353 = R.Add(pos_2353, R.Add(R.Add(R.Add(R.Add(ms_2362, R.Get(it_2361, KG.k_size)), me_2363), mainGap_2282), between_2354));
#line 1131 "platform"
as_2365 = R.Call(__alignSelf_242, V.Undef, it_2361, cs_2270);
#line 1131 "platform"
cs0_2366 = (R.SEq(R.Get(it_2361, KG.k_cStart), ((V)"auto")) ? ((V)0) : R.Call(__mnum_209, V.Undef, R.Get(it_2361, KG.k_cStart)));
ce0_2367 = (R.SEq(R.Get(it_2361, KG.k_cEnd), ((V)"auto")) ? ((V)0) : R.Call(__mnum_209, V.Undef, R.Get(it_2361, KG.k_cEnd)));
#line 1132 "platform"
cross_2368 = R.Get(it_2361, KG.k_cross);
#line 1132 "platform"
lineCross_2369 = R.Get(L_2349, KG.k_cross);
#line 1133 "platform"
if (((R.SEq(as_2365, ((V)"stretch")) && R.SNe(R.Get(it_2361, KG.k_cStart), ((V)"auto"))) && R.SNe(R.Get(it_2361, KG.k_cEnd), ((V)"auto"))))
{
V hasSpec_2374 = default;
#line 1133 "platform"
hasSpec_2374 = (R.T(R.Get(it_2361, KG.k_anon)) ? V.False : V.Bool(!((R.T(col_2277) ? R.Call(__specW_210, V.Undef, R.Get(it_2361, KG.k_el), R.Get(it_2361, KG.k_cs), cw_2273, R.Get(it_2361, KG.k_E)) : R.Call(__specH_211, V.Undef, R.Get(it_2361, KG.k_el), R.Get(it_2361, KG.k_cs), chDef_2274, R.Get(it_2361, KG.k_E)))).IsNullish));
#line 1133 "platform"
if (!R.T(hasSpec_2374))
{
V nc_2375 = default;
#line 1133 "platform"
nc_2375 = R.Sub(R.Sub(lineCross_2369, cs0_2366), ce0_2367);
#line 1133 "platform"
if (!R.T(R.Get(it_2361, KG.k_anon)))
{
#line 1133 "platform"
nc_2375 = (R.T(col_2277) ? R.Call(__clampW_212, V.Undef, nc_2375, R.Get(it_2361, KG.k_cs), cw_2273, R.Get(it_2361, KG.k_E)) : R.Call(__clampH_213, V.Undef, nc_2375, R.Get(it_2361, KG.k_cs), chDef_2274, R.Get(it_2361, KG.k_E)));
}
#line 1133 "platform"
if ((R.Gt(R.CallM(GL.c_Math.Get(), KG.k_abs, R.Sub(nc_2375, cross_2368)), ((V)(0.01D))) || !R.T(col_2277)))
{
#line 1133 "platform"
cross_2368 = nc_2375;
#line 1133 "platform"
R.Set(it_2361, KG.k_lay, R.CallN(__layoutItem_247, V.Undef, it_2361, cx_2271, cy_2272, (R.T(col_2277) ? cross_2368 : R.Get(it_2361, KG.k_size)), (R.T(col_2277) ? R.Get(it_2361, KG.k_size) : cross_2368), cw_2273, chDef_2274, col_2277, V.True));
}
}
}
#line 1134 "platform"
cpos2_2370 = V.Undef;
#line 1134 "platform"
freeI_2371 = R.Sub(R.Sub(R.Sub(lineCross_2369, cross_2368), cs0_2366), ce0_2367);
#line 1135 "platform"
if ((R.SEq(R.Get(it_2361, KG.k_cStart), ((V)"auto")) && R.SEq(R.Get(it_2361, KG.k_cEnd), ((V)"auto"))))
{
#line 1135 "platform"
cpos2_2370 = R.Add(cs0_2366, R.Div(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), freeI_2371), ((V)2)));
}
else
{
#line 1135 "platform"
if (R.SEq(R.Get(it_2361, KG.k_cStart), ((V)"auto")))
{
#line 1135 "platform"
cpos2_2370 = R.Add(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), freeI_2371), cs0_2366);
}
else
{
#line 1135 "platform"
if (R.SEq(R.Get(it_2361, KG.k_cEnd), ((V)"auto")))
{
#line 1135 "platform"
cpos2_2370 = cs0_2366;
}
else
{
#line 1136 "platform"
if (R.SEq(as_2365, ((V)"center")))
{
#line 1136 "platform"
cpos2_2370 = R.Add(cs0_2366, R.Div(freeI_2371, ((V)2)));
}
else
{
#line 1136 "platform"
if (((R.SEq(as_2365, ((V)"flex-end")) || R.SEq(as_2365, ((V)"end"))) || R.SEq(as_2365, ((V)"self-end"))))
{
#line 1136 "platform"
cpos2_2370 = R.Add(cs0_2366, freeI_2371);
}
else
{
#line 1136 "platform"
cpos2_2370 = cs0_2366;
}
}
}
}
}
#line 1137 "platform"
ix_2372 = (R.T(col_2277) ? R.Add(R.Add(cx_2271, cpos_2297), cpos2_2370) : R.Add(cx_2271, mainStart_2364));
iy_2373 = (R.T(col_2277) ? R.Add(cy_2272, mainStart_2364) : R.Add(R.Add(cy_2272, cpos_2297), cpos2_2370));
#line 1138 "platform"
R.Call(__placeItem_248, V.Undef, it_2361, ix_2372, iy_2373);
#line 1139 "platform"
maxMainEnd_2298 = R.CallM(GL.c_Math.Get(), KG.k_max, maxMainEnd_2298, R.Add(R.Add(mainStart_2364, R.Get(it_2361, KG.k_size)), me_2363));
#line 1139 "platform"
maxCrossEnd_2299 = R.CallM(GL.c_Math.Get(), KG.k_max, maxCrossEnd_2299, R.Add(R.Add(R.Add(cpos_2297, cpos2_2370), cross_2368), ce0_2367));
}
}
}
#line 1140 "platform"
if (R.T(rev_2278))
{
#line 1140 "platform"
{
foreach (V _it4020 in R.Iter(L_2349))
{
V it_2376 = default;
it_2376 = _it4020;
{
V b_2377 = default;
#line 1140 "platform"
b_2377 = R.Get(it_2376, KG.k_lay);
#line 1140 "platform"
if (!R.T(b_2377))
{
#line 1140 "platform"
continue;
}
#line 1140 "platform"
if (R.T(col_2277))
{
V ny_2378 = default;
#line 1140 "platform"
ny_2378 = R.Sub(R.Sub(R.Add(cy_2272, containerMain_2290), R.Sub(R.Get(b_2377, KG.k_by), cy_2272)), R.Get(b_2377, KG.k_bh));
#line 1140 "platform"
R.Call(__placeItemAbs_249, V.Undef, it_2376, R.Get(b_2377, KG.k_bx), ny_2378);
}
else
{
V nx_2379 = default;
#line 1140 "platform"
nx_2379 = R.Sub(R.Sub(R.Add(cx_2271, containerMain_2290), R.Sub(R.Get(b_2377, KG.k_bx), cx_2271)), R.Get(b_2377, KG.k_bw));
#line 1140 "platform"
R.Call(__placeItemAbs_249, V.Undef, it_2376, nx_2379, R.Get(b_2377, KG.k_by));
}
}
}
}
}
#line 1141 "platform"
cpos_2297 = R.Add(cpos_2297, R.Add(R.Add(R.Get(L_2349, KG.k_cross), crossGap_2283), cExtra_2294));
}
}
}
#line 1142 "platform"
R.Set(box_2275, KG.k_contentRight, (R.T(col_2277) ? R.Add(cx_2271, R.CallM(GL.c_Math.Get(), KG.k_max, cw_2273, maxCrossEnd_2299)) : R.Add(cx_2271, R.CallM(GL.c_Math.Get(), KG.k_max, cw_2273, maxMainEnd_2298))));
#line 1142 "platform"
R.Set(box_2275, KG.k_contentBottom, (R.T(col_2277) ? R.Add(cy_2272, R.CallM(GL.c_Math.Get(), KG.k_max, maxMainEnd_2298, ((V)0))) : R.Add(cy_2272, R.CallM(GL.c_Math.Get(), KG.k_max, maxCrossEnd_2299, ((V)0)))));
#line 1144 "platform"
return (R.T(col_2277) ? (!(mainSize_2286).IsNullish ? mainSize_2286 : containerMain_2290) : containerCross_2291);
return V.Undef;
}));
#line 1145 "platform"
__alignSelf_242 = R.Ctor(R.Fn("__alignSelf", 2, (V th4021, V it_2380, V cs_2381) => {
V a_2382 = default;
#line 1145 "platform"
a_2382 = (R.T(R.Get(it_2380, KG.k_anon)) ? ((V)"auto") : R.Get(R.Get(it_2380, KG.k_cs), KG.k299_align_u2dself));
#line 1145 "platform"
if ((!R.T(a_2382) || R.SEq(a_2382, ((V)"auto"))))
{
#line 1145 "platform"
a_2382 = R.Get(cs_2381, KG.k300_align_u2ditems);
}
#line 1145 "platform"
if ((!R.T(a_2382) || R.SEq(a_2382, ((V)"normal"))))
{
#line 1145 "platform"
a_2382 = ((V)"stretch");
}
#line 1145 "platform"
if (((R.SEq(a_2382, ((V)"baseline")) || R.SEq(a_2382, ((V)"first baseline"))) || R.SEq(a_2382, ((V)"last baseline"))))
{
#line 1145 "platform"
a_2382 = ((V)"flex-start");
}
#line 1145 "platform"
if ((R.SEq(a_2382, ((V)"start")) || R.SEq(a_2382, ((V)"self-start"))))
{
#line 1145 "platform"
a_2382 = ((V)"flex-start");
}
#line 1145 "platform"
return a_2382;
return V.Undef;
}));
#line 1146 "platform"
__flexCrossSizeGuess_243 = R.Ctor(R.Fn("__flexCrossSizeGuess", 3, (V th4022, V it_2383, V crossSize_2384, V cs_2385) => {
V sw_2386 = default;
V st_2387 = default;
V ii_2388 = default;
V av_2389 = default;
#line 1146 "platform"
if (R.T(R.Get(it_2383, KG.k_anon)))
{
#line 1146 "platform"
return (!(crossSize_2384).IsNullish ? crossSize_2384 : R.CallM(GL.c_Math.Get(), KG.k_min, R.Get(R.Get(it_2383, KG.k_ii), KG.k_max), GL.c_innerWidth.Get()));
}
#line 1146 "platform"
sw_2386 = R.Call(__specW_210, V.Undef, R.Get(it_2383, KG.k_el), R.Get(it_2383, KG.k_cs), crossSize_2384, R.Get(it_2383, KG.k_E));
#line 1146 "platform"
if (!(sw_2386).IsNullish)
{
#line 1146 "platform"
return sw_2386;
}
#line 1146 "platform"
st_2387 = V.Bool(R.SEq(R.Call(__alignSelf_242, V.Undef, it_2383, cs_2385), ((V)"stretch")));
#line 1146 "platform"
if ((R.T(st_2387) && !(crossSize_2384).IsNullish))
{
#line 1146 "platform"
return R.Sub(R.Sub(crossSize_2384, R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2383, KG.k_E), KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2383, KG.k_E), KG.k_mr)));
}
#line 1146 "platform"
ii_2388 = R.Call(__intrinsic_223, V.Undef, R.Get(it_2383, KG.k_el));
#line 1146 "platform"
av_2389 = R.Sub(R.Sub((!(crossSize_2384).IsNullish ? crossSize_2384 : GL.c_innerWidth.Get()), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2383, KG.k_E), KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2383, KG.k_E), KG.k_mr)));
#line 1146 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(ii_2388, KG.k_min), av_2389), R.Get(ii_2388, KG.k_max));
return V.Undef;
}));
#line 1147 "platform"
__measureHeight_244 = R.Ctor(R.Fn("__measureHeight", 3, (V th4023, V it_2390, V w_2391, V chDef_2392) => {
#line 1147 "platform"
R.PostInc(ref __measuring_191, 1);
#line 1147 "platform"
try
{
V b_2393 = default;
#line 1147 "platform"
if (R.T(R.Get(it_2390, KG.k_anon)))
{
V tmp_2394 = default;
V h_2395 = default;
#line 1147 "platform"
tmp_2394 = ((V)JsObject.New().P(KG.k_lines, V.Null));
#line 1147 "platform"
h_2395 = R.CallN(__layoutInline_232, V.Undef, R.Get(it_2390, KG.k_owner), R.Get(R.Get(it_2390, KG.k_owner), KG.k__cs), R.Get(it_2390, KG.k_nodes), ((V)0), ((V)0), w_2391, tmp_2394, R.Get(it_2390, KG.k_pe));
#line 1147 "platform"
return h_2395;
}
#line 1147 "platform"
b_2393 = R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(it_2390, KG.k_el), ((V)0), ((V)0), w_2391, V.Null, ((V)JsObject.New().P(KG.k_forceW, w_2391).P(KG.k_E, R.Get(it_2390, KG.k_E)).P(KG.k_noAutoMargin, V.True)));
#line 1147 "platform"
return R.Get(b_2393, KG.k_bh);
}
finally
{
#line 1147 "platform"
R.PostInc(ref __measuring_191, -1);
}
return V.Undef;
}));
#line 1148 "platform"
__resolveFlex_245 = R.Ctor(R.Fn("__resolveFlex", 3, (V th4024, V L_2396, V containerMain_2397, V gap_2398) => {
V _t4027 = default, _t4028 = default;
V used_2399 = default;
V growing_2400 = default;
#line 1148 "platform"
used_2399 = ((V)0);
#line 1148 "platform"
R.CallM(L_2396, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4025, V it_2401, V i_2402) => {
#line 1148 "platform"
used_2399 = R.Add(used_2399, R.Add(R.Add(R.Add(R.Get(it_2401, KG.k_hyp), R.Call(__mnum_209, V.Undef, R.Get(it_2401, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2401, KG.k_mEnd))), (R.T(i_2402) ? gap_2398 : ((V)0))));
return V.Undef;
})));
#line 1148 "platform"
growing_2400 = V.Bool(R.Lt(used_2399, containerMain_2397));
#line 1149 "platform"
{
foreach (V _it4026 in R.Iter(L_2396))
{
V it_2403 = default;
it_2403 = _it4026;
{
#line 1149 "platform"
R.Set(it_2403, KG.k_size, R.Get(it_2403, KG.k_hyp));
#line 1149 "platform"
R.Set(it_2403, KG.k_frozen, (R.T(growing_2400) ? (R.T(_t4027 = V.Bool(R.SEq(R.Get(it_2403, KG.k_grow), ((V)0)))) ? _t4027 : (R.T(_t4028 = V.Bool(R.Gt(R.Get(it_2403, KG.k_base), R.Get(it_2403, KG.k_hyp)))) ? V.False : _t4028)) : V.Bool(R.SEq(R.Get(it_2403, KG.k_shrink), ((V)0)))));
#line 1149 "platform"
if ((R.T(growing_2400) && R.SEq(R.Get(it_2403, KG.k_grow), ((V)0))))
{
#line 1149 "platform"
R.Set(it_2403, KG.k_frozen, V.True);
}
#line 1149 "platform"
if ((!R.T(growing_2400) && R.SEq(R.Get(it_2403, KG.k_shrink), ((V)0))))
{
#line 1149 "platform"
R.Set(it_2403, KG.k_frozen, V.True);
}
#line 1149 "platform"
if ((R.T(growing_2400) && R.Gt(R.Get(it_2403, KG.k_base), R.Get(it_2403, KG.k_hyp))))
{
#line 1149 "platform"
R.Set(it_2403, KG.k_frozen, V.True);
}
#line 1149 "platform"
if ((!R.T(growing_2400) && R.Lt(R.Get(it_2403, KG.k_base), R.Get(it_2403, KG.k_hyp))))
{
#line 1149 "platform"
R.Set(it_2403, KG.k_frozen, V.True);
}
#line 1149 "platform"
if (R.T(R.Get(it_2403, KG.k_frozen)))
{
#line 1149 "platform"
R.Set(it_2403, KG.k_size, R.Get(it_2403, KG.k_hyp));
}
}
}
}
#line 1150 "platform"
{
V iter_2404 = default;
iter_2404 = ((V)0);
for (; R.Lt(iter_2404, ((V)10)); R.PostInc(ref iter_2404, 1))
{
V unf_2405 = default;
V free_2406 = default;
V sumF_2407 = default;
V totalV_2408 = default;
#line 1150 "platform"
unf_2405 = R.CallM(L_2396, KG.k_filter, ((V)R.Fn("", 1, (V _ath4029, V it_2409) => {
return V.Bool(!R.T(R.Get(it_2409, KG.k_frozen)));
})));
#line 1150 "platform"
if (!R.T(R.Get(unf_2405, KG.k_length)))
{
#line 1150 "platform"
break;
}
#line 1150 "platform"
free_2406 = containerMain_2397;
#line 1150 "platform"
R.CallM(L_2396, KG.k_forEach, ((V)R.Fn("", 2, (V _ath4030, V it_2410, V i_2411) => {
#line 1150 "platform"
free_2406 = R.Sub(free_2406, R.Add(R.Add(R.Add((R.T(R.Get(it_2410, KG.k_frozen)) ? R.Get(it_2410, KG.k_size) : R.Get(it_2410, KG.k_base)), R.Call(__mnum_209, V.Undef, R.Get(it_2410, KG.k_mStart))), R.Call(__mnum_209, V.Undef, R.Get(it_2410, KG.k_mEnd))), (R.T(i_2411) ? gap_2398 : ((V)0))));
return V.Undef;
})));
#line 1151 "platform"
sumF_2407 = ((V)0);
#line 1151 "platform"
{
foreach (V _it4031 in R.Iter(unf_2405))
{
V it_2412 = default;
it_2412 = _it4031;
{
#line 1151 "platform"
sumF_2407 = R.Add(sumF_2407, (R.T(growing_2400) ? R.Get(it_2412, KG.k_grow) : R.Mul(R.Get(it_2412, KG.k_shrink), R.Get(it_2412, KG.k_base))));
}
}
}
#line 1151 "platform"
if (R.T(growing_2400))
{
V sg_2413 = default;
#line 1151 "platform"
sg_2413 = ((V)0);
#line 1151 "platform"
{
foreach (V _it4032 in R.Iter(unf_2405))
{
V it_2414 = default;
it_2414 = _it4032;
{
#line 1151 "platform"
sg_2413 = R.Add(sg_2413, R.Get(it_2414, KG.k_grow));
}
}
}
#line 1151 "platform"
if (R.Lt(sg_2413, ((V)1)))
{
#line 1151 "platform"
free_2406 = R.Mul(free_2406, sg_2413);
}
}
#line 1152 "platform"
totalV_2408 = ((V)0);
#line 1152 "platform"
{
foreach (V _it4033 in R.Iter(unf_2405))
{
V it_2415 = default;
it_2415 = _it4033;
{
V t_2416 = default;
V c_2417 = default;
#line 1152 "platform"
t_2416 = V.Undef;
#line 1152 "platform"
if (R.T(growing_2400))
{
#line 1152 "platform"
t_2416 = R.Add(R.Get(it_2415, KG.k_base), (R.T(sumF_2407) ? R.Div(R.Mul(free_2406, R.Get(it_2415, KG.k_grow)), sumF_2407) : ((V)0)));
}
else
{
#line 1152 "platform"
t_2416 = R.Add(R.Get(it_2415, KG.k_base), (R.T(sumF_2407) ? R.Div(R.Mul(R.Mul(free_2406, R.Get(it_2415, KG.k_shrink)), R.Get(it_2415, KG.k_base)), sumF_2407) : ((V)0)));
}
#line 1152 "platform"
c_2417 = R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(it_2415, KG.k_min), R.CallM(GL.c_Math.Get(), KG.k_min, R.Get(it_2415, KG.k_max), t_2416));
#line 1152 "platform"
R.Set(it_2415, KG.k_tsize, c_2417);
#line 1152 "platform"
totalV_2408 = R.Add(totalV_2408, R.Sub(c_2417, t_2416));
}
}
}
#line 1153 "platform"
if (R.Lt(R.CallM(GL.c_Math.Get(), KG.k_abs, totalV_2408), ((V)(0.01D))))
{
#line 1153 "platform"
{
foreach (V _it4034 in R.Iter(unf_2405))
{
V it_2418 = default;
it_2418 = _it4034;
{
#line 1153 "platform"
R.Set(it_2418, KG.k_size, R.Get(it_2418, KG.k_tsize));
#line 1153 "platform"
R.Set(it_2418, KG.k_frozen, V.True);
}
}
}
#line 1153 "platform"
break;
}
#line 1154 "platform"
{
foreach (V _it4035 in R.Iter(unf_2405))
{
V it_2419 = default;
it_2419 = _it4035;
{
#line 1154 "platform"
if (((R.Gt(totalV_2408, ((V)0)) && R.Gt(R.Get(it_2419, KG.k_tsize), R.Sub((R.T(growing_2400) ? R.Add(R.Get(it_2419, KG.k_base), (R.T(sumF_2407) ? R.Div(R.Mul(free_2406, R.Get(it_2419, KG.k_grow)), sumF_2407) : ((V)0))) : R.Add(R.Get(it_2419, KG.k_base), (R.T(sumF_2407) ? R.Div(R.Mul(R.Mul(free_2406, R.Get(it_2419, KG.k_shrink)), R.Get(it_2419, KG.k_base)), sumF_2407) : ((V)0)))), ((V)(0.001D))))) && R.SEq(R.Get(it_2419, KG.k_tsize), R.Get(it_2419, KG.k_min))))
{
#line 1154 "platform"
R.Set(it_2419, KG.k_size, R.Get(it_2419, KG.k_tsize));
#line 1154 "platform"
R.Set(it_2419, KG.k_frozen, V.True);
}
else
{
#line 1154 "platform"
if ((R.Lt(totalV_2408, ((V)0)) && R.SEq(R.Get(it_2419, KG.k_tsize), R.Get(it_2419, KG.k_max))))
{
#line 1154 "platform"
R.Set(it_2419, KG.k_size, R.Get(it_2419, KG.k_tsize));
#line 1154 "platform"
R.Set(it_2419, KG.k_frozen, V.True);
}
}
}
}
}
#line 1155 "platform"
if (R.T(R.CallM(L_2396, KG.k_every, ((V)R.Fn("", 1, (V _ath4036, V it_2420) => {
return R.Get(it_2420, KG.k_frozen);
})))))
{
#line 1155 "platform"
break;
}
#line 1156 "platform"
if (R.SEq(iter_2404, ((V)9)))
{
#line 1156 "platform"
{
foreach (V _it4037 in R.Iter(unf_2405))
{
V it_2421 = default;
it_2421 = _it4037;
{
#line 1156 "platform"
R.Set(it_2421, KG.k_size, R.Get(it_2421, KG.k_tsize));
#line 1156 "platform"
R.Set(it_2421, KG.k_frozen, V.True);
}
}
}
}
}
}
#line 1157 "platform"
{
foreach (V _it4038 in R.Iter(L_2396))
{
V it_2422 = default;
it_2422 = _it4038;
{
#line 1157 "platform"
if (((R.Get(it_2422, KG.k_size)).IsNullish || R.T(R.Call(GL.c_isNaN.Get(), V.Undef, R.Get(it_2422, KG.k_size)))))
{
#line 1157 "platform"
R.Set(it_2422, KG.k_size, R.Get(it_2422, KG.k_hyp));
}
}
}
}
return V.Undef;
}));
#line 1158 "platform"
__anonItem_246 = R.Ctor(R.Fn("__anonItem", 3, (V th4039, V e_2423, V cs_2424, V it_2425) => {
V nodes_2426 = default;
V pe_2427 = default;
V ii_2428 = default;
#line 1158 "platform"
nodes_2426 = (R.T(R.Get(it_2425, KG.k_pe)) ? ((V)R.Arr()) : R.Get(it_2425, KG.k_nodes));
#line 1158 "platform"
pe_2427 = (R.T(R.Get(it_2425, KG.k_pe)) ? ((V)JsObject.New().PD(R.Get(it_2425, KG.k_pe), R.GetI(R.Get(e_2423, KG.k__pe), R.Get(it_2425, KG.k_pe)))) : V.Null);
#line 1158 "platform"
ii_2428 = R.Call(__inlineIntrinsic_226, V.Undef, nodes_2426, cs_2424, e_2423, pe_2427);
#line 1158 "platform"
return ((V)JsObject.New().P(KG.k_anon, V.True).P(KG.k_owner, e_2423).P(KG.k_nodes, nodes_2426).P(KG.k_pe, pe_2427).P(KG.k_cs, cs_2424).P(KG.k_ii, ii_2428).P(KG.k_order, ((V)0)));
return V.Undef;
}));
#line 1159 "platform"
__layoutItem_247 = R.Ctor(R.Fn("__layoutItem", 9, (V th4040, V[] args4040) => {
V it_2429 = default;
V cx_2430 = default;
V cy_2431 = default;
V w_2432 = default;
V h_2433 = default;
V cbW_2434 = default;
V cbH_2435 = default;
V col_2436 = default;
V final_2437 = default;
it_2429 = R.Arg(args4040, 0);
cx_2430 = R.Arg(args4040, 1);
cy_2431 = R.Arg(args4040, 2);
w_2432 = R.Arg(args4040, 3);
h_2433 = R.Arg(args4040, 4);
cbW_2434 = R.Arg(args4040, 5);
cbH_2435 = R.Arg(args4040, 6);
col_2436 = R.Arg(args4040, 7);
final_2437 = R.Arg(args4040, 8);
#line 1159 "platform"
if (R.T(R.Get(it_2429, KG.k_anon)))
{
V tmp_2438 = default;
V hh_2439 = default;
#line 1159 "platform"
tmp_2438 = ((V)JsObject.New().P(KG.k_lines, V.Null).P(KG.k_baseline, V.Null));
#line 1159 "platform"
hh_2439 = R.CallN(__layoutInline_232, V.Undef, R.Get(it_2429, KG.k_owner), R.Get(R.Get(it_2429, KG.k_owner), KG.k__cs), R.Get(it_2429, KG.k_nodes), ((V)0), ((V)0), w_2432, tmp_2438, R.Get(it_2429, KG.k_pe));
#line 1159 "platform"
R.Set(it_2429, KG.k_anonBox, tmp_2438);
#line 1159 "platform"
return ((V)JsObject.New().P(KG.k_bx, ((V)0)).P(KG.k_by, ((V)0)).P(KG.k_bw, w_2432).P(KG.k_bh, (!(h_2433).IsNullish ? h_2433 : hh_2439)).P(KG.k_anon, tmp_2438));
}
#line 1160 "platform"
if (R.T(col_2436))
{
#line 1160 "platform"
return R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(it_2429, KG.k_el), ((V)0), ((V)0), R.Add(R.Add(w_2432, R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2429, KG.k_E), KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2429, KG.k_E), KG.k_mr))), cbH_2435, ((V)JsObject.New().P(KG.k_forceW, w_2432).P(KG.k_forceH, h_2433).P(KG.k_E, R.Get(it_2429, KG.k_E)).P(KG.k_noAutoMargin, V.True).P(KG.k_cbHdef, cbH_2435)));
}
#line 1161 "platform"
return R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(it_2429, KG.k_el), ((V)0), ((V)0), R.Add(R.Add(w_2432, R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2429, KG.k_E), KG.k_ml))), R.Call(__mnum_209, V.Undef, R.Get(R.Get(it_2429, KG.k_E), KG.k_mr))), cbH_2435, ((V)JsObject.New().P(KG.k_forceW, w_2432).P(KG.k_forceH, (!(h_2433).IsNullish ? h_2433 : V.Null)).P(KG.k_E, R.Get(it_2429, KG.k_E)).P(KG.k_noAutoMargin, V.True)));
return V.Undef;
}));
#line 1162 "platform"
__placeItem_248 = R.Ctor(R.Fn("__placeItem", 3, (V th4041, V it_2440, V x_2441, V y_2442) => {
V _t4044 = default;
V b_2443 = default;
#line 1162 "platform"
b_2443 = R.Get(it_2440, KG.k_lay);
#line 1162 "platform"
if (R.T(R.Get(it_2440, KG.k_anon)))
{
V tmp_2444 = default;
#line 1162 "platform"
tmp_2444 = R.Get(it_2440, KG.k_anonBox);
#line 1162 "platform"
if ((R.T(tmp_2444) && R.T(R.Get(tmp_2444, KG.k_lines))))
{
V dx_2445 = default;
V dy_2446 = default;
V ob_2447 = default;
#line 1162 "platform"
dx_2445 = x_2441;
dy_2446 = y_2442;
#line 1162 "platform"
{
foreach (V _it4042 in R.Iter(R.Get(tmp_2444, KG.k_lines)))
{
V ln_2448 = default;
ln_2448 = _it4042;
{
#line 1162 "platform"
{
foreach (V _it4043 in R.Iter(R.Get(ln_2448, KG.k_frags)))
{
V f_2449 = default;
f_2449 = _it4043;
{
#line 1162 "platform"
if (R.SEq(R.Get(f_2449, KG.k_t), ((V)"atom")))
{
#line 1162 "platform"
R.Call(__shiftBox_218, V.Undef, R.Get(f_2449, KG.k_el), dx_2445, dy_2446);
}
else
{
#line 1162 "platform"
R.Set(f_2449, KG.k_x, R.Add(R.Get(f_2449, KG.k_x), dx_2445));
#line 1162 "platform"
R.Set(f_2449, KG.k_y, R.Add(R.Get(f_2449, KG.k_y), dy_2446));
}
}
}
}
#line 1162 "platform"
R.Set(ln_2448, KG.k_y, R.Add(R.Get(ln_2448, KG.k_y), dy_2446));
#line 1162 "platform"
R.Set(ln_2448, KG.k_base, R.Add(R.Get(ln_2448, KG.k_base), dy_2446));
}
}
}
#line 1162 "platform"
ob_2447 = R.Get(R.Get(it_2440, KG.k_owner), KG.k__box);
#line 1162 "platform"
R.CallM((R.T(_t4044 = R.Get(ob_2447, KG.k_anonLines)) ? _t4044 : R.Set(ob_2447, KG.k_anonLines, ((V)R.Arr()))), KG.k_push, R.Get(tmp_2444, KG.k_lines));
#line 1162 "platform"
if (((R.Get(ob_2447, KG.k_baseline)).IsNullish && !(R.Get(tmp_2444, KG.k_baseline)).IsNullish))
{
#line 1162 "platform"
R.Set(ob_2447, KG.k_baseline, R.Add(R.Get(tmp_2444, KG.k_baseline), dy_2446));
}
}
#line 1162 "platform"
return V.Undef;
}
#line 1163 "platform"
R.Call(__shiftBox_218, V.Undef, R.Get(it_2440, KG.k_el), R.Sub(x_2441, R.Get(b_2443, KG.k_bx)), R.Sub(y_2442, R.Get(b_2443, KG.k_by)));
return V.Undef;
}));
#line 1164 "platform"
__placeItemAbs_249 = R.Ctor(R.Fn("__placeItemAbs", 3, (V th4045, V it_2450, V x_2451, V y_2452) => {
V b_2453 = default;
#line 1164 "platform"
if (R.T(R.Get(it_2450, KG.k_anon)))
{
#line 1164 "platform"
return V.Undef;
}
#line 1164 "platform"
b_2453 = R.Get(it_2450, KG.k_lay);
#line 1164 "platform"
R.Call(__shiftBox_218, V.Undef, R.Get(it_2450, KG.k_el), R.Sub(x_2451, R.Get(b_2453, KG.k_bx)), R.Sub(y_2452, R.Get(b_2453, KG.k_by)));
return V.Undef;
}));
#line 1166 "platform"
__gridTracks_250 = R.Ctor(R.Fn("__gridTracks", 2, (V th4046, V cs_2454, V cw_2455) => {
V v_2456 = default;
V gap_2457 = default;
V out_2458 = default;
#line 1166 "platform"
v_2456 = R.Get(cs_2454, KG.k304_grid_u2dtemplat);
#line 1166 "platform"
if ((!R.T(v_2456) || R.SEq(v_2456, ((V)"none"))))
{
#line 1166 "platform"
return V.Null;
}
#line 1166 "platform"
gap_2457 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2454, KG.k245_column_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2454, KG.k245_column_u2dgap)), ((V)JsObject.New().P(KG.k_pct, cw_2455).P(KG.k_fs, R.Get(cs_2454, KG.k___fs))));
#line 1166 "platform"
out_2458 = ((V)R.Arr());
#line 1167 "platform"
{
foreach (V _it4047 in R.Iter(R.Call(__splitTop_148, V.Undef, v_2456, ((V)" "))))
{
V t_2459 = default;
t_2459 = _it4047;
{
V m_2460 = default;
#line 1167 "platform"
m_2460 = R.CallM(((V)R.Re("^repeat\\(\\s*([^,]+)\\s*,(.*)\\)$", "")), KG.k_exec, t_2459);
#line 1167 "platform"
if (R.T(m_2460))
{
V cnt_2461 = default;
V tr_2462 = default;
#line 1167 "platform"
cnt_2461 = R.CallM(R.GetI(m_2460, ((V)1)), KG.k_trim);
#line 1167 "platform"
tr_2462 = R.Call(__splitTop_148, V.Undef, R.CallM(R.GetI(m_2460, ((V)2)), KG.k_trim), ((V)" "));
#line 1167 "platform"
if ((R.SEq(cnt_2461, ((V)"auto-fill")) || R.SEq(cnt_2461, ((V)"auto-fit"))))
{
V minW_2463 = default;
V n_2464 = default;
#line 1167 "platform"
minW_2463 = ((V)0);
#line 1167 "platform"
{
foreach (V _it4048 in R.Iter(tr_2462))
{
V x_2465 = default;
x_2465 = _it4048;
{
V mm_2466 = default;
#line 1167 "platform"
mm_2466 = R.CallM(((V)R.Re("^minmax\\(([^,]+),(.+)\\)$", "")), KG.k_exec, x_2465);
#line 1167 "platform"
minW_2463 = R.Add(minW_2463, R.Call(__px_195, V.Undef, (R.T(mm_2466) ? R.GetI(mm_2466, ((V)1)) : x_2465), ((V)JsObject.New().P(KG.k_pct, cw_2455).P(KG.k_fs, R.Get(cs_2454, KG.k___fs)))));
}
}
}
#line 1167 "platform"
n_2464 = ((cw_2455).IsNullish ? ((V)1) : R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(R.Add(cw_2455, gap_2457), R.Add(minW_2463, R.Mul(gap_2457, R.Get(tr_2462, KG.k_length)))))));
#line 1167 "platform"
{
V i_2467 = default;
i_2467 = ((V)0);
for (; R.Lt(i_2467, n_2464); R.PostInc(ref i_2467, 1))
{
#line 1167 "platform"
R.CallMA(out_2458, KG.k_push, R.ArgsSpread(R.Sp(tr_2462)));
}
}
}
else
{
#line 1167 "platform"
{
V i_2468 = default;
i_2468 = ((V)0);
for (; R.Lt(i_2468, R.Call(GL.c_parseInt.Get(), V.Undef, cnt_2461, ((V)10))); R.PostInc(ref i_2468, 1))
{
#line 1167 "platform"
R.CallMA(out_2458, KG.k_push, R.ArgsSpread(R.Sp(tr_2462)));
}
}
}
}
else
{
#line 1167 "platform"
R.CallM(out_2458, KG.k_push, t_2459);
}
}
}
}
#line 1168 "platform"
return ((V)JsObject.New().P(KG.k_tracks, out_2458).P(KG.k_gap, gap_2457));
return V.Undef;
}));
#line 1169 "platform"
__gridColCount_251 = R.Ctor(R.Fn("__gridColCount", 2, (V th4049, V cs_2469, V cw_2470) => {
V t_2471 = default;
#line 1169 "platform"
t_2471 = R.Call(__gridTracks_250, V.Undef, cs_2469, cw_2470);
#line 1169 "platform"
return (R.T(t_2471) ? R.Get(R.Get(t_2471, KG.k_tracks), KG.k_length) : ((V)1));
return V.Undef;
}));
#line 1170 "platform"
__gridFixedMin_252 = R.Ctor(R.Fn("__gridFixedMin", 1, (V th4050, V cs_2472) => {
V _t4051 = default;
V v_2473 = default;
V auto_2474 = default;
V total_2475 = default;
V m_2476 = default;
#line 1170 "platform"
v_2473 = (R.T(_t4051 = R.Get(cs_2472, KG.k304_grid_u2dtemplat)) ? _t4051 : ((V)""));
#line 1170 "platform"
auto_2474 = R.CallM(((V)R.Re("auto-fill|auto-fit", "")), KG.k_test, v_2473);
#line 1170 "platform"
total_2475 = ((V)0);
#line 1170 "platform"
m_2476 = R.CallM(((V)R.Re("minmax\\(([^,]+),", "")), KG.k_exec, v_2473);
#line 1170 "platform"
if ((R.T(auto_2474) && R.T(m_2476)))
{
#line 1170 "platform"
total_2475 = R.Call(__px_195, V.Undef, R.GetI(m_2476, ((V)1)), ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_2472, KG.k___fs))));
}
#line 1170 "platform"
return ((V)JsObject.New().P(KG.k_total, total_2475).P(KG.k_autoFill, auto_2474));
return V.Undef;
}));
#line 1171 "platform"
__layoutGrid_253 = R.Ctor(R.Fn("__layoutGrid", 7, (V th4052, V[] args4052) => {
V _t4053 = default, _t4056 = default, _t4068 = default, _t4070 = default, _t4071 = default;
V e_2477 = default;
V cs_2478 = default;
V cx_2479 = default;
V cy_2480 = default;
V cw_2481 = default;
V chDef_2482 = default;
V box_2483 = default;
V T_2484 = default;
V gap_2485 = default;
V rg_2486 = default;
V items_2487 = default;
V n_2488 = default;
V r_2489 = default;
V col_2490 = default;
V place_2491 = default;
V widths_2492 = default;
V fixed_2493 = default;
V fr_2494 = default;
V autoIdx_2495 = default;
V used_2496 = default;
V frs_2497 = default;
V colX_2498 = default;
V xx_2499 = default;
V rows_2500 = default;
V rowH_2501 = default;
V rowY_2502 = default;
V yy_2503 = default;
V ai_2504 = default;
e_2477 = R.Arg(args4052, 0);
cs_2478 = R.Arg(args4052, 1);
cx_2479 = R.Arg(args4052, 2);
cy_2480 = R.Arg(args4052, 3);
cw_2481 = R.Arg(args4052, 4);
chDef_2482 = R.Arg(args4052, 5);
box_2483 = R.Arg(args4052, 6);
#line 1171 "platform"
T_2484 = (R.T(_t4053 = R.Call(__gridTracks_250, V.Undef, cs_2478, cw_2481)) ? _t4053 : ((V)JsObject.New().P(KG.k_tracks, ((V)R.Arr(((V)"1fr")))).P(KG.k_gap, ((V)0))));
#line 1171 "platform"
gap_2485 = R.Get(T_2484, KG.k_gap);
#line 1171 "platform"
rg_2486 = R.Call(__px_195, V.Undef, (R.SEq(R.Get(cs_2478, KG.k281_row_u2dgap), ((V)"normal")) ? ((V)"0") : R.Get(cs_2478, KG.k281_row_u2dgap)), ((V)JsObject.New().P(KG.k_pct, chDef_2482).P(KG.k_fs, R.Get(cs_2478, KG.k___fs))));
#line 1172 "platform"
items_2487 = ((V)R.Arr());
#line 1172 "platform"
{
foreach (V _it4054 in R.Iter(R.Get(e_2477, KG.k_childNodes)))
{
V c_2505 = default;
c_2505 = _it4054;
{
V ccs_2506 = default;
#line 1172 "platform"
if (R.SNe(R.Get(c_2505, KG.k_nodeType), ((V)1)))
{
#line 1172 "platform"
continue;
}
#line 1172 "platform"
ccs_2506 = R.Get(c_2505, KG.k__cs);
#line 1172 "platform"
if ((!R.T(ccs_2506) || R.SEq(R.Get(ccs_2506, KG.k_display), ((V)"none"))))
{
#line 1172 "platform"
R.Set(c_2505, KG.k__box, V.Null);
#line 1172 "platform"
continue;
}
#line 1172 "platform"
if (R.T(R.Call(__isAbs_203, V.Undef, ccs_2506)))
{
#line 1172 "platform"
R.Call(__queueAbs_228, V.Undef, c_2505, cx_2479, cy_2480);
#line 1172 "platform"
continue;
}
#line 1172 "platform"
R.CallM(items_2487, KG.k_push, c_2505);
}
}
}
#line 1173 "platform"
n_2488 = R.Get(R.Get(T_2484, KG.k_tracks), KG.k_length);
#line 1174 "platform"
r_2489 = ((V)0);
col_2490 = ((V)0);
#line 1174 "platform"
place_2491 = ((V)R.Arr());
#line 1175 "platform"
{
foreach (V _it4055 in R.Iter(items_2487))
{
V c_2507 = default;
c_2507 = _it4055;
{
V gc_2508 = default;
V span_2509 = default;
V start_2510 = default;
V m_2511 = default;
#line 1175 "platform"
gc_2508 = (R.T(_t4056 = R.Get(R.Get(c_2507, KG.k__cs), KG.k306_grid_u2dcolumn)) ? _t4056 : ((V)"auto"));
#line 1175 "platform"
span_2509 = ((V)1);
start_2510 = V.Null;
#line 1175 "platform"
m_2511 = R.CallM(((V)R.Re("span\\s+(\\d+)", "")), KG.k_exec, gc_2508);
#line 1175 "platform"
if (R.T(m_2511))
{
#line 1175 "platform"
span_2509 = R.CallM(GL.c_Math.Get(), KG.k_min, n_2488, R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(m_2511, ((V)1)), ((V)10)));
}
else
{
#line 1175 "platform"
if (R.SNe(gc_2508, ((V)"auto")))
{
V p_2512 = default;
V a_2513 = default;
V b_2514 = default;
#line 1175 "platform"
p_2512 = R.CallM(R.CallM(gc_2508, KG.k_split, ((V)"/")), KG.k_map, ((V)R.Fn("", 1, (V _ath4057, V s_2515) => {
return R.CallM(s_2515, KG.k_trim);
})));
#line 1175 "platform"
a_2513 = R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(p_2512, ((V)0)), ((V)10));
b_2514 = (!(R.GetI(p_2512, ((V)1))).IsUndef ? R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(p_2512, ((V)1)), ((V)10)) : V.NaN);
#line 1175 "platform"
if (!R.T(R.Call(GL.c_isNaN.Get(), V.Undef, a_2513)))
{
#line 1175 "platform"
if (R.Lt(a_2513, ((V)0)))
{
#line 1175 "platform"
a_2513 = R.Add(R.Add(n_2488, ((V)2)), a_2513);
}
#line 1175 "platform"
if (!R.T(R.Call(GL.c_isNaN.Get(), V.Undef, b_2514)))
{
#line 1175 "platform"
if (R.Lt(b_2514, ((V)0)))
{
#line 1175 "platform"
b_2514 = R.Add(R.Add(n_2488, ((V)2)), b_2514);
}
#line 1175 "platform"
span_2509 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(b_2514, a_2513));
}
#line 1175 "platform"
start_2510 = R.Sub(a_2513, ((V)1));
#line 1175 "platform"
if ((R.T(R.GetI(p_2512, ((V)1))) && R.T(R.CallM(((V)R.Re("span\\s+(\\d+)", "")), KG.k_test, R.GetI(p_2512, ((V)1))))))
{
#line 1175 "platform"
span_2509 = R.Call(GL.c_parseInt.Get(), V.Undef, R.GetI(R.CallM(((V)R.Re("span\\s+(\\d+)", "")), KG.k_exec, R.GetI(p_2512, ((V)1))), ((V)1)), ((V)10));
}
}
}
}
#line 1176 "platform"
if (!(start_2510).IsNullish)
{
#line 1176 "platform"
if (R.Lt(start_2510, col_2490))
{
#line 1176 "platform"
R.PostInc(ref r_2489, 1);
}
#line 1176 "platform"
col_2490 = start_2510;
}
#line 1176 "platform"
if (R.Gt(R.Add(col_2490, span_2509), n_2488))
{
#line 1176 "platform"
R.PostInc(ref r_2489, 1);
#line 1176 "platform"
col_2490 = (!(start_2510).IsNullish ? start_2510 : ((V)0));
}
#line 1176 "platform"
R.CallM(place_2491, KG.k_push, ((V)JsObject.New().P(KG.k_c, c_2507).P(KG.k_r, r_2489).P(KG.k_col, col_2490).P(KG.k_span, span_2509)));
#line 1176 "platform"
col_2490 = R.Add(col_2490, span_2509);
#line 1176 "platform"
if (R.Ge(col_2490, n_2488))
{
#line 1176 "platform"
col_2490 = ((V)0);
#line 1176 "platform"
R.PostInc(ref r_2489, 1);
}
}
}
}
#line 1177 "platform"
widths_2492 = R.CallM(R.New(GL.c_Array.Get(), n_2488), KG.k_fill, ((V)0));
#line 1177 "platform"
fixed_2493 = ((V)0);
#line 1177 "platform"
fr_2494 = R.CallM(R.New(GL.c_Array.Get(), n_2488), KG.k_fill, ((V)0));
#line 1177 "platform"
autoIdx_2495 = ((V)R.Arr());
#line 1178 "platform"
R.CallM(R.Get(T_2484, KG.k_tracks), KG.k_forEach, ((V)R.Fn("", 2, (V _ath4058, V t_2516, V i_2517) => {
V mm_2518 = default;
V hi_2519 = default;
V lo_2520 = default;
#line 1178 "platform"
mm_2518 = R.CallM(((V)R.Re("^minmax\\(([^,]+),(.+)\\)$", "")), KG.k_exec, t_2516);
#line 1178 "platform"
hi_2519 = (R.T(mm_2518) ? R.CallM(R.GetI(mm_2518, ((V)2)), KG.k_trim) : t_2516);
#line 1178 "platform"
lo_2520 = (R.T(mm_2518) ? R.CallM(R.GetI(mm_2518, ((V)1)), KG.k_trim) : V.Null);
#line 1179 "platform"
if (R.T(R.CallM(((V)R.Re("fr$", "")), KG.k_test, hi_2519)))
{
#line 1179 "platform"
R.SetI(fr_2494, i_2517, R.Call(GL.c_parseFloat.Get(), V.Undef, hi_2519));
#line 1179 "platform"
R.SetI(widths_2492, i_2517, (R.T(lo_2520) ? R.Call(__px_195, V.Undef, lo_2520, ((V)JsObject.New().P(KG.k_pct, cw_2481).P(KG.k_fs, R.Get(cs_2478, KG.k___fs)))) : ((V)0)));
}
else
{
#line 1179 "platform"
if (((R.SEq(hi_2519, ((V)"auto")) || R.SEq(hi_2519, ((V)"min-content"))) || R.SEq(hi_2519, ((V)"max-content"))))
{
#line 1179 "platform"
R.CallM(autoIdx_2495, KG.k_push, i_2517);
}
else
{
#line 1179 "platform"
R.SetI(widths_2492, i_2517, R.Call(__px_195, V.Undef, hi_2519, ((V)JsObject.New().P(KG.k_pct, cw_2481).P(KG.k_fs, R.Get(cs_2478, KG.k___fs)))));
}
}
return V.Undef;
})));
#line 1180 "platform"
{
foreach (V _it4059 in R.Iter(autoIdx_2495))
{
V i_2521 = default;
i_2521 = _it4059;
{
V mx_2522 = default;
#line 1180 "platform"
mx_2522 = ((V)0);
#line 1180 "platform"
{
foreach (V _it4060 in R.Iter(place_2491))
{
V p_2523 = default;
p_2523 = _it4060;
{
#line 1180 "platform"
if ((R.SEq(R.Get(p_2523, KG.k_col), i_2521) && R.SEq(R.Get(p_2523, KG.k_span), ((V)1))))
{
#line 1180 "platform"
mx_2522 = R.CallM(GL.c_Math.Get(), KG.k_max, mx_2522, R.Get(R.Call(__outerIntrinsic_225, V.Undef, R.Get(p_2523, KG.k_c)), KG.k_max));
}
}
}
}
#line 1180 "platform"
R.SetI(widths_2492, i_2521, mx_2522);
}
}
}
#line 1181 "platform"
{
V i_2524 = default;
i_2524 = ((V)0);
for (; R.Lt(i_2524, n_2488); R.PostInc(ref i_2524, 1))
{
#line 1181 "platform"
if (R.T(R.GetI(fr_2494, i_2524)))
{
V mn_2525 = default;
#line 1181 "platform"
mn_2525 = ((V)0);
#line 1181 "platform"
{
foreach (V _it4061 in R.Iter(place_2491))
{
V p_2526 = default;
p_2526 = _it4061;
{
#line 1181 "platform"
if ((R.SEq(R.Get(p_2526, KG.k_col), i_2524) && R.SEq(R.Get(p_2526, KG.k_span), ((V)1))))
{
#line 1181 "platform"
mn_2525 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_2525, R.Get(R.Call(__outerIntrinsic_225, V.Undef, R.Get(p_2526, KG.k_c)), KG.k_min));
}
}
}
}
#line 1181 "platform"
R.SetI(fr_2494, i_2524, ((V)JsObject.New().P(KG.k_f, R.GetI(fr_2494, i_2524)).P(KG.k_min, R.CallM(GL.c_Math.Get(), KG.k_max, R.GetI(widths_2492, i_2524), (R.T(R.CallM(R.GetI(R.Get(T_2484, KG.k_tracks), i_2524), KG.k_startsWith, ((V)"minmax"))) ? R.GetI(widths_2492, i_2524) : mn_2525)))));
}
}
}
#line 1182 "platform"
used_2496 = R.Mul(gap_2485, R.Sub(n_2488, ((V)1)));
#line 1182 "platform"
{
V i_2527 = default;
i_2527 = ((V)0);
for (; R.Lt(i_2527, n_2488); R.PostInc(ref i_2527, 1))
{
#line 1182 "platform"
if (!R.T(R.GetI(fr_2494, i_2527)))
{
#line 1182 "platform"
used_2496 = R.Add(used_2496, R.GetI(widths_2492, i_2527));
}
}
}
#line 1183 "platform"
frs_2497 = ((V)R.Arr());
#line 1183 "platform"
{
V i_2528 = default;
i_2528 = ((V)0);
for (; R.Lt(i_2528, n_2488); R.PostInc(ref i_2528, 1))
{
#line 1183 "platform"
if (R.T(R.GetI(fr_2494, i_2528)))
{
#line 1183 "platform"
R.CallM(frs_2497, KG.k_push, i_2528);
}
}
}
#line 1184 "platform"
if (R.T(R.Get(frs_2497, KG.k_length)))
{
V left_2529 = default;
V active_2530 = default;
#line 1184 "platform"
left_2529 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(cw_2481, used_2496));
#line 1184 "platform"
active_2530 = R.CallM(frs_2497, KG.k_slice);
#line 1184 "platform"
{
V it_2531 = default;
it_2531 = ((V)0);
for (; R.Lt(it_2531, ((V)5)); R.PostInc(ref it_2531, 1))
{
V sf_2532 = default;
V unit_2533 = default;
V viol_2534 = default;
V nact_2535 = default;
#line 1184 "platform"
sf_2532 = R.CallM(active_2530, KG.k_reduce, ((V)R.Fn("", 2, (V _ath4062, V s_2536, V i_2537) => {
return R.Add(s_2536, R.Get(R.GetI(fr_2494, i_2537), KG.k_f));
})), ((V)0));
#line 1184 "platform"
unit_2533 = (R.T(sf_2532) ? R.Div(left_2529, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), sf_2532)) : ((V)0));
#line 1184 "platform"
viol_2534 = V.False;
#line 1184 "platform"
{
foreach (V _it4063 in R.Iter(active_2530))
{
V i_2538 = default;
i_2538 = _it4063;
{
#line 1184 "platform"
if (R.Lt(R.Mul(unit_2533, R.Get(R.GetI(fr_2494, i_2538), KG.k_f)), R.Get(R.GetI(fr_2494, i_2538), KG.k_min)))
{
#line 1184 "platform"
viol_2534 = V.True;
}
}
}
}
#line 1184 "platform"
if ((!R.T(viol_2534) || R.SEq(it_2531, ((V)4))))
{
#line 1184 "platform"
{
foreach (V _it4064 in R.Iter(active_2530))
{
V i_2539 = default;
i_2539 = _it4064;
{
#line 1184 "platform"
R.SetI(widths_2492, i_2539, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(R.GetI(fr_2494, i_2539), KG.k_min), R.Mul(unit_2533, R.Get(R.GetI(fr_2494, i_2539), KG.k_f))));
}
}
}
#line 1184 "platform"
break;
}
#line 1184 "platform"
nact_2535 = ((V)R.Arr());
#line 1184 "platform"
{
foreach (V _it4065 in R.Iter(active_2530))
{
V i_2540 = default;
i_2540 = _it4065;
{
#line 1184 "platform"
if (R.Lt(R.Mul(unit_2533, R.Get(R.GetI(fr_2494, i_2540), KG.k_f)), R.Get(R.GetI(fr_2494, i_2540), KG.k_min)))
{
#line 1184 "platform"
R.SetI(widths_2492, i_2540, R.Get(R.GetI(fr_2494, i_2540), KG.k_min));
#line 1184 "platform"
left_2529 = R.Sub(left_2529, R.Get(R.GetI(fr_2494, i_2540), KG.k_min));
}
else
{
#line 1184 "platform"
R.CallM(nact_2535, KG.k_push, i_2540);
}
}
}
}
#line 1184 "platform"
active_2530 = nact_2535;
#line 1184 "platform"
if (!R.T(R.Get(active_2530, KG.k_length)))
{
#line 1184 "platform"
break;
}
}
}
}
#line 1185 "platform"
colX_2498 = ((V)R.Arr());
#line 1185 "platform"
xx_2499 = ((V)0);
#line 1185 "platform"
{
V i_2541 = default;
i_2541 = ((V)0);
for (; R.Lt(i_2541, n_2488); R.PostInc(ref i_2541, 1))
{
#line 1185 "platform"
R.CallM(colX_2498, KG.k_push, xx_2499);
#line 1185 "platform"
xx_2499 = R.Add(xx_2499, R.Add(R.GetI(widths_2492, i_2541), gap_2485));
}
}
#line 1186 "platform"
rows_2500 = R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Bx(((V)0)), R.Sp(R.CallM(place_2491, KG.k_map, ((V)R.Fn("", 1, (V _ath4066, V p_2542) => {
return R.Add(R.Get(p_2542, KG.k_r), ((V)1));
}))))));
#line 1186 "platform"
rowH_2501 = R.CallM(R.New(GL.c_Array.Get(), rows_2500), KG.k_fill, ((V)0));
#line 1187 "platform"
{
foreach (V _it4067 in R.Iter(place_2491))
{
V p_2543 = default;
p_2543 = _it4067;
{
V w_2544 = default;
V b_2545 = default;
#line 1187 "platform"
w_2544 = ((V)0);
#line 1187 "platform"
{
V k_2546 = default;
k_2546 = ((V)0);
for (; R.Lt(k_2546, R.Get(p_2543, KG.k_span)); R.PostInc(ref k_2546, 1))
{
#line 1187 "platform"
w_2544 = R.Add(w_2544, R.Add(R.GetI(widths_2492, R.Add(R.Get(p_2543, KG.k_col), k_2546)), (R.T(k_2546) ? gap_2485 : ((V)0))));
}
}
#line 1187 "platform"
R.Set(p_2543, KG.k_w, w_2544);
#line 1187 "platform"
b_2545 = R.CallN(__layoutBlockLevel_219, V.Undef, R.Get(p_2543, KG.k_c), ((V)0), ((V)0), w_2544, V.Null, ((V)JsObject.New().P(KG.k_E, R.Call(__edges_208, V.Undef, R.Get(p_2543, KG.k_c), R.Get(R.Get(p_2543, KG.k_c), KG.k__cs), w_2544)).P(KG.k_noAutoMargin, V.False)));
#line 1187 "platform"
R.Set(p_2543, KG.k_h, R.Add(R.Add(R.Get(b_2545, KG.k_bh), R.Get(b_2545, KG.k_mt)), R.Get(b_2545, KG.k_mb)));
#line 1187 "platform"
R.SetI(rowH_2501, R.Get(p_2543, KG.k_r), R.CallM(GL.c_Math.Get(), KG.k_max, R.GetI(rowH_2501, R.Get(p_2543, KG.k_r)), R.Get(p_2543, KG.k_h)));
}
}
}
#line 1189 "platform"
rowY_2502 = ((V)R.Arr());
#line 1189 "platform"
yy_2503 = ((V)0);
#line 1189 "platform"
{
V i_2547 = default;
i_2547 = ((V)0);
for (; R.Lt(i_2547, rows_2500); R.PostInc(ref i_2547, 1))
{
#line 1189 "platform"
R.CallM(rowY_2502, KG.k_push, yy_2503);
#line 1189 "platform"
yy_2503 = R.Add(yy_2503, R.Add(R.GetI(rowH_2501, i_2547), (R.Lt(i_2547, R.Sub(rows_2500, ((V)1))) ? rg_2486 : ((V)0))));
}
}
#line 1190 "platform"
ai_2504 = (R.T(_t4068 = R.Get(cs_2478, KG.k300_align_u2ditems)) ? _t4068 : ((V)"normal"));
#line 1191 "platform"
{
foreach (V _it4069 in R.Iter(place_2491))
{
V p_2548 = default;
p_2548 = _it4069;
{
V c_2549 = default;
V ccs_2550 = default;
V E_2551 = default;
V as_2552 = default;
V hasH_2553 = default;
V b_2554 = default;
V oy_2555 = default;
V fh_2556 = default;
V ox_2557 = default;
V ji_2558 = default;
#line 1191 "platform"
c_2549 = R.Get(p_2548, KG.k_c);
#line 1191 "platform"
ccs_2550 = R.Get(c_2549, KG.k__cs);
#line 1191 "platform"
E_2551 = R.Call(__edges_208, V.Undef, c_2549, ccs_2550, R.Get(p_2548, KG.k_w));
#line 1191 "platform"
as_2552 = R.Get(ccs_2550, KG.k299_align_u2dself);
#line 1191 "platform"
if ((!R.T(as_2552) || R.SEq(as_2552, ((V)"auto"))))
{
#line 1191 "platform"
as_2552 = ai_2504;
}
#line 1191 "platform"
if (R.SEq(as_2552, ((V)"normal")))
{
#line 1191 "platform"
as_2552 = ((V)"stretch");
}
#line 1192 "platform"
hasH_2553 = (R.T(_t4070 = V.Bool(!(R.Call(__specH_211, V.Undef, c_2549, ccs_2550, V.Null, E_2551)).IsNullish)) ? _t4070 : R.Call(__aspect_214, V.Undef, ccs_2550));
#line 1192 "platform"
b_2554 = R.Get(c_2549, KG.k__box);
#line 1193 "platform"
if (((R.SEq(as_2552, ((V)"stretch")) && !R.T(hasH_2553)) && R.Gt(R.CallM(GL.c_Math.Get(), KG.k_abs, R.Sub(R.Add(R.Add(R.Get(b_2554, KG.k_bh), R.Get(b_2554, KG.k_mt)), R.Get(b_2554, KG.k_mb)), R.GetI(rowH_2501, R.Get(p_2548, KG.k_r)))), ((V)(0.01D)))))
{
#line 1193 "platform"
b_2554 = R.CallN(__layoutBlockLevel_219, V.Undef, c_2549, ((V)0), ((V)0), R.Get(p_2548, KG.k_w), V.Null, ((V)JsObject.New().P(KG.k_forceH, R.Sub(R.Sub(R.GetI(rowH_2501, R.Get(p_2548, KG.k_r)), R.Call(__mnum_209, V.Undef, R.Get(E_2551, KG.k_mt))), R.Call(__mnum_209, V.Undef, R.Get(E_2551, KG.k_mb)))).P(KG.k_E, E_2551)));
}
#line 1194 "platform"
oy_2555 = ((V)0);
#line 1194 "platform"
fh_2556 = R.Sub(R.GetI(rowH_2501, R.Get(p_2548, KG.k_r)), R.Add(R.Add(R.Get(b_2554, KG.k_bh), R.Get(b_2554, KG.k_mt)), R.Get(b_2554, KG.k_mb)));
#line 1194 "platform"
if (R.SEq(as_2552, ((V)"center")))
{
#line 1194 "platform"
oy_2555 = R.Div(fh_2556, ((V)2));
}
else
{
#line 1194 "platform"
if ((R.SEq(as_2552, ((V)"end")) || R.SEq(as_2552, ((V)"flex-end"))))
{
#line 1194 "platform"
oy_2555 = fh_2556;
}
}
#line 1195 "platform"
ox_2557 = ((V)0);
#line 1195 "platform"
ji_2558 = ((R.T(R.Get(ccs_2550, KG.k313_justify_u2dself)) && R.SNe(R.Get(ccs_2550, KG.k313_justify_u2dself), ((V)"auto"))) ? R.Get(ccs_2550, KG.k313_justify_u2dself) : (R.T(_t4071 = R.Get(cs_2478, KG.k314_justify_u2ditem)) ? _t4071 : ((V)"normal")));
#line 1196 "platform"
R.Call(__shiftBox_218, V.Undef, c_2549, R.Sub(R.Add(R.Add(cx_2479, R.GetI(colX_2498, R.Get(p_2548, KG.k_col))), ox_2557), R.Sub(R.Get(b_2554, KG.k_bx), R.Get(b_2554, KG.k_ml))), R.Sub(R.Add(R.Add(cy_2480, R.GetI(rowY_2502, R.Get(p_2548, KG.k_r))), oy_2555), R.Sub(R.Get(b_2554, KG.k_by), R.Get(b_2554, KG.k_mt))));
}
}
}
#line 1197 "platform"
R.Set(box_2483, KG.k_contentBottom, R.Add(cy_2480, yy_2503));
#line 1197 "platform"
R.Set(box_2483, KG.k_contentRight, R.Add(cx_2479, R.CallM(GL.c_Math.Get(), KG.k_max, cw_2481, R.Sub(xx_2499, gap_2485))));
#line 1198 "platform"
return yy_2503;
return V.Undef;
}));
#line 1204 "platform"
__touchPaint_262 = R.Ctor(R.Fn("__touchPaint", 0, (V th4072) => {
#line 1204 "platform"
__paintDirty_254 = V.True;
return V.Undef;
}));
#line 1206 "platform"
__animTime_264 = R.Ctor(R.Fn("__animTime", 0, (V th4073) => {
#line 1206 "platform"
return __nowMs_260;
return V.Undef;
}));
#line 1208 "platform"
__parseTime_265 = R.Ctor(R.Fn("__parseTime", 1, (V th4074, V s_2559) => {
V _t4075 = default;
#line 1208 "platform"
if (!R.T(s_2559))
{
#line 1208 "platform"
return ((V)0);
}
#line 1208 "platform"
s_2559 = R.CallM(s_2559, KG.k_trim);
#line 1208 "platform"
if (R.T(R.CallM(s_2559, KG.k_endsWith, ((V)"ms"))))
{
#line 1208 "platform"
return R.Call(GL.c_parseFloat.Get(), V.Undef, s_2559);
}
#line 1208 "platform"
if (R.T(R.CallM(s_2559, KG.k_endsWith, ((V)"s"))))
{
#line 1208 "platform"
return R.Mul(R.Call(GL.c_parseFloat.Get(), V.Undef, s_2559), ((V)1000));
}
#line 1208 "platform"
return (R.T(_t4075 = R.Call(GL.c_parseFloat.Get(), V.Undef, s_2559)) ? _t4075 : ((V)0));
return V.Undef;
}));
#line 1209 "platform"
__parseAnim_266 = R.Ctor(R.Fn("__parseAnim", 1, (V th4076, V v_2560) => {
V out_2561 = default;
#line 1209 "platform"
out_2561 = ((V)R.Arr());
#line 1209 "platform"
{
foreach (V _it4077 in R.Iter(R.Call(__splitTop_148, V.Undef, v_2560, ((V)","))))
{
V part_2562 = default;
part_2562 = _it4077;
{
V t_2563 = default;
V a_2564 = default;
V times_2565 = default;
#line 1209 "platform"
t_2563 = R.Call(__splitTop_148, V.Undef, part_2562, ((V)" "));
#line 1209 "platform"
a_2564 = ((V)JsObject.New().P(KG.k_name, V.Null).P(KG.k_dur, ((V)0)).P(KG.k_delay, ((V)0)).P(KG.k_iter, ((V)1)).P(KG.k_ease, ((V)"ease")).P(KG.k_fill, ((V)"none")).P(KG.k_dir, ((V)"normal")));
#line 1209 "platform"
times_2565 = ((V)0);
#line 1209 "platform"
{
foreach (V _it4078 in R.Iter(t_2563))
{
V x_2566 = default;
x_2566 = _it4078;
{
#line 1209 "platform"
if (R.T(R.CallM(((V)R.Re("^-?[\\d.]+m?s$", "")), KG.k_test, x_2566)))
{
#line 1209 "platform"
if (R.SEq(times_2565, ((V)0)))
{
#line 1209 "platform"
R.Set(a_2564, KG.k_dur, R.Call(__parseTime_265, V.Undef, x_2566));
}
else
{
#line 1209 "platform"
R.Set(a_2564, KG.k_delay, R.Call(__parseTime_265, V.Undef, x_2566));
}
#line 1209 "platform"
R.PostInc(ref times_2565, 1);
}
else
{
#line 1209 "platform"
if (R.SEq(x_2566, ((V)"infinite")))
{
#line 1209 "platform"
R.Set(a_2564, KG.k_iter, ((V)double.PositiveInfinity));
}
else
{
#line 1209 "platform"
if (R.T(R.CallM(((V)R.Re("^[\\d.]+$", "")), KG.k_test, x_2566)))
{
#line 1209 "platform"
R.Set(a_2564, KG.k_iter, R.Call(GL.c_parseFloat.Get(), V.Undef, x_2566));
}
else
{
#line 1209 "platform"
if ((R.T(R.CallM(((V)R.Re("^(ease|linear|ease-in|ease-out|ease-in-out|step-start|step-end)$", "")), KG.k_test, x_2566)) || R.T(R.CallM(((V)R.Re("^(cubic-bezier|steps)\\(", "")), KG.k_test, x_2566))))
{
#line 1209 "platform"
R.Set(a_2564, KG.k_ease, x_2566);
}
else
{
#line 1209 "platform"
if (R.T(R.CallM(((V)R.Re("^(forwards|backwards|both|none)$", "")), KG.k_test, x_2566)))
{
#line 1209 "platform"
R.Set(a_2564, KG.k_fill, x_2566);
}
else
{
#line 1209 "platform"
if (R.T(R.CallM(((V)R.Re("^(normal|reverse|alternate|alternate-reverse)$", "")), KG.k_test, x_2566)))
{
#line 1209 "platform"
R.Set(a_2564, KG.k_dir, x_2566);
}
else
{
#line 1209 "platform"
if ((R.SNe(x_2566, ((V)"running")) && R.SNe(x_2566, ((V)"paused"))))
{
#line 1209 "platform"
R.Set(a_2564, KG.k_name, x_2566);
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
if (R.T(R.Get(a_2564, KG.k_name)))
{
#line 1209 "platform"
R.CallM(out_2561, KG.k_push, a_2564);
}
}
}
}
#line 1209 "platform"
return out_2561;
return V.Undef;
}));
#line 1210 "platform"
__bez_267 = R.Ctor(R.Fn("__bez", 4, (V th4079, V x1_2567, V y1_2568, V x2_2569, V y2_2570) => {
#line 1210 "platform"
return ((V)R.Fn("", 1, (V _ath4080, V t_2571) => {
V lo_2572 = default;
V hi_2573 = default;
V u_2574 = default;
#line 1210 "platform"
if (R.Le(t_2571, ((V)0)))
{
#line 1210 "platform"
return ((V)0);
}
#line 1210 "platform"
if (R.Ge(t_2571, ((V)1)))
{
#line 1210 "platform"
return ((V)1);
}
#line 1210 "platform"
lo_2572 = ((V)0);
hi_2573 = ((V)1);
u_2574 = t_2571;
#line 1210 "platform"
{
V i_2575 = default;
i_2575 = ((V)0);
for (; R.Lt(i_2575, ((V)30)); R.PostInc(ref i_2575, 1))
{
V x_2576 = default;
#line 1210 "platform"
u_2574 = R.Div(R.Add(lo_2572, hi_2573), ((V)2));
#line 1210 "platform"
x_2576 = R.Add(R.Add(R.Mul(R.Mul(R.Mul(R.Mul(((V)3), R.Sub(((V)1), u_2574)), R.Sub(((V)1), u_2574)), u_2574), x1_2567), R.Mul(R.Mul(R.Mul(R.Mul(((V)3), R.Sub(((V)1), u_2574)), u_2574), u_2574), x2_2569)), R.Mul(R.Mul(u_2574, u_2574), u_2574));
#line 1210 "platform"
if (R.Lt(x_2576, t_2571))
{
#line 1210 "platform"
lo_2572 = u_2574;
}
else
{
#line 1210 "platform"
hi_2573 = u_2574;
}
}
}
#line 1210 "platform"
return R.Add(R.Add(R.Mul(R.Mul(R.Mul(R.Mul(((V)3), R.Sub(((V)1), u_2574)), R.Sub(((V)1), u_2574)), u_2574), y1_2568), R.Mul(R.Mul(R.Mul(R.Mul(((V)3), R.Sub(((V)1), u_2574)), u_2574), u_2574), y2_2570)), R.Mul(R.Mul(u_2574, u_2574), u_2574));
return V.Undef;
}));
return V.Undef;
}));
#line 1212 "platform"
__easeFn_269 = R.Ctor(R.Fn("__easeFn", 1, (V th4081, V e_2578) => {
V m_2579 = default;
V s_2580 = default;
#line 1212 "platform"
if (R.T(R.GetI(__EASE_268, e_2578)))
{
#line 1212 "platform"
return R.GetI(__EASE_268, e_2578);
}
#line 1212 "platform"
m_2579 = R.CallM(((V)R.Re("^cubic-bezier\\(([^)]+)\\)$", "")), KG.k_exec, e_2578);
#line 1212 "platform"
if (R.T(m_2579))
{
V p_2581 = default;
#line 1212 "platform"
p_2581 = R.CallM(R.CallM(R.GetI(m_2579, ((V)1)), KG.k_split, ((V)",")), KG.k_map, GL.c_Number.Get());
#line 1212 "platform"
return R.SetI(__EASE_268, e_2578, R.Call(__bez_267, V.Undef, R.GetI(p_2581, ((V)0)), R.GetI(p_2581, ((V)1)), R.GetI(p_2581, ((V)2)), R.GetI(p_2581, ((V)3))));
}
#line 1212 "platform"
s_2580 = R.CallM(((V)R.Re("^steps\\((\\d+)", "")), KG.k_exec, e_2578);
#line 1212 "platform"
if (R.T(s_2580))
{
V n_2582 = default;
#line 1212 "platform"
n_2582 = R.Pos(R.GetI(s_2580, ((V)1)));
#line 1212 "platform"
return ((V)R.Fn("", 1, (V _ath4082, V t_2583) => {
return R.Div(R.CallM(GL.c_Math.Get(), KG.k_floor, R.Mul(t_2583, n_2582)), n_2582);
}));
}
#line 1212 "platform"
if (R.SEq(e_2578, ((V)"step-start")))
{
#line 1212 "platform"
return ((V)R.Fn("", 1, (V _ath4083, V t_2584) => {
return (R.Gt(t_2584, ((V)0)) ? ((V)1) : ((V)0));
}));
}
#line 1212 "platform"
if (R.SEq(e_2578, ((V)"step-end")))
{
#line 1212 "platform"
return ((V)R.Fn("", 1, (V _ath4084, V t_2585) => {
return (R.Ge(t_2585, ((V)1)) ? ((V)1) : ((V)0));
}));
}
#line 1212 "platform"
return R.Get(__EASE_268, KG.k_ease);
return V.Undef;
}));
#line 1213 "platform"
__animValues_270 = R.Ctor(R.Fn("__animValues", 2, (V th4085, V e_2586, V cs_2587) => {
V _t4087 = default, _t4092 = default, _t4093 = default, _t4094 = default;
V av_2588 = default;
V st_2589 = default;
V now_2590 = default;
V out_2591 = default;
V active_2592 = default;
#line 1213 "platform"
av_2588 = R.Get(cs_2587, KG.k_animation);
#line 1213 "platform"
if ((!R.T(av_2588) || R.SEq(av_2588, ((V)"none"))))
{
#line 1213 "platform"
if (R.T(R.CallM(__animState_263, KG.k_has, e_2586)))
{
#line 1213 "platform"
R.CallM(__animState_263, KG.k_delete, e_2586);
}
#line 1213 "platform"
return V.Null;
}
#line 1214 "platform"
st_2589 = R.CallM(__animState_263, KG.k_get, e_2586);
#line 1214 "platform"
now_2590 = R.Call(__animTime_264, V.Undef);
#line 1214 "platform"
if ((!R.T(st_2589) || R.SNe(R.Get(st_2589, KG.k_key), av_2588)))
{
#line 1214 "platform"
st_2589 = ((V)JsObject.New().P(KG.k_key, av_2588).P(KG.k_start, now_2590).P(KG.k_list, R.Call(__parseAnim_266, V.Undef, av_2588)));
#line 1214 "platform"
R.CallM(__animState_263, KG.k_set, e_2586, st_2589);
}
#line 1215 "platform"
out_2591 = ((V)JsObject.New());
#line 1215 "platform"
active_2592 = V.False;
#line 1216 "platform"
{
foreach (V _it4086 in R.Iter(R.Get(st_2589, KG.k_list)))
{
V a_2593 = default;
a_2593 = _it4086;
{
V kf_2594 = default;
V t_2595 = default;
V it_2596 = default;
V p_2597 = default;
V props_2598 = default;
#line 1216 "platform"
kf_2594 = R.GetI(__keyframes_165, R.Get(a_2593, KG.k_name));
#line 1216 "platform"
if ((!R.T(kf_2594) || !R.Gt(R.Get(a_2593, KG.k_dur), ((V)0))))
{
#line 1216 "platform"
continue;
}
#line 1216 "platform"
t_2595 = R.Div(R.Sub(R.Sub(now_2590, R.Get(st_2589, KG.k_start)), R.Get(a_2593, KG.k_delay)), R.Get(a_2593, KG.k_dur));
#line 1216 "platform"
if (R.Lt(t_2595, ((V)0)))
{
#line 1216 "platform"
if ((R.SNe(R.Get(a_2593, KG.k_fill), ((V)"backwards")) && R.SNe(R.Get(a_2593, KG.k_fill), ((V)"both"))))
{
#line 1216 "platform"
continue;
}
#line 1216 "platform"
t_2595 = ((V)0);
}
#line 1217 "platform"
it_2596 = R.CallM(GL.c_Math.Get(), KG.k_floor, t_2595);
#line 1217 "platform"
if (R.Ge(t_2595, R.Get(a_2593, KG.k_iter)))
{
#line 1217 "platform"
if ((R.SNe(R.Get(a_2593, KG.k_fill), ((V)"forwards")) && R.SNe(R.Get(a_2593, KG.k_fill), ((V)"both"))))
{
#line 1217 "platform"
continue;
}
#line 1217 "platform"
t_2595 = R.Get(a_2593, KG.k_iter);
#line 1217 "platform"
it_2596 = R.Sub(R.CallM(GL.c_Math.Get(), KG.k_ceil, R.Get(a_2593, KG.k_iter)), ((V)1));
}
else
{
#line 1217 "platform"
active_2592 = V.True;
}
#line 1218 "platform"
p_2597 = R.Sub(t_2595, it_2596);
#line 1218 "platform"
if (R.Ge(t_2595, R.Get(a_2593, KG.k_iter)))
{
#line 1218 "platform"
p_2597 = (R.T(_t4087 = R.Sub(R.Get(a_2593, KG.k_iter), it_2596)) ? _t4087 : ((V)1));
}
#line 1218 "platform"
if (((R.SEq(R.Get(a_2593, KG.k_dir), ((V)"reverse")) || (R.SEq(R.Get(a_2593, KG.k_dir), ((V)"alternate")) && R.T(R.Mod(it_2596, ((V)2))))) || (R.SEq(R.Get(a_2593, KG.k_dir), ((V)"alternate-reverse")) && !R.T(R.Mod(it_2596, ((V)2))))))
{
#line 1218 "platform"
p_2597 = R.Sub(((V)1), p_2597);
}
#line 1219 "platform"
props_2598 = ((V)JsObject.New());
#line 1219 "platform"
{
foreach (V _it4088 in R.Iter(kf_2594))
{
V f_2599 = default;
f_2599 = _it4088;
{
#line 1219 "platform"
{
foreach (V _it4089 in R.Iter(R.Get(f_2599, KG.k_offs)))
{
V off_2600 = default;
off_2600 = _it4089;
{
#line 1219 "platform"
{
foreach (V _it4090 in R.Iter(R.Get(f_2599, KG.k_ds)))
{
V k_2601 = default;
V v_2602 = default;
var _a4091 = R.ToArr(_it4090);
_t4092 = _a4091.At(0);
k_2601 = _t4092;
_t4093 = _a4091.At(1);
v_2602 = _t4093;
{
#line 1219 "platform"
R.CallM((R.T(_t4094 = R.GetI(props_2598, k_2601)) ? _t4094 : R.SetI(props_2598, k_2601, ((V)R.Arr()))), KG.k_push, ((V)JsObject.New().P(KG.k_off, off_2600).P(KG.k_v, v_2602)));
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
foreach (V _it4095 in R.ForIn(props_2598))
{
V k_2603 = default;
k_2603 = _it4095;
{
V fr_2604 = default;
V base_2605 = default;
V i_2606 = default;
V A_2607 = default;
V B_2608 = default;
V loc_2609 = default;
V ep_2610 = default;
#line 1220 "platform"
fr_2604 = R.CallM(R.GetI(props_2598, k_2603), KG.k_sort, ((V)R.Fn("", 2, (V _ath4096, V x_2611, V y_2612) => {
return R.Sub(R.Get(x_2611, KG.k_off), R.Get(y_2612, KG.k_off));
})));
#line 1220 "platform"
base_2605 = (R.SEq(k_2603, ((V)"opacity")) ? R.Get(cs_2587, KG.k_opacity) : (R.SEq(k_2603, ((V)"transform")) ? R.Get(cs_2587, KG.k_transform) : (R.SEq(k_2603, ((V)"filter")) ? R.Get(cs_2587, KG.k_filter) : R.GetI(cs_2587, k_2603))));
#line 1220 "platform"
if (R.Gt(R.Get(R.GetI(fr_2604, ((V)0)), KG.k_off), ((V)0)))
{
#line 1220 "platform"
R.CallM(fr_2604, KG.k_unshift, ((V)JsObject.New().P(KG.k_off, ((V)0)).P(KG.k_v, base_2605)));
}
#line 1220 "platform"
if (R.Lt(R.Get(R.GetI(fr_2604, R.Sub(R.Get(fr_2604, KG.k_length), ((V)1))), KG.k_off), ((V)1)))
{
#line 1220 "platform"
R.CallM(fr_2604, KG.k_push, ((V)JsObject.New().P(KG.k_off, ((V)1)).P(KG.k_v, base_2605)));
}
#line 1221 "platform"
i_2606 = ((V)0);
#line 1221 "platform"
while ((R.Lt(i_2606, R.Sub(R.Get(fr_2604, KG.k_length), ((V)2))) && R.Gt(p_2597, R.Get(R.GetI(fr_2604, R.Add(i_2606, ((V)1))), KG.k_off))))
{
#line 1221 "platform"
R.PostInc(ref i_2606, 1);
}
#line 1221 "platform"
A_2607 = R.GetI(fr_2604, i_2606);
B_2608 = R.GetI(fr_2604, R.Add(i_2606, ((V)1)));
#line 1221 "platform"
loc_2609 = (R.Gt(R.Get(B_2608, KG.k_off), R.Get(A_2607, KG.k_off)) ? R.Div(R.Sub(p_2597, R.Get(A_2607, KG.k_off)), R.Sub(R.Get(B_2608, KG.k_off), R.Get(A_2607, KG.k_off))) : ((V)0));
#line 1221 "platform"
ep_2610 = R.Call(R.Call(__easeFn_269, V.Undef, R.Get(a_2593, KG.k_ease)), V.Undef, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), loc_2609)));
#line 1221 "platform"
R.SetI(out_2591, k_2603, R.Call(__interp_271, V.Undef, k_2603, R.Get(A_2607, KG.k_v), R.Get(B_2608, KG.k_v), ep_2610));
}
}
}
}
}
}
#line 1222 "platform"
if (R.T(active_2592))
{
#line 1222 "platform"
__anyAnim_259 = V.True;
}
#line 1222 "platform"
return out_2591;
return V.Undef;
}));
#line 1223 "platform"
__interp_271 = R.Ctor(R.Fn("__interp", 4, (V th4097, V k_2613, V a_2614, V b_2615, V t_2616) => {
V _t4109 = default;
V na_2617 = default;
V nb_2618 = default;
#line 1223 "platform"
if (R.SEq(k_2613, ((V)"opacity")))
{
#line 1223 "platform"
return R.Call(GL.c_String.Get(), V.Undef, R.Add(R.Call(GL.c_parseFloat.Get(), V.Undef, a_2614), R.Mul(R.Sub(R.Call(GL.c_parseFloat.Get(), V.Undef, b_2615), R.Call(GL.c_parseFloat.Get(), V.Undef, a_2614)), t_2616)));
}
#line 1224 "platform"
if ((R.SEq(k_2613, ((V)"transform")) || R.SEq(k_2613, ((V)"filter"))))
{
V fa_2619 = default;
V fb_2620 = default;
#line 1224 "platform"
fa_2619 = R.Call(__parseFns_272, V.Undef, a_2614);
fb_2620 = R.Call(__parseFns_272, V.Undef, b_2615);
#line 1224 "platform"
if ((R.SEq(R.Get(fa_2619, KG.k_length), R.Get(fb_2620, KG.k_length)) && R.T(R.CallM(fa_2619, KG.k_every, ((V)R.Fn("", 2, (V _ath4098, V f_2621, V i_2622) => {
return V.Bool(R.SEq(R.Get(f_2621, KG.k_n), R.Get(R.GetI(fb_2620, i_2622), KG.k_n)));
}))))))
{
#line 1224 "platform"
return R.CallM(R.CallM(fa_2619, KG.k_map, ((V)R.Fn("", 2, (V _ath4099, V f_2623, V i_2624) => {
return R.Add(R.Add(R.Add(R.Get(f_2623, KG.k_n), ((V)"(")), R.CallM(R.CallM(R.Get(f_2623, KG.k_a), KG.k_map, ((V)R.Fn("", 2, (V _ath4100, V x_2625, V j_2626) => {
V _t4101 = default, _t4102 = default, _t4103 = default;
V y_2627 = default;
V nx_2628 = default;
V ny_2629 = default;
V u_2630 = default;
#line 1224 "platform"
y_2627 = R.GetI(R.Get(R.GetI(fb_2620, i_2624), KG.k_a), j_2626);
#line 1224 "platform"
nx_2628 = R.Call(GL.c_parseFloat.Get(), V.Undef, x_2625);
ny_2629 = R.Call(GL.c_parseFloat.Get(), V.Undef, y_2627);
#line 1224 "platform"
u_2630 = R.GetI((R.T(_t4101 = (R.T(_t4102 = R.CallM(((V)R.Re("[a-z%]+$", "")), KG.k_exec, x_2625)) ? _t4102 : R.CallM(((V)R.Re("[a-z%]+$", "")), KG.k_exec, (R.T(_t4103 = y_2627) ? _t4103 : ((V)""))))) ? _t4101 : ((V)R.Arr(((V)"")))), ((V)0));
#line 1224 "platform"
return R.Add(R.Add(nx_2628, R.Mul(R.Sub(ny_2629, nx_2628), t_2616)), u_2630);
return V.Undef;
}))), KG.k_join, ((V)","))), ((V)")"));
}))), KG.k_join, ((V)" "));
}
#line 1225 "platform"
if ((R.SEq(R.Get(fa_2619, KG.k_length), ((V)0)) || R.SEq(R.Get(fb_2620, KG.k_length), ((V)0))))
{
V src_2631 = default;
V id_2632 = default;
V z_2633 = default;
V A_2634 = default;
V B_2635 = default;
#line 1225 "platform"
src_2631 = (R.T(R.Get(fa_2619, KG.k_length)) ? fa_2619 : fb_2620);
#line 1225 "platform"
id_2632 = ((V)JsObject.New().P(KG.k_translate, ((V)"0")).P(KG.k_translatex, ((V)"0")).P(KG.k_translatey, ((V)"0")).P(KG.k_scale, ((V)"1")).P(KG.k_scalex, ((V)"1")).P(KG.k_scaley, ((V)"1")).P(KG.k_rotate, ((V)"0deg")).P(KG.k_blur, ((V)"0px")).P(KG.k_brightness, ((V)"1")).P(KG.k_grayscale, ((V)"0")).P(KG.k_opacity, ((V)"1")).P(KG.k_saturate, ((V)"1")).P(KG.k_contrast, ((V)"1")));
#line 1225 "platform"
z_2633 = R.CallM(src_2631, KG.k_map, ((V)R.Fn("", 1, (V _ath4104, V f_2636) => {
return ((V)JsObject.New().P(KG.k_n, R.Get(f_2636, KG.k_n)).P(KG.k_a, R.CallM(R.Get(f_2636, KG.k_a), KG.k_map, ((V)R.Fn("", 0, (V _ath4105) => {
V _t4106 = default;
return (R.T(_t4106 = R.GetI(id_2632, R.CallM(R.Get(f_2636, KG.k_n), KG.k_toLowerCase))) ? _t4106 : ((V)"0"));
})))));
})));
#line 1225 "platform"
A_2634 = (R.T(R.Get(fa_2619, KG.k_length)) ? fa_2619 : z_2633);
B_2635 = (R.T(R.Get(fb_2620, KG.k_length)) ? fb_2620 : z_2633);
#line 1225 "platform"
return R.Call(__interp_271, V.Undef, k_2613, R.CallM(R.CallM(A_2634, KG.k_map, ((V)R.Fn("", 1, (V _ath4107, V f_2637) => {
return R.Add(R.Add(R.Add(R.Get(f_2637, KG.k_n), ((V)"(")), R.CallM(R.Get(f_2637, KG.k_a), KG.k_join, ((V)","))), ((V)")"));
}))), KG.k_join, ((V)" ")), R.CallM(R.CallM(B_2635, KG.k_map, ((V)R.Fn("", 1, (V _ath4108, V f_2638) => {
return R.Add(R.Add(R.Add(R.Get(f_2638, KG.k_n), ((V)"(")), R.CallM(R.Get(f_2638, KG.k_a), KG.k_join, ((V)","))), ((V)")"));
}))), KG.k_join, ((V)" ")), t_2616);
}
#line 1226 "platform"
return (R.Lt(t_2616, ((V)(0.5D))) ? a_2614 : b_2615);
}
#line 1227 "platform"
na_2617 = R.Call(GL.c_parseFloat.Get(), V.Undef, a_2614);
nb_2618 = R.Call(GL.c_parseFloat.Get(), V.Undef, b_2615);
#line 1227 "platform"
if ((!R.T(R.Call(GL.c_isNaN.Get(), V.Undef, na_2617)) && !R.T(R.Call(GL.c_isNaN.Get(), V.Undef, nb_2618))))
{
V u_2639 = default;
#line 1227 "platform"
u_2639 = R.GetI((R.T(_t4109 = R.CallM(((V)R.Re("[a-z%]+$", "")), KG.k_exec, b_2615)) ? _t4109 : ((V)R.Arr(((V)"")))), ((V)0));
#line 1227 "platform"
return R.Add(R.Add(na_2617, R.Mul(R.Sub(nb_2618, na_2617), t_2616)), u_2639);
}
#line 1227 "platform"
return (R.Lt(t_2616, ((V)(0.5D))) ? a_2614 : b_2615);
return V.Undef;
}));
#line 1228 "platform"
__parseFns_272 = R.Ctor(R.Fn("__parseFns", 1, (V th4110, V s_2640) => {
V out_2641 = default;
V re_2642 = default;
V m_2643 = default;
#line 1228 "platform"
out_2641 = ((V)R.Arr());
#line 1228 "platform"
if ((!R.T(s_2640) || R.SEq(s_2640, ((V)"none"))))
{
#line 1228 "platform"
return out_2641;
}
#line 1228 "platform"
re_2642 = ((V)R.Re("([a-zA-Z-]+)\\(([^)]*)\\)", "g"));
#line 1228 "platform"
m_2643 = V.Undef;
#line 1228 "platform"
while (R.T((m_2643 = R.CallM(re_2642, KG.k_exec, s_2640))))
{
#line 1228 "platform"
R.CallM(out_2641, KG.k_push, ((V)JsObject.New().P(KG.k_n, R.GetI(m_2643, ((V)1))).P(KG.k_a, R.CallM(R.CallM(R.GetI(m_2643, ((V)2)), KG.k_split, ((V)R.Re("\\s*,\\s*|\\s+", ""))), KG.k_filter, GL.c_Boolean.Get()))));
}
#line 1228 "platform"
return out_2641;
return V.Undef;
}));
#line 1231 "platform"
__transitionVal_274 = R.Ctor(R.Fn("__transitionVal", 4, (V th4111, V e_2644, V cs_2645, V prop_2646, V cur_2647) => {
V _t4113 = default, _t4117 = default;
V tv_2648 = default;
V dur_2649 = default;
V delay_2650 = default;
V ease_2651 = default;
V match_2652 = default;
V m_2653 = default;
V s_2654 = default;
V now_2655 = default;
V S_2656 = default;
V t_2657 = default;
V v_2658 = default;
#line 1231 "platform"
tv_2648 = R.Get(cs_2645, KG.k_transition);
#line 1231 "platform"
if (((!R.T(tv_2648) || R.SEq(tv_2648, ((V)"none"))) || R.SEq(tv_2648, ((V)"all 0s ease 0s"))))
{
#line 1231 "platform"
return cur_2647;
}
#line 1231 "platform"
dur_2649 = ((V)0);
delay_2650 = ((V)0);
ease_2651 = ((V)"ease");
#line 1231 "platform"
match_2652 = V.False;
#line 1231 "platform"
{
foreach (V _it4112 in R.Iter(R.Call(__splitTop_148, V.Undef, tv_2648, ((V)","))))
{
V part_2659 = default;
part_2659 = _it4112;
{
V t_2660 = default;
V p_2661 = default;
#line 1231 "platform"
t_2660 = R.Call(__splitTop_148, V.Undef, part_2659, ((V)" "));
#line 1231 "platform"
p_2661 = (R.T(_t4113 = R.CallM(t_2660, KG.k_find, ((V)R.Fn("", 1, (V _ath4114, V x_2662) => {
V _t4115 = default;
return (R.T(_t4115 = R.CallM(((V)R.Re("^[a-z-]+$", "")), KG.k_test, x_2662)) ? V.Bool(!R.T(R.CallM(((V)R.Re("^(ease|linear|ease-in|ease-out|ease-in-out)$", "")), KG.k_test, x_2662))) : _t4115);
})))) ? _t4113 : ((V)"all"));
#line 1231 "platform"
if ((R.SEq(p_2661, prop_2646) || R.SEq(p_2661, ((V)"all"))))
{
V ts_2663 = default;
#line 1231 "platform"
match_2652 = V.True;
#line 1231 "platform"
ts_2663 = R.CallM(t_2660, KG.k_filter, ((V)R.Fn("", 1, (V _ath4116, V x_2664) => {
return R.CallM(((V)R.Re("^-?[\\d.]+m?s$", "")), KG.k_test, x_2664);
})));
#line 1231 "platform"
dur_2649 = R.Call(__parseTime_265, V.Undef, R.GetI(ts_2663, ((V)0)));
#line 1231 "platform"
delay_2650 = R.Call(__parseTime_265, V.Undef, R.GetI(ts_2663, ((V)1)));
#line 1231 "platform"
ease_2651 = (R.T(_t4117 = R.CallM(t_2660, KG.k_find, ((V)R.Fn("", 1, (V _ath4118, V x_2665) => {
return R.CallM(((V)R.Re("^(ease|linear|ease-in|ease-out|ease-in-out)$|^cubic-bezier", "")), KG.k_test, x_2665);
})))) ? _t4117 : ((V)"ease"));
}
}
}
}
#line 1232 "platform"
if ((!R.T(match_2652) || !R.Gt(dur_2649, ((V)0))))
{
#line 1232 "platform"
return cur_2647;
}
#line 1232 "platform"
m_2653 = R.CallM(__trState_273, KG.k_get, e_2644);
#line 1232 "platform"
if (!R.T(m_2653))
{
#line 1232 "platform"
m_2653 = ((V)JsObject.New());
#line 1232 "platform"
R.CallM(__trState_273, KG.k_set, e_2644, m_2653);
}
#line 1232 "platform"
s_2654 = R.GetI(m_2653, prop_2646);
#line 1232 "platform"
now_2655 = R.Call(__animTime_264, V.Undef);
#line 1233 "platform"
if (!R.T(s_2654))
{
#line 1233 "platform"
R.SetI(m_2653, prop_2646, ((V)JsObject.New().P(KG.k_from, cur_2647).P(KG.k_to, cur_2647).P(KG.k_start, R.Sub(now_2655, ((V)1000000))).P(KG.k_dur, dur_2649).P(KG.k_delay, delay_2650).P(KG.k_ease, ease_2651).P(KG.k_last, cur_2647)));
#line 1233 "platform"
return cur_2647;
}
#line 1234 "platform"
if (R.SNe(R.Get(s_2654, KG.k_to), cur_2647))
{
V shown_2666 = default;
#line 1234 "platform"
shown_2666 = R.Get(s_2654, KG.k_last);
#line 1234 "platform"
R.SetI(m_2653, prop_2646, ((V)JsObject.New().P(KG.k_from, shown_2666).P(KG.k_to, cur_2647).P(KG.k_start, now_2655).P(KG.k_dur, dur_2649).P(KG.k_delay, delay_2650).P(KG.k_ease, ease_2651).P(KG.k_last, shown_2666)));
}
#line 1235 "platform"
S_2656 = R.GetI(m_2653, prop_2646);
#line 1235 "platform"
t_2657 = R.Div(R.Sub(R.Sub(now_2655, R.Get(S_2656, KG.k_start)), R.Get(S_2656, KG.k_delay)), R.Get(S_2656, KG.k_dur));
#line 1235 "platform"
if (R.Ge(t_2657, ((V)1)))
{
#line 1235 "platform"
R.Set(S_2656, KG.k_last, R.Get(S_2656, KG.k_to));
#line 1235 "platform"
return R.Get(S_2656, KG.k_to);
}
#line 1235 "platform"
if (R.Lt(t_2657, ((V)0)))
{
#line 1235 "platform"
__anyAnim_259 = V.True;
#line 1235 "platform"
R.Set(S_2656, KG.k_last, R.Get(S_2656, KG.k_from));
#line 1235 "platform"
return R.Get(S_2656, KG.k_from);
}
#line 1235 "platform"
__anyAnim_259 = V.True;
#line 1235 "platform"
v_2658 = R.Call(__interp_271, V.Undef, prop_2646, R.Get(S_2656, KG.k_from), R.Get(S_2656, KG.k_to), R.Call(R.Call(__easeFn_269, V.Undef, R.Get(S_2656, KG.k_ease)), V.Undef, t_2657));
#line 1235 "platform"
R.Set(S_2656, KG.k_last, v_2658);
#line 1235 "platform"
return v_2658;
return V.Undef;
}));
#line 1237 "platform"
__rr_275 = R.Ctor(R.Fn("__rr", 1, (V th4119, V b_2667) => {
V _t4121 = default, _t4122 = default, _t4124 = default;
V cs_2668 = default;
V w_2669 = default;
V h_2670 = default;
V r_2671 = default;
V f_2672 = default;
V chk_2673 = default;
#line 1237 "platform"
cs_2668 = R.Get(b_2667, KG.k_cs);
#line 1237 "platform"
w_2669 = R.Get(b_2667, KG.k_bw);
h_2670 = R.Get(b_2667, KG.k_bh);
#line 1237 "platform"
r_2671 = ((V)R.Arr());
#line 1237 "platform"
{
foreach (V _it4120 in R.Iter(((V)R.Arr(((V)"top-left"), ((V)"top-right"), ((V)"bottom-right"), ((V)"bottom-left")))))
{
V c_2674 = default;
c_2674 = _it4120;
{
V v_2675 = default;
V p_2676 = default;
V rx_2677 = default;
V ry_2678 = default;
#line 1237 "platform"
v_2675 = (R.T(_t4121 = R.GetI(cs_2668, R.Add(R.Add(((V)"border-"), c_2674), ((V)"-radius")))) ? _t4121 : ((V)"0"));
#line 1237 "platform"
p_2676 = R.Call(__splitTop_148, V.Undef, v_2675, ((V)" "));
#line 1237 "platform"
rx_2677 = R.Call(__px_195, V.Undef, R.GetI(p_2676, ((V)0)), ((V)JsObject.New().P(KG.k_pct, w_2669).P(KG.k_fs, R.Get(cs_2668, KG.k___fs))));
ry_2678 = R.Call(__px_195, V.Undef, (R.T(_t4122 = R.GetI(p_2676, ((V)1))) ? _t4122 : R.GetI(p_2676, ((V)0))), ((V)JsObject.New().P(KG.k_pct, h_2670).P(KG.k_fs, R.Get(cs_2668, KG.k___fs))));
#line 1237 "platform"
R.CallM(r_2671, KG.k_push, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), rx_2677), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), ry_2678));
}
}
}
#line 1238 "platform"
f_2672 = ((V)1);
#line 1238 "platform"
chk_2673 = ((V)R.Fn("chk", 3, (V _ath4123, V a_2679, V bb_2680, V len_2681) => {
#line 1238 "platform"
if ((R.Gt(R.Add(a_2679, bb_2680), len_2681) && R.Gt(R.Add(a_2679, bb_2680), ((V)0))))
{
#line 1238 "platform"
f_2672 = R.CallM(GL.c_Math.Get(), KG.k_min, f_2672, R.Div(len_2681, R.Add(a_2679, bb_2680)));
}
return V.Undef;
}));
#line 1238 "platform"
R.Call(chk_2673, V.Undef, R.GetI(r_2671, ((V)0)), R.GetI(r_2671, ((V)2)), w_2669);
#line 1238 "platform"
R.Call(chk_2673, V.Undef, R.GetI(r_2671, ((V)4)), R.GetI(r_2671, ((V)6)), w_2669);
#line 1238 "platform"
R.Call(chk_2673, V.Undef, R.GetI(r_2671, ((V)1)), R.GetI(r_2671, ((V)7)), h_2670);
#line 1238 "platform"
R.Call(chk_2673, V.Undef, R.GetI(r_2671, ((V)3)), R.GetI(r_2671, ((V)5)), h_2670);
#line 1238 "platform"
if (R.Lt(f_2672, ((V)1)))
{
#line 1238 "platform"
{
V i_2682 = default;
i_2682 = ((V)0);
for (; R.Lt(i_2682, ((V)8)); R.PostInc(ref i_2682, 1))
{
#line 1238 "platform"
R.SetI(r_2671, _t4124 = i_2682, R.Mul(R.GetI(r_2671, _t4124), f_2672));
}
}
}
#line 1238 "platform"
return r_2671;
return V.Undef;
}));
#line 1239 "platform"
__rrPath_276 = R.Ctor(R.Fn("__rrPath", 6, (V th4125, V c_2683, V x_2684, V y_2685, V w_2686, V h_2687, V r_2688) => {
V _t4127 = default, _t4130 = default, _t4131 = default, _t4132 = default, _t4133 = default, _t4134 = default, _t4135 = default, _t4136 = default, _t4137 = default;
V k_2689 = default;
V tlx_2690 = default;
V tly_2691 = default;
V trx_2692 = default;
V tryy_2693 = default;
V brx_2694 = default;
V bry_2695 = default;
V blx_2696 = default;
V bly_2697 = default;
#line 1239 "platform"
R.CallM(c_2683, KG.k_beginPath);
#line 1239 "platform"
if ((!R.T(r_2688) || R.T(R.CallM(r_2688, KG.k_every, ((V)R.Fn("", 1, (V _ath4126, V v_2698) => {
return V.Bool(R.Le(v_2698, ((V)0)));
}))))))
{
#line 1239 "platform"
R.CallM(c_2683, KG.k_rect, x_2684, y_2685, w_2686, h_2687);
#line 1239 "platform"
return V.Undef;
}
#line 1239 "platform"
w_2686 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), w_2686);
#line 1239 "platform"
h_2687 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), h_2687);
#line 1240 "platform"
k_2689 = ((V)(0.5522847498D));
#line 1240 "platform"
_t4127 = R.CallM(r_2688, KG.k_map, ((V)R.Fn("", 1, (V _ath4128, V v_2699) => {
return R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), v_2699);
})));
var _a4129 = R.ToArr(_t4127);
_t4130 = _a4129.At(0);
tlx_2690 = _t4130;
_t4131 = _a4129.At(1);
tly_2691 = _t4131;
_t4132 = _a4129.At(2);
trx_2692 = _t4132;
_t4133 = _a4129.At(3);
tryy_2693 = _t4133;
_t4134 = _a4129.At(4);
brx_2694 = _t4134;
_t4135 = _a4129.At(5);
bry_2695 = _t4135;
_t4136 = _a4129.At(6);
blx_2696 = _t4136;
_t4137 = _a4129.At(7);
bly_2697 = _t4137;
#line 1241 "platform"
R.CallM(c_2683, KG.k_moveTo, R.Add(x_2684, tlx_2690), y_2685);
#line 1241 "platform"
R.CallM(c_2683, KG.k_lineTo, R.Sub(R.Add(x_2684, w_2686), trx_2692), y_2685);
#line 1241 "platform"
if ((R.Gt(trx_2692, ((V)0)) || R.Gt(tryy_2693, ((V)0))))
{
#line 1241 "platform"
R.CallMN(c_2683, KG.k_bezierCurveTo, R.Add(R.Sub(R.Add(x_2684, w_2686), trx_2692), R.Mul(trx_2692, k_2689)), y_2685, R.Add(x_2684, w_2686), R.Sub(R.Add(y_2685, tryy_2693), R.Mul(tryy_2693, k_2689)), R.Add(x_2684, w_2686), R.Add(y_2685, tryy_2693));
}
#line 1241 "platform"
R.CallM(c_2683, KG.k_lineTo, R.Add(x_2684, w_2686), R.Sub(R.Add(y_2685, h_2687), bry_2695));
#line 1241 "platform"
if ((R.Gt(brx_2694, ((V)0)) || R.Gt(bry_2695, ((V)0))))
{
#line 1241 "platform"
R.CallMN(c_2683, KG.k_bezierCurveTo, R.Add(x_2684, w_2686), R.Add(R.Sub(R.Add(y_2685, h_2687), bry_2695), R.Mul(bry_2695, k_2689)), R.Add(R.Sub(R.Add(x_2684, w_2686), brx_2694), R.Mul(brx_2694, k_2689)), R.Add(y_2685, h_2687), R.Sub(R.Add(x_2684, w_2686), brx_2694), R.Add(y_2685, h_2687));
}
#line 1241 "platform"
R.CallM(c_2683, KG.k_lineTo, R.Add(x_2684, blx_2696), R.Add(y_2685, h_2687));
#line 1241 "platform"
if ((R.Gt(blx_2696, ((V)0)) || R.Gt(bly_2697, ((V)0))))
{
#line 1241 "platform"
R.CallMN(c_2683, KG.k_bezierCurveTo, R.Sub(R.Add(x_2684, blx_2696), R.Mul(blx_2696, k_2689)), R.Add(y_2685, h_2687), x_2684, R.Add(R.Sub(R.Add(y_2685, h_2687), bly_2697), R.Mul(bly_2697, k_2689)), x_2684, R.Sub(R.Add(y_2685, h_2687), bly_2697));
}
#line 1241 "platform"
R.CallM(c_2683, KG.k_lineTo, x_2684, R.Add(y_2685, tly_2691));
#line 1241 "platform"
if ((R.Gt(tlx_2690, ((V)0)) || R.Gt(tly_2691, ((V)0))))
{
#line 1241 "platform"
R.CallMN(c_2683, KG.k_bezierCurveTo, x_2684, R.Sub(R.Add(y_2685, tly_2691), R.Mul(tly_2691, k_2689)), R.Sub(R.Add(x_2684, tlx_2690), R.Mul(tlx_2690, k_2689)), y_2685, R.Add(x_2684, tlx_2690), y_2685);
}
#line 1241 "platform"
R.CallM(c_2683, KG.k_closePath);
return V.Undef;
}));
#line 1242 "platform"
__rrAppend_277 = R.Ctor(R.Fn("__rrAppend", 6, (V th4138, V c_2700, V x_2701, V y_2702, V w_2703, V h_2704, V r_2705) => {
V _t4139 = default, _t4142 = default, _t4143 = default, _t4144 = default, _t4145 = default, _t4146 = default, _t4147 = default, _t4148 = default, _t4149 = default;
V k_2706 = default;
V tlx_2707 = default;
V tly_2708 = default;
V trx_2709 = default;
V tryy_2710 = default;
V brx_2711 = default;
V bry_2712 = default;
V blx_2713 = default;
V bly_2714 = default;
#line 1242 "platform"
k_2706 = ((V)(0.5522847498D));
#line 1242 "platform"
_t4139 = R.CallM(r_2705, KG.k_map, ((V)R.Fn("", 1, (V _ath4140, V v_2715) => {
return R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), v_2715);
})));
var _a4141 = R.ToArr(_t4139);
_t4142 = _a4141.At(0);
tlx_2707 = _t4142;
_t4143 = _a4141.At(1);
tly_2708 = _t4143;
_t4144 = _a4141.At(2);
trx_2709 = _t4144;
_t4145 = _a4141.At(3);
tryy_2710 = _t4145;
_t4146 = _a4141.At(4);
brx_2711 = _t4146;
_t4147 = _a4141.At(5);
bry_2712 = _t4147;
_t4148 = _a4141.At(6);
blx_2713 = _t4148;
_t4149 = _a4141.At(7);
bly_2714 = _t4149;
#line 1242 "platform"
R.CallM(c_2700, KG.k_moveTo, R.Add(x_2701, tlx_2707), y_2702);
#line 1242 "platform"
R.CallM(c_2700, KG.k_lineTo, R.Sub(R.Add(x_2701, w_2703), trx_2709), y_2702);
#line 1242 "platform"
R.CallMN(c_2700, KG.k_bezierCurveTo, R.Add(R.Sub(R.Add(x_2701, w_2703), trx_2709), R.Mul(trx_2709, k_2706)), y_2702, R.Add(x_2701, w_2703), R.Sub(R.Add(y_2702, tryy_2710), R.Mul(tryy_2710, k_2706)), R.Add(x_2701, w_2703), R.Add(y_2702, tryy_2710));
#line 1242 "platform"
R.CallM(c_2700, KG.k_lineTo, R.Add(x_2701, w_2703), R.Sub(R.Add(y_2702, h_2704), bry_2712));
#line 1242 "platform"
R.CallMN(c_2700, KG.k_bezierCurveTo, R.Add(x_2701, w_2703), R.Add(R.Sub(R.Add(y_2702, h_2704), bry_2712), R.Mul(bry_2712, k_2706)), R.Add(R.Sub(R.Add(x_2701, w_2703), brx_2711), R.Mul(brx_2711, k_2706)), R.Add(y_2702, h_2704), R.Sub(R.Add(x_2701, w_2703), brx_2711), R.Add(y_2702, h_2704));
#line 1242 "platform"
R.CallM(c_2700, KG.k_lineTo, R.Add(x_2701, blx_2713), R.Add(y_2702, h_2704));
#line 1242 "platform"
R.CallMN(c_2700, KG.k_bezierCurveTo, R.Sub(R.Add(x_2701, blx_2713), R.Mul(blx_2713, k_2706)), R.Add(y_2702, h_2704), x_2701, R.Add(R.Sub(R.Add(y_2702, h_2704), bly_2714), R.Mul(bly_2714, k_2706)), x_2701, R.Sub(R.Add(y_2702, h_2704), bly_2714));
#line 1242 "platform"
R.CallM(c_2700, KG.k_lineTo, x_2701, R.Add(y_2702, tly_2708));
#line 1242 "platform"
R.CallMN(c_2700, KG.k_bezierCurveTo, x_2701, R.Sub(R.Add(y_2702, tly_2708), R.Mul(tly_2708, k_2706)), R.Sub(R.Add(x_2701, tlx_2707), R.Mul(tlx_2707, k_2706)), y_2702, R.Add(x_2701, tlx_2707), y_2702);
#line 1242 "platform"
R.CallM(c_2700, KG.k_closePath);
return V.Undef;
}));
#line 1243 "platform"
__shrinkR_278 = R.Ctor(R.Fn("__shrinkR", 5, (V th4150, V r_2716, V t_2717, V ri_2718, V b_2719, V l_2720) => {
#line 1243 "platform"
return ((V)R.Arr(R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2716, ((V)0)), l_2720)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2716, ((V)1)), t_2717)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2716, ((V)2)), ri_2718)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2716, ((V)3)), t_2717)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2716, ((V)4)), ri_2718)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2716, ((V)5)), b_2719)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2716, ((V)6)), l_2720)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.GetI(r_2716, ((V)7)), b_2719))));
return V.Undef;
}));
#line 1244 "platform"
__expandR_279 = R.Ctor(R.Fn("__expandR", 2, (V th4151, V r_2721, V s_2722) => {
#line 1244 "platform"
return R.CallM(r_2721, KG.k_map, ((V)R.Fn("", 1, (V _ath4152, V v_2723) => {
return (R.Gt(v_2723, ((V)0)) ? R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Add(v_2723, s_2722)) : ((V)0));
})));
return V.Undef;
}));
#line 1245 "platform"
__shadows_280 = R.Ctor(R.Fn("__shadows", 1, (V th4153, V v_2724) => {
#line 1245 "platform"
if ((!R.T(v_2724) || R.SEq(v_2724, ((V)"none"))))
{
#line 1245 "platform"
return ((V)R.Arr());
}
#line 1245 "platform"
return R.CallM(R.Call(__splitTop_148, V.Undef, v_2724, ((V)",")), KG.k_map, ((V)R.Fn("", 1, (V _ath4154, V s_2725) => {
V _t4156 = default, _t4157 = default, _t4158 = default, _t4159 = default, _t4160 = default;
V t_2726 = default;
V inset_2727 = default;
V col_2728 = default;
V nums_2729 = default;
#line 1245 "platform"
t_2726 = R.Call(__splitTop_148, V.Undef, s_2725, ((V)" "));
#line 1245 "platform"
inset_2727 = V.False;
col_2728 = V.Null;
#line 1245 "platform"
nums_2729 = ((V)R.Arr());
#line 1245 "platform"
{
foreach (V _it4155 in R.Iter(t_2726))
{
V x_2730 = default;
x_2730 = _it4155;
{
#line 1245 "platform"
if (R.SEq(x_2730, ((V)"inset")))
{
#line 1245 "platform"
inset_2727 = V.True;
}
else
{
#line 1245 "platform"
if ((R.T(R.CallM(((V)R.Re("^-?[\\d.]+(px|em)?$", "")), KG.k_test, x_2730)) || R.SEq(x_2730, ((V)"0"))))
{
#line 1245 "platform"
R.CallM(nums_2729, KG.k_push, x_2730);
}
else
{
#line 1245 "platform"
col_2728 = x_2730;
}
}
}
}
}
#line 1245 "platform"
return ((V)JsObject.New().P(KG.k_inset, inset_2727).P(KG.k_ox, (R.T(_t4156 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(nums_2729, ((V)0)))) ? _t4156 : ((V)0))).P(KG.k_oy, (R.T(_t4157 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(nums_2729, ((V)1)))) ? _t4157 : ((V)0))).P(KG.k_blur, (R.T(_t4158 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(nums_2729, ((V)2)))) ? _t4158 : ((V)0))).P(KG.k_spread, (R.T(_t4159 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(nums_2729, ((V)3)))) ? _t4159 : ((V)0))).P(KG.k_col, (R.T(_t4160 = col_2728) ? _t4160 : ((V)"rgba(0,0,0,1)"))));
return V.Undef;
})));
return V.Undef;
}));
#line 1246 "platform"
__gradStops_281 = R.Ctor(R.Fn("__gradStops", 4, (V th4161, V c_2731, V g_2732, V parts_2733, V len_2734) => {
V stops_2735 = default;
V last_2736 = default;
#line 1246 "platform"
stops_2735 = ((V)R.Arr());
#line 1246 "platform"
{
foreach (V _it4162 in R.Iter(parts_2733))
{
V p_2737 = default;
p_2737 = _it4162;
{
V t_2738 = default;
V col_2739 = default;
V pos_2740 = default;
#line 1246 "platform"
t_2738 = R.Call(__splitTop_148, V.Undef, p_2737, ((V)" "));
#line 1246 "platform"
if (!R.T(R.Get(t_2738, KG.k_length)))
{
#line 1246 "platform"
continue;
}
#line 1246 "platform"
col_2739 = R.GetI(t_2738, ((V)0));
#line 1246 "platform"
pos_2740 = R.CallM(R.CallM(t_2738, KG.k_slice, ((V)1)), KG.k_map, ((V)R.Fn("", 1, (V _ath4163, V x_2741) => {
return (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, x_2741)) ? R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, x_2741), ((V)100)) : R.Div(R.Call(__px_195, V.Undef, x_2741, ((V)JsObject.New().P(KG.k_pct, len_2734).P(KG.k_fs, ((V)16)))), len_2734));
})));
#line 1246 "platform"
if (!R.T(R.Call(__parseColor_38, V.Undef, col_2739)))
{
#line 1246 "platform"
continue;
}
#line 1246 "platform"
if (R.SEq(R.Get(pos_2740, KG.k_length), ((V)0)))
{
#line 1246 "platform"
R.CallM(stops_2735, KG.k_push, ((V)JsObject.New().P(KG.k_col, col_2739).P(KG.k_pos, V.Null)));
}
else
{
#line 1246 "platform"
{
foreach (V _it4164 in R.Iter(pos_2740))
{
V q_2742 = default;
q_2742 = _it4164;
{
#line 1246 "platform"
R.CallM(stops_2735, KG.k_push, ((V)JsObject.New().P(KG.k_col, col_2739).P(KG.k_pos, q_2742)));
}
}
}
}
}
}
}
#line 1247 "platform"
if (!R.T(R.Get(stops_2735, KG.k_length)))
{
#line 1247 "platform"
return V.Undef;
}
#line 1247 "platform"
if ((R.Get(R.GetI(stops_2735, ((V)0)), KG.k_pos)).IsNullish)
{
#line 1247 "platform"
R.Set(R.GetI(stops_2735, ((V)0)), KG.k_pos, ((V)0));
}
#line 1247 "platform"
if ((R.Get(R.GetI(stops_2735, R.Sub(R.Get(stops_2735, KG.k_length), ((V)1))), KG.k_pos)).IsNullish)
{
#line 1247 "platform"
R.Set(R.GetI(stops_2735, R.Sub(R.Get(stops_2735, KG.k_length), ((V)1))), KG.k_pos, ((V)1));
}
#line 1247 "platform"
last_2736 = ((V)0);
#line 1247 "platform"
{
V i_2743 = default;
i_2743 = ((V)0);
for (; R.Lt(i_2743, R.Get(stops_2735, KG.k_length)); R.PostInc(ref i_2743, 1))
{
#line 1247 "platform"
if (!(R.Get(R.GetI(stops_2735, i_2743), KG.k_pos)).IsNullish)
{
#line 1247 "platform"
R.Set(R.GetI(stops_2735, i_2743), KG.k_pos, R.CallM(GL.c_Math.Get(), KG.k_max, last_2736, R.Get(R.GetI(stops_2735, i_2743), KG.k_pos)));
#line 1247 "platform"
last_2736 = R.Get(R.GetI(stops_2735, i_2743), KG.k_pos);
}
else
{
V j_2744 = default;
V a_2745 = default;
V b_2746 = default;
#line 1247 "platform"
j_2744 = i_2743;
#line 1247 "platform"
while ((R.Get(R.GetI(stops_2735, j_2744), KG.k_pos)).IsNullish)
{
#line 1247 "platform"
R.PostInc(ref j_2744, 1);
}
#line 1247 "platform"
a_2745 = R.Get(R.GetI(stops_2735, R.Sub(i_2743, ((V)1))), KG.k_pos);
b_2746 = R.Get(R.GetI(stops_2735, j_2744), KG.k_pos);
#line 1247 "platform"
{
V k_2747 = default;
k_2747 = i_2743;
for (; R.Lt(k_2747, j_2744); R.PostInc(ref k_2747, 1))
{
#line 1247 "platform"
R.Set(R.GetI(stops_2735, k_2747), KG.k_pos, R.Add(a_2745, R.Div(R.Mul(R.Sub(b_2746, a_2745), R.Add(R.Sub(k_2747, i_2743), ((V)1))), R.Add(R.Sub(j_2744, i_2743), ((V)1)))));
}
}
#line 1247 "platform"
i_2743 = R.Sub(j_2744, ((V)1));
}
}
}
#line 1248 "platform"
{
foreach (V _it4165 in R.Iter(stops_2735))
{
V s_2748 = default;
s_2748 = _it4165;
{
#line 1248 "platform"
R.CallM(g_2732, KG.k_addColorStop, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), R.Get(s_2748, KG.k_pos))), R.Get(s_2748, KG.k_col));
}
}
}
return V.Undef;
}));
#line 1249 "platform"
__paintGradient_282 = R.Ctor(R.Fn("__paintGradient", 6, (V th4166, V c_2749, V img_2750, V x_2751, V y_2752, V w_2753, V h_2754) => {
V _t4169 = default;
V m_2755 = default;
V kind_2756 = default;
V parts_2757 = default;
V g_2758 = default;
#line 1249 "platform"
m_2755 = R.CallM(((V)R.Re("^(repeating-)?(linear|radial|conic)-gradient\\((.*)\\)$", "s")), KG.k_exec, R.CallM(img_2750, KG.k_trim));
#line 1249 "platform"
if (!R.T(m_2755))
{
#line 1249 "platform"
return V.Undef;
}
#line 1249 "platform"
kind_2756 = R.GetI(m_2755, ((V)2));
#line 1249 "platform"
parts_2757 = R.Call(__splitTop_148, V.Undef, R.GetI(m_2755, ((V)3)), ((V)","));
#line 1249 "platform"
g_2758 = V.Undef;
#line 1250 "platform"
if (R.SEq(kind_2756, ((V)"linear")))
{
V ang_2759 = default;
V f_2760 = default;
V sx_2761 = default;
V sy_2762 = default;
V L_2763 = default;
V cx_2764 = default;
V cy_2765 = default;
#line 1250 "platform"
ang_2759 = R.Get(GL.c_Math.Get(), KG.k_PI);
#line 1250 "platform"
f_2760 = R.CallM(R.GetI(parts_2757, ((V)0)), KG.k_trim);
#line 1250 "platform"
if (R.T(R.CallM(((V)R.Re("^-?[\\d.]+(deg|rad|turn|grad)$", "")), KG.k_test, f_2760)))
{
V n_2766 = default;
#line 1250 "platform"
n_2766 = R.Call(GL.c_parseFloat.Get(), V.Undef, f_2760);
#line 1250 "platform"
ang_2759 = (R.T(R.CallM(f_2760, KG.k_endsWith, ((V)"rad"))) ? n_2766 : (R.T(R.CallM(f_2760, KG.k_endsWith, ((V)"turn"))) ? R.Mul(R.Mul(n_2766, ((V)2)), R.Get(GL.c_Math.Get(), KG.k_PI)) : (R.T(R.CallM(f_2760, KG.k_endsWith, ((V)"grad"))) ? R.Div(R.Mul(n_2766, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)200)) : R.Div(R.Mul(n_2766, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180)))));
#line 1250 "platform"
R.CallM(parts_2757, KG.k_shift);
}
else
{
#line 1250 "platform"
if (R.T(R.CallM(f_2760, KG.k_startsWith, ((V)"to "))))
{
V d_2767 = default;
V has_2768 = default;
#line 1250 "platform"
d_2767 = R.CallM(R.CallM(R.CallM(f_2760, KG.k_slice, ((V)3)), KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")));
#line 1250 "platform"
has_2768 = ((V)R.Fn("has", 1, (V _ath4167, V s_2769) => {
return V.Bool(R.Ge(R.CallM(d_2767, KG.k_indexOf, s_2769), ((V)0)));
}));
#line 1250 "platform"
if (R.SEq(R.Get(d_2767, KG.k_length), ((V)1)))
{
#line 1250 "platform"
ang_2759 = R.GetI(((V)JsObject.New().P(KG.k_top, ((V)0)).P(KG.k_right, R.Div(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2))).P(KG.k_bottom, R.Get(GL.c_Math.Get(), KG.k_PI)).P(KG.k_left, R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)(1.5D))))), R.GetI(d_2767, ((V)0)));
}
else
{
V ax_2770 = default;
V ay_2771 = default;
#line 1250 "platform"
ax_2770 = (R.T(R.Call(has_2768, V.Undef, ((V)"right"))) ? ((V)1) : ((V)(-1)));
ay_2771 = (R.T(R.Call(has_2768, V.Undef, ((V)"bottom"))) ? ((V)1) : ((V)(-1)));
#line 1250 "platform"
ang_2759 = R.CallM(GL.c_Math.Get(), KG.k_atan2, R.Mul(ax_2770, h_2754), R.Mul(R.Neg(ay_2771), w_2753));
#line 1250 "platform"
ang_2759 = R.CallM(GL.c_Math.Get(), KG.k_atan2, R.Mul(ax_2770, h_2754), R.Mul(R.Neg(ay_2771), w_2753));
#line 1250 "platform"
ang_2759 = R.CallM(GL.c_Math.Get(), KG.k_atan2, R.Div(ax_2770, w_2753), R.Div(R.Neg(ay_2771), h_2754));
}
#line 1250 "platform"
R.CallM(parts_2757, KG.k_shift);
}
}
#line 1251 "platform"
sx_2761 = R.CallM(GL.c_Math.Get(), KG.k_sin, ang_2759);
sy_2762 = R.Neg(R.CallM(GL.c_Math.Get(), KG.k_cos, ang_2759));
#line 1251 "platform"
L_2763 = R.Add(R.CallM(GL.c_Math.Get(), KG.k_abs, R.Mul(w_2753, R.CallM(GL.c_Math.Get(), KG.k_sin, ang_2759))), R.CallM(GL.c_Math.Get(), KG.k_abs, R.Mul(h_2754, R.CallM(GL.c_Math.Get(), KG.k_cos, ang_2759))));
#line 1251 "platform"
cx_2764 = R.Add(x_2751, R.Div(w_2753, ((V)2)));
cy_2765 = R.Add(y_2752, R.Div(h_2754, ((V)2)));
#line 1251 "platform"
g_2758 = R.CallM(c_2749, KG.k_createLinearGradient, R.Sub(cx_2764, R.Div(R.Mul(sx_2761, L_2763), ((V)2))), R.Sub(cy_2765, R.Div(R.Mul(sy_2762, L_2763), ((V)2))), R.Add(cx_2764, R.Div(R.Mul(sx_2761, L_2763), ((V)2))), R.Add(cy_2765, R.Div(R.Mul(sy_2762, L_2763), ((V)2))));
#line 1251 "platform"
R.Call(__gradStops_281, V.Undef, c_2749, g_2758, parts_2757, L_2763);
#line 1251 "platform"
R.Set(c_2749, KG.k_fillStyle, g_2758);
#line 1251 "platform"
R.CallM(c_2749, KG.k_fillRect, x_2751, y_2752, w_2753, h_2754);
#line 1251 "platform"
return V.Undef;
}
#line 1252 "platform"
if (R.SEq(kind_2756, ((V)"radial")))
{
V shape_2772 = default;
V size_2773 = default;
V px_2774 = default;
V py_2775 = default;
V rx0_2776 = default;
V ry0_2777 = default;
V f_2778 = default;
V cx_2779 = default;
V cy_2780 = default;
V dl_2781 = default;
V dr_2782 = default;
V dt_2783 = default;
V db_2784 = default;
V rx_2785 = default;
V ry_2786 = default;
#line 1252 "platform"
shape_2772 = ((V)"ellipse");
size_2773 = ((V)"farthest-corner");
px_2774 = ((V)(0.5D));
py_2775 = ((V)(0.5D));
#line 1252 "platform"
rx0_2776 = V.Null;
ry0_2777 = V.Null;
#line 1252 "platform"
f_2778 = R.CallM(R.GetI(parts_2757, ((V)0)), KG.k_trim);
#line 1252 "platform"
if (!R.T(R.Call(__parseColor_38, V.Undef, R.GetI(R.Call(__splitTop_148, V.Undef, f_2778, ((V)" ")), ((V)0)))))
{
V at_2787 = default;
V pre_2788 = default;
#line 1252 "platform"
R.CallM(parts_2757, KG.k_shift);
#line 1252 "platform"
at_2787 = R.CallM(f_2778, KG.k_split, ((V)R.Re("\\bat\\b", "")));
#line 1252 "platform"
pre_2788 = R.CallM(R.GetI(at_2787, ((V)0)), KG.k_trim);
#line 1252 "platform"
if (R.T(pre_2788))
{
#line 1252 "platform"
{
foreach (V _it4168 in R.Iter(R.CallM(pre_2788, KG.k_split, ((V)R.Re("\\s+", "")))))
{
V t_2789 = default;
t_2789 = _it4168;
{
#line 1252 "platform"
if ((R.SEq(t_2789, ((V)"circle")) || R.SEq(t_2789, ((V)"ellipse"))))
{
#line 1252 "platform"
shape_2772 = t_2789;
}
else
{
#line 1252 "platform"
if (R.T(R.CallM(((V)R.Re("^(closest|farthest)-(side|corner)$", "")), KG.k_test, t_2789)))
{
#line 1252 "platform"
size_2773 = t_2789;
}
else
{
#line 1252 "platform"
if (R.T(R.CallM(((V)R.Re("^[\\d.]", "")), KG.k_test, t_2789)))
{
#line 1252 "platform"
if ((rx0_2776).IsNullish)
{
#line 1252 "platform"
rx0_2776 = t_2789;
}
else
{
#line 1252 "platform"
ry0_2777 = t_2789;
}
}
}
}
}
}
}
}
#line 1253 "platform"
if (R.T(R.GetI(at_2787, ((V)1))))
{
V p_2790 = default;
V kw_2791 = default;
V v0_2792 = default;
V v1_2793 = default;
V pv_2794 = default;
#line 1253 "platform"
p_2790 = R.CallM(R.CallM(R.GetI(at_2787, ((V)1)), KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")));
#line 1253 "platform"
kw_2791 = ((V)JsObject.New().P(KG.k_left, ((V)0)).P(KG.k_center, ((V)(0.5D))).P(KG.k_right, ((V)1)).P(KG.k_top, ((V)0)).P(KG.k_bottom, ((V)1)));
#line 1253 "platform"
v0_2792 = R.GetI(p_2790, ((V)0));
v1_2793 = (R.T(_t4169 = R.GetI(p_2790, ((V)1))) ? _t4169 : ((V)"center"));
#line 1253 "platform"
pv_2794 = ((V)R.Fn("pv", 2, (V _ath4170, V v_2795, V dim_2796) => {
return (!(R.GetI(kw_2791, v_2795)).IsUndef ? R.GetI(kw_2791, v_2795) : (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, v_2795)) ? R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, v_2795), ((V)100)) : R.Div(R.Call(__px_195, V.Undef, v_2795, ((V)JsObject.New().P(KG.k_pct, dim_2796).P(KG.k_fs, ((V)16)))), dim_2796)));
}));
#line 1253 "platform"
if ((R.SEq(v0_2792, ((V)"top")) || R.SEq(v0_2792, ((V)"bottom"))))
{
#line 1253 "platform"
py_2775 = R.Call(pv_2794, V.Undef, v0_2792, h_2754);
#line 1253 "platform"
px_2774 = R.Call(pv_2794, V.Undef, v1_2793, w_2753);
}
else
{
#line 1253 "platform"
px_2774 = R.Call(pv_2794, V.Undef, v0_2792, w_2753);
#line 1253 "platform"
py_2775 = R.Call(pv_2794, V.Undef, v1_2793, h_2754);
}
}
}
#line 1254 "platform"
cx_2779 = R.Add(x_2751, R.Mul(px_2774, w_2753));
cy_2780 = R.Add(y_2752, R.Mul(py_2775, h_2754));
#line 1254 "platform"
dl_2781 = R.Sub(cx_2779, x_2751);
dr_2782 = R.Sub(R.Add(x_2751, w_2753), cx_2779);
dt_2783 = R.Sub(cy_2780, y_2752);
db_2784 = R.Sub(R.Add(y_2752, h_2754), cy_2780);
#line 1254 "platform"
rx_2785 = V.Undef;
ry_2786 = V.Undef;
#line 1255 "platform"
if (!(rx0_2776).IsNullish)
{
#line 1255 "platform"
rx_2785 = (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, rx0_2776)) ? R.Mul(R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, rx0_2776), ((V)100)), w_2753) : R.Call(GL.c_parseFloat.Get(), V.Undef, rx0_2776));
#line 1255 "platform"
ry_2786 = (!(ry0_2777).IsNullish ? (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, ry0_2777)) ? R.Mul(R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, ry0_2777), ((V)100)), h_2754) : R.Call(GL.c_parseFloat.Get(), V.Undef, ry0_2777)) : rx_2785);
}
else
{
#line 1256 "platform"
if (R.SEq(shape_2772, ((V)"circle")))
{
V cs_2797 = default;
V ss_2798 = default;
#line 1256 "platform"
cs_2797 = ((V)R.Arr(R.CallM(GL.c_Math.Get(), KG.k_hypot, dl_2781, dt_2783), R.CallM(GL.c_Math.Get(), KG.k_hypot, dr_2782, dt_2783), R.CallM(GL.c_Math.Get(), KG.k_hypot, dl_2781, db_2784), R.CallM(GL.c_Math.Get(), KG.k_hypot, dr_2782, db_2784)));
#line 1256 "platform"
ss_2798 = ((V)R.Arr(dl_2781, dr_2782, dt_2783, db_2784));
#line 1256 "platform"
rx_2785 = (ry_2786 = (R.SEq(size_2773, ((V)"closest-side")) ? R.CallMA(GL.c_Math.Get(), KG.k_min, R.ArgsSpread(R.Sp(ss_2798))) : (R.SEq(size_2773, ((V)"farthest-side")) ? R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Sp(ss_2798))) : (R.SEq(size_2773, ((V)"closest-corner")) ? R.CallMA(GL.c_Math.Get(), KG.k_min, R.ArgsSpread(R.Sp(cs_2797))) : R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Sp(cs_2797)))))));
}
else
{
V sx_2799 = default;
V sy_2800 = default;
#line 1257 "platform"
sx_2799 = (R.SEq(R.CallM(size_2773, KG.k_indexOf, ((V)"closest")), ((V)0)) ? R.CallM(GL.c_Math.Get(), KG.k_min, dl_2781, dr_2782) : R.CallM(GL.c_Math.Get(), KG.k_max, dl_2781, dr_2782));
sy_2800 = (R.SEq(R.CallM(size_2773, KG.k_indexOf, ((V)"closest")), ((V)0)) ? R.CallM(GL.c_Math.Get(), KG.k_min, dt_2783, db_2784) : R.CallM(GL.c_Math.Get(), KG.k_max, dt_2783, db_2784));
#line 1257 "platform"
if (R.T(R.CallM(size_2773, KG.k_endsWith, ((V)"side"))))
{
#line 1257 "platform"
rx_2785 = sx_2799;
#line 1257 "platform"
ry_2786 = sy_2800;
}
else
{
#line 1257 "platform"
rx_2785 = R.Mul(sx_2799, R.Get(GL.c_Math.Get(), KG.k_SQRT2));
#line 1257 "platform"
ry_2786 = R.Mul(sy_2800, R.Get(GL.c_Math.Get(), KG.k_SQRT2));
}
}
}
#line 1258 "platform"
rx_2785 = R.CallM(GL.c_Math.Get(), KG.k_max, rx_2785, ((V)(0.01D)));
#line 1258 "platform"
ry_2786 = R.CallM(GL.c_Math.Get(), KG.k_max, ry_2786, ((V)(0.01D)));
#line 1258 "platform"
R.CallM(c_2749, KG.k_save);
#line 1258 "platform"
R.CallM(c_2749, KG.k_translate, cx_2779, cy_2780);
#line 1258 "platform"
R.CallM(c_2749, KG.k_scale, ((V)1), R.Div(ry_2786, rx_2785));
#line 1258 "platform"
g_2758 = R.CallMN(c_2749, KG.k_createRadialGradient, ((V)0), ((V)0), ((V)0), ((V)0), ((V)0), rx_2785);
#line 1258 "platform"
R.Call(__gradStops_281, V.Undef, c_2749, g_2758, parts_2757, rx_2785);
#line 1258 "platform"
R.Set(c_2749, KG.k_fillStyle, g_2758);
#line 1258 "platform"
R.CallM(c_2749, KG.k_fillRect, R.Sub(R.Neg(dl_2781), ((V)1)), R.Div(R.Mul(R.Sub(R.Neg(dt_2783), ((V)1)), rx_2785), ry_2786), R.Add(w_2753, ((V)2)), R.Div(R.Mul(R.Add(h_2754, ((V)2)), rx_2785), ry_2786));
#line 1258 "platform"
R.CallM(c_2749, KG.k_restore);
#line 1258 "platform"
return V.Undef;
}
#line 1259 "platform"
if (R.SEq(kind_2756, ((V)"conic")))
{
V from_2801 = default;
V px_2802 = default;
V py_2803 = default;
V f_2804 = default;
V pp_2805 = default;
#line 1259 "platform"
from_2801 = ((V)0);
px_2802 = ((V)(0.5D));
py_2803 = ((V)(0.5D));
#line 1259 "platform"
f_2804 = R.CallM(R.GetI(parts_2757, ((V)0)), KG.k_trim);
#line 1259 "platform"
if (R.T(R.CallM(((V)R.Re("^(from|at)\\b", "")), KG.k_test, f_2804)))
{
V fm_2806 = default;
V am_2807 = default;
#line 1259 "platform"
R.CallM(parts_2757, KG.k_shift);
#line 1259 "platform"
fm_2806 = R.CallM(((V)R.Re("from\\s+(-?[\\d.]+)(deg|turn|rad)?", "")), KG.k_exec, f_2804);
#line 1259 "platform"
if (R.T(fm_2806))
{
V n_2808 = default;
#line 1259 "platform"
n_2808 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(fm_2806, ((V)1)));
#line 1259 "platform"
from_2801 = (R.SEq(R.GetI(fm_2806, ((V)2)), ((V)"turn")) ? R.Mul(R.Mul(n_2808, ((V)2)), R.Get(GL.c_Math.Get(), KG.k_PI)) : (R.SEq(R.GetI(fm_2806, ((V)2)), ((V)"rad")) ? n_2808 : R.Div(R.Mul(n_2808, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180))));
}
#line 1259 "platform"
am_2807 = R.CallM(((V)R.Re("at\\s+([\\d.]+)%\\s+([\\d.]+)%", "")), KG.k_exec, f_2804);
#line 1259 "platform"
if (R.T(am_2807))
{
#line 1259 "platform"
px_2802 = R.Div(R.Pos(R.GetI(am_2807, ((V)1))), ((V)100));
#line 1259 "platform"
py_2803 = R.Div(R.Pos(R.GetI(am_2807, ((V)2))), ((V)100));
}
}
#line 1260 "platform"
pp_2805 = R.CallM(parts_2757, KG.k_map, ((V)R.Fn("", 1, (V _ath4171, V p_2809) => {
return R.CallM(R.CallM(p_2809, KG.k_replace, ((V)R.Re("(-?[\\d.]+)turn", "g")), ((V)R.Fn("", 2, (V _ath4173, V m_2810, V n_2811) => {
return R.Add(R.Mul(n_2811, ((V)100)), ((V)"%"));
}))), KG.k_replace, ((V)R.Re("(-?[\\d.]+)deg", "g")), ((V)R.Fn("", 2, (V _ath4172, V m_2812, V n_2813) => {
return R.Add(R.Div(n_2813, ((V)(3.6D))), ((V)"%"));
})));
})));
#line 1260 "platform"
g_2758 = R.CallM(c_2749, KG.k_createConicGradient, R.Sub(from_2801, R.Div(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2))), R.Add(x_2751, R.Mul(px_2802, w_2753)), R.Add(y_2752, R.Mul(py_2803, h_2754)));
#line 1260 "platform"
R.Call(__gradStops_281, V.Undef, c_2749, g_2758, pp_2805, ((V)1));
#line 1260 "platform"
R.Set(c_2749, KG.k_fillStyle, g_2758);
#line 1260 "platform"
R.CallM(c_2749, KG.k_fillRect, x_2751, y_2752, w_2753, h_2754);
}
return V.Undef;
}));
#line 1262 "platform"
__renderUI_283 = R.Ctor(R.Fn("__renderUI", 1, (V th4174, V force_2814) => {
V W_2815 = default;
V H_2816 = default;
V dpr_2817 = default;
V pw_2818 = default;
V ph_2819 = default;
V c_2820 = default;
V root_2821 = default;
#line 1262 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 1262 "platform"
if (((!R.T(__paintDirty_254) && !R.T(__anyAnim_259)) && !R.T(force_2814)))
{
#line 1262 "platform"
return V.False;
}
#line 1262 "platform"
__paintDirty_254 = V.False;
#line 1262 "platform"
__anyAnim_259 = V.False;
#line 1263 "platform"
W_2815 = R.Get(window_2, KG.k_innerWidth);
H_2816 = R.Get(window_2, KG.k_innerHeight);
dpr_2817 = __dprUI_261;
#line 1263 "platform"
if (!R.T(__uiCanvas_255))
{
#line 1263 "platform"
__uiCanvas_255 = R.CallM(document_384, KG.k_createElement, ((V)"canvas"));
#line 1263 "platform"
__uiCtx_256 = R.CallM(__uiCanvas_255, KG.k_getContext, ((V)"2d"));
}
#line 1264 "platform"
pw_2818 = R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(W_2815, dpr_2817));
ph_2819 = R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(H_2816, dpr_2817));
#line 1264 "platform"
if ((R.SNe(R.Get(__uiCanvas_255, KG.k_width), pw_2818) || R.SNe(R.Get(__uiCanvas_255, KG.k_height), ph_2819)))
{
#line 1264 "platform"
R.Set(__uiCanvas_255, KG.k_width, pw_2818);
#line 1264 "platform"
R.Set(__uiCanvas_255, KG.k_height, ph_2819);
}
#line 1265 "platform"
c_2820 = __uiCtx_256;
#line 1265 "platform"
R.CallMN(c_2820, KG.k_setTransform, ((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0));
#line 1265 "platform"
R.Set(c_2820, KG.k_globalCompositeOperation, ((V)"copy"));
#line 1265 "platform"
R.Set(c_2820, KG.k_fillStyle, ((V)"rgba(0,0,0,0)"));
#line 1265 "platform"
R.CallM(c_2820, KG.k_fillRect, ((V)0), ((V)0), pw_2818, ph_2819);
#line 1265 "platform"
R.Set(c_2820, KG.k_globalCompositeOperation, ((V)"source-over"));
#line 1265 "platform"
R.CallMN(c_2820, KG.k_setTransform, dpr_2817, ((V)0), ((V)0), dpr_2817, ((V)0), ((V)0));
#line 1266 "platform"
__hitList_257 = ((V)R.Arr());
#line 1266 "platform"
__gameRect_284 = V.Null;
#line 1266 "platform"
root_2821 = R.Get(document_384, KG.k_documentElement);
#line 1266 "platform"
if ((R.T(root_2821) && R.T(R.Get(root_2821, KG.k__box))))
{
#line 1266 "platform"
R.Call(__paintContext_288, V.Undef, c_2820, root_2821, ((V)R.Arr()));
}
#line 1267 "platform"
return V.True;
return V.Undef;
}));
#line 1269 "platform"
__isStacking_285 = R.Ctor(R.Fn("__isStacking", 2, (V th4175, V e_2822, V cs_2823) => {
V pos_2824 = default;
V z_2825 = default;
#line 1269 "platform"
if (R.SEq(e_2822, R.Get(document_384, KG.k_documentElement)))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
pos_2824 = V.Bool(R.SNe(R.Get(cs_2823, KG.k_position), ((V)"static")));
#line 1269 "platform"
z_2825 = R.Get(cs_2823, KG.k376_z_u2dindex);
#line 1269 "platform"
if ((R.T(pos_2824) && R.SNe(z_2825, ((V)"auto"))))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
if (R.Lt(R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(cs_2823, KG.k_opacity)), ((V)1)))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
if ((R.SNe(R.Get(cs_2823, KG.k_transform), ((V)"none")) || R.SNe(R.Get(cs_2823, KG.k_filter), ((V)"none"))))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
if ((R.T(R.Get(cs_2823, KG.k_animation)) && R.SNe(R.Get(cs_2823, KG.k_animation), ((V)"none"))))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
if (((R.T(R.Get(cs_2823, KG.k_transition)) && R.SNe(R.Get(cs_2823, KG.k_transition), ((V)"none"))) && R.T(R.CallM(((V)R.Re("opacity|transform|all", "")), KG.k_test, R.Get(cs_2823, KG.k_transition)))))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
if ((R.T(pos_2824) && R.SEq(R.Get(cs_2823, KG.k_position), ((V)"fixed"))))
{
#line 1269 "platform"
return V.True;
}
#line 1269 "platform"
return V.False;
return V.Undef;
}));
#line 1270 "platform"
__zOf_286 = R.Ctor(R.Fn("__zOf", 1, (V th4176, V cs_2826) => {
V _t4177 = default;
V z_2827 = default;
#line 1270 "platform"
z_2827 = R.Get(cs_2826, KG.k376_z_u2dindex);
#line 1270 "platform"
return (R.SEq(z_2827, ((V)"auto")) ? ((V)0) : (R.T(_t4177 = R.Call(GL.c_parseInt.Get(), V.Undef, z_2827, ((V)10))) ? _t4177 : ((V)0)));
return V.Undef;
}));
#line 1271 "platform"
__hidden_287 = R.Ctor(R.Fn("__hidden", 1, (V th4178, V cs_2828) => {
V _t4179 = default;
#line 1271 "platform"
return (R.T(_t4179 = V.Bool(R.SEq(R.Get(cs_2828, KG.k_visibility), ((V)"hidden")))) ? _t4179 : V.Bool(R.SEq(R.Get(cs_2828, KG.k_visibility), ((V)"collapse"))));
return V.Undef;
}));
#line 1273 "platform"
__paintContext_288 = R.Ctor(R.Fn("__paintContext", 3, (V th4180, V c_2829, V e_2830, V chain_2831) => {
V _t4181 = default, _t4182 = default, _t4183 = default, _t4184 = default, _t4185 = default, _t4186 = default, _t4187 = default;
V cs_2832 = default;
V b_2833 = default;
V opacity_2834 = default;
V tf_2835 = default;
V flt_2836 = default;
V av_2837 = default;
V rdx_2838 = default;
V rdy_2839 = default;
V layer_2840 = default;
V neg_2841 = default;
V zero_2842 = default;
V pos_2843 = default;
V own_2844 = default;
V innerChain_2845 = default;
#line 1273 "platform"
cs_2832 = R.Get(e_2830, KG.k__cs);
b_2833 = R.Get(e_2830, KG.k__box);
#line 1273 "platform"
if ((!R.T(b_2833) || R.SEq(R.Get(cs_2832, KG.k_display), ((V)"none"))))
{
#line 1273 "platform"
return V.Undef;
}
#line 1274 "platform"
R.CallM(c_2829, KG.k_save);
#line 1276 "platform"
if (R.SNe(R.Get(cs_2832, KG.k_position), ((V)"fixed")))
{
#line 1276 "platform"
R.Call(__applyChain_289, V.Undef, c_2829, chain_2831);
}
#line 1277 "platform"
opacity_2834 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(cs_2832, KG.k_opacity));
tf_2835 = R.Get(cs_2832, KG.k_transform);
flt_2836 = R.Get(cs_2832, KG.k_filter);
#line 1277 "platform"
av_2837 = R.Call(__animValues_270, V.Undef, e_2830, cs_2832);
#line 1277 "platform"
if (R.T(av_2837))
{
#line 1277 "platform"
if (!(R.Get(av_2837, KG.k_opacity)).IsNullish)
{
#line 1277 "platform"
opacity_2834 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.Get(av_2837, KG.k_opacity));
}
#line 1277 "platform"
if (!(R.Get(av_2837, KG.k_transform)).IsNullish)
{
#line 1277 "platform"
tf_2835 = R.Get(av_2837, KG.k_transform);
}
#line 1277 "platform"
if (!(R.Get(av_2837, KG.k_filter)).IsNullish)
{
#line 1277 "platform"
flt_2836 = R.Get(av_2837, KG.k_filter);
}
}
#line 1278 "platform"
opacity_2834 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(__transitionVal_274, V.Undef, e_2830, cs_2832, ((V)"opacity"), R.Call(GL.c_String.Get(), V.Undef, opacity_2834)));
#line 1278 "platform"
tf_2835 = R.Call(__transitionVal_274, V.Undef, e_2830, cs_2832, ((V)"transform"), tf_2835);
#line 1279 "platform"
if (!R.Gt(opacity_2834, ((V)(0.001D))))
{
#line 1279 "platform"
R.CallM(c_2829, KG.k_restore);
#line 1279 "platform"
return V.Undef;
}
#line 1280 "platform"
rdx_2838 = (R.T(_t4181 = R.Get(b_2833, KG.k__relDx)) ? _t4181 : ((V)0));
rdy_2839 = (R.T(_t4182 = R.Get(b_2833, KG.k__relDy)) ? _t4182 : ((V)0));
#line 1281 "platform"
if ((R.T(tf_2835) && R.SNe(tf_2835, ((V)"none"))))
{
V o_2846 = default;
V ox_2847 = default;
V oy_2848 = default;
#line 1281 "platform"
o_2846 = R.Call(__splitTop_148, V.Undef, (R.T(_t4183 = R.Get(cs_2832, KG.k378_transform_u2dor)) ? _t4183 : ((V)"50% 50%")), ((V)" "));
#line 1281 "platform"
ox_2847 = R.Add(R.Get(b_2833, KG.k_bx), R.Call(__px_195, V.Undef, (R.T(_t4184 = R.GetI(o_2846, ((V)0))) ? _t4184 : ((V)"50%")), ((V)JsObject.New().P(KG.k_pct, R.Get(b_2833, KG.k_bw)).P(KG.k_fs, R.Get(cs_2832, KG.k___fs)))));
oy_2848 = R.Add(R.Get(b_2833, KG.k_by), R.Call(__px_195, V.Undef, (R.T(_t4185 = R.GetI(o_2846, ((V)1))) ? _t4185 : ((V)"50%")), ((V)JsObject.New().P(KG.k_pct, R.Get(b_2833, KG.k_bh)).P(KG.k_fs, R.Get(cs_2832, KG.k___fs)))));
#line 1281 "platform"
R.CallM(c_2829, KG.k_translate, ox_2847, oy_2848);
#line 1281 "platform"
R.Call(__applyTransform_302, V.Undef, c_2829, tf_2835, b_2833);
#line 1281 "platform"
R.CallM(c_2829, KG.k_translate, R.Neg(ox_2847), R.Neg(oy_2848));
}
#line 1282 "platform"
layer_2840 = (R.T(_t4186 = V.Bool(R.Lt(opacity_2834, ((V)1)))) ? _t4186 : (R.T(_t4187 = flt_2836) ? V.Bool(R.SNe(flt_2836, ((V)"none"))) : _t4187));
#line 1282 "platform"
if (R.T(layer_2840))
{
#line 1282 "platform"
R.CallM(c_2829, KG.k__layer, opacity_2834, ((R.T(flt_2836) && R.SNe(flt_2836, ((V)"none"))) ? flt_2836 : ((V)"none")));
}
#line 1284 "platform"
neg_2841 = ((V)R.Arr());
zero_2842 = ((V)R.Arr());
pos_2843 = ((V)R.Arr());
#line 1284 "platform"
R.CallN(__gather_291, V.Undef, e_2830, neg_2841, zero_2842, pos_2843, ((V)R.Arr()), e_2830);
#line 1285 "platform"
R.Call(__paintBox_298, V.Undef, c_2829, e_2830);
#line 1286 "platform"
own_2844 = R.Call(__ownClip_290, V.Undef, c_2829, e_2830);
#line 1287 "platform"
innerChain_2845 = (R.T(own_2844) ? ((V)R.Arr(own_2844)) : ((V)R.Arr()));
#line 1288 "platform"
R.CallM(neg_2841, KG.k_sort, ((V)R.Fn("", 2, (V _ath4188, V a_2849, V b2_2850) => {
return R.Sub(R.Get(a_2849, KG.k_z), R.Get(b2_2850, KG.k_z));
})));
#line 1288 "platform"
{
foreach (V _it4189 in R.Iter(neg_2841))
{
V it_2851 = default;
it_2851 = _it4189;
{
#line 1288 "platform"
R.Call(__paintContext_288, V.Undef, c_2829, R.Get(it_2851, KG.k_el), R.CallM(innerChain_2845, KG.k_concat, R.Get(it_2851, KG.k_chain)));
}
}
}
#line 1289 "platform"
R.Call(__paintFlow_293, V.Undef, c_2829, e_2830, innerChain_2845);
#line 1290 "platform"
{
foreach (V _it4190 in R.Iter(zero_2842))
{
V it_2852 = default;
it_2852 = _it4190;
{
#line 1290 "platform"
R.Call(__paintContext_288, V.Undef, c_2829, R.Get(it_2852, KG.k_el), R.CallM(innerChain_2845, KG.k_concat, R.Get(it_2852, KG.k_chain)));
}
}
}
#line 1291 "platform"
R.CallM(pos_2843, KG.k_sort, ((V)R.Fn("", 2, (V _ath4191, V a_2853, V b2_2854) => {
return R.Sub(R.Get(a_2853, KG.k_z), R.Get(b2_2854, KG.k_z));
})));
#line 1291 "platform"
{
foreach (V _it4192 in R.Iter(pos_2843))
{
V it_2855 = default;
it_2855 = _it4192;
{
#line 1291 "platform"
R.Call(__paintContext_288, V.Undef, c_2829, R.Get(it_2855, KG.k_el), R.CallM(innerChain_2845, KG.k_concat, R.Get(it_2855, KG.k_chain)));
}
}
}
#line 1292 "platform"
if (R.T(layer_2840))
{
#line 1292 "platform"
R.CallM(c_2829, KG.k_restore);
}
#line 1293 "platform"
R.CallM(c_2829, KG.k_restore);
return V.Undef;
}));
#line 1294 "platform"
__applyChain_289 = R.Ctor(R.Fn("__applyChain", 2, (V th4193, V c_2856, V chain_2857) => {
#line 1294 "platform"
{
foreach (V _it4194 in R.Iter(chain_2857))
{
V k_2858 = default;
k_2858 = _it4194;
{
#line 1294 "platform"
if (R.T(R.Get(k_2858, KG.k_clip)))
{
V r_2859 = default;
V m_2860 = default;
V d_2861 = default;
#line 1294 "platform"
r_2859 = R.Get(k_2858, KG.k_clip);
#line 1294 "platform"
R.CallM(c_2856, KG.k_beginPath);
#line 1294 "platform"
if (R.T(R.GetI(r_2859, ((V)4))))
{
#line 1294 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2856, R.GetI(r_2859, ((V)0)), R.GetI(r_2859, ((V)1)), R.GetI(r_2859, ((V)2)), R.GetI(r_2859, ((V)3)), R.GetI(r_2859, ((V)4)));
}
else
{
#line 1294 "platform"
R.CallM(c_2856, KG.k_rect, R.GetI(r_2859, ((V)0)), R.GetI(r_2859, ((V)1)), R.GetI(r_2859, ((V)2)), R.GetI(r_2859, ((V)3)));
}
#line 1294 "platform"
R.CallM(c_2856, KG.k_clip);
#line 1294 "platform"
m_2860 = R.Get(R.Get(c_2856, KG.k__s), KG.k_m);
d_2861 = __dprUI_261;
#line 1294 "platform"
R.CallM(R.Get(R.Get(c_2856, KG.k__s), KG.k_clips), KG.k_push, ((V)JsObject.New().P(KG.k_x, R.GetI(r_2859, ((V)0))).P(KG.k_y, R.GetI(r_2859, ((V)1))).P(KG.k_w, R.GetI(r_2859, ((V)2))).P(KG.k_h, R.GetI(r_2859, ((V)3))).P(KG.k_m, ((V)R.Arr(R.Div(R.GetI(m_2860, ((V)0)), d_2861), R.Div(R.GetI(m_2860, ((V)1)), d_2861), R.Div(R.GetI(m_2860, ((V)2)), d_2861), R.Div(R.GetI(m_2860, ((V)3)), d_2861), R.Div(R.GetI(m_2860, ((V)4)), d_2861), R.Div(R.GetI(m_2860, ((V)5)), d_2861))))));
}
#line 1294 "platform"
if ((R.T(R.Get(k_2858, KG.k_sx)) || R.T(R.Get(k_2858, KG.k_sy))))
{
#line 1294 "platform"
R.CallM(c_2856, KG.k_translate, R.Neg(R.Get(k_2858, KG.k_sx)), R.Neg(R.Get(k_2858, KG.k_sy)));
}
}
}
}
return V.Undef;
}));
#line 1295 "platform"
__ownClip_290 = R.Ctor(R.Fn("__ownClip", 2, (V th4195, V c_2862, V e_2863) => {
V _t4197 = default, _t4198 = default;
V cs_2864 = default;
V b_2865 = default;
V r_2866 = default;
V ir_2867 = default;
V has_2868 = default;
#line 1295 "platform"
cs_2864 = R.Get(e_2863, KG.k__cs);
b_2865 = R.Get(e_2863, KG.k__box);
#line 1295 "platform"
if ((R.SEq(R.Get(cs_2864, KG.k_overflowX), ((V)"visible")) && R.SEq(R.Get(cs_2864, KG.k_overflowY), ((V)"visible"))))
{
#line 1295 "platform"
return V.Null;
}
#line 1295 "platform"
if ((R.SEq(e_2863, R.Get(document_384, KG.k_documentElement)) || R.SEq(e_2863, R.Get(document_384, KG.k_body))))
{
#line 1295 "platform"
return ((V)JsObject.New().P(KG.k_clip, ((V)R.Arr(((V)0), ((V)0), GL.c_innerWidth.Get(), GL.c_innerHeight.Get(), V.Null))).P(KG.k_sx, R.Get(e_2863, KG.k_scrollLeft_)).P(KG.k_sy, R.Get(e_2863, KG.k_scrollTop_)));
}
#line 1296 "platform"
r_2866 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_2864).P(KG.k_bw, R.Get(b_2865, KG.k_bw)).P(KG.k_bh, R.Get(b_2865, KG.k_bh))));
#line 1296 "platform"
ir_2867 = R.Call(__shrinkR_278, V.Undef, r_2866, R.Get(b_2865, KG.k_btw), R.Get(b_2865, KG.k_brw), R.Get(b_2865, KG.k_bbw), R.Get(b_2865, KG.k_blw));
#line 1296 "platform"
has_2868 = R.CallM(ir_2867, KG.k_some, ((V)R.Fn("", 1, (V _ath4196, V v_2869) => {
return V.Bool(R.Gt(v_2869, ((V)0)));
})));
#line 1296 "platform"
return ((V)JsObject.New().P(KG.k_clip, ((V)R.Arr(R.Add(R.Get(b_2865, KG.k_bx), R.Get(b_2865, KG.k_blw)), R.Add(R.Get(b_2865, KG.k_by), R.Get(b_2865, KG.k_btw)), R.Get(b_2865, KG.k_pw), R.Get(b_2865, KG.k_ph), (R.T(has_2868) ? ir_2867 : V.Null)))).P(KG.k_sx, (R.T(_t4197 = R.Get(e_2863, KG.k_scrollLeft_)) ? _t4197 : ((V)0))).P(KG.k_sy, (R.T(_t4198 = R.Get(e_2863, KG.k_scrollTop_)) ? _t4198 : ((V)0))));
return V.Undef;
}));
#line 1297 "platform"
__gather_291 = R.Ctor(R.Fn("__gather", 6, (V th4199, V e_2870, V neg_2871, V zero_2872, V pos_2873, V chain_2874, V root_2875) => {
#line 1297 "platform"
if (R.T(R.Get(e_2870, KG.k__peAbs)))
{
#line 1297 "platform"
{
foreach (V _it4200 in R.Iter(R.Get(e_2870, KG.k__peAbs)))
{
V pe_2876 = default;
pe_2876 = _it4200;
{
#line 1297 "platform"
if (R.T(R.Get(pe_2876, KG.k__box)))
{
#line 1297 "platform"
R.CallM(zero_2872, KG.k_push, ((V)JsObject.New().P(KG.k_el, pe_2876).P(KG.k_z, R.Call(__zOf_286, V.Undef, R.Get(pe_2876, KG.k__cs))).P(KG.k_chain, R.CallM(chain_2874, KG.k_slice))));
}
}
}
}
}
#line 1297 "platform"
{
foreach (V _it4201 in R.Iter(R.Get(e_2870, KG.k_childNodes)))
{
V ch_2877 = default;
ch_2877 = _it4201;
{
V cs_2878 = default;
V own_2879 = default;
#line 1297 "platform"
if (R.SNe(R.Get(ch_2877, KG.k_nodeType), ((V)1)))
{
#line 1297 "platform"
continue;
}
#line 1297 "platform"
cs_2878 = R.Get(ch_2877, KG.k__cs);
#line 1297 "platform"
if (((!R.T(cs_2878) || R.SEq(R.Get(cs_2878, KG.k_display), ((V)"none"))) || !R.T(R.Get(ch_2877, KG.k__box))))
{
#line 1297 "platform"
continue;
}
#line 1298 "platform"
if ((R.SNe(ch_2877, root_2875) && R.T(R.Call(__isStacking_285, V.Undef, ch_2877, cs_2878))))
{
V z_2880 = default;
V it_2881 = default;
#line 1298 "platform"
z_2880 = R.Call(__zOf_286, V.Undef, cs_2878);
#line 1298 "platform"
it_2881 = ((V)JsObject.New().P(KG.k_el, ch_2877).P(KG.k_z, z_2880).P(KG.k_chain, R.CallM(chain_2874, KG.k_slice)));
#line 1298 "platform"
if (R.Lt(z_2880, ((V)0)))
{
#line 1298 "platform"
R.CallM(neg_2871, KG.k_push, it_2881);
}
else
{
#line 1298 "platform"
if (R.Gt(z_2880, ((V)0)))
{
#line 1298 "platform"
R.CallM(pos_2873, KG.k_push, it_2881);
}
else
{
#line 1298 "platform"
R.CallM(zero_2872, KG.k_push, it_2881);
}
}
#line 1298 "platform"
continue;
}
#line 1299 "platform"
if (R.SNe(R.Get(cs_2878, KG.k_position), ((V)"static")))
{
#line 1299 "platform"
R.CallM(zero_2872, KG.k_push, ((V)JsObject.New().P(KG.k_el, ch_2877).P(KG.k_z, ((V)0)).P(KG.k_chain, R.CallM(chain_2874, KG.k_slice)).P(KG.k_pseudo, V.True)));
#line 1299 "platform"
continue;
}
#line 1300 "platform"
own_2879 = R.Call(__ownClipFor_292, V.Undef, ch_2877);
#line 1300 "platform"
R.CallN(__gather_291, V.Undef, ch_2877, neg_2871, zero_2872, pos_2873, (R.T(own_2879) ? R.CallM(chain_2874, KG.k_concat, ((V)R.Arr(own_2879))) : chain_2874), root_2875);
}
}
}
return V.Undef;
}));
#line 1301 "platform"
__ownClipFor_292 = R.Ctor(R.Fn("__ownClipFor", 1, (V th4202, V e_2882) => {
V _t4204 = default, _t4205 = default;
V cs_2883 = default;
V b_2884 = default;
V r_2885 = default;
V ir_2886 = default;
#line 1301 "platform"
cs_2883 = R.Get(e_2882, KG.k__cs);
#line 1301 "platform"
if ((R.SEq(R.Get(cs_2883, KG.k_overflowX), ((V)"visible")) && R.SEq(R.Get(cs_2883, KG.k_overflowY), ((V)"visible"))))
{
#line 1301 "platform"
return V.Null;
}
#line 1301 "platform"
b_2884 = R.Get(e_2882, KG.k__box);
#line 1301 "platform"
r_2885 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_2883).P(KG.k_bw, R.Get(b_2884, KG.k_bw)).P(KG.k_bh, R.Get(b_2884, KG.k_bh))));
#line 1301 "platform"
ir_2886 = R.Call(__shrinkR_278, V.Undef, r_2885, R.Get(b_2884, KG.k_btw), R.Get(b_2884, KG.k_brw), R.Get(b_2884, KG.k_bbw), R.Get(b_2884, KG.k_blw));
#line 1301 "platform"
return ((V)JsObject.New().P(KG.k_clip, ((V)R.Arr(R.Add(R.Get(b_2884, KG.k_bx), R.Get(b_2884, KG.k_blw)), R.Add(R.Get(b_2884, KG.k_by), R.Get(b_2884, KG.k_btw)), R.Get(b_2884, KG.k_pw), R.Get(b_2884, KG.k_ph), (R.T(R.CallM(ir_2886, KG.k_some, ((V)R.Fn("", 1, (V _ath4203, V v_2887) => {
return V.Bool(R.Gt(v_2887, ((V)0)));
})))) ? ir_2886 : V.Null)))).P(KG.k_sx, (R.T(_t4204 = R.Get(e_2882, KG.k_scrollLeft_)) ? _t4204 : ((V)0))).P(KG.k_sy, (R.T(_t4205 = R.Get(e_2882, KG.k_scrollTop_)) ? _t4205 : ((V)0))));
return V.Undef;
}));
#line 1302 "platform"
__paintFlow_293 = R.Ctor(R.Fn("__paintFlow", 3, (V th4206, V c_2888, V e_2889, V chain_2890) => {
V b_2891 = default;
#line 1302 "platform"
b_2891 = R.Get(e_2889, KG.k__box);
#line 1303 "platform"
R.Call(__paintLines_294, V.Undef, c_2888, e_2889, b_2891);
#line 1304 "platform"
{
foreach (V _it4207 in R.Iter(R.Get(e_2889, KG.k_childNodes)))
{
V ch_2892 = default;
ch_2892 = _it4207;
{
V cs_2893 = default;
V own_2894 = default;
#line 1304 "platform"
if (R.SNe(R.Get(ch_2892, KG.k_nodeType), ((V)1)))
{
#line 1304 "platform"
continue;
}
#line 1304 "platform"
cs_2893 = R.Get(ch_2892, KG.k__cs);
#line 1304 "platform"
if (((!R.T(cs_2893) || R.SEq(R.Get(cs_2893, KG.k_display), ((V)"none"))) || !R.T(R.Get(ch_2892, KG.k__box))))
{
#line 1304 "platform"
continue;
}
#line 1304 "platform"
if ((R.T(R.Call(__isStacking_285, V.Undef, ch_2892, cs_2893)) || R.SNe(R.Get(cs_2893, KG.k_position), ((V)"static"))))
{
#line 1304 "platform"
continue;
}
#line 1304 "platform"
if (R.T(R.Get(ch_2892, KG.k__atomic)))
{
#line 1304 "platform"
continue;
}
#line 1305 "platform"
R.Call(__paintBox_298, V.Undef, c_2888, ch_2892);
#line 1305 "platform"
own_2894 = R.Call(__ownClipFor_292, V.Undef, ch_2892);
#line 1305 "platform"
if (R.T(own_2894))
{
#line 1305 "platform"
R.CallM(c_2888, KG.k_save);
#line 1305 "platform"
R.Call(__applyChain_289, V.Undef, c_2888, ((V)R.Arr(own_2894)));
#line 1305 "platform"
R.Call(__paintFlow_293, V.Undef, c_2888, ch_2892, ((V)R.Arr()));
#line 1305 "platform"
R.CallM(c_2888, KG.k_restore);
}
else
{
#line 1305 "platform"
R.Call(__paintFlow_293, V.Undef, c_2888, ch_2892, chain_2890);
}
}
}
}
return V.Undef;
}));
#line 1306 "platform"
__paintLines_294 = R.Ctor(R.Fn("__paintLines", 3, (V th4208, V c_2895, V e_2896, V b_2897) => {
V all_2898 = default;
#line 1306 "platform"
all_2898 = ((V)R.Arr());
#line 1306 "platform"
if (R.T(R.Get(b_2897, KG.k_lines)))
{
#line 1306 "platform"
R.CallM(all_2898, KG.k_push, R.Get(b_2897, KG.k_lines));
}
#line 1306 "platform"
if (R.T(R.Get(b_2897, KG.k_anonLines)))
{
#line 1306 "platform"
R.CallMA(all_2898, KG.k_push, R.ArgsSpread(R.Sp(R.Get(b_2897, KG.k_anonLines))));
}
#line 1306 "platform"
if (!R.T(R.Get(all_2898, KG.k_length)))
{
#line 1306 "platform"
return V.Undef;
}
#line 1307 "platform"
{
foreach (V _it4209 in R.Iter(all_2898))
{
V lines_2899 = default;
lines_2899 = _it4209;
{
#line 1307 "platform"
{
foreach (V _it4210 in R.Iter(lines_2899))
{
V ln_2900 = default;
ln_2900 = _it4210;
{
#line 1307 "platform"
{
foreach (V _it4211 in R.Iter(R.Get(ln_2900, KG.k_frags)))
{
V f_2901 = default;
f_2901 = _it4211;
{
#line 1307 "platform"
if (R.SEq(R.Get(f_2901, KG.k_t), ((V)"ib")))
{
#line 1307 "platform"
R.Call(__paintInlineBox_295, V.Undef, c_2895, f_2901);
}
}
}
}
#line 1308 "platform"
{
foreach (V _it4212 in R.Iter(R.Get(ln_2900, KG.k_frags)))
{
V f_2902 = default;
f_2902 = _it4212;
{
#line 1308 "platform"
if (R.SEq(R.Get(f_2902, KG.k_t), ((V)"tx")))
{
#line 1308 "platform"
if ((R.T(R.Get(f_2902, KG.k_text)) && R.SNe(R.Get(f_2902, KG.k_text), ((V)" "))))
{
#line 1308 "platform"
R.Call(__paintText_296, V.Undef, c_2895, f_2902);
}
#line 1308 "platform"
R.CallN(__hitPush_309, V.Undef, c_2895, R.Get(f_2902, KG.k_el), R.Get(f_2902, KG.k_x), R.Get(ln_2900, KG.k_y), R.Get(f_2902, KG.k_w), R.Get(ln_2900, KG.k_h));
}
else
{
#line 1308 "platform"
if (R.SEq(R.Get(f_2902, KG.k_t), ((V)"atom")))
{
V a_2903 = default;
V cs_2904 = default;
V own_2905 = default;
#line 1308 "platform"
a_2903 = R.Get(f_2902, KG.k_el);
#line 1308 "platform"
cs_2904 = R.Get(a_2903, KG.k__cs);
#line 1308 "platform"
if ((R.T(R.Call(__isStacking_285, V.Undef, a_2903, cs_2904)) || R.SNe(R.Get(cs_2904, KG.k_position), ((V)"static"))))
{
#line 1308 "platform"
continue;
}
#line 1308 "platform"
R.Call(__paintBox_298, V.Undef, c_2895, a_2903);
#line 1308 "platform"
own_2905 = R.Call(__ownClipFor_292, V.Undef, a_2903);
#line 1308 "platform"
if (R.T(own_2905))
{
#line 1308 "platform"
R.CallM(c_2895, KG.k_save);
#line 1308 "platform"
R.Call(__applyChain_289, V.Undef, c_2895, ((V)R.Arr(own_2905)));
#line 1308 "platform"
R.Call(__paintFlow_293, V.Undef, c_2895, a_2903, ((V)R.Arr()));
#line 1308 "platform"
R.CallM(c_2895, KG.k_restore);
}
else
{
#line 1308 "platform"
R.Call(__paintFlow_293, V.Undef, c_2895, a_2903, ((V)R.Arr()));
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
__paintInlineBox_295 = R.Ctor(R.Fn("__paintInlineBox", 2, (V th4213, V c_2906, V f_2907) => {
V cs_2908 = default;
V E_2909 = default;
V x_2910 = default;
V y_2911 = default;
V w_2912 = default;
V h_2913 = default;
V r_2914 = default;
V bg_2915 = default;
#line 1309 "platform"
cs_2908 = R.Get(R.Get(f_2907, KG.k_el), KG.k__cs);
#line 1309 "platform"
if (R.T(R.Call(__hidden_287, V.Undef, cs_2908)))
{
#line 1309 "platform"
return V.Undef;
}
#line 1309 "platform"
E_2909 = R.Get(f_2907, KG.k_E);
#line 1309 "platform"
x_2910 = R.Get(f_2907, KG.k_x);
y_2911 = R.Get(f_2907, KG.k_y);
w_2912 = R.Get(f_2907, KG.k_w);
h_2913 = R.Get(f_2907, KG.k_h);
#line 1309 "platform"
r_2914 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_2908).P(KG.k_bw, w_2912).P(KG.k_bh, h_2913)));
#line 1310 "platform"
bg_2915 = R.Call(__parseColor_38, V.Undef, R.Get(cs_2908, KG.k387_background_u2dc));
#line 1310 "platform"
if ((R.T(bg_2915) && R.Gt(R.GetI(bg_2915, ((V)3)), ((V)0))))
{
#line 1310 "platform"
R.Set(c_2906, KG.k_fillStyle, R.Get(cs_2908, KG.k387_background_u2dc));
#line 1310 "platform"
R.CallN(__rrPath_276, V.Undef, c_2906, x_2910, y_2911, w_2912, h_2913, r_2914);
#line 1310 "platform"
R.CallM(c_2906, KG.k_fill);
}
#line 1311 "platform"
if ((R.T(R.Get(cs_2908, KG.k388_background_u2di)) && R.SNe(R.Get(cs_2908, KG.k388_background_u2di), ((V)"none"))))
{
#line 1311 "platform"
R.CallM(c_2906, KG.k_save);
#line 1311 "platform"
R.CallN(__rrPath_276, V.Undef, c_2906, x_2910, y_2911, w_2912, h_2913, r_2914);
#line 1311 "platform"
R.CallM(c_2906, KG.k_clip);
#line 1311 "platform"
{
foreach (V _it4214 in R.Iter(R.CallM(R.Call(__splitTop_148, V.Undef, R.Get(cs_2908, KG.k388_background_u2di), ((V)",")), KG.k_reverse)))
{
V img_2916 = default;
img_2916 = _it4214;
{
#line 1311 "platform"
if (R.SNe(img_2916, ((V)"none")))
{
#line 1311 "platform"
R.CallN(__paintGradient_282, V.Undef, c_2906, img_2916, x_2910, y_2911, w_2912, h_2913);
}
}
}
}
#line 1311 "platform"
R.CallM(c_2906, KG.k_restore);
}
#line 1312 "platform"
if ((((R.T(R.Get(E_2909, KG.k_bt)) || R.T(R.Get(E_2909, KG.k_bb))) || R.T(R.Get(E_2909, KG.k_bl))) || R.T(R.Get(E_2909, KG.k_br))))
{
#line 1312 "platform"
R.CallN(__paintBorders_297, V.Undef, c_2906, cs_2908, x_2910, y_2911, w_2912, h_2913, r_2914, (R.T(R.Get(f_2907, KG.k_first)) ? R.Get(E_2909, KG.k_bl) : ((V)0)), R.Get(E_2909, KG.k_bt), (R.T(R.Get(f_2907, KG.k_last)) ? R.Get(E_2909, KG.k_br) : ((V)0)), R.Get(E_2909, KG.k_bb));
}
#line 1313 "platform"
R.CallN(__hitPush_309, V.Undef, c_2906, R.Get(f_2907, KG.k_el), x_2910, y_2911, w_2912, h_2913);
return V.Undef;
}));
#line 1314 "platform"
__paintText_296 = R.Ctor(R.Fn("__paintText", 2, (V th4215, V c_2917, V f_2918) => {
V _t4216 = default;
V cs_2919 = default;
V sh_2920 = default;
V dpr_2921 = default;
V td_2922 = default;
#line 1314 "platform"
cs_2919 = R.Get(f_2918, KG.k_cs);
#line 1314 "platform"
if (R.T(R.Call(__hidden_287, V.Undef, cs_2919)))
{
#line 1314 "platform"
return V.Undef;
}
#line 1314 "platform"
R.Set(c_2917, KG.k_font, R.Get(f_2918, KG.k_font));
#line 1314 "platform"
R.Set(c_2917, KG.k_textBaseline, ((V)"alphabetic"));
#line 1314 "platform"
R.Set(c_2917, KG.k_textAlign, ((V)"left"));
#line 1314 "platform"
R.CallM(c_2917, KG.k__letterSpacing, (R.T(_t4216 = R.Get(f_2918, KG.k_ls)) ? _t4216 : ((V)0)));
#line 1315 "platform"
sh_2920 = R.Call(__shadows_280, V.Undef, R.Get(cs_2919, KG.k392_text_u2dshadow));
#line 1315 "platform"
dpr_2921 = __dprUI_261;
#line 1316 "platform"
if (R.T(R.Get(sh_2920, KG.k_length)))
{
#line 1316 "platform"
{
V i_2923 = default;
i_2923 = R.Sub(R.Get(sh_2920, KG.k_length), ((V)1));
for (; R.Ge(i_2923, ((V)0)); R.PostInc(ref i_2923, -1))
{
V s_2924 = default;
#line 1316 "platform"
s_2924 = R.GetI(sh_2920, i_2923);
#line 1316 "platform"
R.CallM(c_2917, KG.k_save);
#line 1316 "platform"
R.Set(c_2917, KG.k_shadowColor, R.Get(s_2924, KG.k_col));
#line 1316 "platform"
R.Set(c_2917, KG.k_shadowBlur, R.Mul(R.Get(s_2924, KG.k_blur), dpr_2921));
#line 1316 "platform"
R.Set(c_2917, KG.k_shadowOffsetX, R.Mul(R.Add(R.Get(s_2924, KG.k_ox), ((V)10000)), dpr_2921));
#line 1316 "platform"
R.Set(c_2917, KG.k_shadowOffsetY, R.Mul(R.Get(s_2924, KG.k_oy), dpr_2921));
#line 1316 "platform"
R.Set(c_2917, KG.k_fillStyle, ((V)"#000"));
#line 1316 "platform"
R.CallM(c_2917, KG.k_fillText, R.Get(f_2918, KG.k_text), R.Sub(R.Get(f_2918, KG.k_x), ((V)10000)), R.Get(f_2918, KG.k_y));
#line 1316 "platform"
R.CallM(c_2917, KG.k_restore);
}
}
}
#line 1317 "platform"
R.Set(c_2917, KG.k_fillStyle, R.Get(cs_2919, KG.k_color));
#line 1317 "platform"
R.CallM(c_2917, KG.k_fillText, R.Get(f_2918, KG.k_text), R.Get(f_2918, KG.k_x), R.Get(f_2918, KG.k_y));
#line 1317 "platform"
td_2922 = R.Get(cs_2919, KG.k398_text_u2ddecorat);
#line 1317 "platform"
if ((R.T(td_2922) && R.Ge(R.CallM(td_2922, KG.k_indexOf, ((V)"underline")), ((V)0))))
{
#line 1317 "platform"
R.CallM(c_2917, KG.k_fillRect, R.Get(f_2918, KG.k_x), R.Add(R.Get(f_2918, KG.k_y), ((V)(1.5D))), R.Get(f_2918, KG.k_w), ((V)1));
}
#line 1317 "platform"
if ((R.T(td_2922) && R.Ge(R.CallM(td_2922, KG.k_indexOf, ((V)"line-through")), ((V)0))))
{
#line 1317 "platform"
R.CallM(c_2917, KG.k_fillRect, R.Get(f_2918, KG.k_x), R.Sub(R.Get(f_2918, KG.k_y), R.Mul(R.Get(cs_2919, KG.k___fs), ((V)(0.3D)))), R.Get(f_2918, KG.k_w), ((V)1));
}
#line 1317 "platform"
R.CallM(c_2917, KG.k__letterSpacing, ((V)0));
return V.Undef;
}));
#line 1318 "platform"
__paintBorders_297 = R.Ctor(R.Fn("__paintBorders", 11, (V th4217, V[] args4217) => {
V _t4219 = default, _t4220 = default, _t4221 = default, _t4222 = default;
V c_2925 = default;
V cs_2926 = default;
V x_2927 = default;
V y_2928 = default;
V w_2929 = default;
V h_2930 = default;
V r_2931 = default;
V bl_2932 = default;
V bt_2933 = default;
V br_2934 = default;
V bb_2935 = default;
V cols_2936 = default;
V sty_2937 = default;
V ir_2938 = default;
V same_2939 = default;
V dashed_2940 = default;
V ring_2941 = default;
V inset3d_2942 = default;
V cx_2943 = default;
V cy_2944 = default;
V side_2945 = default;
c_2925 = R.Arg(args4217, 0);
cs_2926 = R.Arg(args4217, 1);
x_2927 = R.Arg(args4217, 2);
y_2928 = R.Arg(args4217, 3);
w_2929 = R.Arg(args4217, 4);
h_2930 = R.Arg(args4217, 5);
r_2931 = R.Arg(args4217, 6);
bl_2932 = R.Arg(args4217, 7);
bt_2933 = R.Arg(args4217, 8);
br_2934 = R.Arg(args4217, 9);
bb_2935 = R.Arg(args4217, 10);
#line 1318 "platform"
cols_2936 = ((V)JsObject.New().P(KG.k_t, R.Get(cs_2926, KG.k399_border_u2dtop_u2dc)).P(KG.k_r, R.Get(cs_2926, KG.k400_border_u2dright)).P(KG.k_b, R.Get(cs_2926, KG.k401_border_u2dbotto)).P(KG.k_l, R.Get(cs_2926, KG.k403_border_u2dleft_u2d)));
#line 1318 "platform"
{
foreach (V _it4218 in R.ForIn(cols_2936))
{
V k_2946 = default;
k_2946 = _it4218;
{
#line 1318 "platform"
if (R.T(R.CallM(((V)R.Re("currentcolor", "i")), KG.k_test, R.GetI(cols_2936, k_2946))))
{
#line 1318 "platform"
R.SetI(cols_2936, k_2946, R.Get(cs_2926, KG.k_color));
}
}
}
}
#line 1319 "platform"
sty_2937 = ((V)JsObject.New().P(KG.k_t, R.Get(cs_2926, KG.k404_border_u2dtop_u2ds)).P(KG.k_r, R.Get(cs_2926, KG.k405_border_u2dright)).P(KG.k_b, R.Get(cs_2926, KG.k406_border_u2dbotto)).P(KG.k_l, R.Get(cs_2926, KG.k407_border_u2dleft_u2d)));
#line 1320 "platform"
ir_2938 = R.Call(__shrinkR_278, V.Undef, r_2931, bt_2933, br_2934, bb_2935, bl_2932);
#line 1320 "platform"
same_2939 = (R.T(_t4219 = (R.T(_t4220 = (R.T(_t4221 = V.Bool(R.SEq(R.Get(cols_2936, KG.k_t), R.Get(cols_2936, KG.k_r)))) ? V.Bool(R.SEq(R.Get(cols_2936, KG.k_r), R.Get(cols_2936, KG.k_b))) : _t4221)) ? V.Bool(R.SEq(R.Get(cols_2936, KG.k_b), R.Get(cols_2936, KG.k_l))) : _t4220)) ? V.Bool(R.SEq(R.Add(R.Add(R.Add(V.Bool(R.Gt(bt_2933, ((V)0))), V.Bool(R.Gt(br_2934, ((V)0)))), V.Bool(R.Gt(bb_2935, ((V)0)))), V.Bool(R.Gt(bl_2932, ((V)0)))), ((V)4))) : _t4219);
#line 1321 "platform"
dashed_2940 = (R.T(_t4222 = V.Bool(R.SEq(R.Get(sty_2937, KG.k_t), ((V)"dashed")))) ? _t4222 : V.Bool(R.SEq(R.Get(sty_2937, KG.k_t), ((V)"dotted"))));
#line 1322 "platform"
if (((((R.T(dashed_2940) && R.T(same_2939)) && R.SEq(bt_2933, br_2934)) && R.SEq(bt_2933, bb_2935)) && R.SEq(bt_2933, bl_2932)))
{
#line 1322 "platform"
R.CallM(c_2925, KG.k_save);
#line 1322 "platform"
R.Set(c_2925, KG.k_strokeStyle, R.Get(cols_2936, KG.k_t));
#line 1322 "platform"
R.Set(c_2925, KG.k_lineWidth, bt_2933);
#line 1322 "platform"
R.CallM(c_2925, KG.k_setLineDash, (R.SEq(R.Get(sty_2937, KG.k_t), ((V)"dotted")) ? ((V)R.Arr(bt_2933, bt_2933)) : ((V)R.Arr(R.Mul(bt_2933, ((V)3)), R.Mul(bt_2933, ((V)3))))));
#line 1322 "platform"
R.CallN(__rrPath_276, V.Undef, c_2925, R.Add(x_2927, R.Div(bt_2933, ((V)2))), R.Add(y_2928, R.Div(bt_2933, ((V)2))), R.Sub(w_2929, bt_2933), R.Sub(h_2930, bt_2933), R.Call(__shrinkR_278, V.Undef, r_2931, R.Div(bt_2933, ((V)2)), R.Div(bt_2933, ((V)2)), R.Div(bt_2933, ((V)2)), R.Div(bt_2933, ((V)2))));
#line 1322 "platform"
R.CallM(c_2925, KG.k_stroke);
#line 1322 "platform"
R.CallM(c_2925, KG.k_restore);
#line 1322 "platform"
return V.Undef;
}
#line 1323 "platform"
ring_2941 = ((V)R.Fn("ring", 0, (V _ath4223) => {
#line 1323 "platform"
R.CallM(c_2925, KG.k_beginPath);
#line 1323 "platform"
if (R.T(R.CallM(r_2931, KG.k_some, ((V)R.Fn("", 1, (V _ath4224, V v_2947) => {
return V.Bool(R.Gt(v_2947, ((V)0)));
})))))
{
#line 1323 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2925, x_2927, y_2928, w_2929, h_2930, r_2931);
#line 1323 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2925, R.Add(x_2927, bl_2932), R.Add(y_2928, bt_2933), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(w_2929, bl_2932), br_2934)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(h_2930, bt_2933), bb_2935)), ir_2938);
}
else
{
#line 1323 "platform"
R.CallM(c_2925, KG.k_rect, x_2927, y_2928, w_2929, h_2930);
#line 1323 "platform"
R.CallM(c_2925, KG.k_rect, R.Add(x_2927, bl_2932), R.Add(y_2928, bt_2933), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(w_2929, bl_2932), br_2934)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(R.Sub(h_2930, bt_2933), bb_2935)));
}
return V.Undef;
}));
#line 1324 "platform"
inset3d_2942 = ((V)R.Fn("inset3d", 1, (V _ath4225, V s_2948) => {
V _t4226 = default, _t4227 = default, _t4228 = default;
return (R.T(_t4226 = (R.T(_t4227 = (R.T(_t4228 = V.Bool(R.SEq(s_2948, ((V)"inset")))) ? _t4228 : V.Bool(R.SEq(s_2948, ((V)"outset"))))) ? _t4227 : V.Bool(R.SEq(s_2948, ((V)"groove"))))) ? _t4226 : V.Bool(R.SEq(s_2948, ((V)"ridge"))));
}));
#line 1325 "platform"
if ((R.T(same_2939) && !R.T(R.Call(inset3d_2942, V.Undef, R.Get(sty_2937, KG.k_t)))))
{
#line 1325 "platform"
R.Set(c_2925, KG.k_fillStyle, R.Get(cols_2936, KG.k_t));
#line 1325 "platform"
R.Call(ring_2941, V.Undef);
#line 1325 "platform"
R.CallM(c_2925, KG.k_fill, ((V)"evenodd"));
#line 1325 "platform"
return V.Undef;
}
#line 1326 "platform"
cx_2943 = R.Add(x_2927, R.Div(w_2929, ((V)2)));
cy_2944 = R.Add(y_2928, R.Div(h_2930, ((V)2)));
#line 1327 "platform"
side_2945 = ((V)R.Fn("side", 5, (V _ath4229, V k_2949, V wd_2950, V poly_2951, V col_2952, V st_2953) => {
V _t4230 = default, _t4231 = default, _t4232 = default;
V cc_2954 = default;
#line 1327 "platform"
if (((R.Le(wd_2950, ((V)0)) || R.SEq(st_2953, ((V)"none"))) || R.SEq(st_2953, ((V)"hidden"))))
{
#line 1327 "platform"
return V.Undef;
}
#line 1327 "platform"
cc_2954 = col_2952;
#line 1327 "platform"
if (R.T(R.Call(inset3d_2942, V.Undef, st_2953)))
{
V p_2955 = default;
V dark_2956 = default;
V f_2957 = default;
#line 1327 "platform"
p_2955 = (R.T(_t4230 = R.Call(__parseColor_38, V.Undef, col_2952)) ? _t4230 : ((V)R.Arr(((V)0), ((V)0), ((V)0), ((V)1))));
#line 1327 "platform"
dark_2956 = V.Bool(R.SEq((R.T(_t4231 = V.Bool(R.SEq(k_2949, ((V)"t")))) ? _t4231 : V.Bool(R.SEq(k_2949, ((V)"l")))), (R.T(_t4232 = V.Bool(R.SEq(st_2953, ((V)"inset")))) ? _t4232 : V.Bool(R.SEq(st_2953, ((V)"groove"))))));
#line 1327 "platform"
f_2957 = (R.T(dark_2956) ? ((V)(0.6D)) : ((V)1));
#line 1327 "platform"
cc_2954 = R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(((V)"rgba("), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(R.GetI(p_2955, ((V)0)), f_2957))), ((V)",")), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(R.GetI(p_2955, ((V)1)), f_2957))), ((V)",")), R.CallM(GL.c_Math.Get(), KG.k_round, R.Mul(R.GetI(p_2955, ((V)2)), f_2957))), ((V)",")), R.GetI(p_2955, ((V)3))), ((V)")"));
}
#line 1327 "platform"
R.CallM(c_2925, KG.k_save);
#line 1327 "platform"
R.Call(ring_2941, V.Undef);
#line 1327 "platform"
R.CallM(c_2925, KG.k_clip, ((V)"evenodd"));
#line 1327 "platform"
R.CallM(c_2925, KG.k_beginPath);
#line 1327 "platform"
R.CallM(c_2925, KG.k_moveTo, R.GetI(poly_2951, ((V)0)), R.GetI(poly_2951, ((V)1)));
#line 1327 "platform"
{
V i_2958 = default;
i_2958 = ((V)2);
for (; R.Lt(i_2958, R.Get(poly_2951, KG.k_length)); i_2958 = R.Add(i_2958, ((V)2)))
{
#line 1327 "platform"
R.CallM(c_2925, KG.k_lineTo, R.GetI(poly_2951, i_2958), R.GetI(poly_2951, R.Add(i_2958, ((V)1))));
}
}
#line 1327 "platform"
R.CallM(c_2925, KG.k_closePath);
#line 1327 "platform"
R.CallM(c_2925, KG.k_clip);
#line 1327 "platform"
R.Set(c_2925, KG.k_fillStyle, cc_2954);
#line 1327 "platform"
R.CallM(c_2925, KG.k_fillRect, x_2927, y_2928, w_2929, h_2930);
#line 1327 "platform"
R.CallM(c_2925, KG.k_restore);
return V.Undef;
}));
#line 1328 "platform"
R.Call(side_2945, V.Undef, ((V)"t"), bt_2933, ((V)R.Arr(x_2927, y_2928, R.Add(x_2927, w_2929), y_2928, R.Sub(R.Add(x_2927, w_2929), br_2934), R.Add(y_2928, bt_2933), R.Add(x_2927, bl_2932), R.Add(y_2928, bt_2933))), R.Get(cols_2936, KG.k_t), R.Get(sty_2937, KG.k_t));
#line 1329 "platform"
R.Call(side_2945, V.Undef, ((V)"r"), br_2934, ((V)R.Arr(R.Add(x_2927, w_2929), y_2928, R.Add(x_2927, w_2929), R.Add(y_2928, h_2930), R.Sub(R.Add(x_2927, w_2929), br_2934), R.Sub(R.Add(y_2928, h_2930), bb_2935), R.Sub(R.Add(x_2927, w_2929), br_2934), R.Add(y_2928, bt_2933))), R.Get(cols_2936, KG.k_r), R.Get(sty_2937, KG.k_r));
#line 1330 "platform"
R.Call(side_2945, V.Undef, ((V)"b"), bb_2935, ((V)R.Arr(x_2927, R.Add(y_2928, h_2930), R.Add(x_2927, w_2929), R.Add(y_2928, h_2930), R.Sub(R.Add(x_2927, w_2929), br_2934), R.Sub(R.Add(y_2928, h_2930), bb_2935), R.Add(x_2927, bl_2932), R.Sub(R.Add(y_2928, h_2930), bb_2935))), R.Get(cols_2936, KG.k_b), R.Get(sty_2937, KG.k_b));
#line 1331 "platform"
R.Call(side_2945, V.Undef, ((V)"l"), bl_2932, ((V)R.Arr(x_2927, y_2928, x_2927, R.Add(y_2928, h_2930), R.Add(x_2927, bl_2932), R.Sub(R.Add(y_2928, h_2930), bb_2935), R.Add(x_2927, bl_2932), R.Add(y_2928, bt_2933))), R.Get(cols_2936, KG.k_l), R.Get(sty_2937, KG.k_l));
return V.Undef;
}));
#line 1332 "platform"
__paintBox_298 = R.Ctor(R.Fn("__paintBox", 2, (V th4233, V c_2959, V e_2960) => {
V cs_2961 = default;
V b_2962 = default;
V x_2963 = default;
V y_2964 = default;
V w_2965 = default;
V h_2966 = default;
V r_2967 = default;
V dpr_2968 = default;
V shs_2969 = default;
V bgc_2970 = default;
V pc_2971 = default;
V bimg_2972 = default;
#line 1332 "platform"
cs_2961 = R.Get(e_2960, KG.k__cs);
b_2962 = R.Get(e_2960, KG.k__box);
#line 1332 "platform"
if ((!R.T(b_2962) || R.T(R.Get(b_2962, KG.k_inl))))
{
#line 1332 "platform"
return V.Undef;
}
#line 1332 "platform"
x_2963 = R.Get(b_2962, KG.k_bx);
y_2964 = R.Get(b_2962, KG.k_by);
w_2965 = R.Get(b_2962, KG.k_bw);
h_2966 = R.Get(b_2962, KG.k_bh);
#line 1332 "platform"
if (R.SEq(e_2960, __gameCanvasEl_258))
{
#line 1332 "platform"
__gameRect_284 = ((V)R.Arr(x_2963, y_2964, w_2965, h_2966));
#line 1332 "platform"
R.CallM(c_2959, KG.k_clearRect, x_2963, y_2964, w_2965, h_2966);
#line 1332 "platform"
R.CallN(__hitPush_309, V.Undef, c_2959, e_2960, x_2963, y_2964, w_2965, h_2966);
#line 1332 "platform"
return V.Undef;
}
#line 1333 "platform"
if (R.T(R.Call(__hidden_287, V.Undef, cs_2961)))
{
#line 1333 "platform"
if (R.SNe(R.Get(e_2960, KG.k__tag), ((V)"svg")))
{
#line 1333 "platform"
R.Call(__paintReplaced_301, V.Undef, c_2959, e_2960, V.True);
}
#line 1333 "platform"
return V.Undef;
}
#line 1334 "platform"
r_2967 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_2961).P(KG.k_bw, w_2965).P(KG.k_bh, h_2966)));
#line 1334 "platform"
dpr_2968 = __dprUI_261;
#line 1336 "platform"
shs_2969 = R.Call(__shadows_280, V.Undef, R.Get(cs_2961, KG.k413_box_u2dshadow));
#line 1337 "platform"
{
V i_2973 = default;
i_2973 = R.Sub(R.Get(shs_2969, KG.k_length), ((V)1));
for (; R.Ge(i_2973, ((V)0)); R.PostInc(ref i_2973, -1))
{
V s_2974 = default;
V sp_2975 = default;
#line 1337 "platform"
s_2974 = R.GetI(shs_2969, i_2973);
#line 1337 "platform"
if (R.T(R.Get(s_2974, KG.k_inset)))
{
#line 1337 "platform"
continue;
}
#line 1337 "platform"
R.CallM(c_2959, KG.k_save);
#line 1337 "platform"
R.CallM(c_2959, KG.k_beginPath);
#line 1337 "platform"
R.CallM(c_2959, KG.k_rect, ((V)(-100000)), ((V)(-100000)), R.Add(((V)200000), GL.c_innerWidth.Get()), R.Add(((V)200000), GL.c_innerHeight.Get()));
#line 1337 "platform"
if (R.T(R.CallM(r_2967, KG.k_some, ((V)R.Fn("", 1, (V _ath4234, V v_2976) => {
return V.Bool(R.Gt(v_2976, ((V)0)));
})))))
{
#line 1337 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2959, x_2963, y_2964, w_2965, h_2966, r_2967);
}
else
{
#line 1337 "platform"
R.CallM(c_2959, KG.k_rect, x_2963, y_2964, w_2965, h_2966);
}
#line 1337 "platform"
R.CallM(c_2959, KG.k_clip, ((V)"evenodd"));
#line 1338 "platform"
R.Set(c_2959, KG.k_shadowColor, R.Get(s_2974, KG.k_col));
#line 1338 "platform"
R.Set(c_2959, KG.k_shadowBlur, R.Mul(R.Get(s_2974, KG.k_blur), dpr_2968));
#line 1338 "platform"
R.Set(c_2959, KG.k_shadowOffsetX, R.Mul(R.Add(R.Get(s_2974, KG.k_ox), ((V)20000)), dpr_2968));
#line 1338 "platform"
R.Set(c_2959, KG.k_shadowOffsetY, R.Mul(R.Get(s_2974, KG.k_oy), dpr_2968));
#line 1338 "platform"
R.Set(c_2959, KG.k_fillStyle, ((V)"#000"));
#line 1338 "platform"
sp_2975 = R.Get(s_2974, KG.k_spread);
#line 1338 "platform"
R.CallN(__rrPath_276, V.Undef, c_2959, R.Sub(R.Sub(x_2963, sp_2975), ((V)20000)), R.Sub(y_2964, sp_2975), R.Add(w_2965, R.Mul(sp_2975, ((V)2))), R.Add(h_2966, R.Mul(sp_2975, ((V)2))), R.Call(__expandR_279, V.Undef, r_2967, sp_2975));
#line 1338 "platform"
R.CallM(c_2959, KG.k_fill);
#line 1338 "platform"
R.CallM(c_2959, KG.k_restore);
}
}
#line 1340 "platform"
bgc_2970 = R.Get(cs_2961, KG.k387_background_u2dc);
#line 1340 "platform"
pc_2971 = R.Call(__parseColor_38, V.Undef, bgc_2970);
#line 1341 "platform"
bimg_2972 = R.Get(cs_2961, KG.k388_background_u2di);
#line 1342 "platform"
if (((R.T(pc_2971) && R.Gt(R.GetI(pc_2971, ((V)3)), ((V)0))) || (R.T(bimg_2972) && R.SNe(bimg_2972, ((V)"none")))))
{
#line 1342 "platform"
R.CallM(c_2959, KG.k_save);
#line 1342 "platform"
R.CallN(__rrPath_276, V.Undef, c_2959, x_2963, y_2964, w_2965, h_2966, r_2967);
#line 1342 "platform"
R.CallM(c_2959, KG.k_clip);
#line 1342 "platform"
if ((R.T(pc_2971) && R.Gt(R.GetI(pc_2971, ((V)3)), ((V)0))))
{
#line 1342 "platform"
R.Set(c_2959, KG.k_fillStyle, bgc_2970);
#line 1342 "platform"
R.CallM(c_2959, KG.k_fillRect, x_2963, y_2964, w_2965, h_2966);
}
#line 1342 "platform"
if ((R.T(bimg_2972) && R.SNe(bimg_2972, ((V)"none"))))
{
#line 1342 "platform"
{
foreach (V _it4235 in R.Iter(R.CallM(R.Call(__splitTop_148, V.Undef, bimg_2972, ((V)",")), KG.k_reverse)))
{
V img_2977 = default;
img_2977 = _it4235;
{
#line 1342 "platform"
if ((R.SNe(img_2977, ((V)"none")) && R.Ge(R.CallM(img_2977, KG.k_indexOf, ((V)"gradient")), ((V)0))))
{
#line 1342 "platform"
R.CallN(__paintGradient_282, V.Undef, c_2959, img_2977, x_2963, y_2964, w_2965, h_2966);
}
}
}
}
}
#line 1342 "platform"
R.CallM(c_2959, KG.k_restore);
}
#line 1344 "platform"
{
V i_2978 = default;
i_2978 = R.Sub(R.Get(shs_2969, KG.k_length), ((V)1));
for (; R.Ge(i_2978, ((V)0)); R.PostInc(ref i_2978, -1))
{
V s_2979 = default;
V px_2980 = default;
V py_2981 = default;
V pw_2982 = default;
V ph_2983 = default;
V ir_2984 = default;
#line 1344 "platform"
s_2979 = R.GetI(shs_2969, i_2978);
#line 1344 "platform"
if (!R.T(R.Get(s_2979, KG.k_inset)))
{
#line 1344 "platform"
continue;
}
#line 1344 "platform"
px_2980 = R.Add(x_2963, R.Get(b_2962, KG.k_blw));
py_2981 = R.Add(y_2964, R.Get(b_2962, KG.k_btw));
pw_2982 = R.Get(b_2962, KG.k_pw);
ph_2983 = R.Get(b_2962, KG.k_ph);
#line 1344 "platform"
ir_2984 = R.Call(__shrinkR_278, V.Undef, r_2967, R.Get(b_2962, KG.k_btw), R.Get(b_2962, KG.k_brw), R.Get(b_2962, KG.k_bbw), R.Get(b_2962, KG.k_blw));
#line 1344 "platform"
R.CallM(c_2959, KG.k_save);
#line 1344 "platform"
R.CallN(__rrPath_276, V.Undef, c_2959, px_2980, py_2981, pw_2982, ph_2983, ir_2984);
#line 1344 "platform"
R.CallM(c_2959, KG.k_clip);
#line 1344 "platform"
R.Set(c_2959, KG.k_shadowColor, R.Get(s_2979, KG.k_col));
#line 1344 "platform"
R.Set(c_2959, KG.k_shadowBlur, R.Mul(R.Get(s_2979, KG.k_blur), dpr_2968));
#line 1344 "platform"
R.Set(c_2959, KG.k_shadowOffsetX, R.Mul(R.Add(R.Get(s_2979, KG.k_ox), ((V)20000)), dpr_2968));
#line 1344 "platform"
R.Set(c_2959, KG.k_shadowOffsetY, R.Mul(R.Get(s_2979, KG.k_oy), dpr_2968));
#line 1344 "platform"
R.Set(c_2959, KG.k_fillStyle, ((V)"#000"));
#line 1344 "platform"
R.CallM(c_2959, KG.k_beginPath);
#line 1344 "platform"
R.CallM(c_2959, KG.k_rect, R.Sub(R.Sub(px_2980, ((V)1000)), ((V)20000)), R.Sub(py_2981, ((V)1000)), R.Add(pw_2982, ((V)2000)), R.Add(ph_2983, ((V)2000)));
#line 1344 "platform"
R.CallN(__rrAppend_277, V.Undef, c_2959, R.Sub(R.Add(px_2980, R.Get(s_2979, KG.k_spread)), ((V)20000)), R.Add(py_2981, R.Get(s_2979, KG.k_spread)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(pw_2982, R.Mul(R.Get(s_2979, KG.k_spread), ((V)2)))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub(ph_2983, R.Mul(R.Get(s_2979, KG.k_spread), ((V)2)))), R.Call(__shrinkR_278, V.Undef, ir_2984, R.Get(s_2979, KG.k_spread), R.Get(s_2979, KG.k_spread), R.Get(s_2979, KG.k_spread), R.Get(s_2979, KG.k_spread)));
#line 1344 "platform"
R.CallM(c_2959, KG.k_fill, ((V)"evenodd"));
#line 1344 "platform"
R.CallM(c_2959, KG.k_restore);
}
}
#line 1345 "platform"
if ((((R.T(R.Get(b_2962, KG.k_btw)) || R.T(R.Get(b_2962, KG.k_brw))) || R.T(R.Get(b_2962, KG.k_bbw))) || R.T(R.Get(b_2962, KG.k_blw))))
{
#line 1345 "platform"
R.CallN(__paintBorders_297, V.Undef, c_2959, cs_2961, x_2963, y_2964, w_2965, h_2966, r_2967, R.Get(b_2962, KG.k_blw), R.Get(b_2962, KG.k_btw), R.Get(b_2962, KG.k_brw), R.Get(b_2962, KG.k_bbw));
}
#line 1346 "platform"
if (((R.T(R.Get(cs_2961, KG.k_outline)) && R.SNe(R.Get(cs_2961, KG.k_outline), ((V)"none"))) && !R.T(R.CallM(((V)R.Re("^0", "")), KG.k_test, R.Get(cs_2961, KG.k_outline)))))
{
V p_2985 = default;
V ow_2986 = default;
#line 1346 "platform"
p_2985 = R.Call(__parseBorder_154, V.Undef, R.Get(cs_2961, KG.k_outline));
#line 1346 "platform"
ow_2986 = R.Call(__px_195, V.Undef, R.GetI(p_2985, ((V)0)), ((V)JsObject.New().P(KG.k_pct, ((V)0)).P(KG.k_fs, R.Get(cs_2961, KG.k___fs))));
#line 1346 "platform"
if ((R.Gt(ow_2986, ((V)0)) && R.SNe(R.GetI(p_2985, ((V)1)), ((V)"none"))))
{
#line 1346 "platform"
R.CallM(c_2959, KG.k_save);
#line 1346 "platform"
R.Set(c_2959, KG.k_strokeStyle, (R.SEq(R.GetI(p_2985, ((V)2)), ((V)"currentcolor")) ? R.Get(cs_2961, KG.k_color) : R.GetI(p_2985, ((V)2))));
#line 1346 "platform"
R.Set(c_2959, KG.k_lineWidth, ow_2986);
#line 1346 "platform"
R.CallN(__rrPath_276, V.Undef, c_2959, R.Sub(x_2963, R.Div(ow_2986, ((V)2))), R.Sub(y_2964, R.Div(ow_2986, ((V)2))), R.Add(w_2965, ow_2986), R.Add(h_2966, ow_2986), R.Call(__expandR_279, V.Undef, r_2967, R.Div(ow_2986, ((V)2))));
#line 1346 "platform"
R.CallM(c_2959, KG.k_stroke);
#line 1346 "platform"
R.CallM(c_2959, KG.k_restore);
}
}
#line 1347 "platform"
R.Call(__paintReplaced_301, V.Undef, c_2959, e_2960, V.False);
#line 1348 "platform"
if (R.SEq(R.Get(cs_2961, KG.k_display), ((V)"list-item")))
{
#line 1348 "platform"
R.Call(__paintMarker_300, V.Undef, c_2959, e_2960, cs_2961, b_2962);
}
#line 1349 "platform"
R.CallN(__hitPush_309, V.Undef, c_2959, e_2960, x_2963, y_2964, w_2965, h_2966);
return V.Undef;
}));
#line 1350 "platform"
__firstLine_299 = R.Ctor(R.Fn("__firstLine", 1, (V th4236, V b_2987) => {
#line 1350 "platform"
if ((R.T(R.Get(b_2987, KG.k_lines)) && R.T(R.Get(R.Get(b_2987, KG.k_lines), KG.k_length))))
{
#line 1350 "platform"
return R.GetI(R.Get(b_2987, KG.k_lines), ((V)0));
}
#line 1350 "platform"
if (R.T(R.Get(b_2987, KG.k_anonLines)))
{
#line 1350 "platform"
{
foreach (V _it4237 in R.Iter(R.Get(b_2987, KG.k_anonLines)))
{
V L_2988 = default;
L_2988 = _it4237;
{
#line 1350 "platform"
if ((R.T(L_2988) && R.T(R.Get(L_2988, KG.k_length))))
{
#line 1350 "platform"
return R.GetI(L_2988, ((V)0));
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
__paintMarker_300 = R.Ctor(R.Fn("__paintMarker", 4, (V th4238, V c_2989, V e_2990, V cs_2991, V b_2992) => {
V _t4239 = default;
V t_2993 = default;
V m_2994 = default;
V f_2995 = default;
V fm_2996 = default;
V ln_2997 = default;
V base_2998 = default;
V cx_2999 = default;
#line 1351 "platform"
t_2993 = (R.T(_t4239 = R.Get(cs_2991, KG.k415_list_u2dstyle_u2dt)) ? _t4239 : ((V)"disc"));
#line 1351 "platform"
if ((R.SEq(t_2993, ((V)"none")) || R.SEq(R.Get(cs_2991, KG.k416_list_u2dstyle_u2dp), ((V)"inside"))))
{
#line 1351 "platform"
return V.Undef;
}
#line 1351 "platform"
m_2994 = V.Undef;
#line 1352 "platform"
if (R.SEq(t_2993, ((V)"disc")))
{
#line 1352 "platform"
m_2994 = ((V)"• ");
}
else
{
#line 1352 "platform"
if (R.SEq(t_2993, ((V)"circle")))
{
#line 1352 "platform"
m_2994 = ((V)"◦ ");
}
else
{
#line 1352 "platform"
if (R.SEq(t_2993, ((V)"square")))
{
#line 1352 "platform"
m_2994 = ((V)"▪ ");
}
else
{
#line 1352 "platform"
if (R.SEq(t_2993, ((V)"decimal")))
{
V n_3000 = default;
V p_3001 = default;
#line 1352 "platform"
n_3000 = ((V)1);
#line 1352 "platform"
p_3001 = R.Get(e_2990, KG.k_previousElementSibling);
#line 1352 "platform"
while (R.T(p_3001))
{
#line 1352 "platform"
if (R.SEq(R.Get(p_3001, KG.k__tag), ((V)"li")))
{
#line 1352 "platform"
R.PostInc(ref n_3000, 1);
}
#line 1352 "platform"
p_3001 = R.Get(p_3001, KG.k_previousElementSibling);
}
#line 1352 "platform"
m_2994 = R.Add(n_3000, ((V)". "));
}
else
{
#line 1352 "platform"
m_2994 = ((V)"• ");
}
}
}
}
#line 1353 "platform"
f_2995 = R.Call(__fontOf_196, V.Undef, cs_2991);
#line 1353 "platform"
fm_2996 = R.Call(__fontMetrics_198, V.Undef, f_2995);
#line 1353 "platform"
ln_2997 = R.Call(__firstLine_299, V.Undef, b_2992);
#line 1353 "platform"
base_2998 = ((R.T(ln_2997) && !(R.Get(ln_2997, KG.k_bo)).IsUndef) ? R.Add(R.Get(ln_2997, KG.k_y), R.Get(ln_2997, KG.k_bo)) : V.Null);
#line 1354 "platform"
if ((base_2998).IsNullish)
{
V k_3002 = default;
#line 1354 "platform"
k_3002 = R.Get(e_2990, KG.k_firstElementChild);
#line 1354 "platform"
while (((R.T(k_3002) && R.T(R.Get(k_3002, KG.k__box))) && (base_2998).IsNullish))
{
V l2_3003 = default;
#line 1354 "platform"
l2_3003 = R.Call(__firstLine_299, V.Undef, R.Get(k_3002, KG.k__box));
#line 1354 "platform"
if ((R.T(l2_3003) && !(R.Get(l2_3003, KG.k_bo)).IsUndef))
{
#line 1354 "platform"
base_2998 = R.Add(R.Get(l2_3003, KG.k_y), R.Get(l2_3003, KG.k_bo));
}
#line 1354 "platform"
k_3002 = R.Get(k_3002, KG.k_firstElementChild);
}
}
#line 1355 "platform"
if ((base_2998).IsNullish)
{
#line 1355 "platform"
base_2998 = R.Add(R.Add(R.Add(R.Get(b_2992, KG.k_by), R.Get(b_2992, KG.k_btw)), R.Get(b_2992, KG.k_pt)), R.Get(fm_2996, KG.k_asc));
}
#line 1356 "platform"
cx_2999 = R.Add(R.Add(R.Get(b_2992, KG.k_bx), R.Get(b_2992, KG.k_blw)), R.Get(b_2992, KG.k_pl));
#line 1356 "platform"
R.CallM(c_2989, KG.k_save);
#line 1356 "platform"
R.Set(c_2989, KG.k_font, f_2995);
#line 1356 "platform"
R.Set(c_2989, KG.k_fillStyle, R.Get(cs_2991, KG.k_color));
#line 1356 "platform"
R.Set(c_2989, KG.k_textAlign, ((V)"right"));
#line 1356 "platform"
R.Set(c_2989, KG.k_textBaseline, ((V)"alphabetic"));
#line 1356 "platform"
R.CallM(c_2989, KG.k_fillText, m_2994, cx_2999, base_2998);
#line 1356 "platform"
R.CallM(c_2989, KG.k_restore);
return V.Undef;
}));
#line 1357 "platform"
__paintReplaced_301 = R.Ctor(R.Fn("__paintReplaced", 3, (V th4240, V c_3004, V e_3005, V hidden_3006) => {
V _t4242 = default;
V b_3007 = default;
V cs_3008 = default;
V t_3009 = default;
V cx_3010 = default;
V cy_3011 = default;
V cw_3012 = default;
V ch_3013 = default;
#line 1357 "platform"
if (R.T(hidden_3006))
{
#line 1357 "platform"
return V.Undef;
}
#line 1357 "platform"
b_3007 = R.Get(e_3005, KG.k__box);
cs_3008 = R.Get(e_3005, KG.k__cs);
#line 1357 "platform"
t_3009 = R.Get(e_3005, KG.k__tag);
#line 1357 "platform"
cx_3010 = R.Add(R.Add(R.Get(b_3007, KG.k_bx), R.Get(b_3007, KG.k_blw)), R.Get(b_3007, KG.k_pl));
cy_3011 = R.Add(R.Add(R.Get(b_3007, KG.k_by), R.Get(b_3007, KG.k_btw)), R.Get(b_3007, KG.k_pt));
cw_3012 = R.Sub(R.Sub(R.Sub(R.Sub(R.Get(b_3007, KG.k_bw), R.Get(b_3007, KG.k_blw)), R.Get(b_3007, KG.k_brw)), R.Get(b_3007, KG.k_pl)), R.Get(b_3007, KG.k_pr));
ch_3013 = R.Sub(R.Sub(R.Sub(R.Sub(R.Get(b_3007, KG.k_bh), R.Get(b_3007, KG.k_btw)), R.Get(b_3007, KG.k_bbw)), R.Get(b_3007, KG.k_pt)), R.Get(b_3007, KG.k_pb));
#line 1358 "platform"
if (R.SEq(t_3009, ((V)"canvas")))
{
V dx_3014 = default;
V dy_3015 = default;
V dw_3016 = default;
V dh_3017 = default;
V sx_3018 = default;
V sy_3019 = default;
V sw_3020 = default;
V sh_3021 = default;
V of_3022 = default;
V r_3023 = default;
V ir_3024 = default;
V rounded_3025 = default;
V pix_3026 = default;
#line 1358 "platform"
if ((((!R.T(R.Get(e_3005, KG.k_width)) || !R.T(R.Get(e_3005, KG.k_height))) || R.Le(cw_3012, ((V)0))) || R.Le(ch_3013, ((V)0))))
{
#line 1358 "platform"
return V.Undef;
}
#line 1358 "platform"
dx_3014 = cx_3010;
dy_3015 = cy_3011;
dw_3016 = cw_3012;
dh_3017 = ch_3013;
sx_3018 = ((V)0);
sy_3019 = ((V)0);
sw_3020 = R.Get(e_3005, KG.k_width);
sh_3021 = R.Get(e_3005, KG.k_height);
#line 1358 "platform"
of_3022 = R.Get(cs_3008, KG.k418_object_u2dfit);
#line 1358 "platform"
if ((R.SEq(of_3022, ((V)"cover")) || R.SEq(of_3022, ((V)"contain"))))
{
V ar_3027 = default;
V br_3028 = default;
#line 1358 "platform"
ar_3027 = R.Div(sw_3020, sh_3021);
br_3028 = R.Div(cw_3012, ch_3013);
#line 1358 "platform"
if (R.SEq(V.Bool(R.SEq(of_3022, ((V)"cover"))), V.Bool(R.Gt(ar_3027, br_3028))))
{
#line 1358 "platform"
if (R.SEq(of_3022, ((V)"cover")))
{
V nw_3029 = default;
#line 1358 "platform"
nw_3029 = R.Mul(sh_3021, br_3028);
#line 1358 "platform"
sx_3018 = R.Div(R.Sub(sw_3020, nw_3029), ((V)2));
#line 1358 "platform"
sw_3020 = nw_3029;
}
else
{
V nh_3030 = default;
#line 1358 "platform"
nh_3030 = R.Div(cw_3012, ar_3027);
#line 1358 "platform"
dy_3015 = R.Add(cy_3011, R.Div(R.Sub(ch_3013, nh_3030), ((V)2)));
#line 1358 "platform"
dh_3017 = nh_3030;
}
}
else
{
#line 1358 "platform"
if (R.SEq(of_3022, ((V)"cover")))
{
V nh_3031 = default;
#line 1358 "platform"
nh_3031 = R.Div(sw_3020, br_3028);
#line 1358 "platform"
sy_3019 = R.Div(R.Sub(sh_3021, nh_3031), ((V)2));
#line 1358 "platform"
sh_3021 = nh_3031;
}
else
{
V nw_3032 = default;
#line 1358 "platform"
nw_3032 = R.Mul(ch_3013, ar_3027);
#line 1358 "platform"
dx_3014 = R.Add(cx_3010, R.Div(R.Sub(cw_3012, nw_3032), ((V)2)));
#line 1358 "platform"
dw_3016 = nw_3032;
}
}
}
#line 1359 "platform"
r_3023 = R.Call(__rr_275, V.Undef, ((V)JsObject.New().P(KG.k_cs, cs_3008).P(KG.k_bw, R.Get(b_3007, KG.k_bw)).P(KG.k_bh, R.Get(b_3007, KG.k_bh))));
#line 1359 "platform"
ir_3024 = R.Call(__shrinkR_278, V.Undef, r_3023, R.Add(R.Get(b_3007, KG.k_btw), R.Get(b_3007, KG.k_pt)), R.Add(R.Get(b_3007, KG.k_brw), R.Get(b_3007, KG.k_pr)), R.Add(R.Get(b_3007, KG.k_bbw), R.Get(b_3007, KG.k_pb)), R.Add(R.Get(b_3007, KG.k_blw), R.Get(b_3007, KG.k_pl)));
#line 1359 "platform"
rounded_3025 = R.CallM(ir_3024, KG.k_some, ((V)R.Fn("", 1, (V _ath4241, V v_3033) => {
return V.Bool(R.Gt(v_3033, ((V)0)));
})));
#line 1359 "platform"
if (R.T(rounded_3025))
{
#line 1359 "platform"
R.CallM(c_3004, KG.k_save);
#line 1359 "platform"
R.CallN(__rrPath_276, V.Undef, c_3004, cx_3010, cy_3011, cw_3012, ch_3013, ir_3024);
#line 1359 "platform"
R.CallM(c_3004, KG.k_clip);
}
#line 1359 "platform"
pix_3026 = (R.T(_t4242 = V.Bool(R.SEq(R.Get(cs_3008, KG.k419_image_u2drender), ((V)"pixelated")))) ? _t4242 : V.Bool(R.SEq(R.Get(cs_3008, KG.k419_image_u2drender), ((V)"crisp-edges"))));
#line 1359 "platform"
if (R.T(pix_3026))
{
#line 1359 "platform"
R.Set(c_3004, KG.k_imageSmoothingEnabled, V.False);
}
#line 1359 "platform"
R.CallMN(c_3004, KG.k_drawImage, e_3005, sx_3018, sy_3019, sw_3020, sh_3021, dx_3014, dy_3015, dw_3016, dh_3017);
#line 1359 "platform"
if (R.T(pix_3026))
{
#line 1359 "platform"
R.Set(c_3004, KG.k_imageSmoothingEnabled, V.True);
}
#line 1359 "platform"
if (R.T(rounded_3025))
{
#line 1359 "platform"
R.CallM(c_3004, KG.k_restore);
}
#line 1359 "platform"
return V.Undef;
}
#line 1360 "platform"
if (R.SEq(t_3009, ((V)"svg")))
{
#line 1360 "platform"
R.CallN(__paintSvg_303, V.Undef, c_3004, e_3005, cx_3010, cy_3011, cw_3012, ch_3013);
#line 1360 "platform"
return V.Undef;
}
#line 1361 "platform"
if (R.SEq(t_3009, ((V)"input")))
{
#line 1361 "platform"
R.CallN(__paintInput_307, V.Undef, c_3004, e_3005, cx_3010, cy_3011, cw_3012, ch_3013);
#line 1361 "platform"
return V.Undef;
}
#line 1362 "platform"
if (R.SEq(t_3009, ((V)"select")))
{
#line 1362 "platform"
R.CallN(__paintSelect_308, V.Undef, c_3004, e_3005, cx_3010, cy_3011, cw_3012, ch_3013);
#line 1362 "platform"
return V.Undef;
}
#line 1363 "platform"
if (R.SEq(t_3009, ((V)"textarea")))
{
#line 1363 "platform"
R.CallM(c_3004, KG.k_save);
#line 1363 "platform"
R.CallM(c_3004, KG.k_beginPath);
#line 1363 "platform"
R.CallM(c_3004, KG.k_rect, cx_3010, cy_3011, cw_3012, ch_3013);
#line 1363 "platform"
R.CallM(c_3004, KG.k_clip);
#line 1363 "platform"
R.Set(c_3004, KG.k_font, R.Call(__fontOf_196, V.Undef, cs_3008));
#line 1363 "platform"
R.Set(c_3004, KG.k_fillStyle, R.Get(cs_3008, KG.k_color));
#line 1363 "platform"
R.Set(c_3004, KG.k_textBaseline, ((V)"top"));
#line 1363 "platform"
R.CallM(c_3004, KG.k_fillText, R.Get(e_3005, KG.k_value), cx_3010, cy_3011);
#line 1363 "platform"
R.CallM(c_3004, KG.k_restore);
}
return V.Undef;
}));
#line 1364 "platform"
__applyTransform_302 = R.Ctor(R.Fn("__applyTransform", 3, (V th4243, V c_3034, V tf_3035, V b_3036) => {
V _t4248 = default;
#line 1364 "platform"
{
foreach (V _it4244 in R.Iter(R.Call(__parseFns_272, V.Undef, tf_3035)))
{
V f_3037 = default;
f_3037 = _it4244;
{
V n_3038 = default;
V a_3039 = default;
V L_3040 = default;
V ang_3041 = default;
#line 1364 "platform"
n_3038 = R.CallM(R.Get(f_3037, KG.k_n), KG.k_toLowerCase);
a_3039 = R.Get(f_3037, KG.k_a);
#line 1364 "platform"
L_3040 = ((V)R.Fn("L", 2, (V _ath4245, V v_3042, V d_3043) => {
V _t4246 = default;
return (R.T(R.CallM(((V)R.Re("%$", "")), KG.k_test, v_3042)) ? R.Mul(R.Div(R.Call(GL.c_parseFloat.Get(), V.Undef, v_3042), ((V)100)), d_3043) : (R.T(_t4246 = R.Call(GL.c_parseFloat.Get(), V.Undef, v_3042)) ? _t4246 : ((V)0)));
}));
#line 1364 "platform"
ang_3041 = ((V)R.Fn("ang", 1, (V _ath4247, V v_3044) => {
V x_3045 = default;
#line 1364 "platform"
x_3045 = R.Call(GL.c_parseFloat.Get(), V.Undef, v_3044);
#line 1364 "platform"
return (R.T(R.CallM(((V)R.Re("rad$", "")), KG.k_test, v_3044)) ? x_3045 : (R.T(R.CallM(((V)R.Re("turn$", "")), KG.k_test, v_3044)) ? R.Mul(R.Mul(x_3045, ((V)2)), R.Get(GL.c_Math.Get(), KG.k_PI)) : (R.T(R.CallM(((V)R.Re("grad$", "")), KG.k_test, v_3044)) ? R.Div(R.Mul(x_3045, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)200)) : R.Div(R.Mul(x_3045, R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180)))));
return V.Undef;
}));
#line 1365 "platform"
if (R.SEq(n_3038, ((V)"translate")))
{
#line 1365 "platform"
R.CallM(c_3034, KG.k_translate, R.Call(L_3040, V.Undef, R.GetI(a_3039, ((V)0)), R.Get(b_3036, KG.k_bw)), R.Call(L_3040, V.Undef, (R.T(_t4248 = R.GetI(a_3039, ((V)1))) ? _t4248 : ((V)"0")), R.Get(b_3036, KG.k_bh)));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3038, ((V)"translatex")))
{
#line 1365 "platform"
R.CallM(c_3034, KG.k_translate, R.Call(L_3040, V.Undef, R.GetI(a_3039, ((V)0)), R.Get(b_3036, KG.k_bw)), ((V)0));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3038, ((V)"translatey")))
{
#line 1365 "platform"
R.CallM(c_3034, KG.k_translate, ((V)0), R.Call(L_3040, V.Undef, R.GetI(a_3039, ((V)0)), R.Get(b_3036, KG.k_bh)));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3038, ((V)"scale")))
{
V sx_3046 = default;
#line 1365 "platform"
sx_3046 = R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(a_3039, ((V)0)));
#line 1365 "platform"
R.CallM(c_3034, KG.k_scale, sx_3046, (!(R.GetI(a_3039, ((V)1))).IsUndef ? R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(a_3039, ((V)1))) : sx_3046));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3038, ((V)"scalex")))
{
#line 1365 "platform"
R.CallM(c_3034, KG.k_scale, R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(a_3039, ((V)0))), ((V)1));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3038, ((V)"scaley")))
{
#line 1365 "platform"
R.CallM(c_3034, KG.k_scale, ((V)1), R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(a_3039, ((V)0))));
}
else
{
#line 1365 "platform"
if ((R.SEq(n_3038, ((V)"rotate")) || R.SEq(n_3038, ((V)"rotatez"))))
{
#line 1365 "platform"
R.CallM(c_3034, KG.k_rotate, R.Call(ang_3041, V.Undef, R.GetI(a_3039, ((V)0))));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3038, ((V)"skewx")))
{
#line 1365 "platform"
R.CallMN(c_3034, KG.k_transform, ((V)1), ((V)0), R.CallM(GL.c_Math.Get(), KG.k_tan, R.Call(ang_3041, V.Undef, R.GetI(a_3039, ((V)0)))), ((V)1), ((V)0), ((V)0));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3038, ((V)"skewy")))
{
#line 1365 "platform"
R.CallMN(c_3034, KG.k_transform, ((V)1), R.CallM(GL.c_Math.Get(), KG.k_tan, R.Call(ang_3041, V.Undef, R.GetI(a_3039, ((V)0)))), ((V)0), ((V)1), ((V)0), ((V)0));
}
else
{
#line 1365 "platform"
if (R.SEq(n_3038, ((V)"matrix")))
{
V m_3047 = default;
#line 1365 "platform"
m_3047 = R.CallM(a_3039, KG.k_map, GL.c_Number.Get());
#line 1365 "platform"
R.CallMN(c_3034, KG.k_transform, R.GetI(m_3047, ((V)0)), R.GetI(m_3047, ((V)1)), R.GetI(m_3047, ((V)2)), R.GetI(m_3047, ((V)3)), R.GetI(m_3047, ((V)4)), R.GetI(m_3047, ((V)5)));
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
__paintSvg_303 = R.Ctor(R.Fn("__paintSvg", 6, (V th4249, V c_3048, V e_3049, V x_3050, V y_3051, V w_3052, V h_3053) => {
V _t4250 = default, _t4251 = default, _t4252 = default, _t4253 = default, _t4254 = default, _t4255 = default;
V vb_3054 = default;
V st_3055 = default;
#line 1367 "platform"
if ((R.Le(w_3052, ((V)0)) || R.Le(h_3053, ((V)0))))
{
#line 1367 "platform"
return V.Undef;
}
#line 1367 "platform"
vb_3054 = R.CallM(R.CallM((R.T(_t4250 = R.CallM(e_3049, KG.k_getAttribute, ((V)"viewbox"))) ? _t4250 : ((V)"")), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_map, GL.c_Number.Get());
#line 1367 "platform"
R.CallM(c_3048, KG.k_save);
#line 1367 "platform"
R.CallM(c_3048, KG.k_beginPath);
#line 1367 "platform"
R.CallM(c_3048, KG.k_rect, x_3050, y_3051, w_3052, h_3053);
#line 1367 "platform"
R.CallM(c_3048, KG.k_clip);
#line 1367 "platform"
R.CallM(c_3048, KG.k_translate, x_3050, y_3051);
#line 1367 "platform"
if (((R.SEq(R.Get(vb_3054, KG.k_length), ((V)4)) && R.Gt(R.GetI(vb_3054, ((V)2)), ((V)0))) && R.Gt(R.GetI(vb_3054, ((V)3)), ((V)0))))
{
V s_3056 = default;
#line 1367 "platform"
s_3056 = R.CallM(GL.c_Math.Get(), KG.k_min, R.Div(w_3052, R.GetI(vb_3054, ((V)2))), R.Div(h_3053, R.GetI(vb_3054, ((V)3))));
#line 1367 "platform"
R.CallM(c_3048, KG.k_translate, R.Div(R.Sub(w_3052, R.Mul(R.GetI(vb_3054, ((V)2)), s_3056)), ((V)2)), R.Div(R.Sub(h_3053, R.Mul(R.GetI(vb_3054, ((V)3)), s_3056)), ((V)2)));
#line 1367 "platform"
R.CallM(c_3048, KG.k_scale, s_3056, s_3056);
#line 1367 "platform"
R.CallM(c_3048, KG.k_translate, R.Neg(R.GetI(vb_3054, ((V)0))), R.Neg(R.GetI(vb_3054, ((V)1))));
}
#line 1368 "platform"
st_3055 = ((V)JsObject.New().P(KG.k_fill, (R.T(_t4251 = R.CallM(e_3049, KG.k_getAttribute, ((V)"fill"))) ? _t4251 : (((R.T(R.Get(e_3049, KG.k__cs)) && R.T(R.Get(R.Get(e_3049, KG.k__cs), KG.k_fill))) && R.SNe(R.Get(R.Get(e_3049, KG.k__cs), KG.k_fill), ((V)"black"))) ? R.Get(R.Get(e_3049, KG.k__cs), KG.k_fill) : ((V)"black")))).P(KG.k_stroke, (R.T(_t4252 = R.CallM(e_3049, KG.k_getAttribute, ((V)"stroke"))) ? _t4252 : ((V)"none"))).P(KG.k_sw, R.Call(GL.c_parseFloat.Get(), V.Undef, (R.T(_t4253 = R.CallM(e_3049, KG.k_getAttribute, ((V)"stroke-width"))) ? _t4253 : ((V)"1")))).P(KG.k_cap, (R.T(_t4254 = R.CallM(e_3049, KG.k_getAttribute, ((V)"stroke-linecap"))) ? _t4254 : ((V)"butt"))).P(KG.k_join, (R.T(_t4255 = R.CallM(e_3049, KG.k_getAttribute, ((V)"stroke-linejoin"))) ? _t4255 : ((V)"miter"))).P(KG.k_op, ((V)1)).P(KG.k_fop, ((V)1)).P(KG.k_sop, ((V)1)).P(KG.k_dash, V.Null).P(KG.k_color, (R.T(R.Get(e_3049, KG.k__cs)) ? R.Get(R.Get(e_3049, KG.k__cs), KG.k_color) : ((V)"#000"))));
#line 1369 "platform"
R.Call(__svgChildren_304, V.Undef, c_3048, e_3049, st_3055);
#line 1369 "platform"
R.CallM(c_3048, KG.k_restore);
return V.Undef;
}));
#line 1370 "platform"
__svgChildren_304 = R.Ctor(R.Fn("__svgChildren", 3, (V th4256, V c_3057, V e_3058, V pst_3059) => {
V _t4262 = default, _t4263 = default, _t4264 = default;
#line 1370 "platform"
{
foreach (V _it4257 in R.Iter(R.Get(e_3058, KG.k_childNodes)))
{
V n_3060 = default;
n_3060 = _it4257;
{
V g_3061 = default;
V st_3062 = default;
V tag_3063 = default;
V tr_3064 = default;
V p_3065 = default;
V N_3066 = default;
#line 1370 "platform"
if (R.SNe(R.Get(n_3060, KG.k_nodeType), ((V)1)))
{
#line 1370 "platform"
continue;
}
#line 1370 "platform"
g_3061 = ((V)R.Fn("g", 1, (V _ath4258, V k_3067) => {
return R.CallM(n_3060, KG.k_getAttribute, k_3067);
}));
#line 1370 "platform"
st_3062 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), pst_3059);
#line 1370 "platform"
if (!(R.Call(g_3061, V.Undef, ((V)"fill"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3062, KG.k_fill, R.Call(g_3061, V.Undef, ((V)"fill")));
}
#line 1370 "platform"
if (!(R.Call(g_3061, V.Undef, ((V)"stroke"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3062, KG.k_stroke, R.Call(g_3061, V.Undef, ((V)"stroke")));
}
#line 1370 "platform"
if (!(R.Call(g_3061, V.Undef, ((V)"stroke-width"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3062, KG.k_sw, R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(g_3061, V.Undef, ((V)"stroke-width"))));
}
#line 1370 "platform"
if (!(R.Call(g_3061, V.Undef, ((V)"stroke-linecap"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3062, KG.k_cap, R.Call(g_3061, V.Undef, ((V)"stroke-linecap")));
}
#line 1370 "platform"
if (!(R.Call(g_3061, V.Undef, ((V)"stroke-linejoin"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3062, KG.k_join, R.Call(g_3061, V.Undef, ((V)"stroke-linejoin")));
}
#line 1370 "platform"
if (!(R.Call(g_3061, V.Undef, ((V)"opacity"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3062, KG.k_op, R.Mul(R.Get(pst_3059, KG.k_op), R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(g_3061, V.Undef, ((V)"opacity")))));
}
#line 1370 "platform"
if (!(R.Call(g_3061, V.Undef, ((V)"fill-opacity"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3062, KG.k_fop, R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(g_3061, V.Undef, ((V)"fill-opacity"))));
}
#line 1370 "platform"
if (!(R.Call(g_3061, V.Undef, ((V)"stroke-opacity"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3062, KG.k_sop, R.Call(GL.c_parseFloat.Get(), V.Undef, R.Call(g_3061, V.Undef, ((V)"stroke-opacity"))));
}
#line 1370 "platform"
if (!(R.Call(g_3061, V.Undef, ((V)"stroke-dasharray"))).IsNull)
{
#line 1370 "platform"
R.Set(st_3062, KG.k_dash, R.CallM(R.CallM(R.Call(g_3061, V.Undef, ((V)"stroke-dasharray")), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_map, GL.c_Number.Get()));
}
#line 1371 "platform"
if (R.T(R.Call(g_3061, V.Undef, ((V)"style"))))
{
#line 1371 "platform"
{
foreach (V _it4259 in R.Iter(R.Call(__parseDecls_150, V.Undef, R.Call(g_3061, V.Undef, ((V)"style")))))
{
V d_3068 = default;
d_3068 = _it4259;
{
#line 1371 "platform"
if (R.SEq(R.GetI(d_3068, ((V)0)), ((V)"fill")))
{
#line 1371 "platform"
R.Set(st_3062, KG.k_fill, R.GetI(d_3068, ((V)1)));
}
else
{
#line 1371 "platform"
if (R.SEq(R.GetI(d_3068, ((V)0)), ((V)"stroke")))
{
#line 1371 "platform"
R.Set(st_3062, KG.k_stroke, R.GetI(d_3068, ((V)1)));
}
else
{
#line 1371 "platform"
if (R.SEq(R.GetI(d_3068, ((V)0)), ((V)"opacity")))
{
#line 1371 "platform"
R.Set(st_3062, KG.k_op, R.Mul(R.Get(st_3062, KG.k_op), R.Call(GL.c_parseFloat.Get(), V.Undef, R.GetI(d_3068, ((V)1)))));
}
}
}
}
}
}
}
#line 1372 "platform"
tag_3063 = R.CallM(R.Get(n_3060, KG.k__tag), KG.k_toLowerCase);
#line 1372 "platform"
R.CallM(c_3057, KG.k_save);
#line 1372 "platform"
tr_3064 = R.Call(g_3061, V.Undef, ((V)"transform"));
#line 1372 "platform"
if (R.T(tr_3064))
{
#line 1372 "platform"
R.Call(__svgTransform_305, V.Undef, c_3057, tr_3064);
}
#line 1373 "platform"
p_3065 = V.Null;
#line 1373 "platform"
N_3066 = ((V)R.Fn("N", 1, (V _ath4260, V k_3069) => {
V _t4261 = default;
return R.Call(GL.c_parseFloat.Get(), V.Undef, (R.T(_t4261 = R.Call(g_3061, V.Undef, k_3069)) ? _t4261 : ((V)"0")));
}));
#line 1374 "platform"
if (R.SEq(tag_3063, ((V)"g")))
{
#line 1374 "platform"
R.Call(__svgChildren_304, V.Undef, c_3057, n_3060, st_3062);
#line 1374 "platform"
R.CallM(c_3057, KG.k_restore);
#line 1374 "platform"
continue;
}
#line 1375 "platform"
if (R.SEq(tag_3063, ((V)"path")))
{
#line 1375 "platform"
p_3065 = R.New(Path2D_66, (R.T(_t4262 = R.Call(g_3061, V.Undef, ((V)"d"))) ? _t4262 : ((V)"")));
}
else
{
#line 1375 "platform"
if (R.SEq(tag_3063, ((V)"circle")))
{
#line 1375 "platform"
p_3065 = R.New(Path2D_66);
#line 1375 "platform"
R.CallM(p_3065, KG.k_arc, R.Call(N_3066, V.Undef, ((V)"cx")), R.Call(N_3066, V.Undef, ((V)"cy")), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(N_3066, V.Undef, ((V)"r"))), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
}
else
{
#line 1375 "platform"
if (R.SEq(tag_3063, ((V)"ellipse")))
{
#line 1375 "platform"
p_3065 = R.New(Path2D_66);
#line 1375 "platform"
R.CallMN(p_3065, KG.k_ellipse, R.Call(N_3066, V.Undef, ((V)"cx")), R.Call(N_3066, V.Undef, ((V)"cy")), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(N_3066, V.Undef, ((V)"rx"))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Call(N_3066, V.Undef, ((V)"ry"))), ((V)0), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
}
else
{
#line 1375 "platform"
if (R.SEq(tag_3063, ((V)"rect")))
{
V rx_3070 = default;
#line 1375 "platform"
p_3065 = R.New(Path2D_66);
#line 1375 "platform"
rx_3070 = (R.T(_t4263 = R.Call(N_3066, V.Undef, ((V)"rx"))) ? _t4263 : R.Call(N_3066, V.Undef, ((V)"ry")));
#line 1375 "platform"
if (R.Gt(rx_3070, ((V)0)))
{
#line 1375 "platform"
R.CallM(p_3065, KG.k_roundRect, R.Call(N_3066, V.Undef, ((V)"x")), R.Call(N_3066, V.Undef, ((V)"y")), R.Call(N_3066, V.Undef, ((V)"width")), R.Call(N_3066, V.Undef, ((V)"height")), rx_3070);
}
else
{
#line 1375 "platform"
R.CallM(p_3065, KG.k_rect, R.Call(N_3066, V.Undef, ((V)"x")), R.Call(N_3066, V.Undef, ((V)"y")), R.Call(N_3066, V.Undef, ((V)"width")), R.Call(N_3066, V.Undef, ((V)"height")));
}
}
else
{
#line 1375 "platform"
if (R.SEq(tag_3063, ((V)"line")))
{
#line 1375 "platform"
p_3065 = R.New(Path2D_66);
#line 1375 "platform"
R.CallM(p_3065, KG.k_moveTo, R.Call(N_3066, V.Undef, ((V)"x1")), R.Call(N_3066, V.Undef, ((V)"y1")));
#line 1375 "platform"
R.CallM(p_3065, KG.k_lineTo, R.Call(N_3066, V.Undef, ((V)"x2")), R.Call(N_3066, V.Undef, ((V)"y2")));
#line 1375 "platform"
R.Set(st_3062, KG.k_fill, ((V)"none"));
}
else
{
#line 1375 "platform"
if ((R.SEq(tag_3063, ((V)"polyline")) || R.SEq(tag_3063, ((V)"polygon"))))
{
V pts_3071 = default;
#line 1375 "platform"
p_3065 = R.New(Path2D_66);
#line 1375 "platform"
pts_3071 = R.CallM(R.CallM(R.CallM((R.T(_t4264 = R.Call(g_3061, V.Undef, ((V)"points"))) ? _t4264 : ((V)"")), KG.k_trim), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_map, GL.c_Number.Get());
#line 1375 "platform"
{
V i_3072 = default;
i_3072 = ((V)0);
for (; R.Lt(R.Add(i_3072, ((V)1)), R.Get(pts_3071, KG.k_length)); i_3072 = R.Add(i_3072, ((V)2)))
{
#line 1375 "platform"
if (R.T(i_3072))
{
#line 1375 "platform"
R.CallM(p_3065, KG.k_lineTo, R.GetI(pts_3071, i_3072), R.GetI(pts_3071, R.Add(i_3072, ((V)1))));
}
else
{
#line 1375 "platform"
R.CallM(p_3065, KG.k_moveTo, R.GetI(pts_3071, i_3072), R.GetI(pts_3071, R.Add(i_3072, ((V)1))));
}
}
}
#line 1375 "platform"
if (R.SEq(tag_3063, ((V)"polygon")))
{
#line 1375 "platform"
R.CallM(p_3065, KG.k_closePath);
}
}
}
}
}
}
}
#line 1376 "platform"
if (R.T(p_3065))
{
V col_3073 = default;
#line 1376 "platform"
col_3073 = ((V)R.Fn("col", 1, (V _ath4265, V v_3074) => {
return ((R.SEq(v_3074, ((V)"currentColor")) || R.SEq(v_3074, ((V)"currentcolor"))) ? R.Get(st_3062, KG.k_color) : v_3074);
}));
#line 1376 "platform"
if ((R.T(R.Get(st_3062, KG.k_fill)) && R.SNe(R.Get(st_3062, KG.k_fill), ((V)"none"))))
{
#line 1376 "platform"
R.Set(c_3057, KG.k_globalAlpha, R.Mul(R.Get(st_3062, KG.k_op), R.Get(st_3062, KG.k_fop)));
#line 1376 "platform"
R.Set(c_3057, KG.k_fillStyle, R.Call(col_3073, V.Undef, R.Get(st_3062, KG.k_fill)));
#line 1376 "platform"
R.CallM(c_3057, KG.k_fill, p_3065, (R.SEq(R.Call(g_3061, V.Undef, ((V)"fill-rule")), ((V)"evenodd")) ? ((V)"evenodd") : ((V)"nonzero")));
}
#line 1376 "platform"
if ((R.T(R.Get(st_3062, KG.k_stroke)) && R.SNe(R.Get(st_3062, KG.k_stroke), ((V)"none"))))
{
#line 1376 "platform"
R.Set(c_3057, KG.k_globalAlpha, R.Mul(R.Get(st_3062, KG.k_op), R.Get(st_3062, KG.k_sop)));
#line 1376 "platform"
R.Set(c_3057, KG.k_strokeStyle, R.Call(col_3073, V.Undef, R.Get(st_3062, KG.k_stroke)));
#line 1376 "platform"
R.Set(c_3057, KG.k_lineWidth, R.Get(st_3062, KG.k_sw));
#line 1376 "platform"
R.Set(c_3057, KG.k_lineCap, R.Get(st_3062, KG.k_cap));
#line 1376 "platform"
R.Set(c_3057, KG.k_lineJoin, R.Get(st_3062, KG.k_join));
#line 1376 "platform"
if (R.T(R.Get(st_3062, KG.k_dash)))
{
#line 1376 "platform"
R.CallM(c_3057, KG.k_setLineDash, R.Get(st_3062, KG.k_dash));
}
#line 1376 "platform"
R.CallM(c_3057, KG.k_stroke, p_3065);
}
}
#line 1377 "platform"
R.CallM(c_3057, KG.k_restore);
}
}
}
return V.Undef;
}));
#line 1378 "platform"
__svgTransform_305 = R.Ctor(R.Fn("__svgTransform", 2, (V th4266, V c_3075, V tr_3076) => {
V _t4267 = default;
V re_3077 = default;
V m_3078 = default;
#line 1378 "platform"
re_3077 = ((V)R.Re("(\\w+)\\(([^)]*)\\)", "g"));
#line 1378 "platform"
m_3078 = V.Undef;
#line 1378 "platform"
while (R.T((m_3078 = R.CallM(re_3077, KG.k_exec, tr_3076))))
{
V a_3079 = default;
V n_3080 = default;
#line 1378 "platform"
a_3079 = R.CallM(R.CallM(R.CallM(R.GetI(m_3078, ((V)2)), KG.k_split, ((V)R.Re("[\\s,]+", ""))), KG.k_filter, GL.c_Boolean.Get()), KG.k_map, GL.c_Number.Get());
#line 1378 "platform"
n_3080 = R.GetI(m_3078, ((V)1));
#line 1378 "platform"
if (R.SEq(n_3080, ((V)"translate")))
{
#line 1378 "platform"
R.CallM(c_3075, KG.k_translate, R.GetI(a_3079, ((V)0)), (R.T(_t4267 = R.GetI(a_3079, ((V)1))) ? _t4267 : ((V)0)));
}
else
{
#line 1378 "platform"
if (R.SEq(n_3080, ((V)"scale")))
{
#line 1378 "platform"
R.CallM(c_3075, KG.k_scale, R.GetI(a_3079, ((V)0)), (!(R.GetI(a_3079, ((V)1))).IsUndef ? R.GetI(a_3079, ((V)1)) : R.GetI(a_3079, ((V)0))));
}
else
{
#line 1378 "platform"
if (R.SEq(n_3080, ((V)"rotate")))
{
#line 1378 "platform"
if (R.Ge(R.Get(a_3079, KG.k_length), ((V)3)))
{
#line 1378 "platform"
R.CallM(c_3075, KG.k_translate, R.GetI(a_3079, ((V)1)), R.GetI(a_3079, ((V)2)));
#line 1378 "platform"
R.CallM(c_3075, KG.k_rotate, R.Div(R.Mul(R.GetI(a_3079, ((V)0)), R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180)));
#line 1378 "platform"
R.CallM(c_3075, KG.k_translate, R.Neg(R.GetI(a_3079, ((V)1))), R.Neg(R.GetI(a_3079, ((V)2))));
}
else
{
#line 1378 "platform"
R.CallM(c_3075, KG.k_rotate, R.Div(R.Mul(R.GetI(a_3079, ((V)0)), R.Get(GL.c_Math.Get(), KG.k_PI)), ((V)180)));
}
}
else
{
#line 1378 "platform"
if (R.SEq(n_3080, ((V)"matrix")))
{
#line 1378 "platform"
R.CallMN(c_3075, KG.k_transform, R.GetI(a_3079, ((V)0)), R.GetI(a_3079, ((V)1)), R.GetI(a_3079, ((V)2)), R.GetI(a_3079, ((V)3)), R.GetI(a_3079, ((V)4)), R.GetI(a_3079, ((V)5)));
}
}
}
}
}
return V.Undef;
}));
#line 1380 "platform"
__accent_306 = R.Ctor(R.Fn("__accent", 1, (V th4268, V cs_3081) => {
V a_3082 = default;
#line 1380 "platform"
a_3082 = R.Get(cs_3081, KG.k435_accent_u2dcolor);
#line 1380 "platform"
return ((R.T(a_3082) && R.SNe(a_3082, ((V)"auto"))) ? a_3082 : ((V)"#1a73e8"));
return V.Undef;
}));
#line 1381 "platform"
__paintInput_307 = R.Ctor(R.Fn("__paintInput", 6, (V th4269, V c_3083, V e_3084, V x_3085, V y_3086, V w_3087, V h_3088) => {
V cs_3089 = default;
V t_3090 = default;
V font_3091 = default;
V fm_3092 = default;
V base_3093 = default;
V txt_3094 = default;
V col_3095 = default;
V ta_3096 = default;
V tx_3097 = default;
V tw_3098 = default;
V focused_3099 = default;
#line 1381 "platform"
cs_3089 = R.Get(e_3084, KG.k__cs);
#line 1381 "platform"
t_3090 = R.Get(e_3084, KG.k_type);
#line 1382 "platform"
if (R.SEq(t_3090, ((V)"range")))
{
V mn_3100 = default;
V mx_3101 = default;
V v_3102 = default;
V f_3103 = default;
V ty_3104 = default;
V tr_3105 = default;
V ac_3106 = default;
V tx_3107 = default;
#line 1382 "platform"
mn_3100 = (R.SEq(R.Get(e_3084, KG.k_min), ((V)"")) ? ((V)0) : R.Pos(R.Get(e_3084, KG.k_min)));
mx_3101 = (R.SEq(R.Get(e_3084, KG.k_max), ((V)"")) ? ((V)100) : R.Pos(R.Get(e_3084, KG.k_max)));
#line 1382 "platform"
v_3102 = R.Pos(R.Get(e_3084, KG.k_value));
#line 1382 "platform"
f_3103 = (R.Gt(mx_3101, mn_3100) ? R.Div(R.Sub(v_3102, mn_3100), R.Sub(mx_3101, mn_3100)) : ((V)0));
#line 1382 "platform"
ty_3104 = R.Add(y_3086, R.Div(h_3088, ((V)2)));
#line 1382 "platform"
tr_3105 = ((V)8);
#line 1382 "platform"
ac_3106 = R.Call(__accent_306, V.Undef, cs_3089);
#line 1383 "platform"
R.Set(c_3083, KG.k_fillStyle, ((V)"#d7d7d7"));
#line 1383 "platform"
R.CallM(c_3083, KG.k_beginPath);
#line 1383 "platform"
R.CallM(c_3083, KG.k_roundRect, x_3085, R.Sub(ty_3104, ((V)2)), w_3087, ((V)4), ((V)2));
#line 1383 "platform"
R.CallM(c_3083, KG.k_fill);
#line 1383 "platform"
R.Set(c_3083, KG.k_fillStyle, ac_3106);
#line 1383 "platform"
R.CallM(c_3083, KG.k_beginPath);
#line 1383 "platform"
R.CallM(c_3083, KG.k_roundRect, x_3085, R.Sub(ty_3104, ((V)2)), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Mul(f_3103, w_3087)), ((V)4), ((V)2));
#line 1383 "platform"
R.CallM(c_3083, KG.k_fill);
#line 1383 "platform"
tx_3107 = R.Add(R.Add(x_3085, tr_3105), R.Mul(f_3103, R.Sub(w_3087, R.Mul(tr_3105, ((V)2)))));
#line 1383 "platform"
R.CallM(c_3083, KG.k_beginPath);
#line 1383 "platform"
R.CallM(c_3083, KG.k_arc, tx_3107, ty_3104, tr_3105, ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
#line 1383 "platform"
R.CallM(c_3083, KG.k_fill);
#line 1383 "platform"
return V.Undef;
}
#line 1384 "platform"
if ((R.SEq(t_3090, ((V)"checkbox")) || R.SEq(t_3090, ((V)"radio"))))
{
V ac_3108 = default;
#line 1384 "platform"
ac_3108 = R.Call(__accent_306, V.Undef, cs_3089);
#line 1384 "platform"
R.CallM(c_3083, KG.k_save);
#line 1384 "platform"
if (R.T(R.Get(e_3084, KG.k_checked)))
{
#line 1384 "platform"
R.Set(c_3083, KG.k_fillStyle, ac_3108);
#line 1384 "platform"
R.CallM(c_3083, KG.k_beginPath);
#line 1384 "platform"
if (R.SEq(t_3090, ((V)"radio")))
{
#line 1384 "platform"
R.CallM(c_3083, KG.k_arc, R.Add(x_3085, R.Div(w_3087, ((V)2))), R.Add(y_3086, R.Div(h_3088, ((V)2))), R.Div(w_3087, ((V)2)), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
}
else
{
#line 1384 "platform"
R.CallM(c_3083, KG.k_roundRect, x_3085, y_3086, w_3087, h_3088, ((V)2));
}
#line 1384 "platform"
R.CallM(c_3083, KG.k_fill);
#line 1384 "platform"
R.Set(c_3083, KG.k_strokeStyle, ((V)"#fff"));
#line 1384 "platform"
R.Set(c_3083, KG.k_lineWidth, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)(1.5D)), R.Mul(w_3087, ((V)(0.14D)))));
#line 1384 "platform"
R.CallM(c_3083, KG.k_beginPath);
#line 1384 "platform"
if (R.SEq(t_3090, ((V)"radio")))
{
#line 1384 "platform"
R.Set(c_3083, KG.k_fillStyle, ((V)"#fff"));
#line 1384 "platform"
R.CallM(c_3083, KG.k_arc, R.Add(x_3085, R.Div(w_3087, ((V)2))), R.Add(y_3086, R.Div(h_3088, ((V)2))), R.Mul(w_3087, ((V)(0.2D))), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
#line 1384 "platform"
R.CallM(c_3083, KG.k_fill);
}
else
{
#line 1384 "platform"
R.CallM(c_3083, KG.k_moveTo, R.Add(x_3085, R.Mul(w_3087, ((V)(0.22D)))), R.Add(y_3086, R.Mul(h_3088, ((V)(0.52D)))));
#line 1384 "platform"
R.CallM(c_3083, KG.k_lineTo, R.Add(x_3085, R.Mul(w_3087, ((V)(0.42D)))), R.Add(y_3086, R.Mul(h_3088, ((V)(0.72D)))));
#line 1384 "platform"
R.CallM(c_3083, KG.k_lineTo, R.Add(x_3085, R.Mul(w_3087, ((V)(0.78D)))), R.Add(y_3086, R.Mul(h_3088, ((V)(0.3D)))));
#line 1384 "platform"
R.CallM(c_3083, KG.k_stroke);
}
}
else
{
#line 1384 "platform"
R.Set(c_3083, KG.k_strokeStyle, ((V)"#767676"));
#line 1384 "platform"
R.Set(c_3083, KG.k_lineWidth, ((V)1));
#line 1384 "platform"
R.CallM(c_3083, KG.k_beginPath);
#line 1384 "platform"
if (R.SEq(t_3090, ((V)"radio")))
{
#line 1384 "platform"
R.CallM(c_3083, KG.k_arc, R.Add(x_3085, R.Div(w_3087, ((V)2))), R.Add(y_3086, R.Div(h_3088, ((V)2))), R.Sub(R.Div(w_3087, ((V)2)), ((V)(0.5D))), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
}
else
{
#line 1384 "platform"
R.CallM(c_3083, KG.k_roundRect, R.Add(x_3085, ((V)(0.5D))), R.Add(y_3086, ((V)(0.5D))), R.Sub(w_3087, ((V)1)), R.Sub(h_3088, ((V)1)), ((V)2));
}
#line 1384 "platform"
R.CallM(c_3083, KG.k_stroke);
}
#line 1384 "platform"
R.CallM(c_3083, KG.k_restore);
#line 1384 "platform"
return V.Undef;
}
#line 1385 "platform"
font_3091 = R.Call(__fontOf_196, V.Undef, cs_3089);
#line 1385 "platform"
fm_3092 = R.Call(__fontMetrics_198, V.Undef, font_3091);
#line 1385 "platform"
R.CallM(c_3083, KG.k_save);
#line 1385 "platform"
R.CallM(c_3083, KG.k_beginPath);
#line 1385 "platform"
R.CallM(c_3083, KG.k_rect, x_3085, y_3086, w_3087, h_3088);
#line 1385 "platform"
R.CallM(c_3083, KG.k_clip);
#line 1385 "platform"
R.Set(c_3083, KG.k_font, font_3091);
#line 1385 "platform"
R.Set(c_3083, KG.k_textBaseline, ((V)"alphabetic"));
#line 1385 "platform"
base_3093 = R.Add(R.Add(y_3086, R.Div(R.Sub(h_3088, R.Add(R.Get(fm_3092, KG.k_asc), R.Get(fm_3092, KG.k_desc))), ((V)2))), R.Get(fm_3092, KG.k_asc));
#line 1385 "platform"
txt_3094 = R.Get(e_3084, KG.k_value);
#line 1385 "platform"
col_3095 = R.Get(cs_3089, KG.k_color);
#line 1385 "platform"
if (!R.T(txt_3094))
{
#line 1385 "platform"
txt_3094 = R.Get(e_3084, KG.k_placeholder);
#line 1385 "platform"
col_3095 = ((V)"#757575");
}
#line 1386 "platform"
ta_3096 = R.Get(cs_3089, KG.k269_text_u2dalign);
#line 1386 "platform"
tx_3097 = x_3085;
#line 1386 "platform"
tw_3098 = R.Call(__textW_200, V.Undef, font_3091, txt_3094, R.Call(__ls_201, V.Undef, cs_3089));
#line 1386 "platform"
if (R.SEq(ta_3096, ((V)"center")))
{
#line 1386 "platform"
tx_3097 = R.Add(x_3085, R.Div(R.Sub(w_3087, tw_3098), ((V)2)));
}
else
{
#line 1386 "platform"
if ((R.SEq(ta_3096, ((V)"right")) || R.SEq(ta_3096, ((V)"end"))))
{
#line 1386 "platform"
tx_3097 = R.Sub(R.Add(x_3085, w_3087), tw_3098);
}
}
#line 1387 "platform"
focused_3099 = V.Bool(R.SEq(R.Get(document_384, KG.k_activeElement), e_3084));
#line 1387 "platform"
if ((R.T(focused_3099) && R.T(R.Get(e_3084, KG.k_value))))
{
V vw_3109 = default;
#line 1387 "platform"
vw_3109 = R.Call(__textW_200, V.Undef, font_3091, R.Get(e_3084, KG.k_value), R.Call(__ls_201, V.Undef, cs_3089));
#line 1387 "platform"
if (R.Gt(vw_3109, R.Sub(w_3087, ((V)2))))
{
#line 1387 "platform"
tx_3097 = R.Sub(R.Sub(R.Add(x_3085, w_3087), ((V)2)), vw_3109);
}
}
#line 1388 "platform"
R.Set(c_3083, KG.k_fillStyle, col_3095);
#line 1388 "platform"
R.CallM(c_3083, KG.k__letterSpacing, R.Call(__ls_201, V.Undef, cs_3089));
#line 1388 "platform"
R.CallM(c_3083, KG.k_fillText, txt_3094, tx_3097, base_3093);
#line 1388 "platform"
R.CallM(c_3083, KG.k__letterSpacing, ((V)0));
#line 1389 "platform"
if ((R.T(focused_3099) && R.SEq(R.Mod(R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(__nowMs_260, ((V)530))), ((V)2)), ((V)0))))
{
V cx2_3110 = default;
#line 1389 "platform"
cx2_3110 = (R.T(R.Get(e_3084, KG.k_value)) ? R.Add(R.Add(tx_3097, R.Call(__textW_200, V.Undef, font_3091, R.Get(e_3084, KG.k_value), R.Call(__ls_201, V.Undef, cs_3089))), ((V)1)) : R.Add(tx_3097, (R.SEq(ta_3096, ((V)"center")) ? R.Add(R.Sub(R.Div(tw_3098, ((V)2)), R.Div(R.Call(__textW_200, V.Undef, font_3091, txt_3094, ((V)0)), ((V)2))), (R.T(R.Get(e_3084, KG.k_value)) ? ((V)0) : ((V)0))) : ((V)0))));
#line 1389 "platform"
R.Set(c_3083, KG.k_fillStyle, ((R.T(R.Get(cs_3089, KG.k436_caret_u2dcolor)) && R.SNe(R.Get(cs_3089, KG.k436_caret_u2dcolor), ((V)"auto"))) ? R.Get(cs_3089, KG.k436_caret_u2dcolor) : R.Get(cs_3089, KG.k_color)));
#line 1389 "platform"
R.CallM(c_3083, KG.k_fillRect, (R.T(R.Get(e_3084, KG.k_value)) ? cx2_3110 : (R.SEq(ta_3096, ((V)"center")) ? R.Add(x_3085, R.Div(w_3087, ((V)2))) : x_3085)), R.Sub(base_3093, R.Get(fm_3092, KG.k_asc)), ((V)(1.2D)), R.Add(R.Get(fm_3092, KG.k_asc), R.Get(fm_3092, KG.k_desc)));
}
#line 1389 "platform"
if (R.T(focused_3099))
{
#line 1389 "platform"
__anyAnim_259 = V.True;
}
#line 1389 "platform"
R.CallM(c_3083, KG.k_restore);
return V.Undef;
}));
#line 1390 "platform"
__paintSelect_308 = R.Ctor(R.Fn("__paintSelect", 6, (V th4270, V c_3111, V e_3112, V x_3113, V y_3114, V w_3115, V h_3116) => {
V cs_3117 = default;
V font_3118 = default;
V fm_3119 = default;
V o_3120 = default;
V txt_3121 = default;
V ax_3122 = default;
V ay_3123 = default;
#line 1390 "platform"
cs_3117 = R.Get(e_3112, KG.k__cs);
#line 1390 "platform"
font_3118 = R.Call(__fontOf_196, V.Undef, cs_3117);
#line 1390 "platform"
fm_3119 = R.Call(__fontMetrics_198, V.Undef, font_3118);
#line 1390 "platform"
o_3120 = R.GetI(R.Get(e_3112, KG.k_options), R.Get(e_3112, KG.k_selectedIndex));
#line 1390 "platform"
txt_3121 = (R.T(o_3120) ? R.Get(o_3120, KG.k_textContent) : ((V)""));
#line 1390 "platform"
R.CallM(c_3111, KG.k_save);
#line 1390 "platform"
R.CallM(c_3111, KG.k_beginPath);
#line 1390 "platform"
R.CallM(c_3111, KG.k_rect, x_3113, y_3114, w_3115, h_3116);
#line 1390 "platform"
R.CallM(c_3111, KG.k_clip);
#line 1390 "platform"
R.Set(c_3111, KG.k_font, font_3118);
#line 1390 "platform"
R.Set(c_3111, KG.k_fillStyle, R.Get(cs_3117, KG.k_color));
#line 1390 "platform"
R.Set(c_3111, KG.k_textBaseline, ((V)"alphabetic"));
#line 1390 "platform"
R.CallM(c_3111, KG.k_fillText, txt_3121, x_3113, R.Add(R.Add(y_3114, R.Div(R.Sub(h_3116, R.Add(R.Get(fm_3119, KG.k_asc), R.Get(fm_3119, KG.k_desc))), ((V)2))), R.Get(fm_3119, KG.k_asc)));
#line 1390 "platform"
R.CallM(c_3111, KG.k_restore);
#line 1391 "platform"
R.CallM(c_3111, KG.k_save);
#line 1391 "platform"
R.Set(c_3111, KG.k_fillStyle, R.Get(cs_3117, KG.k_color));
#line 1391 "platform"
ax_3122 = R.Sub(R.Add(x_3113, w_3115), ((V)10));
ay_3123 = R.Add(y_3114, R.Div(h_3116, ((V)2)));
#line 1391 "platform"
R.CallM(c_3111, KG.k_beginPath);
#line 1391 "platform"
R.CallM(c_3111, KG.k_moveTo, R.Sub(ax_3122, ((V)4)), R.Sub(ay_3123, ((V)2)));
#line 1391 "platform"
R.CallM(c_3111, KG.k_lineTo, R.Add(ax_3122, ((V)4)), R.Sub(ay_3123, ((V)2)));
#line 1391 "platform"
R.CallM(c_3111, KG.k_lineTo, ax_3122, R.Add(ay_3123, ((V)3)));
#line 1391 "platform"
R.CallM(c_3111, KG.k_closePath);
#line 1391 "platform"
R.CallM(c_3111, KG.k_fill);
#line 1391 "platform"
R.CallM(c_3111, KG.k_restore);
return V.Undef;
}));
#line 1393 "platform"
__hitPush_309 = R.Ctor(R.Fn("__hitPush", 6, (V th4271, V c_3124, V el_3125, V x_3126, V y_3127, V w_3128, V h_3129) => {
V m_3130 = default;
V dpr_3131 = default;
V mm_3132 = default;
#line 1393 "platform"
if ((R.T(el_3125) && R.T(R.Get(el_3125, KG.k__pseudo))))
{
#line 1393 "platform"
el_3125 = R.Get(el_3125, KG.k_parentNode);
}
#line 1393 "platform"
if (((!R.T(el_3125) || R.Le(w_3128, ((V)0))) || R.Le(h_3129, ((V)0))))
{
#line 1393 "platform"
return V.Undef;
}
#line 1393 "platform"
m_3130 = R.CallM(R.Get(R.Get(c_3124, KG.k__s), KG.k_m), KG.k_slice);
#line 1393 "platform"
dpr_3131 = __dprUI_261;
#line 1393 "platform"
mm_3132 = ((V)R.Arr(R.Div(R.GetI(m_3130, ((V)0)), dpr_3131), R.Div(R.GetI(m_3130, ((V)1)), dpr_3131), R.Div(R.GetI(m_3130, ((V)2)), dpr_3131), R.Div(R.GetI(m_3130, ((V)3)), dpr_3131), R.Div(R.GetI(m_3130, ((V)4)), dpr_3131), R.Div(R.GetI(m_3130, ((V)5)), dpr_3131)));
#line 1393 "platform"
R.CallM(__hitList_257, KG.k_push, ((V)JsObject.New().P(KG.k_el, el_3125).P(KG.k_x, x_3126).P(KG.k_y, y_3127).P(KG.k_w, w_3128).P(KG.k_h, h_3129).P(KG.k_m, mm_3132).P(KG.k_clips, R.Get(R.Get(c_3124, KG.k__s), KG.k_clips))));
return V.Undef;
}));
#line 1394 "platform"
__hitTest_310 = R.Ctor(R.Fn("__hitTest", 2, (V th4272, V px_3133, V py_3134) => {
#line 1394 "platform"
if ((R.T(__paintDirty_254) || R.SNe(__layoutVer_188, __domVersion_75)))
{
#line 1394 "platform"
R.Call(__renderUI_283, V.Undef, V.True);
}
#line 1394 "platform"
{
V i_3135 = default;
i_3135 = R.Sub(R.Get(__hitList_257, KG.k_length), ((V)1));
for (; R.Ge(i_3135, ((V)0)); R.PostInc(ref i_3135, -1))
{
V r_3136 = default;
V el_3137 = default;
V cs_3138 = default;
V inv_3139 = default;
V lx_3140 = default;
V ly_3141 = default;
V ok_3142 = default;
#line 1394 "platform"
r_3136 = R.GetI(__hitList_257, i_3135);
#line 1394 "platform"
el_3137 = R.Get(r_3136, KG.k_el);
#line 1394 "platform"
if (!R.T(R.Get(el_3137, KG.k_isConnected)))
{
#line 1394 "platform"
continue;
}
#line 1394 "platform"
cs_3138 = R.Get(el_3137, KG.k__cs);
#line 1394 "platform"
if (((!R.T(cs_3138) || R.SEq(R.Get(cs_3138, KG.k438_pointer_u2deven), ((V)"none"))) || R.SEq(R.Get(cs_3138, KG.k_visibility), ((V)"hidden"))))
{
#line 1394 "platform"
continue;
}
#line 1395 "platform"
inv_3139 = R.Call(__invM_311, V.Undef, R.Get(r_3136, KG.k_m));
#line 1395 "platform"
if (!R.T(inv_3139))
{
#line 1395 "platform"
continue;
}
#line 1395 "platform"
lx_3140 = R.Add(R.Add(R.Mul(R.GetI(inv_3139, ((V)0)), px_3133), R.Mul(R.GetI(inv_3139, ((V)2)), py_3134)), R.GetI(inv_3139, ((V)4)));
ly_3141 = R.Add(R.Add(R.Mul(R.GetI(inv_3139, ((V)1)), px_3133), R.Mul(R.GetI(inv_3139, ((V)3)), py_3134)), R.GetI(inv_3139, ((V)5)));
#line 1395 "platform"
if ((((R.Lt(lx_3140, R.Get(r_3136, KG.k_x)) || R.Lt(ly_3141, R.Get(r_3136, KG.k_y))) || R.Gt(lx_3140, R.Add(R.Get(r_3136, KG.k_x), R.Get(r_3136, KG.k_w)))) || R.Gt(ly_3141, R.Add(R.Get(r_3136, KG.k_y), R.Get(r_3136, KG.k_h)))))
{
#line 1395 "platform"
continue;
}
#line 1396 "platform"
ok_3142 = V.True;
#line 1396 "platform"
{
foreach (V _it4273 in R.Iter(R.Get(r_3136, KG.k_clips)))
{
V cl_3143 = default;
cl_3143 = _it4273;
{
V ci_3144 = default;
V qx_3145 = default;
V qy_3146 = default;
#line 1396 "platform"
ci_3144 = R.Call(__invM_311, V.Undef, R.Get(cl_3143, KG.k_m));
#line 1396 "platform"
qx_3145 = R.Add(R.Add(R.Mul(R.GetI(ci_3144, ((V)0)), px_3133), R.Mul(R.GetI(ci_3144, ((V)2)), py_3134)), R.GetI(ci_3144, ((V)4)));
qy_3146 = R.Add(R.Add(R.Mul(R.GetI(ci_3144, ((V)1)), px_3133), R.Mul(R.GetI(ci_3144, ((V)3)), py_3134)), R.GetI(ci_3144, ((V)5)));
#line 1396 "platform"
if ((((R.Lt(qx_3145, R.Get(cl_3143, KG.k_x)) || R.Lt(qy_3146, R.Get(cl_3143, KG.k_y))) || R.Gt(qx_3145, R.Add(R.Get(cl_3143, KG.k_x), R.Get(cl_3143, KG.k_w)))) || R.Gt(qy_3146, R.Add(R.Get(cl_3143, KG.k_y), R.Get(cl_3143, KG.k_h)))))
{
#line 1396 "platform"
ok_3142 = V.False;
#line 1396 "platform"
break;
}
}
}
}
#line 1396 "platform"
if (!R.T(ok_3142))
{
#line 1396 "platform"
continue;
}
#line 1398 "platform"
return el_3137;
}
}
#line 1399 "platform"
return R.Get(document_384, KG.k_body);
return V.Undef;
}));
#line 1400 "platform"
__invM_311 = R.Ctor(R.Fn("__invM", 1, (V th4274, V m_3147) => {
V det_3148 = default;
#line 1400 "platform"
det_3148 = R.Sub(R.Mul(R.GetI(m_3147, ((V)0)), R.GetI(m_3147, ((V)3))), R.Mul(R.GetI(m_3147, ((V)1)), R.GetI(m_3147, ((V)2))));
#line 1400 "platform"
if (!R.T(det_3148))
{
#line 1400 "platform"
return V.Null;
}
#line 1400 "platform"
return ((V)R.Arr(R.Div(R.GetI(m_3147, ((V)3)), det_3148), R.Div(R.Neg(R.GetI(m_3147, ((V)1))), det_3148), R.Div(R.Neg(R.GetI(m_3147, ((V)2))), det_3148), R.Div(R.GetI(m_3147, ((V)0)), det_3148), R.Div(R.Sub(R.Mul(R.GetI(m_3147, ((V)2)), R.GetI(m_3147, ((V)5))), R.Mul(R.GetI(m_3147, ((V)3)), R.GetI(m_3147, ((V)4)))), det_3148), R.Div(R.Sub(R.Mul(R.GetI(m_3147, ((V)1)), R.GetI(m_3147, ((V)4))), R.Mul(R.GetI(m_3147, ((V)0)), R.GetI(m_3147, ((V)5)))), det_3148)));
return V.Undef;
}));
#line 1402 "platform"
__mMul_312 = R.Ctor(R.Fn("__mMul", 2, (V th4275, V A_3149, V B_3150) => {
#line 1402 "platform"
return ((V)R.Arr(R.Add(R.Mul(R.GetI(A_3149, ((V)0)), R.GetI(B_3150, ((V)0))), R.Mul(R.GetI(A_3149, ((V)2)), R.GetI(B_3150, ((V)1)))), R.Add(R.Mul(R.GetI(A_3149, ((V)1)), R.GetI(B_3150, ((V)0))), R.Mul(R.GetI(A_3149, ((V)3)), R.GetI(B_3150, ((V)1)))), R.Add(R.Mul(R.GetI(A_3149, ((V)0)), R.GetI(B_3150, ((V)2))), R.Mul(R.GetI(A_3149, ((V)2)), R.GetI(B_3150, ((V)3)))), R.Add(R.Mul(R.GetI(A_3149, ((V)1)), R.GetI(B_3150, ((V)2))), R.Mul(R.GetI(A_3149, ((V)3)), R.GetI(B_3150, ((V)3)))), R.Add(R.Add(R.Mul(R.GetI(A_3149, ((V)0)), R.GetI(B_3150, ((V)4))), R.Mul(R.GetI(A_3149, ((V)2)), R.GetI(B_3150, ((V)5)))), R.GetI(A_3149, ((V)4))), R.Add(R.Add(R.Mul(R.GetI(A_3149, ((V)1)), R.GetI(B_3150, ((V)4))), R.Mul(R.GetI(A_3149, ((V)3)), R.GetI(B_3150, ((V)5)))), R.GetI(A_3149, ((V)5)))));
return V.Undef;
}));
#line 1403 "platform"
__tfMatrix_313 = R.Ctor(R.Fn("__tfMatrix", 1, (V th4276, V e_3151) => {
V _t4281 = default, _t4282 = default, _t4283 = default;
V cs_3152 = default;
V b_3153 = default;
V tf_3154 = default;
V av_3155 = default;
V rec_3156 = default;
V o_3157 = default;
V ox_3158 = default;
V oy_3159 = default;
#line 1403 "platform"
cs_3152 = R.Get(e_3151, KG.k__cs);
b_3153 = R.Get(e_3151, KG.k__box);
#line 1403 "platform"
tf_3154 = R.Get(cs_3152, KG.k_transform);
#line 1403 "platform"
av_3155 = (R.T(R.CallM(__animState_263, KG.k_has, e_3151)) ? R.Call(__animValues_270, V.Undef, e_3151, cs_3152) : V.Null);
#line 1403 "platform"
if ((R.T(av_3155) && !(R.Get(av_3155, KG.k_transform)).IsNullish))
{
#line 1403 "platform"
tf_3154 = R.Get(av_3155, KG.k_transform);
}
#line 1403 "platform"
if ((!R.T(tf_3154) || R.SEq(tf_3154, ((V)"none"))))
{
#line 1403 "platform"
return V.Null;
}
#line 1404 "platform"
rec_3156 = ((V)JsObject.New().P(KG.k_m, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0)))).P(KG.k_translate, R.Ctor(R.Fn("translate", 2, (V th4277, V x_3160, V y_3161) => {
#line 1404 "platform"
R.Set(th4277, KG.k_m, R.Call(__mMul_312, V.Undef, R.Get(th4277, KG.k_m), ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), x_3160, y_3161))));
return V.Undef;
}))).P(KG.k_scale, R.Ctor(R.Fn("scale", 2, (V th4278, V x_3162, V y_3163) => {
#line 1404 "platform"
R.Set(th4278, KG.k_m, R.Call(__mMul_312, V.Undef, R.Get(th4278, KG.k_m), ((V)R.Arr(x_3162, ((V)0), ((V)0), y_3163, ((V)0), ((V)0)))));
return V.Undef;
}))).P(KG.k_rotate, R.Ctor(R.Fn("rotate", 1, (V th4279, V a_3164) => {
V c_3165 = default;
V s_3166 = default;
#line 1404 "platform"
c_3165 = R.CallM(GL.c_Math.Get(), KG.k_cos, a_3164);
s_3166 = R.CallM(GL.c_Math.Get(), KG.k_sin, a_3164);
#line 1404 "platform"
R.Set(th4279, KG.k_m, R.Call(__mMul_312, V.Undef, R.Get(th4279, KG.k_m), ((V)R.Arr(c_3165, s_3166, R.Neg(s_3166), c_3165, ((V)0), ((V)0)))));
return V.Undef;
}))).P(KG.k_transform, R.Ctor(R.Fn("transform", 6, (V th4280, V a_3167, V b2_3168, V c_3169, V d_3170, V e2_3171, V f_3172) => {
#line 1404 "platform"
R.Set(th4280, KG.k_m, R.Call(__mMul_312, V.Undef, R.Get(th4280, KG.k_m), ((V)R.Arr(a_3167, b2_3168, c_3169, d_3170, e2_3171, f_3172))));
return V.Undef;
}))));
#line 1405 "platform"
o_3157 = R.Call(__splitTop_148, V.Undef, (R.T(_t4281 = R.Get(cs_3152, KG.k378_transform_u2dor)) ? _t4281 : ((V)"50% 50%")), ((V)" "));
#line 1405 "platform"
ox_3158 = R.Add(R.Get(b_3153, KG.k_bx), R.Call(__px_195, V.Undef, (R.T(_t4282 = R.GetI(o_3157, ((V)0))) ? _t4282 : ((V)"50%")), ((V)JsObject.New().P(KG.k_pct, R.Get(b_3153, KG.k_bw)).P(KG.k_fs, R.Get(cs_3152, KG.k___fs)))));
oy_3159 = R.Add(R.Get(b_3153, KG.k_by), R.Call(__px_195, V.Undef, (R.T(_t4283 = R.GetI(o_3157, ((V)1))) ? _t4283 : ((V)"50%")), ((V)JsObject.New().P(KG.k_pct, R.Get(b_3153, KG.k_bh)).P(KG.k_fs, R.Get(cs_3152, KG.k___fs)))));
#line 1405 "platform"
R.CallM(rec_3156, KG.k_translate, ox_3158, oy_3159);
#line 1405 "platform"
R.Call(__applyTransform_302, V.Undef, rec_3156, tf_3154, b_3153);
#line 1405 "platform"
R.CallM(rec_3156, KG.k_translate, R.Neg(ox_3158), R.Neg(oy_3159));
#line 1405 "platform"
return R.Get(rec_3156, KG.k_m);
return V.Undef;
}));
#line 1406 "platform"
__visualRect_314 = R.Ctor(R.Fn("__visualRect", 1, (V th4284, V el_3173) => {
V _t4287 = default, _t4288 = default;
V b_3174 = default;
V pts_3175 = default;
V ap_3176 = default;
V n_3177 = default;
V fixed_3178 = default;
V xs_3179 = default;
V ys_3180 = default;
V x_3181 = default;
V y_3182 = default;
#line 1406 "platform"
b_3174 = R.Get(el_3173, KG.k__box);
#line 1406 "platform"
pts_3175 = ((V)R.Arr(((V)R.Arr(R.Get(b_3174, KG.k_bx), R.Get(b_3174, KG.k_by))), ((V)R.Arr(R.Add(R.Get(b_3174, KG.k_bx), R.Get(b_3174, KG.k_bw)), R.Get(b_3174, KG.k_by))), ((V)R.Arr(R.Get(b_3174, KG.k_bx), R.Add(R.Get(b_3174, KG.k_by), R.Get(b_3174, KG.k_bh)))), ((V)R.Arr(R.Add(R.Get(b_3174, KG.k_bx), R.Get(b_3174, KG.k_bw)), R.Add(R.Get(b_3174, KG.k_by), R.Get(b_3174, KG.k_bh))))));
#line 1407 "platform"
ap_3176 = ((V)R.Fn("ap", 1, (V _ath4285, V m_3183) => {
#line 1407 "platform"
pts_3175 = R.CallM(pts_3175, KG.k_map, ((V)R.Fn("", 1, (V _ath4286, V p_3184) => {
return ((V)R.Arr(R.Add(R.Add(R.Mul(R.GetI(m_3183, ((V)0)), R.GetI(p_3184, ((V)0))), R.Mul(R.GetI(m_3183, ((V)2)), R.GetI(p_3184, ((V)1)))), R.GetI(m_3183, ((V)4))), R.Add(R.Add(R.Mul(R.GetI(m_3183, ((V)1)), R.GetI(p_3184, ((V)0))), R.Mul(R.GetI(m_3183, ((V)3)), R.GetI(p_3184, ((V)1)))), R.GetI(m_3183, ((V)5)))));
})));
return V.Undef;
}));
#line 1408 "platform"
n_3177 = el_3173;
fixed_3178 = V.False;
#line 1408 "platform"
while (((R.T(n_3177) && R.SEq(R.Get(n_3177, KG.k_nodeType), ((V)1))) && R.T(R.Get(n_3177, KG.k__box))))
{
V m_3185 = default;
#line 1408 "platform"
if (((R.SNe(n_3177, el_3173) && !R.T(fixed_3178)) && (R.T(R.Get(n_3177, KG.k_scrollLeft_)) || R.T(R.Get(n_3177, KG.k_scrollTop_)))))
{
#line 1408 "platform"
R.Call(ap_3176, V.Undef, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), R.Neg((R.T(_t4287 = R.Get(n_3177, KG.k_scrollLeft_)) ? _t4287 : ((V)0))), R.Neg((R.T(_t4288 = R.Get(n_3177, KG.k_scrollTop_)) ? _t4288 : ((V)0))))));
}
#line 1408 "platform"
m_3185 = R.Call(__tfMatrix_313, V.Undef, n_3177);
#line 1408 "platform"
if (R.T(m_3185))
{
#line 1408 "platform"
R.Call(ap_3176, V.Undef, m_3185);
}
#line 1408 "platform"
if (R.SEq(R.Get(R.Get(n_3177, KG.k__cs), KG.k_position), ((V)"fixed")))
{
#line 1408 "platform"
fixed_3178 = V.True;
}
#line 1408 "platform"
n_3177 = R.Get(n_3177, KG.k_parentNode);
}
#line 1409 "platform"
xs_3179 = R.CallM(pts_3175, KG.k_map, ((V)R.Fn("", 1, (V _ath4289, V p_3186) => {
return R.GetI(p_3186, ((V)0));
})));
ys_3180 = R.CallM(pts_3175, KG.k_map, ((V)R.Fn("", 1, (V _ath4290, V p_3187) => {
return R.GetI(p_3187, ((V)1));
})));
#line 1409 "platform"
x_3181 = R.CallMA(GL.c_Math.Get(), KG.k_min, R.ArgsSpread(R.Sp(xs_3179)));
y_3182 = R.CallMA(GL.c_Math.Get(), KG.k_min, R.ArgsSpread(R.Sp(ys_3180)));
#line 1409 "platform"
return ((V)R.Arr(x_3181, y_3182, R.Sub(R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Sp(xs_3179))), x_3181), R.Sub(R.CallMA(GL.c_Math.Get(), KG.k_max, R.ArgsSpread(R.Sp(ys_3180))), y_3182)));
return V.Undef;
}));
#line 1418 "platform"
__mods_321 = R.Ctor(R.Fn("__mods", 1, (V th4291, V o_3188) => {
#line 1418 "platform"
return ((V)JsObject.New().P(KG.k_shiftKey, V.Bool(!!R.T(R.Get(o_3188, KG.k_sh)))).P(KG.k_ctrlKey, V.Bool(!!R.T(R.Get(o_3188, KG.k_ct)))).P(KG.k_altKey, V.Bool(!!R.T(R.Get(o_3188, KG.k_al)))).P(KG.k_metaKey, V.False));
return V.Undef;
}));
#line 1419 "platform"
__mkTouch_322 = R.Ctor(R.Fn("__mkTouch", 1, (V th4292, V p_3189) => {
#line 1419 "platform"
return R.New(Touch_84, ((V)JsObject.New().P(KG.k_identifier, R.Get(p_3189, KG.k_id)).P(KG.k_target, R.Get(p_3189, KG.k_target)).P(KG.k_clientX, R.Get(p_3189, KG.k_x)).P(KG.k_clientY, R.Get(p_3189, KG.k_y)).P(KG.k_pageX, R.Get(p_3189, KG.k_x)).P(KG.k_pageY, R.Get(p_3189, KG.k_y)).P(KG.k_screenX, R.Get(p_3189, KG.k_x)).P(KG.k_screenY, R.Get(p_3189, KG.k_y)).P(KG.k_radiusX, ((V)10)).P(KG.k_radiusY, ((V)10)).P(KG.k_force, ((V)1))));
return V.Undef;
}));
#line 1420 "platform"
__touchEv_323 = R.Ctor(R.Fn("__touchEv", 3, (V th4293, V type_3190, V p_3191, V changed_3192) => {
V all_3193 = default;
V tgt_3194 = default;
V ch_3195 = default;
#line 1420 "platform"
all_3193 = R.CallM(__touchList_316, KG.k_map, __mkTouch_322);
#line 1420 "platform"
tgt_3194 = R.CallM(all_3193, KG.k_filter, ((V)R.Fn("", 1, (V _ath4294, V t_3196) => {
return V.Bool(R.SEq(R.Get(t_3196, KG.k_target), R.Get(p_3191, KG.k_target)));
})));
#line 1420 "platform"
ch_3195 = R.CallM(changed_3192, KG.k_map, __mkTouch_322);
#line 1420 "platform"
return R.New(TouchEvent_86, type_3190, ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_touches, R.New(TouchList_85, all_3193)).P(KG.k_targetTouches, R.New(TouchList_85, tgt_3194)).P(KG.k_changedTouches, R.New(TouchList_85, ch_3195))));
return V.Undef;
}));
#line 1421 "platform"
__ptrEv_324 = R.Ctor(R.Fn("__ptrEv", 3, (V th4295, V type_3197, V p_3198, V extra_3199) => {
V _t4296 = default, _t4297 = default, _t4298 = default, _t4299 = default;
V o_3200 = default;
#line 1421 "platform"
o_3200 = R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New().P(KG.k_bubbles, (R.T(_t4296 = V.Bool(R.SNe(type_3197, ((V)"pointerenter")))) ? V.Bool(R.SNe(type_3197, ((V)"pointerleave"))) : _t4296)).P(KG.k_cancelable, (R.T(_t4297 = (R.T(_t4298 = V.Bool(R.SNe(type_3197, ((V)"pointercancel")))) ? V.Bool(R.SNe(type_3197, ((V)"pointerenter"))) : _t4298)) ? V.Bool(R.SNe(type_3197, ((V)"pointerleave"))) : _t4297)).P(KG.k_clientX, R.Get(p_3198, KG.k_x)).P(KG.k_clientY, R.Get(p_3198, KG.k_y)).P(KG.k_screenX, R.Get(p_3198, KG.k_x)).P(KG.k_screenY, R.Get(p_3198, KG.k_y)).P(KG.k_pageX, R.Get(p_3198, KG.k_x)).P(KG.k_pageY, R.Get(p_3198, KG.k_y)).P(KG.k_pointerId, R.Get(p_3198, KG.k_pid)).P(KG.k_pointerType, (R.T(R.Get(p_3198, KG.k_mouse)) ? ((V)"mouse") : ((V)"touch"))).P(KG.k_isPrimary, R.Get(p_3198, KG.k_primary)).P(KG.k_button, R.Get(p_3198, KG.k_btn)).P(KG.k_buttons, R.Get(p_3198, KG.k_buttons)).P(KG.k_width, (R.T(R.Get(p_3198, KG.k_mouse)) ? ((V)1) : ((V)20))).P(KG.k_height, (R.T(R.Get(p_3198, KG.k_mouse)) ? ((V)1) : ((V)20))).P(KG.k_pressure, (R.T(R.Get(p_3198, KG.k_buttons)) ? ((V)(0.5D)) : ((V)0)))), (R.T(_t4299 = extra_3199) ? _t4299 : ((V)JsObject.New())));
#line 1421 "platform"
return R.New(PointerEvent_81, type_3197, o_3200);
return V.Undef;
}));
#line 1422 "platform"
__mouseEv_325 = R.Ctor(R.Fn("__mouseEv", 3, (V th4300, V type_3201, V p_3202, V detail_3203) => {
V _t4301 = default, _t4302 = default;
#line 1422 "platform"
return R.New(MouseEvent_80, type_3201, ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_clientX, R.Get(p_3202, KG.k_x)).P(KG.k_clientY, R.Get(p_3202, KG.k_y)).P(KG.k_screenX, R.Get(p_3202, KG.k_x)).P(KG.k_screenY, R.Get(p_3202, KG.k_y)).P(KG.k_pageX, R.Get(p_3202, KG.k_x)).P(KG.k_pageY, R.Get(p_3202, KG.k_y)).P(KG.k_button, (R.T(_t4301 = R.Get(p_3202, KG.k_btn)) ? _t4301 : ((V)0))).P(KG.k_buttons, R.Get(p_3202, KG.k_buttons)).P(KG.k_detail, (R.T(_t4302 = detail_3203) ? _t4302 : ((V)1)))));
return V.Undef;
}));
#line 1423 "platform"
__ptrTarget_326 = R.Ctor(R.Fn("__ptrTarget", 1, (V th4303, V p_3204) => {
V cap_3205 = default;
#line 1423 "platform"
cap_3205 = R.CallM(__pointerCapture_141, KG.k_get, R.Get(p_3204, KG.k_pid));
#line 1423 "platform"
if ((R.T(cap_3205) && R.T(R.Get(cap_3205, KG.k_isConnected))))
{
#line 1423 "platform"
return cap_3205;
}
#line 1423 "platform"
return V.Null;
return V.Undef;
}));
#line 1424 "platform"
__setActive_327 = R.Ctor(R.Fn("__setActive", 1, (V th4304, V el_3206) => {
V s_3207 = default;
V n_3208 = default;
#line 1424 "platform"
s_3207 = R.New(GL.c_Set.Get());
#line 1424 "platform"
n_3208 = el_3206;
#line 1424 "platform"
while ((R.T(n_3208) && R.SEq(R.Get(n_3208, KG.k_nodeType), ((V)1))))
{
#line 1424 "platform"
R.CallM(s_3207, KG.k_add, n_3208);
#line 1424 "platform"
n_3208 = R.Get(n_3208, KG.k_parentNode);
}
#line 1424 "platform"
R.CallM(__activeSet_142, KG.k_clear);
#line 1424 "platform"
{
foreach (V _it4305 in R.Iter(s_3207))
{
V x_3209 = default;
x_3209 = _it4305;
{
#line 1424 "platform"
R.CallM(__activeSet_142, KG.k_add, x_3209);
}
}
}
#line 1424 "platform"
R.Call(__restyleState_329, V.Undef);
return V.Undef;
}));
#line 1425 "platform"
__clearActive_328 = R.Ctor(R.Fn("__clearActive", 0, (V th4306) => {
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
__restyleState_329 = R.Ctor(R.Fn("__restyleState", 0, (V th4307) => {
#line 1426 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
#line 1427 "platform"
__commonAncestor_330 = R.Ctor(R.Fn("__commonAncestor", 2, (V th4308, V a_3210, V b_3211) => {
V s_3212 = default;
V n_3213 = default;
#line 1427 "platform"
s_3212 = R.New(GL.c_Set.Get());
#line 1427 "platform"
n_3213 = a_3210;
#line 1427 "platform"
while (R.T(n_3213))
{
#line 1427 "platform"
R.CallM(s_3212, KG.k_add, n_3213);
#line 1427 "platform"
n_3213 = R.Get(n_3213, KG.k_parentNode);
}
#line 1427 "platform"
n_3213 = b_3211;
#line 1427 "platform"
while ((R.T(n_3213) && !R.T(R.CallM(s_3212, KG.k_has, n_3213))))
{
#line 1427 "platform"
n_3213 = R.Get(n_3213, KG.k_parentNode);
}
#line 1427 "platform"
return n_3213;
return V.Undef;
}));
#line 1428 "platform"
__focusable_331 = R.Ctor(R.Fn("__focusable", 1, (V th4309, V el_3214) => {
V n_3215 = default;
#line 1428 "platform"
n_3215 = el_3214;
#line 1428 "platform"
while ((R.T(n_3215) && R.SEq(R.Get(n_3215, KG.k_nodeType), ((V)1))))
{
V t_3216 = default;
#line 1428 "platform"
t_3216 = R.Get(n_3215, KG.k__tag);
#line 1428 "platform"
if (((((R.SEq(t_3216, ((V)"input")) || R.SEq(t_3216, ((V)"select"))) || R.SEq(t_3216, ((V)"textarea"))) || R.SEq(t_3216, ((V)"button"))) && !R.T(R.Get(n_3215, KG.k_disabled))))
{
#line 1428 "platform"
return n_3215;
}
#line 1428 "platform"
if ((R.T(R.Get(n_3215, KG.k_hasAttribute)) && R.T(R.CallM(n_3215, KG.k_hasAttribute, ((V)"tabindex")))))
{
#line 1428 "platform"
return n_3215;
}
#line 1428 "platform"
n_3215 = R.Get(n_3215, KG.k_parentNode);
}
#line 1428 "platform"
return V.Null;
return V.Undef;
}));
#line 1429 "platform"
__scrollableAt_332 = R.Ctor(R.Fn("__scrollableAt", 3, (V th4310, V el_3217, V dx_3218, V dy_3219) => {
V _t4311 = default, _t4312 = default;
V n_3220 = default;
#line 1429 "platform"
n_3220 = el_3217;
#line 1429 "platform"
while ((R.T(n_3220) && R.SEq(R.Get(n_3220, KG.k_nodeType), ((V)1))))
{
V cs_3221 = default;
V b_3222 = default;
#line 1429 "platform"
cs_3221 = R.Get(n_3220, KG.k__cs);
b_3222 = R.Get(n_3220, KG.k__box);
#line 1429 "platform"
if (((R.T(cs_3221) && R.T(b_3222)) && !R.T(R.Get(b_3222, KG.k_inl))))
{
V oy_3223 = default;
V ox_3224 = default;
#line 1429 "platform"
oy_3223 = (R.T(_t4311 = R.CallM(((V)R.Re("(auto|scroll)", "")), KG.k_test, R.Get(cs_3221, KG.k_overflowY))) ? V.Bool(R.Gt(R.Get(b_3222, KG.k_ch), R.Add(R.Get(b_3222, KG.k_ph), ((V)1)))) : _t4311);
ox_3224 = (R.T(_t4312 = R.CallM(((V)R.Re("(auto|scroll)", "")), KG.k_test, R.Get(cs_3221, KG.k_overflowX))) ? V.Bool(R.Gt(R.Get(b_3222, KG.k_cw), R.Add(R.Get(b_3222, KG.k_pw), ((V)1)))) : _t4312);
#line 1429 "platform"
if (((R.T(oy_3223) && R.Ge(R.CallM(GL.c_Math.Get(), KG.k_abs, dy_3219), R.CallM(GL.c_Math.Get(), KG.k_abs, dx_3218))) || (R.T(ox_3224) && R.Gt(R.CallM(GL.c_Math.Get(), KG.k_abs, dx_3218), R.CallM(GL.c_Math.Get(), KG.k_abs, dy_3219)))))
{
#line 1429 "platform"
return n_3220;
}
#line 1429 "platform"
if ((R.T(oy_3223) || R.T(ox_3224)))
{
}
}
#line 1429 "platform"
n_3220 = R.Get(n_3220, KG.k_parentNode);
}
#line 1430 "platform"
n_3220 = el_3217;
#line 1430 "platform"
while ((R.T(n_3220) && R.SEq(R.Get(n_3220, KG.k_nodeType), ((V)1))))
{
V cs_3225 = default;
V b_3226 = default;
#line 1430 "platform"
cs_3225 = R.Get(n_3220, KG.k__cs);
b_3226 = R.Get(n_3220, KG.k__box);
#line 1430 "platform"
if ((((R.T(cs_3225) && R.T(b_3226)) && !R.T(R.Get(b_3226, KG.k_inl))) && ((R.T(R.CallM(((V)R.Re("(auto|scroll)", "")), KG.k_test, R.Get(cs_3225, KG.k_overflowY))) && R.Gt(R.Get(b_3226, KG.k_ch), R.Add(R.Get(b_3226, KG.k_ph), ((V)1)))) || (R.T(R.CallM(((V)R.Re("(auto|scroll)", "")), KG.k_test, R.Get(cs_3225, KG.k_overflowX))) && R.Gt(R.Get(b_3226, KG.k_cw), R.Add(R.Get(b_3226, KG.k_pw), ((V)1)))))))
{
#line 1430 "platform"
return n_3220;
}
#line 1430 "platform"
n_3220 = R.Get(n_3220, KG.k_parentNode);
}
#line 1430 "platform"
return V.Null;
return V.Undef;
}));
#line 1431 "platform"
__scrollBy_333 = R.Ctor(R.Fn("__scrollBy", 3, (V th4313, V el_3227, V dx_3228, V dy_3229) => {
V _t4314 = default, _t4315 = default;
V b_3230 = default;
V ox_3231 = default;
V oy_3232 = default;
V nx_3233 = default;
V ny_3234 = default;
#line 1431 "platform"
b_3230 = R.Get(el_3227, KG.k__box);
#line 1431 "platform"
if (!R.T(b_3230))
{
#line 1431 "platform"
return V.False;
}
#line 1431 "platform"
ox_3231 = (R.T(_t4314 = R.Get(el_3227, KG.k_scrollLeft_)) ? _t4314 : ((V)0));
oy_3232 = (R.T(_t4315 = R.Get(el_3227, KG.k_scrollTop_)) ? _t4315 : ((V)0));
#line 1431 "platform"
nx_3233 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, R.Sub(R.Get(b_3230, KG.k_cw), R.Get(b_3230, KG.k_pw)), R.Add(ox_3231, dx_3228)));
ny_3234 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, R.Sub(R.Get(b_3230, KG.k_ch), R.Get(b_3230, KG.k_ph)), R.Add(oy_3232, dy_3229)));
#line 1431 "platform"
if ((R.SEq(nx_3233, ox_3231) && R.SEq(ny_3234, oy_3232)))
{
#line 1431 "platform"
return V.False;
}
#line 1431 "platform"
R.Set(el_3227, KG.k_scrollLeft_, nx_3233);
#line 1431 "platform"
R.Set(el_3227, KG.k_scrollTop_, ny_3234);
#line 1431 "platform"
R.Call(__touchPaint_262, V.Undef);
#line 1431 "platform"
R.CallM(el_3227, KG.k_dispatchEvent, R.New(Event_78, ((V)"scroll")));
#line 1431 "platform"
return V.True;
return V.Undef;
}));
#line 1432 "platform"
__rangeSet_334 = R.Ctor(R.Fn("__rangeSet", 2, (V th4316, V el_3235, V x_3236) => {
V _t4317 = default, _t4318 = default;
V b_3237 = default;
V mn_3238 = default;
V mx_3239 = default;
V st_3240 = default;
V r_3241 = default;
V cx_3242 = default;
V cw_3243 = default;
V sx_3244 = default;
V n_3245 = default;
V f_3246 = default;
V v_3247 = default;
V s_3248 = default;
#line 1432 "platform"
b_3237 = R.Get(el_3235, KG.k__box);
#line 1432 "platform"
if (!R.T(b_3237))
{
#line 1432 "platform"
return V.Undef;
}
#line 1432 "platform"
mn_3238 = (R.SEq(R.Get(el_3235, KG.k_min), ((V)"")) ? ((V)0) : R.Pos(R.Get(el_3235, KG.k_min)));
mx_3239 = (R.SEq(R.Get(el_3235, KG.k_max), ((V)"")) ? ((V)100) : R.Pos(R.Get(el_3235, KG.k_max)));
#line 1432 "platform"
st_3240 = ((R.SEq(R.Get(el_3235, KG.k_step), ((V)"")) || R.SEq(R.Get(el_3235, KG.k_step), ((V)"any"))) ? ((V)1) : (R.T(_t4317 = R.Pos(R.Get(el_3235, KG.k_step))) ? _t4317 : ((V)1)));
#line 1432 "platform"
r_3241 = ((V)8);
#line 1432 "platform"
cx_3242 = R.Add(R.Add(R.Add(R.Get(b_3237, KG.k_bx), R.Get(b_3237, KG.k_blw)), R.Get(b_3237, KG.k_pl)), r_3241);
cw_3243 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(R.Sub(R.Sub(R.Sub(R.Sub(R.Get(b_3237, KG.k_bw), R.Get(b_3237, KG.k_blw)), R.Get(b_3237, KG.k_brw)), R.Get(b_3237, KG.k_pl)), R.Get(b_3237, KG.k_pr)), R.Mul(r_3241, ((V)2))));
#line 1432 "platform"
sx_3244 = ((V)0);
#line 1432 "platform"
n_3245 = R.Get(el_3235, KG.k_parentNode);
#line 1432 "platform"
while ((R.T(n_3245) && R.SEq(R.Get(n_3245, KG.k_nodeType), ((V)1))))
{
#line 1432 "platform"
sx_3244 = R.Add(sx_3244, (R.T(_t4318 = R.Get(n_3245, KG.k_scrollLeft_)) ? _t4318 : ((V)0)));
#line 1432 "platform"
n_3245 = R.Get(n_3245, KG.k_parentNode);
}
#line 1432 "platform"
f_3246 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, ((V)1), R.Div(R.Sub(R.Add(x_3236, sx_3244), cx_3242), cw_3243)));
#line 1432 "platform"
v_3247 = R.Add(mn_3238, R.Mul(f_3246, R.Sub(mx_3239, mn_3238)));
#line 1432 "platform"
v_3247 = R.Add(R.Mul(R.CallM(GL.c_Math.Get(), KG.k_round, R.Div(R.Sub(v_3247, mn_3238), st_3240)), st_3240), mn_3238);
#line 1432 "platform"
v_3247 = R.CallM(GL.c_Math.Get(), KG.k_max, mn_3238, R.CallM(GL.c_Math.Get(), KG.k_min, mx_3239, v_3247));
#line 1432 "platform"
s_3248 = R.Call(GL.c_String.Get(), V.Undef, R.Pos(R.CallM(v_3247, KG.k_toFixed, ((V)6))));
#line 1432 "platform"
if (R.SNe(R.Get(el_3235, KG.k_value), s_3248))
{
#line 1432 "platform"
R.Set(el_3235, KG.k_value, s_3248);
#line 1432 "platform"
R.CallM(el_3235, KG.k_dispatchEvent, R.New(Event_78, ((V)"input"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1432 "platform"
R.Call(__touchPaint_262, V.Undef);
}
return V.Undef;
}));
#line 1433 "platform"
__pDown_335 = R.Ctor(R.Fn("__pDown", 5, (V th4319, V id_3249, V x_3250, V y_3251, V mouse_3252, V btn_3253) => {
V _t4320 = default, _t4321 = default;
V target_3254 = default;
V primary_3255 = default;
V p_3256 = default;
V pd_3257 = default;
V f_3258 = default;
#line 1433 "platform"
if (R.T(__selPopup_318))
{
#line 1433 "platform"
R.Call(__selPopupTap_347, V.Undef, x_3250, y_3251);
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
target_3254 = R.Call(__hitTest_310, V.Undef, x_3250, y_3251);
#line 1435 "platform"
primary_3255 = (R.T(_t4320 = mouse_3252) ? _t4320 : V.Bool(R.SEq(R.Get(__touchList_316, KG.k_length), ((V)0))));
#line 1435 "platform"
p_3256 = ((V)JsObject.New().P(KG.k_id, id_3249).P(KG.k_pid, (R.T(mouse_3252) ? ((V)1) : R.Add(id_3249, ((V)2)))).P(KG.k_x, x_3250).P(KG.k_y, y_3251).P(KG.k_x0, x_3250).P(KG.k_y0, y_3251).P(KG.k_mouse, mouse_3252).P(KG.k_btn, (R.T(_t4321 = btn_3253) ? _t4321 : ((V)0))).P(KG.k_buttons, (R.T(mouse_3252) ? (R.SEq(btn_3253, ((V)2)) ? ((V)2) : (R.SEq(btn_3253, ((V)1)) ? ((V)4) : ((V)1))) : ((V)1))).P(KG.k_primary, primary_3255).P(KG.k_target, target_3254).P(KG.k_t0, R.CallM(GL.c_performance.Get(), KG.k_now)).P(KG.k_moved, V.False).P(KG.k_scrolling, V.Null).P(KG.k_cancelled, V.False).P(KG.k_touchPrevented, V.False).P(KG.k_range, V.Null).P(KG.k_lastX, x_3250).P(KG.k_lastY, y_3251).P(KG.k_vel, ((V)R.Arr(((V)0), ((V)0)))).P(KG.k_lastT, R.CallM(GL.c_performance.Get(), KG.k_now)));
#line 1435 "platform"
R.CallM(__ptr_315, KG.k_set, id_3249, p_3256);
#line 1436 "platform"
if (!R.T(mouse_3252))
{
#line 1436 "platform"
R.CallM(__touchList_316, KG.k_push, p_3256);
}
#line 1437 "platform"
pd_3257 = R.Call(__ptrEv_324, V.Undef, ((V)"pointerdown"), p_3256);
#line 1437 "platform"
R.CallM(target_3254, KG.k_dispatchEvent, pd_3257);
#line 1438 "platform"
if (!R.T(mouse_3252))
{
V te_3259 = default;
#line 1438 "platform"
if ((!R.T(R.CallM(__pointerCapture_141, KG.k_has, R.Get(p_3256, KG.k_pid))) && R.T(R.Get(target_3254, KG.k_isConnected))))
{
#line 1438 "platform"
R.CallM(__pointerCapture_141, KG.k_set, R.Get(p_3256, KG.k_pid), target_3254);
}
#line 1438 "platform"
te_3259 = R.Call(__touchEv_323, V.Undef, ((V)"touchstart"), p_3256, ((V)R.Arr(p_3256)));
#line 1438 "platform"
R.CallM(target_3254, KG.k_dispatchEvent, te_3259);
#line 1438 "platform"
if (R.T(R.Get(te_3259, KG.k_defaultPrevented)))
{
#line 1438 "platform"
R.Set(p_3256, KG.k_touchPrevented, V.True);
}
}
else
{
#line 1439 "platform"
if (!R.T(R.Get(pd_3257, KG.k_defaultPrevented)))
{
#line 1439 "platform"
R.CallM(target_3254, KG.k_dispatchEvent, R.Call(__mouseEv_325, V.Undef, ((V)"mousedown"), p_3256));
}
}
#line 1440 "platform"
R.Call(__setActive_327, V.Undef, target_3254);
#line 1441 "platform"
f_3258 = R.Call(__focusable_331, V.Undef, target_3254);
#line 1441 "platform"
if (R.SNe(f_3258, R.Get(document_384, KG.k__focus)))
{
#line 1441 "platform"
if (R.T(f_3258))
{
#line 1441 "platform"
R.Call(__setFocus_140, V.Undef, f_3258);
}
else
{
#line 1441 "platform"
if (R.T(R.Get(document_384, KG.k__focus)))
{
#line 1441 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
}
}
#line 1442 "platform"
if (((R.SEq(R.Get(target_3254, KG.k__tag), ((V)"input")) && R.SEq(R.Get(target_3254, KG.k_type), ((V)"range"))) && !R.T(R.Get(target_3254, KG.k_disabled))))
{
#line 1442 "platform"
R.Set(p_3256, KG.k_range, target_3254);
#line 1442 "platform"
if (R.T(mouse_3252))
{
#line 1442 "platform"
R.Call(__rangeSet_334, V.Undef, target_3254, x_3250);
}
}
return V.Undef;
}));
#line 1443 "platform"
__pMove_336 = R.Ctor(R.Fn("__pMove", 5, (V th4322, V id_3260, V x_3261, V y_3262, V mouse_3263, V buttons_3264) => {
V _t4323 = default;
V p_3265 = default;
V now_3266 = default;
V dt_3267 = default;
V dxs_3268 = default;
V dys_3269 = default;
V tgt_3270 = default;
#line 1443 "platform"
p_3265 = R.CallM(__ptr_315, KG.k_get, id_3260);
#line 1443 "platform"
if (!R.T(p_3265))
{
V t_3271 = default;
V hp_3272 = default;
#line 1443 "platform"
if (!R.T(mouse_3263))
{
#line 1443 "platform"
return V.Undef;
}
#line 1443 "platform"
t_3271 = R.Call(__hitTest_310, V.Undef, x_3261, y_3262);
#line 1443 "platform"
R.Call(__hover_339, V.Undef, t_3271);
#line 1443 "platform"
hp_3272 = ((V)JsObject.New().P(KG.k_pid, ((V)1)).P(KG.k_x, x_3261).P(KG.k_y, y_3262).P(KG.k_mouse, V.True).P(KG.k_btn, ((V)(-1))).P(KG.k_buttons, ((V)0)).P(KG.k_primary, V.True));
#line 1443 "platform"
R.CallM(t_3271, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointermove"), hp_3272));
#line 1443 "platform"
R.CallM(t_3271, KG.k_dispatchEvent, R.Call(__mouseEv_325, V.Undef, ((V)"mousemove"), hp_3272));
#line 1443 "platform"
return V.Undef;
}
#line 1444 "platform"
now_3266 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1444 "platform"
dt_3267 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(now_3266, R.Get(p_3265, KG.k_lastT)));
#line 1444 "platform"
R.Set(p_3265, KG.k_vel, ((V)R.Arr(R.Add(R.Mul(R.Mul(R.Div(R.Sub(x_3261, R.Get(p_3265, KG.k_lastX)), dt_3267), ((V)(16.67D))), ((V)(0.6D))), R.Mul(R.GetI(R.Get(p_3265, KG.k_vel), ((V)0)), ((V)(0.4D)))), R.Add(R.Mul(R.Mul(R.Div(R.Sub(y_3262, R.Get(p_3265, KG.k_lastY)), dt_3267), ((V)(16.67D))), ((V)(0.6D))), R.Mul(R.GetI(R.Get(p_3265, KG.k_vel), ((V)1)), ((V)(0.4D)))))));
#line 1445 "platform"
dxs_3268 = R.Sub(x_3261, R.Get(p_3265, KG.k_lastX));
dys_3269 = R.Sub(y_3262, R.Get(p_3265, KG.k_lastY));
#line 1445 "platform"
R.Set(p_3265, KG.k_lastX, x_3261);
#line 1445 "platform"
R.Set(p_3265, KG.k_lastY, y_3262);
#line 1445 "platform"
R.Set(p_3265, KG.k_lastT, now_3266);
#line 1445 "platform"
R.Set(p_3265, KG.k_x, x_3261);
#line 1445 "platform"
R.Set(p_3265, KG.k_y, y_3262);
#line 1446 "platform"
if ((!R.T(R.Get(p_3265, KG.k_moved)) && R.Gt(R.CallM(GL.c_Math.Get(), KG.k_hypot, R.Sub(x_3261, R.Get(p_3265, KG.k_x0)), R.Sub(y_3262, R.Get(p_3265, KG.k_y0))), __SLOP_320)))
{
#line 1446 "platform"
R.Set(p_3265, KG.k_moved, V.True);
}
#line 1447 "platform"
if (R.T(R.Get(p_3265, KG.k_scrolling)))
{
#line 1447 "platform"
R.Call(__scrollBy_333, V.Undef, R.Get(p_3265, KG.k_scrolling), R.Neg(dxs_3268), R.Neg(dys_3269));
#line 1447 "platform"
return V.Undef;
}
#line 1448 "platform"
if (R.T(R.Get(p_3265, KG.k_cancelled)))
{
#line 1448 "platform"
return V.Undef;
}
#line 1449 "platform"
tgt_3270 = (R.T(_t4323 = R.Call(__ptrTarget_326, V.Undef, p_3265)) ? _t4323 : (R.T(mouse_3263) ? R.Call(__hitTest_310, V.Undef, x_3261, y_3262) : R.Get(p_3265, KG.k_target)));
#line 1450 "platform"
R.CallM(tgt_3270, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointermove"), p_3265));
#line 1451 "platform"
if (!R.T(mouse_3263))
{
V te_3273 = default;
#line 1451 "platform"
te_3273 = R.Call(__touchEv_323, V.Undef, ((V)"touchmove"), p_3265, ((V)R.Arr(p_3265)));
#line 1451 "platform"
R.CallM(R.Get(p_3265, KG.k_target), KG.k_dispatchEvent, te_3273);
#line 1451 "platform"
if (R.T(R.Get(te_3273, KG.k_defaultPrevented)))
{
#line 1451 "platform"
R.Set(p_3265, KG.k_touchPrevented, V.True);
}
#line 1452 "platform"
if (R.T(R.Get(p_3265, KG.k_range)))
{
#line 1452 "platform"
R.Call(__rangeSet_334, V.Undef, R.Get(p_3265, KG.k_range), x_3261);
#line 1452 "platform"
return V.Undef;
}
#line 1453 "platform"
if ((R.T(R.Get(p_3265, KG.k_moved)) && !R.T(R.Get(p_3265, KG.k_touchPrevented))))
{
V sc_3274 = default;
#line 1453 "platform"
sc_3274 = R.Call(__scrollableAt_332, V.Undef, R.Get(p_3265, KG.k_target), R.Sub(x_3261, R.Get(p_3265, KG.k_x0)), R.Sub(y_3262, R.Get(p_3265, KG.k_y0)));
#line 1453 "platform"
if (R.T(sc_3274))
{
#line 1453 "platform"
R.Set(p_3265, KG.k_scrolling, sc_3274);
#line 1453 "platform"
R.Set(p_3265, KG.k_cancelled, V.True);
#line 1453 "platform"
R.Call(__clearActive_328, V.Undef);
#line 1453 "platform"
R.CallM(tgt_3270, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointercancel"), p_3265));
#line 1453 "platform"
R.CallM(__pointerCapture_141, KG.k_delete, R.Get(p_3265, KG.k_pid));
#line 1453 "platform"
R.Call(__scrollBy_333, V.Undef, sc_3274, R.Neg(R.Sub(x_3261, R.Get(p_3265, KG.k_x0))), R.Neg(R.Sub(y_3262, R.Get(p_3265, KG.k_y0))));
}
}
}
else
{
#line 1454 "platform"
R.CallM(tgt_3270, KG.k_dispatchEvent, R.Call(__mouseEv_325, V.Undef, ((V)"mousemove"), p_3265));
#line 1454 "platform"
if (R.T(R.Get(p_3265, KG.k_range)))
{
#line 1454 "platform"
R.Call(__rangeSet_334, V.Undef, R.Get(p_3265, KG.k_range), x_3261);
}
}
#line 1455 "platform"
if ((R.T(R.Get(p_3265, KG.k_moved)) && !R.T(mouse_3263)))
{
#line 1455 "platform"
R.Call(__clearActive_328, V.Undef);
}
return V.Undef;
}));
#line 1456 "platform"
__pUp_337 = R.Ctor(R.Fn("__pUp", 5, (V th4324, V id_3275, V x_3276, V y_3277, V mouse_3278, V btn_3279) => {
V _t4326 = default;
V p_3280 = default;
V cap_3281 = default;
V tgt_3282 = default;
V ct_3283 = default;
V now_3284 = default;
V det_3285 = default;
#line 1456 "platform"
p_3280 = R.CallM(__ptr_315, KG.k_get, id_3275);
#line 1456 "platform"
if (!R.T(p_3280))
{
#line 1456 "platform"
return V.Undef;
}
#line 1456 "platform"
R.CallM(__ptr_315, KG.k_delete, id_3275);
#line 1456 "platform"
if (!R.T(mouse_3278))
{
#line 1456 "platform"
__touchList_316 = R.CallM(__touchList_316, KG.k_filter, ((V)R.Fn("", 1, (V _ath4325, V q_3286) => {
return V.Bool(R.SNe(q_3286, p_3280));
})));
}
#line 1456 "platform"
R.Set(p_3280, KG.k_x, x_3276);
#line 1456 "platform"
R.Set(p_3280, KG.k_y, y_3277);
#line 1456 "platform"
R.Set(p_3280, KG.k_buttons, ((V)0));
#line 1457 "platform"
if (R.T(R.Get(p_3280, KG.k_scrolling)))
{
V v_3287 = default;
#line 1457 "platform"
v_3287 = R.Get(p_3280, KG.k_vel);
#line 1457 "platform"
if (R.Gt(R.CallM(GL.c_Math.Get(), KG.k_hypot, R.GetI(v_3287, ((V)0)), R.GetI(v_3287, ((V)1))), ((V)1)))
{
#line 1457 "platform"
__scrollFling_317 = ((V)JsObject.New().P(KG.k_el, R.Get(p_3280, KG.k_scrolling)).P(KG.k_vx, R.Neg(R.GetI(v_3287, ((V)0)))).P(KG.k_vy, R.Neg(R.GetI(v_3287, ((V)1)))));
}
#line 1457 "platform"
return V.Undef;
}
#line 1458 "platform"
R.Call(__clearActive_328, V.Undef);
#line 1459 "platform"
if (R.T(R.Get(p_3280, KG.k_cancelled)))
{
#line 1459 "platform"
return V.Undef;
}
#line 1460 "platform"
cap_3281 = R.Call(__ptrTarget_326, V.Undef, p_3280);
#line 1460 "platform"
tgt_3282 = (R.T(_t4326 = cap_3281) ? _t4326 : (R.T(mouse_3278) ? R.Call(__hitTest_310, V.Undef, x_3276, y_3277) : R.Get(p_3280, KG.k_target)));
#line 1461 "platform"
R.CallM(tgt_3282, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointerup"), p_3280));
#line 1461 "platform"
R.CallM(__pointerCapture_141, KG.k_delete, R.Get(p_3280, KG.k_pid));
#line 1462 "platform"
if (!R.T(mouse_3278))
{
V te_3288 = default;
#line 1462 "platform"
te_3288 = R.Call(__touchEv_323, V.Undef, ((V)"touchend"), p_3280, ((V)R.Arr(p_3280)));
#line 1462 "platform"
R.CallM(R.Get(p_3280, KG.k_target), KG.k_dispatchEvent, te_3288);
#line 1462 "platform"
if (R.T(R.Get(te_3288, KG.k_defaultPrevented)))
{
#line 1462 "platform"
R.Set(p_3280, KG.k_touchPrevented, V.True);
}
}
else
{
#line 1462 "platform"
R.CallM(tgt_3282, KG.k_dispatchEvent, R.Call(__mouseEv_325, V.Undef, ((V)"mouseup"), p_3280));
}
#line 1463 "platform"
if (R.T(R.Get(p_3280, KG.k_range)))
{
#line 1463 "platform"
if (!R.T(mouse_3278))
{
#line 1463 "platform"
R.Call(__rangeSet_334, V.Undef, R.Get(p_3280, KG.k_range), x_3276);
}
#line 1463 "platform"
R.CallM(R.Get(p_3280, KG.k_range), KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1463 "platform"
return V.Undef;
}
#line 1465 "platform"
if (R.T(R.Get(p_3280, KG.k_touchPrevented)))
{
#line 1465 "platform"
return V.Undef;
}
#line 1465 "platform"
if ((!R.T(mouse_3278) && R.T(R.Get(p_3280, KG.k_moved))))
{
#line 1465 "platform"
return V.Undef;
}
#line 1466 "platform"
ct_3283 = V.Undef;
#line 1466 "platform"
if (R.T(mouse_3278))
{
V up_3289 = default;
#line 1466 "platform"
up_3289 = R.Call(__hitTest_310, V.Undef, x_3276, y_3277);
#line 1466 "platform"
ct_3283 = R.Call(__commonAncestor_330, V.Undef, R.Get(p_3280, KG.k_target), up_3289);
}
else
{
#line 1466 "platform"
ct_3283 = R.Call(__hitTest_310, V.Undef, x_3276, y_3277);
}
#line 1467 "platform"
if ((!R.T(ct_3283) || !R.T(R.Get(ct_3283, KG.k_isConnected))))
{
#line 1467 "platform"
return V.Undef;
}
#line 1467 "platform"
if ((R.T(mouse_3278) && R.SNe(R.Get(p_3280, KG.k_btn), ((V)0))))
{
#line 1467 "platform"
return V.Undef;
}
#line 1468 "platform"
now_3284 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1468 "platform"
det_3285 = (R.Lt(R.Sub(now_3284, __lastClickT_319), ((V)300)) ? ((V)2) : ((V)1));
#line 1468 "platform"
__lastClickT_319 = now_3284;
#line 1469 "platform"
{
V n_3290 = default;
#line 1469 "platform"
n_3290 = ct_3283;
#line 1469 "platform"
while ((R.T(n_3290) && R.SEq(R.Get(n_3290, KG.k_nodeType), ((V)1))))
{
#line 1469 "platform"
if ((((R.SEq(R.Get(n_3290, KG.k__tag), ((V)"button")) || R.SEq(R.Get(n_3290, KG.k__tag), ((V)"input"))) || R.SEq(R.Get(n_3290, KG.k__tag), ((V)"select"))) && R.T(R.Get(n_3290, KG.k_disabled))))
{
#line 1469 "platform"
return V.Undef;
}
#line 1469 "platform"
n_3290 = R.Get(n_3290, KG.k_parentNode);
}
}
#line 1470 "platform"
R.CallM(ct_3283, KG.k_dispatchEvent, R.New(MouseEvent_80, ((V)"click"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_clientX, x_3276).P(KG.k_clientY, y_3277).P(KG.k_pageX, x_3276).P(KG.k_pageY, y_3277).P(KG.k_screenX, x_3276).P(KG.k_screenY, y_3277).P(KG.k_detail, det_3285).P(KG.k_button, ((V)0)).P(KG.k_pointerType, (R.T(mouse_3278) ? ((V)"mouse") : ((V)"touch"))))));
#line 1471 "platform"
if ((R.SEq(R.Get(ct_3283, KG.k__tag), ((V)"select")) || (R.T(R.Get(ct_3283, KG.k_closest)) && R.T(R.CallM(ct_3283, KG.k_closest, ((V)"select"))))))
{
#line 1471 "platform"
R.Call(__openSelect_345, V.Undef, (R.SEq(R.Get(ct_3283, KG.k__tag), ((V)"select")) ? ct_3283 : R.CallM(ct_3283, KG.k_closest, ((V)"select"))));
}
else
{
#line 1472 "platform"
if (R.T(R.Get(ct_3283, KG.k__activate)))
{
}
}
return V.Undef;
}));
#line 1473 "platform"
__pCancel_338 = R.Ctor(R.Fn("__pCancel", 1, (V th4327, V id_3291) => {
V _t4329 = default;
V p_3292 = default;
V t_3293 = default;
#line 1473 "platform"
p_3292 = R.CallM(__ptr_315, KG.k_get, id_3291);
#line 1473 "platform"
if (!R.T(p_3292))
{
#line 1473 "platform"
return V.Undef;
}
#line 1473 "platform"
R.CallM(__ptr_315, KG.k_delete, id_3291);
#line 1473 "platform"
__touchList_316 = R.CallM(__touchList_316, KG.k_filter, ((V)R.Fn("", 1, (V _ath4328, V q_3294) => {
return V.Bool(R.SNe(q_3294, p_3292));
})));
#line 1473 "platform"
R.Call(__clearActive_328, V.Undef);
#line 1473 "platform"
if ((R.T(R.Get(p_3292, KG.k_cancelled)) || R.T(R.Get(p_3292, KG.k_scrolling))))
{
#line 1473 "platform"
return V.Undef;
}
#line 1473 "platform"
t_3293 = (R.T(_t4329 = R.Call(__ptrTarget_326, V.Undef, p_3292)) ? _t4329 : R.Get(p_3292, KG.k_target));
#line 1473 "platform"
R.CallM(t_3293, KG.k_dispatchEvent, R.Call(__ptrEv_324, V.Undef, ((V)"pointercancel"), p_3292));
#line 1473 "platform"
R.CallM(__pointerCapture_141, KG.k_delete, R.Get(p_3292, KG.k_pid));
#line 1473 "platform"
if (!R.T(R.Get(p_3292, KG.k_mouse)))
{
#line 1473 "platform"
R.CallM(R.Get(p_3292, KG.k_target), KG.k_dispatchEvent, R.Call(__touchEv_323, V.Undef, ((V)"touchcancel"), p_3292, ((V)R.Arr(p_3292))));
}
return V.Undef;
}));
#line 1474 "platform"
__hover_339 = R.Ctor(R.Fn("__hover", 1, (V th4330, V t_3295) => {
V s_3296 = default;
V n_3297 = default;
V ch_3298 = default;
#line 1474 "platform"
s_3296 = R.New(GL.c_Set.Get());
#line 1474 "platform"
n_3297 = t_3295;
#line 1474 "platform"
while ((R.T(n_3297) && R.SEq(R.Get(n_3297, KG.k_nodeType), ((V)1))))
{
#line 1474 "platform"
R.CallM(s_3296, KG.k_add, n_3297);
#line 1474 "platform"
n_3297 = R.Get(n_3297, KG.k_parentNode);
}
#line 1474 "platform"
ch_3298 = V.False;
#line 1474 "platform"
{
foreach (V _it4331 in R.Iter(__hoverSet_143))
{
V x_3299 = default;
x_3299 = _it4331;
{
#line 1474 "platform"
if (!R.T(R.CallM(s_3296, KG.k_has, x_3299)))
{
#line 1474 "platform"
ch_3298 = V.True;
#line 1474 "platform"
break;
}
}
}
}
#line 1474 "platform"
if (!R.T(ch_3298))
{
#line 1474 "platform"
{
foreach (V _it4332 in R.Iter(s_3296))
{
V x_3300 = default;
x_3300 = _it4332;
{
#line 1474 "platform"
if (!R.T(R.CallM(__hoverSet_143, KG.k_has, x_3300)))
{
#line 1474 "platform"
ch_3298 = V.True;
#line 1474 "platform"
break;
}
}
}
}
}
#line 1474 "platform"
if (R.T(ch_3298))
{
#line 1474 "platform"
R.CallM(__hoverSet_143, KG.k_clear);
#line 1474 "platform"
{
foreach (V _it4333 in R.Iter(s_3296))
{
V x_3301 = default;
x_3301 = _it4333;
{
#line 1474 "platform"
R.CallM(__hoverSet_143, KG.k_add, x_3301);
}
}
}
#line 1474 "platform"
R.Call(__restyleState_329, V.Undef);
}
return V.Undef;
}));
#line 1475 "platform"
__wheel_340 = R.Ctor(R.Fn("__wheel", 4, (V th4334, V x_3302, V y_3303, V dx_3304, V dy_3305) => {
V t_3306 = default;
V ev_3307 = default;
V sc_3308 = default;
#line 1475 "platform"
t_3306 = R.Call(__hitTest_310, V.Undef, x_3302, y_3303);
#line 1475 "platform"
ev_3307 = R.New(WheelEvent_82, ((V)"wheel"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_clientX, x_3302).P(KG.k_clientY, y_3303).P(KG.k_deltaX, dx_3304).P(KG.k_deltaY, dy_3305).P(KG.k_deltaMode, ((V)0))));
#line 1475 "platform"
R.CallM(t_3306, KG.k_dispatchEvent, ev_3307);
#line 1475 "platform"
if (R.T(R.Get(ev_3307, KG.k_defaultPrevented)))
{
#line 1475 "platform"
return V.Undef;
}
#line 1475 "platform"
sc_3308 = R.Call(__scrollableAt_332, V.Undef, t_3306, dx_3304, dy_3305);
#line 1475 "platform"
if (R.T(sc_3308))
{
#line 1475 "platform"
R.Call(__scrollBy_333, V.Undef, sc_3308, dx_3304, dy_3305);
}
return V.Undef;
}));
#line 1476 "platform"
__stepFling_341 = R.Ctor(R.Fn("__stepFling", 0, (V th4335) => {
V f_3309 = default;
#line 1476 "platform"
f_3309 = __scrollFling_317;
#line 1476 "platform"
if (!R.T(f_3309))
{
#line 1476 "platform"
return V.Undef;
}
#line 1476 "platform"
if (!R.T(R.Call(__scrollBy_333, V.Undef, R.Get(f_3309, KG.k_el), R.Get(f_3309, KG.k_vx), R.Get(f_3309, KG.k_vy))))
{
#line 1476 "platform"
__scrollFling_317 = V.Null;
#line 1476 "platform"
return V.Undef;
}
#line 1476 "platform"
R.Set(f_3309, KG.k_vx, R.Mul(R.Get(f_3309, KG.k_vx), ((V)(0.95D))));
#line 1476 "platform"
R.Set(f_3309, KG.k_vy, R.Mul(R.Get(f_3309, KG.k_vy), ((V)(0.95D))));
#line 1476 "platform"
if (R.Lt(R.CallM(GL.c_Math.Get(), KG.k_hypot, R.Get(f_3309, KG.k_vx), R.Get(f_3309, KG.k_vy)), ((V)(0.3D))))
{
#line 1476 "platform"
__scrollFling_317 = V.Null;
}
return V.Undef;
}));
#line 1478 "platform"
__keyTarget_342 = R.Ctor(R.Fn("__keyTarget", 0, (V th4336) => {
V _t4337 = default, _t4338 = default;
#line 1478 "platform"
return (R.T(_t4337 = (R.T(_t4338 = R.Get(document_384, KG.k__focus)) ? _t4338 : R.Get(document_384, KG.k_body))) ? _t4337 : document_384);
return V.Undef;
}));
#line 1479 "platform"
__key_343 = R.Ctor(R.Fn("__key", 5, (V th4339, V type_3310, V key_3311, V code_3312, V rep_3313, V mods_3314) => {
V t_3315 = default;
V ev_3316 = default;
#line 1479 "platform"
t_3315 = R.Call(__keyTarget_342, V.Undef);
#line 1479 "platform"
ev_3316 = R.New(KeyboardEvent_83, type_3310, R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_key, key_3311).P(KG.k_code, code_3312).P(KG.k_repeat, V.Bool(!!R.T(rep_3313)))), R.Call(__mods_321, V.Undef, mods_3314)));
#line 1479 "platform"
R.CallM(t_3315, KG.k_dispatchEvent, ev_3316);
#line 1480 "platform"
if ((R.SEq(type_3310, ((V)"keydown")) && !R.T(R.Get(ev_3316, KG.k_defaultPrevented))))
{
V f_3317 = default;
#line 1480 "platform"
f_3317 = R.Get(document_384, KG.k__focus);
#line 1480 "platform"
if (((R.T(f_3317) && (R.SEq(R.Get(f_3317, KG.k__tag), ((V)"input")) || R.SEq(R.Get(f_3317, KG.k__tag), ((V)"textarea")))) && !R.T(R.CallM(((V)R.Re("^(range|checkbox|radio|button)$", "")), KG.k_test, R.Get(f_3317, KG.k_type)))))
{
#line 1480 "platform"
if (R.SEq(key_3311, ((V)"Backspace")))
{
#line 1480 "platform"
R.Call(__setText_344, V.Undef, f_3317, R.CallM(R.Get(f_3317, KG.k_value), KG.k_slice, ((V)0), ((V)(-1))));
}
else
{
#line 1480 "platform"
if (R.SEq(key_3311, ((V)"Enter")))
{
#line 1480 "platform"
R.CallM(f_3317, KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1480 "platform"
if (R.SEq(R.Get(f_3317, KG.k__tag), ((V)"input")))
{
#line 1480 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
}
else
{
#line 1480 "platform"
if ((R.SEq(R.Get(key_3311, KG.k_length), ((V)1)) || R.SEq(R.Get(((V)R.ArrSpread(R.Sp(key_3311))), KG.k_length), ((V)1))))
{
#line 1480 "platform"
R.Call(__setText_344, V.Undef, f_3317, R.Add(R.Get(f_3317, KG.k_value), key_3311));
}
}
}
}
else
{
#line 1481 "platform"
if ((R.SEq(key_3311, ((V)"Enter")) || R.SEq(key_3311, ((V)" "))))
{
#line 1481 "platform"
if ((R.T(f_3317) && R.SEq(R.Get(f_3317, KG.k__tag), ((V)"button"))))
{
#line 1481 "platform"
R.CallM(f_3317, KG.k_click);
}
}
}
}
return V.Undef;
}));
#line 1482 "platform"
__setText_344 = R.Ctor(R.Fn("__setText", 2, (V th4340, V f_3318, V v_3319) => {
#line 1482 "platform"
if ((R.Gt(R.Get(f_3318, KG.k_maxLength), ((V)0)) && R.Gt(R.Get(((V)R.ArrSpread(R.Sp(v_3319))), KG.k_length), R.Get(f_3318, KG.k_maxLength))))
{
#line 1482 "platform"
v_3319 = R.CallM(R.CallM(((V)R.ArrSpread(R.Sp(v_3319))), KG.k_slice, ((V)0), R.Get(f_3318, KG.k_maxLength)), KG.k_join, ((V)""));
}
#line 1482 "platform"
if (R.SEq(R.Get(f_3318, KG.k_value), v_3319))
{
#line 1482 "platform"
return V.Undef;
}
#line 1482 "platform"
R.Set(f_3318, KG.k_value, v_3319);
#line 1482 "platform"
R.CallM(f_3318, KG.k_dispatchEvent, R.New(InputEvent_88, ((V)"input"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_inputType, ((V)"insertText")))));
#line 1482 "platform"
R.Call(__touchPaint_262, V.Undef);
return V.Undef;
}));
#line 1484 "platform"
__openSelect_345 = R.Ctor(R.Fn("__openSelect", 1, (V th4341, V sel_3320) => {
#line 1484 "platform"
if (R.T(R.Get(sel_3320, KG.k_disabled)))
{
#line 1484 "platform"
return V.Undef;
}
#line 1484 "platform"
__selPopup_318 = ((V)JsObject.New().P(KG.k_sel, sel_3320).P(KG.k_scroll, ((V)0)));
#line 1484 "platform"
R.Call(__touchPaint_262, V.Undef);
return V.Undef;
}));
#line 1485 "platform"
__selPopupGeom_346 = R.Ctor(R.Fn("__selPopupGeom", 0, (V th4342) => {
V s_3321 = default;
V n_3322 = default;
V rowH_3323 = default;
V w_3324 = default;
V h_3325 = default;
#line 1485 "platform"
s_3321 = R.Get(__selPopup_318, KG.k_sel);
#line 1485 "platform"
n_3322 = R.Get(R.Get(s_3321, KG.k_options), KG.k_length);
#line 1485 "platform"
rowH_3323 = ((V)44);
#line 1485 "platform"
w_3324 = R.CallM(GL.c_Math.Get(), KG.k_min, R.Mul(GL.c_innerWidth.Get(), ((V)(0.8D))), ((V)420));
#line 1485 "platform"
h_3325 = R.CallM(GL.c_Math.Get(), KG.k_min, R.Mul(GL.c_innerHeight.Get(), ((V)(0.8D))), R.Add(R.Mul(n_3322, rowH_3323), ((V)16)));
#line 1485 "platform"
return ((V)JsObject.New().P(KG.k_x, R.Div(R.Sub(GL.c_innerWidth.Get(), w_3324), ((V)2))).P(KG.k_y, R.Div(R.Sub(GL.c_innerHeight.Get(), h_3325), ((V)2))).P(KG.k_w, w_3324).P(KG.k_h, h_3325).P(KG.k_rowH, rowH_3323).P(KG.k_n, n_3322));
return V.Undef;
}));
#line 1486 "platform"
__selPopupTap_347 = R.Ctor(R.Fn("__selPopupTap", 2, (V th4343, V x_3326, V y_3327) => {
V g_3328 = default;
V s_3329 = default;
#line 1486 "platform"
g_3328 = R.Call(__selPopupGeom_346, V.Undef);
#line 1486 "platform"
s_3329 = R.Get(__selPopup_318, KG.k_sel);
#line 1486 "platform"
if ((((R.Ge(x_3326, R.Get(g_3328, KG.k_x)) && R.Le(x_3326, R.Add(R.Get(g_3328, KG.k_x), R.Get(g_3328, KG.k_w)))) && R.Ge(y_3327, R.Add(R.Get(g_3328, KG.k_y), ((V)8)))) && R.Le(y_3327, R.Sub(R.Add(R.Get(g_3328, KG.k_y), R.Get(g_3328, KG.k_h)), ((V)8)))))
{
V i_3330 = default;
#line 1486 "platform"
i_3330 = R.CallM(GL.c_Math.Get(), KG.k_floor, R.Div(R.Add(R.Sub(R.Sub(y_3327, R.Get(g_3328, KG.k_y)), ((V)8)), R.Get(__selPopup_318, KG.k_scroll)), R.Get(g_3328, KG.k_rowH)));
#line 1486 "platform"
if (((R.Ge(i_3330, ((V)0)) && R.Lt(i_3330, R.Get(g_3328, KG.k_n))) && !R.T(R.Get(R.GetI(R.Get(s_3329, KG.k_options), i_3330), KG.k_disabled))))
{
#line 1486 "platform"
if (R.SNe(R.Get(s_3329, KG.k_selectedIndex), i_3330))
{
#line 1486 "platform"
R.Set(s_3329, KG.k_selectedIndex, i_3330);
#line 1486 "platform"
R.CallM(s_3329, KG.k_dispatchEvent, R.New(Event_78, ((V)"input"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1486 "platform"
R.CallM(s_3329, KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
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
__paintSelPopup_348 = R.Ctor(R.Fn("__paintSelPopup", 1, (V th4344, V c_3331) => {
V g_3332 = default;
V s_3333 = default;
#line 1487 "platform"
if (!R.T(__selPopup_318))
{
#line 1487 "platform"
return V.Undef;
}
#line 1487 "platform"
g_3332 = R.Call(__selPopupGeom_346, V.Undef);
#line 1487 "platform"
s_3333 = R.Get(__selPopup_318, KG.k_sel);
#line 1487 "platform"
R.CallM(c_3331, KG.k_save);
#line 1487 "platform"
R.Set(c_3331, KG.k_fillStyle, ((V)"rgba(0,0,0,0.6)"));
#line 1487 "platform"
R.CallM(c_3331, KG.k_fillRect, ((V)0), ((V)0), GL.c_innerWidth.Get(), GL.c_innerHeight.Get());
#line 1487 "platform"
R.Set(c_3331, KG.k_fillStyle, ((V)"#2b2b2b"));
#line 1487 "platform"
R.Set(c_3331, KG.k_shadowColor, ((V)"rgba(0,0,0,0.6)"));
#line 1487 "platform"
R.Set(c_3331, KG.k_shadowBlur, R.Mul(((V)24), __dprUI_261));
#line 1487 "platform"
R.CallM(c_3331, KG.k_beginPath);
#line 1487 "platform"
R.CallM(c_3331, KG.k_roundRect, R.Get(g_3332, KG.k_x), R.Get(g_3332, KG.k_y), R.Get(g_3332, KG.k_w), R.Get(g_3332, KG.k_h), ((V)8));
#line 1487 "platform"
R.CallM(c_3331, KG.k_fill);
#line 1487 "platform"
R.Set(c_3331, KG.k_shadowColor, ((V)"transparent"));
#line 1487 "platform"
R.Set(c_3331, KG.k_shadowBlur, ((V)0));
#line 1487 "platform"
R.CallM(c_3331, KG.k_beginPath);
#line 1487 "platform"
R.CallM(c_3331, KG.k_rect, R.Get(g_3332, KG.k_x), R.Add(R.Get(g_3332, KG.k_y), ((V)8)), R.Get(g_3332, KG.k_w), R.Sub(R.Get(g_3332, KG.k_h), ((V)16)));
#line 1487 "platform"
R.CallM(c_3331, KG.k_clip);
#line 1487 "platform"
R.Set(c_3331, KG.k_font, ((V)"16px sans-serif"));
#line 1487 "platform"
R.Set(c_3331, KG.k_textBaseline, ((V)"middle"));
#line 1488 "platform"
{
V i_3334 = default;
i_3334 = ((V)0);
for (; R.Lt(i_3334, R.Get(g_3332, KG.k_n)); R.PostInc(ref i_3334, 1))
{
V y_3335 = default;
V o_3336 = default;
#line 1488 "platform"
y_3335 = R.Sub(R.Add(R.Add(R.Get(g_3332, KG.k_y), ((V)8)), R.Mul(i_3334, R.Get(g_3332, KG.k_rowH))), R.Get(__selPopup_318, KG.k_scroll));
#line 1488 "platform"
o_3336 = R.GetI(R.Get(s_3333, KG.k_options), i_3334);
#line 1488 "platform"
if (R.SEq(i_3334, R.Get(s_3333, KG.k_selectedIndex)))
{
#line 1488 "platform"
R.Set(c_3331, KG.k_fillStyle, ((V)"rgba(255,255,255,0.08)"));
#line 1488 "platform"
R.CallM(c_3331, KG.k_fillRect, R.Get(g_3332, KG.k_x), y_3335, R.Get(g_3332, KG.k_w), R.Get(g_3332, KG.k_rowH));
}
#line 1488 "platform"
R.Set(c_3331, KG.k_fillStyle, (R.T(R.Get(o_3336, KG.k_disabled)) ? ((V)"#777") : ((V)"#eee")));
#line 1488 "platform"
R.CallM(c_3331, KG.k_fillText, R.Get(o_3336, KG.k_textContent), R.Add(R.Get(g_3332, KG.k_x), ((V)20)), R.Add(y_3335, R.Div(R.Get(g_3332, KG.k_rowH), ((V)2))));
#line 1488 "platform"
R.Set(c_3331, KG.k_strokeStyle, (R.SEq(i_3334, R.Get(s_3333, KG.k_selectedIndex)) ? ((V)"#80cbc4") : ((V)"#888")));
#line 1488 "platform"
R.Set(c_3331, KG.k_lineWidth, ((V)2));
#line 1488 "platform"
R.CallM(c_3331, KG.k_beginPath);
#line 1488 "platform"
R.CallM(c_3331, KG.k_arc, R.Sub(R.Add(R.Get(g_3332, KG.k_x), R.Get(g_3332, KG.k_w)), ((V)24)), R.Add(y_3335, R.Div(R.Get(g_3332, KG.k_rowH), ((V)2))), ((V)8), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
#line 1488 "platform"
R.CallM(c_3331, KG.k_stroke);
#line 1488 "platform"
if (R.SEq(i_3334, R.Get(s_3333, KG.k_selectedIndex)))
{
#line 1488 "platform"
R.Set(c_3331, KG.k_fillStyle, ((V)"#80cbc4"));
#line 1488 "platform"
R.CallM(c_3331, KG.k_beginPath);
#line 1488 "platform"
R.CallM(c_3331, KG.k_arc, R.Sub(R.Add(R.Get(g_3332, KG.k_x), R.Get(g_3332, KG.k_w)), ((V)24)), R.Add(y_3335, R.Div(R.Get(g_3332, KG.k_rowH), ((V)2))), ((V)4), ((V)0), R.Mul(R.Get(GL.c_Math.Get(), KG.k_PI), ((V)2)));
#line 1488 "platform"
R.CallM(c_3331, KG.k_fill);
}
}
}
#line 1488 "platform"
R.CallM(c_3331, KG.k_restore);
return V.Undef;
}));
#line 1490 "platform"
__input_349 = R.Ctor(R.Fn("__input", 1, (V th4345, V json_3337) => {
V _t4349 = default, _t4350 = default, _t4351 = default, _t4352 = default, _t4353 = default, _t4354 = default;
V evs_3338 = default;
#line 1490 "platform"
evs_3338 = V.Undef;
#line 1490 "platform"
try
{
#line 1490 "platform"
evs_3338 = R.CallM(GL.c_JSON.Get(), KG.k_parse, json_3337);
}
catch (Exception _ex4346)
{
V e_3339 = R.Caught(_ex4346);
#line 1490 "platform"
return V.Undef;
}
#line 1490 "platform"
{
foreach (V _it4347 in R.Iter(evs_3338))
{
V e_3340 = default;
e_3340 = _it4347;
{
#line 1490 "platform"
try
{
#line 1490 "platform"
{
V _sd4348 = R.GetI(e_3340, ((V)0)); int _sw4348 = -1;
if (R.SEq(_sd4348, ((V)"pd"))) _sw4348 = 0;
else if (R.SEq(_sd4348, ((V)"pm"))) _sw4348 = 1;
else if (R.SEq(_sd4348, ((V)"pu"))) _sw4348 = 2;
else if (R.SEq(_sd4348, ((V)"pc"))) _sw4348 = 3;
else if (R.SEq(_sd4348, ((V)"wh"))) _sw4348 = 4;
else if (R.SEq(_sd4348, ((V)"kd"))) _sw4348 = 5;
else if (R.SEq(_sd4348, ((V)"ku"))) _sw4348 = 6;
else if (R.SEq(_sd4348, ((V)"tx"))) _sw4348 = 7;
else if (R.SEq(_sd4348, ((V)"te"))) _sw4348 = 8;
else if (R.SEq(_sd4348, ((V)"tc"))) _sw4348 = 9;
else if (R.SEq(_sd4348, ((V)"rs"))) _sw4348 = 10;
else if (R.SEq(_sd4348, ((V)"vis"))) _sw4348 = 11;
switch (_sw4348)
{
case 0:
{
#line 1491 "platform"
R.Call(__pDown_335, V.Undef, R.GetI(e_3340, ((V)1)), R.GetI(e_3340, ((V)2)), R.GetI(e_3340, ((V)3)), V.Bool(!!R.T(R.GetI(e_3340, ((V)4)))), R.GetI(e_3340, ((V)5)));
#line 1491 "platform"
break;
}
goto case 1;
case 1:
{
#line 1492 "platform"
R.Call(__pMove_336, V.Undef, R.GetI(e_3340, ((V)1)), R.GetI(e_3340, ((V)2)), R.GetI(e_3340, ((V)3)), V.Bool(!!R.T(R.GetI(e_3340, ((V)4)))), R.GetI(e_3340, ((V)5)));
#line 1492 "platform"
break;
}
goto case 2;
case 2:
{
#line 1493 "platform"
R.Call(__pUp_337, V.Undef, R.GetI(e_3340, ((V)1)), R.GetI(e_3340, ((V)2)), R.GetI(e_3340, ((V)3)), V.Bool(!!R.T(R.GetI(e_3340, ((V)4)))), R.GetI(e_3340, ((V)5)));
#line 1493 "platform"
break;
}
goto case 3;
case 3:
{
#line 1494 "platform"
R.Call(__pCancel_338, V.Undef, R.GetI(e_3340, ((V)1)));
#line 1494 "platform"
break;
}
goto case 4;
case 4:
{
#line 1495 "platform"
R.Call(__wheel_340, V.Undef, R.GetI(e_3340, ((V)1)), R.GetI(e_3340, ((V)2)), R.GetI(e_3340, ((V)3)), R.GetI(e_3340, ((V)4)));
#line 1495 "platform"
break;
}
goto case 5;
case 5:
{
#line 1496 "platform"
R.Call(__key_343, V.Undef, ((V)"keydown"), R.GetI(e_3340, ((V)1)), R.GetI(e_3340, ((V)2)), R.GetI(e_3340, ((V)3)), (R.T(_t4349 = R.GetI(e_3340, ((V)4))) ? _t4349 : ((V)JsObject.New())));
#line 1496 "platform"
break;
}
goto case 6;
case 6:
{
#line 1497 "platform"
R.Call(__key_343, V.Undef, ((V)"keyup"), R.GetI(e_3340, ((V)1)), R.GetI(e_3340, ((V)2)), ((V)0), (R.T(_t4350 = R.GetI(e_3340, ((V)4))) ? _t4350 : ((V)JsObject.New())));
#line 1497 "platform"
break;
}
goto case 7;
case 7:
{
#line 1498 "platform"
{
V f_3341 = default;
#line 1498 "platform"
f_3341 = R.Get(document_384, KG.k__focus);
#line 1498 "platform"
if ((R.T(f_3341) && (R.SEq(R.Get(f_3341, KG.k__tag), ((V)"input")) || R.SEq(R.Get(f_3341, KG.k__tag), ((V)"textarea")))))
{
#line 1498 "platform"
R.Call(__setText_344, V.Undef, f_3341, R.Call(GL.c_String.Get(), V.Undef, R.GetI(e_3340, ((V)1))));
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
V f_3342 = default;
#line 1499 "platform"
f_3342 = R.Get(document_384, KG.k__focus);
#line 1499 "platform"
if (R.T(f_3342))
{
#line 1499 "platform"
R.CallM(f_3342, KG.k_dispatchEvent, R.New(KeyboardEvent_83, ((V)"keydown"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True).P(KG.k_key, ((V)"Enter")).P(KG.k_code, ((V)"Enter")))));
#line 1499 "platform"
R.CallM(f_3342, KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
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
if (R.T(R.Get(document_384, KG.k__focus)))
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
R.CallN(__resize_350, V.Undef, R.GetI(e_3340, ((V)1)), R.GetI(e_3340, ((V)2)), R.GetI(e_3340, ((V)3)), (R.T(_t4351 = R.GetI(e_3340, ((V)4))) ? _t4351 : ((V)0)), (R.T(_t4352 = R.GetI(e_3340, ((V)5))) ? _t4352 : ((V)0)), (R.T(_t4353 = R.GetI(e_3340, ((V)6))) ? _t4353 : ((V)0)), (R.T(_t4354 = R.GetI(e_3340, ((V)7))) ? _t4354 : ((V)0)));
#line 1501 "platform"
break;
}
goto case 11;
case 11:
{
#line 1502 "platform"
R.Call(__setVisible_351, V.Undef, V.Bool(!!R.T(R.GetI(e_3340, ((V)1)))));
#line 1502 "platform"
break;
}
break;
}
}
}
catch (Exception _ex4355)
{
V err_3343 = R.Caught(_ex4355);
#line 1503 "platform"
R.Call(__reportError_95, V.Undef, err_3343);
}
}
}
}
return V.Undef;
}));
#line 1504 "platform"
__resize_350 = R.Ctor(R.Fn("__resize", 7, (V th4356, V[] args4356) => {
V _t4357 = default, _t4358 = default;
V w_3344 = default;
V h_3345 = default;
V dpr_3346 = default;
V st_3347 = default;
V sr_3348 = default;
V sb_3349 = default;
V sl_3350 = default;
V ch_3351 = default;
w_3344 = R.Arg(args4356, 0);
h_3345 = R.Arg(args4356, 1);
dpr_3346 = R.Arg(args4356, 2);
st_3347 = R.Arg(args4356, 3);
sr_3348 = R.Arg(args4356, 4);
sb_3349 = R.Arg(args4356, 5);
sl_3350 = R.Arg(args4356, 6);
#line 1504 "platform"
ch_3351 = (R.T(_t4357 = (R.T(_t4358 = V.Bool(R.SNe(w_3344, __vw_3))) ? _t4358 : V.Bool(R.SNe(h_3345, __vh_4)))) ? _t4357 : V.Bool(R.SNe(dpr_3346, __dpr_5)));
#line 1504 "platform"
__vw_3 = w_3344;
#line 1504 "platform"
__vh_4 = h_3345;
#line 1504 "platform"
__dpr_5 = dpr_3346;
#line 1504 "platform"
__dprUI_261 = R.CallM(GL.c_Math.Get(), KG.k_min, ((V)3), dpr_3346);
#line 1504 "platform"
__safe_6 = ((V)JsObject.New().P(KG.k_t, st_3347).P(KG.k_r, sr_3348).P(KG.k_b, sb_3349).P(KG.k_l, sl_3350));
#line 1504 "platform"
if (R.SNe(((V)R.TypeOf(__safeArea_185)), ((V)"undefined")))
{
#line 1504 "platform"
R.Set(__safeArea_185, KG.k500_safe_u2darea_u2din, st_3347);
#line 1504 "platform"
R.Set(__safeArea_185, KG.k501_safe_u2darea_u2din, sr_3348);
#line 1504 "platform"
R.Set(__safeArea_185, KG.k502_safe_u2darea_u2din, sb_3349);
#line 1504 "platform"
R.Set(__safeArea_185, KG.k503_safe_u2darea_u2din, sl_3350);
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
if (R.T(ch_3351))
{
#line 1504 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"resize")));
#line 1504 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"orientationchange")));
}
return V.Undef;
}));
#line 1505 "platform"
__setVisible_351 = R.Ctor(R.Fn("__setVisible", 1, (V th4359, V v_3352) => {
V nv_3353 = default;
#line 1505 "platform"
nv_3353 = (R.T(v_3352) ? ((V)"visible") : ((V)"hidden"));
#line 1505 "platform"
if (R.SEq(R.Get(document_384, KG.k_visibilityState), nv_3353))
{
#line 1505 "platform"
return V.Undef;
}
#line 1505 "platform"
R.Set(document_384, KG.k_visibilityState, nv_3353);
#line 1505 "platform"
R.CallM(document_384, KG.k_dispatchEvent, R.New(Event_78, ((V)"visibilitychange")));
#line 1505 "platform"
if (!R.T(v_3352))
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
__back_352 = R.Ctor(R.Fn("__back", 0, (V th4360) => {
#line 1506 "platform"
try
{
#line 1506 "platform"
return V.Bool(!!(R.T(R.Get(window_2, KG.k___gameBack)) && R.T(R.CallM(window_2, KG.k___gameBack))));
}
catch (Exception _ex4361)
{
V e_3354 = R.Caught(_ex4361);
#line 1506 "platform"
R.Call(__reportError_95, V.Undef, e_3354);
#line 1506 "platform"
return V.False;
}
return V.Undef;
}));
#line 1512 "platform"
__aflush_355 = R.Ctor(R.Fn("__aflush", 0, (V th4362) => {
V s_3355 = default;
#line 1512 "platform"
if (!R.T(R.Get(__aq_353, KG.k_length)))
{
#line 1512 "platform"
return V.Undef;
}
#line 1512 "platform"
s_3355 = R.CallM(GL.c_JSON.Get(), KG.k_stringify, __aq_353);
#line 1512 "platform"
__aq_353 = ((V)R.Arr());
#line 1512 "platform"
R.CallM(__H_1, KG.k_audio, s_3355);
return V.Undef;
}));
#line 1513 "platform"
__acmd_356 = R.Ctor(R.Fn("__acmd", 0, (V th4363, V[] args4363) => {
V a_3356 = default;
a_3356 = R.Rest(args4363, 0);
#line 1513 "platform"
R.CallM(__aq_353, KG.k_push, a_3356);
#line 1513 "platform"
if (R.Gt(R.Get(__aq_353, KG.k_length), ((V)400)))
{
#line 1513 "platform"
R.Call(__aflush_355, V.Undef);
}
return V.Undef;
}));
#line 1596 "platform"
__audioPoll_380 = R.Ctor(R.Fn("__audioPoll", 0, (V th4364) => {
V _t4370 = default, _t4371 = default;
V s_3482 = default;
V o_3483 = default;
#line 1596 "platform"
R.Call(__aflush_355, V.Undef);
#line 1596 "platform"
s_3482 = V.Undef;
#line 1596 "platform"
try
{
#line 1596 "platform"
s_3482 = R.CallM(__H_1, KG.k_audioPoll);
}
catch (Exception _ex4365)
{
V e_3484 = R.Caught(_ex4365);
#line 1596 "platform"
return V.Undef;
}
#line 1596 "platform"
if ((!R.T(s_3482) || R.SEq(s_3482, ((V)"{}"))))
{
#line 1596 "platform"
return V.Undef;
}
#line 1596 "platform"
o_3483 = V.Undef;
#line 1596 "platform"
try
{
#line 1596 "platform"
o_3483 = R.CallM(GL.c_JSON.Get(), KG.k_parse, s_3482);
}
catch (Exception _ex4366)
{
V e_3485 = R.Caught(_ex4366);
#line 1596 "platform"
return V.Undef;
}
#line 1597 "platform"
{
foreach (V _it4367 in R.ForIn(o_3483))
{
V k_3486 = default;
k_3486 = _it4367;
{
V r_3487 = default;
V el_3488 = default;
V v_3489 = default;
V ev_3490 = default;
#line 1597 "platform"
if (R.SEq(k_3486, ((V)"ended")))
{
#line 1597 "platform"
{
foreach (V _it4368 in R.Iter(R.Get(o_3483, KG.k_ended)))
{
V id_3491 = default;
id_3491 = _it4368;
{
V n_3492 = default;
#line 1597 "platform"
n_3492 = R.CallM(__audioEnd_371, KG.k_get, id_3491);
#line 1597 "platform"
if (R.T(n_3492))
{
#line 1597 "platform"
R.CallM(__audioEnd_371, KG.k_delete, id_3491);
#line 1597 "platform"
try
{
#line 1597 "platform"
R.CallM(n_3492, KG.k_dispatchEvent, R.New(Event_78, ((V)"ended")));
#line 1597 "platform"
if (R.SEq(((V)R.TypeOf(R.Get(n_3492, KG.k_onended))), ((V)"function")))
{
#line 1597 "platform"
R.CallM(n_3492, KG.k_onended, R.New(Event_78, ((V)"ended")));
}
}
catch (Exception _ex4369)
{
V e_3493 = R.Caught(_ex4369);
#line 1597 "platform"
R.Call(__reportError_95, V.Undef, e_3493);
}
}
}
}
}
#line 1597 "platform"
continue;
}
#line 1598 "platform"
r_3487 = R.CallM(__media_375, KG.k_get, R.Pos(k_3486));
#line 1598 "platform"
el_3488 = (R.T(_t4370 = r_3487) ? R.CallM(r_3487, KG.k_deref) : _t4370);
#line 1598 "platform"
if (!R.T(el_3488))
{
#line 1598 "platform"
continue;
}
#line 1598 "platform"
v_3489 = R.GetI(o_3483, k_3486);
#line 1598 "platform"
R.Set(el_3488, KG.k__ct, R.GetI(v_3489, ((V)0)));
#line 1598 "platform"
if (R.Gt(R.GetI(v_3489, ((V)1)), ((V)0)))
{
#line 1598 "platform"
R.Set(el_3488, KG.k__dur, R.GetI(v_3489, ((V)1)));
}
#line 1598 "platform"
ev_3490 = (R.T(_t4371 = R.GetI(v_3489, ((V)3))) ? _t4371 : ((V)""));
#line 1599 "platform"
{
foreach (V _it4372 in R.Iter(ev_3490))
{
V c_3494 = default;
c_3494 = _it4372;
{
#line 1599 "platform"
if (R.SEq(c_3494, ((V)"m")))
{
#line 1599 "platform"
R.Set(el_3488, KG.k_readyState, ((V)4));
#line 1599 "platform"
R.CallM(el_3488, KG.k_dispatchEvent, R.New(Event_78, ((V)"loadedmetadata")));
#line 1599 "platform"
R.CallM(el_3488, KG.k_dispatchEvent, R.New(Event_78, ((V)"loadeddata")));
#line 1599 "platform"
R.CallM(el_3488, KG.k_dispatchEvent, R.New(Event_78, ((V)"canplay")));
#line 1599 "platform"
R.CallM(el_3488, KG.k_dispatchEvent, R.New(Event_78, ((V)"canplaythrough")));
}
else
{
#line 1600 "platform"
if (R.SEq(c_3494, ((V)"p")))
{
#line 1600 "platform"
if (R.T(R.Get(el_3488, KG.k__playP)))
{
#line 1600 "platform"
R.CallM(R.Get(el_3488, KG.k__playP), KG.k_res);
#line 1600 "platform"
R.Set(el_3488, KG.k__playP, V.Null);
}
#line 1600 "platform"
R.CallM(el_3488, KG.k_dispatchEvent, R.New(Event_78, ((V)"play")));
#line 1600 "platform"
R.CallM(el_3488, KG.k_dispatchEvent, R.New(Event_78, ((V)"playing")));
}
else
{
#line 1601 "platform"
if (R.SEq(c_3494, ((V)"e")))
{
#line 1601 "platform"
R.Set(el_3488, KG.k__ended, V.True);
#line 1601 "platform"
R.Set(el_3488, KG.k__paused, V.True);
#line 1601 "platform"
R.CallM(el_3488, KG.k_dispatchEvent, R.New(Event_78, ((V)"pause")));
#line 1601 "platform"
R.CallM(el_3488, KG.k_dispatchEvent, R.New(Event_78, ((V)"ended")));
}
else
{
#line 1602 "platform"
if (R.SEq(c_3494, ((V)"x")))
{
#line 1602 "platform"
if (R.T(R.Get(el_3488, KG.k__playP)))
{
#line 1602 "platform"
R.CallM(R.Get(el_3488, KG.k__playP), KG.k_rej, R.New(DOMException_77, ((V)"failed to load"), ((V)"NotSupportedError")));
#line 1602 "platform"
R.Set(el_3488, KG.k__playP, V.Null);
}
#line 1602 "platform"
R.Set(el_3488, KG.k__paused, V.True);
#line 1602 "platform"
R.CallM(el_3488, KG.k__fireErr);
}
}
}
}
}
}
}
#line 1603 "platform"
R.CallM(el_3488, KG.k_dispatchEvent, R.New(Event_78, ((V)"timeupdate")));
}
}
}
return V.Undef;
}));
#line 1618 "platform"
__wsPoll_383 = R.Ctor(R.Fn("__wsPoll", 0, (V th4373) => {
V _t4377 = default, _t4378 = default;
V a_3513 = default;
#line 1618 "platform"
if (!R.T(R.Get(__ws_381, KG.k_size)))
{
#line 1618 "platform"
return V.Undef;
}
#line 1618 "platform"
a_3513 = V.Undef;
#line 1618 "platform"
try
{
#line 1618 "platform"
a_3513 = R.CallM(GL.c_JSON.Get(), KG.k_parse, R.CallM(__H_1, KG.k_wsPoll));
}
catch (Exception _ex4374)
{
V e_3514 = R.Caught(_ex4374);
#line 1618 "platform"
return V.Undef;
}
#line 1618 "platform"
{
foreach (V _it4375 in R.Iter(a_3513))
{
V id_3515 = default;
V e_3516 = default;
var _a4376 = R.ToArr(_it4375);
_t4377 = _a4376.At(0);
id_3515 = _t4377;
_t4378 = _a4376.At(1);
e_3516 = _t4378;
{
V w_3517 = default;
#line 1618 "platform"
w_3517 = R.CallM(__ws_381, KG.k_get, id_3515);
#line 1618 "platform"
if (R.T(w_3517))
{
#line 1618 "platform"
R.CallM(w_3517, KG.k__ev, e_3516);
}
}
}
}
return V.Undef;
}));
#line 1632 "platform"
__boot_387 = R.Ctor(R.Fn("__boot", 3, (V th4379, V html_3525, V href_3526, V isTest_3527) => {
V t0_3528 = default;
V frag_3529 = default;
V htmlEl_3530 = default;
V head_3531 = default;
V body_3532 = default;
#line 1632 "platform"
if (R.T(href_3526))
{
#line 1632 "platform"
__locHref_32 = href_3526;
}
#line 1632 "platform"
__isTest_31 = V.Bool(!!R.T(isTest_3527));
#line 1633 "platform"
t0_3528 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1634 "platform"
frag_3529 = R.Call(__parseHTML_126, V.Undef, R.Call(GL.c_String.Get(), V.Undef, html_3525));
#line 1635 "platform"
{
foreach (V _it4380 in R.Iter(frag_3529))
{
V n_3533 = default;
n_3533 = _it4380;
{
#line 1635 "platform"
R.CallM(document_384, KG.k_appendChild, n_3533);
}
}
}
#line 1636 "platform"
htmlEl_3530 = R.Get(document_384, KG.k_documentElement);
#line 1636 "platform"
if (!R.T(htmlEl_3530))
{
#line 1636 "platform"
htmlEl_3530 = R.CallM(document_384, KG.k_createElement, ((V)"html"));
#line 1636 "platform"
R.CallM(document_384, KG.k_appendChild, htmlEl_3530);
}
#line 1637 "platform"
head_3531 = R.CallM(R.Get(htmlEl_3530, KG.k_childNodes), KG.k_find, ((V)R.Fn("", 1, (V _ath4381, V n_3534) => {
return V.Bool(R.SEq(R.Get(n_3534, KG.k__tag), ((V)"head")));
})));
body_3532 = R.CallM(R.Get(htmlEl_3530, KG.k_childNodes), KG.k_find, ((V)R.Fn("", 1, (V _ath4382, V n_3535) => {
return V.Bool(R.SEq(R.Get(n_3535, KG.k__tag), ((V)"body")));
})));
#line 1638 "platform"
if (!R.T(head_3531))
{
#line 1638 "platform"
head_3531 = R.CallM(document_384, KG.k_createElement, ((V)"head"));
#line 1638 "platform"
R.CallM(htmlEl_3530, KG.k_insertBefore, head_3531, R.Get(htmlEl_3530, KG.k_firstChild));
}
#line 1638 "platform"
if (!R.T(body_3532))
{
#line 1638 "platform"
body_3532 = R.CallM(document_384, KG.k_createElement, ((V)"body"));
#line 1638 "platform"
R.CallM(htmlEl_3530, KG.k_appendChild, body_3532);
}
#line 1639 "platform"
R.Set(document_384, KG.k__head, head_3531);
#line 1639 "platform"
R.Set(document_384, KG.k__body, body_3532);
#line 1641 "platform"
R.Call(__walk_98, V.Undef, document_384, ((V)R.Fn("", 1, (V _ath4383, V e_3536) => {
#line 1641 "platform"
if (R.SEq(R.Get(e_3536, KG.k__tag), ((V)"script")))
{
#line 1641 "platform"
R.Set(e_3536, KG.k__ran, V.True);
}
return V.Undef;
})));
#line 1642 "platform"
__gameCanvasEl_258 = R.CallM(document_384, KG.k_getElementById, ((V)"cv"));
#line 1643 "platform"
R.Set(document_384, KG.k_readyState, ((V)"interactive"));
#line 1644 "platform"
R.CallM(__H_1, KG.k_log, ((V)0), R.Add(R.Add(((V)"WW_BOOT dom parsed in "), R.CallM(R.Sub(R.CallM(GL.c_performance.Get(), KG.k_now), t0_3528), KG.k_toFixed, ((V)1))), ((V)"ms")));
return V.Undef;
}));
#line 1647 "platform"
__bootDone_388 = R.Ctor(R.Fn("__bootDone", 0, (V th4384) => {
#line 1648 "platform"
R.CallM(document_384, KG.k_dispatchEvent, R.New(Event_78, ((V)"DOMContentLoaded"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 1649 "platform"
R.Set(document_384, KG.k_readyState, ((V)"complete"));
#line 1650 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath4385) => {
#line 1650 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"load")));
#line 1650 "platform"
R.CallM(window_2, KG.k__fire2, R.New(Event_78, ((V)"pageshow")));
return V.Undef;
})), ((V)0));
#line 1651 "platform"
__booted_385 = V.True;
return V.Undef;
}));
#line 1655 "platform"
__frame_391 = R.Ctor(R.Fn("__frame", 0, (V th4386) => {
V P_3537 = default;
V t_3538 = default;
V t2_3539 = default;
V uiChanged_3540 = default;
V g_3541 = default;
V gc_3542 = default;
#line 1655 "platform"
R.PostInc(ref __frameNo_386, 1);
#line 1655 "platform"
__nowMs_260 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1655 "platform"
P_3537 = __prof_390;
#line 1655 "platform"
t_3538 = R.CallM(GL.c_performance.Get(), KG.k_now);
t2_3539 = V.Undef;
#line 1656 "platform"
try
{
#line 1656 "platform"
R.Call(__runTimers_15, V.Undef);
}
catch (Exception _ex4387)
{
V e_3543 = R.Caught(_ex4387);
#line 1656 "platform"
R.Call(__reportError_95, V.Undef, e_3543);
}
#line 1657 "platform"
R.Call(__stepFling_341, V.Undef);
#line 1658 "platform"
t2_3539 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1658 "platform"
R.Set(P_3537, KG.k_timers, R.Sub(t2_3539, t_3538));
#line 1658 "platform"
t_3538 = t2_3539;
#line 1659 "platform"
try
{
#line 1659 "platform"
R.Call(__runRaf_18, V.Undef, R.CallM(GL.c_performance.Get(), KG.k_now));
}
catch (Exception _ex4388)
{
V e_3544 = R.Caught(_ex4388);
#line 1659 "platform"
R.Call(__reportError_95, V.Undef, e_3544);
}
#line 1660 "platform"
t2_3539 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1660 "platform"
R.Set(P_3537, KG.k_raf, R.Sub(t2_3539, t_3538));
#line 1660 "platform"
t_3538 = t2_3539;
#line 1661 "platform"
try
{
#line 1661 "platform"
R.Call(__audioPoll_380, V.Undef);
}
catch (Exception _ex4389)
{
V e_3545 = R.Caught(_ex4389);
#line 1661 "platform"
R.Call(__reportError_95, V.Undef, e_3545);
}
#line 1662 "platform"
try
{
#line 1662 "platform"
R.Call(__wsPoll_383, V.Undef);
}
catch (Exception _ex4390)
{
V e_3546 = R.Caught(_ex4390);
#line 1662 "platform"
R.Call(__reportError_95, V.Undef, e_3546);
}
#line 1663 "platform"
uiChanged_3540 = V.False;
#line 1664 "platform"
try
{
#line 1664 "platform"
uiChanged_3540 = R.Call(__renderUI_283, V.Undef, V.False);
#line 1664 "platform"
if (R.T(__selPopup_318))
{
#line 1664 "platform"
R.Call(__paintSelPopup_348, V.Undef, __uiCtx_256);
#line 1664 "platform"
uiChanged_3540 = V.True;
}
}
catch (Exception _ex4391)
{
V e_3547 = R.Caught(_ex4391);
#line 1664 "platform"
R.Call(__reportError_95, V.Undef, e_3547);
}
#line 1665 "platform"
t2_3539 = R.CallM(GL.c_performance.Get(), KG.k_now);
#line 1665 "platform"
R.Set(P_3537, KG.k_ui, R.Sub(t2_3539, t_3538));
#line 1665 "platform"
t_3538 = t2_3539;
#line 1666 "platform"
R.Call(__flushCanvas_50, V.Undef);
#line 1666 "platform"
R.Call(__aflush_355, V.Undef);
#line 1667 "platform"
R.Set(P_3537, KG.k_flush, R.Sub(R.CallM(GL.c_performance.Get(), KG.k_now), t_3538));
#line 1667 "platform"
R.PostIncM(P_3537, KG.k_n, 1);
#line 1668 "platform"
g_3541 = __gameRect_284;
gc_3542 = __gameCanvasEl_258;
#line 1670 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add((R.T(gc_3542) ? R.Get(gc_3542, KG.k__cid) : ((V)0)), ((V)",")), (R.T(g_3541) ? R.GetI(g_3541, ((V)0)) : ((V)0))), ((V)",")), (R.T(g_3541) ? R.GetI(g_3541, ((V)1)) : ((V)0))), ((V)",")), (R.T(g_3541) ? R.GetI(g_3541, ((V)2)) : ((V)0))), ((V)",")), (R.T(g_3541) ? R.GetI(g_3541, ((V)3)) : ((V)0))), ((V)",")), (R.T(__uiCanvas_255) ? R.Get(__uiCanvas_255, KG.k__cid) : ((V)0))), ((V)",")), (R.T(uiChanged_3540) ? ((V)1) : ((V)0))), ((V)",")), ((((R.T(gc_3542) && R.T(R.Get(gc_3542, KG.k__cs))) && R.SNe(R.Get(R.Get(gc_3542, KG.k__cs), KG.k_display), ((V)"none"))) && R.T(g_3541)) ? ((V)1) : ((V)0)));
return V.Undef;
}));
#line 1672 "platform"
__evalJSON_392 = R.Ctor(R.Fn("__evalJSON", 1, (V th4392, V src_3548) => {
V _t4395 = default, _t4396 = default;
#line 1672 "platform"
try
{
V r_3549 = default;
#line 1672 "platform"
r_3549 = R.Call(R.Seq(((V)0), GL.c_eval.Get()), V.Undef, src_3548);
#line 1672 "platform"
if ((R.T(r_3549) && R.SEq(((V)R.TypeOf(R.Get(r_3549, KG.k_then))), ((V)"function"))))
{
#line 1672 "platform"
return R.CallM(GL.c_JSON.Get(), KG.k_stringify, ((V)JsObject.New().P(KG.k_pending, V.True)));
}
#line 1672 "platform"
return R.CallM(GL.c_JSON.Get(), KG.k_stringify, ((V)JsObject.New().P(KG.k_ok, V.True).P(KG.k_v, ((r_3549).IsUndef ? V.Null : r_3549))), ((V)R.Fn("", 2, (V _ath4393, V k_3550, V v_3551) => {
return (R.SEq(((V)R.TypeOf(v_3551)), ((V)"function")) ? V.Undef : (R.InstOf(v_3551, Element_109) ? R.Add(R.Add(R.Add(((V)"<"), R.Get(v_3551, KG.k__tag)), (R.T(R.Get(v_3551, KG.k_id)) ? R.Add(((V)"#"), R.Get(v_3551, KG.k_id)) : ((V)""))), ((V)">")) : v_3551));
})));
}
catch (Exception _ex4394)
{
V e_3552 = R.Caught(_ex4394);
#line 1672 "platform"
return R.CallM(GL.c_JSON.Get(), KG.k_stringify, ((V)JsObject.New().P(KG.k_ok, V.False).P(KG.k_err, R.Call(GL.c_String.Get(), V.Undef, (R.T(_t4395 = (R.T(_t4396 = e_3552) ? R.Get(e_3552, KG.k_stack) : _t4396)) ? _t4395 : e_3552)))));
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
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"innerWidth"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4397) => {
#line 8 "platform"
return __vw_3;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 9 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"innerHeight"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4398) => {
#line 9 "platform"
return __vh_4;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 10 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"outerWidth"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4399) => {
#line 10 "platform"
return __vw_3;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 11 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"outerHeight"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4400) => {
#line 11 "platform"
return __vh_4;
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 12 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), ((V)"devicePixelRatio"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th4401) => {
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
R.Set(GL.c_globalThis.Get(), KG.k_scrollTo, ((V)R.Ctor(R.Fn("", 0, (V th4402) => {
return V.Undef;
}))));
#line 13 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_scrollBy, ((V)R.Ctor(R.Fn("", 0, (V th4403) => {
return V.Undef;
}))));
#line 15 "platform"
R.Call(((V)R.Ctor(R.Fn("", 0, (V th4404) => {
V fmt_393 = default;
#line 15 "platform"
fmt_393 = ((V)R.Fn("fmt", 1, (V _ath4405, V a_394) => {
return R.CallM(R.CallM(a_394, KG.k_map, ((V)R.Fn("", 1, (V _ath4406, V x_395) => {
V _t4407 = default;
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
return (R.T(_t4407 = R.Get(x_395, KG.k_stack)) ? _t4407 : R.Call(GL.c_String.Get(), V.Undef, x_395));
}
#line 15 "platform"
try
{
#line 15 "platform"
return R.CallM(GL.c_JSON.Get(), KG.k_stringify, x_395);
}
catch (Exception _ex4408)
{
V e_396 = R.Caught(_ex4408);
#line 15 "platform"
return R.Call(GL.c_String.Get(), V.Undef, x_395);
}
return V.Undef;
}))), KG.k_join, ((V)" "));
}));
#line 16 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_console, ((V)JsObject.New().P(KG.k_log, R.Fn("log", 0, (V _ath4409, V[] args4409) => {
V a_397 = default;
a_397 = R.Rest(args4409, 0);
return R.CallM(__H_1, KG.k_log, ((V)0), R.Call(fmt_393, V.Undef, a_397));
})).P(KG.k_info, R.Fn("info", 0, (V _ath4410, V[] args4410) => {
V a_398 = default;
a_398 = R.Rest(args4410, 0);
return R.CallM(__H_1, KG.k_log, ((V)0), R.Call(fmt_393, V.Undef, a_398));
})).P(KG.k_debug, R.Fn("debug", 0, (V _ath4411) => {
return V.Undef;
})).P(KG.k_warn, R.Fn("warn", 0, (V _ath4412, V[] args4412) => {
V a_399 = default;
a_399 = R.Rest(args4412, 0);
return R.CallM(__H_1, KG.k_log, ((V)1), R.Call(fmt_393, V.Undef, a_399));
})).P(KG.k_error, R.Fn("error", 0, (V _ath4413, V[] args4413) => {
V a_400 = default;
a_400 = R.Rest(args4413, 0);
return R.CallM(__H_1, KG.k_log, ((V)2), R.Call(fmt_393, V.Undef, a_400));
})).P(KG.k_trace, R.Fn("trace", 0, (V _ath4414) => {
return V.Undef;
})).P(KG.k_assert, R.Fn("assert", 1, (V _ath4415, V[] args4415) => {
V c_401 = default;
V a_402 = default;
c_401 = R.Arg(args4415, 0);
a_402 = R.Rest(args4415, 1);
#line 16 "platform"
if (!R.T(c_401))
{
#line 16 "platform"
R.CallM(__H_1, KG.k_log, ((V)2), R.Add(((V)"Assertion failed "), R.Call(fmt_393, V.Undef, a_402)));
}
return V.Undef;
})).P(KG.k_time, R.Fn("time", 0, (V _ath4416) => {
return V.Undef;
})).P(KG.k_timeEnd, R.Fn("timeEnd", 0, (V _ath4417) => {
return V.Undef;
})).P(KG.k_group, R.Fn("group", 0, (V _ath4418) => {
return V.Undef;
})).P(KG.k_groupEnd, R.Fn("groupEnd", 0, (V _ath4419) => {
return V.Undef;
})).P(KG.k_table, R.Fn("table", 0, (V _ath4420, V[] args4420) => {
V a_403 = default;
a_403 = R.Rest(args4420, 0);
return R.CallM(__H_1, KG.k_log, ((V)0), R.Call(fmt_393, V.Undef, a_403));
}))));
return V.Undef;
}))), V.Undef);
#line 18 "platform"
__t0_7 = R.CallM(__H_1, KG.k_now);
#line 19 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_performance, ((V)JsObject.New().P(KG.k_now, R.Fn("now", 0, (V _ath4421) => {
return R.Sub(R.CallM(__H_1, KG.k_now), __t0_7);
})).P(KG.k_timeOrigin, R.CallM(GL.c_Date.Get(), KG.k_now)).P(KG.k_mark, R.Ctor(R.Fn("mark", 0, (V th4422) => {
return V.Undef;
}))).P(KG.k_measure, R.Ctor(R.Fn("measure", 0, (V th4423) => {
return V.Undef;
}))).P(KG.k_getEntriesByName, R.Ctor(R.Fn("getEntriesByName", 0, (V th4424) => {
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
R.Set(GL.c_globalThis.Get(), KG.k_setTimeout, ((V)R.Fn("", 2, (V _ath4425, V[] args4425) => {
V fn_423 = default;
V ms_424 = default;
V a_425 = default;
fn_423 = R.Arg(args4425, 0);
ms_424 = R.Arg(args4425, 1);
a_425 = R.Rest(args4425, 2);
return R.Call(__addTimer_14, V.Undef, fn_423, ms_424, a_425, V.False);
})));
#line 27 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_setInterval, ((V)R.Fn("", 2, (V _ath4426, V[] args4426) => {
V fn_426 = default;
V ms_427 = default;
V a_428 = default;
fn_426 = R.Arg(args4426, 0);
ms_427 = R.Arg(args4426, 1);
a_428 = R.Rest(args4426, 2);
return R.Call(__addTimer_14, V.Undef, fn_426, ms_427, a_428, V.True);
})));
#line 28 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_clearTimeout, R.Set(GL.c_globalThis.Get(), KG.k_clearInterval, ((V)R.Fn("", 1, (V _ath4427, V id_429) => {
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
R.Set(GL.c_globalThis.Get(), KG.k_queueMicrotask, ((V)R.Fn("", 1, (V _ath4428, V fn_431) => {
return R.CallM(R.CallM(GL.c_Promise.Get(), KG.k_resolve), KG.k_then, fn_431);
})));
#line 30 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_requestIdleCallback, ((V)R.Fn("", 1, (V _ath4429, V fn_432) => {
return R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath4430) => {
return R.Call(fn_432, V.Undef, ((V)JsObject.New().P(KG.k_didTimeout, V.False).P(KG.k_timeRemaining, R.Fn("timeRemaining", 0, (V _ath4431) => {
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
R.Set(GL.c_globalThis.Get(), KG.k_requestAnimationFrame, ((V)R.Fn("", 1, (V _ath4432, V fn_437) => {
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
R.Set(GL.c_globalThis.Get(), KG.k_cancelAnimationFrame, ((V)R.Fn("", 1, (V _ath4433, V id_439) => {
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
R.Set(GL.c_globalThis.Get(), KG.k_atob, ((V)R.Ctor(R.Fn("", 1, (V th4434, V s_445) => {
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
R.Set(GL.c_globalThis.Get(), KG.k_btoa, ((V)R.Ctor(R.Fn("", 1, (V th4435, V s_457) => {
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
V _par4436 = V.Undef;
JsFunction _cls4436 = R.Class(R.Fn("TextEncoder", 0, (V th4436, V[] a4436) => V.Undef), _par4436);
R.Method(_cls4436, false, KG.k_encode, R.Fn("encode", 1, (V th4437, V s_464) => {
V out_465 = default;
#line 41 "platform"
s_464 = R.Call(GL.c_String.Get(), V.Undef, s_464);
#line 41 "platform"
out_465 = ((V)R.Arr());
#line 41 "platform"
{
foreach (V _it4438 in R.Iter(s_464))
{
V ch_466 = default;
ch_466 = _it4438;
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
TextEncoder_22 = _cls4436;
}
#line 42 "platform"
{
V _par4439 = V.Undef;
JsFunction _cls4439 = R.Class(R.Fn("TextDecoder", 0, (V th4439, V[] a4439) => V.Undef), _par4439);
R.Method(_cls4439, false, KG.k_decode, R.Fn("decode", 1, (V th4440, V b_468) => {
V _t4441 = default;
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
u_469 = (R.InstOf(b_468, GL.c_Uint8Array.Get()) ? b_468 : R.New(GL.c_Uint8Array.Get(), (R.T(_t4441 = R.Get(b_468, KG.k_buffer)) ? _t4441 : b_468)));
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
TextDecoder_23 = _cls4439;
}
#line 43 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_TextEncoder, TextEncoder_22);
#line 43 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_TextDecoder, TextDecoder_23);
#line 44 "platform"
if (R.SNe(((V)R.TypeOf(GL.c_structuredClone.TypeofGet())), ((V)"function")))
{
#line 44 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_structuredClone, ((V)R.Fn("", 1, (V _ath4442, V v_473) => {
return ((v_473).IsUndef ? V.Undef : R.CallM(GL.c_JSON.Get(), KG.k_parse, R.CallM(GL.c_JSON.Get(), KG.k_stringify, v_473)));
})));
}
#line 46 "platform"
{
V _par4443 = V.Undef;
JsFunction _cls4443 = R.Class(R.Fn("Blob", 2, (V th4444, V[] args4444) => {
V _t4445 = default, _t4446 = default, _t4448 = default;
V parts_474 = default;
V opt_475 = default;
V bufs_476 = default;
V n_477 = default;
V all_478 = default;
V o_479 = default;
parts_474 = R.Arg(args4444, 0);
opt_475 = R.Arg(args4444, 1);
#line 46 "platform"
R.Set(th4444, KG.k_type, (R.T(_t4445 = (R.T(_t4446 = opt_475) ? R.Get(opt_475, KG.k_type) : _t4446)) ? _t4445 : ((V)"")));
#line 46 "platform"
bufs_476 = ((V)R.Arr());
#line 46 "platform"
n_477 = ((V)0);
#line 46 "platform"
{
foreach (V _it4447 in R.Iter((R.T(_t4448 = parts_474) ? _t4448 : ((V)R.Arr()))))
{
V p_480 = default;
p_480 = _it4447;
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
foreach (V _it4449 in R.Iter(bufs_476))
{
V u_482 = default;
u_482 = _it4449;
{
#line 46 "platform"
R.CallM(all_478, KG.k_set, u_482, o_479);
#line 46 "platform"
o_479 = R.Add(o_479, R.Get(u_482, KG.k_length));
}
}
}
#line 46 "platform"
R.Set(th4444, KG.k__u, all_478);
#line 46 "platform"
R.Set(th4444, KG.k_size, n_477);
return V.Undef;
}), _par4443);
R.Method(_cls4443, false, KG.k_arrayBuffer, R.Fn("arrayBuffer", 0, (V th4450) => {
#line 47 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, R.Get(R.CallM(R.Get(th4450, KG.k__u), KG.k_slice), KG.k_buffer));
return V.Undef;
}));
R.Method(_cls4443, false, KG.k_text, R.Fn("text", 0, (V th4451) => {
#line 47 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, R.CallM(R.New(TextDecoder_23), KG.k_decode, R.Get(th4451, KG.k__u)));
return V.Undef;
}));
R.Method(_cls4443, false, KG.k_slice, R.Fn("slice", 3, (V th4452, V a_483, V b_484, V t_485) => {
V _t4453 = default;
V x_486 = default;
#line 47 "platform"
x_486 = R.New(Blob_24, ((V)R.Arr()), ((V)JsObject.New().P(KG.k_type, (R.T(_t4453 = t_485) ? _t4453 : R.Get(th4452, KG.k_type)))));
#line 47 "platform"
R.Set(x_486, KG.k__u, R.CallM(R.Get(th4452, KG.k__u), KG.k_slice, a_483, b_484));
#line 47 "platform"
R.Set(x_486, KG.k_size, R.Get(R.Get(x_486, KG.k__u), KG.k_length));
#line 47 "platform"
return x_486;
return V.Undef;
}));
Blob_24 = _cls4443;
}
#line 48 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_Blob, Blob_24);
#line 48 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_File, ((Func<V>)(() => { V _par4456 = Blob_24; JsFunction _cls4456 = R.Class(R.Fn("File", 3, (V th4457, V[] args4457) => {
V p_488 = default;
V name_489 = default;
V o_490 = default;
p_488 = R.Arg(args4457, 0);
name_489 = R.Arg(args4457, 1);
o_490 = R.Arg(args4457, 2);
#line 48 "platform"
R.SuperCall(_par4456, th4457, p_488, o_490);
#line 48 "platform"
R.Set(th4457, KG.k_name, name_489);
return V.Undef;
}), _par4456); _t4454 = _cls4456; _t4455 = _cls4456; return _t4455; }))());
#line 49 "platform"
__blobUrls_25 = R.New(GL.c_Map.Get());
#line 49 "platform"
__blobSeq_26 = ((V)1);
#line 50 "platform"
{
V _par4458 = V.Undef;
JsFunction _cls4458 = R.Class(R.Fn("URLImpl", 2, (V th4459, V[] args4459) => {
V _t4460 = default, _t4461 = default, _t4462 = default, _t4463 = default, _t4464 = default, _t4465 = default;
V u_491 = default;
V base_492 = default;
V m_493 = default;
u_491 = R.Arg(args4459, 0);
base_492 = R.Arg(args4459, 1);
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
R.Set(th4459, KG.k_href, u_491);
#line 50 "platform"
m_493 = R.CallM(((V)R.Re("^([a-z][a-z0-9+.-]*:)(\\/\\/([^/?#]*))?([^?#]*)(\\?[^#]*)?(#.*)?$", "i")), KG.k_exec, u_491);
#line 50 "platform"
if (!R.T(m_493))
{
#line 50 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"Invalid URL")));
}
#line 50 "platform"
R.Set(th4459, KG.k_protocol, R.GetI(m_493, ((V)1)));
#line 50 "platform"
R.Set(th4459, KG.k_host, (R.T(_t4460 = R.GetI(m_493, ((V)3))) ? _t4460 : ((V)"")));
#line 50 "platform"
R.Set(th4459, KG.k_hostname, R.CallM(R.Get(th4459, KG.k_host), KG.k_replace, ((V)R.Re(":\\d+$", "")), ((V)"")));
#line 50 "platform"
R.Set(th4459, KG.k_port, (R.T(_t4461 = R.GetI((R.T(_t4462 = R.CallM(((V)R.Re(":(\\d+)$", "")), KG.k_exec, R.Get(th4459, KG.k_host))) ? _t4462 : ((V)R.Arr())), ((V)1))) ? _t4461 : ((V)"")));
#line 50 "platform"
R.Set(th4459, KG.k_pathname, (R.T(_t4463 = R.GetI(m_493, ((V)4))) ? _t4463 : ((V)"/")));
#line 50 "platform"
R.Set(th4459, KG.k_search, (R.T(_t4464 = R.GetI(m_493, ((V)5))) ? _t4464 : ((V)"")));
#line 50 "platform"
R.Set(th4459, KG.k_hash, (R.T(_t4465 = R.GetI(m_493, ((V)6))) ? _t4465 : ((V)"")));
#line 50 "platform"
R.Set(th4459, KG.k_origin, (R.SEq(R.Get(th4459, KG.k_protocol), ((V)"file:")) ? ((V)"null") : R.Add(R.Add(R.Get(th4459, KG.k_protocol), ((V)"//")), R.Get(th4459, KG.k_host))));
#line 50 "platform"
R.Set(th4459, KG.k_searchParams, R.New(URLSearchParams_28, R.Get(th4459, KG.k_search)));
return V.Undef;
}), _par4458);
R.Method(_cls4458, false, KG.k_toString, R.Fn("toString", 0, (V th4466) => {
#line 50 "platform"
return R.Get(th4466, KG.k_href);
return V.Undef;
}));
R.Method(_cls4458, true, KG.k_createObjectURL, R.Fn("createObjectURL", 1, (V th4467, V b_495) => {
V id_496 = default;
#line 51 "platform"
id_496 = R.Add(((V)"blob:ww/"), R.PostInc(ref __blobSeq_26, 1));
#line 51 "platform"
R.CallM(__blobUrls_25, KG.k_set, id_496, b_495);
#line 51 "platform"
return id_496;
return V.Undef;
}));
R.Method(_cls4458, true, KG.k_revokeObjectURL, R.Fn("revokeObjectURL", 1, (V th4468, V id_497) => {
#line 51 "platform"
R.CallM(__blobUrls_25, KG.k_delete, id_497);
return V.Undef;
}));
URLImpl_27 = _cls4458;
}
#line 52 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_URL, URLImpl_27);
#line 52 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_webkitURL, URLImpl_27);
#line 53 "platform"
{
V _par4469 = V.Undef;
JsFunction _cls4469 = R.Class(R.Fn("URLSearchParams", 1, (V th4470, V[] args4470) => {
V _t4471 = default;
V s_498 = default;
s_498 = R.Arg(args4470, 0);
#line 53 "platform"
R.Set(th4470, KG.k__p, ((V)R.Arr()));
#line 53 "platform"
s_498 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, (R.T(_t4471 = s_498) ? _t4471 : ((V)""))), KG.k_replace, ((V)R.Re("^\\?", "")), ((V)""));
#line 53 "platform"
if (R.T(s_498))
{
#line 53 "platform"
{
foreach (V _it4472 in R.Iter(R.CallM(s_498, KG.k_split, ((V)"&"))))
{
V kv_499 = default;
kv_499 = _it4472;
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
R.CallM(R.Get(th4470, KG.k__p), KG.k_push, ((V)R.Arr(R.Call(GL.c_decodeURIComponent.Get(), V.Undef, R.CallM(k_501, KG.k_replace, ((V)R.Re("\\+", "g")), ((V)" "))), R.Call(GL.c_decodeURIComponent.Get(), V.Undef, R.CallM(v_502, KG.k_replace, ((V)R.Re("\\+", "g")), ((V)" "))))));
}
}
}
}
return V.Undef;
}), _par4469);
R.Method(_cls4469, false, KG.k_get, R.Fn("get", 1, (V th4473, V k_503) => {
V e_504 = default;
#line 53 "platform"
e_504 = R.CallM(R.Get(th4473, KG.k__p), KG.k_find, ((V)R.Fn("", 1, (V _ath4474, V x_505) => {
return V.Bool(R.SEq(R.GetI(x_505, ((V)0)), k_503));
})));
#line 53 "platform"
return (R.T(e_504) ? R.GetI(e_504, ((V)1)) : V.Null);
return V.Undef;
}));
R.Method(_cls4469, false, KG.k_has, R.Fn("has", 1, (V th4475, V k_506) => {
#line 53 "platform"
return R.CallM(R.Get(th4475, KG.k__p), KG.k_some, ((V)R.Fn("", 1, (V _ath4476, V x_507) => {
return V.Bool(R.SEq(R.GetI(x_507, ((V)0)), k_506));
})));
return V.Undef;
}));
R.Method(_cls4469, false, KG.k_set, R.Fn("set", 2, (V th4477, V k_508, V v_509) => {
#line 53 "platform"
R.CallM(th4477, KG.k_delete, k_508);
#line 53 "platform"
R.CallM(R.Get(th4477, KG.k__p), KG.k_push, ((V)R.Arr(k_508, R.Call(GL.c_String.Get(), V.Undef, v_509))));
return V.Undef;
}));
R.Method(_cls4469, false, KG.k_append, R.Fn("append", 2, (V th4478, V k_510, V v_511) => {
#line 53 "platform"
R.CallM(R.Get(th4478, KG.k__p), KG.k_push, ((V)R.Arr(k_510, R.Call(GL.c_String.Get(), V.Undef, v_511))));
return V.Undef;
}));
R.Method(_cls4469, false, KG.k_delete, R.Fn("delete", 1, (V th4479, V k_512) => {
#line 53 "platform"
R.Set(th4479, KG.k__p, R.CallM(R.Get(th4479, KG.k__p), KG.k_filter, ((V)R.Fn("", 1, (V _ath4480, V x_513) => {
return V.Bool(R.SNe(R.GetI(x_513, ((V)0)), k_512));
}))));
return V.Undef;
}));
R.Method(_cls4469, false, KG.k_toString, R.Fn("toString", 0, (V th4481) => {
#line 53 "platform"
return R.CallM(R.CallM(R.Get(th4481, KG.k__p), KG.k_map, ((V)R.Fn("", 1, (V _ath4482, V[] args4482) => {
V _t4484 = default, _t4485 = default;
V k_514 = default;
V v_515 = default;
var _a4483 = R.ToArr(R.Arg(args4482, 0));
_t4484 = _a4483.At(0);
k_514 = _t4484;
_t4485 = _a4483.At(1);
v_515 = _t4485;
return R.Add(R.Add(R.Call(GL.c_encodeURIComponent.Get(), V.Undef, k_514), ((V)"=")), R.Call(GL.c_encodeURIComponent.Get(), V.Undef, v_515));
}))), KG.k_join, ((V)"&"));
return V.Undef;
}));
R.Method(_cls4469, false, KG.k_forEach, R.Fn("forEach", 1, (V th4486, V f_516) => {
V _t4489 = default, _t4490 = default;
#line 53 "platform"
{
foreach (V _it4487 in R.Iter(R.Get(th4486, KG.k__p)))
{
V k_517 = default;
V v_518 = default;
var _a4488 = R.ToArr(_it4487);
_t4489 = _a4488.At(0);
k_517 = _t4489;
_t4490 = _a4488.At(1);
v_518 = _t4490;
{
#line 53 "platform"
R.Call(f_516, V.Undef, v_518, k_517, th4486);
}
}
}
return V.Undef;
}));
URLSearchParams_28 = _cls4469;
}
#line 54 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_URLSearchParams, URLSearchParams_28);
#line 56 "platform"
{
V _par4491 = V.Undef;
JsFunction _cls4491 = R.Class(R.Fn("Storage", 1, (V th4492, V[] args4492) => {
V _t4493 = default;
V persist_519 = default;
persist_519 = R.Arg(args4492, 0);
#line 56 "platform"
R.Set(th4492, KG.k__m, R.New(GL.c_Map.Get()));
#line 56 "platform"
R.Set(th4492, KG.k__persist, persist_519);
#line 56 "platform"
if (R.T(persist_519))
{
#line 56 "platform"
try
{
V all_520 = default;
#line 56 "platform"
all_520 = R.CallM(GL.c_JSON.Get(), KG.k_parse, (R.T(_t4493 = R.CallM(__H_1, KG.k_storeLoad)) ? _t4493 : ((V)"{}")));
#line 56 "platform"
{
foreach (V _it4494 in R.ForIn(all_520))
{
V k_521 = default;
k_521 = _it4494;
{
#line 56 "platform"
R.CallM(R.Get(th4492, KG.k__m), KG.k_set, k_521, R.Call(GL.c_String.Get(), V.Undef, R.GetI(all_520, k_521)));
}
}
}
}
catch (Exception _ex4495)
{
V e_522 = R.Caught(_ex4495);
#line 56 "platform"
R.CallM(__H_1, KG.k_log, ((V)2), R.Add(((V)"storage load failed "), e_522));
}
}
return V.Undef;
}), _par4491);
R.Getter(_cls4491, false, KG.k_length, R.Fn("get length", 0, (V th4496) => {
#line 57 "platform"
return R.Get(R.Get(th4496, KG.k__m), KG.k_size);
return V.Undef;
}));
R.Method(_cls4491, false, KG.k_key, R.Fn("key", 1, (V th4497, V i_523) => {
V _t4498 = default;
#line 57 "platform"
return ((_t4498 = R.GetI(((V)R.ArrSpread(R.Sp(R.CallM(R.Get(th4497, KG.k__m), KG.k_keys)))), i_523)).IsNullish ? V.Null : _t4498);
return V.Undef;
}));
R.Method(_cls4491, false, KG.k_getItem, R.Fn("getItem", 1, (V th4499, V k_524) => {
#line 57 "platform"
k_524 = R.Call(GL.c_String.Get(), V.Undef, k_524);
#line 57 "platform"
return (R.T(R.CallM(R.Get(th4499, KG.k__m), KG.k_has, k_524)) ? R.CallM(R.Get(th4499, KG.k__m), KG.k_get, k_524) : V.Null);
return V.Undef;
}));
R.Method(_cls4491, false, KG.k_setItem, R.Fn("setItem", 2, (V th4500, V k_525, V v_526) => {
#line 58 "platform"
k_525 = R.Call(GL.c_String.Get(), V.Undef, k_525);
#line 58 "platform"
v_526 = R.Call(GL.c_String.Get(), V.Undef, v_526);
#line 58 "platform"
R.CallM(R.Get(th4500, KG.k__m), KG.k_set, k_525, v_526);
#line 58 "platform"
if (R.T(R.Get(th4500, KG.k__persist)))
{
#line 58 "platform"
R.CallM(__H_1, KG.k_storeSet, k_525, v_526);
}
return V.Undef;
}));
R.Method(_cls4491, false, KG.k_removeItem, R.Fn("removeItem", 1, (V th4501, V k_527) => {
#line 58 "platform"
k_527 = R.Call(GL.c_String.Get(), V.Undef, k_527);
#line 58 "platform"
R.CallM(R.Get(th4501, KG.k__m), KG.k_delete, k_527);
#line 58 "platform"
if (R.T(R.Get(th4501, KG.k__persist)))
{
#line 58 "platform"
R.CallM(__H_1, KG.k_storeRemove, k_527);
}
return V.Undef;
}));
R.Method(_cls4491, false, KG.k_clear, R.Fn("clear", 0, (V th4502) => {
#line 58 "platform"
{
foreach (V _it4503 in R.Iter(((V)R.ArrSpread(R.Sp(R.CallM(R.Get(th4502, KG.k__m), KG.k_keys))))))
{
V k_528 = default;
k_528 = _it4503;
{
#line 58 "platform"
R.CallM(th4502, KG.k_removeItem, k_528);
}
}
}
return V.Undef;
}));
Storage_29 = _cls4491;
}
#line 59 "platform"
__storageProxy_30 = ((V)R.Fn("__storageProxy", 1, (V _ath4504, V s_529) => {
return R.New(GL.c_Proxy.Get(), s_529, ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 2, (V th4505, V t_530, V k_531) => {
V _t4506 = default;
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
return ((_t4506 = R.CallM(t_530, KG.k_getItem, k_531)).IsNullish ? V.Undef : _t4506);
}
#line 59 "platform"
return V.Undef;
return V.Undef;
}))).P(KG.k_set, R.Ctor(R.Fn("set", 3, (V th4507, V t_532, V k_533, V v_534) => {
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
}))).P(KG.k_deleteProperty, R.Ctor(R.Fn("deleteProperty", 2, (V th4508, V t_535, V k_536) => {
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
R.Set(GL.c_globalThis.Get(), KG.k_navigator, ((V)JsObject.New().P(KG.k_userAgent, ((V)"Mozilla/5.0 (Linux; Android 13; WindupWonderland) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Mobile Safari/537.36 WWUnity")).P(KG.k_platform, ((V)"Linux armv8l")).P(KG.k_language, ((V)"ru-RU")).P(KG.k_languages, ((V)R.Arr(((V)"ru-RU"), ((V)"ru")))).P(KG.k_onLine, V.True).P(KG.k_cookieEnabled, V.False).P(KG.k_hardwareConcurrency, ((V)4)).P(KG.k_deviceMemory, ((V)4)).PG(KG.k_webdriver, R.Ctor(R.Fn("get", 0, (V th4509) => {
#line 64 "platform"
return __isTest_31;
return V.Undef;
}))).PG(KG.k_maxTouchPoints, R.Ctor(R.Fn("get", 0, (V th4510) => {
#line 64 "platform"
return (R.T(R.CallM(__H_1, KG.k_touchSupported)) ? ((V)5) : ((V)0));
return V.Undef;
}))).P(KG.k_vibrate, R.Ctor(R.Fn("vibrate", 1, (V th4511, V p_537) => {
V _t4513 = default;
#line 64 "platform"
try
{
#line 64 "platform"
R.CallM(__H_1, KG.k_vibrate, (R.T(R.CallM(GL.c_Array.Get(), KG.k_isArray, p_537)) ? R.CallM(p_537, KG.k_reduce, ((V)R.Fn("", 3, (V _ath4512, V a_538, V b_539, V i_540) => {
return (R.T(R.Mod(i_540, ((V)2))) ? a_538 : R.Add(a_538, b_539));
})), ((V)0)) : (R.T(_t4513 = R.Pos(p_537)) ? _t4513 : ((V)0))));
}
catch (Exception _ex4514)
{
V e_541 = R.Caught(_ex4514);
}
#line 64 "platform"
return V.True;
return V.Undef;
}))).P(KG.k_clipboard, ((V)JsObject.New().P(KG.k_writeText, R.Fn("writeText", 1, (V _ath4515, V t_542) => {
#line 65 "platform"
R.CallM(__H_1, KG.k_clipboardSet, R.Call(GL.c_String.Get(), V.Undef, t_542));
#line 65 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
})).P(KG.k_readText, R.Fn("readText", 0, (V _ath4516) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, R.CallM(__H_1, KG.k_clipboardGet));
})))).P(KG.k_getGamepads, R.Fn("getGamepads", 0, (V _ath4517) => {
return ((V)R.Arr());
})).P(KG.k_sendBeacon, R.Fn("sendBeacon", 0, (V _ath4518) => {
return V.False;
})).P(KG.k_wakeLock, ((V)JsObject.New().P(KG.k_request, R.Fn("request", 0, (V _ath4519) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, ((V)JsObject.New().P(KG.k_release, R.Fn("release", 0, (V _ath4520) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
}))));
}))))));
#line 67 "platform"
__locHref_32 = ((V)"file:///android_asset/index.html");
#line 68 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_location, ((V)JsObject.New().PG(KG.k_href, R.Ctor(R.Fn("get", 0, (V th4521) => {
#line 68 "platform"
return __locHref_32;
return V.Undef;
}))).PS(KG.k_href, R.Ctor(R.Fn("set", 1, (V th4522, V v_543) => {
#line 68 "platform"
R.CallM(__H_1, KG.k_log, ((V)1), R.Add(((V)"navigation ignored: "), v_543));
return V.Undef;
}))).P(KG.k_protocol, ((V)"file:")).P(KG.k_host, ((V)"")).P(KG.k_hostname, ((V)"")).P(KG.k_port, ((V)"")).P(KG.k_pathname, ((V)"/android_asset/index.html")).PG(KG.k_search, R.Ctor(R.Fn("get", 0, (V th4523) => {
V i_544 = default;
#line 68 "platform"
i_544 = R.CallM(__locHref_32, KG.k_indexOf, ((V)"?"));
#line 68 "platform"
return (R.Lt(i_544, ((V)0)) ? ((V)"") : R.CallM(R.CallM(__locHref_32, KG.k_slice, i_544), KG.k_replace, ((V)R.Re("#.*", "")), ((V)"")));
return V.Undef;
}))).P(KG.k_hash, ((V)"")).P(KG.k_origin, ((V)"null")).P(KG.k_reload, R.Ctor(R.Fn("reload", 0, (V th4524) => {
#line 68 "platform"
R.CallM(__H_1, KG.k_reload);
return V.Undef;
}))).P(KG.k_assign, R.Ctor(R.Fn("assign", 0, (V th4525) => {
return V.Undef;
}))).P(KG.k_replace, R.Ctor(R.Fn("replace", 0, (V th4526) => {
return V.Undef;
}))).P(KG.k_toString, R.Ctor(R.Fn("toString", 0, (V th4527) => {
#line 68 "platform"
return __locHref_32;
return V.Undef;
})))));
#line 69 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_history, ((V)JsObject.New().P(KG.k_length, ((V)1)).P(KG.k_state, V.Null).P(KG.k_pushState, R.Ctor(R.Fn("pushState", 0, (V th4528) => {
return V.Undef;
}))).P(KG.k_replaceState, R.Ctor(R.Fn("replaceState", 0, (V th4529) => {
return V.Undef;
}))).P(KG.k_back, R.Ctor(R.Fn("back", 0, (V th4530) => {
return V.Undef;
}))).P(KG.k_forward, R.Ctor(R.Fn("forward", 0, (V th4531) => {
return V.Undef;
}))).P(KG.k_go, R.Ctor(R.Fn("go", 0, (V th4532) => {
return V.Undef;
})))));
#line 70 "platform"
__orient_33 = ((V)JsObject.New().P(KG.k_type, ((V)"landscape-primary")).P(KG.k_angle, ((V)90)).P(KG.k_lock, R.Fn("lock", 0, (V _ath4533) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
})).P(KG.k_unlock, R.Ctor(R.Fn("unlock", 0, (V th4534) => {
return V.Undef;
}))).P(KG.k_addEventListener, R.Ctor(R.Fn("addEventListener", 0, (V th4535) => {
return V.Undef;
}))).P(KG.k_removeEventListener, R.Ctor(R.Fn("removeEventListener", 0, (V th4536) => {
return V.Undef;
}))));
#line 71 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_screen, ((V)JsObject.New().PG(KG.k_width, R.Ctor(R.Fn("get", 0, (V th4537) => {
#line 71 "platform"
return __vw_3;
return V.Undef;
}))).PG(KG.k_height, R.Ctor(R.Fn("get", 0, (V th4538) => {
#line 71 "platform"
return __vh_4;
return V.Undef;
}))).PG(KG.k_availWidth, R.Ctor(R.Fn("get", 0, (V th4539) => {
#line 71 "platform"
return __vw_3;
return V.Undef;
}))).PG(KG.k_availHeight, R.Ctor(R.Fn("get", 0, (V th4540) => {
#line 71 "platform"
return __vh_4;
return V.Undef;
}))).P(KG.k_colorDepth, ((V)24)).P(KG.k_pixelDepth, ((V)24)).P(KG.k_orientation, __orient_33)));
#line 73 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_crypto, ((V)JsObject.New().P(KG.k_getRandomValues, R.Ctor(R.Fn("getRandomValues", 1, (V th4541, V a_545) => {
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
}))).P(KG.k_randomUUID, R.Ctor(R.Fn("randomUUID", 0, (V th4542) => {
V a_549 = default;
V h_550 = default;
#line 73 "platform"
a_549 = R.CallM(GL.c_crypto.Get(), KG.k_getRandomValues, R.New(GL.c_Uint8Array.Get(), ((V)16)));
#line 73 "platform"
R.SetI(a_549, ((V)6), R.BitOr(R.BitAnd(R.GetI(a_549, ((V)6)), ((V)15)), ((V)64)));
#line 73 "platform"
R.SetI(a_549, ((V)8), R.BitOr(R.BitAnd(R.GetI(a_549, ((V)8)), ((V)63)), ((V)128)));
#line 73 "platform"
h_550 = R.CallM(R.CallM(((V)R.ArrSpread(R.Sp(a_549))), KG.k_map, ((V)R.Fn("", 1, (V _ath4543, V x_551) => {
return R.CallM(R.CallM(x_551, KG.k_toString, ((V)16)), KG.k_padStart, ((V)2), ((V)"0"));
}))), KG.k_join, ((V)""));
#line 73 "platform"
return R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.Add(R.CallM(h_550, KG.k_slice, ((V)0), ((V)8)), ((V)"-")), R.CallM(h_550, KG.k_slice, ((V)8), ((V)12))), ((V)"-")), R.CallM(h_550, KG.k_slice, ((V)12), ((V)16))), ((V)"-")), R.CallM(h_550, KG.k_slice, ((V)16), ((V)20))), ((V)"-")), R.CallM(h_550, KG.k_slice, ((V)20)));
return V.Undef;
})))));
#line 75 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_matchMedia, ((V)R.Fn("", 1, (V _ath4544, V q_552) => {
V mq_553 = default;
#line 75 "platform"
mq_553 = ((V)JsObject.New().P(KG.k_media, q_552).PG(KG.k_matches, R.Ctor(R.Fn("get", 0, (V th4545) => {
#line 75 "platform"
return (R.T(__evalMedia_169) ? R.Call(__evalMedia_169, V.Undef, q_552) : V.False);
return V.Undef;
}))).P(KG.k_onchange, V.Null).P(KG.k_addListener, R.Ctor(R.Fn("addListener", 0, (V th4546) => {
return V.Undef;
}))).P(KG.k_removeListener, R.Ctor(R.Fn("removeListener", 0, (V th4547) => {
return V.Undef;
}))).P(KG.k_addEventListener, R.Ctor(R.Fn("addEventListener", 0, (V th4548) => {
return V.Undef;
}))).P(KG.k_removeEventListener, R.Ctor(R.Fn("removeEventListener", 0, (V th4549) => {
return V.Undef;
}))));
#line 75 "platform"
return mq_553;
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_alert, ((V)R.Fn("", 1, (V _ath4550, V m_554) => {
return R.CallM(__H_1, KG.k_log, ((V)1), R.Add(((V)"alert: "), m_554));
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_confirm, ((V)R.Fn("", 1, (V _ath4551, V m_555) => {
#line 77 "platform"
R.CallM(__H_1, KG.k_log, ((V)1), R.Add(((V)"confirm: "), m_555));
#line 77 "platform"
return V.True;
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_prompt, ((V)R.Fn("", 0, (V _ath4552) => {
return V.Null;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_open, ((V)R.Fn("", 0, (V _ath4553) => {
return V.Null;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_close, ((V)R.Fn("", 0, (V _ath4554) => {
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_focus, ((V)R.Fn("", 0, (V _ath4555) => {
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_blur, ((V)R.Fn("", 0, (V _ath4556) => {
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_print, ((V)R.Fn("", 0, (V _ath4557) => {
return V.Undef;
})));
#line 77 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_stop, ((V)R.Fn("", 0, (V _ath4558) => {
return V.Undef;
})));
#line 78 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_getSelection, ((V)R.Fn("", 0, (V _ath4559) => {
return ((V)JsObject.New().P(KG.k_removeAllRanges, R.Ctor(R.Fn("removeAllRanges", 0, (V th4560) => {
return V.Undef;
}))).P(KG.k_addRange, R.Ctor(R.Fn("addRange", 0, (V th4561) => {
return V.Undef;
}))).P(KG.k_toString, R.Fn("toString", 0, (V _ath4562) => {
return ((V)"");
})).P(KG.k_rangeCount, ((V)0)));
})));
#line 79 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_ResizeObserver, ((Func<V>)(() => { V _par4564 = V.Undef; JsFunction _cls4564 = R.Class(R.Fn("", 1, (V th4565, V[] args4565) => {
V cb_556 = default;
cb_556 = R.Arg(args4565, 0);
#line 79 "platform"
R.Set(th4565, KG.k_cb, cb_556);
return V.Undef;
}), _par4564); R.Method(_cls4564, false, KG.k_observe, R.Fn("observe", 0, (V th4566) => {
return V.Undef;
})); R.Method(_cls4564, false, KG.k_unobserve, R.Fn("unobserve", 0, (V th4567) => {
return V.Undef;
})); R.Method(_cls4564, false, KG.k_disconnect, R.Fn("disconnect", 0, (V th4568) => {
return V.Undef;
})); _t4563 = _cls4564; return _t4563; }))());
#line 80 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_MutationObserver, ((Func<V>)(() => { V _par4570 = V.Undef; JsFunction _cls4570 = R.Class(R.Fn("", 1, (V th4571, V[] args4571) => {
V cb_557 = default;
cb_557 = R.Arg(args4571, 0);
#line 80 "platform"
R.Set(th4571, KG.k_cb, cb_557);
return V.Undef;
}), _par4570); R.Method(_cls4570, false, KG.k_observe, R.Fn("observe", 0, (V th4572) => {
return V.Undef;
})); R.Method(_cls4570, false, KG.k_disconnect, R.Fn("disconnect", 0, (V th4573) => {
return V.Undef;
})); R.Method(_cls4570, false, KG.k_takeRecords, R.Fn("takeRecords", 0, (V th4574) => {
#line 80 "platform"
return ((V)R.Arr());
return V.Undef;
})); _t4569 = _cls4570; return _t4569; }))());
#line 81 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_IntersectionObserver, ((Func<V>)(() => { V _par4576 = V.Undef; JsFunction _cls4576 = R.Class(R.Fn("", 1, (V th4577, V[] args4577) => {
V cb_558 = default;
cb_558 = R.Arg(args4577, 0);
#line 81 "platform"
R.Set(th4577, KG.k_cb, cb_558);
return V.Undef;
}), _par4576); R.Method(_cls4576, false, KG.k_observe, R.Fn("observe", 0, (V th4578) => {
return V.Undef;
})); R.Method(_cls4576, false, KG.k_unobserve, R.Fn("unobserve", 0, (V th4579) => {
return V.Undef;
})); R.Method(_cls4576, false, KG.k_disconnect, R.Fn("disconnect", 0, (V th4580) => {
return V.Undef;
})); _t4575 = _cls4576; return _t4575; }))());
#line 82 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_fetch, ((V)R.Fn("", 1, (V _ath4581, V u_559) => {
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
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, ((V)JsObject.New().P(KG.k_ok, V.True).P(KG.k_status, ((V)200)).P(KG.k_text, R.Fn("text", 0, (V _ath4582) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, s_560);
})).P(KG.k_json, R.Fn("json", 0, (V _ath4583) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, R.CallM(GL.c_JSON.Get(), KG.k_parse, s_560));
}))));
}
catch (Exception _ex4584)
{
V e_561 = R.Caught(_ex4584);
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
__canvasFree_52 = (R.SNe(((V)R.TypeOf(GL.c_FinalizationRegistry.TypeofGet())), ((V)"undefined")) ? R.New(GL.c_FinalizationRegistry.Get(), ((V)R.Fn("", 1, (V _ath4585, V id_608) => {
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
V _par4586 = V.Undef;
JsFunction _cls4586 = R.Class(R.Fn("CanvasGradient", 2, (V th4587, V[] args4587) => {
V type_609 = default;
V args_610 = default;
type_609 = R.Arg(args4587, 0);
args_610 = R.Arg(args4587, 1);
#line 149 "platform"
R.Set(th4587, KG.k__id, R.PostInc(ref __gradSeq_58, 1));
#line 149 "platform"
R.Set(th4587, KG.k__type, type_609);
#line 149 "platform"
R.Set(th4587, KG.k__args, args_610);
#line 149 "platform"
R.Set(th4587, KG.k__stops, ((V)R.Arr()));
#line 149 "platform"
R.Set(th4587, KG.k__dirty, V.True);
return V.Undef;
}), _par4586);
R.Method(_cls4586, false, KG.k_addColorStop, R.Fn("addColorStop", 2, (V th4588, V off_611, V col_612) => {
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
R.CallM(R.Get(th4588, KG.k__stops), KG.k_push, ((V)R.Arr(off_611, c_613)));
#line 150 "platform"
R.Set(th4588, KG.k__dirty, V.True);
return V.Undef;
}));
R.Method(_cls4586, false, KG.k__emit, R.Fn("_emit", 0, (V th4589) => {
V _t4591 = default;
V st_614 = default;
V a_615 = default;
#line 151 "platform"
if (!R.T(R.Get(th4589, KG.k__dirty)))
{
#line 151 "platform"
return V.Undef;
}
#line 151 "platform"
R.Set(th4589, KG.k__dirty, V.False);
#line 151 "platform"
st_614 = R.CallM(R.CallM(R.Get(th4589, KG.k__stops), KG.k_slice), KG.k_sort, ((V)R.Fn("", 2, (V _ath4590, V a_616, V b_617) => {
return R.Sub(R.GetI(a_616, ((V)0)), R.GetI(b_617, ((V)0)));
})));
#line 152 "platform"
a_615 = R.Get(th4589, KG.k__args);
#line 152 "platform"
R.Call(__grow_47, V.Undef, R.Add(((V)10), R.Mul(R.Get(st_614, KG.k_length), ((V)5))));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_GRAD));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th4589, KG.k__id));
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th4589, KG.k__type));
#line 152 "platform"
{
V i_618 = default;
i_618 = ((V)0);
for (; R.Lt(i_618, ((V)6)); R.PostInc(ref i_618, 1))
{
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(_t4591 = R.GetI(a_615, i_618)) ? _t4591 : ((V)0)));
}
}
#line 152 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(st_614, KG.k_length));
#line 152 "platform"
{
foreach (V _it4592 in R.Iter(st_614))
{
V s_619 = default;
s_619 = _it4592;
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
CanvasGradient_59 = _cls4586;
}
#line 154 "platform"
__patSeq_60 = ((V)1);
#line 155 "platform"
{
V _par4593 = V.Undef;
JsFunction _cls4593 = R.Class(R.Fn("CanvasPattern", 2, (V th4594, V[] args4594) => {
V _t4595 = default, _t4596 = default;
V src_620 = default;
V rep_621 = default;
src_620 = R.Arg(args4594, 0);
rep_621 = R.Arg(args4594, 1);
#line 155 "platform"
R.Set(th4594, KG.k__id, R.PostInc(ref __patSeq_60, 1));
#line 155 "platform"
R.Set(th4594, KG.k__src, src_620);
#line 155 "platform"
R.Set(th4594, KG.k__rep, (R.T(_t4595 = R.GetI(((V)JsObject.New().P(KG.k_repeat, ((V)0)).P(KG.k919_repeat_u2dx, ((V)1)).P(KG.k920_repeat_u2dy, ((V)2)).P(KG.k921_no_u2drepeat, ((V)3))), (R.T(_t4596 = rep_621) ? _t4596 : ((V)"repeat")))) ? _t4595 : ((V)0)));
#line 155 "platform"
R.Set(th4594, KG.k__sent, V.False);
return V.Undef;
}), _par4593);
R.Method(_cls4593, false, KG.k__emit, R.Fn("_emit", 0, (V th4597) => {
#line 156 "platform"
if (R.T(R.Get(th4597, KG.k__sent)))
{
#line 156 "platform"
return V.Undef;
}
#line 156 "platform"
R.Set(th4597, KG.k__sent, V.True);
#line 156 "platform"
R.Call(__grow_47, V.Undef, ((V)4));
#line 156 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_PAT));
#line 156 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th4597, KG.k__id));
#line 156 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(R.Get(th4597, KG.k__src), KG.k__cid));
#line 156 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th4597, KG.k__rep));
return V.Undef;
}));
R.Method(_cls4593, false, KG.k_setTransform, R.Fn("setTransform", 0, (V th4598) => {
return V.Undef;
}));
CanvasPattern_61 = _cls4593;
}
#line 158 "platform"
{
V _par4599 = V.Undef;
JsFunction _cls4599 = R.Class(R.Fn("TextMetrics", 7, (V th4600, V[] args4600) => {
V w_622 = default;
V a_623 = default;
V d_624 = default;
V l_625 = default;
V r_626 = default;
V fa_627 = default;
V fd_628 = default;
w_622 = R.Arg(args4600, 0);
a_623 = R.Arg(args4600, 1);
d_624 = R.Arg(args4600, 2);
l_625 = R.Arg(args4600, 3);
r_626 = R.Arg(args4600, 4);
fa_627 = R.Arg(args4600, 5);
fd_628 = R.Arg(args4600, 6);
#line 158 "platform"
R.Set(th4600, KG.k_width, w_622);
#line 158 "platform"
R.Set(th4600, KG.k_actualBoundingBoxAscent, a_623);
#line 158 "platform"
R.Set(th4600, KG.k_actualBoundingBoxDescent, d_624);
#line 158 "platform"
R.Set(th4600, KG.k_actualBoundingBoxLeft, l_625);
#line 158 "platform"
R.Set(th4600, KG.k_actualBoundingBoxRight, r_626);
#line 158 "platform"
R.Set(th4600, KG.k_fontBoundingBoxAscent, fa_627);
#line 158 "platform"
R.Set(th4600, KG.k_fontBoundingBoxDescent, fd_628);
return V.Undef;
}), _par4599);
TextMetrics_62 = _cls4599;
}
#line 159 "platform"
__measureCache_63 = R.New(GL.c_Map.Get());
#line 160 "platform"
#line 162 "platform"
{
V _par4601 = V.Undef;
JsFunction _cls4601 = R.Class(R.Fn("ImageData", 3, (V th4602, V[] args4602) => {
V a_634 = default;
V b_635 = default;
V c_636 = default;
a_634 = R.Arg(args4602, 0);
b_635 = R.Arg(args4602, 1);
c_636 = R.Arg(args4602, 2);
#line 162 "platform"
if (R.InstOf(a_634, GL.c_Uint8ClampedArray.Get()))
{
#line 162 "platform"
R.Set(th4602, KG.k_data, a_634);
#line 162 "platform"
R.Set(th4602, KG.k_width, b_635);
#line 162 "platform"
R.Set(th4602, KG.k_height, (!(c_636).IsUndef ? c_636 : R.Div(R.Div(R.Get(a_634, KG.k_length), ((V)4)), b_635)));
}
else
{
#line 162 "platform"
R.Set(th4602, KG.k_width, R.BitOr(a_634, ((V)0)));
#line 162 "platform"
R.Set(th4602, KG.k_height, R.BitOr(b_635, ((V)0)));
#line 162 "platform"
R.Set(th4602, KG.k_data, R.New(GL.c_Uint8ClampedArray.Get(), R.Mul(R.Mul(R.Get(th4602, KG.k_width), R.Get(th4602, KG.k_height)), ((V)4))));
}
#line 162 "platform"
R.Set(th4602, KG.k_colorSpace, ((V)"srgb"));
return V.Undef;
}), _par4601);
ImageData_65 = _cls4601;
}
#line 164 "platform"
{
V _par4603 = V.Undef;
JsFunction _cls4603 = R.Class(R.Fn("Path2D", 1, (V th4604, V[] args4604) => {
V p_637 = default;
p_637 = R.Arg(args4604, 0);
#line 165 "platform"
R.Set(th4604, KG.k__ops, ((V)R.Arr()));
#line 165 "platform"
if (R.InstOf(p_637, Path2D_66))
{
#line 165 "platform"
R.Set(th4604, KG.k__ops, R.CallM(R.Get(p_637, KG.k__ops), KG.k_slice));
}
else
{
#line 165 "platform"
if (R.SEq(((V)R.TypeOf(p_637)), ((V)"string")))
{
#line 165 "platform"
R.CallM(R.Get(th4604, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_SVGPATH), p_637)));
}
}
return V.Undef;
}), _par4603);
R.Method(_cls4603, false, KG.k_addPath, R.Fn("addPath", 2, (V th4605, V p_638, V m_639) => {
#line 166 "platform"
if ((R.T(p_638) && R.T(R.Get(p_638, KG.k__ops))))
{
#line 166 "platform"
if (R.T(m_639))
{
#line 166 "platform"
R.CallM(R.Get(th4605, KG.k__ops), KG.k_push, ((V)R.Arr(((V)"M"), m_639)));
}
#line 166 "platform"
R.CallMA(R.Get(th4605, KG.k__ops), KG.k_push, R.ArgsSpread(R.Sp(R.Get(p_638, KG.k__ops))));
#line 166 "platform"
if (R.T(m_639))
{
#line 166 "platform"
R.CallM(R.Get(th4605, KG.k__ops), KG.k_push, ((V)R.Arr(((V)"M"), V.Null)));
}
}
return V.Undef;
}));
R.Method(_cls4603, false, KG.k_moveTo, R.Fn("moveTo", 2, (V th4606, V x_640, V y_641) => {
#line 167 "platform"
R.CallM(R.Get(th4606, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_MOVE), R.Pos(x_640), R.Pos(y_641))));
return V.Undef;
}));
R.Method(_cls4603, false, KG.k_lineTo, R.Fn("lineTo", 2, (V th4607, V x_642, V y_643) => {
#line 167 "platform"
R.CallM(R.Get(th4607, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_LINE), R.Pos(x_642), R.Pos(y_643))));
return V.Undef;
}));
R.Method(_cls4603, false, KG.k_quadraticCurveTo, R.Fn("quadraticCurveTo", 4, (V th4608, V a_644, V b_645, V c_646, V d_647) => {
#line 168 "platform"
R.CallM(R.Get(th4608, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_QUAD), R.Pos(a_644), R.Pos(b_645), R.Pos(c_646), R.Pos(d_647))));
return V.Undef;
}));
R.Method(_cls4603, false, KG.k_bezierCurveTo, R.Fn("bezierCurveTo", 6, (V th4609, V a_648, V b_649, V c_650, V d_651, V e_652, V f_653) => {
#line 168 "platform"
R.CallM(R.Get(th4609, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_BEZ), R.Pos(a_648), R.Pos(b_649), R.Pos(c_650), R.Pos(d_651), R.Pos(e_652), R.Pos(f_653))));
return V.Undef;
}));
R.Method(_cls4603, false, KG.k_arc, R.Fn("arc", 6, (V th4610, V x_654, V y_655, V r_656, V s_657, V e_658, V ccw_659) => {
#line 169 "platform"
if (R.Lt(r_656, ((V)0)))
{
#line 169 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"negative radius"), ((V)"IndexSizeError")));
}
#line 169 "platform"
R.CallM(R.Get(th4610, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_ARC), R.Pos(x_654), R.Pos(y_655), R.Pos(r_656), R.Pos(s_657), R.Pos(e_658), (R.T(ccw_659) ? ((V)1) : ((V)0)))));
return V.Undef;
}));
R.Method(_cls4603, false, KG.k_arcTo, R.Fn("arcTo", 5, (V th4611, V a_660, V b_661, V c_662, V d_663, V r_664) => {
#line 170 "platform"
if (R.Lt(r_664, ((V)0)))
{
#line 170 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"negative radius"), ((V)"IndexSizeError")));
}
#line 170 "platform"
R.CallM(R.Get(th4611, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_ARCTO), R.Pos(a_660), R.Pos(b_661), R.Pos(c_662), R.Pos(d_663), R.Pos(r_664))));
return V.Undef;
}));
R.Method(_cls4603, false, KG.k_ellipse, R.Fn("ellipse", 8, (V th4612, V[] args4612) => {
V x_665 = default;
V y_666 = default;
V rx_667 = default;
V ry_668 = default;
V rot_669 = default;
V s_670 = default;
V e_671 = default;
V ccw_672 = default;
x_665 = R.Arg(args4612, 0);
y_666 = R.Arg(args4612, 1);
rx_667 = R.Arg(args4612, 2);
ry_668 = R.Arg(args4612, 3);
rot_669 = R.Arg(args4612, 4);
s_670 = R.Arg(args4612, 5);
e_671 = R.Arg(args4612, 6);
ccw_672 = R.Arg(args4612, 7);
#line 171 "platform"
if ((R.Lt(rx_667, ((V)0)) || R.Lt(ry_668, ((V)0))))
{
#line 171 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"negative radius"), ((V)"IndexSizeError")));
}
#line 171 "platform"
R.CallM(R.Get(th4612, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_ELL), R.Pos(x_665), R.Pos(y_666), R.Pos(rx_667), R.Pos(ry_668), R.Pos(rot_669), R.Pos(s_670), R.Pos(e_671), (R.T(ccw_672) ? ((V)1) : ((V)0)))));
return V.Undef;
}));
R.Method(_cls4603, false, KG.k_rect, R.Fn("rect", 4, (V th4613, V x_673, V y_674, V w_675, V h_676) => {
#line 172 "platform"
R.CallM(R.Get(th4613, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_RECT), R.Pos(x_673), R.Pos(y_674), R.Pos(w_675), R.Pos(h_676))));
return V.Undef;
}));
R.Method(_cls4603, false, KG.k_roundRect, R.Fn("roundRect", 5, (V th4614, V x_677, V y_678, V w_679, V h_680, V r_681) => {
#line 173 "platform"
R.CallM(R.Get(th4614, KG.k__ops), KG.k_push, ((V)R.Arr(((V)"RR"), x_677, y_678, w_679, h_680, r_681)));
return V.Undef;
}));
R.Method(_cls4603, false, KG.k_closePath, R.Fn("closePath", 0, (V th4615) => {
#line 174 "platform"
R.CallM(R.Get(th4615, KG.k__ops), KG.k_push, ((V)R.Arr(R.Get(__CMD_41, KG.k_CLOSE))));
return V.Undef;
}));
Path2D_66 = _cls4603;
}
#line 176 "platform"
#line 177 "platform"
#line 181 "platform"
{
V _par4616 = V.Undef;
JsFunction _cls4616 = R.Class(R.Fn("CanvasRenderingContext2D", 1, (V th4617, V[] args4617) => {
V canvas_693 = default;
canvas_693 = R.Arg(args4617, 0);
#line 182 "platform"
R.Set(th4617, KG.k_canvas, canvas_693);
#line 182 "platform"
R.CallM(th4617, KG.k__reset);
return V.Undef;
}), _par4616);
R.Method(_cls4616, false, KG.k__reset, R.Fn("_reset", 0, (V th4618) => {
#line 183 "platform"
R.Set(th4618, KG.k__s, ((V)JsObject.New().P(KG.k_m, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0)))).P(KG.k_fs, ((V)"#000000")).P(KG.k_ss, ((V)"#000000")).P(KG.k_lw, ((V)1)).P(KG.k_cap, ((V)"butt")).P(KG.k_join, ((V)"miter")).P(KG.k_ml, ((V)10)).P(KG.k_ga, ((V)1)).P(KG.k_gco, ((V)"source-over")).P(KG.k_sb, ((V)0)).P(KG.k_sc, ((V)"rgba(0, 0, 0, 0)")).P(KG.k_sox, ((V)0)).P(KG.k_soy, ((V)0)).P(KG.k_font, ((V)"10px sans-serif")).P(KG.k_ta, ((V)"start")).P(KG.k_tb, ((V)"alphabetic")).P(KG.k_dash, ((V)R.Arr())).P(KG.k_ldo, ((V)0)).P(KG.k_filter, ((V)"none")).P(KG.k_ise, V.True).P(KG.k_isq, ((V)"low")).P(KG.k_dir, ((V)"ltr")).P(KG.k_clips, ((V)R.Arr())).P(KG.k_ls, ((V)0))));
#line 183 "platform"
R.Set(th4618, KG.k__stack, ((V)R.Arr()));
#line 183 "platform"
R.Set(th4618, KG.k__sentM, V.Null);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__sel, R.Fn("_sel", 0, (V th4619) => {
V id_694 = default;
#line 184 "platform"
id_694 = R.Get(R.Get(th4619, KG.k_canvas), KG.k__cid);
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
R.Set(th4619, KG.k__sentM, V.Null);
}
#line 184 "platform"
R.Set(R.Get(th4619, KG.k_canvas), KG.k__touched, V.True);
#line 184 "platform"
if (R.T(R.Get(R.Get(th4619, KG.k_canvas), KG.k__onDraw)))
{
#line 184 "platform"
R.CallM(R.Get(th4619, KG.k_canvas), KG.k__onDraw);
}
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__mat, R.Fn("_mat", 0, (V th4620) => {
V m_695 = default;
V sm_696 = default;
#line 185 "platform"
m_695 = R.Get(R.Get(th4620, KG.k__s), KG.k_m);
sm_696 = R.Get(th4620, KG.k__sentM);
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
R.Set(th4620, KG.k__sentM, R.CallM(m_695, KG.k_slice));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__o, R.Fn("_o", 2, (V th4621, V op_698, V n_699) => {
#line 186 "platform"
R.CallM(th4621, KG.k__sel);
#line 186 "platform"
R.Call(__grow_47, V.Undef, R.Add(n_699, ((V)1)));
#line 186 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), op_698);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_save, R.Fn("save", 0, (V th4622) => {
#line 188 "platform"
R.CallM(R.Get(th4622, KG.k__stack), KG.k_push, R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), R.Get(th4622, KG.k__s), ((V)JsObject.New().P(KG.k_m, R.CallM(R.Get(R.Get(th4622, KG.k__s), KG.k_m), KG.k_slice)).P(KG.k_dash, R.CallM(R.Get(R.Get(th4622, KG.k__s), KG.k_dash), KG.k_slice)).P(KG.k_clips, R.CallM(R.Get(R.Get(th4622, KG.k__s), KG.k_clips), KG.k_slice)))));
#line 188 "platform"
R.CallM(th4622, KG.k__o, R.Get(__CMD_41, KG.k_SAVE), ((V)0));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_restore, R.Fn("restore", 0, (V th4623) => {
#line 189 "platform"
if (!R.T(R.Get(R.Get(th4623, KG.k__stack), KG.k_length)))
{
#line 189 "platform"
return V.Undef;
}
#line 189 "platform"
R.Set(th4623, KG.k__s, R.CallM(R.Get(th4623, KG.k__stack), KG.k_pop));
#line 189 "platform"
R.CallM(th4623, KG.k__o, R.Get(__CMD_41, KG.k_RESTORE), ((V)0));
#line 189 "platform"
R.Set(th4623, KG.k__sentM, V.Null);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__layer, R.Fn("_layer", 2, (V th4624, V alpha_700, V filter_701) => {
V _t4625 = default;
#line 190 "platform"
R.CallM(R.Get(th4624, KG.k__stack), KG.k_push, R.CallM(GL.c_Object.Get(), KG.k_assign, ((V)JsObject.New()), R.Get(th4624, KG.k__s), ((V)JsObject.New().P(KG.k_m, R.CallM(R.Get(R.Get(th4624, KG.k__s), KG.k_m), KG.k_slice)).P(KG.k_dash, R.CallM(R.Get(R.Get(th4624, KG.k__s), KG.k_dash), KG.k_slice)).P(KG.k_clips, R.CallM(R.Get(R.Get(th4624, KG.k__s), KG.k_clips), KG.k_slice)))));
#line 190 "platform"
R.CallM(th4624, KG.k__o, R.Get(__CMD_41, KG.k_LAYER), ((V)2));
#line 190 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), alpha_700);
#line 190 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, (R.T(_t4625 = filter_701) ? _t4625 : ((V)"none"))));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__letterSpacing, R.Fn("_letterSpacing", 1, (V th4626, V px_702) => {
#line 191 "platform"
if (R.SEq(R.Get(R.Get(th4626, KG.k__s), KG.k_ls), px_702))
{
#line 191 "platform"
return V.Undef;
}
#line 191 "platform"
R.Set(R.Get(th4626, KG.k__s), KG.k_ls, px_702);
#line 191 "platform"
R.CallM(th4626, KG.k__o, R.Get(__CMD_41, KG.k_LSPACE), ((V)1));
#line 191 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), px_702);
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_letterSpacing, R.Fn("get letterSpacing", 0, (V th4627) => {
#line 192 "platform"
return R.Add(R.Get(R.Get(th4627, KG.k__s), KG.k_ls), ((V)"px"));
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_letterSpacing, R.Fn("set letterSpacing", 1, (V th4628, V v_703) => {
V n_704 = default;
#line 192 "platform"
n_704 = R.Call(GL.c_parseFloat.Get(), V.Undef, v_703);
#line 192 "platform"
if (R.T(R.Call(GL.c_isFinite.Get(), V.Undef, n_704)))
{
#line 192 "platform"
R.CallM(th4628, KG.k__letterSpacing, n_704);
}
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_reset, R.Fn("reset", 0, (V th4629) => {
#line 193 "platform"
R.CallM(th4629, KG.k__reset);
#line 193 "platform"
R.CallM(R.Get(th4629, KG.k_canvas), KG.k__resize);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__setM, R.Fn("_setM", 6, (V th4630, V a_705, V b_706, V c_707, V d_708, V e_709, V f_710) => {
#line 195 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, a_705, b_706, c_707, d_708, e_709, f_710)))
{
#line 195 "platform"
return V.Undef;
}
#line 195 "platform"
R.Set(R.Get(th4630, KG.k__s), KG.k_m, ((V)R.Arr(a_705, b_706, c_707, d_708, e_709, f_710)));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_transform, R.Fn("transform", 6, (V th4631, V a_711, V b_712, V c_713, V d_714, V e_715, V f_716) => {
V m_717 = default;
#line 196 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, a_711, b_712, c_713, d_714, e_715, f_716)))
{
#line 196 "platform"
return V.Undef;
}
#line 196 "platform"
m_717 = R.Get(R.Get(th4631, KG.k__s), KG.k_m);
#line 196 "platform"
R.Set(R.Get(th4631, KG.k__s), KG.k_m, ((V)R.Arr(R.Add(R.Mul(R.GetI(m_717, ((V)0)), a_711), R.Mul(R.GetI(m_717, ((V)2)), b_712)), R.Add(R.Mul(R.GetI(m_717, ((V)1)), a_711), R.Mul(R.GetI(m_717, ((V)3)), b_712)), R.Add(R.Mul(R.GetI(m_717, ((V)0)), c_713), R.Mul(R.GetI(m_717, ((V)2)), d_714)), R.Add(R.Mul(R.GetI(m_717, ((V)1)), c_713), R.Mul(R.GetI(m_717, ((V)3)), d_714)), R.Add(R.Add(R.Mul(R.GetI(m_717, ((V)0)), e_715), R.Mul(R.GetI(m_717, ((V)2)), f_716)), R.GetI(m_717, ((V)4))), R.Add(R.Add(R.Mul(R.GetI(m_717, ((V)1)), e_715), R.Mul(R.GetI(m_717, ((V)3)), f_716)), R.GetI(m_717, ((V)5))))));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_translate, R.Fn("translate", 2, (V th4632, V x_718, V y_719) => {
V m_720 = default;
#line 197 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_718, y_719)))
{
#line 197 "platform"
return V.Undef;
}
#line 197 "platform"
m_720 = R.Get(R.Get(th4632, KG.k__s), KG.k_m);
#line 197 "platform"
R.Set(R.Get(th4632, KG.k__s), KG.k_m, ((V)R.Arr(R.GetI(m_720, ((V)0)), R.GetI(m_720, ((V)1)), R.GetI(m_720, ((V)2)), R.GetI(m_720, ((V)3)), R.Add(R.Add(R.Mul(R.GetI(m_720, ((V)0)), x_718), R.Mul(R.GetI(m_720, ((V)2)), y_719)), R.GetI(m_720, ((V)4))), R.Add(R.Add(R.Mul(R.GetI(m_720, ((V)1)), x_718), R.Mul(R.GetI(m_720, ((V)3)), y_719)), R.GetI(m_720, ((V)5))))));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_scale, R.Fn("scale", 2, (V th4633, V x_721, V y_722) => {
V m_723 = default;
#line 198 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_721, y_722)))
{
#line 198 "platform"
return V.Undef;
}
#line 198 "platform"
m_723 = R.Get(R.Get(th4633, KG.k__s), KG.k_m);
#line 198 "platform"
R.Set(R.Get(th4633, KG.k__s), KG.k_m, ((V)R.Arr(R.Mul(R.GetI(m_723, ((V)0)), x_721), R.Mul(R.GetI(m_723, ((V)1)), x_721), R.Mul(R.GetI(m_723, ((V)2)), y_722), R.Mul(R.GetI(m_723, ((V)3)), y_722), R.GetI(m_723, ((V)4)), R.GetI(m_723, ((V)5)))));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_rotate, R.Fn("rotate", 1, (V th4634, V a_724) => {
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
R.CallMN(th4634, KG.k_transform, c_725, s_726, R.Neg(s_726), c_725, ((V)0), ((V)0));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_setTransform, R.Fn("setTransform", 6, (V th4635, V a_727, V b_728, V c_729, V d_730, V e_731, V f_732) => {
V _t4636 = default, _t4637 = default, _t4638 = default, _t4639 = default, _t4640 = default, _t4641 = default, _t4642 = default, _t4643 = default;
#line 200 "platform"
if ((R.SEq(((V)R.TypeOf(a_727)), ((V)"object")) && R.T(a_727)))
{
V m_733 = default;
#line 200 "platform"
m_733 = a_727;
#line 200 "platform"
R.CallMN(th4635, KG.k__setM, (!(R.Get(m_733, KG.k_a)).IsUndef ? R.Get(m_733, KG.k_a) : (!(R.Get(m_733, KG.k_m11)).IsUndef ? R.Get(m_733, KG.k_m11) : ((V)1))), (R.T(_t4636 = (R.T(_t4637 = R.Get(m_733, KG.k_b)) ? _t4637 : R.Get(m_733, KG.k_m12))) ? _t4636 : ((V)0)), (R.T(_t4638 = (R.T(_t4639 = R.Get(m_733, KG.k_c)) ? _t4639 : R.Get(m_733, KG.k_m21))) ? _t4638 : ((V)0)), (!(R.Get(m_733, KG.k_d)).IsUndef ? R.Get(m_733, KG.k_d) : (!(R.Get(m_733, KG.k_m22)).IsUndef ? R.Get(m_733, KG.k_m22) : ((V)1))), (R.T(_t4640 = (R.T(_t4641 = R.Get(m_733, KG.k_e)) ? _t4641 : R.Get(m_733, KG.k_m41))) ? _t4640 : ((V)0)), (R.T(_t4642 = (R.T(_t4643 = R.Get(m_733, KG.k_f)) ? _t4643 : R.Get(m_733, KG.k_m42))) ? _t4642 : ((V)0)));
}
else
{
#line 200 "platform"
if ((a_727).IsUndef)
{
#line 200 "platform"
R.Set(R.Get(th4635, KG.k__s), KG.k_m, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0))));
}
else
{
#line 200 "platform"
R.CallMN(th4635, KG.k__setM, R.Pos(a_727), R.Pos(b_728), R.Pos(c_729), R.Pos(d_730), R.Pos(e_731), R.Pos(f_732));
}
}
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_resetTransform, R.Fn("resetTransform", 0, (V th4644) => {
#line 201 "platform"
R.Set(R.Get(th4644, KG.k__s), KG.k_m, ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0))));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_getTransform, R.Fn("getTransform", 0, (V th4645) => {
V m_734 = default;
#line 202 "platform"
m_734 = R.Get(R.Get(th4645, KG.k__s), KG.k_m);
#line 202 "platform"
return R.New(DOMMatrix_70, ((V)R.Arr(R.GetI(m_734, ((V)0)), R.GetI(m_734, ((V)1)), R.GetI(m_734, ((V)2)), R.GetI(m_734, ((V)3)), R.GetI(m_734, ((V)4)), R.GetI(m_734, ((V)5)))));
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_fillStyle, R.Fn("get fillStyle", 0, (V th4646) => {
#line 204 "platform"
return R.Get(R.Get(th4646, KG.k__s), KG.k_fs);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_fillStyle, R.Fn("set fillStyle", 1, (V th4647, V v_735) => {
#line 205 "platform"
R.CallM(th4647, KG.k__style, v_735, V.True);
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_strokeStyle, R.Fn("get strokeStyle", 0, (V th4648) => {
#line 206 "platform"
return R.Get(R.Get(th4648, KG.k__s), KG.k_ss);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_strokeStyle, R.Fn("set strokeStyle", 1, (V th4649, V v_736) => {
#line 207 "platform"
R.CallM(th4649, KG.k__style, v_736, V.False);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__style, R.Fn("_style", 2, (V th4650, V v_737, V fill_738) => {
#line 209 "platform"
if (R.InstOf(v_737, CanvasGradient_59))
{
#line 209 "platform"
R.CallM(th4650, KG.k__sel);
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
R.CallM(th4650, KG.k__sel);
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
R.CallM(th4650, KG.k__o, (R.T(fill_738) ? R.Get(__CMD_41, KG.k_FILLC) : R.Get(__CMD_41, KG.k_STROKEC)), ((V)4));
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
R.Set(R.Get(th4650, KG.k__s), KG.k_fs, v_737);
}
else
{
#line 212 "platform"
R.Set(R.Get(th4650, KG.k__s), KG.k_ss, v_737);
}
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_lineWidth, R.Fn("get lineWidth", 0, (V th4651) => {
#line 213 "platform"
return R.Get(R.Get(th4651, KG.k__s), KG.k_lw);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_lineWidth, R.Fn("set lineWidth", 1, (V th4652, V v_740) => {
#line 213 "platform"
v_740 = R.Pos(v_740);
#line 213 "platform"
if ((!R.Gt(v_740, ((V)0)) || R.SEq(v_740, ((V)double.PositiveInfinity))))
{
#line 213 "platform"
return V.Undef;
}
#line 213 "platform"
R.Set(R.Get(th4652, KG.k__s), KG.k_lw, v_740);
#line 213 "platform"
R.CallM(th4652, KG.k__o, R.Get(__CMD_41, KG.k_LW), ((V)1));
#line 213 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), v_740);
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_lineCap, R.Fn("get lineCap", 0, (V th4653) => {
#line 214 "platform"
return R.Get(R.Get(th4653, KG.k__s), KG.k_cap);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_lineCap, R.Fn("set lineCap", 1, (V th4654, V v_741) => {
#line 214 "platform"
if (!R.In(v_741, __CAPS_53))
{
#line 214 "platform"
return V.Undef;
}
#line 214 "platform"
R.Set(R.Get(th4654, KG.k__s), KG.k_cap, v_741);
#line 214 "platform"
R.CallM(th4654, KG.k__o, R.Get(__CMD_41, KG.k_CAP), ((V)1));
#line 214 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(__CAPS_53, v_741));
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_lineJoin, R.Fn("get lineJoin", 0, (V th4655) => {
#line 215 "platform"
return R.Get(R.Get(th4655, KG.k__s), KG.k_join);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_lineJoin, R.Fn("set lineJoin", 1, (V th4656, V v_742) => {
#line 215 "platform"
if (!R.In(v_742, __JOINS_54))
{
#line 215 "platform"
return V.Undef;
}
#line 215 "platform"
R.Set(R.Get(th4656, KG.k__s), KG.k_join, v_742);
#line 215 "platform"
R.CallM(th4656, KG.k__o, R.Get(__CMD_41, KG.k_JOIN), ((V)1));
#line 215 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(__JOINS_54, v_742));
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_miterLimit, R.Fn("get miterLimit", 0, (V th4657) => {
#line 216 "platform"
return R.Get(R.Get(th4657, KG.k__s), KG.k_ml);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_miterLimit, R.Fn("set miterLimit", 1, (V th4658, V v_743) => {
#line 216 "platform"
v_743 = R.Pos(v_743);
#line 216 "platform"
if ((!R.Gt(v_743, ((V)0)) || R.SEq(v_743, ((V)double.PositiveInfinity))))
{
#line 216 "platform"
return V.Undef;
}
#line 216 "platform"
R.Set(R.Get(th4658, KG.k__s), KG.k_ml, v_743);
#line 216 "platform"
R.CallM(th4658, KG.k__o, R.Get(__CMD_41, KG.k_MITER), ((V)1));
#line 216 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), v_743);
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_globalAlpha, R.Fn("get globalAlpha", 0, (V th4659) => {
#line 217 "platform"
return R.Get(R.Get(th4659, KG.k__s), KG.k_ga);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_globalAlpha, R.Fn("set globalAlpha", 1, (V th4660, V v_744) => {
#line 217 "platform"
v_744 = R.Pos(v_744);
#line 217 "platform"
if (!(R.Ge(v_744, ((V)0)) && R.Le(v_744, ((V)1))))
{
#line 217 "platform"
return V.Undef;
}
#line 217 "platform"
R.Set(R.Get(th4660, KG.k__s), KG.k_ga, v_744);
#line 217 "platform"
R.CallM(th4660, KG.k__o, R.Get(__CMD_41, KG.k_ALPHA), ((V)1));
#line 217 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), v_744);
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_globalCompositeOperation, R.Fn("get globalCompositeOperation", 0, (V th4661) => {
#line 218 "platform"
return R.Get(R.Get(th4661, KG.k__s), KG.k_gco);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_globalCompositeOperation, R.Fn("set globalCompositeOperation", 1, (V th4662, V v_745) => {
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
R.Set(R.Get(th4662, KG.k__s), KG.k_gco, v_745);
#line 218 "platform"
R.CallM(th4662, KG.k__o, R.Get(__CMD_41, KG.k_COMP), ((V)1));
#line 218 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), i_746);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__shadow, R.Fn("_shadow", 0, (V th4663) => {
V _t4664 = default;
V s_747 = default;
V c_748 = default;
#line 219 "platform"
s_747 = R.Get(th4663, KG.k__s);
#line 219 "platform"
c_748 = (R.T(_t4664 = R.Call(__parseColor_38, V.Undef, R.Get(s_747, KG.k_sc))) ? _t4664 : ((V)R.Arr(((V)0), ((V)0), ((V)0), ((V)0))));
#line 219 "platform"
R.CallM(th4663, KG.k__o, R.Get(__CMD_41, KG.k_SHADOW), ((V)7));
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
R.Getter(_cls4616, false, KG.k_shadowBlur, R.Fn("get shadowBlur", 0, (V th4665) => {
#line 220 "platform"
return R.Get(R.Get(th4665, KG.k__s), KG.k_sb);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_shadowBlur, R.Fn("set shadowBlur", 1, (V th4666, V v_749) => {
#line 220 "platform"
v_749 = R.Pos(v_749);
#line 220 "platform"
if ((!R.Ge(v_749, ((V)0)) || R.SEq(v_749, ((V)double.PositiveInfinity))))
{
#line 220 "platform"
return V.Undef;
}
#line 220 "platform"
R.Set(R.Get(th4666, KG.k__s), KG.k_sb, v_749);
#line 220 "platform"
R.CallM(th4666, KG.k__shadow);
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_shadowColor, R.Fn("get shadowColor", 0, (V th4667) => {
#line 221 "platform"
return R.Get(R.Get(th4667, KG.k__s), KG.k_sc);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_shadowColor, R.Fn("set shadowColor", 1, (V th4668, V v_750) => {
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
R.Set(R.Get(th4668, KG.k__s), KG.k_sc, R.Call(__colorToString_40, V.Undef, c_751));
#line 221 "platform"
R.CallM(th4668, KG.k__shadow);
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_shadowOffsetX, R.Fn("get shadowOffsetX", 0, (V th4669) => {
#line 222 "platform"
return R.Get(R.Get(th4669, KG.k__s), KG.k_sox);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_shadowOffsetX, R.Fn("set shadowOffsetX", 1, (V th4670, V v_752) => {
#line 222 "platform"
v_752 = R.Pos(v_752);
#line 222 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, v_752)))
{
#line 222 "platform"
return V.Undef;
}
#line 222 "platform"
R.Set(R.Get(th4670, KG.k__s), KG.k_sox, v_752);
#line 222 "platform"
R.CallM(th4670, KG.k__shadow);
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_shadowOffsetY, R.Fn("get shadowOffsetY", 0, (V th4671) => {
#line 223 "platform"
return R.Get(R.Get(th4671, KG.k__s), KG.k_soy);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_shadowOffsetY, R.Fn("set shadowOffsetY", 1, (V th4672, V v_753) => {
#line 223 "platform"
v_753 = R.Pos(v_753);
#line 223 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, v_753)))
{
#line 223 "platform"
return V.Undef;
}
#line 223 "platform"
R.Set(R.Get(th4672, KG.k__s), KG.k_soy, v_753);
#line 223 "platform"
R.CallM(th4672, KG.k__shadow);
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_font, R.Fn("get font", 0, (V th4673) => {
#line 224 "platform"
return R.Get(R.Get(th4673, KG.k__s), KG.k_font);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_font, R.Fn("set font", 1, (V th4674, V v_754) => {
#line 224 "platform"
v_754 = R.Call(GL.c_String.Get(), V.Undef, v_754);
#line 224 "platform"
if (!R.T(R.Call(__fontValid_71, V.Undef, v_754)))
{
#line 224 "platform"
return V.Undef;
}
#line 224 "platform"
R.Set(R.Get(th4674, KG.k__s), KG.k_font, R.Call(__fontNorm_72, V.Undef, v_754));
#line 224 "platform"
R.CallM(th4674, KG.k__o, R.Get(__CMD_41, KG.k_FONT), ((V)1));
#line 224 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, R.Get(R.Get(th4674, KG.k__s), KG.k_font)));
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_textAlign, R.Fn("get textAlign", 0, (V th4675) => {
#line 225 "platform"
return R.Get(R.Get(th4675, KG.k__s), KG.k_ta);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_textAlign, R.Fn("set textAlign", 1, (V th4676, V v_755) => {
#line 225 "platform"
if (!R.In(v_755, __ALIGNS_56))
{
#line 225 "platform"
return V.Undef;
}
#line 225 "platform"
R.Set(R.Get(th4676, KG.k__s), KG.k_ta, v_755);
#line 225 "platform"
R.CallM(th4676, KG.k__o, R.Get(__CMD_41, KG.k_ALIGN), ((V)1));
#line 225 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(__ALIGNS_56, v_755));
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_textBaseline, R.Fn("get textBaseline", 0, (V th4677) => {
#line 226 "platform"
return R.Get(R.Get(th4677, KG.k__s), KG.k_tb);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_textBaseline, R.Fn("set textBaseline", 1, (V th4678, V v_756) => {
#line 226 "platform"
if (!R.In(v_756, __BASES_57))
{
#line 226 "platform"
return V.Undef;
}
#line 226 "platform"
R.Set(R.Get(th4678, KG.k__s), KG.k_tb, v_756);
#line 226 "platform"
R.CallM(th4678, KG.k__o, R.Get(__CMD_41, KG.k_BASE), ((V)1));
#line 226 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.GetI(__BASES_57, v_756));
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_direction, R.Fn("get direction", 0, (V th4679) => {
#line 227 "platform"
return R.Get(R.Get(th4679, KG.k__s), KG.k_dir);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_direction, R.Fn("set direction", 1, (V th4680, V v_757) => {
#line 227 "platform"
R.Set(R.Get(th4680, KG.k__s), KG.k_dir, v_757);
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_filter, R.Fn("get filter", 0, (V th4681) => {
#line 228 "platform"
return R.Get(R.Get(th4681, KG.k__s), KG.k_filter);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_filter, R.Fn("set filter", 1, (V th4682, V v_758) => {
#line 228 "platform"
v_758 = R.Call(GL.c_String.Get(), V.Undef, v_758);
#line 228 "platform"
R.Set(R.Get(th4682, KG.k__s), KG.k_filter, v_758);
#line 228 "platform"
R.CallM(th4682, KG.k__o, R.Get(__CMD_41, KG.k_FILTER), ((V)1));
#line 228 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Call(__str_48, V.Undef, v_758));
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_imageSmoothingEnabled, R.Fn("get imageSmoothingEnabled", 0, (V th4683) => {
#line 229 "platform"
return R.Get(R.Get(th4683, KG.k__s), KG.k_ise);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_imageSmoothingEnabled, R.Fn("set imageSmoothingEnabled", 1, (V th4684, V v_759) => {
#line 229 "platform"
R.Set(R.Get(th4684, KG.k__s), KG.k_ise, V.Bool(!!R.T(v_759)));
#line 229 "platform"
R.CallM(th4684, KG.k__o, R.Get(__CMD_41, KG.k_SMOOTH), ((V)1));
#line 229 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), (R.T(v_759) ? ((V)1) : ((V)0)));
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_imageSmoothingQuality, R.Fn("get imageSmoothingQuality", 0, (V th4685) => {
#line 230 "platform"
return R.Get(R.Get(th4685, KG.k__s), KG.k_isq);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_imageSmoothingQuality, R.Fn("set imageSmoothingQuality", 1, (V th4686, V v_760) => {
#line 230 "platform"
R.Set(R.Get(th4686, KG.k__s), KG.k_isq, v_760);
return V.Undef;
}));
R.Getter(_cls4616, false, KG.k_lineDashOffset, R.Fn("get lineDashOffset", 0, (V th4687) => {
#line 231 "platform"
return R.Get(R.Get(th4687, KG.k__s), KG.k_ldo);
return V.Undef;
}));
R.Setter(_cls4616, false, KG.k_lineDashOffset, R.Fn("set lineDashOffset", 1, (V th4688, V v_761) => {
#line 231 "platform"
v_761 = R.Pos(v_761);
#line 231 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, v_761)))
{
#line 231 "platform"
return V.Undef;
}
#line 231 "platform"
R.Set(R.Get(th4688, KG.k__s), KG.k_ldo, v_761);
#line 231 "platform"
R.CallM(th4688, KG.k__dash);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_setLineDash, R.Fn("setLineDash", 1, (V th4689, V a_762) => {
V d_763 = default;
#line 232 "platform"
if (!R.T(R.CallM(GL.c_Array.Get(), KG.k_isArray, a_762)))
{
#line 232 "platform"
return V.Undef;
}
#line 232 "platform"
{
foreach (V _it4690 in R.Iter(a_762))
{
V x_764 = default;
x_764 = _it4690;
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
R.Set(R.Get(th4689, KG.k__s), KG.k_dash, d_763);
#line 232 "platform"
R.CallM(th4689, KG.k__dash);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_getLineDash, R.Fn("getLineDash", 0, (V th4691) => {
#line 233 "platform"
return R.CallM(R.Get(R.Get(th4691, KG.k__s), KG.k_dash), KG.k_slice);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__dash, R.Fn("_dash", 0, (V th4692) => {
V d_765 = default;
#line 234 "platform"
d_765 = R.Get(R.Get(th4692, KG.k__s), KG.k_dash);
#line 234 "platform"
R.CallM(th4692, KG.k__o, R.Get(__CMD_41, KG.k_DASH), R.Add(R.Get(d_765, KG.k_length), ((V)2)));
#line 234 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(d_765, KG.k_length));
#line 234 "platform"
{
foreach (V _it4693 in R.Iter(d_765))
{
V x_766 = default;
x_766 = _it4693;
{
#line 234 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), x_766);
}
}
}
#line 234 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(R.Get(th4692, KG.k__s), KG.k_ldo));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_createLinearGradient, R.Fn("createLinearGradient", 4, (V th4694, V x0_767, V y0_768, V x1_769, V y1_770) => {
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
R.Method(_cls4616, false, KG.k_createRadialGradient, R.Fn("createRadialGradient", 6, (V th4695, V x0_771, V y0_772, V r0_773, V x1_774, V y1_775, V r1_776) => {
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
R.Method(_cls4616, false, KG.k_createConicGradient, R.Fn("createConicGradient", 3, (V th4696, V a_777, V x_778, V y_779) => {
#line 237 "platform"
return R.New(CanvasGradient_59, ((V)2), ((V)R.Arr(x_778, y_779, a_777, ((V)0), ((V)0), ((V)0))));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_createPattern, R.Fn("createPattern", 2, (V th4697, V src_780, V rep_781) => {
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
R.Method(_cls4616, false, KG.k_beginPath, R.Fn("beginPath", 0, (V th4698) => {
#line 240 "platform"
R.CallM(th4698, KG.k__o, R.Get(__CMD_41, KG.k_BEGIN), ((V)0));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_closePath, R.Fn("closePath", 0, (V th4699) => {
#line 241 "platform"
R.CallM(th4699, KG.k__o, R.Get(__CMD_41, KG.k_CLOSE), ((V)0));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_moveTo, R.Fn("moveTo", 2, (V th4700, V x_782, V y_783) => {
#line 242 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_782, y_783)))
{
#line 242 "platform"
return V.Undef;
}
#line 242 "platform"
R.CallM(th4700, KG.k__p2, R.Get(__CMD_41, KG.k_MOVE), x_782, y_783);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_lineTo, R.Fn("lineTo", 2, (V th4701, V x_784, V y_785) => {
#line 243 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_784, y_785)))
{
#line 243 "platform"
return V.Undef;
}
#line 243 "platform"
R.CallM(th4701, KG.k__p2, R.Get(__CMD_41, KG.k_LINE), x_784, y_785);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__p2, R.Fn("_p2", 3, (V th4702, V op_786, V x_787, V y_788) => {
#line 244 "platform"
R.CallM(th4702, KG.k__sel);
#line 244 "platform"
R.CallM(th4702, KG.k__mat);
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
R.Method(_cls4616, false, KG.k_quadraticCurveTo, R.Fn("quadraticCurveTo", 4, (V th4703, V a_789, V b_790, V c_791, V d_792) => {
#line 245 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, a_789, b_790, c_791, d_792)))
{
#line 245 "platform"
return V.Undef;
}
#line 245 "platform"
R.CallM(th4703, KG.k__sel);
#line 245 "platform"
R.CallM(th4703, KG.k__mat);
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
R.Method(_cls4616, false, KG.k_bezierCurveTo, R.Fn("bezierCurveTo", 6, (V th4704, V a_793, V b_794, V c_795, V d_796, V e_797, V f_798) => {
#line 246 "platform"
if (!R.T(R.CallN(__finite_67, V.Undef, a_793, b_794, c_795, d_796, e_797, f_798)))
{
#line 246 "platform"
return V.Undef;
}
#line 246 "platform"
R.CallM(th4704, KG.k__sel);
#line 246 "platform"
R.CallM(th4704, KG.k__mat);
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
R.Method(_cls4616, false, KG.k_arc, R.Fn("arc", 6, (V th4705, V x_799, V y_800, V r_801, V s_802, V e_803, V ccw_804) => {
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
R.CallM(th4705, KG.k__sel);
#line 247 "platform"
R.CallM(th4705, KG.k__mat);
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
R.Method(_cls4616, false, KG.k_arcTo, R.Fn("arcTo", 5, (V th4706, V a_805, V b_806, V c_807, V d_808, V r_809) => {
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
R.CallM(th4706, KG.k__sel);
#line 248 "platform"
R.CallM(th4706, KG.k__mat);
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
R.Method(_cls4616, false, KG.k_ellipse, R.Fn("ellipse", 8, (V th4707, V[] args4707) => {
V x_810 = default;
V y_811 = default;
V rx_812 = default;
V ry_813 = default;
V rot_814 = default;
V s_815 = default;
V e_816 = default;
V ccw_817 = default;
x_810 = R.Arg(args4707, 0);
y_811 = R.Arg(args4707, 1);
rx_812 = R.Arg(args4707, 2);
ry_813 = R.Arg(args4707, 3);
rot_814 = R.Arg(args4707, 4);
s_815 = R.Arg(args4707, 5);
e_816 = R.Arg(args4707, 6);
ccw_817 = R.Arg(args4707, 7);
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
R.CallM(th4707, KG.k__sel);
#line 249 "platform"
R.CallM(th4707, KG.k__mat);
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
R.Method(_cls4616, false, KG.k_rect, R.Fn("rect", 4, (V th4708, V x_818, V y_819, V w_820, V h_821) => {
#line 250 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_818, y_819, w_820, h_821)))
{
#line 250 "platform"
return V.Undef;
}
#line 250 "platform"
R.CallM(th4708, KG.k__sel);
#line 250 "platform"
R.CallM(th4708, KG.k__mat);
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
R.Method(_cls4616, false, KG.k_roundRect, R.Fn("roundRect", 5, (V th4709, V x_822, V y_823, V w_824, V h_825, V r_826) => {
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
R.CallM(th4709, KG.k__sel);
#line 251 "platform"
R.CallM(th4709, KG.k__mat);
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
foreach (V _it4710 in R.Iter(R_827))
{
V q_828 = default;
q_828 = _it4710;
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
R.Method(_cls4616, false, KG.k__replay, R.Fn("_replay", 1, (V th4711, V p_829) => {
V saveM_830 = default;
#line 252 "platform"
R.CallM(th4711, KG.k__mat);
#line 252 "platform"
saveM_830 = R.CallM(R.Get(R.Get(th4711, KG.k__s), KG.k_m), KG.k_slice);
#line 252 "platform"
{
foreach (V _it4712 in R.Iter(R.Get(p_829, KG.k__ops)))
{
V o_831 = default;
o_831 = _it4712;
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
R.CallMN(th4711, KG.k_transform, R.Get(m_833, KG.k_a), R.Get(m_833, KG.k_b), R.Get(m_833, KG.k_c), R.Get(m_833, KG.k_d), R.Get(m_833, KG.k_e), R.Get(m_833, KG.k_f));
}
else
{
#line 253 "platform"
R.Set(R.Get(th4711, KG.k__s), KG.k_m, R.CallM(saveM_830, KG.k_slice));
}
#line 253 "platform"
R.CallM(th4711, KG.k__mat);
#line 253 "platform"
continue;
}
#line 254 "platform"
if (R.SEq(op_832, ((V)"RR")))
{
#line 254 "platform"
R.CallM(th4711, KG.k_roundRect, R.GetI(o_831, ((V)1)), R.GetI(o_831, ((V)2)), R.GetI(o_831, ((V)3)), R.GetI(o_831, ((V)4)), R.GetI(o_831, ((V)5)));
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
R.Set(R.Get(th4711, KG.k__s), KG.k_m, saveM_830);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__withPath, R.Fn("_withPath", 2, (V th4713, V p_838, V fn_839) => {
#line 259 "platform"
R.CallM(th4713, KG.k__o, R.Get(__CMD_41, KG.k_PSAVE), ((V)0));
#line 259 "platform"
R.CallM(th4713, KG.k__o, R.Get(__CMD_41, KG.k_BEGIN), ((V)0));
#line 259 "platform"
R.CallM(th4713, KG.k__replay, p_838);
#line 259 "platform"
R.Call(fn_839, V.Undef);
#line 259 "platform"
R.CallM(th4713, KG.k__o, R.Get(__CMD_41, KG.k_PRESTORE), ((V)0));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__rule, R.Fn("_rule", 1, (V th4714, V r_840) => {
#line 260 "platform"
return (R.SEq(r_840, ((V)"evenodd")) ? ((V)1) : ((V)0));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_fill, R.Fn("fill", 2, (V th4715, V a_841, V b_842) => {
#line 261 "platform"
if (R.InstOf(a_841, Path2D_66))
{
#line 261 "platform"
R.CallM(th4715, KG.k__withPath, a_841, ((V)R.Fn("", 0, (V _ath4716) => {
return R.CallM(th4715, KG.k__fill, R.CallM(th4715, KG.k__rule, b_842));
})));
}
else
{
#line 261 "platform"
R.CallM(th4715, KG.k__fill, R.CallM(th4715, KG.k__rule, a_841));
}
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__fill, R.Fn("_fill", 1, (V th4717, V rule_843) => {
#line 262 "platform"
R.CallM(th4717, KG.k__sel);
#line 262 "platform"
R.CallM(th4717, KG.k__mat);
#line 262 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 262 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_FILL));
#line 262 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), rule_843);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_stroke, R.Fn("stroke", 1, (V th4718, V p_844) => {
#line 263 "platform"
if (R.InstOf(p_844, Path2D_66))
{
#line 263 "platform"
R.CallM(th4718, KG.k__withPath, p_844, ((V)R.Fn("", 0, (V _ath4719) => {
return R.CallM(th4718, KG.k__stroke);
})));
}
else
{
#line 263 "platform"
R.CallM(th4718, KG.k__stroke);
}
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__stroke, R.Fn("_stroke", 0, (V th4720) => {
#line 264 "platform"
R.CallM(th4720, KG.k__sel);
#line 264 "platform"
R.CallM(th4720, KG.k__mat);
#line 264 "platform"
R.Call(__grow_47, V.Undef, ((V)1));
#line 264 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_STROKE));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_clip, R.Fn("clip", 2, (V th4721, V a_845, V b_846) => {
#line 265 "platform"
if (R.InstOf(a_845, Path2D_66))
{
#line 265 "platform"
R.CallM(th4721, KG.k__o, R.Get(__CMD_41, KG.k_PSAVE), ((V)0));
#line 265 "platform"
R.CallM(th4721, KG.k__o, R.Get(__CMD_41, KG.k_BEGIN), ((V)0));
#line 265 "platform"
R.CallM(th4721, KG.k__replay, a_845);
#line 265 "platform"
R.CallM(th4721, KG.k__clip, R.CallM(th4721, KG.k__rule, b_846));
#line 265 "platform"
R.CallM(th4721, KG.k__o, R.Get(__CMD_41, KG.k_PRESTORE), ((V)0));
}
else
{
#line 265 "platform"
R.CallM(th4721, KG.k__clip, R.CallM(th4721, KG.k__rule, a_845));
}
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__clip, R.Fn("_clip", 1, (V th4722, V rule_847) => {
#line 266 "platform"
R.CallM(th4722, KG.k__sel);
#line 266 "platform"
R.CallM(th4722, KG.k__mat);
#line 266 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 266 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_CLIP));
#line 266 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), rule_847);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_isPointInPath, R.Fn("isPointInPath", 0, (V th4723) => {
#line 267 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_isPointInStroke, R.Fn("isPointInStroke", 0, (V th4724) => {
#line 267 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_fillRect, R.Fn("fillRect", 4, (V th4725, V x_848, V y_849, V w_850, V h_851) => {
#line 268 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_848, y_849, w_850, h_851)))
{
#line 268 "platform"
return V.Undef;
}
#line 268 "platform"
R.CallM(th4725, KG.k__r, R.Get(__CMD_41, KG.k_FILLRECT), x_848, y_849, w_850, h_851);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_strokeRect, R.Fn("strokeRect", 4, (V th4726, V x_852, V y_853, V w_854, V h_855) => {
#line 269 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_852, y_853, w_854, h_855)))
{
#line 269 "platform"
return V.Undef;
}
#line 269 "platform"
R.CallM(th4726, KG.k__r, R.Get(__CMD_41, KG.k_STROKERECT), x_852, y_853, w_854, h_855);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_clearRect, R.Fn("clearRect", 4, (V th4727, V x_856, V y_857, V w_858, V h_859) => {
#line 270 "platform"
if (!R.T(R.Call(__finite_67, V.Undef, x_856, y_857, w_858, h_859)))
{
#line 270 "platform"
return V.Undef;
}
#line 270 "platform"
R.CallM(th4727, KG.k__r, R.Get(__CMD_41, KG.k_CLEARRECT), x_856, y_857, w_858, h_859);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__r, R.Fn("_r", 5, (V th4728, V op_860, V x_861, V y_862, V w_863, V h_864) => {
#line 271 "platform"
R.CallM(th4728, KG.k__sel);
#line 271 "platform"
R.CallM(th4728, KG.k__mat);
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
R.Method(_cls4616, false, KG.k_fillText, R.Fn("fillText", 4, (V th4729, V t_865, V x_866, V y_867, V mw_868) => {
#line 273 "platform"
R.CallM(th4729, KG.k__text, R.Get(__CMD_41, KG.k_FILLTEXT), t_865, x_866, y_867, mw_868);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_strokeText, R.Fn("strokeText", 4, (V th4730, V t_869, V x_870, V y_871, V mw_872) => {
#line 274 "platform"
R.CallM(th4730, KG.k__text, R.Get(__CMD_41, KG.k_STROKETEXT), t_869, x_870, y_871, mw_872);
return V.Undef;
}));
R.Method(_cls4616, false, KG.k__text, R.Fn("_text", 5, (V th4731, V op_873, V t_874, V x_875, V y_876, V mw_877) => {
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
R.CallM(th4731, KG.k__sel);
#line 275 "platform"
R.CallM(th4731, KG.k__mat);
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
R.Method(_cls4616, false, KG.k_measureText, R.Fn("measureText", 1, (V th4732, V t_878) => {
#line 276 "platform"
return R.Call(__measure_64, V.Undef, R.Get(R.Get(th4732, KG.k__s), KG.k_font), R.CallM(R.Call(GL.c_String.Get(), V.Undef, t_878), KG.k_replace, ((V)R.Re("[\\t\\n\\f\\r]", "g")), ((V)" ")));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_drawImage, R.Fn("drawImage", 9, (V th4733, V[] args4733) => {
V _t4734 = default;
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
img_879 = R.Arg(args4733, 0);
a_880 = R.Arg(args4733, 1);
b_881 = R.Arg(args4733, 2);
c_882 = R.Arg(args4733, 3);
d_883 = R.Arg(args4733, 4);
e_884 = R.Arg(args4733, 5);
f_885 = R.Arg(args4733, 6);
g_886 = R.Arg(args4733, 7);
h_887 = R.Arg(args4733, 8);
#line 279 "platform"
if (!R.T(img_879))
{
#line 279 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"Failed to execute 'drawImage': parameter 1 is not of type 'CanvasImageSource'.")));
}
#line 280 "platform"
src_888 = (R.T(R.Get(img_879, KG.k__cid)) ? img_879 : (R.T(_t4734 = R.Get(img_879, KG.k__canvas)) ? _t4734 : V.Null));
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
if (R.SEq(src_888, R.Get(th4733, KG.k_canvas)))
{
}
#line 286 "platform"
if (R.T(R.Get(src_888, KG.k__flushPending))) {
R.CallM(src_888, KG.k__flushPending);
}
#line 287 "platform"
R.CallM(th4733, KG.k__sel);
#line 287 "platform"
R.CallM(th4733, KG.k__mat);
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
R.Method(_cls4616, false, KG.k_createImageData, R.Fn("createImageData", 2, (V th4735, V w_899, V h_900) => {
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
R.Method(_cls4616, false, KG.k_getImageData, R.Fn("getImageData", 4, (V th4736, V x_901, V y_902, V w_903, V h_904) => {
V ab_905 = default;
#line 289 "platform"
R.CallM(th4736, KG.k__sel);
#line 289 "platform"
R.Call(__flushCanvas_50, V.Undef);
#line 289 "platform"
ab_905 = R.CallM(__H_1, KG.k_getImageData, R.Get(R.Get(th4736, KG.k_canvas), KG.k__cid), R.BitOr(x_901, ((V)0)), R.BitOr(y_902, ((V)0)), R.BitOr(w_903, ((V)0)), R.BitOr(h_904, ((V)0)));
#line 289 "platform"
return R.New(ImageData_65, R.New(GL.c_Uint8ClampedArray.Get(), ab_905), R.BitOr(w_903, ((V)0)), R.BitOr(h_904, ((V)0)));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_putImageData, R.Fn("putImageData", 3, (V th4737, V id_906, V x_907, V y_908) => {
#line 290 "platform"
R.CallM(th4737, KG.k__sel);
#line 290 "platform"
R.Call(__flushCanvas_50, V.Undef);
#line 290 "platform"
R.CallMN(__H_1, KG.k_putImageData, R.Get(R.Get(th4737, KG.k_canvas), KG.k__cid), R.BitOr(x_907, ((V)0)), R.BitOr(y_908, ((V)0)), R.Get(id_906, KG.k_width), R.Get(id_906, KG.k_height), (R.SEq(R.Get(R.Get(R.Get(id_906, KG.k_data), KG.k_buffer), KG.k_byteLength), R.Get(R.Get(id_906, KG.k_data), KG.k_length)) ? R.Get(R.Get(id_906, KG.k_data), KG.k_buffer) : R.Get(R.CallM(R.Get(id_906, KG.k_data), KG.k_slice), KG.k_buffer)));
return V.Undef;
}));
R.Method(_cls4616, false, KG.k_getContextAttributes, R.Fn("getContextAttributes", 0, (V th4738) => {
#line 291 "platform"
return ((V)JsObject.New().P(KG.k_alpha, V.Bool(R.SNe(R.Get(R.Get(th4738, KG.k_canvas), KG.k__alpha), V.False))).P(KG.k_desynchronized, V.False).P(KG.k_colorSpace, ((V)"srgb")).P(KG.k_willReadFrequently, V.False));
return V.Undef;
}));
CanvasRenderingContext2D_69 = _cls4616;
}
#line 293 "platform"
{
V _par4739 = V.Undef;
JsFunction _cls4739 = R.Class(R.Fn("DOMMatrix", 1, (V th4740, V[] args4740) => {
V _t4741 = default;
V a_909 = default;
a_909 = R.Arg(args4740, 0);
#line 293 "platform"
a_909 = (R.T(_t4741 = a_909) ? _t4741 : ((V)R.Arr(((V)1), ((V)0), ((V)0), ((V)1), ((V)0), ((V)0))));
#line 293 "platform"
R.Set(th4740, KG.k_a, R.GetI(a_909, ((V)0)));
#line 293 "platform"
R.Set(th4740, KG.k_b, R.GetI(a_909, ((V)1)));
#line 293 "platform"
R.Set(th4740, KG.k_c, R.GetI(a_909, ((V)2)));
#line 293 "platform"
R.Set(th4740, KG.k_d, R.GetI(a_909, ((V)3)));
#line 293 "platform"
R.Set(th4740, KG.k_e, R.GetI(a_909, ((V)4)));
#line 293 "platform"
R.Set(th4740, KG.k_f, R.GetI(a_909, ((V)5)));
#line 293 "platform"
R.Set(th4740, KG.k_m11, R.Get(th4740, KG.k_a));
#line 293 "platform"
R.Set(th4740, KG.k_m12, R.Get(th4740, KG.k_b));
#line 293 "platform"
R.Set(th4740, KG.k_m21, R.Get(th4740, KG.k_c));
#line 293 "platform"
R.Set(th4740, KG.k_m22, R.Get(th4740, KG.k_d));
#line 293 "platform"
R.Set(th4740, KG.k_m41, R.Get(th4740, KG.k_e));
#line 293 "platform"
R.Set(th4740, KG.k_m42, R.Get(th4740, KG.k_f));
#line 293 "platform"
R.Set(th4740, KG.k_is2D, V.True);
return V.Undef;
}), _par4739);
R.Getter(_cls4739, false, KG.k_isIdentity, R.Fn("get isIdentity", 0, (V th4742) => {
V _t4743 = default, _t4744 = default, _t4745 = default, _t4746 = default, _t4747 = default;
#line 294 "platform"
return (R.T(_t4743 = (R.T(_t4744 = (R.T(_t4745 = (R.T(_t4746 = (R.T(_t4747 = V.Bool(R.SEq(R.Get(th4742, KG.k_a), ((V)1)))) ? V.Bool(R.SEq(R.Get(th4742, KG.k_b), ((V)0))) : _t4747)) ? V.Bool(R.SEq(R.Get(th4742, KG.k_c), ((V)0))) : _t4746)) ? V.Bool(R.SEq(R.Get(th4742, KG.k_d), ((V)1))) : _t4745)) ? V.Bool(R.SEq(R.Get(th4742, KG.k_e), ((V)0))) : _t4744)) ? V.Bool(R.SEq(R.Get(th4742, KG.k_f), ((V)0))) : _t4743);
return V.Undef;
}));
R.Method(_cls4739, false, KG.k_inverse, R.Fn("inverse", 0, (V th4748) => {
V _t4749 = default, _t4750 = default, _t4751 = default, _t4752 = default, _t4753 = default, _t4754 = default, _t4755 = default;
V a_910 = default;
V b_911 = default;
V c_912 = default;
V d_913 = default;
V e_914 = default;
V f_915 = default;
V det_916 = default;
#line 295 "platform"
_t4749 = th4748;
_t4750 = R.Get(_t4749, KG.k_a);
a_910 = _t4750;
_t4751 = R.Get(_t4749, KG.k_b);
b_911 = _t4751;
_t4752 = R.Get(_t4749, KG.k_c);
c_912 = _t4752;
_t4753 = R.Get(_t4749, KG.k_d);
d_913 = _t4753;
_t4754 = R.Get(_t4749, KG.k_e);
e_914 = _t4754;
_t4755 = R.Get(_t4749, KG.k_f);
f_915 = _t4755;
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
R.Method(_cls4739, false, KG.k_transformPoint, R.Fn("transformPoint", 1, (V th4756, V p_917) => {
#line 296 "platform"
return ((V)JsObject.New().P(KG.k_x, R.Add(R.Add(R.Mul(R.Get(th4756, KG.k_a), R.Get(p_917, KG.k_x)), R.Mul(R.Get(th4756, KG.k_c), R.Get(p_917, KG.k_y))), R.Get(th4756, KG.k_e))).P(KG.k_y, R.Add(R.Add(R.Mul(R.Get(th4756, KG.k_b), R.Get(p_917, KG.k_x)), R.Mul(R.Get(th4756, KG.k_d), R.Get(p_917, KG.k_y))), R.Get(th4756, KG.k_f))).P(KG.k_z, ((V)0)).P(KG.k_w, ((V)1)));
return V.Undef;
}));
DOMMatrix_70 = _cls4739;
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
V _par4757 = GL.c_Error.Get();
JsFunction _cls4757 = R.Class(R.Fn("DOMException", 2, (V th4758, V[] args4758) => {
V _t4759 = default;
V m_921 = default;
V n_922 = default;
m_921 = R.Arg(args4758, 0);
n_922 = R.Arg(args4758, 1);
#line 307 "platform"
R.SuperCall(_par4757, th4758, m_921);
#line 307 "platform"
R.Set(th4758, KG.k_name, (R.T(_t4759 = n_922) ? _t4759 : ((V)"Error")));
return V.Undef;
}), _par4757);
DOMException_77 = _cls4757;
}
#line 309 "platform"
{
V _par4760 = V.Undef;
JsFunction _cls4760 = R.Class(R.Fn("Event", 2, (V th4761, V[] args4761) => {
V _t4762 = default;
V type_923 = default;
V o_924 = default;
type_923 = R.Arg(args4761, 0);
o_924 = R.Arg(args4761, 1);
#line 309 "platform"
o_924 = (R.T(_t4762 = o_924) ? _t4762 : ((V)JsObject.New()));
#line 309 "platform"
R.Set(th4761, KG.k_type, type_923);
#line 309 "platform"
R.Set(th4761, KG.k_bubbles, V.Bool(!!R.T(R.Get(o_924, KG.k_bubbles))));
#line 309 "platform"
R.Set(th4761, KG.k_cancelable, V.Bool(!!R.T(R.Get(o_924, KG.k_cancelable))));
#line 309 "platform"
R.Set(th4761, KG.k_composed, V.Bool(!!R.T(R.Get(o_924, KG.k_composed))));
#line 309 "platform"
R.Set(th4761, KG.k_defaultPrevented, V.False);
#line 309 "platform"
R.Set(th4761, KG.k_target, V.Null);
#line 309 "platform"
R.Set(th4761, KG.k_currentTarget, V.Null);
#line 309 "platform"
R.Set(th4761, KG.k_eventPhase, ((V)0));
#line 309 "platform"
R.Set(th4761, KG.k_timeStamp, R.CallM(GL.c_performance.Get(), KG.k_now));
#line 309 "platform"
R.Set(th4761, KG.k_isTrusted, V.False);
#line 309 "platform"
R.Set(th4761, KG.k__stop, V.False);
#line 309 "platform"
R.Set(th4761, KG.k__stopImm, V.False);
return V.Undef;
}), _par4760);
R.Method(_cls4760, false, KG.k_preventDefault, R.Fn("preventDefault", 0, (V th4763) => {
#line 310 "platform"
if ((R.T(R.Get(th4763, KG.k_cancelable)) && !R.T(R.Get(th4763, KG.k__passive))))
{
#line 310 "platform"
R.Set(th4763, KG.k_defaultPrevented, V.True);
}
return V.Undef;
}));
R.Method(_cls4760, false, KG.k_stopPropagation, R.Fn("stopPropagation", 0, (V th4764) => {
#line 310 "platform"
R.Set(th4764, KG.k__stop, V.True);
return V.Undef;
}));
R.Method(_cls4760, false, KG.k_stopImmediatePropagation, R.Fn("stopImmediatePropagation", 0, (V th4765) => {
#line 310 "platform"
R.Set(th4765, KG.k__stop, V.True);
#line 310 "platform"
R.Set(th4765, KG.k__stopImm, V.True);
return V.Undef;
}));
R.Method(_cls4760, false, KG.k_composedPath, R.Fn("composedPath", 0, (V th4766) => {
V _t4767 = default;
V p_925 = default;
V n_926 = default;
#line 311 "platform"
p_925 = ((V)R.Arr());
#line 311 "platform"
n_926 = R.Get(th4766, KG.k_target);
#line 311 "platform"
while (R.T(n_926))
{
#line 311 "platform"
R.CallM(p_925, KG.k_push, n_926);
#line 311 "platform"
n_926 = (R.T(_t4767 = R.Get(n_926, KG.k_parentNode)) ? _t4767 : (R.SEq(n_926, document_384) ? window_2 : V.Null));
}
#line 311 "platform"
return p_925;
return V.Undef;
}));
R.Getter(_cls4760, false, KG.k_returnValue, R.Fn("get returnValue", 0, (V th4768) => {
#line 312 "platform"
return V.Bool(!R.T(R.Get(th4768, KG.k_defaultPrevented)));
return V.Undef;
}));
R.Getter(_cls4760, false, KG.k_cancelBubble, R.Fn("get cancelBubble", 0, (V th4769) => {
#line 312 "platform"
return R.Get(th4769, KG.k__stop);
return V.Undef;
}));
R.Setter(_cls4760, false, KG.k_cancelBubble, R.Fn("set cancelBubble", 1, (V th4770, V v_927) => {
#line 312 "platform"
if (R.T(v_927))
{
#line 312 "platform"
R.Set(th4770, KG.k__stop, V.True);
}
return V.Undef;
}));
Event_78 = _cls4760;
}
#line 313 "platform"
{
V _par4771 = Event_78;
JsFunction _cls4771 = R.Class(R.Fn("UIEvent", 2, (V th4772, V[] args4772) => {
V _t4773 = default, _t4774 = default;
V t_928 = default;
V o_929 = default;
t_928 = R.Arg(args4772, 0);
o_929 = R.Arg(args4772, 1);
#line 313 "platform"
R.SuperCall(_par4771, th4772, t_928, o_929);
#line 313 "platform"
o_929 = (R.T(_t4773 = o_929) ? _t4773 : ((V)JsObject.New()));
#line 313 "platform"
R.Set(th4772, KG.k_detail, (R.T(_t4774 = R.Get(o_929, KG.k_detail)) ? _t4774 : ((V)0)));
#line 313 "platform"
R.Set(th4772, KG.k_view, window_2);
return V.Undef;
}), _par4771);
UIEvent_79 = _cls4771;
}
#line 314 "platform"
{
V _par4775 = UIEvent_79;
JsFunction _cls4775 = R.Class(R.Fn("MouseEvent", 2, (V th4776, V[] args4776) => {
V _t4777 = default, _t4778 = default, _t4779 = default, _t4780 = default, _t4781 = default, _t4782 = default, _t4783 = default, _t4784 = default, _t4785 = default, _t4786 = default;
V t_930 = default;
V o_931 = default;
t_930 = R.Arg(args4776, 0);
o_931 = R.Arg(args4776, 1);
#line 314 "platform"
R.SuperCall(_par4775, th4776, t_930, o_931);
#line 314 "platform"
o_931 = (R.T(_t4777 = o_931) ? _t4777 : ((V)JsObject.New()));
#line 314 "platform"
R.Set(th4776, KG.k_clientX, (R.T(_t4778 = R.Get(o_931, KG.k_clientX)) ? _t4778 : ((V)0)));
#line 314 "platform"
R.Set(th4776, KG.k_clientY, (R.T(_t4779 = R.Get(o_931, KG.k_clientY)) ? _t4779 : ((V)0)));
#line 314 "platform"
R.Set(th4776, KG.k_pageX, R.Get(th4776, KG.k_clientX));
#line 314 "platform"
R.Set(th4776, KG.k_pageY, R.Get(th4776, KG.k_clientY));
#line 314 "platform"
R.Set(th4776, KG.k_screenX, R.Get(th4776, KG.k_clientX));
#line 314 "platform"
R.Set(th4776, KG.k_screenY, R.Get(th4776, KG.k_clientY));
#line 314 "platform"
R.Set(th4776, KG.k_offsetX, (R.T(_t4780 = R.Get(o_931, KG.k_offsetX)) ? _t4780 : ((V)0)));
#line 314 "platform"
R.Set(th4776, KG.k_offsetY, (R.T(_t4781 = R.Get(o_931, KG.k_offsetY)) ? _t4781 : ((V)0)));
#line 314 "platform"
R.Set(th4776, KG.k_button, (R.T(_t4782 = R.Get(o_931, KG.k_button)) ? _t4782 : ((V)0)));
#line 314 "platform"
R.Set(th4776, KG.k_buttons, (R.T(_t4783 = R.Get(o_931, KG.k_buttons)) ? _t4783 : ((V)0)));
#line 314 "platform"
R.Set(th4776, KG.k_ctrlKey, V.Bool(!!R.T(R.Get(o_931, KG.k_ctrlKey))));
#line 314 "platform"
R.Set(th4776, KG.k_shiftKey, V.Bool(!!R.T(R.Get(o_931, KG.k_shiftKey))));
#line 314 "platform"
R.Set(th4776, KG.k_altKey, V.Bool(!!R.T(R.Get(o_931, KG.k_altKey))));
#line 314 "platform"
R.Set(th4776, KG.k_metaKey, V.Bool(!!R.T(R.Get(o_931, KG.k_metaKey))));
#line 314 "platform"
R.Set(th4776, KG.k_relatedTarget, (R.T(_t4784 = R.Get(o_931, KG.k_relatedTarget)) ? _t4784 : V.Null));
#line 314 "platform"
R.Set(th4776, KG.k_movementX, (R.T(_t4785 = R.Get(o_931, KG.k_movementX)) ? _t4785 : ((V)0)));
#line 314 "platform"
R.Set(th4776, KG.k_movementY, (R.T(_t4786 = R.Get(o_931, KG.k_movementY)) ? _t4786 : ((V)0)));
return V.Undef;
}), _par4775);
R.Getter(_cls4775, false, KG.k_x, R.Fn("get x", 0, (V th4787) => {
#line 315 "platform"
return R.Get(th4787, KG.k_clientX);
return V.Undef;
}));
R.Getter(_cls4775, false, KG.k_y, R.Fn("get y", 0, (V th4788) => {
#line 315 "platform"
return R.Get(th4788, KG.k_clientY);
return V.Undef;
}));
MouseEvent_80 = _cls4775;
}
#line 316 "platform"
{
V _par4789 = MouseEvent_80;
JsFunction _cls4789 = R.Class(R.Fn("PointerEvent", 2, (V th4790, V[] args4790) => {
V _t4791 = default, _t4792 = default, _t4793 = default, _t4794 = default, _t4795 = default, _t4796 = default;
V t_932 = default;
V o_933 = default;
t_932 = R.Arg(args4790, 0);
o_933 = R.Arg(args4790, 1);
#line 316 "platform"
R.SuperCall(_par4789, th4790, t_932, o_933);
#line 316 "platform"
o_933 = (R.T(_t4791 = o_933) ? _t4791 : ((V)JsObject.New()));
#line 316 "platform"
R.Set(th4790, KG.k_pointerId, (R.T(_t4792 = R.Get(o_933, KG.k_pointerId)) ? _t4792 : ((V)0)));
#line 316 "platform"
R.Set(th4790, KG.k_pointerType, (R.T(_t4793 = R.Get(o_933, KG.k_pointerType)) ? _t4793 : ((V)"mouse")));
#line 316 "platform"
R.Set(th4790, KG.k_isPrimary, (!(R.Get(o_933, KG.k_isPrimary)).IsUndef ? R.Get(o_933, KG.k_isPrimary) : V.True));
#line 316 "platform"
R.Set(th4790, KG.k_width, (R.T(_t4794 = R.Get(o_933, KG.k_width)) ? _t4794 : ((V)1)));
#line 316 "platform"
R.Set(th4790, KG.k_height, (R.T(_t4795 = R.Get(o_933, KG.k_height)) ? _t4795 : ((V)1)));
#line 316 "platform"
R.Set(th4790, KG.k_pressure, (R.T(_t4796 = R.Get(o_933, KG.k_pressure)) ? _t4796 : ((V)0)));
return V.Undef;
}), _par4789);
PointerEvent_81 = _cls4789;
}
#line 317 "platform"
{
V _par4797 = MouseEvent_80;
JsFunction _cls4797 = R.Class(R.Fn("WheelEvent", 2, (V th4798, V[] args4798) => {
V _t4799 = default, _t4800 = default, _t4801 = default;
V t_934 = default;
V o_935 = default;
t_934 = R.Arg(args4798, 0);
o_935 = R.Arg(args4798, 1);
#line 317 "platform"
R.SuperCall(_par4797, th4798, t_934, o_935);
#line 317 "platform"
o_935 = (R.T(_t4799 = o_935) ? _t4799 : ((V)JsObject.New()));
#line 317 "platform"
R.Set(th4798, KG.k_deltaX, (R.T(_t4800 = R.Get(o_935, KG.k_deltaX)) ? _t4800 : ((V)0)));
#line 317 "platform"
R.Set(th4798, KG.k_deltaY, (R.T(_t4801 = R.Get(o_935, KG.k_deltaY)) ? _t4801 : ((V)0)));
#line 317 "platform"
R.Set(th4798, KG.k_deltaMode, ((V)0));
return V.Undef;
}), _par4797);
WheelEvent_82 = _cls4797;
}
#line 318 "platform"
{
V _par4802 = UIEvent_79;
JsFunction _cls4802 = R.Class(R.Fn("KeyboardEvent", 2, (V th4803, V[] args4803) => {
V _t4804 = default, _t4805 = default, _t4806 = default, _t4807 = default;
V t_936 = default;
V o_937 = default;
t_936 = R.Arg(args4803, 0);
o_937 = R.Arg(args4803, 1);
#line 318 "platform"
R.SuperCall(_par4802, th4803, t_936, o_937);
#line 318 "platform"
o_937 = (R.T(_t4804 = o_937) ? _t4804 : ((V)JsObject.New()));
#line 318 "platform"
R.Set(th4803, KG.k_key, (R.T(_t4805 = R.Get(o_937, KG.k_key)) ? _t4805 : ((V)"")));
#line 318 "platform"
R.Set(th4803, KG.k_code, (R.T(_t4806 = R.Get(o_937, KG.k_code)) ? _t4806 : ((V)"")));
#line 318 "platform"
R.Set(th4803, KG.k_repeat, V.Bool(!!R.T(R.Get(o_937, KG.k_repeat))));
#line 318 "platform"
R.Set(th4803, KG.k_ctrlKey, V.Bool(!!R.T(R.Get(o_937, KG.k_ctrlKey))));
#line 318 "platform"
R.Set(th4803, KG.k_shiftKey, V.Bool(!!R.T(R.Get(o_937, KG.k_shiftKey))));
#line 318 "platform"
R.Set(th4803, KG.k_altKey, V.Bool(!!R.T(R.Get(o_937, KG.k_altKey))));
#line 318 "platform"
R.Set(th4803, KG.k_metaKey, V.Bool(!!R.T(R.Get(o_937, KG.k_metaKey))));
#line 318 "platform"
R.Set(th4803, KG.k_keyCode, (R.T(_t4807 = R.Get(o_937, KG.k_keyCode)) ? _t4807 : ((V)0)));
#line 318 "platform"
R.Set(th4803, KG.k_which, R.Get(th4803, KG.k_keyCode));
#line 318 "platform"
R.Set(th4803, KG.k_location, ((V)0));
#line 318 "platform"
R.Set(th4803, KG.k_isComposing, V.False);
return V.Undef;
}), _par4802);
KeyboardEvent_83 = _cls4802;
}
#line 319 "platform"
{
V _par4808 = V.Undef;
JsFunction _cls4808 = R.Class(R.Fn("Touch", 1, (V th4809, V[] args4809) => {
V o_938 = default;
o_938 = R.Arg(args4809, 0);
#line 319 "platform"
R.Set(th4809, KG.k_identifier, R.Get(o_938, KG.k_identifier));
#line 319 "platform"
R.Set(th4809, KG.k_target, R.Get(o_938, KG.k_target));
#line 319 "platform"
R.Set(th4809, KG.k_clientX, R.Get(o_938, KG.k_clientX));
#line 319 "platform"
R.Set(th4809, KG.k_clientY, R.Get(o_938, KG.k_clientY));
#line 319 "platform"
R.Set(th4809, KG.k_pageX, R.Get(o_938, KG.k_clientX));
#line 319 "platform"
R.Set(th4809, KG.k_pageY, R.Get(o_938, KG.k_clientY));
#line 319 "platform"
R.Set(th4809, KG.k_screenX, R.Get(o_938, KG.k_clientX));
#line 319 "platform"
R.Set(th4809, KG.k_screenY, R.Get(o_938, KG.k_clientY));
#line 319 "platform"
R.Set(th4809, KG.k_radiusX, ((V)1));
#line 319 "platform"
R.Set(th4809, KG.k_radiusY, ((V)1));
#line 319 "platform"
R.Set(th4809, KG.k_force, ((V)1));
return V.Undef;
}), _par4808);
Touch_84 = _cls4808;
}
#line 320 "platform"
{
V _par4810 = GL.c_Array.Get();
JsFunction _cls4810 = R.Class(R.Fn("TouchList", 0, (V th4810, V[] a4810) => { R.SuperCall(_par4810, th4810, a4810); return V.Undef; }), _par4810);
R.Method(_cls4810, false, KG.k_item, R.Fn("item", 1, (V th4811, V i_939) => {
V _t4812 = default;
#line 320 "platform"
return (R.T(_t4812 = R.GetI(th4811, i_939)) ? _t4812 : V.Null);
return V.Undef;
}));
TouchList_85 = _cls4810;
}
#line 321 "platform"
{
V _par4813 = UIEvent_79;
JsFunction _cls4813 = R.Class(R.Fn("TouchEvent", 2, (V th4814, V[] args4814) => {
V _t4815 = default, _t4816 = default, _t4817 = default, _t4818 = default;
V t_940 = default;
V o_941 = default;
t_940 = R.Arg(args4814, 0);
o_941 = R.Arg(args4814, 1);
#line 321 "platform"
R.SuperCall(_par4813, th4814, t_940, o_941);
#line 321 "platform"
o_941 = (R.T(_t4815 = o_941) ? _t4815 : ((V)JsObject.New()));
#line 321 "platform"
R.Set(th4814, KG.k_touches, (R.T(_t4816 = R.Get(o_941, KG.k_touches)) ? _t4816 : R.New(TouchList_85)));
#line 321 "platform"
R.Set(th4814, KG.k_targetTouches, (R.T(_t4817 = R.Get(o_941, KG.k_targetTouches)) ? _t4817 : R.New(TouchList_85)));
#line 321 "platform"
R.Set(th4814, KG.k_changedTouches, (R.T(_t4818 = R.Get(o_941, KG.k_changedTouches)) ? _t4818 : R.New(TouchList_85)));
#line 321 "platform"
R.Set(th4814, KG.k_ctrlKey, R.Set(th4814, KG.k_shiftKey, R.Set(th4814, KG.k_altKey, R.Set(th4814, KG.k_metaKey, V.False))));
return V.Undef;
}), _par4813);
TouchEvent_86 = _cls4813;
}
#line 322 "platform"
{
V _par4819 = UIEvent_79;
JsFunction _cls4819 = R.Class(R.Fn("FocusEvent", 2, (V th4820, V[] args4820) => {
V _t4821 = default, _t4822 = default;
V t_942 = default;
V o_943 = default;
t_942 = R.Arg(args4820, 0);
o_943 = R.Arg(args4820, 1);
#line 322 "platform"
R.SuperCall(_par4819, th4820, t_942, o_943);
#line 322 "platform"
R.Set(th4820, KG.k_relatedTarget, (R.T(_t4821 = (R.T(_t4822 = o_943) ? R.Get(o_943, KG.k_relatedTarget) : _t4822)) ? _t4821 : V.Null));
return V.Undef;
}), _par4819);
FocusEvent_87 = _cls4819;
}
#line 323 "platform"
{
V _par4823 = UIEvent_79;
JsFunction _cls4823 = R.Class(R.Fn("InputEvent", 2, (V th4824, V[] args4824) => {
V _t4825 = default, _t4826 = default, _t4827 = default;
V t_944 = default;
V o_945 = default;
t_944 = R.Arg(args4824, 0);
o_945 = R.Arg(args4824, 1);
#line 323 "platform"
R.SuperCall(_par4823, th4824, t_944, o_945);
#line 323 "platform"
o_945 = (R.T(_t4825 = o_945) ? _t4825 : ((V)JsObject.New()));
#line 323 "platform"
R.Set(th4824, KG.k_data, (R.T(_t4826 = R.Get(o_945, KG.k_data)) ? _t4826 : V.Null));
#line 323 "platform"
R.Set(th4824, KG.k_inputType, (R.T(_t4827 = R.Get(o_945, KG.k_inputType)) ? _t4827 : ((V)"")));
return V.Undef;
}), _par4823);
InputEvent_88 = _cls4823;
}
#line 324 "platform"
{
V _par4828 = Event_78;
JsFunction _cls4828 = R.Class(R.Fn("CustomEvent", 2, (V th4829, V[] args4829) => {
V t_946 = default;
V o_947 = default;
t_946 = R.Arg(args4829, 0);
o_947 = R.Arg(args4829, 1);
#line 324 "platform"
R.SuperCall(_par4828, th4829, t_946, o_947);
#line 324 "platform"
R.Set(th4829, KG.k_detail, ((R.T(o_947) && !(R.Get(o_947, KG.k_detail)).IsUndef) ? R.Get(o_947, KG.k_detail) : V.Null));
return V.Undef;
}), _par4828);
CustomEvent_89 = _cls4828;
}
#line 325 "platform"
{
V _par4830 = Event_78;
JsFunction _cls4830 = R.Class(R.Fn("ErrorEvent", 2, (V th4831, V[] args4831) => {
V _t4832 = default, _t4833 = default, _t4834 = default;
V t_948 = default;
V o_949 = default;
t_948 = R.Arg(args4831, 0);
o_949 = R.Arg(args4831, 1);
#line 325 "platform"
R.SuperCall(_par4830, th4831, t_948, o_949);
#line 325 "platform"
o_949 = (R.T(_t4832 = o_949) ? _t4832 : ((V)JsObject.New()));
#line 325 "platform"
R.Set(th4831, KG.k_message, (R.T(_t4833 = R.Get(o_949, KG.k_message)) ? _t4833 : ((V)"")));
#line 325 "platform"
R.Set(th4831, KG.k_error, (R.T(_t4834 = R.Get(o_949, KG.k_error)) ? _t4834 : V.Null));
return V.Undef;
}), _par4830);
ErrorEvent_90 = _cls4830;
}
#line 326 "platform"
{
V _par4835 = Event_78;
JsFunction _cls4835 = R.Class(R.Fn("MessageEvent", 2, (V th4836, V[] args4836) => {
V _t4837 = default;
V t_950 = default;
V o_951 = default;
t_950 = R.Arg(args4836, 0);
o_951 = R.Arg(args4836, 1);
#line 326 "platform"
R.SuperCall(_par4835, th4836, t_950, o_951);
#line 326 "platform"
o_951 = (R.T(_t4837 = o_951) ? _t4837 : ((V)JsObject.New()));
#line 326 "platform"
R.Set(th4836, KG.k_data, R.Get(o_951, KG.k_data));
return V.Undef;
}), _par4835);
MessageEvent_91 = _cls4835;
}
#line 327 "platform"
{
V _par4838 = Event_78;
JsFunction _cls4838 = R.Class(R.Fn("CloseEvent", 2, (V th4839, V[] args4839) => {
V _t4840 = default, _t4841 = default, _t4842 = default;
V t_952 = default;
V o_953 = default;
t_952 = R.Arg(args4839, 0);
o_953 = R.Arg(args4839, 1);
#line 327 "platform"
R.SuperCall(_par4838, th4839, t_952, o_953);
#line 327 "platform"
o_953 = (R.T(_t4840 = o_953) ? _t4840 : ((V)JsObject.New()));
#line 327 "platform"
R.Set(th4839, KG.k_code, (R.T(_t4841 = R.Get(o_953, KG.k_code)) ? _t4841 : ((V)1000)));
#line 327 "platform"
R.Set(th4839, KG.k_reason, (R.T(_t4842 = R.Get(o_953, KG.k_reason)) ? _t4842 : ((V)"")));
#line 327 "platform"
R.Set(th4839, KG.k_wasClean, V.Bool(!!R.T(R.Get(o_953, KG.k_wasClean))));
return V.Undef;
}), _par4838);
CloseEvent_92 = _cls4838;
}
#line 328 "platform"
{
V _par4843 = V.Undef;
JsFunction _cls4843 = R.Class(R.Fn("EventTarget", 0, (V th4843, V[] a4843) => V.Undef), _par4843);
R.Method(_cls4843, false, KG.k_addEventListener, R.Fn("addEventListener", 3, (V th4844, V t_954, V fn_955, V o_956) => {
V _t4845 = default, _t4846 = default;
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
L_958 = (R.T(_t4845 = R.Get(th4844, KG.k__ls)) ? _t4845 : R.Set(th4844, KG.k__ls, ((V)JsObject.New())));
#line 329 "platform"
a_959 = (R.T(_t4846 = R.GetI(L_958, t_954)) ? _t4846 : R.SetI(L_958, t_954, ((V)R.Arr())));
#line 329 "platform"
{
foreach (V _it4847 in R.Iter(a_959))
{
V e_960 = default;
e_960 = _it4847;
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
R.Method(_cls4843, false, KG.k_removeEventListener, R.Fn("removeEventListener", 3, (V th4848, V t_961, V fn_962, V o_963) => {
V _t4849 = default;
V cap_964 = default;
V a_965 = default;
V i_966 = default;
#line 330 "platform"
cap_964 = (R.SEq(((V)R.TypeOf(o_963)), ((V)"boolean")) ? o_963 : V.Bool(!!(R.T(o_963) && R.T(R.Get(o_963, KG.k_capture)))));
#line 330 "platform"
a_965 = (R.T(_t4849 = R.Get(th4848, KG.k__ls)) ? R.GetI(R.Get(th4848, KG.k__ls), t_961) : _t4849);
#line 330 "platform"
if (!R.T(a_965))
{
#line 330 "platform"
return V.Undef;
}
#line 330 "platform"
i_966 = R.CallM(a_965, KG.k_findIndex, ((V)R.Fn("", 1, (V _ath4850, V e_967) => {
V _t4851 = default;
return (R.T(_t4851 = V.Bool(R.SEq(R.Get(e_967, KG.k_fn), fn_962))) ? V.Bool(R.SEq(R.Get(e_967, KG.k_cap), cap_964)) : _t4851);
})));
#line 330 "platform"
if (R.Ge(i_966, ((V)0)))
{
#line 330 "platform"
R.CallM(a_965, KG.k_splice, i_966, ((V)1));
}
return V.Undef;
}));
R.Method(_cls4843, false, KG.k__fire, R.Fn("_fire", 2, (V th4852, V ev_968, V phaseCap_969) => {
V _t4853 = default;
V a_970 = default;
#line 331 "platform"
a_970 = (R.T(_t4853 = R.Get(th4852, KG.k__ls)) ? R.GetI(R.Get(th4852, KG.k__ls), R.Get(ev_968, KG.k_type)) : _t4853);
#line 331 "platform"
R.Set(ev_968, KG.k_currentTarget, th4852);
#line 332 "platform"
if ((R.T(a_970) && R.T(R.Get(a_970, KG.k_length))))
{
#line 332 "platform"
{
foreach (V _it4854 in R.Iter(R.CallM(a_970, KG.k_slice)))
{
V e_971 = default;
e_971 = _it4854;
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
R.CallM(th4852, KG.k_removeEventListener, R.Get(ev_968, KG.k_type), R.Get(e_971, KG.k_fn), R.Get(e_971, KG.k_cap));
}
#line 332 "platform"
R.Set(ev_968, KG.k__passive, R.Get(e_971, KG.k_passive));
#line 332 "platform"
R.Call(__call_94, V.Undef, R.Get(e_971, KG.k_fn), th4852, ev_968);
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
h_972 = R.GetI(th4852, R.Add(((V)"on"), R.Get(ev_968, KG.k_type)));
#line 333 "platform"
if ((R.SEq(((V)R.TypeOf(h_972)), ((V)"function")) && !R.T(R.Get(th4852, KG.k__onSkip))))
{
V r_973 = default;
#line 333 "platform"
r_973 = R.Call(__call_94, V.Undef, h_972, th4852, ev_968);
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
R.Method(_cls4843, false, KG.k_dispatchEvent, R.Fn("dispatchEvent", 1, (V th4855, V ev_974) => {
V _t4856 = default, _t4857 = default;
V path_975 = default;
V n_976 = default;
#line 334 "platform"
R.Set(ev_974, KG.k_target, th4855);
#line 334 "platform"
path_975 = ((V)R.Arr());
#line 334 "platform"
n_976 = (R.T(_t4856 = R.Get(th4855, KG.k_parentNode)) ? _t4856 : (R.SEq(th4855, document_384) ? window_2 : V.Null));
#line 334 "platform"
while (R.T(n_976))
{
#line 334 "platform"
R.CallM(path_975, KG.k_push, n_976);
#line 334 "platform"
n_976 = (R.T(_t4857 = R.Get(n_976, KG.k_parentNode)) ? _t4857 : (R.SEq(n_976, document_384) ? window_2 : V.Null));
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
R.CallM(th4855, KG.k__fire2, ev_974);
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
R.Method(_cls4843, false, KG.k__fire2, R.Fn("_fire2", 1, (V th4858, V ev_979) => {
V _t4859 = default;
V a_980 = default;
#line 339 "platform"
a_980 = (R.T(_t4859 = R.Get(th4858, KG.k__ls)) ? R.GetI(R.Get(th4858, KG.k__ls), R.Get(ev_979, KG.k_type)) : _t4859);
#line 339 "platform"
R.Set(ev_979, KG.k_currentTarget, th4858);
#line 339 "platform"
if (R.T(a_980))
{
#line 339 "platform"
{
foreach (V _it4860 in R.Iter(R.CallM(a_980, KG.k_slice)))
{
V e_981 = default;
e_981 = _it4860;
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
R.CallM(th4858, KG.k_removeEventListener, R.Get(ev_979, KG.k_type), R.Get(e_981, KG.k_fn), R.Get(e_981, KG.k_cap));
}
#line 339 "platform"
R.Set(ev_979, KG.k__passive, R.Get(e_981, KG.k_passive));
#line 339 "platform"
R.Call(__call_94, V.Undef, R.Get(e_981, KG.k_fn), th4858, ev_979);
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
h_982 = R.GetI(th4858, R.Add(((V)"on"), R.Get(ev_979, KG.k_type)));
#line 340 "platform"
if (R.SEq(((V)R.TypeOf(h_982)), ((V)"function")))
{
V r_983 = default;
#line 340 "platform"
r_983 = R.Call(__call_94, V.Undef, h_982, th4858, ev_979);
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
EventTarget_93 = _cls4843;
}
#line 342 "platform"
#line 343 "platform"
#line 345 "platform"
__VOID_96 = R.New(GL.c_Set.Get(), ((V)R.Arr(((V)"area"), ((V)"base"), ((V)"br"), ((V)"col"), ((V)"embed"), ((V)"hr"), ((V)"img"), ((V)"input"), ((V)"link"), ((V)"meta"), ((V)"param"), ((V)"source"), ((V)"track"), ((V)"wbr"))));
#line 346 "platform"
{
V _par4861 = EventTarget_93;
JsFunction _cls4861 = R.Class(R.Fn("Node", 0, (V th4862, V[] args4862) => {
V _t4863 = default;
#line 347 "platform"
R.SuperCall(_par4861, th4862);
#line 347 "platform"
R.Set(th4862, KG.k_parentNode, V.Null);
#line 347 "platform"
R.Set(th4862, KG.k_childNodes, ((V)R.Arr()));
#line 347 "platform"
R.Set(th4862, KG.k_ownerDocument, (R.T(_t4863 = R.Get(GL.c_globalThis.Get(), KG.k_document)) ? _t4863 : V.Null));
return V.Undef;
}), _par4861);
R.Getter(_cls4861, false, KG.k_parentElement, R.Fn("get parentElement", 0, (V th4864) => {
V p_991 = default;
#line 348 "platform"
p_991 = R.Get(th4864, KG.k_parentNode);
#line 348 "platform"
return ((R.T(p_991) && R.SEq(R.Get(p_991, KG.k_nodeType), ((V)1))) ? p_991 : V.Null);
return V.Undef;
}));
R.Getter(_cls4861, false, KG.k_firstChild, R.Fn("get firstChild", 0, (V th4865) => {
V _t4866 = default;
#line 349 "platform"
return (R.T(_t4866 = R.GetI(R.Get(th4865, KG.k_childNodes), ((V)0))) ? _t4866 : V.Null);
return V.Undef;
}));
R.Getter(_cls4861, false, KG.k_lastChild, R.Fn("get lastChild", 0, (V th4867) => {
V _t4868 = default;
#line 349 "platform"
return (R.T(_t4868 = R.GetI(R.Get(th4867, KG.k_childNodes), R.Sub(R.Get(R.Get(th4867, KG.k_childNodes), KG.k_length), ((V)1)))) ? _t4868 : V.Null);
return V.Undef;
}));
R.Getter(_cls4861, false, KG.k_nextSibling, R.Fn("get nextSibling", 0, (V th4869) => {
V _t4870 = default;
V p_992 = default;
V i_993 = default;
#line 350 "platform"
p_992 = R.Get(th4869, KG.k_parentNode);
#line 350 "platform"
if (!R.T(p_992))
{
#line 350 "platform"
return V.Null;
}
#line 350 "platform"
i_993 = R.CallM(R.Get(p_992, KG.k_childNodes), KG.k_indexOf, th4869);
#line 350 "platform"
return (R.T(_t4870 = R.GetI(R.Get(p_992, KG.k_childNodes), R.Add(i_993, ((V)1)))) ? _t4870 : V.Null);
return V.Undef;
}));
R.Getter(_cls4861, false, KG.k_previousSibling, R.Fn("get previousSibling", 0, (V th4871) => {
V p_994 = default;
V i_995 = default;
#line 351 "platform"
p_994 = R.Get(th4871, KG.k_parentNode);
#line 351 "platform"
if (!R.T(p_994))
{
#line 351 "platform"
return V.Null;
}
#line 351 "platform"
i_995 = R.CallM(R.Get(p_994, KG.k_childNodes), KG.k_indexOf, th4871);
#line 351 "platform"
return (R.Gt(i_995, ((V)0)) ? R.GetI(R.Get(p_994, KG.k_childNodes), R.Sub(i_995, ((V)1))) : V.Null);
return V.Undef;
}));
R.Getter(_cls4861, false, KG.k_isConnected, R.Fn("get isConnected", 0, (V th4872) => {
V n_996 = default;
#line 352 "platform"
n_996 = th4872;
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
R.Method(_cls4861, false, KG.k_hasChildNodes, R.Fn("hasChildNodes", 0, (V th4873) => {
#line 353 "platform"
return V.Bool(R.Gt(R.Get(R.Get(th4873, KG.k_childNodes), KG.k_length), ((V)0)));
return V.Undef;
}));
R.Method(_cls4861, false, KG.k_contains, R.Fn("contains", 1, (V th4874, V o_997) => {
#line 354 "platform"
while (R.T(o_997))
{
#line 354 "platform"
if (R.SEq(o_997, th4874))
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
R.Method(_cls4861, false, KG.k_getRootNode, R.Fn("getRootNode", 0, (V th4875) => {
V n_998 = default;
#line 355 "platform"
n_998 = th4875;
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
R.Method(_cls4861, false, KG.k__adopt, R.Fn("_adopt", 1, (V th4876, V n_999) => {
#line 356 "platform"
if (R.SEq(R.Get(n_999, KG.k_nodeType), ((V)11)))
{
V k_1000 = default;
#line 356 "platform"
k_1000 = R.CallM(R.Get(n_999, KG.k_childNodes), KG.k_slice);
#line 356 "platform"
{
foreach (V _it4877 in R.Iter(k_1000))
{
V c_1001 = default;
c_1001 = _it4877;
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
if (R.T(R.CallM(n_999, KG.k_contains, th4876)))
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
R.Method(_cls4861, false, KG.k_appendChild, R.Fn("appendChild", 1, (V th4878, V n_1002) => {
V ks_1003 = default;
#line 357 "platform"
ks_1003 = R.CallM(th4878, KG.k__adopt, n_1002);
#line 357 "platform"
{
foreach (V _it4879 in R.Iter(ks_1003))
{
V k_1004 = default;
k_1004 = _it4879;
{
#line 357 "platform"
R.Set(k_1004, KG.k_parentNode, th4878);
#line 357 "platform"
R.CallM(R.Get(th4878, KG.k_childNodes), KG.k_push, k_1004);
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
R.Method(_cls4861, false, KG.k_insertBefore, R.Fn("insertBefore", 2, (V th4880, V n_1005, V ref_1006) => {
V ks_1007 = default;
V i_1008 = default;
#line 358 "platform"
if (!R.T(ref_1006))
{
#line 358 "platform"
return R.CallM(th4880, KG.k_appendChild, n_1005);
}
#line 358 "platform"
if (R.SNe(R.Get(ref_1006, KG.k_parentNode), th4880))
{
#line 358 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"NotFoundError"), ((V)"NotFoundError")));
}
#line 358 "platform"
ks_1007 = R.CallM(th4880, KG.k__adopt, n_1005);
#line 358 "platform"
i_1008 = R.CallM(R.Get(th4880, KG.k_childNodes), KG.k_indexOf, ref_1006);
#line 358 "platform"
{
foreach (V _it4881 in R.Iter(ks_1007))
{
V k_1009 = default;
k_1009 = _it4881;
{
#line 358 "platform"
R.Set(k_1009, KG.k_parentNode, th4880);
#line 358 "platform"
R.CallM(R.Get(th4880, KG.k_childNodes), KG.k_splice, R.PostInc(ref i_1008, 1), ((V)0), k_1009);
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
R.Method(_cls4861, false, KG.k_removeChild, R.Fn("removeChild", 1, (V th4882, V n_1010) => {
V i_1011 = default;
#line 359 "platform"
i_1011 = R.CallM(R.Get(th4882, KG.k_childNodes), KG.k_indexOf, n_1010);
#line 359 "platform"
if (R.Lt(i_1011, ((V)0)))
{
#line 359 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"Failed to execute 'removeChild' on 'Node': The node to be removed is not a child of this node."), ((V)"NotFoundError")));
}
#line 359 "platform"
R.CallM(R.Get(th4882, KG.k_childNodes), KG.k_splice, i_1011, ((V)1));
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
R.Method(_cls4861, false, KG.k_replaceChild, R.Fn("replaceChild", 2, (V th4883, V n_1012, V old_1013) => {
#line 360 "platform"
R.CallM(th4883, KG.k_insertBefore, n_1012, old_1013);
#line 360 "platform"
R.CallM(th4883, KG.k_removeChild, old_1013);
#line 360 "platform"
return old_1013;
return V.Undef;
}));
R.Method(_cls4861, false, KG.k_cloneNode, R.Fn("cloneNode", 1, (V th4884, V deep_1014) => {
V c_1015 = default;
#line 361 "platform"
c_1015 = R.CallM(th4884, KG.k__clone);
#line 361 "platform"
if (R.T(deep_1014))
{
#line 361 "platform"
{
foreach (V _it4885 in R.Iter(R.Get(th4884, KG.k_childNodes)))
{
V k_1016 = default;
k_1016 = _it4885;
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
R.Getter(_cls4861, false, KG.k_textContent, R.Fn("get textContent", 0, (V th4886) => {
V s_1017 = default;
#line 362 "platform"
s_1017 = ((V)"");
#line 362 "platform"
{
foreach (V _it4887 in R.Iter(R.Get(th4886, KG.k_childNodes)))
{
V c_1018 = default;
c_1018 = _it4887;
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
R.Setter(_cls4861, false, KG.k_textContent, R.Fn("set textContent", 1, (V th4888, V v_1019) => {
#line 363 "platform"
{
foreach (V _it4889 in R.Iter(R.Get(th4888, KG.k_childNodes)))
{
V c_1020 = default;
c_1020 = _it4889;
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
R.Set(th4888, KG.k_childNodes, ((V)R.Arr()));
#line 363 "platform"
v_1019 = ((v_1019).IsNullish ? ((V)"") : R.Call(GL.c_String.Get(), V.Undef, v_1019));
#line 363 "platform"
if (R.SNe(v_1019, ((V)"")))
{
V t_1021 = default;
#line 363 "platform"
t_1021 = R.New(Text_100, v_1019);
#line 363 "platform"
R.Set(t_1021, KG.k_parentNode, th4888);
#line 363 "platform"
R.CallM(R.Get(th4888, KG.k_childNodes), KG.k_push, t_1021);
}
#line 363 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls4861, false, KG.k_nodeValue, R.Fn("get nodeValue", 0, (V th4890) => {
#line 364 "platform"
return V.Null;
return V.Undef;
}));
R.Method(_cls4861, false, KG.k_remove, R.Fn("remove", 0, (V th4891) => {
#line 365 "platform"
if (R.T(R.Get(th4891, KG.k_parentNode)))
{
#line 365 "platform"
R.CallM(R.Get(th4891, KG.k_parentNode), KG.k_removeChild, th4891);
}
return V.Undef;
}));
R.Method(_cls4861, false, KG.k__nodes, R.Fn("_nodes", 1, (V th4892, V args_1022) => {
#line 366 "platform"
return R.CallM(args_1022, KG.k_map, ((V)R.Fn("", 1, (V _ath4893, V a_1023) => {
return (R.SEq(((V)R.TypeOf(a_1023)), ((V)"string")) ? R.New(Text_100, a_1023) : a_1023);
})));
return V.Undef;
}));
R.Method(_cls4861, false, KG.k_before, R.Fn("before", 0, (V th4894, V[] args4894) => {
V a_1024 = default;
V p_1025 = default;
a_1024 = R.Rest(args4894, 0);
#line 367 "platform"
p_1025 = R.Get(th4894, KG.k_parentNode);
#line 367 "platform"
if (!R.T(p_1025))
{
#line 367 "platform"
return V.Undef;
}
#line 367 "platform"
{
foreach (V _it4895 in R.Iter(R.CallM(th4894, KG.k__nodes, a_1024)))
{
V n_1026 = default;
n_1026 = _it4895;
{
#line 367 "platform"
R.CallM(p_1025, KG.k_insertBefore, n_1026, th4894);
}
}
}
return V.Undef;
}));
R.Method(_cls4861, false, KG.k_after, R.Fn("after", 0, (V th4896, V[] args4896) => {
V a_1027 = default;
V p_1028 = default;
V ref_1029 = default;
a_1027 = R.Rest(args4896, 0);
#line 368 "platform"
p_1028 = R.Get(th4896, KG.k_parentNode);
#line 368 "platform"
if (!R.T(p_1028))
{
#line 368 "platform"
return V.Undef;
}
#line 368 "platform"
ref_1029 = R.Get(th4896, KG.k_nextSibling);
#line 368 "platform"
{
foreach (V _it4897 in R.Iter(R.CallM(th4896, KG.k__nodes, a_1027)))
{
V n_1030 = default;
n_1030 = _it4897;
{
#line 368 "platform"
R.CallM(p_1028, KG.k_insertBefore, n_1030, ref_1029);
}
}
}
return V.Undef;
}));
R.Method(_cls4861, false, KG.k_replaceWith, R.Fn("replaceWith", 0, (V th4898, V[] args4898) => {
V a_1031 = default;
V p_1032 = default;
V ref_1033 = default;
a_1031 = R.Rest(args4898, 0);
#line 369 "platform"
p_1032 = R.Get(th4898, KG.k_parentNode);
#line 369 "platform"
if (!R.T(p_1032))
{
#line 369 "platform"
return V.Undef;
}
#line 369 "platform"
ref_1033 = R.Get(th4898, KG.k_nextSibling);
#line 369 "platform"
R.CallM(p_1032, KG.k_removeChild, th4898);
#line 369 "platform"
{
foreach (V _it4899 in R.Iter(R.CallM(th4898, KG.k__nodes, a_1031)))
{
V n_1034 = default;
n_1034 = _it4899;
{
#line 369 "platform"
R.CallM(p_1032, KG.k_insertBefore, n_1034, ref_1033);
}
}
}
return V.Undef;
}));
R.Method(_cls4861, false, KG.k_append, R.Fn("append", 0, (V th4900, V[] args4900) => {
V a_1035 = default;
a_1035 = R.Rest(args4900, 0);
#line 370 "platform"
{
foreach (V _it4901 in R.Iter(R.CallM(th4900, KG.k__nodes, a_1035)))
{
V n_1036 = default;
n_1036 = _it4901;
{
#line 370 "platform"
R.CallM(th4900, KG.k_appendChild, n_1036);
}
}
}
return V.Undef;
}));
R.Method(_cls4861, false, KG.k_prepend, R.Fn("prepend", 0, (V th4902, V[] args4902) => {
V a_1037 = default;
V f_1038 = default;
a_1037 = R.Rest(args4902, 0);
#line 371 "platform"
f_1038 = R.Get(th4902, KG.k_firstChild);
#line 371 "platform"
{
foreach (V _it4903 in R.Iter(R.CallM(th4902, KG.k__nodes, a_1037)))
{
V n_1039 = default;
n_1039 = _it4903;
{
#line 371 "platform"
R.CallM(th4902, KG.k_insertBefore, n_1039, f_1038);
}
}
}
return V.Undef;
}));
R.Method(_cls4861, false, KG.k_replaceChildren, R.Fn("replaceChildren", 0, (V th4904, V[] args4904) => {
V a_1040 = default;
a_1040 = R.Rest(args4904, 0);
#line 372 "platform"
{
foreach (V _it4905 in R.Iter(R.CallM(R.Get(th4904, KG.k_childNodes), KG.k_slice)))
{
V c_1041 = default;
c_1041 = _it4905;
{
#line 372 "platform"
R.CallM(th4904, KG.k_removeChild, c_1041);
}
}
}
#line 372 "platform"
R.CallMA(th4904, KG.k_append, R.ArgsSpread(R.Sp(a_1040)));
return V.Undef;
}));
R.Getter(_cls4861, false, KG.k_children, R.Fn("get children", 0, (V th4906) => {
#line 373 "platform"
return R.CallM(R.Get(th4906, KG.k_childNodes), KG.k_filter, ((V)R.Fn("", 1, (V _ath4907, V c_1042) => {
return V.Bool(R.SEq(R.Get(c_1042, KG.k_nodeType), ((V)1)));
})));
return V.Undef;
}));
R.Getter(_cls4861, false, KG.k_childElementCount, R.Fn("get childElementCount", 0, (V th4908) => {
#line 374 "platform"
return R.Get(R.Get(th4908, KG.k_children), KG.k_length);
return V.Undef;
}));
R.Getter(_cls4861, false, KG.k_firstElementChild, R.Fn("get firstElementChild", 0, (V th4909) => {
V _t4910 = default;
#line 375 "platform"
return (R.T(_t4910 = R.CallM(R.Get(th4909, KG.k_childNodes), KG.k_find, ((V)R.Fn("", 1, (V _ath4911, V c_1043) => {
return V.Bool(R.SEq(R.Get(c_1043, KG.k_nodeType), ((V)1)));
})))) ? _t4910 : V.Null);
return V.Undef;
}));
R.Getter(_cls4861, false, KG.k_lastElementChild, R.Fn("get lastElementChild", 0, (V th4912) => {
#line 376 "platform"
{
V i_1044 = default;
i_1044 = R.Sub(R.Get(R.Get(th4912, KG.k_childNodes), KG.k_length), ((V)1));
for (; R.Ge(i_1044, ((V)0)); R.PostInc(ref i_1044, -1))
{
#line 376 "platform"
if (R.SEq(R.Get(R.GetI(R.Get(th4912, KG.k_childNodes), i_1044), KG.k_nodeType), ((V)1)))
{
#line 376 "platform"
return R.GetI(R.Get(th4912, KG.k_childNodes), i_1044);
}
}
}
#line 376 "platform"
return V.Null;
return V.Undef;
}));
R.Getter(_cls4861, false, KG.k_nextElementSibling, R.Fn("get nextElementSibling", 0, (V th4913) => {
V n_1045 = default;
#line 377 "platform"
n_1045 = R.Get(th4913, KG.k_nextSibling);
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
R.Getter(_cls4861, false, KG.k_previousElementSibling, R.Fn("get previousElementSibling", 0, (V th4914) => {
V n_1046 = default;
#line 378 "platform"
n_1046 = R.Get(th4914, KG.k_previousSibling);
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
R.Method(_cls4861, false, KG.k_querySelector, R.Fn("querySelector", 1, (V th4915, V s_1047) => {
V sel_1048 = default;
V r_1049 = default;
#line 379 "platform"
sel_1048 = R.Call(__selCompile_132, V.Undef, s_1047);
#line 379 "platform"
r_1049 = V.Null;
#line 379 "platform"
R.Call(__walk_98, V.Undef, th4915, ((V)R.Fn("", 1, (V _ath4916, V e_1050) => {
#line 379 "platform"
if (R.T(R.Call(__selMatch_138, V.Undef, sel_1048, e_1050, th4915)))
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
R.Method(_cls4861, false, KG.k_querySelectorAll, R.Fn("querySelectorAll", 1, (V th4917, V s_1051) => {
V sel_1052 = default;
V r_1053 = default;
#line 380 "platform"
sel_1052 = R.Call(__selCompile_132, V.Undef, s_1051);
#line 380 "platform"
r_1053 = ((V)R.Arr());
#line 380 "platform"
R.Call(__walk_98, V.Undef, th4917, ((V)R.Fn("", 1, (V _ath4918, V e_1054) => {
#line 380 "platform"
if (R.T(R.Call(__selMatch_138, V.Undef, sel_1052, e_1054, th4917)))
{
#line 380 "platform"
R.CallM(r_1053, KG.k_push, e_1054);
}
return V.Undef;
})));
#line 380 "platform"
R.Set(r_1053, KG.k_item, ((V)R.Fn("", 1, (V _ath4919, V i_1055) => {
V _t4920 = default;
return (R.T(_t4920 = R.GetI(r_1053, i_1055)) ? _t4920 : V.Null);
})));
#line 380 "platform"
return r_1053;
return V.Undef;
}));
R.Method(_cls4861, false, KG.k_getElementsByClassName, R.Fn("getElementsByClassName", 1, (V th4921, V c_1056) => {
V cs_1057 = default;
V r_1058 = default;
#line 381 "platform"
cs_1057 = R.CallM(R.CallM(c_1056, KG.k_trim), KG.k_split, ((V)R.Re("\\s+", "")));
#line 381 "platform"
r_1058 = ((V)R.Arr());
#line 381 "platform"
R.Call(__walk_98, V.Undef, th4921, ((V)R.Fn("", 1, (V _ath4922, V e_1059) => {
#line 381 "platform"
if (R.T(R.CallM(cs_1057, KG.k_every, ((V)R.Fn("", 1, (V _ath4923, V x_1060) => {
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
R.Method(_cls4861, false, KG.k_getElementsByTagName, R.Fn("getElementsByTagName", 1, (V th4924, V t_1061) => {
V r_1062 = default;
#line 382 "platform"
t_1061 = R.CallM(t_1061, KG.k_toLowerCase);
#line 382 "platform"
r_1062 = ((V)R.Arr());
#line 382 "platform"
R.Call(__walk_98, V.Undef, th4924, ((V)R.Fn("", 1, (V _ath4925, V e_1063) => {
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
Node_97 = _cls4861;
}
#line 384 "platform"
#line 385 "platform"
{
V _par4926 = Node_97;
JsFunction _cls4926 = R.Class(R.Fn("CharacterData", 1, (V th4927, V[] args4927) => {
V d_1071 = default;
d_1071 = R.Arg(args4927, 0);
#line 385 "platform"
R.SuperCall(_par4926, th4927);
#line 385 "platform"
R.Set(th4927, KG.k__d, R.Call(GL.c_String.Get(), V.Undef, d_1071));
return V.Undef;
}), _par4926);
R.Getter(_cls4926, false, KG.k_data, R.Fn("get data", 0, (V th4928) => {
#line 385 "platform"
return R.Get(th4928, KG.k__d);
return V.Undef;
}));
R.Setter(_cls4926, false, KG.k_data, R.Fn("set data", 1, (V th4929, V v_1072) => {
#line 385 "platform"
R.Set(th4929, KG.k__d, R.Call(GL.c_String.Get(), V.Undef, v_1072));
#line 385 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls4926, false, KG.k_nodeValue, R.Fn("get nodeValue", 0, (V th4930) => {
#line 385 "platform"
return R.Get(th4930, KG.k__d);
return V.Undef;
}));
R.Setter(_cls4926, false, KG.k_nodeValue, R.Fn("set nodeValue", 1, (V th4931, V v_1073) => {
#line 385 "platform"
R.Set(th4931, KG.k_data, v_1073);
return V.Undef;
}));
R.Getter(_cls4926, false, KG.k_textContent, R.Fn("get textContent", 0, (V th4932) => {
#line 385 "platform"
return R.Get(th4932, KG.k__d);
return V.Undef;
}));
R.Setter(_cls4926, false, KG.k_textContent, R.Fn("set textContent", 1, (V th4933, V v_1074) => {
#line 385 "platform"
R.Set(th4933, KG.k_data, ((v_1074).IsNullish ? ((V)"") : v_1074));
return V.Undef;
}));
R.Getter(_cls4926, false, KG.k_length, R.Fn("get length", 0, (V th4934) => {
#line 385 "platform"
return R.Get(R.Get(th4934, KG.k__d), KG.k_length);
return V.Undef;
}));
CharacterData_99 = _cls4926;
}
#line 386 "platform"
{
V _par4935 = CharacterData_99;
JsFunction _cls4935 = R.Class(R.Fn("Text", 0, (V th4935, V[] a4935) => { R.SuperCall(_par4935, th4935, a4935); return V.Undef; }), _par4935);
R.Getter(_cls4935, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th4936) => {
#line 386 "platform"
return ((V)3);
return V.Undef;
}));
R.Getter(_cls4935, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th4937) => {
#line 386 "platform"
return ((V)"#text");
return V.Undef;
}));
R.Method(_cls4935, false, KG.k__clone, R.Fn("_clone", 0, (V th4938) => {
#line 386 "platform"
return R.New(Text_100, R.Get(th4938, KG.k__d));
return V.Undef;
}));
R.Getter(_cls4935, false, KG.k_wholeText, R.Fn("get wholeText", 0, (V th4939) => {
#line 386 "platform"
return R.Get(th4939, KG.k__d);
return V.Undef;
}));
Text_100 = _cls4935;
}
#line 387 "platform"
{
V _par4940 = CharacterData_99;
JsFunction _cls4940 = R.Class(R.Fn("Comment", 0, (V th4940, V[] a4940) => { R.SuperCall(_par4940, th4940, a4940); return V.Undef; }), _par4940);
R.Getter(_cls4940, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th4941) => {
#line 387 "platform"
return ((V)8);
return V.Undef;
}));
R.Getter(_cls4940, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th4942) => {
#line 387 "platform"
return ((V)"#comment");
return V.Undef;
}));
R.Method(_cls4940, false, KG.k__clone, R.Fn("_clone", 0, (V th4943) => {
#line 387 "platform"
return R.New(Comment_101, R.Get(th4943, KG.k__d));
return V.Undef;
}));
Comment_101 = _cls4940;
}
#line 388 "platform"
{
V _par4944 = Node_97;
JsFunction _cls4944 = R.Class(R.Fn("DocumentFragment", 0, (V th4944, V[] a4944) => { R.SuperCall(_par4944, th4944, a4944); return V.Undef; }), _par4944);
R.Getter(_cls4944, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th4945) => {
#line 388 "platform"
return ((V)11);
return V.Undef;
}));
R.Getter(_cls4944, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th4946) => {
#line 388 "platform"
return ((V)"#document-fragment");
return V.Undef;
}));
R.Method(_cls4944, false, KG.k__clone, R.Fn("_clone", 0, (V th4947) => {
#line 388 "platform"
return R.New(DocumentFragment_102);
return V.Undef;
}));
R.Getter(_cls4944, false, KG.k_innerHTML, R.Fn("get innerHTML", 0, (V th4948) => {
#line 389 "platform"
return R.CallM(R.CallM(R.Get(th4948, KG.k_childNodes), KG.k_map, __serialize_130), KG.k_join, ((V)""));
return V.Undef;
}));
DocumentFragment_102 = _cls4944;
}
#line 391 "platform"
{
V _par4949 = V.Undef;
JsFunction _cls4949 = R.Class(R.Fn("DOMTokenList", 1, (V th4950, V[] args4950) => {
V el_1075 = default;
el_1075 = R.Arg(args4950, 0);
#line 391 "platform"
R.Set(th4950, KG.k__el, el_1075);
return V.Undef;
}), _par4949);
R.Method(_cls4949, false, KG.k__get, R.Fn("_get", 0, (V th4951) => {
V c_1076 = default;
#line 392 "platform"
c_1076 = R.CallM(R.Get(th4951, KG.k__el), KG.k_getAttribute, ((V)"class"));
#line 392 "platform"
return (R.T(c_1076) ? R.CallM(R.CallM(R.CallM(c_1076, KG.k_trim), KG.k_split, ((V)R.Re("\\s+", ""))), KG.k_filter, GL.c_Boolean.Get()) : ((V)R.Arr()));
return V.Undef;
}));
R.Method(_cls4949, false, KG.k__set, R.Fn("_set", 1, (V th4952, V a_1077) => {
#line 393 "platform"
R.CallM(R.Get(th4952, KG.k__el), KG.k_setAttribute, ((V)"class"), R.CallM(a_1077, KG.k_join, ((V)" ")));
return V.Undef;
}));
R.Getter(_cls4949, false, KG.k_length, R.Fn("get length", 0, (V th4953) => {
#line 394 "platform"
return R.Get(R.CallM(th4953, KG.k__get), KG.k_length);
return V.Undef;
}));
R.Method(_cls4949, false, KG.k_item, R.Fn("item", 1, (V th4954, V i_1078) => {
V _t4955 = default;
#line 394 "platform"
return (R.T(_t4955 = R.GetI(R.CallM(th4954, KG.k__get), i_1078)) ? _t4955 : V.Null);
return V.Undef;
}));
R.Getter(_cls4949, false, KG.k_value, R.Fn("get value", 0, (V th4956) => {
V _t4957 = default;
#line 394 "platform"
return (R.T(_t4957 = R.CallM(R.Get(th4956, KG.k__el), KG.k_getAttribute, ((V)"class"))) ? _t4957 : ((V)""));
return V.Undef;
}));
R.Method(_cls4949, false, KG.k_contains, R.Fn("contains", 1, (V th4958, V c_1079) => {
#line 395 "platform"
return V.Bool(R.Ge(R.CallM(R.CallM(th4958, KG.k__get), KG.k_indexOf, c_1079), ((V)0)));
return V.Undef;
}));
R.Method(_cls4949, false, KG.k_add, R.Fn("add", 0, (V th4959, V[] args4959) => {
V cs_1080 = default;
V a_1081 = default;
V ch_1082 = default;
cs_1080 = R.Rest(args4959, 0);
#line 396 "platform"
a_1081 = R.CallM(th4959, KG.k__get);
#line 396 "platform"
ch_1082 = V.False;
#line 396 "platform"
{
foreach (V _it4960 in R.Iter(cs_1080))
{
V c_1083 = default;
c_1083 = _it4960;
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
if ((R.T(ch_1082) || !R.T(R.CallM(R.Get(th4959, KG.k__el), KG.k_hasAttribute, ((V)"class")))))
{
#line 396 "platform"
R.CallM(th4959, KG.k__set, a_1081);
}
return V.Undef;
}));
R.Method(_cls4949, false, KG.k_remove, R.Fn("remove", 0, (V th4961, V[] args4961) => {
V cs_1084 = default;
V a_1085 = default;
V b_1086 = default;
cs_1084 = R.Rest(args4961, 0);
#line 397 "platform"
a_1085 = R.CallM(th4961, KG.k__get);
#line 397 "platform"
b_1086 = R.CallM(a_1085, KG.k_filter, ((V)R.Fn("", 1, (V _ath4962, V x_1087) => {
return V.Bool(R.Lt(R.CallM(cs_1084, KG.k_indexOf, x_1087), ((V)0)));
})));
#line 397 "platform"
if (R.SNe(R.Get(b_1086, KG.k_length), R.Get(a_1085, KG.k_length)))
{
#line 397 "platform"
R.CallM(th4961, KG.k__set, b_1086);
}
return V.Undef;
}));
R.Method(_cls4949, false, KG.k_toggle, R.Fn("toggle", 2, (V th4963, V c_1088, V force_1089) => {
V has_1090 = default;
V want_1091 = default;
#line 398 "platform"
has_1090 = R.CallM(th4963, KG.k_contains, c_1088);
#line 398 "platform"
want_1091 = ((force_1089).IsUndef ? V.Bool(!R.T(has_1090)) : V.Bool(!!R.T(force_1089)));
#line 398 "platform"
if ((R.T(want_1091) && !R.T(has_1090)))
{
#line 398 "platform"
R.CallM(th4963, KG.k_add, c_1088);
}
else
{
#line 398 "platform"
if ((!R.T(want_1091) && R.T(has_1090)))
{
#line 398 "platform"
R.CallM(th4963, KG.k_remove, c_1088);
}
}
#line 398 "platform"
return want_1091;
return V.Undef;
}));
R.Method(_cls4949, false, KG.k_replace, R.Fn("replace", 2, (V th4964, V a_1092, V b_1093) => {
V l_1094 = default;
V i_1095 = default;
#line 399 "platform"
l_1094 = R.CallM(th4964, KG.k__get);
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
R.CallM(th4964, KG.k__set, l_1094);
#line 399 "platform"
return V.True;
return V.Undef;
}));
R.Method(_cls4949, false, KG.k_forEach, R.Fn("forEach", 1, (V th4965, V f_1096) => {
#line 400 "platform"
R.CallM(R.CallM(th4965, KG.k__get), KG.k_forEach, f_1096);
return V.Undef;
}));
R.Method(_cls4949, false, R.ToKey(R.Get(GL.c_Symbol.Get(), KG.k_iterator)), R.Fn("", 0, (V th4966) => {
#line 400 "platform"
return R.CallMI(R.CallM(th4966, KG.k__get), R.Get(GL.c_Symbol.Get(), KG.k_iterator));
return V.Undef;
}));
R.Method(_cls4949, false, KG.k_toString, R.Fn("toString", 0, (V th4967) => {
#line 400 "platform"
return R.Get(th4967, KG.k_value);
return V.Undef;
}));
DOMTokenList_103 = _cls4949;
}
#line 401 "platform"
#line 402 "platform"
#line 403 "platform"
{
V _par4968 = V.Undef;
JsFunction _cls4968 = R.Class(R.Fn("CSSStyleDeclaration", 1, (V th4969, V[] args4969) => {
V el_1102 = default;
el_1102 = R.Arg(args4969, 0);
#line 404 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, th4969, ((V)"_el"), ((V)JsObject.New().P(KG.k_value, el_1102)));
#line 404 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, th4969, ((V)"_p"), ((V)JsObject.New().P(KG.k_value, R.New(GL.c_Map.Get())).P(KG.k_writable, V.True)));
return V.Undef;
}), _par4968);
R.Method(_cls4968, false, KG.k_setProperty, R.Fn("setProperty", 3, (V th4970, V n_1103, V v_1104, V pr_1105) => {
V _t4971 = default, _t4974 = default, _t4975 = default;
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
R.CallM(th4970, KG.k_removeProperty, n_1103);
#line 405 "platform"
return V.Undef;
}
#line 405 "platform"
v_1104 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, v_1104), KG.k_trim);
#line 405 "platform"
imp_1106 = (R.T(_t4971 = V.Bool(R.SEq(pr_1105, ((V)"important")))) ? _t4971 : R.CallM(((V)R.Re("!\\s*important$", "")), KG.k_test, v_1104));
#line 405 "platform"
v_1104 = R.CallM(R.CallM(v_1104, KG.k_replace, ((V)R.Re("!\\s*important$", "")), ((V)"")), KG.k_trim);
#line 406 "platform"
ex_1107 = R.Call(__expandShorthand_155, V.Undef, n_1103, v_1104);
#line 406 "platform"
{
foreach (V _it4972 in R.Iter(ex_1107))
{
V k_1108 = default;
V vv_1109 = default;
var _a4973 = R.ToArr(_it4972);
_t4974 = _a4973.At(0);
k_1108 = _t4974;
_t4975 = _a4973.At(1);
vv_1109 = _t4975;
{
V o_1110 = default;
#line 406 "platform"
o_1110 = R.CallM(R.Get(th4970, KG.k__p), KG.k_get, k_1108);
#line 406 "platform"
if (((!R.T(o_1110) || R.SNe(R.Get(o_1110, KG.k_v), vv_1109)) || R.SNe(R.Get(o_1110, KG.k_i), imp_1106)))
{
#line 406 "platform"
R.CallM(R.Get(th4970, KG.k__p), KG.k_set, k_1108, ((V)JsObject.New().P(KG.k_v, vv_1109).P(KG.k_i, imp_1106)));
#line 406 "platform"
R.CallM(th4970, KG.k__ch);
}
}
}
}
return V.Undef;
}));
R.Method(_cls4968, false, KG.k_getPropertyValue, R.Fn("getPropertyValue", 1, (V th4976, V n_1111) => {
V _t4977 = default;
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
o_1112 = R.CallM(R.Get(th4976, KG.k__p), KG.k_get, n_1111);
#line 407 "platform"
if (R.T(o_1112))
{
#line 407 "platform"
return R.Get(o_1112, KG.k_v);
}
#line 407 "platform"
sh_1113 = R.Call(__shorthandGet_158, V.Undef, R.Get(th4976, KG.k__p), n_1111);
#line 407 "platform"
return (R.T(_t4977 = sh_1113) ? _t4977 : ((V)""));
return V.Undef;
}));
R.Method(_cls4968, false, KG.k_getPropertyPriority, R.Fn("getPropertyPriority", 1, (V th4978, V n_1114) => {
V o_1115 = default;
#line 408 "platform"
o_1115 = R.CallM(R.Get(th4978, KG.k__p), KG.k_get, n_1114);
#line 408 "platform"
return ((R.T(o_1115) && R.T(R.Get(o_1115, KG.k_i))) ? ((V)"important") : ((V)""));
return V.Undef;
}));
R.Method(_cls4968, false, KG.k_removeProperty, R.Fn("removeProperty", 1, (V th4979, V n_1116) => {
V old_1117 = default;
V ks_1118 = default;
V ch_1119 = default;
#line 409 "platform"
n_1116 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1116), KG.k_trim);
#line 409 "platform"
old_1117 = R.CallM(th4979, KG.k_getPropertyValue, n_1116);
#line 409 "platform"
ks_1118 = R.CallM(R.Call(__expandShorthand_155, V.Undef, n_1116, ((V)"initial")), KG.k_map, ((V)R.Fn("", 1, (V _ath4980, V x_1120) => {
return R.GetI(x_1120, ((V)0));
})));
#line 409 "platform"
ch_1119 = V.False;
#line 409 "platform"
{
foreach (V _it4981 in R.Iter(ks_1118))
{
V k_1121 = default;
k_1121 = _it4981;
{
#line 409 "platform"
if (R.T(R.CallM(R.Get(th4979, KG.k__p), KG.k_delete, k_1121)))
{
#line 409 "platform"
ch_1119 = V.True;
}
}
}
}
#line 409 "platform"
if (R.T(R.CallM(R.Get(th4979, KG.k__p), KG.k_delete, n_1116)))
{
#line 409 "platform"
ch_1119 = V.True;
}
#line 409 "platform"
if (R.T(ch_1119))
{
#line 409 "platform"
R.CallM(th4979, KG.k__ch);
}
#line 409 "platform"
return old_1117;
return V.Undef;
}));
R.Getter(_cls4968, false, KG.k_cssText, R.Fn("get cssText", 0, (V th4982) => {
V _t4985 = default, _t4986 = default;
V a_1122 = default;
#line 410 "platform"
a_1122 = ((V)R.Arr());
#line 410 "platform"
{
foreach (V _it4983 in R.Iter(R.Get(th4982, KG.k__p)))
{
V k_1123 = default;
V o_1124 = default;
var _a4984 = R.ToArr(_it4983);
_t4985 = _a4984.At(0);
k_1123 = _t4985;
_t4986 = _a4984.At(1);
o_1124 = _t4986;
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
R.Setter(_cls4968, false, KG.k_cssText, R.Fn("set cssText", 1, (V th4987, V t_1125) => {
#line 411 "platform"
R.Set(th4987, KG.k__p, R.New(GL.c_Map.Get()));
#line 411 "platform"
{
foreach (V _it4988 in R.Iter(R.Call(__parseDecls_150, V.Undef, R.Call(GL.c_String.Get(), V.Undef, t_1125))))
{
V d_1126 = default;
d_1126 = _it4988;
{
#line 411 "platform"
R.CallM(th4987, KG.k_setProperty, R.GetI(d_1126, ((V)0)), R.GetI(d_1126, ((V)1)), (R.T(R.GetI(d_1126, ((V)2))) ? ((V)"important") : ((V)"")));
}
}
}
#line 411 "platform"
R.CallM(th4987, KG.k__ch);
return V.Undef;
}));
R.Getter(_cls4968, false, KG.k_length, R.Fn("get length", 0, (V th4989) => {
#line 412 "platform"
return R.Get(R.Get(th4989, KG.k__p), KG.k_size);
return V.Undef;
}));
R.Method(_cls4968, false, KG.k_item, R.Fn("item", 1, (V th4990, V i_1127) => {
V _t4991 = default;
#line 412 "platform"
return (R.T(_t4991 = R.GetI(((V)R.ArrSpread(R.Sp(R.CallM(R.Get(th4990, KG.k__p), KG.k_keys)))), i_1127)) ? _t4991 : ((V)""));
return V.Undef;
}));
R.Method(_cls4968, false, KG.k__ch, R.Fn("_ch", 0, (V th4992) => {
#line 413 "platform"
if (R.T(R.Get(th4992, KG.k__el)))
{
#line 413 "platform"
R.Set(R.Get(th4992, KG.k__el), KG.k__styleAttrSync, V.True);
#line 413 "platform"
R.CallM(R.Get(R.Get(th4992, KG.k__el), KG.k__attrs), KG.k_set, ((V)"style"), R.Get(th4992, KG.k_cssText));
#line 413 "platform"
R.Set(R.Get(th4992, KG.k__el), KG.k__styleAttrSync, V.False);
}
#line 413 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
CSSStyleDeclaration_106 = _cls4968;
}
#line 415 "platform"
__styleProxyHandler_107 = ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 2, (V th4993, V t_1128, V p_1129) => {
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
}))).P(KG.k_set, R.Ctor(R.Fn("set", 3, (V th4994, V t_1130, V p_1131, V v_1132) => {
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
V _par4995 = Node_97;
JsFunction _cls4995 = R.Class(R.Fn("Element", 2, (V th4996, V[] args4996) => {
V _t4997 = default;
V tag_1133 = default;
V ns_1134 = default;
tag_1133 = R.Arg(args4996, 0);
ns_1134 = R.Arg(args4996, 1);
#line 420 "platform"
R.SuperCall(_par4995, th4996);
#line 420 "platform"
R.Set(th4996, KG.k__tag, tag_1133);
#line 420 "platform"
R.Set(th4996, KG.k__ns, (R.T(_t4997 = ns_1134) ? _t4997 : ((V)"html")));
#line 420 "platform"
R.Set(th4996, KG.k__attrs, R.New(GL.c_Map.Get()));
#line 420 "platform"
R.Set(th4996, KG.k__uid, R.PreInc(ref __elSeq_108, 1));
#line 420 "platform"
R.Set(th4996, KG.k__cl, V.Null);
#line 420 "platform"
R.Set(th4996, KG.k__st, V.Null);
#line 420 "platform"
R.Set(th4996, KG.k__ds, V.Null);
#line 420 "platform"
R.Set(th4996, KG.k_scrollTop_, ((V)0));
#line 420 "platform"
R.Set(th4996, KG.k_scrollLeft_, ((V)0));
return V.Undef;
}), _par4995);
R.Getter(_cls4995, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th4998) => {
#line 421 "platform"
return ((V)1);
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_localName, R.Fn("get localName", 0, (V th4999) => {
#line 422 "platform"
return R.Get(th4999, KG.k__tag);
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_tagName, R.Fn("get tagName", 0, (V th5000) => {
#line 423 "platform"
return (R.SEq(R.Get(th5000, KG.k__ns), ((V)"html")) ? R.CallM(R.Get(th5000, KG.k__tag), KG.k_toUpperCase) : R.Get(th5000, KG.k__tag));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th5001) => {
#line 423 "platform"
return R.Get(th5001, KG.k_tagName);
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_namespaceURI, R.Fn("get namespaceURI", 0, (V th5002) => {
#line 424 "platform"
return (R.SEq(R.Get(th5002, KG.k__ns), ((V)"svg")) ? ((V)"http://www.w3.org/2000/svg") : ((V)"http://www.w3.org/1999/xhtml"));
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_getAttribute, R.Fn("getAttribute", 1, (V th5003, V n_1135) => {
V v_1136 = default;
#line 425 "platform"
n_1135 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1135), KG.k_toLowerCase);
#line 425 "platform"
v_1136 = R.CallM(R.Get(th5003, KG.k__attrs), KG.k_get, n_1135);
#line 425 "platform"
return ((v_1136).IsUndef ? V.Null : v_1136);
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_setAttribute, R.Fn("setAttribute", 2, (V th5004, V n_1137, V v_1138) => {
#line 426 "platform"
n_1137 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1137), KG.k_toLowerCase);
#line 426 "platform"
v_1138 = R.Call(GL.c_String.Get(), V.Undef, v_1138);
#line 426 "platform"
if ((R.SEq(R.CallM(R.Get(th5004, KG.k__attrs), KG.k_get, n_1137), v_1138) && R.SNe(n_1137, ((V)"style"))))
{
#line 426 "platform"
return V.Undef;
}
#line 426 "platform"
R.CallM(R.Get(th5004, KG.k__attrs), KG.k_set, n_1137, v_1138);
#line 426 "platform"
if ((R.SEq(n_1137, ((V)"style")) && !R.T(R.Get(th5004, KG.k__styleAttrSync))))
{
#line 426 "platform"
if (R.T(R.Get(th5004, KG.k__st)))
{
#line 426 "platform"
R.Set(R.Get(th5004, KG.k__st), KG.k__p, R.New(GL.c_Map.Get()));
#line 426 "platform"
{
foreach (V _it5005 in R.Iter(R.Call(__parseDecls_150, V.Undef, v_1138)))
{
V d_1139 = default;
d_1139 = _it5005;
{
#line 426 "platform"
R.CallM(R.Get(th5004, KG.k__st), KG.k_setProperty, R.GetI(d_1139, ((V)0)), R.GetI(d_1139, ((V)1)), (R.T(R.GetI(d_1139, ((V)2))) ? ((V)"important") : ((V)"")));
}
}
}
}
}
#line 426 "platform"
if (R.T(R.Get(th5004, KG.k__attrChanged))) {
R.CallM(th5004, KG.k__attrChanged, n_1137);
}
#line 426 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_removeAttribute, R.Fn("removeAttribute", 1, (V th5006, V n_1140) => {
#line 427 "platform"
n_1140 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1140), KG.k_toLowerCase);
#line 427 "platform"
if (!R.T(R.CallM(R.Get(th5006, KG.k__attrs), KG.k_has, n_1140)))
{
#line 427 "platform"
return V.Undef;
}
#line 427 "platform"
R.CallM(R.Get(th5006, KG.k__attrs), KG.k_delete, n_1140);
#line 427 "platform"
if ((R.SEq(n_1140, ((V)"style")) && R.T(R.Get(th5006, KG.k__st))))
{
#line 427 "platform"
R.Set(R.Get(th5006, KG.k__st), KG.k__p, R.New(GL.c_Map.Get()));
}
#line 427 "platform"
if (R.T(R.Get(th5006, KG.k__attrChanged))) {
R.CallM(th5006, KG.k__attrChanged, n_1140);
}
#line 427 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_hasAttribute, R.Fn("hasAttribute", 1, (V th5007, V n_1141) => {
#line 428 "platform"
return R.CallM(R.Get(th5007, KG.k__attrs), KG.k_has, R.CallM(R.Call(GL.c_String.Get(), V.Undef, n_1141), KG.k_toLowerCase));
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_toggleAttribute, R.Fn("toggleAttribute", 2, (V th5008, V n_1142, V f_1143) => {
V h_1144 = default;
V w_1145 = default;
#line 429 "platform"
h_1144 = R.CallM(th5008, KG.k_hasAttribute, n_1142);
#line 429 "platform"
w_1145 = ((f_1143).IsUndef ? V.Bool(!R.T(h_1144)) : V.Bool(!!R.T(f_1143)));
#line 429 "platform"
if ((R.T(w_1145) && !R.T(h_1144)))
{
#line 429 "platform"
R.CallM(th5008, KG.k_setAttribute, n_1142, ((V)""));
}
else
{
#line 429 "platform"
if ((!R.T(w_1145) && R.T(h_1144)))
{
#line 429 "platform"
R.CallM(th5008, KG.k_removeAttribute, n_1142);
}
}
#line 429 "platform"
return w_1145;
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_getAttributeNames, R.Fn("getAttributeNames", 0, (V th5009) => {
#line 430 "platform"
return ((V)R.ArrSpread(R.Sp(R.CallM(R.Get(th5009, KG.k__attrs), KG.k_keys))));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_attributes, R.Fn("get attributes", 0, (V th5010) => {
V a_1146 = default;
#line 431 "platform"
a_1146 = R.CallM(((V)R.ArrSpread(R.Sp(R.Get(th5010, KG.k__attrs)))), KG.k_map, ((V)R.Fn("", 1, (V _ath5011, V[] args5011) => {
V _t5013 = default, _t5014 = default;
V name_1147 = default;
V value_1148 = default;
var _a5012 = R.ToArr(R.Arg(args5011, 0));
_t5013 = _a5012.At(0);
name_1147 = _t5013;
_t5014 = _a5012.At(1);
value_1148 = _t5014;
return ((V)JsObject.New().P(KG.k_name, name_1147).P(KG.k_value, value_1148));
})));
#line 431 "platform"
return a_1146;
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_id, R.Fn("get id", 0, (V th5015) => {
V _t5016 = default;
#line 432 "platform"
return (R.T(_t5016 = R.CallM(th5015, KG.k_getAttribute, ((V)"id"))) ? _t5016 : ((V)""));
return V.Undef;
}));
R.Setter(_cls4995, false, KG.k_id, R.Fn("set id", 1, (V th5017, V v_1149) => {
#line 432 "platform"
R.CallM(th5017, KG.k_setAttribute, ((V)"id"), v_1149);
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_className, R.Fn("get className", 0, (V th5018) => {
V _t5019 = default;
#line 433 "platform"
return (R.T(_t5019 = R.CallM(th5018, KG.k_getAttribute, ((V)"class"))) ? _t5019 : ((V)""));
return V.Undef;
}));
R.Setter(_cls4995, false, KG.k_className, R.Fn("set className", 1, (V th5020, V v_1150) => {
#line 433 "platform"
R.CallM(th5020, KG.k_setAttribute, ((V)"class"), v_1150);
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_classList, R.Fn("get classList", 0, (V th5021) => {
V _t5022 = default;
#line 434 "platform"
return (R.T(_t5022 = R.Get(th5021, KG.k__cl)) ? _t5022 : R.Set(th5021, KG.k__cl, R.New(DOMTokenList_103, th5021)));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_style, R.Fn("get style", 0, (V th5023) => {
#line 435 "platform"
if (!R.T(R.Get(th5023, KG.k__st)))
{
V s_1151 = default;
V a_1152 = default;
#line 435 "platform"
s_1151 = R.New(CSSStyleDeclaration_106, th5023);
#line 435 "platform"
a_1152 = R.CallM(th5023, KG.k_getAttribute, ((V)"style"));
#line 435 "platform"
if (R.T(a_1152))
{
#line 435 "platform"
{
foreach (V _it5024 in R.Iter(R.Call(__parseDecls_150, V.Undef, a_1152)))
{
V d_1153 = default;
d_1153 = _it5024;
{
#line 435 "platform"
R.CallM(R.Get(s_1151, KG.k__p), KG.k_set, R.GetI(d_1153, ((V)0)), ((V)JsObject.New().P(KG.k_v, R.GetI(d_1153, ((V)1))).P(KG.k_i, R.GetI(d_1153, ((V)2)))));
}
}
}
}
#line 435 "platform"
R.Set(th5023, KG.k__st, R.New(GL.c_Proxy.Get(), s_1151, __styleProxyHandler_107));
}
#line 435 "platform"
return R.Get(th5023, KG.k__st);
return V.Undef;
}));
R.Setter(_cls4995, false, KG.k_style, R.Fn("set style", 1, (V th5025, V v_1154) => {
#line 436 "platform"
R.Set(R.Get(th5025, KG.k_style), KG.k_cssText, v_1154);
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_dataset, R.Fn("get dataset", 0, (V th5026) => {
#line 437 "platform"
if (!R.T(R.Get(th5026, KG.k__ds)))
{
V el_1155 = default;
#line 437 "platform"
el_1155 = th5026;
#line 437 "platform"
R.Set(th5026, KG.k__ds, R.New(GL.c_Proxy.Get(), ((V)JsObject.New()), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 2, (V th5027, V t_1156, V p_1157) => {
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
}))).P(KG.k_set, R.Ctor(R.Fn("set", 3, (V th5028, V t_1159, V p_1160, V v_1161) => {
#line 437 "platform"
R.CallM(el_1155, KG.k_setAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1160)), v_1161);
#line 437 "platform"
return V.True;
return V.Undef;
}))).P(KG.k_deleteProperty, R.Ctor(R.Fn("deleteProperty", 2, (V th5029, V t_1162, V p_1163) => {
#line 437 "platform"
R.CallM(el_1155, KG.k_removeAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1163)));
#line 437 "platform"
return V.True;
return V.Undef;
}))).P(KG.k_has, R.Ctor(R.Fn("has", 2, (V th5030, V t_1164, V p_1165) => {
#line 437 "platform"
return R.CallM(el_1155, KG.k_hasAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1165)));
return V.Undef;
}))).P(KG.k_ownKeys, R.Ctor(R.Fn("ownKeys", 0, (V th5031) => {
#line 437 "platform"
return R.CallM(R.CallM(R.CallM(el_1155, KG.k_getAttributeNames), KG.k_filter, ((V)R.Fn("", 1, (V _ath5033, V n_1166) => {
return R.CallM(n_1166, KG.k_startsWith, ((V)"data-"));
}))), KG.k_map, ((V)R.Fn("", 1, (V _ath5032, V n_1167) => {
return R.Call(__kebabToCamel_105, V.Undef, R.CallM(n_1167, KG.k_slice, ((V)5)));
})));
return V.Undef;
}))).P(KG.k_getOwnPropertyDescriptor, R.Ctor(R.Fn("getOwnPropertyDescriptor", 2, (V th5034, V t_1168, V p_1169) => {
V v_1170 = default;
#line 437 "platform"
v_1170 = R.CallM(el_1155, KG.k_getAttribute, R.Add(((V)"data-"), R.Call(__camelToKebab_104, V.Undef, p_1169)));
#line 437 "platform"
return ((v_1170).IsNull ? V.Undef : ((V)JsObject.New().P(KG.k_value, v_1170).P(KG.k_enumerable, V.True).P(KG.k_configurable, V.True).P(KG.k_writable, V.True)));
return V.Undef;
}))))));
}
#line 437 "platform"
return R.Get(th5026, KG.k__ds);
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_hidden, R.Fn("get hidden", 0, (V th5035) => {
#line 438 "platform"
return R.CallM(th5035, KG.k_hasAttribute, ((V)"hidden"));
return V.Undef;
}));
R.Setter(_cls4995, false, KG.k_hidden, R.Fn("set hidden", 1, (V th5036, V v_1171) => {
#line 438 "platform"
R.CallM(th5036, KG.k_toggleAttribute, ((V)"hidden"), V.Bool(!!R.T(v_1171)));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_title, R.Fn("get title", 0, (V th5037) => {
V _t5038 = default;
#line 439 "platform"
return (R.T(_t5038 = R.CallM(th5037, KG.k_getAttribute, ((V)"title"))) ? _t5038 : ((V)""));
return V.Undef;
}));
R.Setter(_cls4995, false, KG.k_title, R.Fn("set title", 1, (V th5039, V v_1172) => {
#line 439 "platform"
R.CallM(th5039, KG.k_setAttribute, ((V)"title"), v_1172);
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_tabIndex, R.Fn("get tabIndex", 0, (V th5040) => {
V v_1173 = default;
#line 440 "platform"
v_1173 = R.CallM(th5040, KG.k_getAttribute, ((V)"tabindex"));
#line 440 "platform"
return ((v_1173).IsNull ? (R.T(R.CallM(((V)R.Re("^(button|input|select|textarea|a)$", "")), KG.k_test, R.Get(th5040, KG.k__tag))) ? ((V)0) : ((V)(-1))) : R.Pos(v_1173));
return V.Undef;
}));
R.Setter(_cls4995, false, KG.k_tabIndex, R.Fn("set tabIndex", 1, (V th5041, V v_1174) => {
#line 440 "platform"
R.CallM(th5041, KG.k_setAttribute, ((V)"tabindex"), v_1174);
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_innerHTML, R.Fn("get innerHTML", 0, (V th5042) => {
#line 441 "platform"
return R.CallM(R.CallM(R.Get(th5042, KG.k_childNodes), KG.k_map, __serialize_130), KG.k_join, ((V)""));
return V.Undef;
}));
R.Setter(_cls4995, false, KG.k_innerHTML, R.Fn("set innerHTML", 1, (V th5043, V h_1175) => {
V _t5045 = default;
V frag_1176 = default;
#line 442 "platform"
{
foreach (V _it5044 in R.Iter(R.Get(th5043, KG.k_childNodes)))
{
V c_1177 = default;
c_1177 = _it5044;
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
R.Set(th5043, KG.k_childNodes, ((V)R.Arr()));
#line 442 "platform"
frag_1176 = R.Call(__parseHTML_126, V.Undef, R.Call(GL.c_String.Get(), V.Undef, ((h_1175).IsNullish ? ((V)"") : h_1175)), (R.T(_t5045 = V.Bool(R.SEq(R.Get(th5043, KG.k__ns), ((V)"svg")))) ? _t5045 : V.Bool(R.SEq(R.Get(th5043, KG.k__tag), ((V)"svg")))));
#line 442 "platform"
{
foreach (V _it5046 in R.Iter(frag_1176))
{
V k_1178 = default;
k_1178 = _it5046;
{
#line 442 "platform"
R.Set(k_1178, KG.k_parentNode, th5043);
#line 442 "platform"
R.CallM(R.Get(th5043, KG.k_childNodes), KG.k_push, k_1178);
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
R.Getter(_cls4995, false, KG.k_outerHTML, R.Fn("get outerHTML", 0, (V th5047) => {
#line 443 "platform"
return R.Call(__serialize_130, V.Undef, th5047);
return V.Undef;
}));
R.Setter(_cls4995, false, KG.k_outerHTML, R.Fn("set outerHTML", 1, (V th5048, V h_1179) => {
V p_1180 = default;
V frag_1181 = default;
V ref_1182 = default;
#line 444 "platform"
p_1180 = R.Get(th5048, KG.k_parentNode);
#line 444 "platform"
if (!R.T(p_1180))
{
#line 444 "platform"
return V.Undef;
}
#line 444 "platform"
frag_1181 = R.Call(__parseHTML_126, V.Undef, R.Call(GL.c_String.Get(), V.Undef, h_1179), V.Bool(R.SEq(R.Get(th5048, KG.k__ns), ((V)"svg"))));
#line 444 "platform"
ref_1182 = R.Get(th5048, KG.k_nextSibling);
#line 444 "platform"
R.CallM(p_1180, KG.k_removeChild, th5048);
#line 444 "platform"
{
foreach (V _it5049 in R.Iter(frag_1181))
{
V k_1183 = default;
k_1183 = _it5049;
{
#line 444 "platform"
R.CallM(p_1180, KG.k_insertBefore, k_1183, ref_1182);
}
}
}
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_insertAdjacentHTML, R.Fn("insertAdjacentHTML", 2, (V th5050, V pos_1184, V h_1185) => {
V nodes_1186 = default;
#line 445 "platform"
nodes_1186 = R.Call(__parseHTML_126, V.Undef, R.Call(GL.c_String.Get(), V.Undef, h_1185), V.Bool(R.SEq(R.Get(th5050, KG.k__ns), ((V)"svg"))));
#line 445 "platform"
R.CallM(th5050, KG.k__insAdj, pos_1184, nodes_1186);
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_insertAdjacentElement, R.Fn("insertAdjacentElement", 2, (V th5051, V pos_1187, V el_1188) => {
#line 446 "platform"
R.CallM(th5051, KG.k__insAdj, pos_1187, ((V)R.Arr(el_1188)));
#line 446 "platform"
return el_1188;
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_insertAdjacentText, R.Fn("insertAdjacentText", 2, (V th5052, V pos_1189, V t_1190) => {
#line 447 "platform"
R.CallM(th5052, KG.k__insAdj, pos_1189, ((V)R.Arr(R.New(Text_100, t_1190))));
return V.Undef;
}));
R.Method(_cls4995, false, KG.k__insAdj, R.Fn("_insAdj", 2, (V th5053, V pos_1191, V nodes_1192) => {
#line 448 "platform"
pos_1191 = R.CallM(R.Call(GL.c_String.Get(), V.Undef, pos_1191), KG.k_toLowerCase);
#line 448 "platform"
if (R.SEq(pos_1191, ((V)"beforebegin")))
{
#line 448 "platform"
{
foreach (V _it5054 in R.Iter(nodes_1192))
{
V n_1193 = default;
n_1193 = _it5054;
{
#line 448 "platform"
if (R.T(R.Get(th5053, KG.k_parentNode))) {
R.CallM(R.Get(th5053, KG.k_parentNode), KG.k_insertBefore, n_1193, th5053);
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
ref_1194 = R.Get(th5053, KG.k_nextSibling);
#line 448 "platform"
{
foreach (V _it5055 in R.Iter(nodes_1192))
{
V n_1195 = default;
n_1195 = _it5055;
{
#line 448 "platform"
if (R.T(R.Get(th5053, KG.k_parentNode))) {
R.CallM(R.Get(th5053, KG.k_parentNode), KG.k_insertBefore, n_1195, ref_1194);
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
f_1196 = R.Get(th5053, KG.k_firstChild);
#line 448 "platform"
{
foreach (V _it5056 in R.Iter(nodes_1192))
{
V n_1197 = default;
n_1197 = _it5056;
{
#line 448 "platform"
R.CallM(th5053, KG.k_insertBefore, n_1197, f_1196);
}
}
}
}
else
{
#line 448 "platform"
{
foreach (V _it5057 in R.Iter(nodes_1192))
{
V n_1198 = default;
n_1198 = _it5057;
{
#line 448 "platform"
R.CallM(th5053, KG.k_appendChild, n_1198);
}
}
}
}
}
}
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_innerText, R.Fn("get innerText", 0, (V th5058) => {
#line 449 "platform"
return R.Get(th5058, KG.k_textContent);
return V.Undef;
}));
R.Setter(_cls4995, false, KG.k_innerText, R.Fn("set innerText", 1, (V th5059, V v_1199) => {
V parts_1200 = default;
#line 449 "platform"
v_1199 = ((v_1199).IsNullish ? ((V)"") : R.Call(GL.c_String.Get(), V.Undef, v_1199));
#line 449 "platform"
R.Set(th5059, KG.k_textContent, ((V)""));
#line 449 "platform"
parts_1200 = R.CallM(v_1199, KG.k_split, ((V)"\n"));
#line 449 "platform"
R.CallM(parts_1200, KG.k_forEach, ((V)R.Fn("", 2, (V _ath5060, V p_1201, V i_1202) => {
#line 449 "platform"
if (R.T(i_1202))
{
#line 449 "platform"
R.CallM(th5059, KG.k_appendChild, R.CallM(document_384, KG.k_createElement, ((V)"br")));
}
#line 449 "platform"
if (R.T(p_1201))
{
#line 449 "platform"
R.CallM(th5059, KG.k_appendChild, R.New(Text_100, p_1201));
}
return V.Undef;
})));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_outerText, R.Fn("get outerText", 0, (V th5061) => {
#line 450 "platform"
return R.Get(th5061, KG.k_innerText);
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_matches, R.Fn("matches", 1, (V th5062, V s_1203) => {
#line 451 "platform"
return R.Call(__selMatch_138, V.Undef, R.Call(__selCompile_132, V.Undef, s_1203), th5062, V.Null);
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_closest, R.Fn("closest", 1, (V th5063, V s_1204) => {
V sel_1205 = default;
V n_1206 = default;
#line 452 "platform"
sel_1205 = R.Call(__selCompile_132, V.Undef, s_1204);
#line 452 "platform"
n_1206 = th5063;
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
R.Method(_cls4995, false, KG.k__clone, R.Fn("_clone", 0, (V th5064) => {
V _t5067 = default, _t5068 = default;
V c_1207 = default;
#line 453 "platform"
c_1207 = R.CallM(document_384, KG.k_createElementNS, (R.SEq(R.Get(th5064, KG.k__ns), ((V)"svg")) ? ((V)"http://www.w3.org/2000/svg") : V.Null), R.Get(th5064, KG.k__tag));
#line 453 "platform"
{
foreach (V _it5065 in R.Iter(R.Get(th5064, KG.k__attrs)))
{
V k_1208 = default;
V v_1209 = default;
var _a5066 = R.ToArr(_it5065);
_t5067 = _a5066.At(0);
k_1208 = _t5067;
_t5068 = _a5066.At(1);
v_1209 = _t5068;
{
#line 453 "platform"
R.CallM(R.Get(c_1207, KG.k__attrs), KG.k_set, k_1208, v_1209);
}
}
}
#line 453 "platform"
if (R.T(R.Get(th5064, KG.k__st)))
{
#line 453 "platform"
R.CallM(c_1207, KG.k_setAttribute, ((V)"style"), R.Get(R.Get(th5064, KG.k__st), KG.k_cssText));
}
#line 453 "platform"
if (R.In(((V)"_value"), th5064))
{
#line 453 "platform"
R.Set(c_1207, KG.k__value, R.Get(th5064, KG.k__value));
}
#line 453 "platform"
if (R.SEq(R.Get(th5064, KG.k__tag), ((V)"canvas")))
{
#line 453 "platform"
R.Set(c_1207, KG.k_width, R.Get(th5064, KG.k_width));
#line 453 "platform"
R.Set(c_1207, KG.k_height, R.Get(th5064, KG.k_height));
}
#line 453 "platform"
return c_1207;
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_getBoundingClientRect, R.Fn("getBoundingClientRect", 0, (V th5069) => {
V b_1210 = default;
V r_1211 = default;
#line 454 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 454 "platform"
b_1210 = R.Get(th5069, KG.k__box);
#line 454 "platform"
if ((!R.T(b_1210) || !R.T(R.Get(th5069, KG.k_isConnected))))
{
#line 454 "platform"
return R.New(DOMRect_110, ((V)0), ((V)0), ((V)0), ((V)0));
}
#line 454 "platform"
r_1211 = R.Call(__visualRect_314, V.Undef, th5069);
#line 454 "platform"
return R.New(DOMRect_110, R.GetI(r_1211, ((V)0)), R.GetI(r_1211, ((V)1)), R.GetI(r_1211, ((V)2)), R.GetI(r_1211, ((V)3)));
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_getClientRects, R.Fn("getClientRects", 0, (V th5070) => {
V r_1212 = default;
#line 455 "platform"
r_1212 = R.CallM(th5070, KG.k_getBoundingClientRect);
#line 455 "platform"
return ((R.T(R.Get(r_1212, KG.k_width)) || R.T(R.Get(r_1212, KG.k_height))) ? ((V)R.Arr(r_1212)) : ((V)R.Arr()));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_offsetWidth, R.Fn("get offsetWidth", 0, (V th5071) => {
#line 456 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 456 "platform"
return (R.T(R.Get(th5071, KG.k__box)) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.Get(R.Get(th5071, KG.k__box), KG.k_bw)) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_offsetHeight, R.Fn("get offsetHeight", 0, (V th5072) => {
#line 456 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 456 "platform"
return (R.T(R.Get(th5072, KG.k__box)) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.Get(R.Get(th5072, KG.k__box), KG.k_bh)) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_offsetLeft, R.Fn("get offsetLeft", 0, (V th5073) => {
V b_1213 = default;
V p_1214 = default;
#line 457 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 457 "platform"
b_1213 = R.Get(th5073, KG.k__box);
#line 457 "platform"
if (!R.T(b_1213))
{
#line 457 "platform"
return ((V)0);
}
#line 457 "platform"
p_1214 = R.Get(th5073, KG.k_offsetParent);
#line 457 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_round, R.Sub(R.Get(b_1213, KG.k_bx), ((R.T(p_1214) && R.T(R.Get(p_1214, KG.k__box))) ? R.Add(R.Get(R.Get(p_1214, KG.k__box), KG.k_bx), R.Get(R.Get(p_1214, KG.k__box), KG.k_blw)) : ((V)0))));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_offsetTop, R.Fn("get offsetTop", 0, (V th5074) => {
V b_1215 = default;
V p_1216 = default;
#line 458 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 458 "platform"
b_1215 = R.Get(th5074, KG.k__box);
#line 458 "platform"
if (!R.T(b_1215))
{
#line 458 "platform"
return ((V)0);
}
#line 458 "platform"
p_1216 = R.Get(th5074, KG.k_offsetParent);
#line 458 "platform"
return R.CallM(GL.c_Math.Get(), KG.k_round, R.Sub(R.Get(b_1215, KG.k_by), ((R.T(p_1216) && R.T(R.Get(p_1216, KG.k__box))) ? R.Add(R.Get(R.Get(p_1216, KG.k__box), KG.k_by), R.Get(R.Get(p_1216, KG.k__box), KG.k_btw)) : ((V)0))));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_offsetParent, R.Fn("get offsetParent", 0, (V th5075) => {
V n_1217 = default;
#line 459 "platform"
n_1217 = R.Get(th5075, KG.k_parentNode);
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
R.Getter(_cls4995, false, KG.k_clientWidth, R.Fn("get clientWidth", 0, (V th5076) => {
V b_1219 = default;
#line 460 "platform"
if (R.SEq(th5076, R.Get(document_384, KG.k_documentElement)))
{
#line 460 "platform"
return R.Get(window_2, KG.k_innerWidth);
}
#line 460 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 460 "platform"
b_1219 = R.Get(th5076, KG.k__box);
#line 460 "platform"
return (R.T(b_1219) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.Get(b_1219, KG.k_pw)) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_clientHeight, R.Fn("get clientHeight", 0, (V th5077) => {
V b_1220 = default;
#line 461 "platform"
if (R.SEq(th5077, R.Get(document_384, KG.k_documentElement)))
{
#line 461 "platform"
return R.Get(window_2, KG.k_innerHeight);
}
#line 461 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 461 "platform"
b_1220 = R.Get(th5077, KG.k__box);
#line 461 "platform"
return (R.T(b_1220) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.Get(b_1220, KG.k_ph)) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_clientLeft, R.Fn("get clientLeft", 0, (V th5078) => {
#line 462 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 462 "platform"
return (R.T(R.Get(th5078, KG.k__box)) ? R.Get(R.Get(th5078, KG.k__box), KG.k_blw) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_clientTop, R.Fn("get clientTop", 0, (V th5079) => {
#line 462 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 462 "platform"
return (R.T(R.Get(th5079, KG.k__box)) ? R.Get(R.Get(th5079, KG.k__box), KG.k_btw) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_scrollWidth, R.Fn("get scrollWidth", 0, (V th5080) => {
V _t5081 = default;
V b_1221 = default;
#line 463 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 463 "platform"
b_1221 = R.Get(th5080, KG.k__box);
#line 463 "platform"
return (R.T(b_1221) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(b_1221, KG.k_pw), (R.T(_t5081 = R.Get(b_1221, KG.k_cw)) ? _t5081 : ((V)0)))) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_scrollHeight, R.Fn("get scrollHeight", 0, (V th5082) => {
V _t5083 = default;
V b_1222 = default;
#line 464 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 464 "platform"
b_1222 = R.Get(th5082, KG.k__box);
#line 464 "platform"
return (R.T(b_1222) ? R.CallM(GL.c_Math.Get(), KG.k_round, R.CallM(GL.c_Math.Get(), KG.k_max, R.Get(b_1222, KG.k_ph), (R.T(_t5083 = R.Get(b_1222, KG.k_ch)) ? _t5083 : ((V)0)))) : ((V)0));
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_scrollTop, R.Fn("get scrollTop", 0, (V th5084) => {
#line 465 "platform"
return R.Get(th5084, KG.k_scrollTop_);
return V.Undef;
}));
R.Setter(_cls4995, false, KG.k_scrollTop, R.Fn("set scrollTop", 1, (V th5085, V v_1223) => {
V _t5086 = default, _t5087 = default;
V b_1224 = default;
V max_1225 = default;
#line 465 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 465 "platform"
b_1224 = R.Get(th5085, KG.k__box);
#line 465 "platform"
max_1225 = (R.T(b_1224) ? R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub((R.T(_t5086 = R.Get(b_1224, KG.k_ch)) ? _t5086 : ((V)0)), R.Get(b_1224, KG.k_ph))) : ((V)0));
#line 465 "platform"
v_1223 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, max_1225, (R.T(_t5087 = R.Pos(v_1223)) ? _t5087 : ((V)0))));
#line 465 "platform"
if (R.SNe(v_1223, R.Get(th5085, KG.k_scrollTop_)))
{
#line 465 "platform"
R.Set(th5085, KG.k_scrollTop_, v_1223);
#line 465 "platform"
R.Call(__touchPaint_262, V.Undef);
#line 465 "platform"
R.CallM(th5085, KG.k__fire2, R.New(Event_78, ((V)"scroll")));
}
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_scrollLeft, R.Fn("get scrollLeft", 0, (V th5088) => {
#line 466 "platform"
return R.Get(th5088, KG.k_scrollLeft_);
return V.Undef;
}));
R.Setter(_cls4995, false, KG.k_scrollLeft, R.Fn("set scrollLeft", 1, (V th5089, V v_1226) => {
V _t5090 = default, _t5091 = default;
V b_1227 = default;
V max_1228 = default;
#line 466 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 466 "platform"
b_1227 = R.Get(th5089, KG.k__box);
#line 466 "platform"
max_1228 = (R.T(b_1227) ? R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Sub((R.T(_t5090 = R.Get(b_1227, KG.k_cw)) ? _t5090 : ((V)0)), R.Get(b_1227, KG.k_pw))) : ((V)0));
#line 466 "platform"
v_1226 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.CallM(GL.c_Math.Get(), KG.k_min, max_1228, (R.T(_t5091 = R.Pos(v_1226)) ? _t5091 : ((V)0))));
#line 466 "platform"
if (R.SNe(v_1226, R.Get(th5089, KG.k_scrollLeft_)))
{
#line 466 "platform"
R.Set(th5089, KG.k_scrollLeft_, v_1226);
#line 466 "platform"
R.Call(__touchPaint_262, V.Undef);
#line 466 "platform"
R.CallM(th5089, KG.k__fire2, R.New(Event_78, ((V)"scroll")));
}
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_scrollTo, R.Fn("scrollTo", 2, (V th5092, V x_1229, V y_1230) => {
#line 467 "platform"
if ((R.SEq(((V)R.TypeOf(x_1229)), ((V)"object")) && R.T(x_1229)))
{
#line 467 "platform"
if (!(R.Get(x_1229, KG.k_left)).IsUndef)
{
#line 467 "platform"
R.Set(th5092, KG.k_scrollLeft, R.Get(x_1229, KG.k_left));
}
#line 467 "platform"
if (!(R.Get(x_1229, KG.k_top)).IsUndef)
{
#line 467 "platform"
R.Set(th5092, KG.k_scrollTop, R.Get(x_1229, KG.k_top));
}
}
else
{
#line 467 "platform"
R.Set(th5092, KG.k_scrollLeft, x_1229);
#line 467 "platform"
R.Set(th5092, KG.k_scrollTop, y_1230);
}
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_scrollBy, R.Fn("scrollBy", 2, (V th5093, V x_1231, V y_1232) => {
V _t5094 = default, _t5095 = default, _t5096 = default, _t5097 = default;
#line 468 "platform"
if ((R.SEq(((V)R.TypeOf(x_1231)), ((V)"object")) && R.T(x_1231)))
{
#line 468 "platform"
R.CallM(th5093, KG.k_scrollTo, ((V)JsObject.New().P(KG.k_left, R.Add(R.Get(th5093, KG.k_scrollLeft), (R.T(_t5094 = R.Get(x_1231, KG.k_left)) ? _t5094 : ((V)0)))).P(KG.k_top, R.Add(R.Get(th5093, KG.k_scrollTop), (R.T(_t5095 = R.Get(x_1231, KG.k_top)) ? _t5095 : ((V)0))))));
}
else
{
#line 468 "platform"
R.CallM(th5093, KG.k_scrollTo, R.Add(R.Get(th5093, KG.k_scrollLeft), (R.T(_t5096 = x_1231) ? _t5096 : ((V)0))), R.Add(R.Get(th5093, KG.k_scrollTop), (R.T(_t5097 = y_1232) ? _t5097 : ((V)0))));
}
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_scrollIntoView, R.Fn("scrollIntoView", 0, (V th5098) => {
V p_1233 = default;
V b_1234 = default;
#line 469 "platform"
R.Call(__layoutNow_193, V.Undef);
#line 469 "platform"
p_1233 = R.Get(th5098, KG.k_parentNode);
#line 469 "platform"
b_1234 = R.Get(th5098, KG.k__box);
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
R.Method(_cls4995, false, KG.k_focus, R.Fn("focus", 0, (V th5099) => {
#line 470 "platform"
R.Call(__setFocus_140, V.Undef, th5099);
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_blur, R.Fn("blur", 0, (V th5100) => {
#line 470 "platform"
if (R.SEq(R.Get(document_384, KG.k_activeElement), th5100))
{
#line 470 "platform"
R.Call(__setFocus_140, V.Undef, V.Null);
}
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_click, R.Fn("click", 0, (V th5101) => {
V ev_1238 = default;
#line 471 "platform"
if (R.T(R.Get(th5101, KG.k_disabled)))
{
#line 471 "platform"
return V.Undef;
}
#line 471 "platform"
ev_1238 = R.New(MouseEvent_80, ((V)"click"), ((V)JsObject.New().P(KG.k_bubbles, V.True).P(KG.k_cancelable, V.True)));
#line 471 "platform"
R.Set(ev_1238, KG.k_pointerType, ((V)""));
#line 471 "platform"
R.CallM(th5101, KG.k_dispatchEvent, ev_1238);
#line 471 "platform"
if (!R.T(R.Get(ev_1238, KG.k_defaultPrevented)))
{
#line 471 "platform"
if (R.T(R.Get(th5101, KG.k__activate))) {
R.CallM(th5101, KG.k__activate);
}
}
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_setPointerCapture, R.Fn("setPointerCapture", 1, (V th5102, V id_1239) => {
#line 472 "platform"
R.CallM(__pointerCapture_141, KG.k_set, id_1239, th5102);
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_releasePointerCapture, R.Fn("releasePointerCapture", 1, (V th5103, V id_1240) => {
#line 472 "platform"
if (R.SEq(R.CallM(__pointerCapture_141, KG.k_get, id_1240), th5103))
{
#line 472 "platform"
R.CallM(__pointerCapture_141, KG.k_delete, id_1240);
#line 472 "platform"
R.CallM(th5103, KG.k__fire2, R.New(PointerEvent_81, ((V)"lostpointercapture"), ((V)JsObject.New().P(KG.k_pointerId, id_1240))));
}
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_hasPointerCapture, R.Fn("hasPointerCapture", 1, (V th5104, V id_1241) => {
#line 472 "platform"
return V.Bool(R.SEq(R.CallM(__pointerCapture_141, KG.k_get, id_1241), th5104));
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_animate, R.Fn("animate", 0, (V th5105) => {
#line 473 "platform"
return ((V)JsObject.New().P(KG.k_finished, R.CallM(GL.c_Promise.Get(), KG.k_resolve)).P(KG.k_cancel, R.Ctor(R.Fn("cancel", 0, (V th5106) => {
return V.Undef;
}))).P(KG.k_play, R.Ctor(R.Fn("play", 0, (V th5107) => {
return V.Undef;
}))).P(KG.k_pause, R.Ctor(R.Fn("pause", 0, (V th5108) => {
return V.Undef;
}))).P(KG.k_onfinish, V.Null));
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_getAnimations, R.Fn("getAnimations", 0, (V th5109) => {
#line 474 "platform"
return ((V)R.Arr());
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_requestFullscreen, R.Fn("requestFullscreen", 0, (V th5110) => {
#line 475 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_webkitRequestFullscreen, R.Fn("webkitRequestFullscreen", 0, (V th5111) => {
#line 475 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Getter(_cls4995, false, KG.k_isContentEditable, R.Fn("get isContentEditable", 0, (V th5112) => {
#line 476 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls4995, false, KG.k_attachShadow, R.Fn("attachShadow", 0, (V th5113) => {
#line 477 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"NotSupportedError"), ((V)"NotSupportedError")));
return V.Undef;
}));
Element_109 = _cls4995;
}
#line 479 "platform"
{
V _par5114 = V.Undef;
JsFunction _cls5114 = R.Class(R.Fn("DOMRect", 4, (V th5115, V[] args5115) => {
V x_1242 = default;
V y_1243 = default;
V w_1244 = default;
V h_1245 = default;
x_1242 = R.Arg(args5115, 0);
y_1243 = R.Arg(args5115, 1);
w_1244 = R.Arg(args5115, 2);
h_1245 = R.Arg(args5115, 3);
#line 479 "platform"
R.Set(th5115, KG.k_x, x_1242);
#line 479 "platform"
R.Set(th5115, KG.k_y, y_1243);
#line 479 "platform"
R.Set(th5115, KG.k_width, w_1244);
#line 479 "platform"
R.Set(th5115, KG.k_height, h_1245);
#line 479 "platform"
R.Set(th5115, KG.k_left, (R.Lt(w_1244, ((V)0)) ? R.Add(x_1242, w_1244) : x_1242));
#line 479 "platform"
R.Set(th5115, KG.k_top, (R.Lt(h_1245, ((V)0)) ? R.Add(y_1243, h_1245) : y_1243));
#line 479 "platform"
R.Set(th5115, KG.k_right, (R.Lt(w_1244, ((V)0)) ? x_1242 : R.Add(x_1242, w_1244)));
#line 479 "platform"
R.Set(th5115, KG.k_bottom, (R.Lt(h_1245, ((V)0)) ? y_1243 : R.Add(y_1243, h_1245)));
return V.Undef;
}), _par5114);
R.Method(_cls5114, false, KG.k_toJSON, R.Fn("toJSON", 0, (V th5116) => {
#line 479 "platform"
return ((V)JsObject.New().P(KG.k_x, R.Get(th5116, KG.k_x)).P(KG.k_y, R.Get(th5116, KG.k_y)).P(KG.k_width, R.Get(th5116, KG.k_width)).P(KG.k_height, R.Get(th5116, KG.k_height)).P(KG.k_top, R.Get(th5116, KG.k_top)).P(KG.k_left, R.Get(th5116, KG.k_left)).P(KG.k_right, R.Get(th5116, KG.k_right)).P(KG.k_bottom, R.Get(th5116, KG.k_bottom)));
return V.Undef;
}));
DOMRect_110 = _cls5114;
}
#line 480 "platform"
{
V _par5117 = Element_109;
JsFunction _cls5117 = R.Class(R.Fn("HTMLElement", 0, (V th5117, V[] a5117) => { R.SuperCall(_par5117, th5117, a5117); return V.Undef; }), _par5117);
HTMLElement_111 = _cls5117;
}
#line 481 "platform"
{
V _par5118 = HTMLElement_111;
JsFunction _cls5118 = R.Class(R.Fn("HTMLCanvasElement", 0, (V th5119, V[] args5119) => {
#line 482 "platform"
R.SuperCall(_par5118, th5119, ((V)"canvas"));
#line 482 "platform"
R.Call(__canvasInit_73, V.Undef, th5119);
return V.Undef;
}), _par5118);
R.Getter(_cls5118, false, KG.k_width, R.Fn("get width", 0, (V th5120) => {
#line 483 "platform"
return R.Get(th5120, KG.k__w);
return V.Undef;
}));
R.Setter(_cls5118, false, KG.k_width, R.Fn("set width", 1, (V th5121, V v_1246) => {
#line 483 "platform"
v_1246 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.BitOr(R.Pos(v_1246), ((V)0)));
#line 483 "platform"
R.Set(th5121, KG.k__w, v_1246);
#line 483 "platform"
R.CallM(R.Get(th5121, KG.k__attrs), KG.k_set, ((V)"width"), R.Call(GL.c_String.Get(), V.Undef, v_1246));
#line 483 "platform"
R.CallM(th5121, KG.k__resize);
#line 483 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls5118, false, KG.k_height, R.Fn("get height", 0, (V th5122) => {
#line 484 "platform"
return R.Get(th5122, KG.k__h);
return V.Undef;
}));
R.Setter(_cls5118, false, KG.k_height, R.Fn("set height", 1, (V th5123, V v_1247) => {
#line 484 "platform"
v_1247 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.BitOr(R.Pos(v_1247), ((V)0)));
#line 484 "platform"
R.Set(th5123, KG.k__h, v_1247);
#line 484 "platform"
R.CallM(R.Get(th5123, KG.k__attrs), KG.k_set, ((V)"height"), R.Call(GL.c_String.Get(), V.Undef, v_1247));
#line 484 "platform"
R.CallM(th5123, KG.k__resize);
#line 484 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Method(_cls5118, false, KG.k__attrChanged, R.Fn("_attrChanged", 1, (V th5124, V n_1248) => {
#line 485 "platform"
if ((R.SEq(n_1248, ((V)"width")) || R.SEq(n_1248, ((V)"height"))))
{
V v_1249 = default;
V d_1250 = default;
V x_1251 = default;
#line 485 "platform"
v_1249 = R.CallM(th5124, KG.k_getAttribute, n_1248);
#line 485 "platform"
d_1250 = (R.SEq(n_1248, ((V)"width")) ? ((V)300) : ((V)150));
#line 485 "platform"
x_1251 = ((v_1249).IsNull ? d_1250 : (R.T(R.CallM(((V)R.Re("^\\d+$", "")), KG.k_test, R.CallM(v_1249, KG.k_trim))) ? R.Pos(R.CallM(v_1249, KG.k_trim)) : d_1250));
#line 485 "platform"
if (R.SEq(n_1248, ((V)"width")))
{
#line 485 "platform"
R.Set(th5124, KG.k__w, x_1251);
}
else
{
#line 485 "platform"
R.Set(th5124, KG.k__h, x_1251);
}
#line 485 "platform"
R.CallM(th5124, KG.k__resize);
}
return V.Undef;
}));
R.Method(_cls5118, false, KG.k__resize, R.Fn("_resize", 0, (V th5125) => {
#line 486 "platform"
R.Call(__grow_47, V.Undef, ((V)4));
#line 486 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_RESIZE));
#line 486 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th5125, KG.k__cid));
#line 486 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th5125, KG.k__w));
#line 486 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th5125, KG.k__h));
#line 486 "platform"
__curSel_46 = R.Get(th5125, KG.k__cid);
#line 486 "platform"
if (R.T(R.Get(th5125, KG.k__ctx)))
{
#line 486 "platform"
R.CallM(R.Get(th5125, KG.k__ctx), KG.k__reset);
}
#line 486 "platform"
R.Set(th5125, KG.k__touched, V.True);
return V.Undef;
}));
R.Method(_cls5118, false, KG.k_getContext, R.Fn("getContext", 2, (V th5126, V t_1252, V o_1253) => {
#line 487 "platform"
if (R.SNe(t_1252, ((V)"2d")))
{
#line 487 "platform"
return V.Null;
}
#line 487 "platform"
if (!R.T(R.Get(th5126, KG.k__ctx)))
{
#line 487 "platform"
R.Set(th5126, KG.k__ctx, R.New(CanvasRenderingContext2D_69, th5126));
#line 487 "platform"
if ((R.T(o_1253) && R.SEq(R.Get(o_1253, KG.k_alpha), V.False)))
{
#line 487 "platform"
R.Set(th5126, KG.k__alpha, V.False);
#line 487 "platform"
R.Call(__grow_47, V.Undef, ((V)2));
#line 487 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(__CMD_41, KG.k_DIRECT));
#line 487 "platform"
R.SetI(__cb_42, R.PostInc(ref __cn_43, 1), R.Get(th5126, KG.k__cid));
}
}
#line 487 "platform"
return R.Get(th5126, KG.k__ctx);
return V.Undef;
}));
R.Method(_cls5118, false, KG.k_toDataURL, R.Fn("toDataURL", 0, (V th5127) => {
#line 488 "platform"
R.Call(__flushCanvas_50, V.Undef);
#line 488 "platform"
return R.CallM(__H_1, KG.k_toDataURL, R.Get(th5127, KG.k__cid));
return V.Undef;
}));
R.Method(_cls5118, false, KG.k_toBlob, R.Fn("toBlob", 1, (V th5128, V cb_1254) => {
V u_1255 = default;
#line 489 "platform"
u_1255 = R.CallM(th5128, KG.k_toDataURL);
#line 489 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5129) => {
return R.Call(cb_1254, V.Undef, R.New(Blob_24, ((V)R.Arr(u_1255)), ((V)JsObject.New().P(KG.k_type, ((V)"image/png")))));
})), ((V)0));
return V.Undef;
}));
R.Method(_cls5118, false, KG.k_transferControlToOffscreen, R.Fn("transferControlToOffscreen", 0, (V th5130) => {
#line 490 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"NotSupportedError"), ((V)"NotSupportedError")));
return V.Undef;
}));
HTMLCanvasElement_112 = _cls5118;
}
#line 492 "platform"
{
V _par5131 = HTMLElement_111;
JsFunction _cls5131 = R.Class(R.Fn("HTMLInputElement", 0, (V th5132, V[] args5132) => {
#line 493 "platform"
R.SuperCall(_par5131, th5132, ((V)"input"));
#line 493 "platform"
R.Set(th5132, KG.k__value, V.Null);
#line 493 "platform"
R.Set(th5132, KG.k__checked, V.Null);
return V.Undef;
}), _par5131);
R.Getter(_cls5131, false, KG.k_type, R.Fn("get type", 0, (V th5133) => {
V _t5134 = default;
#line 494 "platform"
return R.CallM((R.T(_t5134 = R.CallM(th5133, KG.k_getAttribute, ((V)"type"))) ? _t5134 : ((V)"text")), KG.k_toLowerCase);
return V.Undef;
}));
R.Setter(_cls5131, false, KG.k_type, R.Fn("set type", 1, (V th5135, V v_1256) => {
#line 494 "platform"
R.CallM(th5135, KG.k_setAttribute, ((V)"type"), v_1256);
return V.Undef;
}));
R.Getter(_cls5131, false, KG.k_value, R.Fn("get value", 0, (V th5136) => {
V a_1257 = default;
#line 495 "platform"
if (!(R.Get(th5136, KG.k__value)).IsNull)
{
#line 495 "platform"
return R.Get(th5136, KG.k__value);
}
#line 495 "platform"
a_1257 = R.CallM(th5136, KG.k_getAttribute, ((V)"value"));
#line 495 "platform"
if (R.SEq(R.Get(th5136, KG.k_type), ((V)"range")))
{
#line 495 "platform"
return R.Call(GL.c_String.Get(), V.Undef, R.CallM(th5136, KG.k__clampRange, ((a_1257).IsNull ? V.NaN : R.Pos(a_1257))));
}
#line 495 "platform"
if ((R.SEq(R.Get(th5136, KG.k_type), ((V)"checkbox")) || R.SEq(R.Get(th5136, KG.k_type), ((V)"radio"))))
{
#line 495 "platform"
return ((a_1257).IsNull ? ((V)"on") : a_1257);
}
#line 495 "platform"
return ((a_1257).IsNull ? ((V)"") : a_1257);
return V.Undef;
}));
R.Setter(_cls5131, false, KG.k_value, R.Fn("set value", 1, (V th5137, V v_1258) => {
#line 496 "platform"
v_1258 = ((v_1258).IsNullish ? ((V)"") : R.Call(GL.c_String.Get(), V.Undef, v_1258));
#line 496 "platform"
if (R.SEq(R.Get(th5137, KG.k_type), ((V)"range")))
{
#line 496 "platform"
v_1258 = R.Call(GL.c_String.Get(), V.Undef, R.CallM(th5137, KG.k__clampRange, R.Pos(v_1258)));
}
#line 496 "platform"
if ((R.SEq(R.Get(th5137, KG.k_type), ((V)"text")) || !R.T(R.CallM(th5137, KG.k_hasAttribute, ((V)"type")))))
{
#line 496 "platform"
v_1258 = R.CallM(v_1258, KG.k_replace, ((V)R.Re("[\\r\\n]", "g")), ((V)""));
}
#line 496 "platform"
R.Set(th5137, KG.k__value, v_1258);
#line 496 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Method(_cls5131, false, KG.k__clampRange, R.Fn("_clampRange", 1, (V th5138, V n_1259) => {
V _t5139 = default;
V mn_1260 = default;
V mx_1261 = default;
V stp_1262 = default;
#line 497 "platform"
mn_1260 = (R.SEq(R.Get(th5138, KG.k_min), ((V)"")) ? ((V)0) : R.Pos(R.Get(th5138, KG.k_min)));
mx_1261 = (R.SEq(R.Get(th5138, KG.k_max), ((V)"")) ? ((V)100) : R.Pos(R.Get(th5138, KG.k_max)));
stp_1262 = ((R.SEq(R.Get(th5138, KG.k_step), ((V)"")) || R.SEq(R.Get(th5138, KG.k_step), ((V)"any"))) ? ((V)1) : (R.T(_t5139 = R.Pos(R.Get(th5138, KG.k_step))) ? _t5139 : ((V)1)));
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
R.Getter(_cls5131, false, KG.k_valueAsNumber, R.Fn("get valueAsNumber", 0, (V th5140) => {
#line 498 "platform"
return R.Pos(R.Get(th5140, KG.k_value));
return V.Undef;
}));
R.Setter(_cls5131, false, KG.k_valueAsNumber, R.Fn("set valueAsNumber", 1, (V th5141, V v_1263) => {
#line 498 "platform"
R.Set(th5141, KG.k_value, R.Call(GL.c_String.Get(), V.Undef, v_1263));
return V.Undef;
}));
R.Getter(_cls5131, false, KG.k_defaultValue, R.Fn("get defaultValue", 0, (V th5142) => {
V _t5143 = default;
#line 499 "platform"
return (R.T(_t5143 = R.CallM(th5142, KG.k_getAttribute, ((V)"value"))) ? _t5143 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5131, false, KG.k_defaultValue, R.Fn("set defaultValue", 1, (V th5144, V v_1264) => {
#line 499 "platform"
R.CallM(th5144, KG.k_setAttribute, ((V)"value"), v_1264);
return V.Undef;
}));
R.Getter(_cls5131, false, KG.k_checked, R.Fn("get checked", 0, (V th5145) => {
#line 500 "platform"
return (!(R.Get(th5145, KG.k__checked)).IsNull ? R.Get(th5145, KG.k__checked) : R.CallM(th5145, KG.k_hasAttribute, ((V)"checked")));
return V.Undef;
}));
R.Setter(_cls5131, false, KG.k_checked, R.Fn("set checked", 1, (V th5146, V v_1265) => {
#line 500 "platform"
R.Set(th5146, KG.k__checked, V.Bool(!!R.T(v_1265)));
#line 500 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls5131, false, KG.k_disabled, R.Fn("get disabled", 0, (V th5147) => {
#line 501 "platform"
return R.CallM(th5147, KG.k_hasAttribute, ((V)"disabled"));
return V.Undef;
}));
R.Setter(_cls5131, false, KG.k_disabled, R.Fn("set disabled", 1, (V th5148, V v_1266) => {
#line 501 "platform"
R.CallM(th5148, KG.k_toggleAttribute, ((V)"disabled"), V.Bool(!!R.T(v_1266)));
return V.Undef;
}));
R.Getter(_cls5131, false, KG.k_min, R.Fn("get min", 0, (V th5149) => {
V _t5150 = default;
#line 502 "platform"
return (R.T(_t5150 = R.CallM(th5149, KG.k_getAttribute, ((V)"min"))) ? _t5150 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5131, false, KG.k_min, R.Fn("set min", 1, (V th5151, V v_1267) => {
#line 502 "platform"
R.CallM(th5151, KG.k_setAttribute, ((V)"min"), v_1267);
return V.Undef;
}));
R.Getter(_cls5131, false, KG.k_max, R.Fn("get max", 0, (V th5152) => {
V _t5153 = default;
#line 502 "platform"
return (R.T(_t5153 = R.CallM(th5152, KG.k_getAttribute, ((V)"max"))) ? _t5153 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5131, false, KG.k_max, R.Fn("set max", 1, (V th5154, V v_1268) => {
#line 502 "platform"
R.CallM(th5154, KG.k_setAttribute, ((V)"max"), v_1268);
return V.Undef;
}));
R.Getter(_cls5131, false, KG.k_step, R.Fn("get step", 0, (V th5155) => {
V _t5156 = default;
#line 502 "platform"
return (R.T(_t5156 = R.CallM(th5155, KG.k_getAttribute, ((V)"step"))) ? _t5156 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5131, false, KG.k_step, R.Fn("set step", 1, (V th5157, V v_1269) => {
#line 502 "platform"
R.CallM(th5157, KG.k_setAttribute, ((V)"step"), v_1269);
return V.Undef;
}));
R.Getter(_cls5131, false, KG.k_placeholder, R.Fn("get placeholder", 0, (V th5158) => {
V _t5159 = default;
#line 503 "platform"
return (R.T(_t5159 = R.CallM(th5158, KG.k_getAttribute, ((V)"placeholder"))) ? _t5159 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5131, false, KG.k_placeholder, R.Fn("set placeholder", 1, (V th5160, V v_1270) => {
#line 503 "platform"
R.CallM(th5160, KG.k_setAttribute, ((V)"placeholder"), v_1270);
return V.Undef;
}));
R.Getter(_cls5131, false, KG.k_maxLength, R.Fn("get maxLength", 0, (V th5161) => {
V v_1271 = default;
#line 504 "platform"
v_1271 = R.CallM(th5161, KG.k_getAttribute, ((V)"maxlength"));
#line 504 "platform"
return ((v_1271).IsNull ? ((V)(-1)) : R.Pos(v_1271));
return V.Undef;
}));
R.Setter(_cls5131, false, KG.k_maxLength, R.Fn("set maxLength", 1, (V th5162, V v_1272) => {
#line 504 "platform"
R.CallM(th5162, KG.k_setAttribute, ((V)"maxlength"), v_1272);
return V.Undef;
}));
R.Getter(_cls5131, false, KG.k_name, R.Fn("get name", 0, (V th5163) => {
V _t5164 = default;
#line 505 "platform"
return (R.T(_t5164 = R.CallM(th5163, KG.k_getAttribute, ((V)"name"))) ? _t5164 : ((V)""));
return V.Undef;
}));
R.Method(_cls5131, false, KG.k_select, R.Fn("select", 0, (V th5165) => {
#line 506 "platform"
R.CallM(th5165, KG.k_focus);
return V.Undef;
}));
R.Method(_cls5131, false, KG.k_setSelectionRange, R.Fn("setSelectionRange", 0, (V th5166) => {
return V.Undef;
}));
R.Method(_cls5131, false, KG.k__activate, R.Fn("_activate", 0, (V th5167) => {
#line 507 "platform"
if (R.SEq(R.Get(th5167, KG.k_type), ((V)"checkbox")))
{
#line 507 "platform"
R.Set(th5167, KG.k_checked, V.Bool(!R.T(R.Get(th5167, KG.k_checked))));
#line 507 "platform"
R.CallM(th5167, KG.k_dispatchEvent, R.New(Event_78, ((V)"input"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
#line 507 "platform"
R.CallM(th5167, KG.k_dispatchEvent, R.New(Event_78, ((V)"change"), ((V)JsObject.New().P(KG.k_bubbles, V.True))));
}
return V.Undef;
}));
HTMLInputElement_113 = _cls5131;
}
#line 509 "platform"
{
V _par5168 = HTMLElement_111;
JsFunction _cls5168 = R.Class(R.Fn("HTMLButtonElement", 0, (V th5169, V[] args5169) => {
#line 509 "platform"
R.SuperCall(_par5168, th5169, ((V)"button"));
return V.Undef;
}), _par5168);
R.Getter(_cls5168, false, KG.k_disabled, R.Fn("get disabled", 0, (V th5170) => {
#line 509 "platform"
return R.CallM(th5170, KG.k_hasAttribute, ((V)"disabled"));
return V.Undef;
}));
R.Setter(_cls5168, false, KG.k_disabled, R.Fn("set disabled", 1, (V th5171, V v_1273) => {
#line 509 "platform"
R.CallM(th5171, KG.k_toggleAttribute, ((V)"disabled"), V.Bool(!!R.T(v_1273)));
return V.Undef;
}));
R.Getter(_cls5168, false, KG.k_type, R.Fn("get type", 0, (V th5172) => {
V _t5173 = default;
#line 509 "platform"
return (R.T(_t5173 = R.CallM(th5172, KG.k_getAttribute, ((V)"type"))) ? _t5173 : ((V)"submit"));
return V.Undef;
}));
R.Setter(_cls5168, false, KG.k_type, R.Fn("set type", 1, (V th5174, V v_1274) => {
#line 509 "platform"
R.CallM(th5174, KG.k_setAttribute, ((V)"type"), v_1274);
return V.Undef;
}));
R.Getter(_cls5168, false, KG.k_value, R.Fn("get value", 0, (V th5175) => {
V _t5176 = default;
#line 509 "platform"
return (R.T(_t5176 = R.CallM(th5175, KG.k_getAttribute, ((V)"value"))) ? _t5176 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5168, false, KG.k_value, R.Fn("set value", 1, (V th5177, V v_1275) => {
#line 509 "platform"
R.CallM(th5177, KG.k_setAttribute, ((V)"value"), v_1275);
return V.Undef;
}));
HTMLButtonElement_114 = _cls5168;
}
#line 510 "platform"
{
V _par5178 = HTMLElement_111;
JsFunction _cls5178 = R.Class(R.Fn("HTMLOptionElement", 0, (V th5179, V[] args5179) => {
#line 510 "platform"
R.SuperCall(_par5178, th5179, ((V)"option"));
#line 510 "platform"
R.Set(th5179, KG.k__selected, V.Null);
return V.Undef;
}), _par5178);
R.Getter(_cls5178, false, KG.k_value, R.Fn("get value", 0, (V th5180) => {
V v_1276 = default;
#line 511 "platform"
v_1276 = R.CallM(th5180, KG.k_getAttribute, ((V)"value"));
#line 511 "platform"
return ((v_1276).IsNull ? R.CallM(R.Get(th5180, KG.k_textContent), KG.k_trim) : v_1276);
return V.Undef;
}));
R.Setter(_cls5178, false, KG.k_value, R.Fn("set value", 1, (V th5181, V v_1277) => {
#line 511 "platform"
R.CallM(th5181, KG.k_setAttribute, ((V)"value"), v_1277);
return V.Undef;
}));
R.Getter(_cls5178, false, KG.k_text, R.Fn("get text", 0, (V th5182) => {
#line 512 "platform"
return R.Get(th5182, KG.k_textContent);
return V.Undef;
}));
R.Setter(_cls5178, false, KG.k_text, R.Fn("set text", 1, (V th5183, V v_1278) => {
#line 512 "platform"
R.Set(th5183, KG.k_textContent, v_1278);
return V.Undef;
}));
R.Getter(_cls5178, false, KG.k_selected, R.Fn("get selected", 0, (V th5184) => {
#line 513 "platform"
if (!(R.Get(th5184, KG.k__selected)).IsNull)
{
#line 513 "platform"
return R.Get(th5184, KG.k__selected);
}
#line 513 "platform"
return R.CallM(th5184, KG.k_hasAttribute, ((V)"selected"));
return V.Undef;
}));
R.Setter(_cls5178, false, KG.k_selected, R.Fn("set selected", 1, (V th5185, V v_1279) => {
V s_1280 = default;
#line 513 "platform"
s_1280 = R.CallM(th5185, KG.k_closest, ((V)"select"));
#line 513 "platform"
if ((R.T(s_1280) && R.T(v_1279)))
{
#line 513 "platform"
{
foreach (V _it5186 in R.Iter(R.Get(s_1280, KG.k_options)))
{
V o_1281 = default;
o_1281 = _it5186;
{
#line 513 "platform"
R.Set(o_1281, KG.k__selected, V.False);
}
}
}
}
#line 513 "platform"
R.Set(th5185, KG.k__selected, V.Bool(!!R.T(v_1279)));
#line 513 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
R.Getter(_cls5178, false, KG.k_disabled, R.Fn("get disabled", 0, (V th5187) => {
#line 514 "platform"
return R.CallM(th5187, KG.k_hasAttribute, ((V)"disabled"));
return V.Undef;
}));
R.Getter(_cls5178, false, KG.k_index, R.Fn("get index", 0, (V th5188) => {
V s_1282 = default;
#line 514 "platform"
s_1282 = R.CallM(th5188, KG.k_closest, ((V)"select"));
#line 514 "platform"
return (R.T(s_1282) ? R.CallM(R.Get(s_1282, KG.k_options), KG.k_indexOf, th5188) : ((V)0));
return V.Undef;
}));
HTMLOptionElement_115 = _cls5178;
}
#line 515 "platform"
{
V _par5189 = HTMLElement_111;
JsFunction _cls5189 = R.Class(R.Fn("HTMLSelectElement", 0, (V th5190, V[] args5190) => {
#line 515 "platform"
R.SuperCall(_par5189, th5190, ((V)"select"));
return V.Undef;
}), _par5189);
R.Getter(_cls5189, false, KG.k_options, R.Fn("get options", 0, (V th5191) => {
V r_1283 = default;
#line 516 "platform"
r_1283 = R.CallM(th5191, KG.k_querySelectorAll, ((V)"option"));
#line 516 "platform"
R.Set(r_1283, KG.k_add, ((V)R.Fn("", 1, (V _ath5192, V o_1284) => {
return R.CallM(th5191, KG.k_appendChild, o_1284);
})));
#line 516 "platform"
return r_1283;
return V.Undef;
}));
R.Getter(_cls5189, false, KG.k_selectedIndex, R.Fn("get selectedIndex", 0, (V th5193) => {
V o_1285 = default;
V idx_1286 = default;
#line 517 "platform"
o_1285 = R.Get(th5193, KG.k_options);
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
R.Setter(_cls5189, false, KG.k_selectedIndex, R.Fn("set selectedIndex", 1, (V th5194, V i_1289) => {
V o_1290 = default;
#line 518 "platform"
o_1290 = R.Get(th5194, KG.k_options);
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
R.Getter(_cls5189, false, KG.k_value, R.Fn("get value", 0, (V th5195) => {
V i_1292 = default;
#line 519 "platform"
i_1292 = R.Get(th5195, KG.k_selectedIndex);
#line 519 "platform"
return (R.Ge(i_1292, ((V)0)) ? R.Get(R.GetI(R.Get(th5195, KG.k_options), i_1292), KG.k_value) : ((V)""));
return V.Undef;
}));
R.Setter(_cls5189, false, KG.k_value, R.Fn("set value", 1, (V th5196, V v_1293) => {
V o_1294 = default;
V f_1295 = default;
#line 519 "platform"
o_1294 = R.Get(th5196, KG.k_options);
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
R.Set(th5196, KG.k_selectedIndex, f_1295);
return V.Undef;
}));
R.Getter(_cls5189, false, KG.k_selectedOptions, R.Fn("get selectedOptions", 0, (V th5197) => {
V i_1297 = default;
#line 520 "platform"
i_1297 = R.Get(th5197, KG.k_selectedIndex);
#line 520 "platform"
return (R.Ge(i_1297, ((V)0)) ? ((V)R.Arr(R.GetI(R.Get(th5197, KG.k_options), i_1297))) : ((V)R.Arr()));
return V.Undef;
}));
R.Getter(_cls5189, false, KG.k_disabled, R.Fn("get disabled", 0, (V th5198) => {
#line 521 "platform"
return R.CallM(th5198, KG.k_hasAttribute, ((V)"disabled"));
return V.Undef;
}));
R.Setter(_cls5189, false, KG.k_disabled, R.Fn("set disabled", 1, (V th5199, V v_1298) => {
#line 521 "platform"
R.CallM(th5199, KG.k_toggleAttribute, ((V)"disabled"), V.Bool(!!R.T(v_1298)));
return V.Undef;
}));
R.Getter(_cls5189, false, KG.k_length, R.Fn("get length", 0, (V th5200) => {
#line 522 "platform"
return R.Get(R.Get(th5200, KG.k_options), KG.k_length);
return V.Undef;
}));
R.Method(_cls5189, false, KG.k_add, R.Fn("add", 1, (V th5201, V o_1299) => {
#line 522 "platform"
R.CallM(th5201, KG.k_appendChild, o_1299);
return V.Undef;
}));
HTMLSelectElement_116 = _cls5189;
}
#line 523 "platform"
{
V _par5202 = HTMLElement_111;
JsFunction _cls5202 = R.Class(R.Fn("HTMLTextAreaElement", 0, (V th5203, V[] args5203) => {
#line 523 "platform"
R.SuperCall(_par5202, th5203, ((V)"textarea"));
#line 523 "platform"
R.Set(th5203, KG.k__value, V.Null);
return V.Undef;
}), _par5202);
R.Getter(_cls5202, false, KG.k_value, R.Fn("get value", 0, (V th5204) => {
#line 523 "platform"
return (!(R.Get(th5204, KG.k__value)).IsNull ? R.Get(th5204, KG.k__value) : R.Get(th5204, KG.k_textContent));
return V.Undef;
}));
R.Setter(_cls5202, false, KG.k_value, R.Fn("set value", 1, (V th5205, V v_1300) => {
#line 523 "platform"
R.Set(th5205, KG.k__value, R.Call(GL.c_String.Get(), V.Undef, v_1300));
#line 523 "platform"
R.Call(__touchDom_76, V.Undef);
return V.Undef;
}));
HTMLTextAreaElement_117 = _cls5202;
}
#line 524 "platform"
{
V _par5206 = HTMLElement_111;
JsFunction _cls5206 = R.Class(R.Fn("HTMLStyleElement", 0, (V th5207, V[] args5207) => {
#line 524 "platform"
R.SuperCall(_par5206, th5207, ((V)"style"));
return V.Undef;
}), _par5206);
R.Method(_cls5206, false, KG.k__inserted, R.Fn("_inserted", 0, (V th5208) => {
#line 524 "platform"
__cssDirty_144 = V.True;
return V.Undef;
}));
R.Method(_cls5206, false, KG.k__removed, R.Fn("_removed", 0, (V th5209) => {
#line 524 "platform"
__cssDirty_144 = V.True;
return V.Undef;
}));
R.Getter(_cls5206, false, KG.k_sheet, R.Fn("get sheet", 0, (V th5210) => {
#line 524 "platform"
return ((V)JsObject.New().P(KG.k_cssRules, ((V)R.Arr())).P(KG.k_insertRule, R.Ctor(R.Fn("insertRule", 0, (V th5211) => {
return V.Undef;
}))));
return V.Undef;
}));
HTMLStyleElement_118 = _cls5206;
}
#line 525 "platform"
{
V _par5212 = HTMLElement_111;
JsFunction _cls5212 = R.Class(R.Fn("HTMLScriptElement", 0, (V th5213, V[] args5213) => {
#line 525 "platform"
R.SuperCall(_par5212, th5213, ((V)"script"));
return V.Undef;
}), _par5212);
HTMLScriptElement_119 = _cls5212;
}
#line 526 "platform"
{
V _par5214 = HTMLElement_111;
JsFunction _cls5214 = R.Class(R.Fn("HTMLImageElement", 0, (V th5215, V[] args5215) => {
#line 526 "platform"
R.SuperCall(_par5214, th5215, ((V)"img"));
#line 526 "platform"
R.Set(th5215, KG.k_complete, V.True);
#line 526 "platform"
R.Set(th5215, KG.k_naturalWidth, ((V)0));
#line 526 "platform"
R.Set(th5215, KG.k_naturalHeight, ((V)0));
return V.Undef;
}), _par5214);
R.Getter(_cls5214, false, KG.k_src, R.Fn("get src", 0, (V th5216) => {
V _t5217 = default;
#line 526 "platform"
return (R.T(_t5217 = R.CallM(th5216, KG.k_getAttribute, ((V)"src"))) ? _t5217 : ((V)""));
return V.Undef;
}));
R.Setter(_cls5214, false, KG.k_src, R.Fn("set src", 1, (V th5218, V v_1301) => {
#line 526 "platform"
R.CallM(th5218, KG.k_setAttribute, ((V)"src"), v_1301);
#line 526 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5219) => {
#line 526 "platform"
if (R.T(R.Get(th5218, KG.k_onerror))) {
R.CallM(th5218, KG.k_onerror, R.New(Event_78, ((V)"error")));
}
return V.Undef;
})), ((V)0));
return V.Undef;
}));
R.Getter(_cls5214, false, KG.k_width, R.Fn("get width", 0, (V th5220) => {
#line 526 "platform"
return ((V)0);
return V.Undef;
}));
R.Getter(_cls5214, false, KG.k_height, R.Fn("get height", 0, (V th5221) => {
#line 526 "platform"
return ((V)0);
return V.Undef;
}));
HTMLImageElement_120 = _cls5214;
}
#line 527 "platform"
{
V _par5222 = Element_109;
JsFunction _cls5222 = R.Class(R.Fn("SVGElement", 1, (V th5223, V[] args5223) => {
V t_1302 = default;
t_1302 = R.Arg(args5223, 0);
#line 527 "platform"
R.SuperCall(_par5222, th5223, t_1302, ((V)"svg"));
return V.Undef;
}), _par5222);
SVGElement_121 = _cls5222;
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
V _par5224 = Node_97;
JsFunction _cls5224 = R.Class(R.Fn("Document", 0, (V th5225, V[] args5225) => {
#line 633 "platform"
R.SuperCall(_par5224, th5225);
#line 633 "platform"
R.Set(th5225, KG.k_ownerDocument, V.Null);
#line 633 "platform"
R.Set(th5225, KG.k__focus, V.Null);
#line 633 "platform"
R.Set(th5225, KG.k_readyState, ((V)"loading"));
#line 633 "platform"
R.Set(th5225, KG.k_visibilityState, ((V)"visible"));
#line 633 "platform"
R.Set(th5225, KG.k_cookie, ((V)""));
#line 633 "platform"
R.Set(th5225, KG.k_title, ((V)"Windup Wonderland"));
#line 633 "platform"
R.Set(th5225, KG.k_fonts, ((V)JsObject.New().P(KG.k_ready, R.CallM(GL.c_Promise.Get(), KG.k_resolve)).P(KG.k_load, R.Fn("load", 0, (V _ath5226) => {
return R.CallM(GL.c_Promise.Get(), KG.k_resolve, ((V)R.Arr()));
})).P(KG.k_check, R.Fn("check", 0, (V _ath5227) => {
return V.True;
})).P(KG.k_add, R.Ctor(R.Fn("add", 0, (V th5228) => {
return V.Undef;
}))).P(KG.k_addEventListener, R.Ctor(R.Fn("addEventListener", 0, (V th5229) => {
return V.Undef;
})))));
return V.Undef;
}), _par5224);
R.Getter(_cls5224, false, KG.k_nodeType, R.Fn("get nodeType", 0, (V th5230) => {
#line 634 "platform"
return ((V)9);
return V.Undef;
}));
R.Getter(_cls5224, false, KG.k_nodeName, R.Fn("get nodeName", 0, (V th5231) => {
#line 634 "platform"
return ((V)"#document");
return V.Undef;
}));
R.Getter(_cls5224, false, KG.k_documentElement, R.Fn("get documentElement", 0, (V th5232) => {
V _t5233 = default;
#line 635 "platform"
return (R.T(_t5233 = R.CallM(R.Get(th5232, KG.k_childNodes), KG.k_find, ((V)R.Fn("", 1, (V _ath5234, V c_1426) => {
return V.Bool(R.SEq(R.Get(c_1426, KG.k_nodeType), ((V)1)));
})))) ? _t5233 : V.Null);
return V.Undef;
}));
R.Getter(_cls5224, false, KG.k_head, R.Fn("get head", 0, (V th5235) => {
#line 636 "platform"
return R.Get(th5235, KG.k__head);
return V.Undef;
}));
R.Getter(_cls5224, false, KG.k_body, R.Fn("get body", 0, (V th5236) => {
#line 636 "platform"
return R.Get(th5236, KG.k__body);
return V.Undef;
}));
R.Getter(_cls5224, false, KG.k_hidden, R.Fn("get hidden", 0, (V th5237) => {
#line 637 "platform"
return V.Bool(R.SEq(R.Get(th5237, KG.k_visibilityState), ((V)"hidden")));
return V.Undef;
}));
R.Getter(_cls5224, false, KG.k_activeElement, R.Fn("get activeElement", 0, (V th5238) => {
V _t5239 = default;
#line 638 "platform"
return (R.T(_t5239 = R.Get(th5238, KG.k__focus)) ? _t5239 : R.Get(th5238, KG.k__body));
return V.Undef;
}));
R.Method(_cls5224, false, KG.k_createElement, R.Fn("createElement", 1, (V th5240, V t_1427) => {
V e_1428 = default;
#line 639 "platform"
e_1428 = R.Call(__mkEl_123, V.Undef, R.Call(GL.c_String.Get(), V.Undef, t_1427), V.False);
#line 639 "platform"
R.Set(e_1428, KG.k_ownerDocument, th5240);
#line 639 "platform"
return e_1428;
return V.Undef;
}));
R.Method(_cls5224, false, KG.k_createElementNS, R.Fn("createElementNS", 2, (V th5241, V ns_1429, V t_1430) => {
V e_1431 = default;
#line 640 "platform"
e_1431 = ((R.T(ns_1429) && R.Ge(R.CallM(ns_1429, KG.k_indexOf, ((V)"svg")), ((V)0))) ? R.New(SVGElement_121, t_1430) : R.Call(__mkEl_123, V.Undef, t_1430, V.False));
#line 640 "platform"
R.Set(e_1431, KG.k_ownerDocument, th5241);
#line 640 "platform"
return e_1431;
return V.Undef;
}));
R.Method(_cls5224, false, KG.k_createTextNode, R.Fn("createTextNode", 1, (V th5242, V t_1432) => {
#line 641 "platform"
return R.New(Text_100, t_1432);
return V.Undef;
}));
R.Method(_cls5224, false, KG.k_createComment, R.Fn("createComment", 1, (V th5243, V t_1433) => {
#line 641 "platform"
return R.New(Comment_101, t_1433);
return V.Undef;
}));
R.Method(_cls5224, false, KG.k_createDocumentFragment, R.Fn("createDocumentFragment", 0, (V th5244) => {
#line 641 "platform"
return R.New(DocumentFragment_102);
return V.Undef;
}));
R.Method(_cls5224, false, KG.k_createEvent, R.Fn("createEvent", 0, (V th5245) => {
#line 642 "platform"
return R.New(Event_78, ((V)""));
return V.Undef;
}));
R.Method(_cls5224, false, KG.k_getElementById, R.Fn("getElementById", 1, (V th5246, V id_1434) => {
V _t5247 = default, _t5250 = default, _t5251 = default;
V m_1435 = default;
V c_1436 = default;
V r_1437 = default;
#line 643 "platform"
id_1434 = R.Call(GL.c_String.Get(), V.Undef, id_1434);
#line 643 "platform"
m_1435 = (R.T(_t5247 = R.Get(th5246, KG.k__idc)) ? _t5247 : R.Set(th5246, KG.k__idc, R.New(GL.c_Map.Get())));
#line 643 "platform"
c_1436 = R.CallM(m_1435, KG.k_get, id_1434);
#line 643 "platform"
if (!(c_1436).IsUndef)
{
#line 643 "platform"
if ((c_1436).IsNull)
{
#line 643 "platform"
if (R.SEq(R.Get(th5246, KG.k__idv), __domVersion_75))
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
if (R.SNe(R.Get(th5246, KG.k__idv), __domVersion_75))
{
#line 643 "platform"
{
foreach (V _it5248 in R.Iter(m_1435))
{
V k_1438 = default;
V v_1439 = default;
var _a5249 = R.ToArr(_it5248);
_t5250 = _a5249.At(0);
k_1438 = _t5250;
_t5251 = _a5249.At(1);
v_1439 = _t5251;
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
R.Set(th5246, KG.k__idv, __domVersion_75);
}
#line 643 "platform"
r_1437 = V.Null;
#line 643 "platform"
R.Call(__walk_98, V.Undef, th5246, ((V)R.Fn("", 1, (V _ath5252, V e_1440) => {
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
R.Method(_cls5224, false, KG.k_elementFromPoint, R.Fn("elementFromPoint", 2, (V th5253, V x_1441, V y_1442) => {
#line 644 "platform"
return R.Call(__hitTest_310, V.Undef, x_1441, y_1442);
return V.Undef;
}));
R.Method(_cls5224, false, KG.k_elementsFromPoint, R.Fn("elementsFromPoint", 2, (V th5254, V x_1443, V y_1444) => {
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
R.Method(_cls5224, false, KG.k_hasFocus, R.Fn("hasFocus", 0, (V th5255) => {
#line 646 "platform"
return V.True;
return V.Undef;
}));
R.Method(_cls5224, false, KG.k_exitFullscreen, R.Fn("exitFullscreen", 0, (V th5256) => {
#line 647 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls5224, false, KG.k_webkitExitFullscreen, R.Fn("webkitExitFullscreen", 0, (V th5257) => {
#line 647 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Getter(_cls5224, false, KG.k_fullscreenElement, R.Fn("get fullscreenElement", 0, (V th5258) => {
#line 648 "platform"
return V.Null;
return V.Undef;
}));
R.Method(_cls5224, false, KG.k_execCommand, R.Fn("execCommand", 0, (V th5259) => {
#line 649 "platform"
return V.False;
return V.Undef;
}));
R.Method(_cls5224, false, KG.k_getSelection, R.Fn("getSelection", 0, (V th5260) => {
#line 650 "platform"
return ((V)JsObject.New().P(KG.k_removeAllRanges, R.Ctor(R.Fn("removeAllRanges", 0, (V th5261) => {
return V.Undef;
}))).P(KG.k_addRange, R.Ctor(R.Fn("addRange", 0, (V th5262) => {
return V.Undef;
}))).P(KG.k_toString, R.Ctor(R.Fn("toString", 0, (V th5263) => {
#line 650 "platform"
return ((V)"");
return V.Undef;
}))));
return V.Undef;
}));
Document_139 = _cls5224;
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
foreach (V _it5264 in R.Iter(((V)R.Arr(((V)"top"), ((V)"right"), ((V)"bottom"), ((V)"left")))))
{
V s_1450 = default;
s_1450 = _it5264;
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
foreach (V _it5265 in R.Iter(((V)R.Arr(((V)"top-left"), ((V)"top-right"), ((V)"bottom-right"), ((V)"bottom-left")))))
{
V c_1451 = default;
c_1451 = _it5265;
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
__BOX4_151 = ((V)R.Fn("__BOX4", 1, (V _ath5266, V v_1471) => {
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
__px_195 = ((V)R.Fn("__px", 2, (V _ath5267, V v_1790, V c_1791) => {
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
__EASE_268 = ((V)JsObject.New().P(KG.k_ease, R.Call(__bez_267, V.Undef, ((V)(0.25D)), ((V)(0.1D)), ((V)(0.25D)), ((V)1))).P(KG.k_linear, R.Fn("linear", 1, (V _ath5268, V t_2577) => {
return t_2577;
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
V _par5269 = V.Undef;
JsFunction _cls5269 = R.Class(R.Fn("AudioParam", 5, (V th5270, V[] args5270) => {
V _t5271 = default, _t5272 = default;
V node_3357 = default;
V name_3358 = default;
V def_3359 = default;
V min_3360 = default;
V max_3361 = default;
node_3357 = R.Arg(args5270, 0);
name_3358 = R.Arg(args5270, 1);
def_3359 = R.Arg(args5270, 2);
min_3360 = R.Arg(args5270, 3);
max_3361 = R.Arg(args5270, 4);
#line 1514 "platform"
R.Set(th5270, KG.k__n, node_3357);
#line 1514 "platform"
R.Set(th5270, KG.k__name, name_3358);
#line 1514 "platform"
R.Set(th5270, KG.k__v, def_3359);
#line 1514 "platform"
R.Set(th5270, KG.k_defaultValue, def_3359);
#line 1514 "platform"
R.Set(th5270, KG.k_minValue, ((_t5271 = min_3360).IsNullish ? ((V)(-3.4e38D)) : _t5271));
#line 1514 "platform"
R.Set(th5270, KG.k_maxValue, ((_t5272 = max_3361).IsNullish ? ((V)(3.4e38D)) : _t5272));
#line 1514 "platform"
R.Set(th5270, KG.k__ev, ((V)R.Arr()));
return V.Undef;
}), _par5269);
R.Getter(_cls5269, false, KG.k_value, R.Fn("get value", 0, (V th5273) => {
#line 1515 "platform"
return R.CallM(th5273, KG.k__eval, R.Get(R.Get(R.Get(th5273, KG.k__n), KG.k_context), KG.k_currentTime));
return V.Undef;
}));
R.Setter(_cls5269, false, KG.k_value, R.Fn("set value", 1, (V th5274, V v_3362) => {
V t_3363 = default;
#line 1516 "platform"
v_3362 = R.Pos(v_3362);
#line 1516 "platform"
if (!R.T(R.Call(GL.c_isFinite.Get(), V.Undef, v_3362)))
{
#line 1516 "platform"
return V.Undef;
}
#line 1516 "platform"
R.Set(th5274, KG.k__v, v_3362);
#line 1516 "platform"
t_3363 = R.Get(R.Get(R.Get(th5274, KG.k__n), KG.k_context), KG.k_currentTime);
#line 1516 "platform"
R.CallM(th5274, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)0)).P(KG.k_v, v_3362).P(KG.k_t, t_3363)));
#line 1516 "platform"
R.Call(__acmd_356, V.Undef, ((V)"pv"), R.Get(R.Get(th5274, KG.k__n), KG.k__id), R.Get(th5274, KG.k__name), v_3362);
return V.Undef;
}));
R.Method(_cls5269, false, KG.k__ins, R.Fn("_ins", 1, (V th5275, V e_3364) => {
V ev_3365 = default;
V i_3366 = default;
#line 1517 "platform"
ev_3365 = R.Get(th5275, KG.k__ev);
#line 1517 "platform"
i_3366 = R.Get(ev_3365, KG.k_length);
#line 1517 "platform"
while ((R.Gt(i_3366, ((V)0)) && R.Gt(R.Get(R.GetI(ev_3365, R.Sub(i_3366, ((V)1))), KG.k_t), R.Get(e_3364, KG.k_t))))
{
#line 1517 "platform"
R.PostInc(ref i_3366, -1);
}
#line 1517 "platform"
R.CallM(ev_3365, KG.k_splice, i_3366, ((V)0), e_3364);
#line 1517 "platform"
if (R.Gt(R.Get(ev_3365, KG.k_length), ((V)64)))
{
V now_3367 = default;
V k_3368 = default;
#line 1517 "platform"
now_3367 = R.Get(R.Get(R.Get(th5275, KG.k__n), KG.k_context), KG.k_currentTime);
#line 1517 "platform"
k_3368 = ((V)0);
#line 1517 "platform"
while ((R.Lt(k_3368, R.Sub(R.Get(ev_3365, KG.k_length), ((V)2))) && R.Le(R.Get(R.GetI(ev_3365, R.Add(k_3368, ((V)1))), KG.k_t), now_3367)))
{
#line 1517 "platform"
R.PostInc(ref k_3368, 1);
}
#line 1517 "platform"
if (R.Gt(k_3368, ((V)0)))
{
V base_3369 = default;
#line 1517 "platform"
base_3369 = R.CallM(th5275, KG.k__eval, R.Get(R.GetI(ev_3365, k_3368), KG.k_t));
#line 1517 "platform"
R.CallM(ev_3365, KG.k_splice, ((V)0), k_3368);
#line 1517 "platform"
R.SetI(ev_3365, ((V)0), ((V)JsObject.New().P(KG.k_k, ((V)0)).P(KG.k_v, base_3369).P(KG.k_t, R.Get(R.GetI(ev_3365, ((V)0)), KG.k_t))));
}
}
return V.Undef;
}));
R.Method(_cls5269, false, KG.k__eval, R.Fn("_eval", 1, (V th5276, V t_3370) => {
V ev_3371 = default;
V v_3372 = default;
V pt_3373 = default;
V pv_3374 = default;
#line 1518 "platform"
ev_3371 = R.Get(th5276, KG.k__ev);
#line 1518 "platform"
if (!R.T(R.Get(ev_3371, KG.k_length)))
{
#line 1518 "platform"
return R.Get(th5276, KG.k__v);
}
#line 1518 "platform"
v_3372 = R.Get(th5276, KG.k__v);
pt_3373 = ((V)0);
pv_3374 = R.Get(th5276, KG.k__v);
#line 1518 "platform"
{
V i_3375 = default;
i_3375 = ((V)0);
for (; R.Lt(i_3375, R.Get(ev_3371, KG.k_length)); R.PostInc(ref i_3375, 1))
{
V e_3376 = default;
#line 1518 "platform"
e_3376 = R.GetI(ev_3371, i_3375);
#line 1518 "platform"
if ((R.SEq(R.Get(e_3376, KG.k_k), ((V)1)) || R.SEq(R.Get(e_3376, KG.k_k), ((V)2))))
{
#line 1518 "platform"
if (R.Lt(t_3370, R.Get(e_3376, KG.k_t)))
{
V f_3377 = default;
#line 1518 "platform"
if (R.Lt(t_3370, pt_3373))
{
#line 1518 "platform"
return pv_3374;
}
#line 1518 "platform"
f_3377 = R.Div(R.Sub(t_3370, pt_3373), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)(1.0e-9D)), R.Sub(R.Get(e_3376, KG.k_t), pt_3373)));
#line 1518 "platform"
if (R.SEq(R.Get(e_3376, KG.k_k), ((V)1)))
{
#line 1518 "platform"
return R.Add(pv_3374, R.Mul(R.Sub(R.Get(e_3376, KG.k_v), pv_3374), f_3377));
}
#line 1518 "platform"
if ((R.Le(pv_3374, ((V)0)) || R.Le(R.Get(e_3376, KG.k_v), ((V)0))))
{
#line 1518 "platform"
return pv_3374;
}
#line 1518 "platform"
return R.Mul(pv_3374, R.CallM(GL.c_Math.Get(), KG.k_pow, R.Div(R.Get(e_3376, KG.k_v), pv_3374), f_3377));
}
#line 1518 "platform"
pv_3374 = R.Get(e_3376, KG.k_v);
#line 1518 "platform"
pt_3373 = R.Get(e_3376, KG.k_t);
#line 1518 "platform"
continue;
}
#line 1519 "platform"
if (R.Gt(R.Get(e_3376, KG.k_t), t_3370))
{
#line 1519 "platform"
return pv_3374;
}
#line 1519 "platform"
if (R.SEq(R.Get(e_3376, KG.k_k), ((V)0)))
{
#line 1519 "platform"
pv_3374 = R.Get(e_3376, KG.k_v);
#line 1519 "platform"
pt_3373 = R.Get(e_3376, KG.k_t);
}
else
{
#line 1519 "platform"
if (R.SEq(R.Get(e_3376, KG.k_k), ((V)3)))
{
V nx_3378 = default;
V end_3379 = default;
V vv_3380 = default;
#line 1519 "platform"
nx_3378 = R.GetI(ev_3371, R.Add(i_3375, ((V)1)));
#line 1519 "platform"
end_3379 = ((R.T(nx_3378) && R.Le(R.Get(nx_3378, KG.k_t), t_3370)) ? R.Get(nx_3378, KG.k_t) : t_3370);
#line 1519 "platform"
vv_3380 = R.Add(R.Get(e_3376, KG.k_v), R.Mul(R.Sub(pv_3374, R.Get(e_3376, KG.k_v)), R.CallM(GL.c_Math.Get(), KG.k_exp, R.Div(R.Neg(R.Sub(end_3379, R.Get(e_3376, KG.k_t))), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)(0.000001D)), R.Get(e_3376, KG.k_tc))))));
#line 1519 "platform"
if ((R.T(nx_3378) && R.Le(R.Get(nx_3378, KG.k_t), t_3370)))
{
#line 1519 "platform"
pv_3374 = vv_3380;
#line 1519 "platform"
pt_3373 = R.Get(nx_3378, KG.k_t);
#line 1519 "platform"
continue;
}
#line 1519 "platform"
return vv_3380;
}
}
}
}
#line 1519 "platform"
return pv_3374;
return V.Undef;
}));
R.Method(_cls5269, false, KG.k_setValueAtTime, R.Fn("setValueAtTime", 2, (V th5277, V v_3381, V t_3382) => {
#line 1520 "platform"
v_3381 = R.Pos(v_3381);
#line 1520 "platform"
t_3382 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Pos(t_3382));
#line 1520 "platform"
if ((!R.T(R.Call(GL.c_isFinite.Get(), V.Undef, v_3381)) || !R.T(R.Call(GL.c_isFinite.Get(), V.Undef, t_3382))))
{
#line 1520 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"non-finite")));
}
#line 1520 "platform"
R.CallM(th5277, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)0)).P(KG.k_v, v_3381).P(KG.k_t, t_3382)));
#line 1520 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5277, KG.k__n), KG.k__id), R.Get(th5277, KG.k__name), ((V)0), v_3381, t_3382, ((V)0));
#line 1520 "platform"
return th5277;
return V.Undef;
}));
R.Method(_cls5269, false, KG.k_linearRampToValueAtTime, R.Fn("linearRampToValueAtTime", 2, (V th5278, V v_3383, V t_3384) => {
#line 1521 "platform"
v_3383 = R.Pos(v_3383);
#line 1521 "platform"
t_3384 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Pos(t_3384));
#line 1521 "platform"
R.CallM(th5278, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)1)).P(KG.k_v, v_3383).P(KG.k_t, t_3384)));
#line 1521 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5278, KG.k__n), KG.k__id), R.Get(th5278, KG.k__name), ((V)1), v_3383, t_3384, ((V)0));
#line 1521 "platform"
return th5278;
return V.Undef;
}));
R.Method(_cls5269, false, KG.k_exponentialRampToValueAtTime, R.Fn("exponentialRampToValueAtTime", 2, (V th5279, V v_3385, V t_3386) => {
#line 1522 "platform"
v_3385 = R.Pos(v_3385);
#line 1522 "platform"
t_3386 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Pos(t_3386));
#line 1522 "platform"
if (R.SEq(v_3385, ((V)0)))
{
#line 1522 "platform"
throw new JsThrow(R.New(GL.c_RangeError.Get(), ((V)"exponential ramp to 0")));
}
#line 1522 "platform"
R.CallM(th5279, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)2)).P(KG.k_v, v_3385).P(KG.k_t, t_3386)));
#line 1522 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5279, KG.k__n), KG.k__id), R.Get(th5279, KG.k__name), ((V)2), v_3385, t_3386, ((V)0));
#line 1522 "platform"
return th5279;
return V.Undef;
}));
R.Method(_cls5269, false, KG.k_setTargetAtTime, R.Fn("setTargetAtTime", 3, (V th5280, V v_3387, V t_3388, V tc_3389) => {
#line 1523 "platform"
v_3387 = R.Pos(v_3387);
#line 1523 "platform"
t_3388 = R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), R.Pos(t_3388));
#line 1523 "platform"
tc_3389 = R.Pos(tc_3389);
#line 1523 "platform"
R.CallM(th5280, KG.k__ins, ((V)JsObject.New().P(KG.k_k, ((V)3)).P(KG.k_v, v_3387).P(KG.k_t, t_3388).P(KG.k_tc, tc_3389)));
#line 1523 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5280, KG.k__n), KG.k__id), R.Get(th5280, KG.k__name), ((V)3), v_3387, t_3388, tc_3389);
#line 1523 "platform"
return th5280;
return V.Undef;
}));
R.Method(_cls5269, false, KG.k_setValueCurveAtTime, R.Fn("setValueCurveAtTime", 3, (V th5281, V curve_3390, V t_3391, V d_3392) => {
V n_3393 = default;
#line 1524 "platform"
n_3393 = R.Get(curve_3390, KG.k_length);
#line 1524 "platform"
{
V i_3394 = default;
i_3394 = ((V)0);
for (; R.Lt(i_3394, n_3393); R.PostInc(ref i_3394, 1))
{
#line 1524 "platform"
R.CallM(th5281, KG.k_linearRampToValueAtTime, R.GetI(curve_3390, i_3394), R.Add(t_3391, R.Div(R.Mul(d_3392, i_3394), R.CallM(GL.c_Math.Get(), KG.k_max, ((V)1), R.Sub(n_3393, ((V)1))))));
}
}
#line 1524 "platform"
return th5281;
return V.Undef;
}));
R.Method(_cls5269, false, KG.k_cancelScheduledValues, R.Fn("cancelScheduledValues", 1, (V th5282, V t_3395) => {
V base_3396 = default;
#line 1525 "platform"
t_3395 = R.Pos(t_3395);
#line 1525 "platform"
base_3396 = R.CallM(th5282, KG.k__eval, t_3395);
#line 1525 "platform"
R.Set(th5282, KG.k__ev, R.CallM(R.Get(th5282, KG.k__ev), KG.k_filter, ((V)R.Fn("", 1, (V _ath5283, V e_3397) => {
return V.Bool(R.Lt(R.Get(e_3397, KG.k_t), t_3395));
}))));
#line 1525 "platform"
if (!R.T(R.Get(R.Get(th5282, KG.k__ev), KG.k_length)))
{
#line 1525 "platform"
R.Set(th5282, KG.k__v, base_3396);
}
#line 1525 "platform"
R.CallN(__acmd_356, V.Undef, ((V)"pa"), R.Get(R.Get(th5282, KG.k__n), KG.k__id), R.Get(th5282, KG.k__name), ((V)4), ((V)0), t_3395, ((V)0));
#line 1525 "platform"
return th5282;
return V.Undef;
}));
R.Method(_cls5269, false, KG.k_cancelAndHoldAtTime, R.Fn("cancelAndHoldAtTime", 1, (V th5284, V t_3398) => {
V v_3399 = default;
#line 1526 "platform"
v_3399 = R.CallM(th5284, KG.k__eval, t_3398);
#line 1526 "platform"
R.CallM(th5284, KG.k_cancelScheduledValues, t_3398);
#line 1526 "platform"
R.CallM(th5284, KG.k_setValueAtTime, v_3399, t_3398);
#line 1526 "platform"
return th5284;
return V.Undef;
}));
R.Method(_cls5269, false, KG.k_connect, R.Fn("connect", 0, (V th5285) => {
return V.Undef;
}));
AudioParam_357 = _cls5269;
}
#line 1528 "platform"
{
V _par5286 = EventTarget_93;
JsFunction _cls5286 = R.Class(R.Fn("AudioNode", 3, (V th5287, V[] args5287) => {
V _t5288 = default;
V ctx_3400 = default;
V kind_3401 = default;
V args_3402 = default;
ctx_3400 = R.Arg(args5287, 0);
kind_3401 = R.Arg(args5287, 1);
args_3402 = R.Arg(args5287, 2);
#line 1528 "platform"
R.SuperCall(_par5286, th5287);
#line 1528 "platform"
R.Set(th5287, KG.k_context, ctx_3400);
#line 1528 "platform"
R.Set(th5287, KG.k__id, R.PostInc(ref __audioSeq_354, 1));
#line 1528 "platform"
R.Set(th5287, KG.k__kind, kind_3401);
#line 1528 "platform"
R.Set(th5287, KG.k_numberOfInputs, ((V)1));
#line 1528 "platform"
R.Set(th5287, KG.k_numberOfOutputs, ((V)1));
#line 1528 "platform"
R.Set(th5287, KG.k_channelCount, ((V)2));
#line 1528 "platform"
R.Call(__acmd_356, V.Undef, ((V)"new"), R.Get(th5287, KG.k__id), kind_3401, (R.T(_t5288 = args_3402) ? _t5288 : V.Null));
return V.Undef;
}), _par5286);
R.Method(_cls5286, false, KG.k_connect, R.Fn("connect", 3, (V th5289, V dst_3403, V out_3404, V inp_3405) => {
#line 1529 "platform"
if (R.InstOf(dst_3403, AudioParam_357))
{
#line 1529 "platform"
R.Call(__acmd_356, V.Undef, ((V)"con"), R.Get(th5289, KG.k__id), R.Get(R.Get(dst_3403, KG.k__n), KG.k__id), R.Get(dst_3403, KG.k__name));
#line 1529 "platform"
return V.Undef;
}
#line 1529 "platform"
if ((!R.T(dst_3403) || (R.Get(dst_3403, KG.k__id)).IsUndef))
{
#line 1529 "platform"
throw new JsThrow(R.New(GL.c_TypeError.Get(), ((V)"connect target")));
}
#line 1529 "platform"
R.Call(__acmd_356, V.Undef, ((V)"con"), R.Get(th5289, KG.k__id), R.Get(dst_3403, KG.k__id), V.Null);
#line 1529 "platform"
return dst_3403;
return V.Undef;
}));
R.Method(_cls5286, false, KG.k_disconnect, R.Fn("disconnect", 1, (V th5290, V dst_3406) => {
#line 1530 "platform"
if (((dst_3406).IsUndef || R.SEq(((V)R.TypeOf(dst_3406)), ((V)"number"))))
{
#line 1530 "platform"
R.Call(__acmd_356, V.Undef, ((V)"dis"), R.Get(th5290, KG.k__id), V.Null, V.Null);
}
else
{
#line 1530 "platform"
if (R.InstOf(dst_3406, AudioParam_357))
{
#line 1530 "platform"
R.Call(__acmd_356, V.Undef, ((V)"dis"), R.Get(th5290, KG.k__id), R.Get(R.Get(dst_3406, KG.k__n), KG.k__id), R.Get(dst_3406, KG.k__name));
}
else
{
#line 1530 "platform"
R.Call(__acmd_356, V.Undef, ((V)"dis"), R.Get(th5290, KG.k__id), R.Get(dst_3406, KG.k__id), V.Null);
}
}
return V.Undef;
}));
AudioNode_358 = _cls5286;
}
#line 1531 "platform"
{
V _par5291 = AudioNode_358;
JsFunction _cls5291 = R.Class(R.Fn("GainNode", 1, (V th5292, V[] args5292) => {
V ctx_3407 = default;
ctx_3407 = R.Arg(args5292, 0);
#line 1531 "platform"
R.SuperCall(_par5291, th5292, ctx_3407, ((V)"gain"));
#line 1531 "platform"
R.Set(th5292, KG.k_gain, R.New(AudioParam_357, th5292, ((V)"gain"), ((V)1)));
return V.Undef;
}), _par5291);
GainNode_359 = _cls5291;
}
#line 1532 "platform"
{
V _par5293 = AudioNode_358;
JsFunction _cls5293 = R.Class(R.Fn("OscillatorNode", 1, (V th5294, V[] args5294) => {
V ctx_3408 = default;
ctx_3408 = R.Arg(args5294, 0);
#line 1532 "platform"
R.SuperCall(_par5293, th5294, ctx_3408, ((V)"osc"));
#line 1532 "platform"
R.Set(th5294, KG.k_frequency, R.New(AudioParam_357, th5294, ((V)"frequency"), ((V)440)));
#line 1532 "platform"
R.Set(th5294, KG.k_detune, R.New(AudioParam_357, th5294, ((V)"detune"), ((V)0)));
#line 1532 "platform"
R.Set(th5294, KG.k__type, ((V)"sine"));
#line 1532 "platform"
R.Set(th5294, KG.k_onended, V.Null);
return V.Undef;
}), _par5293);
R.Getter(_cls5293, false, KG.k_type, R.Fn("get type", 0, (V th5295) => {
#line 1533 "platform"
return R.Get(th5295, KG.k__type);
return V.Undef;
}));
R.Setter(_cls5293, false, KG.k_type, R.Fn("set type", 1, (V th5296, V v_3409) => {
#line 1533 "platform"
if (!R.T(R.CallM(((V)R.Re("^(sine|square|sawtooth|triangle)$", "")), KG.k_test, v_3409)))
{
#line 1533 "platform"
return V.Undef;
}
#line 1533 "platform"
R.Set(th5296, KG.k__type, v_3409);
#line 1533 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5296, KG.k__id), ((V)"type"), v_3409);
return V.Undef;
}));
R.Method(_cls5293, false, KG.k_setPeriodicWave, R.Fn("setPeriodicWave", 0, (V th5297) => {
return V.Undef;
}));
R.Method(_cls5293, false, KG.k_start, R.Fn("start", 1, (V th5298, V t_3410) => {
V _t5299 = default;
#line 1535 "platform"
if (R.T(R.Get(th5298, KG.k__st)))
{
#line 1535 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"already started"), ((V)"InvalidStateError")));
}
#line 1535 "platform"
R.Set(th5298, KG.k__st, V.True);
#line 1535 "platform"
R.Call(__acmd_356, V.Undef, ((V)"start"), R.Get(th5298, KG.k__id), (R.T(_t5299 = R.Pos(t_3410)) ? _t5299 : ((V)0)), ((V)0), ((V)(-1)));
#line 1535 "platform"
R.CallM(__audioEnd_371, KG.k_set, R.Get(th5298, KG.k__id), th5298);
return V.Undef;
}));
R.Method(_cls5293, false, KG.k_stop, R.Fn("stop", 1, (V th5300, V t_3411) => {
V _t5301 = default;
#line 1536 "platform"
if (!R.T(R.Get(th5300, KG.k__st)))
{
#line 1536 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"not started"), ((V)"InvalidStateError")));
}
#line 1536 "platform"
R.Call(__acmd_356, V.Undef, ((V)"stop"), R.Get(th5300, KG.k__id), (R.T(_t5301 = R.Pos(t_3411)) ? _t5301 : ((V)0)));
return V.Undef;
}));
OscillatorNode_360 = _cls5293;
}
#line 1537 "platform"
{
V _par5302 = AudioNode_358;
JsFunction _cls5302 = R.Class(R.Fn("BiquadFilterNode", 1, (V th5303, V[] args5303) => {
V ctx_3412 = default;
ctx_3412 = R.Arg(args5303, 0);
#line 1537 "platform"
R.SuperCall(_par5302, th5303, ctx_3412, ((V)"biquad"));
#line 1537 "platform"
R.Set(th5303, KG.k_frequency, R.New(AudioParam_357, th5303, ((V)"frequency"), ((V)350)));
#line 1537 "platform"
R.Set(th5303, KG.k_Q, R.New(AudioParam_357, th5303, ((V)"Q"), ((V)1)));
#line 1537 "platform"
R.Set(th5303, KG.k_gain, R.New(AudioParam_357, th5303, ((V)"gain"), ((V)0)));
#line 1537 "platform"
R.Set(th5303, KG.k_detune, R.New(AudioParam_357, th5303, ((V)"detune"), ((V)0)));
#line 1537 "platform"
R.Set(th5303, KG.k__type, ((V)"lowpass"));
return V.Undef;
}), _par5302);
R.Getter(_cls5302, false, KG.k_type, R.Fn("get type", 0, (V th5304) => {
#line 1538 "platform"
return R.Get(th5304, KG.k__type);
return V.Undef;
}));
R.Setter(_cls5302, false, KG.k_type, R.Fn("set type", 1, (V th5305, V v_3413) => {
#line 1538 "platform"
R.Set(th5305, KG.k__type, v_3413);
#line 1538 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5305, KG.k__id), ((V)"type"), v_3413);
return V.Undef;
}));
R.Method(_cls5302, false, KG.k_getFrequencyResponse, R.Fn("getFrequencyResponse", 0, (V th5306) => {
return V.Undef;
}));
BiquadFilterNode_361 = _cls5302;
}
#line 1539 "platform"
{
V _par5307 = AudioNode_358;
JsFunction _cls5307 = R.Class(R.Fn("DynamicsCompressorNode", 1, (V th5308, V[] args5308) => {
V ctx_3414 = default;
ctx_3414 = R.Arg(args5308, 0);
#line 1539 "platform"
R.SuperCall(_par5307, th5308, ctx_3414, ((V)"comp"));
#line 1539 "platform"
R.Set(th5308, KG.k_threshold, R.New(AudioParam_357, th5308, ((V)"threshold"), ((V)(-24))));
#line 1539 "platform"
R.Set(th5308, KG.k_knee, R.New(AudioParam_357, th5308, ((V)"knee"), ((V)30)));
#line 1539 "platform"
R.Set(th5308, KG.k_ratio, R.New(AudioParam_357, th5308, ((V)"ratio"), ((V)12)));
#line 1539 "platform"
R.Set(th5308, KG.k_attack, R.New(AudioParam_357, th5308, ((V)"attack"), ((V)(0.003D))));
#line 1539 "platform"
R.Set(th5308, KG.k_release, R.New(AudioParam_357, th5308, ((V)"release"), ((V)(0.25D))));
#line 1539 "platform"
R.Set(th5308, KG.k_reduction, ((V)0));
return V.Undef;
}), _par5307);
DynamicsCompressorNode_362 = _cls5307;
}
#line 1540 "platform"
{
V _par5309 = AudioNode_358;
JsFunction _cls5309 = R.Class(R.Fn("StereoPannerNode", 1, (V th5310, V[] args5310) => {
V ctx_3415 = default;
ctx_3415 = R.Arg(args5310, 0);
#line 1540 "platform"
R.SuperCall(_par5309, th5310, ctx_3415, ((V)"pan"));
#line 1540 "platform"
R.Set(th5310, KG.k_pan, R.New(AudioParam_357, th5310, ((V)"pan"), ((V)0)));
return V.Undef;
}), _par5309);
StereoPannerNode_363 = _cls5309;
}
#line 1541 "platform"
{
V _par5311 = AudioNode_358;
JsFunction _cls5311 = R.Class(R.Fn("DelayNode", 2, (V th5312, V[] args5312) => {
V _t5313 = default;
V ctx_3416 = default;
V max_3417 = default;
ctx_3416 = R.Arg(args5312, 0);
max_3417 = R.Arg(args5312, 1);
#line 1541 "platform"
R.SuperCall(_par5311, th5312, ctx_3416, ((V)"delay"), ((V)R.Arr((R.T(_t5313 = max_3417) ? _t5313 : ((V)1)))));
#line 1541 "platform"
R.Set(th5312, KG.k_delayTime, R.New(AudioParam_357, th5312, ((V)"delayTime"), ((V)0)));
return V.Undef;
}), _par5311);
DelayNode_364 = _cls5311;
}
#line 1542 "platform"
{
V _par5314 = AudioNode_358;
JsFunction _cls5314 = R.Class(R.Fn("WaveShaperNode", 1, (V th5315, V[] args5315) => {
V ctx_3418 = default;
ctx_3418 = R.Arg(args5315, 0);
#line 1542 "platform"
R.SuperCall(_par5314, th5315, ctx_3418, ((V)"shaper"));
#line 1542 "platform"
R.Set(th5315, KG.k__curve, V.Null);
#line 1542 "platform"
R.Set(th5315, KG.k_oversample, ((V)"none"));
return V.Undef;
}), _par5314);
R.Getter(_cls5314, false, KG.k_curve, R.Fn("get curve", 0, (V th5316) => {
#line 1542 "platform"
return R.Get(th5316, KG.k__curve);
return V.Undef;
}));
R.Setter(_cls5314, false, KG.k_curve, R.Fn("set curve", 1, (V th5317, V c_3419) => {
#line 1542 "platform"
R.Set(th5317, KG.k__curve, c_3419);
#line 1542 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5317, KG.k__id), ((V)"curve"), (R.T(c_3419) ? R.CallM(GL.c_Array.Get(), KG.k_from, c_3419) : V.Null));
return V.Undef;
}));
WaveShaperNode_365 = _cls5314;
}
#line 1543 "platform"
{
V _par5318 = AudioNode_358;
JsFunction _cls5318 = R.Class(R.Fn("ConvolverNode", 1, (V th5319, V[] args5319) => {
V ctx_3420 = default;
ctx_3420 = R.Arg(args5319, 0);
#line 1543 "platform"
R.SuperCall(_par5318, th5319, ctx_3420, ((V)"gain"));
#line 1543 "platform"
R.Set(th5319, KG.k_buffer, V.Null);
#line 1543 "platform"
R.Set(th5319, KG.k_normalize, V.True);
return V.Undef;
}), _par5318);
ConvolverNode_366 = _cls5318;
}
#line 1544 "platform"
{
V _par5320 = AudioNode_358;
JsFunction _cls5320 = R.Class(R.Fn("AnalyserNode", 1, (V th5321, V[] args5321) => {
V ctx_3421 = default;
ctx_3421 = R.Arg(args5321, 0);
#line 1544 "platform"
R.SuperCall(_par5320, th5321, ctx_3421, ((V)"gain"));
#line 1544 "platform"
R.Set(th5321, KG.k_fftSize, ((V)2048));
#line 1544 "platform"
R.Set(th5321, KG.k_frequencyBinCount, ((V)1024));
return V.Undef;
}), _par5320);
R.Method(_cls5320, false, KG.k_getByteFrequencyData, R.Fn("getByteFrequencyData", 1, (V th5322, V a_3422) => {
#line 1544 "platform"
R.CallM(a_3422, KG.k_fill, ((V)0));
return V.Undef;
}));
R.Method(_cls5320, false, KG.k_getFloatTimeDomainData, R.Fn("getFloatTimeDomainData", 1, (V th5323, V a_3423) => {
#line 1544 "platform"
R.CallM(a_3423, KG.k_fill, ((V)0));
return V.Undef;
}));
R.Method(_cls5320, false, KG.k_getByteTimeDomainData, R.Fn("getByteTimeDomainData", 1, (V th5324, V a_3424) => {
#line 1544 "platform"
R.CallM(a_3424, KG.k_fill, ((V)128));
return V.Undef;
}));
AnalyserNode_367 = _cls5320;
}
#line 1545 "platform"
{
V _par5325 = V.Undef;
JsFunction _cls5325 = R.Class(R.Fn("AudioBuffer", 1, (V th5326, V[] args5326) => {
V _t5327 = default, _t5328 = default;
V o_3425 = default;
o_3425 = R.Arg(args5326, 0);
#line 1545 "platform"
R.Set(th5326, KG.k_numberOfChannels, (R.T(_t5327 = R.Get(o_3425, KG.k_numberOfChannels)) ? _t5327 : ((V)1)));
#line 1545 "platform"
R.Set(th5326, KG.k_length, R.BitOr(R.Get(o_3425, KG.k_length), ((V)0)));
#line 1545 "platform"
R.Set(th5326, KG.k_sampleRate, (R.T(_t5328 = R.Get(o_3425, KG.k_sampleRate)) ? _t5328 : ((V)48000)));
#line 1545 "platform"
R.Set(th5326, KG.k_duration, R.Div(R.Get(th5326, KG.k_length), R.Get(th5326, KG.k_sampleRate)));
#line 1545 "platform"
R.Set(th5326, KG.k__ch, ((V)R.Arr()));
#line 1545 "platform"
{
V i_3426 = default;
i_3426 = ((V)0);
for (; R.Lt(i_3426, R.Get(th5326, KG.k_numberOfChannels)); R.PostInc(ref i_3426, 1))
{
#line 1545 "platform"
R.CallM(R.Get(th5326, KG.k__ch), KG.k_push, R.New(GL.c_Float32Array.Get(), R.Get(th5326, KG.k_length)));
}
}
#line 1545 "platform"
R.Set(th5326, KG.k__id, ((V)0));
#line 1545 "platform"
R.Set(th5326, KG.k__dirty, V.True);
return V.Undef;
}), _par5325);
R.Method(_cls5325, false, KG.k_getChannelData, R.Fn("getChannelData", 1, (V th5329, V i_3427) => {
#line 1546 "platform"
R.Set(th5329, KG.k__dirty, V.True);
#line 1546 "platform"
return R.GetI(R.Get(th5329, KG.k__ch), i_3427);
return V.Undef;
}));
R.Method(_cls5325, false, KG.k_copyToChannel, R.Fn("copyToChannel", 3, (V th5330, V src_3428, V i_3429, V o_3430) => {
V _t5331 = default;
#line 1546 "platform"
R.CallM(R.GetI(R.Get(th5330, KG.k__ch), i_3429), KG.k_set, src_3428, (R.T(_t5331 = o_3430) ? _t5331 : ((V)0)));
#line 1546 "platform"
R.Set(th5330, KG.k__dirty, V.True);
return V.Undef;
}));
R.Method(_cls5325, false, KG.k_copyFromChannel, R.Fn("copyFromChannel", 3, (V th5332, V dst_3431, V i_3432, V o_3433) => {
V _t5333 = default, _t5334 = default;
#line 1546 "platform"
R.CallM(dst_3431, KG.k_set, R.CallM(R.GetI(R.Get(th5332, KG.k__ch), i_3432), KG.k_subarray, (R.T(_t5333 = o_3433) ? _t5333 : ((V)0)), R.Add((R.T(_t5334 = o_3433) ? _t5334 : ((V)0)), R.Get(dst_3431, KG.k_length))));
return V.Undef;
}));
R.Method(_cls5325, false, KG.k__upload, R.Fn("_upload", 0, (V th5335) => {
#line 1547 "platform"
if (R.T(R.Get(th5335, KG.k__native)))
{
#line 1547 "platform"
return R.Get(th5335, KG.k__id);
}
#line 1547 "platform"
if (!R.T(R.Get(th5335, KG.k__id)))
{
#line 1547 "platform"
R.Set(th5335, KG.k__id, R.PostInc(ref __audioSeq_354, 1));
}
#line 1547 "platform"
if (R.T(R.Get(th5335, KG.k__dirty)))
{
V all_3434 = default;
#line 1547 "platform"
R.Set(th5335, KG.k__dirty, V.False);
#line 1547 "platform"
R.Call(__aflush_355, V.Undef);
#line 1547 "platform"
all_3434 = R.New(GL.c_Float32Array.Get(), R.Mul(R.Get(th5335, KG.k_length), R.Get(th5335, KG.k_numberOfChannels)));
#line 1547 "platform"
{
V c_3435 = default;
c_3435 = ((V)0);
for (; R.Lt(c_3435, R.Get(th5335, KG.k_numberOfChannels)); R.PostInc(ref c_3435, 1))
{
#line 1547 "platform"
R.CallM(all_3434, KG.k_set, R.GetI(R.Get(th5335, KG.k__ch), c_3435), R.Mul(c_3435, R.Get(th5335, KG.k_length)));
}
}
#line 1547 "platform"
R.CallM(__H_1, KG.k_audioBuffer, R.Get(th5335, KG.k__id), R.Get(th5335, KG.k_numberOfChannels), R.Get(th5335, KG.k_length), R.Get(th5335, KG.k_sampleRate), R.Get(all_3434, KG.k_buffer));
}
#line 1547 "platform"
return R.Get(th5335, KG.k__id);
return V.Undef;
}));
AudioBuffer_368 = _cls5325;
}
#line 1548 "platform"
{
V _par5336 = AudioNode_358;
JsFunction _cls5336 = R.Class(R.Fn("AudioBufferSourceNode", 1, (V th5337, V[] args5337) => {
V ctx_3436 = default;
ctx_3436 = R.Arg(args5337, 0);
#line 1548 "platform"
R.SuperCall(_par5336, th5337, ctx_3436, ((V)"src"));
#line 1548 "platform"
R.Set(th5337, KG.k_playbackRate, R.New(AudioParam_357, th5337, ((V)"playbackRate"), ((V)1)));
#line 1548 "platform"
R.Set(th5337, KG.k_detune, R.New(AudioParam_357, th5337, ((V)"detune"), ((V)0)));
#line 1548 "platform"
R.Set(th5337, KG.k__buf, V.Null);
#line 1548 "platform"
R.Set(th5337, KG.k__loop, V.False);
#line 1548 "platform"
R.Set(th5337, KG.k_loopStart, ((V)0));
#line 1548 "platform"
R.Set(th5337, KG.k_loopEnd, ((V)0));
#line 1548 "platform"
R.Set(th5337, KG.k_onended, V.Null);
return V.Undef;
}), _par5336);
R.Getter(_cls5336, false, KG.k_buffer, R.Fn("get buffer", 0, (V th5338) => {
#line 1549 "platform"
return R.Get(th5338, KG.k__buf);
return V.Undef;
}));
R.Setter(_cls5336, false, KG.k_buffer, R.Fn("set buffer", 1, (V th5339, V b_3437) => {
#line 1549 "platform"
R.Set(th5339, KG.k__buf, b_3437);
return V.Undef;
}));
R.Getter(_cls5336, false, KG.k_loop, R.Fn("get loop", 0, (V th5340) => {
#line 1550 "platform"
return R.Get(th5340, KG.k__loop);
return V.Undef;
}));
R.Setter(_cls5336, false, KG.k_loop, R.Fn("set loop", 1, (V th5341, V v_3438) => {
#line 1550 "platform"
R.Set(th5341, KG.k__loop, V.Bool(!!R.T(v_3438)));
#line 1550 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5341, KG.k__id), ((V)"loop"), R.Get(th5341, KG.k__loop));
return V.Undef;
}));
R.Method(_cls5336, false, KG.k_start, R.Fn("start", 3, (V th5342, V t_3439, V off_3440, V dur_3441) => {
V _t5343 = default, _t5344 = default;
#line 1551 "platform"
if (R.T(R.Get(th5342, KG.k__st)))
{
#line 1551 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"already started"), ((V)"InvalidStateError")));
}
#line 1551 "platform"
R.Set(th5342, KG.k__st, V.True);
#line 1551 "platform"
if (R.T(R.Get(th5342, KG.k__buf)))
{
V id_3442 = default;
#line 1551 "platform"
id_3442 = R.CallM(R.Get(th5342, KG.k__buf), KG.k__upload);
#line 1551 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5342, KG.k__id), ((V)"buffer"), id_3442);
}
#line 1551 "platform"
R.Call(__acmd_356, V.Undef, ((V)"prop"), R.Get(th5342, KG.k__id), ((V)"loopRange"), ((V)R.Arr(R.Get(th5342, KG.k_loopStart), R.Get(th5342, KG.k_loopEnd))));
#line 1551 "platform"
R.Call(__acmd_356, V.Undef, ((V)"start"), R.Get(th5342, KG.k__id), (R.T(_t5343 = R.Pos(t_3439)) ? _t5343 : ((V)0)), (R.T(_t5344 = R.Pos(off_3440)) ? _t5344 : ((V)0)), ((dur_3441).IsUndef ? ((V)(-1)) : R.Pos(dur_3441)));
#line 1551 "platform"
R.CallM(__audioEnd_371, KG.k_set, R.Get(th5342, KG.k__id), th5342);
return V.Undef;
}));
R.Method(_cls5336, false, KG.k_stop, R.Fn("stop", 1, (V th5345, V t_3443) => {
V _t5346 = default;
#line 1552 "platform"
if (!R.T(R.Get(th5345, KG.k__st)))
{
#line 1552 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"not started"), ((V)"InvalidStateError")));
}
#line 1552 "platform"
R.Call(__acmd_356, V.Undef, ((V)"stop"), R.Get(th5345, KG.k__id), (R.T(_t5346 = R.Pos(t_3443)) ? _t5346 : ((V)0)));
return V.Undef;
}));
AudioBufferSourceNode_369 = _cls5336;
}
#line 1553 "platform"
{
V _par5347 = AudioNode_358;
JsFunction _cls5347 = R.Class(R.Fn("MediaElementAudioSourceNode", 2, (V th5348, V[] args5348) => {
V ctx_3444 = default;
V o_3445 = default;
V el_3446 = default;
ctx_3444 = R.Arg(args5348, 0);
o_3445 = R.Arg(args5348, 1);
#line 1553 "platform"
el_3446 = R.Get(o_3445, KG.k_mediaElement);
#line 1553 "platform"
if (R.T(R.Get(el_3446, KG.k__srcNode)))
{
#line 1553 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"already connected"), ((V)"InvalidStateError")));
}
#line 1553 "platform"
R.SuperCall(_par5347, th5348, ctx_3444, ((V)"media"), ((V)R.Arr(R.Get(el_3446, KG.k__mid))));
#line 1553 "platform"
R.Set(th5348, KG.k_mediaElement, el_3446);
#line 1553 "platform"
R.Set(el_3446, KG.k__srcNode, th5348);
return V.Undef;
}), _par5347);
MediaElementAudioSourceNode_370 = _cls5347;
}
#line 1554 "platform"
__audioEnd_371 = R.New(GL.c_Map.Get());
#line 1555 "platform"
{
V _par5349 = EventTarget_93;
JsFunction _cls5349 = R.Class(R.Fn("BaseAudioContext", 0, (V th5349, V[] a5349) => { R.SuperCall(_par5349, th5349, a5349); return V.Undef; }), _par5349);
BaseAudioContext_372 = _cls5349;
}
#line 1556 "platform"
__actx_373 = V.Null;
#line 1557 "platform"
{
V _par5350 = BaseAudioContext_372;
JsFunction _cls5350 = R.Class(R.Fn("AudioContext", 0, (V th5351, V[] args5351) => {
#line 1557 "platform"
R.SuperCall(_par5350, th5351);
#line 1557 "platform"
R.Set(th5351, KG.k__state, ((V)"suspended"));
#line 1557 "platform"
R.Set(th5351, KG.k_sampleRate, R.CallM(__H_1, KG.k_audioRate));
#line 1557 "platform"
R.Set(th5351, KG.k_destination, ((V)JsObject.New().P(KG.k__id, ((V)0)).P(KG.k_context, th5351).P(KG.k_maxChannelCount, ((V)2)).P(KG.k_channelCount, ((V)2))));
#line 1557 "platform"
R.Set(th5351, KG.k_listener, ((V)JsObject.New()));
#line 1557 "platform"
R.Set(th5351, KG.k_baseLatency, ((V)(0.01D)));
#line 1557 "platform"
R.Set(th5351, KG.k_outputLatency, ((V)(0.02D)));
#line 1557 "platform"
R.Set(th5351, KG.k_onstatechange, V.Null);
#line 1557 "platform"
__actx_373 = th5351;
#line 1557 "platform"
R.Call(__acmd_356, V.Undef, ((V)"ctx"), ((V)1));
#line 1558 "platform"
R.CallM(th5351, KG.k__setState, ((V)"running"));
return V.Undef;
}), _par5350);
R.Getter(_cls5350, false, KG.k_state, R.Fn("get state", 0, (V th5352) => {
#line 1559 "platform"
return R.Get(th5352, KG.k__state);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k__setState, R.Fn("_setState", 1, (V th5353, V s_3447) => {
#line 1559 "platform"
if (R.SEq(R.Get(th5353, KG.k__state), s_3447))
{
#line 1559 "platform"
return V.Undef;
}
#line 1559 "platform"
R.Set(th5353, KG.k__state, s_3447);
#line 1559 "platform"
R.Call(__acmd_356, V.Undef, ((V)"state"), s_3447);
#line 1559 "platform"
try
{
#line 1559 "platform"
R.CallM(th5353, KG.k_dispatchEvent, R.New(Event_78, ((V)"statechange")));
#line 1559 "platform"
if (R.T(R.Get(th5353, KG.k_onstatechange)))
{
#line 1559 "platform"
R.CallM(th5353, KG.k_onstatechange);
}
}
catch (Exception _ex5354)
{
V e_3448 = R.Caught(_ex5354);
}
return V.Undef;
}));
R.Getter(_cls5350, false, KG.k_currentTime, R.Fn("get currentTime", 0, (V th5355) => {
#line 1560 "platform"
return R.CallM(__H_1, KG.k_audioTime);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_resume, R.Fn("resume", 0, (V th5356) => {
#line 1561 "platform"
if (R.SNe(R.Get(th5356, KG.k__state), ((V)"closed")))
{
#line 1561 "platform"
R.CallM(th5356, KG.k__setState, ((V)"running"));
}
#line 1561 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_suspend, R.Fn("suspend", 0, (V th5357) => {
#line 1561 "platform"
if (R.SNe(R.Get(th5357, KG.k__state), ((V)"closed")))
{
#line 1561 "platform"
R.CallM(th5357, KG.k__setState, ((V)"suspended"));
}
#line 1561 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_close, R.Fn("close", 0, (V th5358) => {
#line 1561 "platform"
R.CallM(th5358, KG.k__setState, ((V)"closed"));
#line 1561 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_resolve);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createGain, R.Fn("createGain", 0, (V th5359) => {
#line 1562 "platform"
return R.New(GainNode_359, th5359);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createOscillator, R.Fn("createOscillator", 0, (V th5360) => {
#line 1562 "platform"
return R.New(OscillatorNode_360, th5360);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createBiquadFilter, R.Fn("createBiquadFilter", 0, (V th5361) => {
#line 1562 "platform"
return R.New(BiquadFilterNode_361, th5361);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createDynamicsCompressor, R.Fn("createDynamicsCompressor", 0, (V th5362) => {
#line 1562 "platform"
return R.New(DynamicsCompressorNode_362, th5362);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createStereoPanner, R.Fn("createStereoPanner", 0, (V th5363) => {
#line 1562 "platform"
return R.New(StereoPannerNode_363, th5363);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createDelay, R.Fn("createDelay", 1, (V th5364, V m_3449) => {
#line 1562 "platform"
return R.New(DelayNode_364, th5364, m_3449);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createWaveShaper, R.Fn("createWaveShaper", 0, (V th5365) => {
#line 1562 "platform"
return R.New(WaveShaperNode_365, th5365);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createConvolver, R.Fn("createConvolver", 0, (V th5366) => {
#line 1562 "platform"
return R.New(ConvolverNode_366, th5366);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createAnalyser, R.Fn("createAnalyser", 0, (V th5367) => {
#line 1562 "platform"
return R.New(AnalyserNode_367, th5367);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createBufferSource, R.Fn("createBufferSource", 0, (V th5368) => {
#line 1563 "platform"
return R.New(AudioBufferSourceNode_369, th5368);
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createBuffer, R.Fn("createBuffer", 3, (V th5369, V ch_3450, V len_3451, V sr_3452) => {
#line 1563 "platform"
return R.New(AudioBuffer_368, ((V)JsObject.New().P(KG.k_numberOfChannels, ch_3450).P(KG.k_length, len_3451).P(KG.k_sampleRate, sr_3452)));
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createMediaElementSource, R.Fn("createMediaElementSource", 1, (V th5370, V el_3453) => {
#line 1563 "platform"
return R.New(MediaElementAudioSourceNode_370, th5370, ((V)JsObject.New().P(KG.k_mediaElement, el_3453)));
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_createPeriodicWave, R.Fn("createPeriodicWave", 0, (V th5371) => {
#line 1564 "platform"
return ((V)JsObject.New());
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_getOutputTimestamp, R.Fn("getOutputTimestamp", 0, (V th5372) => {
#line 1565 "platform"
return ((V)JsObject.New().P(KG.k_contextTime, R.Get(th5372, KG.k_currentTime)).P(KG.k_performanceTime, R.CallM(GL.c_performance.Get(), KG.k_now)));
return V.Undef;
}));
R.Method(_cls5350, false, KG.k_decodeAudioData, R.Fn("decodeAudioData", 3, (V th5373, V ab_3454, V ok_3455, V err_3456) => {
#line 1566 "platform"
return R.New(GL.c_Promise.Get(), ((V)R.Fn("", 2, (V _ath5374, V res_3457, V rej_3458) => {
#line 1566 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5375) => {
V meta_3459 = default;
V p_3460 = default;
V b_3461 = default;
#line 1566 "platform"
meta_3459 = V.Null;
#line 1566 "platform"
try
{
V u_3462 = default;
#line 1566 "platform"
R.Call(__aflush_355, V.Undef);
#line 1566 "platform"
u_3462 = (R.InstOf(ab_3454, GL.c_ArrayBuffer.Get()) ? ab_3454 : R.Get(ab_3454, KG.k_buffer));
#line 1566 "platform"
meta_3459 = R.CallM(__H_1, KG.k_decodeAudio, u_3462);
}
catch (Exception _ex5376)
{
V e_3463 = R.Caught(_ex5376);
#line 1566 "platform"
meta_3459 = V.Null;
}
#line 1567 "platform"
if (!R.T(meta_3459))
{
V ex_3464 = default;
#line 1567 "platform"
ex_3464 = R.New(DOMException_77, ((V)"Unable to decode audio data"), ((V)"EncodingError"));
#line 1567 "platform"
if (R.T(err_3456))
{
#line 1567 "platform"
R.Call(err_3456, V.Undef, ex_3464);
}
#line 1567 "platform"
R.Call(rej_3458, V.Undef, ex_3464);
#line 1567 "platform"
return V.Undef;
}
#line 1567 "platform"
p_3460 = R.CallM(meta_3459, KG.k_split, ((V)","));
#line 1567 "platform"
b_3461 = R.New(AudioBuffer_368, ((V)JsObject.New().P(KG.k_numberOfChannels, R.Pos(R.GetI(p_3460, ((V)1)))).P(KG.k_length, R.Pos(R.GetI(p_3460, ((V)2)))).P(KG.k_sampleRate, R.Pos(R.GetI(p_3460, ((V)3))))));
#line 1567 "platform"
R.Set(b_3461, KG.k__id, R.Pos(R.GetI(p_3460, ((V)0))));
#line 1567 "platform"
R.Set(b_3461, KG.k__native, V.True);
#line 1567 "platform"
R.Set(b_3461, KG.k__dirty, V.False);
#line 1567 "platform"
if (R.T(ok_3455))
{
#line 1567 "platform"
R.Call(ok_3455, V.Undef, b_3461);
}
#line 1567 "platform"
R.Call(res_3457, V.Undef, b_3461);
return V.Undef;
})), ((V)0));
return V.Undef;
})));
return V.Undef;
}));
AudioContext_374 = _cls5350;
}
#line 1568 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioContext, AudioContext_374);
#line 1568 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_webkitAudioContext, AudioContext_374);
#line 1568 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioParam, AudioParam_357);
#line 1568 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioNode, AudioNode_358);
#line 1568 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_GainNode, GainNode_359);
#line 1568 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioBuffer, AudioBuffer_368);
#line 1568 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_OscillatorNode, OscillatorNode_360);
#line 1568 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_AudioBufferSourceNode, AudioBufferSourceNode_369);
#line 1568 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_BiquadFilterNode, BiquadFilterNode_361);
#line 1569 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_OfflineAudioContext, V.Undef);
#line 1571 "platform"
__media_375 = R.New(GL.c_Map.Get());
#line 1571 "platform"
__mediaSeq_376 = ((V)1);
#line 1572 "platform"
{
V _par5377 = HTMLElement_111;
JsFunction _cls5377 = R.Class(R.Fn("HTMLMediaElement", 1, (V th5378, V[] args5378) => {
V tag_3465 = default;
tag_3465 = R.Arg(args5378, 0);
#line 1572 "platform"
R.SuperCall(_par5377, th5378, tag_3465);
#line 1572 "platform"
R.Set(th5378, KG.k__mid, R.PostInc(ref __mediaSeq_376, 1));
#line 1572 "platform"
R.CallM(__media_375, KG.k_set, R.Get(th5378, KG.k__mid), R.New(GL.c_WeakRef.Get(), th5378));
#line 1572 "platform"
R.Set(th5378, KG.k__paused, V.True);
#line 1572 "platform"
R.Set(th5378, KG.k__ended, V.False);
#line 1572 "platform"
R.Set(th5378, KG.k__ct, ((V)0));
#line 1572 "platform"
R.Set(th5378, KG.k__dur, V.NaN);
#line 1572 "platform"
R.Set(th5378, KG.k__vol, ((V)1));
#line 1572 "platform"
R.Set(th5378, KG.k__loop, V.False);
#line 1572 "platform"
R.Set(th5378, KG.k__muted, V.False);
#line 1572 "platform"
R.Set(th5378, KG.k__rate, ((V)1));
#line 1572 "platform"
R.Set(th5378, KG.k_readyState, ((V)0));
#line 1572 "platform"
R.Set(th5378, KG.k_preload, ((V)"auto"));
#line 1572 "platform"
R.Set(th5378, KG.k_autoplay, V.False);
#line 1572 "platform"
R.Set(th5378, KG.k_crossOrigin, V.Null);
#line 1572 "platform"
R.Set(th5378, KG.k__src, ((V)""));
#line 1572 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mnew"), R.Get(th5378, KG.k__mid));
return V.Undef;
}), _par5377);
R.Getter(_cls5377, false, KG.k_src, R.Fn("get src", 0, (V th5379) => {
#line 1573 "platform"
return R.Get(th5379, KG.k__src);
return V.Undef;
}));
R.Setter(_cls5377, false, KG.k_src, R.Fn("set src", 1, (V th5380, V v_3466) => {
#line 1573 "platform"
v_3466 = R.Call(GL.c_String.Get(), V.Undef, v_3466);
#line 1573 "platform"
R.Set(th5380, KG.k__src, v_3466);
#line 1573 "platform"
R.CallM(th5380, KG.k_setAttribute, ((V)"src"), v_3466);
#line 1573 "platform"
R.CallM(th5380, KG.k__load);
return V.Undef;
}));
R.Method(_cls5377, false, KG.k__load, R.Fn("_load", 0, (V th5381) => {
V _t5383 = default;
V v_3467 = default;
#line 1574 "platform"
v_3467 = R.Get(th5381, KG.k__src);
#line 1574 "platform"
R.Set(th5381, KG.k__ended, V.False);
#line 1574 "platform"
R.Set(th5381, KG.k__ct, ((V)0));
#line 1574 "platform"
R.Set(th5381, KG.k__dur, V.NaN);
#line 1574 "platform"
R.Set(th5381, KG.k_readyState, ((V)0));
#line 1574 "platform"
if (!R.T(v_3467))
{
#line 1574 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mload"), R.Get(th5381, KG.k__mid), ((V)""));
#line 1574 "platform"
return V.Undef;
}
#line 1575 "platform"
if (R.T(R.CallM(v_3467, KG.k_startsWith, ((V)"blob:"))))
{
V b_3468 = default;
#line 1575 "platform"
b_3468 = R.CallM(__blobUrls_25, KG.k_get, v_3467);
#line 1575 "platform"
if (!R.T(b_3468))
{
#line 1575 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5382) => {
return R.CallM(th5381, KG.k__fireErr);
})), ((V)0));
#line 1575 "platform"
return V.Undef;
}
#line 1575 "platform"
R.Call(__aflush_355, V.Undef);
#line 1575 "platform"
R.CallM(__H_1, KG.k_mediaBytes, R.Get(th5381, KG.k__mid), (R.SEq(R.Get(R.Get(R.Get(b_3468, KG.k__u), KG.k_buffer), KG.k_byteLength), R.Get(R.Get(b_3468, KG.k__u), KG.k_length)) ? R.Get(R.Get(b_3468, KG.k__u), KG.k_buffer) : R.Get(R.CallM(R.Get(b_3468, KG.k__u), KG.k_slice), KG.k_buffer)), (R.T(_t5383 = R.Get(b_3468, KG.k_type)) ? _t5383 : ((V)"")));
}
else
{
#line 1576 "platform"
if (R.T(R.CallM(v_3467, KG.k_startsWith, ((V)"data:"))))
{
V m_3469 = default;
V by_3470 = default;
#line 1576 "platform"
m_3469 = R.CallM(((V)R.Re("^data:([^;,]*)(;base64)?,(.*)$", "s")), KG.k_exec, v_3467);
#line 1576 "platform"
if (!R.T(m_3469))
{
#line 1576 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5384) => {
return R.CallM(th5381, KG.k__fireErr);
})), ((V)0));
#line 1576 "platform"
return V.Undef;
}
#line 1576 "platform"
by_3470 = (R.T(R.GetI(m_3469, ((V)2))) ? R.Call(__b64bytes_21, V.Undef, R.GetI(m_3469, ((V)3))) : R.CallM(R.New(TextEncoder_22), KG.k_encode, R.Call(GL.c_decodeURIComponent.Get(), V.Undef, R.GetI(m_3469, ((V)3)))));
#line 1576 "platform"
R.Call(__aflush_355, V.Undef);
#line 1576 "platform"
R.CallM(__H_1, KG.k_mediaBytes, R.Get(th5381, KG.k__mid), R.Get(R.CallM(by_3470, KG.k_slice), KG.k_buffer), R.GetI(m_3469, ((V)1)));
}
else
{
#line 1577 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mload"), R.Get(th5381, KG.k__mid), v_3467);
}
}
return V.Undef;
}));
R.Method(_cls5377, false, KG.k_load, R.Fn("load", 0, (V th5385) => {
#line 1578 "platform"
R.CallM(th5385, KG.k__load);
return V.Undef;
}));
R.Method(_cls5377, false, KG.k__fireErr, R.Fn("_fireErr", 0, (V th5386) => {
#line 1579 "platform"
R.Set(th5386, KG.k_error, ((V)JsObject.New().P(KG.k_code, ((V)4)).P(KG.k_message, ((V)"MEDIA_ERR_SRC_NOT_SUPPORTED"))));
#line 1579 "platform"
R.CallM(th5386, KG.k_dispatchEvent, R.New(Event_78, ((V)"error")));
return V.Undef;
}));
R.Getter(_cls5377, false, KG.k_currentTime, R.Fn("get currentTime", 0, (V th5387) => {
#line 1580 "platform"
return R.Get(th5387, KG.k__ct);
return V.Undef;
}));
R.Setter(_cls5377, false, KG.k_currentTime, R.Fn("set currentTime", 1, (V th5388, V v_3471) => {
#line 1580 "platform"
v_3471 = R.Pos(v_3471);
#line 1580 "platform"
if (!R.T(R.Call(GL.c_isFinite.Get(), V.Undef, v_3471)))
{
#line 1580 "platform"
return V.Undef;
}
#line 1580 "platform"
R.Set(th5388, KG.k__ct, R.CallM(GL.c_Math.Get(), KG.k_max, ((V)0), v_3471));
#line 1580 "platform"
R.Set(th5388, KG.k__ended, V.False);
#line 1580 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mseek"), R.Get(th5388, KG.k__mid), R.Get(th5388, KG.k__ct));
return V.Undef;
}));
R.Getter(_cls5377, false, KG.k_duration, R.Fn("get duration", 0, (V th5389) => {
#line 1581 "platform"
return R.Get(th5389, KG.k__dur);
return V.Undef;
}));
R.Getter(_cls5377, false, KG.k_paused, R.Fn("get paused", 0, (V th5390) => {
#line 1581 "platform"
return R.Get(th5390, KG.k__paused);
return V.Undef;
}));
R.Getter(_cls5377, false, KG.k_ended, R.Fn("get ended", 0, (V th5391) => {
#line 1581 "platform"
return R.Get(th5391, KG.k__ended);
return V.Undef;
}));
R.Getter(_cls5377, false, KG.k_volume, R.Fn("get volume", 0, (V th5392) => {
#line 1582 "platform"
return R.Get(th5392, KG.k__vol);
return V.Undef;
}));
R.Setter(_cls5377, false, KG.k_volume, R.Fn("set volume", 1, (V th5393, V v_3472) => {
#line 1582 "platform"
v_3472 = R.Pos(v_3472);
#line 1582 "platform"
if (!(R.Ge(v_3472, ((V)0)) && R.Le(v_3472, ((V)1))))
{
#line 1582 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"volume out of range"), ((V)"IndexSizeError")));
}
#line 1582 "platform"
R.Set(th5393, KG.k__vol, v_3472);
#line 1582 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mvol"), R.Get(th5393, KG.k__mid), (R.T(R.Get(th5393, KG.k__muted)) ? ((V)0) : v_3472));
return V.Undef;
}));
R.Getter(_cls5377, false, KG.k_muted, R.Fn("get muted", 0, (V th5394) => {
#line 1583 "platform"
return R.Get(th5394, KG.k__muted);
return V.Undef;
}));
R.Setter(_cls5377, false, KG.k_muted, R.Fn("set muted", 1, (V th5395, V v_3473) => {
#line 1583 "platform"
R.Set(th5395, KG.k__muted, V.Bool(!!R.T(v_3473)));
#line 1583 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mvol"), R.Get(th5395, KG.k__mid), (R.T(R.Get(th5395, KG.k__muted)) ? ((V)0) : R.Get(th5395, KG.k__vol)));
return V.Undef;
}));
R.Getter(_cls5377, false, KG.k_loop, R.Fn("get loop", 0, (V th5396) => {
#line 1584 "platform"
return R.Get(th5396, KG.k__loop);
return V.Undef;
}));
R.Setter(_cls5377, false, KG.k_loop, R.Fn("set loop", 1, (V th5397, V v_3474) => {
#line 1584 "platform"
R.Set(th5397, KG.k__loop, V.Bool(!!R.T(v_3474)));
#line 1584 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mloop"), R.Get(th5397, KG.k__mid), R.Get(th5397, KG.k__loop));
return V.Undef;
}));
R.Getter(_cls5377, false, KG.k_playbackRate, R.Fn("get playbackRate", 0, (V th5398) => {
#line 1585 "platform"
return R.Get(th5398, KG.k__rate);
return V.Undef;
}));
R.Setter(_cls5377, false, KG.k_playbackRate, R.Fn("set playbackRate", 1, (V th5399, V v_3475) => {
V _t5400 = default;
#line 1585 "platform"
R.Set(th5399, KG.k__rate, (R.T(_t5400 = R.Pos(v_3475)) ? _t5400 : ((V)1)));
return V.Undef;
}));
R.Method(_cls5377, false, KG.k_play, R.Fn("play", 0, (V th5401) => {
#line 1586 "platform"
if (!R.T(R.Get(th5401, KG.k__src)))
{
#line 1586 "platform"
return R.CallM(GL.c_Promise.Get(), KG.k_reject, R.New(DOMException_77, ((V)"no source"), ((V)"NotSupportedError")));
}
#line 1586 "platform"
if ((R.T(R.Get(th5401, KG.k__ended)) && !R.T(R.Get(th5401, KG.k__loop))))
{
#line 1586 "platform"
R.Set(th5401, KG.k__ct, ((V)0));
#line 1586 "platform"
R.Set(th5401, KG.k__ended, V.False);
#line 1586 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mseek"), R.Get(th5401, KG.k__mid), ((V)0));
}
#line 1586 "platform"
R.Set(th5401, KG.k__paused, V.False);
#line 1586 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mplay"), R.Get(th5401, KG.k__mid));
#line 1586 "platform"
R.CallM(__mediaLive_379, KG.k_add, th5401);
#line 1586 "platform"
return R.New(GL.c_Promise.Get(), ((V)R.Fn("", 2, (V _ath5402, V res_3476, V rej_3477) => {
#line 1586 "platform"
R.Set(th5401, KG.k__playP, ((V)JsObject.New().P(KG.k_res, res_3476).P(KG.k_rej, rej_3477)));
return V.Undef;
})));
return V.Undef;
}));
R.Method(_cls5377, false, KG.k_pause, R.Fn("pause", 0, (V th5403) => {
#line 1587 "platform"
if (R.T(R.Get(th5403, KG.k__paused)))
{
#line 1587 "platform"
return V.Undef;
}
#line 1587 "platform"
R.Set(th5403, KG.k__paused, V.True);
#line 1587 "platform"
R.Call(__acmd_356, V.Undef, ((V)"mpause"), R.Get(th5403, KG.k__mid));
#line 1587 "platform"
R.CallM(th5403, KG.k_dispatchEvent, R.New(Event_78, ((V)"pause")));
return V.Undef;
}));
R.Method(_cls5377, false, KG.k_canPlayType, R.Fn("canPlayType", 1, (V th5404, V t_3478) => {
#line 1588 "platform"
return (R.T(R.CallM(((V)R.Re("audio\\/(mpeg|mp3|ogg|wav)", "")), KG.k_test, t_3478)) ? ((V)"probably") : ((V)""));
return V.Undef;
}));
R.Getter(_cls5377, false, KG.k_buffered, R.Fn("get buffered", 0, (V th5405) => {
#line 1589 "platform"
return ((V)JsObject.New().P(KG.k_length, ((V)0)).P(KG.k_start, R.Fn("start", 0, (V _ath5406) => {
return ((V)0);
})).P(KG.k_end, R.Fn("end", 0, (V _ath5407) => {
return ((V)0);
})));
return V.Undef;
}));
HTMLMediaElement_377 = _cls5377;
}
#line 1591 "platform"
{
V _par5408 = HTMLMediaElement_377;
JsFunction _cls5408 = R.Class(R.Fn("HTMLAudioElement", 1, (V th5409, V[] args5409) => {
V src_3479 = default;
src_3479 = R.Arg(args5409, 0);
#line 1591 "platform"
R.SuperCall(_par5408, th5409, ((V)"audio"));
#line 1591 "platform"
if (!(src_3479).IsUndef)
{
#line 1591 "platform"
R.Set(th5409, KG.k_src, src_3479);
}
return V.Undef;
}), _par5408);
HTMLAudioElement_378 = _cls5408;
}
#line 1592 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_HTMLMediaElement, HTMLMediaElement_377);
#line 1592 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_HTMLAudioElement, HTMLAudioElement_378);
#line 1593 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_Audio, ((V)R.AsFn(_t5411 = R.Ctor(R.Fn("Audio", 1, (V th5410, V src_3481) => {
#line 1593 "platform"
return R.New(HTMLAudioElement_378, src_3481);
return V.Undef;
})))));
#line 1593 "platform"
R.Set(R.Get(GL.c_globalThis.Get(), KG.k_Audio), KG.k_prototype, R.Get(HTMLAudioElement_378, KG.k_prototype));
#line 1594 "platform"
__mediaLive_379 = R.New(GL.c_Set.Get());
#line 1596 "platform"
#line 1607 "platform"
#line 1608 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_WWLan, ((V)JsObject.New().P(KG.k_startHost, R.Fn("startHost", 2, (V _ath5412, V n_3495, V m_3496) => {
return R.CallM(__H_1, KG.k_lanStartHost, R.Call(GL.c_String.Get(), V.Undef, n_3495), R.BitOr(m_3496, ((V)0)));
})).P(KG.k_stopHost, R.Fn("stopHost", 0, (V _ath5413) => {
return R.CallM(__H_1, KG.k_lanStopHost);
})).P(KG.k_updateBeacon, R.Fn("updateBeacon", 1, (V _ath5414, V j_3497) => {
return R.CallM(__H_1, KG.k_lanUpdateBeacon, R.Call(GL.c_String.Get(), V.Undef, j_3497));
})).P(KG.k_localIp, R.Fn("localIp", 0, (V _ath5415) => {
return R.CallM(__H_1, KG.k_lanLocalIp);
})).P(KG.k_startDiscovery, R.Fn("startDiscovery", 0, (V _ath5416) => {
return R.CallM(__H_1, KG.k_lanStartDiscovery);
})).P(KG.k_stopDiscovery, R.Fn("stopDiscovery", 0, (V _ath5417) => {
return R.CallM(__H_1, KG.k_lanStopDiscovery);
})).P(KG.k_discovered, R.Fn("discovered", 0, (V _ath5418) => {
return R.CallM(__H_1, KG.k_lanDiscovered);
})).P(KG.k_startPresence, R.Fn("startPresence", 1, (V _ath5419, V j_3498) => {
return R.CallM(__H_1, KG.k_lanStartPresence, R.Call(GL.c_String.Get(), V.Undef, j_3498));
})).P(KG.k_stopPresence, R.Fn("stopPresence", 0, (V _ath5420) => {
return R.CallM(__H_1, KG.k_lanStopPresence);
})).P(KG.k_presence, R.Fn("presence", 0, (V _ath5421) => {
return R.CallM(__H_1, KG.k_lanPresence);
})).P(KG.k_sendUdp, R.Fn("sendUdp", 2, (V _ath5422, V ip_3499, V j_3500) => {
return R.CallM(__H_1, KG.k_lanSendUdp, R.Call(GL.c_String.Get(), V.Undef, ip_3499), R.Call(GL.c_String.Get(), V.Undef, j_3500));
})).P(KG.k_inbox, R.Fn("inbox", 0, (V _ath5423) => {
return R.CallM(__H_1, KG.k_lanInbox);
}))));
#line 1611 "platform"
__ws_381 = R.New(GL.c_Map.Get());
#line 1612 "platform"
{
V _par5424 = EventTarget_93;
JsFunction _cls5424 = R.Class(R.Fn("WebSocket", 2, (V th5425, V[] args5425) => {
V url_3501 = default;
V proto_3502 = default;
url_3501 = R.Arg(args5425, 0);
proto_3502 = R.Arg(args5425, 1);
#line 1612 "platform"
R.SuperCall(_par5424, th5425);
#line 1612 "platform"
url_3501 = R.Call(GL.c_String.Get(), V.Undef, url_3501);
#line 1612 "platform"
if (!R.T(R.CallM(((V)R.Re("^wss?:\\/\\/", "")), KG.k_test, url_3501)))
{
#line 1612 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"bad url"), ((V)"SyntaxError")));
}
#line 1612 "platform"
R.Set(th5425, KG.k_url, url_3501);
#line 1612 "platform"
R.Set(th5425, KG.k_protocol, ((V)""));
#line 1612 "platform"
R.Set(th5425, KG.k_extensions, ((V)""));
#line 1612 "platform"
R.Set(th5425, KG.k_binaryType, ((V)"blob"));
#line 1612 "platform"
R.Set(th5425, KG.k_bufferedAmount, ((V)0));
#line 1612 "platform"
R.Set(th5425, KG.k_readyState, ((V)0));
#line 1612 "platform"
R.Set(th5425, KG.k_onopen, R.Set(th5425, KG.k_onmessage, R.Set(th5425, KG.k_onerror, R.Set(th5425, KG.k_onclose, V.Null))));
#line 1612 "platform"
R.Set(th5425, KG.k__id, R.CallM(__H_1, KG.k_wsOpen, url_3501));
#line 1612 "platform"
R.CallM(__ws_381, KG.k_set, R.Get(th5425, KG.k__id), th5425);
return V.Undef;
}), _par5424);
R.Method(_cls5424, false, KG.k_send, R.Fn("send", 1, (V th5426, V d_3503) => {
#line 1613 "platform"
if (R.SEq(R.Get(th5426, KG.k_readyState), ((V)0)))
{
#line 1613 "platform"
throw new JsThrow(R.New(DOMException_77, ((V)"not open"), ((V)"InvalidStateError")));
}
#line 1613 "platform"
if (R.SNe(R.Get(th5426, KG.k_readyState), ((V)1)))
{
#line 1613 "platform"
return V.Undef;
}
#line 1613 "platform"
R.CallM(__H_1, KG.k_wsSend, R.Get(th5426, KG.k__id), R.Call(GL.c_String.Get(), V.Undef, d_3503));
return V.Undef;
}));
R.Method(_cls5424, false, KG.k_close, R.Fn("close", 0, (V th5427) => {
#line 1614 "platform"
if (R.Ge(R.Get(th5427, KG.k_readyState), ((V)2)))
{
#line 1614 "platform"
return V.Undef;
}
#line 1614 "platform"
R.Set(th5427, KG.k_readyState, ((V)2));
#line 1614 "platform"
R.CallM(__H_1, KG.k_wsClose, R.Get(th5427, KG.k__id));
return V.Undef;
}));
R.Method(_cls5424, false, KG.k__ev, R.Fn("_ev", 1, (V th5428, V e_3504) => {
V _t5429 = default;
V k_3505 = default;
#line 1615 "platform"
k_3505 = R.GetI(e_3504, ((V)0));
#line 1615 "platform"
if (R.SEq(k_3505, ((V)"o")))
{
#line 1615 "platform"
R.Set(th5428, KG.k_readyState, ((V)1));
#line 1615 "platform"
R.CallM(th5428, KG.k__emit, ((V)"open"), R.New(Event_78, ((V)"open")));
}
else
{
#line 1615 "platform"
if (R.SEq(k_3505, ((V)"m")))
{
V ev_3506 = default;
#line 1615 "platform"
if (R.SNe(R.Get(th5428, KG.k_readyState), ((V)1)))
{
#line 1615 "platform"
return V.Undef;
}
#line 1615 "platform"
ev_3506 = R.New(Event_78, ((V)"message"));
#line 1615 "platform"
R.Set(ev_3506, KG.k_data, R.CallM(e_3504, KG.k_slice, ((V)1)));
#line 1615 "platform"
R.Set(ev_3506, KG.k_origin, ((V)""));
#line 1615 "platform"
R.CallM(th5428, KG.k__emit, ((V)"message"), ev_3506);
}
else
{
#line 1615 "platform"
if (R.SEq(k_3505, ((V)"e")))
{
#line 1615 "platform"
R.CallM(th5428, KG.k__emit, ((V)"error"), R.New(Event_78, ((V)"error")));
}
else
{
#line 1615 "platform"
if (R.SEq(k_3505, ((V)"c")))
{
V b_3507 = default;
V code_3508 = default;
#line 1615 "platform"
b_3507 = R.CallM(e_3504, KG.k_indexOf, ((V)"|"));
#line 1615 "platform"
code_3508 = (R.T(_t5429 = R.Pos(R.CallM(e_3504, KG.k_slice, ((V)1), b_3507))) ? _t5429 : ((V)1005));
#line 1615 "platform"
R.Set(th5428, KG.k_readyState, ((V)3));
#line 1615 "platform"
R.CallM(__ws_381, KG.k_delete, R.Get(th5428, KG.k__id));
#line 1615 "platform"
R.CallM(th5428, KG.k__emit, ((V)"close"), R.New(CloseEvent_92, ((V)"close"), ((V)JsObject.New().P(KG.k_code, code_3508).P(KG.k_reason, R.CallM(e_3504, KG.k_slice, R.Add(b_3507, ((V)1)))).P(KG.k_wasClean, V.Bool(R.SNe(code_3508, ((V)1006)))))));
}
}
}
}
return V.Undef;
}));
R.Method(_cls5424, false, KG.k__emit, R.Fn("_emit", 2, (V th5430, V t_3509, V ev_3510) => {
#line 1616 "platform"
try
{
V h_3511 = default;
#line 1616 "platform"
R.CallM(th5430, KG.k_dispatchEvent, ev_3510);
#line 1616 "platform"
h_3511 = R.GetI(th5430, R.Add(((V)"on"), t_3509));
#line 1616 "platform"
if (R.SEq(((V)R.TypeOf(h_3511)), ((V)"function")))
{
#line 1616 "platform"
R.CallM(h_3511, KG.k_call, th5430, ev_3510);
}
}
catch (Exception _ex5431)
{
V x_3512 = R.Caught(_ex5431);
#line 1616 "platform"
R.Call(__reportError_95, V.Undef, x_3512);
}
return V.Undef;
}));
WebSocket_382 = _cls5424;
}
#line 1617 "platform"
R.Set(WebSocket_382, KG.k_CONNECTING, ((V)0));
#line 1617 "platform"
R.Set(WebSocket_382, KG.k_OPEN, ((V)1));
#line 1617 "platform"
R.Set(WebSocket_382, KG.k_CLOSING, ((V)2));
#line 1617 "platform"
R.Set(WebSocket_382, KG.k_CLOSED, ((V)3));
#line 1618 "platform"
#line 1622 "platform"
#line 1623 "platform"
document_384 = R.New(Document_139);
#line 1625 "platform"
{
foreach (V _it5432 in R.Iter(((V)R.Arr(((V)"addEventListener"), ((V)"removeEventListener"), ((V)"dispatchEvent"), ((V)"_fire"), ((V)"_fire2")))))
{
V k_3518 = default;
k_3518 = _it5432;
{
#line 1625 "platform"
R.SetI(GL.c_globalThis.Get(), k_3518, R.CallM(R.GetI(R.Get(EventTarget_93, KG.k_prototype), k_3518), KG.k_bind, GL.c_globalThis.Get()));
}
}
}
#line 1626 "platform"
R.Set(GL.c_globalThis.Get(), KG.k_Window, ((V)R.AsFn(_t5434 = R.Ctor(R.Fn("Window", 0, (V th5433) => {
return V.Undef;
})))));
#line 1628 "platform"
R.Set(R.Get(HTMLScriptElement_119, KG.k_prototype), KG.k__inserted, ((V)R.Ctor(R.Fn("", 0, (V th5435) => {
V src_3520 = default;
#line 1628 "platform"
if ((R.T(R.Get(th5435, KG.k__ran)) || !R.T(R.Get(th5435, KG.k_isConnected))))
{
#line 1628 "platform"
return V.Undef;
}
#line 1628 "platform"
src_3520 = R.CallM(th5435, KG.k_getAttribute, ((V)"src"));
#line 1628 "platform"
if (!R.T(src_3520))
{
#line 1628 "platform"
return V.Undef;
}
#line 1628 "platform"
R.Set(th5435, KG.k__ran, V.True);
#line 1629 "platform"
R.Call(GL.c_setTimeout.Get(), V.Undef, ((V)R.Fn("", 0, (V _ath5436) => {
V code_3521 = default;
#line 1629 "platform"
code_3521 = V.Null;
#line 1629 "platform"
try
{
#line 1629 "platform"
code_3521 = R.CallM(__H_1, KG.k_readFile, src_3520);
}
catch (Exception _ex5437)
{
V e_3522 = R.Caught(_ex5437);
#line 1629 "platform"
code_3521 = V.Null;
}
#line 1629 "platform"
if ((code_3521).IsNullish)
{
#line 1629 "platform"
R.CallM(th5435, KG.k_dispatchEvent, R.New(Event_78, ((V)"error")));
#line 1629 "platform"
return V.Undef;
}
#line 1629 "platform"
try
{
#line 1629 "platform"
R.Call(R.Seq(((V)0), GL.c_eval.Get()), V.Undef, R.Add(R.Add(code_3521, ((V)"\n//# sourceURL=")), src_3520));
}
catch (Exception _ex5438)
{
V e_3523 = R.Caught(_ex5438);
#line 1629 "platform"
R.Call(__reportError_95, V.Undef, e_3523);
#line 1629 "platform"
R.CallM(th5435, KG.k_dispatchEvent, R.New(Event_78, ((V)"error")));
#line 1629 "platform"
return V.Undef;
}
#line 1629 "platform"
R.CallM(th5435, KG.k_dispatchEvent, R.New(Event_78, ((V)"load")));
return V.Undef;
})), ((V)0));
return V.Undef;
}))));
#line 1630 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, R.Get(HTMLScriptElement_119, KG.k_prototype), ((V)"src"), ((V)JsObject.New().P(KG.k_get, R.Ctor(R.Fn("get", 0, (V th5439) => {
V _t5440 = default;
#line 1630 "platform"
return (R.T(_t5440 = R.CallM(th5439, KG.k_getAttribute, ((V)"src"))) ? _t5440 : ((V)""));
return V.Undef;
}))).P(KG.k_set, R.Ctor(R.Fn("set", 1, (V th5441, V v_3524) => {
#line 1630 "platform"
R.CallM(th5441, KG.k_setAttribute, ((V)"src"), v_3524);
#line 1630 "platform"
R.CallM(th5441, KG.k__inserted);
return V.Undef;
}))).P(KG.k_configurable, V.True)));
#line 1631 "platform"
__booted_385 = V.False;
__frameNo_386 = ((V)0);
#line 1632 "platform"
#line 1647 "platform"
#line 1653 "platform"
__frameInfo_389 = ((V)"");
#line 1654 "platform"
__prof_390 = ((V)JsObject.New().P(KG.k_timers, ((V)0)).P(KG.k_raf, ((V)0)).P(KG.k_ui, ((V)0)).P(KG.k_flush, ((V)0)).P(KG.k_n, ((V)0)));
#line 1655 "platform"
#line 1672 "platform"
#line 1674 "platform"
R.Call(((V)R.Ctor(R.Fn("", 0, (V th5442) => {
V ex_3553 = default;
#line 1674 "platform"
ex_3553 = ((V)JsObject.New().P(KG.k_AnalyserNode, AnalyserNode_367).P(KG.k_AudioBuffer, AudioBuffer_368).P(KG.k_AudioBufferSourceNode, AudioBufferSourceNode_369).P(KG.k_AudioContext, AudioContext_374).P(KG.k_AudioNode, AudioNode_358).P(KG.k_AudioParam, AudioParam_357).P(KG.k_BaseAudioContext, BaseAudioContext_372).P(KG.k_BiquadFilterNode, BiquadFilterNode_361).P(KG.k_Blob, Blob_24).P(KG.k_CSSStyleDeclaration, CSSStyleDeclaration_106).P(KG.k_CanvasGradient, CanvasGradient_59).P(KG.k_CanvasPattern, CanvasPattern_61).P(KG.k_CanvasRenderingContext2D, CanvasRenderingContext2D_69).P(KG.k_CharacterData, CharacterData_99).P(KG.k_CloseEvent, CloseEvent_92).P(KG.k_Comment, Comment_101).P(KG.k_ConvolverNode, ConvolverNode_366).P(KG.k_CustomEvent, CustomEvent_89).P(KG.k_DOMException, DOMException_77).P(KG.k_DOMMatrix, DOMMatrix_70).P(KG.k_DOMRect, DOMRect_110).P(KG.k_DOMTokenList, DOMTokenList_103).P(KG.k_DelayNode, DelayNode_364).P(KG.k_Document, Document_139).P(KG.k_DocumentFragment, DocumentFragment_102).P(KG.k_DynamicsCompressorNode, DynamicsCompressorNode_362).P(KG.k_Element, Element_109).P(KG.k_ErrorEvent, ErrorEvent_90).P(KG.k_Event, Event_78).P(KG.k_EventTarget, EventTarget_93).P(KG.k_FocusEvent, FocusEvent_87).P(KG.k_GainNode, GainNode_359).P(KG.k_HTMLAudioElement, HTMLAudioElement_378).P(KG.k_HTMLButtonElement, HTMLButtonElement_114).P(KG.k_HTMLCanvasElement, HTMLCanvasElement_112).P(KG.k_HTMLElement, HTMLElement_111).P(KG.k_HTMLImageElement, HTMLImageElement_120).P(KG.k_HTMLInputElement, HTMLInputElement_113).P(KG.k_HTMLMediaElement, HTMLMediaElement_377).P(KG.k_HTMLOptionElement, HTMLOptionElement_115).P(KG.k_HTMLScriptElement, HTMLScriptElement_119).P(KG.k_HTMLSelectElement, HTMLSelectElement_116).P(KG.k_HTMLStyleElement, HTMLStyleElement_118).P(KG.k_HTMLTextAreaElement, HTMLTextAreaElement_117).P(KG.k_ImageData, ImageData_65).P(KG.k_InputEvent, InputEvent_88).P(KG.k_KeyboardEvent, KeyboardEvent_83).P(KG.k_MediaElementAudioSourceNode, MediaElementAudioSourceNode_370).P(KG.k_MessageEvent, MessageEvent_91).P(KG.k_MouseEvent, MouseEvent_80).P(KG.k_Node, Node_97).P(KG.k_OscillatorNode, OscillatorNode_360).P(KG.k_Path2D, Path2D_66).P(KG.k_PointerEvent, PointerEvent_81).P(KG.k_SVGElement, SVGElement_121).P(KG.k_StereoPannerNode, StereoPannerNode_363).P(KG.k_Storage, Storage_29).P(KG.k_Text, Text_100).P(KG.k_TextDecoder, TextDecoder_23).P(KG.k_TextEncoder, TextEncoder_22).P(KG.k_TextMetrics, TextMetrics_62).P(KG.k_Touch, Touch_84).P(KG.k_TouchEvent, TouchEvent_86).P(KG.k_TouchList, TouchList_85).P(KG.k_UIEvent, UIEvent_79).P(KG.k_URLSearchParams, URLSearchParams_28).P(KG.k_WaveShaperNode, WaveShaperNode_365).P(KG.k_WebSocket, WebSocket_382).P(KG.k_WheelEvent, WheelEvent_82).P(KG.k_getComputedStyle, getComputedStyle_187).P(KG.k_document, document_384).P(KG.k_Image, HTMLImageElement_120).P(KG.k_HTMLDivElement, HTMLElement_111).P(KG.k_HTMLSpanElement, HTMLElement_111).P(KG.k_HTMLDocument, Document_139).P(KG.k_SVGSVGElement, SVGElement_121).P(KG.k___wwi, R.Ctor(R.Fn("__wwi", 1, (V th5443, V n_3554) => {
#line 1676 "platform"
return R.Call(GL.c_eval.Get(), V.Undef, n_3554);
return V.Undef;
}))).P(KG.k___prof, __prof_390).P(KG.k___boot, __boot_387).P(KG.k___bootDone, __bootDone_388).P(KG.k___frame, __frame_391).P(KG.k___input, __input_349).P(KG.k___back, __back_352).P(KG.k___evalJSON, __evalJSON_392).P(KG.k___resize, __resize_350).P(KG.k___setVisible, __setVisible_351));
#line 1677 "platform"
{
foreach (V _it5444 in R.ForIn(ex_3553))
{
V k_3555 = default;
k_3555 = _it5444;
{
#line 1677 "platform"
R.CallM(GL.c_Object.Get(), KG.k_defineProperty, GL.c_globalThis.Get(), k_3555, ((V)JsObject.New().P(KG.k_value, R.GetI(ex_3553, k_3555)).P(KG.k_writable, V.True).P(KG.k_configurable, V.True).P(KG.k_enumerable, V.False)));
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
