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
	/// ReactionFilterContext, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IReactionFilterContext
	{
		/// <summary>
		/// The type of ReactionFilterContext.Stim, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0xd13dcf02?: '_type_0xd13dcf02' from Dingo.<br/>
		/// I_type_0x2c68e66a?: '_type_0x2c68e66a' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union StimUnion(I_type_0xd13dcf02?, I_type_0x2c68e66a?);

		/// <remarks>
		/// StimContext: 'StimContext' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Position: { x: 0.0, y: 0.0, z: 0.0 }, Direction: { x: 0.0, y: 0.0, z: 0.0 }, NativeData: null } in Dingo, { Direction: { X: 0.0, Y: 0.0, Z: 0.0 }, Position: { X: 0.0, Y: 0.0, Z: 0.0 }, NativeData: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IStimContext StimContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stim: '_type_0xd13dcf02' in Dingo, '_type_0x2c68e66a' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		StimUnion Stim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
