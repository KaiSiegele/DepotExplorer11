using Basics;
using Persistence;
using System;

namespace DepotData
{
    public class DepotDataObject : BaseDataObject
    {
        public DepotDataObject(BaseObject depot, Bestaende bestaende = null, Zuordnungen zuordnungen = null)
            : base(depot)
        {
            _bestaende = bestaende;
            _zuordnungen = zuordnungen;
        }

        protected override bool ExecuteCommand(CommandTyp commandTyp)
        {
            BaseObject.CheckParameter<Depot>(commandTyp.ToString() + " Depot", MainObject);
            return CommandInterpreter.ExecuteCommand(commandTyp, new DepotCommand(MainObject, new DepotQuery(), CachedData.Depots, _bestaende, _zuordnungen));
        }

        private readonly Bestaende _bestaende;
        private readonly Zuordnungen _zuordnungen;
    }
}
