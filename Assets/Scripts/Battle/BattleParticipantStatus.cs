/// <summary>
/// Aggregate for a participant's HP during one battle.
/// Player and enemy use the same damage and defeat rules.
/// </summary>
public sealed class BattleParticipantStatus
{
    public HitPoints Hp { get; private set; }

    private BattleParticipantStatus(HitPoints initialHp)
    {
        Hp = initialHp;
    }

    public static BattleParticipantStatus StartPlayerBattle(int level)
    {
        return new BattleParticipantStatus(new HitPoints(InitialHpForPlayerLevel(level)));
    }

    public static BattleParticipantStatus StartEnemyBattle(int configuredHp)
    {
        return new BattleParticipantStatus(new HitPoints(configuredHp));
    }

    public bool IsDefeated => Hp.Value == 0;

    public bool TakeDamage(int damage)
    {
        Hp = Hp.TakeDamage(damage);
        return IsDefeated;
    }

    public static int InitialHpForPlayerLevel(int level)
    {
        // Level-based scaling is not implemented yet; every battle starts at 100 HP.
        return 100;
    }
}
