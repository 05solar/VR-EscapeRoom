from pathlib import Path
import re
from reportlab.pdfgen.canvas import Canvas
from reportlab.lib.pagesizes import A4
from reportlab.lib.colors import HexColor
from reportlab.pdfbase import pdfmetrics as fm
from reportlab.pdfbase.ttfonts import TTFont
from PIL import Image
import guide_fonts
# Run from project root after the Unity -checkRoom capture pass.
for face,style in [('M','Regular'),('B','Bold'),('H','ExtraBold'),('S','SemiBold')]:
    fm.registerFont(TTFont(face,'Logs/GuideFonts/'+style+'.ttf'))
md=Path('PUZZLES.md').read_text('utf-8-sig')
pages=re.split('^### ',md.split('## 엔딩 5종')[0],flags=re.M)
assert len(pages)==17
screens="Casting1 Books0 CandleSeated AlarmDetail Books1 Film2 Symbols Combination Casting5 Casting6 Casting7 Relay AudioLock LakeAwake ScaleA Recorder".split()
W,H=A4
c=Canvas('PUZZLES.pdf',pagesize=A4,pageCompression=1)
c.setTitle('방탈출   |   퍼즐 풀이와 엔딩 공략')
c.setAuthor('방탈출')
ink='#152f31'; rust='#a24325'; teal='#11605b'; gray='#4a6264'; pale='#e2efeb'; hair='#c7d4d1'
def box(x,t,w,h,color):
    c.setFillColor(HexColor(color));c.rect(x,H-t-h,w,h,fill=1,stroke=0)
def txt(x,t,s,size=10,f='M',color=ink,right=False):
    assert all(ord(ch) in fm.getFont(f).face.charWidths for ch in s), ascii(s)
    if size>=18:f='H'
    length=fm.stringWidth(s,f,size)
    assert 0<=t<=H and (x-length>=0 if right else x+length<=W), (s,x,t,length)
    c.setFillColor(HexColor(color));c.setFont(f,size)
    (c.drawRightString if right else c.drawString)(x,H-t,s)
def wrap(x,t,s,w,size=10,f='M',color=ink,dy=15):
    line=''
    for word in s.split():
        nl=(line+' '+word).strip()
        if fm.stringWidth(nl,f,size)>w and line:
            txt(x,t,line,size,f,color);t+=dy;line=word
        else:line=nl
    txt(x,t,line,size,f,color);return t+dy
def head(n,chapter):
    box(0,0,W,6,teal)
    txt(37,36,'방탈출     /     '+chapter,12,'B',teal)
    txt(W-37,36,'ESCAPE ROOM     /     '+str(n).zfill(2),9,'B',gray,True)
    for y in (50,790):box(37,y,W-74,.8,hair)
    txt(37,811,'퍼즐 풀이와 엔딩 공략    ·    정답 및 엔딩 포함',9,'M',gray)
    txt(W-37,811,f'{n}   /   21',9,'B',teal,True)
def bookmark(name,title,top):
    c.bookmarkHorizontalAbsolute(name,H-top)
    c.addOutlineEntry(title,name)
def shot(name,x,t,w,h,zoom=1):
    src='Logs/'+name+'.png'
    with Image.open(src) as im:r=im.width/im.height
    width=max(w,r*h)*zoom
    c.saveState()
    p=c.beginPath();p.rect(x,H-t-h,w,h);c.clipPath(p,stroke=0)
    c.drawImage(src,x+(w-width)/2,H-t-h/2-width/r/2,width,width/r)
    c.restoreState()
def link(key,x,y,w,h):
    c.linkRect('',key,(x,H-y-h,x+w,H-y),relative=0,thickness=0)

head(1,'진행 경로')
bookmark('home','진행 경로와 조작',0)
shot('Alley',37,66,W-74,127)
txt(37,237,'퍼즐 풀이와 엔딩 공략',30,'B')
txt(W-37,235,'20쪽   사진으로 찾는 단서',11,'B',teal,True)
link('objects',420,207,138,36)
txt(38,262,'제한 시간 15분    /    출구 2곳    /    퍼즐 16개    /    엔딩 5종',14,'M',teal)
txt(38,284,'정답과 결말이 포함된다. 아래 번호는 공략 순서다. 복도에는 쪽지 한 장이 있다.',12,'M',rust)
data=re.findall(r'^- \*\*(.+?)\*\* (.+)$',pages[0],re.M)
y=318
for title,body in data:
    txt(37,y,title,14,'B',teal)
    y=wrap(111,y,body,445,11.2,dy=15)+9
txt(37,y+11,'조작과 판정',18,'B');y+=37
for rule in re.findall(r'^- (?!\*)(.+)$',pages[0],re.M):
    box(38,y-6,4,4,rust)
    y=wrap(52,y,rule,503,10.9,dy=15)+6
assert y<735,y
for i,(key,title) in enumerate([('ends','02   엔딩 조건'),('p01','03   현관'),('p08','06   지하'),('p13','09   증거'),('film1','14   컷씬')]):
    x=37+i*105
    box(x,740,100,35,pale);txt(x+11,762,title,12,'B',teal);link(key,x,740,100,35)
c.showPage()
head(2,'엔딩을 고르는 법')
bookmark('ends','엔딩 5종과 달성 방법',0)
txt(37,96,'엔딩 5종과 달성 방법',23)
part=md.split('## 엔딩 5종과 달성 방법')[1].split('## 결말에서')[0].strip()
wrap(37,125,part.split('\n')[0],W-74,11.45,dy=16.8)
rows=[row.strip('|').split(' | ') for row in part.splitlines() if row.startswith('| ')]
assert len(rows)==6
for i,row in enumerate(rows):
    top=180+i*39
    if not i or i%2==0:box(37,top,W-74,39,teal if not i else pale)
    for j,(x,s) in enumerate(zip([46,161,249,313,389],row)):
        txt(x,top+24,s.strip(),11.25,'M','#ffffff' if not i else teal if not j else ink)
    if i:link('film'+str(i),37,top,W-74,39)
txt(37,466,'대신 지하로 나가려면',18,'B',teal)
y=wrap(37,491,part.split('####')[1].strip().split('\n')[-1],W-74,11.45,dy=16.8)
txt(37,y+21,'증거 판정에서 주의할 점',18,'B',teal)
y+=49
for title,body in re.findall(r'^- \*\*(.+?)\*\* (.+)$',part,re.M):
    txt(37,y,title,13,'B',rust)
    y=wrap(109,y,body,446,11.4,dy=16)+12
assert y<787,y
c.showPage()
for i,part in enumerate(pages[1:]):
    if i%2==0:head(3+i//2,['현관 경로','현관 경로','현관 경로','현관과 지하 경로','지하 경로','지하 경로','추가 기록','추가 기록'][i//2])
    y=71+365*(i%2)
    title=part.splitlines()[0].strip()
    num,title=title.split(' | ')
    bookmark('p'+num,num+'   '+title,y-17)
    d=dict(re.findall(r'^- \*\*(.+?)\*\* (.+)$',part,re.M))
    txt(37,y+18,num,19,'B',rust);txt(78,y+18,title,18,'B')
    txt(37,y+46,'위치',12,'B',teal);end=wrap(78,y+46,d['위치'],W-115,11.5,color=gray)
    assert end<=y+79
    shot(screens[i],37,y+79,203,152,1.09)
    if num in ('02','05'):
        txt(W-37,y+17,'단계별 화면 보기    /    21쪽',10.3,'B',teal,True)
        link('popup',W-186,y,149,25)
    t=y+89
    for key in ['원리','풀이']:
        txt(256,t,key,12,'B',teal)
        t=wrap(287,t,d[key],W-324,11.25,dy=15.7)+9
    if t-25>y+237: print('long',num,t-y)
    assert t-25<y+247
    box(37,y+250,W-74,34,pale)
    txt(48,y+271,'정답',12,'B',teal)
    txt(89,y+272,d['정답'],15,'B',ink)
    txt(48,y+307,'보상',12,'B',rust)
    end=wrap(89,y+307,d['보상'],W-129,11.2,dy=15)
    assert end<=y+344
    if i%2==0:box(37,y+345,W-74,.7,hair)
    else:c.showPage()
head(11,'결말에서 보이는 장면')
bookmark('scenes','출구와 신고 장면',0)
txt(37,96,'탈출 후에 무슨 일이 일어났나',24)
part=md.split('## 결말에서 보이는 장면')[1].split('## 단서가')[0].strip()
entries=re.findall(r'^- \*\*(.+?)\*\* (.+)$',part,re.M)
assert len(entries)==8
for i,(title,body) in enumerate(entries):
    x=37+265*(i%2); y=120+i//2*145
    box(x,y,255,129,pale if i<4 else '#f5eee3')
    txt(x+14,y+28,title,16,'B',teal if i<4 else rust)
    bottom=wrap(x+14,y+54,body,225,11.65,dy=16.5)
    assert bottom<=y+135
wrap(37,729,part.split('\n')[-1],W-74,11.45,dy=16.8)
c.showPage()
head(12,'사건 기록')
bookmark('case','단서가 가리키는 사건',0)
txt(37,95,'302호 연구실의 졸업 작품',24)
shot('Plea1',37,118,521,251,1.06)
part=md.split('## 단서가 가리키는 사건')[1].split('## 파괴왕')[0].strip()
y=wrap(37,401,part.split('\n')[0],W-74,11.8,dy=16)+12
for title,body in re.findall(r'^- \*\*(.+?)\*\* (.+)$',part,re.M):
    txt(37,y,title,14,'B',teal)
    y=wrap(119,y,body,436,11.6,dy=16)+12
assert y<635,y
shot('AudioLock',37,629,252,130,1.1)
shot('Escape2_1_Report',305,629,252,130)
txt(37,779,'기록 서랍의 시연 녹음',11,'M',gray)
txt(305,779,'집 TV에 나온 검거 보도',11,'M',gray)
c.showPage()
head(13,'특별 엔딩')
bookmark('demolition','파괴왕 달성 방법',0)
txt(37,95,'파괴왕 달성 조건과 캐릭터별 대사',20)
txt(W-37,92,'19쪽   타격 횟수',10,'S',teal,True);link('hits',467,65,91,36)
part=md.split('## 파괴왕 달성 조건과 캐릭터별 대사')[1].split('## 엔딩별 컷씬')[0].strip()
shot('Blast365',37,115,521,223)
y=wrap(37,368,part.splitlines()[0],W-74,11.8,dy=16)+14
for title,body in re.findall(r'^- \*\*(.+?)\*\* (.+)$',part,re.M):
    txt(37,y,title,13,'B',teal)
    y=wrap(132,y,body,425,11.4,dy=16)+12
assert y<603,y
shot('OneFurniture',37,605,252,129,1.33)
shot('Blast1400',305,605,252,129)
y=wrap(37,758,part.splitlines()[-1],W-74,11.2,dy=15)
assert y<=793
c.showPage()
scenes=md.split("## 엔딩별 컷씬과 공략")[1].split("## 방망이 타격과 회수")[0]
chapters=re.split(r'^### \d+\. ',scenes,flags=re.M)[1:]
assert len(chapters)==5
Path('Docs/Endings').mkdir(exist_ok=True)
for n,chapter in enumerate(chapters,1):
    name,brief=chapter.strip().split('\n\n')[:2]
    head(n+13,'엔딩별 컷씬     /     '+str(n).zfill(2))
    bookmark('film'+str(n),name+'   ·   컷씬과 조건',0)
    txt(37,91,name,24,'H')
    txt(W-37,88,'엔딩 목록으로 돌아가기',10,'S',teal,True)
    link('ends',401,64,157,37)
    box(37,111,521,58,pale)
    txt(50,136,'진입 조건',11.4,'B',teal)
    end=wrap(114,135,brief,429,11.2,'M',ink,16)
    assert end<=169,(name,brief)
    stills=re.findall(r'!\[.*?\]\(Docs/Endings/(.+?)\.jpg\)\s+\*\*(.+?)\*\* (.+)',chapter)
    assert len(stills)==4,name
    for i,(src,label,caption) in enumerate(stills):
        x=37+(i%2)*266;y=187+(i//2)*254
        dest='Docs/Endings/'+src+'.jpg'
        with Image.open('Logs/'+src+'.png') as original:
            original.convert('RGB').save(dest,'JPEG',quality=94,subsampling=0,optimize=True)
        c.drawImage(dest,x,H-y-143.45,255,143.45)
        txt(x,y+166,'0'+str(i+1),12,'B',rust)
        txt(x+24,y+166,label,12.7,'B',teal)
        end=wrap(x,y+186,caption,254,10.25,'M',ink,14)
        assert end<=y+250,(name,i,end-y)
    tip=chapter.split("**판정 팁** ")[1].strip()
    box(37,704,W-74,71,'#f7f1e8')
    txt(50,730,'판정 팁',11.2,'B',rust)
    end=wrap(104,730,tip,440,11,'M',ink,15.5)
    assert end<=779,(name,end)
    c.showPage()
head(19,'가구와 보상')
bookmark('hits','방망이 타격 횟수와 회수품',0)
txt(37,95,'방망이 타격 횟수와 회수품',23,'H')
txt(W-37,92,'13쪽   파괴왕 경로',10,'S',teal,True);link('demolition',440,65,118,35)
part=md.split('## 방망이 타격과 회수')[1].split('## 설계 참고')[0].strip()
wrap(37,125,part.splitlines()[0],W-74,11.5,dy=17)
rows=[s.strip('|').strip().split(' | ') for s in part.splitlines() if s.startswith('| ')]
assert len(rows)==14
for i,row in enumerate(rows):
    top=165+25*i
    if not i or not i%2:box(37,top,W-74,25,teal if not i else pale)
    for j,(x,s) in enumerate(zip([46,172,301,368,435,500],row)):
        txt(x,top+16.5,s,10.5,'S' if not j or not i else 'M','#ffffff' if i==0 else teal if not j else ink)
    if i:link('p'+row[0][:2],37,top,W-74,25)
y=554
for title,body in re.findall(r'^- \*\*(.+?)\*\* (.+)$',part,re.M):
    txt(38,y,title,11.6,'B',rust)
    y=wrap(112,y,body,442,11.25,dy=16.4)+17
assert y<=773,y
txt(37,770,'표에서 가구를 선택하면 해당 퍼즐의 위치와 풀이로 이동한다.',10,'S',teal)
c.showPage()
head(20,'집 안의 단서')
bookmark('objects','사진으로 찾는 단서',0)
txt(37,94,'사진으로 찾는 단서',23,'H')
txt(W-37,91,'01쪽   진행 경로',10,'S',teal,True)
link('home',435,64,123,36)
txt(37,120,'사진을 누르면 해당 퍼즐의 풀이로 이동한다. 번호는 공략 순서다.',11,'M',gray)
locations=[
    ('01','침실','접은 천과 밀랍 상자','Dressed1'),
    ('02','침실','가운데 튀어나온 붉은 책','ShelfRoom0'),
    ('03','다용도실','세탁기 위 퓨즈','Locationi세라믹 퓨즈'),
    ('04','거실','TV 옆 탁상시계','Locationshift'),
    ('05','다락','가운데 튀어나온 청록색 책','ShelfRoom1'),
    ('06','다락','책상 위 라이트박스','AtticDesk'),
    ('08','주방','붉은 띠가 있는 병','Dressed4'),
    ('09','다용도실','물레방아 모형','Dressed5'),
    ('10','옷방','반짇고리와 바늘꽂이','Dressed6'),
    ('11','지하','공구함 옆 철판','Dressed7'),
    ('15','주방','식탁 위 양팔저울','Dressed10'),
    ('16','다락','금고 옆 녹음기','Dressed11'),
]
for i,(num,room,label,src) in enumerate(locations):
    x=37+(i%3)*176.8
    y=142+(i//3)*160
    shot(src,x,y,167.5,100,1.22)
    txt(x,y+119,num,11,'B',rust)
    txt(x+22,y+119,room,11,'B',teal)
    txt(x,y+137,label,11,'M')
    link('p'+num,x,y,167.5,142)
c.showPage()
head(21,'책장 속 그림책')
bookmark('popup','두 그림책의 단계별 풀이',0)
txt(37,84,'그림이 바뀌는 순간',23,'H')
txt(37,106,'각 장면을 누르면 해당 책장의 풀이로 돌아갑니다. 칸과 거울은 왼쪽 위에서 가로로 셉니다.',10.6,'M',gray)
for col,(num,name,steps) in enumerate([
    ('02','침실   ·   책',[
        ('Books0','조각을 밀어 숲과 가지를 잇는다.'),
        ('ReadBook0','달을 떼어 새장에 난 초승달 홈에 끼운다.'),
        ('CageSeed','새장 안의 씨앗을 꺼내 날아가는 새에게 준다.'),
        ('CageFeather','오른쪽 아래로 떨어진 깃털을 집는다.')]),
    ('05','다락   ·   책',[
        ('Books1','나방을 먼저 건너편에 내려 주고 혼자 돌아온다.'),
        ('BankWarning','붉은 두 문양을 한쪽에 두고 떠날 수 없다.'),
        ('ReadBook1','모두 건너면 거울을 돌려 빛을 꺾는다.'),
        ('MoonLit','아래쪽 불 여덟 개와 오른쪽 원을 모두 밝힌다.')])
]):
    x=37+col*266
    txt(x,136,num,14,'B',rust)
    txt(x+29,136,name,14,'B',teal)
    for row,(src,caption) in enumerate(steps):
        y=147+row*159
        shot(src,x,y,254,131,1.18)
        txt(x,y+146,str(row+1),10.8,'B',rust)
        txt(x+17,y+146,caption,10.8,'M')
        link('p'+num,x,y,254,151)
c.showPage()
c.save()
import pymupdf as pdf
doc=pdf.open('PUZZLES.pdf')
assert len(doc)==21 and len(doc[19].get_links())==13
assert len(doc[20].get_links())==len(doc[20].get_images())==8
for i,page in enumerate(doc):
    text=page.get_text()
    assert '방탈출' in text and '\ufffd' not in text
    if 2<=i<=9:assert text.count('정답')==3
    if 13<=i<=17:assert len(page.get_images())==4
    assert any('Pretendard' in font[3] for font in page.get_fonts())
    page.get_pixmap(matrix=pdf.Matrix(.92,.92)).save(f'Logs/guide{i}.png')
print('PDF verified')
