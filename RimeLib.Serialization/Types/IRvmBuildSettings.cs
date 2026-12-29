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
	/// RvmBuildSettings, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IRvmBuildSettings :
		ISystemSettings
	{
		/// <remarks>
		/// BuiltBackends: 'RvmBackendConfig[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IRvmBackendConfig?> BuiltBackends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
