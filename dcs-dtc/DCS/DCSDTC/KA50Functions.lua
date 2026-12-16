dofile(lfs.writedir() .. "Scripts/DCSDTC/commonFunctions.lua")

-- Ka-50 III PVI-800. Mode 0.2 is data entry and 0.3 is operate.
local PVI = DTC_Devices.KA50.PVI
local KA50_DIGITS = { [0] = PVI.D0, PVI.D1, PVI.D2, PVI.D3, PVI.D4, PVI.D5, PVI.D6, PVI.D7, PVI.D8, PVI.D9 }
local KA50_MODE_ENTER = 0.2
local KA50_MODE_OPER = 0.3
local KA50_ACCEL_RESET_ARG = 572

---@param cmd integer
local function press(cmd)
    DTC_ExecCommand(PVI.Id, cmd, 250, 0.3, 80)
end

---@param command integer PVI.MODE_ENTER or PVI.MODE_OPER, which have the same command ID
---@param value number Mode selector position, KA50_MODE_ENTER or KA50_MODE_OPER
local function setMode(command, value)
    DTC_ExecCommand(PVI.Id, command, -1, value, 0)
    DTC_Wait(400)
end

---Press the PVI-800 key of each digit in `digits`. Other characters are skipped.
---@param digits string
local function typeDigits(digits)
    for i = 1, #digits do
        local n = tonumber(string.sub(digits, i, i))
        if n ~= nil then
            press(KA50_DIGITS[n])
        end
    end
end

-- 0 = north or east, 1 = south or west.
---@param wantNegative 0|1
local function prepareSign(wantNegative)
    if tonumber(wantNegative) == 1 then
        press(PVI.D1)
    else
        press(PVI.D0)
    end
end

---Switch the PVI-800 to data entry.
function DTC_KA50_ExecCmd_BeginWaypointUpload()
    DTC_Log("KA50 PVI waypoint upload start")
    setMode(PVI.MODE_ENTER, KA50_MODE_ENTER)
    press(PVI.CANCEL)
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
        press(PVI.WPT)
    else
        press(PVI.WPT)
        DTC_Wait(250)
        press(PVI.WPT)
    end
    DTC_Wait(200)

    typeDigits(tostring(seq))
    DTC_Wait(150)

    prepareSign(latNeg)
    typeDigits(tostring(latDigits))
    prepareSign(lonNeg)
    typeDigits(tostring(lonDigits))
    press(PVI.ENTER)
    DTC_Wait(300)
end

---Switch the PVI-800 back to operate.
function DTC_KA50_ExecCmd_EndWaypointUpload()
    setMode(PVI.MODE_OPER, KA50_MODE_OPER)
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
