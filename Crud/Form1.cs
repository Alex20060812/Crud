using Crud.Modell;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;





namespace Crud
{
    public partial class Form1 : Form
    {
        private readonly HttpClient client = new HttpClient();
        private const string API = "https://retoolapi.dev/EnIMWC/data";
        private readonly BindingSource bs = new BindingSource();

        public Form1()
        {
            InitializeComponent();

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.DataSource = bs;

            Load += async (_, __) => await LoadData();
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
        }

        private async System.Threading.Tasks.Task LoadData()
        {
            var json = await client.GetStringAsync(API);
            var list = JsonConvert.DeserializeObject<List<Person>>(json);
            bs.DataSource = list;
        }

        // SOR KIJELÖLÉS → TEXTBOXOK
        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (bs.Current == null) return;

            var p = (Person)bs.Current;
            txtName.Text = p.name;
            txtOnline.Text = p.online;
            txtCvv.Text = p.cvv.ToString();
        }

        // ADD
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCvv.Text, out int cvv)) return;

            var p = new Person
            {
                name = txtName.Text,
                online = txtOnline.Text,
                cvv = cvv
            };

            var json = JsonConvert.SerializeObject(p);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PostAsync(API, content);
            await LoadData();
        }

        // UPDATE
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (bs.Current == null) return;
            if (!int.TryParse(txtCvv.Text, out int cvv)) return;

            var p = (Person)bs.Current;
            p.name = txtName.Text;
            p.online = txtOnline.Text;
            p.cvv = cvv;

            var json = JsonConvert.SerializeObject(p);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PutAsync($"{API}/{p.id}", content);
            await LoadData();
        }

        // DELETE
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (bs.Current == null) return;

            var p = (Person)bs.Current;
            await client.DeleteAsync($"{API}/{p.id}");
            await LoadData();
        }
    }
}
