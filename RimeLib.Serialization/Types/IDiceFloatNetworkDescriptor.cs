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
	/// DiceFloatNetworkDescriptor, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceFloatNetworkDescriptor
	{
		/// <remarks>
		/// MemoryOffset: 'UInt32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		uint MemoryOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Quantization: 'FloatNetworkQuantization' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 } in Casablanca, { MinValue: -8000.0, _field_0x041b374e: 0.0, BitsNeededForFullChange: 8, MaxValue: 8000.0, Scale: 100.0, QuantizedWrites: false } in Glacier, { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 } in Kingston.<br/>
		/// </remarks>
		IFloatNetworkQuantization Quantization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
