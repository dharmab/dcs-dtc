LUA ?= luajit

.DEFAULT_GOAL := help

.PHONY: help format check test format-cs check-format-cs lint-cs test-cs format-lua check-format-lua lint-lua test-lua

help: ## Show this help
	@awk 'BEGIN {FS = ":.*## "} /^[a-z-]+:.*## / {printf "  %-18s %s\n", $$1, $$2}' $(MAKEFILE_LIST)

format: format-cs format-lua ## Format all files

check: check-format-cs check-format-lua lint-cs lint-lua test-cs test-lua ## Run all checks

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

# Windows sets the OS environment variable to Windows_NT. Only the first recipe
# has a ## description, so make help lists test-cs once.
ifeq ($(OS),Windows_NT)
test-cs: ## Run the C# tests
	dotnet test --project tests/DTC.Tests/DTC.Tests.csproj
else
# The test project targets net11.0-windows, so its runtimeconfig requires the
# Windows Desktop runtime, which only exists on Windows. No test loads Windows
# Forms, so the tests run without it. This recipe builds without the win-x64
# runtime identifier, removes Windows Desktop from the runtimeconfig, and skips
# tests with the Requires=WindowsForms trait.
# jq is included in macOS 15 and later.
TEST_CS_DIR := tests/DTC.Tests/bin/no-windows-desktop
TEST_CS_CONFIG := $(TEST_CS_DIR)/DTC.Tests.runtimeconfig.json
test-cs:
	dotnet build tests/DTC.Tests/DTC.Tests.csproj -p:RuntimeIdentifier= --output $(TEST_CS_DIR)
	jq '.runtimeOptions.frameworks |= map(select(.name != "Microsoft.WindowsDesktop.App"))' \
		$(TEST_CS_CONFIG) > $(TEST_CS_CONFIG).tmp
	mv $(TEST_CS_CONFIG).tmp $(TEST_CS_CONFIG)
	dotnet exec $(TEST_CS_DIR)/DTC.Tests.dll -trait- "Requires=WindowsForms"
endif

format-lua: ## Format Lua
	stylua .

check-format-lua: ## Check Lua formatting
	stylua --check .

# The first command checks the scripts against the DCS API stubs in lua-types/, and
# names against nameStyle.config in .luarc.json.
# The second command checks the calls in the C# uploader snapshots against the
# annotations in the DCS scripts. It runs at Warning level, because the scripts that
# Lua.Render writes have unused loop variables and empty blocks, which are hints.
lint-lua: ## Lint Lua
	lua-language-server --check . --checklevel=Hint
	lua-language-server --check tests/DTC.Tests/Uploaders/Snapshots \
		--configpath=$(CURDIR)/tests/lua/snapshots.luarc.json --checklevel=Warning

# DCS uses Lua 5.1. Newer Lua releases break 5.1 code, so the tests run on
# LuaJIT by default, which implements 5.1 and is in Homebrew. CI sets
# LUA=lua5.1 to run on stock 5.1.
test-lua: ## Run the Lua tests
	$(LUA) tests/lua/run.lua tests/lua/*_test.lua
