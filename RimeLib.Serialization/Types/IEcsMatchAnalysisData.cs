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
	/// EcsMatchAnalysisData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IEcsMatchAnalysisData :
		IEcsBaseData
	{
		/// <remarks>
		/// HeaderData: 'EcsMatchAnalysisHeaderData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { awayTeam: "", matchTimer: "", homeTeam: "", homeScore: 0, awayCrest: 0, homeCrest: 0, awayScore: 0, isCustomAwayCrest: false, isCustomHomeCrest: false } in FC26.<br/>
		/// </remarks>
		IEcsMatchAnalysisHeaderData HeaderData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HomeHeatMapData: 'EcsPitchAnalysisData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { HexGridData: { VectorShapeData: null, RowsCount: 0, ColumnsCount: 0 }, MapName: "", ColorArrayUHL: { R: 0.0, G: 0.0, B: 0.0, MetaData: 1 }, PitchRotation: 0, PitchVisible: false } in FC26.<br/>
		/// </remarks>
		IEcsPitchAnalysisData HomeHeatMapData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwayHeatMapData: 'EcsPitchAnalysisData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { HexGridData: { VectorShapeData: null, RowsCount: 0, ColumnsCount: 0 }, MapName: "", ColorArrayUHL: { R: 0.0, G: 0.0, B: 0.0, MetaData: 1 }, PitchRotation: 0, PitchVisible: false } in FC26.<br/>
		/// </remarks>
		IEcsPitchAnalysisData AwayHeatMapData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListHomeEventOutType: 'Int32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<int> ListHomeEventOutType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HomeProgressCircleData: 'EcsProgressCircleData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IEcsProgressCircleData> HomeProgressCircleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchAnalysisMatchFactsData: 'EcsMatchAnalysisMatchFactsData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IEcsMatchAnalysisMatchFactsData> MatchAnalysisMatchFactsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListHomePlayerName: 'CString[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<string> ListHomePlayerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListHomePlayerId: 'Int32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<int> ListHomePlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListHomePlayerNameOut: 'CString[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<string> ListHomePlayerNameOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchAnalysisKeyEventsData: 'EcsMatchAnalysisKeyEventsData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IEcsMatchAnalysisKeyEventsData> MatchAnalysisKeyEventsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HomeMapData: 'EcsPointingArrowData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IEcsPointingArrowData> HomeMapData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// mapName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string mapName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListAwayPlayerName: 'CString[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<string> ListAwayPlayerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListHomeIsVPro: 'Boolean[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<bool> ListHomeIsVPro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListHomeEventType: 'Int32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<int> ListHomeEventType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwayProgressCircleData: 'EcsProgressCircleData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IEcsProgressCircleData> AwayProgressCircleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListAwayEventType: 'Int32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<int> ListAwayEventType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListAwayEventOutType: 'Int32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<int> ListAwayEventOutType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListAwayPlayerId: 'Int32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<int> ListAwayPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListEventTime: 'Int32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<int> ListEventTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListElementType: 'Int32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<int> ListElementType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListAwayPlayerNameOut: 'CString[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<string> ListAwayPlayerNameOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchAnalysisPossessionBarGraphData: 'EcsMatchAnalysisPossessionBarGraphData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IEcsMatchAnalysisPossessionBarGraphData> MatchAnalysisPossessionBarGraphData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwayMapData: 'EcsPointingArrowData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IEcsPointingArrowData> AwayMapData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListAwayIsVPro: 'Boolean[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<bool> ListAwayIsVPro
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// visibleIndexAtTheTop: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int visibleIndexAtTheTop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumKeyEvents: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int NumKeyEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MainListNumItems: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int MainListNumItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// mapNumItems: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int mapNumItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedBulletIndex: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int SelectedBulletIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// statsTypeTabIndex: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int statsTypeTabIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// mapIndex: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int mapIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// categoryListNumItems: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int categoryListNumItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedIndex: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int SelectedIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// showCalloutButtons: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool showCalloutButtons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// isSubMode: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool isSubMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// isInHighlight: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool isInHighlight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TabChanged: 'CommandBindingWrapper' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICommandBindingWrapper TabChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BulletChanged: 'CommandBindingWrapper' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ICommandBindingWrapper BulletChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
