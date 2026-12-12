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

h.test("DTC_ParseDisplay maps each field name to its first value line", function()
    local env, mocks = h.load("DCSDTC/commonFunctions.lua")
    mocks.indications[6] = table.concat({ SEP, "Receiver Mode", "MAIN", SEP, "Empty", "", "" }, "\n")

    local display = env.DTC_ParseDisplay(6)

    h.eq(display["Receiver Mode"], "MAIN")
    h.eq(display["Empty"], "")
end)

h.test("DTC_LinesToList drops text after the last newline", function()
    local env = h.load("DCSDTC/commonFunctions.lua")

    local list = env.DTC_LinesToList("a\n\nb\nc")

    h.eq(#list, 3)
    h.eq(list[1], "a")
    h.eq(list[2], "")
    h.eq(list[3], "b")
end)

h.test("DTC_FlattenTable joins nested keys with dots", function()
    local env = h.load("DCSDTC/commonFunctions.lua")

    local flat = env.DTC_FlattenTable({ a = { b = { c = 1 }, d = 2 }, e = 3 })

    h.eq(flat["a.b.c"], 1)
    h.eq(flat["a.d"], 2)
    h.eq(flat["e"], 3)
end)

h.test("string helpers trim and split", function()
    local env = h.load("DCSDTC/commonFunctions.lua")

    h.eq(env.DTC_TrimString("  a b  "), "a b")
    local parts = env.DTC_SplitString("1,,2,3", ",")
    h.eq(#parts, 3)
    h.eq(parts[3], "3")
    h.eq(env.DTC_trim("\239\187\191 x\1y\n "), "xy")
    h.eq(env.DTC_trim(nil), "")
end)

h.test("DTC_SerializeDisplay writes Lua table syntax", function()
    local env = h.load("DCSDTC/commonFunctions.lua")

    h.eq(env.DTC_SerializeDisplay({ x = "a" }, nil, true), '{ x = "a",}')
    h.eq(env.DTC_SerializeDisplay(1.5, "n"), "n = 1.5")
    h.eq(env.DTC_SerializeDisplay(true), "true")
    h.eq(env.DTC_SerializeDisplay(print), '"[inserializeable datatype:function]"')
end)

h.test("DTC_GetPlayerAircraftType maps every supported aircraft", function()
    local env, mocks = h.load("DCSDTC/commonFunctions.lua")
    local cases = {
        ["F-15ESE"] = "F15E",
        ["AH-64D_BLK_II"] = "AH64D",
        ["C-130J-30"] = "C130",
        ["A-10C_2"] = "A10",
        ["CH-47Fbl1"] = "CH47F",
        ["AV8BNA"] = "AV8B",
        ["F-14BU"] = "F14BU",
        ["OH-58D"] = "OH58D",
        ["OH58D"] = "OH58D",
        ["Ka-50 III"] = "KA50",
        ["Ka-50"] = "KA50",
    }
    for name, expected in pairs(cases) do
        mocks.selfData = { Name = name }
        h.eq(env.DTC_GetPlayerAircraftType(), expected, name)
    end
end)

h.test("DTC_GetDisplay logs unexpected lines", function()
    local env, mocks = h.load("DCSDTC/commonFunctions.lua")
    mocks.indications[3] = "garbage\n"

    h.eq(next(env.DTC_GetDisplay(3)), nil)
    h.eq(mocks.logged[1].level, mocks.log.ERROR)
end)
