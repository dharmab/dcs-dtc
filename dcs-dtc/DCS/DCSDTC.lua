local upstreamLuaExportStart = LuaExportStart
local upstreamLuaExportAfterNextFrame = LuaExportAfterNextFrame
local upstreamLuaExportBeforeNextFrame = LuaExportBeforeNextFrame

package.path = package.path .. ";" .. lfs.currentdir() .. "/LuaSocket/?.lua"
package.cpath = package.cpath .. ";" .. lfs.currentdir() .. "/LuaSocket/?.dll"
package.path = package.path .. ";" .. lfs.currentdir() .. "/Scripts/?.lua"

local socket = require("socket")

DTC_logFile = io.open(lfs.writedir() .. [[Logs\DCSDTC.log]], "w")

dofile(lfs.writedir() .. "Scripts/DCSDTC/commonFunctions.lua")
-- The aircraft scripts read device and command IDs from DTC_Devices.
dofile(lfs.writedir() .. "Scripts/DCSDTC/devices.lua")
dofile(lfs.writedir() .. "Scripts/DCSDTC/f16Functions.lua")
dofile(lfs.writedir() .. "Scripts/DCSDTC/f18Functions.lua")
dofile(lfs.writedir() .. "Scripts/DCSDTC/f15EFunctions.lua")
dofile(lfs.writedir() .. "Scripts/DCSDTC/ah64DFunctions.lua")
dofile(lfs.writedir() .. "Scripts/DCSDTC/C130Functions.lua")
dofile(lfs.writedir() .. "Scripts/DCSDTC/A10Functions.lua")
dofile(lfs.writedir() .. "Scripts/DCSDTC/CH47FFunctions.lua")
dofile(lfs.writedir() .. "Scripts/DCSDTC/AV8BFunctions.lua")
dofile(lfs.writedir() .. "Scripts/DCSDTC/F14BUFunctions.lua")
dofile(lfs.writedir() .. "Scripts/DCSDTC/OH58DFunctions.lua")
dofile(lfs.writedir() .. "Scripts/DCSDTC/KA50Functions.lua")

---@type UDPSocket?
local udpSpeaker = nil
---@type TCPServer?
local tcpServer = nil
local tcpPort = 43001
local udpPortDTCApp = 43000
local udpPortHook = 43001
---@type thread?
local currentCoroutine = nil

---Commands from the cockpit that LuaExportAfterNextFrame sends to the DTC app each frame. Each
---aircraft's AfterNextFrame function sets a command to "1" while the player holds the cockpit
---control for it.
---@class DTCFrameParams
---@field uploadCommand "0"|"1"
---@field showDTCCommand "0"|"1"
---@field hideDTCCommand "0"|"1"
---@field toggleDTCCommand "0"|"1"
---@field pilot "0"|"1" "1" if the upload command came from the AH-64D pilot seat
---@field cpg "0"|"1" "1" if the upload command came from the AH-64D CPG seat

---Send a UDP datagram to 127.0.0.1. Logs an error to dcs.log if the send fails.
---@param data string
---@param port integer
function DTC_Net_SendData(data, port)
    if udpSpeaker == nil then
        udpSpeaker = socket.udp()
        udpSpeaker:settimeout(0)
    end

    if pcall(function()
        socket.try(udpSpeaker:sendto(data, "127.0.0.1", port))
    end) then
    else
        DTC_DCSLogError("Unable to send data")
    end
end

---Return the script that the DTC app sent over TCP, or nil if no connection is waiting.
---@return string?
function DTC_Net_ReceiveData()
    if tcpServer == nil then
        local server, err = socket.bind("127.0.0.1", tcpPort, 1)
        if server == nil then
            DTC_DCSLogError("Error creating tcp socket - " .. tostring(err))
            return
        end

        tcpServer = server
        tcpServer:settimeout(0)
        DTC_DCSLogInfo("Opened connection")
    end

    local client = tcpServer:accept()
    if client == nil then
        return
    end

    client:settimeout(10)
    local data, err = client:receive("*a")

    if err then
        DTC_DCSLogError("Error at receiving: " .. err)
        return
    end

    client:close()
    return data
end

---Start a coroutine for the script that the DTC app sent, if there is one.
function DTC_ProcessActions()
    local data = DTC_Net_ReceiveData()
    if data ~= nil then
        local func, error = loadstring(data)
        if func == nil then
            DTC_Log(data)
            DTC_Log("Error loading function: " .. error)
            return
        end
        currentCoroutine = coroutine.create(func)
        DTC_Net_SendData("showuploadinprogress", udpPortHook)
    end
end

---Resume the upload coroutine, and clear it when it ends or fails.
function DTC_ProcessCoroutine()
    if currentCoroutine == nil then
        return
    end
    if coroutine.status(currentCoroutine) == "dead" then
        --clean the input queue in case upload was actioned by the user
        DTC_Net_ReceiveData()
        currentCoroutine = nil
        DTC_Net_SendData("hideuploadinprogress", udpPortHook)
        --DTC_Log("Coroutine finished")
        return
    end

    local success, err = coroutine.resume(currentCoroutine)
    --DTC_Log("Output: "..tostring(success))
    if success ~= true then
        DTC_Log("Error in coroutine: " .. err)
        DTC_Net_SendData("hideuploadinprogress", udpPortHook)
        currentCoroutine = nil
    end
end

---Yield the upload coroutine until the next frame. Does nothing outside the coroutine.
function DTC_Yield()
    if currentCoroutine ~= nil then
        coroutine.yield()
    end
end

---Yield the upload coroutine until `miliseconds` have passed.
---@param miliseconds? number Defaults to 200
function DTC_Wait(miliseconds)
    miliseconds = miliseconds or 200
    local start = socket.gettime()
    while true do
        local current = socket.gettime()
        if (current - start) > (miliseconds / 1000) then
            break
        end
        DTC_Yield()
    end
end

---Set a cockpit control to `action`, then return it to 0 after `delay` milliseconds. Each upload
---script presses buttons with this function.
---@param device integer Device ID from the aircraft's devices.lua. -2 sends the command with LoSetCommand. -1 sends LoSetCommand(argument, nil) and ignores the delays.
---@param argument integer Command ID
---@param delay number Milliseconds before the control returns to 0. -1 leaves the control at `action`.
---@param action number Value to set the control to
---@param postDelay? number Milliseconds to wait after the command. Defaults to 0.
function DTC_ExecCommand(device, argument, delay, action, postDelay)
    postDelay = postDelay or 0

    if device == -2 then
        LoSetCommand(argument, action)
        --DTC_Log("Executed command LoSetCommand("..argument..",  "..action..")")
        if delay > 0 then
            DTC_Wait(delay)
        end
        if delay >= 0 then
            LoSetCommand(argument, 0)
        end
    elseif device == -1 then
        LoSetCommand(argument, nil)
    else
        GetDevice(device):performClickableAction(argument, action)
        if delay > 0 then
            DTC_Wait(delay)
        end
        if delay >= 0 then
            GetDevice(device):performClickableAction(argument, 0)
        end
    end

    --DTC_Log("Executed command "..device.." "..argument.." "..action.." "..delay .. " " ..postDelay)
    DTC_Yield()

    if postDelay > 0 then
        DTC_Wait(postDelay)
    end
end

function LuaExportStart()
    if upstreamLuaExportStart ~= nil then
        local successful, err = pcall(upstreamLuaExportStart)
        if not successful then
            DTC_DCSLogError("Error in upstream LuaExportStart function" .. tostring(err))
        end
    end

    DTC_DCSLogInfo("Initialized DTC")
end

function LuaExportBeforeNextFrame()
    if upstreamLuaExportBeforeNextFrame ~= nil then
        local successful, err = pcall(upstreamLuaExportBeforeNextFrame)
        if not successful then
            DTC_DCSLogError("Error in upstream LuaExportBeforeNextFrame function" .. tostring(err))
        end
    end

    if currentCoroutine == nil then
        DTC_ProcessActions()
    else
        DTC_ProcessCoroutine()
    end
end

function LuaExportAfterNextFrame()
    if upstreamLuaExportAfterNextFrame ~= nil then
        local successful, err = pcall(upstreamLuaExportAfterNextFrame)
        if not successful then
            DTC_DCSLogError("Error in upstream LuaExportAfterNextFrame function" .. tostring(err))
        end
    end

    local camPos = LoGetCameraPosition()
    local loX = camPos["p"]["x"]
    local loZ = camPos["p"]["z"]
    local elevation = LoGetAltitude(loX, loZ)
    local coords = LoLoCoordinatesToGeoCoordinates(loX, loZ)
    local model = DTC_GetPlayerAircraftType()

    ---@type DTCFrameParams
    local params = {
        uploadCommand = "0",
        showDTCCommand = "0",
        hideDTCCommand = "0",
        toggleDTCCommand = "0",
        pilot = "0",
        cpg = "0",
    }

    if model == "F16C" then
        DTC_F16C_AfterNextFrame(params)
    end

    if model == "FA18C" then
        DTC_FA18C_AfterNextFrame(params)
    end

    if model == "F15E" then
        DTC_F15E_AfterNextFrame(params)
    end

    if model == "AH64D" then
        DTC_AH64D_AfterNextFrame(params)
    end

    if model == "C130" then
        DTC_C130_AfterNextFrame(params)
    end

    if model == "A10" then
        DTC_A10_AfterNextFrame(params)
    end

    if model == "CH47F" then
        DTC_CH47F_AfterNextFrame(params)
    end

    if model == "AV8B" then
        DTC_AV8B_AfterNextFrame(params)
    end

    if model == "F14BU" then
        DTC_F14BU_AfterNextFrame(params)
    end

    if model == "OH58D" then
        DTC_OH58D_AfterNextFrame(params)
    end

    if model == "KA50" then
        DTC_KA50_AfterNextFrame(params)
    end

    local toSend = "{"
        .. '"model": '
        .. '"'
        .. model
        .. '"'
        .. ", "
        .. '"latitude": '
        .. '"'
        .. coords.latitude
        .. '"'
        .. ", "
        .. '"longitude": '
        .. '"'
        .. coords.longitude
        .. '"'
        .. ", "
        .. '"elevation": '
        .. '"'
        .. elevation
        .. '"'
        .. ", "
        .. '"upload": '
        .. '"'
        .. params["uploadCommand"]
        .. '"'
        .. ", "
        .. '"pilot": '
        .. '"'
        .. params["pilot"]
        .. '"'
        .. ", "
        .. '"cpg": '
        .. '"'
        .. params["cpg"]
        .. '"'
        .. ", "
        .. '"showDTC": '
        .. '"'
        .. params["showDTCCommand"]
        .. '"'
        .. ", "
        .. '"hideDTC": '
        .. '"'
        .. params["hideDTCCommand"]
        .. '"'
        .. ", "
        .. '"toggleDTC": '
        .. '"'
        .. params["toggleDTCCommand"]
        .. '"'
        .. "}"

    DTC_Net_SendData(toSend, udpPortDTCApp)
end
