# Frontend

Before starting or building the frontend, create `Frontend/myrecipe-frontend/.env.local` with `API_BASE_URL=http://localhost:5043`. Use your ASP.NET API URL if it differs.


In a separate terminal, run:

```bash
cd Frontend/myrecipe-frontend
npm install
npm run dev
```

Open `http://localhost:3000`.

## Frontend tests

From the repository root, use Node.js 22.12 or newer and run

```bash
cd Frontend/myrecipe-frontend
npm ci
npm test
```

Vitest runs the recipe, favourites and account tests. Component tests use React Testing Library and jsdom. The tests use synthetic accounts and mocked API responses, so you can run them without a backend, database or `.env.local`.

To run a single suite, use `npm test -- tests/discovery.test.tsx`.

For lint and type checks on a fresh checkout, generate Next.js declarations before running TypeScript.

```bash
npm run lint
npx next typegen
npx tsc --noEmit
```
