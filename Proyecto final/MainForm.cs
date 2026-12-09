/*
 * Creado por SharpDevelop.
 * Usuario: river
 * Fecha: 08/12/2026
 * Hora: 07:49 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_final
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		private string cadenaConexion = @"Provider = Microsoft.Jet.OLEDB.4.0; Data Source = Proyecto.mdb;";
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnAceptarClick(object sender, EventArgs e)
		{
			//1. Validar que los campos no estén vacios
			if (string.IsNullOrWhiteSpace(txtUsuario.Text) || (string.IsNullOrWhiteSpace(txtContraseña.Text)))
			{
				MessageBox.Show("Por favor, ingrese Usuario y Contraseña.", "Aviso.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			//2. Conectar y consultar en Acces
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "SELECT COUNT(*) FROM [Usuarios] WHERE [Usuario] = ? AND [Contraseña] = ?";
					using (OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						//En OleDB el orden de los parámetros debe coincidir con los signos ?
						cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@Contraseña", txtContraseña.Text.Trim());
						//ExecuteScalar el numero de coincidencias encontradas
						int coincidencias = Convert.ToInt32(cmd.ExecuteScalar());
						if (coincidencias > 0)
						{
							MessageBox.Show("¡Bienvenido al sistema " + txtUsuario.Text + " !", "Acceso correcto.", MessageBoxButtons.OK, MessageBoxIcon.Information);
							//Abrir el siguiente formulario (fmrUsuarios)
							Contenedor menu = new Contenedor();
							menu.Show();
							this.Hide();
						}
						else
						{
							MessageBox.Show("Usuario o contraseña incorrectos ", "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error en la conexión con la base de datos:\n" + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
					
				}
			}
		}
	}
}
