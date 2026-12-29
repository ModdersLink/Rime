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
	/// NamedGuid, declared in FC25, FC26, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier, Morrison.<br/>
	/// </remarks>
	public interface INamedGuid
	{
		/// <remarks>
		/// Name: 'CString' in FC25, FC26, Glacier, Morrison.<br/>
		/// Flags: LayoutImmutable in FC25, Morrison, none in FC26, Glacier.<br/>
		/// Default: "" in FC25, FC26, Glacier, Morrison.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Guid: 'Guid' in FC25, FC26, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26, Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC25, FC26, Glacier, Morrison.<br/>
		/// </remarks>
		Guid Guid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
