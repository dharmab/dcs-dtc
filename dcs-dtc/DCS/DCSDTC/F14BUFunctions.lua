dofile(lfs.writedir() .. "Scripts/DCSDTC/commonFunctions.lua")

---The display element names of the CDU line select keys on the current page, which
---DTC_F14BU_ExecCmd_FindLSKCodes sets. LSK15 is the element that shows the page number.
---@class F14BULSKCodes
---@field LSK1 string?
---@field LSK15 string?
---@field LSK2 string?
---@field LSK3 string?
---@field LSK4 string?

---@type F14BULSKCodes
DTC_F14BU_LSKCodes = {
    LSK1 = nil,
    LSK15 = nil,
    LSK2 = nil,
    LSK3 = nil,
    LSK4 = nil,
}

local F14_DEVICE_ID = 81
local F14_DISPLAY_ID = 28
local F14_PRESS_TIME = 150
local F14_DEFAULT_DELAY = 150
local F14_MAX_PAGE_ATTEMPTS = 50

local F14_COMMANDS = {
    UP = 3045,
    DOWN = 3046,
    RIGHT = 3048,
    FPLN = 3056,
    LSK1 = 3060,
    LSK2 = 3061,
    LSK3 = 3062,
    LSK4 = 3063,
}

---Press a CDU key.
---@param command integer|string Command ID, or a key name in F14_COMMANDS, such as "UP"
---@param postDelay? number Milliseconds to wait after the key. Defaults to F14_DEFAULT_DELAY.
---@return boolean pressed False if `command` is not a key name
local function exec(command, postDelay)
    local cmd = type(command) == "number" and command or F14_COMMANDS[command]
    if cmd == nil then
        return false
    end

    DTC_ExecCommand(F14_DEVICE_ID, cmd, F14_PRESS_TIME, 1, postDelay or F14_DEFAULT_DELAY)
    return true
end

---@return DTCDisplay
local function parseDisplay()
    return DTC_ParseDisplay(F14_DISPLAY_ID)
end

---Return true if the display element `code` contains `text`.
---@param display DTCDisplay
---@param code string?
---@param text string
---@return boolean
local function displayContains(display, code, text)
    local value = code ~= nil and display[code] or nil
    return value ~= nil and string.find(value, text, 1, true) ~= nil
end

---Type text on the CDU keyboard. Characters without a key are skipped.
---@param str string|number|nil
local function strToCmd(str)
    str = string.upper(tostring(str or ""))

    for i = 1, #str do
        local char = string.sub(str, i, i)
        local cmd = nil
        local digit = tonumber(char)

        if digit ~= nil then
            cmd = 3001 + digit
        elseif char >= "A" and char <= "Z" then
            cmd = 3011 + string.byte(char) - string.byte("A")
        elseif char == "." then
            cmd = 3049
        elseif char == "/" then
            cmd = 3051
        end

        if cmd ~= nil then
            local postDelay = 0
            if i < #str and string.sub(str, i + 1, i + 1) == char then
                postDelay = 100
            end

            exec(cmd, postDelay)
        end
    end
end

DTC_F14BU_ExecCmd_strToCmd = strToCmd

---Find the display elements of the line select keys on the current page. Returns true if it found
---LSK1 to LSK4.
---@return boolean
function DTC_F14BU_ExecCmd_FindLSKCodes()
    local display = parseDisplay()

    DTC_F14BU_LSKCodes.LSK1 = nil
    DTC_F14BU_LSKCodes.LSK15 = nil
    DTC_F14BU_LSKCodes.LSK2 = nil
    DTC_F14BU_LSKCodes.LSK3 = nil
    DTC_F14BU_LSKCodes.LSK4 = nil

    for code, value in pairs(display) do
        if string.find(value, "START", 1, true) then
            DTC_F14BU_LSKCodes.LSK1 = code
        elseif string.find(value, "ZEROISE", 1, true) then
            DTC_F14BU_LSKCodes.LSK2 = code
        elseif string.find(value, "TIME", 1, true) then
            DTC_F14BU_LSKCodes.LSK3 = code
        elseif string.find(value, "INTERCEPT", 1, true) then
            DTC_F14BU_LSKCodes.LSK4 = code
        elseif string.find(value, "Index", 1, true) then
            DTC_F14BU_LSKCodes.LSK15 = code
        end
    end

    return DTC_F14BU_LSKCodes.LSK1 ~= nil
        and DTC_F14BU_LSKCodes.LSK2 ~= nil
        and DTC_F14BU_LSKCodes.LSK3 ~= nil
        and DTC_F14BU_LSKCodes.LSK4 ~= nil
end

---Return the name of the line select key, such as "LSK1", whose display element is `code`.
---@param code string?
---@return string?
local function codeToCommand(code)
    for lsk = 1, 4 do
        local command = "LSK" .. lsk
        if code == DTC_F14BU_LSKCodes[command] then
            return command
        end
    end

    return nil
end

---Return the display element that shows waypoint `seq`.
---@param display DTCDisplay
---@param seq integer?
---@return string?
local function findWaypoint(display, seq)
    local seqText = tostring(seq)

    for code, value in pairs(display) do
        local normalizedValue = tostring(value):gsub("^%s*%*?%s*", "")
        local sequence = normalizedValue:sub(1, #seqText)
        local separator = normalizedValue:sub(#seqText + 1, #seqText + 1)

        if sequence == seqText and (separator == " " or separator == "/") then
            return code
        end
    end

    return nil
end

---Return the display element whose text is `expectedValue`.
---@param display DTCDisplay
---@param expectedValue string
---@return string?
local function findDisplayValue(display, expectedValue)
    for code, value in pairs(display) do
        if value == expectedValue then
            return code
        end
    end

    return nil
end

---@param name string?
local function enterName(name)
    if name == nil or name == "" or name == "/" then
        return
    end

    strToCmd(name)
    exec("LSK1")
end

---@param elevation number
local function enterElevation(elevation)
    exec("RIGHT")
    strToCmd(elevation)
    exec("LSK4")
end

---Show page 1 of the waypoint edit pages if page 2 is open.
---@param display DTCDisplay
local function openFirstEditPage(display)
    if displayContains(display, DTC_F14BU_LSKCodes.LSK15, "2/2") then
        exec("RIGHT")
    end
end

-- When no flight plan exists, DCS does not expose the normal End of Flight Plan
-- entry on the FPLN page. Entering the first waypoint through DIR and issuing
-- the additional UP commands below are a workaround for this DCS bug.
---Enter waypoint `seq` in the flight plan, or add it at the end. Returns false if it could not
---enter the waypoint.
---@param seq integer?
---@param name string
---@param mgrs string MGRS coordinate, such as "37TGG17300887"
---@param elevation number Feet
---@return boolean
function DTC_F14BU_ExecCmd_EndFlightPlan(seq, name, mgrs, elevation)
    local initialDisplay = parseDisplay()
    local lsk2Code = DTC_F14BU_LSKCodes.LSK2
    local lsk3Code = DTC_F14BU_LSKCodes.LSK3
    local noFlightPlan = displayContains(initialDisplay, lsk2Code, "AUTO")
        and displayContains(initialDisplay, lsk3Code, "End of Flight Plan")

    if noFlightPlan then
        if seq == nil then
            return true
        end

        if mgrs == nil or mgrs == "" then
            return false
        end

        local endOfFlightPlanCommand = codeToCommand(lsk3Code)
        if endOfFlightPlanCommand == nil then
            return false
        end

        strToCmd(mgrs)
        exec(endOfFlightPlanCommand, 250) -- insert at End of Flight Plan
    end

    exec("FPLN", 250)

    local lsk1Code = DTC_F14BU_LSKCodes.LSK1

    if lsk1Code ~= nil then
        exec("UP", 250)

        for _ = 1, F14_MAX_PAGE_ATTEMPTS do
            local beforeDisplay = parseDisplay()
            local beforeValue = beforeDisplay[lsk1Code]

            local lsk4Code = DTC_F14BU_LSKCodes.LSK4
            if displayContains(beforeDisplay, lsk4Code, "EXPAND") then
                exec("LSK4") -- COMPACT
            end

            exec("UP", 250)

            local afterDisplay = parseDisplay()
            local afterValue = afterDisplay[lsk1Code]
            if beforeValue == afterValue then
                break
            end
        end
    end

    for attempt = 1, F14_MAX_PAGE_ATTEMPTS do
        local display = parseDisplay()
        local waypointKey = findWaypoint(display, seq)

        if waypointKey ~= nil then
            local command = codeToCommand(waypointKey)
            if command == nil then
                return false
            end

            exec(command)
            local editDisplay = parseDisplay()
            openFirstEditPage(editDisplay)

            strToCmd(mgrs)
            exec("LSK1") -- insert coordinates
            enterName(name)

            exec(command) -- open WP EDIT 1/2
            enterElevation(elevation)
            exec("FPLN", 250)
            return true
        end

        local endOfFlightPlanKey = findDisplayValue(display, " *End of Flight Plan")

        if endOfFlightPlanKey ~= nil then
            strToCmd(mgrs)
            local command = codeToCommand(endOfFlightPlanKey)
            if command == nil then
                return false
            end

            exec(command)
            exec(command)

            local editDisplay = parseDisplay()
            openFirstEditPage(editDisplay)

            enterName(name)

            strToCmd(seq)
            exec("LSK3")

            enterElevation(elevation)
            exec("FPLN", 250)
            return true
        end

        if attempt < F14_MAX_PAGE_ATTEMPTS then
            exec("DOWN")
        end
    end

    return false
end

---@param params DTCFrameParams
function DTC_F14BU_AfterNextFrame(params)
    local mainPanel = GetDevice(0)
    local hsdTest = mainPanel:get_argument_value(1041)
    if hsdTest > 0.5 then
        params["uploadCommand"] = "1"
    end
end
