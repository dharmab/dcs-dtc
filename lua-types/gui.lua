---@meta
-- Globals in the GameGUI hooks environment, where Hooks/DCSDTCHook.lua and
-- DCSDTC/hook.lua run, and in the Export environment.
-- https://wiki.hoggitworld.com/view/DCS_Control_API

-- DCS defines these names, so they don't follow the naming rules in .luarc.json.
---@diagnostic disable: name-style-check

---Writes to DCS's log, Saved Games\DCS\Logs\dcs.log.
log = {
    ALERT = 1,
    ERROR = 2,
    WARNING = 4,
    INFO = 8,
    DEBUG = 16,
    TRACE = 32,
}

---@param subsystem string
---@param level integer One of the log level constants, such as log.INFO
---@param message string
---@param ... any Arguments for string.format placeholders in message
function log.write(subsystem, level, message, ...) end

---@class DCSUserCallbacks
---@field onMissionLoadEnd? fun()
---@field onSimulationFrame? fun()
---@field onSimulationStop? fun()

DCS = {}

---@param callbacks DCSUserCallbacks
function DCS.setUserCallbacks(callbacks) end

---Stop key presses from reaching the simulator, such as while a text box has focus.
---@param keys? integer[] Keys to lock. All keys if omitted.
function DCS.lockKeyboardInput(keys) end

---@param release? boolean
function DCS.unlockKeyboardInput(release) end

---The Export environment's functions, callable from the GameGUI environment.
Export = {
    LoGetSelfData = LoGetSelfData,
    LoGetCameraPosition = LoGetCameraPosition,
    LoGetModelTime = LoGetModelTime,
    LoGetMissionStartTime = LoGetMissionStartTime,
}
