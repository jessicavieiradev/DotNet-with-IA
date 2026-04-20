# DotNetIA — AI Integration Hub

DotNetIA is a fullstack project built to explore and demonstrate the integration of Generative AI into modern applications. The main goal was to consolidate knowledge in system communication, containerization, and the use of Microsoft's new AI libraries.

---

## Features

The project is split into three main interaction modules:

- **Talk with AI** — An interactive chat for general questions and answers.
- **Generate Recipes** — A culinary assistant that generates personalized recipes based on ingredients, cuisine type, and dietary restrictions.
- **Generate Images** — Text-to-image generation using diffusion models.

---

## Tech Stack

### Backend
- **ASP.NET Core 10** — High-performance framework for the API.
- **Microsoft.Extensions.AI** — New abstraction layer for simplified AI model integration.
- **Scalar** — Modern and interactive API documentation interface (Swagger alternative).
- **xUnit** — Unit testing to ensure business logic reliability.

### Frontend
- **React + Vite** — Fast and reactive user interface.
- **Tailwind CSS** — Modern and responsive styling.
- **Lucide React** — Minimalist icon library.

### Infrastructure
- **Docker & Docker Compose** — Container orchestration for a streamlined development setup.

---

## Getting Started

Since this project uses private API keys, it is configured to run locally via Docker.

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) installed.
- An API key from [OpenAI](https://platform.openai.com/).

### 1. Environment Setup

In the project root, create a `.env` file and add your key:

```env
OpenAI__ApiKey=YOUR_API_KEY_HERE
```

### 2. Run

Execute the following command in your terminal:

```bash
docker-compose up --build
```

Once the build is complete, the services will be available at:

| Service | URL |
|---|---|
| Frontend | http://localhost:5173 |
| API Docs (Scalar) | http://localhost:8080/scalar/v1 |

---

## Tests

To run the backend unit tests:

```bash
dotnet test
```

---

## Demo

> ⚠️ Due to API costs, this project does not have a public deployment link. Below you can watch a screen recording of the system in action.

**Talk with AI**  
![Talk with AI](Assets/chatgif.gif)

**Generate Recipes**  
![Generate Recipes](Assets/recipegif.gif)

**Generate Images**  
![Generate Images](Assets/imagegif.gif)

---

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.

---

Made with ☕ by Jessica Vieira
