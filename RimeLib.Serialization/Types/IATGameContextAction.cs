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
	/// ATGameContextAction, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IATGameContextAction :
		IATActionNode
	{
		/// <remarks>
		/// Entity: 'ATEntityInput' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IATEntityInput? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Context: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string Context
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilteredInputs: 'InputTreeInput[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<InputTreeInput> FilteredInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
