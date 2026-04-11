document.addEventListener("DOMContentLoaded", async () => {
    const tableBody = document.getElementById("adminTableBody");

    // Fetch unapproved items (the endpoint actually returns all, but we can filter or just show them)
    try {
        const response = await fetch("http://localhost:8000/admin/items/");
        if (!response.ok) throw new Error("Failed to fetch items");
        const items = await response.json();

        const pendingItems = items.filter(item => !item.is_approved);

        if (pendingItems.length === 0) {
            tableBody.innerHTML = `<div style="text-align:center; padding:40px; color:#666;">No pending approvals!</div>`;
            return;
        }

        tableBody.innerHTML = "";
        pendingItems.forEach(item => {
            const row = document.createElement("div");
            row.className = "admin-row";
            
            const imageHtml = item.image_path ? `<img src="http://localhost:8000/${item.image_path}" class="admin-thumbnail">` : '<div class="admin-thumbnail no-img">NO IMG</div>';
            
            row.innerHTML = `
                <div class="col img-col">
                    ${imageHtml}
                </div>
                <div class="col info-col">
                    <strong>${item.name}</strong>
                    <div style="color: #666; margin-top: 4px; font-size: 10px;">CATEGORY: ${item.category}</div>
                    <div style="color: #666; margin-top: 4px; font-size: 10px;">USER: ${item.user_email || 'N/A'}</div>
                    <p style="margin-top: 8px;">${item.description || ''}</p>
                </div>
                <div class="col action-col">
                    <button class="approve-btn" data-id="${item.id}">APPROVE</button>
                    <div class="approved-text" id="status-${item.id}" style="display: none; color: #28a745; font-weight: bold;">APPROVED!</div>
                </div>
            `;
            
            tableBody.appendChild(row);
        });

        // Add event listeners for approve buttons
        document.querySelectorAll(".approve-btn").forEach(btn => {
            btn.addEventListener("click", async (e) => {
                const itemId = e.target.getAttribute("data-id");
                e.target.disabled = true;
                e.target.textContent = "APPROVING...";

                try {
                    const approveRes = await fetch(`http://localhost:8000/admin/items/${itemId}/approve`, {
                        method: "PATCH"
                    });
                    
                    if (approveRes.ok) {
                        e.target.style.display = "none";
                        document.getElementById(`status-${itemId}`).style.display = "block";
                    } else {
                        e.target.disabled = false;
                        e.target.textContent = "APPROVE";
                        alert("Failed to approve item.");
                    }
                } catch (error) {
                    alert("Network error.");
                    e.target.disabled = false;
                    e.target.textContent = "APPROVE";
                }
            });
        });

    } catch (error) {
        tableBody.innerHTML = `<div style="text-align:center; padding:40px; color:#dc3545;">Failed to load items.</div>`;
    }
});
