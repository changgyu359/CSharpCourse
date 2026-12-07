## 0.10.0
- 추가: Sprite — 여러 줄 문자 그림, 공백·짧은 줄 자리는 투명
- 추가: Screen.DrawSprite — 공백 칸은 건너뛰고 그린다
- 추가: SpriteSheet.Cut — 같은 너비 프레임을 이어 그린 시트 자르기
- 추가: SpriteAnimation — FrameIndexAt·Duration·IsFinishedAt, 반복·한 번만
- 추가: SpriteRenderer, Animator 컴포넌트 (Reset으로 처음부터)
- 데모: 3칸 우주선 "<@><o>"(0.4초), 도는 돌 "+x"(0.1초), BoxCollider(3, 1)
- 테스트: SpriteTests 3개 + AnimationTests 5개 (모두 54개)

## 0.9.0
- 추가: Screen이 칸마다 글자색·레이어를 기억 (DefaultColor, GetColor)
- 변경: Draw·DrawText에 color·layer 선택적 매개변수 (낮은 레이어는 못 덮음)
- 변경: Present는 색이 바뀔 때만 ForegroundColor를 바꾸고 끝에 ResetColor
- 추가: Screen.CountColorChanges — 출력 없이 색 바꾸기 횟수 세기
- 변경: CharRenderer에 Color·Layer, FPS 오버레이는 DarkGray·int.MaxValue
- 데모: 플레이어 Cyan(2), 돌 Yellow(1), 기둥 DarkGray(1), 글자판(10), 일시정지(20)
- 테스트: LayerColorTests 4개 (모두 46개)

## 0.8.0
- 추가: Pool<T> — Stack에 쉬는 객체, Get(비면 null)·Release(중복 무시)
- 추가: ReturnToPool — World에서 빠질 때 풀로
- 변경: Component — virtual OnRemoved·Reset
- 변경: GameObject.Revive, World가 뺄 때 NotifyRemoved
- 데모: 돌을 풀에서 꺼내 쓴다, HUD에 NEW·REUSE
- 테스트: PoolTests 6개 (누적 42개)

## 0.7.0
- 추가: Box — 칸 단위 반열린 구간 [X, Right), Overlaps는 < 비교
- 추가: BoxCollider(Width·Height·IsSolid), ICollisionListener
- 변경: World.Update — 합류 → 갱신 → 충돌 → 삭제 → 위치 기억
- 변경: GameObject — PreviousX/Y, NotifyCollision·UndoMove·Settle
- 데모: 충돌은 PlayerHit·RockHit이 처리, 기둥 두 개(#)가 플레이어를 막는다
- 테스트: CollisionTests 6개 (누적 36개)

## 0.6.0
- 추가: GameObject — 이름·위치·부품 목록
        AddComponent · GetComponent<T> · Destroy(표시만)
- 추가: Component — Owner, Update·Render
- 추가: World — 추가는 다음 Update 처음에, 삭제는 끝에
- 추가: CharRenderer(내림으로 칸 고르기) · Mover
- 바꿈: Scene.World, Scene.Update·Render는 virtual
- 바꿈: SceneManager가 World를 갱신·그림
- 테스트: GameObjectTests 3 · WorldTests 4 (모두 30개)
- 데모: 돌·플레이어를 GameObject로, DestroyBelow,
        Rock.cs 삭제

## 0.5.0
- 추가: Scene — Enter·Exit·Input·Update·Render, 장면마다 Keys
- 추가: SceneManager — Stack<Scene>, Push·Pop·Change
        맨 위 장면만 입력·갱신, 그리기는 아래부터
        전환 요청은 맨 위 장면의 Update 뒤에 처리
- 추가: SceneGame — 장면으로 이루어진 게임 (스택이 비면 종료)
- 테스트: SceneManagerTests 6개 (모두 23개)
- 데모: DodgeGame → Title·Play·Pause·Result 장면, P로 일시정지

## 0.4.0
- 추가: InputState — 이번 프레임에 눌린 키 (WasPressed, CountPressed)
- 추가: ICommand, KeyMap — 키를 명령에 묶기 (Bind·Unbind·IsBound·Rebind·Handle)
- 추가: GameBase.Keyboard, GameBase.Keys (protected)
- 바뀜: 묶인 키는 명령이, 나머지는 Input이 처리
- 바뀜: GameBase.Input abstract → virtual (기존 override는 그대로 컴파일)
- 테스트: KeyMapTests 4개, InputStateTests 2개 (모두 17개)
- 데모: 이동은 MoveCommand, K로 ←/→ ↔ A/D, R은 Keyboard로 (H 실험 삭제)

## 0.3.1
- internal float GameTime(0.25){}
- Time.timescale= 0.0f; 1.0f; 2.0f(유니티)

## 0.3.0
- 바뀜: Update의 deltaTime = 지난 프레임에 실제로 걸린 시간 (고정 0.05 아님)
- 추가: GameBase.MaxDeltaTime(0.1초)과 ClampDeltaTime — 긴 멈춤 뒤 순간이동 방지
- 추가: FrameStats — 최근 30프레임의 평균·최댓값 (링 버퍼)
- 추가: GameBase.ShowStats — 오른쪽 위에 FPS와 작업 시간(W)
- 테스트: FrameStatsTests 6개 (모두 11개)
- 데모: ShowStats 켜기, H로 무거운 프레임 실험
