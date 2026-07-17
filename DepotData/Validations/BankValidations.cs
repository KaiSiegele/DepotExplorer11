using Basics;
using Tools;

namespace DepotData
{
    /// <summary>
    /// Ueberprüft für eine Bank, dass die eingegebene 
    /// Bankleitzahl das richtige Format hat
    /// </summary>
    internal class BLZValidation : StringValidation
    {
        public BLZValidation()
            : base("Blz", Resources.Blz, 5, 8)
        {
        }

        public override bool ValidateInput(object obj, BaseObject bo, ref string error)
        {
            return ValidateInput(obj.ToString(), bo, ref error);
        }

        private bool ValidateInput(string input, BaseObject bo, ref string error)
        {
            bool result = false;
            if (base.ValidateInput(input, ref error))
            {
                if (input.IsIdentificationCode())
                {
                    result = true;
                    var bankFound = CachedData.Banken.GetBankByBlz(input);
                    if (bankFound != null)
                    {
                        if (bo.Id != bankFound.Id)
                        {
                            result = false;
                            error = Resources.BlzValidation_NotUnique;
                        }
                    }
                }
                else
                {
                    error = Resources.BlzValidation_WrongFormat;
                }
            }
            return result;
        }
    }
}
