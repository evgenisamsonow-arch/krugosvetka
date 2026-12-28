from pathlib import Path
import json,re
p=Path(__file__).resolve().parent
lines=['']+(p/'story.txt').read_text().splitlines()
lines[6]=lines[6].split('К походу парни')[1]
lines[6]='К походу парни'+lines[6]
speakers={'Р':'Рейман','Х':'Хура','А':'Адриан','Г':'Гром','Н':'Рассказчик'}
ids={**dict(enumerate('РХРХ',8)),**dict(enumerate('ХРХРХ',13)),**dict(enumerate('РРАРАРАРАХРАРАРР',19)),60:'Х',61:'Р',62:'А',67:'Г',69:'Р',71:'Г',73:'Г',75:'А',77:'Г',79:'Х',81:'Г',83:'Г',85:'Р',87:'Г',92:'Х'}
choices={73:(['Меч','Время','Страх'],1),77:(['Яма','Тень','Замок'],0),83:(['Ради золота','Нас заставили','Стоять на месте — уже проиграть'],2)}
pages=[]
for n in range(1,94):
 text=lines[n].strip().lstrip('- ').strip()
 name=speakers[ids.get(n,'Н')]
 if 37<=n<=54 and re.match(r'^(Хура|Адриан|Рейман|Незнакомец|Парни хором)-',text):name,text=text.split('-',1)
 if n==36:
  text,legend=text.split('Проходя все дальше')
  lines[37]=lines[37]
 if n in [5,35,57]:name='Кругосветка'
 def page(line,speaker,body):
  # Keep Reyman's deadline in one dialogue slot without shifting later pages.
  cap=193 if line==61 else 190
  while body:
   limit=body.rfind(' ',0,cap+1) if len(body)>cap else len(body)
   if limit<=0:limit=len(body)
   if len(body)>cap:
    stop=body.rfind('. ',70,limit)
    if stop>0:limit=stop+1
   pages.append(dict(line=line,speaker=speaker,text=body[:limit].strip(),answers=[],correct=-1))
   body=body[limit:].strip()
 page(n,name,text)
 if n==36:page(361,'Рассказчик','Проходя все дальше'+legend)
 if n in choices:pages[-1]['answers'],pages[-1]['correct']=choices[n]
(p.parent/'Assets/Resources/story.json').write_text(json.dumps({'pages':pages,'wrong':'Гром молчит. Попробуйте ответить ещё раз.'},ensure_ascii=False,indent=2))
