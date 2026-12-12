---@meta lfs
-- LuaFileSystem, which DCS provides as a global and as a module.
-- https://lunarmodules.github.io/luafilesystem/manual.html

lfs = {}

---DCS extension: return the Saved Games\DCS directory, with a trailing separator.
---@return string
function lfs.writedir() end

---@return string
function lfs.currentdir() end

return lfs
