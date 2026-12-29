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
	/// EmotionDrivenAnimationGeneratorConfiguration, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of AnimationGeneratorConfiguration.ShuffleAnimations: false in Contact.<br/>
	/// </remarks>
	public interface IEmotionDrivenAnimationGeneratorConfiguration :
		IAnimationGeneratorConfiguration
	{
		/// <remarks>
		/// AnimationMap: 'EmotionFrequenceyListPair[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IEmotionFrequenceyListPair?> AnimationMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
