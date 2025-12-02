namespace Session1
{
    partial class FrmCentral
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
            this.btnMaterial = new System.Windows.Forms.Button();
            this.btnDishes = new System.Windows.Forms.Button();
            this.btnPurchease = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMaterial
            // 
            this.btnMaterial.Location = new System.Drawing.Point(268, 283);
            this.btnMaterial.Name = "btnMaterial";
            this.btnMaterial.Size = new System.Drawing.Size(265, 64);
            this.btnMaterial.TabIndex = 9;
            this.btnMaterial.Text = "Materials Management";
            this.btnMaterial.UseVisualStyleBackColor = true;
            this.btnMaterial.Click += new System.EventHandler(this.btnMaterial_Click);
            // 
            // btnDishes
            // 
            this.btnDishes.Location = new System.Drawing.Point(268, 193);
            this.btnDishes.Name = "btnDishes";
            this.btnDishes.Size = new System.Drawing.Size(265, 64);
            this.btnDishes.TabIndex = 8;
            this.btnDishes.Text = "Dishes Management";
            this.btnDishes.UseVisualStyleBackColor = true;
            this.btnDishes.Click += new System.EventHandler(this.btnDishes_Click);
            // 
            // btnPurchease
            // 
            this.btnPurchease.Location = new System.Drawing.Point(268, 103);
            this.btnPurchease.Name = "btnPurchease";
            this.btnPurchease.Size = new System.Drawing.Size(265, 64);
            this.btnPurchease.TabIndex = 7;
            this.btnPurchease.Text = "Purchase Order Management";
            this.btnPurchease.UseVisualStyleBackColor = true;
            this.btnPurchease.Click += new System.EventHandler(this.btnPurchease_Click);
            // 
            // FrmCentral
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnMaterial);
            this.Controls.Add(this.btnDishes);
            this.Controls.Add(this.btnPurchease);
            this.Name = "FrmCentral";
            this.Text = "Central Kitchen Manager Homepage";
            this.Controls.SetChildIndex(this.pictureBox1, 0);
            this.Controls.SetChildIndex(this.btnPurchease, 0);
            this.Controls.SetChildIndex(this.btnDishes, 0);
            this.Controls.SetChildIndex(this.btnMaterial, 0);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnMaterial;
        private System.Windows.Forms.Button btnDishes;
        private System.Windows.Forms.Button btnPurchease;
    }
}