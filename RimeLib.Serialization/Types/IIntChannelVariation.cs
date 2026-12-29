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
	/// IntChannelVariation, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IIntChannelVariation :
		IDataContainer
	{
		/// <summary>
		/// The type of IntChannelVariation.VariationChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Casablanca, Incom, Kingston, Walrus.<br/>
		/// IMotionMachinePublicIntChannelData?: 'MotionMachinePublicIntChannelData' from Glacier.<br/>
		/// </remarks>
		public union VariationChannelUnion(ICharacterStatePublicIntChannelData?, IMotionMachinePublicIntChannelData?);

		/// <remarks>
		/// VariationChannel: 'CharacterStatePublicIntChannelData' in Casablanca, Incom, Kingston, Walrus, 'MotionMachinePublicIntChannelData' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		VariationChannelUnion VariationChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationValue: 'Int32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int VariationValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
