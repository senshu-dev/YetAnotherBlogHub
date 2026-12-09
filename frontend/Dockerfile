FROM node:24-alpine AS build
WORKDIR /app

COPY package.json package-lock.json* .npmrc ./
RUN npm ci --cache .npm-cache

COPY . .

RUN npm run build

FROM nginx:alpine AS final

COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/bloghub-frontend/browser /usr/share/nginx/html

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]
