/*
 * Creado por SharpDevelop.
 * Usuario: river
 * Fecha: 08/12/2026
 * Hora: 07:58 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_final
{
	/// <summary>
	/// Description of Contenedor.
	/// </summary>
	public partial class Contenedor : Form
	{
		public Contenedor()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void TsbSalirClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
	}
}
