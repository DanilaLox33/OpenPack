public interface ISaveSystem 
{
    public void Save<TValue>(TValue value);

    public TValue Load<TValue>();

    public void SaveForKey<TValue>(TValue value, string key);
    public TValue LoadForKey<TValue>(string key);
}
