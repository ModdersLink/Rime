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
	/// CameraModeTable, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ICameraModeTable :
		IDataContainer
	{
		/// <remarks>
		/// ExplorationCameraModeTables: 'ExplorationCameraModeTable[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IExplorationCameraModeTable?> ExplorationCameraModeTables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatCameraModeTable: 'LocomotionCameraModeTable' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ILocomotionCameraModeTable? CombatCameraModeTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomedCameraModeTables: 'TaggedLocomotionCameraModeTable[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ITaggedLocomotionCameraModeTable?> ZoomedCameraModeTables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraModeOverrideTable: 'CameraModeOverrideTable' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICameraModeOverrideTable? CameraModeOverrideTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
