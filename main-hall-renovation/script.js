document.addEventListener("DOMContentLoaded", async () => {
    const grid = document.getElementById('productGrid');
    
    // First: Fetch actual validated items from your backend!
    try {
        const response = await fetch("http://localhost:8000/items/");
        if (response.ok) {
            const backendItems = await response.json();
            backendItems.forEach(item => {
                const article = document.createElement('article');
                article.className = 'product-item real-item';
                
                article.innerHTML = `
                    <div class="product-image-container">
                        <img src="http://localhost:8000/${item.image_path}" alt="${item.name}" loading="lazy">
                    </div>
                    <div class="product-code" style="color:#000; font-weight:bold;">${item.name.toUpperCase()}</div>
                    <div class="product-code" style="color:#666; font-size:10px; margin-top:2px;">${item.category.toUpperCase()}</div>
                `;
                article.dataset.id = item.id;
                
                article.addEventListener("click", () => {
                    openModal(item.id);
                });
                
                grid.appendChild(article);
            });
        }
    } catch (e) {
        console.error("Could not load backend items:", e);
    }

    // Second: Load the beautiful dummy placeholders to keep the grid looking full
    const imagePool = [
        'assets/jacket.png',
        'assets/jacket.png',
        'assets/jacket.png',
        'assets/boots.png',
        'assets/sunglasses.png',
        'assets/sunglasses.png',
        'assets/jacket.png',
        'assets/boots.png',
    ];

    const prefixes = ['PK', 'JC', 'SL', 'BL', 'SG', 'WD', 'CT', 'BG'];

    const products = Array.from({ length: 12 }).map((_, i) => {
        const prefix = prefixes[Math.floor(Math.random() * prefixes.length)];
        const num = String(Math.floor(Math.random() * 20)).padStart(2, '0');
        const randomImage = imagePool[Math.floor(Math.random() * imagePool.length)];
        
        return {
            code: `${prefix}-${num}`,
            image: randomImage
        };
    });

    products.forEach(prod => {
        const article = document.createElement('article');
        article.className = 'product-item';
        
        article.innerHTML = `
            <div class="product-image-container">
                <img src="${prod.image}" alt="${prod.code}" loading="lazy">
            </div>
            <div class="product-code">${prod.code}</div>
        `;
        
        article.addEventListener("click", () => {
            alert("This is a placeholder item. Try clicking an actual uploaded product!");
        });
        
        grid.appendChild(article);
    });

    // --- Modal Logic ---
    const modal = document.getElementById("reservationModal");
    const closeBtn = document.querySelector(".close-btn");
    const resForm = document.getElementById("reservationForm");
    const resItemIdInput = document.getElementById("reserveItemId");
    const resSubmitBtn = document.getElementById("reserveSubmitBtn");
    const resStatusMsg = document.getElementById("reserveStatusMessage");

    function openModal(itemId) {
        modal.style.display = "block";
        resItemIdInput.value = itemId;
        resStatusMsg.textContent = "";
        resStatusMsg.className = "status-message";
    }

    closeBtn.onclick = function() {
        modal.style.display = "none";
    }

    window.onclick = function(event) {
        if (event.target == modal) {
            modal.style.display = "none";
        }
    }

    resForm.addEventListener("submit", async (e) => {
        e.preventDefault();
        
        const itemId = resItemIdInput.value;
        const submitFormData = new FormData(resForm);

        resSubmitBtn.disabled = true;
        resSubmitBtn.textContent = "RESERVING...";

        try {
            const res = await fetch(`http://localhost:8000/items/${itemId}/reserve`, {
                method: "POST",
                body: submitFormData
            });

            if (res.ok) {
                resStatusMsg.className = "status-message success";
                resStatusMsg.textContent = "Reservation Confirmed!";
                
                // Dynamically remove item from grid
                const itemNode = document.querySelector(`.real-item[data-id="${itemId}"]`);
                if (itemNode) {
                    itemNode.remove();
                }

                setTimeout(() => {
                    modal.style.display = "none";
                    resForm.reset();
                    resSubmitBtn.disabled = false;
                    resSubmitBtn.textContent = "CONFIRM RESERVATION";
                }, 2000);
            } else {
                const data = await res.json();
                resStatusMsg.className = "status-message error";
                resStatusMsg.textContent = `Error: ${data.detail}`;
                resSubmitBtn.disabled = false;
                resSubmitBtn.textContent = "CONFIRM RESERVATION";
            }
        } catch (err) {
            resStatusMsg.className = "status-message error";
            resStatusMsg.textContent = "Failed to communicate with server.";
            resSubmitBtn.disabled = false;
            resSubmitBtn.textContent = "CONFIRM RESERVATION";
        }
    });

});
