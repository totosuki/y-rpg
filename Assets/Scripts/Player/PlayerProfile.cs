public sealed class PlayerProfile
{
    public PlayerName Name { get; private set; }
    public PlayerLevel Level { get; private set; }
    public PlayerXp Xp { get; private set; }

    public PlayerProfile(PlayerName name, PlayerLevel level, PlayerXp xp)
    {
        Name = name;
        Level = level;
        Xp = xp;
    }

    public void ChangeName(PlayerName name)
    {
        Name = name;
    }

    public void ChangeLevel(PlayerLevel level)
    {
        Level = level;
    }

    public void ChangeXp(PlayerXp xp)
    {
        Xp = xp;
    }

}
