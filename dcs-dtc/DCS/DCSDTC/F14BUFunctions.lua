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

local CDNU = DTC_Devices.F14BU.CDNU
local F14_DISPLAY_ID = 28
local F14_PRESS_TIME = 150
local F14_DEFAULT_DELAY = 150
local F14_MAX_PAGE_ATTEMPTS = 50

---Press a CDU key.
---@param command integer Command ID, such as CDNU.Up
---@param postDelay? number Milliseconds to wait after the key. Defaults to F14_DEFAULT_DELAY.
local function exec(command, postDelay)
    DTC_ExecCommand(CDNU.Id, command, F14_PRESS_TIME, 1, postDelay or F14_DEFAULT_DELAY)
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

        if digit ~= nil or (char >= "A" and char <= "Z") then
            cmd = CDNU["Btn" .. char]
        elseif char == "." then
            cmd = CDNU.Period
        elseif char == "/" then
            cmd = CDNU.Slash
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

---Return the command ID of the line select key whose display element is `code`.
---@param code string?
---@return integer?
local function codeToCommand(code)
    for lsk, command in ipairs({ CDNU.LSK1, CDNU.LSK2, CDNU.LSK3, CDNU.LSK4 }) do
        if code == DTC_F14BU_LSKCodes["LSK" .. lsk] then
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
    exec(CDNU.LSK1)
end

---@param elevation number
local function enterElevation(elevation)
    exec(CDNU.Right)
    strToCmd(elevation)
    exec(CDNU.LSK4)
end

---Show page 1 of the waypoint edit pages if page 2 is open.
---@param display DTCDisplay
local function openFirstEditPage(display)
    if displayContains(display, DTC_F14BU_LSKCodes.LSK15, "2/2") then
        exec(CDNU.Right)
    end
end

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

    -- When no flight plan exists, DCS does not show the normal End of Flight Plan entry on the
    -- FPLN page. Entering the first waypoint through DIR and the additional UP commands below are
    -- a workaround for this DCS bug.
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

    exec(CDNU.Fpln, 250)

    local lsk1Code = DTC_F14BU_LSKCodes.LSK1

    if lsk1Code ~= nil then
        exec(CDNU.Up, 250)

        for _ = 1, F14_MAX_PAGE_ATTEMPTS do
            local beforeDisplay = parseDisplay()
            local beforeValue = beforeDisplay[lsk1Code]

            local lsk4Code = DTC_F14BU_LSKCodes.LSK4
            if displayContains(beforeDisplay, lsk4Code, "EXPAND") then
                exec(CDNU.LSK4) -- COMPACT
            end

            exec(CDNU.Up, 250)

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
            exec(CDNU.LSK1) -- insert coordinates
            enterName(name)

            exec(command) -- open WP EDIT 1/2
            enterElevation(elevation)
            exec(CDNU.Fpln, 250)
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
            exec(CDNU.LSK3)

            enterElevation(elevation)
            exec(CDNU.Fpln, 250)
            return true
        end

        if attempt < F14_MAX_PAGE_ATTEMPTS then
            exec(CDNU.Down)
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
