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
	/// SubLevelInstallCollection, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface ISubLevelInstallCollection :
		IAsset
	{
		/// <remarks>
		/// SubWorlds_Install: 'SubLevelInstallStage[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<ISubLevelInstallStage?> SubWorlds_Install
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
