---@meta
-- Functions that DCS defines in the Export environment, where DCSDTC.lua runs.
-- https://wiki.hoggitworld.com/view/DCS_export

-- DCS defines these names, so they don't follow the naming rules in .luarc.json.
---@diagnostic disable: name-style-check

---A cockpit device, such as a radio or a display.
---@class Device
local Device = {}

---Act on a clickable cockpit control, as if the player clicked it.
---@param command integer Command ID from the aircraft's command_defs.lua
---@param value number
function Device:performClickableAction(command, value) end

---@param argument integer Draw argument ID
---@return number value
function Device:get_argument_value(argument) end

---@param command integer
---@param value number
function Device:SetCommand(command, value) end

---@param id integer Device ID from the aircraft's devices.lua
---@return Device
function GetDevice(id) end

---Return the text of a cockpit display as name and value lines separated by
---lines of dashes.
---@param id integer Indicator ID
---@return string
function list_indication(id) end

---@param command integer
---@param value? number
function LoSetCommand(command, value) end

---@class LoPosition
---@field x number
---@field y number
---@field z number

---@class LoSelfData
---@field Name string Aircraft type, such as "F-16C_50"
---@field LatLongAlt { Lat: number, Long: number, Alt: number }
---@field Position LoPosition

---@return LoSelfData?
function LoGetSelfData() end

---@return { p: LoPosition, x: LoPosition, y: LoPosition, z: LoPosition }
function LoGetCameraPosition() end

---@param x number
---@param z number
---@return number altitude Meters above sea level
function LoGetAltitude(x, z) end

---@param x number
---@param z number
---@return { latitude: number, longitude: number }
function LoLoCoordinatesToGeoCoordinates(x, z) end

---@return number seconds Model time since the mission started
function LoGetModelTime() end

---@return number seconds Mission start time since midnight
function LoGetMissionStartTime() end
