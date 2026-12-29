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
	/// BFAIDebugProxyData, declared in Havana, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Warsaw.<br/>
	/// </remarks>
	public interface IBFAIDebugProxyData :
		ISpatialEntityData
	{
		/// <remarks>
		/// ProxyName: 'CString' in Havana, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: "" in Havana, Warsaw.<br/>
		/// </remarks>
		string ProxyName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestCoverQuery: 'CoverQueryData' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// </remarks>
		ICoverQueryData? TestCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
