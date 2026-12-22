using Microsoft.EntityFrameworkCore;
using OvKurs.Services;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace OvKurs.Windows
{
    public class CharacteristicCheckItem
    {
        public int IdHar { get; set; }
        public string Title { get; set; } = "";
        public bool IsSelected { get; set; }
    }

    public partial class CharacteristicsFilterWindow : Window
    {
        public List<int> SelectedIds { get; private set; } = new();

        public CharacteristicsFilterWindow(IEnumerable<int>? currentSelectedIds = null)
        {
            InitializeComponent();

            var selectedSet = currentSelectedIds?.ToHashSet() ?? new HashSet<int>();

            var items = DBService.Instance.Context.Характеристикаs
                .AsNoTracking()
                .OrderBy(h => h.Type)
                .Select(h => new CharacteristicCheckItem
                {
                    IdHar = h.IdHar,
                    Title = h.Type,
                    IsSelected = selectedSet.Contains(h.IdHar)
                })
                .ToList();

            lbCharacteristics.ItemsSource = items;
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            if (lbCharacteristics.ItemsSource is IEnumerable<CharacteristicCheckItem> items)
            {
                foreach (var item in items)
                    item.IsSelected = false;
                lbCharacteristics.Items.Refresh();
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            if (lbCharacteristics.ItemsSource is IEnumerable<CharacteristicCheckItem> items)
            {
                SelectedIds = items.Where(i => i.IsSelected).Select(i => i.IdHar).ToList();
            }

            DialogResult = true;
            Close();
        }
    }
}