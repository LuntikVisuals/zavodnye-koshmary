# scan hand-ported C# for Game members (instance/static) -> gamesyms.json
import re,json,glob
inst=set();stat=set();fields=set()
for f in glob.glob('/workspace/ww-native/Assets/Scripts/*.cs'):
    s=open(f).read()
    for m in re.finditer(r'partial class Game\b',s):
        pass
    if 'partial class Game' not in s: continue
    body=s[s.index('partial class Game'):]
    for m in re.finditer(r'^\s*((?:public |static |private |internal |override )*)([\w<>\[\],\.]+(?:\?)?)\s+(\w+)\s*\(',body,re.M):
        mods,typ,name=m.groups()
        if typ in('return','new','if','for','while','foreach','switch','else','var','using'):continue
        (stat if 'static' in mods else inst).add(name)
    for m in re.finditer(r'^\s*public (?!static)(?!const)([\w<>\[\],\. ]+?) ([\w, =\-\d\.f"]+);',body,re.M):
        for n in m.group(2).split(','):
            n=n.split('=')[0].strip()
            if re.match(r'^\w+$',n): fields.add(n)
json.dump({'inst':sorted(inst),'stat':sorted(stat),'fields':sorted(fields)},open('/workspace/ww-native/tools/tx/gamesyms.json','w'))
print(len(inst),len(stat),len(fields))
