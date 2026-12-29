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
	/// DingoVoipHexGridSettings, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoVoipHexGridSettings :
		ISystemSettings
	{
		/// <remarks>
		/// LevelConfigs: 'DingoVoipHexGridLevelConfig[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IDingoVoipHexGridLevelConfig> LevelConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultCellRadius: 'Float32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 60.0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float DefaultCellRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
