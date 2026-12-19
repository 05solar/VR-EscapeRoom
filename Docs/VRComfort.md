# 방탈출 VR 이동과 시선 처리

## 처음 실행할 때

**게임 설정 → VR 편의**에서 이동과 회전을 각각 바꿀 수 있다. 손과 스틱을 바꿨다면 아래 설명도 해당 손에 맞춰 읽는다.

| 원하는 동작 | 설정과 조작 |
|---|---|
| 시점을 고정하고 먼저 목적지 확인 | 기본값인 **홀로포트**에서 오른손 스틱을 민다. 바닥 원이 움직이고 72cm를 넘으면 내 캐릭터가 보인다. 놓으면 그 자리로 이동한다. |
| 목적지 취소 | 스틱을 놓기 전에 도구를 오른손에 들도록 설정했다면 **B**, 왼손이라면 **Y**를 누른 뒤 스틱을 놓는다. |
| 짧게 한 걸음씩 이동 | **한 걸음 순간이동**을 선택하고 스틱을 한 번씩 민다. |
| 끊김 없이 직접 걷기 | **연속 이동**을 선택한다. 멀미 완화를 켠 상태에서는 처음 스틱을 밀 때의 정면을 기준으로 걷는다. 옆으로 고개를 돌려도 직진한다. 스틱을 놓았다가 다시 밀면 새 방향이 정해진다. |
| 방향 바꾸기 | 왼손 스틱을 좌우로 밀면 기본 20°씩 돈다. 중앙에 놓으면 다음 회전이 가능하다. 실제 움직임만 사용하려면 **직접 몸 돌리기**를 고른다. |

기존 연속 이동 설정은 이번 업데이트 때 한 번 홀로포트로 바뀐다. 직전 버전에서 선택한 한 걸음 순간이동과 손·스틱 배치는 유지한다. 멀미 완화 버튼을 다시 켜면 기본값을 불러오므로 세부 설정은 그다음에 조절한다.

## 참고한 방식과 선택 근거

- [VRChat의 Holoport 소개](https://medium.com/@vrchat/introducing-holoport-locomotion-9ada3abec63)에서 아바타만 먼저 이동시키는 방식을 확인했다. [VRChat 회전 설정](https://docs.vrchat.com/docs/vrchat-202241)과 [주변 시야 제한 기능](https://hello.vrchat.com/blog/vrchat-osc-for-avatars)도 참고했다. 방탈출에서는 벽과 닫힌 문을 통과하지 않도록 실제 플레이어와 같은 이동 판정을 사용하며 한 번에 수평 반경 4.5m까지 허용한다.
- [Half-Life: Alyx 이동 옵션](https://www.pcgamer.com/half-life-alyx-smooth-turning/)과 [Valve 패치 기록](https://store.steampowered.com/news/posts/?appids=546560&enddate=1585431603&feed=steam_community_announcements)에서 이동과 회전을 따로 선택하는 방식을 참고했다. [Meta 이동 설계 지침](https://developers.meta.com/vr/design/locomotion-best-practices/)과 [Unity 각도 회전 문서](https://docs.unity3d.com/ja/Packages/com.unity.xr.interaction.toolkit%402.0/api/UnityEngine.XR.Interaction.Toolkit.SnapTurnProviderBase.html)를 비교했다. 20°·30°·45° 각도 회전, 초당 60°·90°·120° 연속 회전, 초속 1·1.5·2m 보행은 이 게임에서 정한 수치다.
- [이동 방식에 관한 문헌 검토](https://www.frontiersin.org/journals/virtual-reality/articles/10.3389/frvir.2021.730792/full)와 [201명이 참여한 시야 제한·회전 연구](https://pubmed.ncbi.nlm.nih.gov/39331562/)를 참고했다. 완화 기법을 겹쳐도 효과가 더 커진다고 보기 어려워 홀로포트와 각도 회전에는 주변부 어둡기를 겹치지 않는다. 연속 이동·회전에서만 강도를 선택할 수 있다.

## 고개를 돌릴 때

1. [Meta 렌더링 지침](https://developers.meta.com/vr/resources/bp-rendering/)에 따라 머리 자세에는 지연을 만드는 보간을 넣지 않는다. 렌더 직전에 읽은 최신 자세를 적용한다. 기기가 계속 추적 중이지만 자세 데이터가 순간적으로 비면 최대 25ms 동안 마지막 시점을 유지하고 조작을 멈춘다. 추적 상실이나 앱 초점 이탈이 명시되면 즉시 시야를 가린다.
2. 거울에 쓸 캐릭터와 렌더 텍스처를 미리 준비한다. [양안별 투영 행렬](https://docs.unity3d.com/kr/6000.0/ScriptReference/Camera.GetStereoProjectionMatrix.html)을 사용해 한쪽 눈의 시야 가장자리에 거울이 닿기 전부터 양쪽 영상을 갱신한다.
3. 기기가 [GPU 처리 시간](https://docs.unity3d.com/jp/current/ScriptReference/XR.XRDisplaySubsystem.TryGetAppGPUTimeLastFrame.html)과 주사율을 모두 제공할 때만 [렌더링 영역 배율](https://docs.unity3d.com/jp/current/ScriptReference/XR.XRDisplaySubsystem-scaleOfAllViewports.html)을 조절한다. GPU 사용 시간이 한 프레임의 90%를 0.18초 이상 넘으면 5%p씩 최소 80%까지 낮춘다. 68% 미만이 2.5초 이어지면 2.5%p씩 복원한다. 변경 후 0.6초간 유지한다. 시야각과 머리 회전량은 그대로다.

## 고개를 돌릴 때 끊긴다면

같은 방에서 이동 스틱을 놓고 좌우로 천천히 고개를 돌린다. Air Link를 쓰고 있다면 USB 데이터 케이블로 Link를 연결해 같은 위치에서 비교한다. 케이블에서만 움직임이 매끄럽다면 무선 연결 경로부터 확인한다.

- [Meta의 Air Link 권장 구성](https://www.meta.com/blog/introducing-oculus-air-link-a-wireless-way-to-play-pc-vr-games-on-oculus-quest-2-plus-infinite-office-updates-support-for-120-hz-on-quest-2-and-more/)은 PC에서 공유기까지 유선 이더넷, 공유기에서 헤드셋까지 5GHz Wi-Fi다. PC에 랜선이 꽂혀 있어도 헤드셋이 다른 공유기에 연결되면 게임 화면이 PC의 Wi-Fi를 통해 전송될 수 있다.
- [Meta의 유선 및 무선 연결 방법](https://www.meta.com/help/quest/509273027107091/)을 따라 연결한 뒤 VR 실행 파일을 다시 연다.
- 게임은 OpenXR에서 주사율을 제공할 때 플레이 중 약 15초마다 Unity 플레이어 로그에 `[VR]`로 시작하는 프레임 통계를 쓴다. `during turns`는 초당 35° 이상 회전한 구간 중 한 프레임 간격이 정상의 1.45배를 넘은 횟수와 전체 표본 수다. 72Hz에서는 약 20ms가 기준이다. `max GPU`는 기기가 제공한 GPU 시간의 최댓값이다. 이 수치에는 무선 네트워크 지연 측정값이 포함되지 않는다.

벽에 가려진 거울은 양쪽 눈에 모두 보이지 않을 때 반사 렌더링을 생략한다. 거실과 복도의 고정 위치에서 각각 2°씩 180회 방향을 바꿔 확인했다. 거울 카메라 호출 수는 거실 126회와 복도 130회에서 모두 0회로 줄었다. 욕실·옷방의 거울 앞에서는 기존과 동일하게 각각 166회 갱신했다. Unity OpenXR 모의 환경에서 센 호출 수로, 헤드셋 실측 프레임률과는 구분한다.

## 검증 기록

Unity 6000.6.2f1 Windows D3D11 빌드에서 VR 편의 기능과 가구 파괴 회귀 검사를 통과했다. 별도 테스트용 플레이어에 Unity OpenXR Mock Runtime과 가상 Touch 컨트롤러를 연결하고, 머리 자세를 읽는 지점에 합성 회전을 입력했다.

| 시뮬레이션 시간 간격 | 통과 | 360° 수평 회전 및 상하 32° 시선 이동 | 순간적인 자세 데이터 누락 후 복귀 |
|---|---:|---|---|
| 1/72초 | 67/67 | 위치 밀림·암전 없음 | 깜빡임 없음 |
| 1/90초 | 67/67 | 위치 밀림·암전 없음 | 깜빡임 없음 |
| 1/120초 | 67/67 | 위치 밀림·암전 없음 | 깜빡임 없음 |

미리보기 중 시점과 저장 위치 유지, 암전 중 도착, 취소와 컨트롤러 추적 상실, 이동 속도 및 회전 속도도 검사했다. GPU 부하에 따른 배율 조절은 합성 부하로 임곗값과 복구 조건을 검사했다.

실제 Quest Link 프레임률, 영상 전송 지연, 양눈으로 본 거울의 경계와 체감 멀미는 별도 확인이 필요하다. 실기에서는 같은 방에서 정지한 채 좌우를 살피고, 욕실 거울을 좌우 시야 끝으로 번갈아 통과시킨 뒤 홀로포트와 연속 보행에서 같은 동작을 비교한다. 불편함이 느껴지면 테스트를 중단한다.
