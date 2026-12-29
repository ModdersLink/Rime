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
	/// AbilityDynamicFloatModifier, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IAbilityDynamicFloatModifier
	{
		/// <summary>
		/// The type of AbilityDynamicFloatModifier.Channels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICharacterStatePublicFloatChannelData?&gt;: 'CharacterStatePublicFloatChannelData[]' from Casablanca, Kingston, Walrus.<br/>
		/// IList&lt;IMotionMachinePublicFloatChannelData?&gt;: 'MotionMachinePublicFloatChannelData[]' from Glacier.<br/>
		/// </remarks>
		public union ChannelsUnion(IList<ICharacterStatePublicFloatChannelData?>, IList<IMotionMachinePublicFloatChannelData?>);

		/// <remarks>
		/// Channels: 'CharacterStatePublicFloatChannelData[]' in Casablanca, Kingston, Walrus, 'MotionMachinePublicFloatChannelData[]' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		ChannelsUnion Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptorId: 'UInt32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		uint DescriptorId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
