using System.Diagnostics;
using Tools;

namespace Basics
{
    /// <summary>
    /// Basisklasse, um den Inhalt eines Feldes eines Objekts zu ueberpruefen
    /// </summary>
    public abstract class BaseValidation
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="fieldName">Feldname</param>
        /// <param name="displayFieldName">Feldname fuer die Anzeige</param>
        protected BaseValidation(string fieldName, string displayFieldName)
        {
            FieldName = fieldName;
            DisplayFieldName = displayFieldName;
        }

        /// <summary>
        /// Prueft ob die Eingabe fuer das Feld korrekt ist
        /// </summary>
        /// <param name="obj">Eingabe</param>
        /// <param name="bo">Zu aendernders Objekt</param>
        /// <param name="error">Fehler, falls Eingabe falsch</param>
        /// <returns>Eingabe korrekt</returns>
        public abstract bool ValidateInput(object obj, BaseObject bo, ref string error);
        
        /// <summary>
        /// Feldname fuer den Zugriff auf das Objekt
        /// </summary>
        public string FieldName { get; private set; }

        /// <summary>
        /// Zeigt einen Fehler an, dass sich die Eingabe nicht
        /// in den gewuenschten Typ umwandeln lies und eine Exception
        /// ausgeloest wurde
        /// </summary>
        /// <param name="obj">Eingabe</param>
        /// <param name="typeName">Typ, in dem die Eingabe konvertiert werden soll</param>
        /// <param name="ex">Exception</param>
        protected void ShowConvertError(object obj, string typeName, Exception ex)
        {
            string message = string.Format("Fehler bei der Konvertierung von {0} nach {1}: {2}", obj, typeName, ex.Message);
            Log.Write(TraceLevel.Error, "Validation", "ValidateInput", message);
            Debug.Assert(false, message);
        }

        /// <summary>
        /// Feldname fuer die Anzeige in Fehlermeldungen
        /// </summary>
        protected string DisplayFieldName {  get; private set; }
    }

    /// <summary>
    /// Klasse fuer die Ueberpruefung, dass der Wert des
    /// Feldes eine Enumeration ungleich dem Default-Typ ist.
    /// Der Default-Typ wird bei bei den Enumerationen als
    /// leere Auswahl verwendet.
    /// </summary>
    /// <typeparam name="T">Enumerations-Typ</typeparam>
    public class EnumValidation<T> : BaseValidation where T : struct
    {
        public EnumValidation(string fieldname, string displayFieldName)
          : base(fieldname, displayFieldName)
        {
        }

        public override bool ValidateInput(object obj, BaseObject bo, ref string error)
        {
            bool result = false;
            try
            {
                T value;
                if (Enum.TryParse<T>(obj.ToString(), out value))
                {
                    if (value.Equals(default(T)))
                    {
                        error = Resource.ResourceManager.GetMessageFromResource("EnumValidation_NoSelection", DisplayFieldName);
                    }
                    else
                    {
                        result = true;
                    }
                }
                else
                {
                    error = Resource.ResourceManager.GetMessageFromResource("EnumValidation_Error", DisplayFieldName);
                }
            }
            catch (Exception ex)
            {
                ShowConvertError(obj, "Enumeration", ex);
                error = Resource.ResourceManager.GetMessageFromResource("EnumValidation_Error", DisplayFieldName);
            }
            return result;
        }
    }

    /// <summary>
    /// Klasse fuer die Ueberpruefung, dass der Wert des Feldes 
    /// eine Id ist, die auf ein anderes Objekt verweist.
    /// </summary>
    public class LinkValidation : BaseValidation
    {
        public LinkValidation(string fieldname, string displayFieldName)
          : base(fieldname, displayFieldName)
        {
        }

        public override bool ValidateInput(object obj, BaseObject bo, ref string error)
        {
            bool result = false;
            try
            {
                int value = System.Convert.ToInt32(obj);
                if (value == BaseObject.NotSpecified)
                {
                    error = Resource.ResourceManager.GetMessageFromResource("LinkValidation_NotSpecified", DisplayFieldName);
                }
                else
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                ShowConvertError(obj, "Id", ex);
                error = Resource.ResourceManager.GetMessageFromResource("LinkValidation_Error", DisplayFieldName);
            }
            return result;
        }
    }
}