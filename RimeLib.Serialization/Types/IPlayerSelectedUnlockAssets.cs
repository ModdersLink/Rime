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
	/// PlayerSelectedUnlockAssets, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IPlayerSelectedUnlockAssets
	{
		/// <summary>
		/// The type of PlayerSelectedUnlockAssets.VehicleUnlockAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUnlockAssetBase?&gt;: 'UnlockAssetBase[]' from Casablanca.<br/>
		/// IList&lt;IUnlockAsset?&gt;: 'UnlockAsset[]' from Kingston.<br/>
		/// </remarks>
		public union VehicleUnlockAssetsUnion(IList<IUnlockAssetBase?>, IList<IUnlockAsset?>);

		/// <summary>
		/// The type of PlayerSelectedUnlockAssets.ClassSpecialization, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUnlockAssetBase?: 'UnlockAssetBase' from Casablanca.<br/>
		/// IUnlockAsset?: 'UnlockAsset' from Kingston.<br/>
		/// </remarks>
		public union ClassSpecializationUnion(IUnlockAssetBase?, IUnlockAsset?);

		/// <remarks>
		/// CharacterCustomizationAsset: 'CharacterCustomizationAsset' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ICharacterCustomizationAsset? CharacterCustomizationAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterDefinition: 'UnlockAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUnlockAsset? CharacterDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualUnlockAssets: 'UnlockAsset[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IUnlockAsset?> VisualUnlockAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleDefinition: 'UnlockAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUnlockAsset? VehicleDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleCustomizationAsset: 'VehicleCustomizationAsset' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IVehicleCustomizationAsset? VehicleCustomizationAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleUnlockAssets: 'UnlockAssetBase[]' in Casablanca, 'UnlockAsset[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		VehicleUnlockAssetsUnion VehicleUnlockAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassSpecialization: 'UnlockAssetBase' in Casablanca, 'UnlockAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ClassSpecializationUnion ClassSpecialization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassSpecializationSelected: 'UInt32[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<uint> ClassSpecializationSelected
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gender: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		int Gender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecTreeUnlocks: 'UnlockAssetBase[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IUnlockAssetBase?> SpecTreeUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenerateWeaponLoadout: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool GenerateWeaponLoadout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterUnlockAssets: 'UnlockAsset[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IUnlockAsset?> CharacterUnlockAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
