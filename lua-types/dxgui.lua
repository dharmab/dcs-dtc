---@meta dxgui
-- DCS's GUI library. The stubs declare only what DTC uses. DCS has no
-- documentation for it; the source is in the DCS installation's Scripts and
-- dxgui directories.

local dxgui = {}

---A GUI control, such as a button, text box, or list box.
---@class Widget
local Widget = {}

---@param visible boolean
function Widget:setVisible(visible) end

---@param text string
function Widget:setText(text) end

---@return string
function Widget:getText() end

---@param width number
---@param height number
function Widget:setSize(width, height) end

---@param x number
---@param y number
function Widget:setPosition(x, y) end

---@param x number
---@param y number
---@param width number
---@param height number
function Widget:setBounds(x, y, width, height) end

---@return number x
---@return number y
---@return number width
---@return number height
function Widget:getBounds() end

---@param skin table
function Widget:setSkin(skin) end

---@param focused boolean
function Widget:setFocused(focused) end

---@return boolean
function Widget:getFocused() end

---@param readOnly boolean
function Widget:setReadOnly(readOnly) end

---@param callback fun(self: Widget, x: number, y: number, button: integer)
function Widget:addMouseUpCallback(callback) end

---@param callback fun(self: Widget)
function Widget:addChangeCallback(callback) end

---@param callback fun(self: Widget, keyName: string, unicode: integer)
function Widget:addKeyDownCallback(callback) end

---@param callback fun(self: Widget)
function Widget:addFocusCallback(callback) end

---List box methods.
---@param item Widget
function Widget:insertItem(item) end

---@param index integer
---@return Widget
function Widget:getItem(index) end

---@return Widget?
function Widget:getSelectedItem() end

---@param item Widget
function Widget:selectItem(item) end

function Widget:clear() end

---A top-level window. A dialog loaded from a .dlg file has a field for each
---named control in the file.
---@class Window: Widget
---@field [string] Widget
local Window = {}

---@param hasCursor boolean
function Window:setHasCursor(hasCursor) end

---@param hotKey string Such as "Ctrl+Shift+d"
---@param callback fun()
function Window:addHotKeyCallback(hotKey, callback) end

function Window:destroy() end

---@return number width
---@return number height
function dxgui.GetScreenSize() end

---@param event "down"|"up"|"move"
---@param callback fun(x: number, y: number, button: integer)
function dxgui.AddMouseCallback(event, callback) end

return dxgui
