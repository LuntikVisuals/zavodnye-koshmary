import re,sys
exec(open('/workspace/horror-src/build.py').read().split('html=')[0].replace("import re",""))
order=parts
for name in sys.argv[1:]:
  print('########',name)
  for f in order:
    if f in('b_core.js','c_map.js','e_game.js','f_update.js','g_ai.js','h_mini.js'):continue
    L=open('/workspace/horror-src/'+f).read().split('\n')
    for i,l in enumerate(L):
      if re.search(r'(^|[^\w.$])'+name+r'\s*=\s*function|=\s*'+name+r'\s*[;,]|^function '+name+r'\(',l):
        out=l
        # include following lines until braces balanced
        depth=l.count('{')-l.count('}');j=i
        while depth>0 and j+1<len(L) and j-i<40:
          j+=1;out+='\n'+L[j];depth+=L[j].count('{')-L[j].count('}')
        print('--',f,i+1);print(out[:3500])
