using System.Diagnostics;
using Tools;

namespace Basics
{
    /// <summary>
    /// Klasse, um zu überprüfen, ob eine Eingabe in
    /// einem Intervall von zwei Datums-Werten liegt.
    /// </summary>
    public class DateRangeValidation : BaseRangeValidation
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
        public DateRangeValidation(string fieldname, string displayFieldName, DateTime minValue, bool includeMinimum, DateTime maxValue, bool includeMaximum)
            : this(fieldname, displayFieldName, minValue, true, includeMinimum, maxValue, true, includeMaximum)
        {
            Debug.Assert(minValue < maxValue);
        }

        /// <summary>
        /// Construktor fuer die offenen Intervallle
        /// </summary>
        /// <param name="fieldname"></param>
        /// <param name="displayFieldName">Feldname fuer die Anzeige</param>
        /// <param name="value">Wert</param>
        /// <param name="isMinValue">true, wenn der Wert der minimale Wert ist, false wenn der Wert der maximale Wert ist</param>
        /// <param name="include">true, wenn der Wert Teil des Intervalle ist, false sonst</param>
        public DateRangeValidation(string fieldname, string displayFieldName, DateTime value, bool isMinValue, bool include)
            : this(fieldname, displayFieldName, value, isMinValue, include, value, !isMinValue, include)
        {
        }

        private DateRangeValidation(string fieldname, string displayFieldName, DateTime minValue, bool checkMinimum, bool includeMinimum, DateTime maxValue, bool checkMaximum, bool includeMaximum)
            : base(fieldname, displayFieldName, checkMinimum, includeMinimum, checkMaximum, includeMaximum)
        {
            _minValue = minValue.Date;
            _maxValue = maxValue.Date;
        }

        public override bool ValidateInput(object obj, BaseObject bo, ref string error)
        {
            bool result = false;
            try
            {
                DateTime value = System.Convert.ToDateTime(obj);
                result = CheckInput<DateTime>(value.Date, _minValue.Date, _maxValue.Date, ref error);
            }
            catch (Exception ex)
            {
                ShowConvertError(obj, "DateTime", ex);
                error = Resource.ResourceManager.GetMessageFromResource("NumericValidation_Error", DisplayFieldName);
            }
            return result;
        }

        private readonly DateTime _minValue;
        private readonly DateTime _maxValue;
    }
}
