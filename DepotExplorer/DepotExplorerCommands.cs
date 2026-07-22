using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;

namespace DepotExplorer
{
    public class DepotExplorerCommands
    {
        public static readonly RoutedUICommand ViewBaseObject = new RoutedUICommand("ViewBaseObject", "ViewBaseObject", typeof(DepotExplorerCommands));

        public static readonly RoutedUICommand SaveAndClose = new RoutedUICommand("SaveAndClose", "SaveAndClose", typeof(DepotExplorerCommands));

        public static readonly RoutedUICommand InsertKursWert = new RoutedUICommand("InsertKurswert", "InsertKurswert", typeof(DepotExplorerCommands));
        public static readonly RoutedUICommand RemoveKursWert = new RoutedUICommand("RemoveKurswert", "RemoveKurswert", typeof(DepotExplorerCommands));
        public static readonly RoutedUICommand ExtendKursWerte = new RoutedUICommand("ExtendKursWerte", "ExtendKursWerte", typeof(DepotExplorerCommands));

        public static readonly RoutedUICommand InsertBestand = new RoutedUICommand("InsertBestand", "InsertBestand", typeof(DepotExplorerCommands));
        public static readonly RoutedUICommand RemoveBestand = new RoutedUICommand("RemoveBestand", "RemoveBestand", typeof(DepotExplorerCommands));
        public static readonly RoutedUICommand ExtendBestaende = new RoutedUICommand("ExtendBestaende", "ExtendBestaende", typeof(DepotExplorerCommands));

        public static readonly RoutedUICommand ManageZuordnungen = new RoutedUICommand("ManageZuordnungen", "ManageZuordnungen", typeof(DepotExplorerCommands));

        public static readonly RoutedUICommand InsertZuordnung = new RoutedUICommand("InsertZuordnung", "InsertZuordnung", typeof(DepotExplorerCommands));
        public static readonly RoutedUICommand RemoveZuordnung = new RoutedUICommand("RemoveZuordnung", "RemoveZuordnung", typeof(DepotExplorerCommands));

        public static readonly RoutedUICommand LoadDepotUebersichtPosten = new RoutedUICommand("LoadDepotUebersichtPosten", "LoadDepotUebersichtPosten", typeof(DepotExplorerCommands));
        public static readonly RoutedUICommand LoadJahresAbschlussPosten = new RoutedUICommand("LoadJahresAbschlussPosten", "LoadJahresAbschlussPosten", typeof(DepotExplorerCommands));
        public static readonly RoutedUICommand LoadDepotEntwicklungPosten = new RoutedUICommand("LoadDepotEntwicklungPosten", "LoadDepotEntwicklungPosten", typeof(DepotExplorerCommands));
        public static readonly RoutedUICommand LoadFondEntwicklungPosten = new RoutedUICommand("LoadFondEntwicklungPosten", "LoadFondEntwicklungPosten", typeof(DepotExplorerCommands));
    }

}
