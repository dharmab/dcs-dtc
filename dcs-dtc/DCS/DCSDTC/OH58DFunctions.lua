dofile(lfs.writedir() .. "Scripts/DCSDTC/commonFunctions.lua")

local RADIOS = DTC_Devices.OH58D.Radios
local LINE_ADDRESS = DTC_Devices.OH58D.LineAddress

---Turn a radio's channel type knob to manual, or to preset `autoChan`. Returns a number or a
---table of the net knob steps, which the upload script does not read.
---@param chanId integer Radio number
---@param needManual 0|1 1 for manual
---@param autoChan integer Preset number
---@return integer|integer[]
function DTC_OH58D_ExecCmd_setType(chanId, needManual, autoChan)
    local table = DTC_GetDisplay(8)
    local value = table["CHNL" .. chanId .. ".1"] or ""

    if needManual == 1 then
        if value == "M" then
            return -1
        end

        if value == "C" then
            DTC_ExecCommand(RADIOS.Id, RADIOS.ChanSelectSwitchFWD, 150, -1)
            return -2
        end

        for _ = 1, tonumber(value) or 0 do
            DTC_ExecCommand(RADIOS.Id, RADIOS.ChanSelectSwitchFWD, 150, -1)
        end
        return -tonumber(value)
    end

    local plus = 0

    if value == "C" then
        DTC_ExecCommand(RADIOS.Id, RADIOS.ChanSelectSwitchFWD, 150, 1)
        value = "M"
    end

    if value == "M" then
        DTC_ExecCommand(RADIOS.Id, RADIOS.ChanSelectSwitchFWD, 150, 1)
        value = "1"
    end

    if tonumber(value) == tonumber(autoChan) then
        return { plus }
    end

    plus = autoChan - (tonumber(value) or 0)

    if plus > 0 then
        for _ = 1, plus do
            DTC_ExecCommand(RADIOS.Id, RADIOS.ChanSelectSwitchFWD, 150, 1)
        end
    elseif plus < 0 then
        for _ = 1, -plus do
            DTC_ExecCommand(RADIOS.Id, RADIOS.ChanSelectSwitchFWD, 150, -1)
        end
    end
    return { plus }
end

---Open the communications page if the display does not show UHF. Returns the first three
---characters of the display's L2 label.
---@return string
function DTC_OH58D_ExecCmd_ToCommsPage()
    local table = DTC_GetDisplay(3)
    local value = table["L2.2.L2_TEXT.2"] or ""
    if string.sub(value, 1, 3) ~= "UHF" then
        DTC_ExecCommand(LINE_ADDRESS.Id, LINE_ADDRESS.B4, 150, 1)
    end
    return string.sub(value, 1, 3)
end

---Open the new waypoint page, in up to 10 attempts. Returns true if the page is open.
---@param attempt? integer Defaults to 1
---@return boolean
function DTC_OH58D_ExecCmd_ToWpPage(attempt)
    attempt = attempt or 1
    if attempt > 10 then
        return false
    end

    local table = DTC_GetDisplay(3)

    local ct1 = table["CT.1"] or ""
    if ct1 == "NEW WAYPOINT" then
        return true
    end

    local pageLine1 = table["R2.2.R2_TEXT.1"] or ""
    local pageLine2 = table["R2.2.R2_TEXT.2"] or ""

    if DTC_trim(pageLine1) ~= "NAV" or DTC_trim(pageLine2) ~= "SETUP" then
        DTC_ExecCommand(LINE_ADDRESS.Id, LINE_ADDRESS.B2, 150, 1)
        DTC_Wait(100)
        return DTC_OH58D_ExecCmd_ToWpPage(attempt + 1)
    end

    DTC_ExecCommand(LINE_ADDRESS.Id, LINE_ADDRESS.R2, 150, 1)
    DTC_ExecCommand(LINE_ADDRESS.Id, LINE_ADDRESS.L4, 150, 1)

    table = DTC_GetDisplay(3)
    local coordFormat = table["CT2.1"] or ""
    if DTC_trim(coordFormat) == "UTM" then
        DTC_ExecCommand(LINE_ADDRESS.Id, LINE_ADDRESS.R4, 150, 1)
    end

    return true
end

---@param params DTCFrameParams
function DTC_OH58D_AfterNextFrame(params)
    local mainPanel = GetDevice(0)
    local iffBtn = mainPanel:get_argument_value(209)

    if iffBtn == 1 then
        params["uploadCommand"] = "1"
    end
end
