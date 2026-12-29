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
	/// PredefinedSoldierCustomizationAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IPredefinedSoldierCustomizationAsset :
		ISoldierCustomizationAssetBase
	{
		/// <remarks>
		/// GraniteRaritySlots: 'GraniteRarity[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IGraniteRarity> GraniteRaritySlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierName: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string SoldierName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierNameSid: 'LocalizedStringId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILocalizedStringId? SoldierNameSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierDescriptionSid: 'LocalizedStringId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILocalizedStringId? SoldierDescriptionSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualUnlocks: 'PredefinedSoldierVisualUnlock[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPredefinedSoldierVisualUnlock> VisualUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMeshDefinition: 'MeshDefinition' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMeshDefinition? DefaultMeshDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EquipmentSlots: 'PredefinedEquipmentSlot[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPredefinedEquipmentSlot> EquipmentSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierLongNameSid: 'LocalizedStringId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILocalizedStringId? SoldierLongNameSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierPortraitTexture: 'TextureAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITextureAsset? SoldierPortraitTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
