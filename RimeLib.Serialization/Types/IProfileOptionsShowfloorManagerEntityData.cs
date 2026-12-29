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
	/// ProfileOptionsShowfloorManagerEntityData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IProfileOptionsShowfloorManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// OptionsToKeep: 'ProfileOptionData[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<IProfileOptionData?> OptionsToKeep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptionsToSet: 'ProfileOptionShowfloorSetting[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<IProfileOptionShowfloorSetting> OptionsToSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
