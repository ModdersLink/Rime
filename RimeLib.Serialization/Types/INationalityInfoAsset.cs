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
	/// NationalityInfoAsset, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface INationalityInfoAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Countries: 'NationalityInfo[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<INationalityInfo?> Countries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
