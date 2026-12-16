dofile(lfs.writedir() .. "Scripts/DCSDTC/commonFunctions.lua")

local MPCD = DTC_Devices.AV8B.MPCD

---@return DTCDisplay
function DTC_AV8B_GetLeftmMFD()
    return DTC_ParseDisplay(3)
end

---Press one button toward the EHSD DATA page on the left MFD. Returns true if the page is
---already open.
---@return boolean
local function setLeftMfdOnce()
    local table = DTC_AV8B_GetLeftmMFD()
    local str1 = table["EHSD_PB02_OL"] or ""
    -- "D" in this element means that the EHSD DATA page is open.
    if DTC_trim(str1) == "D" then
        return true
    end

    local str2 = table["PB02"] or ""
    -- "E" in this element means that the EHSD page is open.
    if DTC_trim(str2) == "E" then
        DTC_ExecCommand(MPCD.Id, MPCD.L2, 150, 1, 100)
        return false
    else
        DTC_ExecCommand(MPCD.Id, MPCD.L18, 150, 1, 150)
    end
    return false
end

---Open the EHSD DATA page on the left MFD, in up to 5 button presses. Returns true if the page is
---open.
---@return boolean
function DTC_AV8B_ExecCmd_SetLeftMfd()
    for _ = 1, 5 do
        if setLeftMfdOnce() == true then
            return true
        end
    end
    return false
end

---@param params DTCFrameParams
function DTC_AV8B_AfterNextFrame(params)
    local mainPanel = GetDevice(0)
    local ipBtn = mainPanel:get_argument_value(297)
    if ipBtn == 1 then
        params["uploadCommand"] = "1"
    end
end
