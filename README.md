# Grin Closet

A full-stack campus donation closet app built with ASP.NET Core and Angular. Students can browse available items, manage a request list, submit support requests, schedule donation drop-offs, and get help from an AI guide.

## Screenshots

## Live Demo

- Frontend: No public demo URL is configured in this repository yet.

### Home

![Home page](docs/screenshots/home.png)


### Closet Guide

![Closet guide](docs/screenshots/chat-assistant.png)

### Admin AI helper

![Admin product page](docs/screenshots/admin-ai-detect.png)

On the admin product page, staff can take a photo with a phone camera or upload one from desktop. The app analyzes the image, suggests the best page/section and category, shows a confidence score with short reasoning, and auto-fills item details like the name, brand, category, and description so the admin can review and publish faster.

### Items

![Orders page](docs/screenshots/items-list.png)

## Features

- Browse donated items with filtering, search, and pagination
- Register, log in, and manage authenticated sessions with JWT + refresh tokens
- Add and remove items from the request list
- Submit requests and view order history
- Schedule donation drop-off appointments
- Ask the built-in AI guide about donations, walk-ins, pickups, and item availability
- Use AI-assisted admin uploads to detect item type from a photo and prefill the catalog form
- Admin product upload, editing, workflow review, and order management flows

## Tech Stack

### Backend

- ASP.NET Core 8 Web API
- Entity Framework Core
- PostgreSQL
- Redis
- JWT authentication
- OpenAI Responses API
- Stripe.NET
- Swagger

### Frontend

- Angular 21
- TypeScript
- SCSS
- Bootstrap

### Deployment

- Render for the API
- Vercel for the frontend

## Project Structure

```text
api/                 ASP.NET Core API
client/              Angular frontend
Skinet.Api.Tests/    Backend test project
docs/                Project documentation and screenshots
workflows/           CI configuration
```

## Local Development

### Prerequisites

- .NET 8 SDK
- Node.js 20+
- Docker Desktop

### 1. Clone the repository

```bash
git clone https://github.com/havie2309/grincloset.git
cd grincloset
```

### 2. Start infrastructure services

```bash
docker compose up -d
```

This starts PostgreSQL and Redis for local development.

### 4. Run the API

```bash
cd api
dotnet run
```

The API runs at `http://localhost:5283`.

Swagger UI:

```text
http://localhost:5283/swagger
```

The API applies migrations automatically on startup and syncs the seeded catalog.

### 5. Run the frontend

```bash
cd client
npm install
npm start
```

The Angular app runs at `http://localhost:4200`.

### Frontend

```bash
cd client
npm run build
```

