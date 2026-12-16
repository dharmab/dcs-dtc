DTC_F15E_ExecCmd_SaveCockpitFrontRearState()
if DTC_F15E_CheckCondition_InFrontCockpit() then
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3038, 140, 1, 0)
    DTC_ExecCommand(56, 3033, 140, 1, 0)
    DTC_ExecCommand(56, 3022, 140, 1, 0)
    DTC_ExecCommand(56, 3010, 280, 1, 70)
    DTC_ExecCommand(56, 3010, 280, 1, 70)
    DTC_ExecCommand(56, 3020, 140, 1, 0)
    DTC_ExecCommand(56, 3033, 140, 1, 0)
    DTC_ExecCommand(56, 3032, 140, 1, 0)
    DTC_ExecCommand(56, 3001, 280, 1, 70)
    DTC_Wait(500)
    if DTC_F15E_CheckCondition_UFCScratchPadDifferent("UFC_PILOT", "STR 1C") then
        DTC_ExecCommand(56, 3035, 140, 1, 0)
        DTC_ExecCommand(56, 3035, 140, 1, 0)
        DTC_ExecCommand(56, 3020, 140, 1, 0)
        DTC_ExecCommand(56, 3029, 140, 1, 0)
        DTC_ExecCommand(56, 3033, 140, 1, 0)
        DTC_ExecCommand(56, 3032, 140, 1, 0)
        DTC_ExecCommand(56, 3001, 280, 1, 70)
        DTC_Wait(500)
    end
    if DTC_F15E_CheckCondition_UFCScratchPadDifferent("UFC_PILOT", "STR 1C") then
        DTC_ExecCommand(56, 3020, 140, 1, 0)
        DTC_ExecCommand(56, 3033, 140, 1, 0)
        DTC_ExecCommand(56, 3032, 140, 1, 0)
        DTC_ExecCommand(56, 3001, 280, 1, 70)
    end
    DTC_ExecCommand(56, 3033, 140, 1, 0)
    DTC_ExecCommand(56, 3021, 140, 1, 0)
    DTC_ExecCommand(56, 3025, 140, 1, 0)
    DTC_ExecCommand(56, 3022, 140, 1, 0)
    DTC_ExecCommand(56, 3036, 140, 1, 0)
    DTC_ExecCommand(56, 3026, 140, 1, 0)
    DTC_ExecCommand(56, 3036, 140, 1, 0)
    DTC_ExecCommand(56, 3036, 140, 1, 0)
    DTC_ExecCommand(56, 3030, 140, 1, 0)
    DTC_ExecCommand(56, 3002, 280, 1, 70)
    DTC_ExecCommand(56, 3033, 140, 1, 0)
    DTC_ExecCommand(56, 3027, 140, 1, 0)
    DTC_ExecCommand(56, 3036, 140, 1, 0)
    DTC_ExecCommand(56, 3025, 140, 1, 0)
    DTC_ExecCommand(56, 3036, 140, 1, 0)
    DTC_ExecCommand(56, 3026, 140, 1, 0)
    DTC_ExecCommand(56, 3032, 140, 1, 0)
    DTC_ExecCommand(56, 3032, 140, 1, 0)
    DTC_ExecCommand(56, 3032, 140, 1, 0)
    DTC_ExecCommand(56, 3036, 140, 1, 0)
    DTC_ExecCommand(56, 3003, 280, 1, 70)
    DTC_ExecCommand(56, 3036, 140, 1, 0)
    DTC_ExecCommand(56, 3008, 280, 1, 70)
    DTC_ExecCommand(56, 3020, 140, 1, 0)
    DTC_ExecCommand(56, 3036, 140, 1, 0)
    DTC_ExecCommand(56, 3007, 280, 1, 70)
    DTC_ExecCommand(56, 3038, 140, 1, 0)
    DTC_ExecCommand(56, 3020, 140, 1, 0)
    DTC_ExecCommand(56, 3033, 140, 1, 0)
    DTC_ExecCommand(56, 3032, 140, 1, 0)
    DTC_ExecCommand(56, 3010, 280, 1, 70)
end
if DTC_F15E_CheckCondition_InRearCockpit() then
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3038, 140, 1, 0)
    DTC_ExecCommand(57, 3033, 140, 1, 0)
    DTC_ExecCommand(57, 3022, 140, 1, 0)
    DTC_ExecCommand(57, 3010, 280, 1, 70)
    DTC_ExecCommand(57, 3010, 280, 1, 70)
    DTC_ExecCommand(57, 3020, 140, 1, 0)
    DTC_ExecCommand(57, 3033, 140, 1, 0)
    DTC_ExecCommand(57, 3032, 140, 1, 0)
    DTC_ExecCommand(57, 3001, 280, 1, 70)
    DTC_Wait(500)
    if DTC_F15E_CheckCondition_UFCScratchPadDifferent("UFC_WSO", "STR 1C") then
        DTC_ExecCommand(57, 3035, 140, 1, 0)
        DTC_ExecCommand(57, 3035, 140, 1, 0)
        DTC_ExecCommand(57, 3020, 140, 1, 0)
        DTC_ExecCommand(57, 3029, 140, 1, 0)
        DTC_ExecCommand(57, 3033, 140, 1, 0)
        DTC_ExecCommand(57, 3032, 140, 1, 0)
        DTC_ExecCommand(57, 3001, 280, 1, 70)
        DTC_Wait(500)
    end
    if DTC_F15E_CheckCondition_UFCScratchPadDifferent("UFC_WSO", "STR 1C") then
        DTC_ExecCommand(57, 3020, 140, 1, 0)
        DTC_ExecCommand(57, 3033, 140, 1, 0)
        DTC_ExecCommand(57, 3032, 140, 1, 0)
        DTC_ExecCommand(57, 3001, 280, 1, 70)
    end
    DTC_ExecCommand(57, 3033, 140, 1, 0)
    DTC_ExecCommand(57, 3021, 140, 1, 0)
    DTC_ExecCommand(57, 3025, 140, 1, 0)
    DTC_ExecCommand(57, 3022, 140, 1, 0)
    DTC_ExecCommand(57, 3036, 140, 1, 0)
    DTC_ExecCommand(57, 3026, 140, 1, 0)
    DTC_ExecCommand(57, 3036, 140, 1, 0)
    DTC_ExecCommand(57, 3036, 140, 1, 0)
    DTC_ExecCommand(57, 3030, 140, 1, 0)
    DTC_ExecCommand(57, 3002, 280, 1, 70)
    DTC_ExecCommand(57, 3033, 140, 1, 0)
    DTC_ExecCommand(57, 3027, 140, 1, 0)
    DTC_ExecCommand(57, 3036, 140, 1, 0)
    DTC_ExecCommand(57, 3025, 140, 1, 0)
    DTC_ExecCommand(57, 3036, 140, 1, 0)
    DTC_ExecCommand(57, 3026, 140, 1, 0)
    DTC_ExecCommand(57, 3032, 140, 1, 0)
    DTC_ExecCommand(57, 3032, 140, 1, 0)
    DTC_ExecCommand(57, 3032, 140, 1, 0)
    DTC_ExecCommand(57, 3036, 140, 1, 0)
    DTC_ExecCommand(57, 3003, 280, 1, 70)
    DTC_ExecCommand(57, 3036, 140, 1, 0)
    DTC_ExecCommand(57, 3008, 280, 1, 70)
    DTC_ExecCommand(57, 3020, 140, 1, 0)
    DTC_ExecCommand(57, 3036, 140, 1, 0)
    DTC_ExecCommand(57, 3007, 280, 1, 70)
    DTC_ExecCommand(57, 3038, 140, 1, 0)
    DTC_ExecCommand(57, 3020, 140, 1, 0)
    DTC_ExecCommand(57, 3033, 140, 1, 0)
    DTC_ExecCommand(57, 3032, 140, 1, 0)
    DTC_ExecCommand(57, 3010, 280, 1, 70)
end
if DTC_F15E_CheckCondition_InFrontCockpit() then
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3038, 140, 1, 0)
    if DTC_F15E_CheckCondition_IsRadioPresetOrFreqSelected("UFC_PILOT", "1", "freq") then
        DTC_ExecCommand(56, 3019, 70, 1, 70)
    end
    DTC_ExecCommand(56, 3005, 280, 1, 70)
    DTC_ExecCommand(56, 3021, 140, 1, 0)
    DTC_ExecCommand(56, 3036, 140, 1, 0)
    DTC_ExecCommand(56, 3055, 70, 1, 70)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3011, 70, 1, 0)
    if DTC_F15E_CheckCondition_IsRadioGuardEnabledDisabled("UFC_PILOT", "1", "enabled") then
        DTC_ExecCommand(56, 3033, 140, 1, 0)
        DTC_ExecCommand(56, 3019, 70, 1, 70)
    end
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3038, 140, 1, 0)
    DTC_ExecCommand(56, 3020, 140, 1, 0)
    DTC_ExecCommand(56, 3021, 140, 1, 0)
    DTC_ExecCommand(56, 3025, 140, 1, 0)
    DTC_ExecCommand(56, 3026, 140, 1, 0)
    DTC_ExecCommand(56, 3036, 140, 1, 0)
    DTC_ExecCommand(56, 3036, 140, 1, 0)
    DTC_ExecCommand(56, 3006, 280, 1, 70)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3006, 280, 1, 70)
    if not DTC_F15E_CheckCondition_AMSelected("UFC_PILOT") then
        DTC_ExecCommand(56, 3009, 280, 1, 70)
    end
    DTC_ExecCommand(56, 3025, 140, 1, 0)
    DTC_ExecCommand(56, 3036, 140, 1, 0)
    DTC_ExecCommand(56, 3056, 70, 1, 70)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3012, 70, 1, 0)
    if DTC_F15E_CheckCondition_IsRadioGuardEnabledDisabled("UFC_PILOT", "2", "enabled") then
        DTC_ExecCommand(56, 3033, 140, 1, 0)
        DTC_ExecCommand(56, 3023, 70, 1, 70)
    end
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3038, 140, 1, 0)
end
if DTC_F15E_CheckCondition_InRearCockpit() then
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3038, 140, 1, 0)
    if DTC_F15E_CheckCondition_IsRadioPresetOrFreqSelected("UFC_WSO", "1", "freq") then
        DTC_ExecCommand(57, 3019, 70, 1, 70)
    end
    DTC_ExecCommand(57, 3005, 280, 1, 70)
    DTC_ExecCommand(57, 3021, 140, 1, 0)
    DTC_ExecCommand(57, 3036, 140, 1, 0)
    DTC_ExecCommand(57, 3055, 70, 1, 70)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3011, 70, 1, 70)
    if DTC_F15E_CheckCondition_IsRadioGuardEnabledDisabled("UFC_WSO", "1", "enabled") then
        DTC_ExecCommand(57, 3033, 140, 1, 0)
        DTC_ExecCommand(57, 3019, 70, 1, 70)
    end
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3038, 140, 1, 0)
    DTC_ExecCommand(57, 3020, 140, 1, 0)
    DTC_ExecCommand(57, 3021, 140, 1, 0)
    DTC_ExecCommand(57, 3025, 140, 1, 0)
    DTC_ExecCommand(57, 3026, 140, 1, 0)
    DTC_ExecCommand(57, 3036, 140, 1, 0)
    DTC_ExecCommand(57, 3036, 140, 1, 0)
    DTC_ExecCommand(57, 3006, 280, 1, 70)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3006, 280, 1, 70)
    if not DTC_F15E_CheckCondition_AMSelected("UFC_WSO") then
        DTC_ExecCommand(57, 3009, 280, 1, 70)
    end
    DTC_ExecCommand(57, 3025, 140, 1, 0)
    DTC_ExecCommand(57, 3036, 140, 1, 0)
    DTC_ExecCommand(57, 3056, 70, 1, 70)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3012, 70, 1, 70)
    if DTC_F15E_CheckCondition_IsRadioGuardEnabledDisabled("UFC_WSO", "2", "enabled") then
        DTC_ExecCommand(57, 3033, 140, 1, 0)
        DTC_ExecCommand(57, 3023, 70, 1, 70)
    end
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3038, 140, 1, 0)
end
if DTC_F15E_CheckCondition_InFrontCockpit() then
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3035, 140, 1, 0)
    DTC_ExecCommand(56, 3038, 140, 1, 0)
    DTC_ExecCommand(56, 3002, 280, 1, 70)
    DTC_ExecCommand(56, 3020, 140, 1, 0)
    DTC_ExecCommand(56, 3001, 280, 1, 70)
    if DTC_F15E_CheckCondition_IsTACANBand("UFC_PILOT", "Y") then
        DTC_ExecCommand(56, 3001, 280, 1, 70)
    end
    DTC_ExecCommand(56, 3003, 280, 1, 70)
    if not DTC_F15E_CheckCondition_IsTACANOff("UFC_PILOT") then
        DTC_ExecCommand(56, 3010, 280, 1, 70)
    end
    DTC_ExecCommand(56, 3038, 140, 1, 0)
end
if DTC_F15E_CheckCondition_InRearCockpit() then
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3035, 140, 1, 0)
    DTC_ExecCommand(57, 3038, 140, 1, 0)
    DTC_ExecCommand(57, 3002, 280, 1, 70)
    DTC_ExecCommand(57, 3020, 140, 1, 0)
    DTC_ExecCommand(57, 3001, 280, 1, 70)
    if DTC_F15E_CheckCondition_IsTACANBand("UFC_WSO", "Y") then
        DTC_ExecCommand(57, 3001, 280, 1, 70)
    end
    DTC_ExecCommand(57, 3003, 280, 1, 70)
    if not DTC_F15E_CheckCondition_IsTACANOff("UFC_WSO") then
        DTC_ExecCommand(57, 3010, 280, 1, 70)
    end
    DTC_ExecCommand(57, 3038, 140, 1, 0)
end
DTC_Wait(1000)
if not DTC_F15E_CheckCondition_InFrontCockpit() then
    DTC_F15E_ExecCmd_GoToRearCockpit()
end
if DTC_F15E_CheckCondition_InFrontCockpit() then
    DTC_F15E_ExecCmd_GoToFrontCockpit()
end
DTC_Wait(1000)
if DTC_F15E_CheckCondition_InRearCockpit() then
    DTC_F15E_ExecCmd_GoToRearCockpit()
    if not DTC_F15E_CheckCondition_DisplayInMainMenu("RLMPD") then
        DTC_ExecCommand(38, 3071, 70, 1, 0)
        DTC_Wait()
    end
    if not DTC_F15E_CheckCondition_DisplayInMainMenu("RLMPD") then
        DTC_ExecCommand(38, 3071, 70, 1, 0)
        DTC_Wait()
    end
    if DTC_F15E_CheckCondition_ProgBoxed("RLMPD") then
        DTC_ExecCommand(38, 3066, 70, 1, 0)
        DTC_Wait()
    end
    if DTC_F15E_CheckCondition_NoDisplaysProgrammed("RLMPD") then
        DTC_ExecCommand(38, 3066, 70, 1, 0)
        DTC_ExecCommand(38, 3068, 70, 1, 0)
        DTC_ExecCommand(38, 3066, 70, 1, 0)
        DTC_ExecCommand(38, 3068, 70, 1, 0)
    end
end
DTC_F15E_ExecCmd_RestoreCockpitFrontRearState()
