# Frontend dev container: Vite dev server with HMR.
# Compose mounts ./FrontEnd over /app and overrides the command to
# `npm install && npm run dev`; the image itself is a self-contained
# fallback (`docker build` + `docker run -p 5173:5173`).
FROM node:22-alpine

WORKDIR /app

COPY package.json package-lock.json ./
RUN npm ci

COPY . .

EXPOSE 5173

CMD ["npm", "run", "dev", "--", "--host", "0.0.0.0"]
