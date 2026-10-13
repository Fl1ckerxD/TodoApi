# 📌 TodoAPI

[![.NET](https://img.shields.io/badge/.NET_9.0-purple?logo=.net)](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)

Простое RESTful API на **ASP.NET Core 9**, позволяющее управлять списком задач (**todo items**).  
В качестве хранилища данных используется **JSON-файл** — без базы данных, всё максимально просто и прозрачно.  

---

## 🚀 Возможности
- Создание, получение, обновление и удаление задач (CRUD).
- Данные сохраняются в `todoItems.json`.
- Лёгкий и быстрый запуск, не требует БД.

## ▶️ Запуск проекта
### 1. Клонировать репозиторий
``` bash
git clone https://github.com/Meltinfly/TodoApi.git
cd TodoApi
```

### 2. Запустить приложение
``` bash
dotnet run
```

По умолчанию API будет доступно по адресу:
👉 http://localhost:5059 или https://localhost:7139

## 📡 Примеры запросов

### Создать задачу
``` http
POST /api/TodoItems
Content-Type: application/json

{
  "name": "Выучить ASP.NET Core",
  "isComplete": false
}
```

### Получить все задачи
``` http
GET /api/TodoItems
```

### Обновить задачу
``` http
PUT /api/TodoItems/1
Content-Type: application/json

{
  "id": 1,
  "name": "Выучить ASP.NET Core 9",
  "isComplete": true
}
```

### Удалить задачу
``` http
DELETE /api/TodoItems
```

## Пример файла `todoItems.json`
``` json
[
  {
    "id": 1,
    "name": "Сделать тестовый проект",
    "createdAt": "2025-08-21T15:03:56.7509064Z",
    "isComplete": false
  },
  {
    "id": 2,
    "name": "Выложить на GitHub",
    "createdAt": "2025-08-21T15:04:05.6749261Z",
    "isComplete": true
  }
]
```
