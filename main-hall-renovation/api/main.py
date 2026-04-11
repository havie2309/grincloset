from fastapi import FastAPI, Depends, HTTPException, File, UploadFile, Form, BackgroundTasks
from fastapi.middleware.cors import CORSMiddleware
from fastapi.staticfiles import StaticFiles
from fastapi.responses import HTMLResponse
from sqlalchemy.orm import Session
from typing import List, Optional
import os
import uuid

import smtplib
from email.message import EmailMessage

def send_admin_email(item_name: str, category: str, image_path: str):
    receiver_email = os.environ.get("ADMIN_EMAIL", "")
    if not receiver_email:
        print("Warning: ADMIN_EMAIL not set, skipping admin notification.")
        return
    print(f"Attempting to send real email to {receiver_email}: New '{category}' item uploaded - {item_name}.")

    # Configure your sender details via environment variables
    # For Gmail, you will need to use an "App Password" instead of your normal password
    sender_email = os.environ.get("SMTP_EMAIL")
    sender_password = os.environ.get("SMTP_PASSWORD")

    if not sender_email or not sender_password:
        print("Warning: Real email aborted. SMTP_EMAIL or SMTP_PASSWORD environment variables are missing.")
        return

    try:
        msg = EmailMessage()
        msg.set_content(f"A new item has been uploaded!\n\nName: {item_name}\nCategory: {category}\nImage Path: {image_path}")

        msg['Subject'] = f"New Upload Notification: {item_name}"
        msg['From'] = sender_email
        msg['To'] = receiver_email

        # Connects to Gmail's SMTP server by default
        with smtplib.SMTP_SSL('smtp.gmail.com', 465) as server:
            server.login(sender_email, sender_password)
            server.send_message(msg)
            
        print("Email successfully sent to inbox!")
    except Exception as e:
        print(f"Error while sending email: {e}")

def send_user_confirmation(user_email: str, item_name: str):
    print(f"Attempting to send confirmation email to {user_email} for item {item_name}.")

    sender_email = os.environ.get("SMTP_EMAIL")
    sender_password = os.environ.get("SMTP_PASSWORD")

    if not sender_email or not sender_password:
        return

    try:
        msg = EmailMessage()
        msg.set_content(f"Thank you for your submission!\n\nWe have successfully received your item: {item_name}.\nOur team will review it shortly.")
        msg['Subject'] = f"Submission Received: {item_name}"
        msg['From'] = sender_email
        msg['To'] = user_email

        with smtplib.SMTP_SSL('smtp.gmail.com', 465) as server:
            server.login(sender_email, sender_password)
            server.send_message(msg)
            
        print(f"Confirmation email sent to {user_email}!")
    except Exception as e:
        print(f"Error sending confirmation email: {e}")

def send_validation_email(user_email: str, item_name: str):
    print(f"Attempting to send validation email to {user_email} for item {item_name}.")

    sender_email = os.environ.get("SMTP_EMAIL")
    sender_password = os.environ.get("SMTP_PASSWORD")

    if not sender_email or not sender_password:
        return

    try:
        msg = EmailMessage()
        msg.set_content(f"Great news!\n\nYour recent submission '{item_name}' has been reviewed and officially approved by our admins. It is now live!")
        msg['Subject'] = f"Item Approved: {item_name}"
        msg['From'] = sender_email
        msg['To'] = user_email

        with smtplib.SMTP_SSL('smtp.gmail.com', 465) as server:
            server.login(sender_email, sender_password)
            server.send_message(msg)
            
        print(f"Validation email sent to {user_email}!")
    except Exception as e:
        print(f"Error sending validation email: {e}")

def send_reservation_confirmation(user_email: str, item_name: str):
    print(f"Attempting to send reservation email to {user_email} for item {item_name}.")
    
    sender_email = os.environ.get("SMTP_EMAIL")
    sender_password = os.environ.get("SMTP_PASSWORD")
    
    if not sender_email or not sender_password:
        return
        
    try:
        msg = EmailMessage()
        msg.set_content(f"Success!\n\nYou have successfully reserved the custom piece '{item_name}'.\nPlease expect a follow-up email from our team regarding shipping!")
        msg['Subject'] = f"Reservation Confirmed: {item_name}"
        msg['From'] = sender_email
        msg['To'] = user_email

        with smtplib.SMTP_SSL('smtp.gmail.com', 465) as server:
            server.login(sender_email, sender_password)
            server.send_message(msg)
            
        print(f"Reservation email sent to {user_email}!")
    except Exception as e:
        print(f"Error sending reservation email: {e}")

import models, schemas
from database import engine, get_db

models.Base.metadata.create_all(bind=engine)

app = FastAPI(title="Upload Items API")

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# Ensure uploads directory exists
os.makedirs("uploads", exist_ok=True)
# Serve the uploads directory to be able to view images
app.mount("/uploads", StaticFiles(directory="uploads"), name="uploads")

@app.post("/items/", response_model=schemas.Item)
def create_item(
    name: str = Form(...),
    category: str = Form(...),
    description: Optional[str] = Form(None),
    size: Optional[str] = Form(None),
    user_email: Optional[str] = Form(None),
    image: UploadFile = File(...),
    background_tasks: BackgroundTasks = BackgroundTasks(),
    db: Session = Depends(get_db)
):
    # Save the image
    file_ext = image.filename.split(".")[-1]
    unique_filename = f"{uuid.uuid4()}.{file_ext}"
    image_path = f"uploads/{unique_filename}"
    
    with open(image_path, "wb") as buffer:
        buffer.write(image.file.read())

    # Create the item in database
    db_item = models.Item(
        name=name,
        category=category,
        description=description,
        size=size,
        user_email=user_email,
        image_path=image_path,
        is_approved=False,
        is_reserved=False
    )
    db.add(db_item)
    db.commit()
    db.refresh(db_item)
    # Send email notification for every item uploaded
    background_tasks.add_task(send_admin_email, name, category, image_path)
    
    if user_email:
        background_tasks.add_task(send_user_confirmation, user_email, name)
        
    return db_item

@app.post("/admin/items/upload/", response_model=schemas.Item)
def admin_create_item(
    name: str = Form(...),
    category: str = Form(...),
    description: Optional[str] = Form(None),
    size: Optional[str] = Form(None),
    image: UploadFile = File(...),
    db: Session = Depends(get_db)
):
    # Save the image
    file_ext = image.filename.split(".")[-1]
    unique_filename = f"{uuid.uuid4()}.{file_ext}"
    image_path = f"uploads/{unique_filename}"
    
    with open(image_path, "wb") as buffer:
        buffer.write(image.file.read())

    # Create the item in database already approved
    db_item = models.Item(
        name=name,
        category=category,
        description=description,
        size=size,
        user_email="admin",
        image_path=image_path,
        is_approved=True,
        is_reserved=False
    )
    db.add(db_item)
    db.commit()
    db.refresh(db_item)
    return db_item

@app.get("/items/", response_model=List[schemas.Item])
def read_approved_items(skip: int = 0, limit: int = 100, db: Session = Depends(get_db)):
    items = db.query(models.Item).filter(models.Item.is_approved == True).filter(models.Item.is_reserved != True).offset(skip).limit(limit).all()
    return items

@app.post("/items/{item_id}/reserve", response_model=schemas.Item)
def reserve_item(
    item_id: int, 
    user_email: str = Form(...),
    background_tasks: BackgroundTasks = BackgroundTasks(),
    db: Session = Depends(get_db)
):
    db_item = db.query(models.Item).filter(models.Item.id == item_id).first()
    if db_item is None:
        raise HTTPException(status_code=404, detail="Item not found")
        
    if db_item.is_reserved:
        raise HTTPException(status_code=400, detail="Item already reserved")
        
    db_item.is_reserved = True
    db.commit()
    db.refresh(db_item)
    
    background_tasks.add_task(send_reservation_confirmation, user_email, db_item.name)
    return db_item

@app.get("/admin/items/", response_model=List[schemas.Item])
def read_all_items(skip: int = 0, limit: int = 100, db: Session = Depends(get_db)):
    items = db.query(models.Item).offset(skip).limit(limit).all()
    return items

@app.patch("/admin/items/{item_id}/approve", response_model=schemas.Item)
def approve_item(item_id: int, background_tasks: BackgroundTasks, db: Session = Depends(get_db)):
    db_item = db.query(models.Item).filter(models.Item.id == item_id).first()
    if db_item is None:
        raise HTTPException(status_code=404, detail="Item not found")
    
    db_item.is_approved = True
    db.commit()
    db.refresh(db_item)
    
    if db_item.user_email:
        background_tasks.add_task(send_validation_email, db_item.user_email, db_item.name)
        
    return db_item

@app.get("/items/{item_id}", response_model=schemas.Item)
def get_item(item_id: int, db: Session = Depends(get_db)):
    db_item = db.query(models.Item).filter(models.Item.id == item_id).first()
    if db_item is None:
        raise HTTPException(status_code=404, detail="Item not found")
    return db_item

@app.delete("/admin/items/{item_id}", status_code=204)
def delete_item(item_id: int, db: Session = Depends(get_db)):
    db_item = db.query(models.Item).filter(models.Item.id == item_id).first()
    if db_item is None:
        raise HTTPException(status_code=404, detail="Item not found")
    db.delete(db_item)
    db.commit()

@app.patch("/admin/items/{item_id}", response_model=schemas.Item)
def edit_item(item_id: int, updates: schemas.ItemEdit, db: Session = Depends(get_db)):
    db_item = db.query(models.Item).filter(models.Item.id == item_id).first()
    if db_item is None:
        raise HTTPException(status_code=404, detail="Item not found")
    if updates.name is not None:
        db_item.name = updates.name
    if updates.category is not None:
        db_item.category = updates.category
    if updates.description is not None:
        db_item.description = updates.description
    db.commit()
    db.refresh(db_item)
    return db_item

@app.delete("/items/{item_id}/reserve", response_model=schemas.Item)
def cancel_reservation(item_id: int, db: Session = Depends(get_db)):
    db_item = db.query(models.Item).filter(models.Item.id == item_id).first()
    if db_item is None:
        raise HTTPException(status_code=404, detail="Item not found")
    if not db_item.is_reserved:
        raise HTTPException(status_code=400, detail="Item is not reserved")
    db_item.is_reserved = False
    db.commit()
    db.refresh(db_item)
    return db_item

@app.get("/gallery/", response_class=HTMLResponse)
def display_images(db: Session = Depends(get_db)):
    items = db.query(models.Item).filter(models.Item.image_path.isnot(None)).all()
    
    html_content = """
    <html>
        <head>
            <title>Image Gallery</title>
            <style>
                body { font-family: sans-serif; padding: 20px; }
                .gallery { display: flex; flex-wrap: wrap; gap: 20px; }
                .card { border: 1px solid #ddd; padding: 10px; border-radius: 8px; text-align: center; background: #f9f9f9; }
                .card img { max-width: 250px; max-height: 250px; border-radius: 4px; display: block; margin-bottom: 10px; }
            </style>
        </head>
        <body>
            <h1>Uploaded Images Gallery</h1>
            <div class="gallery">
    """
    
    for item in items:
        # Ignore empty or strictly non-image file extensions roughly
        if not item.image_path.endswith('.txt'):
            img_url = f"/{item.image_path}"
            status = "Approved" if item.is_approved else "Pending"
            html_content += f"""
                <div class="card">
                    <img src="{img_url}" alt="{item.name}">
                    <strong>{item.name}</strong>
                    <p style="margin:5px 0; color:#555;">{item.category}</p>
                    <small>Status: {status}</small>
                </div>
            """
            
    html_content += """
            </div>
        </body>
    </html>
    """
    return HTMLResponse(content=html_content, status_code=200)
