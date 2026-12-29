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
	/// AISpawnData, declared in Casablanca, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAISpawnData :
		IExtraSpawnData,
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of AISpawnData.Blueprint, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoldierBlueprint?: 'SoldierBlueprint' from PVZGW1.<br/>
		/// IPVZCharacterBlueprint?: 'PVZCharacterBlueprint' from PVZGW2, PVZGW3.<br/>
		/// </remarks>
		public union BlueprintUnion(ISoldierBlueprint?, IPVZCharacterBlueprint?);

		/// <summary>
		/// The type of AISpawnData.Template, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterSpawnTemplateData?: 'CharacterSpawnTemplateData' from PVZGW1.<br/>
		/// IPVZCharacterSpawnTemplateData?: 'PVZCharacterSpawnTemplateData' from PVZGW2, PVZGW3.<br/>
		/// </remarks>
		public union TemplateUnion(ICharacterSpawnTemplateData?, IPVZCharacterSpawnTemplateData?);

		/// <remarks>
		/// DespawnDistance: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float DespawnDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blueprint: 'SoldierBlueprint' in PVZGW1, 'PVZCharacterBlueprint' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		BlueprintUnion Blueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Template: 'CharacterSpawnTemplateData' in PVZGW1, 'PVZCharacterSpawnTemplateData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		TemplateUnion Template
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modifiers: 'DynamicDifficultyModifiers' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { GlobalResistance: 1.0, GlobalDamage: 1.0 } in PVZGW1, { GlobalResistance: 1.0, GlobalDamage: 1.0, GlobalHealth: 1.0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IDynamicDifficultyModifiers Modifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team: 'TeamId' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		TeamId Team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideMaxHealth: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float OverrideMaxHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualGroupsOverride: 'VisualCustomizations[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IVisualCustomizations> VisualGroupsOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BehaviorTreeOverride: 'BehaviorTreeData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IBehaviorTreeData? BehaviorTreeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BehaviorTreeParametersOverride: 'BTParameter[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IBTParameter?> BehaviorTreeParametersOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapToGroundDistance: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float SnapToGroundDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnCost: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1 in PVZGW3.<br/>
		/// </remarks>
		uint SpawnCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapToGround: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool SnapToGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
