-- Checks the Lua scripts that the C# uploaders generate against the DCS scripts.
-- The scripts are the snapshots of the C# uploader tests.
local h = require("harness")

local snapshotsDir = h.scriptsDir .. "/../../tests/DTC.Tests/Uploaders/Snapshots"

---@return string[]
local function snapshotFiles()
    local files = {}
    local pipe = assert(io.popen('ls "' .. snapshotsDir .. '"'))
    for name in pipe:lines() do
        if name:match("%.lua$") then
            files[#files + 1] = snapshotsDir .. "/" .. name
        end
    end
    pipe:close()
    assert(#files > 0, "no snapshots found in " .. snapshotsDir)
    return files
end

h.test("every uploader script is valid Lua 5.1 and calls only functions that the DCS scripts define", function()
    local env = h.load("DCSDTC.lua")
    for _, path in ipairs(snapshotFiles()) do
        local f = assert(io.open(path))
        local script = f:read("*a")
        f:close()

        local _, err = loadstring(script, path)
        h.eq(err, nil, path)

        for name in script:gmatch("(DTC_[%w_]+)%(") do
            h.eq(type(env[name]), "function", path .. ": " .. name)
        end
    end
end)
