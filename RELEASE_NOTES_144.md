# LlamaStudio v1.4.4 — релиз-ноты (RU/EN)

Дата: 2026-12-03 · Сборки: Windows (single-file `LlamaStudio.exe`), Linux
(self-contained `LlamaStudio-1.4.4-linux-x64.tar.gz`).

---

## RU — что нового в v1.4.4

**Поддержка актуального llama.cpp (b12939, 1.1.0) — 97,8 % аргументов**

Мы догнали upstream: сборка, на которую опирается приложение, обновлена с b11690
(16 октября) до b12939 (3 декабря) — это 1249 сборок llama.cpp и переход с ветки
0.7 на 1.1.0.

**Больше параметров — с описаниями**

- Справочник аргументов вырос с **218 до 348** записей: у каждого параметра —
  русское и английское описание, категория, значение по умолчанию и допустимые
  значения. Больше не нужно гуглить, что делает флаг.
- Покрытие аргументов llama-server: **62 % → 97,8 %** (272 из 278). Остались только
  служебные флаги CLI (`-h`, `--version`, `--usage`, `--completion-bash`) — они не
  нужны в интерфейсе.
- Новые группы параметров в «Выборе аргументов»:
  - **Рассуждения**: `--reasoning-format`, `--reasoning-effort`,
    `--reasoning-budget-message`, `--reasoning-preserve`, `--skip-chat-parsing`.
  - **Инструменты и агент**: `--tools`, `--tools-runtime`,
    `--mcp-servers-config`, `--mcp-servers-json`, `--agent`, `--ui-agent`,
    `--allow-unauthenticated-tools`.
  - **Веб-интерфейс сервера**: `--ui-config`, `--ui-config-file`,
    `--ui-mcp-proxy`, `--rerank`/`--reranking`.
  - **Сеть и безопасность**: `--ssl-key-file`, `--ssl-cert-file`,
    `--cors-origins/methods/headers/credentials`, `--reuse-port`,
    `--media-allow-private-urls`, `--connect`/`--connect-code`.
  - **Память и загрузка**: `--load-mode`, `--lazy-mode`, `--kv-unified`,
    `--kv-unified-per-slot`, `--moe-cache-mib`, `--moe-cache-cpu-share`,
    `--n-cpu-ffn`, `--cpu-moe`, `--sleep-idle-seconds`, `--warmup`/`--no-warmup`.
  - **CPU/приоритеты**: `--prio`, `--prio-batch`, `--poll-batch`,
    `--cpu-mask-batch`, `--cpu-range-batch`, `--cpu-strict-batch`.
  - **Спекулятивное декодирование**: `--spec-default`, `--spec-draft-sampling`,
    `--spec-draft-n-ubatch`, `--spec-ngram-size-n/-m`, `--spec-ngram-min-hits`,
    `--spec-synth-len`, `--spec-synth-rates`, `--cache-type-k-draft`,
    `--cache-type-v-draft`, draft-алиасы (`--draft-max`, `--draft-min`, …).
  - **Мультимодальность и медиа**: `--mmproj-device`, `--mtmd-batch-max-tokens`,
    `--video-fps`, `--video-timestamp-interval`, `--video-ffmpeg-dir`.
  - **Прочее**: `--tts-lang`, `--tts-voice`, `--slot-save-path`, `--models-dir`,
    `--models-memory-margin`, `--tags`, `--ple`, `--shard`, `--embd-normalize`,
    `--embd-gemma-default`, `--fim-qwen-1`, `--vision-gemma-4b-default`,
    `--vision-gemma-12b-default`.

**Исправлено: сервер не запускался на новых сборках llama.cpp**

- llama.cpp убрал флаги `--no-mmap`, `--mlock`, `--mmap`. Приложение продолжало их
  отправлять, и на актуальных сборках сервер падал с «invalid argument». Теперь
  режим загрузки всегда передаётся единственным современным способом —
  `--load-mode auto|none|mmap|mlock|mmap+mlock`.
- `--batch` → `-b`/`--batch-size` (старое имя удалено из llama.cpp).
- Переименования приведены в соответствие: `--embedding-gemma-default` →
  `--embd-gemma-default`, `--embedding-normalize` → `--embd-normalize`,
  `--fim-qwen-1-default` → `--fim-qwen-1`.

**Надёжность**

- 4 новых автотеста (всего 63): проверяют наличие новых параметров, что у каждого
  есть RU+EN описание, корректность переименований и что профиль больше не
  отправляет удалённые флаги.

---

## EN — what's new in v1.4.4

**Up to date with llama.cpp (b12939, 1.1.0) — 97.8 % of arguments covered**

The bundled reference build moved from b11690 (Oct 16) to b12939 (Dec 3) — 1249
llama.cpp builds, crossing from the 0.7 branch to 1.1.0.

**More parameters, all documented**

- The argument reference grew from **218 to 348** entries, each with an English and
  Russian description, category, default value and allowed values.
- Coverage of llama-server arguments: **62 % → 97.8 %** (272 of 278). Only CLI
  service flags remain (`-h`, `--version`, `--usage`, `--completion-bash`).
- New parameter groups: reasoning (`--reasoning-format/effort/budget-message/
  preserve`, `--skip-chat-parsing`), tools & agent (`--tools`, `--tools-runtime`,
  `--mcp-servers-config/‑json`, `--agent`, `--ui-agent`,
  `--allow-unauthenticated-tools`), server web UI (`--ui-config*`,
  `--ui-mcp-proxy`, `--rerank`), network & security (`--ssl-key-file`,
  `--ssl-cert-file`, full CORS set, `--reuse-port`, `--connect`), memory & load
  (`--load-mode`, `--lazy-mode`, `--kv-unified*`, `--moe-cache-*`, `--n-cpu-ffn`,
  `--sleep-idle-seconds`, `--warmup`), CPU/priority (`--prio*`, `--poll-batch`,
  `--cpu-mask-batch`), speculative decoding (`--spec-default`,
  `--spec-draft-sampling`, `--spec-ngram-*`, `--spec-synth-*`,
  `--cache-type-*-draft`, `--draft-*` aliases), multimodal/media
  (`--mmproj-device`, `--mtmd-batch-max-tokens`, `--video-*`), plus `--tts-*`,
  `--slot-save-path`, `--models-dir`, `--tags`, `--ple`, `--shard`,
  `--embd-normalize`, `--embd-gemma-default`, `--fim-qwen-1`.

**Fixed: the server refused to start on current llama.cpp builds**

- llama.cpp removed `--no-mmap`, `--mlock` and `--mmap`; the app kept sending them
  and modern builds exited with "invalid argument". The load mode is now always
  passed through the single supported form: `--load-mode auto|none|mmap|mlock|
  mmap+mlock`.
- `--batch` → `-b`/`--batch-size`.
- Renames aligned: `--embd-gemma-default`, `--embd-normalize`, `--fim-qwen-1`.

**Reliability:** 4 new unit tests (63 total) covering the new arguments, RU+EN
descriptions, renames, and that profiles no longer emit removed flags.

---

## Технические детали (для CHANGELOG/latest.json)

- Реестр: `LlamaArgumentRegistry` 218 → 348 записей (+130), у всех RU+EN.
- `ServerProfile`: обе ветви сборки команды (`BuildFullArgsString`,
  `BuildLegacyFullArgsString`) переведены с `--no-mmap` на `--load-mode`;
  `--batch` → `-b`.
- Тесты: `ArgRegistryB12939Tests` (4 теста), итого 63/63.
- Проверено на живом сервере: llama.cpp b12939 (CUDA 12.8) на 2×CMP 170HX,
  Qwen3.8-27B BF16 — префил 4 145 tok/s, decode 32,4 tok/s; все новые флаги
  принимаются (`--load-mode`, `--tags`, `--reasoning-format`, `--jinja`,
  `--spec-type draft-mtp`).


---

# Приложение: полный перечень аргументов llama.cpp b12939


Референс: **llama.cpp b12939 (1.1.0)**. Аргументов у сервера: **278**.

Справочник LlamaStudio: **348** записей с описаниями (было 218 в v1.4.2).

Из аргументов сервера поддержано: **272** (97.8%), из них **117** — новые в этой версии.


Статусы: **НОВОЕ** — добавлено в v1.4.4; **есть с ранее** — поддерживалось; **не в справочнике** — служебные флаги CLI (`-h`, `--version`, `--usage`, `--completion-bash`).


## Общие, загрузка модели, CPU и память — 87 аргументов (новых: 27)

| Флаги | Назначение | По умолчанию | Статус |
|---|---|---|---|
| `-cl / --cache-list` | Показать модели в локальном кэше и выйти | `false` | НОВОЕ |
| `-t / --threads` | Количество потоков CPU для генерации | `-1` | есть с ранее |
| `-tb / --threads-batch` | Количество потоков для обработки пакета и промпта | `same as --threads` | есть с ранее |
| `-C / --cpu-mask` | Маска привязки CPU (hex) | — | есть с ранее |
| `-Cr / --cpu-range / -hi` | Диапазон CPU для привязки | — | есть с ранее |
| `--cpu-strict` | Строгое размещение CPU | `0` | есть с ранее |
| `--prio` | Приоритет процесса/потока: low(-1), normal(0), medium(1), high(2), realtime(3) | `0` | есть с ранее |
| `--poll` | Уровень опроса для ожидания работы (0 = без опроса) | `50` | есть с ранее |
| `-Cb / --cpu-mask-batch` | Маска привязки CPU для обработки пакета (hex) | `same as --cpu-mask` | НОВОЕ |
| `--cpu-strict-batch` | Строгое размещение на CPU для пакетной обработки (0/1) | `same as --cpu-strict` | НОВОЕ |
| `--prio-batch` | Приоритет потоков обработки пакета (0-3) | `0` | НОВОЕ |
| `--poll-batch` | Использовать polling при ожидании работы пакета (0/1) | `same as --poll` | НОВОЕ |
| `-c / --ctx-size` | Размер контекста промпта (0 = из модели) | `0` | есть с ранее |
| `-n / --predict / --n-predict` | Токенов для предсказания (-1 = бесконечно) | `-1` | есть с ранее |
| `-b / --batch-size` | Логический максимальный размер пакета | `2048` | есть с ранее |
| `-ub / --ubatch-size` | Физический максимальный размер пакета | `512` | есть с ранее |
| `--keep` | Токенов для сохранения из начального промпта (0, -1 = все) | `0` | есть с ранее |
| `--swa-full / -size` | Кэш SWA полного размера | `false` | есть с ранее |
| `-fa / --flash-attn` | Flash Attention ('on', 'off' или 'auto') | `auto` | есть с ранее |
| `--perf / --no-perf` | Внутренние замеры производительности libllama | `false` | есть с ранее |
| `-e / --escape / --no-escape` | Обработка escape-последовательностей (\n, \r, \t и т.д.) | `true` | есть с ранее |
| `--rope-scaling` | Метод масштабирования частоты RoPE | — | есть с ранее |
| `--rope-scale` | Множитель RoPE-масштабирования: растягивает контекст в N раз | — | НОВОЕ |
| `--rope-freq-base / -awar` | Базовая частота RoPE (NTK-масштабирование) | `from model` | есть с ранее |
| `--rope-freq-scale` | Коэффициент масштабирования частоты RoPE | — | есть с ранее |
| `--yarn-orig-ctx` | YaRN: исходный размер контекста (0 = контекст обучения) | `0` | есть с ранее |
| `--yarn-ext-factor` | YaRN: коэффициент смешивания экстраполяции (0.0 = полная интерполяция) | `-1.00` | есть с ранее |
| `--yarn-attn-factor` | YaRN: масштаб величины внимания sqrt(t) | `-1.00` | есть с ранее |
| `--yarn-beta-slow` | YaRN: размерность верхней коррекции или alpha | `-1.00` | есть с ранее |
| `--yarn-beta-fast` | YaRN: размерность нижней коррекции или beta | `-1.00` | есть с ранее |
| `-kvo / --kv-offload / -nkvo / --no-kv-offload` | Держать KV-кэш в памяти GPU (при отключении выгружается в RAM) | `true` | НОВОЕ |
| `--repack / -nr / --no-repack` | Перепаковка весов | `enabled` | есть с ранее |
| `--no-host` | Обойти host-буфер для дополнительных буферов | — | есть с ранее |
| `-ctk / --cache-type-k` | Тип кэша KV для K | `f16` | есть с ранее |
| `-ctv / --cache-type-v` | Тип кэша KV для V | `f16` | есть с ранее |
| `--rpc / -separated` | Список RPC-серверов (host:port, через запятую) | — | есть с ранее |
| `-lm / --load-mode` | Режим загрузки модели: auto, none, mmap, mlock, mmap+mlock | `auto` | НОВОЕ |
| `-lzm / --lazy-mode / -demand` | Ленивое чтение части тензоров (например per-layer embeddings): auto, on, off | `auto` | НОВОЕ |
| `--numa` | NUMA-оптимизации (distribute, isolate, numactl) | — | есть с ранее |
| `-dev / --device / -separated` | Устройства для офлоада через запятую (none = не офлоадить) | — | есть с ранее |
| `--list-devices` | Список доступных устройств и выход | — | есть с ранее |
| `-ot / --override-tensor` | Переопределение типа буфера тензоров (шаблон=тип_буфера,...) | — | есть с ранее |
| `-cmoe / --cpu-moe` | Хранить все веса MoE в CPU | — | есть с ранее |
| `-ncmoe / --n-cpu-moe` | Хранить веса MoE первых N слоёв в CPU | — | есть с ранее |
| `--moe-cache-mib` | Размер кэша весов MoE на CPU, МиБ | `0` | НОВОЕ |
| `--moe-cache-cpu-share` | Доля кэша MoE, разрешённая в RAM CPU (0..1) | `0` | НОВОЕ |
| `-ncffn / --n-cpu-ffn` | Держать веса FFN у N слоёв на CPU | `0` | НОВОЕ |
| `-ngl / --gpu-layers / --n-gpu-layers` | Слои в VRAM ('auto', 'all' или число) | `auto` | есть с ранее |
| `-sm / --split-mode` | Разделение модели между GPU | `layer` | есть с ранее |
| `-ts / --tensor-split` | Доля модели на каждый GPU, через запятую | — | есть с ранее |
| `-mg / --main-gpu` | Основной GPU для модели и результатов | `0` | есть с ранее |
| `-fit / --fit` | Корректировать аргументы для помещения в память | `on` | есть с ранее |
| `-fitt / --fit-target` | Запас памяти на устройство для --fit, МиБ через запятую | `1024` | есть с ранее |
| `-fitc / --fit-ctx` | Мин. размер контекста для --fit | `4096` | есть с ранее |
| `--check-tensors` | Проверить данные тензоров модели на некорректные значения | `false` | есть с ранее |
| `--override-kv` | Переопределение метаданных модели (KEY=TYPE:VALUE,...) | — | есть с ранее |
| `--op-offload / --no-op-offload` | Офлоад тензорных операций хоста на устройство | `true` | есть с ранее |
| `--lora` | Путь к адаптеру LoRA (через запятую для нескольких) | — | есть с ранее |
| `--lora-scaled` | Адаптер LoRA с масштабированием (FNAME:SCALE,...) | — | есть с ранее |
| `--control-vector` | Путь к вектору управления (через запятую) | — | есть с ранее |
| `--control-vector-scaled` | Применить control-вектор с масштабом, FNAME:SCALE (несколько — через запятую) | — | НОВОЕ |
| `--control-vector-layer-range` | Диапазон слоёв для вектора(ов) управления | — | есть с ранее |
| `-m / --model` | Путь к файлу модели для загрузки (то же, что --model) | — | НОВОЕ |
| `--ple / --shard` | Включить обработку Per-Layer Embeddings (модели с PLE-таблицами) | `false` | НОВОЕ |
| `--log-disable` | Отключить логирование | — | есть с ранее |
| `--log-file` | Записывать лог в файл | — | есть с ранее |
| `--log-colors` | Цветной лог ('on', 'off' или 'auto') | `auto` | есть с ранее |
| `-v / --verbose / --log-verbose` | Подробное логирование (все сообщения) | — | есть с ранее |
| `--offline` | Автономный режим: кэш, без сети | — | есть с ранее |
| `-lv / --verbosity / --log-verbosity` | Порог детализации (0=общий, 1=ошибка, 2=предупр., 3=инфо, 4=trace, 5=debug) | `3` | есть с ранее |
| `--log-prefix / --no-log-prefix` | Префикс в сообщениях лога | — | есть с ранее |
| `--log-timestamps / --no-log-timestamps` | Метки времени в сообщениях лога | — | есть с ранее |
| `--cpu-strict` | Строгое размещение CPU | `0` | есть с ранее |
| `-lcs / --lookup-cache-static` | Путь к статическому кэшу подстановок (lookup decoding) | — | НОВОЕ |
| `-lcd / --lookup-cache-dynamic` | Путь к динамическому кэшу подстановок (lookup decoding) | — | НОВОЕ |
| `--kv-unified-per-slot` | Единый буфер KV на слот (изоляция слотов) | `false` | НОВОЕ |
| `-cms / --checkpoint-min-step` | Минимальный интервал между контрольными точками контекста, токенов | — | НОВОЕ |
| `-cram / --cache-ram` | Макс. размер кэша KV в МиБ (-1 = без ограничений, 0 = выкл) | `8192` | есть с ранее |
| `-kvu / --kv-unified / -no-kvu / --no-kv-unified` | Единый буфер KV-кэша для всех последовательностей | `auto` | НОВОЕ |
| `-sp / --special` | Разрешить спец-токены в выводе (по умолчанию выключено) | `false` | НОВОЕ |
| `--warmup / --no-warmup` | Прогрев после загрузки модели (по умолчанию включён) | `true` | НОВОЕ |
| `--spm-infill` | Использовать схему Suffix/Prefix/Middle для infill вместо FIM-маркеров | `false` | НОВОЕ |
| `--cache-reuse` | Мин. размер блока для повторного использования кэша через KV shifting | `0` | есть с ранее |
| `-sps / --slot-prompt-similarity` | Насколько похожи промпты, чтобы переиспользовать слот кэша (0..1) | — | НОВОЕ |
| `--sleep-idle-seconds` | Секунд простоя до выгрузки модели сервером (0 = никогда) | `-1` | НОВОЕ |
| `--vision-gemma-4b-default` | Взять vision-модель Gemma 3 4B QAT по умолчанию (может скачать веса) | `false` | НОВОЕ |
| `--vision-gemma-12b-default` | Взять vision-модель Gemma 3 12B QAT по умолчанию (может скачать веса) | `false` | НОВОЕ |

## Семплирование — 35 аргументов (новых: 1)

| Флаги | Назначение | По умолчанию | Статус |
|---|---|---|---|
| `--samplers` | Сэмплеры для генерации по порядку, разделённые ';' | `penalties;dry;top_n_sigma;top_k;typ_p;top_p;min_p;xtc;temperature` | есть с ранее |
| `-s / --seed` | Начальное значение ГПСЧ (-1 = случайное) | `-1` | есть с ранее |
| `--sampler-seq / --sampling-seq` | Упрощённая последовательность сэмплеров | `edskypmxt` | есть с ранее |
| `--ignore-eos` | Игнорировать токен конца потока и продолжить генерацию | — | есть с ранее |
| `--logit-bias / -inf` | Смещение логитов по токену, например TOKEN_ID(+/-)BIAS | — | НОВОЕ |
| `--temp / --temperature` | Температура | `0.80` | есть с ранее |
| `--top-k` | Сэмплирование top-k (0 = отключено) | `40` | есть с ранее |
| `--top-p` | Сэмплирование top-p (1.0 = отключено) | `0.95` | есть с ранее |
| `--min-p` | Сэмплирование min-p (0.0 = отключено) | `0.05` | есть с ранее |
| `--top-nsigma / --top-n-sigma / -n-sigma` | Сэмплирование top-n-sigma (-1.0 = отключено) | `-1.00` | есть с ранее |
| `--xtc-probability` | Вероятность XTC (0.0 = отключено) | `0.00` | есть с ранее |
| `--xtc-threshold` | Порог XTC (1.0 = отключено) | `0.10` | есть с ранее |
| `--typical / --typical-p` | Локально типичное сэмплирование, параметр p (1.0 = отключено) | `1.00` | есть с ранее |
| `--repeat-last-n` | Последние n токенов для штрафования (0 = выкл, -1 = ctx_size) | `64` | есть с ранее |
| `--repeat-penalty` | Штраф за повторение последовательности (1.0 = отключено) | `1.00` | есть с ранее |
| `--presence-penalty` | Штраф за присутствие (0.0 = отключено) | `0.00` | есть с ранее |
| `--frequency-penalty` | Штраф за частоту (0.0 = отключено) | `0.00` | есть с ранее |
| `--dry-multiplier` | Множитель DRY-сэмплирования (0.0 = отключено) | `0.00` | есть с ранее |
| `--dry-base` | Базовое значение DRY-сэмплирования | `1.75` | есть с ранее |
| `--dry-allowed-length` | Допустимая длина для DRY-сэмплирования | `2` | есть с ранее |
| `--dry-penalty-last-n` | DRY-штраф за последние n токенов (0 = выкл, -1 = размер контекста) | `-1` | есть с ранее |
| `--dry-sequence-breaker` | Разделитель последовательностей для DRY-сэмплирования | — | есть с ранее |
| `--adaptive-target` | Adaptive-p: выбор токенов около этой вероятности (отриц. = отключено) | `-1.00` | есть с ранее |
| `--adaptive-decay` | Adaptive-p: скорость затухания адаптации цели (0.0-0.99) | `0.90` | есть с ранее |
| `--dynatemp-range` | Диапазон динамической температуры (0.0 = отключено) | `0.00` | есть с ранее |
| `--dynatemp-exp` | Показатель динамической температуры | `1.00` | есть с ранее |
| `--mirostat` | Сэмплирование Mirostat (0=выкл, 1=Mirostat, 2=Mirostat 2.0) | `0` | есть с ранее |
| `--mirostat-lr` | Скорость обучения Mirostat, параметр eta | `0.10` | есть с ранее |
| `--mirostat-ent` | Целевая энтропия Mirostat, параметр tau | `5.00` | есть с ранее |
| `-l / --logit-bias` | Изменить вероятность появления токена | — | есть с ранее |
| `--grammar / -like` | BNF-подобная грамматика для ограничения генерации | — | есть с ранее |
| `--grammar-file` | Файл для чтения грамматики | — | есть с ранее |
| `-j / --json-schema` | JSON-схема для ограничения генерации | — | есть с ранее |
| `-jf / --json-schema-file` | Файл с JSON-схемой для ограничения генерации | — | есть с ранее |
| `-bs / --backend-sampling` | Серверное сэмплирование (экспериментальное) | `disabled` | есть с ранее |

## Спекулятивное декодирование — 53 аргументов (новых: 33)

| Флаги | Назначение | По умолчанию | Статус |
|---|---|---|---|
| `-Crb / --cpu-range-batch / -hi` | Диапазоны CPU для привязки пакета черновика | `same as --cpu-range-batch` | есть с ранее |
| `--spec-draft-type-k / -ctkd / --cache-type-k-draft` | Тип кэша KV для K черновой модели | `f16` | есть с ранее |
| `--spec-draft-type-v / -ctvd / --cache-type-v-draft` | Тип кэша KV для V черновой модели | `f16` | есть с ранее |
| `--spec-draft-hf / -hfd / -hfrd / --hf-repo-draft` | Репозиторий Hugging Face для черновой модели | `unused` | есть с ранее |
| `--spec-draft-threads / -td / --threads-draft` | Потоки для черновой модели | `same as --threads` | есть с ранее |
| `--spec-draft-threads-batch / -tbd / --threads-batch-draft` | Потоки для пакета черновой модели | `same as --threads-draft` | есть с ранее |
| `--spec-draft-cpu-mask / -Cd / --cpu-mask-draft` | Маска привязки CPU для черновой модели | `same as --cpu-mask` | есть с ранее |
| `--spec-draft-cpu-range / -Crd / --cpu-range-draft / -hi` | Диапазон CPU для драфт-модели, lo-hi (в пару к cpu-mask-draft) | — | НОВОЕ |
| `--spec-draft-cpu-strict / --cpu-strict-draft` | Строгое размещение CPU для черновой модели | `same as --cpu-strict` | есть с ранее |
| `--spec-draft-prio / --prio-draft` | Приоритет процесса/потока для черновой модели | `0` | есть с ранее |
| `--spec-draft-poll / --poll-draft` | Опрос для работы черновой модели | `same as --poll` | есть с ранее |
| `--spec-draft-cpu-mask-batch / -Cbd / --cpu-mask-batch-draft` | Маска привязки CPU (hex) для пакетной обработки драфт-модели | — | НОВОЕ |
| `--spec-draft-cpu-strict-batch / --cpu-strict-batch-draft` | Строгое размещение CPU для пакета черновика | `same as --cpu-strict-batch` | есть с ранее |
| `--spec-draft-prio-batch / --prio-batch-draft` | Приоритет процесса/потока для пакета черновика | `0` | есть с ранее |
| `--spec-draft-poll-batch / --poll-batch-draft` | Опрос для работы пакета черновика | `same as --poll-batch` | есть с ранее |
| `--spec-draft-override-tensor / -otd / --override-tensor-draft` | Переопределить размещение тензоров драфт-модели, pattern=buffer,... | — | НОВОЕ |
| `--spec-draft-cpu-moe / -cmoed / --cpu-moe-draft` | Держать все веса MoE-экспертов драфт-модели на CPU | `false` | НОВОЕ |
| `--spec-draft-n-cpu-moe / --spec-draft-ncmoe / -ncmoed / --n-cpu-moe-draft` | Держать MoE-экспертов N слоёв драфт-модели на CPU | `0` | НОВОЕ |
| `--spec-draft-n-max` | Макс. количество токенов черновика | `16` | есть с ранее |
| `--spec-draft-n-min` | Мин. количество токенов черновика | `1` | есть с ранее |
| `--spec-draft-n-ubatch` | Размер микро-батча при верификации драфта | — | НОВОЕ |
| `--spec-synth-len` | Синтетическая верификация: сколько токенов синтезировать | — | НОВОЕ |
| `--spec-synth-rates / -separated / -posit` | Синтетическая верификация: частоты принятия по позициям | — | НОВОЕ |
| `--spec-draft-p-split / --draft-p-split` | Точка разделения черновой модели | `0.50` | есть с ранее |
| `--spec-draft-p-min / --draft-p-min` | Мин. вероятность черновой модели | `0.00` | есть с ранее |
| `--spec-draft-backend-sampling / --no-spec-draft-backend-sampling` | Разрешить драфт-бэкенду самостоятельно семплировать токены | `false` | НОВОЕ |
| `--spec-draft-sampling` | Семплировать драфт-токены вместо жадной верификации | `false` | НОВОЕ |
| `--spec-draft-device / -devd / --device-draft` | Устройства для драфт-модели через запятую (например CUDA0,CPU) | — | НОВОЕ |
| `--spec-draft-ngl / -ngld / --gpu-layers-draft / --n-gpu-layers-draft` | Слои GPU для черновой модели | `same as --gpu-layers` | есть с ранее |
| `--spec-draft-model / -md / --model-draft` | Путь к драфт-модели для спекулятивного декодирования (алиас --spec-model) | — | НОВОЕ |
| `--spec-type / -simple / -eagle3 / -mtp / -dflash` | Тип спекулятивного декодирования | `0` | есть с ранее |
| `--spec-ngram-mod-n-min` | Минимум ngram-токенов для спекуляции ngram-mod | — | НОВОЕ |
| `--spec-ngram-mod-n-max` | Максимум ngram-токенов для спекуляции ngram-mod | — | НОВОЕ |
| `--spec-ngram-mod-n-match / -mod` | Длина поиска ngram-mod, токенов | `24` | НОВОЕ |
| `--spec-ngram-simple-size-n / -simple` | ngram-simple: размер окна поиска N | — | НОВОЕ |
| `--spec-ngram-simple-size-m / -simple` | ngram-simple: размер драфта M | — | НОВОЕ |
| `--spec-ngram-simple-min-hits / -simple` | ngram-simple: минимум совпадений до предложения драфта | `1` | НОВОЕ |
| `--spec-ngram-map-k-size-n / -map-k` | ngram-map-k: размер окна поиска N | — | НОВОЕ |
| `--spec-ngram-map-k-size-m / -map-k` | ngram-map-k: размер драфта M | — | НОВОЕ |
| `--spec-ngram-map-k-min-hits / -map-k` | ngram-map-k: минимум совпадений до предложения драфта | `1` | НОВОЕ |
| `--spec-ngram-map-k4v-size-n / -map-k4v` | ngram-map-k4v: размер окна поиска N | — | НОВОЕ |
| `--spec-ngram-map-k4v-size-m / -map-k4v` | ngram-map-k4v: размер драфта M | — | НОВОЕ |
| `--spec-ngram-map-k4v-min-hits / -map-k4v` | ngram-map-k4v: минимум совпадений до предложения драфта | `1` | НОВОЕ |
| `--draft / --draft-n / --draft-max` | Максимум драфт-токенов (алиас --spec-draft-n-max) | — | НОВОЕ |
| `--spec-ngram-mod-n-max` | Максимум ngram-токенов для спекуляции ngram-mod | — | НОВОЕ |
| `--draft-min / --draft-n-min` | Минимум драфт-токенов | — | НОВОЕ |
| `--spec-ngram-mod-n-min` | Минимум ngram-токенов для спекуляции ngram-mod | — | НОВОЕ |
| `--spec-ngram-size-n` | N-gram поиск: размер n-граммы (n) | — | НОВОЕ |
| `--spec-ngram- / --spec-ngram-mod-n-match` | Длина поиска ngram-mod, токенов | `24` | НОВОЕ |
| `--spec-ngram-size-m` | N-gram поиск: размер сопоставляемой истории (m) | — | НОВОЕ |
| `--spec-ngram-min-hits` | N-gram поиск: минимум совпадений до предложения токенов | — | НОВОЕ |
| `-cb / --cont-batching / -nocb / --no-cont-batching` | Маска привязки CPU для пакетной обработки черновика | `same as --cpu-mask-batch` | есть с ранее |
| `--spec-default` | Пресет спекулятивного декодирования по умолчанию | `false` | НОВОЕ |

## Сервер, API, веб-интерфейс — 103 аргументов (новых: 56)

| Флаги | Назначение | По умолчанию | Статус |
|---|---|---|---|
| `-h / --help / --usage` | --help, --usage                  print usage and exit | — | не в справочнике |
| `--version` | show version and build info | — | не в справочнике |
| `--completion-bash / -able` | print source-able bash completion script for llama.cpp | — | не в справочнике |
| `-mu / --model-url` | Скачать модель по MODEL_URL перед загрузкой (локальный файл не нужен) | — | НОВОЕ |
| `-dr / --docker-repo` | Запустить модель из Docker-репозитория вида [<repo>/]<model>[:quant] | — | НОВОЕ |
| `-hf / -hfr / --hf-repo` | Репозиторий Hugging Face вида <user>/<model>[:quant] для загрузки и запуска | — | НОВОЕ |
| `--no-mmproj` | Не загружать мультимодальный проектор (только текст) | `false` | НОВОЕ |
| `-hff / --hf-file` | Конкретный файл внутри HF-репозитория для загрузки | — | НОВОЕ |
| `--hf-repo` | Репозиторий Hugging Face вида <user>/<model>[:quant] для загрузки и запуска | — | НОВОЕ |
| `-hft / --hf-token` | Токен доступа Hugging Face (или из HF_TOKEN / файла) | — | НОВОЕ |
| `--log-jsonl / --no-log-jsonl` | Логировать события сервера в JSONL (по объекту на строку) в stdout | `false` | НОВОЕ |
| `--threads` | — | — | не в справочнике |
| `--spec-ngram-` | — | — | не в справочнике |
| `--spec-ngram-` | — | — | не в справочнике |
| `-ctxcp / --ctx-checkpoints / --swa-checkpoints` | Макс. контрольных точек контекста на слот | `32` | есть с ранее |
| `--cache-idle-slots / --no-cache-idle-slots` | Сохранять и очищать незанятые слоты при новой задаче | `enabled, required` | есть с ранее |
| `--context-shift / --no-context-shift` | Включить сдвиг контекста | — | есть с ранее |
| `-r / --reverse-prompt` | Остановить генерацию при обратном промпте | — | есть с ранее |
| `--pooling` | Тип пулинга для эмбеддингов (по умолчанию из модели) | — | есть с ранее |
| `-np / --parallel` | Количество параллельных слотов | — | есть с ранее |
| `-mm / --mmproj` | Путь к файлу мультимодального проектора (то же, что --mmproj) | — | НОВОЕ |
| `-mmu / --mmproj-url` | URL файла мультимодального проектора для загрузки | — | НОВОЕ |
| `--mmproj-auto / --no-mmproj / --no-mmproj-auto` | Автоматически использовать файл мультимодального проектора (при наличии), полезно с -hf | — | есть с ранее |
| `--mmproj-offload / --no-mmproj-offload` | Включить офлоад мультимодального проектора на GPU | — | есть с ранее |
| `-mmdev / --mmproj-device` | Устройство для мультимодального проектора (напр. CUDA0, CPU) | — | НОВОЕ |
| `--image-min-tokens` | Мин. токенов на изображение (визуальные модели с динамическим разрешением) | `from model` | есть с ранее |
| `--image-max-tokens` | Макс. токенов на изображение (визуальные модели с динамическим разрешением) | `from model` | есть с ранее |
| `--mtmd-batch-max-tokens` | Максимум токенов на батч для мультимодального входа | — | НОВОЕ |
| `--video-fps` | Частота кадров при обработке видео | — | НОВОЕ |
| `--video-timestamp-interval` | Интервал временных меток для видео | — | НОВОЕ |
| `--video-ffmpeg-dir` | Каталог с бинарниками ffmpeg/ffprobe | — | НОВОЕ |
| `-a / --alias` | Псевдонимы имени модели через запятую (то же, что --alias) | — | НОВОЕ |
| `--tags / -separ` | Теги сервера через запятую (для списка серверов) | — | НОВОЕ |
| `--embd-normalize` | Нормализация эмбеддингов (-1=нет, 0=max abs int16, 1=taxicab, 2=евклидова, >2=p-норма) | `2` | НОВОЕ |
| `--host` | Адрес хоста сервера | `127.0.0.1` | есть с ранее |
| `--port` | Порт сервера | `8080` | есть с ранее |
| `--reuse-port` | Разрешить нескольким серверам один порт (SO_REUSEPORT) | `false` | НОВОЕ |
| `--path` | Путь для раздачи статических файлов | — | есть с ранее |
| `--cors-origins / -separated` | Разрешённые источники CORS (через запятую) | — | НОВОЕ |
| `--cors-methods / -separated` | Разрешённые методы CORS | — | НОВОЕ |
| `--cors-headers / -separated` | Разрешённые заголовки CORS | — | НОВОЕ |
| `--cors-credentials / --no-cors-credentials` | Разрешить передачу учётных данных CORS | `false` | НОВОЕ |
| `--api-prefix` | Префикс пути сервера без завершающего слеша | — | есть с ранее |
| `--ui-config / --webui-config` | JSON-конфигурация веб-интерфейса (inline) | — | НОВОЕ |
| `--ui-config-file / --webui-config-file` | Путь к JSON-файлу конфигурации веб-интерфейса | — | НОВОЕ |
| `--ui-mcp-proxy / --webui-mcp-proxy / --no-ui-mcp-proxy / --no-webui-mcp-proxy` | Проксировать MCP-запросы веб-интерфейса через сервер | `false` | НОВОЕ |
| `--ui-mcp-proxy-allow-private-urls` | Разрешить MCP-прокси доступ к приватным адресам (LAN) | `false` | НОВОЕ |
| `--tools` | Включить endpoint инструментов (function calling) | — | НОВОЕ |
| `--tools-runtime` | Среда исполнения вызовов инструментов: python, node, ... | — | НОВОЕ |
| `--allow-unauthenticated-tools / -loopba` | Разрешить вызовы инструментов без API-ключа (опасно в открытой сети) | `false` | НОВОЕ |
| `--mcp-servers-config` | Путь к JSON-файлу с MCP-серверами | — | НОВОЕ |
| `--mcp-servers-json` | JSON с MCP-серверами для агента/инструментов (inline) | — | НОВОЕ |
| `-ag / --agent / -no-ag / --no-agent` | Включить встроенного агента (цикл вызова инструментов) | `false` | НОВОЕ |
| `--ui-agent` | Включить управление агентом во встроенном веб-интерфейсе | `false` | НОВОЕ |
| `--ui / --webui / --no-ui / --no-webui` | Включить веб-интерфейс | — | есть с ранее |
| `--connect / -to-peer` | Подключиться к запущенному серверу llama.cpp (режим клиента) | — | НОВОЕ |
| `--connect-code / -character` | Код сопряжения для режима подключения | — | НОВОЕ |
| `--embedding / --embeddings` | Включить режим эмбеддингов | — | есть с ранее |
| `--rerank / --reranking` | Включить endpoint реранжирования | `false` | НОВОЕ |
| `--api-key` | API-ключ для аутентификации | — | есть с ранее |
| `--api-key-file` | Путь к файлу с API-ключами | — | есть с ранее |
| `--ssl-key-file / -encoded` | Путь к приватному ключу TLS для HTTPS | — | НОВОЕ |
| `--ssl-cert-file / -encoded` | Путь к сертификату TLS для HTTPS | — | НОВОЕ |
| `--chat-template-kwargs` | Доп. параметры парсера шаблона чата (строка JSON) | `from model` | есть с ранее |
| `-to / --timeout` | Таймаут чтения/записи сервера в секундах (то же, что --timeout) | — | НОВОЕ |
| `--sse-ping-interval` | Интервал SSE-пинга сервера в секундах (держит длинные стримы живыми) | — | НОВОЕ |
| `--threads-http` | Число потоков на обработку HTTP-запросов | — | НОВОЕ |
| `--cache-prompt / --no-cache-prompt` | Включить кэширование промптов | — | есть с ранее |
| `--metrics` | Включить endpoint метрик | — | есть с ранее |
| `--props` | Включить изменение глобальных свойств через POST /props | — | есть с ранее |
| `--slots / --no-slots` | Включить управление слотами | — | есть с ранее |
| `--slot-save-path` | Каталог для сохранения/восстановления состояния слотов | — | НОВОЕ |
| `--media-path` | Директория для загрузки локальных медиафайлов (доступ через file:// URL) | — | есть с ранее |
| `--media-allow-private-urls` | Разрешить медиа-URL из приватных сетей | `false` | НОВОЕ |
| `--models-dir` | Каталог, который сервер сканирует на модели | — | НОВОЕ |
| `--models-preset` | Путь к INI-файлу с пресетами моделей для сервера-маршрутизатора | — | есть с ранее |
| `--models-max` | Макс. одновременно загруженных моделей для маршрутизатора (0 = без ограничений) | `4` | есть с ранее |
| `--models-memory-margin` | Запас свободной памяти при автозагрузке моделей, МиБ | — | НОВОЕ |
| `--models-autoload / --no-models-autoload` | Автоматически загружать модели для сервера-маршрутизатора | — | есть с ранее |
| `--jinja / --no-jinja` | Использовать шаблонизатор jinja для чата | — | есть с ранее |
| `--reasoning-format` | Формат вывода рассуждений: none, deepseek, deepseek-legacy, auto | `auto` | НОВОЕ |
| `-rea / --reasoning` | Использовать рассуждения в chat-шаблоне: on, off, auto | `auto` | НОВОЕ |
| `--reasoning-effort` | Подсказка «усилие рассуждения» для модели: low, medium, high | — | НОВОЕ |
| `--reasoning-budget` | Бюджет токенов для рассуждений | — | есть с ранее |
| `--reasoning-budget-message / -of-thinking` | Сообщение, вставляемое при исчерпании бюджета рассуждений | — | НОВОЕ |
| `--reasoning-preserve / --no-reasoning-preserve` | Сохранять рассуждения в истории диалога | `false` | НОВОЕ |
| `--chat-template` | Пользовательский jinja-шаблон чата (по умолчанию из метаданных модели) | `from model` | есть с ранее |
| `--chat-template-file` | Файл пользовательского шаблона чата | — | есть с ранее |
| `--skip-chat-parsing / --no-skip-chat-parsing` | Не разбирать chat-шаблон, считать вход обычным текстом | `false` | НОВОЕ |
| `--prefill-assistant / --no-prefill-assistant` | Выполнять предзаполнение ответа ассистента, если последнее сообщение — от ассистента | `prefill enabled` | есть с ранее |
| `--lora-init-without-apply` | Загрузить адаптеры LoRA без применения (применить позже через POST /lora-adapters) | — | есть с ранее |
| `--log-prompts-dir / -created` | Логировать промпты в директорию (только для отладки, по умолчанию: выкл) | — | есть с ранее |
| `--tts-lang` | Язык для моделей синтеза речи | — | НОВОЕ |
| `--tts-voice` | Голос для моделей синтеза речи | — | НОВОЕ |
| `--embd-gemma-default` | Использовать модель EmbeddingGemma по умолчанию (может скачать веса) | — | НОВОЕ |
| `--fim-qwen-1` | Использовать Qwen 2.5 Coder 1.5B по умолчанию (может скачать веса) | — | НОВОЕ |
| `--fim-qwen-3b-default` | Qwen 2.5 Coder 3B по умолчанию (может скачать веса) | — | есть с ранее |
| `--fim-qwen-7b-default` | Qwen 2.5 Coder 7B по умолчанию (может скачать веса) | — | есть с ранее |
| `--fim-qwen-7b-spec` | Qwen 2.5 Coder 7B + 0.5B черновик для спекулятивного декодирования | — | есть с ранее |
| `--fim-qwen-14b-spec` | Qwen 2.5 Coder 14B + 0.5B черновик для спекулятивного декодирования | — | есть с ранее |
| `--fim-qwen-30b-default` | Qwen 3 Coder 30B A3B Instruct по умолчанию (может скачать веса) | — | есть с ранее |
| `--gpt-oss-20b-default / -oss-20b` | Использовать gpt-oss-20b (может скачать веса) | — | есть с ранее |
| `--gpt-oss-120b-default / -oss-120b` | Использовать gpt-oss-120b (может скачать веса) | — | есть с ранее |