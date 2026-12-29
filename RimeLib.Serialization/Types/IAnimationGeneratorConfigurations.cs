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
	/// AnimationGeneratorConfigurations, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IAnimationGeneratorConfigurations :
		IDataContainer
	{
		/// <remarks>
		/// MinTimeToGenerateFor: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 1.0 in Contact, DAI.<br/>
		/// </remarks>
		float MinTimeToGenerateFor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigMap: 'AnimationGeneratorConfiguration[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IAnimationGeneratorConfiguration?> ConfigMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultAnimationSet: 'PerEmotionGeneratorConfiguration' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IPerEmotionGeneratorConfiguration? DefaultAnimationSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TwitchConfiguration: 'AnimationGeneratorConfiguration' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAnimationGeneratorConfiguration? TwitchConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GestureConfiguration: 'AnimationGeneratorConfiguration' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAnimationGeneratorConfiguration? GestureConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
