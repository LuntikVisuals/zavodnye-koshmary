// AUTO-TRANSLATED from the v4.0.1 JS by tools/tx/tx.js (spec all.json). Do not hand-edit: fix via the spec "rep" list or the transpiler.
#pragma warning disable CS0162,CS0219,CS0168,CS0649,CS0414
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WW.JS;
using static WW.M;
using static WW.TX;
using static WW.DB;
namespace WW
{
    public partial class AI
    {
        public string role;
        public O_blockDoor blockDoor;
    }
    public partial class Chan
    {
        public float x;
        public float y;
        public float c;
        public string soup;
    }
    public partial class Decoy
    {
        public Ent tgt;
        public float life;
        public float face;
        public object path;
        public float pi;
        public float rp;
        public float r;
    }
    public partial class Fx
    {
        public string text;
    }
    public partial class Game
    {
        public List<O_webs_e> webs;
        public List<O_puddles_e> puddles;
        public List<O_mud_e> mud;
        public List<O_houses_e> houses;
        public List<O_tents_e> tents;
        public float portals;
        public List<O_proj_e> proj;
        public List<O_alerts_e> alerts;
        public O_whisper whisper;
        public O_counting counting;
        public float hazT;
        public float pumpkins;
        public float pk;
        public float pkBots;
        public float pkSpawnT;
        public string @new;
        public string rew;
        public string fix;
    }
    public partial class Hide
    {
        public bool bed;
    }
    public partial class Item
    {
        public string id;
    }
    public partial class Killer
    {
        public string kind;
        public Ch ch;
        public bool bot;
        public float x;
        public float y;
        public float powCd2;
        public float powCd3;
        public float half;
        public Ent partner;
        public bool gone;
        public float mergeT;
        public float count;
        public float mudT;
        public object portalLock;
        public float r;
        public float face;
        public bool moving;
        public float atkCd;
        public float swing;
        public float lunge;
        public float lungeCd;
        public float bashCd;
        public float wipe;
        public float stun;
        public float powCd;
        public Ent carry;
        public float charge;
        public float channel;
        public float channelMax;
        public O_channelTo channelTo;
        public float unseen;
        public Search search;
        public float stepT;
        public float servoT;
        public float wantX;
        public float wantY;
        public object ctx;
        public AI ai;
    }
    public partial class O_1
    {
        public string sk;
        public float c;
    }
    public partial class O_10
    {
        public string sk;
        public float c;
    }
    public partial class O_15
    {
        public string bd;
        public float c;
        public float p;
    }
    public partial class O_20
    {
        public float c;
        public string fr;
    }
    public partial class O_25
    {
        public string sk;
        public float p;
    }
    public partial class O_3
    {
        public string fr;
    }
    public partial class O_30
    {
        public string ti;
        public string bd;
        public float c;
    }
    public partial class O_33
    {
        public string bd;
    }
    public partial class O_35
    {
        public float c;
        public string sk;
        public float p;
    }
    public partial class O_40
    {
        public string sk;
        public float c;
        public string ti;
    }
    public partial class O_42
    {
        public string ti;
    }
    public partial class O_45
    {
        public float c;
        public float p;
    }
    public partial class O_48
    {
        public string sk;
    }
    public partial class O_5
    {
        public string fr;
        public float p;
    }
    public partial class O_50
    {
        public string sk;
        public string fr;
        public float c;
    }
    public partial class O_8
    {
        public float c;
    }
    public partial class O_ACHMAP
    {
    }
    public partial class O_ACH_e
    {
        public string id;
        public string name;
        public string desc;
        public float goal;
        public string v;
        public List<O_rw_e> rw;
    }
    public partial class O_ANIME_CHARS
    {
        public float musashi;
    }
    public partial class O_ANIM_TALL
    {
        public float huntsman;
        public float springtrap;
    }
    public partial class O_AN_STRUCT_e
    {
        public float x;
        public float y;
        public float w;
        public float h;
        public string kind;
    }
    public partial class O_AU
    {
        public object ctx;
        public Delegate init;
        public Delegate applyVol;
        public Delegate now;
        public Delegate tone;
        public Delegate noise;
        public Delegate startDrone;
        public Delegate setDrone;
        public float step;
        public float servo;
        public Delegate heart;
        public Delegate stinger;
        public Delegate scream;
        public Delegate spark;
        public Delegate zap;
        public Delegate click;
        public Delegate chime;
        public Delegate siren;
        public List<string> hit;
        public Delegate whoosh;
        public Delegate door;
        public Delegate bang;
        public Delegate locker;
        public Delegate blip;
        public float pop;
        public Delegate lullaby;
        public float flash;
        public Delegate heal;
        public Delegate trap;
        public Delegate powerOff;
        public Delegate tick;
        public Delegate ventScrape;
        public Delegate laugh;
        public Delegate musicBoxNote;
    }
    public partial class O_AZ
    {
        public float KEY_R;
        public float LOCK_T;
        public float PASS_T;
        public float ARM_R;
        public float ARM_STUN;
        public float ARM_CD;
        public float KEY_CD;
    }
    public partial class O_BADGES
    {
    }
    public partial class O_BLINK_IDS
    {
        public float marina;
        public float artem;
        public float rosa;
        public float cassidy;
        public float priest;
        public float lida;
        public float ksenia;
        public float pavel;
    }
    public partial class O_BN3
    {
        public O_bn_s3_park bn_s3_park;
        public O_bn_s3_fire bn_s3_fire;
        public O_bn_s3_echo bn_s3_echo;
    }
    public partial class O_BN39
    {
        public O_bn_olymp bn_olymp;
    }
    public partial class O_BN3_e
    {
        public string name;
        public string col;
    }
    public partial class O_BN40
    {
        public O_bn4_pool bn4_pool;
        public O_bn4_slides bn4_slides;
        public O_bn4_drowned bn4_drowned;
        public O_bn4_coral bn4_coral;
        public O_bn4_lantern bn4_lantern;
        public O_bn4_garden bn4_garden;
    }
    public partial class O_BN40_e
    {
        public string name;
        public string col;
        public string how;
        public float pearl;
    }
    public partial class O_BOT_TIERS_e
    {
        public string name;
        public float kSpd;
        public float kVis;
        public float kReact;
        public float kSearch;
        public float sRep;
        public float sSmart;
        public float time;
        public float ghost;
        public float coin;
        public float aim;
        public float mist;
        public float legacy;
    }
    public partial class O_BTN_NAME
    {
    }
    public partial class O_BTN_ROLE
    {
        public string s;
        public string k;
    }
    public partial class O_BTN_ROLE_e
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_BUNDLES_e
    {
        public string id;
        public string name;
        public List<O_items_e> items;
        public float price;
        public string desc;
    }
    public partial class O_C
    {
        public string W;
        public string L;
        public string V;
        public string B;
    }
    public partial class O_CHAN_LBL
    {
        public List<string> imed;
        public List<string> itool;
        public List<string> isoup;
        public List<string> ipull;
        public List<string> cook;
    }
    public partial class O_CHLOG_e
    {
        public string v;
        public string title;
        public string date;
        public string src;
        public List<string> notes;
        public List<O_items_e> items;
    }
    public partial class O_CROPS
    {
        public float berry;
        public float pump;
        public float sun;
    }
    public partial class O_CROPS_e
    {
        public string name;
        public float grow;
        public string col;
        public float seeds;
    }
    public partial class O_D
    {
    }
    public partial class O_DECOR
    {
        public O_bench bench;
        public O_lamp lamp;
        public O_flowers flowers;
        public O_kiosk kiosk;
        public O_statue statue;
        public O_fountain fountain;
        public Delegate carousel;
        public O_wheel wheel;
    }
    public partial class O_DECOR_e
    {
        public string name;
        public float pts;
        public float c;
        public float sd;
    }
    public partial class O_DEF_SAVE
    {
        public float ver;
        public List<string> notes;
        public float coins;
        public float pumpkins;
        public O_unl unl;
        public O_sel sel;
        public Stats stats;
        public O_set set;
        public List<object> roles;
        public O_prof prof;
        public O_own own;
        public string skin;
        public O_ach ach;
        public O_mast mast;
        public float pass;
        public O_passHist passHist;
        public O_quests quests;
        public O_rank rank;
        public O_shop shop;
        public string lastMap;
    }
    public partial class O_DIFF_e
    {
        public string name;
        public float kSpd;
        public float kVis;
        public float kReact;
        public float kSearch;
        public float sRep;
        public float sSmart;
        public float time;
        public float ghost;
        public float coin;
    }
    public partial class O_DOORS
    {
    }
    public partial class O_DZ
    {
        public float DIVE_T;
        public float DIVE_R;
        public float PUD_R;
        public float PUD_MAX;
        public float PUD_CD;
        public float WH_T;
        public float WH_R;
        public float WH_PULL;
        public float WET_T;
        public float PRINT_T;
        public float PRINT_DT;
    }
    public partial class O_E1
    {
        public float RAMP;
        public float MAX;
        public float BLEED;
    }
    public partial class O_E1B
    {
        public float R;
    }
    public partial class O_E1BOT
    {
        public float bite;
        public float biteD;
        public float biteC;
        public float leap;
        public float spr;
    }
    public partial class O_E1L
    {
        public float CD;
        public float CROUCH;
        public float SPD;
        public float RANGE;
        public float FREE;
        public float REC;
    }
    public partial class O_E1S
    {
        public float DUR;
        public float CD;
        public float STEP;
        public float LIFE;
        public float FEAR_R;
    }
    public partial class O_EC
    {
        public float TH_SPD;
        public float TH_RANGE;
        public float PUP_T;
        public float PULL;
        public float GH_T;
        public float GH_SPD;
        public float GH_SCARE;
        public float ZONE_R;
        public float ZONE_T;
        public float SLEEP_AT;
        public float SLEEP_T;
        public float START_REV;
    }
    public partial class O_EN
    {
        public float CAST;
        public float MIMIC_T;
        public float WORM_SPD;
        public float WORM_LIFE;
        public float WORM_N;
        public float SPIN_T;
        public float WORM_SLOW;
        public float WORM_BURN;
        public float HATCH_R;
        public float SAW_R;
    }
    public partial class O_EV_SHOP_e
    {
        public Ch ch;
        public float pump;
        public string label;
        public string sk;
        public string fr;
        public string bd;
        public float c;
        public float rep;
    }
    public partial class O_EXTRA
    {
        public float WATER;
        public float SHIP;
        public float RAMEN;
        public float STOOL;
        public float SAKURA;
        public float LANTERN;
        public float POST;
        public float HAY;
        public float FENCE;
        public float FIRE;
        public float RUBBLE;
        public float BANNER;
        public float SWORDS;
        public float BARREL;
        public float BED;
        public float SHELF;
        public float FIREPL;
        public float SOFA;
        public float PIANO;
        public float BATH;
        public float DOLLS;
        public float COVER;
        public float BENCH;
        public float LOCKD;
        public float STOVE;
        public float CLOCK;
    }
    public partial class O_FEM
    {
        public float marina;
        public float lida;
        public float ksenia;
        public float rosa;
        public float cassidy;
        public float dolly;
        public float grimy;
    }
    public partial class O_FR
    {
        public O_out @out;
        public O_online online;
        public List<O_q_e> q;
        public float last;
    }
    public partial class O_FRAMES_e
    {
        public string id;
        public string name;
        public string src;
        public string desc;
        public float price;
        public float pump;
    }
    public partial class O_FRMAP
    {
    }
    public partial class O_GATEMAP
    {
    }
    public partial class O_GATE_DEF_e
    {
        public List<List<float>> tiles;
        public float side;
        public string name;
    }
    public partial class O_HMAP
    {
    }
    public partial class O_HUNTERS_e
    {
        public string id;
        public string name;
        public string nick;
        public string sur;
        public string title;
        public float price;
        public string col;
        public string col2;
        public string hair;
        public string skin;
        public float spd;
        public float sta;
        public float rep;
        public float stealth;
        public float light;
        public string item;
        public O_abil abil;
        public string pas;
        public string desc;
        public List<float> st;
    }
    public partial class O_ID_MIGRATE
    {
        public string mila;
        public string timur;
        public string vera;
        public string gosha;
        public string sonya;
        public string pasha;
        public string hippo;
        public string moose;
        public string frog;
        public string ticktock;
        public string croc;
    }
    public partial class O_IN
    {
        public float mx;
        public float my;
        public O_btn btn;
        public O_pressed pressed;
        public O_keys keys;
        public bool joy;
    }
    public partial class O_ING
    {
        public O_mush mush;
        public O_pot pot;
        public O_meat meat;
        public O_cab cab;
        public O_gar gar;
        public O_beet beet;
    }
    public partial class O_ING_e
    {
        public float n;
        public float r;
        public string col;
    }
    public partial class O_INTRO
    {
        public List<string> chorist;
        public float huntsman;
        public List<string> announcer;
        public List<string> midnight;
        public List<string> moloch;
        public float springtrap;
        public List<string> freddy;
        public float hippo86;
        public float catdog;
        public float spinner;
        public float grimy;
        public float dolly;
        public float ryuk;
        public float michael;
        public List<string> ennard;
        public List<string> mikami;
        public List<string> krik;
        public List<string> suzuya;
        public List<string> e001;
        public List<string> jasonk;
    }
    public partial class O_IT362
    {
        public float MED_T;
        public float TOOL_T;
        public float N;
        public float N_DUO;
        public string W;
    }
    public partial class O_ITEMS
    {
        public float torch;
        public float tool;
        public float med;
        public float decoy;
    }
    public partial class O_ITEMS_e
    {
        public string name;
        public float uses;
        public string desc;
        public string col;
    }
    public partial class O_JASON_K
    {
        public string id;
        public string name;
        public string title;
        public float price;
        public string col;
        public string col2;
        public string eye;
        public float spd;
        public float vis;
        public bool fanJ;
        public O_pow pow;
        public string desc;
        public List<float> st;
    }
    public partial class O_JM
    {
        public float x;
        public float y;
        public float R;
        public bool ok;
        public float lay;
        public Dictionary<string,object> cache;
        public string cKey;
        public object slits;
        public float mouthY;
        public float px;
        public float py;
        public float pT;
        public List<O_eyes_e> eyes;
        public float glow;
        public float blinkT;
        public float nextBlink;
        public float lockA;
        public float lockV;
        public float shake;
        public float nextTwitch;
        public float lastGiggle;
        public float menuT;
        public string cap;
        public float capT;
        public float capN;
        public float flare;
        public float tapCd;
        public float giftAt;
    }
    public partial class O_JS_
    {
        public float BOX_MAX;
        public float BOX_R;
        public float BOX_STUN;
        public float BOX_REARM;
        public float BOX_GAP;
        public float TP_CD;
        public float BALL_SPD;
        public float BALL_RANGE;
        public float BALL_FAN;
        public float SLOW;
        public float SLOW_T;
        public float STREAK_T;
        public float DECOY_T;
        public float GRUDGE;
        public float GRUDGE_MAX;
        public float HALL_MIN;
        public float HALL_MAX;
        public float FAKE_AT;
        public float FAKE_N;
        public float NEED_CUT;
    }
    public partial class O_JZ
    {
        public float LAKE_T;
        public float LAKE_R;
        public float PULL_R;
        public float PULL_STUN;
        public float LAKE_CD;
        public float M_CD;
        public float M_SPD;
        public float M_RANGE;
        public float M_SLOW;
        public float M_F;
        public float M_BLOCK;
        public float PICK_R;
    }
    public partial class O_KEYMAP
    {
        public string s;
        public string k;
    }
    public partial class O_KEYMAP_e
    {
        public string ShiftLeft;
        public string ShiftRight;
        public string KeyE;
        public string KeyQ;
        public string KeyR;
        public string KeyT;
        public string Space;
        public string KeyF;
        public string Enter;
        public string KeyJ;
    }
    public partial class O_KILLERS_e
    {
        public string id;
        public string name;
        public string title;
        public float price;
        public string col;
        public string col2;
        public string eye;
        public float spd;
        public float vis;
        public O_pow pow;
        public string desc;
        public List<float> st;
        public bool fnaf;
    }
    public partial class O_KMAP
    {
    }
    public partial class O_KR
    {
        public float CALL_T;
        public float ST_T;
        public float SCARE_R;
        public float SCARE_T;
        public float POSE;
        public float POSE_MAX;
    }
    public partial class O_L
    {
        public float x;
        public float y;
        public float r;
        public object i;
        public string type;
        public string col;
        public float ph;
        public float pts;
        public float cur;
        public bool on;
        public Ent by;
        public float t;
        public float life;
        public bool gone;
    }
    public partial class O_LAN
    {
        public string role;
        public object ws;
        public string key;
        public string ip;
        public float port;
        public O_peers peers;
        public string order;
        public object lobby;
        public float myId;
        public bool inMatch;
        public bool go;
        public O_cfg cfg;
        public List<object> found;
        public string status;
        public object snapT;
        public float inT;
        public O_pend pend;
        public float lastSnap;
        public O_REG REG;
        public object ctlPeer;
        public string slotTok;
        public string myRole;
        public string nick;
        public float seq;
        public bool ended;
        public bool hostLost;
        public float netIdN;
    }
    public partial class O_LAN_KICK
    {
        public string version;
        public string full;
        public string in_progress;
        public string host_left;
        public string timeout;
        public string no_slot;
    }
    public partial class O_LORE_e
    {
        public float t;
        public float p;
    }
    public partial class O_L_e
    {
        public string id;
        public string nick;
        public string pref;
        public string host;
        public string fid;
        public bool @ref;
    }
    public partial class O_M50_TITLES
    {
        public float marina;
        public float artem;
        public float lida;
        public float gleb;
        public float ksenia;
        public float pavel;
        public float rosa;
        public float cassidy;
        public float priest;
        public float musashi;
        public string jason;
        public List<string> chorist;
        public float huntsman;
        public List<string> announcer;
        public List<string> midnight;
        public List<string> moloch;
        public float springtrap;
        public List<string> freddy;
        public float hippo86;
        public float catdog;
        public float spinner;
        public float grimy;
        public float dolly;
        public float ryuk;
        public float michael;
        public List<string> ennard;
        public List<string> mikami;
    }
    public partial class O_MAPS
    {
    }
    public partial class O_MG
    {
        public string type;
        public Ent gen;
        public float t;
        public string res;
        public float endT;
        public float err;
        public float flashErr;
    }
    public partial class O_MK
    {
        public float VERD_T;
        public float VERD_R;
        public float SWORD_R;
        public float SWORD_ARC;
        public float DEL_R;
        public float DEL_T;
        public float STUN_MUL;
        public float STEP_WALK;
        public float STEP_RUN;
    }
    public partial class O_MM
    {
        public float STALK_SPD;
        public float FILL;
        public float FILL_EXTRA;
        public float FILL_MAXMUL;
        public float EVIL_T;
        public float EVIL_SPD;
        public float EVIL_ATK;
        public float STUN;
        public float TR_STALK;
        public float CONE;
        public float RANGE;
        public float BOT_UNSTALK;
        public float BOT_EVIL_D;
    }
    public partial class O_MM4
    {
        public float SOUL_T;
        public float SOUL_CD;
        public float DASH_T;
        public float DASH_CD;
        public float EXIT_T;
        public float BREATH_T;
        public float SCARE_R;
        public float SCARE_T;
        public float GRAB_CD;
        public float GRAB_T;
        public float GRAB_R;
        public float THROW;
        public float THROW_SLOW;
        public float CHOKE;
        public float BOT_K;
        public float BOT_S;
        public float STRIKE;
    }
    public partial class O_MS_THEME
    {
        public float marina;
        public float artem;
        public float lida;
        public float gleb;
        public float ksenia;
        public float pavel;
        public float rosa;
        public float cassidy;
        public float priest;
        public float musashi;
        public string jason;
        public List<string> arthur;
        public List<string> chorist;
        public float huntsman;
        public List<string> announcer;
        public List<string> midnight;
        public List<string> moloch;
        public float springtrap;
        public List<string> freddy;
        public float hippo86;
        public float catdog;
        public float spinner;
        public float grimy;
        public float dolly;
        public float ryuk;
        public float michael;
        public List<string> ennard;
        public List<string> mikami;
        public List<string> krik;
        public List<string> suzuya;
        public List<string> e001;
        public List<string> pierre;
        public List<string> jester;
        public List<string> echo;
        public float drowned;
    }
    public partial class O_NEWK
    {
        public float hippo86;
        public float catdog;
        public float spinner;
        public float grimy;
        public float dolly;
    }
    public partial class O_NOTEMAP
    {
    }
    public partial class O_NOTES_e
    {
        public string id;
        public float t;
        public float x;
        public float y;
        public string b;
    }
    public partial class O_O
    {
        public float NONE;
        public float LOCKER;
        public float GEN;
        public float TABLE;
        public float ARCADE;
        public float COUNTER;
        public float CRATE;
        public float VENT;
        public float DESK;
        public float BOILER;
        public float RACK;
        public float PRIZE;
        public float BIG;
        public float CAR;
        public float BOOTH;
        public float STAND;
        public float TREE;
    }
    public partial class O_ORDER_NAME
    {
        public string follow;
        public string guard;
        public string patrol;
    }
    public partial class O_P
    {
        public float a;
        public string b;
        public float t;
        public float life;
        public Ent by;
    }
    public partial class O_PAL
    {
        public float r;
        public float f;
        public string k;
        public string b;
        public float p;
        public float w;
        public string m;
        public Ent o;
        public float y;
        public string g;
        public float h;
    }
    public partial class O_PASS2_FREE
    {
    }
    public partial class O_PASS2_FREE_e
    {
        public string fr;
        public float c;
        public string sk;
        public string bd;
        public string ti;
    }
    public partial class O_PASS2_GOLD
    {
    }
    public partial class O_PASS2_GOLD_e
    {
        public string sk;
        public string fr;
        public float c;
        public string bd;
        public string ti;
    }
    public partial class O_PASS_FREE
    {
    }
    public partial class O_PASS_FREE_N
    {
    }
    public partial class O_PASS_FREE_N_e
    {
        public float p;
        public float c;
    }
    public partial class O_PASS_FREE_e
    {
        public string fr;
        public string sk;
        public string bd;
        public float c;
        public string ti;
    }
    public partial class O_PASS_GOLD
    {
    }
    public partial class O_PASS_GOLD_N
    {
    }
    public partial class O_PASS_GOLD_N_e
    {
        public float c;
        public float p;
    }
    public partial class O_PASS_GOLD_e
    {
        public string sk;
        public string fr;
        public float c;
        public string bd;
    }
    public partial class O_PEARL_SHOP_e
    {
        public string fr;
        public float pr;
        public string bd;
        public string bn;
        public float c;
        public float rep;
    }
    public partial class O_PF
    {
        public string g;
        public string from;
        public object stamp;
        public object closed;
        public float cur;
        public List<object> heap;
    }
    public partial class O_PI_
    {
        public float CAP;
        public float COOK_T;
        public float EAT_T;
        public float CAUL_HP;
        public float POIS_STEP;
    }
    public partial class O_PREV
    {
        public Dictionary<string,object> cache;
        public bool warm;
    }
    public partial class O_PROC
    {
        public float mbox;
        public Delegate carousel;
        public Delegate hum;
    }
    public partial class O_QMAP
    {
    }
    public partial class O_QUESTS_e
    {
        public string id;
        public float t;
        public float n;
        public string k;
    }
    public partial class O_QUEST_RW
    {
        public float px;
        public float c;
    }
    public partial class O_R
    {
        public List<object> K;
        public Delegate S;
        public string why;
    }
    public partial class O_RANKS_e
    {
        public string name;
        public string col;
    }
    public partial class O_REC
    {
        public string g;
        public object el;
        public object es;
        public float cur;
        public bool on;
        public float p;
        public O_urls urls;
        public O_loading loading;
        public O_preview preview;
        public bool blocked;
        public float err;
        public float stopTO;
        public float spin;
    }
    public partial class O_REC3_e
    {
        public string id;
        public string proc;
        public string name;
        public string sub;
        public Ent by;
        public string lic;
        public float pass;
        public string col;
        public string ic;
    }
    public partial class O_RECMAP
    {
    }
    public partial class O_RECS_e
    {
        public string id;
        public string proc;
        public string name;
        public string sub;
        public Ent by;
        public string lic;
        public float price;
        public string col;
        public string ic;
        public float file;
        public string src;
    }
    public partial class O_REG
    {
    }
    public partial class O_ROOMS_e
    {
        public string id;
        public string name;
        public float x;
        public float y;
        public float w;
        public float h;
        public string floor;
        public string wall;
        public float hedge;
        public string wk;
        public float fl;
        public List<float> stairs;
    }
    public partial class O_RY
    {
        public float FLY_T;
        public float FLY_SPD;
        public float APPLE_T;
        public float BOOK_T;
        public float BOOK_DUR;
        public float BOOK_SLOW;
        public float BOOK_SEEN;
        public float EYES_T;
        public float STAGE_T;
        public float RAGE_MAX;
        public float RAGE_X;
        public float STUN_RED;
        public float SPD_PER;
        public float DMG2_PER;
        public float XRAY_BOT;
        public float WIGGLE;
        public float BOOK_XRAY_BOT;
        public bool DECAY;
        public float DECAY_AFTER;
        public float DECAY_EVERY;
    }
    public partial class O_S3_FREE
    {
    }
    public partial class O_S3_GOLD
    {
    }
    public partial class O_S4_FREE
    {
    }
    public partial class O_S4_GOLD
    {
    }
    public partial class O_SELL
    {
        public float pump;
        public float berry;
        public float sun;
    }
    public partial class O_SG
    {
        public bool on;
        public Ch ch;
        public float beat;
        public float bt;
        public List<float> st;
        public string scene;
        public string type;
        public float last;
        public object cv;
        public float c;
        public float w;
        public float h;
        public float dpr;
        public List<object> parts;
        public string from;
        public O_aud aud;
        public string ev;
    }
    public partial class O_SG3_e
    {
        public string id;
        public float t;
        public string sub;
        public List<O_beats_e> beats;
    }
    public partial class O_SG_CH_e
    {
        public string id;
        public float t;
        public string sub;
        public List<O_beats_e> beats;
    }
    public partial class O_SG_SIL
    {
    }
    public partial class O_SHOP_BANNERS_e
    {
        public string id;
        public string name;
        public float price;
        public string col;
    }
    public partial class O_SKINS
    {
    }
    public partial class O_SKIN_FX
    {
        public O_rust rust;
        public O_neon neon;
        public float ghost;
        public bool gold;
        public O_night night;
        public O_carn carn;
        public string shadow;
        public O_gear gear;
        public O_pumpkin pumpkin;
    }
    public partial class O_SKIN_FX_e
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_SPK
    {
        public string e;
        public float p;
        public string j;
    }
    public partial class O_SPR
    {
        public List<string> hero;
        public List<string> hip;
        public float ghost;
        public List<string> pizza;
        public Delegate door;
    }
    public partial class O_STAGE_Z
    {
        public float x0;
        public float y0;
        public float x1;
        public float y1;
    }
    public partial class O_STARS
    {
        public float marina;
        public float artem;
        public float lida;
        public float gleb;
        public float ksenia;
        public float pavel;
        public float rosa;
        public float cassidy;
        public float priest;
        public float musashi;
        public string jason;
        public List<string> chorist;
        public float huntsman;
        public List<string> announcer;
        public List<string> midnight;
        public List<string> moloch;
        public float springtrap;
        public List<string> freddy;
        public float hippo86;
        public float catdog;
        public float spinner;
        public float grimy;
        public float dolly;
        public float ryuk;
        public float michael;
        public List<string> ennard;
        public List<string> mikami;
    }
    public partial class O_STREAK_RW_e
    {
        public float c;
        public float pr;
        public float sd;
    }
    public partial class O_ST_KNIFE
    {
        public float CD;
        public float SPD;
        public float RANGE;
    }
    public partial class O_SVG
    {
        public string hand;
        public string run;
        public string star;
        public float box;
        public string claw;
        public float dash;
        public string eye;
        public string grab;
    }
    public partial class O_SZ
    {
        public float N;
        public float LIFE;
        public float SPD;
        public float RANGE;
        public float RATE;
        public float CAP;
        public float SLOW;
        public float SLOW_MIN;
        public float HOP;
        public float HOP_DRAIN;
        public float HOP_REGEN;
        public float D2;
        public float PULL_T;
    }
    public partial class O_TEASERS_e
    {
        public string id;
        public string name;
        public float side;
        public string sil;
        public string hint;
    }
    public partial class O_TITLES
    {
        public string novice;
        public string lvl5;
        public string lvl10;
        public string lvl20;
        public string lvl30;
        public string arch;
        public float pump;
        public string main;
        public string hunter;
        public string legend;
        public float season;
        public Delegate door;
        public float blitz;
        public string jason;
        public float esc;
        public string ronin;
        public string swordpath;
        public string sumi;
    }
    public partial class O_TR
    {
        public string W;
        public float H;
        public float BED_MAX;
        public List<float> BED_PRICE;
        public O_SELL SELL;
    }
    public partial class O_TRAP_NAME
    {
        public string bear;
        public string web;
        public string puddle;
        public string house;
    }
    public partial class O_V
    {
    }
    public partial class O_V37_CREDIT
    {
        public List<string> krik;
        public List<string> suzuya;
    }
    public partial class O_V38BOT
    {
        public float box;
        public float tp;
        public float ball;
        public float joke;
        public float th;
        public float dbl;
        public float swap;
        public float zone;
    }
    public partial class O_V38_COL
    {
        public string j;
        public string e;
        public string jm;
    }
    public partial class O_V38_DUO
    {
        public float CD_TAX;
    }
    public partial class O_V38_EV
    {
        public List<string> jester;
        public List<string> echo;
    }
    public partial class O_V38_EV_e
    {
        public List<string> start;
        public List<string> chase;
        public List<string> hit;
        public List<string> @catch;
        public float box;
        public float tp;
        public List<string> fake;
        public List<string> escape;
        public List<string> win;
        public List<string> threads;
    }
    public partial class O_V38_JM
    {
    }
    public partial class O_V38_LINES
    {
        public string j_start1;
        public string j_start2;
        public string j_chase1;
        public string j_chase2;
        public string j_hit1;
        public string j_hit2;
        public string j_catch1;
        public string j_catch2;
        public string j_box;
        public string j_tp;
        public string j_fake;
        public string j_esc1;
        public string j_esc2;
        public string j_win;
        public string e_start1;
        public string e_start2;
        public string e_chase1;
        public string e_chase2;
        public string e_hit1;
        public string e_hit2;
        public string e_catch1;
        public string e_catch2;
        public string e_threads;
        public string e_box;
        public string e_esc;
        public string e_win;
    }
    public partial class O_V38_PRIO
    {
        public List<string> start;
        public List<string> win;
        public List<string> @catch;
    }
    public partial class O_V38_WHO
    {
        public string j;
        public string e;
        public string jm;
    }
    public partial class O_V39_PASS_CH
    {
    }
    public partial class O_V401L
    {
        public float MIN;
        public float MAX;
        public float FADE;
        public float PX;
    }
    public partial class O_V401PV
    {
        public string id;
        public List<float> st;
    }
    public partial class O_V401_MOTIF
    {
        public string shadow;
        public string circuit;
        public string flame;
        public string frost;
        public string bloom;
        public string storm;
        public string abyss;
        public float light;
        public string star;
    }
    public partial class O_V40_CH
    {
        public float h;
        public string k;
    }
    public partial class O_V40_CREDIT
    {
        public string puppet;
        public string illidan;
        public string ultron;
        public string garden;
    }
    public partial class O_V40_FRAMES_e
    {
        public string id;
        public string name;
        public string src;
        public string desc;
        public float price;
    }
    public partial class O_V40_PRE
    {
        public string sk;
        public string fr;
        public string bd;
    }
    public partial class O_W
    {
        public float decoy;
        public float med;
        public float tool;
        public float torch;
    }
    public partial class O_WIRE_COLS_e
    {
        public float c;
        public float d;
    }
    public partial class O_WW39
    {
        public List<O_BOT_TIERS_e> BOT_TIERS;
        public object wwBotTierIdx;
        public object wwBotDiff;
        public object wwRevolution;
        public object wwPurgeGone;
        public object wwIsRegularShopChar;
        public object wwClaimedFromPass;
        public object wwBuyLevel;
        public object wwGoldPrice;
        public object wwPassCoin;
        public object wwExtraBanners;
        public O_BN39 BN39;
        public O_V39_PASS_CH V39_PASS_CH;
    }
    public partial class O_ZK
    {
        public Delegate G;
        public Delegate KILLERS;
        public Delegate HUNTERS;
        public object killerPower;
        public object ventGrates;
        public object openColl;
        public object renderColl;
        public Delegate S;
        public object openStory;
        public List<O_NOTES_e> NOTES;
        public List<O_LORE_e> LORE;
        public Delegate MG;
        public string mode;
        public object startNight;
        public object beginGame;
        public object endRound;
        public object forceEnd;
        public object openMinigame;
        public object closeMinigame;
        public object genStepComplete;
        public List<List<string>> MAZES;
        public object findPath;
        public object save;
        public object loadSave;
        public object setMode;
        public O_IN IN;
        public object loadMap;
        public Delegate CUR_MAP;
        public object openProfile;
        public object openShop;
        public object openPass;
        public object openAch;
        public object openHallo;
        public object openLobby;
        public object progressRound;
        public object rankOf;
        public object addMastXP;
        public object mastOf;
        public object claimPass;
        public float passTier;
        public object addPassXP;
        public object claimAch;
        public object checkAch;
        public object doorBraced;
        public object breakThreshold;
        public Delegate RWQ;
        public object nextRw;
        public Delegate rwOpen;
        public object eventActive;
        public object dailyOffers;
        public List<O_EV_SHOP_e> EV_SHOP;
        public List<O_FRAMES_e> FRAMES;
        public O_BADGES BADGES;
        public O_SKINS SKINS;
        public List<O_ACH_e> ACH;
        public List<O_RANKS_e> RANKS;
        public object killerPower2;
        public object killerPower3;
        public object enterTent;
        public object tentResult;
        public object placeTent;
        public object openPortal;
        public object rosaSweep;
        public object removeTrap;
        public object nearestTrap;
        public object trapList;
        public object placeWeb;
        public object mudDive;
        public object dollPow2;
        public object v31Power;
        public object nearestDoorway;
        public Delegate DOORWAYS;
        public object mudFactor;
        public object survSpeed;
        public object killerSpeed;
        public object updateGame;
        public object stunKiller;
        public object hurtSurv;
        public object placeOnStage;
        public object pickUp;
        public object startAct;
        public object findInteractS;
        public object findInteractK;
        public object doInteractS;
        public object doInteractK;
        public O_NEWK NEWK;
        public object useAbility;
        public object elimSurv;
        public object downSurv;
        public object nearestKiller;
        public object kDeaf;
        public object kBlind;
        public object killerSees;
        public object killerHear;
        public object makeNoise;
        public object renderGame;
        public object setupButtons;
        public object updateButtons;
        public object cdSwitch;
        public string cdOrder;
        public O_ORDER_NAME ORDER_NAME;
        public object dollReveal;
        public object usePortals;
        public object newRound;
        public Delegate HAZ;
        public object hazLine;
        public object botSurv;
        public object botKiller;
    }
    public partial class O_ZK_FR
    {
        public O_FR FR;
        public string frMyId;
        public object frList;
        public object frAdd;
        public object frRemove;
        public object frRequest;
        public object frInvite;
        public object frPoll;
        public object frOpen;
    }
    public partial class O_ZK_LAN
    {
        public O_LAN LAN;
        public object lanResolve;
        public object lanMyChoice;
        public object lanHostOpen;
        public object lanHostStart;
        public object lanJoin;
        public object lanSnapshot;
        public object lanApply;
        public object lanIpToCode;
        public object lanCodeToIp;
        public object lanOpen;
        public object lanClose;
        public object lanLeaveClient;
        public object lanHostClose;
    }
    public partial class O_ZK_SG
    {
        public O_SG SG;
        public List<O_SG_CH_e> SG_CH;
        public object sgOpen;
        public object sgPlay;
        public object sgNext;
        public object sgData;
        public object sgClose;
        public object sgFinish;
    }
    public partial class O__bnCache
    {
    }
    public partial class O__none
    {
        public float c;
        public float x;
        public float y;
        public object i;
        public bool open;
        public bool broken;
        public float push;
        public float last;
        public float anim;
        public bool vert;
        public string role;
        public float t;
        public float diff;
        public string map;
        public bool ranked;
        public string ev;
        public bool duo;
        public float nS;
        public List<Ent> killers;
        public List<O_webs_e> webs;
        public List<O_puddles_e> puddles;
        public List<O_mud_e> mud;
        public List<O_houses_e> houses;
        public List<O_tents_e> tents;
        public float portals;
        public List<O_proj_e> proj;
        public List<O_alerts_e> alerts;
        public O_whisper whisper;
        public O_counting counting;
        public float hazT;
        public float pumpkins;
        public float pk;
        public float pkBots;
        public float pkSpawnT;
        public float timer;
        public bool power;
        public float gensDone;
        public float gensNeed;
        public float gens;
        public List<object> gates;
        public float hides;
        public List<Vent> vents;
        public List<O_items_e> items;
        public List<Noise> noises;
        public List<Scratch> scratches;
        public float traps;
        public float fx;
        public List<Decoy> decoys;
        public List<Msg> msgs;
        public float outage;
        public float revealSurv;
        public float revealKiller;
        public bool over;
        public float endT;
        public object explored;
        public float shake;
        public float flash;
        public float redFlash;
        public Jump jump;
        public float timeScale;
        public Stats stats;
        public float lastSting;
        public O_cam cam;
        public float heartT;
        public float beat;
        public object spect;
        public float surv;
        public object killer;
        public Ent you;
        public O_mgCount mgCount;
        public string def;
        public float side;
        public float prog;
        public float lx;
        public float ly;
        public string type;
        public Ent o;
        public string label;
        public bool hold;
        public float stun;
        public Ch ch;
        public float a;
        public string b;
        public float life;
        public Ent by;
        public float hp;
        public float max;
        public float pts;
        public float polyT;
        public float hitT;
        public float blockT;
        public float face;
        public float near;
        public float len;
        public float half;
        public List<float> cone;
        public List<float> circ;
        public string sk;
        public string W;
        public string L;
        public string V;
        public string B;
        public object end;
        public float t0;
        public string id;
        public O_arima arima;
        public bool moving;
        public float swing;
        public O_v38 v38;
        public float step;
        public float next;
        public float before;
        public float refund;
        public List<string> taken;
        public float capped;
        public string k;
        public string s;
        public float kt;
        public List<float> st;
        public float kb;
        public float sb;
        public float r;
        public bool gone;
        public string name;
        public float w;
        public float h;
        public string floor;
        public string wall;
        public object motif;
        public string col;
        public string col2;
        public string nm;
        public float rp;
        public bool me;
        public bool done;
        public bool shown;
        public float err;
        public float frames;
        public float maxBuf;
        public float tipI;
        public List<object> K;
        public Delegate S;
        public string why;
        public object players;
        public O_cfg cfg;
        public string state;
        public string host;
        public string mode;
        public List<object> roles;
        public object fm;
        public string fk;
        public string fp;
        public float mx;
        public float my;
        public O_btn btn;
        public O_pressed pressed;
        public O_keys keys;
        public string any;
        public string from;
        public string fid;
        public string nick;
        public double at;
        public List<object> list;
        public string src;
        public float amt;
    }
    public partial class O__none_e
    {
        public float c;
        public string bd;
        public string fr;
        public string ti;
        public string id;
        public string nick;
        public string pref;
        public string host;
        public string fid;
        public bool @ref;
    }
    public partial class O__skCache
    {
    }
    public partial class O_a
    {
        public float x;
        public float y;
    }
    public partial class O_abil
    {
        public string name;
        public float cd;
        public string desc;
    }
    public partial class O_abilB
    {
        public string name;
        public float cd;
        public string desc;
    }
    public partial class O_ach
    {
        public bool done;
        public bool claimed;
    }
    public partial class O_alerts_e
    {
        public float x;
        public float y;
        public float t;
        public float life;
    }
    public partial class O_anime
    {
        public string id;
        public string name;
        public bool anime;
        public List<O_ROOMS_e> ROOMS;
        public List<O_AN_STRUCT_e> STRUCT;
        public HashSet<string> BRIDGE;
        public List<List<float>> WALL_T;
        public List<List<float>> DOOR_T;
        public List<List<float>> OPEN_T;
        public List<O_GATE_DEF_e> GATE_DEF;
        public List<List<float>> GEN_T;
        public List<List<float>> LOCKER_T;
        public List<List<float>> TABLE_T;
        public List<List<float>> ARCADE_T;
        public List<List<float>> COUNTER_T;
        public List<List<float>> CRATE_T;
        public List<List<float>> DESK_T;
        public List<List<float>> BOILER_T;
        public List<List<float>> RACK_T;
        public List<List<float>> PRIZE_T;
        public List<List<float>> BIG_T;
        public List<List<float>> CAR_T;
        public List<List<float>> BOOTH_T;
        public List<List<float>> STAND_T;
        public List<List<float>> TREE_T;
        public O_EXTRA EXTRA;
        public List<List<List<float>>> VENT_PAIRS;
        public List<List<float>> GRATE_T;
        public List<List<float>> SPEAKER_T;
        public O_STAGE_Z STAGE_Z;
        public List<List<float>> STAGE_SLOTS;
        public List<float> STAGE_TGT;
        public O_curtain curtain;
        public List<List<float>> SURV_SPAWN;
        public List<float> KILL_SPAWN;
        public List<List<float>> NOTE_SPOTS;
        public List<List<float>> GLOW_T;
        public List<List<float>> LAMP_DEF;
    }
    public partial class O_ar
    {
        public object grid;
        public List<string> hero;
        public float ghost;
        public List<object> pizzas;
        public float need;
        public float got;
        public object exit;
        public float time;
        public float time0;
        public string phase;
        public float pt;
        public List<float> want;
        public O_dpad dpad;
        public O_swipe swipe;
        public object dmap;
        public float dmT;
    }
    public partial class O_arDpad_r
    {
        public float x;
        public float y;
        public float r;
    }
    public partial class O_arLayout_r
    {
        public object mq;
        public object deck;
        public float sx;
        public float sy;
        public object sw;
        public object sh;
    }
    public partial class O_arima
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_as
    {
    }
    public partial class O_aud
    {
        public string m;
        public string src;
        public object rain;
        public object fire;
        public float wind;
        public Delegate siren;
        public float crk;
    }
    public partial class O_b
    {
        public float x;
        public float y;
    }
    public partial class O_balls_e
    {
        public float x;
        public float y;
        public float vx;
        public float vy;
        public float d;
        public Ent by;
        public string id;
        public string col;
        public float rot;
    }
    public partial class O_beats_e
    {
        public string s;
        public string cap;
        public string ev;
        public string who;
        public string k;
        public string txt;
    }
    public partial class O_beds_e
    {
        public float x;
        public float y;
        public string crop;
        public double at;
    }
    public partial class O_beet
    {
        public float n;
        public float r;
        public string col;
    }
    public partial class O_bench
    {
        public string name;
        public float pts;
        public float c;
    }
    public partial class O_berry
    {
        public string name;
        public float grow;
        public string col;
        public float seeds;
    }
    public partial class O_best
    {
        public float x;
        public float y;
    }
    public partial class O_blockDoor
    {
        public object i;
        public float until;
    }
    public partial class O_bn4_coral
    {
        public string name;
        public string col;
        public string how;
        public float pearl;
    }
    public partial class O_bn4_drowned
    {
        public string name;
        public string col;
        public string how;
    }
    public partial class O_bn4_garden
    {
        public string name;
        public string col;
        public string how;
    }
    public partial class O_bn4_lantern
    {
        public string name;
        public string col;
        public string how;
        public float pearl;
    }
    public partial class O_bn4_pool
    {
        public string name;
        public string col;
        public string how;
    }
    public partial class O_bn4_slides
    {
        public string name;
        public string col;
        public string how;
    }
    public partial class O_bn_olymp
    {
        public string name;
        public string col;
        public string how;
    }
    public partial class O_bn_s3_echo
    {
        public string name;
        public string col;
    }
    public partial class O_bn_s3_fire
    {
        public string name;
        public string col;
    }
    public partial class O_bn_s3_park
    {
        public string name;
        public string col;
    }
    public partial class O_boxes_e
    {
        public float x;
        public float y;
        public Ent by;
        public float arm;
        public float t;
        public float pop;
        public float hits;
    }
    public partial class O_btn
    {
        public Act act;
        public string run;
    }
    public partial class O_burst_e
    {
        public float x;
        public float y;
        public float t;
        public float life;
        public List<float> st;
        public object T;
    }
    public partial class O_c
    {
    }
    public partial class O_cab
    {
        public float n;
        public float r;
        public string col;
    }
    public partial class O_cam
    {
        public float x;
        public float y;
    }
    public partial class O_carn
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_carousel
    {
        public string name;
        public float pts;
        public float c;
    }
    public partial class O_caul
    {
        public float x;
        public float y;
        public float hp;
        public float max;
        public List<object> @in;
        public bool used;
        public string soup;
        public float hitT;
        public float t;
    }
    public partial class O_cdOrderPt
    {
        public float x;
        public float y;
    }
    public partial class O_cfg
    {
        public string map;
        public string team;
        public bool ranked;
    }
    public partial class O_ch
    {
    }
    public partial class O_channelTo
    {
        public float x;
        public float y;
    }
    public partial class O_computeVisionLite_r
    {
        public float len;
        public float half;
        public float near;
    }
    public partial class O_counting
    {
        public string k;
        public string id;
        public float t;
    }
    public partial class O_cr
    {
        public float x;
        public float y;
        public float hp;
        public float max;
        public float t;
        public Ent by;
        public float pts;
        public float polyT;
        public float hitT;
        public float blockT;
    }
    public partial class O_crops
    {
    }
    public partial class O_curtain
    {
        public float x0;
        public float x1;
        public float y;
    }
    public partial class O_d
    {
        public float x;
        public float y;
        public object i;
        public bool open;
        public bool broken;
        public float push;
        public float last;
        public float anim;
        public bool vert;
        public string k;
        public float a;
        public string from;
        public string fid;
        public string nick;
    }
    public partial class O_dash
    {
        public string k;
        public float t;
        public float max;
        public float x0;
        public float y0;
    }
    public partial class O_decoy
    {
        public string name;
        public float uses;
        public string desc;
        public string col;
    }
    public partial class O_done
    {
    }
    public partial class O_dpad
    {
        public string id;
    }
    public partial class O_drag
    {
        public object li;
        public float x;
        public float y;
        public string id;
    }
    public partial class O_drops_e
    {
        public float x;
        public float y;
        public float t;
        public float life;
        public string col;
        public float dag;
    }
    public partial class O_e1
    {
        public List<O_prints_e> prints;
    }
    public partial class O_e1lp
    {
        public float ph;
        public float t;
        public float a;
        public float len;
        public object tg;
    }
    public partial class O_e36
    {
        public List<O_hats_e> hats;
        public float worms;
        public float steps;
        public float stepT;
    }
    public partial class O_e36del
    {
        public string s;
        public float t;
    }
    public partial class O_e36stats
    {
        public float mimic;
        public float worms;
        public float wormHits;
        public float verd;
        public float del;
        public float sword;
        public float hatch;
    }
    public partial class O_echo
    {
        public List<string> start;
        public List<string> chase;
        public List<string> hit;
        public List<string> @catch;
        public List<string> threads;
        public float box;
        public List<string> escape;
        public List<string> win;
    }
    public partial class O_elimScreen
    {
        public float t;
        public string why;
    }
    public partial class O_err
    {
    }
    public partial class O_ev
    {
        public float drip;
        public float servo;
        public float clang;
        public float box;
        public float steps;
    }
    public partial class O_exit
    {
        public float x;
        public float y;
    }
    public partial class O_eyes_e
    {
        public float x;
        public float y;
    }
    public partial class O_fakeFlee
    {
        public float x;
        public float y;
    }
    public partial class O_fdrops_e
    {
        public float x;
        public float y;
        public float t;
        public float life;
    }
    public partial class O_findInteractK_r
    {
        public string type;
        public Ent o;
        public string label;
    }
    public partial class O_findInteractS_r
    {
        public string type;
        public Ent o;
        public string label;
        public bool hold;
    }
    public partial class O_fix392Rep
    {
        public float before;
        public object add;
        public float coins;
        public double at;
    }
    public partial class O_flee
    {
        public float x;
        public float y;
    }
    public partial class O_flowers
    {
        public string name;
        public float pts;
        public float sd;
    }
    public partial class O_fountain
    {
        public string name;
        public float pts;
        public float c;
    }
    public partial class O_g
    {
        public string k;
        public string s;
        public float t;
        public float kt;
        public List<float> st;
        public float kb;
        public float sb;
        public string id;
    }
    public partial class O_gar
    {
        public float n;
        public float r;
        public string col;
    }
    public partial class O_gear
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_ghost
    {
        public string name;
        public Delegate pal;
        public float x;
        public float y;
        public List<float> dir;
        public float think;
    }
    public partial class O_ghosts_e
    {
        public float x;
        public float y;
        public List<float> dir;
        public float think;
        public Ent by;
        public float t;
        public float life;
        public float face;
        public object path;
        public float pi;
        public float rp;
        public float r;
        public Dictionary<string,object> scared;
    }
    public partial class O_gold
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_gp
    {
        public float x;
        public float y;
    }
    public partial class O_hats_e
    {
        public float x;
        public float y;
        public float a;
        public float t;
    }
    public partial class O_hero
    {
        public float x;
        public float y;
        public List<float> dir;
    }
    public partial class O_hidePrev
    {
        public float x;
        public float y;
    }
    public partial class O_hostTk
    {
    }
    public partial class O_houseAlert
    {
        public float h;
        public float until;
    }
    public partial class O_houses_e
    {
        public float x;
        public float y;
        public float t;
        public float cd;
        public Ent by;
    }
    public partial class O_ic
    {
    }
    public partial class O_illidan
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_ings_e
    {
        public string type;
        public float x;
        public float y;
        public float t;
        public O_beet beet;
    }
    public partial class O_inp
    {
        public float mx;
        public float my;
        public O_btn btn;
        public O_pressed pressed;
    }
    public partial class O_inputVec_r
    {
        public float x;
        public float y;
        public string m;
    }
    public partial class O_integrate_r
    {
        public bool blocked;
        public float moved;
    }
    public partial class O_introOn
    {
        public object end;
        public float t0;
        public string id;
        public O_arima arima;
    }
    public partial class O_inv
    {
    }
    public partial class O_items_e
    {
        public string kch;
        public string fr;
        public float pr;
        public float sd;
        public string bn;
        public Ch ch;
        public string g;
        public float t;
        public string sub;
    }
    public partial class O_jester
    {
        public List<string> start;
        public List<string> chase;
        public List<string> hit;
        public List<string> @catch;
        public float box;
        public float tp;
        public List<string> fake;
        public List<string> escape;
        public List<string> win;
    }
    public partial class O_jmBuild_r
    {
        public object cv;
        public object cw;
        public Ch ch;
        public float a;
        public string b;
        public object slits;
        public List<O_eyes_e> eyes;
        public float my;
    }
    public partial class O_jmSlit_r
    {
        public object cx;
        public object cy;
        public float w;
        public float rot;
    }
    public partial class O_k
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
        public string Space;
        public string KeyJ;
        public string ShiftLeft;
        public string ShiftRight;
        public string KeyQ;
        public string KeyE;
        public string KeyF;
        public string Enter;
        public string KeyR;
        public string KeyT;
    }
    public partial class O_k1
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_kA
    {
    }
    public partial class O_kSeen
    {
        public float x;
        public float y;
        public float stun;
        public Ch ch;
    }
    public partial class O_ke
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_ke8
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_keep
    {
        public string mode;
        public float last;
        public List<object> roles;
        public object fm;
        public string fk;
        public string fp;
    }
    public partial class O_keys
    {
    }
    public partial class O_kiosk
    {
        public string name;
        public float pts;
        public float c;
    }
    public partial class O_kj
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_kk
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_km
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_kr
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_kst
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_kt
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_kz
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_lamp
    {
        public string name;
        public float pts;
        public float c;
    }
    public partial class O_lanHostLobby_r
    {
        public string id;
        public string nick;
        public string pref;
        public string host;
        public string fid;
        public O_as @as;
        public Ch ch;
        public string sk;
        public string chn;
        public string why;
    }
    public partial class O_lanMyChoice_r
    {
        public string sc;
        public string kc;
        public string sks;
        public string skk;
    }
    public partial class O_lanNewEnt_r
    {
        public AI ai;
        public object netTok;
    }
    public partial class O_lanSer_r
    {
    }
    public partial class O_lanSnapshot_r
    {
        public string k;
        public float n;
        public float R;
        public Delegate G;
        public string nm;
        public string full;
    }
    public partial class O_last
    {
    }
    public partial class O_lastBox
    {
        public string b;
        public float t;
    }
    public partial class O_lastOpt
    {
    }
    public partial class O_loading
    {
    }
    public partial class O_lob
    {
        public string k;
        public object players;
        public O_cfg cfg;
        public float max;
        public string state;
        public string host;
    }
    public partial class O_mach_e
    {
        public float x;
        public float y;
        public float vx;
        public float vy;
        public float d;
        public Ent by;
        public bool fly;
        public float rot;
        public float a;
    }
    public partial class O_mast
    {
    }
    public partial class O_mb
    {
        public float wind;
        public float ang;
        public float spd;
        public bool hot;
        public string id;
        public float note;
        public float ni;
    }
    public partial class O_me
    {
        public string nm;
        public float rp;
        public bool me;
    }
    public partial class O_meat
    {
        public float n;
        public float r;
        public string col;
    }
    public partial class O_med
    {
        public string name;
        public float uses;
        public string desc;
        public string col;
    }
    public partial class O_mgCount
    {
        public float wires;
        public float arcade;
        public float mbox;
    }
    public partial class O_mgLocal_r
    {
        public float x;
        public float y;
    }
    public partial class O_mig
    {
    }
    public partial class O_mmStats
    {
        public float evil;
        public float dbl;
        public float stuns;
        public float evilT;
        public float stalkT;
    }
    public partial class O_ms
    {
        public string name;
        public Delegate pal;
        public float n;
        public double at;
    }
    public partial class O_mud_e
    {
        public float x;
        public float y;
        public float t;
    }
    public partial class O_mush
    {
        public float n;
        public float r;
        public string col;
    }
    public partial class O_neon
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_night
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_nm
    {
    }
    public partial class O_o
    {
        public string def;
        public float side;
        public bool open;
        public float prog;
        public float x;
        public float y;
        public float lx;
        public float ly;
        public float anim;
        public string col;
        public string col2;
    }
    public partial class O_oni
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_online
    {
    }
    public partial class O_ono_e
    {
        public float x;
        public float y;
        public string text;
        public float t;
        public float a;
        public bool big;
    }
    public partial class O_opt
    {
    }
    public partial class O_out
    {
    }
    public partial class O_own
    {
        public List<string> skins;
        public float frames;
        public List<string> badges;
        public List<string> titles;
        public List<string> records;
    }
    public partial class O_p
    {
        public float x;
        public float y;
        public string g;
        public string s;
    }
    public partial class O_pal
    {
    }
    public partial class O_panel
    {
        public float t;
        public object snap;
        public string text;
        public float sx;
        public float sy;
    }
    public partial class O_park
    {
        public string id;
        public string name;
        public bool outdoor;
        public List<O_ROOMS_e> ROOMS;
        public List<List<float>> WALL_T;
        public List<List<float>> DOOR_T;
        public List<List<float>> OPEN_T;
        public List<O_GATE_DEF_e> GATE_DEF;
        public List<List<float>> GEN_T;
        public List<List<float>> LOCKER_T;
        public List<List<float>> TABLE_T;
        public List<List<float>> ARCADE_T;
        public List<List<float>> COUNTER_T;
        public List<List<float>> CRATE_T;
        public List<List<float>> DESK_T;
        public List<List<float>> BOILER_T;
        public List<List<float>> RACK_T;
        public List<List<float>> PRIZE_T;
        public List<List<float>> BIG_T;
        public List<List<float>> CAR_T;
        public List<List<float>> BOOTH_T;
        public List<List<float>> STAND_T;
        public List<List<float>> TREE_T;
        public List<List<List<float>>> VENT_PAIRS;
        public List<List<float>> GRATE_T;
        public List<List<float>> SPEAKER_T;
        public O_STAGE_Z STAGE_Z;
        public List<List<float>> STAGE_SLOTS;
        public List<float> STAGE_TGT;
        public O_curtain curtain;
        public List<List<float>> SURV_SPAWN;
        public List<float> KILL_SPAWN;
        public List<List<float>> NOTE_SPOTS;
        public List<List<float>> GLOW_T;
        public List<List<float>> LAMP_DEF;
    }
    public partial class O_pass
    {
        public float season;
        public float xp;
        public bool gold;
        public List<object> cf;
        public List<object> cg;
    }
    public partial class O_passHist
    {
    }
    public partial class O_patrolPt
    {
        public float x;
        public float y;
    }
    public partial class O_peers
    {
    }
    public partial class O_pend
    {
    }
    public partial class O_pizza
    {
        public string id;
        public string name;
        public List<O_ROOMS_e> ROOMS;
        public List<List<float>> DOOR_T;
        public List<List<float>> OPEN_T;
        public List<O_GATE_DEF_e> GATE_DEF;
        public List<List<float>> GEN_T;
        public List<List<float>> LOCKER_T;
        public List<List<float>> TABLE_T;
        public List<List<float>> ARCADE_T;
        public List<List<float>> COUNTER_T;
        public List<List<float>> CRATE_T;
        public List<List<float>> DESK_T;
        public List<List<float>> BOILER_T;
        public List<List<float>> RACK_T;
        public List<List<float>> PRIZE_T;
        public List<List<List<float>>> VENT_PAIRS;
        public List<List<float>> GRATE_T;
        public List<List<float>> SPEAKER_T;
        public O_STAGE_Z STAGE_Z;
        public List<List<float>> STAGE_SLOTS;
        public List<List<float>> SURV_SPAWN;
        public List<float> KILL_SPAWN;
        public List<List<float>> NOTE_SPOTS;
        public List<List<float>> GLOW_T;
        public List<float> STAGE_TGT;
        public O_curtain curtain;
        public List<List<float>> WALL_T;
        public List<List<float>> BIG_T;
        public List<List<float>> CAR_T;
        public List<List<float>> BOOTH_T;
        public List<List<float>> STAND_T;
        public List<List<float>> TREE_T;
        public List<List<float>> LAMP_DEF;
    }
    public partial class O_plan
    {
        public Delegate S;
        public List<object> K;
        public string map;
        public bool duo;
    }
    public partial class O_portalChase
    {
        public float x;
        public float y;
        public float until;
    }
    public partial class O_portalFrom
    {
        public float x;
        public float y;
        public float t;
    }
    public partial class O_portalGo
    {
        public float x;
        public float y;
        public float t;
    }
    public partial class O_pot
    {
        public float n;
        public float r;
        public string col;
    }
    public partial class O_pow
    {
        public string name;
        public float cd;
        public string desc;
    }
    public partial class O_pow2
    {
        public string name;
        public float cd;
        public string desc;
    }
    public partial class O_pow2Label_r
    {
        public string label;
        public bool off;
        public bool hot;
    }
    public partial class O_pow3
    {
        public string name;
        public float cd;
        public string desc;
    }
    public partial class O_powS
    {
        public string name;
        public float cd;
        public string desc;
    }
    public partial class O_powerTarget_r
    {
        public float x;
        public float y;
    }
    public partial class O_pref
    {
        public string s;
        public string k;
        public string any;
    }
    public partial class O_pressed
    {
    }
    public partial class O_preview
    {
        public string id;
        public float t;
    }
    public partial class O_prints_e
    {
        public float x;
        public float y;
        public float a;
        public float t;
    }
    public partial class O_prof
    {
        public string name;
        public float xp;
        public float lvl;
        public string title;
        public string frame;
        public List<string> badges;
    }
    public partial class O_progressRound_r
    {
        public float lines;
        public object pops;
    }
    public partial class O_proj_e
    {
        public string kind;
        public float x;
        public float y;
        public float vx;
        public float vy;
        public float d;
        public object range;
        public Ent by;
        public float rot;
        public float a;
    }
    public partial class O_puddles_e
    {
        public float x;
        public float y;
        public float t;
        public Ent by;
        public float r;
        public string map;
    }
    public partial class O_pump
    {
        public string name;
        public float grow;
        public string col;
        public float seeds;
    }
    public partial class O_pumpkin
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_pumpkins_e
    {
        public float x;
        public float y;
        public float ph;
        public bool big;
    }
    public partial class O_puppet
    {
        public string name;
        public Delegate pal;
        public string g;
        public double at;
    }
    public partial class O_q_e
    {
        public object html;
        public object yes;
        public object no;
    }
    public partial class O_quests
    {
        public string day;
        public List<object> list;
    }
    public partial class O_r
    {
        public string sk;
        public Ch ch;
        public double at;
        public float amt;
    }
    public partial class O_rank
    {
        public float rp;
        public float best;
        public float games;
        public float wins;
        public string mode;
        public string from;
        public O_to to;
        public double at;
        public float season;
    }
    public partial class O_rankDiff_r
    {
        public string name;
        public float kSpd;
        public float kVis;
        public float kReact;
        public float kSearch;
        public float sRep;
        public float sSmart;
        public float time;
        public float ghost;
        public float coin;
    }
    public partial class O_rankOf_r
    {
        public float ri;
        public float tier;
        public string name;
        public string full;
        public float prog;
        public float rp;
        public float into;
    }
    public partial class O_raw
    {
    }
    public partial class O_rep
    {
        public float before;
        public float refund;
        public List<string> taken;
        public float capped;
    }
    public partial class O_res
    {
        public double at;
        public List<object> list;
        public string src;
    }
    public partial class O_rescPop
    {
        public float t;
        public float life;
    }
    public partial class O_result
    {
        public string title;
        public float coins;
        public List<string> win;
    }
    public partial class O_revRep
    {
        public List<string> taken;
        public float before;
        public float after;
        public bool shown;
    }
    public partial class O_rings_e
    {
        public string s;
        public float t;
    }
    public partial class O_ro
    {
    }
    public partial class O_ronin
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_rreset
    {
    }
    public partial class O_rust
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_rw_e
    {
        public float c;
        public string bd;
        public string ti;
        public string fr;
        public float p;
    }
    public partial class O_ryStats
    {
        public bool fly;
        public float apple;
        public float book;
        public float str1Downs;
        public float dbl;
        public List<O_eyes_e> eyes;
        public float rage;
        public List<object> causes;
    }
    public partial class O_s
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
        public string ShiftLeft;
        public string ShiftRight;
        public string KeyE;
        public string KeyQ;
        public string KeyR;
        public string KeyT;
        public string Space;
        public string KeyF;
        public string Enter;
        public float step;
        public float next;
        public bool loop;
        public float beat;
        public float t0;
        public List<Ent> nodes;
        public string ev;
        public float t;
        public float th;
    }
    public partial class O_s2end
    {
        public float n;
        public bool shown;
        public List<O_rw_e> rw;
    }
    public partial class O_s3
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_s3end
    {
        public float n;
        public double at;
    }
    public partial class O_s4
    {
        public List<string> b1;
        public List<string> b2;
        public List<string> b3;
        public List<string> b4;
        public List<string> b5;
        public List<string> b6;
    }
    public partial class O_sakura
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_sbest
    {
    }
    public partial class O_scares_e
    {
        public float x;
        public float y;
        public float t;
    }
    public partial class O_searched
    {
    }
    public partial class O_seasonInfo_r
    {
        public object i;
        public object end;
        public O_ms ms;
        public string name;
        public float daysLeft;
    }
    public partial class O_seeds
    {
        public float n;
        public double at;
    }
    public partial class O_seen
    {
    }
    public partial class O_sel
    {
        public float h;
        public string k;
    }
    public partial class O_set
    {
        public float snd;
        public float mus;
        public float sens;
        public float bright;
        public float diff;
        public bool vib;
        public float shake;
        public string map;
        public string team;
        public bool manga;
        public string rec;
        public bool recOn;
    }
    public partial class O_sg
    {
        public O_seen seen;
        public List<O_rw_e> rw;
    }
    public partial class O_shadow
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_shop
    {
        public string day;
        public List<object> bought;
    }
    public partial class O_sils_e
    {
        public float x;
        public float y;
        public float t;
        public float life;
        public Ent @for;
        public float face;
    }
    public partial class O_skin
    {
    }
    public partial class O_soup_b
    {
        public string name;
        public float uses;
        public string desc;
        public string col;
    }
    public partial class O_soup_g
    {
        public string name;
        public float uses;
        public string desc;
        public string col;
    }
    public partial class O_soup_i
    {
        public string name;
        public float uses;
        public string desc;
        public string col;
    }
    public partial class O_splash_e
    {
        public float x;
        public float y;
        public float t;
        public float life;
    }
    public partial class O_st
    {
        public float soul;
        public float scare;
        public string grab;
        public float grabWin;
        public float grabLose;
        public float lake;
        public float pull;
        public float mach;
        public float machHit;
        public string key;
        public float arm;
        public float dive;
        public float whirl;
        public float whirlT;
        public float wetPrints;
        public float t0;
        public bool done;
        public bool shown;
        public float err;
        public float frames;
        public float maxBuf;
        public float tipI;
    }
    public partial class O_statue
    {
        public string name;
        public float pts;
        public float c;
    }
    public partial class O_stepT
    {
    }
    public partial class O_steps_e
    {
        public float x;
        public float y;
        public float a;
        public float t;
        public float life;
        public string s;
    }
    public partial class O_streak
    {
        public string day;
        public float n;
        public float best;
    }
    public partial class O_sumi
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_sun
    {
        public string name;
        public float grow;
        public string col;
        public float seeds;
    }
    public partial class O_sv
    {
        public float mx;
        public float my;
        public O_btn btn;
        public O_pressed pressed;
        public O_keys keys;
    }
    public partial class O_swipe
    {
        public string id;
        public float x;
        public float y;
    }
    public partial class O_tents_e
    {
        public float x;
        public float y;
        public float t;
        public float life;
        public Ent occ;
    }
    public partial class O_terr
    {
    }
    public partial class O_threads_e
    {
        public float x;
        public float y;
        public float vx;
        public float vy;
        public float d;
        public Ent by;
        public float a;
        public float x0;
        public float y0;
    }
    public partial class O_to
    {
        public float x;
        public float y;
    }
    public partial class O_tool
    {
        public string name;
        public float uses;
        public string desc;
        public string col;
    }
    public partial class O_torch
    {
        public string name;
        public float uses;
        public string desc;
        public string col;
    }
    public partial class O_tried
    {
    }
    public partial class O_tut
    {
    }
    public partial class O_ultron
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_unl
    {
        public float h;
        public string k;
    }
    public partial class O_urls
    {
    }
    public partial class O_v
    {
        public float x;
        public float y;
        public float face;
        public float near;
        public float len;
        public float half;
        public List<float> cone;
        public List<float> circ;
    }
    public partial class O_v37
    {
        public List<O_proj_e> proj;
        public List<O_drops_e> drops;
        public List<O_ings_e> ings;
        public O_caul caul;
        public List<O_rings_e> rings;
        public float scares;
    }
    public partial class O_v37dag_e
    {
        public float t;
        public Ent by;
        public string b;
    }
    public partial class O_v37pois
    {
        public string floor;
        public float t;
    }
    public partial class O_v37stats
    {
        public float calls;
        public float stealth;
        public float scares;
        public float daggers;
        public float dagHits;
        public float pulls;
        public float knives;
        public float knifeHits;
        public float soups;
        public float ingr;
        public float caulBreak;
        public string cooked;
    }
    public partial class O_v38
    {
        public float grudge;
        public float tpCd;
        public float joke;
        public float caught;
        public Ent cs;
        public float cT;
        public float lost;
        public O_lastBox lastBox;
        public float chaseSaid;
        public float boxes;
        public float balls;
        public List<Decoy> decoys;
        public List<O_sils_e> sils;
        public List<O_fdrops_e> fdrops;
        public List<string> threads;
        public List<float> ghosts;
        public float zones;
        public float t;
        public Stats stats;
    }
    public partial class O_v38PlayLine_r
    {
        public string txt;
        public string who;
        public string col;
    }
    public partial class O_v38pup
    {
        public float t;
        public string k;
    }
    public partial class O_v38slow
    {
        public float t;
        public float f;
    }
    public partial class O_v38sub
    {
        public float t;
        public string txt;
        public string who;
        public string col;
    }
    public partial class O_v39
    {
    }
    public partial class O_v40
    {
        public List<object> lakes;
        public float mach;
        public List<O_whirls_e> whirls;
        public List<O_prints_e> prints;
        public List<O_puddles_e> puddles;
        public List<object> grabs;
        public List<O_splash_e> splash;
        public List<float> st;
    }
    public partial class O_v401
    {
    }
    public partial class O_v40Free_r
    {
        public float x;
        public float y;
    }
    public partial class O_v40Streak_r
    {
        public float n;
        public List<O_rw_e> rw;
    }
    public partial class O_v40dive
    {
        public float t;
        public O_to to;
    }
    public partial class O_v40key
    {
        public Ent by;
        public float t;
        public float side;
    }
    public partial class O_v40slow
    {
        public float t;
        public float f;
    }
    public partial class O_v40soul
    {
        public float t;
        public float dash;
        public float dashCd;
        public float exitT;
        public float bx;
        public Ent by;
        public float br;
    }
    public partial class O_v40throw
    {
        public float vx;
        public float vy;
        public float t;
        public List<string> hit;
    }
    public partial class O_viewParams_r
    {
        public float near;
        public float len;
        public float half;
    }
    public partial class O_wGeom_r
    {
        public float lx;
        public float rx;
        public object rows;
    }
    public partial class O_wand
    {
        public float x;
        public float y;
    }
    public partial class O_wander
    {
        public float x;
        public float y;
    }
    public partial class O_webs_e
    {
        public object D;
        public float x;
        public float y;
        public float pts;
        public float t;
    }
    public partial class O_wflee
    {
        public float x;
        public float y;
    }
    public partial class O_wheel
    {
        public string name;
        public float pts;
        public float c;
    }
    public partial class O_whirls_e
    {
        public float x;
        public float y;
        public float r;
        public float t;
        public float life;
        public Ent by;
    }
    public partial class O_whisper
    {
        public float a;
        public float t;
        public float life;
        public string name;
    }
    public partial class O_why
    {
    }
    public partial class O_winslow
    {
        public string id;
        public string name;
        public bool winslow;
        public List<O_ROOMS_e> ROOMS;
        public List<List<float>> WALL_T;
        public List<List<float>> DOOR_T;
        public List<List<float>> OPEN_T;
        public List<O_GATE_DEF_e> GATE_DEF;
        public List<List<float>> GEN_T;
        public List<List<float>> LOCKER_T;
        public List<List<float>> TABLE_T;
        public List<List<float>> ARCADE_T;
        public List<List<float>> COUNTER_T;
        public List<List<float>> CRATE_T;
        public List<List<float>> DESK_T;
        public List<List<float>> BOILER_T;
        public List<List<float>> RACK_T;
        public List<List<float>> PRIZE_T;
        public List<List<float>> BIG_T;
        public List<List<float>> CAR_T;
        public List<List<float>> BOOTH_T;
        public List<List<float>> STAND_T;
        public List<List<float>> TREE_T;
        public O_EXTRA EXTRA;
        public List<List<List<float>>> VENT_PAIRS;
        public List<List<float>> GRATE_T;
        public List<List<float>> SPEAKER_T;
        public O_STAGE_Z STAGE_Z;
        public List<List<float>> STAGE_SLOTS;
        public List<float> STAGE_TGT;
        public O_curtain curtain;
        public List<List<float>> SURV_SPAWN;
        public List<float> KILL_SPAWN;
        public List<List<float>> NOTE_SPOTS;
        public List<List<float>> GLOW_T;
        public List<List<float>> LAMP_DEF;
    }
    public partial class O_wjason
    {
        public string name;
        public Delegate pal;
    }
    public partial class O_worms_e
    {
        public float x;
        public float y;
        public float a;
        public float t;
        public float life;
        public Ent by;
        public Ent tgt;
        public object path;
        public float pi;
        public float rp;
        public float burn;
        public float r;
        public float ph;
        public List<object> hist;
    }
    public partial class O_zones_e
    {
        public float x;
        public float y;
        public float r;
        public float t;
        public float life;
        public Ent by;
    }
    public partial class Stats
    {
        public float rounds;
        public float surv;
        public float kill;
        public float esc;
        public float kwins;
        public float coinsTotal;
        public float hidden;
        public float best;
        public float braceBest;
        public float pumpTotal;
        public float pumpBest;
        public float evRounds;
        public float evSurv;
        public float parkRounds;
        public float rkRounds;
        public float rkWins;
        public float nogenEsc;
        public float blitz;
        public float mainstones;
        public float questsDone;
        public float notesRound;
        public float duoRounds;
        public float trapsCleared;
        public float crosses;
        public float crossBlocks;
        public float prayers;
        public float prayerHeals;
        public float dashes;
        public float dashHits;
        public float cuts;
        public float cutHits;
        public float mprayers;
        public float animeRounds;
        public float jesterGift;
        public float maskTaps;
        public float evilT;
        public float recBought;
        public float boxes;
        public float boxHits;
        public float tps;
        public float balls;
        public float ballHits;
        public float streakDowns;
        public float jokes;
        public float fakeResets;
        public float halls;
        public float grudge;
        public List<string> threads;
        public float thHits;
        public float dbl;
        public float swaps;
        public float zones;
        public float sleeps;
    }
    public partial class Surv
    {
        public string kind;
        public object idx;
        public Ch ch;
        public bool bot;
        public float x;
        public float y;
        public float r;
        public float face;
        public float hp;
        public object maxHp;
        public string state;
        public float stamina;
        public bool exhausted;
        public bool sprint;
        public bool moving;
        public string item;
        public float abCd;
        public float abCd2;
        public float abCd3;
        public float holy;
        public Chan chan;
        public float boost;
        public float invis;
        public float inv;
        public float bleed;
        public float stageT;
        public float stageCount;
        public float slot;
        public float wiggle;
        public float trapped;
        public object hide;
        public Act act;
        public float stepT;
        public float scratchT;
        public float noiseT;
        public float burst;
        public float revealT;
        public float cocoon;
        public bool webbed;
        public bool tent;
        public float tentT;
        public float whT;
        public float movedT;
        public object portalLock;
        public Ent vent;
        public float ventT;
        public float wantX;
        public float wantY;
        public object repairing;
        public object ctx;
        public string fate;
        public AI ai;
    }
}
