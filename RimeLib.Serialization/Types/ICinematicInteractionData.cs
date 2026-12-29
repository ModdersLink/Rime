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
	/// CinematicInteractionData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ICinematicInteractionData :
		IOwnedDataContainerPolicyAsset
	{
		/// <remarks>
		/// InteractionBehavior: 'CinematicInteractionBehaviorData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICinematicInteractionBehaviorData? InteractionBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationConfiguration: 'CinematicInteractionAnimationConfigurationData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICinematicInteractionAnimationConfigurationData? AnimationConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformBehavior: 'CinematicInteractionTransformBehavior' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		CinematicInteractionTransformBehavior TransformBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
