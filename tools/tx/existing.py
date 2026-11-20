# fields that hand-written C# classes already declare -> existing.json
import re,glob,json
ex={}
for f in glob.glob('/workspace/ww-native/Assets/Scripts/*.cs'):
    s=open(f).read()
    for m in re.finditer(r'class (\w+)[^{]*\{',s):
        c=m.group(1);i=m.end();d=1;j=i
        while j<len(s) and d>0:
            if s[j]=='{':d+=1
            elif s[j]=='}':d-=1
            j+=1
        body=s[i:j]
        # strip nested method bodies roughly: only top-level declarations
        names=set()
        for mm in re.finditer(r'public\s+(?:static\s+|readonly\s+|const\s+)*[\w<>\[\],\.\? ]+?\s+(@?\w+(?:\s*=\s*[^,;{}()]+(?:\([^)]*\))?)?(?:\s*,\s*@?\w+(?:\s*=\s*[^,;{}()]+(?:\([^)]*\))?)?)*)\s*;',body):
            for n in mm.group(1).split(','):
                n=n.split('=')[0].strip().lstrip('@')
                if re.match(r'^\w+$',n):names.add(n)
        for mm in re.finditer(r'public\s+[\w<>\[\],\.\? ]+?\s+(\w+)\s*\{\s*(get|set)',body): names.add(mm.group(1))
        ex.setdefault(c,set()).update(names)
json.dump({k:sorted(v) for k,v in ex.items()},open('/workspace/ww-native/tools/tx/existing.json','w'))
print({k:len(v) for k,v in ex.items() if k in('Ent','Game','Ch','Fx','Gen')})
