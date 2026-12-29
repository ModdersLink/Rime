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
	/// AnimationLoadoutMetaDef, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IAnimationLoadoutMetaDef :
		IMarketplaceItemData
	{
		/// <remarks>
		/// EquippedAnimations: 'EquippedAnimationsSubtypeMap[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IEquippedAnimationsSubtypeMap> EquippedAnimations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationSlotCounts: 'AnimationSlotCountMap[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAnimationSlotCountMap> AnimationSlotCounts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackAnimations: 'EquippedAnimationsSubtypeMap[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IEquippedAnimationsSubtypeMap> FallbackAnimations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
