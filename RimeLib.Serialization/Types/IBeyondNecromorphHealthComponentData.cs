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
	/// BeyondNecromorphHealthComponentData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondNecromorphHealthComponentData :
		IBeyondSimpleHealthComponentData
	{
		/// <remarks>
		/// ImpactTimeline: 'BWStatusEffect' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBWStatusEffect? ImpactTimeline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeelingLayerHealth: 'FloatProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatProvider? PeelingLayerHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DismemberedParts: 'BodyPartTagList' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBodyPartTagList DismemberedParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanBePinned: 'BoolProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBoolProvider? CanBePinned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoreLayerHealth: 'FloatProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatProvider? CoreLayerHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DismembermentDamage: 'DismembermentDamage' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IDismembermentDamage? DismembermentDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenerationDuration: 'FloatProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatProvider? RegenerationDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAlive: 'BoolProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBoolProvider? IsAlive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDamageToCharacterHealthPool: 'BoolProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBoolProvider? EnableDamageToCharacterHealthPool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoDismembermentDamageTypes: 'DamageTypeRefEntry[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IDamageTypeRefEntry> NoDismembermentDamageTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntBindings: 'NecromorphHealthBinding' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { RegenerationVisualReEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Regeneration: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RegenerationDuration: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond.<br/>
		/// </remarks>
		INecromorphHealthBinding AntBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeelingAreaSizeDividerToDetectOverlappingVolumes: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 4 in Beyond.<br/>
		/// </remarks>
		uint PeelingAreaSizeDividerToDetectOverlappingVolumes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNumberOfPeelingVolumes: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 3 in Beyond.<br/>
		/// </remarks>
		int MaxNumberOfPeelingVolumes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeepDismemberedPartsVisible: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool KeepDismemberedPartsVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyForcedSpawnedPeelingVolumes: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool OnlyForcedSpawnedPeelingVolumes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckNewPeelingVolumeOverlapWithExistingOnes: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool CheckNewPeelingVolumeOverlapWithExistingOnes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
