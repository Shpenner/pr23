using pr23.Classes;
using pr23.Model;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace pr23
{
    public partial class MainWindow : Window
    {
        private OrderContext context = new OrderContext();
        private ICollectionView ordersView;

        public MainWindow()
        {
            InitializeComponent();
            sortBox.SelectedIndex = 0;
            ClearFields();
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                System.Collections.Generic.List<GiftOrder> orders = context.AllOrders();
                ordersView = CollectionViewSource.GetDefaultView(orders);
                ordersGrid.ItemsSource = ordersView;
                countText.Text = "Всего заказов: " + orders.Count;
                ApplySort();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть базу данных. " + ex.Message, "Ошибка");
            }
        }

        private void ApplySort()
        {
            if (ordersView == null)
                return;

            string property = "Id";
            ListSortDirection direction = ListSortDirection.Ascending;

            switch (sortBox.SelectedIndex)
            {
                case 1: property = "CustomerName"; break;
                case 2: property = "SendAt"; break;
                case 3:
                    property = "SendAt";
                    direction = ListSortDirection.Descending;
                    break;
                case 4: property = "DeliveryAddress"; break;
                case 5: property = "Email"; break;
            }

            using (ordersView.DeferRefresh())
            {
                ordersView.GroupDescriptions.Clear();
                if (groupByDate.IsChecked == true)
                    ordersView.GroupDescriptions.Add(new PropertyGroupDescription("SendDate"));

                ordersView.SortDescriptions.Clear();
                ordersView.SortDescriptions.Add(new SortDescription(property, direction));
                if (property != "Id")
                    ordersView.SortDescriptions.Add(new SortDescription("Id", ListSortDirection.Ascending));
            }
        }

        private void Sort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplySort();
        }

        private void Group_Changed(object sender, RoutedEventArgs e)
        {
            ApplySort();
        }

        private void Orders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            GiftOrder order = ordersGrid.SelectedItem as GiftOrder;
            if (order == null)
                return;

            tbName.Text = order.CustomerName;
            tbMessage.Text = order.Message;
            tbAddress.Text = order.DeliveryAddress;
            dpDate.SelectedDate = order.SendAt.Date;
            tbTime.Text = order.SendAt.ToString("HH:mm");
            tbEmail.Text = order.Email;
        }

        private GiftOrder ReadForm()
        {
            if (string.IsNullOrWhiteSpace(tbName.Text) || string.IsNullOrWhiteSpace(tbMessage.Text) ||
                string.IsNullOrWhiteSpace(tbAddress.Text) || string.IsNullOrWhiteSpace(tbEmail.Text))
            {
                MessageBox.Show("Заполните все поля заказа.");
                return null;
            }

            DateTime time;
            if (dpDate.SelectedDate == null || !DateTime.TryParseExact(tbTime.Text.Trim(), "HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out time))
            {
                MessageBox.Show("Укажите дату и время в формате ЧЧ:ММ.");
                return null;
            }

            try
            {
                MailAddress address = new MailAddress(tbEmail.Text.Trim());
                if (address.Address != tbEmail.Text.Trim())
                    throw new FormatException();
            }
            catch (FormatException)
            {
                MessageBox.Show("Укажите корректный адрес электронной почты.");
                return null;
            }

            return new GiftOrder
            {
                CustomerName = tbName.Text.Trim(),
                Message = tbMessage.Text.Trim(),
                DeliveryAddress = tbAddress.Text.Trim(),
                SendAt = dpDate.SelectedDate.Value.Date.Add(time.TimeOfDay),
                Email = tbEmail.Text.Trim()
            };
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            GiftOrder order = ReadForm();
            if (order == null)
                return;

            try
            {
                context.Save(order);
                LoadOrders();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            GiftOrder selected = ordersGrid.SelectedItem as GiftOrder;
            if (selected == null)
            {
                MessageBox.Show("Выберите заказ для изменения.");
                return;
            }

            GiftOrder order = ReadForm();
            if (order == null)
                return;

            try
            {
                order.Id = selected.Id;
                context.Save(order, true);
                LoadOrders();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            GiftOrder selected = ordersGrid.SelectedItem as GiftOrder;
            if (selected == null)
            {
                MessageBox.Show("Выберите заказ для удаления.");
                return;
            }

            if (MessageBox.Show("Удалить выбранный заказ?", "Удаление", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                context.Delete(selected.Id);
                LoadOrders();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            ordersGrid.SelectedItem = null;
            tbName.Clear();
            tbMessage.Clear();
            tbAddress.Clear();
            dpDate.SelectedDate = DateTime.Today;
            tbTime.Text = DateTime.Now.ToString("HH:mm");
            tbEmail.Clear();
        }
    }
}
