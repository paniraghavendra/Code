using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using System.Reflection;
using System.Windows.Forms;
using System.Data;

namespace TenderCareSystem.Classes
{
    /// <summary>
    /// Class is created to write common functions for 
    /// locking transactions in edit and delete mode.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 12-July-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : --
    /// Modified Reason : --
    /// </history>
    
    internal class TransactionLock
    {
        /// <summary>
        /// Function will check whether transaction is locked
        /// if it is locked, then return true else return false
        /// Created By  : Suvarna S.    Date : 12-July-2011
        /// Modified By :               Date :
        /// </summary>
        /// <returns>bool</returns>
        public static bool CheckTransactionLock(Enums.ConcurrencyEnum tableName, int id)           
        {
            bool changeFlag = false;
            
            switch (tableName)
            {
                case Enums.ConcurrencyEnum.LinenItem:
                    List<Entities.LinenItem> objLinenItem = BL.LinenItem.LinenItemSelectSingleID(id);

                    if ((objLinenItem != null) && (objLinenItem.Count > 0))
                    {
                        if (objLinenItem[0].Locked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later."); 
                            changeFlag = true;
                        }
                        else
                        {
                            BL.LinenItem.LinenItemUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.LinenItemCategoy:
                    List<Entities.LinenItemCategory> objLinenItemCategory = BL.LinenItemCategory.LinenItemCategorySelectSingleID(id);

                    if ((objLinenItemCategory != null) && (objLinenItemCategory.Count > 0))
                    {
                        if (objLinenItemCategory[0].Locked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later."); 
                            changeFlag = true;
                        }
                        else
                        {
                            BL.LinenItemCategory.LinenItemCategoryUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.User:
                    List<Entities.User> objUser = BL.User.UserSelectSingleID(id);

                    if ((objUser != null) && (objUser.Count > 0))
                    {
                        if (objUser[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later."); 
                            changeFlag = true;
                        }
                        else
                        {
                            BL.User.UserUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.CustomerUser:
                    List<Entities.CustomerUser> objCustomerUser = BL.CustomerUser.CustomerUserSelectSingleID(id);

                    if ((objCustomerUser != null) && (objCustomerUser.Count > 0))
                    {
                        if (objCustomerUser[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.CustomerUser.CustomerUserUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.Cart:
                    List<Entities.Cart> objCart = BL.Cart.CartSelectSingle(id);

                    if ((objCart != null) && (objCart.Count > 0))
                    {
                        if (objCart[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.Cart.CartUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.Size:
                    List<Entities.Size> objSize = BL.Size.SizeSelectSingleID(id);

                    if ((objSize != null) && (objSize.Count > 0))
                    {
                        if (objSize[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.Size.SizeUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.Customer:
                    List<Entities.Customer> objCustomer = BL.Customer.CustomerSelectSingleID(id);

                    if ((objCustomer != null) && (objCustomer.Count > 0))
                    {
                        if (objCustomer[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.Customer.CustomerUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.CustomerDivision:
                    List<Entities.CustomerDivision> objCustomerDivision = BL.CustomerDivision.CustomerDivisionSelectSingle(id);

                    if ((objCustomerDivision != null) && (objCustomerDivision.Count > 0))
                    {
                        if (objCustomerDivision[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.CustomerDivision.CustomerDivisionUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.UtilityItem:
                    List<Entities.UtilityItem> objUtilityItem = BL.UtilityItem.UtilityItemSelectSingleID(id);

                    if ((objUtilityItem != null) && (objUtilityItem.Count > 0))
                    {
                        if (objUtilityItem[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.UtilityItem.UtilityItemUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.Equipment:
                    List<Entities.Equipment> objEquipment = BL.Equipment.EquipmentSelectSingleID(id);

                    if ((objEquipment != null) && (objEquipment.Count > 0))
                    {
                        if (objEquipment[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.Equipment.EquipmentUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.Vendor:
                    List<Entities.Vendor> objVendor = BL.Vendor.VendorSelectSingle(id);

                    if ((objVendor != null) && (objVendor.Count > 0))
                    {
                        if (objVendor[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.Vendor.VendorUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.AssetGroup:
                    List<Entities.EquipmentHeadAssetGroup> objAssetGroup = BL.Equipment.EquipmentHeadAssetGroupSelectSingleID(id);

                    if ((objAssetGroup != null) && (objAssetGroup.Count > 0))
                    {
                        if (objAssetGroup[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.Equipment.EquipmentHeadAssetGroupUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.Category:
                    List<Entities.EquipmentHeadCategory> objCategory = BL.Equipment.EquipmentHeadCategorySelectSingleID(id);

                    if ((objCategory != null) && (objCategory.Count > 0))
                    {
                        if (objCategory[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.Equipment.EquipmentHeadCategoryUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.Type:
                    List<Entities.EquipmentHeadType> objType = BL.Equipment.EquipmentHeadTypeSelectSingleID(id);

                    if ((objType != null) && (objType.Count > 0))
                    {
                        if (objType[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.Equipment.EquipmentHeadTypeUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.Subassembly:
                    List<Entities.EquipmentHeadSubassembly> objSubassembly = BL.Equipment.EquipmentHeadSubassemblySelectSingleID(id);

                    if ((objSubassembly != null) && (objSubassembly.Count > 0))
                    {
                        if (objSubassembly[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.Equipment.EquipmentHeadSubassemblyUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.Designation:
                    List<Entities.EquipmentHeadDesignation> objDesignation = BL.Equipment.EquipmentHeadDesignationSelectSingleID(id);

                    if ((objDesignation != null) && (objDesignation.Count > 0))
                    {
                        if (objDesignation[0].IsLocked)
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.Equipment.EquipmentHeadDesignationUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                case Enums.ConcurrencyEnum.Vehicle:
                    DataTable dtVehicle = BL.Vehicle.VehicleDataSingle(id);

                    if ((dtVehicle != null) && (dtVehicle.Rows.Count > 0))
                    {
                        if (Convert.ToBoolean(dtVehicle.Rows[0]["IsLocked"]))
                        {
                            MessageBox.Show("This transaction has been locked. Please try again later.");
                            changeFlag = true;
                        }
                        else
                        {
                            BL.Vehicle.VehicleUpdateLockedFlag(id, true);
                        }
                    }

                    break;

                default:
                    break;
            }

            return changeFlag;
        }
    }
}