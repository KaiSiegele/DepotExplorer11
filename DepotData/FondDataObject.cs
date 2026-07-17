using Basics;
using Persistence;

namespace DepotData
{
    public class FondDataObject : WertpapierDataObject
    {
        public FondDataObject(BaseObject fond, Kurse kurse = null)
            : base(fond)
        {
            _kurse = kurse;
        }

        protected override bool ExecuteCommand(CommandTyp commandTyp)
        {
            BaseObject.CheckParameter<Fond>(commandTyp.ToString() + " Fond", MainObject);
            return CommandInterpreter.ExecuteCommand(commandTyp, new WertpapierCommand(MainObject, new FondQuery(), CachedData.Fonds, _kurse));
        }

        private readonly Kurse _kurse = null;
    }
}
