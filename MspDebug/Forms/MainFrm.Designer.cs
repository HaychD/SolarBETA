namespace MspDebug.Forms
{
    partial class MainFrm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFrm));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.apiList = new System.Windows.Forms.ListView();
            this.solTab = new System.Windows.Forms.TabControl();
            this.gsPage = new System.Windows.Forms.TabPage();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Inspectors = new System.Windows.Forms.TabPage();
            this.selPanel = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.reqTab = new System.Windows.Forms.TabControl();
            this.reqHead = new System.Windows.Forms.TabPage();
            this.reqHeadTxt = new System.Windows.Forms.RichTextBox();
            this.reqAmf = new System.Windows.Forms.TabPage();
            this.reqJson = new System.Windows.Forms.TabPage();
            this.reqJsonTxt = new System.Windows.Forms.RichTextBox();
            this.resTab = new System.Windows.Forms.TabControl();
            this.resHead = new System.Windows.Forms.TabPage();
            this.resHeadTxt = new System.Windows.Forms.RichTextBox();
            this.resAmf = new System.Windows.Forms.TabPage();
            this.resJson = new System.Windows.Forms.TabPage();
            this.resJsonTxt = new System.Windows.Forms.RichTextBox();
            this.breakPanel = new System.Windows.Forms.Panel();
            this.breakRes = new System.Windows.Forms.Button();
            this.runComp = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.amfContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyAmfValueStrip = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.solTab.SuspendLayout();
            this.gsPage.SuspendLayout();
            this.Inspectors.SuspendLayout();
            this.selPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.reqTab.SuspendLayout();
            this.reqHead.SuspendLayout();
            this.reqJson.SuspendLayout();
            this.resTab.SuspendLayout();
            this.resHead.SuspendLayout();
            this.resJson.SuspendLayout();
            this.breakPanel.SuspendLayout();
            this.amfContextMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.splitContainer1.Location = new System.Drawing.Point(0, 39);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.apiList);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.solTab);
            this.splitContainer1.Size = new System.Drawing.Size(881, 474);
            this.splitContainer1.SplitterDistance = 252;
            this.splitContainer1.TabIndex = 0;
            // 
            // apiList
            // 
            this.apiList.BackColor = System.Drawing.SystemColors.Control;
            this.apiList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.apiList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.apiList.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.apiList.HideSelection = false;
            this.apiList.Location = new System.Drawing.Point(0, 0);
            this.apiList.Name = "apiList";
            this.apiList.Size = new System.Drawing.Size(252, 474);
            this.apiList.TabIndex = 0;
            this.apiList.UseCompatibleStateImageBehavior = false;
            this.apiList.View = System.Windows.Forms.View.List;
            this.apiList.SelectedIndexChanged += new System.EventHandler(this.apiList_SelectedIndexChanged);
            this.apiList.DoubleClick += new System.EventHandler(this.apiList_DoubleClick);
            // 
            // solTab
            // 
            this.solTab.Controls.Add(this.gsPage);
            this.solTab.Controls.Add(this.Inspectors);
            this.solTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.solTab.Location = new System.Drawing.Point(0, 0);
            this.solTab.Name = "solTab";
            this.solTab.SelectedIndex = 0;
            this.solTab.Size = new System.Drawing.Size(625, 474);
            this.solTab.TabIndex = 0;
            // 
            // gsPage
            // 
            this.gsPage.BackColor = System.Drawing.SystemColors.Control;
            this.gsPage.Controls.Add(this.label7);
            this.gsPage.Controls.Add(this.label6);
            this.gsPage.Controls.Add(this.label5);
            this.gsPage.Controls.Add(this.label4);
            this.gsPage.Controls.Add(this.label3);
            this.gsPage.Controls.Add(this.label2);
            this.gsPage.Controls.Add(this.label1);
            this.gsPage.Location = new System.Drawing.Point(4, 22);
            this.gsPage.Name = "gsPage";
            this.gsPage.Padding = new System.Windows.Forms.Padding(3);
            this.gsPage.Size = new System.Drawing.Size(617, 448);
            this.gsPage.TabIndex = 0;
            this.gsPage.Text = "Get Started";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label7.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(126)))), ((int)(((byte)(164)))));
            this.label7.Location = new System.Drawing.Point(84, 137);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 15);
            this.label7.TabIndex = 6;
            this.label7.Text = "Composer";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Cursor = System.Windows.Forms.Cursors.Default;
            this.label6.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label6.Location = new System.Drawing.Point(332, 111);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(259, 315);
            this.label6.TabIndex = 5;
            this.label6.Text = resources.GetString("label6.Text");
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label5.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(126)))), ((int)(((byte)(164)))));
            this.label5.Location = new System.Drawing.Point(84, 111);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 15);
            this.label5.TabIndex = 4;
            this.label5.Text = "Inspectors";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(126)))), ((int)(((byte)(164)))));
            this.label4.Location = new System.Drawing.Point(83, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 19);
            this.label4.TabIndex = 3;
            this.label4.Text = "START";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(400, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "How To Use:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 426);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(175, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Created by: Khoora (Des)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Consolas", 14.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(193, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(220, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Welcome to Solar BETA";
            // 
            // Inspectors
            // 
            this.Inspectors.BackColor = System.Drawing.SystemColors.Control;
            this.Inspectors.Controls.Add(this.selPanel);
            this.Inspectors.Controls.Add(this.splitContainer2);
            this.Inspectors.Location = new System.Drawing.Point(4, 22);
            this.Inspectors.Name = "Inspectors";
            this.Inspectors.Padding = new System.Windows.Forms.Padding(3);
            this.Inspectors.Size = new System.Drawing.Size(617, 448);
            this.Inspectors.TabIndex = 1;
            this.Inspectors.Text = "Inspectors";
            // 
            // selPanel
            // 
            this.selPanel.Controls.Add(this.label9);
            this.selPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.selPanel.Location = new System.Drawing.Point(3, 3);
            this.selPanel.Name = "selPanel";
            this.selPanel.Size = new System.Drawing.Size(611, 442);
            this.selPanel.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(179, 217);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(259, 15);
            this.label9.TabIndex = 2;
            this.label9.Text = "Please select a session to incercept";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // splitContainer2
            // 
            this.splitContainer2.BackColor = System.Drawing.Color.LightSlateGray;
            this.splitContainer2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(3, 3);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.reqTab);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.resTab);
            this.splitContainer2.Panel2.Controls.Add(this.breakPanel);
            this.splitContainer2.Size = new System.Drawing.Size(611, 442);
            this.splitContainer2.SplitterDistance = 206;
            this.splitContainer2.TabIndex = 0;
            // 
            // reqTab
            // 
            this.reqTab.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.reqTab.Controls.Add(this.reqHead);
            this.reqTab.Controls.Add(this.reqAmf);
            this.reqTab.Controls.Add(this.reqJson);
            this.reqTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reqTab.Location = new System.Drawing.Point(0, 0);
            this.reqTab.Name = "reqTab";
            this.reqTab.SelectedIndex = 0;
            this.reqTab.Size = new System.Drawing.Size(609, 204);
            this.reqTab.TabIndex = 0;
            // 
            // reqHead
            // 
            this.reqHead.Controls.Add(this.reqHeadTxt);
            this.reqHead.Location = new System.Drawing.Point(4, 25);
            this.reqHead.Name = "reqHead";
            this.reqHead.Padding = new System.Windows.Forms.Padding(3);
            this.reqHead.Size = new System.Drawing.Size(601, 175);
            this.reqHead.TabIndex = 0;
            this.reqHead.Text = "Headers";
            this.reqHead.UseVisualStyleBackColor = true;
            // 
            // reqHeadTxt
            // 
            this.reqHeadTxt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reqHeadTxt.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reqHeadTxt.Location = new System.Drawing.Point(3, 3);
            this.reqHeadTxt.Name = "reqHeadTxt";
            this.reqHeadTxt.ReadOnly = true;
            this.reqHeadTxt.Size = new System.Drawing.Size(595, 169);
            this.reqHeadTxt.TabIndex = 0;
            this.reqHeadTxt.Text = "";
            // 
            // reqAmf
            // 
            this.reqAmf.Location = new System.Drawing.Point(4, 25);
            this.reqAmf.Name = "reqAmf";
            this.reqAmf.Padding = new System.Windows.Forms.Padding(3);
            this.reqAmf.Size = new System.Drawing.Size(601, 175);
            this.reqAmf.TabIndex = 1;
            this.reqAmf.Text = "AMF";
            this.reqAmf.UseVisualStyleBackColor = true;
            // 
            // reqJson
            // 
            this.reqJson.Controls.Add(this.reqJsonTxt);
            this.reqJson.Location = new System.Drawing.Point(4, 25);
            this.reqJson.Name = "reqJson";
            this.reqJson.Padding = new System.Windows.Forms.Padding(3);
            this.reqJson.Size = new System.Drawing.Size(601, 175);
            this.reqJson.TabIndex = 2;
            this.reqJson.Text = "JSON";
            this.reqJson.UseVisualStyleBackColor = true;
            // 
            // reqJsonTxt
            // 
            this.reqJsonTxt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reqJsonTxt.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reqJsonTxt.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.reqJsonTxt.Location = new System.Drawing.Point(3, 3);
            this.reqJsonTxt.Name = "reqJsonTxt";
            this.reqJsonTxt.ReadOnly = true;
            this.reqJsonTxt.Size = new System.Drawing.Size(595, 169);
            this.reqJsonTxt.TabIndex = 1;
            this.reqJsonTxt.Text = "{}";
            // 
            // resTab
            // 
            this.resTab.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.resTab.Controls.Add(this.resHead);
            this.resTab.Controls.Add(this.resAmf);
            this.resTab.Controls.Add(this.resJson);
            this.resTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resTab.Location = new System.Drawing.Point(0, 24);
            this.resTab.Name = "resTab";
            this.resTab.SelectedIndex = 0;
            this.resTab.Size = new System.Drawing.Size(609, 206);
            this.resTab.TabIndex = 1;
            // 
            // resHead
            // 
            this.resHead.Controls.Add(this.resHeadTxt);
            this.resHead.Location = new System.Drawing.Point(4, 25);
            this.resHead.Name = "resHead";
            this.resHead.Padding = new System.Windows.Forms.Padding(3);
            this.resHead.Size = new System.Drawing.Size(601, 177);
            this.resHead.TabIndex = 0;
            this.resHead.Text = "Headers";
            this.resHead.UseVisualStyleBackColor = true;
            // 
            // resHeadTxt
            // 
            this.resHeadTxt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resHeadTxt.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resHeadTxt.Location = new System.Drawing.Point(3, 3);
            this.resHeadTxt.Name = "resHeadTxt";
            this.resHeadTxt.ReadOnly = true;
            this.resHeadTxt.Size = new System.Drawing.Size(595, 171);
            this.resHeadTxt.TabIndex = 1;
            this.resHeadTxt.Text = "";
            // 
            // resAmf
            // 
            this.resAmf.Location = new System.Drawing.Point(4, 25);
            this.resAmf.Name = "resAmf";
            this.resAmf.Padding = new System.Windows.Forms.Padding(3);
            this.resAmf.Size = new System.Drawing.Size(601, 177);
            this.resAmf.TabIndex = 1;
            this.resAmf.Text = "AMF";
            this.resAmf.UseVisualStyleBackColor = true;
            // 
            // resJson
            // 
            this.resJson.Controls.Add(this.resJsonTxt);
            this.resJson.Location = new System.Drawing.Point(4, 25);
            this.resJson.Name = "resJson";
            this.resJson.Padding = new System.Windows.Forms.Padding(3);
            this.resJson.Size = new System.Drawing.Size(601, 177);
            this.resJson.TabIndex = 2;
            this.resJson.Text = "JSON";
            this.resJson.UseVisualStyleBackColor = true;
            // 
            // resJsonTxt
            // 
            this.resJsonTxt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resJsonTxt.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resJsonTxt.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.resJsonTxt.Location = new System.Drawing.Point(3, 3);
            this.resJsonTxt.Name = "resJsonTxt";
            this.resJsonTxt.ReadOnly = true;
            this.resJsonTxt.Size = new System.Drawing.Size(595, 171);
            this.resJsonTxt.TabIndex = 2;
            this.resJsonTxt.Text = "{}";
            // 
            // breakPanel
            // 
            this.breakPanel.BackColor = System.Drawing.Color.Firebrick;
            this.breakPanel.Controls.Add(this.breakRes);
            this.breakPanel.Controls.Add(this.runComp);
            this.breakPanel.Controls.Add(this.label8);
            this.breakPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.breakPanel.Location = new System.Drawing.Point(0, 0);
            this.breakPanel.Name = "breakPanel";
            this.breakPanel.Size = new System.Drawing.Size(609, 24);
            this.breakPanel.TabIndex = 2;
            this.breakPanel.Visible = false;
            // 
            // breakRes
            // 
            this.breakRes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(138)))), ((int)(((byte)(183)))));
            this.breakRes.Location = new System.Drawing.Point(228, 2);
            this.breakRes.Name = "breakRes";
            this.breakRes.Size = new System.Drawing.Size(129, 20);
            this.breakRes.TabIndex = 4;
            this.breakRes.Text = "Break on Response";
            this.breakRes.UseVisualStyleBackColor = false;
            this.breakRes.Click += new System.EventHandler(this.breakRes_Click);
            // 
            // runComp
            // 
            this.runComp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(189)))), ((int)(((byte)(246)))));
            this.runComp.Location = new System.Drawing.Point(366, 2);
            this.runComp.Name = "runComp";
            this.runComp.Size = new System.Drawing.Size(129, 20);
            this.runComp.TabIndex = 3;
            this.runComp.Text = "Run to Completion";
            this.runComp.UseVisualStyleBackColor = false;
            this.runComp.Click += new System.EventHandler(this.runComp_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(5, 5);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(210, 15);
            this.label8.TabIndex = 2;
            this.label8.Text = "Breakpoint hit. Tamper, then:\r\n";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Start Debugger";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Enabled = false;
            this.button2.Location = new System.Drawing.Point(118, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 23);
            this.button2.TabIndex = 2;
            this.button2.Text = "Stop Debugger";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(773, 12);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(100, 23);
            this.button3.TabIndex = 3;
            this.button3.Text = "Clear API List";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(281, 12);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(116, 23);
            this.button4.TabIndex = 4;
            this.button4.Text = "Enable Breakpoints";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Enabled = false;
            this.button5.Location = new System.Drawing.Point(403, 12);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(116, 23);
            this.button5.TabIndex = 5;
            this.button5.Text = "Disable Breakpoints";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // amfContextMenu
            // 
            this.amfContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyAmfValueStrip});
            this.amfContextMenu.Name = "amfContextMenu";
            this.amfContextMenu.Size = new System.Drawing.Size(134, 26);
            // 
            // copyAmfValueStrip
            // 
            this.copyAmfValueStrip.Name = "copyAmfValueStrip";
            this.copyAmfValueStrip.Size = new System.Drawing.Size(180, 22);
            this.copyAmfValueStrip.Text = "Copy Value";
            this.copyAmfValueStrip.Click += new System.EventHandler(this.copyAmfValueStrip_Click);
            // 
            // MainFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(881, 513);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.splitContainer1);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "MainFrm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MSP Debug - Solar BETA";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainFrm_FormClosing);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.solTab.ResumeLayout(false);
            this.gsPage.ResumeLayout(false);
            this.gsPage.PerformLayout();
            this.Inspectors.ResumeLayout(false);
            this.selPanel.ResumeLayout(false);
            this.selPanel.PerformLayout();
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.reqTab.ResumeLayout(false);
            this.reqHead.ResumeLayout(false);
            this.reqJson.ResumeLayout(false);
            this.resTab.ResumeLayout(false);
            this.resHead.ResumeLayout(false);
            this.resJson.ResumeLayout(false);
            this.breakPanel.ResumeLayout(false);
            this.breakPanel.PerformLayout();
            this.amfContextMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TabControl solTab;
        private System.Windows.Forms.TabPage gsPage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TabPage Inspectors;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.TabControl reqTab;
        private System.Windows.Forms.TabPage reqHead;
        private System.Windows.Forms.TabPage reqAmf;
        private System.Windows.Forms.TabControl resTab;
        private System.Windows.Forms.TabPage resHead;
        private System.Windows.Forms.TabPage resAmf;
        private System.Windows.Forms.Panel breakPanel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TabPage reqJson;
        private System.Windows.Forms.Button runComp;
        private System.Windows.Forms.TabPage resJson;
        private System.Windows.Forms.RichTextBox reqHeadTxt;
        private System.Windows.Forms.RichTextBox resHeadTxt;
        private System.Windows.Forms.Button breakRes;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.RichTextBox reqJsonTxt;
        private System.Windows.Forms.RichTextBox resJsonTxt;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.ListView apiList;
        private System.Windows.Forms.Panel selPanel;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ContextMenuStrip amfContextMenu;
        private System.Windows.Forms.ToolStripMenuItem copyAmfValueStrip;
    }
}

