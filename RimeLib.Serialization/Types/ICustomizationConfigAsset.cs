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
	/// CustomizationConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ICustomizationConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// WeaponCustomizationConfig: 'WeaponCustomizationConfig' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { DisallowedFeaturesForNonFactoryPackages: null, AttachmentCategoriesAndAnimationIndices: null, DisallowedVisualSlotsForNonFactoryPackages: null, AllowCustomizationWhenFactoryPackageIsLocked: false } in Glacier.<br/>
		/// </remarks>
		IWeaponCustomizationConfig WeaponCustomizationConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DualPrimaryConfig: 'DualPrimaryConfig' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { PrimaryWeaponTag: { Item: null } } in Glacier.<br/>
		/// </remarks>
		IDualPrimaryConfig DualPrimaryConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0861374c: '_type_0x0861374c' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SecondaryWeaponTag: { Item: null } } in Glacier.<br/>
		/// </remarks>
		I_type_0x0861374c _field_0x0861374c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnderslungSynergies: 'UnderslungSynergy[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IUnderslungSynergy> UnderslungSynergies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FactionsAllowingFactionSelectionOnSpawn: 'FactionId[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<FactionId> FactionsAllowingFactionSelectionOnSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassesAndPatches: 'ClassAndPatchMapping[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IClassAndPatchMapping> ClassesAndPatches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe16f830e: '_type_0x13b9d70a[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x13b9d70a> _field_0xe16f830e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FactionsAndPatches: 'FactionAndPatchMapping[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IFactionAndPatchMapping> FactionsAndPatches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectableFactions: 'FactionId[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<FactionId> SelectableFactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviewLoadoutSlotId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint PreviewLoadoutSlotId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
