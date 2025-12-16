# Notes Backend (ASP.NET Core)

Simple REST API for managing notes.

- Framework: .NET 8 (ASP.NET Core)
- Port: 3001 (configured in launchSettings)
- Swagger UI: /docs
- OpenAPI: /openapi.json

## Run locally

From this folder:

```
dotnet restore
dotnet run
```

The API will start at:
- http://localhost:3001
- Swagger UI: http://localhost:3001/docs
- OpenAPI JSON: http://localhost:3001/openapi.json

## Endpoints

- POST /api/notes { title, content } -> 201 Created
- GET /api/notes -> 200 OK
- GET /api/notes/{id} -> 200 OK or 404
- PUT /api/notes/{id} { title, content } -> 200 OK or 404
- DELETE /api/notes/{id} -> 204 No Content or 404

Note model:
```
{
  "id": "guid",
  "title": "string (non-empty)",
  "content": "string",
  "createdAt": "ISO datetime",
  "updatedAt": "ISO datetime"
}
```

## CORS

CORS is enabled to allow all origins for local development.

## Curl examples

Create a note:
```
curl -s -X POST http://localhost:3001/api/notes \
  -H "Content-Type: application/json" \
  -d '{"title":"First note","content":"Hello world"}'
```

List notes:
```
curl -s http://localhost:3001/api/notes
```

Get by id:
```
ID="<paste-id-here>"
curl -s http://localhost:3001/api/notes/$ID
```

Update:
```
curl -s -X PUT http://localhost:3001/api/notes/$ID \
  -H "Content-Type: application/json" \
  -d '{"title":"Updated title","content":"Updated content"}'
```

Delete:
```
curl -i -X DELETE http://localhost:3001/api/notes/$ID
```

## Notes

- This implementation uses an in-memory repository; data resets on restart.
- Repository is abstracted to allow swapping to a persistent database later.
