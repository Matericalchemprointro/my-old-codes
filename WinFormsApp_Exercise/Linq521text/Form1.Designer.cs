namespace Linq521text
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsStudent = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.修改选中学生名字ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.从XML重新加载ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnSearchclass = new System.Windows.Forms.Button();
            this.btnSearchStu = new System.Windows.Forms.Button();
            this.btnAgePXlittle = new System.Windows.Forms.Button();
            this.btnGroupSEX = new System.Windows.Forms.Button();
            this.btnlookAllclassSTU = new System.Windows.Forms.Button();
            this.btnGroupClass = new System.Windows.Forms.Button();
            this.btnMHSearch = new System.Windows.Forms.Button();
            this.txtStuName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnclassSearch = new System.Windows.Forms.Button();
            this.txtClass = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnLinqBL = new System.Windows.Forms.Button();
            this.btnXMLnew = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.cmsStudent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(240, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "ClassroomId";
            this.Column1.HeaderText = "班级编号";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "ClassroomName";
            this.Column2.HeaderText = "班级名称";
            this.Column2.Name = "Column2";
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6});
            this.dataGridView2.ContextMenuStrip = this.cmsStudent;
            this.dataGridView2.Location = new System.Drawing.Point(322, 0);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowTemplate.Height = 23;
            this.dataGridView2.Size = new System.Drawing.Size(207, 150);
            this.dataGridView2.TabIndex = 1;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "ClassroomId";
            this.Column3.HeaderText = "班级编号";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "Name";
            this.Column4.HeaderText = "姓名";
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "Age";
            this.Column5.HeaderText = "年龄";
            this.Column5.Name = "Column5";
            // 
            // Column6
            // 
            this.Column6.DataPropertyName = "Sex";
            this.Column6.HeaderText = "性别";
            this.Column6.Name = "Column6";
            // 
            // cmsStudent
            // 
            this.cmsStudent.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.修改选中学生名字ToolStripMenuItem,
            this.从XML重新加载ToolStripMenuItem});
            this.cmsStudent.Name = "cmsStudent";
            this.cmsStudent.Size = new System.Drawing.Size(173, 48);
            // 
            // 修改选中学生名字ToolStripMenuItem
            // 
            this.修改选中学生名字ToolStripMenuItem.Name = "修改选中学生名字ToolStripMenuItem";
            this.修改选中学生名字ToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
            this.修改选中学生名字ToolStripMenuItem.Text = "修改选中学生名字";
            // 
            // 从XML重新加载ToolStripMenuItem
            // 
            this.从XML重新加载ToolStripMenuItem.Name = "从XML重新加载ToolStripMenuItem";
            this.从XML重新加载ToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
            this.从XML重新加载ToolStripMenuItem.Text = "从 XML 重新加载";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 161);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "班级编号";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(63, 156);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(79, 21);
            this.textBox1.TabIndex = 3;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(152, 157);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(87, 20);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "查询";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnSearchclass
            // 
            this.btnSearchclass.Location = new System.Drawing.Point(250, 38);
            this.btnSearchclass.Name = "btnSearchclass";
            this.btnSearchclass.Size = new System.Drawing.Size(66, 27);
            this.btnSearchclass.TabIndex = 5;
            this.btnSearchclass.Text = "查询班级";
            this.btnSearchclass.UseVisualStyleBackColor = true;
            this.btnSearchclass.Click += new System.EventHandler(this.btnSearchclass_Click);
            // 
            // btnSearchStu
            // 
            this.btnSearchStu.Location = new System.Drawing.Point(250, 101);
            this.btnSearchStu.Name = "btnSearchStu";
            this.btnSearchStu.Size = new System.Drawing.Size(66, 24);
            this.btnSearchStu.TabIndex = 6;
            this.btnSearchStu.Text = "查询学生";
            this.btnSearchStu.UseVisualStyleBackColor = true;
            this.btnSearchStu.Click += new System.EventHandler(this.btnSearchStu_Click);
            // 
            // btnAgePXlittle
            // 
            this.btnAgePXlittle.Location = new System.Drawing.Point(426, 175);
            this.btnAgePXlittle.Name = "btnAgePXlittle";
            this.btnAgePXlittle.Size = new System.Drawing.Size(103, 23);
            this.btnAgePXlittle.TabIndex = 7;
            this.btnAgePXlittle.Text = "按年龄从高到低";
            this.btnAgePXlittle.UseVisualStyleBackColor = true;
            this.btnAgePXlittle.Click += new System.EventHandler(this.btnAgePXlittle_Click);
            // 
            // btnGroupSEX
            // 
            this.btnGroupSEX.Location = new System.Drawing.Point(426, 197);
            this.btnGroupSEX.Name = "btnGroupSEX";
            this.btnGroupSEX.Size = new System.Drawing.Size(103, 23);
            this.btnGroupSEX.TabIndex = 8;
            this.btnGroupSEX.Text = "按性别分组统计";
            this.btnGroupSEX.UseVisualStyleBackColor = true;
            this.btnGroupSEX.Click += new System.EventHandler(this.btnGroupSEX_Click);
            // 
            // btnlookAllclassSTU
            // 
            this.btnlookAllclassSTU.Location = new System.Drawing.Point(48, 349);
            this.btnlookAllclassSTU.Name = "btnlookAllclassSTU";
            this.btnlookAllclassSTU.Size = new System.Drawing.Size(135, 23);
            this.btnlookAllclassSTU.TabIndex = 9;
            this.btnlookAllclassSTU.Text = "查看所有班级的学生";
            this.btnlookAllclassSTU.UseVisualStyleBackColor = true;
            this.btnlookAllclassSTU.Click += new System.EventHandler(this.btnlookAllclassSTU_Click);
            // 
            // btnGroupClass
            // 
            this.btnGroupClass.Location = new System.Drawing.Point(48, 374);
            this.btnGroupClass.Name = "btnGroupClass";
            this.btnGroupClass.Size = new System.Drawing.Size(135, 23);
            this.btnGroupClass.TabIndex = 10;
            this.btnGroupClass.Text = "按班级分组统计人数";
            this.btnGroupClass.UseVisualStyleBackColor = true;
            this.btnGroupClass.Click += new System.EventHandler(this.btnGroupClass_Click);
            // 
            // btnMHSearch
            // 
            this.btnMHSearch.Location = new System.Drawing.Point(463, 154);
            this.btnMHSearch.Name = "btnMHSearch";
            this.btnMHSearch.Size = new System.Drawing.Size(66, 23);
            this.btnMHSearch.TabIndex = 13;
            this.btnMHSearch.Text = "模糊查询";
            this.btnMHSearch.UseVisualStyleBackColor = true;
            this.btnMHSearch.Click += new System.EventHandler(this.btnMHSearch_Click);
            // 
            // txtStuName
            // 
            this.txtStuName.Location = new System.Drawing.Point(363, 153);
            this.txtStuName.Name = "txtStuName";
            this.txtStuName.Size = new System.Drawing.Size(79, 21);
            this.txtStuName.TabIndex = 12;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(304, 158);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 11;
            this.label2.Text = "学生姓名";
            // 
            // btnclassSearch
            // 
            this.btnclassSearch.Location = new System.Drawing.Point(145, 400);
            this.btnclassSearch.Name = "btnclassSearch";
            this.btnclassSearch.Size = new System.Drawing.Size(94, 23);
            this.btnclassSearch.TabIndex = 16;
            this.btnclassSearch.Text = "查询学生信息";
            this.btnclassSearch.UseVisualStyleBackColor = true;
            this.btnclassSearch.Click += new System.EventHandler(this.btnclassSearch_Click);
            // 
            // txtClass
            // 
            this.txtClass.Location = new System.Drawing.Point(60, 401);
            this.txtClass.Name = "txtClass";
            this.txtClass.Size = new System.Drawing.Size(79, 21);
            this.txtClass.TabIndex = 15;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1, 406);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 14;
            this.label3.Text = "班级名称";
            // 
            // dataGridView3
            // 
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Location = new System.Drawing.Point(0, 193);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.Size = new System.Drawing.Size(240, 150);
            this.dataGridView3.TabIndex = 17;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnLinqBL);
            this.groupBox1.Controls.Add(this.btnXMLnew);
            this.groupBox1.Location = new System.Drawing.Point(250, 216);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(278, 224);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "xml";
            // 
            // btnLinqBL
            // 
            this.btnLinqBL.Location = new System.Drawing.Point(98, 20);
            this.btnLinqBL.Name = "btnLinqBL";
            this.btnLinqBL.Size = new System.Drawing.Size(94, 23);
            this.btnLinqBL.TabIndex = 18;
            this.btnLinqBL.Text = "使用Linq遍历";
            this.btnLinqBL.UseVisualStyleBackColor = true;
            this.btnLinqBL.Click += new System.EventHandler(this.btnLinqBL_Click);
            // 
            // btnXMLnew
            // 
            this.btnXMLnew.Location = new System.Drawing.Point(6, 20);
            this.btnXMLnew.Name = "btnXMLnew";
            this.btnXMLnew.Size = new System.Drawing.Size(94, 23);
            this.btnXMLnew.TabIndex = 17;
            this.btnXMLnew.Text = "新建保存Xml";
            this.btnXMLnew.UseVisualStyleBackColor = true;
            this.btnXMLnew.Click += new System.EventHandler(this.btnXMLnew_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(539, 450);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView3);
            this.Controls.Add(this.btnclassSearch);
            this.Controls.Add(this.txtClass);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnMHSearch);
            this.Controls.Add(this.txtStuName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnGroupClass);
            this.Controls.Add(this.btnlookAllclassSTU);
            this.Controls.Add(this.btnGroupSEX);
            this.Controls.Add(this.btnAgePXlittle);
            this.Controls.Add(this.btnSearchStu);
            this.Controls.Add(this.btnSearchclass);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.cmsStudent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSearchclass;
        private System.Windows.Forms.Button btnSearchStu;
        private System.Windows.Forms.Button btnAgePXlittle;
        private System.Windows.Forms.Button btnGroupSEX;
        private System.Windows.Forms.Button btnlookAllclassSTU;
        private System.Windows.Forms.Button btnGroupClass;
        private System.Windows.Forms.Button btnMHSearch;
        private System.Windows.Forms.TextBox txtStuName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnclassSearch;
        private System.Windows.Forms.TextBox txtClass;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.ContextMenuStrip cmsStudent;
        private System.Windows.Forms.ToolStripMenuItem 修改选中学生名字ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 从XML重新加载ToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnXMLnew;
        private System.Windows.Forms.Button btnLinqBL;
    }
}

