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
	/// ElevationSettings, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IElevationSettings
	{
		/// <remarks>
		/// ElevationContoursSettings: 'ElevationContoursSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0xd6ce5119: { OpaqueColor: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, ElevationContoursColor: { OpaqueColor: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, Alpha: 1.0 }, ElevationMin: 0.0, ElevationStep: 1.5, _field_0xa110c29a: 5.0, ElevationMax: 100.0, _field_0xfbceffe6: 0.25 } in Glacier.<br/>
		/// </remarks>
		IElevationContoursSettings ElevationContoursSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MountainsSettings: 'MountainsSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MountainsThresholdAnchor: 2, MountainsThreshold: 200.0, MountainBeltThickness: 50.0 } in Glacier.<br/>
		/// </remarks>
		IMountainsSettings MountainsSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
