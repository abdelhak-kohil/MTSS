# syntax=docker/dockerfile:1
FROM node:20-alpine AS build
WORKDIR /app

COPY frontend/package.json frontend/package-lock.json* ./
RUN npm ci

COPY frontend/ ./
RUN npm run build

FROM nginx:1.27-alpine AS runtime
RUN addgroup -g 10001 -S mtss && adduser -u 10001 -S mtss -G mtss \
    && chown -R mtss:mtss /var/cache/nginx /var/log/nginx /etc/nginx/conf.d \
    && touch /var/run/nginx.pid && chown mtss:mtss /var/run/nginx.pid

COPY --from=build --chown=mtss:mtss /app/dist /usr/share/nginx/html
COPY infra/nginx/frontend-static.conf /etc/nginx/conf.d/default.conf

USER mtss
EXPOSE 8081

HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD wget -qO- http://localhost:8081/ >/dev/null || exit 1
