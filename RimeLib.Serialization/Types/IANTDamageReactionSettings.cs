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
	/// ANTDamageReactionSettings, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IANTDamageReactionSettings :
		IGameDataContainer
	{
		/// <remarks>
		/// ANTBinding: 'DamageReactionANTBinding' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { IsDeathStrength: { AssetRef: null }, AdditiveActive: { AssetRef: null }, Strength: { AssetRef: null }, BallisticDestinationIsIndeterminate: { AssetRef: null }, ElementActive: { AssetRef: null }, SwipeDirection: { AssetRef: null }, Direction: { AssetRef: null }, Finished: { AssetRef: null }, BallisticDestination: { AssetRef: null }, Uninterruptible: { AssetRef: null }, Hit: { AssetRef: null }, IsBallistic: { AssetRef: null }, Zone: { AssetRef: null }, BallisticDuration: { AssetRef: null }, Cancel: { AssetRef: null }, FacingAngle: { AssetRef: null }, WeakPointHitType: { AssetRef: null }, ReactionElement: { AssetRef: null }, FullBody: { AssetRef: null } } in Morrison.<br/>
		/// </remarks>
		IDamageReactionANTBinding ANTBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
