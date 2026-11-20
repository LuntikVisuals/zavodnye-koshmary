#!/usr/bin/env python3
"""Mechanical transliteration of canvas-drawing JS (v4.0.1) into C# for the Cv API. Output still gets a manual review."""
import re,sys
STR=re.compile(r"'(?:[^'\\]|\\.)*'|\"(?:[^\"\\]|\\.)*\"|`(?:[^`\\]|\\.)*`")
MATH={'sin':'Mathf.Sin(','cos':'Mathf.Cos(','abs':'Mathf.Abs(','min':'Mathf.Min(','max':'Mathf.Max(','floor':'Mathf.Floor(','ceil':'Mathf.Ceil(','sqrt':'Mathf.Sqrt(','atan2':'Mathf.Atan2(','round':'Mathf.Round(','pow':'Mathf.Pow(','hypot':'hypot(','sign':'sign(','exp':'Mathf.Exp(','log':'Mathf.Log('}
def code(s):
    s=re.sub(r"\bconst |\blet ","var ",s)
    s=s.replace("===","==").replace("!==","!=")
    s=re.sub(r"Math\.PI\b","PI",s); s=re.sub(r"Math\.(\w+)\(",lambda m:MATH.get(m.group(1),'Math.'+m.group(1)+'('),s)
    s=s.replace("Math.random()","random()")
    s=re.sub(r"\.fillStyle=",".fillCol=",s); s=re.sub(r"\.strokeStyle=",".strokeCol=",s)
    s=re.sub(r"\.scale\(",".scaleBy(",s)
    s=re.sub(r"(?<![\w.])(\d+\.\d*|\.\d+)(?![\d.])",lambda m:('0' if m.group(1)[0]=='.' else '')+m.group(1).rstrip('.')+'f',s)
    s=re.sub(r"(?<=[\w)\]'\"])\s*}",";}",s)
    s=re.sub(r"\breturn}","return;}",s)
    return s

def split_decl(s):
    """var a=1,b=2;  ->  var a=1; var b=2;   (C# forbids multiple implicitly-typed declarators)"""
    out=[];i=0;pat=re.compile(r'(?<![\w.])var ')
    while True:
        m=pat.search(s,i)
        if not m: out.append(s[i:]);break
        out.append(s[i:m.start()]); j=m.end()
        if s[:m.start()].rstrip().endswith('('): out.append('var ');i=j;continue
        d=0;parts=[];st=j;k=j;instr=None
        while k<len(s):
            ch=s[k]
            if instr:
                if ch=='\\':k+=2;continue
                if ch==instr:instr=None
            elif ch=='"':instr='"'
            elif ch in '([{':d+=1
            elif ch in ')]}':
                if d==0:break
                d-=1
            elif ch==',' and d==0: parts.append(s[st:k]);st=k+1
            elif ch==';' and d==0: break
            k+=1
        parts.append(s[st:k])
        out.append('; '.join('var '+p.strip() for p in parts) if len(parts)>1 else 'var '+parts[0]); i=k
    return ''.join(out)
def conv(src):
    out=[];i=0
    for m in STR.finditer(src):
        out.append(code(src[i:m.start()])); t=m.group(0)
        out.append('"'+t[1:-1].replace('"','\\"')+'"'); i=m.end()
    out.append(code(src[i:]))
    s=''.join(out)
    s=re.sub(r";\s*;",";",s)
    return split_decl(s)
if __name__=='__main__':
    print(conv(open(sys.argv[1]).read()))
