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
	/// PreDestructionData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IPreDestructionData
	{
		/// <summary>
		/// The type of PreDestructionData.Parts, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x8af0f31e&gt;: '_type_0x8af0f31e[]' from Dingo.<br/>
		/// IList&lt;I_type_0xd184b448&gt;: '_type_0xd184b448[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union PartsUnion(IList<I_type_0x8af0f31e>, IList<I_type_0xd184b448>);

		/// <remarks>
		/// EntityUid: 'UInt64' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ulong EntityUid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parts: '_type_0x8af0f31e[]' in Dingo, '_type_0xd184b448[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		PartsUnion Parts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
