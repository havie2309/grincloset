document.addEventListener("DOMContentLoaded", () => {
    const dropZoneElement = document.getElementById("dropZone");
    const inputElement = document.getElementById("fileInput");
    const imagePreview = document.getElementById("imagePreview");
    const dropZonePrompt = dropZoneElement.querySelector(".drop-zone__prompt");
    const form = document.getElementById("uploadForm");
    const submitBtn = document.getElementById("submitBtn");
    const statusMessage = document.getElementById("statusMessage");

    // Handle clicking the drop zone
    dropZoneElement.addEventListener("click", () => {
        inputElement.click();
    });

    // Handle drag events
    dropZoneElement.addEventListener("dragover", (e) => {
        e.preventDefault();
        dropZoneElement.classList.add("drop-zone--over");
    });

    ["dragleave", "dragend"].forEach((type) => {
        dropZoneElement.addEventListener(type, (e) => {
            dropZoneElement.classList.remove("drop-zone--over");
        });
    });

    dropZoneElement.addEventListener("drop", (e) => {
        e.preventDefault();
        dropZoneElement.classList.remove("drop-zone--over");

        if (e.dataTransfer.files.length) {
            inputElement.files = e.dataTransfer.files;
            updateThumbnail(e.dataTransfer.files[0]);
        }
    });

    // Handle file input manually
    inputElement.addEventListener("change", (e) => {
        if (inputElement.files.length) {
            updateThumbnail(inputElement.files[0]);
        }
    });

    function updateThumbnail(file) {
        dropZonePrompt.style.display = "none";
        imagePreview.style.display = "block";

        if (file.type.startsWith("image/")) {
            const reader = new FileReader();

            reader.readAsDataURL(file);
            reader.onload = () => {
                imagePreview.style.backgroundImage = `url('${reader.result}')`;
            };
        } else {
            imagePreview.style.backgroundImage = null;
        }
    }

    // Handle form submission
    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        
        submitBtn.disabled = true;
        submitBtn.textContent = "UPLOADING...";
        statusMessage.textContent = "";

        const formData = new FormData(form);

        try {
            const response = await fetch("http://localhost:8000/admin/items/upload/", {
                method: "POST",
                body: formData
            });

            if (response.ok) {
                const result = await response.json();
                statusMessage.className = "status-message success";
                statusMessage.textContent = "Item successfully uploaded AND approved!";
                form.reset();
                dropZonePrompt.style.display = "block";
                imagePreview.style.display = "none";
                imagePreview.style.backgroundImage = "none";
            } else {
                const errorData = await response.json();
                statusMessage.className = "status-message error";
                statusMessage.textContent = `Upload failed: ${errorData.detail || 'Unknown error'}`;
            }
        } catch (error) {
            statusMessage.className = "status-message error";
            statusMessage.textContent = "Network error. Make sure the local server is running.";
        } finally {
            submitBtn.disabled = false;
            submitBtn.textContent = "UPLOAD DIRECTLY TO STORE";
        }
    });
});
