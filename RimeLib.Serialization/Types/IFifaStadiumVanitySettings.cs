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
	/// FifaStadiumVanitySettings, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaStadiumVanitySettings :
		ISystemSettings
	{
		/// <remarks>
		/// Overrides: 'VanityOverrideSetting[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IVanityOverrideSetting> Overrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
