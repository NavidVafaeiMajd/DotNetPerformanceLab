# 🚀 .NET Performance Lab

A backend performance playground built with **ASP.NET Core**.

This project explores different techniques for building high-performance and scalable backend applications using the .NET ecosystem. The main goal is to measure, compare, and optimize API performance under medium and high workloads.

## ✨ Features

- ⚡ ASP.NET Core Web API
- 🗄️ Entity Framework Core
- 🔍 Raw SQL Queries
- 📊 SQL Server Indexing
- 📦 Redis Distributed Cache
- 📨 RabbitMQ Message Queue
- 📄 Pagination
- 🐳 Docker & Docker Compose
- 📈 k6 Load Testing
- 🔄 Background Workers

> **Note**
>
> This project is designed for learning and performance experiments.
> Authentication and authorization are intentionally omitted to keep the focus on performance optimization.

---

# 📊 Dataset

To simulate a real-world environment, the database is seeded with a large amount of random data.

| Entity | Count |
|---------|------:|
| Users | 50,000 |
| Products | 100,000 |
| Orders | 200,000 |
| Order Items | 500,000 |
| Categories | 100 |

---

# 🚀 Performance Journey

## Step 1 — Baseline

The first implementation simply retrieved all users and their related data from SQL Server.

**Result**

- ❌ Response time: **~20 seconds**

---

## Step 2 — SQL Indexing

Added proper SQL indexes to improve query execution.

**Result**

- ✅ Response time reduced to approximately **10 seconds**

---

## Step 3 — Redis Cache

Frequently requested data is cached using Redis.

**Result**

- ✅ Response time reduced to **under 5 seconds**
- 📦 Cached payload size: **~30 MB**

---

## Step 4 — Pagination

Large datasets are divided into smaller pages to reduce memory usage, serialization time, and network traffic.

---

## ⚡ High-Concurrency Testing

To simulate real-world scenarios, the application was tested under heavy concurrent traffic.

Example:

> Thousands of users attempting to purchase the latest MacBook at the same time.

RabbitMQ is used to queue incoming requests and process them asynchronously using background workers.

**Result**

- ✅ More than **3,000 concurrent requests**
- ✅ No failed requests during testing

---

# 🐳 Running with Docker

## Development

Start all services:

```bash
docker compose -f docker-compose.dev.yaml up --build
```

### Included Services

| Service | Port | Description |
|---------|------|-------------|
| ASP.NET Core API | 5000 | Web API |
| SQL Server | 1433 | Database |
| Redis | 6379 | Distributed Cache |
| RabbitMQ | 5672 | Message Queue |
| RabbitMQ Dashboard | 15672 | Management UI |

---

## Production

Start containers:

```bash
docker compose up --build -d
```

Stop containers:

```bash
docker compose down
```

Remove containers and volumes:

```bash
docker compose down -v
```

---

# 📨 RabbitMQ

RabbitMQ is used as a message broker to process background jobs asynchronously.

Instead of processing every request immediately, incoming tasks are placed into a queue and consumed by background workers.

Benefits:

- Better scalability
- Lower request latency
- Higher throughput
- Reliable task processing
- Improved high-concurrency handling

### Management Dashboard

```
http://localhost:15672
```

Default credentials:

```
Username: guest
Password: guest
```

---

# 📦 Redis

Redis is used as a distributed cache to reduce database load and improve API response times.

---

# 📈 Load Testing

The project uses **k6** for load testing.

Run a basic test:

```bash
k6 run script.js
```

Run with 100 virtual users for 30 seconds:

```bash
k6 run --vus 100 --duration 30s script.js
```

Export test results:

```bash
k6 run --out json=result.json script.js
```

---

# 🛠 Tech Stack

- ASP.NET Core
- Entity Framework Core
- SQL Server
- Redis
- RabbitMQ
- Docker
- Docker Compose
- k6
- C#

---

# 🗺 Roadmap

- [x] Entity Framework Core
- [x] SQL Server Indexing
- [x] Raw SQL
- [x] Redis Cache
- [x] RabbitMQ
- [x] Docker
- [x] k6 Load Testing
- [ ] BenchmarkDotNet
- [ ] Prometheus
- [ ] Grafana
- [ ] OpenTelemetry
- [ ] Hangfire
- [ ] CQRS
- [ ] Kafka