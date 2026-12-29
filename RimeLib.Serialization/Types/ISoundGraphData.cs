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
	/// SoundGraphData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoundGraphData :
		ILegacyAudioGraphData,
		IAudioGraphData
	{
		/// <summary>
		/// The type of SoundGraphData.OutputEvents, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IAudioGraphEvent?&gt;: 'AudioGraphEvent[]' from Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union OutputEventsUnion(IList<IAudioGraphEvent?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of SoundGraphData.InputEvents, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IAudioGraphEvent?&gt;: 'AudioGraphEvent[]' from Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union InputEventsUnion(IList<IAudioGraphEvent?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of SoundGraphData.InputParameters, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IAudioGraphParameter?&gt;: 'AudioGraphParameter[]' from Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union InputParametersUnion(IList<IAudioGraphParameter?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of SoundGraphData.OutputParameters, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IAudioGraphParameter?&gt;: 'AudioGraphParameter[]' from Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union OutputParametersUnion(IList<IAudioGraphParameter?>, IList<IDataContainer?>);

		/// <remarks>
		/// Info: 'SoundGraphInfo' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { Voices: null, ConnectionParams: null, LinkedPluginAttributes: null, Connections: null, ConstructParams: null, PluginCount: 0, PluginsParamCount: 0, DynamicSendCount: 0 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { Voices: null, LinkedPluginAttributes: null, Connections: null, ConnectionParams: null, ConstructParams: null, PluginsParamCount: 0, PluginCount: 0, DynamicSendCount: 0 } in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark, { Voices: null, LinkedPluginAttributes: null, Connections: null, ConstructParams: null, PluginsParamCount: 0, PluginCount: 0 } in DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Venice, Warsaw, { Connections: null, ConstructParams: null, ConnectionParams: null, LinkedPluginAttributes: null, Voices: null, _field_0xde827d38: 0, _field_0x1b353a92: 0, _field_0x63867ba6: 0 } in Dingo, { ConnectionParams: null, ConstructParams: null, Connections: null, Voices: null, LinkedPluginAttributes: null, PluginsParamCount: 0, DynamicSendCount: 0, PluginCount: 0 } in Dingo_1.0.32.5, { Voices: null, ConstructParams: null, Connections: null, LinkedPluginAttributes: null, ConnectionParams: null, PluginCount: 0, DynamicSendCount: 0, PluginsParamCount: 0 } in Glacier, { Connections: null, ConnectionParams: null, LinkedPluginAttributes: null, ConstructParams: null, Voices: null, PluginCount: 0, PluginsParamCount: 0, DynamicSendCount: 0 } in Morrison, { Voices: null, LinkedPluginAttributes: null, PluginsParamCount: 0, PluginCount: 0, ExposedSubmixCount: 0 } in NFS12, { LinkedPluginAttributes: null, ConnectionParams: null, Voices: null, Connections: null, ConstructParams: null, PluginsParamCount: 0, PluginCount: 0, DynamicSendCount: 0 } in PVZGW3, { Connections: null, LinkedPluginAttributes: null, ConstructParams: null, ConnectionParams: null, Voices: null, PluginsParamCount: 0, DynamicSendCount: 0, PluginCount: 0 } in Roboto.<br/>
		/// </remarks>
		ISoundGraphInfo Info
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputEvents: 'AudioGraphEvent[]' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		OutputEventsUnion OutputEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputEvents: 'AudioGraphEvent[]' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		InputEventsUnion InputEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputParameters: 'AudioGraphParameter[]' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		InputParametersUnion InputParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputParameters: 'AudioGraphParameter[]' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		OutputParametersUnion OutputParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
