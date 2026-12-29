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
	/// GameModeTransition, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IGameModeTransition
	{
		/// <remarks>
		/// StartPoint: 'TransitionStartPointName' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { TransitionName: "" } in Morrison.<br/>
		/// </remarks>
		ITransitionStartPointName StartPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameMode: 'MorrisonPinGameMode' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		MorrisonPinGameMode GameMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
