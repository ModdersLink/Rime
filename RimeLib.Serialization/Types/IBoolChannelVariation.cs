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
	/// BoolChannelVariation, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IBoolChannelVariation :
		IDataContainer
	{
		/// <summary>
		/// The type of BoolChannelVariation.VariationChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Casablanca, Incom, Kingston, Walrus.<br/>
		/// IMotionMachinePublicBoolChannelData?: 'MotionMachinePublicBoolChannelData' from Glacier.<br/>
		/// </remarks>
		public union VariationChannelUnion(ICharacterStatePublicBoolChannelData?, IMotionMachinePublicBoolChannelData?);

		/// <remarks>
		/// VariationChannel: 'CharacterStatePublicBoolChannelData' in Casablanca, Incom, Kingston, Walrus, 'MotionMachinePublicBoolChannelData' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		VariationChannelUnion VariationChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationValue: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool VariationValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
