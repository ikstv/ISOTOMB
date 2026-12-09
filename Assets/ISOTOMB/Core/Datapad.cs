namespace Isotomb.Core
{
    public enum Holder { Body, Npc, Player, Base }

    public readonly struct Datapad
    {
        public int Id { get; }
        public Holder Holder { get; }
        internal Datapad(int id, Holder holder) { Id = id; Holder = holder; }
        internal Datapad MoveTo(Holder holder) => new Datapad(Id, holder);
    }
}
