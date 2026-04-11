from pydantic import BaseModel
from typing import Optional

class ItemBase(BaseModel):
    name: str
    category: str
    description: Optional[str] = None
    size: Optional[str] = None
    user_email: Optional[str] = None
    image_path: Optional[str] = None

class ItemCreate(ItemBase):
    pass

class Item(ItemBase):
    id: int
    is_approved: bool
    is_reserved: bool

    class Config:
        from_attributes = True

class ItemUpdate(BaseModel):
    is_approved: bool

class ItemEdit(BaseModel):
    name: Optional[str] = None
    category: Optional[str] = None
    description: Optional[str] = None
    size: Optional[str] = None
