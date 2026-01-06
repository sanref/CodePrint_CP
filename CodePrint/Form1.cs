using DevExpress.XtraReports.UI;
using HelperData.Common;
using HelperData.Context;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CodePrint
{
    public partial class Form1 : Form
    {
        DataContext _dc = null;
        bool validData = false;
        DataTable _gridSource;
        DateTime _lastKeystroke = new DateTime(0);
        List<char> _barcode = new List<char>(10);
        public Form1()
        {
            InitializeComponent();
            conectToDB();

            _gridSource = new DataTable();
            _gridSource.Columns.Add("Code", typeof(System.String));
            _gridSource.Columns.Add("Article", typeof(System.String));
            _gridSource.Columns.Add("Qty", typeof(System.Int32));

            // Set KeyPreview object to true to allow the form to process 
            // the key before the control with focus processes it.
            this.KeyPreview = true;
        }

        private void conectToDB()
        {
            try
            {
                string user = "";
                string pass = "";
                if (File.Exists(Application.StartupPath + "\\Param.ini"))
                {
                    string line;
                    int cont = 0;

                    StreamReader fileCon = new StreamReader(Application.StartupPath + "\\Param.ini");
                    while ((line = fileCon.ReadLine()) != null)
                    {
                        if (cont == 0)
                            user = line;
                        else
                            pass = line;
                        cont++;
                    }

                    fileCon.Close();
                }
                ConnectionStringSettings settings;
                settings = ConfigurationManager.ConnectionStrings["gx_conn"];
                string conn = settings.ConnectionString;
                string provName = settings.ProviderName;

                _dc = new DataContext(user, pass, conn, provName);
                if(_dc == null)
                    MessageBox.Show("No se pudo establecer conexion a la Base", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch
            {

            }
            
        }

        private void txtCode_Leave(object sender, EventArgs e)
        {
            try
            {
                validData = false;
                if (!string.IsNullOrEmpty(txtCode.Text))
                {
                    DataTable dtArticle;
                    DataManager dm = new DataManager(_dc);
                    dtArticle = dm.GetArticle(txtCode.Text.Trim());
                    if (dtArticle.Rows.Count > 0)
                    {
                        validData = true;
                        txtArticle.Text = dtArticle.Rows[0].ItemArray[1].ToString();
                    }
                    else
                        txtArticle.Text = "";
                }
                else
                    txtArticle.Text = "";

            }
            catch (Exception ex)
            {

            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (validData && !string.IsNullOrEmpty(txtQty.Text))
                {
                    DataRow rowP = _gridSource.NewRow();
                    rowP["Article"] = txtArticle.Text.Trim();
                    rowP["Code"] = txtCode.Text.Trim();
                    rowP["Qty"] = txtQty.Text.Trim();
                    _gridSource.Rows.Add(rowP);

                    grdData.DataSource = _gridSource;

                    //grdData.Rows.Add(txtCode.Text.Trim(), txtArticle.Text.Trim(), txtQty.Text.Trim());
                    validData = false;
                    txtCode.Text = "";
                    txtArticle.Text = "";
                    txtQty.Text = "";
                    txtCode.Focus();
                }
                
            }
            catch
            {

            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Seguro desea Salir", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                e.Cancel = true;
        }

        private void txtCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                txtCode_Leave(null, null);
            }
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                btnAdd_Click(null, null);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DataManager dm = new DataManager(_dc);
            DataTable table = dm.DataGridToDatatable(grdData);
            DataTable tablePrint = table.Clone();

            foreach(DataRow row in table.Rows)
            {
                for(int i = 0; i< NullHelper.NullToInteger(row["Qty"],0); i++)
                {
                    DataRow rowP = tablePrint.NewRow();
                    rowP["Article"] = row["Article"];
                    rowP["Code"] = row["Code"].ToString().ToUpper();
                    tablePrint.Rows.Add(rowP);
                }
            }

            //DataSet ds = new DataSet();
            //ds.Tables.Add(tablePrint);

            XtraReport2 report = new XtraReport2();
            report.DataSource = tablePrint;
            ReportPrintTool printTool = new ReportPrintTool(report);
            printTool.ShowPreview();
        }

        private void grdData_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Delete)
            {
                //DataGridView current = (DataGridView)sender;
                //var hti = grdData.HitTest(e.X, e.Y);
                //grdData.ClearSelection();
                //grdData.Rows[hti.RowIndex].Selected = true;

            }

        }



        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // check timing (keystrokes within 100 ms)
            TimeSpan elapsed = (DateTime.Now - _lastKeystroke);
            if (elapsed.TotalMilliseconds > 100)
                _barcode.Clear();

            // record keystroke & timestamp
            if (e.KeyChar != 13)
                _barcode.Add(e.KeyChar);

            _lastKeystroke = DateTime.Now;

            // process barcode
            if (e.KeyChar == 13 && _barcode.Count > 0)
            {
                txtCode.Clear();
                string msg = new String(_barcode.ToArray());
                txtCode.Text = msg;
                _barcode.Clear();
            }
        }


    }
}
