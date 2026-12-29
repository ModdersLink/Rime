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
	/// WeaponChannelModifier, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IWeaponChannelModifier :
		IWeaponModifierDynamicBase
	{
		/// <summary>
		/// The type of WeaponChannelModifier.Channels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMotionMachineChannelValueData?&gt;: 'MotionMachineChannelValueData[]' from Glacier.<br/>
		/// IList&lt;ICharacterStateChannelValueData?&gt;: 'CharacterStateChannelValueData[]' from Kingston.<br/>
		/// </remarks>
		public union ChannelsUnion(IList<IMotionMachineChannelValueData?>, IList<ICharacterStateChannelValueData?>);

		/// <remarks>
		/// Channels: 'MotionMachineChannelValueData[]' in Glacier, 'CharacterStateChannelValueData[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ChannelsUnion Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponChannelModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponChannelModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
