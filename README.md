# EduDesk - Multi Tenant LMS & Support Platform

Bu proje, çok kiracılı (multi-tenant) yapıya sahip bir LMS (Learning Management System) ve destek platformu olarak geliştirilmiştir.  
Proje .NET 8 teknolojisi kullanılarak mikroservis mimarisine uygun şekilde tasarlanmıştır.

Projede amaç:
- farklı tenant’ların birbirinden izole çalışması,
- servislerin bağımsız yönetilmesi,
- asenkron haberleşme,
- gerçek zamanlı iletişim,
- worker servis yapıları
gibi modern backend mimari yaklaşımlarını uygulamaktır.

---

# Kullanılan Teknolojiler

- .NET 8
- ASP.NET Core Web API
- PostgreSQL
- RabbitMQ
- Redis
- SignalR
- YARP API Gateway
- Docker & Docker Compose
- JWT Authentication
- xUnit

---

# Mikroservis Yapısı

Projede aşağıdaki servisler bulunmaktadır:

| Servis | Açıklama |
|---|---|
| API Gateway | Tüm isteklerin geçtiği merkezi gateway servisi |
| Identity Service | Authentication ve tenant işlemleri |
| Support Service | Destek talebi ve SLA sistemi |
| Learning Service | Eğitim ve canlı ders altyapısı |
| Worker Service | Arka plan görevleri |

---

# Projede Kullanılan Mimari Yaklaşımlar

## Multi-Tenant Yapı

Sistem multi-tenant mantığıyla geliştirilmiştir.

Her istekte:

```http
X-Tenant-Id
```

header’ı kullanılmaktadır.

Böylece her tenant kendi verilerine erişebilir.

---

## JWT Authentication

Kullanıcı giriş işlemlerinde JWT token kullanılmaktadır.

Login sonrasında:
- access token
- refresh token

üretilmektedir.

Korumalı endpointlerde `[Authorize]` kullanılmıştır.

---

## API Gateway

Gateway tarafında:

- YARP Reverse Proxy
- Rate Limiting
- Tenant Header kontrolü

uygulanmıştır.

Tüm servis trafiği gateway üzerinden yönetilmektedir.

---

# Support Sistemi

Support servisinde:

- Ticket oluşturma
- SLA deadline sistemi
- Priority score hesaplama
- Redis tabanlı idempotency
- RabbitMQ event publish
- SignalR destek chat altyapısı

bulunmaktadır.

Priority score sistemi sayesinde acil ticketlar daha öncelikli hale getirilmektedir.

---

# RabbitMQ Kullanımı

Servisler arası asenkron haberleşme için RabbitMQ kullanılmıştır.

Özellikler:
- Durable Queue
- Persistent Message
- Consumer Retry Logic

Worker Service RabbitMQ consumer olarak çalışmaktadır.

---

# Redis Kullanımı

Redis aşağıdaki amaçlarla kullanılmıştır:

- Distributed idempotency kontrolü

Aynı isteğin tekrar işlenmesi engellenmiştir.

---

# SignalR Kullanımı

SignalR ile:
- canlı ders altyapısı
- destek chat sistemi

oluşturulmuştur.

Gerçek zamanlı mesajlaşma mantığı uygulanmıştır.

---

# Worker Service

Worker Service içerisinde:

- RabbitMQ Consumer
- SLA Monitor Worker
- Exam Reminder Worker
- Daily Report Worker
- Certificate Worker

background servisleri bulunmaktadır.

---

# Docker Kullanımı

Tüm servisler Docker Compose ile ayağa kaldırılmaktadır.

Projeyi çalıştırmak için:

```bash
docker compose up --build
```

komutu yeterlidir.

---

# Servis Portları

| Servis | Port |
|---|---|
| API Gateway | 5100 |
| Identity Service | 5092 |
| Support Service | 5200 |
| Learning Service | 5300 |
| RabbitMQ Panel | 15672 |
| Redis | 6379 |
| PostgreSQL | 5432 |

---

# RabbitMQ Giriş Bilgileri

```text
username: guest
password: guest
```

---

# Örnek Login

```http
POST /api/auth/login
```

Request Body:

```json
{
  "username": "admin1",
  "password": "Password123"
}
```

Header:

```http
X-Tenant-Id: c14e9681-0ee5-448d-b6e7-6561422e8dd1
```

---

# Testler

Projede:

- 5 adet Unit Test
- 3 adet Integration Test

bulunmaktadır.

Testleri çalıştırmak için:

```bash
dotnet test
```

komutu kullanılabilir.

---

# Proje Yapısı

```text
EduDesk
│
├── api-gateway
├── identity-service
├── support-service
├── learning-service
├── worker-service
├── tests
│   ├── SupportService.UnitTests
│   └── SupportService.IntegrationTests
```

---

# Proje Hakkında

Bu proje eğitim amaçlı geliştirilmiş olup;
mikroservis mimarisi, event-driven communication, JWT authentication, Redis, RabbitMQ ve SignalR gibi modern backend teknolojilerini öğrenmek amacıyla hazırlanmıştır.