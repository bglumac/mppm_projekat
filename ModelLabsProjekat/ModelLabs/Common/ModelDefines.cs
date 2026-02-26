using System;
using System.Collections.Generic;
using System.Text;

namespace FTN.Common
{
	
	public enum DMSType : short
	{		
		MASK_TYPE							= unchecked((short)0xFFFF),

		TERMINAL							= 0x0001,
		CONNODE								= 0x0002,
		DCL									= 0x0003,
		ACL									= 0x0004,
		SERIESCOMP							= 0x0005,
		PLSI								= 0X0006
	}

    [Flags]
	public enum ModelCode : long
	{
		IDOBJ								= 0x1000000000000000,
		IDOBJ_GID							= 0x1000000000000104,
		IDOBJ_ALIASNAME						= 0x1000000000000207,
		IDOBJ_MRID							= 0x1000000000000307,
		IDOBJ_NAME							= 0x1000000000000407,	

		//PowerSystemResource
		PSR									= 0x1100000000000000,

		//PerLengthImpedance
		PLI				                    = 0x1200000000000000,		
		PLI_ACLINESEGMENTS					= 0x1200000000000119,

		//Terminal							0x0001
		TERMINAL                            = 0x1300000000010000,
		TERMINAL_CONNODE					= 0x1300000000010109,
		TERMINAL_CONDUCTINGEQUIPMENT		= 0x1300000000010209,

		//ConnectivityNode					0x0002
		CONNODE								= 0x1400000000020000,
		CONNODE_DESCRIPTION					= 0x1400000000020107,
		CONNODE_TERMINALS					= 0x1400000000020219,

		//Equipment
		EQUIPMENT							= 0x1110000000000000,

		//ConductingEquipment
		CONDEQUIPMENT						= 0x1111000000000000,
		CONDEQUIPMENT_TERMINALS				= 0x1111000000000119,

		//Conductor							
		CONDUCTOR							= 0X1111100000000000,
		CONDUCTOR_LENGTH					= 0X1111100000000105,

		//SeriesCompensator					0x0005
		SERIESCOMP							= 0x1111200000050000,
		SERIESCOMP_R	                    = 0x1111200000050105,
		SERIESCOMP_R0                       = 0x1111200000050205,
		SERIESCOMP_X	                    = 0x1111200000050305,	
		SERIESCOMP_X0                       = 0x1111200000050405,	

		//ACLineSegment						0x0004
		ACL									= 0x1111110000040000,
		ACL_B0CH							= 0x1111110000040105,
		ACL_BCH								= 0x1111110000040205,
		ACL_G0CH							= 0x1111110000040305,
		ACL_GCH								= 0x1111110000040405,
		ACL_R                               = 0x1111110000040505,
		ACL_R0                              = 0x1111110000040605,
		ACL_X                               = 0x1111110000040705,
		ACL_X0                              = 0x1111110000040805,
		ACL_PLI								= 0x1111110000040909,
			
		//DCLineSegment						0x0003
		DCL									= 0x1111120000030000,

		//PerLengthSequenceImpedance		0x0006
		PLSI                                = 0x1210000000060000,
		PLSI_B0CH                           = 0x1210000000060105,
		PLSI_BCH                            = 0x1210000000060205,
		PLSI_G0CH                           = 0x1210000000060305,
		PLSI_GCH                            = 0x1210000000060405,
		PLSI_R                              = 0x1210000000060505,
		PLSI_R0                             = 0x1210000000060605,
		PLSI_X                              = 0x1210000000060705,
		PLSI_X0                             = 0x1210000000060805,
    }

    [Flags]
	public enum ModelCodeMask : long
	{
		MASK_TYPE			 = 0x00000000ffff0000,
		MASK_ATTRIBUTE_INDEX = 0x000000000000ff00,
		MASK_ATTRIBUTE_TYPE	 = 0x00000000000000ff,

		MASK_INHERITANCE_ONLY = unchecked((long)0xffffffff00000000),
		MASK_FIRSTNBL		  = unchecked((long)0xf000000000000000),
		MASK_DELFROMNBL8	  = unchecked((long)0xfffffff000000000),		
	}																		
}


