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
	/// BWProjectileDetonationBehaviorData_MECMIRV, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBWProjectileDetonationBehaviorData_MECMIRV :
		IBWProjectileDetonationBehaviorData_MIRV
	{
		/// <remarks>
		/// CharacterSpawnDirection: 'MIRVSpawnDirection' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		MIRVSpawnDirection CharacterSpawnDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterProjectiles: 'MIRVProjectileData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IMIRVProjectileData?> CharacterProjectiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDifferentProjectilesWhenImpactingCharacters: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool UseDifferentProjectilesWhenImpactingCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
