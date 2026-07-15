using Basics;
using System.Data;
using System.Data.OleDb;

namespace Persistence
{
    /// <summary>
    /// Klasse, um eine Access-Datenbank, auf der 
    /// das Programm zugreift, zu verwalten
    /// </summary>
    internal class OleDbDatabase : Database
    {
        #region Ueberschreibungen der Basisklasse
        public override bool IsOpen()
        {
            return IsDatabaseOpen;
        }

        public override bool Open(string connectionString, Error error)
        {
            if (!IsDatabaseOpen)
            {
                try
                {
                    connection.ConnectionString = connectionString;
                    connection.Open();
                    IsDatabaseOpen = true;
                }
                catch (Exception ex)
                {
                    DatabaseTools.HandleError(ownClassName, "Open", ex, error);
                }
                return IsDatabaseOpen;
            }
            return false;
        }

        public override bool Close(Error error)
        {
            try
            {
                connection.Close();
                IsDatabaseOpen = false;
            }
            catch (Exception ex)
            {
                DatabaseTools.HandleError(ownClassName, "Close", ex, error);
            }
            return !IsDatabaseOpen;
        }

        public override bool LoadTable(string query, DataTable dt, Error error)
        {
            bool result = false;
            OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection);
            try
            {
                adapter.Fill(dt);
                result = true;
            }
            catch (Exception ex)
            {
                DatabaseTools.HandleError(ownClassName, "LoadTable", ex, error);
            }
            finally
            {
                adapter.Dispose();
            }
            return result;
        }

        public override bool LoadObject(string query, BaseObject bo, Error error)
        {
            bool result = false;
            using (OleDbCommand cmd = new OleDbCommand(query, connection))
            {
                result = LoadObject(cmd, bo, error);
            }
            return result;
        }

        public override bool LoadObject(string query, BaseObject bo, IEnumerable<string> fields, Error error)
        {
            bool result = false;
            using (OleDbCommand cmd = new OleDbCommand(query, connection))
            {
                if (UpdateParams(cmd, bo, fields))
                {
                    result = LoadObject(cmd, bo, error);
                }
                else
                {
                    DatabaseTools.HandleError(ownClassName, "LoadObject", "Fehler beim Aktualieren der Parameter aus " + bo.ToString(), error);
                }
            }
            return result;
        }

        public override bool LoadObjects<T>(string query, BaseObjects bos, Error error)
        {
            bool result = false;
            OleDbDataReader? rdr = null;

            OleDbCommand cmd = new OleDbCommand(query, connection);
            try
            {
                rdr = cmd.ExecuteReader();
                result = DatabaseTools.LoadObjects<T>(rdr, query, bos, error);
            }
            catch (Exception ex)
            {
                DatabaseTools.HandleError(ownClassName, "LoadObjects<T>", ex, error);
            }
            finally
            {
                cmd.Dispose();
                if (rdr != null)
                {
                    rdr.Dispose();
                }
            }
            return result;
        }


        public override bool Execute(string query, BaseObject bo, IEnumerable<string> fields, Error error)
        {
            bool result = false;
            OleDbCommand cmd = new OleDbCommand(query, connection);

            TryAddToTransaction(cmd);
            try
            {
                if (UpdateParams(cmd, bo, fields))
                {
                    int count = cmd.ExecuteNonQuery();
                    result = true;
                }
                else
                {
                    DatabaseTools.HandleError(ownClassName, "Execute", "Fehler beim Aktualieren der Parameter aus " + bo.ToString(), error);
                }
            }
            catch (Exception ex)
            {
                DatabaseTools.HandleError(ownClassName, "Execute", ex, error);
            }
            finally
            {
                cmd.Dispose();
            }

            return result;
        }

        public override bool IsTransactionExecuting()
        {
            return actualTransaction != null;
        }

        public override bool StartTransaction(Error error)
        {
            bool result = false;
            try
            {
                actualTransaction = connection.BeginTransaction();
                result = true;
            }

            catch (Exception ex)
            {
                DatabaseTools.HandleError(ownClassName, "StartTransaction", ex, error);
                actualTransaction = null;
            }
            return result;
        }

        public override bool FinishTransaction(bool successful, Error error)
        {
            bool result = false;
            try
            {
                if (successful)
                {
                    actualTransaction.Commit();
                }
                else
                {
                    actualTransaction.Rollback();
                }
                result = true;
            }
            catch (Exception ex)
            {
                DatabaseTools.HandleError(ownClassName, "FinishTransaction", ex, error);
            }
            finally
            {
                actualTransaction.Dispose();
                actualTransaction = null;
            }
            return result;
        }
        #endregion

        private bool LoadObject(OleDbCommand cmd, BaseObject bo, Error error)
        {
            bool result = false;
            OleDbDataReader? rdr = null;

            try
            {
                rdr = cmd.ExecuteReader();
                result = DatabaseTools.LoadObject(rdr, bo, error);
            }
            catch (Exception ex)
            {
                DatabaseTools.HandleError(ownClassName, "LoadObject", ex, error);
            }
            finally
            {
                if (rdr != null)
                {
                    rdr.Dispose();
                }
            }
            return result;
        }

        private bool UpdateParams(OleDbCommand command, BaseObject bo, IEnumerable<string> fields)
        {
            bool result = true;
            foreach (var field in fields)
            {
                object obj = bo.GetValue(field);
                if (obj != null)
                {
                    string param = "@" + field.ToLower();
                    command.Parameters.Add(new OleDbParameter(param, obj));
                }
                else
                {
                    result = false;
                }
            }
            return result;
        }

        private void TryAddToTransaction(OleDbCommand cmd)
        {
            if (IsTransactionExecuting())
            {
                cmd.Transaction = actualTransaction;
            }
        }

        private bool IsDatabaseOpen
        {
            get;
            set;
        }


        private static readonly string ownClassName = "OleDbDatabase";

        private OleDbConnection connection = new OleDbConnection();
        private OleDbTransaction actualTransaction = null;
    }
}
