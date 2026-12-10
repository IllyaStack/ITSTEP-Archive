# офіційний образ Node
FROM node:18-apline AS builder

#Визначаємо робочу директорію
WORKDIR /app

#копіюємо файл із залежностями
COPY package.json yarn.lock ./

#Інсталюємо бібліотеки до контейнера
RUN yarn intsall --frozen-lockfile

#копіюємо весь код додатку до контейнеру
COPY . .

RUN yarn build

FROM nginx:apline

COPY nginx.conf /etc/nginx/conf.d/default.conf

COPY --from=builder /app/dist /usr/share/nginx/html

EXPOSE 80

CMD ['nginx', '-g', 'daemon off;']