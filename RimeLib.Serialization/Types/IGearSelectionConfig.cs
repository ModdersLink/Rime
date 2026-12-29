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
	/// GearSelectionConfig, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Kingston.<br/>
	/// </remarks>
	public interface IGearSelectionConfig
	{
		/// <remarks>
		/// GearRanges: 'GearRange[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IGearRange> GearRanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OppositeDirGearChangeMaxSpeed: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Kingston.<br/>
		/// </remarks>
		float OppositeDirGearChangeMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
