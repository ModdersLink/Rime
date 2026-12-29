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
	/// InputRestrictionEntryInputActions, declared in Beyond, Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom.<br/>
	/// </remarks>
	public interface IInputRestrictionEntryInputActions :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of InputRestrictionEntryInputActions.Inputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from Beyond.<br/>
		/// IList&lt;int&gt;: 'Int32[]' from Incom.<br/>
		/// </remarks>
		public union InputsUnion(IList<EntryInputAction>, IList<int>);

		/// <remarks>
		/// Inputs: 'EntryInputAction[]' in Beyond, 'Int32[]' in Incom.<br/>
		/// Flags: none in Beyond, Incom.<br/>
		/// </remarks>
		InputsUnion Inputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
