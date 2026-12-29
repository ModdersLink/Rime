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
	/// LatencyVariation, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ILatencyVariation
	{
		/// <summary>
		/// The type of LatencyVariation.ConnectionState, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0x0c38f987: '_type_0x0c38f987' from Dingo.<br/>
		/// _type_0x6e1680e0: '_type_0x6e1680e0' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ConnectionStateUnion(_type_0x0c38f987, _type_0x6e1680e0);

		/// <remarks>
		/// ConnectionState: '_type_0x0c38f987' in Dingo, '_type_0x6e1680e0' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ConnectionStateUnion ConnectionState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
