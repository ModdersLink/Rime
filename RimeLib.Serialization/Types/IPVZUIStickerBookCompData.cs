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
	/// PVZUIStickerBookCompData, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZUIStickerBookCompData :
		IUIComponentData
	{
		/// <remarks>
		/// GlobalStats: 'PVZUIDisplayStat[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<IPVZUIDisplayStat> GlobalStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZombieTeam: 'PVZUIStickerBookTeam' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// Default: { TeamStats: null, Summons: null, CommanderAbilities: null } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IPVZUIStickerBookTeam ZombieTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlantTeam: 'PVZUIStickerBookTeam' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// Default: { TeamStats: null, Summons: null, CommanderAbilities: null } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IPVZUIStickerBookTeam PlantTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZombieClasses: 'PVZUIStickerBookClass[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<IPVZUIStickerBookClass> ZombieClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlantClasses: 'PVZUIStickerBookClass[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<IPVZUIStickerBookClass> PlantClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotShownAssets: 'PVZUIStickerBookNotShownAssets' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// Default: { UnlockAssetIdentifiers: null, BoostAssetIdentifiers: null } in PVZGW1, { UnlockAssetIdentifiers: null, ConsumableAssetIdentifiers: null } in PVZGW2.<br/>
		/// </remarks>
		IPVZUIStickerBookNotShownAssets NotShownAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalTextures: 'TextureAsset[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<ITextureAsset?> AdditionalTextures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumAccessoriesPerPage: 'Int32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 12 in PVZGW2.<br/>
		/// </remarks>
		int NumAccessoriesPerPage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
