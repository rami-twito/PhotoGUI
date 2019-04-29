using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Management;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using PhotoGUI.Configuration;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using System.ComponentModel;
using System.Runtime.ConstrainedExecution;

namespace SecUtil
{
    public  class SecurityUtil
    {
        private static string k;
        private static string key;
        public static bool ESX()
        {
            string fileName = string.Format("{0}\\photogui.dll", Environment.CurrentDirectory);
            if (File.Exists(fileName) == false) return false;
            if(String.IsNullOrEmpty(k))
                k = getGGHH();
            if(String.IsNullOrEmpty(key))
                key = DecryptFromFile();
           return CheckKey(key, k);

           // BinaryFormatter bformatter = new BinaryFormatter();
           // Stream str = File.Open(string.Format("{0}\\{1}", Environment.CurrentDirectory, ConfigurationManager.PhotoGui), System.IO.FileMode.OpenOrCreate);
           // object res = bformatter.Deserialize(str);
           // str.Close();

           // var provider = new System.Security.Cryptography.RSACryptoServiceProvider();

           // try
           // {
           //     //Create a UnicodeEncoder to convert between byte array and string.
           //     ASCIIEncoding ByteConverter = new ASCIIEncoding();

           //     string dataString = "Data to Encrypt";

           //     //Create byte arrays to hold original, encrypted, and decrypted data.
           //     byte[] dataToEncrypt = ByteConverter.GetBytes(dataString);
           //     byte[] encryptedData;
           //     byte[] decryptedData;

           //     //Create a new instance of the RSACryptoServiceProvider class 
           //     // and automatically create a new key-pair.
           //     RSACryptoServiceProvider RSAalg = new RSACryptoServiceProvider();

           //     //Display the origianl data to the console.
           //     Console.WriteLine("Original Data: {0}", dataString);

           //     //Encrypt the byte array and specify no OAEP padding.  
           //     //OAEP padding is only available on Microsoft Windows XP or
           //     //later.  
           //     encryptedData = RSAalg.Encrypt(dataToEncrypt, false);

           //     //Display the encrypted data to the console. 
           //     Console.WriteLine("Encrypted Data: {0}", ByteConverter.GetString(encryptedData));

           //     //Pass the data to ENCRYPT and boolean flag specifying 
           //     //no OAEP padding.
           //     decryptedData = RSAalg.Decrypt(encryptedData, false);

           //     //Display the decrypted plaintext to the console. 
           //     Console.WriteLine("Decrypted plaintext: {0}", ByteConverter.GetString(decryptedData));
           // }
           // catch (CryptographicException e)
           // {
           //     //Catch this exception in case the encryption did
           //     //not succeed.
           //     Console.WriteLine(e.Message);

           // }


           
           // //provider.ImportParameters(SerialNumber);

           //// var decryptedBytes = provider.Decrypt(res as byte[], false);
           // //var decryptedBytes = provider.Decrypt(
           // //    System.Text.Encoding.UTF8.GetBytes(res.ToString()), true);



           // return true;


        }

        private static string DecryptFromFile( )
        {
            
            string fileName = string.Format("{0}\\photogui.dll", Environment.CurrentDirectory);
            if (File.Exists(fileName) == false) return String.Empty;
            FileStream outStream = File.OpenRead(fileName);
            string password = "Photo!@#$$%Gui";
            byte[] rawData = new byte[outStream.Length];// =// Encoding.Unicode.GetBytes(data);
            outStream.Read(rawData, 0, (int)outStream.Length);
            if (rawData.Length < 8)
                throw new ArgumentException("Invalid input data");

            // setup the decryption algorithm
            byte[] salt = new byte[8];
            for (int i = 0; i < salt.Length; i++)
                salt[i] = rawData[i];

            Rfc2898DeriveBytes keyGenerator = new Rfc2898DeriveBytes(password, salt);
            Rijndael aes = Rijndael.Create();
            aes.Padding = PaddingMode.None;
            aes.IV = keyGenerator.GetBytes(aes.BlockSize / 8);
            aes.Key = keyGenerator.GetBytes(aes.KeySize / 8);

            // decrypt the data
            using (MemoryStream memoryStream = new MemoryStream())
            using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Write))
            {
                cryptoStream.Write(rawData, 8, rawData.Length - 8);
                cryptoStream.Close();

                byte[] decrypted = memoryStream.ToArray();
                return Encoding.Unicode.GetString(decrypted);
            }

        }

        private static bool CheckKey(string key, string userName)
        {
            return true;
            string length = key.Substring(0, 4);
            string sD = key.Substring(4, 3);
            StringBuilder res = new StringBuilder();
            int i = 7;
            int l = 1;
            string a = "";
            if (int.Parse(sD) % 2 == 1)
            {


                do
                {
                    string tmp = new string(key.Skip(i).Take(1).ToArray());
                    l = int.Parse(tmp);
                    i++;
                    a = new string(key.Skip(i).Take(l).ToArray());
                    res.Append((char)(int.Parse(a)));
                    i += l;
                } while (i < int.Parse(length));
                userName = new string(userName.Reverse().ToArray());
                return (userName == res.ToString());
            }

            if (int.Parse(sD) % 2 == 0)
            {

                int seed = int.Parse(sD.Substring(0, 1));
                do
                {
                    string tmp = new string(key.Skip(i).Take(1).ToArray());
                    l = (int.Parse(tmp) - seed);
                    i++;
                    a = new string(key.Skip(i).Take(l).ToArray());
                    res.Append((char)(int.Parse(a)));
                    i += l;
                } while (i < int.Parse(length));
            }
            return (userName == res.ToString()); ;
        }

        //private byte[] Encrypt(string value)
        //{
        //    //Create a UnicodeEncoder to convert between byte array and string.
        //    ASCIIEncoding ByteConverter = new ASCIIEncoding();

        //    //Create byte arrays to hold original, encrypted, and decrypted data.
        //    byte[] dataToEncrypt = ByteConverter.GetBytes(value);
        //    byte[] encryptedData;
            
        //    //Create a new instance of the RSACryptoServiceProvider class 
        //    // and automatically create a new key-pair.
        //    RSACryptoServiceProvider RSAalg = new RSACryptoServiceProvider();

        //    //Display the origianl data to the console.
        //    Console.WriteLine("Original Data: {0}", value);

        //    //Encrypt the byte array and specify no OAEP padding.  
        //    //OAEP padding is only available on Microsoft Windows XP or
        //    //later.  
        //    encryptedData = RSAalg.Encrypt(dataToEncrypt, false);
        //    return encryptedData;
        //}

        //private string Decrypt(byte[] value)
        //{
        //    ASCIIEncoding ByteConverter = new ASCIIEncoding();
        //    RSACryptoServiceProvider RSAalg = new RSACryptoServiceProvider();
        //    byte[] decryptedData = RSAalg.Decrypt(value, false);

        //    //Display the decrypted plaintext to the console. 
        //   return  ByteConverter.GetString(decryptedData);

        //}
       
        
        //[DllImport(gg, SetLastError = true,EntryPoint=mn)]
        //static extern bool ESH(IntPtr fProfile);

        [StructLayout(LayoutKind.Sequential)]
        class HWProfile
        {
            public Int32 dwDockInfo;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 39)]
            public string szHwProfileGuid;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string szHwProfileName;
        }

        static class NativeMethods
        {
            [DllImport("kernel32.dll")]
            public static extern IntPtr LoadLibrary(string dllToLoad);

            [DllImport("kernel32.dll")]
            public static extern IntPtr GetProcAddress(IntPtr hModule, string procedureName);


            [DllImport("kernel32.dll")]
            public static extern bool FreeLibrary(IntPtr hModule);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate bool ESH(IntPtr fProfile);

        private static string getGGHH()
        {
            
            
            string lText = "NONECOMpuretsNUmBer";
            try
            {
                IntPtr lHWInfoPtr = Marshal.AllocHGlobal(123);
                HWProfile lProfile = new HWProfile();
                Marshal.StructureToPtr(lProfile, lHWInfoPtr, true);
                IntPtr pDll = NativeMethods.LoadLibrary("advapi32.dll");
                IntPtr pAddressOfFunctionToCall = NativeMethods.GetProcAddress(pDll, "GetCurrentHwProfileA");
               ESH esh = (ESH)Marshal.GetDelegateForFunctionPointer(pAddressOfFunctionToCall,typeof(ESH));
               
               if (esh(lHWInfoPtr))
                {
                    Marshal.PtrToStructure(lHWInfoPtr, lProfile);
                    lText = lProfile.szHwProfileGuid.ToString();
                }
                 NativeMethods.FreeLibrary(pDll);
                 SafeHandleZeroIsInvalid fdf = new SafeHandleZeroIsInvalid(lHWInfoPtr,true);
                 if (!fdf.IsInvalid && !fdf.IsClosed)
                 {
                     fdf.SetHandleAsInvalid();
                     fdf.Dispose();
                     
                 }
               
            }
            catch (Exception ex)
            {
                //Win32Exception wex = new Win32Exception(Marshal.GetLastWin32Error());
            }
            return lText;
        }

        private static string get_s_Value()
        {
            string SerialNumber = null;

            ManagementScope scope = new ManagementScope("\\\\" + Environment.MachineName + "\\root\\cimv2");
            scope.Connect();

            ManagementObject wmiClass = new ManagementObject(scope, new ManagementPath("Win32_BaseBoard.Tag=\"Base Board\""), new ObjectGetOptions());
            PropertyData pd = null;
            foreach (PropertyData propData in wmiClass.Properties)
            {
                if (propData.Name == "ConfigOptions")
                {
                    pd = propData;
                    break;
                }


            }
            if (pd.Value is string[])
            {
                (pd.Value as string[]).ToList().ForEach(v => SerialNumber += v);
            }
            else
                SerialNumber = pd.Value.ToString();
            return SerialNumber;

        }
    }
    public sealed class SafeHandleZeroIsInvalid : SafeHandle
    {
        [DllImport("Kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseHandle(IntPtr hObject);

        // If ownsHandle equals true handle will
        // be automatically released during the
        // finalization process, otherwise, you
        // will have the responsibility to
        // release it outside the class.
        // Automatic releasing means calling
        // the ReleaseHandle() method.
        public SafeHandleZeroIsInvalid
            (IntPtr preexistingHandle, bool ownsHandle)
            : base(IntPtr.Zero, ownsHandle)
        {
            this.SetHandle(preexistingHandle);
        }

        public override bool IsInvalid
        {
            get
            {
                // this.handle.ToInt32() == 0
                // this.handle == new IntPtr(0)
                return this.handle == IntPtr.Zero;
            }
        }

        protected override bool ReleaseHandle()
        {
            return CloseHandle(this.handle);
        }
    }


   
}
