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
	/// FloatChannelVariation, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IFloatChannelVariation :
		IDataContainer
	{
		/// <summary>
		/// The type of FloatChannelVariation.VariationChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Casablanca, Incom, Kingston, Walrus.<br/>
		/// IMotionMachinePublicFloatChannelData?: 'MotionMachinePublicFloatChannelData' from Glacier.<br/>
		/// </remarks>
		public union VariationChannelUnion(ICharacterStatePublicFloatChannelData?, IMotionMachinePublicFloatChannelData?);

		/// <remarks>
		/// VariationChannel: 'CharacterStatePublicFloatChannelData' in Casablanca, Incom, Kingston, Walrus, 'MotionMachinePublicFloatChannelData' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		VariationChannelUnion VariationChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationValue: 'Float32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float VariationValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
