using Basics;
using Persistence;

namespace DepotData
{
    public class AktieDataObject : WertpapierDataObject
    {
        public AktieDataObject(BaseObject aktie, Kurse kurse = null)
            : base(aktie)
        {
            _kurse = kurse;
        }

        protected override bool ExecuteCommand(CommandTyp commandTyp)
        {
            BaseObject.CheckParameter<Aktie>(commandTyp.ToString() + " Aktie", MainObject);
            return CommandInterpreter.ExecuteCommand(commandTyp, new WertpapierCommand(MainObject, new AktieQuery(), CachedData.Aktien, _kurse));
        }

        private readonly Kurse _kurse = null;
    }
}
