# 캐릭터 제작 기록

| 인물 | 실제 게임에 사용한 모델 | 적용한 변경 |
|---|---|---|
| 야구선수 | Vinish.Dev의 Baseball Player, Mint의 Baseball Player Character | 원본 17본과 대기·걷기 동작, 유니폼과 방망이를 사용합니다. 모자와 머리는 Mint에서 분리했습니다. 방망이는 거실에서 습득하며 줄무늬와 손목 밴드를 더했습니다. |
| 대학생 | Mint의 Man in Varsity Jacket | 원본의 과잠을 유지하고 바지에 청색을 더했습니다. 소매와 손목을 분리하고 관절별 가중치를 추가했습니다. |
| 대학원생 | Mint의 Man in Flannel Shirt | 체형을 좁히고 고개와 어깨를 앞으로 숙였습니다. 눈 밑 색과 팔을 조정했습니다. 지정한 drdaxbradley의 FBX는 확보하지 못했습니다. |
| 여고생 · Easy | Filip의 Free Rigged Male Basemesh, Mint의 Schoolgirl in Uniform 헤어와 Man in Varsity Jacket 운동화 | 남성 얼굴과 전신, 양손 손가락을 포함한 뼈대를 사용합니다. 흰 셔츠, 남색 조끼, 회색 치마를 제작했습니다. fatymazali의 School Uniform은 인증이 필요한 다운로드라 사용하지 못했습니다. |
| TV 방송 진행자 | [Mint의 Factory Worker Character](https://mint.gg/free-3d-models/factory-worker-character) | 회색 작업복에 직접 만든 반가면을 씌웠습니다. 방송 카메라가 몸과 고개, 대사에 맞춘 턱 움직임을 실시간으로 촬영합니다. |
| 로브 세 명 | Mint의 Man in Trench Coat, Woman in Winter Coat, Man in Winter Coat, Black Hooded Cloak | 세 인물의 체형에 맞춰 후드와 망토를 입혔습니다. 관절 가중치를 추가하고 걷기와 몸 굽히기, 주인공의 팔을 따라가는 동작을 구현했습니다. |

[Easy 편집 안내](Characters/Easy/README.md)에 Blender 원본과 Unity 프리팹의 연결 과정을 정리했습니다. Easy는 전신과 1인칭에서 같은 손과 팔을 사용합니다. 손가락은 그립 전환에 맞춰 움직입니다.

나머지 세 인물은 빈손에 Mint의 Human Hand Model을 사용합니다. 물건을 들면 Hand Gripping Pose로 바꾸며, 방망이를 쥔 손의 방향과 손목을 보정합니다. 손가락을 하나씩 추적하지 않습니다. 커스텀 관절과 옷의 변형 때문에 움직이는 동안 팔, 옷자락, 손목이 서로 겹칠 수 있습니다.

[저작자와 배포 페이지](ASSETS.md)에서 원본과 수정 내용을 확인할 수 있습니다. 배포용 Play 폴더에는 CREDITS.md와 NoteLicense.txt를 함께 보관하세요.

## 검증 화면

자동 검사 실행 후 Logs 폴더에서 캐릭터 번호 0부터 3까지의 이미지를 볼 수 있습니다. 순서는 여고생, 야구선수, 대학생, 대학원생입니다.

- Silhouette과 Reflection은 선택 전후의 거울 반사입니다. Mirror와 Side는 인물 선택 화면의 정면과 측면입니다.
- Walk, Grip, Two는 빈손과 한 손·양손으로 든 상태입니다.
- Approach, Fall, Reach, Pull, Drag는 숲 연출의 다섯 시점입니다. 타격 순간은 짧은 암전과 효과음으로 표현합니다.
- Freezer, Fridge, Drawer, Cracks, Breaking, Debris는 개폐와 파손 단계입니다.
