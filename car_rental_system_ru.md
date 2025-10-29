
# Car Rental System - Backend (Technical Specification)

## 🎯 Цель
Система управления арендой автомобилей для пользователей и администраторов (Admin). Пользователи могут просматривать автомобили, брать их в аренду и редактировать свой профиль. Администратор может управлять автомобилями, пользователями и арендами.

## ⚙️ Технологии
- Backend: ASP.NET Core Web API
- ORM: Entity Framework Core
- Database: PostgreSQL
- Auth: JWT
- Hashing: BCrypt.Net
- Logging: ILogger<T>
- File Upload: IFormFile (/wwwroot/images/)
- Pagination & Filtering: Query Parameters
- Email Sender: SMTP (MailKit или System.Net.Mail)
- Documentation: Swagger / Swashbuckle

## 👥 Роли
- Admin: управление пользователями, автомобилями и арендой
- User: просмотр автомобилей, аренда и редактирование профиля

## 🧱 Таблицы (Entities)

### User
| Property | Type | Description |
|-----------|------|-------------|
| Id | Guid | Идентификатор |
| FullName | string | Имя и фамилия |
| Email | string | Почта пользователя |
| PasswordHash | string | Хэшированный пароль (BCrypt) |
| Role | string | "Admin" или "User" |
| ProfileImagePath | string | Путь к фото профиля |
| CreatedAt | DateTime | Дата регистрации |

### Car
| Property | Type | Description |
|-----------|------|-------------|
| Id | Guid | Идентификатор |
| Brand | string | Бренд |
| Model | string | Модель |
| Year | int | Год выпуска |
| DailyPrice | decimal | Цена аренды за день |
| ImagePath | string | Фото автомобиля |
| IsAvailable | bool | Доступен ли |
| CreatedAt | DateTime | Дата добавления |

### Rental
| Property | Type | Description |
|-----------|------|-------------|
| Id | Guid | Идентификатор |
| UserId | Guid | Пользователь |
| CarId | Guid | Автомобиль |
| StartDate | DateTime | Дата начала |
| EndDate | DateTime | Дата окончания |
| TotalPrice | decimal | Общая сумма аренды |
| Status | string | Active, Completed, Cancelled |

## 🧮 Правила аренды
```csharp
TotalPrice = DailyPrice * (EndDate - StartDate).TotalDays
```
- Если разница в днях = 0 → считать как 1 день
- При аренде `IsAvailable = false`
- При Completed или Cancelled → `IsAvailable = true`

## 🗂️ Папки изображений
- Автомобили: /wwwroot/images/cars/
- Профили: /wwwroot/images/users/
- Имя файла: Guid + расширение

## 🔐 JWT Claims
```json
{
  "id": "guid",
  "email": "user@example.com",
  "role": "Admin"
}
```

## 🧾 Логирование
- Каждое действие через ILogger<T>
```
[INFO] 2025-10-18 14:05 | User: admin@site.tj | Action: AddCar | Car: BMW X5
```

## 📡 Эндпоинты

### AuthenticationController
| Method | Route | Role | Description |
|--------|-------|------|-------------|
| POST | /api/auth/register | Admin | Регистрация нового пользователя, генерация пароля и отправка на email |
| GET | /api/auth/login | All | Авторизация и получение JWT Token |

### UserController
| Method | Route | Role | Description |
|--------|-------|------|-------------|
| GET | /api/users | Admin | Список пользователей с пагинацией |
| GET | /api/users/{id} | Admin | Информация о пользователе |
| PUT | /api/users/profile | User | Изменение профиля, имени и фото |
| DELETE | /api/users/{id} | Admin | Удаление пользователя |

### CarController
| Method | Route | Role | Description |
|--------|-------|------|-------------|
| GET | /api/cars | All | Список автомобилей с пагинацией и фильтрацией |
| GET | /api/cars/{id} | All | Информация об автомобиле |
| POST | /api/cars | Admin | Добавление автомобиля с фото |
| PUT | /api/cars/{id} | Admin | Изменение данных и фото |
| DELETE | /api/cars/{id} | Admin | Удаление автомобиля и фото |

**Параметры фильтрации:** brand, model, year, minPrice, maxPrice, isAvailable  
**Параметры пагинации:** pageNumber, pageSize

### RentalController
| Method | Route | Role | Description |
|--------|-------|------|-------------|
| GET | /api/rentals | Admin | Список аренд с пагинацией |
| GET | /api/rentals/my | User | Список личных аренд |
| POST | /api/rentals | User | Взять автомобиль в аренду (считается TotalPrice) |
| PUT | /api/rentals/{id}/complete | Admin | Изменить статус на Completed |
| PUT | /api/rentals/{id}/cancel | Admin/User | Отменить аренду и вернуть автомобиль |
| GET | /api/rentals/filter | Admin/User | Фильтрация по дате начала, окончания и статусу |

### Дополнительные эндпоинты
| Method | Route | Role | Description |
|--------|-------|------|-------------|
| GET | /api/cars/search | All | Поиск по бренду и модели |
| PUT | /api/users/profile-image | User | Обновление фото профиля |
| GET | /api/users/me | User | Просмотр информации профиля |
| GET | /api/cars/available | All | Список доступных автомобилей (можно фильтровать по датам) |

## 📤 Email Service
- При регистрации → отправка email с сгенерированным паролем
- Также: генерация нового пароля при восстановлении

## 🔍 Фильтрация и пагинация
- Cars & Rentals: фильтрация по бренду, модели, году, цене, статусу и доступности
- Пагинация: pageNumber, pageSize
- Ответ содержит: totalCount, pageNumber, pageSize, items

## 🧩 Дополнительные возможности
- Панель администратора (статистика по автомобилям, арендам, прибыли)
- Расширенный поиск и фильтрация по дате и цене
- Использование IQueryable для динамической фильтрации

---
