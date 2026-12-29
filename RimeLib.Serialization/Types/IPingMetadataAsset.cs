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
	/// PingMetadataAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IPingMetadataAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DefaultEntry: 'PingMetadataEntry' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Categories: null, Data: { Id: 0 } } in Glacier.<br/>
		/// </remarks>
		IPingMetadataEntry DefaultEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entries: 'PingMetadataEntry[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPingMetadataEntry> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
