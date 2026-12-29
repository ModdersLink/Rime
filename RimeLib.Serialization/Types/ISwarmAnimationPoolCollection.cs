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
	/// SwarmAnimationPoolCollection, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISwarmAnimationPoolCollection :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// AnimationPools: 'SwarmAnimationPool[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ISwarmAnimationPool?> AnimationPools
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
