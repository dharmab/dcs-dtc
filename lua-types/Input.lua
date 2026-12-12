---@meta Input
-- DCS's input bindings module.

local Input = {}

---@return string
function Input.getKeyboardDeviceName() end

---@param deviceName string
---@return string[] keys
function Input.getDeviceKeys(deviceName) end

---@return { Actions: table<string, integer> }
function Input.getEnvTable() end

---@param command integer
---@return table[] combos
function Input.getUiLayerCommandKeyboardKeys(command) end

return Input
