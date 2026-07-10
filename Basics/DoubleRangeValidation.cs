using System.Diagnostics;
using Tools;

namespace Basics
{
    /// <summary>
    /// Klasse, um zu überprüfen, ob eine Eingabe in
    /// einem Intervall von zwei Double-Werten liegt.
    /// </summary>
    public class DoubleRangeValidation : BaseRangeValidation
    {
        /// <summary>
        /// Construktor fuer die geschlossenen Intervallle
        /// </summary>
        /// <param name="fieldname">Feldname</param>
        /// <param name="displayFieldName">Feldname fuer die Anzeige</param>
        /// <param name="minValue">Minimaler Wert</param>
        /// <param name="includeMinimum">true, wenn minimaler Wert Teil des Intervalle ist, false sonst</param>
        /// <param name="maxValue">Maximaler Wert</param>
        /// <param name="includeMaximum">true, wenn maximaler Wert Teil des Intervalle ist, false sonst</param>
        public DoubleRangeValidation(string fieldname, string displayFieldName, double minValue, bool includeMinimum, double maxValue, bool includeMaximum)
            : this(fieldname, displayFieldName, minValue, true, includeMinimum, maxValue, true, includeMaximum)
        {
            Debug.Assert(minValue < maxValue);
        }

        /// <summary>
        /// Construktor fuer die geschlossenen Intervallle
        /// </summary>
        /// <param name="fieldname">Feldname</param>
        /// <param name="displayFieldName">Feldname fuer die Anzeige</param>
        /// <param name="minValue">Minimaler Wert</param>
        /// <param name="includeMinimum">true, wenn minimaler Wert Teil des Intervalle ist, false sonst</param>
        /// <param name="maxValue">Maximaler Wert</param>
        /// <param name="includeMaximum">true, wenn maximaler Wert Teil des Intervalle ist, false sonst</param>

        public DoubleRangeValidation(string fieldname, string displayFieldName, double value, bool isMinValue, bool include)
            : this(fieldname, displayFieldName, value, isMinValue, include, value, !isMinValue, include)
        {
        }

        private DoubleRangeValidation(string fieldname, string displayFieldName, double minValue, bool checkMinimum, bool includeMinimum, double maxValue, bool checkMaximum, bool includeMaximum)
            : base(fieldname, displayFieldName, checkMinimum, includeMinimum, checkMaximum, includeMaximum)
        {
            _minValue = minValue;
            _maxValue = maxValue;
        }

        public override bool ValidateInput(object obj, BaseObject bo, ref string error)
        {
            bool result = false;
            try
            {
                double value = System.Convert.ToDouble(obj);
                result = CheckInput<double>(value, _minValue, _maxValue, ref error);
            }
            catch (Exception ex)
            {
                ShowConvertError(obj, "double", ex);
                error = Resource.ResourceManager.GetMessageFromResource("NumericValidation_Error", FieldName);
            }
            return result;
        }

        private readonly double _minValue;
        private readonly double _maxValue;
    }
}
