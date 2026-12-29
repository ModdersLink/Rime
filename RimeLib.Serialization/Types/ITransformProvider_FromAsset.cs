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
	/// TransformProvider_FromAsset, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ITransformProvider_FromAsset :
		ITransformProvider
	{
		/// <remarks>
		/// AssetContainer: 'DataProviderParameterContainer' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Asset: null, ParameterValues: null } in Beyond, Madden25, Madden26, { ParameterValues: null, Asset: null } in Glacier, Morrison.<br/>
		/// </remarks>
		IDataProviderParameterContainer AssetContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset: 'DataProviderAsset' in Contact, DAI, FC25, FC26, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Contact, DAI, FC25, FC26, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IDataProviderAsset? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
