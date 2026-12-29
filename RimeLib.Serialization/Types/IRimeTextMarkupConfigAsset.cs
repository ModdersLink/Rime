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
	/// RimeTextMarkupConfigAsset, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IRimeTextMarkupConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ConfigLists: 'ConfigListAsset[]' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IConfigListAsset?> ConfigLists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundlePath: 'CString' in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Default: "" in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		string BundlePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigAsset: 'CString' in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Default: "" in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		string ConfigAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
