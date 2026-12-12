---@meta socket
-- LuaSocket, which DCS ships in its LuaSocket directory.
-- https://lunarmodules.github.io/luasocket/reference.html

local socket = {}

---@class UDPSocket
local UDPSocket = {}

---@param timeout number Seconds. 0 makes calls return immediately.
function UDPSocket:settimeout(timeout) end

---@param address string
---@param port integer
---@return 1|nil result
---@return string? err
function UDPSocket:setsockname(address, port) end

---@param data string
---@param address string
---@param port integer
---@return integer|nil bytesSent
---@return string? err
function UDPSocket:sendto(data, address, port) end

---@param size? integer
---@return string|nil data
---@return string? err "timeout" if no datagram arrived before the timeout
function UDPSocket:receive(size) end

function UDPSocket:close() end

---@class TCPClient
local TCPClient = {}

---@param timeout number Seconds
function TCPClient:settimeout(timeout) end

---@param pattern? "*a"|"*l"|integer
---@return string|nil data
---@return string? err
function TCPClient:receive(pattern) end

function TCPClient:close() end

---@class TCPServer
local TCPServer = {}

---@param timeout number Seconds. 0 makes accept return immediately.
function TCPServer:settimeout(timeout) end

---@return TCPClient|nil client
---@return string? err
function TCPServer:accept() end

---@return UDPSocket
function socket.udp() end

---@param address string
---@param port integer
---@param backlog? integer
---@return TCPServer|nil server
---@return string? err
function socket.bind(address, port, backlog) end

---Raise an error with the second value if the first value is nil or false.
---@generic T
---@param ... T
---@return T ...
function socket.try(...) end

---@return number seconds Seconds since the Unix epoch
function socket.gettime() end

return socket
