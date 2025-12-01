using System.Reflection.Metadata.Ecma335;

namespace Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        /* Name: Sarah Mattson
         * Date: November 30 2025
         * This program rolls one dice or calculates mark stats.
         * Link to your repo in GitHub: 
         * */

        //class-level random object
        Random numberRand = new Random();

        private void Form1_Load(object sender, EventArgs e)
        {
            //select one roll radiobutton
            radOneRoll.Checked = true;
            grpMarkStats.Hide();

            //add your name to end of form title
            Text = "Sarah Mattson :)";

        }   // end form load

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearOneRoll();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearStats();
        }

        private void btnRollDice_Click(object sender, EventArgs e)
        {
            int dice1, dice2;
            //call ftn RollDice, placing returned number into integers
            dice1 = RollDice();
            dice2 = RollDice();

            //place integers into labels
            lblDice1.Text = Convert.ToString(dice1);
            lblDice2.Text = Convert.ToString(dice2);

            // call ftn GetName sending total and returning name
            GetName();

            //display name in label
            lblRollName.Text = GetName();
        }

        /* Name: ClearOneRoll
        *  Sent: nothing
        *  Return: nothing
        *  Clear the labels */

        private void ClearOneRoll()
        {
            lblDice1.Text = "";
            lblDice2.Text = "";
            lblRollName.Text = "";
        }



        /* Name: ClearStats
        *  Sent: nothing
        *  Return: nothing
        *  Reset nud to minimum value, chkbox unselected, 
        *  clear labels and listbox */

        private void ClearStats()
        {
            nudNumber.Value = nudNumber.Minimum;
            chkSeed.Checked = false;
            lblPass.Text = "";
            lblFail.Text = "";
            lblAverage.Text = "";
            lstMarks.Text = "";
        }


        /* Name: RollDice
        * Sent: nothing
        * Return: integer (1-6)
        * Simulates rolling one dice */

        private int RollDice()
        {
            return numberRand.Next(1, 7);
        }


        /* Name: GetName
        * Sent: 1 integer (total of dice1 and dice2) 
        * Return: string (name associated with total) 
        * Finds the name of dice roll based on total.
        * Use a switch statement with one return only
        * Names: 2 = Snake Eyes
        *        3 = Little Joe
        *        5 = Fever
        *        7 = Most Common
        *        9 = Center Field
        *        11 = Yo-leven
        *        12 = Boxcars
        * Anything else = No special name*/

        private string GetName()
        {
            int dice1 = Convert.ToInt16(lblDice1.Text);
            int dice2 = Convert.ToInt16(lblDice2.Text);
            int diceResult = dice1 + dice2;
            string Name = "";


            switch (diceResult)
            {
                case 2:
                    Name = "Snake Eyes";
                    break;
                case 3:
                    Name = "Little Joe";
                    break;
                case 5:
                    Name = "Fever";
                    break;
                case 7:
                    Name = "Most Common";
                    break;
                case 9:
                    Name = "Center Field";
                    break;
                case 11:
                    Name = "Yo-leven";
                    break;
                case 12:
                    Name = "Boxcars";
                    break;
                default:
                    Name = "No special name";
                    break;
            }
            return Name;

        }

        private void btnSwapNumbers_Click(object sender, EventArgs e)
        {
            //call ftn DataPresent twice sending string returning boolean
            DataPresent(lblDice1.Text);
            DataPresent(lblDice2.Text);
            //if data present in both labels, call SwapData sending both strings
            if (DataPresent(lblDice1.Text) && DataPresent(lblDice2.Text))
            {
                string dice1 = lblDice1.Text;
                string dice2 = lblDice2.Text;
                SwapData(ref dice1, ref dice2);

                //put data back into labels
                lblDice1.Text = dice1;
                lblDice2.Text = dice2;
            }

            //if data not present in either label display error msg
            else
            {
                MessageBox.Show("Roll the dice", "Data Missing");
            }
        }

        /* Name: DataPresent
        * Sent: string
        * Return: bool (true if data, false if not) 
        * See if string is empty or not*/


        private bool DataPresent(string labelText)
        {
            if (string.IsNullOrEmpty(labelText))
            {
                return false;
            }

            return true;
        }



        /* Name: SwapData
        * Sent: 2 strings
        * Return: none 
        * Swaps the memory locations of two strings*/
        private void SwapData(ref string dice1, ref string dice2)
        {

            string temp = dice1;
            dice1 = dice2;
            dice2 = temp;

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            //declare variables and array

            //check if seed value

            //fill array using random number

            //call CalcStats sending and returning data

            //display data sent back in labels - average, pass and fail
            // Format average always showing 2 decimal places 

        } // end Generate click

        private void radOneRoll_CheckedChanged(object sender, EventArgs e)
        {
            if (radOneRoll.Checked == true)
            {
                grpMarkStats.Hide();
                grpOneRoll.Show();


            }

            else
            {
                grpOneRoll.Hide();
                grpMarkStats.Show();
            }
        }

        private void chkSeed_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSeed.Checked == true)
            {
                DialogResult result = MessageBox.Show("Are you sure you want a seed value?", "Confirm Seed Value", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                 if (result == DialogResult.Yes)
                {
                    chkSeed.Checked = true;
                }
                else if (result == DialogResult.No)
                {
                    chkSeed.Checked = false;
                }

            }
        }

        /* Name: CalcStats
        * Sent: array and 2 integers
        * Return: average (double) 
        * Run a foreach loop through the array.
        * Passmark is 60%
        * Calculate average and count how many marks pass and fail
        * The pass and fail values must also get returned for display*/
    }
}
