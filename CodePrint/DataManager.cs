using Data.DataContextProvider;
using HelperData;
using HelperData.Common;
using HelperData.Context;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace CodePrint
{
    public partial class DataManager
    {
        private DataContext _dc = new DataContext();
        public DataManager(DataContext dc)
        {
            _dc = dc;
        }

        //public void Connect(string user, string pass, string stringConnectionName)
        //{
        //    _dc = DataContextProvider.GetDataContext(user, pass, stringConnectionName);
        //}

        public DataTable GetArticle(string code)
        {
            StringBuilder commandText = new StringBuilder();
            commandText.Append("select DISTINCT id_articulo, articulo ");
            commandText.Append(" from ARTICULO ");
            commandText.AppendFormat(" WHERE codigo = '{0}'", code.Trim());
            commandText.AppendFormat(" OR codProv = '{0}'", code.Trim());

            System.Data.Common.DbCommand command = _dc.GetSqlStringCommand(commandText.ToString());

            return _dc.ExecuteDataTable(command);
        }

        public DataTable DataGridToDatatable(DataGridView grdData)
        {
            DataTable dt = new DataTable();
            foreach (DataGridViewColumn col in grdData.Columns)
            {
                dt.Columns.Add(col.Name);
            }

            foreach (DataGridViewRow row in grdData.Rows)
            {
                DataRow dRow = dt.NewRow();
                foreach (DataGridViewCell cell in row.Cells)
                {
                    dRow[cell.ColumnIndex] = cell.Value;
                }
                dt.Rows.Add(dRow);
            }
            return dt;
        }
    }
}
