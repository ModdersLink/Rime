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
	/// PVZCharacterHealthComponentInputRestrictionAsset, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZCharacterHealthComponentInputRestrictionAsset :
		IAsset
	{
		/// <summary>
		/// The type of PVZCharacterHealthComponentInputRestrictionAsset.ExcludedInputActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from PVZGW2.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from PVZGW3.<br/>
		/// </remarks>
		public union ExcludedInputActionsUnion(IList<int>, IList<EntryInputAction>);

		/// <remarks>
		/// ExcludedInputActions: 'Int32[]' in PVZGW2, 'EntryInputAction[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ExcludedInputActionsUnion ExcludedInputActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
