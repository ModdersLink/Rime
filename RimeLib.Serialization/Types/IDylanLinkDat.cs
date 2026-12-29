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
	/// DylanLinkDat, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// Default of LinkDat.LayerMask: 0 in Morrison.<br/>
	/// Default of LinkDat.MaxSnapDist: 4.0 in Morrison.<br/>
	/// Default of LinkDat.ForwardLinkUsageFlags: 0 in Morrison.<br/>
	/// Default of LinkDat.BackwardLinkUsageFlags: 0 in Morrison.<br/>
	/// </remarks>
	public interface IDylanLinkDat :
		IPathfinderLinkData
	{
		/// <remarks>
		/// IsVault: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool IsVault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
