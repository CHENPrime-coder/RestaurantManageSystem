namespace Session1
{
    partial class FrmRestaurant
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
            this.btnDish = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDish
            // 
            this.btnDish.Location = new System.Drawing.Point(160, 104);
            this.btnDish.Name = "btnDish";
            this.btnDish.Size = new System.Drawing.Size(265, 64);
            this.btnDish.TabIndex = 2;
            this.btnDish.Text = "Purchase Dishes";
            this.btnDish.UseVisualStyleBackColor = true;
            this.btnDish.Click += new System.EventHandler(this.btnDish_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.Location = new System.Drawing.Point(160, 194);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(265, 64);
            this.btnHistory.TabIndex = 3;
            this.btnHistory.Text = "Purchase History";
            this.btnHistory.UseVisualStyleBackColor = true;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // FrmRestaurant
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(595, 356);
            this.Controls.Add(this.btnHistory);
            this.Controls.Add(this.btnDish);
            this.Name = "FrmRestaurant";
            this.Text = "Restaurant Manager Homepage";
            this.Controls.SetChildIndex(this.pictureBox1, 0);
            this.Controls.SetChildIndex(this.btnDish, 0);
            this.Controls.SetChildIndex(this.btnHistory, 0);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDish;
        private System.Windows.Forms.Button btnHistory;
    }
}