using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Nikola_Marusic_projekat_programiranje
{
    public partial class Form1 : Form
    {
        private List<Timovi> listaTimova = new List<Timovi>();
        private Queue<int> availableNumbers = new Queue<int>(Enumerable.Range(1, 18));
        private Stack<int> usedStrelciNumbers = new Stack<int>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PopulateListBox();
            string filePath = "strelci.txt";

            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom brisanja datoteke: {ex.Message}");
            }

           
            PopulateListBox();
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            tabPage1.BackgroundImageLayout = ImageLayout.Stretch;
            tabPage2.BackgroundImageLayout = ImageLayout.Stretch;
            tabPage3.BackgroundImageLayout = ImageLayout.Stretch;
            tabPage4.BackgroundImageLayout = ImageLayout.Stretch;
           
    }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string ime = ProveriSlova(textBox1.Text);
                int odigraneUtakmice = ProveriBroj(textBox2.Text, "Broj odigranih utakmica");
                int pobede = ProveriBroj(textBox3.Text, "Broj pobeda");
                int porazi = ProveriBroj(textBox4.Text, "Broj poraza");

                // Provera da li je broj odigranih mečeva jednak zbiru pobeda i poraza
                if (odigraneUtakmice != pobede + porazi)
                {
                    throw new Exception("Broj odigranih utakmica mora biti jednak zbiru pobeda i poraza.");
                }

                
                int redni_broj = GetNextNumber(); // Automatsko povećanje rednog broja
                Timovi euroleague = new Timovi(redni_broj, ime, odigraneUtakmice, pobede, porazi);

                // Dodavanje tima u listu
                listaTimova.Add(euroleague);

                // Sortiranje timova po broju pobeda
                listaTimova.Sort();

                // Čišćenje TextBox-ova
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}");
            }
        }

        private void PopulateListBox()
        {
            listBox1.Items.Clear();

            // Prikazivanje timova u ListBox-u sa rednim brojem (index)
            for (int i = 0; i < listaTimova.Count; i++)
            {
                var team = listaTimova[i];

                // Use string formatting to ensure a consistent width for each column
                string formattedString = $"{i + 1,-3} {team.PrikaziStatistiku()}";

                listBox1.Items.Add(formattedString);
            }
        }

        private string ProveriSlova(string input)
        {
            if (!input.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                throw new Exception("Ime tima može sadržavati samo slova.");
            }

            return input;
        }

        private int ProveriBroj(string input, string naziv)
        {
            if (!int.TryParse(input, out int broj) || broj < 0)
            {
                throw new Exception(naziv + " mora biti pozitivan ceo broj.");
            }

            return broj;
        }

        private int GetNextNumber()
        {
            if (availableNumbers.Count > 0)
            {
                return availableNumbers.Dequeue();
            }

            throw new InvalidOperationException("Nema dostupnih rednih brojeva.");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PopulateListBox();
        }

        private void button3_Click_2(object sender, EventArgs e)
        {
            string imeStrelca = textBox6.Text.Trim();
            string brojPoenaStr = textBox7.Text.Trim();

            // Provera da li su oba polja popunjena
            if (string.IsNullOrEmpty(imeStrelca) || string.IsNullOrEmpty(brojPoenaStr))
            {
                MessageBox.Show("Molimo vas da unesete ime strelca i broj poena.");
                return;
            }

            // Provera da li je broj poena validan
            if (!int.TryParse(brojPoenaStr, out int brojPoena))
            {
                MessageBox.Show("Unesite validan broj poena.");
                return;
            }

            // Dobavi redni broj strelca
            int redni_broj_strelca = GetNextStrelciNumber();

            // Dodaj podatke u ListBox
            string rezultat = $"{redni_broj_strelca} {imeStrelca} - {brojPoena} poena";
            

            // Dodaj podatke u datoteku "strelci.txt"
            try
            {
                using (StreamWriter sw = File.AppendText("strelci.txt"))
                {
                    sw.WriteLine(rezultat);
                }

                // Čišćenje TextBox-ova nakon dodavanja
                textBox6.Clear();
                textBox7.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Došlo je do greške pri upisu u datoteku: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
           

            StreamReader sr = new StreamReader("strelci.txt");
            string s;
            listBox2.Items.Clear();
            s = sr.ReadLine();
            while (s != null)
            {
                listBox2.Items.Add(s);
                s = sr.ReadLine();
            }
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                // Provjeri jesu li unesena najmanje deset timova u ListBox
                if (listBox1.Items.Count < 10)
                {
                    throw new Exception("Unesite najmanje deset timova prije prebacivanja na drugi tab.");
                }

                // Postavljanje indeksa odredišnog taba (u ovom slučaju, indeks 2)
                tabControl1.SelectedIndex = 2;
            }
            catch (Exception ex)
            {
                // Uhvaćena je greška - prikaži poruku
                MessageBox.Show(ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

  



private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            radioButton5.Text = radioButton1.Text;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            radioButton5.Text = radioButton2.Text;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            radioButton14.Text = radioButton3.Text;
            radioButton6.Text = radioButton4.Text;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            radioButton14.Text = radioButton4.Text;
            radioButton6.Text = radioButton3.Text;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            radioButton8.Text = radioButton5.Text;
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            radioButton8.Text = radioButton6.Text;
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            radioButton15.Text = radioButton7.Text;
        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            radioButton15.Text = radioButton8.Text;
        }

        private void radioButton9_CheckedChanged(object sender, EventArgs e)
        {
            radioButton16.Text = radioButton9.Text;
        }

        private void radioButton10_CheckedChanged(object sender, EventArgs e)
        {
            radioButton16.Text = radioButton10.Text;
        }

        private void radioButton11_CheckedChanged(object sender, EventArgs e)
        {
            radioButton17.Text = radioButton11.Text;
        }

        private void radioButton12_CheckedChanged(object sender, EventArgs e)
        {
            radioButton17.Text = radioButton12.Text;
        }

        private void radioButton15_CheckedChanged(object sender, EventArgs e)
        {
            radioButton19.Text = radioButton15.Text;
        }

        private void radioButton16_CheckedChanged(object sender, EventArgs e)
        {
            radioButton19.Text = radioButton16.Text;
        }

        private void radioButton17_CheckedChanged(object sender, EventArgs e)
        {
            radioButton20.Text = radioButton17.Text;
        }

        private void radioButton18_CheckedChanged(object sender, EventArgs e)
        {
            radioButton20.Text = radioButton18.Text;
        }

        private void radioButton19_CheckedChanged(object sender, EventArgs e)
        {
            string tekst=Convert.ToString(radioButton19.Text);
            textBox8.Text = tekst;
        }

        private void radioButton20_CheckedChanged(object sender, EventArgs e)
        {
            string tekst = Convert.ToString(radioButton20.Text);
            textBox8.Text = tekst;
        }

        private void radioButton13_CheckedChanged(object sender, EventArgs e)
        {
            radioButton18.Text = radioButton13.Text;
        }

        private void radioButton14_CheckedChanged(object sender, EventArgs e)
        {
            radioButton18.Text = radioButton14.Text;
        }


        private void button6_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedItem != null)
            {
                // Dobavi informacije o odabranoj utakmici direktno iz ListBox-a
                string odabranaUtakmica = checkedListBox1.SelectedItem.ToString();

                // Dodaj svoje utakmice u ListBox prilikom inicijalizacije forme
                DateTime vremeUtakmice = DateTime.MinValue;

                if (checkedListBox1.GetItemChecked(0))
                {
                    vremeUtakmice = new DateTime(2023, 12, 28, 18, 30, 0);
                }
                else if (checkedListBox1.GetItemChecked(1))
                {
                    vremeUtakmice = new DateTime(2023, 12, 28, 18, 30, 0);
                }
                else if (checkedListBox1.GetItemChecked(2))
                {
                    vremeUtakmice = new DateTime(2023, 12, 28, 19, 0, 0);
                }
                else if (checkedListBox1.GetItemChecked(3))
                {
                    vremeUtakmice = new DateTime(2023, 12, 28, 20, 0, 0);
                   
                }
                else if (checkedListBox1.GetItemChecked(4))
                {
                     vremeUtakmice = new DateTime(2023, 12, 28, 20,15, 0);
                   

                }
                else if (checkedListBox1.GetItemChecked(5))
                {
                     vremeUtakmice = new DateTime(2023, 12, 28, 20, 30, 0);
                   
                }
                else if (checkedListBox1.GetItemChecked(6))
                {
                     vremeUtakmice = new DateTime(2023, 12, 28, 20, 30, 0);
                    
                }
                else if (checkedListBox1.GetItemChecked(7))
                {
                     vremeUtakmice = new DateTime(2023, 12, 29, 20, 0, 0);
                   
                }
                else if (checkedListBox1.GetItemChecked(8))
                {
                     vremeUtakmice = new DateTime(2023, 12, 29, 21, 0, 0);
                    

                }
                PrikaziVremeDoUtakmice(vremeUtakmice);
            }
        }

        private void PrikaziVremeDoUtakmice(DateTime vremeUtakmice)
        {
            // Izračunaj vreme do utakmice
            TimeSpan vremeDoUtakmice = vremeUtakmice - DateTime.Now;

            // Prikazi vreme do utakmice u TextBox-u
            textBox9.Text = "Vreme do utakmice: "+vremeDoUtakmice.Days+" dana, "+vremeDoUtakmice.Hours+" sati i "+vremeDoUtakmice.Minutes+" minuta.";
        }

        private bool errorMessageBoxShown = false;

        private void tabControl1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            try
            {
                
                errorMessageBoxShown = false;

               
                if (listBox1.Items.Count < 10)
                {
                    throw new Exception("Unesite najmanje deset timova prije prebacivanja na drugi tab.");
                }

                string[] teamNames = new string[10];

                for (int i = 0; i < 10; i++)
                {
                    if (i < listBox1.Items.Count)
                    {
                        string teamInfo = listBox1.Items[i].ToString();
                        teamNames[i] = new string(teamInfo.Where(char.IsLetter).ToArray());
                    }
                    else
                    {
                      
                        teamNames[i] = "N/A";
                    }
                }
                radioButton1.Text = teamNames[8];
                radioButton2.Text = teamNames[9];
                radioButton3.Text = teamNames[6];
                radioButton4.Text = teamNames[7];
                radioButton7.Text = teamNames[0];
                radioButton9.Text = teamNames[3];
                radioButton10.Text = teamNames[4];
                radioButton11.Text = teamNames[2];
                radioButton12.Text = teamNames[5];
                radioButton13.Text = teamNames[1];
            }
            catch (Exception ex)
            {
                tabControl1.SelectedIndex = 0;
                if (!errorMessageBoxShown)
                {
                    MessageBox.Show(ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorMessageBoxShown = true;  
                }
            }
        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                if (i != e.Index)
                {
                    checkedListBox1.SetItemChecked(i, false);
                }
            }
        }

       
        private int GetNextStrelciNumber()
        {
            if (availableNumbers.Count > 0)
            {
                int nextNumber = availableNumbers.Dequeue();
                usedStrelciNumbers.Push(nextNumber);
                return nextNumber;
            }

            throw new InvalidOperationException("To je svih 18 timova");
        }

    }
}










