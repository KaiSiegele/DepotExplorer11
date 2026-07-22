using System;
using System.Collections.Generic;
using System.Windows;
using UserInterface;
using Persistence;
using DepotData;
using Tools;

namespace DepotExplorer
{
    /// <summary>
    /// Hauptfenster der Anwendung
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        #region Eventhandler
        private void OnCommandExecuted(object sender, CommandEventArgs args)
        {
            if (args.Result == false)
            {
                Prompts.ShowError(Resource.Title, args.Error.Description);
            }
        }

        private void OnWindowClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (connected)
            {
                string objectsEditing;
                if (CheckForEditings(out objectsEditing))
                {
                    string foundEditings = string.Format(Resource.DataAreChanged, objectsEditing);
                    e.Cancel = !Prompts.AskUser(Resource.Title, foundEditings + Resource.TerminateProgramm);
                }
            }
        }
        
        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            CommandInterpreter.Executed += OnCommandExecuted;

            Starter.LoadCaches();

            connected = true;
        }

        private void OnWindowClosed(object sender, EventArgs e)
        {
            if (connected)
            {
                CommandInterpreter.Executed -= OnCommandExecuted;
            }
        }
        #endregion

        /// <summary>
        /// Stellt fest, ob in einem Editor noch Objekte geändert wurden
        /// </summary>
        /// <param name="objectsEditing">Liste von Objekten, die gerade geändert werden</param>
        /// <returns>true, wenn gerade Objekte geändert werden, false sonst</returns>
        private bool CheckForEditings(out string objectsEditing)
        {
            List<Tuple<int, string>> lstControls = new List<Tuple<int, string>>();
            Action<int, string> addEntry = (controlId, typename) =>
            {
                lstControls.Add(new Tuple<int, string>(controlId, typename));
            };
            addEntry(Constants.BankEditControlID, Resource.Bank);
            addEntry(Constants.DepotEditControlID, Resource.Depot);
            addEntry(Constants.FondEditControlID, Resource.Fond);
            addEntry(Constants.AktieEditControlID, Resource.Aktie);
            addEntry(Constants.JahrEditControlID, Resource.Year);

            List<string> lstObjectsEditing = new List<string>();

            foreach (var control in lstControls)
            {
                if (UserEditings.HasUserEditing(control.Item1, true))
                {
                    lstObjectsEditing.Add(control.Item2);
                }
            }

            if (lstObjectsEditing.Count > 0)
            {
                objectsEditing = Misc.GetNamesAsString(lstObjectsEditing);
                return true;
            }
            else
            {
                objectsEditing = string.Empty;
                return false;
            }
        }

        private bool connected = false;
    }
}
