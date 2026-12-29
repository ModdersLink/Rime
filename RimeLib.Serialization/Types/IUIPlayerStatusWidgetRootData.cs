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
	/// UIPlayerStatusWidgetRootData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IUIPlayerStatusWidgetRootData :
		IPVZUIWidgetEntityData,
		IPVZUILegacyAutoWidgetEntityData
	{
		/// <summary>
		/// The type of UIPlayerStatusWidgetRootData.StatusItemBlueprint, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUIWidgetBlueprint?: 'UIWidgetBlueprint' from PVZGW2.<br/>
		/// IRimeWidgetBlueprint?: 'RimeWidgetBlueprint' from PVZGW3.<br/>
		/// </remarks>
		public union StatusItemBlueprintUnion(IUIWidgetBlueprint?, IRimeWidgetBlueprint?);

		/// <remarks>
		/// StatusItemBlueprint: 'UIWidgetBlueprint' in PVZGW2, 'RimeWidgetBlueprint' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		StatusItemBlueprintUnion StatusItemBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreDeadPlayers: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool IgnoreDeadPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyShowTeamPlayers: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: true in PVZGW2.<br/>
		/// </remarks>
		bool OnlyShowTeamPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowAIPlayers: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ShowAIPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowPersistentAIPlayers: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ShowPersistentAIPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysShowHumanPlayers: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool AlwaysShowHumanPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowNonGroupPlayers: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool ShowNonGroupPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowNonTeamPlayers: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool ShowNonTeamPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowLocalPlayer: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool ShowLocalPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool IsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateVotingInfoOnly: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool UpdateVotingInfoOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		new bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
