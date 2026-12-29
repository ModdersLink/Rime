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
	/// SendPersistenceEventEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ISendPersistenceEventEntityData :
		IPersistenceDataBaseEntityData
	{
		/// <remarks>
		/// EventSet: 'SendPersistenceEventSet[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ISendPersistenceEventSet> EventSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
