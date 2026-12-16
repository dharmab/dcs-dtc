DTC_ExecCommand(17, 3032, 220, -1, 0)
DTC_ExecCommand(17, 3032, 220, -1, 0)
DTC_ExecCommand(17, 3012, 0, 1, 0)
if not DTC_F16C_CheckCondition_RadioBoth() then
    DTC_ExecCommand(17, 3033, 220, 1, 0)
end
DTC_ExecCommand(17, 3032, 220, -1, 0)
DTC_ExecCommand(17, 3032, 220, -1, 0)
DTC_ExecCommand(17, 3032, 220, -1, 0)
DTC_ExecCommand(17, 3003, 0, 1, 0)
DTC_ExecCommand(17, 3003, 0, 1, 0)
DTC_ExecCommand(17, 3016, 110.0, 1, 0)
if DTC_F16C_CheckCondition_TACANBandY() then
    DTC_ExecCommand(17, 3002, 0, 1, 0)
    DTC_ExecCommand(17, 3016, 110.0, 1, 0)
end
if DTC_F16C_CheckCondition_TACANNotTR() then
    DTC_ExecCommand(17, 3033, 220, 1, 0)
end
if DTC_F16C_CheckCondition_TACANNotTR() then
    DTC_ExecCommand(17, 3033, 220, 1, 0)
end
DTC_ExecCommand(17, 3032, 220, -1, 0)
DTC_ExecCommand(17, 3032, 220, -1, 0)
DTC_ExecCommand(17, 3032, 220, -1, 0)
DTC_ExecCommand(17, 3015, 55.00, 1, 0)
DTC_ExecCommand(17, 3016, 110.0, 1, 0)
DTC_ExecCommand(17, 3033, 220, 1, 0)
DTC_ExecCommand(17, 3035, 220, -1, 0)
DTC_ExecCommand(17, 3035, 220, -1, 0)
DTC_ExecCommand(17, 3035, 220, -1, 0)
DTC_ExecCommand(17, 3005, 0, 1, 0)
DTC_ExecCommand(17, 3006, 0, 1, 0)
DTC_ExecCommand(17, 3016, 110.0, 1, 0)
for i = 1, 30 do
    if DTC_F16C_CheckCondition_FirstCallSignLetter("A") then
        break
    end
    DTC_ExecCommand(17, 3030, 220, 1, 0)
    coroutine.yield()
end
DTC_ExecCommand(17, 3016, 110.0, 1, 0)
for i = 1, 30 do
    if DTC_F16C_CheckCondition_SecondCallSignLetter("B") then
        break
    end
    DTC_ExecCommand(17, 3030, 220, 1, 0)
    coroutine.yield()
end
DTC_ExecCommand(17, 3016, 110.0, 1, 0)
if DTC_F16C_CheckCondition_FlightLead("YES") then
    DTC_ExecCommand(17, 3003, 0, 1, 0)
end
DTC_ExecCommand(17, 3033, 220, 1, 0)
DTC_ExecCommand(17, 3032, 220, -1, 0)
DTC_ExecCommand(17, 3032, 220, -1, 0)
DTC_F16C_ExecCmd_EnableXMIT({ firstPageId = 3014, secondPageId = 3013, thirdPageId = 3012, leftMFDDeviceID = 24, rightMFDDeviceID = 25, xmitButtonId = 3006, delay = 55.00, activation = 1, expected = "OFF" })
