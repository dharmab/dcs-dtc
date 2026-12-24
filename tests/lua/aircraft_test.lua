local h = require("harness")

local SEP = "-----------------------------------------"

---@param actions table[]
---@return string
local function arguments(actions)
    local list = {}
    for _, a in ipairs(actions) do
        if a.value ~= 0 then
            list[#list + 1] = tostring(a.argument)
        end
    end
    return table.concat(list, " ")
end

h.test("Ka-50 waypoint entry presses WPT, the number, then signed coordinates", function()
    local env, mocks = h.load("DCSDTC.lua")

    env.DTC_KA50_ExecCmd_BeginWaypointUpload()
    env.DTC_KA50_ExecCmd_EnterWaypoint(1, "41361", 0, "041364", 0)
    env.DTC_KA50_ExecCmd_EnterWaypoint(3, "33512", 1, "070456", 1)
    env.DTC_KA50_ExecCmd_EndWaypointUpload()

    h.eq(
        arguments(mocks.actions),
        "3026 3019 "
            -- WPT, 1, north, 4 1 3 6 1, east, 0 4 1 3 6 4, ENTER
            .. "3011 3002 3001 3005 3002 3004 3007 3002 3001 3001 3005 3002 3004 3007 3005 3018 "
            -- WPT twice, 3, south, 3 3 5 1 2, west, 0 7 0 4 5 6, ENTER
            .. "3011 3011 3004 3002 3004 3004 3006 3002 3003 3002 3001 3008 3001 3005 3006 3007 3018 "
            .. "3026"
    )
    h.eq(mocks.actions[1].value, 0.2)
    h.eq(mocks.actions[#mocks.actions].value, 0.3)
end)

h.test("Ka-50 requests an upload when the accelerometer reset is pressed", function()
    local env, mocks = h.load("DCSDTC.lua")
    local params = { uploadCommand = "0" }

    env.DTC_KA50_AfterNextFrame(params)
    h.eq(params.uploadCommand, "0")

    mocks.arguments[0] = { [572] = 1 }
    env.DTC_KA50_AfterNextFrame(params)
    h.eq(params.uploadCommand, "1")
end)

h.test("F-16 NAV mode reads the HUD master mode", function()
    local env, mocks = h.load("DCSDTC.lua")
    mocks.indications[1] = table.concat({
        SEP,
        "HUD_BlankRoot_PH_com",
        "",
        "children are {",
        SEP,
        "HUD_Indication_bias",
        "",
        "children are {",
        SEP,
        "HUD_Window8_MasterMode",
        "NAV",
        "}",
        "}",
        "",
    }, "\n")

    h.eq(env.DTC_F16C_CheckCondition_NAVMode(), true)

    mocks.indications[1] = ""
    h.eq(env.DTC_F16C_CheckCondition_NAVMode(), false)
end)

h.test("F-16 datalink conditions read the DED", function()
    local env, mocks = h.load("DCSDTC.lua")
    mocks.indications[6] = table.concat({
        SEP,
        "CallSign Name char1_inv",
        "V",
        SEP,
        "FL status",
        "YES",
        SEP,
        "STN TDOA value_2",
        "T",
        SEP,
        "Receiver Mode",
        "MAIN",
        "",
    }, "\n")

    h.eq(env.DTC_F16C_CheckCondition_FirstCallSignLetter("V"), true)
    h.eq(env.DTC_F16C_CheckCondition_FirstCallSignLetter("P"), false)
    -- An empty field matches any letter.
    h.eq(env.DTC_F16C_CheckCondition_SecondCallSignLetter("P"), true)
    h.eq(env.DTC_F16C_CheckCondition_FlightLead("YES"), true)
    h.eq(env.DTC_F16C_CheckCondition_TDOA(2, "T"), true)
    h.eq(env.DTC_F16C_CheckCondition_TDOA(3, "T"), false)
    h.eq(env.DTC_F16C_CheckCondition_RadioBoth(), false)
end)

---Replaces DTC_GetDisplay with a function that returns the flattened display tables
---by indication ID. The conditions read these tables, and the tests check the
---comparisons without building list_indication text.
---@param env table
---@param displays table<integer, table<string, string>>
local function stubDisplays(env, displays)
    env.DTC_GetDisplay = function(id)
        return displays[id] or {}
    end
end

h.test("F-16 FCR conditions compare a number to the MFD text", function()
    local env = h.load("DCSDTC.lua")
    stubDisplays(env, {
        [4] = {
            ["FCR_NotModeMenu_RootAA.2.Table. Root. Unic ID: _id:8.2.Table. Root. Unic ID: _id:8. Text.1"] = "4",
            ["FCR_NotModeMenu_RootAA.2.Table. Root. Unic ID: _id:9.2.Table. Root. Unic ID: _id:9. Text.2"] = "6",
            ["FCR_NotModeMenu_Root.2.Range_Scale_Root.2.Range_Scale_Value.1"] = "20",
        },
    })

    h.eq(env.DTC_F16C_CheckCondition_FCRBars("left", 4), true)
    h.eq(env.DTC_F16C_CheckCondition_FCRBars("left", 2), false)
    h.eq(env.DTC_F16C_CheckCondition_FCRAzimuth("left", 6), true)
    h.eq(env.DTC_F16C_CheckCondition_FCRAzimuth("left", 3), false)
    h.eq(env.DTC_F16C_CheckCondition_FCRRange("left", 20), true)
    h.eq(env.DTC_F16C_CheckCondition_FCRRange("left", 40), false)
end)

h.test("F/A-18 conditions compare a number to the DDI text", function()
    local env = h.load("DCSDTC.lua")
    stubDisplays(env, {
        [2] = { ["Station_JDAM.2.CurrStation_JDAM.1"] = "8" },
        [3] = {
            ["TargetAging_Main.2._1__id:7.1"] = "8",
            ["RWS_PB.2.AzimuthScan_Main.2.140°_1__id:31.1"] = "60°",
            ["ElevBarScan_Main.2.1B_1__id:3.1"] = "4B",
            ["RadarRange_VS_scaleMax.1"] = "40",
            ["_1__id:20.4"] = "2",
            ["_1_box__id:21.1"] = "",
        },
    })

    h.eq(env.DTC_FA18C_CheckCondition_FCRAging(8), true)
    h.eq(env.DTC_FA18C_CheckCondition_FCRAging(16), false)
    h.eq(env.DTC_FA18C_CheckCondition_FCRAzimuth(60), true)
    h.eq(env.DTC_FA18C_CheckCondition_FCRAzimuth(140), false)
    h.eq(env.DTC_FA18C_CheckCondition_FCRBars(4), true)
    h.eq(env.DTC_FA18C_CheckCondition_FCRBars(6), false)
    h.eq(env.DTC_FA18C_CheckCondition_FCRRange(40), true)
    h.eq(env.DTC_FA18C_CheckCondition_FCRRange(80), false)
    h.eq(env.DTC_FA18C_CheckCondition_SequenceSelected(2), true)
    h.eq(env.DTC_FA18C_CheckCondition_SequenceSelected(1), false)
    h.eq(env.DTC_FA18C_CheckCondition_InPPStation(8), true)
    h.eq(env.DTC_FA18C_CheckCondition_InPPStation(2), false)
end)

h.test("F-16 requests an upload when the WX button is pressed", function()
    local env, mocks = h.load("DCSDTC.lua")
    mocks.arguments[0] = { [187] = 1, [188] = 1 }
    local params = {}

    env.DTC_F16C_AfterNextFrame(params)

    h.eq(params.uploadCommand, "1")
    h.eq(params.showDTCCommand, "1")
end)

---The text of an A-10C MFCD, with the page labels of OSB 12 to 15. DCS leaves out the label of a
---blank OSB.
---@param labels string[] The labels of OSB 12, 13, 14 and 15
---@param displayProgram? boolean Whether the MFCD shows its Display Program page
---@return string
local function mfcdText(labels, displayProgram)
    local lines = displayProgram and { SEP, "txt_DPP", "DISPLAY", "PROGRAM" } or {}
    for i, label in ipairs(labels) do
        if label ~= "" then
            lines[#lines + 1] = SEP
            lines[#lines + 1] = "label_" .. (i + 10)
            lines[#lines + 1] = label
        end
    end
    return table.concat(lines, "\n") .. "\n"
end

---Simulate the left A-10C MFCD: holding a page OSB opens the Display Program page, a page and
---then a page OSB assigns the page, and a page OSB alone shows its page.
---@param mocks Mocks
---@param labels string[] The labels of OSB 12, 13, 14 and 15. Assigning a page changes them.
---@return { shown: string?, device: table } state `shown` is the page that the MFCD shows
local function simulateLeftMFCD(mocks, labels)
    local pages = { [3006] = "COMM", [3009] = "MAV", [3010] = "", [3018] = "DSMS", [3020] = "TAD" }
    local state = { device = {} }
    local open = false
    local selected
    local pressedAt = 0
    local function refresh()
        mocks.indications[1] = mfcdText(labels, open)
    end
    refresh()

    local device = state.device
    function device:performClickableAction(argument, value)
        h.eq(self, device)
        if value == 1 then
            pressedAt = mocks.time
            return
        end
        local i = argument - 3011
        if i < 1 or i > 4 then
            selected = pages[argument]
        elseif mocks.time - pressedAt > 1 then
            open = true
        elseif open and selected then
            for j = 1, 4 do
                if labels[j] == selected then
                    labels[j] = ""
                end
            end
            labels[i] = selected
            selected = nil
        else
            open = false
            state.shown = labels[i]
        end
        refresh()
    end
    return state
end

h.test("A-10C opens COMM on the OSB that has it", function()
    local env, mocks = h.load("DCSDTC.lua")
    mocks.indications[1] = mfcdText({ "MAV", "TGP", "COMM", "TAD" })

    env.DTC_A10_ExecCmd_OpenCommPage()
    env.DTC_A10_ExecCmd_RestoreCommPageOSB()

    h.eq(arguments(mocks.actions), "3014")
    h.eq(mocks.actions[1].device, 2)
end)

h.test("A-10C presses OSB 13 for COMM when the MFCD can't be read", function()
    local env, mocks = h.load("DCSDTC.lua")

    env.DTC_A10_ExecCmd_OpenCommPage()

    h.eq(arguments(mocks.actions), "3013")
end)

h.test("A-10C assigns COMM for the radio upload and restores the page", function()
    for _, page in ipairs({ "DSMS", "" }) do
        local env, mocks = h.load("DCSDTC.lua")
        local labels = { "MAV", page, "", "TAD" }
        local state = simulateLeftMFCD(mocks, labels)
        env.GetDevice = function(id)
            h.eq(id, 2)
            return state.device
        end

        env.DTC_A10_ExecCmd_OpenCommPage()
        h.eq(state.shown, "COMM")
        h.eq(table.concat(labels, ","), "MAV,COMM,,TAD")

        env.DTC_A10_ExecCmd_RestoreCommPageOSB()
        h.eq(state.shown, page)
        h.eq(table.concat(labels, ","), "MAV," .. page .. ",,TAD")
    end
end)

h.test("A-10C logs when the Display Program page doesn't open", function()
    local env, mocks = h.load("DCSDTC.lua")

    env.DTC_A10_ExecCmd_OpenDisplayProgram("RIGHT")

    h.eq(arguments(mocks.actions), "3015 3014 3013 3012")
    h.eq(mocks.actions[1].device, 3)
    h.eq(env.DTC_A10_CheckCondition_InDisplayProgram("RIGHT"), false)
end)

h.test("A-10C does not press OSBs when the Display Program page is open", function()
    local env, mocks = h.load("DCSDTC.lua")
    mocks.indications[2] = mfcdText({ "MSG", "CDU", "STAT", "TGP" }, true)

    env.DTC_A10_ExecCmd_OpenDisplayProgram("RIGHT")

    h.eq(#mocks.actions, 0)
    h.eq(env.DTC_A10_CheckCondition_InDisplayProgram("RIGHT"), true)
end)

h.test("A-10C reads the new waypoint number from the CDU, not the right MFCD", function()
    local env, mocks = h.load("DCSDTC.lua")
    mocks.indications[2] = mfcdText({ "MSG", "MAV", "STAT", "TGP" })
    mocks.indications[3] = table.concat({ SEP, "NEW_WAYPT_NUM", "?3", "" }, "\n")

    env.DTC_A10_ExecCmd_SetReqWptQty(4)

    -- One press for each of 3 and 4.
    h.eq(arguments(mocks.actions), "1234 1234")
end)
