using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Reflection.Emit;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Windows.Forms.DataVisualization.Charting;

namespace pryBonaviaSP4grafico
{
    internal class clsConexion
    {
        public string mensaje = "";

        OleDbConnection connection;
        OleDbCommand command;

        public void ConnectDb(ToolStripLabel lblMensaje)
        {
            try
            {
                connection = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\\..\\db\\transportes.accdb");
                lblMensaje.Text = "Encontró la db";
                lblMensaje.BackColor = System.Drawing.Color.LightBlue;
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "No encontró la db";
                lblMensaje.BackColor = System.Drawing.Color.Red;
            }
        }

        public void fillChart(Chart chart)
        {
            Series serie = new Series("KM recorridos por camión");
            serie.ChartType = SeriesChartType.Column;

            try
            {// Abro la conección con la db.
                connection.Open();

                // Defino la consulta,
                string query = "SELECT Camión, Kilómetros FROM transporte";
                command = new OleDbCommand(query, connection);

                // Realizo la consulta.
                OleDbDataReader reader = command.ExecuteReader();


                while (reader.Read())
                {
                    // Extraigo los datos que necesito y los guardo en variables.
                    string camion = reader["Camión"].ToString();
                    decimal km = Convert.ToDecimal(reader["Kilómetros"]);

                    serie.Points.AddXY(camion, km);
                }

                chart.Series.Add(serie);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        //public void ConectarDb()
        //{
        //    try
        //    {
        //        StreamReader srLector = new StreamReader("..\\..\\db\\control_transporte.xlsx");
        //        mensaje = "Encontró la db";
        //    }
        //    catch (Exception ex)
        //    {
        //        mensaje = "No encontró la db";
        //    }
        //}

        //public void ConectarDb(ToolStripLabel lblMensaje)
        //{
        //    try
        //    {
        //        StreamReader srLector = new StreamReader("..\\..\\db\\control_transporte.xlsx");
        //        lblMensaje.Text = "Encontró la db";
        //        lblMensaje.BackColor = System.Drawing.Color.LightBlue;
        //    }
        //    catch (Exception ex)
        //    {
        //        lblMensaje.Text = "No encontró la db";
        //        lblMensaje.BackColor = System.Drawing.Color.Red;
        //    }
        //}
    }
}
