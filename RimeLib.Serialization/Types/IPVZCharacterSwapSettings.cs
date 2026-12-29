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
	/// PVZCharacterSwapSettings, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// Default of SystemSettings.Name: "PVZCharacterSwap" in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZCharacterSwapSettings :
		ISystemSettings
	{
		/// <remarks>
		/// TicksToQueueSwap: 'UInt32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 180 in PVZGW2.<br/>
		/// </remarks>
		uint TicksToQueueSwap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
