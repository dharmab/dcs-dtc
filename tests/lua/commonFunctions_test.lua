local h = require("harness")

local SEP = "-----------------------------------------"

h.test("DTC_GetDisplay flattens display fields and their children", function()
    local env, mocks = h.load("DCSDTC/commonFunctions.lua")
    mocks.indications[8] = table.concat({
        SEP,
        "CHNL1",
        "M",
        SEP,
        "Menu",
        "children are {",
        SEP,
        "Freq",
        "251.000",
        "}",
        "",
    }, "\n")

    local display = env.DTC_GetDisplay(8)

    h.eq(display["CHNL1.1"], "M")
    h.eq(display["Menu.1.Freq.1"], "251.000")
end)

h.test("DTC_GetDisplay returns an empty table for an empty display", function()
    local env = h.load("DCSDTC/commonFunctions.lua")

    h.eq(next(env.DTC_GetDisplay(1)), nil)
end)

h.test("DTC_GetPlayerAircraftType maps DCS type names to DTC aircraft", function()
    local env, mocks = h.load("DCSDTC/commonFunctions.lua")
    local cases = {
        ["F-16C_50"] = "F16C",
        ["FA-18C_hornet"] = "FA18C",
        ["Ka-50_3"] = "KA50",
        ["Su-27"] = "Su-27",
    }
    for name, expected in pairs(cases) do
        mocks.selfData = { Name = name }
        h.eq(env.DTC_GetPlayerAircraftType(), expected, name)
    end

    mocks.selfData = nil
    h.eq(env.DTC_GetPlayerAircraftType(), "Unknown", "no aircraft")
end)
