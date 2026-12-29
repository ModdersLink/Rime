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
	/// HitReactionComponentBinding, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, Contact, Incom, Kingston, Walrus, ValueType in Glacier, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IHitReactionComponentBinding
	{
		/// <remarks>
		/// Hit: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef Hit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Damage: 'AntRef' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef Damage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitByAIPlayer: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef HitByAIPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowKillFromAnimation: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef AllowKillFromAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Direction: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef Direction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FiringDistance: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef FiringDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneType: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef BoneType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactType: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef ImpactType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Immortal: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in NFS12, Venice.<br/>
		/// </remarks>
		IAntRef Immortal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomAnimationIndex: 'AntRef' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in Glacier, MOHW, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston, { AssetId: -1 } in Venice.<br/>
		/// </remarks>
		IAntRef RandomAnimationIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitPosition: 'AntRef' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef HitPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitDirection: 'AntRef' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef HitDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitExplosion: 'AntRef' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef HitExplosion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitExplosionDirection: 'AntRef' in Casablanca, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef HitExplosionDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitExplosionBlastImpulse: 'AntRef' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef HitExplosionBlastImpulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitExplosionShockwaveImpulse: 'AntRef' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef HitExplosionShockwaveImpulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosionNearby: 'AntRef' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		IAntRef ExplosionNearby
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosionNearbyAIPlayer: 'AntRef' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		IAntRef ExplosionNearbyAIPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosionDirection: 'AntRef' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		IAntRef ExplosionDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditiveHitReactionsOnly: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef AdditiveHitReactionsOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Duration: 'AntRef' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAntRef Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitReactionWeight: 'AntRef' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntRef HitReactionWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
