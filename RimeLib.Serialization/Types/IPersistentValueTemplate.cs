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
	/// PersistentValueTemplate, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPersistentValueTemplate :
		IDataContainer,
		IAbstractPersistentValueTemplate
	{
		/// <summary>
		/// The type of PersistentValueTemplate.DerivedFormulaRefs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IAbstractPersistentStatRef?&gt;: 'AbstractPersistentStatRef[]' from Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union DerivedFormulaRefsUnion(IList<IAbstractPersistentStatRef?>, IList<IDataContainer?>);

		/// <remarks>
		/// Data: 'PersistentValueTemplateData' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { Name: "", ViewNames: null, DefaultValue: "0", HistoryType: 0, ValueChangeTriggersSaveThreshold: 0.0, DefaultFloatValue: 0.0, DataType: 0, ValueType: 3, ClubStat: false, Persistent: true } in Beyond, Excalibur, Kingston, { Name: "", ValueType: 2, DefaultValue: "0", DefaultFloatValue: 0.0, DataType: 0, HistoryType: 0 } in Casablanca, { Name: "", DefaultValue: "0", DefaultFloatValue: 0.0, ValueType: 3, DataType: 0, HistoryType: 0, ClubStat: false } in Contact, DAI, Genesis, Incom, Jupiter, PVZGW1, Walrus, Warsaw, Whiteshark, { Name: "", ViewNames: null, DefaultValue: "0", ValueType: 3, DataType: 0, HistoryType: 0, DefaultFloatValue: 0.0, ValueChangeTriggersSaveThreshold: 0.0, Persistent: true, ClubStat: false } in Dingo, { DefaultValue: "0", ViewNames: null, Name: "", ValueChangeTriggersSaveThreshold: 0.0, ValueType: 3, DataType: 0, DefaultFloatValue: 0.0, HistoryType: 0, Persistent: true, ClubStat: false } in Dingo_1.0.32.5, { Name: "", DefaultValue: "0", ViewNames: null, ValueChangeTriggersSaveThreshold: 0.0, HistoryType: 0, ValueType: 3, DataType: 0, DefaultFloatValue: 0.0, ClubStat: false, Persistent: true } in Glacier, { Name: "", DefaultValue: "0", DefaultFloatValue: 0.0, ValueType: 3, DataType: 0, HistoryType: 0, ClubStat: false, Export: true, LegendaryClone: false } in Havana, { Name: "", ViewNames: null, DefaultValue: "0", ValueType: 3, HistoryType: 0, ValueChangeTriggersSaveThreshold: 0.0, DefaultFloatValue: 0.0, DataType: 0, Persistent: true, ClubStat: false } in Morrison, { Name: "", DefaultValue: "0", DefaultFloatValue: 0.0, DefaultIntValue: 0, ValueType: 3, DataType: 0, HistoryType: 0, Group: 0, ClubStat: false } in NFS12, { Name: "", DefaultValue: "0", DefaultFloatValue: 0.0, ValueType: 3, DataType: 0, ValueChangeTriggersSaveThreshold: 0.0, DecimalPrecision: 3, HistoryType: 0, ClubStat: false } in PVZGW2, { ViewNames: null, DimensionNames: null, DefaultFloatValue: 0.0, DefaultValue: "0", ValueChangeTriggersSaveThreshold: 0.0, ValueType: 3, Name: "", HistoryType: 0, DataType: 0, DecimalPrecision: 3, Persistent: true, ClubStat: false } in PVZGW3, { Name: "", DefaultValue: "0", DefaultFloatValue: 0.0, ValueType: 3, DataType: 0, HistoryType: 0 } in Pamplona, Tunguska, { DefaultValue: "0", ValueType: 3, DataType: 0, DefaultFloatValue: 0.0, HistoryType: 0, Name: "", ClubStat: false } in Roboto, { Name: "", DefaultValue: "0", DefaultFloatValue: 0.0, DefaultIntValue: 0, ValueType: 3, DataType: 0, HistoryType: 0, Group: 0, ClubStat: false, ForceIntoTemplate: false } in Venice.<br/>
		/// </remarks>
		IPersistentValueTemplateData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DerivedFormulaRefs: 'AbstractPersistentStatRef[]' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		DerivedFormulaRefsUnion DerivedFormulaRefs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
