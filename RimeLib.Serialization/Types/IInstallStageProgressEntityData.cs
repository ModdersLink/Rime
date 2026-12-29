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
	/// InstallStageProgressEntityData, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IInstallStageProgressEntityData :
		IEntityData
	{
		/// <remarks>
		/// StageInstalled: 'Boolean[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<bool> StageInstalled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StageInstallStatus: 'InstallStageControl' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { DummyToMakeFrostEdCompile: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		IInstallStageControl StageInstallStatus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubWorldInstallStages: 'SubLevelInstallCollection' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		ISubLevelInstallCollection? SubWorldInstallStages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
