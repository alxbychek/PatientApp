# PatientApp приложение

## Описание

Это тестовое приложение демонстрирует работу с API пациентов (`PatientApp.Api`) и Postman коллекцию для CRUD и поиска. Также реализовано консольное `PatientApp.Seeder` приложение, которое добавляет в БД 100 пациентов.

---

## Состав проекта

- **PatientApp.Api** – основное приложение на ASP.NET Core + PostgreSQL
- **PatientApp.Seeder** – генератор данных для API (100 пациентов).
- **Postman коллекция** – демонстрация работы API
- **Postman environment** – локальные переменные (`baseUrl`, `patientId`, `birthDate*`)

---

## Postman

### Импорт

1. Откройте Postman → Import → File
2. Выберите `postman/PatientApp.postman_collection.json`
3. Импортируйте environment `postman/PatientApp.local_environment.json`

### Сценарии

**CRUD**
- Create patient
- Get patient by id
- Patch patient
- Delete patient

**Search by birthDate**
- eq, ne, lt, le, gt, ge, sa, eb, ap

### Примечания
- `patientId` создается автоматически при Create
- `birthDate*` можно изменять в environment
- Запросы Search используют FHIR префиксы для демонстрации фильтрации
