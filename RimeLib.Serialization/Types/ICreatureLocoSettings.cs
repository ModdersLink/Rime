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
	/// CreatureLocoSettings, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface ICreatureLocoSettings :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// StateSettingss: 'LocomotionStateSettings[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<ILocomotionStateSettings?> StateSettingss
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
