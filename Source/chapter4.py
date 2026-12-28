"""Create chapter cues from the complete supplied manuscript, preserving wording."""
from pathlib import Path
import json,re
src=Path(__file__).resolve().parent
text=['']+[s.strip() for s in (src/'chapter4.txt').read_text(encoding='utf-8-sig').splitlines()]
cues=[]
def add(action,line=0,who='',words='',duration=0):
 cues.append(dict(action=action,line=line,speaker=who,text=words,duration=duration))
speakers={4:'Хура',5:'Адриан',12:'Хура',13:'Рейман',14:'Хура',16:'Адриан',21:'Хура',22:'Рейман',24:'Адриан',27:'Адриан',31:'Дракон',35:'Хура',37:'Рейман',38:'Хура',40:'Адриан',42:'Хура',43:'Рейман',45:'Рейман',47:'Хура'}
def say(*lines):
 for line in lines:
  s=text[line]
  # One existing page for Reyman's reply at the camp.
  if line==43:
   assert len(s)<=307
   add('Read',line,speakers[line],s)
   continue
  while s:
   if len(s)<=202:cut=len(s)
   else:
    ix=[m.end() for m in re.finditer(r'[.!?…] ',s[:203])]
    cut=max(ix) if ix and max(ix)>62 else s[:202].rfind(' ')
   add('Read',line,speakers.get(line,'Рассказчик'),s[:cut].strip())
   s=s[cut:].strip()
def act(name,line,seconds=0):add(name,line,duration=seconds)
act('Bridge',1);say(2,3,4,5)
act('Key',6);act('Cast',6,10);act('Cross',7,4.6)
say(8,9)
act('Cart',9);act('Haul',9,2.4);act('Dam',9);act('Repair',9,2.1)
act('Herd',9);act('Gift',9,2.6);act('Camp',10);say(10,11,12,13,14,15,16)
act('Lesson',17);act('Ash',18,2.65);act('Land',19,3.1);say(20,21,22)
act('Steel',23);act('Deflect',23,1.22);act('Cover',23);act('Roll',23,.86);say(24)
act('Lure',25);act('Throw',25);act('Brand',25,1.5)
act('Charge',26);act('Gold',26,2.2);say(27)
act('Leap',28);act('Thrust',28,1.38);act('Wave',28);act('Rift',28,1.83)
act('Fall',29,3.55);say(30,31);act('Last',32,2.9)
say(*range(33,49));act('Watch',48,3.5);act('End',48)
# The arrival and help are played, so do not reveal the outcome beforehand.
stop=text[9].index('Путники') if 'Путники' in text[9] else text[9].index('Почти у каждой')
start=next(i for i,c in enumerate(cues) if c['line']==8)
end=next(i for i,c in enumerate(cues) if c['action']=='Cart')
cues[start:end]=[dict(action='Read',line=i,speaker='Рассказчик',text=t,duration=0) for i,t in [(8,text[8]+' '+text[9].split('.')[0]+'.'),(9,text[9][text[9].index('.')+1:stop].strip())]]
data=dict(title=text[1],cues=cues,manuscript=text)
assert all(len(c['text'])<=245 for c in cues if c['line']!=43)
assert len(cues)==72 and cues[64]['text']==text[43]
(src.parent/'Assets/Resources/chapter4.json').write_text(json.dumps(data,indent=1,ensure_ascii=False))
print(len(cues),max(len(c['text']) for c in cues))
