# PASS4H 흑섬 CODEX-V7 독립 연구와 제작

2026-12-02 KST · LOCAL_ONLY · 시부야 1:1 공통 전투 MVP · Editor 독립 검수 후보

## V5와 V6를 본 사용자 원문

출처는 이 작업에 첨부된 사용자 요청의 3절이다. 아래 피드백은 시각적 인상이며 후보의 승인 기록을 추가하지 않는다.

> 일단 전체적으로 크게 바뀐게 안느껴져 일단 첫 생각이고
>
> 검정색이 흐려진게 아니라 빨간색이 좀 얇고 사라지는 듯 이펙트가 좀 더 진한거 같기도 해
>
> 흰색 선에 빨간 테두리로 번개처럼 파지직 하는거 있는데 이건 무슨 레이어지?
>
> 다시 보니까 래퍼런스 흑섬에는 저런게 없던거 같음
>
> 근데 번개 파지직하는건 구현 잘했네
>
> 암튼 저게 흑섬의 분위기를 밝게하는거 같아서 없애보는것도 좋을듯
>
> 검붉은 물체 확실히 두께가 전체적으로 얇아지고 다양해진거 같은데 아직도 전체적으로 펑 하고 터질 때 직선 느낌이 강함
>
> 좀 더 폭발 지점을 기점으로 구 형 느낌으로 번개 파지직 하는 느낌이거나 아님 직선이 있을거면 전에 말했던대로 파지직을 다 빠르고 다양하게 하거나 움직임을 재빠르게 한다거나 해야할듯
>
> 동영상 캡처한거 보면 알겠지만 기다란 막대기 느낌이 강함. 단지 거기에 파지직 하는 느낌을 더했을 뿐
>
> 우리는 직선이고 색감이 약한데 여기는 색감도 뚜렷하고 직선도 좀 적지?

## 원본 연속 프레임 관찰

로컬 원본의 선택 구간을 FFmpeg로 네이티브 순서대로 디코드했다. 시간은 녹화 프레임 번호 기준이다. 같은 포즈가 반복된 녹화 프레임을 별개의 동작으로 세지 않았고, 남아 있는 꺾임과 멀리 이동한 표식, 새로 생긴 획을 따로 추적했다. 이전 연구의 0.25배속 재녹화는 원본 대조에만 사용한다. 아래 증거는 모두 로컬 전용이다. [포즈 추적과 해석 한계](SHIBUYA_BLACK_FLASH_L7_MOTION_FORENSICS.md)

| 구간 | 직접 확인한 화면 | 제작에 적용한 해석 |
| --- | --- | --- |
| 로블록스 Manji Kick F45–64, 반복 F219–234 | 검정과 흑백 뒤 F49–51에 길게 뻗은 어두운 획과 가까운 붉은 덩어리가 겹친다. F53–55에서 넓은 획 일부가 빠지고 고리처럼 휜 짧은 밝은 방전이 등장한다. F56–63에는 어두운 잔재 사이에서 국소 방전이 번갈아 켜진다. F49→50과 F53→54는 유사한 포즈다. | 방향을 보여 주는 긴 획과 여러 위치에서 분리되어 켜지는 짧은 획을 시간축에서 교차한다. 흰 심은 일부 포즈에 있다. [주 사례](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/manji.jpg) · [반복](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/manji-repeat.jpg) |
| 로블록스 Divergent Fist 피니셔 F368–391 | 청록 선행기 뒤 F369–372 흑백. F373–380에는 흰 심이 매우 뚜렷하고 주변의 붉은 면적도 크다. F381에서 흰 심이 빠지고, F382–386의 굽은 검붉은 골격이 이후 더 가늘어진다. 화면 전체가 바뀌는 동안 일부 굴곡은 남는다. | 강한 흰 심은 피니셔의 선택지다. 어두운 굴곡이 흰 방전 종료 뒤에도 남는 구조는 공통 후보에 유용하다. [연속 프레임](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/divergent.jpg) |
| 팬텀 퍼레이드 유지 연속타 F32–55 | F36–39에서 두꺼운 사선이 짧게 유지된다. F40–42에서 길이·방향이 재편되고, F43–45에는 압력 호와 짧은 획이 남는다. F46–47 새 굴곡과 F48–51의 우상향 잔류를 거쳐 F55에 별도 타격 정점이 생긴다. | 초반의 큰 실루엣, 늦게 켜지는 작은 획, 다음 타격의 첫 프레임이 각자 필요하다. [연속 프레임](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/yuji-chain.jpg) |
| 나나미 F2000–2015 · 고죠 F2742–2757 | 나나미는 무기 축을 따라 좁고 강한 검은 세로 획이 먼저 읽힌 뒤 좌우로 찢어진다. 고죠는 F2746의 큰 사선에서 F2749–2751의 휜 짧은 파열로 넘어간다. 두 경우 모두 큰 직선과 작은 굴곡이 한 화면에서 공존한다. 흰 압력 호와 번개의 중심선은 위치와 움직임이 다르다. | 일반 전투에 가까운 단발 비교군에서 방향성은 유지할 가치가 있다. 각 캐릭터의 타격 축이 우선한다. [나나미](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/nanami.jpg) · [고죠](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/gojo.jpg) |
| 팬텀 퍼레이드 유지 특별 연출 F1386–1431 | 가는 검붉은 선과 어두운 점이 전진하는 구간, 큰 검은 근접 면, 흑백 면 분할이 단계적으로 교체된다. | 필살기의 근접 화면 점유와 선행 동작을 공통 월드 후보에 그대로 적용할 근거는 약하다. [샘플](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/yuji-special.jpg) |
| 애니메이션 F86–105, F431–457 | F86–93에는 둔하고 크게 굽은 검붉은 먹물 몸체와 가는 획이 함께 변한다. F431–442에는 붉은 몸체 안쪽의 흰 심이 뚜렷하다. F443 이후 흰 심이 빠지고 큰 꺾임을 공유하는 검붉은 획과 작은 얼룩이 남는다. | 흰 심과 압력 호는 다른 역할이다. 먹물과 방전 사이 전환은 색만 바꾸기보다 폭과 남는 위치를 같이 바꿔야 읽힌다. [접촉](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/anime-contact.jpg) · [정점과 잔류](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/anime-peak.jpg) |

편집된 로블록스 영상에 독립 일반 평타 흑섬 표본은 확인하지 못했다. 팬텀 퍼레이드의 나나미·고죠 샷 역시 스킬 영상이다. 화면에서 원본의 셰이더, 깊이 구조, 카메라 내부 설정, 시간 정지 길이, 굴절 구현은 확정할 수 없다.

## V6와 기존 제작 가설에 대한 판단

전체 합성, L0 끔, 45도 파열 단독, 정점 확대, 단계별 GPU 영상의 인접 프레임을 확인했다. V6는 확실히 폭과 붉은 외곽을 함께 줄였고 확대에서는 끝 갈라짐이 드러난다. 도로 구도에서 오래 읽히는 단서는 좌상향·우상향의 두 축, 중심 접촉 고리, 같은 시각에 바뀌는 큰 획이다. 이 세 가지가 V5와 유사해 폭 변화와 먹물 표현만으로는 전체 인상이 크게 달라지기 어렵다. V6 정점의 붉은 외곽과 후광이 가늘어진 것은 짙은 검정과 별개로 화면에서 붉은 실루엣이 빨리 사라져 보이는 이유다. [전체](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/v6-full.jpg) · [L0 끔](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/v6-off.jpg) · [파열](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/v6-rupture.jpg) · [확대](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/v6-zoom.jpg) · [단계](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/research/v6-stages.jpg)

| 기존 ChatGPT 가설 | 독립 판단과 적용 |
| --- | --- |
| A. 선명한 적색과 후광을 따로 조절 | 동의. 특히 Manji F54–59와 Divergent F381–386에는 검은 획 근처의 또렷한 붉은 윤곽이 남는다. 화면 붉은 그레이드의 기여도 있으므로 L0 끔 상태에서도 색을 비교한다. |
| B. 흰 심이 분위기를 밝힘 | 동의. 레퍼런스에 없다는 해석은 F55–57, F373–380, 애니 F431–442에 반례가 있다. 현 후보의 기본값을 끄고 피니셔처럼 밝은 비교 조건을 토글한다. |
| C. 긴 직선 구조를 변경 | 동의. 직선 자체는 나나미와 Manji에도 있다. 긴 축의 독점이 문제다. 기존 획의 작은 지터만 키우지 않고 긴 획을 서로 다른 큰 꺾임을 가진 다른 경로로 교체했다. |
| D. 구형에 가까운 응축 영역 | 부분 채택. 화면에서는 받는 타격 방향으로 밀려난 무리와 빈 공간이 더 분명하다. 부피 안의 불균일한 지점에 짧은 획을 두고, 다운스트림 이동과 높이 편차를 줬다. |
| E. 큰 획·작은 획·소멸의 시간표 재설계 | 동의. 큰 굴곡은 수십 ms 동안 추적할 수 있게 두고 짧은 획을 서로 다른 위상과 위치에서 끊어 교체한다. 유지와 교체를 한 가지 속도로 묶지 않았다. |

## 흰 심 방전의 발생 경로

V6의 주된 경로는 `L7 → Nest() → RibbonEmit(nestHotColor, core .60)`이며, 곁가지는 `core .45`다. L6의 `Crawls()`도 `core .25`를 넘긴다. 발광 메시 셰이더의 `Frag`는 이 양수 값을 받아 단면 중심에서 `pow(prof, 5)`로 따뜻한 흰색을 섞는다. L6의 Web과 Bolts는 음수 심 값으로 중앙을 억제한다. L1의 접촉광·펑 고리와 L4의 풍압이 만드는 밝은 면도 별도로 보인다. [V6 형상](../unity/Assets/Shibuya/Editor/BlackFlashClaudeV6/BlackFlashClaudeV6Geometry.cs) · [V6 발광 셰이더](../unity/Assets/Shibuya/Editor/BlackFlashClaudeV6/BlackFlashClaudeV6Emit.shader)

V6의 비교는 메모리 안의 프로필 복제본에만 대체 셰이더를 지정한다. 양수 심의 색 혼합 한 줄만 빼고 빨간 발광, 위치, 카메라, 흰 압력과 접촉광을 그대로 둔다. V7은 **흰 심 방전 기본 끔**으로 두었다. 비교 토글은 V7 단면의 흰 심만 바꾼다. [V6 비교 셰이더](../unity/Assets/Shibuya/Editor/BlackFlashCodexV7/BlackFlashCodexV7LegacyNoWhite.shader)

## V7 제작 방향

- 타격 축을 따라 크게 돌아 나가는 손설계 경로 4개를 시차로 배치했다. 열린 폭의 단면을 6면 입체 메시로 압출하고 경로 안에서 두꺼운 마디와 좁게 찢긴 끝을 반복한다. 한 방향에서 유난히 얇아져도 다른 깊이의 짧은 획이 남는다.
- 짧은 방전은 타격점에 가까운 서로 다른 공간 위치에서 초반 약 29–87ms 동안 보인다. 같은 점화 안에서는 경로가 조금 밀리고 폭이 접힌다. 다음 점화에서는 길이, 굴곡, 날아가는 방향이 달라진다. 정점 이후는 더 짧은 국소 방전과 파편이 드문드문 남는다.
- 검은 면의 노이즈 절단과 깊이 기반 통합 외곽은 기존 프로젝트 셰이더를 읽기 전용으로 재사용했다. 붉은 외곽과 두 폭의 부드러운 후광은 별도 값이다. 짧은 검은 파편과 방향을 가진 흐린 얼룩이 밝은 방전 뒤를 받는다.
- 화면 임팩트와 카메라 충격은 QA 창에서만 적용한다. 긴 붉은 화면과 밝은 접촉 원을 줄이고 타격을 중심으로 빠르게 복귀시킨다. 도로에는 깊이 제한 굴절과 기존 P-CT 풍압을 사용한다. 시부야 블록아웃 검수는 실제 씬의 메시·재질을 미리보기 씬으로 읽고, 두 사람의 크기는 간단한 메시 스탠드인으로 잡았다.

공개 기술에서 확인한 범위는 CGWORLD 제작진 인터뷰의 액체적인 저주와 직접 그린 텍스처, NovaShader의 Dissolve·Edge 설정, Sumzap의 스킬 Timeline 및 레이어 지정 포스트 이펙트다. V7은 시간 구간과 레이어 분리 합성 원칙, 기존 노이즈 절단을 활용했다. NovaShader(MIT), 외부 텍스처와 패키지는 설치하거나 반입하지 않았다. 지속형 일반 주력 연구에는 같은 위치의 윤곽 변형과 지연 잔흔을 분리해 적용할 수 있다. 넓은 지속 흐름의 Flow Map 효용은 별도 검증이 필요하다. [CGWORLD](https://cgworld.jp/article/202406-cgw310-jujutsu.html) · [NovaShader](https://github.com/CyberAgentGameEntertainment/NovaShader) · [스킬 Timeline](https://tech.sumzap.co.jp/entry/commitment-to-production-tools-that-have-created-a-variety-of-skill) · [레이어 지정 합성](https://tech.sumzap.co.jp/entry/graphic-system-that-supports-story-production)

## GPU 렌더에서 본 차이

67–100ms에 크게 휘는 검은 주획이 겹치고, 117ms부터 큰 획이 끊기기 시작하면 그 사이의 짧은 검붉은 파열이 읽힌다. 167–233ms에는 가장 눈에 띄는 방향이 한 번 더 바뀐다. V6의 정면은 길게 뻗는 사선과 넓게 퍼지는 분홍빛 방사가 먼저 읽혔다. V7은 획에 붙은 붉은 경계가 더 또렷하고 실제로 붉게 덮이는 화면 면적은 작은 편이다. 정면·45도·측면에서 짧은 파열 더미가 남는데 측면에서는 긴 획이 더 많이 겹쳐 전체가 작아 보인다. [정면·45도·측면 정점](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/sheets/angles-at-117ms.jpg) · [레퍼런스와 V7](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/sheets/multireference-v7.jpg)

흰 심을 끈 V6에서도 넓은 풍압과 접촉 주변의 밝은 에너지장은 남아 있다. 따라서 흰 파지직은 일부 선을 밝게 만드는 원인이고, 화면이 전체적으로 밝은 데에는 다른 층도 기여한다. V7의 ON은 짧은 방전 중심만 밝힌다. 117ms 확대에서는 풍압 호와 검은 몸체가 같은 자리에 있고 위쪽 짧은 선과 아래쪽 모서리에 차이가 보인다. [동일 크롭과 변경 픽셀](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/sheets/white-core-close.jpg)

## 검수 메뉴와 결과물

Unity에서 **JJK Game → 시부야 PASS4H → 흑섬 CODEX-V7 비교**를 연다. 후보 탭을 바꿔도 타격 후 시각과 구도를 유지한다. **타격 재생**, **속도**, **화면 임팩트 (L0)**, **파열만**, 후보별 흰 심 설정을 제공한다. **설정 선택**에서 반경, 큰 획 도달 거리, 폭, 파열 밀도, 연출 시간, 붉은 외곽·후광, 흰 접촉광·풍압, 먹물 잔흔, 흰 심 기본값을 조절한다. **시부야 씬 블록아웃**은 V7 전용 추가 구도다. [검수 설정 에셋](../unity/Assets/Shibuya/Editor/BlackFlashCodexV7/%ED%9D%91%EC%84%AC%20CODEX-V7%20QA.asset)

| 검수 | 자료 |
| --- | --- |
| 같은 도로 구도 전체 합성 | [1배속](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/road-V6-vs-V7-1x.mp4) · [0.25배속](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/road-V6-vs-V7-0.25x.mp4) · [L0 OFF](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/road-l0-off-V6-vs-V7-1x.mp4) |
| 단색 무대 전체 합성 1배속 | [정면](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/full-0-V6-vs-V7-1x.mp4) · [45도](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/full-45-V6-vs-V7-1x.mp4) · [측면](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/full-90-V6-vs-V7-1x.mp4) |
| 파열 단독 | [정면](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/rupture-0-V6-vs-V7-1x.mp4) · [45도](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/rupture-45-V6-vs-V7-1x.mp4) · [측면](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/rupture-90-V6-vs-V7-1x.mp4) · [45도 0.25배속](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/rupture-45-V6-vs-V7-0.25x.mp4) |
| 흰 심 ON/OFF, L0와 카메라 충격 OFF | [V6 0.5배속](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/white-core-V6-on-off.mp4) · [V7 0.5배속](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/white-core-V7-off-on.mp4) · [흰 심 차이 확대](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/sheets/white-core-close.jpg) |
| 정점 45도 확대 240Hz 시간 표본 | [0.25배속 영상](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/peak-zoom-0.25x.mp4) · [연속 프레임](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/sheets/peak-zoom-continuous.jpg) |
| 실제 시부야 도로 메시와 크기 검수 | [시부야 1배속, V7](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/videos/shibuya-context.mp4) · [여러 원본과 V7](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/sheets/multireference-v7.jpg) |

비교용 도로와 단색 무대는 640×360, 피치 18.435도, 같은 시점·FOV·타격 기준점, 통상 1/60초 간격을 사용했다. 카메라 충격 토글이 켜진 표본은 각 후보의 연출 설정을 쓴다. 정점 확대만 960×540, 1/240초 간격에서 두 후보에 같은 크롭을 적용했다. 1배속은 명시된 시간 샘플을 초당 60장으로 인코딩한 영상이다. 시부야 추가 구도는 L0와 카메라 충격을 끈 상태다.

## 검증과 실패 기록

**CODEX VALIDATED / 11 PASS, 0 FAIL.** Unity 6000.3.20f1, D3D11, NVIDIA GeForce RTX 5060. 검증 범위는 GPU 장치, 셰이더 오류, 흰 심 제어, 종료 뒤 소멸, 역순 스크럽, 자유 시점, 깊이 가림, 시부야 무대 읽기, 소유 메시·RT 정리다. 도로에서 V7 흰 심은 117ms에 167픽셀을 바꾸고 검은 몸체 마스크를 유지했다. V6는 150ms에 224픽셀, V6 재생 수명 이후에는 0픽셀 차이가 났다. 도로 전경에 가려진 V7 검은 몸체는 표본 373픽셀이었다. 이전 V6 도로 전체·L0 OFF·45도 파열 21개 표본은 재캡처에서 채널 차이 2를 넘는 픽셀이 0이었다. [GPU 검증](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/results.txt) · [실행 로그](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/editor.log)

기존 PASS4H 회귀 전체는 한 번 실행해 **21 PASS / 0 FAIL / 0 SKIP**였다. 실제 피해 후 흑섬 이벤트, 적중 사례, REV1 GPU 경로와 기존 시각 연구를 포함한다. 전체 프로젝트 테스트는 실행 범위에 포함되지 않는다. [회귀 XML](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/regression/results.xml) · [발견 목록](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/regression/discovery.json)

| 실행 | 실패 또는 관찰 | 조치 |
| --- | --- | --- |
| rough-01, rough-02 | 첫 배치는 로컬 Package Manager IPC 연결이 안 됐고, 다음 배치는 라이선스 클라이언트가 Editor entitlement를 찾지 못했다. | 로그를 보존했다. Editor 프로세스가 없고 잠금이 점유되지 않은 것을 확인한 뒤 기존 라이선스로 재시도했다. [IPC](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/rough-01/editor.log) · [라이선스](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/rough-02/editor.log) |
| rough-03 | 큰 획의 각과 붉은 선이 너무 균일했다. 도로 근접 구도는 정점 일부가 화면 끝을 넘었다. | 주획 곡률과 마디 폭을 바꾸고 가는 가닥을 분리했다. 붉은 잔류 윤곽을 감쇠하고 바깥으로 밀리는 짧은 풍압 호를 넣었다. 시부야 카메라 거리를 늘렸다. [첫 시안](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/rough-03/ink-sheet.jpg) |
| run-01 | 한 번에 셋을 열면 기존 프리뷰가 내부에서 확보하는 씬 마스크가 Unity 한도를 넘었다. 흰 심 종료 검사도 실패했다. | 배치와 비교 창이 프리뷰를 한 번에 하나씩 소유한다. [실행 로그](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-01/editor.log) |
| run-02 | 씬 마스크 오류는 사라졌다. V6 L6의 실제 잔류 방전은 850ms에도 켜져 있어 종료 동일성 검사에 20픽셀 차이가 있었다. | 재생 수명이 모두 지난 시각으로 종료 표본을 옮겼다. 흰 심 코드나 후보 외형은 수정하지 않았다. [중간 결과](../unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-02/results.txt) |

## 남은 판단과 보존

사용자 Play Mode 시각 검수 대기다. 측면에서 일부 짧은 획이 한 덩어리처럼 겹치고, 작은 먹물 얼룩은 먼 도로 구도에서 잘 안 보일 수 있다. 큰 획의 공간 점유와 풍압은 팬텀 퍼레이드 및 로블록스의 강한 스킬 샷보다 작다. 독립 QA에서 시간순 프레임을 읽고 GPU 렌더를 확인했다. 실시간 연속 영상 청취·시청, 실제 전투 캐릭터의 애니메이션·사운드·히트스톱 동기화와 런타임 성능은 검증 범위 밖이다.

LOCAL_ONLY. 브랜치 `feat/shibuya-combat-mvp`, 로컬 HEAD·원격 추적값·작업 시작 시 GitHub 직접 조회 값 `d074561fd3c17f1fb250caf0572ebcd54838ea0c`. 후보 구현은 `Assets/Shibuya/Editor/BlackFlashCodexV7` 아래에 있다. 새 후보 작업 중 별도로 생성된 CLAUDE-V7과 기존 후보, REV1 라이브, Gojo/VFXLab, 일반 주력, Unity 씬·설정, 레퍼런스 원본을 보존했다. 시부야 씬·사용자 `.slnx`·잠금 기록의 SHA-256이 작업 전후 동일하다. staged 0이며 Unity 프로젝트 사본, commit, push는 없다.

QA 폴더 `unity/Logs/ShibuyaPass4HCodexV7QA/20261202/`에 최종 캡처·시트·기존 회귀의 별도 출력과 분석 자료가 있다. 전체 약 598MB이며 초기 렌더와 중간 실패를 포함한 이전 실행은 약 139MB다. 작업 중 생성한 이 자료는 보존했다.
