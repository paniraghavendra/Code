using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BarcodeLib;
using System.Drawing;

namespace TenderCareSystem.Classes
{
    class GenerateBarcode
    {
        Barcode barCodeGenerator = new Barcode();

        #region Public Properties
        private string barcodeText;
        private string barcodeFilePath;

        public string BarcodeText
        {
            set
            {
                this.barcodeText = value;
            }
            get
            {
                return this.barcodeText;
            }
        }

        public string BarcodeFilePath
        {
            set
            {
                this.barcodeFilePath = value;
            }
            get
            {
                return this.barcodeFilePath;
            }
        }
        #endregion Public Properties

        #region BarcodeGeneration Functions
        public Byte[] GetBarcodeImage()
        {
            int W = Convert.ToInt32(250);
            int H = Convert.ToInt32(180);
            //Byte barcodeImage = new Byte() ;// = new Image();

            barCodeGenerator.Alignment = BarcodeLib.AlignmentPositions.CENTER;
            barCodeGenerator.RawData = this.BarcodeText.Trim();
           
            BarcodeLib.TYPE type = BarcodeLib.TYPE.UNSPECIFIED;
            type = BarcodeLib.TYPE.CODE128;
            
            try
            {
                if (type != BarcodeLib.TYPE.UNSPECIFIED)
                {
                    //===== Encoding performed here =====
                    Image img  = barCodeGenerator.Encode(type, barCodeGenerator.RawData.Trim(), W, H);
                    //===================================

                    //Generated Barcode Imga ewill stored locally in the system
                    if (System.IO.Directory.Exists(this.BarcodeFilePath))
                    {
                        barCodeGenerator.SaveImage(this.BarcodeFilePath + this.BarcodeText.Trim() + ".JPG", SaveTypes.JPG);
                    }
                    else
                    {
                        System.IO.Directory.CreateDirectory(this.BarcodeFilePath);
                        barCodeGenerator.SaveImage(this.BarcodeFilePath + this.BarcodeText.Trim() + ".JPG", SaveTypes.JPG);
                    }
                    //the data encoded to barcode will be sent to the variable as
                    //bytes to make it readable while displaying the data in the 
                    //report.
                    setImage = barCodeGenerator.Encoded_Image_Bytes; 
                }
            }//try
            catch (Exception ex)
            {
                TenderCareSystem.Classes.Common.DisplayError(ex);
                TenderCareSystem.Classes.ErrorHandler.LogExceptionToDataBase(ex, "Barcode Generation Error");
            }//catch
            return setImage;
        }
        #endregion BarcodeGeneration Functions


        public byte[] setImage { get; set; }
    }
}
