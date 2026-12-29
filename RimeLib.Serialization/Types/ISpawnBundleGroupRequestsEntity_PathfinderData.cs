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
	/// SpawnBundleGroupRequestsEntity_PathfinderData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of SpawnBundleGroupRequestsEntityData.MaxCountSimultaneously: 1 in Contact.<br/>
	/// </remarks>
	public interface ISpawnBundleGroupRequestsEntity_PathfinderData :
		ISpawnBundleGroupRequestsEntityData
	{
		/// <remarks>
		/// IsFemale: 'PlotFlagReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in Contact.<br/>
		/// </remarks>
		IPlotFlagReference IsFemale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCustomized: 'PlotFlagReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in Contact.<br/>
		/// </remarks>
		IPlotFlagReference IsCustomized
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
