dofile(lfs.writedir() .. "Scripts/DCSDTC/commonFunctions.lua")

-- Ka-50 III PVI-800 (device 20). Command ids match the cockpit clickable actions:
-- 3001-3010 digits 0-9, 3011 waypoints, 3018 enter, 3019 cancel, 3026 mode selector.
-- Mode 0.2 is data entry and 0.3 is operate.
local KA50_PVI = 20
local KA50_CMD_0 = 3001
local KA50_CMD_WPT = 3011
local KA50_CMD_ENTER = 3018
local KA50_CMD_CANCEL = 3019
local KA50_CMD_MODE = 3026
local KA50_MODE_ENTER = 0.2
local KA50_MODE_OPER = 0.3
local KA50_ACCEL_RESET_ARG = 572

---@param cmd integer
local function press(cmd)
    DTC_ExecCommand(KA50_PVI, cmd, 250, 0.3, 80)
end

---@param value number Mode selector position, KA50_MODE_ENTER or KA50_MODE_OPER
local function setMode(value)
    DTC_ExecCommand(KA50_PVI, KA50_CMD_MODE, -1, value, 0)
    DTC_Wait(400)
end

---Press the PVI-800 key of each digit in `digits`. Other characters are skipped.
---@param digits string
local function typeDigits(digits)
    for i = 1, #digits do
        local n = tonumber(string.sub(digits, i, i))
        if n ~= nil then
            press(KA50_CMD_0 + n)
        end
    end
end

-- 0 = north or east, 1 = south or west.
---@param wantNegative 0|1
local function prepareSign(wantNegative)
    if tonumber(wantNegative) == 1 then
        press(KA50_CMD_0 + 1)
    else
        press(KA50_CMD_0)
    end
end

---Switch the PVI-800 to data entry.
function DTC_KA50_ExecCmd_BeginWaypointUpload()
    DTC_Log("KA50 PVI waypoint upload start")
    setMode(KA50_MODE_ENTER)
    press(KA50_CMD_CANCEL)
end

---Enter a waypoint on the PVI-800.
---@param seq integer Waypoint number
---@param latDigits string Latitude digits from the C# Coordinate.ToPvi800Latitude, without the sign
---@param latNeg 0|1 1 for south
---@param lonDigits string Longitude digits from the C# Coordinate.ToPvi800Longitude, without the sign
---@param lonNeg 0|1 1 for west
function DTC_KA50_ExecCmd_EnterWaypoint(seq, latDigits, latNeg, lonDigits, lonNeg)
    DTC_Log("KA50 PVI enter " .. tostring(seq) .. " lat=" .. tostring(latDigits) .. " lon=" .. tostring(lonDigits))
    -- Point 1: WPT once. Every later point: WPT twice, then the same entry.
    if tonumber(seq) == 1 then
        press(KA50_CMD_WPT)
    else
        press(KA50_CMD_WPT)
        DTC_Wait(250)
        press(KA50_CMD_WPT)
    end
    DTC_Wait(200)

    typeDigits(tostring(seq))
    DTC_Wait(150)

    prepareSign(latNeg)
    typeDigits(tostring(latDigits))
    prepareSign(lonNeg)
    typeDigits(tostring(lonDigits))
    press(KA50_CMD_ENTER)
    DTC_Wait(300)
end

---Switch the PVI-800 back to operate.
function DTC_KA50_ExecCmd_EndWaypointUpload()
    setMode(KA50_MODE_OPER)
    DTC_Log("KA50 PVI waypoint upload done")
end

---@param params DTCFrameParams
function DTC_KA50_AfterNextFrame(params)
    local mainPanel = GetDevice(0)
    local accelReset = mainPanel:get_argument_value(KA50_ACCEL_RESET_ARG)
    if accelReset == 1 then
        params["uploadCommand"] = "1"
    end
end
