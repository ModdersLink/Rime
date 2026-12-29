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
	/// ShouldFlee, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IShouldFlee :
		IPVZBTreeBoolProvider
	{
		/// <remarks>
		/// HighestThreat: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 30.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float HighestThreat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
