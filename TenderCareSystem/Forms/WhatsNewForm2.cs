using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TenderCareSystem.Forms
{
    public partial class WhatsNewForm2 : Form
    {
        public WhatsNewForm2()
        {
            InitializeComponent();
        }

        private void WhatsNewForm2_Load(object sender, EventArgs e)
        {
            int numberOfCards = 5; // Specify the desired number of cards
            GenerateCards(numberOfCards);
        }

        private void GenerateCards(int numberOfCards)
        {
            for (int i = 0; i < numberOfCards; i++)
            {
                Card card = new Card();
                // Customize the card properties and controls as needed
                // For example, you can set labels, images, or button text

                flowLayoutPanel1.Controls.Add(card);
            }
        }
    }

    public class Card   : UserControl
    {
        
        private Label titleLabel;
        private Label contentLabel;

            //Add control and properties for your card here
            //for example you can add button images and labels
        public Card()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            titleLabel = new Label();
            contentLabel = new Label();

            // Set properties for the titleLabel
            titleLabel.Text = "Card Title";
            titleLabel.Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(10, 10);

            // Set properties for the contentLabel
            contentLabel.Text = "Card content goes here.";
            contentLabel.AutoSize = true;
            contentLabel.Location = new Point(10, 40);

            // Add the labels to the UserControl
            Controls.Add(titleLabel);
            Controls.Add(contentLabel);
        }
    }
}
