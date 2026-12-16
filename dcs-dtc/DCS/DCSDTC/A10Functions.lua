dofile(lfs.writedir() .. "Scripts/DCSDTC/commonFunctions.lua")

local ARC210 = DTC_Devices.A10.ARC210
local UFC = DTC_Devices.A10.UFC
local SYS = DTC_Devices.A10.SYS

---@return DTCDisplay
local function getCDU()
    return DTC_ParseDisplay(2)
end

---@return DTCDisplay
local function getHUD()
    return DTC_ParseDisplay(5)
end

---@return DTCDisplay
local function getARC210()
    return DTC_ParseDisplay(18)
end

---Return the five ARC-210 frequency knob positions for a frequency, such as "251.250", or nil if
---the frequency has no decimal point or has fewer than 2 or more than 3 digits before it. The
---last knob position is 0 to 3 for .x00, .x25, .x50 and .x75.
---@param needed string
---@return integer[]?
local function parseFreq(needed)
    local b, c = string.match(needed, "([^%.]+)%.([^%.]+)")

    if not b or not c then
        return nil
    end

    local sk1, sk2, sk3
    if #b == 3 then
        sk1 = tonumber(string.sub(b, 1, 1))
        sk2 = tonumber(string.sub(b, 2, 2))
        sk3 = tonumber(string.sub(b, 3, 3))
    elseif #b == 2 then
        sk1 = 0
        sk2 = tonumber(string.sub(b, 1, 1))
        sk3 = tonumber(string.sub(b, 2, 2))
    else
        return nil
    end

    local sk4 = tonumber(string.sub(c, 1, 1))
    local sk5 = tonumber(string.sub(c, 2, 3))

    if sk5 == 25 then
        sk5 = 1
    elseif sk5 == 50 then
        sk5 = 2
    elseif sk5 == 75 then
        sk5 = 3
    else
        sk5 = 0
    end
    return { sk1, sk2, sk3, sk4, sk5 }
end

---Toggle a Com 1 preset between AM and FM if the HUD shows the other mode.
---@param no integer Preset number
---@param mode "AM"|"FM"
function DTC_A10_ExecCmd_SetAMFM(no, mode)
    local table = getHUD()
    local curr = table["Preset_mod_Com1_" .. no] or ""

    if curr ~= mode then
        DTC_ExecCommand(SYS.Id, SYS.LEFT_MFCD_T5, 100, 1, 50)
    end
end

---Turn the ARC-210 frequency knobs to a frequency. Returns false if the display or the frequency
---can't be read, or the net number of knob steps.
---@param needed string Frequency in MHz, such as "251.250"
---@return integer|false
function DTC_A10_ExecCmd_SetFreq(needed)
    local table = getARC210()
    local freqMhz = table["freq_label_mhz"] or ""
    if freqMhz == "" then
        return false
    end
    local freqKhz = table["freq_label_khz"] or ""
    if freqKhz == "" then
        return false
    end

    local freqCurr = parseFreq(freqMhz .. "." .. freqKhz)
    local freqNeed = parseFreq(needed)

    if freqCurr == nil or freqNeed == nil then
        return false
    end
    local knobs = { ARC210.FREQ_KNOB1, ARC210.FREQ_KNOB2, ARC210.FREQ_KNOB3, ARC210.FREQ_KNOB4, ARC210.FREQ_KNOB5 }
    local res = 0
    for a = 1, 5 do
        if freqCurr[a] < freqNeed[a] then
            for _ = freqCurr[a], freqNeed[a] - 1 do
                DTC_ExecCommand(ARC210.Id, knobs[a], -1, 1, 50)
                res = res + 1
            end
        elseif freqCurr[a] > freqNeed[a] then
            for _ = freqNeed[a], freqCurr[a] - 1 do
                DTC_ExecCommand(ARC210.Id, knobs[a], -1, -1, 50)
                res = res - 1
            end
        end
    end
    -- return freqStr.." "..freqCurr[5]
    return res
    -- freqMhz.."."..freqKhz
end

---Turn the ARC-210 channel knob to a preset. Returns true if it turned the knob.
---@param needed integer
---@return boolean
function DTC_A10_ExecCmd_SetPreset(needed)
    local table = getARC210()
    local curr = table["active_channel"] or ""
    if curr == "" then
        return false
    end

    local curPreset = tonumber(curr)

    if needed > curPreset then
        for _ = curPreset, needed - 1 do
            DTC_ExecCommand(ARC210.Id, ARC210.CHANNEL_KNOB, -1, 1)
        end
        return true
    end

    if needed < curPreset then
        for _ = needed, curPreset - 1 do
            DTC_ExecCommand(ARC210.Id, ARC210.CHANNEL_KNOB, -1, -1)
        end
        return true
    end

    return false
end

---Switch the scratchpad to number entry. Returns true if it pressed a button.
---@return boolean
function DTC_A10_ExecCmd_NumMode()
    local table = getHUD()
    local under = table["Scratch_PAD_Mode_underline"] or ""
    if DTC_trim(under) == "-" then
        DTC_ExecCommand(UFC.Id, UFC.LTR, 50, 1, 0)
        return true
    end

    local L = table["Scratch_PAD_Mode"] or ""
    if DTC_trim(L) == "L" then
        DTC_ExecCommand(UFC.Id, UFC.LTR, 50, 1, 0)
        DTC_ExecCommand(UFC.Id, UFC.LTR, 50, 1, 0)
        return true
    end
    return false
end

---Press CDU LSK R7 once for each number from the CDU's new waypoint number to `need`, if the new
---waypoint number is above 0.
---@param need integer
---@return true
function DTC_A10_ExecCmd_SetReqWptQty(need)
    local table = getCDU()
    local str1 = table["NEW_WAYPT_NUM"] or ""

    local curr = str1:gsub("%?", "")

    if tonumber(curr) > 0 then
        for _ = tonumber(curr), need do
            DTC_ExecCommand(SYS.Id, SYS.CDU_LSK_R7, 150, 1, 100)
        end
    end

    return true
end

---Switch the CDU waypoint coordinate format from UTM to latitude and longitude.
---@return true
function DTC_A10_ExecCmd_SetInputFormat()
    local table = getCDU()
    local str1 = table["WAYPTCoordFormat1"] or ""
    if DTC_trim(str1) == "UTM" then
        DTC_ExecCommand(SYS.Id, SYS.CDU_LSK_R9, 150, 1, 100)
    end
    return true
end

---@param params DTCFrameParams
function DTC_A10_AfterNextFrame(params)
    local mainPanel = GetDevice(0)
    local rtnBtn = mainPanel:get_argument_value(533)
    if rtnBtn == 1 then
        params["uploadCommand"] = "1"
    end
end
