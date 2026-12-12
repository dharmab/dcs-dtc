-- Run the DCS script tests on Lua 5.1, the Lua version DCS uses.
-- Usage: luajit tests/lua/run.lua tests/lua/*_test.lua

local testsDir = arg[0]:match("^(.*)/[^/]*$") or "."
package.path = testsDir .. "/?.lua;" .. package.path

require("harness").run(arg)
