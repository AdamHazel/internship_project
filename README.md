# arcade-monorepo

## WARNING

This was the project I contributed to during my internship at Newbringer, Kristiansand. I have removed business sensitive keys and data. Also, the project was not completed. However, I learned a lot about various technologies and (maybe even more importantly) software development methodolgoy (scope creep is real!)

## Overview:

### Front-End: AdminDashboard

A dashboard for Newbringer Admins to be used for managing companies, games and prices. To access, users need the arcade:NewbringerAdmin role attached to auth0 user.

### Back End: WebApi

A dotnet Web api for handling CRUD operations from the front-end applications.

## Local development

### General

- Do not push to main unless you are sure everything works, as applications in main are automatically deployed via Digital Ocean.
- Branch protection is by convention (no current guards for merging errors to main)

### Back end

Remember the following:

- Use dotnet user secrets for Spaces:SecretKey, Spaces:AccessKey and Auth0Management:ClientSecret
- localhost:[port]/docs runs OpenAPI endpoint page
- Dependent on local postgres db running in Docker container

---

## Deployment Guide

This repository is a **monorepo** containing multiple applications. Per 18.12.2025, The Backend API and AdminDashboard are deployed to Digital Ocean. Deployment runs automatically from main.

### DigitalOcean

- Deployed automatically from main branch
- Secret config values are stored on **service level environment variables**
- Database is **DigitalOcean Managed PostgreSQL**
- HTTPS provided automatically by DigitalOcean

### DigitalOcean Resources Overview

- **Project:** cy_arcade
- **App Platform App:** cy-arcade-backend-api
- **Database Cluster:** `arcade-db`
- **Database Name:** `arcade`
- **Database User:** `arcadeapi`

### cy-arcade-backend-api

#### Build Method

- The API is built using a **Dockerfile**
- App Platform builds and runs the container
- The service listens on **port 8080**

#### Env variables

- env variables added via App platform settings (see Digital Ocean)
- **EFResetOnStart** - used to reset database (default false)
- **Auth0Management\_\_ClientSecret** - needed secret for auth0 M2M communication
- **Spaces\_\_AccessKey** - access key for communcation with DigitalOcean spaces
- **Spaces\_\_SecretKey** - secret key for communcation with DigitalOcean spaces
- **ConnectionStrings\_\_DefaultConnection** - Connection parameters for database
- **OpenApi\_\_Enabled** - used to determine if OpenAPI docs should be loaded (default true)
- **OpenApi\_\_ServerUrl** - used by OpenAPI docs for testing endpoints

### Managed Database System

#### Connection parameters

- Do not use connection string (Digital Ocean truncates last values). Use Connection parameters.

#### Needed configuration for database

To get the DB to work, we needed to login to arcadedb with the default user (doadmin), and run the following:

```sql
GRANT USAGE, CREATE ON SCHEMA public TO arcadeapi;
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO arcadeapi;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO arcadeapi;

ALTER DEFAULT PRIVILEGES IN SCHEMA public
GRANT ALL PRIVILEGES ON TABLES TO arcadeapi;

ALTER DEFAULT PRIVILEGES IN SCHEMA public
GRANT ALL PRIVILEGES ON SEQUENCES TO arcadeapi;
```

---

### cy-arcade-admin-dash

#### Build method

- Build directly from Appplatform (using package.json) (if running locally, remember to use `npm install`)

#### Env variables

- **VITE_API_BASE_URL**=https://cy-arcade-backend-api-ipa3b.ondigitalocean.app/api (on local development, this is not needed)
- **VITE_AUTH0_DOMAIN**=
- **VITE_AUTH0_CLIENT_ID**=
- **VITE_AUTH0_AUDIENCE**=https://arcade-backend-api
