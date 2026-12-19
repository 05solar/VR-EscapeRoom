"""Generate the Korean course report and quick manual from game captures.
Run Tools/guide_fonts.py first. Supply --name and --number for the covers.
"""
import argparse
from pathlib import Path
from reportlab.pdfgen import canvas
from reportlab.lib.pagesizes import A4
from reportlab.lib.colors import HexColor
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib.utils import ImageReader
args=argparse.ArgumentParser()
args.add_argument('--name',required=True)
args.add_argument('--number',default='')
author=args.parse_args()
root=Path(__file__).resolve().parents[1]
out=root/'Docs'/'Submission'
out.mkdir(parents=True,exist_ok=True)
W,H=A4
for f,w in zip('RMBE',['Regular','SemiBold','Bold','ExtraBold']):
    pdfmetrics.registerFont(TTFont(f,str(root/'Logs'/'GuideFonts'/(w+'.ttf'))))
navy='#10252C'; muted='#4C6369'; ink='#172B31'; mint='#17665E'; pale='#E4F1EC'
paper='#FAFAF7'; rule='#CCDAD6'; white='#FFFFFF'; amber='#F0B95B'; sky='#9FDFCF'
def col(v):return HexColor(v)
def rect(x,y,w,h,v):
    c.setFillColor(col(v));c.rect(x,H-y-h,w,h,fill=1,stroke=0)
def tx(x,y,s,z=11,f='R',color=ink,right=False,width=None):
    if width:
        while pdfmetrics.stringWidth(s,f,z)>width and z>8:z-=.25
    span=pdfmetrics.stringWidth(s,f,z)
    if not right and x+span>W-23:raise ValueError((s,x+span))
    c.setFillColor(col(color));c.setFont(f,z)
    (c.drawRightString if right else c.drawString)(x,H-y-z*.82,s)
def prose(x,y,s,w=509,z=11.6,dy=18,color=ink):
    line=''
    for part in s.split(' '):
        s1=(line+' '+part).strip()
        if line and pdfmetrics.stringWidth(s1,'R',z)>w:
            tx(x,y,line,z,'R',color);line=part;y+=dy
        else:line=s1
    if line:tx(x,y,line,z,'R',color)
    return y+dy
def pic(id,x,y,w,h=None):
    path=(out/'Figures'/(id+'.png')) if '/' not in id else (root/'Docs'/(id+'.png'))
    im=ImageReader(str(path));iw,ih=im.getSize()
    if h is None:h=w*ih/iw
    scale=max(w/iw,h/ih)
    c.saveState()
    clip=c.beginPath();clip.rect(x,H-y-h,w,h);c.clipPath(clip,stroke=0)
    c.drawImage(im,x+(w-scale*iw)/2,H-y-(h+scale*ih)/2,scale*iw,scale*ih)
    c.restoreState()
def sec(y,s,x=42):
    tx(x,y,s,16.5,'B',mint)
def cap(x,y,s,width=511):
    tx(x,y,s,9.6,'M',muted,width=width)
def pair(y,left,right,labels,h=139):
    for n,img in enumerate([left,right]):
        x=42+n*264
        pic(img,x,y,247,h);cap(x,y+h+9,labels[n],247)
def row(y,head,desc,ht=58,width=129):
    rect(42,y,511,.7,rule)
    tx(43,y+13,head,11.7,'B',mint,width=width-10)
    end=prose(42+width,y+12,desc,511-width,11.1,16.1)
    if end>y+ht+3:raise ValueError((head,end,y+ht))
    return y+ht
def banner(y,head,desc,h=77):
    rect(42,y,511,h,pale);rect(42,y,3,h,mint)
    tx(57,y+12,head,12.1,'B',mint)
    end=prose(57,y+32,desc,480,10.8,16,ink)
    if end>y+h:raise ValueError((head,end,y+h))
def page(index,topic,title,summary):
    c.showPage();c.bookmarkPage(str(index));c.addOutlineEntry(title,str(index))
    rect(0,0,W,H,paper);rect(42,37,11,11,mint)
    tx(61,37,topic,10.6,'B',mint)
    tx(553,37,'방탈출   /   '+kind,10.3,'M',muted,True)
    rect(42,62,511,.8,rule)
    tx(42,85,title,26.5,'E',navy,width=511)
    end=prose(42,129,summary,510,11.8,18,muted)
    if end>180:raise ValueError(summary)
    rect(42,790,511,.7,rule)
    tx(42,802,'게임 및 혼합현실     /     VR 방탈출 게임 만들기',9.2,'M',muted)
    tx(553,802,f'{index:02}    /    {total:02}',9.5,'B',mint,True)
def cover(name,count,image,tag,desc):
    global c,kind,total
    kind=name;total=count
    c=canvas.Canvas(str(out/('방탈출_'+name+'.pdf')),pagesize=A4,pageCompression=1)
    c.setAuthor(author.name);c.setTitle('방탈출 | '+kind)
    c.bookmarkPage('1');c.addOutlineEntry('방탈출  /  '+kind,'1')
    rect(0,0,W,H,navy)
    tx(42,41,'게임 및 혼합현실    /    개인과제',12,'M',sky)
    tx(553,41,'UNITY   /   OPENXR',10,'B',sky,True)
    tx(39,103,'방탈출',60,'E',white)
    tx(43,185,tag,20,'B',amber)
    pic(image,0,238,W,327)
    rect(42,587,47,3,amber)
    prose(42,608,desc,503,13.7,21,white)
    tx(42,711,'이름',11,'B',sky)
    tx(42,738,author.name,19,'B',white)
    tx(288,711,'학번',11,'B',sky)
    if author.number:tx(288,738,author.number,19,'B',white)
    else:
        c.acroForm.textfield(name='student_number',tooltip='Student ID',x=288,y=H-769,width=255,height=36,
            textColor=col(navy),fillColor=col('#EAF5F2'),borderWidth=0,fontName='Helvetica',fontSize=17,maxlen=24)
    rect(42,780,511,.65,'#4A6A70')
    tx(42,798,'VR 방탈출 게임 만들기',10,'M',sky)
    tx(553,798,'01    /    '+f'{total:02}',10,'B',sky,True)

cover('보고서',8,'StageAlley','게임 설계 및 구현 보고서',
      '편의점 불빛을 따라 걷던 주인공이 낯선 집에서 눈을 뜬다. 남은 시간은 15분. 퍼즐을 풀어 현관을 열거나, 지하 운반기를 복구해 집을 빠져나간다.')
page(2,'A     /     씬 구성','게임 진행에 따라 바뀌는 다섯 씬',
     '시작할 때 다섯 씬의 진입점을 준비하고, 플레이 중에는 현재 씬의 공간만 활성화한다. 각 씬의 단계와 시작 위치는 Unity 에디터의 RoomStage에서 지정한다.')
for i,(name,snap,detail) in enumerate([
    ('MainMenu','StageMain','새 게임을 시작하면 Home으로 이동한다. 이어하기는 저장된 단계로, 엔딩 다시보기는 Ending으로 연결된다.'),
    ('Home','StageHome','뉴스를 본 뒤 욕실 거울에서 캐릭터를 고른다. 현관을 열고 문턱을 지나면 골목으로 이동한다.'),
    ('Alley','StageAlley','편의점 방향으로 걸어 지정 지점을 지나면 납치 장면이 시작된다. 장면이 끝나면 저택으로 옮겨진다.'),
    ('EscapeRoom','StageEscape','TV 안내가 끝나면 15분이 주어진다. 열린 출구를 통과하거나 시간이 끝나면 결말 씬으로 전환한다.'),
    ('Ending','StageResult','성공 또는 실패 연출과 결과를 보여 준다. 다시 도전하면 저택으로, 메인으로 돌아가면 시작 화면으로 이동한다.')]):
    y=181+i*99
    pic(snap,42,y,151,85)
    tx(211,y+4,f'{i+1:02}   {name}',14,'B',mint)
    prose(211,y+29,detail,337,11.1,17)
banner(690,'씬 전환 구현','MainMenu에서 나머지 네 씬을 LoadSceneAsync의 Additive 모드로 불러온다. 게임 단계에 맞춰 SetActiveScene으로 활성 씬을 바꾸고 공간을 그 씬의 루트 아래에 생성한다. 플레이어와 UI, OpenXR 세션은 유지한다.',86)
page(3,'B     /     상호작용','가리켜서 열고, 손을 뻗어 누르기',
     '멀리서 장치를 고르는 동작과 장치 안의 작은 부품을 다루는 동작을 구분했다. 손을 뻗어 조작하는 단계에서는 광선으로 정답을 누를 수 없다.')
pair(183,'StageHome','StageCast',['욕실 거울을 선택하는 장면','캐릭터의 능력을 비교하는 화면'])
sec(365,'Ray   /   물건과 메뉴 선택')
prose(42,394,'컨트롤러가 가리키는 방향으로 광선을 쏜다. 물건 가까이에서 A를 누르면 해당 물건을 조사하고, 메뉴에서는 포인터가 닿은 항목을 선택한다. 왼손을 도구 손으로 지정하면 선택 버튼은 X다.')
pair(463,'VRSeal','VRStitch',['침실 서랍장  /  밀랍 봉인의 무늬 맞추기','옷방 서랍장  /  핀을 이어 집 완성하기'],159)
sec(661,'Poke   /   버튼 접촉 판정')
prose(42,689,'컨트롤러 앞쪽의 끝점을 장치의 좌표로 변환해 버튼의 폭과 높이, 눌리는 깊이를 검사한다. 한 번 누른 뒤에는 손을 뒤로 빼야 다시 입력된다. 같은 무늬를 세 쌍 찾으면 배터리, 여덟 선을 한 번씩 이으면 운반기용 띠를 얻는다.')
cap(42,760,'구현 파일    XRControls.cs   ·   Hardware.cs   ·   DirectPuzzle.cs   ·   WorkshopPuzzles.cs')
page(4,'B     /     상호작용','부품을 직접 옮겨 맞추는 Grab',
     'VR에서는 조립할 부품을 손 가까이에서 잡아 홈으로 옮긴다. PC에서는 같은 장치와 보상 규칙을 사용하며 부품을 클릭해 장착한다.')
pair(182,'VRClock','VRLift',['새 자명종  /  배터리를 집어 올리는 중','지하 운반기  /  세 부품을 넣기 전'],163)
sec(388,'잡기부터 설치까지')
row(421,'01   집기','컨트롤러의 끝점을 부품 가까이 옮기고 그립을 누른다. 약 5.6cm 안에 있는 가장 가까운 부품을 선택한다.',55,108)
row(476,'02   옮기기','잡은 지점과 부품 중심의 차이를 유지한 채 손을 따라 움직인다. 각 부품은 자신의 홈에만 들어간다.',55,108)
row(531,'03   놓기','맞는 홈에서 그립을 놓으면 가방에서 설치 상태로 바뀌고 삽입 동작이 재생된다. 엉뚱한 곳에 놓거나 추적을 잃으면 원위치로 돌아간다.',59,108)
sec(614,'퍼즐에서의 역할')
prose(42,644,'거실에서는 배터리와 태엽축, 황동 분침을 끼워 새 자명종을 복구한다. 여기서 얻은 새 부리 열쇠를 다락 금고에 넣어 첫 잠금을 푼다. 지하에서는 회전륜과 띠, 쇠발을 조립한 다음 아홉 개 창을 직접 눌러 회로를 완성한다.')
cap(42,735,'구현 파일    DirectPuzzle.cs   ·   DeviceView.cs   ·   Mechanisms.cs   ·   Panels.cs')
cap(42,754,'VR 조작 화면은 Unity OpenXR 모의 환경에서 중앙 카메라로 캡처했다.')
page(5,'C     /     상호작용 UI','메뉴에서 엔딩 다시보기까지',
     '처음에는 캐릭터와 조작 방식을 선택하고, 탐색 중에는 가방에서 얻은 물건과 이미 사용한 부품을 구분한다. 결과 화면에서 재도전하거나 메인으로 돌아갈 수 있다.')
pair(182,'StageMain','VRSettings',['메인 화면  /  새 게임과 엔딩 다시보기','설정  /  VR 이동과 회전 방법 변경'])
row(366,'시작 화면','저장된 회차가 있으면 이어하기가 나타난다. 새 게임을 선택하면 기존 진행 기록을 덮어쓸지 묻는다.',55)
row(421,'공간 UI','PC에서는 화면 위에 UI를 표시한다. VR에서는 메뉴를 열 때 패널을 공간에 고정하고 컨트롤러 방향으로 항목을 선택한다.',59)
pair(496,'Bag','GalleryList',['가방  /  아이템을 골라 살펴보기','엔딩 다시보기  /  테스트 회차로 채운 목록'])
prose(42,673,'진행 기록과 엔딩 기록을 각각 spring.json과 endings.json으로 관리한다. 다시보기에서는 회차 사본으로 컷씬을 재생하므로 현재 진행 중인 게임에 영향을 주지 않는다. 같은 범인 검거 엔딩도 어느 출구를 통과했는지에 따라 구분한다.')
cap(42,756,'구현 파일    Display.cs   ·   Options.cs   ·   EndingGallery.cs   ·   Puzzles.cs')
page(6,'D     /     외부 에셋','지하 작업실의 가구를 장치로 활용하기',
     '지하실에는 부품을 수리하던 작업장처럼 보이도록 철제 가구를 배치했다. 책상의 서랍과 받침판을 분리해 플레이어가 직접 여닫을 수 있도록 했다.')
pic('Basement',42,178,511,258)
cap(42,446,'지하 작업실  /  책상과 공구, 조명, 선반이 있는 탐색 공간')
sec(487,'사용 모델과 출처')
for i,(name,credit,note) in enumerate([
    ('metal_office_desk','Ulan Cabanilla','서랍과 받침판에 각각 이동 거리와 선택 영역을 지정했다.'),
    ('steel_frame_shelves_01','James Ray Cock','선반의 위치와 크기를 방의 벽면과 수납 공간에 맞췄다.'),
    ('metal_tool_chest','Yann Kervran, John Hutcheson','작업대 위에 배치해 공구가 모이는 위치를 드러냈다.')]):
    y=524+i*57
    rect(42,y,511,.6,rule)
    tx(42,y+10,name,11.7,'B',mint)
    tx(42,y+29,credit,9.4,'M',muted)
    prose(225,y+12,note,323,10.8,15.5)
    c.linkURL('https://polyhaven.com/a/'+name,(42,H-y-47,213,H-y-6),relative=0)
banner(698,'Poly Haven   /   CC0 1.0','모델 이름을 누르면 원본 페이지를 열 수 있다. 전체 출처와 라이선스는 ASSETS.md에 정리했다. 지하실의 모델 배치와 서랍 움직임은 Cellar.cs와 Storage.cs에서 확인할 수 있다.',78)
page(7,'E     /     자체 제작 오브젝트','큐브 13개로 조립한 거실 서랍장',
     '현관과 TV 사이의 3단 서랍장은 Unity 기본 큐브 13개로 직접 제작했다. AI의 도움으로 작성한 C# 에디터 스크립트가 각 큐브의 위치와 크기를 지정하고 조립 과정을 단계별로 저장한다.')
for i,(name,desc) in enumerate([('04','01   몸체와 뒷판'),('10','02   세 단의 서랍'),('13','03   손잡이 부착')]):
    x=42+i*174
    pic('Dresser/'+name,x,183,163,122)
    cap(x,316,desc,163)
sec(363,'세 칸을 따로 움직이는 구조')
prose(42,394,'몸체와 칸막이, 상판에 7개, 서랍에 3개, 손잡이에 3개를 썼다. 각 서랍과 손잡이를 같은 부모 아래에 두고, 선택한 칸만 앞쪽으로 0.31m 나오게 했다. 이동 시작과 끝에서 속도를 완만하게 바꿔 자연스럽게 열리고 닫히도록 했다.')
pair(477,'Dresser/CubeHome','Dresser/CubeOpen',['닫힌 상태  /  거실 현관과 TV 사이','열린 상태  /  칸마다 독립적으로 조작'])
banner(672,'Unity에서 확인하는 방법','Assets/Workshop/BlockDresser.unity에서 큐브를 개별 편집할 수 있다. 실제 게임은 BlockDresser.prefab을 불러오고 Furniture.cs에서 서랍별 동작을 연결한다. 별첨 제작 기록에는 조립 단계별 캡처를 담았다.',93)
page(8,'검증     /     플레이 흐름','성공과 실패를 가르는 조건',
     '현관은 열쇠를 찾는 경로이고 지하는 운반기를 작동시키는 경로다. 출구를 열고 직접 문턱을 넘어야 탈출로 판정한다. 남은 시간이 0이 되면 시간 초과가 우선한다.')
pair(182,'StageEnd','StageResult',['현관 탈출 연출  /  길을 따라 달리는 주인공','결과 화면  /  소요 시간과 다음 행동 선택'])
row(365,'현관 경로','배터리, 태엽축, 황동 분침으로 자명종을 복구한다. 새 부리 열쇠로 다락 금고를 연 뒤 현관 열쇠를 획득한다.',56)
row(421,'지하 경로','계단문을 열고 8분이 걸리는 운반기를 먼저 가동한다. 부품을 조립하고 창문 회로를 복구한 뒤 운반문으로 나간다.',57)
row(478,'결말 분기','탈출할 때 부순 가구가 15개 이상이면 파괴왕이 된다. 그보다 적고 녹음테이프나 방송 메모 기록이 있으면 범인 검거로 이어진다.',60)
sec(558,'실행 확인')
prose(42,591,'Windows 빌드에서 다섯 씬이 순서대로 활성화되는지, 공간이 해당 씬에 속하는지 검사했다. 정상 탈출, 시간 초과, 재도전, 메인 복귀를 확인했다. PC 퍼즐, 가구 파괴와 엔딩 다시보기 검사도 통과했다.')
prose(42,659,'OpenXR 모의 환경에서는 가상 Touch 컨트롤러로 41개 검사를 통과했다. 그립으로 부품을 옮기기, 잘못 놓기, 추적 상실 때 복귀, 왼손으로 핀 누르기를 확인했다. 실제 기기에서의 팔 길이와 손의 도달 범위는 별도 확인이 필요하다.')
cap(42,753,'실행 환경    Unity 6000.6.2f1   /   Windows 64비트   /   Direct3D 11   /   OpenXR')
c.save()

cover('매뉴얼',3,'StageEscape','플레이 매뉴얼',
      '거울에서 내 모습을 고르고, 낯선 집에서 단서를 모으세요. TV 안내가 끝나면 15분이 주어집니다. 현관이나 지하 운반문을 열고 밖으로 나가면 성공입니다.')
page(2,'01     /     시작과 조작','처음 시작할 때',
     'PC에서는 PC 실행.cmd를 여세요. VR에서는 Quest Link와 컨트롤러를 먼저 연결하고 VR 실행.cmd를 여세요. 메인 화면에서 새 게임을 선택합니다.')
pair(174,'StageHome','StageCast',['01   뉴스를 본 뒤 욕실 거울을 선택하세요.','02   화살표로 인물을 바꾸고 선택을 확정하세요.'])
prose(42,354,'현관을 나가 편의점 불빛을 향해 걸으세요. 낯선 집에서 TV 안내가 끝나면 방 안을 조사할 수 있습니다. 파란 테두리가 보이는 물건을 가리켜 수집하세요.')
sec(413,'자주 쓰는 조작')
rect(42,447,511,32,navy)
for x,s in [(54,'동작'),(185,'Quest 기본 설정'),(411,'PC')]:tx(x,456,s,11.3,'B',white)
for i,(a,b,d) in enumerate([
    ('이동과 회전','오른손 스틱 이동 · 왼손 스틱 회전','WASD · 마우스'),
    ('물건 조사와 선택','가리키고 A','X 또는 왼쪽 클릭'),
    ('가방 열기와 닫기','Y','E 또는 Tab'),
    ('도구 넣기','X','Q'),
    ('웅크리기','오른손 스틱 누르기','C 또는 Ctrl'),
    ('메뉴와 뒤로 가기','B','Esc'),
    ('영상 건너뛰기','B를 1초간 누르기','Space를 1초간 누르기')]):
    y=479+i*31
    if i%2==0:rect(42,y,511,31,pale)
    for x,s,w in [(54,a,126),(185,b,221),(411,d,138)]:tx(x,y+10,s,10.6,'M',ink,width=w)
prose(42,717,'기본 이동은 홀로포트입니다. 오른손 스틱을 밀면 캐릭터가 먼저 걷고, 놓으면 그 위치로 이동합니다. 놓기 전에 B를 누르면 취소됩니다. 왼손을 도구 손으로 바꾸면 선택은 X, 닫기는 Y입니다.',510,10.9,16.3)
page(3,'02     /     퍼즐과 탈출','어떻게 만져야 할까요?',
     '장치를 가리키고 A를 누르세요. 판이 손이 닿는 곳에 나타나면 손을 뻗어 직접 조작합니다. PC에서는 버튼이나 부품을 마우스로 클릭하세요.')
for n,(img,label,text) in enumerate([
    ('VRSeal','Poke   /   끝점으로 누르기','침실의 밀랍 봉인을 직접 누르세요. 손을 뒤로 뺀 다음 다른 봉인을 눌러 같은 무늬를 찾습니다. 옷방의 실과 핀도 같은 방법으로 이어 보세요.'),
    ('VRClock','Grab   /   그립으로 옮기기','새 자명종의 파란 부품에 끝점을 대고 옆 그립을 쥐세요. 맞는 홈으로 옮겨 초록색 안내가 뜨면 놓으세요. 잘못 놓아도 다시 잡을 수 있습니다.'),
    ('VRRelay','지하 운반기   /   두 동작 함께 쓰기','먼저 시작을 누르세요. 가동에 8분이 걸립니다. 회전륜과 띠, 쇠발을 잡아 끼운 뒤 창을 직접 눌러 불을 밝히고 붉은 문까지 길을 이으세요.')]):
    y=182+n*145
    pic(img,42,y,186,127)
    tx(250,y+8,label,14,'B',mint)
    prose(250,y+39,text,298,11.3,18)
banner(627,'출구를 열었다면 문밖까지 이동하세요.','현관으로 나가려면 다락 금고에서 현관 열쇠를 찾으세요. 지하로 나가려면 운반기 조립과 회로 복구를 마친 뒤 타이머가 끝나면 손잡이를 누르세요.',78)
prose(42,726,'장치는 B로 닫습니다. 판의 위치가 불편하면 정면을 보고 다시 여세요. 도달한 엔딩은 메인 화면의 엔딩 다시보기에서 다시 볼 수 있습니다.',510,10.8,16)
c.save()

