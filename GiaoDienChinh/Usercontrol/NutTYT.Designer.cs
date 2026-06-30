namespace GiaoDienChinh
{
    partial class NutTYT
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            chkChon = new CheckBox();
            lblWord = new Label();
            lblPartOfSpeech = new Label();
            lblWordVI = new Label();
            SuspendLayout();
            // 
            // chkChon
            // 
            chkChon.AutoSize = true;
            chkChon.Location = new Point(21, 39);
            chkChon.Name = "chkChon";
            chkChon.Size = new Size(18, 17);
            chkChon.TabIndex = 0;
            chkChon.UseVisualStyleBackColor = true;
            chkChon.CheckedChanged += chkChon_CheckedChanged;
            // 
            // lblWord
            // 
            lblWord.AutoSize = true;
            lblWord.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWord.ForeColor = Color.White;
            lblWord.Location = new Point(80, 10);
            lblWord.Name = "lblWord";
            lblWord.Size = new Size(70, 28);
            lblWord.TabIndex = 1;
            lblWord.Text = "label1";
            // 
            // lblPartOfSpeech
            // 
            lblPartOfSpeech.AutoSize = true;
            lblPartOfSpeech.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPartOfSpeech.ForeColor = Color.White;
            lblPartOfSpeech.Location = new Point(80, 39);
            lblPartOfSpeech.Name = "lblPartOfSpeech";
            lblPartOfSpeech.Size = new Size(55, 23);
            lblPartOfSpeech.TabIndex = 2;
            lblPartOfSpeech.Text = "label2";
            // 
            // lblWordVI
            // 
            lblWordVI.AutoSize = true;
            lblWordVI.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWordVI.ForeColor = Color.White;
            lblWordVI.Location = new Point(80, 62);
            lblWordVI.Name = "lblWordVI";
            lblWordVI.Size = new Size(55, 23);
            lblWordVI.TabIndex = 3;
            lblWordVI.Text = "label3";
            // 
            // NutTYT
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(lblWordVI);
            Controls.Add(lblPartOfSpeech);
            Controls.Add(lblWord);
            Controls.Add(chkChon);
            DoubleBuffered = true;
            Name = "NutTYT";
            Size = new Size(1388, 96);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkChon;
        private Label lblWord;
        private Label lblPartOfSpeech;
        private Label lblWordVI;
    }
}
