DTC_ExecCommand(43, 3029, 100, 1, 0)
DTC_ExecCommand(43, 3013, 100, 1, 0)
DTC_ExecCommand(43, 3021, 100, 1, 0)
for _ = 1, 100 do
    if DTC_AH64D_CheckCondition_CannotDeletePoint("MFD_PLT_RIGHT") then
        break
    end
    DTC_ExecCommand(43, 3022, 100, 1, 0)
    DTC_ExecCommand(43, 3013, 100, 1, 0)
    DTC_ExecCommand(43, 3013, 100, 1, 0)
    DTC_ExecCommand(43, 3021, 100, 1, 0)
    coroutine.yield()
end
DTC_ExecCommand(43, 3013, 100, 1, 0)
DTC_ExecCommand(43, 3029, 100, 1, 0)
