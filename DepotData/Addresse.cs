using Basics;

namespace DepotData
{
    public enum OwnerType
    {
        None,
        Bank,
    }
    
    public class Addresse : BaseObject
    {
        internal static void AddValidations()
        {
            BaseValidations.AddValidation<Addresse>(new StringValidation("Strasse", Resources.Strasse, 4, 28));
            BaseValidations.AddValidation<Addresse>(new StringValidation("Hausnummer", Resources.Hausnummer, 1, 4));
            BaseValidations.AddValidation<Addresse>(new PLZValidation(Resources.PLZ));
            BaseValidations.AddValidation<Addresse>(new OrtValidation(Resources.Ort));
            BaseValidations.AddValidation<Addresse>(new LandValidation(Resources.Land));
        }

        public static Addresse CreateAddresse(int ownerId, OwnerType ownerType)
        {
            Addresse addresse = BaseObject.CreateDefault<Addresse>(ObjectState.Inserted);
            addresse.Id = MetaData.GetNextObjectId(MetaData.ObjektTypID.Addresse);
            addresse.OwnerId = ownerId;
            addresse.OwnerType = ownerType;
            return addresse;
        }

        public Addresse()
        {
            OwnerId = BaseObject.NotSpecified;
            OwnerType = DepotData.OwnerType.None;
            Strasse = string.Empty;
            Hausnummer = string.Empty;
            PLZ = string.Empty;
            Ort = string.Empty;
            Land = string.Empty;
        }

        public override string ToString()
        {
            return string.Format("Adresse {0} {1}", PLZ, Ort);
        }

        public int OwnerId { get; set; }
        public OwnerType OwnerType { get; set; }
        public string Strasse { get; set; }
        public string Hausnummer { get; set; }
        public string PLZ { get; set; }
        public string Ort { get; set; }
        public string Land { get; set; }
    }
}
