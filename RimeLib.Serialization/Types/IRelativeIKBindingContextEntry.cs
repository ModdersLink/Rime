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
	/// RelativeIKBindingContextEntry, declared in FC25, FC26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Morrison.<br/>
	/// </remarks>
	public interface IRelativeIKBindingContextEntry :
		IDataContainer
	{
		/// <remarks>
		/// EntityTrackGuid: 'Guid' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC25, FC26, Morrison.<br/>
		/// </remarks>
		Guid EntityTrackGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateIndex: 'Int32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		int GameStateIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
