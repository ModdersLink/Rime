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
	/// PamCombatImpactEffectEntityData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamCombatImpactEffectEntityData :
		IEntityData
	{
		/// <remarks>
		/// SavedDamageGS: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef SavedDamageGS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelfMaterials: 'EffectSourceMaterialEntry[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IEffectSourceMaterialEntry> SelfMaterials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSelfMaterial: 'MaterialDecl' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Packed: 0 } in Pamplona.<br/>
		/// </remarks>
		IMaterialDecl DefaultSelfMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactZoneToBoneMapping: 'BoneNameID[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IBoneNameID> ImpactZoneToBoneMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakedownMaterial: 'MaterialDecl' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Packed: 0 } in Pamplona.<br/>
		/// </remarks>
		IMaterialDecl TakedownMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
