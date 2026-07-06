# Web API – Exercise 1: Conceptual Notes
## RESTful Web Services, Web API & Microservices

---

## 1. RESTful Web Service

**REST** = **Re**presentational **S**tate **T**ransfer  
Architectural style for designing distributed hypermedia systems (Roy Fielding, 2000).

### Core Principles (Constraints)
| Constraint | Meaning |
|---|---|
| **Stateless** | Each request from client to server must contain ALL information needed to process it. The server stores NO session state between requests. |
| **Uniform Interface** | Resources are identified by URIs. Interactions via standard HTTP methods (GET, POST, PUT, DELETE). |
| **Client-Server** | UI and data storage concerns are separated. Client and server evolve independently. |
| **Cacheable** | Responses must define themselves as cacheable or not. |
| **Layered System** | Client doesn't know if it's talking directly to a server or through a proxy/load balancer. |
| **Code on Demand** (optional) | Server can send executable code (JavaScript) to the client. |

### Messages
- **Request**: HTTP Verb + URI + Headers + (optional) Body
- **Response**: Status Code + Headers + (optional) Body
- Default response format is **JSON** (not restricted to XML like old SOAP/WCF)

---

## 2. Web Service vs. Web API

| Feature | Web Service (SOAP/WCF) | Web API (REST) |
|---|---|---|
| Protocol | HTTP, SMTP, TCP | HTTP only |
| Message Format | **XML only** (SOAP envelope) | JSON, XML, plain text, binary |
| Contract | WSDL (strict) | OpenAPI / Swagger (optional) |
| Overhead | Heavy (XML envelopes, headers) | Lightweight |
| Transport | Any SOAP-compatible transport | HTTP/HTTPS |
| Usage | Enterprise / legacy | Mobile apps, SPAs, microservices |

---

## 3. Microservice Architecture

A **Microservice** is a small, independently deployable service that:
- Owns a **single business capability** (e.g., Users, Orders, Payments)
- Has its **own database**
- Communicates via **REST APIs** or message queues
- Can be **deployed, scaled, and updated independently**

```
Client
  │
  ├──► API Gateway
         │
         ├──► Users Service  (REST API)  → Users DB
         ├──► Orders Service (REST API)  → Orders DB
         └──► Payment Service(REST API)  → Payment DB
```

---

## 4. HttpRequest & HttpResponse

### HttpRequest
Everything the client sends to the server:

```
GET /api/Values/1 HTTP/1.1
Host: localhost:5000
Accept: application/json
Authorization: Bearer <token>
```

| Part | Description |
|---|---|
| **Method** | HTTP verb (GET, POST, PUT, DELETE) |
| **URI** | Resource address |
| **Headers** | Metadata (Content-Type, Authorization, Accept) |
| **Body** | Payload (for POST/PUT only) |

### HttpResponse
Everything the server returns to the client:

```
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

["Apple","Banana","Cherry"]
```

| Part | Description |
|---|---|
| **Status Code** | Numeric result code (200, 201, 400, 404, 500) |
| **Headers** | Metadata (Content-Type, Location, Cache-Control) |
| **Body** | The resource representation (JSON/XML/text) |

---

## 5. HTTP Action Verbs (CRUD Mapping)

| Verb | CRUD Operation | Typical Response | Idempotent? |
|---|---|---|---|
| `GET` | **Read** – retrieve resource | 200 OK | ✅ Yes |
| `POST` | **Create** – add new resource | 201 Created | ❌ No |
| `PUT` | **Update** – replace resource | 204 No Content | ✅ Yes |
| `DELETE` | **Delete** – remove resource | 204 No Content | ✅ Yes |

### Attribute Declaration in ASP.NET Core Controller
```csharp
[HttpGet]               // GET /api/Values
[HttpGet("{id}")]       // GET /api/Values/1
[HttpPost]              // POST /api/Values
[HttpPut("{id}")]       // PUT /api/Values/1
[HttpDelete("{id}")]    // DELETE /api/Values/1
```

---

## 6. HTTP Status Codes

### 2xx – Success
| Code | Name | When to Use |
|---|---|---|
| 200 | **OK** | Successful GET / generic success |
| 201 | **Created** | Successful POST – new resource created |
| 204 | **No Content** | Successful PUT / DELETE – no body returned |

### 4xx – Client Errors
| Code | Name | When to Use |
|---|---|---|
| 400 | **Bad Request** | Invalid input / validation failure |
| 401 | **Unauthorized** | Missing or invalid authentication |
| 403 | **Forbidden** | Authenticated but not authorized |
| 404 | **Not Found** | Resource does not exist |

### 5xx – Server Errors
| Code | Name | When to Use |
|---|---|---|
| 500 | **Internal Server Error** | Unhandled exception on server |

### IActionResult Helpers in ASP.NET Core
```csharp
return Ok(data);                    // 200
return Created(uri, data);          // 201
return CreatedAtAction(...);        // 201 with Location header
return NoContent();                 // 204
return BadRequest("msg");           // 400
return Unauthorized();              // 401
return NotFound("msg");             // 404
return StatusCode(500, "error");    // 500
```

---

## 7. Web API Controller Structure

```csharp
[ApiController]                      // ① Mark as API controller
[Route("api/[controller]")]          // ② Attribute routing
public class ValuesController : ControllerBase  // ③ Inherit ControllerBase
{
    // ④ Action methods with HTTP verb attributes
    [HttpGet]
    public IActionResult Get() { ... }

    [HttpPost]
    public IActionResult Post([FromBody] string value) { ... }
}
```

| Component | Purpose |
|---|---|
| `[ApiController]` | Auto model validation, binding source inference |
| `ControllerBase` | Base class without View support (API-only) |
| `[Route]` | URL pattern for the entire controller |
| `[HttpGet/Post/Put/Delete]` | Maps HTTP verb to action method |
| `IActionResult` | Return type that wraps any HTTP response |

---

## 8. Configuration Files

### .NET Core / .NET 8

| File | Purpose |
|---|---|
| **`Program.cs`** | Entry point, DI registration, middleware pipeline |
| **`appsettings.json`** | Base configuration (connection strings, app settings) |
| **`appsettings.{Env}.json`** | Environment-specific overrides (Development / Production) |
| **`Properties/launchSettings.json`** | Local dev launch profiles (ports, env vars) – NOT deployed |

### Legacy ASP.NET 4.5 Web API 2

| File | Purpose |
|---|---|
| **`Global.asax`** | Application lifecycle events, startup |
| **`WebApiConfig.cs`** | Route registration (`config.Routes.MapHttpRoute(...)`) |
| **`RouteConfig.cs`** | MVC route registration |
| **`Web.config`** | All configuration (replaces appsettings.json) |
| **`Startup.cs`** | OWIN pipeline (if OWIN is used) |

### Dependency Injection in Program.cs (.NET 8)
```csharp
// Register a service (Transient / Scoped / Singleton)
builder.Services.AddScoped<IMyService, MyService>();

// Inject into controller via constructor
public class MyController : ControllerBase
{
    private readonly IMyService _service;
    public MyController(IMyService service) => _service = service;
}
```
