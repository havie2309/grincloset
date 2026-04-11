# Clothing Donation & Reservation API

A backend API and frontend web app for managing clothing donations. Users can submit items for review, admins can approve or directly upload items, and visitors can reserve available pieces — all with automated email notifications throughout.

---

## What This Does

- **Users** submit clothing donations via a web form (photo, name, category, size, description, email)
- **Admins** review pending submissions and approve them — or upload items directly without review
- **Visitors** browse the live store and reserve items with a single click
- **Automated emails** notify everyone at each step of the process

---

## Project Structure

```
api/                  ← Backend (this folder — self-contained)
  main.py             ← All API routes
  models.py           ← Database table definitions
  schemas.py          ← Request/response shapes
  database.py         ← SQLite connection
  requirements.txt    ← Python dependencies
  test_api.py         ← Automated endpoint tests

index.html            ← Public store page (shows live items)
upload.html           ← User submission portal
admin.html            ← Admin approval queue
admin_upload.html     ← Admin fast-track upload
script.js             ← Store page logic
upload.js             ← Upload form logic
admin.js              ← Admin queue logic
admin_upload.js       ← Admin upload logic
styles.css            ← Shared styling
```

> The `api/` folder is **fully self-contained** — you can share just that folder and others can run the backend independently.

---

## Requirements

- Python 3.9+
- A Gmail account with an [App Password](https://myaccount.google.com/apppasswords) set up  
  *(requires 2-Step Verification — takes ~2 minutes)*

---

## Setup

### 1. Get the project

```bash
git clone <repo-url>
cd main-hall-renovation
```

Or just unzip the folder if someone sent it to you directly.

### 2. Create a virtual environment

```bash
python3 -m venv venv
source venv/bin/activate     # Mac / Linux
# OR
venv\Scripts\activate        # Windows
```

### 3. Install dependencies

```bash
cd api
pip install -r requirements.txt
```

### 4. Get a Gmail App Password

1. Go to [myaccount.google.com/apppasswords](https://myaccount.google.com/apppasswords)
2. Sign in and enable 2-Step Verification if not already done
3. Create a new App Password (name it anything, e.g. "clothing-api")
4. Copy the 16-character password it gives you

### 5. Run the server

From inside the `api/` folder:

```bash
# Mac / Linux
SMTP_EMAIL="you@gmail.com" SMTP_PASSWORD="your_16char_app_password" ADMIN_EMAIL="admin@example.com" uvicorn main:app --reload

# Windows (Command Prompt)
set SMTP_EMAIL=you@gmail.com && set SMTP_PASSWORD=your_16char_app_password && set ADMIN_EMAIL=admin@example.com && uvicorn main:app --reload
```


The API is now live at: **http://localhost:8000**  
Interactive API explorer: **http://localhost:8000/docs**

### 6. Open the frontend

Open `index.html` directly in your browser — no extra server needed.

---

## Pages

| Page | File | Who Uses It |
|---|---|---|
| Store | `index.html` | Everyone — browse & reserve items |
| Submit | `upload.html` | Users — donate a clothing item |
| Admin Queue | `admin.html` | Admin — review & approve pending submissions |
| Admin Upload | `admin_upload.html` | Admin — upload items directly to the live store |

---

## Item Fields

When submitting or uploading, items include:

| Field | Required | Notes |
|---|---|---|
| Name | ✅ | e.g. "Blue Denim Jacket" |
| Category | ✅ | Dropdown (Tops, Bottoms, Outerwear, etc.) |
| Size | ✅ | XS / S / M / L / XL / XXL / One Size |
| Description | No | Optional details |
| Image | ✅ | Photo of the item |
| Email | No | User's email for notifications |

---

## API Endpoints

### Public

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/items/` | List all live (approved + unreserved) items |
| `GET` | `/items/{id}` | Get a single item's details |
| `POST` | `/items/` | Submit a new item for admin review |
| `POST` | `/items/{id}/reserve` | Reserve an item (requires email in form body) |
| `DELETE` | `/items/{id}/reserve` | Cancel a reservation |

### Admin

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/admin/items/` | List all items including pending |
| `POST` | `/admin/items/upload/` | Upload an item directly (auto-approved, live instantly) |
| `PATCH` | `/admin/items/{id}/approve` | Approve a pending submission |
| `PATCH` | `/admin/items/{id}` | Edit item name, category, size, or description |
| `DELETE` | `/admin/items/{id}` | Permanently delete an item |

---

## Email Notifications

Emails are sent automatically at each stage:

| Trigger | Who Gets Emailed |
|---|---|
| User submits an item | Admin gets a new upload alert |
| User submits with their email | User gets a submission confirmation |
| Admin approves an item | User gets an approval notification |
| User reserves an item | User gets a reservation confirmation |

> If `SMTP_EMAIL` or `SMTP_PASSWORD` are not set, the server still runs — emails are just skipped silently.

---

## Testing

Run the automated test suite from inside the `api/` folder:

```bash
python test_api.py
```

This walks through creating, approving, and verifying an item end-to-end.

---

## Notes

- `items.db` and `uploads/` are **created automatically** on first run — do not need to be included when sharing
- All uploaded images are stored locally in `api/uploads/`
- The frontend pages expect the API to be running on `http://localhost:8000`
