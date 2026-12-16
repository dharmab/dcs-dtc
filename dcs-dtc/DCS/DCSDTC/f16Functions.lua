dofile(lfs.writedir() .. "Scripts/DCSDTC/commonFunctions.lua")

-- # Utility functions #

---@return DTCDisplay
function DTC_F16C_GetHUD()
    return DTC_GetDisplay(1)
end

---@return DTCDisplay
function DTC_F16C_GetDED()
    return DTC_ParseDisplay(6)
end

---@return DTCDisplay
function DTC_F16C_GetLeftMFD()
    return DTC_GetDisplay(4)
end

---@return DTCDisplay
function DTC_F16C_GetRightMFD()
    return DTC_GetDisplay(5)
end

---An MFD, as "left" or "right". Functions that read an MFD read the right MFD for any value
---other than "left".
---@alias F16CMFD "left"|"right"

---The commands and devices that DTC_F16C_ExecCmd_SelectMFDPage uses to find and open an MFD
---page.
---@class F16CMFDPageData
---@field firstPageId integer Command of the button below the first page label (OSB 14)
---@field secondPageId integer Command of the button below the second page label (OSB 13)
---@field thirdPageId integer Command of the button below the third page label (OSB 12)
---@field leftMFDDeviceID integer
---@field rightMFDDeviceID integer
---@field delay number Milliseconds to hold each button
---@field activation number

---Return true if `page` is the MFD's current page, the command of the button that opens it if it
---is one of the MFD's three pages, or false if it is not.
---@param page string Page label, such as "HSD"
---@param mfd DTCDisplay
---@param data F16CMFDPageData
---@return boolean|integer
function DTC_F16C_GetPage(page, mfd, data)
    local p1Selected = mfd["PB_Menu_Label_ROOT_14.2.PB_Menu_Label_ROOT_Selected14.2.PB_Menu_Label_Black_PB_14.1"] or ""
    local p2Selected = mfd["PB_Menu_Label_ROOT_13.2.PB_Menu_Label_ROOT_Selected13.2.PB_Menu_Label_Black_PB_13.1"] or ""
    local p3Selected = mfd["PB_Menu_Label_ROOT_12.2.PB_Menu_Label_ROOT_Selected12.2.PB_Menu_Label_Black_PB_12.1"] or ""

    if p1Selected == page or p2Selected == page or p3Selected == page then
        return true
    end

    local p1 = mfd["PB_Menu_Label_ROOT_14.2.PB_Menu_Label_14.1"] or ""
    local p2 = mfd["PB_Menu_Label_ROOT_13.2.PB_Menu_Label_13.1"] or ""
    local p3 = mfd["PB_Menu_Label_ROOT_12.2.PB_Menu_Label_12.1"] or ""

    if p1 == page then
        return data.firstPageId
    elseif p2 == page then
        return data.secondPageId
    elseif p3 == page then
        return data.thirdPageId
    else
        return false
    end
end

---Open a page on the left MFD if it has the page, or on the right MFD. Returns nothing if
---neither MFD has the page.
---@param page string Page label, such as "HSD"
---@param data F16CMFDPageData
---@return F16CMFD? mfd
---@return integer? deviceID
function DTC_F16C_ExecCmd_SelectMFDPage(page, data)
    local leftMFDPage = DTC_F16C_GetPage(page, DTC_F16C_GetLeftMFD(), data)
    local rightMFDPage = DTC_F16C_GetPage(page, DTC_F16C_GetRightMFD(), data)

    if leftMFDPage == false and rightMFDPage == false then
        return
    end

    local deviceID = 0
    ---@type F16CMFD?
    local mfd = nil

    if leftMFDPage ~= false then
        deviceID = data.leftMFDDeviceID
        mfd = "left"
        if leftMFDPage ~= true then
            DTC_ExecCommand(deviceID, leftMFDPage, data.delay, data.activation)
        end
    elseif rightMFDPage ~= false then
        deviceID = data.rightMFDDeviceID
        mfd = "right"
        if rightMFDPage ~= true then
            DTC_ExecCommand(deviceID, rightMFDPage, data.delay, data.activation)
        end
    end

    return mfd, deviceID
end

-- # Shared #

---@return boolean
function DTC_F16C_CheckCondition_NAVMode()
    local table = DTC_F16C_GetHUD()
    local str = table["HUD_BlankRoot_PH_com.2.HUD_Indication_bias.2.HUD_Window8_MasterMode.1"] or ""
    if str == "NAV" then
        return true
    end
    return false
end

-- # Datalink #

---Return true if the first letter of the datalink callsign is `letter` or empty.
---@param letter string
---@return boolean
function DTC_F16C_CheckCondition_FirstCallSignLetter(letter)
    local table = DTC_F16C_GetDED()
    local str = table["CallSign Name char1_inv"] or ""
    if str == letter or str == "" then
        return true
    end
    return false
end

---Return true if the second letter of the datalink callsign is `letter` or empty.
---@param letter string
---@return boolean
function DTC_F16C_CheckCondition_SecondCallSignLetter(letter)
    local table = DTC_F16C_GetDED()
    local str = table["CallSign Name char2_inv"] or ""
    if str == letter or str == "" then
        return true
    end
    return false
end

---@param status "YES"|"NO"
---@return boolean
function DTC_F16C_CheckCondition_FlightLead(status)
    local table = DTC_F16C_GetDED()
    local str = table["FL status"] or ""
    if str == status or str == "" then
        return true
    end
    return false
end

---@param position integer Team member number
---@param status "T"|"" "T" if the member is a TDOA member
---@return boolean
function DTC_F16C_CheckCondition_TDOA(position, status)
    local table = DTC_F16C_GetDED()
    local str = table["STN TDOA value_" .. position] or ""
    if str == status then
        return true
    end
    return false
end

---@class F16CEnableXMITData: F16CMFDPageData
---@field xmitButtonId integer Command of the HSD XMT button
---@field expected "OFF"|"TNDL"|"SMDL"

---Press the HSD XMT button until the datalink transmit mode is `data.expected`.
---@param data F16CEnableXMITData
function DTC_F16C_ExecCmd_EnableXMIT(data)
    local mfd, deviceID = DTC_F16C_ExecCmd_SelectMFDPage("HSD", data)
    if deviceID == nil then
        return
    end

    local table = {}
    if mfd == "left" then
        table = DTC_LinesToList(list_indication(4))
    elseif mfd == "right" then
        table = DTC_LinesToList(list_indication(5))
    else
        return
    end

    local i = 1
    repeat
        if table[i] == "OFF Table. Root. Unic ID: _id:132. Text" then
            local currMode = table[i + 2]

            if currMode == "OFF" then
                if data.expected == "TNDL" then
                    DTC_ExecCommand(deviceID, data.xmitButtonId, data.delay, data.activation)
                elseif data.expected == "SMDL" then
                    DTC_ExecCommand(deviceID, data.xmitButtonId, data.delay, data.activation)
                    DTC_ExecCommand(deviceID, data.xmitButtonId, data.delay, data.activation)
                end
            elseif currMode == "TNDL" then
                if data.expected == "OFF" then
                    DTC_ExecCommand(deviceID, data.xmitButtonId, data.delay, data.activation)
                    DTC_ExecCommand(deviceID, data.xmitButtonId, data.delay, data.activation)
                elseif data.expected == "SMDL" then
                    DTC_ExecCommand(deviceID, data.xmitButtonId, data.delay, data.activation)
                end
            elseif currMode == "SMDL" then
                if data.expected == "OFF" then
                    DTC_ExecCommand(deviceID, data.xmitButtonId, data.delay, data.activation)
                elseif data.expected == "TNDL" then
                    DTC_ExecCommand(deviceID, data.xmitButtonId, data.delay, data.activation)
                    DTC_ExecCommand(deviceID, data.xmitButtonId, data.delay, data.activation)
                end
            end

            return
        end
        i = i + 1
    until i > #table
end

-- # HARM/HTS #

---@return boolean
function DTC_F16C_CheckCondition_HARMEnabled()
    local table = DTC_F16C_GetDED()
    local str = table["Misc Item 0 Name"]
    if str == "HARM" then
        return true
    end
    return false
end

---@return boolean
function DTC_F16C_CheckCondition_HTSEnabled()
    local table = DTC_F16C_GetDED()
    local str = table["Misc Item E Name"]
    if str == "HTS" then
        return true
    end
    return false
end

---@class F16CSelectHARMData: F16CMFDPageData
---@field weaponStep integer Command of the SMS weapon step button

---Step through the SMS weapons until the AGM-88 is selected, up to 5 times.
---@param data F16CSelectHARMData
function DTC_F16C_ExecCmd_SelectHARM(data)
    local mfd, deviceID = DTC_F16C_ExecCmd_SelectMFDPage("SMS", data)
    if deviceID == nil then
        return
    end
    local strSearch = "AG88"

    for _ = 1, 5, 1 do
        local table = {}
        if mfd == "left" then
            table = DTC_F16C_GetLeftMFD()
        elseif mfd == "right" then
            table = DTC_F16C_GetRightMFD()
        else
            return
        end

        local str = table["Table. Root. Unic ID: _id:119.2.Table. Root. Unic ID: _id:119. Text.1"]
        if str == nil or str:sub(-#strSearch) == strSearch then
            return
        end

        DTC_ExecCommand(deviceID, data.weaponStep, data.delay, data.activation)
    end
end

---@param mfd F16CMFD
---@return boolean
function DTC_F16C_CheckCondition_HTSAllNotSelected(mfd)
    local mfdTable

    if mfd == "left" then
        mfdTable = DTC_F16C_GetLeftMFD()
    else
        mfdTable = DTC_F16C_GetRightMFD()
    end

    local str =
        mfdTable["ROOT_PAGE.2.HAD_THRT_PAGE.2.ALL Table. Root. Unic ID: _id:15.2.ALL Table. Root. Unic ID: _id:15. TextPH_id:18.2.ALL Table. Root. Unic ID: _id:15. TextPH_id:18. Text.1"]
    if str == "ALL" then
        return true
    end
    return false
end

---Each threat class field is the command of the class's button, or false to leave the class
---unselected.
---@class F16CBuildHTSMFDData: F16CMFDPageData
---@field threatButtonId integer
---@field allButtonId integer
---@field class1 integer|false
---@field class2 integer|false
---@field class3 integer|false
---@field class4 integer|false
---@field class5 integer|false
---@field class6 integer|false
---@field class7 integer|false
---@field class8 integer|false
---@field class9 integer|false
---@field class10 integer|false
---@field class11 integer|false
---@field manual integer|false

---Select the HTS threat classes on the HAD page.
---@param data F16CBuildHTSMFDData
function DTC_F16C_ExecCmd_BuildHTSMFD(data)
    local mfd, deviceID = DTC_F16C_ExecCmd_SelectMFDPage("HAD", data)
    if mfd == nil or deviceID == nil then
        return
    end

    DTC_ExecCommand(deviceID, data.threatButtonId, data.delay, data.activation)
    DTC_Wait()

    if DTC_F16C_CheckCondition_HTSAllNotSelected(mfd) then
        DTC_ExecCommand(deviceID, data.allButtonId, data.delay, data.activation)
    end

    DTC_ExecCommand(deviceID, data.allButtonId, data.delay, data.activation)

    if data.class1 then
        DTC_ExecCommand(deviceID, data.class1, data.delay, data.activation)
    end
    if data.class2 then
        DTC_ExecCommand(deviceID, data.class2, data.delay, data.activation)
    end
    if data.class3 then
        DTC_ExecCommand(deviceID, data.class3, data.delay, data.activation)
    end
    if data.class4 then
        DTC_ExecCommand(deviceID, data.class4, data.delay, data.activation)
    end
    if data.class5 then
        DTC_ExecCommand(deviceID, data.class5, data.delay, data.activation)
    end
    if data.class6 then
        DTC_ExecCommand(deviceID, data.class6, data.delay, data.activation)
    end
    if data.class7 then
        DTC_ExecCommand(deviceID, data.class7, data.delay, data.activation)
    end
    if data.class8 then
        DTC_ExecCommand(deviceID, data.class8, data.delay, data.activation)
    end
    if data.class9 then
        DTC_ExecCommand(deviceID, data.class9, data.delay, data.activation)
    end
    if data.class10 then
        DTC_ExecCommand(deviceID, data.class10, data.delay, data.activation)
    end
    if data.class11 then
        DTC_ExecCommand(deviceID, data.class11, data.delay, data.activation)
    end
    if (data.manual or false) == false then
        DTC_ExecCommand(deviceID, data.manual, data.delay, data.activation)
    end

    DTC_ExecCommand(deviceID, data.threatButtonId, data.delay, data.activation)
end

-- # MFD #

---@param mfd F16CMFD
---@param mode "RWS"|"VSR"|"TWS"
---@return boolean
function DTC_F16C_CheckCondition_CRMMode(mfd, mode)
    local table = {}

    if mfd == "left" then
        table = DTC_F16C_GetLeftMFD()
    else
        table = DTC_F16C_GetRightMFD()
    end

    local rws = table["RWS Table. Root. Unic ID: _id:14.2.RWS Table. Root. Unic ID: _id:14. Text.1"] or ""
    local vsr = table["VSR Table. Root. Unic ID: _id:16.2.VSR Table. Root. Unic ID: _id:16. Text.1"] or ""
    local tws = table["TWS Table. Root. Unic ID: _id:17.2.TWS Table. Root. Unic ID: _id:17. Text.1"] or ""
    if (mode == "RWS" and rws == "RWS") or (mode == "VSR" and vsr == "VSR") or (mode == "TWS" and tws == "TWS") then
        return true
    end

    return false
end

---@param mfd F16CMFD
---@param expectedBars number
---@return boolean
function DTC_F16C_CheckCondition_FCRBars(mfd, expectedBars)
    local table = {}

    if mfd == "left" then
        table = DTC_F16C_GetLeftMFD()
    else
        table = DTC_F16C_GetRightMFD()
    end

    local bars = table["FCR_NotModeMenu_RootAA.2.Table. Root. Unic ID: _id:8.2.Table. Root. Unic ID: _id:8. Text.1"]
        or ""
    local agr = table["AGR Table. Root. Unic ID: _id:9.2.AGR Table. Root. Unic ID: _id:9. Text.1"] or ""

    if agr == "AGR" or bars == "" or bars == tostring(expectedBars) then
        return true
    end

    return false
end

---@param mfd F16CMFD
---@param expAz number
---@return boolean
function DTC_F16C_CheckCondition_FCRAzimuth(mfd, expAz)
    local table = {}

    if mfd == "left" then
        table = DTC_F16C_GetLeftMFD()
    else
        table = DTC_F16C_GetRightMFD()
    end

    local az = table["FCR_NotModeMenu_RootAA.2.Table. Root. Unic ID: _id:9.2.Table. Root. Unic ID: _id:9. Text.2"]
        or table["FCR_NotModeMenu_RootAG.2.Table. Root. Unic ID: _id:34.2.Table. Root. Unic ID: _id:34. Text.2"]
        or ""
    local agr = table["AGR Table. Root. Unic ID: _id:10.2.AGR Table. Root. Unic ID: _id:10. Text.1"] or ""

    if agr == "AGR" or az == "" or az == tostring(expAz) then
        return true
    end

    return false
end

---@param mfd F16CMFD
---@param expRange number
---@return boolean
function DTC_F16C_CheckCondition_FCRRange(mfd, expRange)
    local table = {}

    if mfd == "left" then
        table = DTC_F16C_GetLeftMFD()
    else
        table = DTC_F16C_GetRightMFD()
    end

    local range = table["FCR_NotModeMenu_Root.2.Range_Scale_Root.2.Range_Scale_Value.1"] or ""
    local agr = table["AGR Table. Root. Unic ID: _id:10.2.AGR Table. Root. Unic ID: _id:10. Text.1"] or ""

    if agr == "AGR" or range == "" or range == tostring(expRange) then
        return true
    end

    return false
end

---@param mfd F16CMFD
---@return boolean
function DTC_F16C_CheckCondition_FCRRangeAuto(mfd)
    local table = {}

    if mfd == "left" then
        table = DTC_F16C_GetLeftMFD()
    else
        table = DTC_F16C_GetRightMFD()
    end

    local val = table["FCR_NotModeMenu_RootAG.2.FCR_MapMenu_RootAG.2.AUTO Table. Root. Unic ID: _id:17.2.AUTO Table. Root. Unic ID: _id:17. Text.1"]
        or ""
    local agr = table["AGR Table. Root. Unic ID: _id:10.2.AGR Table. Root. Unic ID: _id:10. Text.1"] or ""

    if agr == "AGR" or val ~= "AUTO" then
        return false
    end

    return true
end

-- # Misc #

---@return boolean
function DTC_F16C_CheckCondition_BullseyeNotSelected()
    local table = DTC_F16C_GetDED()
    local str = table["BULLSEYE LABEL"]
    if str == "BULLSEYE" then
        return true
    end
    return false
end

---@return boolean
function DTC_F16C_CheckCondition_TACANBandX()
    local table = DTC_F16C_GetDED()
    local str = table["TCN BAND XY"]
    if str == "X" then
        return true
    end
    return false
end

---@return boolean
function DTC_F16C_CheckCondition_TACANBandY()
    local table = DTC_F16C_GetDED()
    local str = table["TCN BAND XY"]
    if str == "Y" then
        return true
    end
    return false
end

---@return boolean
function DTC_F16C_CheckCondition_TACANNotTR()
    local table = DTC_F16C_GetDED()
    local str = table["TCN Mode"]
    if str == "T/R" then
        return false
    end
    return true
end

-- # Radios #

---@return boolean
function DTC_F16C_CheckCondition_RadioBoth()
    local table = DTC_F16C_GetDED()
    local str = table["Receiver Mode"] or ""
    if str == "MAIN" then
        return false
    end
    return true
end

-- # Waypoints #

---@return boolean
function DTC_F16C_CheckCondition_VIP_TO_TGT_NotSelected()
    local table = DTC_F16C_GetDED()
    local str1 = table["Visual initial point to TGT Label"] or ""
    local str2 = table["Visual initial point to TGT Label_inv"] or ""
    if (str1 == "VIP-TO-TGT") or (str2 == "VIP-TO-TGT") then
        return false
    end
    return true
end

---@return boolean
function DTC_F16C_CheckCondition_VIP_TO_TGT_NotHighlighted()
    local table = DTC_F16C_GetDED()
    local str = table["Visual initial point to TGT Label"]
    if str == "VIP-TO-TGT" then
        return true
    end
    return false
end

---@return boolean
function DTC_F16C_CheckCondition_VIP_TO_PUP_NotHighlighted()
    local table = DTC_F16C_GetDED()
    local str = table["Visual initial point to TGT Label"]
    if str == "VIP-TO-PUP" then
        return true
    end
    return false
end

---@return boolean
function DTC_F16C_CheckCondition_TGT_TO_VRP_NotSelected()
    local table = DTC_F16C_GetDED()
    local str1 = table["Target to VRP Label"] or ""
    local str2 = table["Target to VRP Label_inv"] or ""
    if (str1 == "TGT-TO-VRP") or (str2 == "TGT-TO-VRP") then
        return false
    end
    return true
end

---@return boolean
function DTC_F16C_CheckCondition_TGT_TO_VRP_NotHighlighted()
    local table = DTC_F16C_GetDED()
    local str = table["Target to VRP Label"]
    if str == "TGT-TO-VRP" then
        return true
    end
    return false
end

---@return boolean
function DTC_F16C_CheckCondition_TGT_TO_PUP_NotHighlighted()
    local table = DTC_F16C_GetDED()
    local str = table["Target to VRP Label"]
    if str == "TGT-TO-PUP" then
        return true
    end
    return false
end

---@return boolean
function DTC_F16C_CheckCondition_SniperPodLoaded()
    local table = DTC_F16C_GetDED()
    local str1 = table["ATP LASER MODE AA"] or ""
    if str1 == "" then
        return false
    end
    return true
end

---@param params DTCFrameParams
function DTC_F16C_AfterNextFrame(params)
    local mainPanel = GetDevice(0)
    local wxButton = mainPanel:get_argument_value(187)
    local flirIncDec = mainPanel:get_argument_value(188)

    --DTC_DebugDisplay2(DTC_F16C_GetLeftMFD(), "x")

    if wxButton == 1 then
        params["uploadCommand"] = "1"
    end
    if flirIncDec == 1 then
        params["showDTCCommand"] = "1"
    end
    if flirIncDec == -1 then
        params["hideDTCCommand"] = "1"
    end
end
