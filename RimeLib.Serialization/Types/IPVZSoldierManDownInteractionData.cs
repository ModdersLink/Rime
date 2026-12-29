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
	/// PVZSoldierManDownInteractionData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// Default of PVZInteractionData.InteractInputAction: 1573615674 in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZSoldierManDownInteractionData :
		IPVZInteractionData
	{
		/// <remarks>
		/// ReviveTime: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 2.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float ReviveTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
