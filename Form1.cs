using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BecasWinForms
{
    public partial class Form1 : Form
    {
        private string connString = ConfigurationManager.ConnectionStrings["ConnBecas"].ConnectionString;

        // Declaración de controles de la interfaz
        private TextBox txtDui;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private DateTimePicker dtpFechaNac;
        private RadioButton rdbFemenino;
        private RadioButton rdbMasculino;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private TextBox txtInstitucion;
        private TextBox txtPromedio;
        private TextBox txtIngreso;
        private ComboBox cmbTipoBeca;
        private Button btnGuardar;
        private Button btnLimpiar;
        private Button btnCancelar;

        public Form1()
        {
            InitializeComponent(); // Inicializador base de Windows
            ConstruirInterfazProgramatica(); // Crea y acomoda los campos automáticamente
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarComboTiposBeca();
            LimpiarFormulario();
        }

        // Este método dibuja y posiciona todos los elementos en pantalla de manera milimétrica
        private void ConstruirInterfazProgramatica()
        {
            this.Text = "Beca Joven Lourdes 2026 - Registro Interno";
            this.Size = new Size(550, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 246, 250);

            // Título Principal
            Label lblTitulo = new Label { Text = "REGISTRO DE ASPIRANTES A BECAS", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(20, 15), Size = new Size(490, 30), TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblTitulo);

            int startY = 60;
            int spacing = 40;
            int labelX = 30;
            int inputX = 180;
            int inputWidth = 300;

            string[] labels = { "DUI (########-#) *:", "Nombres *:", "Apellidos *:", "Fecha Nacimiento *:", "Sexo *:", "Teléfono (####-####) *:", "Correo Electrónico:", "Institución de Estudio *:", "Promedio Escolar *:", "Ingreso Familiar Mensual ($) *:", "Tipo de Beca Solicitada *:" };

            for (int i = 0; i < labels.Length; i++)
            {
                this.Controls.Add(new Label { Text = labels[i], Location = new Point(labelX, startY + (i * spacing)), Size = new Size(150, 25), Font = new Font("Segoe UI", 9, FontStyle.Regular), TextAlign = ContentAlignment.MiddleLeft });
            }

            // Inicialización de controles individuales
            txtDui = new TextBox { Location = new Point(inputX, startY + (0 * spacing)), Size = new Size(150, 25), Font = new Font("Segoe UI", 9) };
            txtNombres = new TextBox { Location = new Point(inputX, startY + (1 * spacing)), Size = new Size(inputWidth, 25), Font = new Font("Segoe UI", 9) };
            txtApellidos = new TextBox { Location = new Point(inputX, startY + (2 * spacing)), Size = new Size(inputWidth, 25), Font = new Font("Segoe UI", 9) };

            dtpFechaNac = new DateTimePicker { Location = new Point(inputX, startY + (3 * spacing)), Size = new Size(200, 25), Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 9) };

            Panel pnlSexo = new Panel { Location = new Point(inputX, startY + (4 * spacing)), Size = new Size(200, 30) };
            rdbFemenino = new RadioButton { Text = "Femenino", Location = new Point(0, 3), Size = new Size(90, 20), Font = new Font("Segoe UI", 9) };
            rdbMasculino = new RadioButton { Text = "Masculino", Location = new Point(95, 3), Size = new Size(90, 20), Font = new Font("Segoe UI", 9) };
            pnlSexo.Controls.Add(rdbFemenino);
            pnlSexo.Controls.Add(rdbMasculino);

            txtTelefono = new TextBox { Location = new Point(inputX, startY + (5 * spacing)), Size = new Size(150, 25), Font = new Font("Segoe UI", 9) };
            txtCorreo = new TextBox { Location = new Point(inputX, startY + (6 * spacing)), Size = new Size(inputWidth, 25), Font = new Font("Segoe UI", 9) };
            txtInstitucion = new TextBox { Location = new Point(inputX, startY + (7 * spacing)), Size = new Size(inputWidth, 25), Font = new Font("Segoe UI", 9) };
            txtPromedio = new TextBox { Location = new Point(inputX, startY + (8 * spacing)), Size = new Size(100, 25), Font = new Font("Segoe UI", 9) };
            txtIngreso = new TextBox { Location = new Point(inputX, startY + (9 * spacing)), Size = new Size(100, 25), Font = new Font("Segoe UI", 9) };

            cmbTipoBeca = new ComboBox { Location = new Point(inputX, startY + (10 * spacing)), Size = new Size(inputWidth, 25), Font = new Font("Segoe UI", 9) };

            // Añadir los campos al Formulario
            this.Controls.Add(txtDui);
            this.Controls.Add(txtNombres);
            this.Controls.Add(txtApellidos);
            this.Controls.Add(dtpFechaNac);
            this.Controls.Add(pnlSexo);
            this.Controls.Add(txtTelefono);
            this.Controls.Add(txtCorreo);
            this.Controls.Add(txtInstitucion);
            this.Controls.Add(txtPromedio);
            this.Controls.Add(txtIngreso);
            this.Controls.Add(cmbTipoBeca);

            // Botón Guardar
            btnGuardar = new Button { Text = "Guardar", Location = new Point(80, startY + (11 * spacing) + 15), Size = new Size(110, 35), Font = new Font("Segoe UI", 9, FontStyle.Bold), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += new EventHandler(btnGuardar_Click);

            // Botón Limpiar
            btnLimpiar = new Button { Text = "Limpiar", Location = new Point(210, startY + (11 * spacing) + 15), Size = new Size(110, 35), Font = new Font("Segoe UI", 9, FontStyle.Bold), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Click += new EventHandler(btnLimpiar_Click);

            // Botón Cancelar
            btnCancelar = new Button { Text = "Cancelar", Location = new Point(340, startY + (11 * spacing) + 15), Size = new Size(110, 35), Font = new Font("Segoe UI", 9, FontStyle.Bold), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += new EventHandler(btnCancelar_Click);

            this.Controls.Add(btnGuardar);
            this.Controls.Add(btnLimpiar);
            this.Controls.Add(btnCancelar);

            this.Load += new EventHandler(Form1_Load);
        }

        private void CargarComboTiposBeca()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "SELECT id_tipo, nombre + ' ($' + CAST(monto AS VARCHAR) + '/mes)' AS Descripcion FROM tipos_beca WHERE activo = 1";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbTipoBeca.DataSource = dt;
                    cmbTipoBeca.DisplayMember = "Descripcion";
                    cmbTipoBeca.ValueMember = "id_tipo";
                    cmbTipoBeca.DropDownStyle = ComboBoxStyle.DropDownList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tipos de beca: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarDuiReal(string dui)
        {
            if (!Regex.IsMatch(dui, @"^\d{8}-\d$")) return false;

            string limpio = dui.Replace("-", "");
            int suma = 0;
            for (int i = 0; i < 8; i++)
            {
                int digito = int.Parse(limpio[i].ToString());
                suma += digito * (9 - i);
            }

            int residuo = suma % 10;
            int verificadorEsperado = (10 - residuo) % 10;
            int verificadorReal = int.Parse(limpio[8].ToString());

            return verificadorEsperado == verificadorReal;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            List<string> errores = new List<string>();

            if (!ValidarDuiReal(txtDui.Text)) errores.Add("- DUI inválido (Formato: 00000000-0).");
            if (string.IsNullOrWhiteSpace(txtNombres.Text)) errores.Add("- Nombres requeridos.");
            if (string.IsNullOrWhiteSpace(txtApellidos.Text)) errores.Add("- Apellidos requeridos.");

            int edad = DateTime.Today.Year - dtpFechaNac.Value.Year;
            if (dtpFechaNac.Value.Date > DateTime.Today.AddYears(-edad)) edad--;
            if (edad < 15 || edad > 30) errores.Add("- El aspirante debe tener entre 15 y 30 años inclusive.");

            string sexo = rdbFemenino.Checked ? "F" : rdbMasculino.Checked ? "M" : "";
            if (sexo == "") errores.Add("- Debe seleccionar el sexo.");

            if (!Regex.IsMatch(txtTelefono.Text, @"^[67]\d{3}-\d{4}$"))
                errores.Add("- Teléfono inválido (Debe iniciar con 6 o 7 y tener formato ####-####).");

            if (!string.IsNullOrWhiteSpace(txtCorreo.Text) && !Regex.IsMatch(txtCorreo.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errores.Add("- Formato de correo electrónico incorrecto.");

            if (txtInstitucion.Text.Trim().Length < 5 || txtInstitucion.Text.Trim().Length > 100)
                errores.Add("- La institución debe tener entre 5 y 100 caracteres.");

            if (!decimal.TryParse(txtPromedio.Text, out decimal promedio) || promedio < 6.00m || promedio > 10.00m)
                errores.Add("- El promedio debe ser un decimal entre 6.00 y 10.00.");

            if (!decimal.TryParse(txtIngreso.Text, out decimal ingreso) || ingreso < 0)
                errores.Add("- El ingreso familiar debe ser mayor o igual a 0.");

            if (cmbTipoBeca.SelectedValue == null) errores.Add("- Debe seleccionar un tipo de beca.");

            if (errores.Count > 0)
            {
                MessageBox.Show("Por favor corrija los siguientes errores:\n" + string.Join("\n", errores), "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM aspirantes WHERE dui = @dui";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@dui", txtDui.Text.Trim());
                        if ((int)checkCmd.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("El DUI ingresado ya está registrado.", "DUI Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string sql = @"INSERT INTO aspirantes (dui, nombres, apellidos, fecha_nacimiento, sexo, telefono, correo, institucion_estudio, promedio, ingreso_familiar, id_tipo) 
                                   VALUES (@dui, @nombres, @apellidos, @fecha_nacimiento, @sexo, @telefono, @correo, @institucion, @promedio, @ingreso, @id_tipo)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@dui", txtDui.Text.Trim());
                        cmd.Parameters.AddWithValue("@nombres", txtNombres.Text.Trim());
                        cmd.Parameters.AddWithValue("@apellidos", txtApellidos.Text.Trim());
                        cmd.Parameters.AddWithValue("@fecha_nacimiento", dtpFechaNac.Value.Date);
                        cmd.Parameters.AddWithValue("@sexo", sexo);
                        cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim());
                        cmd.Parameters.AddWithValue("@correo", string.IsNullOrEmpty(txtCorreo.Text) ? (object)DBNull.Value : txtCorreo.Text.Trim());
                        cmd.Parameters.AddWithValue("@institucion", txtInstitucion.Text.Trim());
                        cmd.Parameters.AddWithValue("@promedio", promedio);
                        cmd.Parameters.AddWithValue("@ingreso", ingreso);
                        cmd.Parameters.AddWithValue("@id_tipo", cmbTipoBeca.SelectedValue);

                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Inscripción guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error crítico de base de datos: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtDui.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            dtpFechaNac.Value = DateTime.Today.AddYears(-18);
            rdbFemenino.Checked = false;
            rdbMasculino.Checked = false;
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtInstitucion.Clear();
            txtPromedio.Clear();
            txtIngreso.Clear();
            if (cmbTipoBeca.Items.Count > 0) cmbTipoBeca.SelectedIndex = 0;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}