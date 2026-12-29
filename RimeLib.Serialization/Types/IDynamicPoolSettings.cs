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
	/// DynamicPoolSettings, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IDynamicPoolSettings :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// DynamicPoolConfigs: 'DynamicPoolConfig[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IDynamicPoolConfig?> DynamicPoolConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSimultaneousNetworked: 'UInt32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 32 in Excalibur.<br/>
		/// </remarks>
		uint MaxSimultaneousNetworked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
