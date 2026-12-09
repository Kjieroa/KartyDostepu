
using karty_dostepu;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace RejestracjaKart
{
    public partial class MainWindow : Window
    {
        private List<AccessCard> cards = new List<AccessCard>();

        public MainWindow()
        {
            InitializeComponent();
        }

        // GENEROWANIE KARTY
        private void btnGenerate_Click(
            object sender, RoutedEventArgs e)
        {
            string fullName = txtFullName.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show(
                    "Podaj imię i nazwisko uczestnika.",
                    "Błąd walidacji",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (!int.TryParse(txtDays.Text, out int days)
                || days < 1 || days > 365)
            {
                MessageBox.Show(
                    "Podaj liczbę dni z zakresu 1-365.",
                    "Błąd walidacji",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            string role =
                (cmbRole.SelectedItem as ComboBoxItem)?.Content
                .ToString() ?? "Uczeń";

            AccessCard card = new AccessCard(
                fullName,
                role,
                days,
                chkAdminRights.IsChecked == true,
                chkLabNetwork.IsChecked == true
            );

            cards.Add(card);

            lstCards.Items.Add(card);

            // Kopiowanie kodu do schowka
            if (chkCopyCode.IsChecked == true)
            {
                Clipboard.SetText(card.AccessCode);
            }

            // Reset formularza
            txtFullName.Clear();
            txtDays.Text = "1";
            cmbRole.SelectedIndex = 0;

            chkAdminRights.IsChecked = false;
            chkLabNetwork.IsChecked = false;

            MessageBox.Show(
                "Karta została wygenerowana.\nKod: "
                + card.AccessCode,
                "Sukces",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // WYŚWIETLANIE SZCZEGÓŁÓW
        private void lstCards_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            AccessCard card =
                lstCards.SelectedItem as AccessCard;

            if (card == null)
            {
                txtDetails.Text = "Wybierz kartę z listy.";
                return;
            }

            txtDetails.Text =
                "Imię i nazwisko: " + card.FullName + "\n" +
                "Rola: " + card.Role + "\n" +
                "Liczba dni: " + card.Days + "\n" +
                "Uprawnienia administracyjne: " +
                (card.HasAdminRights ? "Tak" : "Nie") + "\n" +
                "Dostęp do sieci LAN: " +
                (card.HasLabNetwork ? "Tak" : "Nie") + "\n" +
                "Kod dostępu: " + card.AccessCode;
        }

        // USUWANIE KARTY
        private void btnRemove_Click(
            object sender, RoutedEventArgs e)
        {
            if (lstCards.SelectedItem == null)
            {
                MessageBox.Show(
                    "Zaznacz kartę, którą chcesz usunąć.",
                    "Informacja",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            int index = lstCards.SelectedIndex;

            cards.RemoveAt(index);
            lstCards.Items.RemoveAt(index);

            txtDetails.Text = "Wybierz kartę z listy.";
        }

        // EKSPORT DO PLIKU TXT
        private void btnExport_Click(
            object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "Pliki tekstowe (*.txt)|*.txt";
            dialog.FileName = "karty_dostepu.txt";

            if (dialog.ShowDialog() == true)
            {
                List<string> lines = new List<string>();

                lines.Add("LISTA KART DOSTEPU");
                lines.Add("==================");
                lines.Add("");

                foreach (AccessCard card in cards)
                {
                    lines.Add(card.ToString());
                    lines.Add("Uprawnienia administracyjne: " +
                        (card.HasAdminRights ? "Tak" : "Nie"));
                    lines.Add("Dostęp do LAN: " +
                        (card.HasLabNetwork ? "Tak" : "Nie"));
                    lines.Add("--------------------------------");
                }

                File.WriteAllLines(dialog.FileName, lines);

                MessageBox.Show(
                    "Zapisano " + cards.Count +
                    " rekordów do pliku.",
                    "Eksport zakończony",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}
