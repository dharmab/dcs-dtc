DTC_A10_ExecCmd_OpenDisplayProgram("LEFT")
if DTC_A10_CheckCondition_InDisplayProgram("LEFT") then
    DTC_ExecCommand(2, 3010, 150, 1, 150)
    DTC_ExecCommand(2, 3012, 150, 1, 150)
    DTC_ExecCommand(2, 3009, 150, 1, 150)
    DTC_ExecCommand(2, 3013, 150, 1, 150)
    DTC_ExecCommand(2, 3018, 150, 1, 150)
    DTC_ExecCommand(2, 3014, 150, 1, 150)
    DTC_ExecCommand(2, 3020, 150, 1, 150)
    DTC_ExecCommand(2, 3015, 150, 1, 150)
    DTC_ExecCommand(2, 3014, 150, 1, 150)
end
DTC_A10_ExecCmd_OpenDisplayProgram("RIGHT")
if DTC_A10_CheckCondition_InDisplayProgram("RIGHT") then
    DTC_ExecCommand(3, 3008, 150, 1, 150)
    DTC_ExecCommand(3, 3012, 150, 1, 150)
    DTC_ExecCommand(3, 3017, 150, 1, 150)
    DTC_ExecCommand(3, 3013, 150, 1, 150)
    DTC_ExecCommand(3, 3016, 150, 1, 150)
    DTC_ExecCommand(3, 3014, 150, 1, 150)
    DTC_ExecCommand(3, 3019, 150, 1, 150)
    DTC_ExecCommand(3, 3015, 150, 1, 150)
    DTC_ExecCommand(3, 3015, 150, 1, 150)
end
