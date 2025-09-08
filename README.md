# Azure File Upload POC

This project demonstrates a simple file upload flow using Azure services:
- **.NET API** hosted in Azure App Service
- **Static Website** hosted in Azure Storage (Blob Static Website)
- Uploaded files are stored in Azure Blob Storage under the `uploads` container.

## ✅ Architecture

1. Static HTML form →  
   Hosted in Azure Storage Static Website.

2. .NET API →  
   Hosted in Azure App Service → Handles file upload → Uploads to Blob Storage.

## 🚀 How To Run Locally

1. Clone this repo:
    ```bash
    git clone https://github.com/Souvik-2412/az900-azure-file-upload-poc.git
    ```

2. Navigate to API:
    ```bash
    cd az900-azure-file-upload-poc/api
    dotnet run
    ```

3. Open `static-website/upload.html` in browser and point API URL to local server or deployed App Service URL.

## 🌐 Live URLs

- Upload Page:  
  `https://az900pocstorage001.z13.web.core.windows.net/upload.html`

- API URL:  
  `https://az900poc-api.azurewebsites.net`

---

⚡ Built for learning AZ-900 basics and practical Azure usage.