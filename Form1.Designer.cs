namespace BecasWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Dejamos este método completamente vacío para que no interfiera
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(534, 611);
            this.Name = "Form1";
            this.Text = "Inscripción de Becas - Alcaldía de Colón";
            this.ResumeLayout(false);
        }
    }
}