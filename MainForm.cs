using SubscriptionsWinFormsLab2.Data;
using SubscriptionsWinFormsLab2.Models;

namespace SubscriptionsWinFormsLab2.Forms;

public class MainForm : Form
{
    private readonly SubscriptionRepository _repository = new();
    private readonly List<Subscription> _subscriptions = new();

    private DataGridView _grid = null!;
    private ComboBox _typeComboBox = null!;
    private ComboBox _constructorComboBox = null!;
    private TextBox _serviceNameTextBox = null!;
    private NumericUpDown _basePriceNumeric = null!;
    private ComboBox _qualityComboBox = null!;
    private NumericUpDown _screensNumeric = null!;
    private CheckBox _offlineCheckBox = null!;
    private CheckBox _familyCheckBox = null!;
    private NumericUpDown _monthsNumeric = null!;
    private TextBox _resultTextBox = null!;

    public MainForm()
    {
        Text = "ЛР2 ООП — Учёт подписок";
        Width = 1120;
        Height = 740;
        StartPosition = FormStartPosition.CenterScreen;

        InitializeControls();
        LoadData();
    }

    private void InitializeControls()
    {
        _grid = new DataGridView
        {
            Left = 15,
            Top = 15,
            Width = 690,
            Height = 390,
            ReadOnly = true,
            AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        _grid.SelectionChanged += (_, _) => FillFieldsFromSelectedRow();
        Controls.Add(_grid);

        int left = 730;
        int top = 20;
        int labelWidth = 170;
        int inputWidth = 180;
        int rowHeight = 35;

        AddLabel("Тип подписки:", left, top, labelWidth);
        _typeComboBox = new ComboBox { Left = left + labelWidth, Top = top, Width = inputWidth, DropDownStyle = ComboBoxStyle.DropDownList };
        _typeComboBox.Items.AddRange(new object[] { "Video", "Music" });
        _typeComboBox.SelectedIndex = 0;
        _typeComboBox.SelectedIndexChanged += (_, _) => UpdateFieldsVisibility();
        Controls.Add(_typeComboBox);

        top += rowHeight;
        AddLabel("Конструктор:", left, top, labelWidth);
        _constructorComboBox = new ComboBox { Left = left + labelWidth, Top = top, Width = inputWidth, DropDownStyle = ComboBoxStyle.DropDownList };
        _constructorComboBox.Items.AddRange(new object[] { "1. По умолчанию", "2. Название + цена", "3. Полный" });
        _constructorComboBox.SelectedIndex = 2;
        _constructorComboBox.SelectedIndexChanged += (_, _) => UpdateFieldsVisibility();
        Controls.Add(_constructorComboBox);

        top += rowHeight;
        AddLabel("Название сервиса:", left, top, labelWidth);
        _serviceNameTextBox = new TextBox { Left = left + labelWidth, Top = top, Width = inputWidth, Text = "Netflix" };
        Controls.Add(_serviceNameTextBox);

        top += rowHeight;
        AddLabel("Базовая цена:", left, top, labelWidth);
        _basePriceNumeric = new NumericUpDown { Left = left + labelWidth, Top = top, Width = inputWidth, DecimalPlaces = 2, Minimum = 0, Maximum = 1000000, Value = 100 };
        Controls.Add(_basePriceNumeric);

        top += rowHeight;
        AddLabel("Качество видео:", left, top, labelWidth);
        _qualityComboBox = new ComboBox { Left = left + labelWidth, Top = top, Width = inputWidth, DropDownStyle = ComboBoxStyle.DropDownList };
        _qualityComboBox.Items.AddRange(new object[] { "HD", "FullHD", "4K" });
        _qualityComboBox.SelectedIndex = 0;
        Controls.Add(_qualityComboBox);

        top += rowHeight;
        AddLabel("Кол-во экранов:", left, top, labelWidth);
        _screensNumeric = new NumericUpDown { Left = left + labelWidth, Top = top, Width = inputWidth, Minimum = 1, Maximum = 100, Value = 1 };
        Controls.Add(_screensNumeric);

        top += rowHeight;
        _offlineCheckBox = new CheckBox { Left = left + labelWidth, Top = top, Width = inputWidth, Text = "Офлайн-режим" };
        Controls.Add(_offlineCheckBox);

        top += rowHeight;
        _familyCheckBox = new CheckBox { Left = left + labelWidth, Top = top, Width = inputWidth, Text = "Семейный доступ" };
        Controls.Add(_familyCheckBox);

        top += rowHeight + 8;
        Button addButton = new() { Left = left, Top = top, Width = 315, Text = "Добавить через выбранный конструктор" };
        addButton.Click += (_, _) => AddSubscription();
        Controls.Add(addButton);

        top += rowHeight;
        Button updateButton = new() { Left = left, Top = top, Width = 150, Text = "Изменить" };
        updateButton.Click += (_, _) => UpdateSubscription();
        Controls.Add(updateButton);

        Button deleteButton = new() { Left = left + 165, Top = top, Width = 150, Text = "Удалить" };
        deleteButton.Click += (_, _) => DeleteSubscription();
        Controls.Add(deleteButton);

        top += rowHeight;
        Button ownMethodButton = new() { Left = left, Top = top, Width = 315, Text = "Метод наследника" };
        ownMethodButton.Click += (_, _) => CallOwnMethod();
        Controls.Add(ownMethodButton);

        top = 430;
        AddLabel("Месяцев:", 15, top, 80);
        _monthsNumeric = new NumericUpDown { Left = 100, Top = top, Width = 80, Minimum = 1, Maximum = 120, Value = 1 };
        Controls.Add(_monthsNumeric);

        Button calculateButton = new() { Left = 200, Top = top, Width = 190, Text = "Рассчитать стоимость" };
        calculateButton.Click += (_, _) => CalculateSelected();
        Controls.Add(calculateButton);

        Button infoButton = new() { Left = 405, Top = top, Width = 170, Text = "Вывести информацию" };
        infoButton.Click += (_, _) => ShowSelectedInfo();
        Controls.Add(infoButton);

        _resultTextBox = new TextBox { Left = 15, Top = 475, Width = 1050, Height = 190, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
        Controls.Add(_resultTextBox);

        UpdateFieldsVisibility();
    }

    private void AddLabel(string text, int left, int top, int width)
    {
        Controls.Add(new Label { Text = text, Left = left, Top = top + 4, Width = width });
    }

    private void UpdateFieldsVisibility()
    {
        bool isVideo = _typeComboBox.SelectedItem?.ToString() == "Video";
        int constructorIndex = _constructorComboBox.SelectedIndex;

        bool showNameAndPrice = constructorIndex == 1 || constructorIndex == 2;
        bool showFullFields = constructorIndex == 2;

        _serviceNameTextBox.Visible = showNameAndPrice;
        _basePriceNumeric.Visible = showNameAndPrice;
        _qualityComboBox.Visible = isVideo && showFullFields;
        _screensNumeric.Visible = isVideo && showFullFields;
        _offlineCheckBox.Visible = !isVideo && showFullFields;
        _familyCheckBox.Visible = !isVideo && showFullFields;

        foreach (Control control in Controls)
        {
            if (control is Label label)
            {
                if (label.Text == "Название сервиса:" || label.Text == "Базовая цена:")
                    label.Visible = showNameAndPrice;
                if (label.Text == "Качество видео:" || label.Text == "Кол-во экранов:")
                    label.Visible = isVideo && showFullFields;
            }
        }
    }

    private void LoadData()
    {
        _subscriptions.Clear();
        _subscriptions.AddRange(_repository.GetAll());
        RefreshGrid();
    }

    private void RefreshGrid()
    {
        _grid.DataSource = _subscriptions.Select(s => new
        {
            s.Id,
            Type = s is VideoSubscription ? "Video" : "Music",
            s.ServiceName,
            s.BasePrice,
            Details = s is VideoSubscription v
                ? $"Quality={v.VideoQuality}; Screens={v.ScreensCount}"
                : s is MusicSubscription m ? $"Offline={m.OfflineMode}; Family={m.FamilyAccess}" : ""
        }).ToList();
    }

    private Subscription? GetSelectedSubscription()
    {
        if (_grid.CurrentRow == null) return null;
        int id = Convert.ToInt32(_grid.CurrentRow.Cells["Id"].Value);
        return _subscriptions.FirstOrDefault(s => s.Id == id);
    }

    private void FillFieldsFromSelectedRow()
    {
        Subscription? selected = GetSelectedSubscription();
        if (selected == null) return;

        _serviceNameTextBox.Text = selected.ServiceName;
        _basePriceNumeric.Value = selected.BasePrice;

        if (selected is VideoSubscription video)
        {
            _typeComboBox.SelectedItem = "Video";
            _qualityComboBox.SelectedItem = video.VideoQuality;
            _screensNumeric.Value = video.ScreensCount;
        }
        else if (selected is MusicSubscription music)
        {
            _typeComboBox.SelectedItem = "Music";
            _offlineCheckBox.Checked = music.OfflineMode;
            _familyCheckBox.Checked = music.FamilyAccess;
        }

        UpdateFieldsVisibility();
    }

    private Subscription CreateObjectBySelectedConstructor(int id = 0)
    {
        string type = _typeComboBox.SelectedItem?.ToString() ?? "Video";
        int constructorIndex = _constructorComboBox.SelectedIndex;
        string name = _serviceNameTextBox.Text;
        decimal price = _basePriceNumeric.Value;

        if (type == "Video")
        {
            if (constructorIndex == 0) return new VideoSubscription();
            if (constructorIndex == 1) return new VideoSubscription(name, price);

            string quality = _qualityComboBox.SelectedItem?.ToString() ?? "HD";
            int screens = (int)_screensNumeric.Value;
            if (id == 0) return new VideoSubscription(name, price, quality, screens);
            return new VideoSubscription(id, name, price, quality, screens);
        }

        if (constructorIndex == 0) return new MusicSubscription();
        if (constructorIndex == 1) return new MusicSubscription(name, price);

        bool offline = _offlineCheckBox.Checked;
        bool family = _familyCheckBox.Checked;
        if (id == 0) return new MusicSubscription(name, price, offline, family);
        return new MusicSubscription(id, name, price, offline, family);
    }

    private void AddSubscription()
    {
        try
        {
            Subscription subscription = CreateObjectBySelectedConstructor();
            _repository.Create(subscription);
            LoadData();

            _resultTextBox.Text =
                $"Объект создан через конструктор: {_constructorComboBox.SelectedItem}\r\n" +
                $"Объект сохранён в БД через _repository.Create(...).\r\n\r\n" +
                subscription.GetInfo();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void UpdateSubscription()
    {
        try
        {
            Subscription? selected = GetSelectedSubscription();
            if (selected == null)
            {
                MessageBox.Show("Выберите объект.");
                return;
            }

            Subscription updated = CreateObjectBySelectedConstructor(selected.Id);
            _repository.Update(updated);
            LoadData();
            _resultTextBox.Text = "Объект изменён в БД.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void DeleteSubscription()
    {
        try
        {
            Subscription? selected = GetSelectedSubscription();
            if (selected == null)
            {
                MessageBox.Show("Выберите объект.");
                return;
            }

            _repository.Delete(selected.Id);
            LoadData();
            _resultTextBox.Text = "Объект удалён из БД.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void CalculateSelected()
    {
        try
        {
            Subscription? selected = GetSelectedSubscription();
            if (selected == null)
            {
                MessageBox.Show("Выберите объект.");
                return;
            }

            int months = (int)_monthsNumeric.Value;
            decimal total = selected.CalculateTotalPrice(months);

            _resultTextBox.Text = $"Полиморфный вызов CalculateTotalPrice().\r\nСтоимость за {months} мес.: {total:F2}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void ShowSelectedInfo()
    {
        Subscription? selected = GetSelectedSubscription();
        if (selected == null)
        {
            MessageBox.Show("Выберите объект.");
            return;
        }

        _resultTextBox.Text = "Полиморфный вызов GetInfo().\r\n" + selected.GetInfo();
    }

    private void CallOwnMethod()
    {
        try
        {
            Subscription? selected = GetSelectedSubscription();
            if (selected == null)
            {
                MessageBox.Show("Выберите объект.");
                return;
            }

            if (selected is VideoSubscription video)
            {
                video.AddScreen();
                _repository.Update(video);
                LoadData();
                _resultTextBox.Text = "Вызван метод VideoSubscription.AddScreen(). Изменение сохранено в БД.";
            }
            else if (selected is MusicSubscription music)
            {
                music.ToggleFamilyAccess();
                _repository.Update(music);
                LoadData();
                _resultTextBox.Text = "Вызван метод MusicSubscription.ToggleFamilyAccess(). Изменение сохранено в БД.";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }
}
