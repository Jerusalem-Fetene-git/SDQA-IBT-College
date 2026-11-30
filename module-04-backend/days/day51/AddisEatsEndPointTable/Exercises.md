# Module 4 · Day 51 — Backend Fundamentals Exercises

> **Program:** CodeOps · Full Stack Software Development  
> **Topic:** Servers, HTTP Requests & Responses, Status Codes, and API Contracts  

---

## Table of Contents
1. [Exercise 1 — What a Server Is](#exercise-1--what-a-server-is)
2. [Exercise 2 — Browser Network Tab Inspection](#exercise-2--browser-network-tab-inspection)
3. [Exercise 3 — Request & Response Headers](#exercise-3--request--response-headers)
4. [Exercise 4 — Writing an HTTP Request by Hand](#exercise-4--writing-an-http-request-by-hand)
5. [Exercise 5 — Status Code Judgement](#exercise-5--status-code-judgement)
6. [Exercise 6 — Public API Contract Analysis](#exercise-6--public-api-contract-analysis)

---

## Exercise 1 — What a Server Is

> A server is not a physical box; it is a running service, much like a clerk who stays at a counter all day. Most programs finish one task and stop, like a kettle boiling water. A server does the opposite: it starts up, watches a numbered doorway, and waits. Whenever a visitor, such as your web browser, knocks with a request, the server reads what is needed, prepares the answer using its rulebook, sends back one reply, and goes right back to waiting for the next request.

*(87 words · excludes the words "computer" and "machine".)*

---

## Exercise 2 — Browser Network Tab Inspection

*Sample trace captured from inspecting `github.com` / `api.github.com` in Browser DevTools (`Network` tab):*

| # | Method | Full Path | Status Code | Request Body? |
| :--- | :--- | :--- | :--- | :--- |
| 1 | `GET` | `/octocat` | `200 OK` | No |
| 2 | `GET` | `/users/octocat/repos?per_page=10&page=1` | `200 OK` | No |
| 3 | `POST` | `/_private/browser/stats` | `204 No Content` | Yes (JSON timing metrics) |

---

## Exercise 3 — Request & Response Headers

Headers inspected from **Request #2** (`GET /users/octocat/repos?per_page=10&page=1`):

### Request Headers
| Header | Example Value | What It Does |
| :--- | :--- | :--- |
| `Host` | `api.github.com` | Identifies which server/domain the request is intended for. |
| `Accept` | `application/vnd.github+json` | Tells the server the exact JSON format the client wants returned. |
| `User-Agent` | `Mozilla/5.0 ...` | Identifies the browser or client software making the request. |
| `Accept-Language` | `en-US,en;q=0.9` | Indicates the client's preferred human language(s) for the response. |

### Response Headers
| Header | Example Value | What It Does |
| :--- | :--- | :--- |
| `Content-Type` | `application/json; charset=utf-8` | Tells the client that the response body is UTF-8 encoded JSON. |
| `Content-Length` | `4821` | Specifies the exact byte size of the response body so the client knows when transfer is complete. |
| `Cache-Control` | `public, max-age=60, s-maxage=60` | Instructs browsers and caches how long (60 seconds) the response may be reused without re-requesting it. |
| `X-RateLimit-Remaining` | `59` | Informs the client how many API requests remain in the current rate-limit window. |

---

## Exercise 4 — Writing an HTTP Request by Hand

Order for **two portions** of **menu item `7`** at **restaurant `14`** in **Bole**, paid by **TeleBirr**:

```http
POST /api/v1/orders HTTP/1.1
Host: api.addiseats.et
Content-Type: application/json
Accept: application/json
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...

{
  "restaurantId": 14,
  "area": "Bole",
  "paymentMethod": "telebirr",
  "items": [
    {
      "menuItemId": 7,
      "qty": 2
    }
  ]
}
```

---

## Exercise 5 — Status Code Judgement

| Case | Scenario | Status Code | Justification |
| :--- | :--- | :--- | :--- |
| **(a)** | A list of restaurants is returned | `200 OK` | The `GET` read request succeeded and returned the restaurant list in the body. |
| **(b)** | An order is created | `201 Created` | The `POST` request succeeded in creating a new order resource on the server. |
| **(c)** | An order is cancelled and nothing is returned | `204 No Content` | The cancellation (`DELETE`) succeeded and there is intentionally no body to return. |
| **(d)** | The `qty` field arrives as `"two"` | `400 Bad Request` | The request payload is malformed because `qty` has the wrong type (string instead of number). |
| **(e)** | The auth token has expired | `401 Unauthorized` | The caller lacks valid credentials and must re-authenticate with a fresh token. |
| **(f)** | A courier attempts to edit a menu | `403 Forbidden` | The server knows who the caller is, but their courier role does not have permission to edit menus. |
| **(g)** | Someone requests order `99999`, which does not exist | `404 Not Found` | No order resource exists at that identifier on the server. |
| **(h)** | Your code throws an unhandled exception | `500 Internal Server Error` | The failure happened due to an unexpected server-side bug rather than invalid caller input. |

---

## Exercise 6 — Public API Contract Analysis

**Chosen Public API:** [GitHub REST API](https://docs.github.com/en/rest)

### Three Things Its Contract Promises
1. **Addressable JSON Resources:** Calling documented endpoints such as `GET https://api.github.com/users/{username}` returns a structured JSON object with predictable fields (e.g., `html_url`, `followers_url`, `gists_url`).
2. **Consistent HTTP Status Codes:** Each endpoint explicitly documents its response codes—such as `200 OK` for success, `401` for missing/invalid authentication, `403` for forbidden/rate-limited requests, `404` when a resource does not exist, and `422` for validation failures.
3. **Pagination & Rate-Limit Rules:** Collection endpoints accept `page` and `per_page` query parameters, and hourly request quotas (inspectable via `GET /rate_limit`) are enforced predictably across authenticated and unauthenticated clients.

### One Thing Not Documented Before Depending on It
- **Exact latency/uptime SLAs and internal secondary rate-limit thresholds:** The endpoint contract does not guarantee a maximum response time (or timeout threshold) for standard calls, nor does it publish the exact burst thresholds that trigger secondary abuse rate limits—meaning a production client must still implement timeouts, exponential backoff retries, and graceful fallbacks.