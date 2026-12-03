using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace LlamaStudio.Infrastructure.Llama;

/// <summary>
/// r116: дневная статистика токенов («передано» = prompt_tokens, «получено» =
/// generation_tokens). Источник — накопительные счётчики /metrics, которые
/// ServerManager читает каждую секунду; сюда приходят ТЕ ЖЕ значения,
/// магазин сам считает дельты (перезапуск/смена сервера: счётчик упал ниже
/// последнего — считаем с нуля). Хранилище: ~/.config/LlamaStudio/token-stats.json (аналог VllmStudio r116-117)
/// </summary>
public sealed class TokenStatsStore
{
    public sealed class DayStat
    {
        public string Date = "";
        public long Prompt;
        public long Generated;
    }

    public static TokenStatsStore Instance { get; } = new();

    private readonly object _gate = new();
    private readonly Dictionary<string, long[]> _days = new(); // yyyy-MM-dd -> [prompt, generated]
    private long _lastPrompt = -1, _lastGenerated = -1;
    private bool _loaded;
    private bool _dirty;
    // r117: облачные цены за 1M токенов (для оценки экономии) + валюта.
    private double _pricePromptPerM, _priceGenPerM;
    private string _currency = "₽";

    private DateTime _lastSave = DateTime.MinValue;

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LlamaStudio", "token-stats.json");

    /// <summary>Скормить текущие НАКОПЛЕННЫЕ значения счётчиков сервера (NaN — пропуск).</summary>
    public void FeedCounters(double promptTotal, double generatedTotal)
    {
        if (double.IsNaN(promptTotal) || double.IsNaN(generatedTotal) ||
            promptTotal < 0 || generatedTotal < 0)
            return;
        long curP = (long)promptTotal, curG = (long)generatedTotal;
        lock (_gate)
        {
            LoadCore();
            long dP, dG;
            if (_lastPrompt < 0)
            {
                // первое наблюдение за сессией программы: базу берём из файла,
                // иначе после рестарта программы припишем весь lifetime-счётчик.
                dP = 0; dG = 0;
            }
            else
            {
                dP = curP >= _lastPrompt ? curP - _lastPrompt : curP;   // рестарт/смена сервера
                dG = curG >= _lastGenerated ? curG - _lastGenerated : curG;
            }
            _lastPrompt = curP; _lastGenerated = curG;
            if (dP == 0 && dG == 0)
                return;
            string today = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (!_days.TryGetValue(today, out long[]? row))
                _days[today] = row = new long[2];
            row[0] += dP; row[1] += dG;
            _dirty = true;
            // не чаще раза в 15 с + обязательно при смене дня
            if ((DateTime.UtcNow - _lastSave).TotalSeconds >= 15)
                SaveCore();
        }
    }

    public void Flush()
    {
        lock (_gate)
        {
            LoadCore();
            if (_dirty) SaveCore();
        }
    }

    /// <summary>today(prompt,generated), all-time(prompt,generated), последние N дней (убыв.).</summary>
    public (long TodayP, long TodayG, long AllP, long AllG, IReadOnlyList<DayStat> Recent) Snapshot(int recentDays = 14)
    {
        lock (_gate)
        {
            LoadCore();
            string today = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            long ap = 0, ag = 0, tp = 0, tg = 0;
            foreach (KeyValuePair<string, long[]> kv in _days)
            {
                ap += kv.Value[0]; ag += kv.Value[1];
                if (kv.Key == today) { tp = kv.Value[0]; tg = kv.Value[1]; }
            }
            IReadOnlyList<DayStat> recent = _days.Keys
                .OrderByDescending(k => k, StringComparer.Ordinal)
                .Take(Math.Max(1, recentDays))
                .Select(k => new DayStat { Date = k, Prompt = _days[k][0], Generated = _days[k][1] })
                .ToList();
            return (tp, tg, ap, ag, recent);
        }
    }

    public (double PromptPerM, double GenPerM, string Currency) GetPrice()
    {
        lock (_gate) { LoadCore(); return (_pricePromptPerM, _priceGenPerM, _currency); }
    }

    public void SetPrice(double promptPerM, double genPerM, string currency)
    {
        lock (_gate)
        {
            LoadCore();
            _pricePromptPerM = promptPerM < 0 ? 0 : promptPerM;
            _priceGenPerM = genPerM < 0 ? 0 : genPerM;
            if (!string.IsNullOrWhiteSpace(currency)) _currency = currency.Trim();
            _dirty = true;
            SaveCore();
        }
    }

    /// <summary>Оценка «сколько стоило бы в облаке»: сегодня и всего (по установленным ценам).</summary>
    public (double Today, double All, bool HasPrice, string Currency) Costs()
    {
        var s = Snapshot(3650);
        double today = (s.TodayP / 1_000_000.0) * _pricePromptPerM + (s.TodayG / 1_000_000.0) * _priceGenPerM;
        double all = (s.AllP / 1_000_000.0) * _pricePromptPerM + (s.AllG / 1_000_000.0) * _priceGenPerM;
        return (today, all, _pricePromptPerM > 0 || _priceGenPerM > 0, _currency);
    }

    public string ToCsv()
    {
        var (_, _, _, _, days) = Snapshot(3650);
        var sb = new StringBuilder("date,prompt_tokens,generated_tokens\n");
        foreach (DayStat d in days.OrderBy(x => x.Date, StringComparer.Ordinal))
            sb.Append(d.Date).Append(',').Append(d.Prompt).Append(',').Append(d.Generated).Append('\n');
        return sb.ToString();
    }

    private void LoadCore()
    {
        if (_loaded) return;
        _loaded = true;
        try
        {
            if (!File.Exists(FilePath)) return;
            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(FilePath));
            if (doc.RootElement.TryGetProperty("days", out JsonElement days))
            {
                foreach (JsonProperty p in days.EnumerateObject())
                {
                    long pp = p.Value.TryGetProperty("p", out JsonElement e1) ? e1.GetInt64() : 0;
                    long gg = p.Value.TryGetProperty("g", out JsonElement e2) ? e2.GetInt64() : 0;
                    _days[p.Name] = new[] { pp, gg };
                }
            }
            if (doc.RootElement.TryGetProperty("lastP", out JsonElement lp) && lp.TryGetInt64(out long lpv)) _lastPrompt = lpv;
            if (doc.RootElement.TryGetProperty("lastG", out JsonElement lg) && lg.TryGetInt64(out long lgv)) _lastGenerated = lgv;
            // r117: cloud prices.
            if (doc.RootElement.TryGetProperty("price", out JsonElement pr))
            {
                if (pr.TryGetProperty("p", out JsonElement ep) && ep.TryGetDouble(out double pp)) _pricePromptPerM = pp;
                if (pr.TryGetProperty("g", out JsonElement eg) && eg.TryGetDouble(out double gg)) _priceGenPerM = gg;
                if (pr.TryGetProperty("c", out JsonElement ec) && ec.ValueKind == JsonValueKind.String) _currency = ec.GetString() ?? "₽";
            }
        }
        catch { /* пустой/битый файл — начинаем заново */ }
    }

    private static string EscJson(string v) => (v ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");

    private void SaveCore()
    {
        try
        {
            var sb = new StringBuilder("{\"days\":{");
            bool first = true;
            foreach (KeyValuePair<string, long[]> kv in _days.OrderBy(k => k.Key, StringComparer.Ordinal))
            {
                if (!first) sb.Append(',');
                first = false;
                sb.Append('"').Append(kv.Key).Append("\":{\"p\":").Append(kv.Value[0])
                  .Append(",\"g\":").Append(kv.Value[1]).Append('}');
            }
            sb.Append("},\"lastP\":").Append(_lastPrompt).Append(",\"lastG\":").Append(_lastGenerated);
            sb.Append(",\"price\":{\"p\":").Append(_pricePromptPerM.ToString("R", CultureInfo.InvariantCulture))
              .Append(",\"g\":").Append(_priceGenPerM.ToString("R", CultureInfo.InvariantCulture))
              .Append(",\"c\":\"").Append(EscJson(_currency)).Append("\"}");
            sb.Append('}');
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, sb.ToString());
            _dirty = false;
            _lastSave = DateTime.UtcNow;
        }
        catch { }
    }
}
