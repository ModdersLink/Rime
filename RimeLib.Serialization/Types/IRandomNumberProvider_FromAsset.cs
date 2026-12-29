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
	/// RandomNumberProvider_FromAsset, declared in Beyond, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IRandomNumberProvider_FromAsset :
		IRandomNumberProvider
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
	}
}
