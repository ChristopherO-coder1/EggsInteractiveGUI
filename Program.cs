using System;
using System.Windows.Forms;

namespace EggsInteractiveGUI
{
    public class EggsForm : Form
    {
        private TextBox[] chickenInputs = new TextBox[5];
        private Button calculateButton;
        private Label resultLabel;

        public EggsForm()
        {
            this.Text = "Eggs Calculator";
            this.Width = 400;
            this.Height = 300;

            Label instructions = new Label();
            instructions.Text = "Enter the number of eggs for each of the 5 chickens:";
            instructions.Top = 10;
            instructions.Left = 10;
            instructions.Width = 350;
            this.Controls.Add(instructions);


            // Create textboxes for 5 chickens
            for (int i = 0; i < 5; i++)
            {
                Label lbl = new Label();
                lbl.Text = $"Chicken {i + 1}:";
                lbl.Top = 40 + (i * 30);
                lbl.Left = 10;
                lbl.Width = 100;
                this.Controls.Add(lbl);

                chickenInputs[i] = new TextBox();
                chickenInputs[i].Top = 40 + (i * 30);
                chickenInputs[i].Left = 120;
                chickenInputs[i].Width = 100;
                this.Controls.Add(chickenInputs[i]);
            }

            //Button
            calculateButton = new Button();
            calculateButton.Text = "Calculate";
            calculateButton.Top = 200;
            calculateButton.Left = 10;
            calculateButton.Click += new EventHandler(CalculateEggs);
            this.Controls.Add(calculateButton);

            //Result Label
            resultLabel = new Label();
            resultLabel.Top = 240;
            resultLabel.Left = 10;
            resultLabel.Width = 350;
            this.Controls.Add(resultLabel);
        }
        private void CalculateEggs(object sender, EventArgs e)
        {
            int totalEggs = 0;

            for (int i = 0; i < 5; i++)
            {
                int eggs;
                if (int.TryParse(chickenInputs[i].Text, out eggs))
                {
                    totalEggs += eggs;
                }
                else
                {
                    MessageBox.Show($"Invalid input for Chicken {i + 1}. Please enter a number.");
                    return;
                }
            }

            int dozens = totalEggs / 12;
            int remainder = totalEggs % 12;

            resultLabel.Text = $"Total Eggs: {totalEggs} = {dozens} dozen and {remainder} eggs.";
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new EggsForm());
        }
    }
}