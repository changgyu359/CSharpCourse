using ConsoleDefenseGame.Engine;

namespace ConsoleDefenseGame.Game;

public static class SpriteLibrary
{
    // 방어 포탑 (플레이어) 스프라이트 (크기: 5x3)
    public static SpriteAnimationClip TurretIdle => new(
        "Idle",
        new List<string[]>
        {
            new[]
            {
                " [O]= ",
                "|=|==>",
                " [O]= "
            },
            new[]
            {
                " [o]= ",
                "|=|==>",
                " [o]= "
            }
        },
        0.35f,
        true
    );

    public static SpriteAnimationClip TurretShoot => new(
        "Shoot",
        new List<string[]>
        {
            new[]
            {
                " [O]=*",
                "|===>>",
                " [O]=*"
            },
            new[]
            {
                " [O]= ",
                "|=|==>",
                " [O]= "
            }
        },
        0.08f,
        false
    );

    // 방어 성벽 (기지) 스프라이트 (크기: 4x22)
    public static SpriteAnimationClip WallNormal => new(
        "Normal",
        new List<string[]>
        {
            Enumerable.Repeat("[##]", 22).ToArray()
        },
        1.0f,
        true
    );

    public static SpriteAnimationClip WallDamaged => new(
        "Damaged",
        new List<string[]>
        {
            Enumerable.Repeat("[::]", 22).ToArray(),
            Enumerable.Repeat("[..]", 22).ToArray()
        },
        0.25f,
        true
    );

    // 일반 적 (보병 슬라임/고블린) 스프라이트 (크기: 4x2)
    public static SpriteAnimationClip GruntWalk => new(
        "Walk",
        new List<string[]>
        {
            new[]
            {
                "<o_o",
                " / \"
            },
            new[]
            {
                "<o_o",
                " \ /"
            }
        },
        0.18f,
        true
    );

    // 빠른 적 (돌격 드론) 스프라이트 (크기: 5x2)
    public static SpriteAnimationClip RunnerWalk => new(
        "Walk",
        new List<string[]>
        {
            new[]
            {
                "<=X=>",
                " ~ ~ "
            },
            new[]
            {
                "<=+=>",
                "~ ~ ~"
            }
        },
        0.10f,
        true
    );

    // 중장갑 적 (골렘 탱크) 스프라이트 (크기: 6x4)
    public static SpriteAnimationClip TankWalk => new(
        "Walk",
        new List<string[]>
        {
            new[]
            {
                " /##\ ",
                "<[@@]|",
                "|[__]|",
                " O  O "
            },
            new[]
            {
                " /##\ ",
                "<[@@]|",
                "|[__]|",
                "  OO  "
            }
        },
        0.28f,
        true
    );

    // 투사체 스프라이트 (크기: 3x1)
    public static SpriteAnimationClip BulletFly => new(
        "Fly",
        new List<string[]>
        {
            new[] { "==>" },
            new[] { "--*" }
        },
        0.07f,
        true
    );

    // 폭발 이펙트 스프라이트 (크기: 5x3)
    public static SpriteAnimationClip ExplosionClip => new(
        "Boom",
        new List<string[]>
        {
            new[]
            {
                "  *  ",
                " *#* ",
                "  *  "
            },
            new[]
            {
                " \|/ ",
                "- # -",
                " /|\ "
            },
            new[]
            {
                ". . .",
                " . . ",
                ". . ."
            }
        },
        0.07f,
        false
    );
}
