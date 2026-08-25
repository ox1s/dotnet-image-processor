### Project Specification: Serverless Image Processing Pipeline

**1. Project Objective**
Build a local serverless application that accepts user image uploads, stores the original files, and asynchronously generates thumbnails using local Azure emulators.

**2. Tech Stack & Tools**

* **Compute:** Azure Functions (Local via Azure Functions Core Tools)
* **Storage & Messaging:** Azure Blob Storage, Azure Queue Storage (Local via Azurite)
* **Language:** Node.js, Python, or C# (developer's choice)
* **Testing:** Postman or cURL

**3. System Architecture & Workflow**

1. A user sends a POST request with an image file to an HTTP endpoint.
2. The API saves the original image to a Blob Storage container and drops a message into a Queue.
3. A background worker function listens to the Queue, reads the message, fetches the original image, resizes it, and saves it to a different Blob Storage container.

**4. Technical Requirements**

**Phase 1: Infrastructure Setup (Azurite)**

* Ensure Azurite is running locally.
* Initialize two Blob containers: `raw-images` (for originals) and `thumbnails` (for processed images).
* Initialize one Storage Queue: `image-tasks-queue`.

**Phase 2: Upload API (HTTP Trigger Function)**

* **Route:** `POST /api/UploadImage`
* **Input:** Multipart form-data containing an image file (e.g., .jpg or .png).
* **Actions:**
* Generate a unique ID (UUID) for the file name.
* Save the file to the `raw-images` container.
* Construct a JSON message: `{ "blobName": "<generated-file-name.jpg>" }`.
* Send this message to the `image-tasks-queue`.


* **Output:** Return a `202 Accepted` status with a success message.

**Phase 3: Background Worker (Queue Trigger Function)**

* **Trigger:** Listens to `image-tasks-queue`.
* **Input:** Receives the JSON message containing the `blobName`.
* **Actions:**
* Download the corresponding image from the `raw-images` container.
* Resize the image to a fixed width of 200px (maintaining aspect ratio) using an image processing library (e.g., `Sharp` for Node.js, `Pillow` for Python).
* Save the new resized image into the `thumbnails` container with a prefix (e.g., `thumb_<blobName>`).


* **Logging:** Output "Thumbnail generated successfully for [blobName]" to the console.

**5. Definition of Done (Acceptance Criteria)**

* [ ] The project runs entirely locally without an Azure subscription.
* [ ] Hitting the HTTP endpoint successfully stores a file in Azurite.
* [ ] The Queue function triggers automatically upon upload.
* [ ] A resized image appears in the `thumbnails` container within seconds of the upload.

---

Это ТЗ описывает полный цикл разработки небольшого, но архитектурно правильного микросервиса. Какой язык программирования (C#, Python, Node.js) вы планируете использовать для реализации?