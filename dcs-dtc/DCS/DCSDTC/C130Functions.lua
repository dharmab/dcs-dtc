dofile(lfs.writedir() .. "Scripts/DCSDTC/commonFunctions.lua")

local CNI = DTC_Devices.C130.CNI

---Return the first line of `txt` that ends with `suffix`, without trailing whitespace, or nil if
---no line does.
---@param txt string
---@param suffix string
---@return string?
local function findLineEndingWith(txt, suffix)
    for line in (txt .. "\n"):gmatch("(.-)\n") do
        line = line:gsub("%s+$", "")
        if line:sub(-#suffix) == suffix then
            return line
        end
    end
    return nil
end

---Return the first line of a cockpit display that ends with `txttofind`, or an empty string.
---@param deviceid integer Indicator ID
---@param txttofind string
---@return string
local function findIndicatorByLineSuffix(deviceid, txttofind)
    local ok, txt = pcall(list_indication, deviceid)
    if ok and type(txt) == "string" and #txt > 0 then
        local line = findLineEndingWith(txt, txttofind)
        if line ~= nil then
            return line
        end
    end
    return ""
end

---Read the CNI page number from the line that ends with "/10", and press PREV PAGE once for each
---page after page 1.
---@return true
function DTC_C130_ExecCmd_SetCNIPage1()
    local str1 = findIndicatorByLineSuffix(8, "/10")

    local sk = string.sub(DTC_trim(str1), 1, -4)

    local curPsl = tonumber(sk)

    if curPsl == 1 then
        return true
    end

    for _ = 2, curPsl do
        DTC_ExecCommand(CNI.Id, CNI.PrevPage, 150, 1, 100)
    end

    return true
end

---Clear the CNI scratchpad and the first leg before the upload enters waypoints.
---@return true
function DTC_C130_ExecCmd_PreWaypointSafety()
    DTC_C130_ExecCmd_SetCNIPage1()

    -- Hold CLR for 5 seconds to clear any pending scratchpad input.
    DTC_ExecCommand(CNI.Id, CNI.CLR, -1, 1, 0)
    DTC_Wait(5000)
    DTC_ExecCommand(CNI.Id, CNI.CLR, -1, -1, 0)

    -- Requested cleanup sequence before waypoint entry.
    DTC_ExecCommand(CNI.Id, CNI.Legs, 150, 1, 100)
    DTC_ExecCommand(CNI.Id, CNI.LSK_R6, 150, 1, 100)
    DTC_ExecCommand(CNI.Id, CNI.DEL, 150, 1, 100)
    DTC_ExecCommand(CNI.Id, CNI.LSK_L1, 150, 1, 100)
    DTC_ExecCommand(CNI.Id, CNI.CLR, 150, 1, 100)

    return true
end

---@param params DTCFrameParams
function DTC_C130_AfterNextFrame(params)
    local mainPanel = GetDevice(0)
    local unusedBtn = mainPanel:get_argument_value(1166)
    if unusedBtn == 1 then
        params["uploadCommand"] = "1"
    end
end
