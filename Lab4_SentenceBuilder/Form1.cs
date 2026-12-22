using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4_SentenceBuilder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            KeyPreview = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxPreposition.Items.AddRange(new object[] // Вариант Б 
            {
                "На", "В", "При", "О"
            });

            comboBoxPreposition.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBoxPreposition.AutoCompleteSource = AutoCompleteSource.ListItems;

            comboBoxPreposition.DropDownStyle = ComboBoxStyle.DropDown;

            labelResult.Text = "";
            labelStatus.Text = "";
        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            // Вариант II = ComboBox – предлог, ListBox – прилагательное, GroupBox – существительное;
            // для обращения к элементам RadioButton в GroupBox применять цикл while.
            
            string preposition = null;

            if (comboBoxPreposition.SelectedItem != null)
                preposition = comboBoxPreposition.SelectedItem.ToString();
            else
                preposition = comboBoxPreposition.Text.Trim();

            if (string.IsNullOrEmpty(preposition))
            {
                MessageBox.Show("Выберите или введите предлог", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string adjective = null;

            if (listBoxAdjective.SelectedIndex >= 0)
                adjective = listBoxAdjective.SelectedItem.ToString();
            else
            {
                MessageBox.Show("Выберите прилагательное", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string noun = null;

            /*int i = 0;

            // Part II
            while (i < groupBoxNoun.Controls.Count)
            {
                if (groupBoxNoun.Controls[i] is RadioButton rb && rb.Checked)
                {
                    noun = rb.Text;
                    break;
                }
                i++;
            }*/

            // Part III
            foreach(Control control in groupBoxNoun.Controls)
            {
                if (control is RadioButton rb && rb.Checked)
                {
                    noun = rb.Text;
                    break;
                }
            }

            labelResult.Text = $"{preposition} {adjective} {noun}";

            if (checkBoxUppercase.Checked == true)
            {
                labelResult.Text = labelResult.Text.ToUpper();
            }
        }

        private void buttonAddAdjective_Click(object sender, EventArgs e)
        {
            string value = textBoxAdjective.Text.Trim();

            if (value == "")
            {
                MessageBox.Show("Введите прилагательное, которое хотите добавить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listBoxAdjective.Items.Contains(value))
            {
                MessageBox.Show("Такое прилагательное уже есть", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listBoxAdjective.Items.Add(value);
        }

        private void buttonDeleteAdjective_Click(object sender, EventArgs e)
        {
            if (listBoxAdjective.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите прилагательное для удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listBoxAdjective.Items.RemoveAt(listBoxAdjective.SelectedIndex);
        }

        private void buttonRewriteAdjective_Click(object sender, EventArgs e)
        {
            string value = textBoxAdjective.Text.Trim();

            if (value == "")
            {
                MessageBox.Show("Введите прилагательное, которым хотите заменить текущее", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listBoxAdjective.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите прилагательное, которое хотите заменить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listBoxAdjective.Items[listBoxAdjective.SelectedIndex] = value;
        }

        private void buttonClearSentence_Click(object sender, EventArgs e)
        {
            if (labelResult.Text != null)
                labelResult.Text = null;
        }

        private void buttonAddNoun_Click(object sender, EventArgs e)
        {
            string value = textBoxNoun.Text.Trim();

            if (value == "")
            {
                MessageBox.Show("Введите существительное, которое хотите добавить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (Control control in groupBoxNoun.Controls)
            {
                if (control is RadioButton rb)
                {
                    if (control.Text.Trim() == value)
                    {
                        MessageBox.Show("Такое существительное уже есть", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            RadioButton radioButton = new RadioButton();
            radioButton.Text = value;
            radioButton.AutoSize = true;

            groupBoxNoun.Controls.Add(radioButton);

            groupBoxNoun.Controls.SetChildIndex(radioButton, 0);

            int y = 19;

            foreach (Control control in groupBoxNoun.Controls)
            {
                if (control is RadioButton rb)
                {
                    rb.Location = new System.Drawing.Point(6, y);
                    y += 23;
                }
            }
        }

        private int comboSelectedIndex = -1;

        private void comboBoxPreposition_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboSelectedIndex = comboBoxPreposition.SelectedIndex;
        }

        // Вариант II: Ctrl+F4
        private void comboBoxPreposition_DropDown(object sender, EventArgs e)
        {
            labelStatus.Text = "Ctrl+F4 — добавить, Ctrl+Shift+F4 — изменить, Ctrl+Alt+F4 — удалить";
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && !e.Shift && !e.Alt && e.KeyCode == Keys.F4)
            {
                AddPreposition();
                e.Handled = true;
            }
            else if (e.Control && e.Shift && e.KeyCode == Keys.F4)
            {
                UpdatePreposition();
                e.Handled = true;
            }
            else if (e.Control && e.Alt && e.KeyCode == Keys.F4)
            {
                DeletePreposition();
                e.Handled = true;
            }
        }
        
        private void AddPreposition()
        {
            string value = comboBoxPreposition.Text.Trim();

            if (value == "")
            {
                MessageBox.Show("Введите предлог, который хотите добавить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxPreposition.Items.Contains(value))
            {
                MessageBox.Show("Такоq предлог уже есть", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
                comboBoxPreposition.Items.Add(value);

            comboSelectedIndex = comboBoxPreposition.Items.IndexOf(value);
            comboBoxPreposition.SelectedIndex = comboSelectedIndex;

            labelStatus.Text = "Предлог добавлен: " + value;
        }

        private void UpdatePreposition()
        {
            string value = comboBoxPreposition.Text.Trim();

            if (comboSelectedIndex < 0 || comboSelectedIndex >= comboBoxPreposition.Items.Count || value == "")
            {
                MessageBox.Show("Сначала выберите предлог из списка", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            comboBoxPreposition.Items[comboSelectedIndex] = value;
            labelStatus.Text = "Предлог изменён: " + value;
        }

        private void DeletePreposition()
        {
            if (comboSelectedIndex < 0 || comboSelectedIndex >= comboBoxPreposition.Items.Count)
            {
                MessageBox.Show("Сначала выберите предлог из списка", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            comboBoxPreposition.Items.RemoveAt(comboSelectedIndex);
            comboSelectedIndex = -1;
            comboBoxPreposition.Text = "";

            labelStatus.Text = "Предлог удалён";
        }
    }
}
