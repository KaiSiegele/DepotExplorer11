using System.Diagnostics;
using Basics;
using Persistence;

namespace DepotData
{
    public class BankDataObject : BaseDataObject
    {
        public BankDataObject(BaseObject bank, Addresse addresse = null)
            : base(bank)
        {
            _addresse = addresse;
        }

        protected override bool ExecuteCommand(CommandTyp commandTyp)
        {
            BaseObject.CheckParameter<Bank>(commandTyp.ToString() + " Bank", MainObject);
            if (commandTyp == CommandTyp.Remove)
            {
                Debug.Assert(_addresse == null);
                _addresse = new Addresse();
                _addresse.OwnerId = MainObject.Id;
                _addresse.OwnerType = OwnerType.Bank;
            }
            Debug.Assert(_addresse != null);

            return CommandInterpreter.ExecuteCommand(commandTyp, new BankCommand(MainObject, new BankQuery(), CachedData.Banken, _addresse));
        }

        private Addresse _addresse = null;
    }
}
