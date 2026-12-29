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
	/// VibrationAssetData, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25.<br/>
	/// </remarks>
	public interface IVibrationAssetData
	{
		/// <remarks>
		/// Asset: 'RawFileDataAsset' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IRawFileDataAsset? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagnitudeRange: 'Vec2' in FC25.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25.<br/>
		/// Default: { x: 0.0, y: 1.0 } in FC25.<br/>
		/// </remarks>
		IVec2 MagnitudeRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
