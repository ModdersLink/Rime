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
	/// JournalStaticStateCollection, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IJournalStaticStateCollection :
		IDataContainer
	{
		/// <remarks>
		/// Ids: 'JournalUniqueId[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IJournalUniqueId> Ids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
