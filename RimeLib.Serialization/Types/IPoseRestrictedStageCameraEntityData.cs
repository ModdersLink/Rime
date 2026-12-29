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
	/// PoseRestrictedStageCameraEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IPoseRestrictedStageCameraEntityData :
		IStageCameraEntityData
	{
		/// <remarks>
		/// LookAt: 'StageMarkEntityData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		new IStageMarkEntityData? LookAt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookFrom: 'StageMarkEntityData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		new IStageMarkEntityData? LookFrom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoseOverrides: 'PoseDefinition[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IPoseDefinition?> PoseOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
