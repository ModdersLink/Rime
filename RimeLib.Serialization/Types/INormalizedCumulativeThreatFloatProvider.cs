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
	/// NormalizedCumulativeThreatFloatProvider, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface INormalizedCumulativeThreatFloatProvider :
		IPVZBTreeFloatProvider
	{
		/// <remarks>
		/// MaxValue: 'FloatProvider' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IFloatProvider? MaxValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
