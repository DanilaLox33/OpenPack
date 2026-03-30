public sealed class DustCurrency : GameCurrency
{
    public override void Initialize()
    {
        var data = saveSystem.Load<DustCurrency>();
        Count = data?.currentCount ?? 40;
    }
}