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
	/// PVZMoverTuneOverride, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZMoverTuneOverride :
		IMoverTuneOverride
	{
		/// <remarks>
		/// PVZLinkUsageFlags: 'PVZLinkUsageFlags' in PVZGW2.<br/>
		/// Flags: Blittable in PVZGW2.<br/>
		/// Default: { HighJump: false, JumpDown: true, Vault: true, ZTeleporter: false, PTeleporter: false, NTeleporter: true } in PVZGW2.<br/>
		/// </remarks>
		IPVZLinkUsageFlags PVZLinkUsageFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
