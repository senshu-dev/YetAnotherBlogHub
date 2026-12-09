.PHONY: up down logs build test test-backend test-frontend migrate

DOTNET := $(if $(wildcard backend/.dotnet/dotnet),./.dotnet/dotnet,dotnet)
DOTNET_ENV := DOTNET_CLI_HOME="$(CURDIR)/backend/.dotnet-home" HOME="$(CURDIR)/backend/.dotnet-home" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

up:
	@test -f .env || cp .env.example .env
	docker compose up --build -d

down:
	docker compose down

logs:
	docker compose logs -f --tail=200

build:
	docker compose build

test: test-backend test-frontend

test-backend:
	cd backend && $(DOTNET_ENV) $(DOTNET) build BlogHub.slnx
	cd backend && $(DOTNET_ENV) $(DOTNET) test BlogHub.slnx --no-build

test-frontend:
	cd frontend && npm test -- --watch=false

migrate:
	cd backend && $(DOTNET_ENV) $(DOTNET) tool restore
	cd backend && $(DOTNET_ENV) $(DOTNET) ef database update \
		--project src/BlogHub.Infrastructure \
		--startup-project src/BlogHub.Api \
		--context BlogHubDbContext
	cd backend && $(DOTNET_ENV) $(DOTNET) ef database update \
		--project src/BlogHub.Identity \
		--startup-project src/BlogHub.Identity \
		--context ApplicationDbContext
