# HWO3.KPO — Anti-Plagiarism Microservices

## Автор: _Черкесов Азамат Заурович_

## 1. Краткое описание архитектуры системы

Система реализует микросервисную проверку студенческих работ на признаки плагиата.

### Компоненты

- **Gateway.API (HTTP Web API)**
  - Единая точка входа для клиента.
  - Предоставляет REST-эндпоинты и Swagger UI.
  - Не содержит бизнес-валидаций и не реализует доменную логику проверки.
  - Проксирует запросы во внутренние сервисы по **gRPC**.

- **Storage.Service (gRPC)**
  - Отвечает за хранение и выдачу файлов.
  - Поддерживает провайдер хранения:
    - **S3-compatible** (в рамках локальной разработки используется **MinIO**).
  - Возвращает:
    - `fileId`, метаданные, SHA-256, размер, ключ объекта.

- **Analysis.Service (gRPC)**
  - Отвечает за проверку работ и формирование отчётов.
  - Хранит доменные данные и состояние анализа в **PostgreSQL**.
  - Формирует отчёты:
    - **Plagiarism**
    - **WordCloud**

- **PostgreSQL**
  - Хранит:
    - `WorkSubmissions`
    - `Reports`

- **MinIO**
  - S3-хранилище для файлов.

### Взаимодействие

- Клиент => **HTTP** => Gateway.API  
- Gateway.API => **gRPC** => Storage.Service  
- Gateway.API => **gRPC** => Analysis.Service  
- Analysis.Service => **gRPC** => Storage.Service (для получения файлов при анализе)

Таким образом:
- Gateway - тонкий слой маршрутизации и маппинга.
- Вся бизнес-логика сосредоточена в доменных сервисах Storage/Analysis.

---

## 2. Пользовательские сценарии микросервисов (технические сценарии взаимодействия)

Ниже описаны основные цепочки обмена данными между сервисами.

### Сценарий A: Загрузка файла

1. Клиент вызывает HTTP:
   - `POST /api/v1/storage/files` (Gateway).
2. Gateway формирует gRPC-запрос:
   - `StorageService.StoreFile`.
3. Storage.Service:
   - сохраняет файл в MinIO (bucket + prefix),
   - вычисляет SHA-256,
   - формирует `FileDescriptor`.
4. Gateway возвращает клиенту:
   - `fileId`, `fileName`, `contentType`, `sizeBytes`, `sha256`, `objectKey`.

---

### Сценарий B: Сдача работы и формирование отчётов

1. Клиент вызывает HTTP:
   - `POST /api/v1/works/submit` (Gateway),
   - передавая `student`, `assignment`, `fileId`, `originalFileName`, `fileSha256`.
2. Gateway вызывает gRPC:
   - `AnalysisService.SubmitWork`.
3. Analysis.Service:
   - создаёт `WorkSubmission`,
   - запускает детектор признаков плагиата,
   - создаёт отчёты в БД:
     - `Plagiarism` (Pending → Ready),
     - `WordCloud` (Pending → Ready).
4. Для WordCloud Analysis.Service:
   - запрашивает файл из Storage.Service по gRPC:
     - `GetFile`,
   - строит облако слов,
   - сохраняет результат JSON в `Reports.PayloadJson`.
5. Gateway возвращает клиенту:
   - `workId`, `status`, `isPlagiarized`, `submittedAt`.

---

### Сценарий C: Получение статуса работы

1. Клиент вызывает HTTP:
   - `GET /api/v1/works/{workId}/status`.
2. Gateway вызывает gRPC:
   - `AnalysisService.GetWorkStatus`.
3. Analysis.Service читает данные из PostgreSQL
   и возвращает статус.

---

### Сценарий D: Получение отчётов по работе

1. Клиент вызывает HTTP:
   - `GET /api/v1/works/{workId}/reports`.
2. Gateway вызывает gRPC:
   - `AnalysisService.GetWorkReports`.
3. Analysis.Service:
   - возвращает список отчётов с типами, статусами,
     `summary`, `artifactUri` и `payloadJson` (если есть).

---

## Алгоритм определения признаков плагиата

В текущей реализации используется MVP-алгоритм на основе
хэш-сравнения файлов в рамках одной задачи.

### Шаги

1. При загрузке файла Storage.Service вычисляет:
   - `SHA-256(fileBytes)` и возвращает его клиенту/гейтвею.
2. При вызове `SubmitWork` клиент передаёт `fileSha256` в Analysis.
3. Analysis.Service выполняет проверку:
   - ищет в таблице `WorkSubmissions` записи
     с таким же `assignmentId` и `fileSha256`,
     исключая текущую работу/студента (если применимо).
4. Если совпадение найдено:
   - работа маркируется как имеющая признаки плагиата:
     - `IsPlagiarized = true`.
   - отчёт `Plagiarism` получает summary вида:
     - `"Plagiarism detected by hash match."`
5. Если совпадений нет:
   - `IsPlagiarized = false`,
   - summary:
     - `"No plagiarism by hash match."`

## Технологии

- ASP.NET Core 8
- gRPC
- Entity Framework Core + Npgsql
- PostgreSQL 16
- MinIO (S3-compatible)
- Swagger (Swashbuckle)
- Docker + Docker Compose

---
## Быстрый старт (после клонирования)

### Предусловия
- Установлен и запущен **Docker Desktop**.
### Локальные адреса:
- http://localhost:5001/swagger
- http://localhost:9001
### Данные для Minio:
- login: minio
- password: minio12345
### Обычный запуск
В корне решения:

```bash
docker compose up -d --build




