# API Documentation

Comprehensive documentation for the FeedbackSpark REST API.

## 📋 Table of Contents

- [Overview](#overview)
- [Authentication](#authentication)
- [Base URL and Versioning](#base-url-and-versioning)
- [Request/Response Format](#requestresponse-format)
- [Error Handling](#error-handling)
- [Rate Limiting](#rate-limiting)
- [Authentication Endpoints](#authentication-endpoints)
- [Forms Endpoints](#forms-endpoints)
- [Feedback Endpoints](#feedback-endpoints)
- [User Management](#user-management)
- [Status Codes](#status-codes)
- [Examples](#examples)

## 🎯 Overview

The FeedbackSpark API is a RESTful web service that enables:
- User authentication and authorization
- Feedback form management
- Feedback collection and retrieval
- Real-time analytics and reporting

### API Features
- **RESTful Design**: Standard HTTP methods and status codes
- **JSON Format**: All requests and responses use JSON
- **JWT Authentication**: Secure token-based authentication
- **CORS Enabled**: Cross-origin requests supported
- **OpenAPI/Swagger**: Interactive documentation available
- **Rate Limiting**: Protection against abuse
- **Validation**: Comprehensive input validation

## 🔐 Authentication

### JWT Bearer Token

The API uses JWT (JSON Web Token) for authentication. Include the token in the Authorization header:

```http
Authorization: Bearer <your-jwt-token>
```

### Token Lifecycle
- **Expiration**: Tokens expire after 7 days by default
- **Refresh**: Currently, users must re-authenticate when tokens expire
- **Scope**: Tokens provide access to user-specific resources

### Public Endpoints
Some endpoints don't require authentication:
- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/auth/forgot-password`
- `GET /api/forms/p/{publicId}` (public form access)
- `POST /api/feedback/submit/{publicId}` (feedback submission)

## 🌐 Base URL and Versioning

### Base URL
```
Development: http://localhost:5000/api
Production:  https://api.yourdomain.com/api
```

### API Versioning
Currently using URL path versioning:
```
/api/v1/...  (future versioning)
/api/...     (current default)
```

### Content Type
All requests must include:
```http
Content-Type: application/json
```

## 📝 Request/Response Format

### Request Format
```json
{
  "property": "value",
  "nestedObject": {
    "property": "value"
  },
  "array": ["item1", "item2"]
}
```

### Response Format
```json
{
  "data": {
    "id": "guid",
    "property": "value"
  },
  "success": true,
  "message": "Operation completed successfully"
}
```

### Error Response Format
```json
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Validation failed",
    "details": [
      {
        "field": "email",
        "message": "Email is required"
      }
    ]
  },
  "success": false
}
```

## ❌ Error Handling

### Error Response Structure
```json
{
  "error": {
    "code": "ERROR_CODE",
    "message": "Human-readable error message",
    "details": "Additional error details (optional)"
  },
  "success": false,
  "timestamp": "2023-12-01T10:30:00Z"
}
```

### Common Error Codes
- `VALIDATION_ERROR`: Input validation failed
- `AUTHENTICATION_REQUIRED`: Missing or invalid authentication
- `AUTHORIZATION_FAILED`: Insufficient permissions
- `RESOURCE_NOT_FOUND`: Requested resource doesn't exist
- `RATE_LIMIT_EXCEEDED`: Too many requests
- `INTERNAL_SERVER_ERROR`: Server-side error

## 🚦 Rate Limiting

### Limits
- **Authenticated requests**: 1000 requests per hour per user
- **Public feedback submission**: 10 requests per minute per IP
- **Authentication attempts**: 5 attempts per 15 minutes per IP

### Rate Limit Headers
```http
X-RateLimit-Limit: 1000
X-RateLimit-Remaining: 999
X-RateLimit-Reset: 1638360000
```

## 🔑 Authentication Endpoints

### Register User

**POST** `/api/auth/register`

Register a new user account.

#### Request Body
```json
{
  "email": "user@example.com",
  "password": "securePassword123"
}
```

#### Response (201 Created)
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "user@example.com",
  "planType": "Free",
  "expiresAt": "2023-12-08T10:30:00Z"
}
```

#### Validation Rules
- **email**: Valid email format, unique
- **password**: Minimum 8 characters

---

### Login User

**POST** `/api/auth/login`

Authenticate user and receive JWT token.

#### Request Body
```json
{
  "email": "user@example.com",
  "password": "securePassword123"
}
```

#### Response (200 OK)
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "user@example.com",
  "planType": "Free",
  "expiresAt": "2023-12-08T10:30:00Z"
}
```

#### Error Response (401 Unauthorized)
```json
{
  "error": {
    "code": "AUTHENTICATION_FAILED",
    "message": "Invalid email or password"
  },
  "success": false
}
```

---

### Forgot Password

**POST** `/api/auth/forgot-password`

Request password reset email.

#### Request Body
```json
{
  "email": "user@example.com"
}
```

#### Response (200 OK)
```json
{
  "message": "If an account with that email exists, a password reset link has been sent."
}
```

---

### Reset Password

**POST** `/api/auth/reset-password`

Reset password using reset token.

#### Request Body
```json
{
  "token": "reset-token-from-email",
  "newPassword": "newSecurePassword123"
}
```

#### Response (200 OK)
```json
{
  "message": "Password has been reset successfully"
}
```

## 📋 Forms Endpoints

### Create Form

**POST** `/api/forms`

Create a new feedback form.

**Authentication Required**

#### Request Body
```json
{
  "title": "Customer Satisfaction Survey",
  "description": "Help us improve our service",
  "settings": {
    "requireEmail": false,
    "allowAnonymous": true,
    "thankYouMessage": "Thank you for your feedback!",
    "showRating": true,
    "ratingLabel": "How would you rate your experience?",
    "showMessage": true,
    "messageLabel": "Tell us more about your experience",
    "submitButtonText": "Submit Feedback"
  }
}
```

#### Response (201 Created)
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "title": "Customer Satisfaction Survey",
  "description": "Help us improve our service",
  "publicId": "abc123xyz",
  "settings": {
    "requireEmail": false,
    "allowAnonymous": true,
    "thankYouMessage": "Thank you for your feedback!",
    "showRating": true,
    "ratingLabel": "How would you rate your experience?",
    "showMessage": true,
    "messageLabel": "Tell us more about your experience",
    "submitButtonText": "Submit Feedback"
  },
  "isActive": true,
  "createdAt": "2023-12-01T10:30:00Z",
  "feedbackCount": 0,
  "averageRating": 0.0
}
```

---

### Get User Forms

**GET** `/api/forms`

Retrieve all forms for the authenticated user.

**Authentication Required**

#### Response (200 OK)
```json
[
  {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "title": "Customer Satisfaction Survey",
    "description": "Help us improve our service",
    "publicId": "abc123xyz",
    "isActive": true,
    "createdAt": "2023-12-01T10:30:00Z",
    "feedbackCount": 15,
    "averageRating": 4.2
  }
]
```

---

### Get Form Details

**GET** `/api/forms/{id}`

Retrieve detailed information about a specific form.

**Authentication Required**

#### Path Parameters
- `id` (string): Form UUID

#### Response (200 OK)
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "title": "Customer Satisfaction Survey",
  "description": "Help us improve our service",
  "publicId": "abc123xyz",
  "settings": {
    "requireEmail": false,
    "allowAnonymous": true,
    "thankYouMessage": "Thank you for your feedback!",
    "showRating": true,
    "ratingLabel": "How would you rate your experience?",
    "showMessage": true,
    "messageLabel": "Tell us more about your experience",
    "submitButtonText": "Submit Feedback"
  },
  "isActive": true,
  "createdAt": "2023-12-01T10:30:00Z",
  "feedbackCount": 15,
  "averageRating": 4.2
}
```

---

### Update Form

**PUT** `/api/forms/{id}`

Update an existing form.

**Authentication Required**

#### Path Parameters
- `id` (string): Form UUID

#### Request Body
```json
{
  "title": "Updated Customer Survey",
  "description": "Updated description",
  "settings": {
    "requireEmail": true,
    "allowAnonymous": false,
    "thankYouMessage": "Thank you for your valuable feedback!",
    "showRating": true,
    "ratingLabel": "Rate your experience",
    "showMessage": true,
    "messageLabel": "Additional comments",
    "submitButtonText": "Submit"
  },
  "isActive": true
}
```

#### Response (200 OK)
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "title": "Updated Customer Survey",
  "description": "Updated description",
  "publicId": "abc123xyz",
  "settings": {
    "requireEmail": true,
    "allowAnonymous": false,
    "thankYouMessage": "Thank you for your valuable feedback!",
    "showRating": true,
    "ratingLabel": "Rate your experience",
    "showMessage": true,
    "messageLabel": "Additional comments",
    "submitButtonText": "Submit"
  },
  "isActive": true,
  "createdAt": "2023-12-01T10:30:00Z",
  "feedbackCount": 15,
  "averageRating": 4.2
}
```

---

### Delete Form

**DELETE** `/api/forms/{id}`

Delete a form and all associated feedback.

**Authentication Required**

#### Path Parameters
- `id` (string): Form UUID

#### Response (204 No Content)
No response body.

---

### Get Public Form

**GET** `/api/forms/p/{publicId}`

Retrieve public form information for display.

**No Authentication Required**

#### Path Parameters
- `publicId` (string): Public form identifier

#### Response (200 OK)
```json
{
  "title": "Customer Satisfaction Survey",
  "description": "Help us improve our service",
  "settings": {
    "requireEmail": false,
    "allowAnonymous": true,
    "thankYouMessage": "Thank you for your feedback!",
    "showRating": true,
    "ratingLabel": "How would you rate your experience?",
    "showMessage": true,
    "messageLabel": "Tell us more about your experience",
    "submitButtonText": "Submit Feedback"
  }
}
```

## 💬 Feedback Endpoints

### Submit Feedback

**POST** `/api/feedback/submit/{publicId}`

Submit feedback to a public form.

**No Authentication Required**

#### Path Parameters
- `publicId` (string): Public form identifier

#### Request Body
```json
{
  "rating": 5,
  "message": "Great service! Very satisfied with the experience.",
  "userEmail": "customer@example.com"
}
```

#### Response (200 OK)
```json
{
  "message": "Feedback submitted successfully"
}
```

#### Validation Rules
- **rating**: Integer between 1 and 5 (required if form shows rating)
- **message**: String, max 2000 characters (optional)
- **userEmail**: Valid email format (required if form requires email)

---

### Get Form Feedback

**GET** `/api/feedback/forms/{formId}`

Retrieve feedback for a specific form with pagination and filtering.

**Authentication Required**

#### Path Parameters
- `formId` (string): Form UUID

#### Query Parameters
- `page` (integer): Page number (default: 1)
- `pageSize` (integer): Items per page (default: 20, max: 100)
- `fromDate` (string): Filter from date (ISO 8601 format)
- `toDate` (string): Filter to date (ISO 8601 format)
- `minRating` (integer): Minimum rating filter (1-5)
- `maxRating` (integer): Maximum rating filter (1-5)
- `searchTerm` (string): Search in message and email

#### Example Request
```
GET /api/feedback/forms/550e8400-e29b-41d4-a716-446655440000?page=1&pageSize=10&minRating=4
```

#### Response (200 OK)
```json
{
  "items": [
    {
      "id": "660e8400-e29b-41d4-a716-446655440001",
      "rating": 5,
      "message": "Great service! Very satisfied.",
      "userEmail": "customer@example.com",
      "createdAt": "2023-12-01T10:30:00Z",
      "metadata": {
        "ipAddress": "192.168.1.1",
        "userAgent": "Mozilla/5.0...",
        "referrer": "https://example.com"
      }
    }
  ],
  "totalCount": 15,
  "page": 1,
  "pageSize": 10,
  "totalPages": 2
}
```

---

### Delete Feedback

**DELETE** `/api/feedback/{feedbackId}`

Delete a specific feedback entry.

**Authentication Required**

#### Path Parameters
- `feedbackId` (string): Feedback UUID

#### Response (204 No Content)
No response body.

## 👤 User Management

### Get User Profile

**GET** `/api/user/profile`

Get current user profile information.

**Authentication Required**

#### Response (200 OK)
```json
{
  "id": "770e8400-e29b-41d4-a716-446655440002",
  "email": "user@example.com",
  "planType": "Free",
  "createdAt": "2023-11-01T10:30:00Z",
  "updatedAt": "2023-12-01T10:30:00Z"
}
```

---

### Update User Profile

**PUT** `/api/user/profile`

Update user profile information.

**Authentication Required**

#### Request Body
```json
{
  "email": "newemail@example.com"
}
```

#### Response (200 OK)
```json
{
  "id": "770e8400-e29b-41d4-a716-446655440002",
  "email": "newemail@example.com",
  "planType": "Free",
  "createdAt": "2023-11-01T10:30:00Z",
  "updatedAt": "2023-12-01T10:30:00Z"
}
```

## 📊 Status Codes

### Success Codes
- **200 OK**: Request successful
- **201 Created**: Resource created successfully
- **204 No Content**: Request successful, no response body

### Client Error Codes
- **400 Bad Request**: Invalid request format or parameters
- **401 Unauthorized**: Authentication required or failed
- **403 Forbidden**: Insufficient permissions
- **404 Not Found**: Resource not found
- **409 Conflict**: Resource conflict (e.g., duplicate email)
- **422 Unprocessable Entity**: Validation errors
- **429 Too Many Requests**: Rate limit exceeded

### Server Error Codes
- **500 Internal Server Error**: Server-side error
- **502 Bad Gateway**: Upstream server error
- **503 Service Unavailable**: Service temporarily unavailable

## 💡 Examples

### Complete User Registration Flow

```bash
# 1. Register new user
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "newuser@example.com",
    "password": "securePassword123"
  }'

# Response: JWT token
# {
#   "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
#   "email": "newuser@example.com",
#   "planType": "Free",
#   "expiresAt": "2023-12-08T10:30:00Z"
# }

# 2. Create a feedback form
curl -X POST http://localhost:5000/api/forms \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -d '{
    "title": "Product Feedback",
    "description": "Tell us what you think about our product",
    "settings": {
      "requireEmail": false,
      "showRating": true,
      "showMessage": true
    }
  }'

# Response: Form details with publicId
# {
#   "id": "550e8400-e29b-41d4-a716-446655440000",
#   "publicId": "abc123xyz",
#   ...
# }

# 3. Submit feedback (public, no auth required)
curl -X POST http://localhost:5000/api/feedback/submit/abc123xyz \
  -H "Content-Type: application/json" \
  -d '{
    "rating": 5,
    "message": "Love the new features!"
  }'

# 4. View feedback (requires auth)
curl -X GET http://localhost:5000/api/feedback/forms/550e8400-e29b-41d4-a716-446655440000 \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### Error Handling Example

```javascript
// JavaScript/TypeScript example
async function createForm(formData) {
  try {
    const response = await fetch('/api/forms', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify(formData)
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.message || 'Failed to create form');
    }

    return await response.json();
  } catch (error) {
    console.error('Error creating form:', error);
    throw error;
  }
}
```

## 🔗 Interactive Documentation

### Swagger UI
Access interactive API documentation at:
- **Development**: http://localhost:5000/swagger
- **Production**: https://api.yourdomain.com/swagger (disabled in production)

### OpenAPI Specification
Download the OpenAPI specification:
- **JSON**: http://localhost:5000/swagger/v1/swagger.json
- **YAML**: http://localhost:5000/swagger/v1/swagger.yaml

## 📚 Additional Resources

- [Authentication Guide](./AUTHENTICATION.md)
- [Rate Limiting Details](./RATE_LIMITING.md)
- [API Changelog](./CHANGELOG.md)
- [Postman Collection](./postman/FeedbackSpark.postman_collection.json)
