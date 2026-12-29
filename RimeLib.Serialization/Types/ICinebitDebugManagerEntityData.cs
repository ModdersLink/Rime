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
	/// CinebitDebugManagerEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ICinebitDebugManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// Director: 'DebugCinebitDirectorData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IDebugCinebitDirectorData? Director
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Activators: 'CinebitDebugActivator[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ICinebitDebugActivator?> Activators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
