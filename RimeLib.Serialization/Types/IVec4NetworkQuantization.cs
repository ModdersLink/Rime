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
	/// Vec4NetworkQuantization, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IVec4NetworkQuantization
	{
		/// <remarks>
		/// XQuant: 'FloatNetworkQuantization' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 } in Casablanca, { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 } in Kingston.<br/>
		/// </remarks>
		IFloatNetworkQuantization XQuant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YQuant: 'FloatNetworkQuantization' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 } in Casablanca, { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 } in Kingston.<br/>
		/// </remarks>
		IFloatNetworkQuantization YQuant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZQuant: 'FloatNetworkQuantization' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 } in Casablanca, { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 } in Kingston.<br/>
		/// </remarks>
		IFloatNetworkQuantization ZQuant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WQuant: 'FloatNetworkQuantization' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 } in Casablanca, { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 } in Kingston.<br/>
		/// </remarks>
		IFloatNetworkQuantization WQuant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Vec4' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 100.0, Y: 100.0, Z: 100.0, w: 100.0 } in Glacier.<br/>
		/// </remarks>
		IVec4 Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinValue: 'Vec4' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: -8000.0, Y: -8000.0, Z: -8000.0, w: -8000.0 } in Glacier.<br/>
		/// </remarks>
		IVec4 MinValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxValue: 'Vec4' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 8000.0, Y: 8000.0, Z: 8000.0, w: 8000.0 } in Glacier.<br/>
		/// </remarks>
		IVec4 MaxValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BitsNeededForFullChange: '_type_0xc1231d66' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Z: 8, w: 8, X: 8, Y: 8 } in Glacier.<br/>
		/// </remarks>
		I_type_0xc1231d66 BitsNeededForFullChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
