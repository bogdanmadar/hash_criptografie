using Microsoft.Win32;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace HashCalculator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            PopulateAlgorithms();
        }

        private void PopulateAlgorithms()
        {
            string[] algos =
            {
                "MD5",
                "SHA1",
                "SHA256",
                "SHA384",
                "SHA512",
                "SHA3-256", 
                "SHA3-384",
                "SHA3-512"
            };

            cmbAlgorithms.ItemsSource = algos;
        }

        // Buton "Browse"
        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                txtFilePath.Text = openFileDialog.FileName;
                btnCalculate.IsEnabled = true;
                lblStatus.Text = "Fisier selectat.";
                txtResult.Text = string.Empty;
            }
        }

        // Buton "Calculeaza"
        private async void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            string filePath = txtFilePath.Text;
            string selectedAlgo = cmbAlgorithms.SelectedItem.ToString();

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Fisierul nu mai exista!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                // UI Feedback
                lblStatus.Text = $"Se calculeaza hash-ul {selectedAlgo}...";
                btnCalculate.IsEnabled = false;
                this.Cursor = System.Windows.Input.Cursors.Wait;

                // Executia propriu-zisa
                string hashResult = await CalculateHashAsync(filePath, selectedAlgo);

                // Afisare rezultat
                txtResult.Text = hashResult;
                lblStatus.Text = "Calcul finalizat cu succes.";
            }
            catch (PlatformNotSupportedException)
            {
                MessageBox.Show($"Algoritmul {selectedAlgo} nu este suportat pe aceasta platforma.", "Eroare compatibilitate", MessageBoxButton.OK, MessageBoxImage.Warning);
                lblStatus.Text = "Eroare.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"A aparut o eroare: {ex.Message}", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                lblStatus.Text = "Eroare.";
            }
            finally
            {
                // Resetare UI
                btnCalculate.IsEnabled = true;
                this.Cursor = System.Windows.Input.Cursors.Arrow;
            }
        }

        private async Task<string> CalculateHashAsync(string filePath, string algorithmName)
        {
            return await Task.Run(() =>
            {
                using (FileStream stream = File.OpenRead(filePath))
                {
                    HashAlgorithm algorithm = CreateAlgorithm(algorithmName);

                    if (algorithm == null)
                        throw new InvalidOperationException("Algoritm necunoscut.");

                    using (algorithm)
                    {
                        byte[] hashBytes = algorithm.ComputeHash(stream);

                        //Format Hexazecimal
                        return Convert.ToHexString(hashBytes);
                    }
                }
            });
        }

        private HashAlgorithm CreateAlgorithm(string name)
        {
            return name switch
            {
                "MD5" => MD5.Create(),
                "SHA1" => SHA1.Create(),
                "SHA256" => SHA256.Create(),
                "SHA384" => SHA384.Create(),
                "SHA512" => SHA512.Create(),
                "SHA3-256" => SHA3_256.Create(),
                "SHA3-384" => SHA3_384.Create(),
                "SHA3-512" => SHA3_512.Create(),
            };
        }
    }
}