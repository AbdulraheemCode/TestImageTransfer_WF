namespace TestImageTransfer_WF
{
    partial class frmMain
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.pbMain = new System.Windows.Forms.PictureBox();
            this.btnPic1 = new System.Windows.Forms.Button();
            this.btnPic2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbMain)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("IBM Plex Sans Arabic", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Brown;
            this.label1.Location = new System.Drawing.Point(123, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 58);
            this.label1.TabIndex = 0;
            this.label1.Text = "Main Form";
            // 
            // pbMain
            // 
            this.pbMain.Image = global::TestImageTransfer_WF.Properties.Resources.Boy;
            this.pbMain.Location = new System.Drawing.Point(52, 109);
            this.pbMain.Name = "pbMain";
            this.pbMain.Size = new System.Drawing.Size(334, 284);
            this.pbMain.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbMain.TabIndex = 1;
            this.pbMain.TabStop = false;
            // 
            // btnPic1
            // 
            this.btnPic1.Font = new System.Drawing.Font("IBM Plex Sans Arabic", 15F, System.Drawing.FontStyle.Bold);
            this.btnPic1.Location = new System.Drawing.Point(52, 422);
            this.btnPic1.Name = "btnPic1";
            this.btnPic1.Size = new System.Drawing.Size(154, 47);
            this.btnPic1.TabIndex = 2;
            this.btnPic1.Text = "Picture 1";
            this.btnPic1.UseVisualStyleBackColor = true;
            this.btnPic1.Click += new System.EventHandler(this.btnPic1_Click);
            // 
            // btnPic2
            // 
            this.btnPic2.Font = new System.Drawing.Font("IBM Plex Sans Arabic", 15F, System.Drawing.FontStyle.Bold);
            this.btnPic2.Location = new System.Drawing.Point(232, 422);
            this.btnPic2.Name = "btnPic2";
            this.btnPic2.Size = new System.Drawing.Size(154, 47);
            this.btnPic2.TabIndex = 3;
            this.btnPic2.Text = "Picture 2";
            this.btnPic2.UseVisualStyleBackColor = true;
            this.btnPic2.Click += new System.EventHandler(this.btnPic2_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(448, 513);
            this.Controls.Add(this.btnPic2);
            this.Controls.Add(this.btnPic1);
            this.Controls.Add(this.pbMain);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            ((System.ComponentModel.ISupportInitialize)(this.pbMain)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pbMain;
        private System.Windows.Forms.Button btnPic1;
        private System.Windows.Forms.Button btnPic2;
    }
}

