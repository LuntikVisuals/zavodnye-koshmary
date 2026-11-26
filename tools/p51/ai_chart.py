#!/usr/bin/env python3
"""AI before/after chart from two ai_metric.js result lines. usage: ai_chart.py off.txt on.txt out.png"""
import sys,re,matplotlib;matplotlib.use('Agg');import matplotlib.pyplot as plt
def P(f):
    s=open(f).read();g=lambda k:float(re.search(re.escape(k)+r' ([\d.]+)',s).group(1))
    return {'Потеря цели и\nсразу снова погоня\n(в минуту погони)':g('flicker/chase-min'),'Смена цели\n(в минуту погони)':g('switch/chase-min'),'Туда-сюда A→B→A\nза 4 с (в минуту)':g('ABA/chase-min')},(g('escRate'),g('killRate'))
a,ea=P(sys.argv[1]);b,eb=P(sys.argv[2])
fig,ax=plt.subplots(1,2,figsize=(13,5.2),gridspec_kw={'width_ratios':[3,1.2]});fig.patch.set_facecolor('#15121a')
for x in ax: x.set_facecolor('#15121a');x.tick_params(colors='#ddd');[s.set_color('#555') for s in x.spines.values()]
k=list(a);import numpy as np;i=np.arange(len(k))
r1=ax[0].bar(i-0.2,[a[q] for q in k],0.4,color='#a04040',label='было (4.x)');r2=ax[0].bar(i+0.2,[b[q] for q in k],0.4,color='#40b070',label='стало (5.1)')
for r in list(r1)+list(r2): ax[0].text(r.get_x()+r.get_width()/2,r.get_height()+0.5,'%.1f'%r.get_height(),ha='center',color='#eee',fontsize=11)
ax[0].set_xticks(i);ax[0].set_xticklabels(k,color='#ddd');ax[0].legend(facecolor='#222',labelcolor='#eee');ax[0].set_title('ИИ охотника: метания между целями',color='#fff',fontsize=14)
ax[1].bar([0,1],[ea[0],eb[0]],color=['#a04040','#40b070']);ax[1].set_xticks([0,1]);ax[1].set_xticklabels(['было','стало'],color='#ddd');ax[1].set_ylim(0,1)
for j,v in enumerate([ea[0],eb[0]]): ax[1].text(j,v+0.02,'%.2f'%v,ha='center',color='#eee',fontsize=12)
ax[1].set_title('Доля сбежавших\n(баланс не изменился)',color='#fff',fontsize=12)
fig.text(0.01,0.01,'Боты, 30 раундов, 5 старых карт, все охотники по очереди, сложность 0–2, одинаковый seed (tools/p51/ai_metric.js)',color='#999',fontsize=9)
plt.tight_layout(rect=(0,0.04,1,1));plt.savefig(sys.argv[3],dpi=110,facecolor=fig.get_facecolor())
