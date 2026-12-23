using HidSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HOST.FormBoot;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HOST
{
    static class BootRoutine
    {
        private const byte MAJOR_VERSION = 1;
        private const byte MINOR_VERSION = 0;
        private const uint ADDR_VERSION = 0x01;

        private const byte VERIFICATION = 0xAA;
        private const uint ADDR_VERIF = 0x00;

        private const uint ADDR_CALIB = 0x03;

        private const uint ADDR_STUDIES = 292096; //0x047500, pagina 1142 (base 1)
        private const uint EEPROM_SIZE = 524288; //Ultima direccion: 0x07FFFF
        private const byte EEPROM_ERASE_BLOCK_SIZE = 32;

        private static HidDevice device;
        private static HidStream stream;

        private const string TXT_ERROR_HEX = "Error interno en archivo hex";
        private const string TXT_ERROR_HID = "No se encuentra el equipo";
        private const string TXT_ERROR_UPDATE = "Error durante la actualizacion";
        private const string TXT_END_OK = "Equipo actualizado";

        //FRAME FORMAT -> <SOH>[<DATA>…]<CRCL><CRCH><EOT>
        private const byte SOH = 0x01;
        private const byte EOT = 0x04;
        private const byte DLE = 0x10;

        //Command Value in Hexadecimal      Description
        //0x01                              Read the bootloader version information
        //0x02                              Erase Flash
        //0x03                              Program Flash
        //0x04                              Read CRC
        //0x05                              Jump to application
        private const byte READ_VERSION = 0x01;
        private const byte ERASE_FLASH = 0x02;
        private const byte PROGRAM_FLASH = 0x03;
        private const byte READ_CRC = 0x04;
        private const byte JUMP_TO_APP = 0x05;
        private const byte WRITE_EEPROM = 0x06;
        private const byte READ_EEPROM = 0x07;

        //static ushort[] datos = new ushort[] { 100, 200, 300, 400, 500 };

        static private ushort[] crc_table = new ushort[] {0x0000, 0x1021, 0x2042, 0x3063, 0x4084, 0x50a5, 0x60c6, 0x70e7, 0x8108, 0x9129, 0xa14a, 0xb16b, 0xc18c, 0xd1ad, 0xe1ce, 0xf1ef};

        public static event UpdateFormDelegate OnUpdateFormDelegate;
        public static void GoRoutine()
        {
            FormResponse fResp;
            if (HexFile.HexLineList != null)
            {
                try
                {
                    //Buscar dispositivo HID                
                    device = EnumerateDevices(0x04d8, 0x003c);
                    if(device == null)
                    {
                        fResp = new FormResponse(0, TXT_ERROR_HID, null, false);
                        OnUpdateFormDelegate(fResp);
                        return;
                    }
                    //ABRIR DISPOSITIVO 
                    stream = device.Open();
                    if (stream != null)
                    {
                        //READ VERSION
                        byte[] data = ConvertToReportSend(ConvertDataToFrame(new byte[] { }, READ_VERSION));                        
                        stream.Write(data, 0, data.Length);
                        byte[] buffer = new byte[device.GetMaxInputReportLength()];
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        byte[] dataRx = ConvertFrameToData(buffer, READ_VERSION);
                        if (dataRx != null)
                        {
                            byte majorVer = dataRx[0];
                            byte minorVer = dataRx[1];

                            //ERASE FLASH
                            data = ConvertToReportSend(ConvertDataToFrame(new byte[] { }, ERASE_FLASH));
                            stream.Write(data, 0, data.Length);
                            buffer = new byte[device.GetMaxInputReportLength()];
                            bytesRead = stream.Read(buffer, 0, buffer.Length);
                            dataRx = ConvertFrameToData(buffer, ERASE_FLASH);
                            if (dataRx != null)
                            {
                                bool error = false;
                                //Program Flash ------------------------------------------->
                                foreach (byte[] line in HexFile.HexLineList)
                                {
                                    data = ConvertToReportSend(ConvertDataToFrame(line, PROGRAM_FLASH));
                                    stream.Write(data, 0, data.Length);
                                    buffer = new byte[device.GetMaxInputReportLength()];
                                    bytesRead = stream.Read(buffer, 0, buffer.Length);
                                    dataRx = ConvertFrameToData(buffer, PROGRAM_FLASH);
                                    if (dataRx == null)
                                    {
                                        error = true;
                                        break;
                                    }
                                }   
                                if(error==false)
                                {
                                    //CRC Pendiente
                                    //Del lado del PIC parece que no esta implementado correctamente, la app de microchip no llama al comando CRC nunca

                                    //EEPROM IMAGENES --------------------------------------------------------->
                                    foreach (EepromDataImg eepromDI in EepromFileImg.EepromDataImgList)
                                    {                                                                                
                                        for (int i = 0; i < EepromDataImg.BlockNum; i++)
                                        {
                                            byte[] eepBuf = new byte[EepromDataImg.BlockSize + 3]; //Data + Add
                                            byte[] address = BitConverter.GetBytes(eepromDI.Adds[i]);
                                            eepBuf[0] = address[0];
                                            eepBuf[1] = address[1];
                                            eepBuf[2] = address[2];
                                            for(int j = 0; j < EepromDataImg.BlockSize; j++)
                                            {
                                                eepBuf[j+3]=eepromDI.Blocks[i][j];
                                            }
                                            
                                            data = ConvertToReportSend(ConvertDataToFrame(eepBuf, WRITE_EEPROM));
                                            stream.Write(data, 0, data.Length);
                                            buffer = new byte[device.GetMaxInputReportLength()];
                                            bytesRead = stream.Read(buffer, 0, buffer.Length);
                                            dataRx = ConvertFrameToData(buffer, WRITE_EEPROM);
                                            if (dataRx == null)
                                            {
                                                error = true;
                                                break; 
                                            }                                            
                                        }
                                    }
                                    if (error == false)
                                    {
                                        //Version --------------------------------------->
                                        byte[] version = new byte[5];
                                        byte[] address = BitConverter.GetBytes(ADDR_VERSION);
                                        version[0] = address[0];
                                        version[1] = address[1];
                                        version[2] = address[2];
                                        version[3] = MAJOR_VERSION;
                                        version[4] = MINOR_VERSION;
                                        data = ConvertToReportSend(ConvertDataToFrame(version, WRITE_EEPROM));
                                        stream.Write(data, 0, data.Length);
                                        buffer = new byte[device.GetMaxInputReportLength()];
                                        bytesRead = stream.Read(buffer, 0, buffer.Length);
                                        dataRx = ConvertFrameToData(buffer, WRITE_EEPROM);
                                        if (dataRx == null)
                                        {
                                            error = true;                                            
                                        }

                                        //READ EEP DEGUG
                                        byte[] eepVerif = new byte[4]; //Add + Length
                                        address = BitConverter.GetBytes(ADDR_VERIF);
                                        eepVerif[0] = address[0];
                                        eepVerif[1] = address[1];
                                        eepVerif[2] = address[2];
                                        eepVerif[3] = 1; //Length
                                        data = ConvertToReportSend(ConvertDataToFrame(eepVerif, READ_EEPROM));
                                        stream.Write(data, 0, data.Length);
                                        buffer = new byte[device.GetMaxInputReportLength()];
                                        bytesRead = stream.Read(buffer, 0, buffer.Length);
                                        dataRx = ConvertFrameToData(buffer, READ_EEPROM);
                                        if (dataRx == null || dataRx.Length != 1)
                                        {
                                            error = true;
                                        }
                                        if (error == false && dataRx != null && dataRx.Length == 1 && dataRx[0] != VERIFICATION)
                                        {
                                            //BLoque Calib (SOLO EN LA PRIMER VERSION)
                                            byte[] calib = new byte[29];
                                            address = BitConverter.GetBytes(ADDR_CALIB);
                                            calib[0] = address[0];
                                            calib[1] = address[1];
                                            calib[2] = address[2];
                                            calib[3] = 215; //Sonda 226
                                            calib[4] = 195; //Sonda 1K0
                                            calib[5] = 171; //Ipsi 500
                                            calib[6] = 172; //Ipsi 1K0
                                            calib[7] = 173; //Ipsi 2K0
                                            calib[8] = 174; //Ipsi 4K0
                                            calib[9] = 175; //Contra 500
                                            calib[10] = 176; //Contra 1K0
                                            calib[11] = 177; //Contra 2K0
                                            calib[12] = 178; //Contra 4K0
                                            ushort aux = 3000;  //delta presion +200
                                            calib[13] = (byte)(aux & 0xFF);
                                            calib[14] = (byte)((aux >> 8) & 0xFF);
                                            aux = 700;  //delta presion -200
                                            calib[15] = (byte)(aux & 0xFF);
                                            calib[16] = (byte)((aux >> 8) & 0xFF);
                                            aux = 50000; //0.5ml 226
                                            calib[17] = (byte)(aux & 0xFF);
                                            calib[18] = (byte)((aux >> 8) & 0xFF);
                                            aux = 20000; //2.0ml 226
                                            calib[19] = (byte)(aux & 0xFF);
                                            calib[20] = (byte)((aux >> 8) & 0xFF);
                                            aux = 5000; //5.0ml 226
                                            calib[21] = (byte)(aux & 0xFF);
                                            calib[22] = (byte)((aux >> 8) & 0xFF);
                                            aux = 40000; //0.5ml 1K0
                                            calib[23] = (byte)(aux & 0xFF);
                                            calib[24] = (byte)((aux >> 8) & 0xFF);
                                            aux = 15000; //2.0ml 1K0
                                            calib[25] = (byte)(aux & 0xFF);
                                            calib[26] = (byte)((aux >> 8) & 0xFF);
                                            aux = 6000; //5.0ml 1K0
                                            calib[27] = (byte)(aux & 0xFF);
                                            calib[28] = (byte)((aux >> 8) & 0xFF);
                                            data = ConvertToReportSend(ConvertDataToFrame(calib, WRITE_EEPROM));
                                            stream.Write(data, 0, data.Length);
                                            buffer = new byte[device.GetMaxInputReportLength()];
                                            bytesRead = stream.Read(buffer, 0, buffer.Length);
                                            dataRx = ConvertFrameToData(buffer, WRITE_EEPROM);
                                            if (dataRx == null)
                                            {
                                                error = true;
                                            }

                                            //Inicializar estudios solo si aun no existe el marcador 0xAA.
                                            if (error == false)
                                            {
                                                error = !EraseStudyMemory();
                                            }
                                        }

                                        //Bloque Config

                                        //Eeprom byte 0xAA
                                        if (error == false)
                                        {
                                            byte[] verif = new byte[4];
                                            address = BitConverter.GetBytes(ADDR_VERIF);
                                            verif[0] = address[0]; 
                                            verif[1] = address[1]; 
                                            verif[2] = address[2];
                                            verif[3] = VERIFICATION;
                                            data = ConvertToReportSend(ConvertDataToFrame(verif, WRITE_EEPROM));
                                            stream.Write(data, 0, data.Length);
                                            buffer = new byte[device.GetMaxInputReportLength()];
                                            bytesRead = stream.Read(buffer, 0, buffer.Length);
                                            dataRx = ConvertFrameToData(buffer, WRITE_EEPROM);
                                            if (dataRx == null)
                                            {
                                                error = true;
                                            }
                                        }

                                        //Jump to app solo si toda la actualizacion fue correcta.
                                        if (error == false)
                                        {
                                            data = ConvertToReportSend(ConvertDataToFrame(new byte[] { }, JUMP_TO_APP));
                                            stream.Write(data, 0, data.Length);
                                        }

                                        if (error == true)
                                        {
                                            fResp = new FormResponse(0, TXT_ERROR_UPDATE, null, false);
                                            OnUpdateFormDelegate(fResp);
                                        }
                                        else
                                        {
                                            fResp = new FormResponse(100, TXT_END_OK, null, true);
                                            OnUpdateFormDelegate(fResp);
                                        }
                                    }
                                    else
                                    {
                                        fResp = new FormResponse(0, TXT_ERROR_UPDATE, null, false);
                                        OnUpdateFormDelegate(fResp);
                                    }
                                }
                                else
                                {
                                    fResp = new FormResponse(0, TXT_ERROR_UPDATE, null, false);
                                    OnUpdateFormDelegate(fResp);
                                }
                            }
                            else
                            {
                                fResp = new FormResponse(0, TXT_ERROR_UPDATE, null, false);
                                OnUpdateFormDelegate(fResp);
                            }                                
                        }
                        else
                        {
                            fResp = new FormResponse(0, TXT_ERROR_UPDATE, null, false);
                            OnUpdateFormDelegate(fResp);
                        }
                    }
                    else
                    {
                        fResp = new FormResponse(0, TXT_ERROR_HID, null, false);
                        OnUpdateFormDelegate(fResp);
                    }
                }
                catch (Exception ex)
                {
                    fResp = new FormResponse(0, TXT_ERROR_HID, null, false);
                    OnUpdateFormDelegate(fResp);
                }                
            }
            else
            {
                fResp = new FormResponse(0, TXT_ERROR_HEX, null, false);
                OnUpdateFormDelegate(fResp);
            }
        }

        private static bool EraseStudyMemory()
        {
            //Los 32 bytes 0xFF no requieren escape DLE y caben en un reporte HID.
            //El inicio y el paso estan alineados para no cruzar paginas de 256 bytes.
            byte[] writeBuffer = new byte[3 + EEPROM_ERASE_BLOCK_SIZE];
            Array.Fill(writeBuffer, (byte)0xFF, 3, EEPROM_ERASE_BLOCK_SIZE);
            byte[] readRequest = new byte[4];
            readRequest[3] = EEPROM_ERASE_BLOCK_SIZE;
            byte[] responseBuffer = new byte[device.GetMaxInputReportLength()];

            for (uint address = ADDR_STUDIES; address < EEPROM_SIZE; address += EEPROM_ERASE_BLOCK_SIZE)
            {
                writeBuffer[0] = readRequest[0] = (byte)address;
                writeBuffer[1] = readRequest[1] = (byte)(address >> 8);
                writeBuffer[2] = readRequest[2] = (byte)(address >> 16);

                byte[] report = ConvertToReportSend(ConvertDataToFrame(writeBuffer, WRITE_EEPROM));
                stream.Write(report, 0, report.Length);
                Array.Clear(responseBuffer);
                int bytesRead = stream.Read(responseBuffer, 0, responseBuffer.Length);
                if (bytesRead < 6 || ConvertFrameToData(responseBuffer, WRITE_EEPROM) == null)
                    return false;

                //Confirmar el contenido antes de permitir que se guarde el marcador 0xAA.
                report = ConvertToReportSend(ConvertDataToFrame(readRequest, READ_EEPROM));
                stream.Write(report, 0, report.Length);
                Array.Clear(responseBuffer);
                bytesRead = stream.Read(responseBuffer, 0, responseBuffer.Length);
                if (bytesRead < 6)
                    return false;

                byte[] readBack = ConvertFrameToData(responseBuffer, READ_EEPROM);
                if (readBack == null || readBack.Length != EEPROM_ERASE_BLOCK_SIZE)
                    return false;

                for (int i = 0; i < readBack.Length; i++)
                {
                    if (readBack[i] != 0xFF)
                        return false;
                }
            }

            return true;
        }

        private static byte[] ConvertFrameToData(byte[] frame, byte command)
        {
            byte reportId = frame[0];
            byte soh = frame[1];
            if (soh != SOH)
                return null;
            byte[] bufferAux = new byte[0];
            uint j = 0;
            for (int i = 2; i < frame.Length; i++)
            {                
                if (frame[i] == DLE)
                {
                    Array.Resize(ref bufferAux, bufferAux.Length + 1);
                    bufferAux[j++] = frame[i + 1];
                    i++;
                }
                else if ((frame[i] != DLE) && (frame[i] == EOT))
                {
                    break;
                }
                else
                {
                    Array.Resize(ref bufferAux, bufferAux.Length + 1);
                    bufferAux[j++] = frame[i];
                }
            }
            //En este punto "bufferAux" tiene el comando, libre de SOH / EOT / DLE
            byte[] data = new byte[bufferAux.Length - 3];   //3: CMD - CRCH - CRCL
            //Command verification
            if (command != bufferAux[0])
                return null;
            //CRC verification
            uint crcCalc = BootloaderCalculateCrc(bufferAux, bufferAux.Length - 2);
            uint crcRx = (uint)bufferAux[bufferAux.Length-1]<<8 | (uint)bufferAux[bufferAux.Length - 2];
            if (crcCalc != crcRx)
                return null;
            //data array
            for(int i = 0; i<data.Length; i++)
            {
                data[i] = bufferAux[i+1];
            }
            return data;
        }


        private static byte[] ConvertDataToFrame(byte[] data, byte command)
        {
            //Armo buffer con todos los datos menos el SOH y el EOT (data.length + 1 command + 2 crc)
            byte[] bufferAux = new byte[data.Length + 1 + 2];
            bufferAux[0] = command;
            for(int i=0; i<data.Length; i++)
            {
                bufferAux[i + 1] = data[i];
            }
            uint crc = BootloaderCalculateCrc(bufferAux, data.Length+1);    //data + command
            bufferAux[data.Length + 1] = (byte)(crc & 0x00FF); //CRCL
            bufferAux[data.Length + 2] = (byte)(crc >> 8 & 0x00FF); //CRCH

            //Armo frame
            byte[] frame = new byte[bufferAux.Length + 2];  //Guardo lugar para SOH y EOT
            frame[0] = SOH;
            int j = 1;
            int resize = 0;
            //Analizo bufferAux para ver si hay caracteres "a escapar"
            for (int i = 0; i < bufferAux.Length; i++)
            {
                if (bufferAux[i] == SOH || bufferAux[i] == EOT || bufferAux[i] == DLE)
                {
                    resize++;
                    Array.Resize(ref frame, bufferAux.Length + 2 + resize);
                    frame[j++] = DLE;
                    frame[j++] = bufferAux[i];
                }
                else
                {
                    frame[j++] = bufferAux[i];
                }
            }
            frame[j++] = EOT;

            return frame;
        }

        private static byte[] ConvertToReportSend(byte[] data)
        {
            byte[] frame = new byte[device.GetMaxOutputReportLength()];
            for(int i =0; i < frame.Length; i++)
            {
                frame[i] = 0x00;
            }
            frame[0] = 0x00; //Report ID, valor arbitrario
            for (int i = 0; i < data.Length; i++)
            {
                frame[i + 1] = data[i];
            }
            return frame;
        }

        private static uint BootloaderCalculateCrc(byte[] data, int len)
        {
            ushort crc = 0;
            for (int index = 0; index < len; index++)
            {
                uint i = ((uint)(crc >> 12) ^ (uint)(data[index] >> 4)) & 0x0F;
                crc = (ushort)(crc_table[i] ^ (crc << 4));

                i = ((uint)(crc >> 12) ^ (uint)(data[index] >> 0)) & 0x0F;
                crc = (ushort)(crc_table[i] ^ (crc << 4));
            }
            return (uint)(crc & 0xFFFF);           
        }

        private static HidDevice EnumerateDevices(int vendorId, int productId)
        {
            //Encuentra los dispositivos HID
            DeviceList deviceList = DeviceList.Local;
            var hidDevices = deviceList.GetHidDevices().ToArray();
            if (hidDevices.Length == 0)
            {
                return null;
            }
            else
            {
                foreach (var hidd in hidDevices)
                {
                    if (!string.IsNullOrWhiteSpace(hidd.DevicePath) &&
                           hidd.DevicePath.Contains($"vid_{vendorId:x4}") &&
                           hidd.DevicePath.Contains($"pid_{productId:x4}"))
                    {
                        return hidd;
                    }
                }

            }
            return null;
        }




    }
}


//uint i;
//ushort crc = 0;
//int j = 0;

//while (len != 0U)
//{
//    i = ((uint)crc >> 12);
//    i = ((uint)data[j] >> 4);
//    i = (((uint)crc >> 12) ^ 2);
//    crc = crc_table[i & 0x0F]^(ushort)2;

//    i = (((uint)crc >> 12) ^ ((uint)data[j] >> 4));
//    crc = crc_table[i & 0x0F] ^ (crc << 4);
//    i = (((uint)crc >> 12) ^ (*data >> 0));
//    crc = crc_table[i & 0x0FU] ^ (crc << 4);
//    data++;
//    len--;
//}

//return ((uint32_t)crc & 0xFFFFU);




//static uint bootloaderCalculateCrc(byte[] data, int len)
//{
//    ushort crc = 0;
//    for (int index = 0; index < data.Length; index++)
//    {
//        uint i = ((uint)(crc >> 12) ^ (uint)(data[index] >> 4)) & 0x0F;
//        crc = (ushort)(crc_table[i] ^ (crc << 4));

//        i = ((uint)(crc >> 12) ^ (uint)(data[index] >> 0)) & 0x0F;
//        crc = (ushort)(crc_table[i] ^ (crc << 4));
//    }
//    return (uint)(crc & 0xFFFF);
//}