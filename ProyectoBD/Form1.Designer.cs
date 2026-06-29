namespace ProyectoBD
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox2 = new PictureBox();
            TXT_PASSWORD = new TextBox();
            pictureBox1 = new PictureBox();
            TXT_USERNAME = new TextBox();
            CB_Eleccion_Rol = new ComboBox();
            BOTONLOGIN = new Button();
            LB_NOMBRE = new Label();
            BOTON_MINIMIZAR = new Button();
            BOTON_CERRAR = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(279, 241);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(41, 38);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 21;
            pictureBox2.TabStop = false;
            // 
            // TXT_PASSWORD
            // 
            TXT_PASSWORD.BackColor = Color.FromArgb(71, 100, 104);
            TXT_PASSWORD.BorderStyle = BorderStyle.None;
            TXT_PASSWORD.Font = new Font("Times New Roman", 13.7739134F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            TXT_PASSWORD.ForeColor = Color.FromArgb(21, 52, 55);
            TXT_PASSWORD.Location = new Point(116, 253);
            TXT_PASSWORD.Name = "TXT_PASSWORD";
            TXT_PASSWORD.Size = new Size(157, 26);
            TXT_PASSWORD.TabIndex = 20;
            TXT_PASSWORD.Text = "Password";
            TXT_PASSWORD.TextAlign = HorizontalAlignment.Center;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.LOL__1__modified;
            pictureBox1.Location = new Point(69, 165);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(41, 38);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // TXT_USERNAME
            // 
            TXT_USERNAME.BackColor = Color.FromArgb(71, 100, 104);
            TXT_USERNAME.BorderStyle = BorderStyle.None;
            TXT_USERNAME.Font = new Font("Times New Roman", 13.7739134F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            TXT_USERNAME.ForeColor = Color.FromArgb(21, 52, 55);
            TXT_USERNAME.Location = new Point(116, 177);
            TXT_USERNAME.Name = "TXT_USERNAME";
            TXT_USERNAME.Size = new Size(157, 26);
            TXT_USERNAME.TabIndex = 18;
            TXT_USERNAME.Text = "Username";
            TXT_USERNAME.TextAlign = HorizontalAlignment.Center;
            // 
            // CB_Eleccion_Rol
            // 
            CB_Eleccion_Rol.BackColor = Color.FromArgb(71, 100, 104);
            CB_Eleccion_Rol.Font = new Font("Times New Roman", 13.7739134F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            CB_Eleccion_Rol.ForeColor = Color.FromArgb(21, 52, 55);
            CB_Eleccion_Rol.FormattingEnabled = true;
            CB_Eleccion_Rol.Items.AddRange(new object[] { "Administrador", "Trabajador", "Cliente" });
            CB_Eleccion_Rol.Location = new Point(116, 333);
            CB_Eleccion_Rol.Name = "CB_Eleccion_Rol";
            CB_Eleccion_Rol.Size = new Size(157, 33);
            CB_Eleccion_Rol.TabIndex = 23;
            CB_Eleccion_Rol.Text = "Choose Role";
            // 
            // BOTONLOGIN
            // 
            BOTONLOGIN.Font = new Font("Times New Roman", 13.7739134F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            BOTONLOGIN.ForeColor = Color.FromArgb(3, 25, 31);
            BOTONLOGIN.Location = new Point(116, 418);
            BOTONLOGIN.Name = "BOTONLOGIN";
            BOTONLOGIN.Size = new Size(157, 33);
            BOTONLOGIN.TabIndex = 22;
            BOTONLOGIN.Text = "Login";
            BOTONLOGIN.UseVisualStyleBackColor = true;
            // 
            // LB_NOMBRE
            // 
            LB_NOMBRE.AutoSize = true;
            LB_NOMBRE.Font = new Font("Times New Roman", 26.2956524F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            LB_NOMBRE.ForeColor = Color.White;
            LB_NOMBRE.Location = new Point(91, 77);
            LB_NOMBRE.Name = "LB_NOMBRE";
            LB_NOMBRE.Size = new Size(215, 47);
            LB_NOMBRE.TabIndex = 24;
            LB_NOMBRE.Text = "User Login";
            // 
            // BOTON_MINIMIZAR
            // 
            BOTON_MINIMIZAR.Location = new Point(286, 12);
            BOTON_MINIMIZAR.Name = "BOTON_MINIMIZAR";
            BOTON_MINIMIZAR.Size = new Size(35, 28);
            BOTON_MINIMIZAR.TabIndex = 26;
            BOTON_MINIMIZAR.Text = "━";
            BOTON_MINIMIZAR.UseVisualStyleBackColor = true;
            BOTON_MINIMIZAR.Click += BOTON_MINIMIZAR_Click;
            // 
            // BOTON_CERRAR
            // 
            BOTON_CERRAR.Location = new Point(335, 12);
            BOTON_CERRAR.Name = "BOTON_CERRAR";
            BOTON_CERRAR.Size = new Size(35, 28);
            BOTON_CERRAR.TabIndex = 25;
            BOTON_CERRAR.Text = "🗙";
            BOTON_CERRAR.UseVisualStyleBackColor = true;
            BOTON_CERRAR.Click += BOTON_CERRAR_Click;
            // 
            // panel1
            // 
            panel1.Location = new Point(1, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(385, 51);
            panel1.TabIndex = 27;
            panel1.MouseMove += panel1_MouseMove;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 41, 45);
            ClientSize = new Size(382, 483);
            Controls.Add(BOTON_MINIMIZAR);
            Controls.Add(BOTON_CERRAR);
            Controls.Add(LB_NOMBRE);
            Controls.Add(CB_Eleccion_Rol);
            Controls.Add(BOTONLOGIN);
            Controls.Add(pictureBox2);
            Controls.Add(TXT_PASSWORD);
            Controls.Add(pictureBox1);
            Controls.Add(TXT_USERNAME);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox2;
        private TextBox TXT_PASSWORD;
        private PictureBox pictureBox1;
        private TextBox TXT_USERNAME;
        private ComboBox CB_Eleccion_Rol;
        private Button BOTONLOGIN;
        private Label LB_NOMBRE;
        private Button BOTON_MINIMIZAR;
        private Button BOTON_CERRAR;
        private Panel panel1;
    }
}
