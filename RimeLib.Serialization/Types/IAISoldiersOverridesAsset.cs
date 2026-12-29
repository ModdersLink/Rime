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
	/// AISoldiersOverridesAsset, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IAISoldiersOverridesAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Overrides: 'AISoldiersOverride[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IAISoldiersOverride> Overrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
