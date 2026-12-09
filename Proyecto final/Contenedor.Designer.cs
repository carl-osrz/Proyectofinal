/*
 * Creado por SharpDevelop.
 * Usuario: river
 * Fecha: 08/12/2026
 * Hora: 07:58 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace Proyecto_final
{
	partial class Contenedor
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Contenedor));
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.tsbGestión = new System.Windows.Forms.ToolStripButton();
			this.tsbAcercaDe = new System.Windows.Forms.ToolStripButton();
			this.tsbCerrarSesion = new System.Windows.Forms.ToolStripButton();
			this.tsbSalir = new System.Windows.Forms.ToolStripButton();
			this.toolStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// toolStrip1
			// 
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.tsbGestión,
									this.tsbAcercaDe,
									this.tsbCerrarSesion,
									this.tsbSalir});
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new System.Drawing.Size(636, 27);
			this.toolStrip1.TabIndex = 1;
			this.toolStrip1.Text = "toolStrip1";
			// 
			// tsbGestión
			// 
			this.tsbGestión.Image = ((System.Drawing.Image)(resources.GetObject("tsbGestión.Image")));
			this.tsbGestión.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbGestión.Name = "tsbGestión";
			this.tsbGestión.Size = new System.Drawing.Size(81, 24);
			this.tsbGestión.Text = "Gentión";
			// 
			// tsbAcercaDe
			// 
			this.tsbAcercaDe.Image = ((System.Drawing.Image)(resources.GetObject("tsbAcercaDe.Image")));
			this.tsbAcercaDe.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbAcercaDe.Name = "tsbAcercaDe";
			this.tsbAcercaDe.Size = new System.Drawing.Size(97, 24);
			this.tsbAcercaDe.Text = "Acerca De";
			// 
			// tsbCerrarSesion
			// 
			this.tsbCerrarSesion.Image = ((System.Drawing.Image)(resources.GetObject("tsbCerrarSesion.Image")));
			this.tsbCerrarSesion.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbCerrarSesion.Name = "tsbCerrarSesion";
			this.tsbCerrarSesion.Size = new System.Drawing.Size(116, 24);
			this.tsbCerrarSesion.Text = "Cerrar Sesión";
			// 
			// tsbSalir
			// 
			this.tsbSalir.Image = ((System.Drawing.Image)(resources.GetObject("tsbSalir.Image")));
			this.tsbSalir.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.tsbSalir.Name = "tsbSalir";
			this.tsbSalir.Size = new System.Drawing.Size(58, 24);
			this.tsbSalir.Text = "Salir";
			this.tsbSalir.Click += new System.EventHandler(this.TsbSalirClick);
			// 
			// Contenedor
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(636, 430);
			this.Controls.Add(this.toolStrip1);
			this.IsMdiContainer = true;
			this.Name = "Contenedor";
			this.Text = "Contenedor";
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.ToolStripButton tsbSalir;
		private System.Windows.Forms.ToolStripButton tsbCerrarSesion;
		private System.Windows.Forms.ToolStripButton tsbAcercaDe;
		private System.Windows.Forms.ToolStripButton tsbGestión;
		private System.Windows.Forms.ToolStrip toolStrip1;
	}
}
