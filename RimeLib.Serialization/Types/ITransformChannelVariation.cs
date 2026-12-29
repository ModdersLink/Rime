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
	/// TransformChannelVariation, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ITransformChannelVariation :
		IDataContainer
	{
		/// <summary>
		/// The type of TransformChannelVariation.VariationChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterStatePublicTransformChannelData?: 'CharacterStatePublicTransformChannelData' from Casablanca, Incom, Kingston, Walrus.<br/>
		/// IMotionMachinePublicTransformChannelData?: 'MotionMachinePublicTransformChannelData' from Glacier.<br/>
		/// </remarks>
		public union VariationChannelUnion(ICharacterStatePublicTransformChannelData?, IMotionMachinePublicTransformChannelData?);

		/// <remarks>
		/// VariationChannel: 'CharacterStatePublicTransformChannelData' in Casablanca, Incom, Kingston, Walrus, 'MotionMachinePublicTransformChannelData' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		VariationChannelUnion VariationChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationValue: 'LinearTransform' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Incom, Walrus, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform VariationValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
