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
	/// MOHWUISoundEntityData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface IMOHWUISoundEntityData :
		IGameEntityData
	{
		/// <remarks>
		/// Sounds: 'MOHWUISound[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IMOHWUISound> Sounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
