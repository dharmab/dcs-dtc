local dxgui = require("dxgui")
local DialogLoader = require("DialogLoader")
local lfs = require("lfs")
local Input = require("Input")

local TEXTBOX_MODE_INFO = 1
local TEXTBOX_MODE_NOTES = 2

local THEME_LIGHT = 1
local THEME_DARK = 2
local THEME_AUTO = 3

---@class DTCKneeboard
---@field dialog Window?
---@field callback DTCHook?
local DTCKneeboard = {
    width = 660,
    height = 800,
    dialog = nil,
    visible = false,

    notesLightSkin = nil,
    notesDarkSkin = nil,
    infoLightSkin = nil,
    infoDarkSkin = nil,

    infoText = "",
    notesText = "",
    presetName = "",

    textboxMode = TEXTBOX_MODE_INFO,
    theme = THEME_LIGHT,

    keyboardLocked = false,
    callback = nil,
}

---Create the dialog, hidden.
---@param eventCallback DTCHook
function DTCKneeboard:init(eventCallback)
    self.callback = eventCallback

    dxgui.AddMouseCallback("down", function(x, y)
        if self.visible then
            local winX, winY, winW, winH = self.dialog:getBounds()
            if x < winX or x > (winX + winW) or y < winY or y > (winY + winH) then
                self:unlockKeyboardInput()
            end
        end
    end)

    self:initDialog(eventCallback)
end

---@param eventCallback DTCHook
function DTCKneeboard:initDialog(eventCallback)
    local screenWidth, screenHeight = dxgui.GetScreenSize()
    local x = screenWidth - self.width - 50
    local y = (screenHeight / 2) - self.height / 2

    self.dialog = DialogLoader.spawnDialogFromFile(lfs.writedir() .. "Scripts\\DCSDTC\\kneeboard.dlg")
    self.dialog:setVisible(true)
    self.dialog:setBounds(math.floor(x), math.floor(y), self.width, self.height)
    self.dialog:addHotKeyCallback("Ctrl+Shift+k", function()
        self:showHide()
    end)

    self.notesLightSkin = eventCallback:getSkin("kneeboardNotesLightSkin")
    self.notesDarkSkin = eventCallback:getSkin("kneeboardNotesDarkSkin")
    self.infoLightSkin = eventCallback:getSkin("kneeboardInfoLightSkin")
    self.infoDarkSkin = eventCallback:getSkin("kneeboardInfoDarkSkin")

    self.dialog.btnInfo:addMouseUpCallback(function()
        self:switchToInfo()
    end)
    self.dialog.btnNotes:addMouseUpCallback(function()
        self:switchToNotes()
    end)
    self.dialog.btnClose:addMouseUpCallback(function()
        self:hide()
    end)

    self.dialog.btnLight:addMouseUpCallback(function()
        self:switchToLight()
    end)
    self.dialog.btnDark:addMouseUpCallback(function()
        self:switchToDark()
    end)
    self.dialog.btnAuto:addMouseUpCallback(function()
        self:switchToAuto()
    end)

    self.dialog.textbox:addFocusCallback(function()
        self:textboxFocused()
    end)
    self.dialog.textbox:addKeyDownCallback(function(_, key)
        self:textboxKeyPressed(key)
    end)
    self.dialog.textbox:addChangeCallback(function()
        self:updateNotes()
    end)

    self:switchToAuto()
    self:switchToInfo()
    self:hide()
end

function DTCKneeboard:updateNotes()
    if self.textboxMode == TEXTBOX_MODE_NOTES then
        local notes = self.dialog.textbox:getText()
        if notes ~= self.notesText then
            self.notesText = notes
            self.callback:updateKneeboardNotes(self.presetName, notes)
        end
    end
end

function DTCKneeboard:unlockKeyboardInput()
    if self.keyboardLocked then
        self.dialog.textbox:setFocused(false)
        DCS.unlockKeyboardInput(true)
        self.keyboardLocked = false
        if self.textboxMode == TEXTBOX_MODE_NOTES then
            self:updateNotes()
        end
    end
end

function DTCKneeboard:lockKeyboardInput()
    if self.keyboardLocked then
        return
    end

    local keyboardEvents = Input.getDeviceKeys(Input.getKeyboardDeviceName())
    local inputActions = Input.getEnvTable().Actions

    local removeCommandEvents = function(commandEvents)
        for _, commandEvent in ipairs(commandEvents) do
            for j = #keyboardEvents, 1, -1 do
                if keyboardEvents[j] == commandEvent then
                    table.remove(keyboardEvents, j)
                    break
                end
            end
        end
    end

    removeCommandEvents(Input.getUiLayerCommandKeyboardKeys(inputActions.iCommandChat))
    removeCommandEvents(Input.getUiLayerCommandKeyboardKeys(inputActions.iCommandAllChat))
    removeCommandEvents(Input.getUiLayerCommandKeyboardKeys(inputActions.iCommandFriendlyChat))
    removeCommandEvents(Input.getUiLayerCommandKeyboardKeys(inputActions.iCommandChatShowHide))

    DCS.lockKeyboardInput(keyboardEvents)
    self.keyboardLocked = true
end

function DTCKneeboard:textboxFocused()
    if self.dialog.textbox:getFocused() then
        self:lockKeyboardInput()
    else
        self:unlockKeyboardInput()
    end
end

---@param key string
function DTCKneeboard:textboxKeyPressed(key)
    if key == "escape" then
        self:unlockKeyboardInput()
    end
end

function DTCKneeboard:switchToInfo()
    self:unlockKeyboardInput()
    self.textboxMode = TEXTBOX_MODE_INFO
    self.dialog.textbox:setText("")
    self.dialog.textbox:setReadOnly(true)
    self:updateUITheme()

    self.dialog.btnInfo:setText("* Info")
    self.dialog.btnNotes:setText("Notes")

    self.dialog.textbox:setText(self.infoText)
end

function DTCKneeboard:switchToNotes()
    self:unlockKeyboardInput()
    self.textboxMode = TEXTBOX_MODE_NOTES
    self.dialog.textbox:setText("")
    self.dialog.textbox:setReadOnly(false)
    self:updateUITheme()

    self.dialog.btnInfo:setText("Info")
    self.dialog.btnNotes:setText("* Notes")

    self.dialog.textbox:setText(self.notesText)
end

function DTCKneeboard:updateUITheme()
    local theme = self:getCurrentTheme()
    if self.textboxMode == TEXTBOX_MODE_INFO then
        if theme == THEME_LIGHT then
            self.dialog.textbox:setSkin(self.infoLightSkin)
        elseif theme == THEME_DARK then
            self.dialog.textbox:setSkin(self.infoDarkSkin)
        end
    elseif self.textboxMode == TEXTBOX_MODE_NOTES then
        if theme == THEME_LIGHT then
            self.dialog.textbox:setSkin(self.notesLightSkin)
        elseif theme == THEME_DARK then
            self.dialog.textbox:setSkin(self.notesDarkSkin)
        end
    end
end

---Return the selected theme. For Auto, returns Dark from 20:00 to 08:00 mission time.
---@return integer
function DTCKneeboard:getCurrentTheme()
    if self.theme ~= THEME_AUTO then
        return self.theme
    else
        local time = Export.LoGetMissionStartTime() + Export.LoGetModelTime()
        if time > 72000 or time < 28800 then
            return THEME_DARK
        else
            return THEME_LIGHT
        end
    end
end

function DTCKneeboard:switchToLight()
    self.theme = THEME_LIGHT
    self.dialog.btnLight:setText("* Light")
    self.dialog.btnDark:setText("Dark")
    self.dialog.btnAuto:setText("Auto")
    self:updateUITheme()
end

function DTCKneeboard:switchToDark()
    self.theme = THEME_DARK
    self.dialog.btnLight:setText("Light")
    self.dialog.btnDark:setText("* Dark")
    self.dialog.btnAuto:setText("Auto")
    self:updateUITheme()
end

function DTCKneeboard:switchToAuto()
    self.theme = THEME_AUTO
    self.dialog.btnLight:setText("Light")
    self.dialog.btnDark:setText("Dark")
    self.dialog.btnAuto:setText("* Auto")
    self:updateUITheme()
end

---@param name string
function DTCKneeboard:setPresetName(name)
    self.presetName = name
    self.dialog.lblPresetName:setText(name)
end

---@param text string
function DTCKneeboard:setInfoText(text)
    self.infoText = text
    self:switchToInfo()
end

---@param text string
function DTCKneeboard:setNotesText(text)
    self.notesText = text
end

function DTCKneeboard:showHide()
    if self.visible then
        self:hide()
    else
        self:show()
    end
end

function DTCKneeboard:hide()
    self.dialog:setHasCursor(false)
    self.dialog:setSize(0, 0)
    self.visible = false
end

function DTCKneeboard:show()
    if self.dialog == nil then
        self:initDialog(self.callback)
    end
    self.dialog:setHasCursor(true)
    self.dialog:setSize(self.width, self.height)
    self.visible = true
end

function DTCKneeboard:destroy()
    self.visible = false
    self.dialog:destroy()
end

return DTCKneeboard
