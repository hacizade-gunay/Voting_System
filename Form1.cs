using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Voting_System
{
    public partial class Form1 : Form
    {
        // Namizədlər və səs sayları (yaddaşda saxlanılır)
        private Dictionary<string, int> votes = new Dictionary<string, int>
        {
            { "Əli Məmmədov", 0 },
            { "Leyla Həsənova", 0 },
            { "Orxan Quliyev", 0 },
            { "Aysel Bağırova", 0 }
        };

        // Artıq səs vermiş seçicilərin ID-ləri (təkrar səsin qarşısını alır)
        private HashSet<string> voters = new HashSet<string>();

        private TextBox txtVoterId;
        private List<RadioButton> radioButtons = new List<RadioButton>();
        private Button btnVote;
        private Button btnResults;
        private ListBox lstResults;
        private Label lblTotal;

        public Form1()
        {
            InitializeComponent();
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Səsvermə Sistemi";
            Size = new Size(420, 520);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblId = new Label { Text = "Seçici ID:", Location = new Point(20, 20), AutoSize = true };
            txtVoterId = new TextBox { Location = new Point(100, 17), Width = 260 };

            Label lblChoose = new Label { Text = "Namizədi seçin:", Location = new Point(20, 60), AutoSize = true };
            Controls.Add(lblId);
            Controls.Add(txtVoterId);
            Controls.Add(lblChoose);

            int y = 85;
            foreach (string name in votes.Keys)
            {
                RadioButton rb = new RadioButton { Text = name, Location = new Point(40, y), AutoSize = true };
                radioButtons.Add(rb);
                Controls.Add(rb);
                y += 30;
            }

            btnVote = new Button { Text = "Səs ver", Location = new Point(40, y + 10), Width = 140, Height = 35 };
            btnVote.Click += BtnVote_Click;

            btnResults = new Button { Text = "Nəticələr", Location = new Point(200, y + 10), Width = 140, Height = 35 };
            btnResults.Click += BtnResults_Click;

            lstResults = new ListBox { Location = new Point(20, y + 60), Size = new Size(360, 130) };
            lblTotal = new Label { Text = "Ümumi səs: 0", Location = new Point(20, y + 200), AutoSize = true };

            Controls.Add(btnVote);
            Controls.Add(btnResults);
            Controls.Add(lstResults);
            Controls.Add(lblTotal);
        }

        private void BtnVote_Click(object sender, EventArgs e)
        {
            string id = txtVoterId.Text.Trim();

            if (id == "")
            {
                MessageBox.Show("Seçici ID daxil edin!");
                return;
            }

            if (voters.Contains(id))
            {
                MessageBox.Show("Bu seçici artıq səs verib!");
                return;
            }

            RadioButton selected = radioButtons.FirstOrDefault(r => r.Checked);
            if (selected == null)
            {
                MessageBox.Show("Namizəd seçin!");
                return;
            }

            votes[selected.Text]++;
            voters.Add(id);

            MessageBox.Show("Səsiniz qəbul olundu. Təşəkkür edirik!");

            txtVoterId.Clear();
            selected.Checked = false;
            ShowResults();
        }

        private void BtnResults_Click(object sender, EventArgs e)
        {
            ShowResults();
        }

        private void ShowResults()
        {
            lstResults.Items.Clear();

            foreach (var item in votes.OrderByDescending(v => v.Value))
            {
                lstResults.Items.Add(item.Key + " - " + item.Value + " səs");
            }

            lblTotal.Text = "Ümumi səs: " + voters.Count;
        }
    }
}
