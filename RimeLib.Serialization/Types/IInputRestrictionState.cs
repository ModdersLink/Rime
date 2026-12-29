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
	/// InputRestrictionState, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IInputRestrictionState
	{
		/// <summary>
		/// The type of InputRestrictionState.ExcludedInputActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from PVZGW1, PVZGW2.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from PVZGW3.<br/>
		/// </remarks>
		public union ExcludedInputActionsUnion(IList<int>, IList<EntryInputAction>);

		/// <remarks>
		/// Name: 'CString' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludedInputActions: 'Int32[]' in PVZGW1, PVZGW2, 'EntryInputAction[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ExcludedInputActionsUnion ExcludedInputActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
