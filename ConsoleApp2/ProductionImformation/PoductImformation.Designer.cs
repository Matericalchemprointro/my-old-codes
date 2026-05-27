namespace ProductionImformation
{
    partial class PoductImformation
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
            this.lblNo = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.listView1 = new System.Windows.Forms.ListView();
            this.gbWrite = new System.Windows.Forms.GroupBox();
            this.listView2 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnSave = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblDes = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtNo = new System.Windows.Forms.TextBox();
            this.btnRead = new System.Windows.Forms.Button();
            this.gbRead = new System.Windows.Forms.GroupBox();
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.gbWrite.SuspendLayout();
            this.gbRead.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblNo
            // 
            this.lblNo.AutoSize = true;
            this.lblNo.Location = new System.Drawing.Point(22, 32);
            this.lblNo.Name = "lblNo";
            this.lblNo.Size = new System.Drawing.Size(53, 12);
            this.lblNo.TabIndex = 0;
            this.lblNo.Text = "商品编号";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(22, 79);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(53, 12);
            this.lblPrice.TabIndex = 1;
            this.lblPrice.Text = "商品价格";
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8});
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(18, 20);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(320, 161);
            this.listView1.TabIndex = 2;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // gbWrite
            // 
            this.gbWrite.Controls.Add(this.listView2);
            this.gbWrite.Controls.Add(this.btnSave);
            this.gbWrite.Controls.Add(this.btnAdd);
            this.gbWrite.Controls.Add(this.txtRemark);
            this.gbWrite.Controls.Add(this.lblPrice);
            this.gbWrite.Controls.Add(this.txtPrice);
            this.gbWrite.Controls.Add(this.lblDes);
            this.gbWrite.Controls.Add(this.txtName);
            this.gbWrite.Controls.Add(this.lblName);
            this.gbWrite.Controls.Add(this.txtNo);
            this.gbWrite.Controls.Add(this.lblNo);
            this.gbWrite.Location = new System.Drawing.Point(34, 28);
            this.gbWrite.Name = "gbWrite";
            this.gbWrite.Size = new System.Drawing.Size(372, 381);
            this.gbWrite.TabIndex = 3;
            this.gbWrite.TabStop = false;
            this.gbWrite.Text = "写入数据到XML";
            this.gbWrite.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // listView2
            // 
            this.listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4});
            this.listView2.HideSelection = false;
            this.listView2.Location = new System.Drawing.Point(18, 146);
            this.listView2.Name = "listView2";
            this.listView2.Size = new System.Drawing.Size(320, 185);
            this.listView2.TabIndex = 10;
            this.listView2.UseCompatibleStateImageBehavior = false;
            this.listView2.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "商品编号";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "商品价格";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "商品名称";
            this.columnHeader3.Width = 80;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "商品备注";
            this.columnHeader4.Width = 120;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("宋体", 10F);
            this.btnSave.Location = new System.Drawing.Point(89, 337);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(169, 38);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "保存到本地的XML文档";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("宋体", 10F);
            this.btnAdd.Location = new System.Drawing.Point(108, 97);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(164, 43);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "添加数据到集合";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtRemark
            // 
            this.txtRemark.Location = new System.Drawing.Point(240, 70);
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.Size = new System.Drawing.Size(98, 21);
            this.txtRemark.TabIndex = 6;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(79, 70);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(80, 21);
            this.txtPrice.TabIndex = 5;
            // 
            // lblDes
            // 
            this.lblDes.AutoSize = true;
            this.lblDes.Location = new System.Drawing.Point(183, 79);
            this.lblDes.Name = "lblDes";
            this.lblDes.Size = new System.Drawing.Size(53, 12);
            this.lblDes.TabIndex = 4;
            this.lblDes.Text = "商品备注";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(240, 23);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(98, 21);
            this.txtName.TabIndex = 3;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(183, 32);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(53, 12);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "商品名称";
            // 
            // txtNo
            // 
            this.txtNo.Location = new System.Drawing.Point(79, 23);
            this.txtNo.Name = "txtNo";
            this.txtNo.Size = new System.Drawing.Size(80, 21);
            this.txtNo.TabIndex = 1;
            // 
            // btnRead
            // 
            this.btnRead.Font = new System.Drawing.Font("宋体", 10F);
            this.btnRead.Location = new System.Drawing.Point(65, 197);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(207, 39);
            this.btnRead.TabIndex = 9;
            this.btnRead.Text = "读取本地的XML文档";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // gbRead
            // 
            this.gbRead.Controls.Add(this.listView1);
            this.gbRead.Controls.Add(this.btnRead);
            this.gbRead.Location = new System.Drawing.Point(452, 28);
            this.gbRead.Name = "gbRead";
            this.gbRead.Size = new System.Drawing.Size(401, 375);
            this.gbRead.TabIndex = 10;
            this.gbRead.TabStop = false;
            this.gbRead.Text = "读取本地的XML数据";
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "商品编号";
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "商品价格";
            this.columnHeader6.Width = 83;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "商品名称";
            this.columnHeader7.Width = 103;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "商品备注";
            this.columnHeader8.Width = 85;
            // 
            // PoductImformation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(914, 451);
            this.Controls.Add(this.gbRead);
            this.Controls.Add(this.gbWrite);
            this.Name = "PoductImformation";
            this.Text = "PoductImformation";
            this.gbWrite.ResumeLayout(false);
            this.gbWrite.PerformLayout();
            this.gbRead.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblNo;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.GroupBox gbWrite;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblDes;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtNo;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.GroupBox gbRead;
        private System.Windows.Forms.ListView listView2;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
    }
}