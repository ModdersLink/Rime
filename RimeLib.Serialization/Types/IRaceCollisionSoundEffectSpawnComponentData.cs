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
	/// RaceCollisionSoundEffectSpawnComponentData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IRaceCollisionSoundEffectSpawnComponentData :
		IDebrisClusterPermittedGameComponentData
	{
		/// <remarks>
		/// CollisionSoundMap: 'RaceCollisionSoundMap' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IRaceCollisionSoundMap? CollisionSoundMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartMaps: 'PartMapPair[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IPartMapPair> PartMaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
