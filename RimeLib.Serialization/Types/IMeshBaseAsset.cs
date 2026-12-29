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
	/// MeshBaseAsset, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IMeshBaseAsset :
		IAsset
	{
		/// <remarks>
		/// MeshPipelineExtensionsRuntimeData: 'MeshPipelineExtensionRuntimeData[]' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		IList<IMeshPipelineExtensionRuntimeData?> MeshPipelineExtensionsRuntimeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshPipelineExtensions: 'MeshPipelineExtensionSettings[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IMeshPipelineExtensionSettings?> MeshPipelineExtensions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
