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
	/// TemporalConsumableGroup, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface ITemporalConsumableGroup :
		IConsumableGroupAsset
	{
		/// <remarks>
		/// TemporalConsumables: 'TemporalConsumableData[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITemporalConsumableData?> TemporalConsumables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
