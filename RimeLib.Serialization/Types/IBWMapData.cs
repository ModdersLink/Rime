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
	/// BWMapData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWMapData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// BreadcrumbIcons: 'BWBreadcrumbMapIconData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWBreadcrumbMapIconData?> BreadcrumbIcons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Icons: 'BWMapIconData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWMapIconData?> Icons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionStartPointName: 'TransitionStartPointName' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { TransitionName: "" } in Morrison.<br/>
		/// </remarks>
		ITransitionStartPointName TransitionStartPointName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Regions: 'BWMapRegionData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWMapRegionData?> Regions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhotoID: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string PhotoID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapDataName: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string MapDataName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootMapTags: 'EntityTagList' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: null } in Morrison.<br/>
		/// </remarks>
		IEntityTagList LootMapTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollectibleIcons: 'BWCollectibleMapIconData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWCollectibleMapIconData?> CollectibleIcons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticAliasIcons: 'BWStaticAliasMapIconData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWStaticAliasMapIconData?> StaticAliasIcons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Phases: 'BWMapPhase[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWMapPhase?> Phases
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultFollowers: 'BWFollowerData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWFollowerData?> DefaultFollowers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint MapId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FastTravelToMapString: 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { StringId: 0 } in Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference FastTravelToMapString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapName: 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { StringId: 0 } in Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference MapName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldShowUnlockNofitication: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool ShouldShowUnlockNofitication
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRegionTransitionPointForSaveLoad: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool UseRegionTransitionPointForSaveLoad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
