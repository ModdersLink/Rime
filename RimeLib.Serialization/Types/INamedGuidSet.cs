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
	/// NamedGuidSet, declared in FC25, FC26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Morrison.<br/>
	/// </remarks>
	public interface INamedGuidSet
	{
		/// <remarks>
		/// Name: 'CString' in FC25, FC26, Morrison.<br/>
		/// Flags: LayoutImmutable in FC25, Morrison, none in FC26.<br/>
		/// Default: "" in FC25, FC26, Morrison.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Guids: 'Guid[]' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IList<Guid> Guids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
