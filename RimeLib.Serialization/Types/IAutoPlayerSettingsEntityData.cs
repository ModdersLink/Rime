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
	/// AutoPlayerSettingsEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IAutoPlayerSettingsEntityData :
		IEntityData
	{
		/// <remarks>
		/// Choice: 'AutoPlayerSettingsChoice' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { Kind: 0, Name: "" } in Walrus.<br/>
		/// </remarks>
		IAutoPlayerSettingsChoice Choice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
