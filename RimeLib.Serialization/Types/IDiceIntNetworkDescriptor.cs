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
	/// DiceIntNetworkDescriptor, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceIntNetworkDescriptor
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
		/// Quantization: 'IntNetworkQuantization' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { LowerLimit: 0, UpperLimit: 255, BitsNeededForFullChange: 8 } in Casablanca, { BitsNeededForFullChange: 8, MinValue: 0, MaxValue: 255 } in Glacier, { BitsNeededForFullChange: 8, LowerLimit: 0, UpperLimit: 255 } in Kingston.<br/>
		/// </remarks>
		IIntNetworkQuantization Quantization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
