
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.ComponentModel;
using System.Data;
using System.Drawing;

namespace Plugins

{
    public class UCCNCplugin //Class name must be UCCNCplugin to work! 
    {
       
        bool firstrun = true;  
        public Plugininterface.Entry UC;
        PluginForm myform;

        public bool loopstop = false;
        public bool loopworking = false;
        System.IO.Ports.SerialPort myPort = new System.IO.Ports.SerialPort("COM5", 9600);

        byte slaveAdress = 1;
        byte WriteRegister = 6;
        ushort RegStartStop = 99; 
        ushort RegSpindleSpeed = 100; 
        ushort SpindleCW = 1151;
        ushort SpindleCCW = 3199;
        ushort SpindleOff = 1150;
        byte WriteMultipleRegister = 10;
        ushort StartAdress = 99;
        ushort numOfRegisters = 2;
        ushort numOfBytes = 4;


        public UCCNCplugin()
        {
            
        }

        //Called when the plugin is initialised.
        //The parameter is the Plugin interface object which contains all functions prototypes for calls and callbacks.
        public void Init_event(Plugininterface.Entry UC)
        {
            this.UC = UC;
            myform = new PluginForm(this);
        }

        //Called when the plugin is loaded, the author of the plugin should set the details of the plugin here.
        public Plugininterface.Entry.Pluginproperties Getproperties_event(Plugininterface.Entry.Pluginproperties Properties)
        {
            Properties.author = "CNCdrive Kft.";
            Properties.pluginname = "Plugintest"; 
            Properties.pluginversion = "1.0001";
            return Properties;
        }

        //Called from UCCNC when the user presses the Configuration button in the Plugin configuration menu.
        //Typically the plugin configuration window is shown to the user.
        public void Configure_event()
        {
            ConfigForm cform = new ConfigForm();
            cform.ShowDialog(); 
        }

        //Called from UCCNC when the plugin is loaded and started.
        public void Startup_event()
        {
            if (myform.IsDisposed)
            {
                myform = new PluginForm(this);
            }
            myPort.Open();
            myform.Show();
        }

        //Called when the Pluginshowup(string Pluginfilename); function is executed in the UCCNC.
        public void Showup_event()
        {
            if (myform.IsDisposed)
            {
                myform = new PluginForm(this);
            }
            myform.Show();
            myform.BringToFront();
        }

        //Called when the UCCNC software is closing.
        public void Shutdown_event()
        {
            try
            {
                myform.Close();
            }
            catch (Exception) { }
            myPort.Close();
        }

        //Read Value of S Override an return as ushort
        public ushort ReadS_Override()
        {
            double drehzahl_Feld = (double)UC.Getfielddouble(true, 2451);
            double faktor = 0.6826666666666666666666666666667;
            double produkt = drehzahl_Feld * faktor;
            return (ushort)produkt;
        }
/*
        public void SpindleCommand(ushort STW, ushort HSW)
        {
            //byte[] response = new byte[8];
            Byte[] frame = new Byte[8];
            frame[0] = slaveAdress;
            frame[1] = WriteMultipleRegister;
            frame[2] = (byte)(StartAdress >> 8);
            frame[3] = (byte)StartAdress;
            frame[4] = (byte)(numOfRegisters >> 8);
            frame[5] = (byte)numOfRegisters;
            frame[6] = (byte)numOfBytes;
            frame[7] = (byte)(STW >> 8);
            frame[8] = (byte)STW;
            frame[9] = (byte)(HSW >> 8);
            frame[10] = (byte)HSW;
            Byte[] checkSum = CRC16(frame);
            frame[11] = checkSum[0];
            frame[12] = checkSum[1];
            System.Threading.Thread.Sleep(50);
            myPort.Write(frame, 0, frame.Length);
            //GetResponse(ref response);
            //var convertedString = BitConverter.ToString(response);
           // MessageBox.Show(this.myform, convertedString);

            
        }
*/
        public void SpindleCommand(ushort reg, ushort command)
        {
            //byte[] response = new byte[8];
            Byte[] frame = new Byte[8];
            frame[0] = slaveAdress;
            frame[1] = WriteRegister;
            frame[2] = (byte)(reg >> 8);
            frame[3] = (byte)reg;
            frame[4] = (byte)(command >> 8);
            frame[5] = (byte)command;
            Byte[] checkSum = CRC16(frame);
            frame[6] = checkSum[0];
            frame[7] = checkSum[1];
            System.Threading.Thread.Sleep(50);
            myPort.Write(frame, 0, frame.Length);
            //GetResponse(ref response);
            //var convertedString = BitConverter.ToString(response);
            // MessageBox.Show(this.myform, convertedString);


        }
        /*
                public void SpindleSpeed(ushort reg, ushort command)
                {
                    //byte[] response = new byte[8];
                    Byte[] frame = new Byte[8];
                    frame[0] = slaveAdress;
                    frame[1] = WriteRegister;
                    frame[2] = (byte)(reg >> 8);
                    frame[3] = (byte)reg;
                    frame[4] = (byte)(command >> 8);
                    frame[5] = (byte)command;
                    Byte[] checkSum = CRC16(frame);
                    frame[6] = checkSum[0];
                    frame[7] = checkSum[1];
                    System.Threading.Thread.Sleep(50);
                    myPort.Write(frame, 0, frame.Length);
                    //GetResponse(ref response);
                    //var convertedString = BitConverter.ToString(response);
                    // MessageBox.Show(this.myform, convertedString);


                }
                */

        #region Check Response
        private bool CheckResponse(byte[] response)
        {
            //Perform a basic CRC check:
            byte[] CRC = new byte[2];
            GetCRC(response, ref CRC);
            if (CRC[0] == response[response.Length - 2] && CRC[1] == response[response.Length - 1])
                return true;
            else
                return false;
        }
        #endregion

        private void GetResponse(ref byte[] response)
        {
            //There is a bug in .Net 2.0 DataReceived Event that prevents people from using this
            //event as an interrupt to handle data (it doesn't fire all of the time).  Therefore
            //we have to use the ReadByte command for a fixed length as it's been shown to be reliable.
            for (int i = 0; i < response.Length; i++)
            {
                response[i] = (byte)(myPort.ReadByte());
            }
        }


        //Called in a loop with a 25Hz interval.
        public void Loop_event() 
        {

            //Read Value of Spindle Speed Override
            ushort drehzahl = ReadS_Override();

            bool r = UC.GetLED(50);
            bool s = UC.GetLED(51);

            if (r)
            {
                SpindleCommand(RegStartStop, SpindleCW);

            }
            else if (s)
            {
                SpindleCommand(RegStartStop, SpindleCCW);
            }
            else
            {
                SpindleCommand(RegStartStop, SpindleOff);
            }

            SpindleCommand(RegSpindleSpeed, drehzahl);
            

            if (loopstop)
            {
                return;
            }

            loopworking = true;

            if (myform == null || myform.IsDisposed)
                return;

            if (firstrun)
            {
                firstrun = false;    
            }

            try
            {
                myform.label1.Text = "Drehz Feld: " ;
                myform.label2.Text = "Faktor: " ;
                myform.label3.Text = "bla: " + UC.GetLED(50);
                myform.label4.Text = "drehzal: " + r; 
                myform.label5.Text = "Sfeed: " + UC.Getfield(true, 867);
                myform.label6.Text = "A feed: " + UC.Getfield(true, 868);
            }
            catch (Exception) { }

            loopworking = false;
            //Console.WriteLine("" + Convert.ToInt32('A'));
        }

        //This is a direct function call addressed to this plugin dll
        //The function can be called by macros or by another plugin
        //The passed parameter is an object and the return value is also an object
        public object Informplugin_event(object Message)
        {
            if (!(myform == null || myform.IsDisposed))
            {
                if (Message is string)
                {
                    string receivedstr = Message as string;
                    MessageBox.Show(this.myform, "Informplugin message received by Plugintest! Message was: " + receivedstr);
                }
            }

            string returnstr = "Return string by Plugintest";
            return (object)returnstr;
        }
     

    //This is a function call made to all plugin dll files
    //The function can be called by macros or by another plugin
    //The passed parameter is an object and there is no return value
    public void Informplugins_event(object Message)
        {
            if (!(myform == null || myform.IsDisposed))
            {
                string receivedstr = Message as string;
                MessageBox.Show(this.myform, "Informplugins message received by Plugintest! Message was: " + receivedstr);
            }
        }

        //Called when the user presses a button on the UCCNC GUI or if a Callbutton function is executed.
        //The int buttonnumber parameter is the ID of the caller button.
        // The bool onscreen parameter is true if the button was pressed on the GUI and is false if the Callbutton function was called.
        public void Buttonpress_event(int buttonnumber, bool onscreen)
        {
            if (onscreen)
            {
                if (buttonnumber == 128)
                {
                    
                }
            }
        }

        //Called when the user clicks and enters a Textfield on the screen
        //The labelnumber parameter is the ID of the accessed Textfield
        //The bool Ismainscreen parameter is true is the Textfield is on the main screen and false if it is on the jog screen
        public void Textfieldclick_event(int labelnumber, bool Ismainscreen)
        {
            if (Ismainscreen)
            {
                if (labelnumber == 1000)
                {
                    
                }
            }
        }

        //Called when the user enters text into the Textfield and it gets validated
        //The labelnumber parameter is the ID of the accessed Textfield
        //The bool Ismainscreen parameter is true is the Textfield is on the main screen and false if it is on the jog screen.
        //The text parameter is the text entered and validated by the user
        public void Textfieldtexttyped_event(int labelnumber, bool Ismainscreen, string text)
        {
            if (Ismainscreen)
            {
                if (labelnumber == 1000)
                {
                    
                }
            }
        }

        //Called when the user presses the Cycle start button and before the Cycle starts
        //This event may be used to show messages or do actions on Cycle start 
        //For example to cancel the Cycle if a condition met before the Cycle starts with calling the Button code 130 Cycle stop
        public void Cyclethreadstart_event()
        {
            //MessageBox.Show("Cycle is starting...");
        }

        //CRC Code ist from this Video:
        //https://www.youtube.com/watch?v=-_9w3Z9GWBk
        //Thanks to Industrial Networks
        private static byte[] CRC16(byte[] data)
        {
            byte[] checkSum = new byte[2];
            ushort reg_crc = 0xFFFF;
            for (int i = 0; i < data.Length - 2; i++)
            {
                reg_crc ^= data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((reg_crc & 0x01) == 1)
                    {
                        reg_crc = (ushort)((reg_crc >> 1) ^ 0xA001);
                    }
                    else
                    {
                        reg_crc = (ushort)(reg_crc >> 1);
                    }
                }
            }
            checkSum[1] = (byte)((reg_crc >> 8) & 0xFF);
            checkSum[0] = (byte)(reg_crc & 0xFF);
            return checkSum;
        }

        #region CRC Computation
        private void GetCRC(byte[] message, ref byte[] CRC)
        {
            //Function expects a modbus message of any length as well as a 2 byte CRC array in which to 
            //return the CRC values:

            ushort CRCFull = 0xFFFF;
            byte CRCHigh = 0xFF, CRCLow = 0xFF;
            char CRCLSB;

            for (int i = 0; i < (message.Length) - 2; i++)
            {
                CRCFull = (ushort)(CRCFull ^ message[i]);

                for (int j = 0; j < 8; j++)
                {
                    CRCLSB = (char)(CRCFull & 0x0001);
                    CRCFull = (ushort)((CRCFull >> 1) & 0x7FFF);

                    if (CRCLSB == 1)
                        CRCFull = (ushort)(CRCFull ^ 0xA001);
                }
            }
            CRC[1] = CRCHigh = (byte)((CRCFull >> 8) & 0xFF);
            CRC[0] = CRCLow = (byte)(CRCFull & 0xFF);
        }
        #endregion
    }
}
