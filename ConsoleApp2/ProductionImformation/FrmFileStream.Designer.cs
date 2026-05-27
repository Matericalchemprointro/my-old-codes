namespace ProductionImformation
{
    partial class FrmFileStream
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
            this.rtbWrite = new System.Windows.Forms.RichTextBox();
            this.btnWrite = new System.Windows.Forms.Button();
            this.btnReader = new System.Windows.Forms.Button();
            this.rtbReader = new System.Windows.Forms.RichTextBox();
            this.btnCreateContent = new System.Windows.Forms.Button();
            this.btnMoveContent = new System.Windows.Forms.Button();
            this.btnCopyContent = new System.Windows.Forms.Button();
            this.btnDeleteConten = new System.Windows.Forms.Button();
            this.btnDeleteFile = new System.Windows.Forms.Button();
            this.btnCopyFile = new System.Windows.Forms.Button();
            this.btnMoveFile = new System.Windows.Forms.Button();
            this.btnCreateFile = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnDsourDir = new System.Windows.Forms.Button();
            this.btnInit = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dgvSeri = new System.Windows.Forms.DataGridView();
            this.btnInitdata = new System.Windows.Forms.Button();
            this.btnseri = new System.Windows.Forms.Button();
            this.btndese = new System.Windows.Forms.Button();
            this.btnxmlseri = new System.Windows.Forms.Button();
            this.btnxmldese = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeri)).BeginInit();
            this.SuspendLayout();
            // 
            // rtbWrite
            // 
            this.rtbWrite.Location = new System.Drawing.Point(12, 12);
            this.rtbWrite.Name = "rtbWrite";
            this.rtbWrite.Size = new System.Drawing.Size(308, 76);
            this.rtbWrite.TabIndex = 0;
            this.rtbWrite.Text = "";
            // 
            // btnWrite
            // 
            this.btnWrite.Location = new System.Drawing.Point(114, 93);
            this.btnWrite.Name = "btnWrite";
            this.btnWrite.Size = new System.Drawing.Size(87, 30);
            this.btnWrite.TabIndex = 1;
            this.btnWrite.Text = "写入";
            this.btnWrite.UseVisualStyleBackColor = true;
            this.btnWrite.Click += new System.EventHandler(this.btnWrite_Click);
            // 
            // btnReader
            // 
            this.btnReader.Location = new System.Drawing.Point(114, 223);
            this.btnReader.Name = "btnReader";
            this.btnReader.Size = new System.Drawing.Size(87, 30);
            this.btnReader.TabIndex = 3;
            this.btnReader.Text = "读取";
            this.btnReader.UseVisualStyleBackColor = true;
            this.btnReader.Click += new System.EventHandler(this.btnReader_Click);
            // 
            // rtbReader
            // 
            this.rtbReader.Location = new System.Drawing.Point(12, 141);
            this.rtbReader.Name = "rtbReader";
            this.rtbReader.Size = new System.Drawing.Size(308, 76);
            this.rtbReader.TabIndex = 2;
            this.rtbReader.Text = "";
            // 
            // btnCreateContent
            // 
            this.btnCreateContent.Location = new System.Drawing.Point(48, 40);
            this.btnCreateContent.Name = "btnCreateContent";
            this.btnCreateContent.Size = new System.Drawing.Size(87, 30);
            this.btnCreateContent.TabIndex = 4;
            this.btnCreateContent.Text = "创建目录";
            this.btnCreateContent.UseVisualStyleBackColor = true;
            this.btnCreateContent.Click += new System.EventHandler(this.btnCreateContent_Click);
            // 
            // btnMoveContent
            // 
            this.btnMoveContent.Location = new System.Drawing.Point(48, 105);
            this.btnMoveContent.Name = "btnMoveContent";
            this.btnMoveContent.Size = new System.Drawing.Size(87, 30);
            this.btnMoveContent.TabIndex = 5;
            this.btnMoveContent.Text = "移动目录";
            this.btnMoveContent.UseVisualStyleBackColor = true;
            this.btnMoveContent.Click += new System.EventHandler(this.btnMoveContent_Click);
            // 
            // btnCopyContent
            // 
            this.btnCopyContent.Location = new System.Drawing.Point(48, 165);
            this.btnCopyContent.Name = "btnCopyContent";
            this.btnCopyContent.Size = new System.Drawing.Size(87, 30);
            this.btnCopyContent.TabIndex = 6;
            this.btnCopyContent.Text = "复制目录";
            this.btnCopyContent.UseVisualStyleBackColor = true;
            this.btnCopyContent.Click += new System.EventHandler(this.btnCopyContent_Click);
            // 
            // btnDeleteConten
            // 
            this.btnDeleteConten.Location = new System.Drawing.Point(48, 231);
            this.btnDeleteConten.Name = "btnDeleteConten";
            this.btnDeleteConten.Size = new System.Drawing.Size(87, 30);
            this.btnDeleteConten.TabIndex = 7;
            this.btnDeleteConten.Text = "删除目录";
            this.btnDeleteConten.UseVisualStyleBackColor = true;
            this.btnDeleteConten.Click += new System.EventHandler(this.btnDeleteConten_Click);
            // 
            // btnDeleteFile
            // 
            this.btnDeleteFile.Location = new System.Drawing.Point(164, 231);
            this.btnDeleteFile.Name = "btnDeleteFile";
            this.btnDeleteFile.Size = new System.Drawing.Size(87, 30);
            this.btnDeleteFile.TabIndex = 11;
            this.btnDeleteFile.Text = "删除文件";
            this.btnDeleteFile.UseVisualStyleBackColor = true;
            this.btnDeleteFile.Click += new System.EventHandler(this.btnDeleteFile_Click);
            // 
            // btnCopyFile
            // 
            this.btnCopyFile.Location = new System.Drawing.Point(164, 165);
            this.btnCopyFile.Name = "btnCopyFile";
            this.btnCopyFile.Size = new System.Drawing.Size(87, 30);
            this.btnCopyFile.TabIndex = 10;
            this.btnCopyFile.Text = "复制文件";
            this.btnCopyFile.UseVisualStyleBackColor = true;
            this.btnCopyFile.Click += new System.EventHandler(this.btnCopyFile_Click);
            // 
            // btnMoveFile
            // 
            this.btnMoveFile.Location = new System.Drawing.Point(164, 105);
            this.btnMoveFile.Name = "btnMoveFile";
            this.btnMoveFile.Size = new System.Drawing.Size(87, 30);
            this.btnMoveFile.TabIndex = 9;
            this.btnMoveFile.Text = "移动文件";
            this.btnMoveFile.UseVisualStyleBackColor = true;
            this.btnMoveFile.Click += new System.EventHandler(this.btnMoveFile_Click);
            // 
            // btnCreateFile
            // 
            this.btnCreateFile.Location = new System.Drawing.Point(164, 40);
            this.btnCreateFile.Name = "btnCreateFile";
            this.btnCreateFile.Size = new System.Drawing.Size(87, 30);
            this.btnCreateFile.TabIndex = 8;
            this.btnCreateFile.Text = "创建文件";
            this.btnCreateFile.UseVisualStyleBackColor = true;
            this.btnCreateFile.Click += new System.EventHandler(this.btnCreateFile_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnMoveFile);
            this.groupBox1.Controls.Add(this.btnDeleteFile);
            this.groupBox1.Controls.Add(this.btnCreateContent);
            this.groupBox1.Controls.Add(this.btnCopyFile);
            this.groupBox1.Controls.Add(this.btnMoveContent);
            this.groupBox1.Controls.Add(this.btnCopyContent);
            this.groupBox1.Controls.Add(this.btnCreateFile);
            this.groupBox1.Controls.Add(this.btnDeleteConten);
            this.groupBox1.Location = new System.Drawing.Point(12, 341);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(308, 293);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "目录文件操作";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.treeView1);
            this.groupBox2.Controls.Add(this.listView1);
            this.groupBox2.Controls.Add(this.btnInit);
            this.groupBox2.Controls.Add(this.btnDsourDir);
            this.groupBox2.Location = new System.Drawing.Point(351, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(427, 303);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "目录文件应用";
            // 
            // btnDsourDir
            // 
            this.btnDsourDir.Location = new System.Drawing.Point(9, 267);
            this.btnDsourDir.Name = "btnDsourDir";
            this.btnDsourDir.Size = new System.Drawing.Size(125, 30);
            this.btnDsourDir.TabIndex = 4;
            this.btnDsourDir.Text = "读取目录并绑定数据";
            this.btnDsourDir.UseVisualStyleBackColor = true;
            this.btnDsourDir.Click += new System.EventHandler(this.btnDsourDir_Click);
            // 
            // btnInit
            // 
            this.btnInit.Location = new System.Drawing.Point(246, 267);
            this.btnInit.Name = "btnInit";
            this.btnInit.Size = new System.Drawing.Size(87, 30);
            this.btnInit.TabIndex = 5;
            this.btnInit.Text = "初始化全页";
            this.btnInit.UseVisualStyleBackColor = true;
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4});
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(139, 20);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(282, 241);
            this.listView1.TabIndex = 6;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(9, 20);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(124, 241);
            this.treeView1.TabIndex = 7;
            this.treeView1.BeforeCollapse += new System.Windows.Forms.TreeViewCancelEventHandler(this.treeView1_BeforeCollapse);
            this.treeView1.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.treeView1_BeforeExpand);
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "文件名";
            this.columnHeader1.Width = 64;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "文件大小";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "文件类型";
            this.columnHeader3.Width = 61;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "文件路径";
            this.columnHeader4.Width = 115;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnxmldese);
            this.groupBox3.Controls.Add(this.btnxmlseri);
            this.groupBox3.Controls.Add(this.btndese);
            this.groupBox3.Controls.Add(this.btnseri);
            this.groupBox3.Controls.Add(this.btnInitdata);
            this.groupBox3.Controls.Add(this.dgvSeri);
            this.groupBox3.Location = new System.Drawing.Point(351, 341);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(427, 306);
            this.groupBox3.TabIndex = 8;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "序列化";
            // 
            // dgvSeri
            // 
            this.dgvSeri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSeri.Location = new System.Drawing.Point(15, 34);
            this.dgvSeri.Name = "dgvSeri";
            this.dgvSeri.RowTemplate.Height = 23;
            this.dgvSeri.Size = new System.Drawing.Size(249, 259);
            this.dgvSeri.TabIndex = 0;
            // 
            // btnInitdata
            // 
            this.btnInitdata.Location = new System.Drawing.Point(298, 50);
            this.btnInitdata.Name = "btnInitdata";
            this.btnInitdata.Size = new System.Drawing.Size(93, 20);
            this.btnInitdata.TabIndex = 1;
            this.btnInitdata.Text = "初始化数据";
            this.btnInitdata.UseVisualStyleBackColor = true;
            this.btnInitdata.Click += new System.EventHandler(this.btnInitdata_Click);
            // 
            // btnseri
            // 
            this.btnseri.Location = new System.Drawing.Point(282, 76);
            this.btnseri.Name = "btnseri";
            this.btnseri.Size = new System.Drawing.Size(139, 20);
            this.btnseri.TabIndex = 2;
            this.btnseri.Text = "序列化写入对象数据";
            this.btnseri.UseVisualStyleBackColor = true;
            this.btnseri.Click += new System.EventHandler(this.btnseri_Click);
            // 
            // btndese
            // 
            this.btndese.Location = new System.Drawing.Point(282, 110);
            this.btndese.Name = "btndese";
            this.btndese.Size = new System.Drawing.Size(139, 20);
            this.btndese.TabIndex = 3;
            this.btndese.Text = "反序列化对象数据";
            this.btndese.UseVisualStyleBackColor = true;
            this.btndese.Click += new System.EventHandler(this.btndese_Click);
            // 
            // btnxmlseri
            // 
            this.btnxmlseri.Location = new System.Drawing.Point(282, 136);
            this.btnxmlseri.Name = "btnxmlseri";
            this.btnxmlseri.Size = new System.Drawing.Size(139, 20);
            this.btnxmlseri.TabIndex = 4;
            this.btnxmlseri.Text = "xml序列化";
            this.btnxmlseri.UseVisualStyleBackColor = true;
            this.btnxmlseri.Click += new System.EventHandler(this.btnxmlseri_Click);
            // 
            // btnxmldese
            // 
            this.btnxmldese.Location = new System.Drawing.Point(282, 165);
            this.btnxmldese.Name = "btnxmldese";
            this.btnxmldese.Size = new System.Drawing.Size(139, 20);
            this.btnxmldese.TabIndex = 5;
            this.btnxmldese.Text = "xml反序列化";
            this.btnxmldese.UseVisualStyleBackColor = true;
            this.btnxmldese.Click += new System.EventHandler(this.btnxmldese_Click);
            // 
            // FrmFileStream
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 646);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnReader);
            this.Controls.Add(this.rtbReader);
            this.Controls.Add(this.btnWrite);
            this.Controls.Add(this.rtbWrite);
            this.Name = "FrmFileStream";
            this.Text = "FileStream";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeri)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbWrite;
        private System.Windows.Forms.Button btnWrite;
        private System.Windows.Forms.Button btnReader;
        private System.Windows.Forms.RichTextBox rtbReader;
        private System.Windows.Forms.Button btnCreateContent;
        private System.Windows.Forms.Button btnMoveContent;
        private System.Windows.Forms.Button btnCopyContent;
        private System.Windows.Forms.Button btnDeleteConten;
        private System.Windows.Forms.Button btnDeleteFile;
        private System.Windows.Forms.Button btnCopyFile;
        private System.Windows.Forms.Button btnMoveFile;
        private System.Windows.Forms.Button btnCreateFile;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Button btnInit;
        private System.Windows.Forms.Button btnDsourDir;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btndese;
        private System.Windows.Forms.Button btnseri;
        private System.Windows.Forms.Button btnInitdata;
        private System.Windows.Forms.DataGridView dgvSeri;
        private System.Windows.Forms.Button btnxmldese;
        private System.Windows.Forms.Button btnxmlseri;
    }
}