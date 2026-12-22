public sealed class PlayerProfile
{
    public PlayerName Name { get; private set; }

    public PlayerProfile(PlayerName name)
    {
        Name = name;
    }

    public void ChangeName(PlayerName name)
    {
        Name = name;
    }
}