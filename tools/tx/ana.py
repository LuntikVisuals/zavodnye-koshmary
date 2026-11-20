import re,sys,collections
L=open('/tmp/e.txt').read().split('\n')
c=collections.Counter();ex={}
for i in range(1,len(L)-1,2):
    m=re.search(r"CS1061 '([^']*)' does not contain a definition for '([^']*)'",L[i])
    if not m: continue
    r=re.search(r"([\w@]+)\.⟦",L[i+1]);rv=r.group(1) if r else '?'
    k=(m.group(1),rv);c[k]+=1;ex.setdefault(k,L[i].split(' ')[0]+' .'+m.group(2))
for k,v in c.most_common(int(sys.argv[1]) if len(sys.argv)>1 else 40): print(v,k[0],k[1],ex[k])
