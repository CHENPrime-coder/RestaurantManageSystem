namespace Session1
{
    partial class FrmDishes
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
            this.label2 = new System.Windows.Forms.Label();
            this.tbName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cbCuis = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.llblView = new System.Windows.Forms.LinkLabel();
            this.btnPay = new System.Windows.Forms.Button();
            this.flp = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(169, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 19);
            this.label2.TabIndex = 2;
            this.label2.Text = "Dish Name:";
            // 
            // tbName
            // 
            this.tbName.Location = new System.Drawing.Point(268, 31);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(210, 26);
            this.tbName.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(484, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 19);
            this.label3.TabIndex = 4;
            this.label3.Text = "Cuisine:";
            // 
            // cbCuis
            // 
            this.cbCuis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCuis.FormattingEnabled = true;
            this.cbCuis.Location = new System.Drawing.Point(558, 31);
            this.cbCuis.Name = "cbCuis";
            this.cbCuis.Size = new System.Drawing.Size(121, 27);
            this.cbCuis.TabIndex = 5;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(685, 30);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(103, 28);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // llblView
            // 
            this.llblView.AutoSize = true;
            this.llblView.Location = new System.Drawing.Point(8, 405);
            this.llblView.Name = "llblView";
            this.llblView.Size = new System.Drawing.Size(75, 19);
            this.llblView.TabIndex = 7;
            this.llblView.TabStop = true;
            this.llblView.Text = "View cart";
            this.llblView.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llblView_LinkClicked);
            // 
            // btnPay
            // 
            this.btnPay.Location = new System.Drawing.Point(685, 396);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(103, 28);
            this.btnPay.TabIndex = 8;
            this.btnPay.Text = "Pay";
            this.btnPay.UseVisualStyleBackColor = true;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // flp
            // 
            this.flp.AutoScroll = true;
            this.flp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flp.Location = new System.Drawing.Point(12, 78);
            this.flp.Name = "flp";
            this.flp.Size = new System.Drawing.Size(776, 312);
            this.flp.TabIndex = 9;
            // 
            // FrmDishes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.flp);
            this.Controls.Add(this.btnPay);
            this.Controls.Add(this.llblView);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.cbCuis);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbName);
            this.Controls.Add(this.label2);
            this.Name = "FrmDishes";
            this.Text = "Purchase Dishes";
            this.Controls.SetChildIndex(this.pictureBox1, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.tbName, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.cbCuis, 0);
            this.Controls.SetChildIndex(this.btnSearch, 0);
            this.Controls.SetChildIndex(this.llblView, 0);
            this.Controls.SetChildIndex(this.btnPay, 0);
            this.Controls.SetChildIndex(this.flp, 0);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbCuis;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.LinkLabel llblView;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.FlowLayoutPanel flp;
    }
}