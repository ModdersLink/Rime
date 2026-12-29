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
	/// AppearanceStrandHairConnectComponentData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IAppearanceStrandHairConnectComponentData :
		IComponentData
	{
		/// <remarks>
		/// Connections: 'StrandHairConnection[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IStrandHairConnection> Connections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
