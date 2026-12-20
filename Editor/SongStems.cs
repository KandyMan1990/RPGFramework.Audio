namespace RPGFramework.Audio.Editor
{
    /// <summary>A song a provider lists, by name, with the channels it takes: one a stem.</summary>
    internal sealed class SongStems
    {
        internal readonly string Name;
        internal readonly int    Stems;

        internal SongStems(string name, int stems)
        {
            Name  = name;
            Stems = stems;
        }
    }
}
