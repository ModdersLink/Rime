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
	/// CriteriaData, declared in Casablanca, Contact, DAI, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ICriteriaData :
		IAbstractCriteriaData,
		IDataContainer
	{
		/// <summary>
		/// The type of CriteriaData.GateList, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICriteriaGateList?: 'CriteriaGateList' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union GateListUnion(ICriteriaGateList?, IDataContainer?);

		/// <summary>
		/// The type of CriteriaData.ParamX, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatsCategoryBaseData?: 'StatsCategoryBaseData' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ParamXUnion(IStatsCategoryBaseData?, IDataContainer?);

		/// <summary>
		/// The type of CriteriaData.ParamY, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatsCategoryBaseData?: 'StatsCategoryBaseData' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ParamYUnion(IStatsCategoryBaseData?, IDataContainer?);

		/// <summary>
		/// The type of CriteriaData.OrParamsX, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IStatsCategoryBaseData?&gt;: 'StatsCategoryBaseData[]' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union OrParamsXUnion(IList<IStatsCategoryBaseData?>, IList<IDataContainer?>);

		/// <remarks>
		/// CounterDefinitionData: 'CounterDefinitionData' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		ICounterDefinitionData? CounterDefinitionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompletionValueModifier: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float CompletionValueModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptionSid: 'CString' in Casablanca, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string DescriptionSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompletionValue: 'Float32' in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1.0 in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float CompletionValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GateList: 'CriteriaGateList' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		GateListUnion GateList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Measuring: 'StatEvent' in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, none in MOHW, NFS12, Venice.<br/>
		/// Default: 2 in Contact, 3 in DAI, 356 in Havana, 97 in NFS12, 203 in PVZGW1, Warsaw, 213 in PVZGW2, 248 in Tunguska, 108 in Venice.<br/>
		/// </remarks>
		StatEvent Measuring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamX: 'StatsCategoryBaseData' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ParamXUnion ParamX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamY: 'StatsCategoryBaseData' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ParamYUnion ParamY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrParamsX: 'StatsCategoryBaseData[]' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		OrParamsXUnion OrParamsX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriteriaType: 'CriteriaType' in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, none in MOHW, NFS12, Venice.<br/>
		/// Default: 5 in Contact, 0 in DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		CriteriaType CriteriaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalizedDescription: 'LocalizedStringReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { StringId: 0 } in Contact, DAI.<br/>
		/// </remarks>
		ILocalizedStringReference LocalizedDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleFactor: 'Float32' in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1.0 in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ScaleFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Float32' in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1.0 in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldSummarize: 'Boolean' in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool ShouldSummarize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldHide: 'Boolean' in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool ShouldHide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CountEvents: 'Boolean' in Contact, DAI, Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool CountEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LabelSid: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string LabelSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoringBucketValue: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		uint ScoringBucketValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Export: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool Export
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegendaryClone: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool LegendaryClone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalScopes: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> AdditionalScopes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HistoryType: 'PersistentValueHistoryType' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		PersistentValueHistoryType HistoryType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClubStat: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool ClubStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrParamsXCode: 'CString' in PVZGW2.<br/>
		/// Flags: LayoutImmutable in PVZGW2.<br/>
		/// Default: "" in PVZGW2.<br/>
		/// </remarks>
		string OrParamsXCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeasuringStat: 'StatEventData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IStatEventData? MeasuringStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrParamsY: 'StatsCategoryBaseData[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IStatsCategoryBaseData?> OrParamsY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Criteria: 'CriteriaTypeData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ICriteriaTypeData? Criteria
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Code: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string Code
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompletionIncrementBetweenReset: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0.0 in Tunguska.<br/>
		/// </remarks>
		float CompletionIncrementBetweenReset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueMultiplier: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 1.0 in Tunguska.<br/>
		/// </remarks>
		float ValueMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
