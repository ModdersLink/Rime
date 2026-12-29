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
	/// EmitterDocument, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IEmitterDocument :
		IEmitterAsset
	{
		/// <summary>
		/// The type of EmitterDocument.RootProcessor, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IProcessorData?: 'ProcessorData' from NFS12, Venice.<br/>
		/// </remarks>
		public union RootProcessorUnion(IDataContainer?, IProcessorData?);

		/// <summary>
		/// The type of EmitterDocument.TemplateData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IEmitterTemplateData?: 'EmitterTemplateData' from NFS12, Venice.<br/>
		/// </remarks>
		public union TemplateDataUnion(IDataContainer?, IEmitterTemplateData?);

		/// <remarks>
		/// RootProcessor: 'DataContainer' in MOHW, 'ProcessorData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		RootProcessorUnion RootProcessor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemplateData: 'DataContainer' in MOHW, 'EmitterTemplateData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		TemplateDataUnion TemplateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
