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
	/// RouteGroupDensitySettingEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IRouteGroupDensitySettingEntityData :
		IEntityData
	{
		/// <remarks>
		/// DensitySettings: 'RouteGroupTagDensitySetting[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IRouteGroupTagDensitySetting> DensitySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
