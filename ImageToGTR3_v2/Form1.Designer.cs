namespace ImageToZeppOS
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.button_PngToTga = new System.Windows.Forms.Button();
            this.button_TgaToPng = new System.Windows.Forms.Button();
            this.label_version = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.radioButton_type2 = new System.Windows.Forms.RadioButton();
            this.radioButton_type1 = new System.Windows.Forms.RadioButton();
            this.checkBox_newAlgorithm = new System.Windows.Forms.CheckBox();
            this.radioButton_type3 = new System.Windows.Forms.RadioButton();
            this.checkBox_oldAlgorithm = new System.Windows.Forms.CheckBox();
            this.checkBox_externalConverter = new System.Windows.Forms.CheckBox();
            this.numericUpDown_colorCount = new System.Windows.Forms.NumericUpDown();
            this.button_Batch_TgaToPng = new System.Windows.Forms.Button();
            this.button_Batch_PngToTga = new System.Windows.Forms.Button();
            this.button_Cancel = new System.Windows.Forms.Button();
            this.label_PaletteDither = new System.Windows.Forms.Label();
            this.comboBox_PaletteDither = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_colorCount)).BeginInit();
            this.SuspendLayout();
            // 
            // progressBar1
            // 
            resources.ApplyResources(this.progressBar1, "progressBar1");
            this.progressBar1.Name = "progressBar1";
            this.toolTip1.SetToolTip(this.progressBar1, resources.GetString("progressBar1.ToolTip"));
            // 
            // button_PngToTga
            // 
            resources.ApplyResources(this.button_PngToTga, "button_PngToTga");
            this.button_PngToTga.Name = "button_PngToTga";
            this.toolTip1.SetToolTip(this.button_PngToTga, resources.GetString("button_PngToTga.ToolTip"));
            this.button_PngToTga.UseVisualStyleBackColor = true;
            this.button_PngToTga.Click += new System.EventHandler(this.button_PngToTga_Click);
            // 
            // button_TgaToPng
            // 
            resources.ApplyResources(this.button_TgaToPng, "button_TgaToPng");
            this.button_TgaToPng.Name = "button_TgaToPng";
            this.toolTip1.SetToolTip(this.button_TgaToPng, resources.GetString("button_TgaToPng.ToolTip"));
            this.button_TgaToPng.UseVisualStyleBackColor = true;
            this.button_TgaToPng.Click += new System.EventHandler(this.button_TgaToPng_Click);
            // 
            // label_version
            // 
            resources.ApplyResources(this.label_version, "label_version");
            this.label_version.Name = "label_version";
            this.toolTip1.SetToolTip(this.label_version, resources.GetString("label_version.ToolTip"));
            // 
            // toolTip1
            // 
            this.toolTip1.AutoPopDelay = 32000;
            this.toolTip1.InitialDelay = 500;
            this.toolTip1.ReshowDelay = 100;
            // 
            // radioButton_type2
            // 
            resources.ApplyResources(this.radioButton_type2, "radioButton_type2");
            this.radioButton_type2.Name = "radioButton_type2";
            this.toolTip1.SetToolTip(this.radioButton_type2, resources.GetString("radioButton_type2.ToolTip"));
            this.radioButton_type2.UseVisualStyleBackColor = true;
            // 
            // radioButton_type1
            // 
            resources.ApplyResources(this.radioButton_type1, "radioButton_type1");
            this.radioButton_type1.Checked = true;
            this.radioButton_type1.Name = "radioButton_type1";
            this.radioButton_type1.TabStop = true;
            this.toolTip1.SetToolTip(this.radioButton_type1, resources.GetString("radioButton_type1.ToolTip"));
            this.radioButton_type1.UseVisualStyleBackColor = true;
            // 
            // checkBox_newAlgorithm
            // 
            resources.ApplyResources(this.checkBox_newAlgorithm, "checkBox_newAlgorithm");
            this.checkBox_newAlgorithm.Name = "checkBox_newAlgorithm";
            this.toolTip1.SetToolTip(this.checkBox_newAlgorithm, resources.GetString("checkBox_newAlgorithm.ToolTip"));
            this.checkBox_newAlgorithm.UseVisualStyleBackColor = true;
            this.checkBox_newAlgorithm.CheckedChanged += new System.EventHandler(this.checkBox_Algorithm_CheckedChanged);
            // 
            // radioButton_type3
            // 
            resources.ApplyResources(this.radioButton_type3, "radioButton_type3");
            this.radioButton_type3.Name = "radioButton_type3";
            this.toolTip1.SetToolTip(this.radioButton_type3, resources.GetString("radioButton_type3.ToolTip"));
            this.radioButton_type3.UseVisualStyleBackColor = true;
            // 
            // checkBox_oldAlgorithm
            // 
            resources.ApplyResources(this.checkBox_oldAlgorithm, "checkBox_oldAlgorithm");
            this.checkBox_oldAlgorithm.Name = "checkBox_oldAlgorithm";
            this.toolTip1.SetToolTip(this.checkBox_oldAlgorithm, resources.GetString("checkBox_oldAlgorithm.ToolTip"));
            this.checkBox_oldAlgorithm.UseVisualStyleBackColor = true;
            this.checkBox_oldAlgorithm.CheckedChanged += new System.EventHandler(this.checkBox_Algorithm_CheckedChanged);
            // 
            // checkBox_externalConverter
            // 
            resources.ApplyResources(this.checkBox_externalConverter, "checkBox_externalConverter");
            this.checkBox_externalConverter.Name = "checkBox_externalConverter";
            this.toolTip1.SetToolTip(this.checkBox_externalConverter, resources.GetString("checkBox_externalConverter.ToolTip"));
            this.checkBox_externalConverter.UseVisualStyleBackColor = true;
            // 
            // numericUpDown_colorCount
            // 
            resources.ApplyResources(this.numericUpDown_colorCount, "numericUpDown_colorCount");
            this.numericUpDown_colorCount.Maximum = new decimal(new int[] {
            65536,
            0,
            0,
            0});
            this.numericUpDown_colorCount.Name = "numericUpDown_colorCount";
            this.toolTip1.SetToolTip(this.numericUpDown_colorCount, resources.GetString("numericUpDown_colorCount.ToolTip"));
            this.numericUpDown_colorCount.Value = new decimal(new int[] {
            256,
            0,
            0,
            0});
            // 
            // button_Batch_TgaToPng
            // 
            resources.ApplyResources(this.button_Batch_TgaToPng, "button_Batch_TgaToPng");
            this.button_Batch_TgaToPng.Name = "button_Batch_TgaToPng";
            this.toolTip1.SetToolTip(this.button_Batch_TgaToPng, resources.GetString("button_Batch_TgaToPng.ToolTip"));
            this.button_Batch_TgaToPng.UseVisualStyleBackColor = true;
            this.button_Batch_TgaToPng.Click += new System.EventHandler(this.button_Batch_TgaToPng_Click);
            // 
            // button_Batch_PngToTga
            // 
            resources.ApplyResources(this.button_Batch_PngToTga, "button_Batch_PngToTga");
            this.button_Batch_PngToTga.Name = "button_Batch_PngToTga";
            this.toolTip1.SetToolTip(this.button_Batch_PngToTga, resources.GetString("button_Batch_PngToTga.ToolTip"));
            this.button_Batch_PngToTga.UseVisualStyleBackColor = true;
            this.button_Batch_PngToTga.Click += new System.EventHandler(this.button_Batch_PngToTga_Click);
            // 
            // button_Cancel
            // 
            resources.ApplyResources(this.button_Cancel, "button_Cancel");
            this.button_Cancel.Name = "button_Cancel";
            this.toolTip1.SetToolTip(this.button_Cancel, resources.GetString("button_Cancel.ToolTip"));
            this.button_Cancel.UseVisualStyleBackColor = true;
            this.button_Cancel.Click += new System.EventHandler(this.button_Cancel_Click);
            // 
            // label_PaletteDither
            // 
            resources.ApplyResources(this.label_PaletteDither, "label_PaletteDither");
            this.label_PaletteDither.Name = "label_PaletteDither";
            this.toolTip1.SetToolTip(this.label_PaletteDither, resources.GetString("label_PaletteDither.ToolTip"));
            // 
            // comboBox_PaletteDither
            // 
            resources.ApplyResources(this.comboBox_PaletteDither, "comboBox_PaletteDither");
            this.comboBox_PaletteDither.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_PaletteDither.FormattingEnabled = true;
            this.comboBox_PaletteDither.Items.AddRange(new object[] {
            resources.GetString("comboBox_PaletteDither.Items"),
            resources.GetString("comboBox_PaletteDither.Items1"),
            resources.GetString("comboBox_PaletteDither.Items2")});
            this.comboBox_PaletteDither.Name = "comboBox_PaletteDither";
            this.toolTip1.SetToolTip(this.comboBox_PaletteDither, resources.GetString("comboBox_PaletteDither.ToolTip"));
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.checkBox_externalConverter);
            this.Controls.Add(this.button_Batch_PngToTga);
            this.Controls.Add(this.button_Batch_TgaToPng);
            this.Controls.Add(this.checkBox_oldAlgorithm);
            this.Controls.Add(this.radioButton_type3);
            this.Controls.Add(this.numericUpDown_colorCount);
            this.Controls.Add(this.checkBox_newAlgorithm);
            this.Controls.Add(this.radioButton_type2);
            this.Controls.Add(this.radioButton_type1);
            this.Controls.Add(this.label_version);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.button_PngToTga);
            this.Controls.Add(this.button_TgaToPng);
            this.Controls.Add(this.button_Cancel);
            this.Controls.Add(this.label_PaletteDither);
            this.Controls.Add(this.comboBox_PaletteDither);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.toolTip1.SetToolTip(this, resources.GetString("$this.ToolTip"));
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_colorCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button button_PngToTga;
        private System.Windows.Forms.Button button_TgaToPng;
        private System.Windows.Forms.Label label_version;
        private System.Windows.Forms.RadioButton radioButton_type1;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.RadioButton radioButton_type2;
        private System.Windows.Forms.CheckBox checkBox_newAlgorithm;
        private System.Windows.Forms.NumericUpDown numericUpDown_colorCount;
        private System.Windows.Forms.RadioButton radioButton_type3;
        private System.Windows.Forms.CheckBox checkBox_oldAlgorithm;
        private System.Windows.Forms.Button button_Batch_TgaToPng;
        private System.Windows.Forms.Button button_Batch_PngToTga;
        private System.Windows.Forms.CheckBox checkBox_externalConverter;
        private System.Windows.Forms.Button button_Cancel;
        private System.Windows.Forms.Label label_PaletteDither;
        private System.Windows.Forms.ComboBox comboBox_PaletteDither;
    }
}

