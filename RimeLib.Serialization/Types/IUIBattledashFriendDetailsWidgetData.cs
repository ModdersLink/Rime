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
	/// UIBattledashFriendDetailsWidgetData, declared in Havana, PVZGW1, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Warsaw.<br/>
	/// </remarks>
	public interface IUIBattledashFriendDetailsWidgetData :
		IBFUIWidgetEntityData
	{
		/// <remarks>
		/// FriendDetailsItems: 'UIBattledashDetailPane[]' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<IUIBattledashDetailPane> FriendDetailsItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListPaneWidget: 'UIWidgetBlueprint' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUIWidgetBlueprint? ListPaneWidget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfoFont: 'UIElementFontStyle' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IUIElementFontStyle? InfoFont
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingIndicatorTimeout: 'Float32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: 8.0 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		float LoadingIndicatorTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankIconPathFormat: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "UI/Art/Persistence/Ranks/Rank%03d" in Havana.<br/>
		/// </remarks>
		string RankIconPathFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegendaryIconPathFormat: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "HavanaXP2/UI/Art/Persistence/Rank_Legendary/LRank%03d" in Havana.<br/>
		/// </remarks>
		string LegendaryIconPathFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
