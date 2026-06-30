namespace GiaoDienChinh
{
    partial class NutKetQuaOnTap
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Guna.UI2.WinForms.Guna2Button btnNoiDung;


        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            btnNoiDung = new Guna.UI2.WinForms.Guna2Button();
            SuspendLayout();
            // 
            // btnNoiDung
            // 
            btnNoiDung.BorderRadius = 12;
            btnNoiDung.CustomizableEdges = customizableEdges1;
            btnNoiDung.DefaultAutoSize = true;
            btnNoiDung.DisabledState.FillColor = Color.White;
            btnNoiDung.Dock = DockStyle.Fill;
            btnNoiDung.FillColor = Color.White;
            btnNoiDung.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNoiDung.ForeColor = Color.Black;
            btnNoiDung.HoverState.FillColor = Color.FromArgb(230, 240, 255);
            btnNoiDung.Location = new Point(0, 0);
            btnNoiDung.Name = "btnNoiDung";
            btnNoiDung.Padding = new Padding(12);
            btnNoiDung.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnNoiDung.Size = new Size(600, 90);
            btnNoiDung.TabIndex = 0;
            btnNoiDung.TextAlign = HorizontalAlignment.Left;
            // ===== SHADOW =====
            btnNoiDung.ShadowDecoration.Enabled = true;
            btnNoiDung.ShadowDecoration.Depth = 18; // tăng mạnh
            btnNoiDung.ShadowDecoration.Shadow = new Padding(4, 4, 10, 14);
            btnNoiDung.ShadowDecoration.Color = Color.FromArgb(140, 0, 0, 0);
            btnNoiDung.ShadowDecoration.BorderRadius = 12;
            btnNoiDung.ShadowDecoration.CustomizableEdges = customizableEdges2;

            // 
            // NutKetQuaOnTap
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(btnNoiDung);
            Name = "NutKetQuaOnTap";
            Size = new Size(600, 90);
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion
    }
}
