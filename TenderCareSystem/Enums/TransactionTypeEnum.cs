using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TenderCareSystem.Enums
{
    public enum TransactionTypeEnum
    {
        User = 1,
        Customer = 2,
        Cart = 3,
        CustomerUser = 4,
        LaundryItem = 5,
        UtilitiesAndSupplies = 6,
        SoilIn = 7,
        CleanShipping = 8,
        CartAssignment = 9,
        SortingLabor = 10,
        CartMaintenance = 11,
        Inventory = 12,
        Invoices = 13,
        RewashDiscardProperty = 14,
        Manifest = 15,
        Reports = 16,
        LaundryItemCategory = 17,
        ChangePassword = 18,
        UserPermission = 19,
        Equipment = 20,
        Login = 21,
        Logout = 22,
        About = 23,
        CustomerDivision = 24,
        CleanShippingItem = 25,
        Size = 26,
        EquipmentHeadAssetGroup = 27,
        EquipmentHeadCategory = 28,
        EquipmentHeadType = 29,
        EquipmentHeadDesignation = 30,       
        ManifestDetail = 31,
        CartLocation = 32,
        EquipmentHeadSubassembly = 33,
        Vendor = 34,
        LoginFailed = 35,
        ISCartOverride = 36,
        AncillaryCharges = 37,
        ManifestVoid = 38,
        LinenType = 39,
        //To display the Credential Form on the IL Screen
        //when the selected cart does not belong to the 
        //selected customer. Written By Ravi k on 7th May 2013
        ILEnum=40,
        ReportPrint=41,
        TrackedItem=42,
        CartPacker=43,
        ReasonableWeight =44,
        HangerBar =45
    }
}