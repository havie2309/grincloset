from sqlalchemy import Boolean, Column, Integer, String
from database import Base

class Item(Base):
    __tablename__ = "items"

    id = Column(Integer, primary_key=True, index=True)
    name = Column(String, index=True)
    category = Column(String, index=True)
    description = Column(String, nullable=True)
    size = Column(String, nullable=True)
    user_email = Column(String, nullable=True)
    image_path = Column(String, nullable=True)
    is_approved = Column(Boolean, default=False)
    is_reserved = Column(Boolean, default=False)
