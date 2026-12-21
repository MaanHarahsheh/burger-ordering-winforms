using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BurgerShopApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void textQuantity_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void checkedIngredient_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void buttonGO_Click(object sender, EventArgs e)
        {
            
                tabControl.SelectedIndex = 1;
            

        }

        private void tabBurgerOrder_Click(object sender, EventArgs e)
        {

        }

        private void textCustomerName_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            tabControl.SelectedIndex = 0;
        }

        private void openImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void comboBurgerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBurgerType.SelectedItem == null) return;

            string sItem = comboBurgerType.SelectedItem.ToString();

            if (sItem == "Kids")
            {
                listFlavour.Items.Clear();
                listFlavour.Items.Add("Happy Meal");
                listFlavour.SelectedIndex = 0;

                comboMeal.Enabled =false;
                comboMeal.SelectedIndex = -1;    
            }
            else {
                listFlavour.Items.Clear();
                listFlavour.Items.Add("Grill Harley");
                listFlavour.Items.Add("White Mushroom");
                listFlavour.Items.Add("Maxican");
                comboMeal.Enabled=true;
                
            }
        }

        private void textPhoneNumber_TextChanged(object sender, EventArgs e)
        {
            
                
        }

        private void comboMeal_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void printOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(textCustomerName.Text) ||string.IsNullOrWhiteSpace(textPhoneNumber.Text) ||string.IsNullOrWhiteSpace(textQuantity.Text) || comboBurgerType.SelectedIndex == -1 || listFlavour.SelectedIndex == -1 ||(comboMeal.Enabled && comboMeal.SelectedIndex == -1) || checkedIngredient.CheckedItems.Count == 0) 
            {
                MessageBox.Show("Missing Value", "Error" ,MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            int phonenum;
            if (!int.TryParse(textPhoneNumber.Text, out phonenum))
            {
                MessageBox.Show("Invalid Format:phone Number is invalid","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int quantity;
            if (!int.TryParse(textQuantity.Text, out quantity))
            {
                MessageBox.Show("Invalid Format","Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (quantity < 1)
            {
                MessageBox.Show("Enter a quantity of at least 1.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                return;
            }

            
            string type = comboBurgerType.SelectedItem.ToString();
            string flavor = listFlavour.SelectedItem.ToString();
            string option = comboMeal.Enabled ? comboMeal.SelectedItem.ToString() : "Happy Meal";

           
            string ingredients = "";
            foreach (object item in checkedIngredient.CheckedItems)
            {

                ingredients += item.ToString() + ", ";
            }
            if (ingredients.Length > 0)
            {
                ingredients = ingredients.TrimEnd(' ', ',');
            }


            double unitPrice = 0;

            if (type == "Beef")
            {
                if (option == "Meal")
                {
                    if (flavor == "Grill Harley") unitPrice = 6.75;
                    else if (flavor == "White Mushroom") unitPrice = 5.75;
                    else if (flavor == "Maxican") unitPrice = 5.25;
                }
                else if (option == "Sandwich")
                {
                    if (flavor == "Grill Harley") unitPrice = 6.0;
                    else if (flavor == "White Mushroom") unitPrice = 5.0;
                    else if (flavor == "Maxican") unitPrice = 4.75;
                }
            }
            else if (type == "Chicken")
            {
                if (option == "Meal")
                {
                    if (flavor == "Grill Harley") unitPrice = 5.75;
                    else if (flavor == "White Mushroom") unitPrice = 4.75;
                    else if (flavor == "Maxican") unitPrice = 4.25;
                }
                else if (option == "Sandwich")
                {
                    if (flavor == "Grill Harley") unitPrice = 4.75;
                    else if (flavor == "White Mushroom") unitPrice = 4.25;
                    else if (flavor == "Maxican") unitPrice = 4.00;
                }
            }
            else if (type == "Kids")
            {
                unitPrice = 2.5; 
            }

            double totalPrice = quantity * unitPrice;

           

            
            

            
           

            dataGridView.Rows.Add(textCustomerName.Text,DateTime.Now.ToString(),type,flavor,ingredients,option,quantity,totalPrice + " JD");

            MessageBox.Show("You have entered successfully!"); 
        }

        private void clearOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textCustomerName.Clear();
            textPhoneNumber.Clear();
            textQuantity.Clear();
            comboBurgerType.SelectedIndex = -1;
            listFlavour.Items.Clear();
            listFlavour.Items.Add("Grill Harley");
            listFlavour.Items.Add("White Mushroom");
            listFlavour.Items.Add("Maxican");

            
            for (int i = 0; i < checkedIngredient.Items.Count; i++)
            {
                checkedIngredient.SetItemChecked(i, false);
            }

            comboMeal.SelectedIndex = -1;
            comboMeal.Enabled = true;
        }

        private void saveAsImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Image Files|*.jpg;*.png";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image.Save(sfd.FileName);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void viewToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void startToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void sToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int num = rnd.Next(1, 4); 

            
            switch (num)
            {
                case 1:
                    labelTitle.ForeColor = Color.Green;
                    break;
                case 2:
                    labelTitle.ForeColor = Color.Red;
                    break;
                case 3:
                    labelTitle.ForeColor = Color.Purple;
                    break;
            }
            
            try
            {
                
                pictureBox1.Image = Image.FromFile( num + ".jpg");
            }
            catch(Exception ex)
            {
                timer1.Stop(); 
                MessageBox.Show("Error finding image: " + ex.Message);
            }
        }

        private void te_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile("2.jpg");
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Name: Maan Faek Alharhsheh\nId: 900001","How made this!");
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
