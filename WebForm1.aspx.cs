using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LP12026Clase01
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DropDownList1.Items.Add(new ListItem("Seleccione un pais", "0"));
                DropDownList1.Items.Add(new ListItem("Argentina", "arg"));
                DropDownList1.Items.Add(new ListItem("Chile", "chl"));
                DropDownList1.Items.Add(new ListItem("Uruguay", "uru"));
            }
        }
        public string ObtenerEstadoCivil()
        {
            if (RadioButton1.Checked)
            {
                return "Soltero";
            }
            else if (RadioButton2.Checked)
            {
                return "Casado";
            }
            else if (RadioButton3.Checked)
            {
                return "Divorciado";
            }
            else
            {
                return string.Empty;
            }
        }

        public string ObtenerNivelEducativo()
        {
            string niveles = "";
            
            if (CheckBox1.Checked)
            {
                niveles +="Secundaria <br/>";
            }
            if (CheckBox2.Checked)
            {
                niveles += "Terciaria <br/>";
            }
            if (CheckBox3.Checked)
            {
                niveles += "Universitaria <br/>";
            }
  
            return niveles;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            DateTime fecha;
            string resultado = string.Empty;
            if (TextBox1.Text == "" && TextBox2.Text == string.Empty)
            {
                resultado += "Debe ingresar su nombre y apellido <br/>";
            }
            else
            {
               resultado += $"El apellido ingresado es: {TextBox1.Text} <br/>";
                resultado += $"El nombre ingresado es: {TextBox2.Text} <br/>";
            }
            if (!DateTime.TryParse(TextBox3.Text, out fecha))
            {
                resultado += "La fecha ingresada no es válida <br/>";
            }
            else
            {
                resultado += $"La fecha ingresada es: {fecha.ToString("dd/MM/yyyy")} <br/>";
            }

                if (!RadioButton1.Checked && !RadioButton2.Checked && !RadioButton3.Checked)
            {
                resultado += "Debe ingresar su estado civil  <br/>";
            }
            else
            {
                resultado += $"su estado civil es: {ObtenerEstadoCivil()}";
            }

            if (!CheckBox1.Checked && !CheckBox2.Checked && !CheckBox3.Checked)
            {
                resultado += "Debe ingresar su nivel educativo <br/>";
            }
            else
            {
                resultado += $"Su nivel educativo es: {ObtenerNivelEducativo()}";
            }

            // Validación del DropDownList1: verificar que el usuario seleccione un país distinto de la opción por defecto
            if (string.IsNullOrEmpty(DropDownList1.SelectedValue) || DropDownList1.SelectedValue == "0")
            {
                resultado += "Debe seleccionar un país <br/>";
            }
            else
            {
                resultado += $"País seleccionado: {DropDownList1.SelectedItem.Text} <br/>";
            }
            if(ListBox1.Items.Count == 0)
            {
                resultado += "Debe seleccionar una ciudad <br/>";
            }
            else
            {
                resultado += $"Ciudades seleccionadas: {ObtenerCiudad()} <br/>";
            }

            Label1.Text = resultado;
        }
        public string ObtenerCiudad()
        {
            string ciudad = "";
            foreach (ListItem item in ListBox1.Items)
            {
                if (item.Selected)
                {
                    ciudad += item.Text + " - ";
                }
            }
            return ciudad;
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string codPais = DropDownList1.SelectedValue;
            ListBox1.Items.Clear();
            switch (codPais)
            {
                case "arg":
                    ListBox1.Items.Add("Buenos Aires");
                    ListBox1.Items.Add("Córdoba");
                    ListBox1.Items.Add("Santa Fe");
                    break;
                case "uru":
                    ListBox1.Items.Add("Punta del Este");
                    ListBox1.Items.Add("Montevideo");
                    break;
                case "chl":
                    ListBox1.Items.Add("Santiago");
                    ListBox1.Items.Add("Valparaíso");
                    break;
            }
        }
    }
}