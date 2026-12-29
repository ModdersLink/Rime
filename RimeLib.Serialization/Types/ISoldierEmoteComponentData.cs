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
	/// SoldierEmoteComponentData, declared in Casablanca, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISoldierEmoteComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <summary>
		/// The type of SoldierEmoteComponentData.NetworkedMessageMappings, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ISoldierEmoteNetworkedMessageMapping?&gt;: 'SoldierEmoteNetworkedMessageMapping[]' from Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union NetworkedMessageMappingsUnion(IList<ISoldierEmoteNetworkedMessageMapping?>, IList<IDataContainer?>);

		/// <remarks>
		/// Binding: 'SoldierEmoteBinding' in Casablanca, Havana, Kingston, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: { Speak: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSquadLeader: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteSpot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteOk: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteNeedARide: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteGoGoGo: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteNeedBackup: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteThanks: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteNeedMedic: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteFollowMe: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteNeedAmmo: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteSorry: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteNo: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteDefendCapturePoint: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteAttackCapturePoint: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EmoteMoveToPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Havana, Tunguska, Warsaw, { EmoteNeedMedic: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteNeedAmmo: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Speak: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteMoveToPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsSquadLeader: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteThanks: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteDefendCapturePoint: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteNeedBackup: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteAttackCapturePoint: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteSpot: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteNeedARide: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteNo: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteSorry: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteOk: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteGoGoGo: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EmoteFollowMe: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston, { Speak: { AssetId: -1 }, IsSquadLeader: { AssetId: -1 }, EmoteSpot: { AssetId: -1 }, EmoteOk: { AssetId: -1 }, EmoteNeedARide: { AssetId: -1 }, EmoteGoGoGo: { AssetId: -1 }, EmoteNeedBackup: { AssetId: -1 }, EmoteThanks: { AssetId: -1 }, EmoteNeedMedic: { AssetId: -1 }, EmoteFollowMe: { AssetId: -1 }, EmoteNeedAmmo: { AssetId: -1 }, EmoteSorry: { AssetId: -1 }, EmoteNo: { AssetId: -1 }, EmoteDefendCapturePoint: { AssetId: -1 }, EmoteAttackCapturePoint: { AssetId: -1 }, EmoteMoveToPosition: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		ISoldierEmoteBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkedMessageMappings: 'SoldierEmoteNetworkedMessageMapping[]' in Casablanca, Havana, Tunguska, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		NetworkedMessageMappingsUnion NetworkedMessageMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
