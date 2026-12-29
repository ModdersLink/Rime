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
	/// PersistenceExpressionEventList, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IPersistenceExpressionEventList :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// graphs: 'PersistenceEventExpressionGraph[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPersistenceEventExpressionGraph?> graphs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventExpressionGraphs: 'PersistenceEventExpressionGraph[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IPersistenceEventExpressionGraph?> EventExpressionGraphs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
