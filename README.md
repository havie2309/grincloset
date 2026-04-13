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

### 3. Configure backend settings

`api/appsettings.Development.json` already includes local PostgreSQL and Redis defaults. Update or verify these values for your environment:

- `ConnectionStrings:DefaultConnection`
- `ConnectionStrings:Redis`
- `JwtSettings`
- `Cors:AllowedOrigins`
- `PublicAssets:BaseUrl`
- `OpenAI:ApiKey`
- `OpenAI:ChatModel`
- `OpenAI:VisionModel`
- `EmailSettings`
- `StripeSettings:PublishableKey`
- `StripeSettings:SecretKey`
- `StripeSettings:WebhookSecret`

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

## OpenAI and Stripe Setup

The main donation-closet flow works without OpenAI or Stripe, but those integrations enable extra features.

### OpenAI

Set `OpenAI:ApiKey` to enable:

- AI chat replies from `/api/chat`
- Image-based item suggestions for admin uploads

In the admin create-item flow, the image helper:

- accepts a photo from camera capture or file upload
- analyzes the image and suggests a section, category, confidence score, and reasoning
- auto-fills the item name, brand, category, and description fields
- lets the admin review and edit everything before saving the listing

If no API key is configured, chat returns a configuration message and image classification falls back to filename heuristics.

### Stripe

Stripe is optional in the current app and is only needed if you use the payment intent endpoints.

Required backend values:

- `StripeSettings__PublishableKey`
- `StripeSettings__SecretKey`
- `StripeSettings__WebhookSecret`

For local development these can live in `appsettings.Development.json` or user secrets.

For production on Render, set them as environment variables in the Render dashboard.

## Deployment Notes

### Render

The API is deployed from the `api/` project. After pushing changes to GitHub, Render can redeploy from the latest commit.

Important production environment variables include:

- `ASPNETCORE_ENVIRONMENT=Production`
- `ConnectionStrings__DefaultConnection`
- `ConnectionStrings__Redis`
- `JwtSettings__SecretKey`
- `JwtSettings__Issuer`
- `JwtSettings__Audience`
- `OpenAI__ApiKey`
- `OpenAI__ChatModel`
- `OpenAI__VisionModel`
- `EmailSettings__From`
- `EmailSettings__SmtpServer`
- `EmailSettings__Port`
- `EmailSettings__Username`
- `EmailSettings__Password`
- `StripeSettings__PublishableKey`
- `StripeSettings__SecretKey`
- `StripeSettings__WebhookSecret`
- `PublicAssets__BaseUrl`

### Vercel

The frontend can be deployed from the Angular app in `client/`. The included `client/vercel.ts` config rewrites `/api/*` and `/uploads/*` to your backend.

Set `BACKEND_API_ORIGIN` in Vercel so the frontend knows where to proxy API and uploaded-image requests.

## API Overview

### Public endpoints

- `POST /api/account/register`
- `POST /api/account/login`
- `GET /api/products`
- `GET /api/products/{id}`
- `GET /api/products/filters`
- `GET /api/basket?id={basketId}`
- `POST /api/basket`
- `DELETE /api/basket?id={basketId}`
- `GET /api/donations/time-slots`
- `POST /api/donations/drop-off`
- `POST /api/chat`
- `GET /api/payments/publishable-key`

### Authenticated endpoints

- `POST /api/account/refresh-token`
- `POST /api/orders`
- `GET /api/orders`
- `GET /api/orders/{id}`
- `POST /api/payments/create-payment-intent`
- Profile and user-specific request history endpoints that require a signed-in user flow

### Admin endpoints

- `GET /api/products/admin/submissions`
- `POST /api/products/classify-image`
- `POST /api/products/admin-upload`
- `PATCH /api/products/admin/{id}/status`
- Product edit, delete, and order-status management endpoints

## Build Commands

### Backend

```bash
dotnet build api/Skinet.Api.csproj
dotnet test Skinet.Api.Tests/Skinet.Api.Tests.csproj
```

### Frontend

```bash
cd client
npm run build
```

## Notes

- The seeded catalog is synced from `api/Data/CatalogData.cs` when the API starts.
- Uploaded product images are stored in `api/wwwroot/uploads/products`.
- `main-hall-renovation/` is an older prototype and is not required for the main app.
- Some files still use older names such as `Skinet`, `SnoopyCart`, or `Snoopy Petal`, but the active project in this repo is Grin Closet.
