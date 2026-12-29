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
	/// UITextAnimationStagedCharacterReveal, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IUITextAnimationStagedCharacterReveal :
		IUITextAnimation
	{
		/// <remarks>
		/// CharacterRevealSettings: 'CharacterRevealSettings' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// Default: { AnimationDuration: { Points: null, CurveType: 0 }, DistributionMedian: 0.4, DistributionDeviation: 0.4 } in Incom, Walrus.<br/>
		/// </remarks>
		ICharacterRevealSettings CharacterRevealSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
