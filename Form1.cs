using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Program2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int age; //inputed age
            int days; //inputed days 
            int jacket; //inputed lifejacket
            const int jacketcost = 15; //constant jacket cost is 15
            double boatprice; //The cost of the boats
            double peopleprice; //Cost of the amount of people
            double jacketprice; //total cost of the life jackets
            double grandtotal; //Total of boat price, people price, and jacket price

            int.TryParse(jacketTxt.Text, out jacket); //number of jackets inputed

            if (int.TryParse(ageTxt.Text, out age) && age >= 21) //age inputed
            {
                if (int.TryParse(daysTxt.Text, out days) && days > 0) //number of days inputed
                {
                    if (boatCombo.SelectedIndex >= 0)
                    {
                        if (peopleCombo.SelectedIndex >= 0)
                        {
                            if (boatCombo.Text == "Houseboat")//
                            { boatprice = 1200; } //Cost of Houseboat
                            else if (boatCombo.Text == "Pontoon Boat")
                            { boatprice = 300.25; } //Cost of Pontoon Boat
                            else if (boatCombo.Text == "Speed Boat")
                            { boatprice = 250.50; } //Cost of Speed Boat
                            else if (boatCombo.Text == "Canoe")
                            { boatprice = 100; } //Cost of Canoe
                            else if (boatCombo.Text == "Kayak")
                            { boatprice = 50; } //Cost of Kayak
                            else { boatprice = 0; } //Cost if nothing is selected

                            if (peopleCombo.Text == "1")
                            {peopleprice = 25;} //Cost of one person
                            else if (peopleCombo.Text == "2")
                            { peopleprice = 50; } //Cost of two people
                            else if (peopleCombo.Text == "3")
                            { peopleprice = 75; } //Cost of three people
                            else { peopleprice = 100;} //Cost of four people

                            if (yesRadio.Checked && jacket>0)
                            { jacketprice = jacket * jacketcost; } //If yes, jacketcost times the number of jackets
                            else { jacketprice = 0;} //If no jackets then jacket price is zero

                            boatprice = days * boatprice; //total boatprice is the boat times the number of days rented
                            grandtotal = jacketprice + peopleprice + boatprice; //Grand total cost

                            boatLbl.Text = $"{boatprice.ToString("C")}"; 
                            peopleLbl.Text = $"{peopleprice.ToString("C")}";
                            LJLbl.Text = $"{jacketprice.ToString("C")}";
                            TotalLbl.Text = $"{grandtotal.ToString("C")}";

                        }

                        {
                            if (ageTxt.Text == "")
                            {
                                MessageBox.Show("Too Young to Rent a Boat!");
                            }
                            else if (boatCombo.Text == "")
                            {
                                MessageBox.Show("You must select a boat!");
                            }
                            else if (daysTxt.Text == "")
                            {
                                MessageBox.Show("You must select how many days!");
                            }
                            else if (peopleCombo.Text == "")
                            {
                                MessageBox.Show("You must select how many people!");
                            }





                        }
                    }
                }
            }
        }
    }       
}
