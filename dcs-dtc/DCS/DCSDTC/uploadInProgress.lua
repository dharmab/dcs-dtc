local dxgui = require("dxgui")
local DialogLoader = require("DialogLoader")
local lfs = require("lfs")
local socket = require("socket")

local UPLOAD_TEXT = "DTC UPLOAD IN PROGRESS"
local MESSAGE_SECONDS = 8

---Shows that an upload is running, or a message from the DTC app.
---@class DTCUploadInProgress
---@field dialog Window?
---@field messageEnd number? The socket.gettime at which the message hides, or nil without a message
local DTCUploadInProgress = {
    width = 300,
    messageWidth = 800,
    height = 40,
    reloadPending = false,
    dialog = nil,
    visible = false,
    messageEnd = nil,
}

---Move the dialog to `x` pixels right of the center of the screen.
---@param x number
function DTCUploadInProgress:setOffset(x)
    local screenWidth, screenHeight = dxgui.GetScreenSize()
    self.dialog:setPosition(math.floor(screenWidth / 2 + x), math.floor(screenHeight / 2 - 400))
end

---Create the dialog, hidden.
---@param _ DTCHook Unused. DTCHook:createDialogs passes the hook to each dialog's init.
function DTCUploadInProgress:init(_)
    self.dialog = DialogLoader.spawnDialogFromFile(lfs.writedir() .. "Scripts\\DCSDTC\\uploadInProgress.dlg")
    self.dialog:setVisible(true)

    self:hide()
end

function DTCUploadInProgress:hide()
    self.dialog:setHasCursor(false)
    self.dialog:setSize(0, 0)
    self.visible = false
    self.messageEnd = nil
end

function DTCUploadInProgress:show()
    self.messageEnd = nil
    self.dialog.coordLabel:setText(UPLOAD_TEXT)
    self:setOffset(400)
    self.dialog:setHasCursor(true)
    self.dialog:setSize(self.width, self.height)
    self.visible = true
end

---Show a message for a few seconds. Does nothing during an upload. `visible` stays false, because
---it prevents the waypoint capture from opening.
---@param text string
function DTCUploadInProgress:showMessage(text)
    if self.visible then
        return
    end
    self.dialog.coordLabel:setText(text)
    self:setOffset(-self.messageWidth / 2)
    self.dialog:setSize(self.messageWidth, self.height)
    self.messageEnd = socket.gettime() + MESSAGE_SECONDS
end

---Hide the message when its time is over. DTCHook calls this each frame.
function DTCUploadInProgress:update()
    if self.messageEnd and socket.gettime() >= self.messageEnd then
        self:hide()
    end
end

function DTCUploadInProgress:destroy()
    self.dialog:destroy()
end

return DTCUploadInProgress
