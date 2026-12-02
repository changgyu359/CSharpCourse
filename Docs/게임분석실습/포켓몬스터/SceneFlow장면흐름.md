# 내 게임에 몇개의 장면이 있으면 좋을까?

타이틀 : 게임시작, 게임 종료, 설정
일시 정지: 음량 조절,재개,타이틀로(사실 일시정지는 씬을 따로 만들필요는 없다.)
게임 : 게임 조작, 플레이
결과 : 점수, 골드 획득
상점 : 아이템 구매


타이틀이 있고 제목은 MonsterCollector
게임 : Field와 Battle이 있어야해. 숲을 돌아다니다 인카운트를 만나면 미리 정의된 몬스터들을 랜덤으로 만나
결과 : 전투결과가 저장이 되어야 해
상점 : 포켓몬 볼같은걸 파는 특정 지역이 있고 여기의 상점에서 볼을 살 수 있음



나누었다! 연결. 어떤 재미를 부여하면 될까?


//단일 책임 원칙
class SceneManager
{
    Scene 현재;
    Scene 다음;

    현재 실행 중인 씬을 다음 씬으로 변경하라 기능 <- 함수 '이름?반환?'

}

abstract class Scene
{
    Enter()/ Update()/ Exit()
}



class titleScene: 타이틀은 엔터할때 뭐해야할까 뭘 갱신해야하고 뭘 나갈때 해야하는가?
{
    public override Enter(){ // }
}
class FieldScene

class BattleScene


////
프롬프트
grill me
인터뷰해줘 내가 지금부터 ~~게임을 만들거야
ai와 인터뷰하며 기획의 뼈대를 세우고 놓친 기획을 보강한다.