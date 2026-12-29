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
	/// CharacterStateVec3ChannelValueData, declared in Casablanca, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateVec3ChannelValueData :
		ICharacterStateChannelValueData
	{
		/// <remarks>
		/// Channel: 'CharacterStatePublicVec3ChannelData' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		ICharacterStatePublicVec3ChannelData? Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Vec3' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetValue: 'Vec3' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 ResetValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
