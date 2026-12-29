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
	/// RichPresenceData, declared in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IRichPresenceData :
		IAsset
	{
		/// <summary>
		/// The type of RichPresenceData.Contexts, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IRichPresenceContext?&gt;: 'RichPresenceContext[]' from Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union ContextsUnion(IList<IRichPresenceContext?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of RichPresenceData.InactiveMode, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRichPresencePresenceString?: 'RichPresencePresenceString' from Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union InactiveModeUnion(IRichPresencePresenceString?, IDataContainer?);

		/// <summary>
		/// The type of RichPresenceData.PresenceModes, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IRichPresencePresenceString?&gt;: 'RichPresencePresenceString[]' from Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union PresenceModesUnion(IList<IRichPresencePresenceString?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of RichPresenceData.DefaultMode, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRichPresencePresenceString?: 'RichPresencePresenceString' from Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union DefaultModeUnion(IRichPresencePresenceString?, IDataContainer?);

		/// <remarks>
		/// Properties: 'RichPresenceProperty[]' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IRichPresenceProperty> Properties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Contexts: 'RichPresenceContext[]' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ContextsUnion Contexts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InactiveMode: 'RichPresencePresenceString' in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		InactiveModeUnion InactiveMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresenceModes: 'RichPresencePresenceString[]' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		PresenceModesUnion PresenceModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMode: 'RichPresencePresenceString' in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Beyond, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		DefaultModeUnion DefaultMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenusMode: 'RichPresencePresenceString' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Talladega.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Talladega.<br/>
		/// </remarks>
		IRichPresencePresenceString? MenusMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9609ea5a: 'RichPresencePresenceString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IRichPresencePresenceString? _field_0x9609ea5a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7cc70bcf: 'RichPresencePresenceString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IRichPresencePresenceString? _field_0x7cc70bcf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa5b79c67: 'RichPresencePresenceString' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IRichPresencePresenceString? _field_0xa5b79c67
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
