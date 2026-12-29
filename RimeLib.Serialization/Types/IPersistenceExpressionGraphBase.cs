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
	/// PersistenceExpressionGraphBase, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IPersistenceExpressionGraphBase :
		IDiceExpressionGraphBase,
		IDiceExpressionGraph
	{
		/// <remarks>
		/// FunctionType: 'TypeRef' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// </remarks>
		new TypeRef FunctionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
