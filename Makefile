LUA ?= luajit

.DEFAULT_GOAL := help

.PHONY: help format check test format-cs check-format-cs lint-cs test-cs test-cs-macos format-lua check-format-lua lint-lua test-lua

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

# The test project targets net11.0-windows, so its runtimeconfig requires the
# Windows Desktop runtime, which only exists on Windows. No test loads Windows
# Forms, so the tests run without it. This target builds without the win-x64
# runtime identifier and removes Windows Desktop from the runtimeconfig.
# jq is included in macOS 15 and later.
TEST_CS_MACOS_DIR := tests/DTC.Tests/bin/macos
TEST_CS_MACOS_CONFIG := $(TEST_CS_MACOS_DIR)/DTC.Tests.runtimeconfig.json
test-cs-macos: ## Run the C# tests on macOS
	dotnet build tests/DTC.Tests/DTC.Tests.csproj -p:RuntimeIdentifier= --output $(TEST_CS_MACOS_DIR)
	jq '.runtimeOptions.frameworks |= map(select(.name != "Microsoft.WindowsDesktop.App"))' \
		$(TEST_CS_MACOS_CONFIG) > $(TEST_CS_MACOS_CONFIG).tmp
	mv $(TEST_CS_MACOS_CONFIG).tmp $(TEST_CS_MACOS_CONFIG)
	dotnet exec $(TEST_CS_MACOS_DIR)/DTC.Tests.dll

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
