# add missing members reported by the compiler to Gen/Fields.g.cs (types inferred from JS assignments)
import re,subprocess,json,os,collections
SRC='/workspace/horror-src/'
js=''.join(open(SRC+f).read() for f in json.load(open('/workspace/ww-native/tools/tx/order.json')))
out=subprocess.run(['bash','/workspace/ww-native/tools/qc.sh'],capture_output=True,text=True).stdout
FP='/workspace/ww-native/Assets/Gen~/Fields.g.cs'
cur=collections.defaultdict(dict)
if os.path.exists(FP):
    for m in re.finditer(r'// F (\w+) (\w+) ([\w<>\[\]]+)',open(FP).read()): cur[m.group(1)][m.group(2)]=m.group(3)
CLS={'Surv':'Ent','Killer':'Ent','Ent':'Ent','Tier':'Tier','Abil':'Abil','Minigame':'Minigame','Ch':'Ch','Game':'Game','Gen':'Gen','Fx':'Fx','Hide':'Hide','Item':'Item','Noise':'Noise','Door':'Door','Stats':'Stats','AI':'AI','Gate':'Gate','Trap':'Trap','Decoy':'Decoy','Msg':'Msg','Act':'Act','Chan':'Chan','ItemSlot':'ItemSlot','Vent':'Vent','Lamp':'Lamp','Jump':'Jump','Room':'Room'}
PROPS=json.load(open('/workspace/ww-native/tools/tx/props.json'))
def fixT(t):
    if not t or t.startswith('@'): return 'object'
    m=re.match(r'^List<(.*)>$',t)
    if m: return 'List<'+fixT(m.group(1))+'>'
    return t
def infer(name):
    if name in PROPS: return fixT(PROPS[name])
    return infer0(name)
def infer0(name):
    vals=re.findall(r'\.'+name+r'\s*(?:=(?!=)|\+=|-=)\s*([^;,)}\n]{0,40})',js)
    ts=collections.Counter()
    for v in vals:
        v=v.strip()
        if re.match(r"^(true|false)\b|^!|^[^?]*(===|!==|<=|>=|[<>])[^?]*$",v): ts['bool']+=1
        elif re.match(r"^['\"`]",v): ts['string']+=1
        elif re.match(r'^-?[\d.]',v) or re.match(r'^Math\.',v) or '+=' in v: ts['float']+=1
        elif v.startswith('['): ts['List<object>']+=1
        elif v.startswith('{'): ts['object']+=1
        elif v.startswith('null'): ts['object']+=1
        elif re.match(r'^(s|k|kk|o|e|you|V|Y|tgt|best|target)\b',v): ts['Ent']+=1
        else: ts['float']+=0.5
    if re.search(r'\.'+name+r'\s*\+\+|\.'+name+r'\s*--|\.'+name+r'\s*[-*/]\s*\w',js): ts['float']+=2
    return ts.most_common(1)[0][0] if ts else 'float'
new=0
for m in re.finditer(r"'([\w.]+)' does not contain a definition for '(\w+)'",out):
    c,f=m.groups();c=c.split('.')[-1]
    if c not in CLS: continue
    c=CLS[c]
    if f in cur[c]: continue
    cur[c][f]=infer(f);new+=1
src='// Extra members the v3.x/v4.x JS added to runtime objects (auto-collected by tools/tx/fields.py; types inferred from JS assignments).\n#pragma warning disable CS0649\nusing System.Collections.Generic;\nnamespace WW\n{\n'
for c,fs in sorted(cur.items()):
    kw={'Ent':'public abstract partial class Ent'}.get(c,'public partial class '+c)
    src+='    '+kw+'\n    {\n'+''.join(f'        public {t} {("@"+n) if n in ("base","params","object","string","out","ref","is","lock","event","fixed","checked") else n}; // F {c} {n} {t}\n' for n,t in sorted(fs.items()))+'    }\n'
src+='}\n'
open(FP,'w').write(src);print('new fields',new)
