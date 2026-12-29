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
	/// GetTimeInGameplayState, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IGetTimeInGameplayState :
		IFootballFloatProvider
	{
		/// <remarks>
		/// GameplayState: 'FootballGameplayStateEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 3 in Madden25, Madden26.<br/>
		/// </remarks>
		FootballGameplayStateEnum GameplayState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
