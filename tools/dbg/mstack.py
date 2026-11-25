# gdb -batch -p PID -ex "source tools/dbg/mstack.py" : all threads, managed frames resolved via mono_pmip
import gdb
gdb.execute('set pagination off')
for th in gdb.selected_inferior().threads():
    th.switch(); f=gdb.newest_frame(); out=[]; i=0
    while f and i<40:
        n=f.name()
        if not n:
            try: n='M:'+gdb.parse_and_eval('(char*)mono_pmip((void*)%d)'%f.pc()).string()
            except Exception: n='?'
        out.append(n[:120]); f=f.older(); i+=1
    print('TH',th.num,th.name,'::',' <- '.join(out))
