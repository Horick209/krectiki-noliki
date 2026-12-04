using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        // 5. Создайте три глобальные переменные:
        string current_player; // — обозначение текущего игрока
        int turn_count;        // — счет ходов
        Button[,] buttons;     // — массив кнопок

        public Form1()
        {
            InitializeComponent();

            // ИЗМЕНЕНИЕ: Очищаем label1 (верхний), а не label2
            label1.Text = "";
            label3.Text = "";

            ResetGame();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void Disabled_btn()
        {
            foreach (Button btn in buttons)
            {
                btn.Enabled = false;
            }
        }

        private bool CheckRows()
        {
            for (int i = 0; i < 3; i++)
            {
                if (buttons[i, 0].Text == current_player &&
                    buttons[i, 1].Text == current_player &&
                    buttons[i, 2].Text == current_player)
                {
                    return true;
                }
            }
            return false;
        }

        private bool CheckColumns()
        {
            for (int i = 0; i < 3; i++)
            {
                if (buttons[0, i].Text == current_player &&
                    buttons[1, i].Text == current_player &&
                    buttons[2, i].Text == current_player)
                {
                    return true;
                }
            }
            return false;
        }

        private bool CheckDiagonals()
        {
            if (buttons[0, 0].Text == current_player &&
                buttons[1, 1].Text == current_player &&
                buttons[2, 2].Text == current_player)
            {
                return true;
            }
            if (buttons[0, 2].Text == current_player &&
                buttons[1, 1].Text == current_player &&
                buttons[2, 0].Text == current_player)
            {
                return true;
            }
            return false;
        }

        private void ResetGame()
        {
            current_player = "X";
            label3.Text = $"{current_player}";
            turn_count = 0;
            buttons = new Button[3, 3]
            {
                { button1, button2, button3 },
                { button4, button5, button6 },
                { button7, button8, button9 }
            };
            foreach (Button btn in buttons)
            {
                btn.Text = string.Empty;
                btn.Enabled = true;
                btn.Click -= Button_Click;
                btn.Click += Button_Click;
            }

            // ИЗМЕНЕНИЕ: Очищаем label1 при перезапуске
            label1.Text = "";
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;

            // Защита от нажатия на уже занятую клетку
            if (clickedButton.Text != "")
            {
                return;
            }

            clickedButton.Text = current_player;
            clickedButton.Enabled = false;
            turn_count++;

            if (CheckRows() || CheckColumns() || CheckDiagonals())
            {
                // ИЗМЕНЕНИЕ: Выводим победителя в label1
                label1.Text = $"Победил {current_player}!";
                Disabled_btn();
            }
            else if (turn_count == 9)
            {
                // ИЗМЕНЕНИЕ: Выводим ничью в label1
                label1.Text = "Ничья!";
            }
            else
            {
                current_player = (current_player == "X") ? "O" : "X";
                label3.Text = $"{current_player}";
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void button1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}