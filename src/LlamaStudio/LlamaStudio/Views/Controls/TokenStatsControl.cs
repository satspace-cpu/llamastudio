using System;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using LlamaStudio.Infrastructure.Llama;

namespace LlamaStudio.Views.Controls;

/// <summary>
/// r116: суточная статистика токенов (перёдано/получено) + итог + таблица по
/// датам. Источник — TokenStatsStore (питается из /metrics каждую секунду).
/// Самообновляющийся, самодостаточный (как GpuPowerLimitControl).
/// </summary>
public sealed class TokenStatsControl : UserControl
{
    private readonly TextBlock _today = new() { FontSize = 13, FontWeight = FontWeight.SemiBold, Foreground = new SolidColorBrush(Color.Parse("#E5E7EB")) };
    private readonly TextBlock _total = new() { FontSize = 12, Foreground = new SolidColorBrush(Color.Parse("#9CA3AF")) };
    private readonly TextBlock _cost = new() { FontSize = 12, FontWeight = FontWeight.SemiBold, Foreground = new SolidColorBrush(Color.Parse("#34D399")) };
    private readonly TextBox _priceP = new() { Width = 90, FontSize = 11 };
    private readonly TextBox _priceG = new() { Width = 90, FontSize = 11 };
    private readonly TextBox _cur = new() { Width = 44, FontSize = 11 };
    private bool _priceFieldsTouched;
    private readonly StackPanel _rows = new() { Spacing = 2 };
    private readonly DispatcherTimer _timer;

    public TokenStatsControl()
    {
        var refreshButton = new Button { Content = "Обновить", FontSize = 11, Padding = new Avalonia.Thickness(10, 4) };
        refreshButton.Click += delegate { Refresh(); };

        var header = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 10,
            HorizontalAlignment = HorizontalAlignment.Left,
            Children = { new TextBlock { Text = "Статистика токенов", FontSize = 13, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, Foreground = new SolidColorBrush(Color.Parse("#F59E0B")) }, refreshButton }
        };

        Content = new Border
        {
            Background = new SolidColorBrush(Color.Parse("#111827")),
            BorderBrush = new SolidColorBrush(Color.Parse("#1F2937")),
            BorderThickness = new Avalonia.Thickness(1),
            CornerRadius = new Avalonia.CornerRadius(8),
            Padding = new Avalonia.Thickness(12, 10, 12, 10),
            Child = new StackPanel
            {
                Spacing = 6,
                Children = { header, _today, _total, _cost, PriceRow(), new Separator(), _rows }
            }
        };

        _priceP.GotFocus += delegate { _priceFieldsTouched = true; };
        _priceG.GotFocus += delegate { _priceFieldsTouched = true; };
        _cur.GotFocus += delegate { _priceFieldsTouched = true; };
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
        _timer.Tick += delegate { Refresh(); };
        Loaded += delegate { Refresh(); _timer.Start(); };
        Unloaded += delegate { _timer.Stop(); };
    }

    // r117: облачные цены за 1M токенов (prompt/генерация) + валюта — оценка экономии.
    private Control PriceRow()
    {
        var save = new Button { Content = "Сохранить цену", FontSize = 11, Padding = new Avalonia.Thickness(10, 4) };
        save.Click += async delegate
        {
            double.TryParse(_priceP.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double pp);
            double.TryParse(_priceG.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double pg);
            TokenStatsStore.Instance.SetPrice(pp, pg, _cur.Text);
            _priceFieldsTouched = false;
            Refresh();
        };
        return new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            Children =
            {
                new TextBlock { Text = "Цена облака за 1M:", FontSize = 11, Foreground = new SolidColorBrush(Color.Parse("#9CA3AF")), VerticalAlignment = VerticalAlignment.Center },
                new TextBlock { Text = "prompt", FontSize = 11, Foreground = new SolidColorBrush(Color.Parse("#9CA3AF")), VerticalAlignment = VerticalAlignment.Center },
                _priceP,
                new TextBlock { Text = "генер.", FontSize = 11, Foreground = new SolidColorBrush(Color.Parse("#9CA3AF")), VerticalAlignment = VerticalAlignment.Center },
                _priceG,
                _cur,
                save
            }
        };
    }

    private static string N(long v) => v.ToString("N0", new CultureInfo("ru-RU"));
    private static string M(double v) => v.ToString("N2", new CultureInfo("ru-RU"));

    private void Refresh()
    {
        try
        {
            var s = TokenStatsStore.Instance.Snapshot(14);
            var price = TokenStatsStore.Instance.GetPrice();
            var cost = TokenStatsStore.Instance.Costs();
            if (!_priceFieldsTouched)
            {
                if (!_priceP.IsFocused) _priceP.Text = price.PromptPerM > 0 ? price.PromptPerM.ToString("0.##", CultureInfo.InvariantCulture) : "";
                if (!_priceG.IsFocused) _priceG.Text = price.GenPerM > 0 ? price.GenPerM.ToString("0.##", CultureInfo.InvariantCulture) : "";
                if (!_cur.IsFocused) _cur.Text = price.Currency;
            }
            _cost.Text = cost.HasPrice
                ? "В облаке стоило бы: сегодня ≈ " + M(cost.Today) + " " + cost.Currency + " · всего ≈ " + M(cost.All) + " " + cost.Currency + " (локально — 0)"
                : "Введите цену облачной модели за 1M токенов — покажу, сколько вы сэкономили.";
            _today.Text = "Сегодня: передано " + N(s.TodayP) + " · получено " + N(s.TodayG) + " токенов";
            _total.Text = "Всего: передано " + N(s.AllP) + " · получено " + N(s.AllG);
            _rows.Children.Clear();
            foreach (TokenStatsStore.DayStat d in s.Recent)
            {
                _rows.Children.Add(new TextBlock
                {
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Color.Parse("#9CA3AF")),
                    Text = d.Date + "   передано " + N(d.Prompt) + "   получено " + N(d.Generated)
                });
            }
        }
        catch { }
    }
}
