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
	/// VehicleSpeedThreshold, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IVehicleSpeedThreshold
	{
		/// <remarks>
		/// SpeedThreshold: 'TweakableFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0.0 } in Glacier.<br/>
		/// </remarks>
		ITweakableFloat SpeedThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'DiceEntityCategory' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Category: 0 } in Glacier.<br/>
		/// </remarks>
		IDiceEntityCategory Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
