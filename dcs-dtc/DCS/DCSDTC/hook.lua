local Terrain = require("terrain")
local lfs = require("lfs")
local socket = require("socket")

---Run a script in Saved Games\DCS and return its result. Logs the error to dcs.log and raises it if
---the script can't be loaded.
---@param path string Path relative to Saved Games\DCS
---@return any
function DTCLoadFile(path)
    local f, err = loadfile(lfs.writedir() .. path)
    if err then
        log.write("DCS-DTC", log.ERROR, err)
    end
    return assert(f, err)()
end

---@type DTCWptCapture
local DTCCaptureDialog = dofile(lfs.writedir() .. "Scripts/DCSDTC/wptCapture.lua")
---@type DTCWptCapturePP
local DTCCapturePP = dofile(lfs.writedir() .. "Scripts/DCSDTC/wptCapturePP.lua")
---@type DTCWptCaptureF15E
local DTCCaptureF15E = DTCLoadFile("Scripts/DCSDTC/wptCaptureF15E.lua")
---@type DTCWptCaptureAH64D
local DTCCaptureAH64D = DTCLoadFile("Scripts/DCSDTC/wptCaptureAH64D.lua")
---@type DTCUploadInProgress
local DTCUploadInProgressDlg = DTCLoadFile("Scripts/DCSDTC/uploadInProgress.lua")
---@type DTCKneeboard
local DTCKneeboard = DTCLoadFile("Scripts/DCSDTC/kneeboard.lua")

---A coordinate captured from the F10 map or the player's position.
---@class DTCCoord
---@field string string Formatted latitude, longitude, and elevation in feet
---@field latitude number
---@field longitude number
---@field elevation string Feet
---@field target boolean True for a target point
---@field extra? DTCCoordExtra
---@field sequence? integer
---@field pp? boolean
---@field ppStation? integer
---@field ppNumber? integer
---@field smart? boolean
---@field smartStation? string F-15E station label, such as "L WING"

---Values of a captured coordinate for the F-15E routes and offsets, and the AH-64D point types.
---@class DTCCoordExtra
---@field route? string F-15E route: A, B or C
---@field isOffset? boolean True for an F-15E offset or aimpoint
---@field offsetNumber? integer
---@field parentWpt? DTCCoord The point that an offset belongs to
---@field pointType? string AH-64D point type, such as "WP"
---@field identifier? string AH-64D point identifier, such as "CC"
---@field free? string AH-64D free text

---@class DTCHook
---@field logFile file*?
---@field currentCoord DTCCoord?
---@field coordList DTCCoord[]
---@field lastWpt DTCCoord?
---@field lastNonOffsetWpt DTCCoord?
---@field udpSocketSend UDPSocket?
---@field udpSocketReceive UDPSocket?
---@field captureDialog DTCWptCapture?
---@field capturePPDialog DTCWptCapturePP?
---@field captureF15EDialog DTCWptCaptureF15E?
---@field captureAH64DDialog DTCWptCaptureAH64D?
---@field uploadInProgressDialog DTCUploadInProgress?
---@field kneeboardDialog DTCKneeboard?
---@field reloadPending boolean
local DTCHook = {
    logFile = nil,
    inMission = false,

    currentCoord = nil,
    coordList = {},
    coordListCount = 0,

    udpSocketSend = nil,
    udpPortDTCApp = 43002,

    udpSocketReceive = nil,
    udpReceivePort = 43001,

    captureDialog = nil,
    capturePPDialog = nil,
    captureF15EDialog = nil,
    captureAH64DDialog = nil,
    uploadInProgressDialog = nil,
    kneeboardDialog = nil,

    currentAircraft = nil,

    lastWptAdded = nil,
    lastNonOffsetWpt = nil,
}

-- #########
-- FUNCTIONS
-- #########

---Write a line to Saved Games\DCS\Logs\DCSDTCHook.log.
---@param str string
function DTCHook:log(str)
    self.logFile:write(str .. "\n")
    self.logFile:flush()
end
---@param lastWpt DTCCoord?
function DTCHook:setLastWptAdded(lastWpt)
    self.lastWpt = lastWpt
    if self.captureDialog ~= nil then
        self.captureDialog:setLastWptAdded(lastWpt)
    end
end
---@param lastNonOffsetWpt DTCCoord?
function DTCHook:setLastNonOffsetWptAdded(lastNonOffsetWpt)
    self.lastNonOffsetWpt = lastNonOffsetWpt
end
---Add the coordinate at the camera position to the list.
---@param tgt boolean True for a target point
---@param extra? DTCCoordExtra
function DTCHook:addCoord(tgt, extra)
    if self.currentCoord ~= nil then
        self.currentCoord.target = tgt
        self.currentCoord.extra = extra
        self.currentCoord.sequence = self.coordListCount + 1
        self.coordListCount = self.coordListCount + 1
        if self.currentCoord.extra and self.currentCoord.extra.route and self.currentCoord.extra.isOffset ~= true then
            self:setLastNonOffsetWptAdded(self.currentCoord)
        end
        if self.currentCoord.extra and self.currentCoord.extra.isOffset == true then
            self.currentCoord.extra.offsetNumber = 1
            for i = #self.coordList, 1, -1 do
                local coord = self.coordList[i]
                if coord.extra and coord.extra.isOffset == true and coord.extra.parentWpt == self.lastNonOffsetWpt then
                    self.currentCoord.extra.offsetNumber = coord.extra.offsetNumber + 1
                    break
                end
            end
            if self.currentCoord.extra.offsetNumber > 7 then
                return
            end
            self.currentCoord.target = self.lastWpt.target
            self.currentCoord.extra.parentWpt = self.lastNonOffsetWpt
        end
        self:setLastWptAdded(self.currentCoord)
        table.insert(self.coordList, self.currentCoord)
        self:updateCoordListBox()
        self:updateCurrentCoord()
    end
end

---Add the coordinate at the camera position as an F/A-18 pre-planned target, replacing the
---station's previous target with the same number.
---@param station integer
---@param pp integer Pre-planned program number
function DTCHook:addPPCoord(station, pp)
    if self.currentCoord ~= nil then
        self.currentCoord.pp = true
        self.currentCoord.ppStation = station
        self.currentCoord.ppNumber = pp

        for k, v in pairs(self.coordList) do
            if v.ppStation == station and v.ppNumber == pp then
                self.coordList[k] = self.currentCoord
                self:updateCoordListBox()
                self:updateCurrentCoord()
                return
            end
        end

        table.insert(self.coordList, self.currentCoord)
        self:updateCoordListBox()
        self:updateCurrentCoord()
    end
end

function DTCHook:resetAllPP()
    local str = '{"resetAllPP":"true"}'
    self:sendData(str)
end

---Add the coordinate at the camera position as an F-15E smart weapon target, replacing the
---station's previous target.
---@param station string Station label, such as "L WING"
function DTCHook:addSmartCoord(station)
    if self.currentCoord ~= nil then
        self.currentCoord.smart = true
        self.currentCoord.smartStation = station

        for k, v in pairs(self.coordList) do
            if v.smartStation == station then
                self.coordList[k] = self.currentCoord
                self:updateCoordListBox()
                self:updateCurrentCoord()
                return
            end
        end

        table.insert(self.coordList, self.currentCoord)
        self:updateCoordListBox()
        self:updateCurrentCoord()
    end
end

---@param pointType string
---@param identifier string
---@param free string?
function DTCHook:addApacheCoord(pointType, identifier, free)
    self:addCoord(false, { pointType = pointType, identifier = identifier, free = free })
end

function DTCHook:resetAllSmart()
    local str = '{"resetAllSmart":"true"}'
    self:sendData(str)
end

function DTCHook:updateCurrentCoord()
    local pos = Export.LoGetCameraPosition().p
    local alt = Terrain.GetSurfaceHeightWithSeabed(pos.x, pos.z)
    local lat, lon = Terrain.convertMetersToLatLon(pos.x, pos.z)
    local result = self:formatCoord(lat, lon, alt)
    self.currentCoord = result
    self.captureDialog:setCoordLabel(result.string)
end

function DTCHook:clearCoords()
    self.coordList = {}
    self.coordListCount = 0
    self:setLastWptAdded(nil)
    self:setLastNonOffsetWptAdded(nil)
    self:updateCoordListBox()
end

function DTCHook:updateCoordListBox()
    if self:isApache() then
        self:updateCoordListBoxApache()
        return
    end

    local text = ""
    for _, v in pairs(self.coordList) do
        local route = ""
        if v.extra and v.extra.route then
            route = v.extra.route
        end
        local type = "STP  " .. route
        local sequence = ""
        if v.sequence then
            sequence = string.format("%02d", v.sequence) .. "  "
        end
        if v.target then
            type = "TGT  " .. route
        end
        if v.pp then
            type = "STA" .. v.ppStation .. " PP" .. v.ppNumber
        end
        if v.smart then
            type = v.smartStation .. "    "
        end
        if v.extra and v.extra.isOffset == true and v.extra.parentWpt.target == true then
            type = "OFST " .. route
        end
        if v.extra and v.extra.isOffset == true and v.extra.parentWpt.target ~= true then
            type = "AIM  " .. route
        end
        text = text .. type .. " " .. sequence .. v.string .. "\n"
    end
    self.captureDialog:setCoordListBox(text)
end

function DTCHook:updateCoordListBoxApache()
    local text = ""
    for _, v in pairs(self.coordList) do
        local type = "WP"
        if v.extra and v.extra.pointType then
            type = v.extra.pointType
        elseif v.target then
            type = "TG"
        end

        local identifier = "WP"
        if v.extra and v.extra.identifier then
            identifier = v.extra.identifier
        elseif v.target then
            identifier = "TG"
        end

        local free = "   "
        if v.extra and v.extra.free then
            free = v.extra.free
        end

        local sequence = ""
        if v.sequence then
            sequence = string.format("%02d", v.sequence) .. "  "
        end

        text = text .. type .. " " .. identifier .. " " .. free .. " " .. sequence .. v.string .. "\n"
    end
    self.captureDialog:setCoordListBox(text)
end

---Return a coordinate with its text in degrees and decimal minutes.
---@param lat number
---@param lon number
---@param el number Meters
---@return DTCCoord
function DTCHook:formatCoord(lat, lon, el)
    local originaLat = lat
    local originalLon = lon
    local latH = "N"
    local lonH = "E"

    if lat < 0 then
        latH = "S"
        lat = -lat
    end

    if lon < 0 then
        lonH = "W"
        lon = -lon
    end

    local latG = math.floor(lat)
    local latM = lat * 60 - latG * 60
    local lonG = math.floor(lon)
    local lonM = lon * 60 - lonG * 60

    local latitude = string.format("%s %02d°%06.3f’", latH, latG, latM)
    local longitude = string.format("%s %03d°%06.3f’", lonH, lonG, lonM)
    local elevation = string.format("%.0f", el * 3.28084)

    return {
        string = latitude .. " " .. longitude .. " " .. elevation .. "ft",
        latitude = originaLat,
        longitude = originalLon,
        elevation = elevation,
        target = false,
    }
end

---Send the kneeboard notes to the DTC app.
---@param presetName string
---@param data string
function DTCHook:updateKneeboardNotes(presetName, data)
    self:sendData("preset_name:" .. presetName .. "|kneeboard_notes:" .. data)
end

---Send a UDP datagram to the DTC app.
---@param data string
function DTCHook:sendData(data)
    if self.udpSocketSend == nil then
        self.udpSocketSend = socket.udp()
        self.udpSocketSend:settimeout(0)
    end

    local _, err = self.udpSocketSend:sendto(data, "127.0.0.1", self.udpPortDTCApp)
    if err ~= nil then
        self:log("Error: " .. err)
    end
end

---Read a datagram from DCSDTC.lua or the DTC app, if one arrived, and act on it.
function DTCHook:receiveData()
    if self.udpSocketReceive == nil then
        self.udpSocketReceive = socket.udp()
        local result, err = self.udpSocketReceive:setsockname("127.0.0.1", self.udpReceivePort)
        if result ~= 1 then
            self:log("Error 1: " .. err)
        end
        self.udpSocketReceive:settimeout(0)
    end
    local data, err2 = self.udpSocketReceive:receive(8192)
    if err2 ~= nil and err2 ~= "timeout" then
        self:log("Error 2: " .. err2)
    end
    if data ~= nil then
        if data == "showuploadinprogress" then
            self:showUploadInProgress()
        elseif data == "hideuploadinprogress" then
            self:hideUploadInProgress()
        else
            local kbpresetname = "preset_name:"
            local kbinfoprefix = "kneeboard_info:"
            local kbnotesprefix = "kneeboard_notes:"
            local messageprefix = "show_message:"
            if string.sub(data, 1, string.len(kbpresetname)) == kbpresetname then
                self.kneeboardDialog:setPresetName(string.sub(data, string.len(kbpresetname) + 1))
            elseif string.sub(data, 1, string.len(kbinfoprefix)) == kbinfoprefix then
                self.kneeboardDialog:setInfoText(string.sub(data, string.len(kbinfoprefix) + 1))
            elseif string.sub(data, 1, string.len(kbnotesprefix)) == kbnotesprefix then
                self.kneeboardDialog:setNotesText(string.sub(data, string.len(kbnotesprefix) + 1))
            elseif string.sub(data, 1, string.len(messageprefix)) == messageprefix then
                self.uploadInProgressDialog:showMessage(string.sub(data, string.len(messageprefix) + 1))
            end
        end
    end
end

---Send the captured coordinates to the DTC app as JSON.
---@param upload boolean True to upload them to the aircraft
---@param jetOnly boolean True to upload them without adding them to the preset
function DTCHook:sendToDTC(upload, jetOnly)
    local str = '{"upload":"' .. tostring(upload) .. '","jetOnly":"' .. tostring(jetOnly) .. '","data":['
    for _, v in pairs(self.coordList) do
        local json = "{"
            .. '"latitude":"'
            .. v.latitude
            .. '"'
            .. ',"longitude":"'
            .. v.longitude
            .. '"'
            .. ',"elevation":"'
            .. v.elevation
            .. '"'
            .. ',"target":"'
            .. tostring(v.target)
            .. '"'

        if v.extra and v.extra.route then
            json = json .. ',"route":"' .. v.extra.route .. '"'
        end

        if v.extra and v.extra.isOffset then
            json = json .. ',"isOffset":"' .. tostring(v.extra.isOffset) .. '"'
        end

        if v.extra and v.extra.pointType then
            json = json .. ',"pointType":"' .. v.extra.pointType .. '"'
        end

        if v.extra and v.extra.identifier then
            json = json .. ',"identifier":"' .. v.extra.identifier .. '"'
        end

        if v.extra and v.extra.free then
            json = json .. ',"free":"' .. v.extra.free .. '"'
        end

        if v.pp then
            json = json
                .. ',"pp":"'
                .. tostring(v.pp)
                .. '"'
                .. ',"ppStation":'
                .. tostring(v.ppStation)
                .. ',"ppNumber":'
                .. tostring(v.ppNumber)
        end

        if v.smart then
            json = json
                .. ',"smart":"'
                .. tostring(v.smart)
                .. '"'
                .. ',"smartStation":"'
                .. tostring(v.smartStation)
                .. '"'
        end

        json = json .. "}"
        str = str .. json .. ","
    end
    str = str .. "]}"
    self:sendData(str)
end

---@return boolean
function DTCHook:isApache()
    return self:getAircraftType() == "AH64D"
end

-- ######
-- DIALOG
-- ######

---@param skin string File name in Scripts\DCSDTC\Skins, without .lua
---@return table
function DTCHook:getSkin(skin)
    return DTCLoadFile("Scripts/DCSDTC/Skins/" .. skin .. ".lua")
end

function DTCHook:createDialogs()
    self.captureDialog = DTCCaptureDialog
    self.captureDialog:init(self)

    self.capturePPDialog = DTCCapturePP
    self.capturePPDialog:init(self)

    self.captureF15EDialog = DTCCaptureF15E
    self.captureF15EDialog:init(self)

    self.captureAH64DDialog = DTCCaptureAH64D
    self.captureAH64DDialog:init(self)

    self.kneeboardDialog = DTCKneeboard
    self.kneeboardDialog:init(self)

    self.uploadInProgressDialog = DTCUploadInProgressDlg
    self.uploadInProgressDialog:init(self)
end

function DTCHook:destroyDialogs()
    if self.captureDialog then
        self.captureDialog:destroy()
        self.captureDialog = nil
    end
    if self.capturePPDialog then
        self.capturePPDialog:destroy()
        self.capturePPDialog = nil
    end
    if self.captureF15EDialog then
        self.captureF15EDialog:destroy()
        self.captureF15EDialog = nil
    end
    if self.captureAH64DDialog then
        self.captureAH64DDialog:destroy()
        self.captureAH64DDialog = nil
    end
    if self.kneeboardDialog then
        self.kneeboardDialog:destroy()
        self.kneeboardDialog = nil
    end
    if self.uploadInProgressDialog then
        self.uploadInProgressDialog:destroy()
        self.uploadInProgressDialog = nil
    end
end

function DTCHook:showHideCapture()
    if self.uploadInProgressDialog.visible then
        return
    end
    if self.captureDialog.visible then
        self:hideCapture()
    else
        if self.inMission == false then
            return
        end
        self.captureDialog:show(self)
    end
end

function DTCHook:hideCapture()
    self.captureDialog:hide()

    if not self.captureDialog.visible then
        self.capturePPDialog:hide()
        self.captureF15EDialog:hide()
        self.captureAH64DDialog:hide()
    end
end

function DTCHook:showKneeboard()
    self.kneeboardDialog:show()
end

function DTCHook:hideKneeboard()
    self.kneeboardDialog:hide()
end

function DTCHook:addButton()
    self:addCoord(false)
end

function DTCHook:addTGTButton()
    self:addCoord(true)
end

function DTCHook:clearButton()
    self:clearCoords()
end

function DTCHook:removeButton()
    local removedCoord = table.remove(self.coordList)
    if removedCoord == nil then
        self:setLastNonOffsetWptAdded(nil)
        self:setLastWptAdded(nil)
        self:updateCoordListBox()
        return
    end

    self.coordListCount = math.max(0, self.coordListCount - 1)

    if removedCoord == self.lastNonOffsetWpt then
        local lastNonOffsetWpt = nil
        for i = #self.coordList, 1, -1 do
            local coord = self.coordList[i]
            if coord.extra and coord.extra.route and coord.extra.isOffset ~= true then
                lastNonOffsetWpt = coord
                break
            end
        end
        self:setLastNonOffsetWptAdded(lastNonOffsetWpt)
    end

    -- setLastWptAdded stores the tracked waypoint in self.lastWpt.
    if removedCoord == self.lastWpt then
        local lastWpt = nil
        for i = #self.coordList, 1, -1 do
            local coord = self.coordList[i]
            -- Only addCoord assigns a sequence and updates lastWpt.
            if coord.sequence ~= nil then
                lastWpt = coord
                break
            end
        end
        self:setLastWptAdded(lastWpt)
    end

    self:updateCoordListBox()
end

function DTCHook:sendToDTCButton()
    self:sendToDTC(false, false)
end

function DTCHook:sendToJetButton()
    self:sendToDTC(true, false)
end

function DTCHook:sendToJetOnlyButton()
    self:sendToDTC(true, true)
end

function DTCHook:addPPButton()
    if self.capturePPDialog.visible then
        self.capturePPDialog:hide()
    else
        self.capturePPDialog:show()
    end
end

function DTCHook:addSmartButton()
    if self.captureF15EDialog.visible then
        self.captureF15EDialog:hide()
    else
        self.captureF15EDialog:show()
    end
end

---@param station integer
---@param pp integer
function DTCHook:addPPCoordButton(station, pp)
    self:addPPCoord(station, pp)
end

---@param station string
function DTCHook:addSmartCoordButton(station)
    self:addSmartCoord(station)
end

---@param route string
function DTCHook:addButtonF15E(route)
    self:addCoord(false, { route = route })
end

---@param route string
function DTCHook:addTGTButtonF15E(route)
    self:addCoord(true, { route = route })
end

---@param route string
function DTCHook:addOFSTButtonF15E(route)
    self:addCoord(true, { route = route, isOffset = true })
end

function DTCHook:addButtonApache()
    if self.captureAH64DDialog.visible then
        self.captureAH64DDialog:hide()
    else
        self.captureAH64DDialog:show()
    end
end

---Return the DTC name of the player's aircraft, such as "F16C", or an empty string for an
---aircraft that DTC does not support.
---@return string
function DTCHook:getAircraftType()
    local ac = Export.LoGetSelfData()
    if ac then
        local acName = ac["Name"]
        if acName == "F-16C_50" then
            return "F16C"
        end
        if acName == "FA-18C_hornet" then
            return "FA18C"
        end
        if acName == "F-15ESE" then
            return "F15E"
        end
        if acName == "AH-64D_BLK_II" then
            return "AH64D"
        end
        if acName == "C-130J-30" then
            return "C130"
        end
        if acName == "A-10C_2" then
            return "A10"
        end
        if acName == "CH-47Fbl1" then
            return "CH47F"
        end
        if acName == "AV8BNA" then
            return "AV8B"
        end
        if acName == "F-14BU" then
            return "F14BU"
        end
        if acName == "OH-58D" or acName == "OH58D" then
            return "OH58D"
        end
        if acName == "Ka-50 III" or acName == "Ka-50" or acName == "Ka-50_3" then
            return "KA50"
        end
    end
    return ""
end

function DTCHook:checkAircraftTypeChanged()
    local acType = self:getAircraftType()
    if self.currentAircraft == nil then
        self.currentAircraft = acType
    end

    if self.currentAircraft ~= acType then
        self.currentAircraft = acType
        if self.captureDialog ~= nil then
            self:hideCapture()
        end
        if self.kneeboardDialog ~= nil then
            self:hideKneeboard()
        end
    end
end

-- #############
-- DCS CALLBACKS
-- #############

function DTCHook:showUploadInProgress()
    self.captureDialog:hide()
    self.capturePPDialog:hide()
    self.captureF15EDialog:hide()
    self.captureAH64DDialog:hide()
    self.uploadInProgressDialog:show()
end

function DTCHook:hideUploadInProgress()
    self.uploadInProgressDialog:hide()
end

function DTCHook:onMissionLoadEnd()
    self:createDialogs()
    self.inMission = true
end

function DTCHook:onSimulationFrame()
    if self.inMission then
        self:checkAircraftTypeChanged()
        if self.captureDialog.visible then
            self:updateCurrentCoord()
        end
        self:receiveData()
        self.uploadInProgressDialog:update()
    end
end

function DTCHook:onSimulationStop()
    self:clearCoords()
    self.captureDialog:hide()
    self.capturePPDialog:hide()
    self.captureF15EDialog:hide()
    self.captureAH64DDialog:hide()
    self.uploadInProgressDialog:hide()
    self.kneeboardDialog:hide()
    self.inMission = false
end

---Return true if the player pressed the reload hot key.
---@return boolean
function DTCHook:needReload()
    if self.captureDialog then
        return self.captureDialog.reloadPending
    end
    return false
end

function DTCHook:dispose()
    self:destroyDialogs()

    if self.udpSocketSend then
        self.udpSocketSend:close()
        self.udpSocketSend = nil
    end
    if self.udpSocketReceive then
        self.udpSocketReceive:close()
        self.udpSocketReceive = nil
    end
    self.reloadPending = false
end

return DTCHook
