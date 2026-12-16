dofile(lfs.writedir() .. "Scripts/DCSDTC/commonFunctions.lua")

-- Indicator IDs of AH-64D displays, for list_indication. The right MPD functions below read IDs
-- 9 and 13, which don't match this list.
-- 6 - Pilot left MPD
-- 8 - Pilot right MPD
-- 10 - CPG left MPD
-- 12 - CPG right MPD
-- 17 - Pilot radio panel
-- 18 - CPG radio panel

---The pilot's or the CPG's right MPD.
---@alias AH64DDisplay "MFD_PLT_RIGHT"|"MFD_CPG_RIGHT"

---@param display AH64DDisplay
---@return DTCDisplay
function DTC_AH64D_GetDisplay(display)
    if display == "MFD_PLT_RIGHT" then
        return DTC_AH64D_GetPilotRightMPD()
    elseif display == "MFD_CPG_RIGHT" then
        return DTC_AH64D_GetCPGRightMPD()
    end
    error("DTC_AH64D_GetDisplay has no display named " .. tostring(display))
end

---Return the device and command IDs of the right MPD that `display` names.
---@param display AH64DDisplay
---@return DTCDevices.AH64D.MFD_PLT_RIGHT|DTCDevices.AH64D.MFD_CPG_RIGHT
function DTC_AH64D_GetDevice(display)
    if display == "MFD_PLT_RIGHT" then
        return DTC_Devices.AH64D.MFD_PLT_RIGHT
    elseif display == "MFD_CPG_RIGHT" then
        return DTC_Devices.AH64D.MFD_CPG_RIGHT
    end
    error("DTC_AH64D_GetDevice has no device named " .. tostring(display))
end

---@return DTCDisplay
function DTC_AH64D_GetCPGRightMPD()
    return DTC_ParseDisplay(13)
end

---@return DTCDisplay
function DTC_AH64D_GetPilotRightMPD()
    return DTC_ParseDisplay(9)
end

---Return the free text of a point, or an empty string if the MPD shows the point's ID instead.
---@param str string
---@param id string Point ID, such as "W01"
---@return string
function DTC_AH64D_CleanFree(str, id)
    if str == id then
        return ""
    end
    return str
end

---Return the altitude in feet from the MPD text, such as "1200 FT".
---@param str string
---@return number?
function DTC_AH64D_CleanAlt(str)
    str = str:gsub("%s+", "")
    str = str:gsub("FT", "")
    return tonumber(str)
end

---Remove whitespace from a coordinate.
---@param str string
---@return string
function DTC_AH64D_CleanCoord(str)
    str = str:gsub("%s+", "")
    return str
end

---Return true if the display has `label` and its text is `value`.
---@param display AH64DDisplay
---@param label string
---@param value string
---@return boolean
function DTC_AH64D_CheckCondition_LabelEqual(display, label, value)
    local tbl = DTC_AH64D_GetDisplay(display)
    if tbl[label] == nil then
        return false
    end
    if tbl[label] == value then
        return true
    end
    return false
end

---A point that DTC_AH64D_ExecCmd_StoreCurrentCoords read from the MPD point pages.
---@class AH64DPoint
---@field id string Point ID, such as "W01"
---@field sequence number?
---@field type string Point type: W, H, C or T
---@field ident string
---@field free string
---@field coord string
---@field alt number?

---A point that the upload deletes.
---@class AH64DPointToDelete
---@field type string
---@field sequence integer

-- The AH-64D upload script calls DTC_AH64D_ExecCmd_StoreCurrentCoords, which sets both lists,
-- before the functions that read them.
---@type AH64DPoint[]
local points
---@type AH64DPointToDelete[]
local pointsToDelete

---@param type string
---@param sequence integer
function DTC_AH64D_ExecCmd_QueuePointToDelete(type, sequence)
    table.insert(pointsToDelete, {
        type = type,
        sequence = sequence,
    })
end

---@param type string
---@param sequence integer
---@return boolean
function DTC_AH64D_CheckCondition_IsPointQueuedToDelete(type, sequence)
    for _, v in pairs(pointsToDelete) do
        if v.type == type and v.sequence == sequence then
            return true
        end
    end
    return false
end

---Return true if the aircraft has a point of `type` with number `sequence`. Waypoints (W) and
---hazards (H) share their numbers.
---@param type string
---@param sequence integer
---@return boolean
function DTC_AH64D_CheckCondition_SequenceInUse(type, sequence)
    for _, v in pairs(points) do
        if
            v.sequence == sequence
            and (((v.type == "W" or v.type == "H") and (type == "W" or type == "H")) or (v.type == type))
        then
            return true
        end
    end
    return false
end

---Return true if the aircraft has a point with all of these values.
---@param type string
---@param sequence integer
---@param ident string
---@param free string
---@param coord string
---@param alt number
---@return boolean
function DTC_AH64D_CheckCondition_IsPointEqual(type, sequence, ident, free, coord, alt)
    for _, v in pairs(points) do
        if
            v.type == type
            and v.sequence == sequence
            and v.ident == ident
            and v.free == free
            and v.coord == coord
            and v.alt == alt
        then
            return true
        end
    end
    return false
end

---How an AH-64D function presses MPD buttons.
---@class AH64DButtonData
---@field delay number
---@field action number

---Read every point from the MPD point pages, and clear the list of points to delete. The function
---reads the points of the current point type, then presses T1 and T2 to read two more types.
---@param display AH64DDisplay
---@param data AH64DButtonData
function DTC_AH64D_ExecCmd_StoreCurrentCoords(display, data)
    local device = DTC_AH64D_GetDevice(display)
    points = {}
    pointsToDelete = {}

    DTC_AH64D_ExecCmd_StoreCurrentCoords_Priv(points, display, data)
    DTC_ExecCommand(device.Id, device.T1, data.delay, data.action)
    DTC_AH64D_ExecCmd_StoreCurrentCoords_Priv(points, display, data)
    DTC_ExecCommand(device.Id, device.T2, data.delay, data.action)
    DTC_AH64D_ExecCmd_StoreCurrentCoords_Priv(points, display, data)
end

---Add the points of the current point type to `coords`, and page through them with B3, up to 10
---pages.
---@param coords AH64DPoint[]
---@param display AH64DDisplay
---@param data AH64DButtonData
function DTC_AH64D_ExecCmd_StoreCurrentCoords_Priv(coords, display, data)
    local device = DTC_AH64D_GetDevice(display)
    local tempId
    local firstWptCurr
    local firstWptNext

    local tbl = DTC_AH64D_GetDisplay(display)

    for _ = 1, 10, 1 do
        firstWptCurr = tbl["PB24_21"] or ""
        tempId = firstWptCurr
        if tempId ~= "" then
            table.insert(coords, {
                id = tempId,
                sequence = tonumber(string.sub(tempId, 2)),
                type = string.sub(tempId, 1, 1),
                ident = tbl["LABEL 1"] or "",
                free = DTC_AH64D_CleanFree(tbl["LABEL 2"] or "", tempId),
                coord = DTC_AH64D_CleanCoord(tbl["LABEL 5"] or ""),
                alt = DTC_AH64D_CleanAlt(tbl["LABEL 6"] or ""),
            })
        end

        tempId = tbl["PB23_23"] or ""
        if tempId ~= "" then
            table.insert(coords, {
                id = tempId,
                sequence = tonumber(string.sub(tempId, 2)),
                type = string.sub(tempId, 1, 1),
                ident = tbl["LABEL 21"] or "",
                free = DTC_AH64D_CleanFree(tbl["LABEL 22"] or "", tempId),
                coord = DTC_AH64D_CleanCoord(tbl["LABEL 25"] or ""),
                alt = DTC_AH64D_CleanAlt(tbl["LABEL 26"] or ""),
            })
        end

        tempId = tbl["PB22_25"] or ""
        if tempId ~= "" then
            table.insert(coords, {
                id = tempId,
                sequence = tonumber(string.sub(tempId, 2)),
                type = string.sub(tempId, 1, 1),
                ident = tbl["LABEL 41"] or "",
                free = DTC_AH64D_CleanFree(tbl["LABEL 42"] or "", tempId),
                coord = DTC_AH64D_CleanCoord(tbl["LABEL 45"] or ""),
                alt = DTC_AH64D_CleanAlt(tbl["LABEL 46"] or ""),
            })
        end

        tempId = tbl["PB21_27"] or ""
        if tempId ~= "" then
            table.insert(coords, {
                id = tempId,
                sequence = tonumber(string.sub(tempId, 2)),
                type = string.sub(tempId, 1, 1),
                ident = tbl["LABEL 61"] or "",
                free = DTC_AH64D_CleanFree(tbl["LABEL 62"] or "", tempId),
                coord = DTC_AH64D_CleanCoord(tbl["LABEL 65"] or ""),
                alt = DTC_AH64D_CleanAlt(tbl["LABEL 66"] or ""),
            })
        end

        tempId = tbl["PB20_29"] or ""
        if tempId ~= "" then
            table.insert(coords, {
                id = tempId,
                sequence = tonumber(string.sub(tempId, 2)),
                type = string.sub(tempId, 1, 1),
                ident = tbl["LABEL 81"] or "",
                free = DTC_AH64D_CleanFree(tbl["LABEL 82"] or "", tempId),
                coord = DTC_AH64D_CleanCoord(tbl["LABEL 85"] or ""),
                alt = DTC_AH64D_CleanAlt(tbl["LABEL 86"] or ""),
            })
        end

        tempId = tbl["PB19_31"] or ""
        if tempId ~= "" then
            table.insert(coords, {
                id = tempId,
                sequence = tonumber(string.sub(tempId, 2)),
                type = string.sub(tempId, 1, 1),
                ident = tbl["LABEL 101"] or "",
                free = DTC_AH64D_CleanFree(tbl["LABEL 102"] or "", tempId),
                coord = DTC_AH64D_CleanCoord(tbl["LABEL 105"] or ""),
                alt = DTC_AH64D_CleanAlt(tbl["LABEL 106"] or ""),
            })
        end

        DTC_ExecCommand(device.Id, device.B3, data.delay, data.action)

        tbl = DTC_AH64D_GetDisplay(display)
        firstWptNext = tbl["PB24_21"] or ""

        if firstWptNext == "" then
            break
        end

        local exists = false
        for _, v in pairs(coords) do
            if v.id == firstWptNext then
                exists = true
                break
            end
        end

        if exists then
            break
        end
    end
end

---@param display AH64DDisplay
---@return boolean
function DTC_AH64D_CheckCondition_RouteEmpty(display)
    local tbl = DTC_AH64D_GetDisplay(display)
    local r5 = tbl["PB11_45"] or ""
    local r4 = tbl["PB10_43"] or ""
    local r3 = tbl["PB9_41"] or ""
    local r2 = tbl["PB8_39"] or ""

    return r5 == "END" and r4 == "" and r3 == "" and r2 == ""
end

---@param display AH64DDisplay
---@return boolean
function DTC_AH64D_CheckCondition_CannotDeletePoint(display)
    local tbl = DTC_AH64D_GetDisplay(display)
    local str = tbl["PB21_45"] or ""
    return str ~= "NO"
end

---Press the right MPD button next to END.
---@param display AH64DDisplay
---@param data AH64DButtonData
function DTC_AH64D_ExecCmd_ClickEnd(display, data)
    local device = DTC_AH64D_GetDevice(display)
    local tbl = DTC_AH64D_GetDisplay(display)
    local r5 = tbl["PB11_47"] or ""
    local r4 = tbl["PB10_45"] or ""
    local r3 = tbl["PB9_43"] or ""
    local r2 = tbl["PB8_41"] or ""

    local button = 0
    if r5 == "END" then
        button = device.R5
    elseif r4 == "END" then
        button = device.R4
    elseif r3 == "END" then
        button = device.R3
    elseif r2 == "END" then
        button = device.R2
    end

    DTC_ExecCommand(device.Id, button, data.delay, data.action)
end

---@param params DTCFrameParams
function DTC_AH64D_AfterNextFrame(params)
    local mainPanel = GetDevice(0)
    local pilotDefog = mainPanel:get_argument_value(356)
    local cpgDefog = mainPanel:get_argument_value(394)

    if pilotDefog == 1 then
        params["uploadCommand"] = "1"
        params["pilot"] = "1"
    end
    if cpgDefog == 1 then
        params["uploadCommand"] = "1"
        params["cpg"] = "1"
    end
end
