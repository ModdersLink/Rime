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
	/// MonitoredNodeMetaData, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IMonitoredNodeMetaData
	{
		/// <remarks>
		/// SelectionPorts: 'MonitoredNodePortMetaData[]' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IMonitoredNodePortMetaData> SelectionPorts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeName: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		string NodeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumPorts: 'MonitoredNodePortMetaData[]' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// </remarks>
		IList<IMonitoredNodePortMetaData> EnumPorts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamPorts: 'MonitoredNodePortMetaData[]' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IMonitoredNodePortMetaData> ParamPorts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventPorts: 'MonitoredNodePortMetaData[]' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IMonitoredNodePortMetaData> EventPorts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetPorts: 'MonitoredNodePortMetaData[]' in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IMonitoredNodePortMetaData> AssetPorts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeGuid: 'Guid' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		Guid NodeGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1234bba2: 'MonitoredNodePortMetaData[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IMonitoredNodePortMetaData> _field_0x1234bba2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfeb63ef5: 'MonitoredNodePortMetaData[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IMonitoredNodePortMetaData> _field_0xfeb63ef5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfa05532e: 'MonitoredNodePortMetaData[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IMonitoredNodePortMetaData> _field_0xfa05532e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3c91c047: 'MonitoredNodePortMetaData[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IMonitoredNodePortMetaData> _field_0x3c91c047
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x584287bf: 'MonitoredNodePortMetaData[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IMonitoredNodePortMetaData> _field_0x584287bf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
