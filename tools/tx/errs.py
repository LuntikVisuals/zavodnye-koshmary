import re,subprocess,sys
# compile check with context snippets: errs.py [maxN]
out=subprocess.run(['bash','/workspace/ww-native/tools/qc.sh'],capture_output=True,text=True).stdout
lines=[l for l in out.splitlines() if 'error' in l]
N=int(sys.argv[1]) if len(sys.argv)>1 else 40
print(len(lines),'errors')
cache={}
for l in lines[:N]:
    m=re.match(r'(.*?)\((\d+),(\d+)\): error (\w+): (.*)',l)
    if not m: print(l);continue
    f,ln,col,code,msg=m.groups();p=f if f.startswith('/') else ('/workspace/ww-native/'+f if f.startswith('Assets') else '/workspace/ww-native/Assets/Scripts/'+f)
    if not p.endswith('.cs'): print(l);continue
    try:
        if p not in cache: cache[p]=open(p).read().split('\n')
        s=cache[p][int(ln)-1];c=int(col)-1
        print(f"{f.split('/')[-1]}:{ln}:{col} {code} {msg[:110]}\n    …{s[max(0,c-70):c]}⟦{s[c:c+50]}…")
    except Exception as e: print(l)
