using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using ZOO.Data;

namespace ZOO.Views
{
    public partial class ReferenceView : UserControl, View
    {
        private readonly Func<IEnumerable> load;
        private readonly Action<int> delete;
        private readonly string selectionMessage;
        private readonly string linkedRecordsMessage;

        public ReferenceView(
            Func<IEnumerable> load,
            Action<int> delete,
            string selectionMessage,
            string linkedRecordsMessage,
            params DataGridColumn[] columns)
        {
            InitializeComponent();
            this.load = load;
            this.delete = delete;
            this.selectionMessage = selectionMessage;
            this.linkedRecordsMessage = linkedRecordsMessage;

            foreach (DataGridColumn column in columns)
                ReferenceGrid.Columns.Add(column);

            Reload();
        }

        public static DataGridTextColumn CreateColumn(
            string header, string property, DataGridLength width)
        {
            return new DataGridTextColumn
            {
                Header = header,
                Binding = new Binding(property),
                Width = width
            };
        }

        public void Reload()
        {
            ReferenceGrid.ItemsSource = load();
        }

        public void DeleteSelected()
        {
            if (ReferenceGrid.SelectedItem == null)
            {
                MessageBox.Show(selectionMessage);
                return;
            }

            int id = (int)ReferenceGrid.SelectedValue;

            try
            {
                delete(id);
            }
            catch (Exception ex)
            {
                if (DataStorage.IsForeignKeyViolation(ex))
                {
                    MessageBox.Show(
                        linkedRecordsMessage,
                        "Удаление невозможно",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Не удалось удалить запись.\n\n" + ex.Message,
                        "Удаление невозможно",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }

                return;
            }

            Reload();
        }
    }
}
