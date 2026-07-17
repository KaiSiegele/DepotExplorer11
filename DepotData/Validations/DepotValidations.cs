using Basics;
using System;
using System.Collections.Generic;
using System.Text;
using Tools;

namespace DepotData.Validations
{

    /// <summary>
    /// Ueberprüft für ein Depot, dass die eingegebene 
    /// Kontonummer das richtige Format hat
    /// </summary>
    internal class KontoNummerValidation : StringValidation
    {
        public KontoNummerValidation()
            : base("KontoNummer", Resources.KontoNummer, 12, 18)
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
                if (input.IsKontoNummer())
                {
                    result = true;
                    var depotFound = CachedData.Depots.GetDepotByKontoNummer(input);
                    if (depotFound != null)
                    {
                        if (bo.Id != depotFound.Id)
                        {
                            result = false;
                            error = Resources.KontoNummer_NotUnique;
                        }
                    }
                }
                else
                {
                    error = Resources.KontoNummer_WrongFormat;
                }
            }
            return result;
        }
    }
}
