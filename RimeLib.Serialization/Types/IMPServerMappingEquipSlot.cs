///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// MPServerMappingEquipSlot, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IMPServerMappingEquipSlot :
		IMPServerMappingBase
	{
		/// <remarks>
		/// GameEquipSlotType: 'EquipSlot' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		EquipSlot GameEquipSlotType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
