using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PruebaADOWebApp
{
    public partial class Default : System.Web.UI.Page
    {
        protected void LimpiarControles() { 
            txtNombre.Text = string.Empty;
            txtEdad.Text = string.Empty;
            txtCorreo.Text = string.Empty;
            txtNombre.Focus();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;
            if (!IsPostBack)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        Response.Write("<h3 style='color: green;'>Conexión exitosa a la base de datos.</h3>");
                    }
                    catch (Exception ex)
                    {
                        Response.Write("<h3 style='color: red;'>Error: " + ex.Message + ".</h3>");
                    }
                }
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                SqlDataSourceEscuelaDB.Insert();
                LimpiarControles();
                //ACTUALIZA EL GRIDVIEW
                gvDatos.DataBind();
            }
        }
    }
}