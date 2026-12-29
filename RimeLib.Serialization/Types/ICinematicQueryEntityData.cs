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
	/// CinematicQueryEntityData, declared in FC25, FC26, Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Havana.<br/>
	/// </remarks>
	public interface ICinematicQueryEntityData :
		IEntityData
	{
		/// <remarks>
		/// CinematicNameFilter: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string CinematicNameFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
