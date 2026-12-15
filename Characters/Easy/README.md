# 마지막 태엽 · Easy 여고생

## 파일

- [Easy.blend](Easy.blend)는 Blender 4.5.4 LTS에서 저장한 편집본입니다. 미터 단위이고 정면은 Blender의 −Y입니다. 헤어와 신발의 원본 텍스처는 파일에 포함했습니다.
- [Filip의 원본 GLB](../../ArtSources/b8de3373addd4decac40400ee96c62e0.glb)는 편집하지 않았습니다. 원본의 출처와 라이선스는 [ASSETS.md](../../ASSETS.md)에 있습니다.
- [Easy.prefab](../../Assets/Resources/Easy.prefab)은 게임이 Resources에서 읽는 프리팹입니다. 메시와 재질은 Assets/Easy에 있습니다. Unity에서는 +Z가 정면입니다. 스크립트 EasyRig가 원본의 52개 변형 관절과 치마용 관절 4개를 연결합니다.
- [검수 이미지](Review)는 게임의 PC 테스트에서 캡처했습니다. 같은 숲에서 같은 조명으로 촬영한 정면·측면·착석·쓰러짐, 실제 1인칭과 거울 화면이 들어 있습니다.

## 모델 수정

Blender에서 Alt+H로 EasyRig를 표시하고 뷰포트 오버레이를 켜면 뼈대를 선택할 수 있습니다. 90 Fitting reference 컬렉션에는 자세와 근육량을 조정한 전신이 남아 있습니다. 피팅 중에만 해당 컬렉션을 표시하세요. 게임용 피부는 옷으로 가린 부분을 잘라 그리므로 교복 아래에 전신이 중복 렌더링되지 않습니다.

상체는 원본 근접 정점 5개의 웨이트를 거리로 보간한 뒤 겨드랑이와 소매 접힘 부분을 보정했습니다. 1인칭용 팔에는 같은 손과 전완을 사용합니다. 카메라에 고정된 소매의 상체 웨이트는 팔에 재분배합니다. 손가락은 그립 신호로 굽힙니다. 개별 손가락 추적 기능은 없습니다.

치마는 fatymazali의 [School Uniform](https://sketchfab.com/3d-models/school-uniform-80b5b03f776b468eb69c31ed35e795a3) 원본을 내려받을 수 없어 별도 제작한 24개 주름의 대체본입니다. 골반과 PleatLeft, PleatRight, PleatFront, PleatBack이 밑단을 제어합니다. Seated 셰이프 키는 다리의 굽힘에 따라 앞판을 무릎 앞으로 내려줍니다. 실제 천 시뮬레이션은 사용하지 않습니다. 의자 착석은 피팅 검사용 포즈입니다.

## 수동 편집 후 내보내기

프로젝트의 루트 폴더에서 다음 PowerShell 명령을 실행합니다. Blender 경로는 설치 위치에 맞춰 바꿀 수 있습니다. 모델은 기준 자세에서 편집하고 기존 뼈와 메시 이름을 유지하세요. 내보낼 의상은 메시 한 개에 재질 하나를 사용합니다. 수정자를 적용하거나 새로 만든 오브젝트는 EasyRig의 자식으로 두고 웨이트를 할당하세요. Unity의 재질 기본색은 Blender 재질의 rgb 사용자 속성에 들어 있는 여섯 자리 색상값입니다.

```powershell
& '.\Library\blender-4.5.4-windows-x64\blender.exe' -b '.\Characters\Easy\Easy.blend' --python-exit-code 1 -P '.\Tools\easy_blender.py' -- export
```

이 명령은 Easy.skin을 갱신합니다. Unity에서 Last Spring → Import Easy outfit을 실행한 뒤 Build Windows를 선택합니다. Easy.skin이 프리팹보다 최신이면 빌드할 때도 임포트됩니다. 테스트 명령은 다음과 같습니다.

```powershell
.\Play\LastSpring.exe -checkRoom -logFile Logs/check.log
```

원래 제작 패턴을 다시 계산해야 할 때만 Python의 NumPy, SciPy, Pillow로 Tools/easy.py를 실행합니다. 그 후 Blender에서 easy_blender.py를 export 인자 없이 실행하면 Pattern.npz를 사용해 Easy.blend와 Easy.skin을 덮어씁니다. 수동 편집본은 이 단계 전에 별도로 보관하세요.
