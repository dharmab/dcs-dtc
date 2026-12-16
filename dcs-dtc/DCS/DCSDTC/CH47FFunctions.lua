dofile(lfs.writedir() .. "Scripts/DCSDTC/commonFunctions.lua")

local ARC186 = DTC_Devices.CH47F.ARC186

---@return DTCDisplay
local function getCDU()
    return DTC_ParseDisplay(1)
end

---Return the number of steps to turn a knob from `curPosition` to `needPosition`, by the shorter
---way around. Positive steps turn right, and negative steps turn left. The knob wraps from `max`
---to `min`.
---@param curPosition number
---@param needPosition number
---@param min number
---@param max number
---@return number
local function turn(curPosition, needPosition, min, max)
    local size = max - min + 1

    -- starting from 0
    local current = curPosition - min
    local target = needPosition - min

    -- diff when rotating to the right
    local right = (target - current) % size

    -- diff when rotating to the left
    local left = right - size

    -- let’s choose the shorter path
    if math.abs(right) <= math.abs(left) then
        return right
        -- positive = to the right
    else
        return left
        -- negative = to the left
    end
end

---Return the four V3 radio knob positions for a frequency, such as "251.250", or nil if the
---frequency has no decimal point or has fewer than 2 or more than 3 digits before it. The last
---knob position is 0 to 3 for .x00, .x25, .x50 and .x75.
---@param a string
---@return number[]?
local function parseFreq(a)
    local b, c = string.match(a, "([^%.]+)%.([^%.]+)")

    if not b or not c then
        return nil
    end

    local sk1, sk2

    if #b == 3 then
        sk1 = tonumber(string.sub(b, 1, 2))
        sk2 = tonumber(string.sub(b, 3, 3))
    elseif #b == 2 then
        sk1 = tonumber(string.sub(b, 1, 1))
        sk2 = tonumber(string.sub(b, 2, 2))
    else
        return nil
    end

    local sk3 = tonumber(string.sub(c, 1, 1))

    local sk4
    local khz = string.sub(c, 2, 3)
    if khz == "25" then
        sk4 = 1
    elseif khz == "50" then
        sk4 = 2
    elseif khz == "75" then
        sk4 = 3
    else
        sk4 = 0
    end

    return { sk1, sk2, sk3, sk4 }
end

---Turn the V3 radio knobs to a frequency.
---@param needed string Frequency in MHz, such as "251.250"
function DTC_CH47F_ExecCmd_SetV3(needed)
    DTC_ExecCommand(ARC186.Id, ARC186.FREQ_KNOB1, -1, 0.1, 500) -- If there was a preset before, the CDU shows incorrect information — you need to move it for it to refresh
    local table = getCDU()

    local str1 = table["V3_freq"] or ""

    local freqStr = DTC_trim(str1)

    local freqCurr = parseFreq(freqStr)

    local freqNeed = parseFreq(needed)

    assert(freqCurr, "DTC_CH47F_ExecCmd_SetV3 could not read the V3 frequency " .. freqStr)
    assert(freqNeed, "DTC_CH47F_ExecCmd_SetV3 could not read the frequency " .. needed)

    ------------------------------
    local knobs = { ARC186.FREQ_KNOB1, ARC186.FREQ_KNOB2, ARC186.FREQ_KNOB3, ARC186.FREQ_KNOB4 }
    for i = 1, 4 do
        local min, max
        if i == 1 then
            min = 3
            max = 15
        elseif i == 4 then
            min = 0
            max = 3
        else
            min = 3
            max = 15
        end
        local toTurn = turn(freqCurr[i], freqNeed[i], min, max)

        local mkey = 0.1
        local wait = 250
        if i == 4 then
            mkey = 0.25
            wait = 450
        end

        if toTurn < 0 then
            mkey = -mkey
        end

        --  DTC_Log(tostring(i).. "=[" .. tostring(toTurn) .. "] esama="..freqCurr[i]..", reikia="..freqNeed[i])

        for _ = 1, math.abs(toTurn) do
            DTC_ExecCommand(ARC186.Id, knobs[i], -1, mkey, wait)
        end
    end
end

---@param params DTCFrameParams
function DTC_CH47F_AfterNextFrame(params)
    local mainPanel = GetDevice(0)
    local mfdDataBtn = mainPanel:get_argument_value(423)
    if mfdDataBtn == 1 then
        params["uploadCommand"] = "1"
    end
end
