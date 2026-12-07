<!--
  게임 분석 템플릿
  - ( ) 안의 안내 문장과 빈칸을 채우고, 다 쓰면 안내 문장은 지웁니다.
  - 그림은 images 폴더의 같은 이름 PNG를 바꿔 넣으면 그대로 보입니다.
  - 이런 주석은 미리보기에 보이지 않습니다. 다 쓴 뒤 지워도 됩니다.
  - 채운 예시: ../example-tetris/tetris-analysis.md
-->

# 게임 분석: (게임 제목)

| 항목 | 내용 |
| --- | --- |
| 게임 제목 | ConsoleDefense |
| 출시 연도 · 개발 | 2026 |
| 장르 | 2D Defense|
| 분석한 판 (버전 · 플랫폼) | |
| 분석한 사람 | 최창규 |
| 분석 날짜 | YYYY-MM-DD |

> **한 줄 요약:** 콘솔 엔진에 애니메이션 구현 - sprite 애니메이션

---

## 1. 실제 게임 분석

### 1-1. 게임 화면

![게임 화면](images/game-screen.png)

*그림 1. (어떤 장면인지 한 줄 설명) · 출처: (직접 캡처 / 가져온 곳)*

<!-- 분석할 요소가 한 화면에 다 보이는 장면을 고릅니다. 장면이 더 필요하면 game-screen-2.png처럼 파일을 추가하고 위 줄을 복사합니다. -->

### 1-2. 화면에서 찾은 요소

<!-- 화면에 보이는 것마다 한 줄씩. '바뀌는 값'은 게임이 기억해야 하는 상태입니다. 마지막 열은 2장의 클래스 이름과 맞춥니다. 화면 밖(키 입력 등)도 적어도 됩니다. -->

| 화면 요소 | 하는 일 | 바뀌는 값 (상태) | 맡을 클래스 |
| --- | --- | --- | --- |
| | | | |
| | | | |
| | | | |

### 1-3. 관찰한 규칙

<!-- 직접 플레이하며 확인한 규칙. 코드로 옮길 수 있게 "언제 → 무엇이 → 어떻게"로 씁니다. -->

- 
- 
- 

---

## 2. 클래스 설계

### 2-1. 클래스 다이어그램

![클래스 다이어그램](images/class-diagram.svg)

*그림 2. (게임 제목) 클래스 다이어그램 · 그린 도구: (draw.io / PowerPoint / 손그림 사진 등)*

<!--
  UML 표기법
  - 상자: 위 칸 = 클래스 이름, 가운데 칸 = 필드, 아래 칸 = 메서드
  - + public, - private, # protected
  - 추상 클래스: 이름을 기울여 쓰거나 «abstract», 인터페이스: «interface»
  - 실선 + 빈 삼각형 = 상속, 점선 + 빈 삼각형 = 인터페이스 구현
  - 검은 마름모 = 포함 (전체가 부분을 만들고 가진다)
  - 실선 화살표 = 연관 (필드로 가리킨다), 점선 화살표 = 사용 · 생성
-->

### 2-2. 클래스 설명



| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| --- | --- | --- | --- | --- |
| `GameEngine` | 일반 클래스 (코어 엔진) | `_isRunning`, `_renderer`, `_targetFps` | `Run()`, `Stop()` | 게임의 메인 루프(시간 갱신 -> 입력 갱신 -> 씬 업데이트 -> 렌더링)를 총괄 제어하여 게임 규칙과 엔진 실행 주기를 분리하기 위함 |
| `Time` | 정적 클래스 (유틸리티) | `DeltaTime`, `TotalTime`, `_stopwatch`, `_lastTime` | `Init()`, `Tick()` | 프레임 속도에 관계없이 일정한 이동, 발사 쿨타임, 애니메이션 재생 속도를 보장하도록 프레임 간 경과 시간을 전역 제공하기 위함 |
| `Input` | 정적 클래스 (유틸리티) | `_currentKeys`, `_previousKeys` | `Update()`, `GetKeyDown()`, `GetKey()`, `GetKeyUp()` | 키를 처음 눌렀을 때(Pressed), 누르고 있을 때(Held), 뗐을 때(Released)의 3단계 입력 상태를 프레임 단위로 정확히 구분하기 위함 |
| `ConsoleRenderer` | 일반 클래스 (렌더링) | `Width`, `Height`, `_buffer`, `_colorBuffer` | `Clear()`, `DrawString()`, `Present()` | 콘솔 화면 출력 시 발생하는 깜빡임(Flickering)을 방지하는 더블 버퍼링 처리를 캡슐화하여 렌더링 로직을 독립시키기 위함 |
| `GameObject` | 일반 클래스 (엔티티) | `Name`, `Tag`, `X`, `Y`, `IsActive`, `_components` | `AddComponent<T>()`, `GetComponent<T>()`, `Update()`, `Render()`, `Destroy()` | 상속의 깊은 계층 구조 대신 필요한 기능(렌더러, 충돌체, 컨트롤러)을 부품처럼 조립하는 컴포넌트 기반 아키텍처를 구현하기 위함 |
| `Component` | 추상 클래스 (기반) | `Owner`, `Enabled` | `OnAttach()`, `Update()`, `Render()`, `OnDestroy()` | 모든 게임 기능 부품이 동일한 생명주기(부착, 갱신, 렌더링, 소멸) 인터페이스로 `GameObject`에 의해 일괄 관리되도록 표준화하기 위함 |
| `SpriteRenderer` | 컴포넌트 클래스 | `CurrentSprite`, `Color`, `_clips`, `_currentClip`, `_frameIndex`, `_timer` | `AddClip()`, `Play()`, `Update()`, `Render()` | 다중 프레임 문자열 스프라이트 애니메이션의 재생과 프레임 전환 타이머를 그래픽 출력 책임과 함께 독립적으로 관리하기 위함 |
| `Collider` | 컴포넌트 클래스 | `Width`, `Height`, `OffsetX`, `OffsetY`, `AutoFitToSprite`, `Bounds` | `SyncWithSprite()`, `Intersects()`, `Update()` | `SpriteRenderer`의 현재 프레임 크기에 맞춰 충돌 영역(`Bounds`)을 자동 동기화하고 객체 간 AABB 충돌 판정을 전담하기 위함 |
| `SceneManager` | 정적 클래스 (관리자) | `CurrentScene`, `_nextScene` | `LoadScene()`, `Update()`, `Render()` | 프레임 중간에 씬이 급작스럽게 교체되어 발생하는 참조 오류를 막고 안전한 시점에 씬 전환(타이틀->게임->결과->상점)을 수행하기 위함 |
| `Scene` | 추상 클래스 (기반) | `GameObjects` | `Enter()`, `Exit()`, `AddObject()`, `Update()`, `Render()` | 각 게임 화면(타이틀, 전투, 결과, 상점)이 공통된 진입·갱신·렌더링·해제 구조를 따르도록 다형성 기반의 틀을 제공하기 위함 |
| `TitleScene` | 씬 클래스 | `_blinkTimer`, `_showPrompt` | `Enter()`, `Update()`, `Render()` | 게임 타이틀 안내와 시작 입력 대기를 전담하여 실제 전투 로직과 초기 화면 UI를 분리하기 위함 |
| `GameplayScene` | 씬 클래스 | `_player`, `_spawnTimer`, `_waveTimer`, `_stageClear` | `Enter()`, `Update()`, `Render()`, `CheckCollisions()` | 적 스폰, 웨이브 진행, 객체 간 충돌 검사, 클리어/게임오버 판정 등 핵심 디펜스 플레이 루프를 조율하기 위함 |
| `ResultScene` | 씬 클래스 | `_isClear`, `_earnedGold` | `Enter()`, `Update()`, `Render()` | 전투 종료 후 생존/격파 결과와 획득 골드를 정산해 보여주고 상점 또는 타이틀로 분기하는 역할을 분리하기 위함 |
| `ShopScene` | 씬 클래스 | `_selectedIndex`, `_items` | `Enter()`, `Update()`, `Render()`, `TryPurchase()` | 획득한 골드로 공격력, 연사 속도, 성벽 체력 등을 강화하고 다음 스테이지(`GameplayScene`)로 복귀하는 순환 루프를 담당하기 위함 |
| `GameData` | 정적 클래스 (상태 저장) | `Stage`, `Score`, `Gold`, `WallHp`, `MaxWallHp`, `AttackPower`, `FireInterval` | `ResetAll()`, `GetUpgradeCost()` | 씬이 전환되어 객체가 파괴되더라도 스테이지 진행도, 보유 골드, 업그레이드 능력치를 영속적으로 유지·공유하기 위함 |
| `PlayerController` | 컴포넌트 클래스 | `_moveSpeed`, `_fireCooldown`, `_isCharging`, `_chargeTime` | `Update()` | 키 입력(`Input`)에 따른 포탑의 상하 이동, 일반 사격 및 차지 샷 상태 전이, 애니메이션 클립 전환을 전담하기 위함 |
| `BulletController` | 컴포넌트 클래스 | `Speed`, `Damage`, `IsPiercing` | `Update()`, `OnHitEnemy()` | 발사된 투사체의 전진 이동, 화면 이탈 시 자동 소멸, 적 명중 시 데미지 전달 동작을 독립시키기 위함 |
| `EnemyController` | 컴포넌트 클래스 | `Hp`, `MoveSpeed`, `AttackDamage`, `RewardGold`, `_state` | `Update()`, `TakeDamage()` | 적 몬스터의 전진, 피격 경직, 성벽 공격, 사망 및 골드 보상 지급까지의 상태 전이와 AI 행동을 캡슐화하기 위함 |
| `EntityFactory` | 정적 클래스 (팩토리) | - | `CreatePlayer()`, `CreateBullet()`, `CreateEnemy()` | 여러 컴포넌트(`SpriteRenderer`, `Collider`, `Controller`)와 애니메이션 클립을 조립해 객체를 생성하는 복잡한 초기화 코드를 한곳에 모으기 위함 |

### 2-3. 관계 설명

| 관계 | 종류 | 설명 |
| --- | --- | --- |
| A → B | 상속 / 구현 / 포함 / 연관 / 사용 | |
| | | |

### 2-4. 설계 판단

- **추상 클래스로 만든 것과 이유:** (공통 구현이 있는가?)
- **인터페이스로 만든 것과 이유:** (구현 없이 약속만 필요한가?)
- **고민했지만 따로 만들지 않은 클래스와 이유:** 

---

## 3. 자료구조와 알고리즘



### 3-1. 알고리즘

#### ① (알고리즘 이름) — (무엇을 해결하나)

![알고리즘 1](images/algo-1.png)

*그림 5. (그림 설명)*

- **문제:** (언제, 무엇을 알아내거나 바꿔야 하나)
- **단계:**
  1. 
  2. 
  3. 
- **쓰는 곳 (클래스 · 메서드):** 
- **시간 복잡도:** 
- **실제 게임과 다른 점:** (단순하게 바꾼 부분이 있다면)

```csharp
// (선택) 핵심 코드
```

#### ② (알고리즘 이름) — (무엇을 해결하나)

![알고리즘 2](images/algo-2.png)

*그림 6. (그림 설명)*

- **문제:** 
- **단계:**
  1. 
  2. 
- **쓰는 곳 (클래스 · 메서드):** 
- **시간 복잡도:** 

### 3-3. 한눈에 정리

| 이름 | 구분 | 쓰는 곳 | 시간 복잡도 | 한 줄 이유 |
| --- | --- | --- | --- | --- |
| | 자료구조 | | | |
| | 알고리즘 | | | |

---

## 4. 참고 자료

- 그림 1: (캡처한 곳 / 이미지 출처)
- (참고한 글 · 영상 · 문서)
