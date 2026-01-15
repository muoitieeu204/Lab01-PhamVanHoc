# cURL Testing Commands

## Category API

### Create Category
```bash
curl -X POST "https://localhost:7234/api/category" \
  -H "Content-Type: application/json" \
  -d '{
    "categoryName": "Technology",
    "categoryDescription": "Technology news and updates",
    "parentCategoryID": 0,
    "isActive": true
  }' \
  -k
```

### Get All Categories
```bash
curl -X GET "https://localhost:7234/api/category" -k
```

### Get Category by ID
```bash
curl -X GET "https://localhost:7234/api/category/1" -k
```

### Update Category
```bash
curl -X PUT "https://localhost:7234/api/category/1" \
  -H "Content-Type: application/json" \
  -d '{
    "categoryID": 1,
    "categoryName": "Technology Updated",
    "categoryDescription": "Updated description",
    "parentCategoryID": 0,
    "isActive": true
  }' \
  -k
```

### Delete Category
```bash
curl -X DELETE "https://localhost:7234/api/category/1" -k
```

## System Account API

### Create System Account
```bash
curl -X POST "https://localhost:7234/api/systemaccount" \
  -H "Content-Type: application/json" \
  -d '{
    "accountName": "John Doe",
    "email": "john.doe@example.com",
    "role": 1,
 "accountPassword": "Password123!"
  }' \
  -k
```

### Get All System Accounts
```bash
curl -X GET "https://localhost:7234/api/systemaccount" -k
```

### Get System Account by ID
```bash
curl -X GET "https://localhost:7234/api/systemaccount/1" -k
```

### Update System Account
```bash
curl -X PUT "https://localhost:7234/api/systemaccount/1" \
  -H "Content-Type: application/json" \
  -d '{
    "accountID": 1,
    "accountName": "John Doe Updated",
    "email": "john.updated@example.com",
    "role": 2,
    "accountPassword": "NewPassword123!"
  }' \
  -k
```

### Delete System Account
```bash
curl -X DELETE "https://localhost:7234/api/systemaccount/1" -k
```

## News Article API

### Create News Article
```bash
curl -X POST "https://localhost:7234/api/newsarticle" \
  -H "Content-Type: application/json" \
  -d '{
    "newsTitle": "Breaking Tech News",
    "headLine": "Major Technology Breakthrough",
    "newsContent": "This is the detailed content of the news article...",
    "newsSource": "Tech Daily",
    "categoryID": 1,
    "newsStatus": true,
    "createdById": 1
  }' \
  -k
```

### Get Active News Articles
```bash
curl -X GET "https://localhost:7234/api/newsarticle?status=true" -k
```

### Get News Article by ID
```bash
curl -X GET "https://localhost:7234/api/newsarticle/1" -k
```

### Search News Articles (all parameters optional)
```bash
# Search by title
curl -X GET "https://localhost:7234/api/newsarticle/search?title=tech" -k

# Search by category
curl -X GET "https://localhost:7234/api/newsarticle/search?categoryId=1" -k

# Search by status
curl -X GET "https://localhost:7234/api/newsarticle/search?isActive=true" -k

# Combined search
curl -X GET "https://localhost:7234/api/newsarticle/search?title=tech&categoryId=1&isActive=true" -k
```

### Get Articles by Staff
```bash
curl -X GET "https://localhost:7234/api/newsarticle/staff/1" -k
```

### Generate Report
```bash
curl -X GET "https://localhost:7234/api/newsarticle/report?startDate=2024-01-01&endDate=2024-12-31" -k
```

### Update News Article
```bash
curl -X PUT "https://localhost:7234/api/newsarticle/1" \
  -H "Content-Type: application/json" \
  -d '{
    "newsArticleID": 1,
    "newsTitle": "Updated Breaking Tech News",
    "headLine": "Updated Major Technology Breakthrough",
    "newsContent": "Updated detailed content...",
    "newsSource": "Tech Daily Updated",
    "categoryID": 1,
    "newsStatus": true,
    "updatedById": 1
  }' \
  -k
```

### Delete News Article
```bash
curl -X DELETE "https://localhost:7234/api/newsarticle/1" -k
```

## PowerShell Commands (Windows)

If you prefer PowerShell on Windows:

### Create Category (PowerShell)
```powershell
$body = @{
    categoryName = "Technology"
    categoryDescription = "Technology news"
    parentCategoryID = 0
    isActive = $true
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7234/api/category" `
    -Method Post `
-ContentType "application/json" `
    -Body $body `
    -SkipCertificateCheck
```

### Create System Account (PowerShell)
```powershell
$body = @{
    accountName = "John Doe"
    email = "john.doe@example.com"
    role = 1
    accountPassword = "Password123!"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7234/api/systemaccount" `
    -Method Post `
    -ContentType "application/json" `
    -Body $body `
    -SkipCertificateCheck
```

### Create News Article (PowerShell)
```powershell
$body = @{
    newsTitle = "Breaking Tech News"
    headLine = "Major Technology Breakthrough"
    newsContent = "Detailed content..."
    newsSource = "Tech Daily"
    categoryID = 1
    newsStatus = $true
    createdById = 1
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7234/api/newsarticle" `
    -Method Post `
  -ContentType "application/json" `
-Body $body `
  -SkipCertificateCheck
```

## Notes

- `-k` flag in curl skips SSL certificate validation (for development only)
- `-SkipCertificateCheck` in PowerShell does the same
- Replace `https://localhost:7234` with your actual API URL if different
- Ensure your API is running before testing
- Test in order: Category ? Account ? News Article (due to dependencies)
