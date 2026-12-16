for i = 1, 10 do
    if DTC_FA18C_CheckCondition_RightMFDSUPT() then
        break
    end
    DTC_ExecCommand(36, 3028, 220, 1, 220)
    coroutine.yield()
end
DTC_ExecCommand(36, 3012, 220, 1, 220)
DTC_ExecCommand(36, 3013, 220, 1, 220)
if DTC_FA18C_CheckCondition_MapBoxed() then
    DTC_ExecCommand(36, 3013, 220, 1, 220)
else
    DTC_ExecCommand(36, 3011, 220, 1, 220)
end
DTC_ExecCommand(36, 3020, 220, 1, 220)
DTC_ExecCommand(36, 3016, 220, 1, 220)
if DTC_FA18C_CheckCondition_IsBankLimitOnNav() then
    DTC_ExecCommand(36, 3014, 220, 1, 220)
end
DTC_ExecCommand(36, 3030, 220, 1, 220)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_ExecCommand(36, 3029, 220, 1, 220)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_ExecCommand(36, 3016, 220, 1, 220)
if DTC_FA18C_CheckCondition_IsLatLongNotDecimal() then
    DTC_ExecCommand(36, 3025, 220, 1, 220)
end
DTC_ExecCommand(36, 3017, 220, 1, 220)
if DTC_FA18C_CheckCondition_IsPreciseNotSelected() then
    DTC_ExecCommand(36, 3029, 220, 1, 220)
end
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_SequencesDeselected() then
        break
    end
    DTC_ExecCommand(36, 3025, 220, 1, 220)
    DTC_Wait()
    coroutine.yield()
end
DTC_FA18C_ExecCmd_GoToWaypoint(0, 36, 3022, 3023, 440, 1)
DTC_ExecCommand(36, 3015, 220, 1, 220)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_FA18C_ExecCmd_GoToWaypoint(1, 36, 3022, 3023, 440, 1)
DTC_ExecCommand(36, 3015, 220, 1, 220)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3026, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3025, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_FA18C_ExecCmd_GoToWaypoint(2, 36, 3022, 3023, 440, 1)
DTC_ExecCommand(36, 3015, 220, 1, 220)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3026, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3025, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3025, 55.00, 1, 0)
DTC_ExecCommand(25, 3026, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
if DTC_FA18C_CheckCondition_NotBullseye() then
    DTC_ExecCommand(36, 3012, 220, 1, 220)
end
DTC_FA18C_ExecCmd_GoToWaypoint(5, 36, 3022, 3023, 440, 1)
DTC_ExecCommand(36, 3015, 220, 1, 220)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3025, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3027, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3027, 55.00, 1, 0)
DTC_ExecCommand(25, 3027, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_FA18C_ExecCmd_GoToWaypoint(1, 36, 3022, 3023, 440, 1)
DTC_ExecCommand(36, 3017, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_SequenceSelected("1") then
        break
    end
    DTC_ExecCommand(36, 3025, 220, 1, 220)
    DTC_Wait()
    coroutine.yield()
end
DTC_ExecCommand(36, 3011, 220, 1, 220)
if DTC_FA18C_CheckCondition_InSequence("0") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("1") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("2") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("3") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("4") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("5") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("6") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("7") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("8") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("9") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("10") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("11") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("12") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("13") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("14") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("15") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("16") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("17") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("18") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("19") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("20") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("21") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("22") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("23") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("24") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("25") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("26") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("27") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("28") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("29") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("30") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("31") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("32") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("33") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("34") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("35") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("36") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("37") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("38") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("39") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("40") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("41") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("42") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("43") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("44") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("45") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("46") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("47") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("48") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("49") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("50") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("51") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("52") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("53") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("54") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("55") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("56") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("57") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("58") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("59") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_SequenceSelected("2") then
        break
    end
    DTC_ExecCommand(36, 3025, 220, 1, 220)
    DTC_Wait()
    coroutine.yield()
end
DTC_ExecCommand(36, 3011, 220, 1, 220)
if DTC_FA18C_CheckCondition_InSequence("0") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("1") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("2") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("3") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("4") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("5") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("6") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("7") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("8") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("9") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("10") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("11") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("12") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("13") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("14") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("15") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("16") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("17") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("18") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("19") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("20") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("21") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("22") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("23") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("24") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("25") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("26") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("27") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("28") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("29") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("30") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("31") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("32") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("33") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("34") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("35") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("36") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("37") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("38") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("39") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("40") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("41") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("42") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("43") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("44") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("45") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("46") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("47") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("48") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("49") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("50") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("51") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("52") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("53") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("54") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("55") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("56") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("57") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("58") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("59") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_SequenceSelected("3") then
        break
    end
    DTC_ExecCommand(36, 3025, 220, 1, 220)
    DTC_Wait()
    coroutine.yield()
end
DTC_ExecCommand(36, 3011, 220, 1, 220)
if DTC_FA18C_CheckCondition_InSequence("0") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("1") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("2") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("3") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("4") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("5") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("6") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("7") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("8") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("9") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("10") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("11") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("12") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("13") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("14") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("15") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("16") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("17") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("18") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("19") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("20") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("21") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("22") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("23") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("24") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("25") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("26") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("27") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("28") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("29") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("30") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("31") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("32") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("33") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("34") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("35") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("36") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("37") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("38") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("39") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("40") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("41") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("42") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("43") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("44") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("45") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("46") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("47") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("48") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("49") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("50") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3018, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("51") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3019, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("52") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3020, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("53") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3021, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("54") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3022, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("55") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("56") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3024, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("57") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3025, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("58") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3026, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
if DTC_FA18C_CheckCondition_InSequence("59") then
    DTC_ExecCommand(25, 3014, 220, 1, 440)
    DTC_ExecCommand(25, 3023, 55.00, 1, 0)
    DTC_ExecCommand(25, 3027, 55.00, 1, 0)
    DTC_ExecCommand(25, 3029, 110.0, 1, 0)
    DTC_Wait()
end
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_Wait()
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(25, 3028, 220, 1, 0)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_RightMFDSUPT() then
        break
    end
    DTC_ExecCommand(36, 3028, 220, 1, 220)
    coroutine.yield()
end
DTC_ExecCommand(36, 3025, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_LeftMFDTAC() then
        break
    end
    DTC_ExecCommand(35, 3028, 220, 1, 220)
    coroutine.yield()
end
DTC_ExecCommand(35, 3027, 220, 1, 220)
if DTC_FA18C_CheckCondition_EWHudNotBoxed() then
    DTC_ExecCommand(35, 3024, 220, 1, 220)
end
if DTC_FA18C_CheckCondition_DispenserOn() then
    DTC_FA18C_ExecCmd_WaitUntilDispenserOn()
    if DTC_FA18C_CheckCondition_DispenserNotSelected() then
        DTC_ExecCommand(35, 3018, 220, 1, 220)
        DTC_Wait(1000)
    end
    for i = 1, 10 do
        if DTC_FA18C_CheckCondition_InDispenserMode("MAN ") then
            break
        end
        DTC_ExecCommand(35, 3029, 220, 1, 220)
        DTC_Wait()
        coroutine.yield()
    end
    if DTC_FA18C_CheckCondition_InDispenserMode("MAN ") then
        DTC_ExecCommand(35, 3019, 220, 1, 220)
        DTC_FA18C_ExecCmd_SelectDispenserProgram(1, 35, 3030, 220, 1, 220)
        DTC_FA18C_ExecCmd_SetDispenser("chaff", 4, 35, 3015, 3022, 3023, 220, 1, 220)
        DTC_FA18C_ExecCmd_SetDispenser("flare", 2, 35, 3014, 3022, 3023, 220, 1, 220)
        DTC_FA18C_ExecCmd_SetDispenser("repeat", 3, 35, 3024, 3022, 3023, 220, 1, 220)
        DTC_FA18C_ExecCmd_SetDispenser("interval", 0.75, 35, 3025, 3022, 3023, 220, 1, 220)
        DTC_ExecCommand(35, 3029, 220, 1, 220)
        DTC_FA18C_ExecCmd_SelectDispenserProgram(3, 35, 3030, 220, 1, 220)
        DTC_FA18C_ExecCmd_SetDispenser("chaff", 2, 35, 3015, 3022, 3023, 220, 1, 220)
        DTC_FA18C_ExecCmd_SetDispenser("flare", 2, 35, 3014, 3022, 3023, 220, 1, 220)
        DTC_FA18C_ExecCmd_SetDispenser("repeat", 5, 35, 3024, 3022, 3023, 220, 1, 220)
        DTC_FA18C_ExecCmd_SetDispenser("interval", 1.0, 35, 3025, 3022, 3023, 220, 1, 220)
        DTC_ExecCommand(35, 3029, 220, 1, 220)
        DTC_FA18C_ExecCmd_SelectDispenserProgram(3, 35, 3030, 220, 1, 220)
        DTC_Wait()
        DTC_ExecCommand(35, 3019, 220, 1, 220)
    end
end
DTC_ExecCommand(25, 3008, 440, 1, 0)
if DTC_FA18C_CheckCondition_RadioGuardDisabled() then
    DTC_ExecCommand(25, 3010, 220, 1, 440)
end
DTC_ExecCommand(25, 3008, 440, 1, 0)
for i = 1, 30 do
    if DTC_FA18C_CheckCondition_InRadioChannel(1, "1") then
        break
    end
    DTC_ExecCommand(25, 3033, -1, 1, 0)
    coroutine.yield()
end
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
for i = 1, 30 do
    if DTC_FA18C_CheckCondition_InRadioChannel(1, "2") then
        break
    end
    DTC_ExecCommand(25, 3033, -1, 1, 0)
    coroutine.yield()
end
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(25, 3008, 440, 1, 0)
for i = 1, 30 do
    if DTC_FA18C_CheckCondition_InRadioChannel(1, "2") then
        break
    end
    DTC_ExecCommand(25, 3033, -1, 1, 0)
    coroutine.yield()
end
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3009, 440, 1, 0)
for i = 1, 30 do
    if DTC_FA18C_CheckCondition_InRadioChannel(2, "M") then
        break
    end
    DTC_ExecCommand(25, 3034, -1, 1, 0)
    coroutine.yield()
end
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3025, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(13, 3011, 220, 1, 220)
DTC_ExecCommand(36, 3026, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRDeclutter("Normal") then
        break
    end
    DTC_ExecCommand(36, 3027, 220, 1, 220)
    coroutine.yield()
end
if DTC_FA18C_CheckCondition_FCRRWRBoxed(true) then
    DTC_ExecCommand(36, 3015, 220, 1, 220)
end
if DTC_FA18C_CheckCondition_FCRBRABoxed(false) then
    DTC_ExecCommand(36, 3029, 220, 1, 220)
end
DTC_ExecCommand(36, 3026, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRRange("80") then
        break
    end
    DTC_ExecCommand(36, 3021, 220, 1, 220)
    coroutine.yield()
end
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRBars("4") then
        break
    end
    DTC_ExecCommand(36, 3016, 220, 1, 220)
    coroutine.yield()
end
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRAzimuth("60") then
        break
    end
    DTC_ExecCommand(36, 3029, 220, 1, 220)
    coroutine.yield()
end
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRPRF("High") then
        break
    end
    DTC_ExecCommand(36, 3011, 220, 1, 220)
    coroutine.yield()
end
DTC_ExecCommand(36, 3026, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRAging("16") then
        break
    end
    DTC_ExecCommand(36, 3020, 220, 1, 220)
    coroutine.yield()
end
DTC_ExecCommand(36, 3026, 220, 1, 220)
DTC_ExecCommand(36, 3023, 220, 1, 220)
DTC_Wait(3000)
DTC_ExecCommand(13, 3009, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRRange("20") then
        break
    end
    DTC_ExecCommand(36, 3021, 220, 1, 220)
    coroutine.yield()
end
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRBars("1") then
        break
    end
    DTC_ExecCommand(36, 3016, 220, 1, 220)
    coroutine.yield()
end
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRAzimuth("20") then
        break
    end
    DTC_ExecCommand(36, 3029, 220, 1, 220)
    coroutine.yield()
end
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRPRF("Medium") then
        break
    end
    DTC_ExecCommand(36, 3011, 220, 1, 220)
    coroutine.yield()
end
DTC_ExecCommand(36, 3026, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRAging("2") then
        break
    end
    DTC_ExecCommand(36, 3020, 220, 1, 220)
    coroutine.yield()
end
DTC_ExecCommand(36, 3026, 220, 1, 220)
DTC_ExecCommand(36, 3023, 220, 1, 220)
DTC_Wait(3000)
DTC_ExecCommand(13, 3012, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRRange("40") then
        break
    end
    DTC_ExecCommand(36, 3021, 220, 1, 220)
    coroutine.yield()
end
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRBars("4") then
        break
    end
    DTC_ExecCommand(36, 3016, 220, 1, 220)
    coroutine.yield()
end
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRAzimuth("80") then
        break
    end
    DTC_ExecCommand(36, 3029, 220, 1, 220)
    coroutine.yield()
end
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRPRF("Interleaved") then
        break
    end
    DTC_ExecCommand(36, 3011, 220, 1, 220)
    coroutine.yield()
end
DTC_ExecCommand(36, 3026, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_FCRAging("8") then
        break
    end
    DTC_ExecCommand(36, 3020, 220, 1, 220)
    coroutine.yield()
end
DTC_ExecCommand(36, 3026, 220, 1, 220)
DTC_ExecCommand(36, 3023, 220, 1, 220)
DTC_Wait(3000)
DTC_ExecCommand(23, 3001, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_LeftMFDTAC() then
        break
    end
    DTC_ExecCommand(35, 3028, 220, 1, 220)
    coroutine.yield()
end
DTC_ExecCommand(35, 3015, 220, 1, 220)
DTC_FA18C_ExecCmd_SelectStore("J-82", 35, 3016, 3017, 3018, 3019, 3020, 220, 1)
DTC_ExecCommand(35, 3021, 220, 1, 220)
DTC_ExecCommand(35, 3014, 220, 1, 220)
if DTC_FA18C_CheckCondition_IsTargetOfOpportunity() then
    DTC_ExecCommand(35, 3015, 220, 1, 220)
end
DTC_ExecCommand(35, 3024, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_InPPStation("2") then
        break
    end
    DTC_ExecCommand(35, 3023, 220, 1, 220)
    coroutine.yield()
end
if DTC_FA18C_CheckCondition_IsPPNotSelected("1") then
    DTC_ExecCommand(35, 3016, 220, 1, 220)
end
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3025, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
if DTC_FA18C_CheckCondition_IsPPNotSelected("3") then
    DTC_ExecCommand(35, 3018, 220, 1, 220)
end
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3026, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3025, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_InPPStation("8") then
        break
    end
    DTC_ExecCommand(35, 3023, 220, 1, 220)
    coroutine.yield()
end
if DTC_FA18C_CheckCondition_IsPPNotSelected("6") then
    DTC_ExecCommand(35, 3021, 220, 1, 220)
end
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3026, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(35, 3029, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_LeftMFDTAC() then
        break
    end
    DTC_ExecCommand(35, 3028, 220, 1, 220)
    coroutine.yield()
end
DTC_ExecCommand(35, 3015, 220, 1, 220)
DTC_FA18C_ExecCmd_SelectStore("SLMR", 35, 3016, 3017, 3018, 3019, 3020, 220, 1)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_StationSelected("3") then
        break
    end
    DTC_ExecCommand(35, 3023, 220, 1, 220)
    coroutine.yield()
end
DTC_ExecCommand(35, 3021, 220, 1, 220)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3014, 220, 1, 440)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3014, 220, 1, 440)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3014, 220, 1, 440)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3014, 220, 1, 440)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3014, 220, 1, 440)
DTC_ExecCommand(35, 3021, 220, 1, 220)
DTC_ExecCommand(35, 3021, 220, 1, 220)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(35, 3021, 220, 1, 220)
DTC_ExecCommand(35, 3021, 220, 1, 220)
DTC_ExecCommand(25, 3011, 220, 1, 440)
DTC_ExecCommand(25, 3011, 220, 1, 440)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(35, 3021, 220, 1, 220)
DTC_ExecCommand(35, 3022, 220, 1, 220)
DTC_ExecCommand(35, 3014, 220, 1, 220)
if DTC_FA18C_CheckCondition_IsTargetOfOpportunity() then
    DTC_ExecCommand(35, 3015, 220, 1, 220)
end
DTC_ExecCommand(35, 3024, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_InPPStation("3") then
        break
    end
    DTC_ExecCommand(35, 3023, 220, 1, 220)
    coroutine.yield()
end
if DTC_FA18C_CheckCondition_IsPPNotSelected("1") then
    DTC_ExecCommand(35, 3016, 220, 1, 220)
end
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3010, 220, 1, 440)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3020, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3024, 55.00, 1, 0)
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3027, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3027, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(25, 3022, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_Wait()
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(25, 3013, 220, 1, 440)
DTC_ExecCommand(25, 3012, 220, 1, 440)
DTC_ExecCommand(25, 3019, 55.00, 1, 0)
DTC_ExecCommand(25, 3018, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_Wait()
DTC_ExecCommand(35, 3024, 220, 1, 220)
DTC_ExecCommand(35, 3029, 220, 1, 220)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_RightMFDSUPT() then
        break
    end
    DTC_ExecCommand(36, 3028, 220, 1, 220)
    coroutine.yield()
end
if DTC_FA18C_CheckCondition_HMDOn() then
    DTC_ExecCommand(36, 3013, 220, 1, 220)
    for i = 1, 10 do
        if DTC_FA18C_CheckCondition_HMDMode("REJ 1") then
            break
        end
        DTC_ExecCommand(36, 3017, 220, 1, 220)
        coroutine.yield()
    end
    DTC_ExecCommand(36, 3029, 220, 1, 220)
    DTC_ExecCommand(36, 3016, 220, 1, 220)
    DTC_FA18C_ExecCmd_BoxHMDSetting("ALTITUDE", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("AIRSPEED", "ON", 36, 3014, 3017, 220, 1, 220, 3013)
    DTC_FA18C_ExecCmd_BoxHMDSetting("BARO/RADALT", "ON", 36, 3014, 3017, 220, 1, 220, 3013)
    DTC_FA18C_ExecCmd_BoxHMDSetting("BARO PRES", "ON", 36, 3014, 3017, 220, 1, 220, 3013)
    DTC_FA18C_ExecCmd_BoxHMDSetting("VSI", "ON", 36, 3014, 3017, 220, 1, 220, 3013)
    DTC_FA18C_ExecCmd_BoxHMDSetting("ALPHA", "ON", 36, 3014, 3017, 220, 1, 220, 3013)
    DTC_FA18C_ExecCmd_BoxHMDSetting("NIRD CIRCLE", "ON", 36, 3014, 3017, 220, 1, 220, 3013)
    DTC_FA18C_ExecCmd_BoxHMDSetting("MSL FOR", "ON", 36, 3014, 3017, 220, 1, 220, 3013)
    DTC_FA18C_ExecCmd_BoxHMDSetting("SP/AMR FOV", "ON", 36, 3014, 3017, 220, 1, 220, 3013)
    DTC_FA18C_ExecCmd_BoxHMDSetting("EW", "ON", 36, 3014, 3017, 220, 1, 220, 3013)
    DTC_FA18C_ExecCmd_BoxHMDSetting("HMD HEADING", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("HMD ELEV", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("A/C HEADING", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("TIME WINDOW", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("FLIR FOV", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("MEMBERS", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("CLOSEST FRND", "1", 36, 3014, 3017, 220, 1, 220, 3012)
    DTC_FA18C_ExecCmd_BoxHMDSetting("TUCD TRACK", "1", 36, 3014, 3017, 220, 1, 220, 3012)
    DTC_FA18C_ExecCmd_BoxHMDSetting("WINDOW      1", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("WINDOW      2", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("WINDOW      3", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("WINDOW      4", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("WINDOW      5", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("WINDOW      6", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("WINDOW      7", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("WINDOW      8", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("WINDOW      9", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("WINDOW     10", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("ALT_ASPD_BOX", "1", 36, 3014, 3017, 220, 1, 220, 3012)
    DTC_FA18C_ExecCmd_BoxHMDSetting("CLIMD_ASPD", "1", 36, 3014, 3017, 220, 1, 220, 3012)
    DTC_FA18C_ExecCmd_BoxHMDSetting("MACH", "1", 36, 3014, 3017, 220, 1, 220, 3012)
    DTC_FA18C_ExecCmd_BoxHMDSetting("G", "1", 36, 3014, 3017, 220, 1, 220, 3012)
    DTC_FA18C_ExecCmd_BoxHMDSetting("MAX G", "1", 36, 3014, 3017, 220, 1, 220, 3012)
    DTC_FA18C_ExecCmd_BoxHMDSetting("DONORS", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("OTHERS", "2", 36, 3014, 3017, 220, 1, 220, 3011)
    DTC_FA18C_ExecCmd_BoxHMDSetting("MIDS INFO", "ON", 36, 3014, 3017, 220, 1, 220, 3013)
    DTC_ExecCommand(36, 3029, 220, 1, 220)
    for i = 1, 10 do
        if DTC_FA18C_CheckCondition_RightMFDSUPT() then
            break
        end
        DTC_ExecCommand(36, 3028, 220, 1, 220)
        coroutine.yield()
    end
    DTC_ExecCommand(36, 3025, 220, 1, 220)
end
DTC_FA18C_ExecCmd_SetBingo(4500, 33, 3003, 3004, 110.0, 1, 110.0)
DTC_ExecCommand(25, 3004, 55.00, 1, 0)
DTC_ExecCommand(25, 3023, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_ExecCommand(25, 3003, 55.00, 1, 0)
DTC_ExecCommand(25, 3025, 55.00, 1, 0)
DTC_ExecCommand(25, 3021, 55.00, 1, 0)
DTC_ExecCommand(25, 3029, 110.0, 1, 0)
DTC_ExecCommand(25, 3014, 220, 1, 440)
DTC_ExecCommand(30, 3002, 11.00, -8, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
DTC_ExecCommand(30, 3002, 11.00, 0.015, 0)
for i = 1, 10 do
    if DTC_FA18C_CheckCondition_LeftMFDTAC() then
        break
    end
    DTC_ExecCommand(35, 3028, 220, 1, 220)
    coroutine.yield()
end
if DTC_FA18C_CheckCondition_FLIRAvailable() then
    DTC_ExecCommand(35, 3016, 220, 1, 220)
    if DTC_FA18C_CheckCondition_FLIROn() then
        DTC_ExecCommand(35, 3024, 220, 1, 220)
        DTC_ExecCommand(25, 3010, 220, 1, 440)
        DTC_ExecCommand(25, 3019, 55.00, 1, 0)
        DTC_ExecCommand(25, 3023, 55.00, 1, 0)
        DTC_ExecCommand(25, 3019, 55.00, 1, 0)
        DTC_ExecCommand(25, 3019, 55.00, 1, 0)
        DTC_ExecCommand(25, 3029, 110.0, 1, 0)
        DTC_ExecCommand(25, 3011, 220, 1, 440)
        DTC_ExecCommand(25, 3019, 55.00, 1, 0)
        DTC_ExecCommand(25, 3023, 55.00, 1, 0)
        DTC_ExecCommand(25, 3020, 55.00, 1, 0)
        DTC_ExecCommand(25, 3020, 55.00, 1, 0)
        DTC_ExecCommand(25, 3029, 110.0, 1, 0)
        DTC_ExecCommand(35, 3024, 220, 1, 220)
    end
end
