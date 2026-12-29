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
	/// FixedSetCharacterSpawnBundleEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IFixedSetCharacterSpawnBundleEntityData :
		IRaceSetCharacterSpawnBundleBaseEntityData
	{
		/// <remarks>
		/// CharacterId: 'CinematicCharacterIdData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		ICinematicCharacterIdData? CharacterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Character: 'RaceCharacterId' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Id: 0 } in Roboto.<br/>
		/// </remarks>
		IRaceCharacterId Character
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveCharacterWhenDestroyed: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool RemoveCharacterWhenDestroyed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
