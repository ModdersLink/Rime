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
	/// SoldierPlayerEntryComponentData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ISoldierPlayerEntryComponentData :
		IPlayerEntryComponentData
	{
		/// <remarks>
		/// AnimatedAim: 'CharacterAnimatedAimData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICharacterAnimatedAimData? AnimatedAim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimTransformChannel: 'PublicTransformChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicTransformChannelRef AimTransformChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
