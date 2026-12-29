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
	/// AggregatedDerivedStats, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAggregatedDerivedStats :
		IAsset
	{
		/// <remarks>
		/// RuntimeDerivedStats: 'DerivedStatBase[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDerivedStatBase?> RuntimeDerivedStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
