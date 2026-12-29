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
	/// TransformNetworkQuantization, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ITransformNetworkQuantization
	{
		/// <remarks>
		/// QuatScale: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 50.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float QuatScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslationQuantization: 'Vec3NetworkQuantization' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Glacier, Kingston.<br/>
		/// Default: { XQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 }, YQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 }, ZQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 } } in Casablanca, { MinValue: { X: -8000.0, Y: -8000.0, Z: -8000.0 }, _field_0x041b374e: { X: 0.0, Y: 0.0, Z: 0.0 }, MaxValue: { X: 8000.0, Y: 8000.0, Z: 8000.0 }, Scale: { X: 100.0, Y: 100.0, Z: 100.0 }, BitsNeededForFullChange: { Z: 8, w: 8, X: 8, Y: 8 }, QuantizedWrites: false } in Glacier, { XQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2 }, YQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2 }, ZQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2 } } in Incom, Walrus, { ZQuant: { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 }, XQuant: { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 }, YQuant: { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 } } in Kingston.<br/>
		/// </remarks>
		IVec3NetworkQuantization TranslationQuantization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuatQuantization: 'QuatNetworkQuantization' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Scale: 100.0, _field_0x041b374e: 0.0, QuatSignMatters: false } in Glacier.<br/>
		/// </remarks>
		IQuatNetworkQuantization QuatQuantization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuantizedWrites: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool QuantizedWrites
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuatSignMatters: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool QuatSignMatters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
