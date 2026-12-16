---@meta lfs
-- LuaFileSystem, which DCS provides as a global and as a module.
-- https://lunarmodules.github.io/luafilesystem/manual.html

-- DCS defines these names, so they don't follow the naming rules in .luarc.json.
---@diagnostic disable: name-style-check

lfs = {}

---DCS extension: return the Saved Games\DCS directory, with a trailing separator.
---@return string
function lfs.writedir() end

---@return string
function lfs.currentdir() end

return lfs
