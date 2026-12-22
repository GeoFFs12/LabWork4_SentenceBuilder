namespace Lab4_SentenceBuilder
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
            this.comboBoxPreposition = new System.Windows.Forms.ComboBox();
            this.listBoxAdjective = new System.Windows.Forms.ListBox();
            this.groupBoxNoun = new System.Windows.Forms.GroupBox();
            this.radioButton10 = new System.Windows.Forms.RadioButton();
            this.radioButton9 = new System.Windows.Forms.RadioButton();
            this.radioButton8 = new System.Windows.Forms.RadioButton();
            this.radioButton7 = new System.Windows.Forms.RadioButton();
            this.radioButton6 = new System.Windows.Forms.RadioButton();
            this.radioButton5 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.labelResult = new System.Windows.Forms.Label();
            this.buttonBuild = new System.Windows.Forms.Button();
            this.checkBoxUppercase = new System.Windows.Forms.CheckBox();
            this.textBoxAdjective = new System.Windows.Forms.TextBox();
            this.buttonAddAdjective = new System.Windows.Forms.Button();
            this.buttonRewriteAdjective = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonDeleteAdjective = new System.Windows.Forms.Button();
            this.buttonClearSentence = new System.Windows.Forms.Button();
            this.textBoxNoun = new System.Windows.Forms.TextBox();
            this.buttonAddNoun = new System.Windows.Forms.Button();
            this.labelStatus = new System.Windows.Forms.Label();
            this.groupBoxNoun.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBoxPreposition
            // 
            this.comboBoxPreposition.FormattingEnabled = true;
            this.comboBoxPreposition.Location = new System.Drawing.Point(5, 79);
            this.comboBoxPreposition.Name = "comboBoxPreposition";
            this.comboBoxPreposition.Size = new System.Drawing.Size(116, 21);
            this.comboBoxPreposition.TabIndex = 0;
            this.comboBoxPreposition.DropDown += new System.EventHandler(this.comboBoxPreposition_DropDown);
            this.comboBoxPreposition.SelectedIndexChanged += new System.EventHandler(this.comboBoxPreposition_SelectedIndexChanged);
            // 
            // listBoxAdjective
            // 
            this.listBoxAdjective.FormattingEnabled = true;
            this.listBoxAdjective.Items.AddRange(new object[] {
            "красивом",
            "красивый",
            "красочном",
            "красочный",
            "живописном",
            "живописный",
            "ярком",
            "яркий",
            "тусклом",
            "тусклый"});
            this.listBoxAdjective.Location = new System.Drawing.Point(164, 36);
            this.listBoxAdjective.Name = "listBoxAdjective";
            this.listBoxAdjective.Size = new System.Drawing.Size(147, 43);
            this.listBoxAdjective.TabIndex = 1;
            // 
            // groupBoxNoun
            // 
            this.groupBoxNoun.Controls.Add(this.radioButton10);
            this.groupBoxNoun.Controls.Add(this.radioButton9);
            this.groupBoxNoun.Controls.Add(this.radioButton8);
            this.groupBoxNoun.Controls.Add(this.radioButton7);
            this.groupBoxNoun.Controls.Add(this.radioButton6);
            this.groupBoxNoun.Controls.Add(this.radioButton5);
            this.groupBoxNoun.Controls.Add(this.radioButton4);
            this.groupBoxNoun.Controls.Add(this.radioButton3);
            this.groupBoxNoun.Controls.Add(this.radioButton2);
            this.groupBoxNoun.Controls.Add(this.radioButton1);
            this.groupBoxNoun.Location = new System.Drawing.Point(352, 167);
            this.groupBoxNoun.Name = "groupBoxNoun";
            this.groupBoxNoun.Size = new System.Drawing.Size(126, 342);
            this.groupBoxNoun.TabIndex = 2;
            this.groupBoxNoun.TabStop = false;
            this.groupBoxNoun.Text = "Существительное";
            // 
            // radioButton10
            // 
            this.radioButton10.AutoSize = true;
            this.radioButton10.Checked = true;
            this.radioButton10.Location = new System.Drawing.Point(6, 19);
            this.radioButton10.Name = "radioButton10";
            this.radioButton10.Size = new System.Drawing.Size(81, 17);
            this.radioButton10.TabIndex = 9;
            this.radioButton10.TabStop = true;
            this.radioButton10.Text = "натюрморт";
            this.radioButton10.UseVisualStyleBackColor = true;
            // 
            // radioButton9
            // 
            this.radioButton9.AutoSize = true;
            this.radioButton9.Location = new System.Drawing.Point(6, 42);
            this.radioButton9.Name = "radioButton9";
            this.radioButton9.Size = new System.Drawing.Size(55, 17);
            this.radioButton9.TabIndex = 8;
            this.radioButton9.Text = "эскиз";
            this.radioButton9.UseVisualStyleBackColor = true;
            // 
            // radioButton8
            // 
            this.radioButton8.AutoSize = true;
            this.radioButton8.Location = new System.Drawing.Point(6, 65);
            this.radioButton8.Name = "radioButton8";
            this.radioButton8.Size = new System.Drawing.Size(65, 17);
            this.radioButton8.TabIndex = 7;
            this.radioButton8.Text = "портрет";
            this.radioButton8.UseVisualStyleBackColor = true;
            // 
            // radioButton7
            // 
            this.radioButton7.AutoSize = true;
            this.radioButton7.Location = new System.Drawing.Point(6, 88);
            this.radioButton7.Name = "radioButton7";
            this.radioButton7.Size = new System.Drawing.Size(69, 17);
            this.radioButton7.TabIndex = 6;
            this.radioButton7.Text = "пейзаже";
            this.radioButton7.UseVisualStyleBackColor = true;
            // 
            // radioButton6
            // 
            this.radioButton6.AutoSize = true;
            this.radioButton6.Location = new System.Drawing.Point(6, 111);
            this.radioButton6.Name = "radioButton6";
            this.radioButton6.Size = new System.Drawing.Size(66, 17);
            this.radioButton6.TabIndex = 5;
            this.radioButton6.Text = "рисунок";
            this.radioButton6.UseVisualStyleBackColor = true;
            // 
            // radioButton5
            // 
            this.radioButton5.AutoSize = true;
            this.radioButton5.Location = new System.Drawing.Point(6, 134);
            this.radioButton5.Name = "radioButton5";
            this.radioButton5.Size = new System.Drawing.Size(87, 17);
            this.radioButton5.TabIndex = 4;
            this.radioButton5.Text = "натюрморте";
            this.radioButton5.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Location = new System.Drawing.Point(7, 157);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(61, 17);
            this.radioButton4.TabIndex = 3;
            this.radioButton4.Text = "эскизе";
            this.radioButton4.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(7, 180);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(71, 17);
            this.radioButton3.TabIndex = 2;
            this.radioButton3.Text = "портрете";
            this.radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(6, 203);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(69, 17);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.Text = "пейзаже";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(6, 226);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(66, 17);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.Text = "рисунке";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelResult.Location = new System.Drawing.Point(50, 232);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(39, 16);
            this.labelResult.TabIndex = 3;
            this.labelResult.Text = "label1";
            // 
            // buttonBuild
            // 
            this.buttonBuild.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonBuild.Location = new System.Drawing.Point(53, 167);
            this.buttonBuild.Name = "buttonBuild";
            this.buttonBuild.Size = new System.Drawing.Size(168, 43);
            this.buttonBuild.TabIndex = 4;
            this.buttonBuild.Text = "Построить предложение";
            this.buttonBuild.UseVisualStyleBackColor = true;
            this.buttonBuild.Click += new System.EventHandler(this.buttonBuild_Click);
            // 
            // checkBoxUppercase
            // 
            this.checkBoxUppercase.AutoSize = true;
            this.checkBoxUppercase.Location = new System.Drawing.Point(53, 144);
            this.checkBoxUppercase.Name = "checkBoxUppercase";
            this.checkBoxUppercase.Size = new System.Drawing.Size(260, 17);
            this.checkBoxUppercase.TabIndex = 5;
            this.checkBoxUppercase.Text = "Сделать все буквы предложения заглавными";
            this.checkBoxUppercase.UseVisualStyleBackColor = true;
            // 
            // textBoxAdjective
            // 
            this.textBoxAdjective.Location = new System.Drawing.Point(352, 36);
            this.textBoxAdjective.Name = "textBoxAdjective";
            this.textBoxAdjective.Size = new System.Drawing.Size(152, 20);
            this.textBoxAdjective.TabIndex = 6;
            // 
            // buttonAddAdjective
            // 
            this.buttonAddAdjective.Location = new System.Drawing.Point(352, 62);
            this.buttonAddAdjective.Name = "buttonAddAdjective";
            this.buttonAddAdjective.Size = new System.Drawing.Size(152, 38);
            this.buttonAddAdjective.TabIndex = 7;
            this.buttonAddAdjective.Text = "Добавить прилагательное в список";
            this.buttonAddAdjective.UseVisualStyleBackColor = true;
            this.buttonAddAdjective.Click += new System.EventHandler(this.buttonAddAdjective_Click);
            // 
            // buttonRewriteAdjective
            // 
            this.buttonRewriteAdjective.Location = new System.Drawing.Point(352, 106);
            this.buttonRewriteAdjective.Name = "buttonRewriteAdjective";
            this.buttonRewriteAdjective.Size = new System.Drawing.Size(150, 36);
            this.buttonRewriteAdjective.TabIndex = 8;
            this.buttonRewriteAdjective.Text = "Заменить выбранное прилагательное";
            this.buttonRewriteAdjective.UseVisualStyleBackColor = true;
            this.buttonRewriteAdjective.Click += new System.EventHandler(this.buttonRewriteAdjective_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(2, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Предлог";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(161, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Прилагательное";
            // 
            // buttonDeleteAdjective
            // 
            this.buttonDeleteAdjective.Location = new System.Drawing.Point(164, 85);
            this.buttonDeleteAdjective.Name = "buttonDeleteAdjective";
            this.buttonDeleteAdjective.Size = new System.Drawing.Size(146, 43);
            this.buttonDeleteAdjective.TabIndex = 11;
            this.buttonDeleteAdjective.Text = "Удалить выбранное прилагательное";
            this.buttonDeleteAdjective.UseVisualStyleBackColor = true;
            this.buttonDeleteAdjective.Click += new System.EventHandler(this.buttonDeleteAdjective_Click);
            // 
            // buttonClearSentence
            // 
            this.buttonClearSentence.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonClearSentence.Location = new System.Drawing.Point(53, 275);
            this.buttonClearSentence.Name = "buttonClearSentence";
            this.buttonClearSentence.Size = new System.Drawing.Size(168, 43);
            this.buttonClearSentence.TabIndex = 12;
            this.buttonClearSentence.Text = "Очистить";
            this.buttonClearSentence.UseVisualStyleBackColor = true;
            this.buttonClearSentence.Click += new System.EventHandler(this.buttonClearSentence_Click);
            // 
            // textBoxNoun
            // 
            this.textBoxNoun.Location = new System.Drawing.Point(494, 179);
            this.textBoxNoun.Name = "textBoxNoun";
            this.textBoxNoun.Size = new System.Drawing.Size(160, 20);
            this.textBoxNoun.TabIndex = 13;
            // 
            // buttonAddNoun
            // 
            this.buttonAddNoun.Location = new System.Drawing.Point(494, 209);
            this.buttonAddNoun.Name = "buttonAddNoun";
            this.buttonAddNoun.Size = new System.Drawing.Size(160, 44);
            this.buttonAddNoun.TabIndex = 14;
            this.buttonAddNoun.Text = "Добавить существительное (в начало группы)";
            this.buttonAddNoun.UseVisualStyleBackColor = true;
            this.buttonAddNoun.Click += new System.EventHandler(this.buttonAddNoun_Click);
            // 
            // labelStatus
            // 
            this.labelStatus.Location = new System.Drawing.Point(2, 9);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(153, 47);
            this.labelStatus.TabIndex = 15;
            this.labelStatus.Text = "label3";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(875, 521);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.buttonAddNoun);
            this.Controls.Add(this.textBoxNoun);
            this.Controls.Add(this.buttonClearSentence);
            this.Controls.Add(this.buttonDeleteAdjective);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonRewriteAdjective);
            this.Controls.Add(this.buttonAddAdjective);
            this.Controls.Add(this.textBoxAdjective);
            this.Controls.Add(this.checkBoxUppercase);
            this.Controls.Add(this.buttonBuild);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.groupBoxNoun);
            this.Controls.Add(this.listBoxAdjective);
            this.Controls.Add(this.comboBoxPreposition);
            this.Name = "Form1";
            this.Text = "Построитель предложений (рисование В.10)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.groupBoxNoun.ResumeLayout(false);
            this.groupBoxNoun.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxPreposition;
        private System.Windows.Forms.ListBox listBoxAdjective;
        private System.Windows.Forms.GroupBox groupBoxNoun;
        private System.Windows.Forms.RadioButton radioButton5;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Button buttonBuild;
        private System.Windows.Forms.RadioButton radioButton10;
        private System.Windows.Forms.RadioButton radioButton9;
        private System.Windows.Forms.RadioButton radioButton8;
        private System.Windows.Forms.RadioButton radioButton7;
        private System.Windows.Forms.RadioButton radioButton6;
        private System.Windows.Forms.CheckBox checkBoxUppercase;
        private System.Windows.Forms.TextBox textBoxAdjective;
        private System.Windows.Forms.Button buttonAddAdjective;
        private System.Windows.Forms.Button buttonRewriteAdjective;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonDeleteAdjective;
        private System.Windows.Forms.Button buttonClearSentence;
        private System.Windows.Forms.TextBox textBoxNoun;
        private System.Windows.Forms.Button buttonAddNoun;
        private System.Windows.Forms.Label labelStatus;
    }
}

