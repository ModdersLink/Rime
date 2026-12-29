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
	/// SkaterVfxReplayDynamicState, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ISkaterVfxReplayDynamicState
	{
		/// <summary>
		/// The type of SkaterVfxReplayDynamicState.EffectHandles, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xeb53e410&gt;: '_type_0xeb53e410[]' from Dingo.<br/>
		/// IList&lt;I_type_0x5665d7b3&gt;: '_type_0x5665d7b3[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union EffectHandlesUnion(IList<I_type_0xeb53e410>, IList<I_type_0x5665d7b3>);

		/// <remarks>
		/// EffectHandles: '_type_0xeb53e410[]' in Dingo, '_type_0x5665d7b3[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		EffectHandlesUnion EffectHandles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
