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
	/// FUTVanityIntroDataPopulatorData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFUTVanityIntroDataPopulatorData :
		IDataContainer
	{
		/// <remarks>
		/// VanityObjects: 'FUTVanityDataPopulatorObject[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IFUTVanityDataPopulatorObject?> VanityObjects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
