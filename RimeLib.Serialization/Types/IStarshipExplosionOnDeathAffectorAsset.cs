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
	/// StarshipExplosionOnDeathAffectorAsset, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// Default of AffectorAsset.StackingPolicy: 2 in Incom.<br/>
	/// </remarks>
	public interface IStarshipExplosionOnDeathAffectorAsset :
		IAffectorAsset
	{
		/// <remarks>
		/// StarshipWeaponUIAsset: 'StarshipWeaponUIAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipWeaponUIAsset? StarshipWeaponUIAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Explosion: 'ExplosionEntityData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IExplosionEntityData? Explosion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetryName: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string TelemetryName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
