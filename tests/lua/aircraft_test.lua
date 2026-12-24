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

---Simulate the A-10C CDU's SYS, LASTE, WIND and WNDEDIT pages.
---@param mocks Mocks
---@param env table
---@param options { deadKeys: table<integer, boolean>?, func: integer? }
---@return table state
local function simulateCDU(mocks, env, options)
    local dead = options.deadKeys or {}
    -- The level is from before the upload.
    local state = {
        page = "WP",
        number = 2,
        scratchpad = "",
        mode = 1,
        clear = 1,
        -- The UFC's function mode: 0 for off, 1 for the next button only, and 2 for locked.
        func = options.func or 0,
        levels = { { altitude = "33" } },
    }
    local modes = { "NONE", "WIND", "TEMP", "BOTH" }

    local function refresh()
        local lines = { SEP, "PageName" .. state.page, state.page, SEP, "PAGE_NUM", tostring(state.number) }
        if state.page == "WIND" then
            for _, line in ipairs({ SEP, "WINDMODE" .. state.mode, modes[state.mode] }) do
                lines[#lines + 1] = line
            end
            for _, line in ipairs({ SEP, "WINDCLRMODE" .. state.clear, state.clear == 1 and "CLR" or "CONFIRM" }) do
                lines[#lines + 1] = line
            end
        end
        lines[#lines + 1] = ""
        mocks.indications[3] = table.concat(lines, "\n")
        mocks.indications[5] = state.func > 0 and table.concat({ SEP, "Scratch_PAD_Mode", "F", "" }, "\n") or ""
    end

    local function open(page)
        state.page = page
        state.number = 1
    end

    ---The level at a line select key, from 1 (line 3) to 4 (line 9).
    local function levelIndex(line)
        return state.number == 1 and line - 1 or line + 3
    end

    local function pressLeft(line)
        local i = levelIndex(line)
        if state.page == "WIND" then
            h.eq(#state.scratchpad, 2)
            state.levels[i] = { altitude = state.scratchpad }
        elseif state.page == "WNDEDIT" then
            h.eq(#state.scratchpad, 5)
            state.levels[i].wind = state.scratchpad
        end
        state.scratchpad = ""
    end

    local function pressRight(line)
        if state.page == "SYS" and state.number == 1 and line == 1 then
            open("LASTE")
        elseif state.page == "LASTE" and line == 4 then
            open("WIND")
        elseif state.page == "WIND" and line == 1 then
            state.mode = state.mode % 4 + 1
        elseif state.page == "WIND" and line == 2 then
            open("WNDEDIT")
        elseif state.page == "WIND" and line == 3 then
            if state.clear == 2 then
                state.levels = {}
            end
            state.clear = 3 - state.clear
        elseif state.page == "WNDEDIT" and state.number == 1 and line == 1 then
            open("WIND")
        elseif state.page == "WNDEDIT" then
            local level = state.levels[levelIndex(line)]
            if state.scratchpad == "" then
                level.temperature = "-" .. level.temperature
            else
                level.temperature = state.scratchpad
            end
            state.scratchpad = ""
        end
    end

    env.GetDevice = function(id)
        local device = mocks.GetDevice(id)
        function device:performClickableAction(button, value)
            if id ~= 8 or value ~= 1 or dead[button] then
                return
            end
            if button == 3013 then
                state.func = (state.func + 1) % 3
            elseif button == 3001 and state.func == 0 then
                state.scratchpad = state.scratchpad .. "1"
            elseif button == 3001 then
                -- The SYS page opens on page 2, as if the pilot left it there.
                state.page = "SYS"
                state.number = 2
                if state.func == 1 then
                    state.func = 0
                end
            end
            refresh()
        end
        return device
    end
    env.LoSetCommand = function(key, value)
        if value ~= 1 or dead[key] then
            return
        end
        if key == 1289 then
            state.number = 1
        elseif key == 1290 then
            state.number = 2
        elseif key == 1285 then
            state.scratchpad = ""
        elseif key >= 1242 and key <= 1251 then
            state.scratchpad = state.scratchpad .. (key - 1241) % 10
        elseif key >= 1228 and key <= 1231 then
            pressLeft(key - 1227)
        elseif key >= 1232 and key <= 1235 then
            pressRight(key - 1231)
        end
        refresh()
    end
    refresh()
    return state
end

---Run the A-10C wind upload that the C# uploader generates.
---@param env table
local function runWindUpload(env)
    local file = assert(io.open(h.scriptsDir .. "/../../tests/DTC.Tests/Uploaders/Snapshots/A10-wind.lua"))
    local script = file:read("*a")
    file:close()
    setfenv(assert(loadstring(script)), env)()
end

---@param state table
---@return string
local function describeLevels(state)
    local lines = {}
    for i, level in ipairs(state.levels) do
        lines[i] = level.altitude .. " " .. (level.wind or "-") .. " " .. (level.temperature or "-")
    end
    return table.concat(lines, ", ")
end

h.test("A-10C wind upload replaces the wind data on both CDU pages", function()
    local env, mocks = h.load("DCSDTC.lua")
    local state = simulateCDU(mocks, env, {})

    runWindUpload(env)

    h.eq(describeLevels(state), "00 00005 15, 02 08509 00, 07 12012 -, 16 - -05, 26 30045 -37")
    h.eq(state.mode, 2)
    h.eq(state.page, "WIND")
end)

h.test("A-10C wind upload opens the SYS page if function mode is already on", function()
    for func = 1, 2 do
        local env, mocks = h.load("DCSDTC.lua")
        local state = simulateCDU(mocks, env, { func = func })

        runWindUpload(env)

        h.eq(state.page, "WIND")
        h.eq(state.mode, 2)
        -- Function mode stays on only if the pilot locked it.
        h.eq(state.func, func == 2 and 2 or 0)
    end
end)

h.test("A-10C wind upload changes no wind data if a CDU page doesn't open", function()
    -- FUNC and SYS on the UFC, then the LASTE and WIND keys.
    for _, key in ipairs({ 3013, 3001, 1232, 1235 }) do
        local env, mocks = h.load("DCSDTC.lua")
        local state = simulateCDU(mocks, env, { deadKeys = { [key] = true } })

        runWindUpload(env)

        h.eq(describeLevels(state), "33 - -")
        h.eq(state.mode, 1)
    end
end)

h.test("A-10C wind upload keeps the levels of page 1 if page 2 doesn't open", function()
    local env, mocks = h.load("DCSDTC.lua")
    local state = simulateCDU(mocks, env, { deadKeys = { [1290] = true } })

    runWindUpload(env)

    h.eq(describeLevels(state), "00 00005 15, 02 08509 00, 07 12012 -")
end)

---Simulate the UFC's function mode and the speed on the CDU's POSINFO page.
---@param mocks Mocks
---@param env table
---@param options { speed: integer?, func: integer?, dial: number?, noEGI: boolean?, deadPOS: boolean? }
---@return table state
local function simulateCDUSpeed(mocks, env, options)
    -- func is 0 for off, 1 for the next button only, and 2 for locked.
    local state = { page = "WP", speed = options.speed or 0, func = options.func or 0, presses = 0, hack = false }
    mocks.arguments[0] = { [475] = options.dial or 0 }
    local pages = { [3003] = "WP", [3010] = "STRINFO", [3011] = "WPINFO", [3012] = "POSINFO" }

    local function refresh()
        local lines = { SEP, "PageName" .. state.page, state.page }
        if state.page == "POSINFO" then
            local names = { "PPOSSpeedMode", "PPOSSpeedMode1", options.noEGI and "PPOSSpeedMode2" or "PPOSSpeedMode3" }
            local texts = { "IAS", "TAS", options.noEGI and "*******" or "GS" }
            for _, line in ipairs({ SEP, names[state.speed + 1], texts[state.speed + 1] }) do
                lines[#lines + 1] = line
            end
        end
        lines[#lines + 1] = ""
        mocks.indications[3] = table.concat(lines, "\n")
        mocks.indications[5] = state.func > 0 and table.concat({ SEP, "Scratch_PAD_Mode", "F", "" }, "\n") or ""
    end

    env.GetDevice = function(id)
        local device = mocks.GetDevice(id)
        function device:performClickableAction(button, value)
            if id ~= 8 or value ~= 1 then
                return
            end
            if button == 3013 then
                state.func = (state.func + 1) % 3
            elseif state.func == 0 then
                state.hack = state.hack or button == 3012
            else
                if not (options.deadPOS and button == 3012) then
                    state.page = pages[button]
                end
                if state.func == 1 then
                    state.func = 0
                end
            end
            refresh()
        end
        return device
    end
    env.LoSetCommand = function(key, value)
        if key == 1232 and value == 1 then
            state.presses = state.presses + 1
            state.speed = (state.speed + 1) % 3
            refresh()
        end
    end
    refresh()
    return state
end

h.test("A-10C sets the CDU speed from any speed", function()
    for _, noEGI in ipairs({ false, true }) do
        for start = 0, 2 do
            for target, name in ipairs({ "IAS", "TAS", "GS" }) do
                local env, mocks = h.load("DCSDTC.lua")
                local state = simulateCDUSpeed(mocks, env, { speed = start, noEGI = noEGI })

                env.DTC_A10_ExecCmd_SetCDUSpeed(name)

                h.eq(state.speed, target - 1)
                h.eq(state.presses, (target - 1 - start) % 3)
                h.eq(state.page, "WP")
            end
        end
    end
end)

h.test("A-10C sets the CDU speed if function mode is already on", function()
    for func = 0, 2 do
        local env, mocks = h.load("DCSDTC.lua")
        local state = simulateCDUSpeed(mocks, env, { func = func })

        env.DTC_A10_ExecCmd_SetCDUSpeed("GS")

        h.eq(state.speed, 2)
        h.eq(state.hack, false)
        -- Function mode stays on only if the pilot locked it.
        h.eq(state.func, func == 2 and 2 or 0)
    end
end)

h.test("A-10C shows the page of the AAP dial after it sets the CDU speed", function()
    for i, page in ipairs({ "WP", "POSINFO", "STRINFO", "WPINFO" }) do
        local env, mocks = h.load("DCSDTC.lua")
        local state = simulateCDUSpeed(mocks, env, { dial = (i - 1) / 10 })

        env.DTC_A10_ExecCmd_SetCDUSpeed("TAS")

        h.eq(state.speed, 1)
        h.eq(state.page, page)
    end
end)

h.test("A-10C presses no line select key if the POSINFO page doesn't open", function()
    local env, mocks = h.load("DCSDTC.lua")
    local state = simulateCDUSpeed(mocks, env, { deadPOS = true })

    env.DTC_A10_ExecCmd_SetCDUSpeed("GS")

    h.eq(state.presses, 0)
end)
