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
	/// BFUIPortalProgressionConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIPortalProgressionConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ProgressionMutatorSettings: 'ProgressionMutatorSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0xfe817deb: { Item: null }, MultiplierProgressionMutators: null, NonMultiplierProgressionMutators: null } in Glacier.<br/>
		/// </remarks>
		IProgressionMutatorSettings ProgressionMutatorSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
