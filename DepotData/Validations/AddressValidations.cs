using Basics;
using Tools;

namespace DepotData
{
    /// <summary>
    /// Ueberprüft für eine Addresse, dass die eingegebene 
    /// Postleitzahl das richtige Format hat
    /// </summary>
    internal class PLZValidation : StringValidation
    {
        public PLZValidation(string displayFieldName)
            : base("PLZ", displayFieldName, 5)
        {
        }

        public override bool ValidateInput(object obj, BaseObject bo, ref string error)
        {
            return ValidatePLZ(obj.ToString(), ref error);
        }

        private bool ValidatePLZ(string input, ref string error)
        {
            bool result = false;
            if (base.ValidateInput(input, ref error))
            {
                if (input.AreAllDigits())
                {
                    result = true;
                }
                else
                {
                    error = Resources.PLZValidation_WrongFormat;
                }
            }
            return result;
        }
    }

    /// <summary>
    /// Ueberprüft für eine Addresse, dass der eingegebene 
    /// Ort das richtige Format hat
    /// </summary>
    internal class OrtValidation : StringValidation
    {
        public OrtValidation(string displayFieldName)
            : base("Ort", displayFieldName, 2, 30)
        {

        }

        public override bool ValidateInput(object obj, BaseObject bo, ref string error)
        {
            return ValidateOrt(obj.ToString(), ref error);
        }

        private bool ValidateOrt(string input, ref string error)
        {
            bool result = false;
            if (base.ValidateInput(input, ref error))
            {
                if (input.IsLocationName())
                {
                    result = true;
                }
                else
                {
                    error = Resources.OrtValidation_WrongFormat;
                }
            }
            return result;
        }
    }

    /// <summary>
    /// Ueberprüft für eine Addresse, dass das eingegebene 
    /// Land das richtige Format hat
    /// </summary>
    internal class LandValidation : StringValidation
    {
        public LandValidation(string displayFieldName)
            : base("Land", displayFieldName, 3, 30)
        {
        }

        public override bool ValidateInput(object obj, BaseObject bo, ref string error)
        {
            return ValidateOrt(obj.ToString(), ref error);
        }

        private bool ValidateOrt(string input, ref string error)
        {
            bool result = false;
            if (base.ValidateInput(input, ref error))
            {
                if (input.IsLocationName()  || input.IsAbbreviation())
                {
                    result = true;
                }
                else
                {
                    error = Resources.LandValidation_WrongFormat;
                }
            }
            return result;
        }
    }
}
