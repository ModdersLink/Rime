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
	/// MiniGameRuntimeObjectiveStorageEntityData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IMiniGameRuntimeObjectiveStorageEntityData :
		IEntityData
	{
		/// <remarks>
		/// StoredObjectives: 'ObjectiveStorageWrapper' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: { ObjectiveList: null } in Madden26.<br/>
		/// </remarks>
		IObjectiveStorageWrapper StoredObjectives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
