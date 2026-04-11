import sys, os
sys.path.insert(0, os.path.dirname(__file__))

from fastapi.testclient import TestClient
from main import app

client = TestClient(app)

import io

def test_workflow():
    print("1. Creating a new item...")
    
    dummy_image = io.BytesIO(b"dummy image content")
    dummy_image.name = "test_image.jpg"
    
    response = client.post(
        "/items/", 
        data={"name": "Yeezy Jacket", "category": "clothes", "description": "Black winter jacket"},
        files={"image": ("test_image.jpg", dummy_image, "image/jpeg")}
    )
    assert response.status_code == 200, response.text
    item = response.json()
    print("Created Item:", item)
    assert item["is_approved"] == False
    item_id = item["id"]

    print("\n2. Checking approved items (should be empty)...")
    response_approved = client.get("/items/")
    assert response_approved.status_code == 200
    approved_items = response_approved.json()
    print("Approved items:", approved_items)
    
    # Check if item in approved items list
    assert not any(i["id"] == item_id for i in approved_items)

    print("\n3. Checking admin items (should contain unapproved item)...")
    response_all = client.get("/admin/items/")
    assert response_all.status_code == 200
    all_items = response_all.json()
    print("All items:", all_items)
    assert any(i["id"] == item_id for i in all_items)

    print("\n4. Approving the item...")
    response_approve = client.patch(f"/admin/items/{item_id}/approve")
    assert response_approve.status_code == 200
    approved_item = response_approve.json()
    print("Approved Item Response:", approved_item)
    assert approved_item["is_approved"] == True

    print("\n5. Checking approved items again (should contain the item now)...")
    response_approved_final = client.get("/items/")
    assert response_approved_final.status_code == 200
    final_items = response_approved_final.json()
    print("Final Approved items:", final_items)
    assert any(i["id"] == item_id for i in final_items)

    print("\nSUCCESS! All endpoints working as expected.")

if __name__ == "__main__":
    test_workflow()
