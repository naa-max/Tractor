using System;

public class Class1
{
    /*
    The string looks like this:
“$MAC,SSSS-SSSS,xxxxx,XXXXX,yyy.y,YYYYYY.Y,AAAAA,BBBBB,CCCCC,DDDDD*HHDA”

SSSS-SSSS	Winch serial number
xxxxx		Pull force traction (kg) 
XXXXX		Pull force back tension storage drum (kg)
yyy.y		Speed in m/m
YYYYYY.Y	Cable length in meter
AAAAA		Status
BBBBB		Alarm word 1
CCCCC	Alarm word 2
DDDDD	Setup changes
HH		Check sum
DA		CR/LF (Ascii 13/10)


In “AAAAA” System status:
Each bit representing a status, like bit 0 is stopped / 1 is running.
Bit 0	Start / Stop on = Started
Bit 1	Paying out
Bit 2	Paying in
Bit 3	Local control
Bit 4	Remote control
Bit 5	HMI control
Bit 6	Normal mode
Bit 7	Tension mode
Bit 8	Auto mode
Bit 9	Emergency mode
Bit 10	
Bit 11	
Bit 12	
Bit 13	
Bit 14	

 
In “BBBBB” status:
Bit 0	Fault drum encoder
Bit 1	Fault level wind encoder
Bit 2	Fault Ethernet module
Bit 3	Over max layer
Bit 4	Emergency stop active
Bit 5	Fault level wind position
Bit 6	Level wind in manual
Bit 7	Level wind on limit switch
Bit 8	Emergency stop remote active
Bit 9	Load alarm
Bit10	Termistor Fault HPU
Bit11	Ground fault on high voltage
Bit12	Wire broken loadcell traction
Bit13	Wire broken loadcell storagedrum
Bit14	Spare


In “CCCCC” status:
Bit 0	Low oil level
Bit 1	Low low oil level
Bit 2	High oil temp HPU
Bit 3	Fault analog input module
Bit 4	Fault analog output module 1
Bit 5	Fault profibus module
Bit 6	Fault analog output module 2
Bit 7	Alarm 1 umbilical temperature
Bit 8	Alarm 2 umbilical temperature
Bit 9	Alarm 3 umbilical temperature
Bit 10	Alarm 4 umbilical temperature
Bit 11	Alarm 5 umbilical temperature
Bit 12	Spare
Bit 13	Spare
Bit 14	Spare


In “CCCCC” status:
If one value is changed, the bit will be high for 30 seconds and then reset again

Bit 0	Wire diameter changed
Bit 1	Level wind offset changed
Bit 2	Start point changed for level wind
Bit 3	End point changed for level wind
Bit 4	Drum encoder preset
Bit 5	Spare
Bit 6	Spare
Bit 7	Spare
Bit 8	Spare
Bit 9	Spare
Bit 10	Spare
Bit 11	Spare
Bit 12	Spare
Bit 13	Spare
Bit 14	Spare
*/
	public Class1()
	{
	}
}
