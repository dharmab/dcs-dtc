---The text of a cockpit display, read with list_indication. Each key is the name of a display
---element, and each value is the element's text. DTC_GetDisplay joins the names of nested
---elements with dots, such as "HUD_Indication_bias.2.HUD_Window8_MasterMode.1".
---@alias DTCDisplay table<string, string>

---Write a line to Saved Games\DCS\Logs\DCSDTC.log.
---@param str string
function DTC_Log(str)
    DTC_logFile:write(str .. "\n")
    DTC_logFile:flush()
end

---Write an INFO line to dcs.log.
---@param str string
function DTC_DCSLogInfo(str)
    log.write("DCS-DTC", log.INFO, str)
end

---Write an ERROR line to dcs.log.
---@param str string
function DTC_DCSLogError(str)
    log.write("DCS-DTC", log.ERROR, str)
end

---Return the first line of text of each element of a cockpit display. A nested element's key is
---its own name, without the names of the elements that contain it.
---@param indicatorId integer
---@return DTCDisplay
function DTC_ParseDisplay(indicatorId) -- Based on code by [FSF]Ian
    local t = {}
    local li = list_indication(indicatorId)
    local m = li:gmatch("-----------------------------------------\n([^\n]+)\n([^\n]*)\n")
    while true do
        local name, value = m()
        if not name then
            break
        end
        t[name] = value
    end
    return t
end

---Split text into lines. Text after the last newline is dropped.
---@param s string
---@return string[]
function DTC_LinesToList(s)
    local i = 1
    local list = {}
    s:gsub("(.-)\n", function(line)
        list[i] = line
        i = i + 1
    end)
    return list
end

---Return a table without nested tables. Each nested value's key is the keys of the tables that
---contain it, joined with dots.
---@param table table
---@return table<string, any>
function DTC_FlattenTable(table)
    local flattened = {}
    for key, value in pairs(table) do
        if type(value) == "table" then
            local nestedFlattened = DTC_FlattenTable(value)
            for nestedKey, nestedValue in pairs(nestedFlattened) do
                flattened[key .. "." .. nestedKey] = nestedValue
            end
        else
            flattened[key] = value
        end
    end
    return flattened
end

---Remove whitespace from the start and end of a string.
---@param str string
---@return string
function DTC_TrimString(str)
    -- The parentheses return only the string, not the number of replacements.
    return (str:gsub("^%s*(.-)%s*$", "%1"))
end

---Split a string at any of the characters in `delimiter`. Empty parts are dropped.
---@param str string
---@param delimiter string Characters for a Lua pattern set, such as ","
---@return string[]
function DTC_SplitString(str, delimiter)
    local result = {}
    for token in string.gmatch(str, "[^" .. delimiter .. "]+") do
        table.insert(result, token)
    end
    return result
end

---Return all elements of a cockpit display, including nested elements. Returns an empty table if
---the display has no text.
---@param id integer Indicator ID
---@return DTCDisplay
function DTC_GetDisplay(id)
    local SEP = "-----------------------------------------"
    local s = list_indication(id)
    local err = false
    if not s then
        return {}
    end
    local curTable = {}
    local tables = { curTable }
    local strlist = DTC_LinesToList(s)
    if #strlist == 0 then
        return {}
    end
    local i = 1
    repeat
        if strlist[i] == SEP then
            i = i + 1
            while i <= #strlist and DTC_TrimString(strlist[i]) == "" do
                i = i + 1
            end
            local name = DTC_TrimString(strlist[i])
            i = i + 1
            local value = {}
            curTable[name] = value
            while i <= #strlist and strlist[i] ~= SEP and strlist[i] ~= "}" and strlist[i] ~= "children are {" do
                value[#value + 1] = DTC_TrimString(strlist[i])
                i = i + 1
            end
            if strlist[i] == "children are {" then
                local newTable = {}
                tables[#tables + 1] = newTable
                value[#value + 1] = newTable
                curTable = newTable
                i = i + 1
            end
        elseif strlist[i] == "}" then
            tables[#tables] = nil
            curTable = tables[#tables]
            i = i + 1
        else
            err = true
            DTC_DCSLogError("Unexpected output: " .. strlist[i])
            i = i + 1
        end
    until i > #strlist
    if err then
        DTC_DCSLogError(s)
    end
    return DTC_FlattenTable(curTable)
end

---Return the DTC name of the player's aircraft, such as "F16C". Returns the DCS name for an
---aircraft that DTC does not support, and "Unknown" if there is no player aircraft.
---@return string
function DTC_GetPlayerAircraftType()
    local data = LoGetSelfData()
    if data then
        local model = data["Name"]
        if model == "F-16C_50" then
            return "F16C"
        end
        if model == "FA-18C_hornet" then
            return "FA18C"
        end
        if model == "F-15ESE" then
            return "F15E"
        end
        if model == "AH-64D_BLK_II" then
            return "AH64D"
        end
        if model == "C-130J-30" then
            return "C130"
        end
        if model == "A-10C_2" then
            return "A10"
        end
        if model == "CH-47Fbl1" then
            return "CH47F"
        end
        if model == "AV8BNA" then
            return "AV8B"
        end
        if model == "F-14BU" then
            return "F14BU"
        end
        if model == "OH-58D" or model == "OH58D" then
            return "OH58D"
        end
        if model == "Ka-50 III" or model == "Ka-50" or model == "Ka-50_3" then
            return "KA50"
        end
        return model
    end
    return "Unknown"
end

---Return a value as Lua source, for debugging.
---@param val any
---@param name? string|number Written as `name = ` before the value
---@param skipnewlines? boolean
---@param depth? integer Number of spaces to indent
---@return string
function DTC_SerializeDisplay(val, name, skipnewlines, depth)
    skipnewlines = skipnewlines or false
    depth = depth or 0

    local tmp = string.rep(" ", depth)

    if name then
        tmp = tmp .. name .. " = "
    end

    if type(val) == "table" then
        tmp = tmp .. "{" .. (not skipnewlines and "\n" or "")

        for k, v in pairs(val) do
            tmp = tmp .. DTC_SerializeDisplay(v, k, skipnewlines, depth + 1) .. "," .. (not skipnewlines and "\n" or "")
        end

        tmp = tmp .. string.rep(" ", depth) .. "}"
    elseif type(val) == "number" then
        tmp = tmp .. tostring(val)
    elseif type(val) == "string" then
        tmp = tmp .. string.format("%q", val)
    elseif type(val) == "boolean" then
        tmp = tmp .. (val and "true" or "false")
    else
        tmp = tmp .. '"[inserializeable datatype:' .. type(val) .. ']"'
    end

    return tmp
end

---Write a display to DCSDTC.log, for debugging.
---@param display DTCDisplay
function DTC_DebugDisplay(display)
    local tbl = DTC_SerializeDisplay(display)
    DTC_Log(tbl)
end

---Write a display to Saved Games\DCS\Logs\DTC_<log>.log, for debugging.
---@param display DTCDisplay
---@param log string
function DTC_DebugDisplay2(display, log)
    local tbl = DTC_SerializeDisplay(display)
    DTC_Log2(tbl, log)
end

---Write the text of every cockpit display from `startId` to `endId` to
---Saved Games\DCS\Logs\DTC_<logName>.log, to find the indicator ID of a display.
---@param startId? integer Defaults to 1
---@param endId? integer Defaults to 6000
---@param logName? string Defaults to "indication_dump"
function DumpAllIndicationsToFile(startId, endId, logName)
    startId = startId or 1
    endId = endId or 6000
    logName = logName or "indication_dump"

    local path = lfs.writedir() .. [[Logs\DTC_]] .. logName .. ".log"
    local f = io.open(path, "w")
    if not f then
        return
    end

    for id = startId, endId do
        -- Not every ID in the range is a valid indicator ID, so list_indication runs in pcall.
        local ok, txt = pcall(list_indication, id)
        if ok and type(txt) == "string" and #txt > 0 then
            f:write(("Indicator ID: %d\n"):format(id))
            f:write(txt)
            if txt:sub(-1) ~= "\n" then
                f:write("\n")
            end
            f:write("\n-------------------------\n\n")
        end
    end

    f:flush()
    f:close()
end

---Replace Saved Games\DCS\Logs\DTC_<log>.log with `str`, for debugging. Writes the type name
---instead of a value that is not a string.
---@param str any
---@param log string
function DTC_Log2(str, log)
    if type(str) ~= "string" then
        str = type(str)
    end
    local path = lfs.writedir() .. [[Logs\DTC_]] .. log .. ".log"
    local f = assert(io.open(path, "w"), "DTC_Log2 could not open " .. path)
    f:write(str .. "\n")
    f:flush()
    f:close()
end

---Remove a UTF-8 byte order mark, control characters, and leading and trailing whitespace.
---Returns an empty string for a value that is not a string.
---@param s any
---@return string
function DTC_trim(s)
    if type(s) ~= "string" then
        return ""
    end
    s = s:gsub("^\239\187\191", "")
    s = s:gsub("[%z\1-\31\127]", "")
    return (s:gsub("^%s+", ""):gsub("%s+$", ""))
end
