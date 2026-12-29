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
	/// BWCSMAction_PlayFilteredSoundsetLine, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBWCSMAction_PlayFilteredSoundsetLine :
		IBWCSMAction_PlaySoundsetLine
	{
		/// <remarks>
		/// FilterData: 'SoundsetFilterData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ISoundsetFilterData?> FilterData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
