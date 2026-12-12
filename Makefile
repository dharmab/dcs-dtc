LUA ?= luajit

.DEFAULT_GOAL := help

.PHONY: help format check test format-cs check-format-cs lint-cs test-cs format-lua check-format-lua lint-lua test-lua

help: ## Show this help
	@awk 'BEGIN {FS = ":.*## "} /^[a-z-]+:.*## / {printf "  %-18s %s\n", $$1, $$2}' $(MAKEFILE_LIST)

format: format-cs format-lua ## Format all files

# test-cs is not included because the tests need Windows. CI runs them on a Windows runner.
check: check-format-cs check-format-lua lint-cs lint-lua test-lua ## Run all checks that run on any OS

test: test-cs test-lua ## Run all tests

format-cs: ## Format C#
	dotnet tool restore
	dotnet csharpier format .

check-format-cs: ## Check C# formatting
	dotnet tool restore
	dotnet csharpier check .

# Directory.Build.props treats warnings as errors, so the build fails on any
# compiler or analyzer warning.
lint-cs: ## Build the C# projects and report warnings
	dotnet build dcs-dtc.sln

test-cs: ## Run the C# tests (Windows only)
	dotnet test --project tests/DTC.Tests/DTC.Tests.csproj

format-lua: ## Format Lua
	stylua .

check-format-lua: ## Check Lua formatting
	stylua --check .

# Checks the scripts against the DCS API stubs in lua-types/
lint-lua: ## Lint Lua
	lua-language-server --check . --checklevel=Warning

# DCS uses Lua 5.1. Newer Lua releases break 5.1 code, so the tests run on
# LuaJIT by default, which implements 5.1 and is in Homebrew. CI sets
# LUA=lua5.1 to run on stock 5.1.
test-lua: ## Run the Lua tests
	$(LUA) tests/lua/run.lua tests/lua/*_test.lua
