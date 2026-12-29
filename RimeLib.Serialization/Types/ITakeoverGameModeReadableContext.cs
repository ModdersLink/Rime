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
	/// TakeoverGameModeReadableContext, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of GameModeReadableContext.GameModeType: 8 in Excalibur.<br/>
	/// </remarks>
	public interface ITakeoverGameModeReadableContext :
		ICheckpointScoreGameModeReadableContext
	{
		/// <remarks>
		/// NextCheckpointScore: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float NextCheckpointScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
