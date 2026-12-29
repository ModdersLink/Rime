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
	/// PVZPathLink, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IPVZPathLink :
		ICustomPathLinkData
	{
		/// <remarks>
		/// PathLinkType: 'PVZPathLinkType' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 2 in PVZGW1.<br/>
		/// </remarks>
		PVZPathLinkType PathLinkType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
