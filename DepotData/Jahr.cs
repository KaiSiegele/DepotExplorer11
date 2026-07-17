using Basics;
using Tools;

namespace DepotData
{
    public class Jahr : BaseObject
    {
        public override string ToString()
        {
            return Resources.Jahr + " " + Name;
        }
    }

    public class Jahre : BaseObjects
    {
        public override string ToString()
        {
            return Misc.GetNumberDescription(Count, Resources.Jahr, Resources.Jahre);
        }

        public int DefaultId
        {
            get
            {
                if (Keys.Any())
                {
                    return Keys.Max();
                }
                else
                {
                    return BaseObject.NotSpecified;
                }
            }
        }
    }
}
