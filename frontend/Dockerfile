# syntax=docker/dockerfile:1

# Install dependencies and copy source
FROM node:lts-alpine AS deps
WORKDIR /app

COPY package*.json ./
RUN npm ci

ARG VITE_API_BASE_URL
ENV VITE_API_BASE_URL=${VITE_API_BASE_URL}

COPY . .

# Build with Node
FROM deps AS build
RUN npm run build

# Serve with Nginx
FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
COPY default.conf /etc/nginx/conf.d/

EXPOSE 3000
