using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using LlamaStudio.Core.Models;
using LlamaStudio.Infrastructure.Llama;

namespace LlamaStudio.Views.Controls;

/// <summary>
/// Per-GPU power limit control. Runs <c>nvidia-smi -i &lt;id&gt; -pl &lt;watts&gt;</c>
/// (via sudo when the driver requires root). Self-contained — no view model needed.
/// r136: ватты ТЕПЕРЬ НА КАРТУ (не одно поле на всех) и сохранение в профиль
/// МЕРЖИТСЯ (применил две карты — остальные записи профиля целы). Раньше
/// «Применить» перезаписывало весь словарь выбранными картами с одним значением
/// (жалоба: «ставлю на 2 карты 200 Вт — не запоминается»: следующая точечная
/// applia стирала предыдущие карты). Хук ProfileSaveConflict
/// (есть в VllmStudio) здесь остаётся null-безопасной заглушкой.
/// </summary>
public sealed class GpuPowerLimitControl : UserControl
{
	private readonly StackPanel _root = new StackPanel { Spacing = 8 };
	private readonly StackPanel _gpuRows = new StackPanel { Spacing = 4 };
	private readonly TextBlock _status = new TextBlock { FontSize = 11, TextWrapping = TextWrapping.Wrap };
	private readonly Button _applyButton = new Button { Content = "Применить" };
	private readonly Button _clearButton = new Button { Content = "Сбросить записи профиля", FontSize = 11 };
	private readonly IBrush _amber = new SolidColorBrush(Color.Parse("#F59E0B"));
	private readonly IBrush _text = new SolidColorBrush(Color.Parse("#E5E7EB"));
	private readonly IBrush _muted = new SolidColorBrush(Color.Parse("#9CA3AF"));
	private readonly IBrush _ok = new SolidColorBrush(Color.Parse("#10B981"));
	private readonly IBrush _err = new SolidColorBrush(Color.Parse("#EF4444"));

	private GpuPowerLimitItem[] _items = Array.Empty<GpuPowerLimitItem>();
	private bool _busy;

	// r136: доступ к строкам после перестройки UI.
	private sealed class RowRefs
	{
		public CheckBox Check = null!;
		public TextBox Watts = null!;
		public int Index;
	}
	private readonly List<RowRefs> _rows = new();

	// r107 (LlamaStudio r94 parity): per-profile power limits. The control is
	// self-contained, so the hosting page injects hooks: resolving the active
	// vLLM profile, saving it back after an apply and (r136) reporting whether
	// the last save was skipped by the external-change guard (r122).
	public Func<Task<ServerProfile?>>? GetActiveProfileAsync;
	public Func<ServerProfile, Task>? SaveProfileAsync;
	public Func<bool>? ProfileSaveConflict;
	private Dictionary<string, string>? _profileLimits;

	public GpuPowerLimitControl()
	{
		var header = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
		header.Children.Add(new TextBlock { Text = "Лимит мощности GPU", FontSize = 14, FontWeight = FontWeight.DemiBold, Foreground = _amber });

		var refreshButton = new Button { Content = "Обновить", FontSize = 11 };
		refreshButton.Click += async (_, _) => await RefreshAsync();
		header.Children.Add(refreshButton);

		_applyButton.Click += async (_, _) => await ApplyAsync();
		_clearButton.Click += async (_, _) => await ClearProfileLimitsAsync();

		var buttonRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
		buttonRow.Children.Add(_applyButton);
		buttonRow.Children.Add(_clearButton);
		buttonRow.Children.Add(new TextBlock
		{
			Text = "Галка + ватты на карту; непустые поля обновляются в профиле, остальные его записи сохраняются как есть.",
			VerticalAlignment = VerticalAlignment.Center,
			Foreground = _muted,
			FontSize = 11,
			TextWrapping = TextWrapping.Wrap
		});

		_root.Children.Add(header);
		_root.Children.Add(_gpuRows);
		_root.Children.Add(buttonRow);
		_root.Children.Add(_status);

		Content = new Border
		{
			Background = new SolidColorBrush(Color.Parse("#111827")),
			BorderBrush = new SolidColorBrush(Color.Parse("#374151")),
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(8),
			Padding = new Thickness(12),
			Child = _root
		};

		Loaded += async (_, _) => await RefreshAsync();
	}

	private async Task RefreshAsync()
	{
		try
		{
			// r107: remember what THIS profile last applied, to preselect below.
			if (GetActiveProfileAsync != null)
			{
				ServerProfile? activeProfile = await GetActiveProfileAsync();
				_profileLimits = activeProfile?.GpuPowerLimits;
			}
			_items = (await GpuPowerLimitManager.GetItemsAsync()).ToArray();
			Dispatcher.UIThread.Invoke(BuildRows);
		}
		catch (Exception ex)
		{
			_status.Text = "Ошибка чтения nvidia-smi: " + ex.Message;
			_status.Foreground = _err;
		}
	}

	private void BuildRows()
	{
		_gpuRows.Children.Clear();
		_rows.Clear();
		bool profileHasAnyLimits = _profileLimits is { Count: > 0 };
		foreach (GpuPowerLimitItem item in _items)
		{
			string idxKey = item.Index.ToString(CultureInfo.InvariantCulture);
			bool profileHasLimit = profileHasAnyLimits && _profileLimits!.ContainsKey(idxKey);
			var includeCheck = new CheckBox { IsChecked = profileHasAnyLimits ? profileHasLimit : true, VerticalAlignment = VerticalAlignment.Center, Tag = item.Index, Foreground = _text };
			var wattsBox = new TextBox
			{
				Width = 72,
				VerticalAlignment = VerticalAlignment.Center,
				FontSize = 12,
				Watermark = item.MaxWatts > 0 ? item.MaxWatts.ToString("F0", CultureInfo.InvariantCulture) + " Вт" : "Вт"
			};
			if (profileHasLimit && double.TryParse(_profileLimits![idxKey].Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out _))
			{
				wattsBox.Text = _profileLimits[idxKey];
			}
			var gpuRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
			gpuRow.Children.Add(includeCheck);
			gpuRow.Children.Add(new TextBlock { VerticalAlignment = VerticalAlignment.Center, Foreground = _text, Text = $"GPU {item.Index} · {item.Name}" });
			// The SET limit is the value the user cares about — make it stand out.
			gpuRow.Children.Add(new TextBlock { VerticalAlignment = VerticalAlignment.Center, Foreground = _amber, FontWeight = FontWeight.SemiBold, Text = $"лимит {item.LimitDisplay}" });
			gpuRow.Children.Add(new TextBlock { VerticalAlignment = VerticalAlignment.Center, Foreground = _muted, FontSize = 11, Text = $"сейчас {item.CurrentDisplay} · диапазон {item.RangeDisplay}" });
			gpuRow.Children.Add(wattsBox);
			_gpuRows.Children.Add(gpuRow);
			_rows.Add(new RowRefs { Check = includeCheck, Watts = wattsBox, Index = item.Index });
		}
		if (_items.Length == 0)
		{
			_gpuRows.Children.Add(new TextBlock { Text = "GPU не найдены", Foreground = _muted });
		}
	}

	private async Task ApplyAsync()
	{
		if (_busy)
		{
			return;
		}
		var targets = _rows.Where(r => r.Check.IsChecked == true && !string.IsNullOrWhiteSpace(r.Watts.Text)).ToList();
		if (targets.Count == 0)
		{
			_status.Text = "Отметь карты и впиши ватты (например 200)";
			_status.Foreground = _err;
			return;
		}
		// Сначала валидация всех введённых значений — applying наполовину не смешно.
		foreach (RowRefs r in targets)
		{
			string raw = r.Watts.Text!.Replace(',', '.').Trim();
			if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double w) || w <= 0.0)
			{
				_status.Text = "GPU " + r.Index + ": «" + r.Watts.Text + "» — не число ватт";
				_status.Foreground = _err;
				return;
			}
		}
		_busy = true;
		_applyButton.IsEnabled = false;
		_status.Text = "Применяю...";
		_status.Foreground = _muted;
		List<string> messages = new List<string>();
		Dictionary<int, double> appliedOk = new Dictionary<int, double>();
		bool anyFailed = false;
		try
		{
			foreach (RowRefs r in targets)
			{
				double watts = double.Parse(r.Watts.Text!.Replace(',', '.').Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);
				GpuPowerLimitItem? item = _items.FirstOrDefault(x => x.Index == r.Index);
				(bool ok, string message) = await GpuPowerLimitManager.SetPowerLimitAsync(r.Index, watts, item?.MinWatts, item?.MaxWatts);
				if (!ok)
				{
					anyFailed = true;
				}
				else
				{
					appliedOk[r.Index] = watts; // r136: в профиль — только реально применённое
				}
				messages.Add(message);
			}
			_status.Text = messages.Count > 0 ? string.Join("  |  ", messages) : "Нет выбранных GPU";
			_status.Foreground = anyFailed ? _err : _ok;
			// r107 (LlamaStudio r94 parity): remember the applied limits in the
			// active profile so a different profile can keep a different limit
			// for the same cards — and so they are re-applied automatically.
			// r136: МЕРЖИМ в существующий словарь профиля: карты, не участвовавшие
			// в этом «Применить», не теряют свои записи (было: полная перезапись →
			// «поставил 200 на две карты, потом подправил одну — остальные сбросились»).
			if (appliedOk.Count > 0 && GetActiveProfileAsync != null && SaveProfileAsync != null)
			{
				try
				{
					ServerProfile? activeProfile = await GetActiveProfileAsync();
					if (activeProfile != null)
					{
						Dictionary<string, string> merged = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
						if (activeProfile.GpuPowerLimits != null)
						{
							foreach (KeyValuePair<string, string> kv in activeProfile.GpuPowerLimits)
							{
								merged[kv.Key] = kv.Value;
							}
						}
						foreach (KeyValuePair<int, double> kv in appliedOk)
						{
							merged[kv.Key.ToString(CultureInfo.InvariantCulture)] = kv.Value.ToString("0.##", CultureInfo.InvariantCulture);
						}
						activeProfile.GpuPowerLimits = merged;
						await SaveProfileAsync(activeProfile);
						if (ProfileSaveConflict?.Invoke() == true)
						{
							_status.Text += "  ⚠ В профиль не записано: vllm-profiles.json менялся вне VllmStudio — перезапусти VS и повтори.";
							_status.Foreground = _err;
						}
					}
				}
				catch
				{
					// best effort — the driver state is already applied
				}
			}
			await RefreshAsync();
		}
		catch (Exception ex)
		{
			_status.Text = "Ошибка: " + ex.Message;
			_status.Foreground = _err;
		}
		finally
		{
			_busy = false;
			_applyButton.IsEnabled = true;
		}
	}

	// r136: убрать из профиля все запомненные лимиты (железо не трогаем).
	private async Task ClearProfileLimitsAsync()
	{
		try
		{
			if (GetActiveProfileAsync == null || SaveProfileAsync == null)
			{
				return;
			}
			ServerProfile? activeProfile = await GetActiveProfileAsync();
			if (activeProfile == null)
			{
				return;
			}
			activeProfile.GpuPowerLimits = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			await SaveProfileAsync(activeProfile);
			_status.Text = ProfileSaveConflict?.Invoke() == true
				? "⚠ Записи стёрты в памяти, но файл менялся вне VS — после перезапуска вернутся."
				: "Записи лимитов в профиле очищены (карты не тронуты).";
			_status.Foreground = ProfileSaveConflict?.Invoke() == true ? _err : _ok;
			await RefreshAsync();
		}
		catch (Exception ex)
		{
			_status.Text = "Ошибка: " + ex.Message;
			_status.Foreground = _err;
		}
	}
}
