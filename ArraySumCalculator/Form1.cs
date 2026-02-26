using System;
using System.Windows.Forms;
using System.Drawing;

namespace ArraySum
{
    public partial class Form1 : Form
    {
        private TextBox[] inputBoxes;
        private Button calculateButton;
        private Button clearButton;
        private Label resultLabel;
        private Label titleLabel;
        private Panel mainPanel;

        private const int ARRAY_SIZE = 10;

        public Form1()
        {
            this.Text = "Сумма элементов массива";
            this.Size = new Size(450, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            CreateInterface();
        }

        private void CreateInterface()
        {
            titleLabel = new Label
            {
                Text = "Введите 10 целых чисел:",
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(120, 20),
                Size = new Size(250, 30),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(titleLabel);

            mainPanel = new Panel
            {
                Location = new Point(30, 60),
                Size = new Size(380, 280),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(mainPanel);

            inputBoxes = new TextBox[ARRAY_SIZE];

            for (int i = 0; i < ARRAY_SIZE; i++)
            {
                Label label = new Label
                {
                    Text = $"arr[{i}] =",
                    Location = new Point(20, 15 + i * 25),
                    Size = new Size(50, 20),
                    Font = new Font("Arial", 9),
                    TextAlign = ContentAlignment.MiddleRight,
                    ForeColor = Color.Black
                };
                mainPanel.Controls.Add(label);

                inputBoxes[i] = new TextBox
                {
                    Location = new Point(80, 15 + i * 25),
                    Size = new Size(80, 20),
                    Font = new Font("Arial", 9),
                    BorderStyle = BorderStyle.FixedSingle
                };
                mainPanel.Controls.Add(inputBoxes[i]);
            }

            Panel buttonPanel = new Panel
            {
                Location = new Point(30, 350),
                Size = new Size(380, 50),
                BackColor = Color.FromArgb(240, 240, 240)
            };
            this.Controls.Add(buttonPanel);

            calculateButton = new Button
            {
                Text = "Вычислить сумму",
                Location = new Point(80, 10),
                Size = new Size(120, 30),
                BackColor = Color.LightGray,
                ForeColor = Color.Black,
                Font = new Font("Arial", 9),
                FlatStyle = FlatStyle.Standard
            };
            calculateButton.Click += CalculateButton_Click;
            buttonPanel.Controls.Add(calculateButton);

            clearButton = new Button
            {
                Text = "Очистить",
                Location = new Point(220, 10),
                Size = new Size(80, 30),
                BackColor = Color.LightGray,
                ForeColor = Color.Black,
                Font = new Font("Arial", 9),
                FlatStyle = FlatStyle.Standard
            };
            clearButton.Click += ClearButton_Click;
            buttonPanel.Controls.Add(clearButton);

            resultLabel = new Label
            {
                Text = "Сумма: ",
                Font = new Font("Arial", 10, FontStyle.Bold),
                Location = new Point(30, 410),
                Size = new Size(380, 20),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(resultLabel);
        }

        private void CalculateButton_Click(object sender, EventArgs e)
        {
            try
            {
                int[] array = new int[ARRAY_SIZE];
                int sum = 0;

                for (int i = 0; i < ARRAY_SIZE; i++)
                {
                    if (string.IsNullOrWhiteSpace(inputBoxes[i].Text))
                    {
                        MessageBox.Show($"Введите значение для элемента arr[{i}]!",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!int.TryParse(inputBoxes[i].Text, out array[i]))
                    {
                        MessageBox.Show($"Элемент arr[{i}] должен быть целым числом!",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    sum += array[i];
                }

                resultLabel.Text = $"Сумма всех элементов: {sum}";

                MessageBox.Show($"Сумма всех элементов массива = {sum}",
                    "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < ARRAY_SIZE; i++)
            {
                inputBoxes[i].Text = "";
            }

            resultLabel.Text = "Сумма: ";
        }
    }
}