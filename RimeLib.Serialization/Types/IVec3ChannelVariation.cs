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
	/// Vec3ChannelVariation, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IVec3ChannelVariation :
		IDataContainer
	{
		/// <summary>
		/// The type of Vec3ChannelVariation.VariationChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterStatePublicVec3ChannelData?: 'CharacterStatePublicVec3ChannelData' from Casablanca, Incom, Kingston, Walrus.<br/>
		/// IMotionMachinePublicVec3ChannelData?: 'MotionMachinePublicVec3ChannelData' from Glacier.<br/>
		/// </remarks>
		public union VariationChannelUnion(ICharacterStatePublicVec3ChannelData?, IMotionMachinePublicVec3ChannelData?);

		/// <remarks>
		/// VariationChannel: 'CharacterStatePublicVec3ChannelData' in Casablanca, Incom, Kingston, Walrus, 'MotionMachinePublicVec3ChannelData' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		VariationChannelUnion VariationChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationValue: 'Vec3' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 VariationValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
