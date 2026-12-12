---@meta terrain
-- DCS's terrain module, for the map of the current mission.

local Terrain = {}

---@param x number Meters north
---@param z number Meters east
---@return number height Meters above sea level, at the sea floor over water
---@return number depth
function Terrain.GetSurfaceHeightWithSeabed(x, z) end

---@param x number Meters north
---@param z number Meters east
---@return number latitude
---@return number longitude
function Terrain.convertMetersToLatLon(x, z) end

return Terrain
