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
	/// DiceQuatNetworkDescriptor, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceQuatNetworkDescriptor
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
		/// Quantization: 'QuatNetworkQuantization' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { QuatScale: 50.0 } in Casablanca, { Scale: 100.0, _field_0x041b374e: 0.0, QuatSignMatters: false } in Glacier, { QuatScale: 50.0, QuatSignMatters: false } in Kingston.<br/>
		/// </remarks>
		IQuatNetworkQuantization Quantization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
