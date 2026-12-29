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
	/// UpdatePassSubGraphMatchingCapabilities, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25.<br/>
	/// </remarks>
	public interface IUpdatePassSubGraphMatchingCapabilities :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Capabilities: 'Capability[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<Capability> Capabilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubGraph: 'UpdatePassSubGraph' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IUpdatePassSubGraph? SubGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
