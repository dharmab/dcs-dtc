dofile(lfs.writedir() .. "Scripts/DCSDTC/commonFunctions.lua")

local ARC210 = DTC_Devices.A10.ARC210
local UFC = DTC_Devices.A10.UFC
local SYS = DTC_Devices.A10.SYS
local LMFCD = DTC_Devices.A10.LMFCD
local RMFCD = DTC_Devices.A10.RMFCD

-- The Display Program page opens after an OSB from 12 to 15 is held for more than 1 second.
local LONG_PRESS_MS = 1300

---Return the CDU itself. Indicator 2, the right MFCD, repeats it only while the MFCD shows its CDU
---page.
---@return DTCDisplay
local function getCDU()
    return DTC_ParseDisplay(3)
end

---@param side "LEFT"|"RIGHT"
---@return DTCDisplay
local function getMFCD(side)
    return DTC_ParseDisplay(side == "LEFT" and 1 or 2)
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

---Press an MFCD button and wait for the MFCD to change.
---@param side "LEFT"|"RIGHT"
---@param osb integer Command ID, such as LMFCD.OSB13
---@param duration? integer Milliseconds to hold the button. Defaults to 150.
local function pressMFCD(side, osb, duration)
    local mfcd = side == "LEFT" and LMFCD or RMFCD
    DTC_ExecCommand(mfcd.Id, osb, duration or 150, 1, 300)
end

---Return whether an MFCD shows its Display Program page, which assigns pages to OSB 12 to 15.
---@param side "LEFT"|"RIGHT"
---@return boolean
function DTC_A10_CheckCondition_InDisplayProgram(side)
    return getMFCD(side)["txt_DPP"] ~= nil
end

---Open the Display Program page of an MFCD. Holds OSB 15, then 14, 13 and 12, until the page
---opens. Logs an error if it doesn't open, such as when the MFCD is off.
---@param side "LEFT"|"RIGHT"
function DTC_A10_ExecCmd_OpenDisplayProgram(side)
    for _, osb in ipairs({ LMFCD.OSB15, LMFCD.OSB14, LMFCD.OSB13, LMFCD.OSB12 }) do
        if DTC_A10_CheckCondition_InDisplayProgram(side) then
            return
        end
        pressMFCD(side, osb, LONG_PRESS_MS)
    end
    if not DTC_A10_CheckCondition_InDisplayProgram(side) then
        DTC_Log("A-10C: the Display Program page of the " .. side .. " MFCD did not open")
    end
end

---The OSB of each page on the Display Program page, by the page's label. An empty label is CLR.
---@type table<string, integer>
local PAGE_OSBS = {
    [""] = LMFCD.OSB10,
    COMM = LMFCD.OSB06,
    STAT = LMFCD.OSB07,
    LOAD = LMFCD.OSB08,
    MAV = LMFCD.OSB09,
    CDU = LMFCD.OSB16,
    MSG = LMFCD.OSB17,
    DSMS = LMFCD.OSB18,
    TGP = LMFCD.OSB19,
    TAD = LMFCD.OSB20,
}

---The label that OSB 13 of the left MFCD had before OpenCommPage assigned COMM to it, or nil if
---OpenCommPage didn't change it.
---@type string?
local replacedLabel = nil

---Show the COMM page on the left MFCD, for the radio upload. If no OSB has the page, assigns it
---to OSB 13 until RestoreCommPageOSB runs.
function DTC_A10_ExecCmd_OpenCommPage()
    replacedLabel = nil
    local display = getMFCD("LEFT")
    -- The display names count the OSBs from 0, so OSB 12 is label_11.
    local osbs = { label_11 = LMFCD.OSB12, label_12 = LMFCD.OSB13, label_13 = LMFCD.OSB14, label_14 = LMFCD.OSB15 }
    for label, osb in pairs(osbs) do
        if DTC_trim(display[label]) == "COMM" then
            pressMFCD("LEFT", osb)
            return
        end
    end

    -- DCS leaves out the label of a blank OSB, so only an empty display means that the MFCD can't
    -- be read. OSB 13 has COMM at the start of a mission.
    if next(display) ~= nil then
        DTC_A10_ExecCmd_OpenDisplayProgram("LEFT")
        if DTC_A10_CheckCondition_InDisplayProgram("LEFT") then
            replacedLabel = DTC_trim(display["label_12"])
            pressMFCD("LEFT", PAGE_OSBS.COMM)
            pressMFCD("LEFT", LMFCD.OSB13)
        end
    end
    pressMFCD("LEFT", LMFCD.OSB13)
end

---Assign the page that OpenCommPage replaced to OSB 13 of the left MFCD again, and show it.
function DTC_A10_ExecCmd_RestoreCommPageOSB()
    local page = replacedLabel and PAGE_OSBS[replacedLabel]
    replacedLabel = nil
    if not page then
        return
    end
    DTC_A10_ExecCmd_OpenDisplayProgram("LEFT")
    if DTC_A10_CheckCondition_InDisplayProgram("LEFT") then
        pressMFCD("LEFT", page)
        pressMFCD("LEFT", LMFCD.OSB13)
        pressMFCD("LEFT", LMFCD.OSB13)
    end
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
    return res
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

---Press a CDU key and wait for the CDU to change.
---@param key integer Command ID, such as SYS.CDU_LSK_R3
local function pressCDU(key)
    DTC_ExecCommand(SYS.Id, key, 150, 1, 300)
end

---Press a UFC button and wait for the cockpit to change.
---@param button integer Command ID, such as UFC.FUNC
local function pressUFC(button)
    DTC_ExecCommand(UFC.Id, button, 150, 1, 300)
end

---Press FUNC and a UFC button, which selects the CDU function printed below the button. It overrides
---the AAP page select dial until the pilot turns the dial.
---@param button integer Command ID, such as UFC.Btn1 for SYS
local function pressUFCFunction(button)
    -- The HUD shows F in function mode. Another press of FUNC would lock the mode or end it.
    if DTC_trim(getHUD()["Scratch_PAD_Mode"] or "") ~= "F" then
        pressUFC(UFC.FUNC)
    end
    pressUFC(button)
end

---Return whether the CDU shows a page.
---@param page string The title at the top left of the page, such as "WNDEDIT"
---@return boolean
function DTC_A10_CheckCondition_OnCDUPage(page)
    return getCDU()["PageName" .. page] ~= nil
end

---Return whether the CDU shows a page that a key should have opened. Logs an error if it doesn't.
---@param page string The page's title, such as "WNDEDIT"
---@return boolean opened
local function checkCDUPageOpened(page)
    if DTC_A10_CheckCondition_OnCDUPage(page) then
        return true
    end
    DTC_Log("A-10C: the " .. page .. " page of the CDU did not open")
    return false
end

---Press a CDU key that opens a page. Logs an error if the page doesn't open.
---@param key integer Command ID, such as SYS.CDU_LSK_R3
---@param page string The page's title, such as "WNDEDIT"
---@return boolean opened
local function openCDUPage(key, page)
    pressCDU(key)
    return checkCDUPageOpened(page)
end

---Return whether the CDU shows page 1 or 2 of a CDU page that has two.
---@param number integer
---@return boolean
function DTC_A10_CheckCondition_OnCDUPageNumber(number)
    return tonumber(getCDU()["PAGE_NUM"]) == number
end

---Show page 1 or 2 of a CDU page that has two.
---@param number integer
function DTC_A10_ExecCmd_SetCDUPageNumber(number)
    local current = tonumber(getCDU()["PAGE_NUM"])
    if current and current ~= number then
        pressCDU(current < number and SYS.CDU_PG_DN or SYS.CDU_PG_UP)
    end
end

---Open the LASTE WIND page of the CDU. If a page doesn't open, presses no more keys.
function DTC_A10_ExecCmd_OpenWindPage()
    -- SYS on the UFC works at any position of the AAP page select dial. The CDU's SYS key only works
    -- while the dial is in OTHER.
    pressUFCFunction(UFC.Btn1)
    if not checkCDUPageOpened("SYS") then
        return
    end
    DTC_A10_ExecCmd_SetCDUPageNumber(1)
    if openCDUPage(SYS.CDU_LSK_R3, "LASTE") then
        openCDUPage(SYS.CDU_LSK_R9, "WIND")
    end
end

---Clear all wind data on the WIND page. LSK R7 is CLR, then CONFIRM.
function DTC_A10_ExecCmd_ClearWind()
    if getCDU()["WINDCLRMODE1"] then
        pressCDU(SYS.CDU_LSK_R7)
    end
    if getCDU()["WINDCLRMODE2"] then
        pressCDU(SYS.CDU_LSK_R7)
    end
end

---Open the WNDEDIT page from the WIND page.
function DTC_A10_ExecCmd_OpenWindEditPage()
    openCDUPage(SYS.CDU_LSK_R5, "WNDEDIT")
end

---Return from the WNDEDIT page to the WIND page. Only page 1 of WNDEDIT has the WIND key.
function DTC_A10_ExecCmd_CloseWindEditPage()
    DTC_A10_ExecCmd_SetCDUPageNumber(1)
    if DTC_A10_CheckCondition_OnCDUPageNumber(1) then
        openCDUPage(SYS.CDU_LSK_R3, "WIND")
    end
end

---Set the model mode on the WIND page, which selects the data for ballistic calculations.
---@param mode "NONE"|"WIND"|"TEMP"|"BOTH"
function DTC_A10_ExecCmd_SetWindMode(mode)
    if not DTC_A10_CheckCondition_OnCDUPage("WIND") then
        return
    end
    -- LSK R3 cycles through the modes. DCS only lists the element of the current mode.
    local element = ({ NONE = "WINDMODE1", WIND = "WINDMODE2", TEMP = "WINDMODE3", BOTH = "WINDMODE4" })[mode]
    for _ = 1, 3 do
        if getCDU()[element] then
            return
        end
        pressCDU(SYS.CDU_LSK_R3)
    end
    if not getCDU()[element] then
        DTC_Log("A-10C: the wind model mode did not change to " .. mode)
    end
end

---Show the CDU page that the AAP page select dial selects, or the WP menu if the dial is in OTHER.
local function showCDUPageOfDial()
    local dial = GetDevice(0):get_argument_value(475)
    -- The buttons are WP, POS, STEER and WAYPT, for OTHER, POSITION, STEER and WAYPT.
    local buttons = { UFC.Btn3, UFC.HACK, UFC.Btn0, UFC.SPACE }
    local button = buttons[math.floor(dial * 10 + 0.5) + 1] or UFC.Btn3
    if button ~= UFC.HACK then
        pressUFCFunction(button)
    end
end

---Return the speed that the CDU's POSINFO page shows.
---@return "IAS"|"TAS"|"GS"|nil
local function getCDUSpeed()
    local cdu = getCDU()
    -- DCS only lists the element of the current speed.
    if cdu["PPOSSpeedMode"] then
        return "IAS"
    elseif cdu["PPOSSpeedMode1"] then
        return "TAS"
    end
    -- GS has one element for each state of the EGI. The text of element 2 is asterisks.
    for i = 2, 5 do
        if cdu["PPOSSpeedMode" .. i] then
            return "GS"
        end
    end
    return nil
end

---Set the speed on the POSINFO page of the CDU, which the STRINFO page also shows. Then show the
---page that the AAP page select dial selects, because the CDU's function keys don't work on POSINFO.
---@param speed "IAS"|"TAS"|"GS"
function DTC_A10_ExecCmd_SetCDUSpeed(speed)
    pressUFCFunction(UFC.HACK)
    if not checkCDUPageOpened("POSINFO") then
        return
    end
    -- LSK R3 cycles through the three speeds.
    for _ = 1, 2 do
        if getCDUSpeed() ~= speed then
            pressCDU(SYS.CDU_LSK_R3)
        end
    end
    if getCDUSpeed() ~= speed then
        DTC_Log("A-10C: the CDU speed did not change to " .. speed)
    end
    showCDUPageOfDial()
end

---@param params DTCFrameParams
function DTC_A10_AfterNextFrame(params)
    local mainPanel = GetDevice(0)
    local rtnBtn = mainPanel:get_argument_value(533)
    if rtnBtn == 1 then
        params["uploadCommand"] = "1"
    end
end
