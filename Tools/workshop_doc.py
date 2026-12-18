"""Build the block-by-block editor log from the camera captures and cube definitions."""
from pathlib import Path
import re, shutil
import guide_fonts
from reportlab.pdfgen.canvas import Canvas
from reportlab.lib.pagesizes import A4
from reportlab.lib.colors import HexColor
from reportlab.pdfbase import pdfmetrics as fm
from reportlab.pdfbase.ttfonts import TTFont
import pymupdf

folder=Path('Docs/Dresser')
for name in ('CubeHome','CubeOpen','CubeRemark'):
    shutil.copyfile('Logs/'+name+'.png',folder/(name+'.png'))
for style in ('Regular','SemiBold','Bold','ExtraBold'):
    fm.registerFont(TTFont(style,'Logs/GuideFonts/'+style+'.ttf'))
out=Path('Docs/Dresser.pdf')
W,H=A4
c=Canvas(str(out),pagesize=A4,pageCompression=1)
c.setTitle('마지막 태엽 | 큐브 13개로 만든 거실 서랍장')
c.setAuthor('마지막 태엽')
ink='#1a2734'; teal='#006860'; warm='#93431d'; dim='#465867'
def rect(x,y,w,h,color):
    c.setFillColor(HexColor(color));c.rect(x,H-y-h,w,h,fill=1,stroke=0)
def line(x,y,s,size=11,font='Regular',color=ink):
    assert fm.stringWidth(s,font,size)+x<=W-25,(s,x,y)
    c.setFillColor(HexColor(color));c.setFont(font,size);c.drawString(x,H-y,s)
def img(name,x,y,w,ratio):
    c.drawImage(str(folder/(name+'.png')),x,H-y-w*ratio,w,w*ratio)
def header(n,title):
    c.bookmarkPage(str(n));c.addOutlineEntry(title,str(n))
    rect(0,0,W,6,teal)
    line(36,35,'마지막 태엽     /     가구 제작 기록',10,'Bold',teal)
    line(430,35,'UNITY     6000.6.2f1',10,'Bold',dim)
    line(36,82,title,23,'ExtraBold')
    rect(36,790,523,.7,'#bac8ce')
    line(36,812,'BlockDresser     /     Unity Editor     ·     Cube',9,'SemiBold',dim)
    line(510,812,f'{n}   /   6',10,'Bold',teal)
header(1,'큐브 13개로 만든 거실 서랍장')
line(36,112,'가구 에셋을 가져오지 않고 기본 큐브로 몸체와 세 단의 서랍, 각진 손잡이를 만들었다.',11)
img('13',36,133,523,.75)
line(36,557,'작업 방식',15,'Bold',teal)
for i,s in enumerate([
'Unity 에디터에서 C# 스크립트가 큐브를 한 개씩 생성하고 위치와 크기를 지정했다.',
'각 블록을 추가한 직후 에디터 카메라로 같은 자리에서 촬영했다. 2~4쪽에는 1~12단계가,',
'이 페이지에는 마지막 손잡이를 붙인 13단계가 담겨 있다. 각 큐브는 개별 편집할 수 있다.',
'','편집  ·  Assets/Workshop/BlockDresser.unity에서 BlockDresser의 자식 오브젝트를 선택한다.',
'배치  ·  Assets/Resources/BlockDresser.prefab을 게임에서 불러온다.',
'재현  ·  Assets/Editor/CubeDresser.cs의 Build를 실행하면 원본 장면과 캡처를 다시 만든다.',
'메뉴  ·  Last Spring > Rebuild cube dresser를 사용하기 전에 직접 수정한 파일은 복사해 둔다.']):
    line(36,584+i*22,s,10.5)
c.showPage()
blocks=re.findall(r'^\s+Block\("(.+?)",(.+?)\);',Path('Assets/Editor/CubeDresser.cs').read_text('utf-8-sig'),re.M)
assert len(blocks)==13
captions=[
('바닥판','바닥에 닿도록 중심을 높이의 절반만큼 올린다.'),
('왼쪽 옆판','받침 위에 폭 0.09인 판을 세운다.'),
('오른쪽 옆판','왼쪽 판의 X 좌표만 반대로 바꾼다.'),
('뒤판','뒤쪽을 어두운 판으로 막아 깊이를 준다.'),
('아래 칸막이','두 옆판 사이에 얇은 선반을 넣는다.'),
('위 칸막이','첫 선반보다 0.285만큼 위에 놓는다.'),
('상판','옆판보다 넓고 앞으로 조금 나온 판을 덮는다.'),
('맨 아래 서랍','통짜 큐브를 넣고 양옆에 틈을 남긴다.'),
('가운데 서랍','Z축으로 -0.65° 기울이고 조금 더 내민다.'),
('맨 위 서랍','Z축으로 0.45° 기울여 줄을 살짝 어긋나게 한다.'),
('아래 손잡이','어두운 직육면체를 앞쪽에 붙인다.'),
('가운데 손잡이','왼쪽으로 치우치게 붙이고 Z축을 -2° 돌린다.'),
('위 손잡이','Z축을 1° 돌려 마지막 손잡이를 붙인다.')]
def measures(i):
    values=[v.rstrip('f') for v in blocks[i][1].split(',')]
    return ['   '.join(f'{float(a):g}' for a in values[k:k+3]) for k in [0,3]]
for p,title in enumerate(['01–04     뼈대 세우기','05–08     세 칸으로 나누기','09–12     서랍과 손잡이 달기']):
    header(p+2,title)
    line(36,109,'Transform의 로컬 좌표를 X, Y, Z 순으로 적었다. Unity 기본 큐브의 한 변은 1이다.',10.4,'Regular',dim)
    for j in range(4):
        i=p*4+j;x=36+267*(j%2);y=131+(j//2)*327
        img(f'{i+1:02}',x,y,255,.75)
        line(x,y+216,f'{i+1:02}   '+captions[i][0],13,'Bold',teal)
        line(x,y+237,captions[i][1],10)
        pos,scale=measures(i)
        rect(x,y+250,255,47,'#eef3f3')
        for k,(label,value) in enumerate([('위치',pos),('크기',scale)]):
            line(x+9,y+268+k*17,label,9,'Bold',dim);line(x+56,y+268+k*17,value,9.5)
    c.showPage()
header(5,'13     마지막 손잡이와 게임 배치')
line(36,113,'위 손잡이의 Z축을 1° 돌렸다. 완성된 모습은 1쪽에서 볼 수 있다.',11)
pos,scale=measures(12)
line(36,136,'위치     '+pos+'           크기     '+scale,10,'SemiBold',teal)
img('CubeHome',36,162,255,9/16);img('CubeOpen',303,162,255,9/16)
line(36,326,'현관과 TV 사이에 놓은 모습',10,'SemiBold',dim)
line(303,326,'X 키로 가운데 서랍을 연 모습',10,'SemiBold',dim)
line(36,357,'게임에서는 거실 좌표 (0.425, 0, 0.79)에 놓고 Y축으로 90° 돌렸다.',11)
line(36,378,'각 손잡이는 해당 서랍과 함께 움직인다. 세 칸은 각각 앞쪽으로 0.31만큼 열린다.',11)
img('CubeRemark',36,402,523,9/16)
line(36,721,'두 번째 타격부터 표시되는 안내',12,'Bold',warm)
line(36,744,'“이건 제작자가 직접 만든 서랍장이다.. 에셋과 달리 부서졌을때의 효과를 구현하지 못해 부술수가 없다..”',10)
line(36,767,'이 문구는 게임 속 농담이다. 코드에서 이 서랍장만 파손과 카운트 증가를 건너뛰게 했다.',10,'Regular',dim)
c.showPage()
header(6,'같은 서랍장을 Unity에서 조립하는 방법')
line(36,112,'아래 순서로 편집용 장면에 있는 서랍장을 빈 장면에서 다시 만들어 볼 수 있다.',11)
parts=[
('빈 부모 만들기','Hierarchy에서 Create Empty를 선택해 BlockDresser로 이름을 바꾼다.',
 'Inspector의 Transform에서 Reset을 눌러 위치와 회전은 0, 크기는 1로 맞춘다.'),
('큐브 한 개 추가하기','GameObject > 3D Object > Cube로 블록을 추가하고 BlockDresser 아래로 옮긴다.',
 'Position과 Scale에 2쪽의 바닥판 수치를 넣는다. Cube에 붙은 Box Collider는 남긴다.'),
('복제하고 수치 입력하기','선택한 블록을 Ctrl+D로 복제한다. 2~5쪽의 번호 순으로 위치와 크기를 바꾼다.',
 '왼쪽과 오른쪽 옆판은 X 좌표의 부호만 다르다. 기울기는 Rotation의 Z에 도 단위로 넣는다.'),
('세 가지 재질 적용하기','Assets/Workshop에서 Frame, Face, Handle 재질을 해당 큐브 위에 놓는다.',
 '바닥과 옆판, 칸막이, 상판에는 Frame, 서랍에는 Face, 뒤판과 손잡이에는 Handle을 쓴다.'),
('프리팹 저장하기','부모를 Project 창으로 끌어 프리팹을 만든다. 실습본은 다른 이름으로 저장한다.',
 '게임에 연결된 원본은 Assets/Resources/BlockDresser.prefab이며 13개 큐브가 들어 있다.'),
('게임에서 확인하기','거실에서 현관과 TV 사이를 본다. 위, 가운데, 아래 서랍을 각각 X 키로 열어 본다.',
 '야구방망이로 두 번 타격해 전용 문구가 뜨고 부순 가구 수가 바뀌지 않는지 확인한다.')]
for i,(title,a,b) in enumerate(parts):
    y=145+96*i
    rect(36,y,523,85,'#eff4f5' if i%2==0 else '#f8f4ef')
    line(50,y+24,str(i+1).zfill(2)+'    '+title,12.5,'Bold',teal)
    line(50,y+48,a,10.1);line(50,y+66,b,10.1)
line(36,750,'실제 제작은 Unity 에디터 자동화로 진행했다. 위 절차는 같은 구조를 손으로 재현하는 방법이다.',10,'SemiBold',dim)
c.showPage();c.save()
doc=pymupdf.open(out)
assert len(doc)==6 and sum(len(p.get_images()) for p in doc)==16
for i,p in enumerate(doc):p.get_pixmap(matrix=pymupdf.Matrix(.95,.95)).save(f'Logs/make{i}.png')
print('Dresser PDF verified')
